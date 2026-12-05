using System.Reflection;
using Microsoft.Extensions.DependencyInjection;

namespace Keryx.Tests.Hosts;

/// <summary>
///     Instance handler classes in a host (owner decisions 72 to 80; ADR 0001, Instance handler classes): built by their pipeline context once
///     per scope and pipeline and cached (decision 73), sharing the context's services with the behaviors and the other handlers (decision
///     43), one shared instance per process when the constructor has no parameters (decision 78), with a throwing shared constructor that
///     fails only its own handler (decision 76, OQ-97), throwing per-scope constructors (a request or stream call fails and the next one
///     retries; a publish collects the failure of a handler built on first use and runs the others), a polymorphic handler built once per
///     publish context, a base class (decision 80), unit tests that
///     construct the class, a host-internal constructor over an internal service, and library instance handlers composed through the
///     manifest (OQ-99).
/// </summary>
[Timeout(ModuleInitializer.TestTimeout)]
public class InstanceHandlerRuntimeTests : HostTest
{
    /// <summary>The instance handlers of the host tests, and the scenarios that run them (so no reflection runs between the calls).</summary>
    private const string Source = """
        namespace Sample;

        using System.Collections.Concurrent;
        using System.Runtime.CompilerServices;

        /// <summary>A transient service: every resolution is a new Stamp with the next Id.</summary>
        public sealed class Stamp
        {
            private static int _next;
            public int Id { get; } = Interlocked.Increment(ref _next);
        }

        public static class Log
        {
            public static readonly ConcurrentQueue<string> Lines = new();
        }

        public static partial class Fetch
        {
            public sealed record Query : IRequest<string>;

            public sealed partial class Handler(Stamp stamp)
            {
                private static int _created;
                private readonly int _instance = Interlocked.Increment(ref _created);

                public static int Created => _created;

                [Behavior(typeof(Stamped))]
                private string Handle(Query request) => _instance + ":" + stamp.Id;
            }
        }

        [RequestBehavior]
        public static partial class Stamped
        {
            public static ValueTask<string> Handle<TNext>(Fetch.Query request, TNext next, Stamp stamp, CancellationToken cancellationToken)
                where TNext : struct, INext<string>
            {
                Log.Lines.Enqueue("behavior " + stamp.Id);
                return next.InvokeAsync(cancellationToken);
            }
        }

        public static partial class Count
        {
            public sealed record Query(int Times) : IRequest<IAsyncEnumerable<int>>;

            public sealed partial class Handler(Stamp stamp)
            {
                private async IAsyncEnumerable<int> Handle(Query request, [EnumeratorCancellation] CancellationToken cancellationToken)
                {
                    for (var i = 0; i < request.Times; i++)
                    {
                        await Task.Yield();
                        yield return stamp.Id;
                    }
                }
            }
        }

        public sealed record Seen(ConcurrentQueue<string> Ids) : INotification;

        public sealed partial class OnSeenA(Stamp stamp)
        {
            private ValueTask Handle(Seen notification)
            {
                notification.Ids.Enqueue("a" + stamp.Id);
                return default;
            }
        }

        public sealed partial class OnSeenB(Stamp stamp)
        {
            private ValueTask Handle(Seen notification)
            {
                notification.Ids.Enqueue("b" + stamp.Id);
                return default;
            }
        }

        public sealed partial class OnSeenShared
        {
            private static int _created;

            public OnSeenShared() => Interlocked.Increment(ref _created);

            public static int Created => _created;

            private ValueTask Handle(Seen notification)
            {
                notification.Ids.Enqueue("shared");
                return default;
            }
        }

        public static partial class Version
        {
            public sealed record Query : IRequest<int>;

            public sealed partial class Handler
            {
                private static int _created;

                public Handler() => Interlocked.Increment(ref _created);

                public static int Created => _created;

                private int Handle(Query request) => _created;
            }
        }

        public abstract class GreeterBase(Stamp stamp)
        {
            protected string Prefix => "base" + stamp.Id;
        }

        public static partial class Greet
        {
            public sealed record Query(string Name) : IRequest<string>;

            public sealed partial class Handler(Stamp stamp) : GreeterBase(stamp)
            {
                private string Handle(Query request) => Prefix + " " + request.Name;
            }
        }

        public static partial class Explode
        {
            public sealed record Query : IRequest<int>;

            public sealed partial class Handler
            {
                public Handler() => throw new InvalidOperationException("request handler constructor");

                private int Handle(Query request) => 1;
            }
        }

        /// <summary>Both booms reach OnBoomThrows, one shared instance in two publish pipelines.</summary>
        public interface IBoom : INotification { }

        public sealed record Boom : IBoom;

        [PublishStrategy(PublishStrategy.Parallel)]
        public sealed record ParallelBoom : IBoom;

        public sealed partial class OnBoomFirst
        {
            private ValueTask Handle(Boom notification) { Log.Lines.Enqueue("first"); return default; }
        }

        public sealed partial class OnBoomThrows
        {
            public OnBoomThrows() => throw new InvalidOperationException("notification handler constructor");

            private ValueTask Handle(IBoom notification) => default;
        }

        public sealed partial class OnBoomZLast
        {
            private ValueTask Handle(Boom notification) { Log.Lines.Enqueue("last"); return default; }
        }

        public sealed partial class OnParallelBoom
        {
            private ValueTask Handle(ParallelBoom notification) { Log.Lines.Enqueue("parallel"); return default; }
        }

        /// <summary>A request handler whose constructor throws on its first call in the process.</summary>
        public static partial class Flaky
        {
            public sealed record Query : IRequest<int>;

            public sealed partial class Handler
            {
                private static int _failures = 1;
                private static int _created;
                private readonly Stamp _stamp;

                public Handler(Stamp stamp)
                {
                    Interlocked.Increment(ref _created);
                    if (Interlocked.Decrement(ref _failures) >= 0)
                    {
                        throw new InvalidOperationException("request constructor");
                    }

                    _stamp = stamp;
                }

                public static int Created => _created;

                [Behavior(typeof(FlakyLogged))]
                private int Handle(Query request) => _stamp.Id;
            }
        }

        [RequestBehavior]
        public static partial class FlakyLogged
        {
            public static ValueTask<int> Handle<TNext>(Flaky.Query request, TNext next, CancellationToken cancellationToken)
                where TNext : struct, INext<int>
            {
                Log.Lines.Enqueue("flaky behavior");
                return next.InvokeAsync(cancellationToken);
            }
        }

        /// <summary>A stream handler whose constructor throws on its first call in the process.</summary>
        public static partial class Trickle
        {
            public sealed record Query : IRequest<IAsyncEnumerable<int>>;

            public sealed partial class Handler
            {
                private static int _failures = 1;
                private static int _created;
                private readonly Stamp _stamp;

                public Handler(Stamp stamp)
                {
                    Interlocked.Increment(ref _created);
                    if (Interlocked.Decrement(ref _failures) >= 0)
                    {
                        throw new InvalidOperationException("stream constructor");
                    }

                    _stamp = stamp;
                }

                public static int Created => _created;

                private async IAsyncEnumerable<int> Handle(Query request, [EnumeratorCancellation] CancellationToken cancellationToken)
                {
                    await Task.Yield();
                    yield return _stamp.Id;
                }
            }
        }

        /// <summary>
        ///     Two notifications, one published sequentially and one in parallel, each with a per-scope instance handler whose constructor
        ///     always throws between two that run.
        /// </summary>
        public interface IFaulty : INotification { }

        public sealed record Faulty : IFaulty;

        [PublishStrategy(PublishStrategy.Parallel)]
        public sealed record ParallelFaulty : IFaulty;

        public sealed partial class OnFaultyRuns(Stamp stamp)
        {
            private ValueTask Handle(IFaulty notification)
            {
                Log.Lines.Enqueue("faulty ran " + notification.GetType().Name + (stamp is null ? "" : ""));
                return default;
            }
        }

        public sealed partial class OnFaultyThrows
        {
            private static int _created;

            public OnFaultyThrows(Stamp stamp)
            {
                Interlocked.Increment(ref _created);
                throw new InvalidOperationException("notification constructor " + stamp.Id);
            }

            public static int Created => _created;

            private ValueTask Handle(IFaulty notification) => default;
        }

        public sealed partial class OnFaultyZLast(Stamp stamp)
        {
            private ValueTask Handle(IFaulty notification)
            {
                Log.Lines.Enqueue("faulty last " + notification.GetType().Name + (stamp is null ? "" : ""));
                return default;
            }
        }

        /// <summary>
        ///     The same shape with a handler first that awaits, so the sequential strategy builds the throwing handler and the one after it in
        ///     its asynchronous path; the parallel strategy builds them while the first is pending.
        /// </summary>
        public interface IAwaitedFaulty : INotification { }

        public sealed record AwaitedFaulty : IAwaitedFaulty;

        [PublishStrategy(PublishStrategy.Parallel)]
        public sealed record ParallelAwaitedFaulty : IAwaitedFaulty;

        public sealed partial class OnAwaitedFaultyAwaits(Stamp stamp)
        {
            private async ValueTask Handle(IAwaitedFaulty notification)
            {
                await Task.Yield();
                Log.Lines.Enqueue("awaited ran " + notification.GetType().Name + (stamp is null ? "" : ""));
            }
        }

        public sealed partial class OnAwaitedFaultyThrows
        {
            private static int _created;

            public OnAwaitedFaultyThrows(Stamp stamp)
            {
                Interlocked.Increment(ref _created);
                throw new InvalidOperationException("awaited constructor " + stamp.Id);
            }

            public static int Created => _created;

            private ValueTask Handle(IAwaitedFaulty notification) => default;
        }

        public sealed partial class OnAwaitedFaultyZLast
        {
            private static int _created;
            private readonly Stamp _stamp;

            public OnAwaitedFaultyZLast(Stamp stamp)
            {
                Interlocked.Increment(ref _created);
                _stamp = stamp;
            }

            public static int Created => _created;

            private ValueTask Handle(IAwaitedFaulty notification)
            {
                Log.Lines.Enqueue("awaited last " + notification.GetType().Name + (_stamp is null ? "" : ""));
                return default;
            }
        }

        /// <summary>A polymorphic per-scope instance handler of two notifications: one instance per publish context that runs it.</summary>
        public interface ITagged : INotification
        {
            ConcurrentQueue<string> Ids { get; }
        }

        public sealed record TaggedA(ConcurrentQueue<string> Ids) : ITagged;

        public sealed record TaggedB(ConcurrentQueue<string> Ids) : ITagged;

        public sealed partial class OnAnyTagged(Stamp stamp)
        {
            private static int _created;
            private readonly int _id = Interlocked.Increment(ref _created);

            public static int Created => _created;

            private ValueTask Handle(ITagged notification)
            {
                notification.Ids.Enqueue(_id + ":" + stamp.Id);
                return default;
            }
        }

        /// <summary>A host-own handler whose constructor is internal and takes an internal service (owner decision 74; OQ-103).</summary>
        internal sealed class Clock
        {
            public int Now => 42;
        }

        public static partial class Tick
        {
            public sealed record Query : IRequest<int>;

            public sealed partial class Handler
            {
                private readonly Clock _clock;

                internal Handler(Clock clock) => _clock = clock;

                private int Handle(Query request) => _clock.Now;
            }
        }

        public static class UnitTests
        {
            // KRX050: a test may call the generated members directly; any other code goes through the mediator.
            #pragma warning disable KRX050
            public static string FetchWith(Stamp fake) => new Fetch.Handler(fake).InvokeAsync(new Fetch.Query(), CancellationToken.None).Result;
        }

        public static class Scenarios
        {
            /// <summary>Per scope: two sends through one mediator, one through another, two streams and a publish; returns what each saw.</summary>
            public static async Task<string[]> Scope(IServiceProvider root)
            {
                await using var scope = root.CreateAsyncScope();
                var first = scope.ServiceProvider.GetRequiredService<IMediator>();
                var second = scope.ServiceProvider.GetRequiredService<ISender>();
                var seen = new ConcurrentQueue<string>();
                string[] results =
                [
                    await first.Send(new Fetch.Query()),
                    await first.Send(new Fetch.Query()),
                    await second.Send(new Fetch.Query()),
                    string.Join(",", await All(first.Stream(new Count.Query(2)))),
                    string.Join(",", await All(second.Stream(new Count.Query(1)))),
                    (await first.Send(new Version.Query())).ToString(System.Globalization.CultureInfo.InvariantCulture),
                    await first.Send(new Greet.Query("x")),
                ];
                await first.Publish(new Seen(seen));
                await first.Publish(new Seen(seen));
                return [.. results, string.Join(",", seen)];
            }

            public static int FetchCreated => Fetch.Handler.Created;
            public static int VersionCreated => Version.Handler.Created;
            public static int SeenSharedCreated => OnSeenShared.Created;
            public static string[] Lines => [.. Log.Lines];

            public static async Task<string[]> Failures(IServiceProvider root)
            {
                await using var scope = root.CreateAsyncScope();
                var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
                var results = new List<string>();
                for (var i = 0; i < 2; i++)
                {
                    try
                    {
                        _ = mediator.Send(new Explode.Query());
                        results.Add("no exception");
                    }
                    catch (TypeInitializationException exception)
                    {
                        results.Add("send " + exception.InnerException?.Message);
                    }
                }

                foreach (var publish in new Func<ValueTask>[] { () => mediator.Publish(new Boom()), () => mediator.Publish(new ParallelBoom()) })
                {
                    try
                    {
                        await publish();
                        results.Add("no exception");
                    }
                    catch (AggregateException exception)
                    {
                        var inner = new List<string>();
                        foreach (var failure in exception.InnerExceptions)
                        {
                            inner.Add(failure.GetType().Name + " " + failure.InnerException?.Message);
                        }

                        results.Add("publish " + string.Join("|", inner));
                    }
                }

                return [.. results];
            }

            /// <summary>
            ///     Two sends, two streams and two publishes in one scope, each with a constructor that throws: what each call did, with
            ///     "threw" for an exception thrown by the call itself (not by awaiting or enumerating its result).
            /// </summary>
            public static async Task<string[]> ConstructorFailures(IServiceProvider root)
            {
                await using var scope = root.CreateAsyncScope();
                var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
                var results = new List<string>();
                for (var i = 0; i < 2; i++)
                {
                    ValueTask<int> pending;
                    try
                    {
                        pending = mediator.Send(new Flaky.Query());
                    }
                    catch (InvalidOperationException exception)
                    {
                        results.Add("send threw " + exception.Message);
                        continue;
                    }

                    results.Add("send " + (await pending > 0 ? "ok" : "no stamp"));
                }

                for (var i = 0; i < 2; i++)
                {
                    IAsyncEnumerable<int> items;
                    try
                    {
                        items = mediator.Stream(new Trickle.Query());
                    }
                    catch (InvalidOperationException exception)
                    {
                        results.Add("stream threw " + exception.Message);
                        continue;
                    }

                    var stamps = await All(items);
                    results.Add("stream " + (stamps.Count == 1 && stamps[0] > 0 ? "ok" : "no stamp"));
                }

                foreach (var publish in new Func<ValueTask>[] { () => mediator.Publish(new Faulty()), () => mediator.Publish(new ParallelFaulty()) })
                {
                    for (var i = 0; i < 2; i++)
                    {
                        try
                        {
                            await publish();
                            results.Add("publish ok");
                        }
                        catch (AggregateException exception)
                        {
                            var inner = new List<string>();
                            foreach (var failure in exception.InnerExceptions)
                            {
                                inner.Add(failure.GetType().Name + " " + string.Join(" ", failure.Message.Split(' ')[..2]));
                            }

                            results.Add("publish " + string.Join("|", inner));
                        }
                    }
                }

                return [.. results];
            }

            public static int FlakyCreated => Flaky.Handler.Created;
            public static int TrickleCreated => Trickle.Handler.Created;
            public static int FaultyThrowsCreated => OnFaultyThrows.Created;
            public static int AwaitedThrowsCreated => OnAwaitedFaultyThrows.Created;
            public static int AwaitedLastCreated => OnAwaitedFaultyZLast.Created;

            /// <summary>Two sequential and two parallel publishes in one scope whose throwing handler follows one that awaits.</summary>
            public static async Task<string[]> AwaitedConstructorFailures(IServiceProvider root)
            {
                await using var scope = root.CreateAsyncScope();
                var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
                var results = new List<string>();
                foreach (var publish in new Func<ValueTask>[] { () => mediator.Publish(new AwaitedFaulty()), () => mediator.Publish(new ParallelAwaitedFaulty()) })
                {
                    for (var i = 0; i < 2; i++)
                    {
                        try
                        {
                            await publish();
                            results.Add("publish ok");
                        }
                        catch (AggregateException exception)
                        {
                            var inner = new List<string>();
                            foreach (var failure in exception.InnerExceptions)
                            {
                                inner.Add(failure.GetType().Name + " " + string.Join(" ", failure.Message.Split(' ')[..2]));
                            }

                            results.Add("publish " + string.Join("|", inner));
                        }
                    }
                }

                return [.. results];
            }

            /// <summary>Per scope: each tagged notification published twice; returns what each publish's handler saw.</summary>
            public static async Task<string[]> Tagged(IServiceProvider root)
            {
                await using var scope = root.CreateAsyncScope();
                var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
                var a = new ConcurrentQueue<string>();
                var b = new ConcurrentQueue<string>();
                await mediator.Publish(new TaggedA(a));
                await mediator.Publish(new TaggedB(b));
                await mediator.Publish(new TaggedA(a));
                await mediator.Publish(new TaggedB(b));
                return [.. a, .. b];
            }

            public static int TaggedCreated => OnAnyTagged.Created;

            public static async Task<int> SendTick(IServiceProvider root)
            {
                await using var scope = root.CreateAsyncScope();
                return await scope.ServiceProvider.GetRequiredService<IMediator>().Send(new Tick.Query());
            }

            private static async Task<List<int>> All(IAsyncEnumerable<int> items)
            {
                var all = new List<int>();
                await foreach (var item in items)
                {
                    all.Add(item);
                }

                return all;
            }
        }
        """;

    [Test]
    public async Task Instance_Handlers_Are_Built_Once_Per_Scope_And_Pipeline_And_Share_The_Contexts_Services(CancellationToken cancellationToken)
    {
        var result = await HostBuilder.AddSources(Usings + Source).Build().GenerateAsync(cancellationToken);
        result.AssertCompilationWasSuccessful();
        var host = result.Assembly!;

        // Owner decision 73: the contexts construct the handlers (no static entry), and a parameterless one is read from its holder (78).
        var mediatorSource = TestSources.HostSource(result, Analyzers.Hosts.HostEmitter.MediatorHintName);
        await Assert.That(mediatorSource).Contains("Handler = new global::Sample.Fetch.Handler(Service0);");
        await Assert.That(mediatorSource).Contains("new global::Sample.Count.Handler(");
        await Assert.That(mediatorSource).Contains("new global::Sample.OnSeenA(");
        await Assert.That(mediatorSource).DoesNotContain("__keryx_InvokeAsync");
        await Assert.That(mediatorSource).Contains("public static readonly global::Sample.Version.Handler Instance = new global::Sample.Version.Handler();");
        await Assert.That(mediatorSource).Contains("public static readonly global::Sample.OnSeenShared Instance = new global::Sample.OnSeenShared();");
        await Assert.That(TestSources.HostSource(result, Analyzers.Hosts.HostEmitter.ServiceCollectionExtensionsHintName)).DoesNotContain("Fetch");

        var stampType = host.GetType("Sample.Stamp", throwOnError: true)!;
        await using var provider = BuildProvider(host, services => services.AddTransient(stampType));
        var scenarios = host.GetType("Sample.Scenarios", throwOnError: true)!;
        var scopes = new List<string[]>();
        for (var i = 0; i < 2; i++)
        {
            scopes.Add(await (Task<string[]>)scenarios.GetMethod("Scope")!.Invoke(null, [provider])!);
        }

        foreach (var seen in scopes)
        {
            // One Fetch.Handler per scope, through every mediator of the scope: the same instance and the Stamp it was built with.
            await Assert.That(seen[1]).IsEqualTo(seen[0]);
            await Assert.That(seen[2]).IsEqualTo(seen[0]);
            // One stream handler per scope, built with its own Stamp (its own pipeline).
            var streamStamp = seen[4];
            await Assert.That(seen[3]).IsEqualTo(streamStamp + "," + streamStamp);
            await Assert.That(streamStamp).IsNotEqualTo(seen[0].Split(':')[1]);
            // The shared Version.Handler is constructed once per process.
            await Assert.That(seen[5]).IsEqualTo("1");
            await Assert.That(seen[6]).StartsWith("base");
            // A transient both notification handlers take is one instance per publish context (owner decision 43), and so are the handlers:
            // both publishes of the scope see the same Stamp, and the shared handler runs in handler order.
            var published = seen[7].Split(',');
            await Assert.That(published.Length).IsEqualTo(6);
            await Assert.That(published[0][1..]).IsEqualTo(published[1][1..]);
            await Assert.That(published[2]).IsEqualTo("shared");
            await Assert.That(published[3..]).IsEquivalentTo(published[..3], TUnit.Assertions.Enums.CollectionOrdering.Matching);
        }

        await Assert.That(scopes[1][0]).IsNotEqualTo(scopes[0][0]);
        await Assert.That(scopes[1][7]).IsNotEqualTo(scopes[0][7]);
        await Assert.That(Property<int>(scenarios, "FetchCreated")).IsEqualTo(2);
        await Assert.That(Property<int>(scenarios, "VersionCreated")).IsEqualTo(1);
        await Assert.That(Property<int>(scenarios, "SeenSharedCreated")).IsEqualTo(1);

        // Owner decision 43: the behavior and the handler of a request pipeline share the context's transient Stamp.
        var behaviorStamps = Property<string[]>(scenarios, "Lines").Where(static l => l.StartsWith("behavior ", StringComparison.Ordinal)).Select(static l => l["behavior ".Length..]).ToArray();
        await Assert.That(behaviorStamps.Distinct()).IsEquivalentTo(scopes.Select(static s => s[0].Split(':')[1]).ToArray());

        // Unit tests construct the class with a fake and call InvokeAsync.
        var fake = Activator.CreateInstance(stampType)!;
        await Assert.That(Call<string>(host, "Sample.UnitTests", "FetchWith", fake)).EndsWith(":" + stampType.GetProperty("Id")!.GetValue(fake));
    }

    [Test]
    public async Task A_Throwing_Shared_Constructor_Fails_Only_Its_Own_Handler(CancellationToken cancellationToken)
    {
        // OQ-97 (owner decision 76): the shared instance's holder is not beforefieldinit, so its constructor runs at the first read of the
        // instance, inside the handler's call: a request fails with the runtime's TypeInitializationException on every call, and a publish
        // collects it as that handler's failure, under either strategy, while every other handler runs.
        var result = await HostBuilder.AddSources(Usings + Source).Build().GenerateAsync(cancellationToken);
        result.AssertCompilationWasSuccessful();
        var host = result.Assembly!;
        await using var provider = BuildProvider(host, services => services.AddTransient(host.GetType("Sample.Stamp", throwOnError: true)!));
        var scenarios = host.GetType("Sample.Scenarios", throwOnError: true)!;

        var failures = await (Task<string[]>)scenarios.GetMethod("Failures")!.Invoke(null, [provider])!;

        await Assert.That(failures)
                    .IsEquivalentTo(
                         [
                             "send request handler constructor",
                             "send request handler constructor",
                             "publish TypeInitializationException notification handler constructor",
                             "publish TypeInitializationException notification handler constructor",
                         ],
                         TUnit.Assertions.Enums.CollectionOrdering.Matching
                     );
        await Assert.That(Property<string[]>(scenarios, "Lines")).IsEquivalentTo(["first", "last", "parallel"], TUnit.Assertions.Enums.CollectionOrdering.Matching);
    }

    [Test]
    public async Task A_Throwing_Constructor_Fails_The_Call_And_The_Next_Call_Retries(CancellationToken cancellationToken)
    {
        // ADR, Instance handler classes, Failures (owner decision 76): a request or stream handler's throwing constructor propagates from
        // Send or Stream itself, unwrapped and before any behavior runs; the context is not stored, so the next call in the same scope
        // builds it again. A publish context builds its instance handlers lazily, inside each handler's slot of the publish strategy, so a
        // throwing per-scope notification handler constructor is that handler's failure: the publish throws an AggregateException with it
        // alone, sequential and parallel alike, every other handler runs, and the next publish tries to build it again.
        var result = await HostBuilder.AddSources(Usings + Source).Build().GenerateAsync(cancellationToken);
        result.AssertCompilationWasSuccessful();
        var host = result.Assembly!;
        await using var provider = BuildProvider(host, services => services.AddTransient(host.GetType("Sample.Stamp", throwOnError: true)!));
        var scenarios = host.GetType("Sample.Scenarios", throwOnError: true)!;

        var calls = await (Task<string[]>)scenarios.GetMethod("ConstructorFailures")!.Invoke(null, [provider])!;

        await Assert.That(calls)
                    .IsEquivalentTo(
                         [
                             "send threw request constructor",
                             "send ok",
                             "stream threw stream constructor",
                             "stream ok",
                             "publish InvalidOperationException notification constructor",
                             "publish InvalidOperationException notification constructor",
                             "publish InvalidOperationException notification constructor",
                             "publish InvalidOperationException notification constructor",
                         ],
                         TUnit.Assertions.Enums.CollectionOrdering.Matching
                     );
        await Assert.That(Property<int>(scenarios, "FlakyCreated")).IsEqualTo(2);
        await Assert.That(Property<int>(scenarios, "TrickleCreated")).IsEqualTo(2);
        await Assert.That(Property<int>(scenarios, "FaultyThrowsCreated")).IsEqualTo(4);
        // The behavior ran for the successful send only, and the handlers before and after the throwing one ran in every publish.
        await Assert.That(Property<string[]>(scenarios, "Lines"))
                    .IsEquivalentTo(
                         [
                             "flaky behavior",
                             "faulty ran Faulty",
                             "faulty last Faulty",
                             "faulty ran Faulty",
                             "faulty last Faulty",
                             "faulty ran ParallelFaulty",
                             "faulty last ParallelFaulty",
                             "faulty ran ParallelFaulty",
                             "faulty last ParallelFaulty",
                         ],
                         TUnit.Assertions.Enums.CollectionOrdering.Matching
                     );
    }

    [Test]
    public async Task A_Throwing_Constructor_After_An_Awaiting_Handler_Is_That_Handlers_Failure(CancellationToken cancellationToken)
    {
        // Owner decision 76 under every strategy, also off the synchronous path: the first handler awaits, so the sequential strategy hands
        // over to its asynchronous path and builds the throwing handler there, and the parallel one builds it while the first is pending.
        // Each publish's AggregateException holds that constructor's exception alone, the handlers before and after it run, the next publish
        // tries again, and the handler after it, built once on first use in the asynchronous path, is reused by the next publish (one per
        // publish context in the scope).
        var result = await HostBuilder.AddSources(Usings + Source).Build().GenerateAsync(cancellationToken);
        result.AssertCompilationWasSuccessful();
        var host = result.Assembly!;
        await using var provider = BuildProvider(host, services => services.AddTransient(host.GetType("Sample.Stamp", throwOnError: true)!));
        var scenarios = host.GetType("Sample.Scenarios", throwOnError: true)!;

        var calls = await (Task<string[]>)scenarios.GetMethod("AwaitedConstructorFailures")!.Invoke(null, [provider])!;

        await Assert.That(calls).IsEquivalentTo(Enumerable.Repeat("publish InvalidOperationException awaited constructor", 4));
        await Assert.That(Property<int>(scenarios, "AwaitedThrowsCreated")).IsEqualTo(4);
        await Assert.That(Property<int>(scenarios, "AwaitedLastCreated")).IsEqualTo(2);
        await Assert.That(Property<string[]>(scenarios, "Lines"))
                    .IsEquivalentTo(
                    [
                        "awaited ran AwaitedFaulty",
                        "awaited last AwaitedFaulty",
                        "awaited ran AwaitedFaulty",
                        "awaited last AwaitedFaulty",
                        "awaited ran ParallelAwaitedFaulty",
                        "awaited last ParallelAwaitedFaulty",
                        "awaited ran ParallelAwaitedFaulty",
                        "awaited last ParallelAwaitedFaulty",
                    ]
                    );
    }

    [Test]
    public async Task A_Polymorphic_Instance_Handler_Is_Built_Once_Per_Scope_And_Publish_Context(CancellationToken cancellationToken)
    {
        // ADR, Instance handler classes, Lifetime: a polymorphic notification handler gets one instance per publish context that runs it,
        // built with that context's own services, and reused by every publish of that notification type in the scope.
        var result = await HostBuilder.AddSources(Usings + Source).Build().GenerateAsync(cancellationToken);
        result.AssertCompilationWasSuccessful();
        var host = result.Assembly!;
        await using var provider = BuildProvider(host, services => services.AddTransient(host.GetType("Sample.Stamp", throwOnError: true)!));
        var scenarios = host.GetType("Sample.Scenarios", throwOnError: true)!;

        var scopes = new List<string[]>();
        for (var i = 0; i < 2; i++)
        {
            scopes.Add(await (Task<string[]>)scenarios.GetMethod("Tagged")!.Invoke(null, [provider])!);
        }

        foreach (var seen in scopes)
        {
            // [A first, A second, B first, B second]: one instance per type, two instances (and two Stamps) per scope.
            await Assert.That(seen.Length).IsEqualTo(4);
            await Assert.That(seen[1]).IsEqualTo(seen[0]);
            await Assert.That(seen[3]).IsEqualTo(seen[2]);
            await Assert.That(seen[2].Split(':')[0]).IsNotEqualTo(seen[0].Split(':')[0]);
            await Assert.That(seen[2].Split(':')[1]).IsNotEqualTo(seen[0].Split(':')[1]);
        }

        await Assert.That(scopes.SelectMany(static s => s).Distinct().Count()).IsEqualTo(4);
        await Assert.That(Property<int>(scenarios, "TaggedCreated")).IsEqualTo(4);
    }

    [Test]
    public async Task A_Host_Calls_An_Internal_Constructor_Over_An_Internal_Service(CancellationToken cancellationToken)
    {
        // Owner decision 74: in a host the constructor may be internal, and take an internal service; the handler stays out of the
        // manifest (OQ-103), and the host composes it all the same.
        var result = await HostBuilder.AddSources(Usings + Source).Build().GenerateAsync(cancellationToken);
        result.AssertCompilationWasSuccessful();
        var host = result.Assembly!;
        await Assert.That(TestSources.HostSource(result, Analyzers.Hosts.HostEmitter.MediatorHintName)).Contains("new global::Sample.Tick.Handler(");
        await Assert.That(host.GetType("Sample.Tick+Handler", throwOnError: true)!.GetCustomAttribute<Keryx.Internal.KeryxHandlerAttribute>()).IsNull();

        await using var provider = BuildProvider(host, services => services.AddTransient(host.GetType("Sample.Clock", throwOnError: true)!));
        var scenarios = host.GetType("Sample.Scenarios", throwOnError: true)!;

        await Assert.That(await (Task<int>)scenarios.GetMethod("SendTick")!.Invoke(null, [provider])!).IsEqualTo(42);
    }

    /// <summary>A library with instance handler classes: a request, a stream request, a notification and a parameterless one.</summary>
    private const string Library = """
        #nullable enable
        using System.Collections.Generic;
        using System.Runtime.CompilerServices;
        using System.Threading;
        using System.Threading.Tasks;
        using Keryx;

        namespace Lib;

        public sealed class Stamp
        {
            private static int _next;
            public int Id { get; } = Interlocked.Increment(ref _next);
        }

        public abstract class HandlerBase(Stamp stamp)
        {
            protected int StampId => stamp.Id;
        }

        public static partial class Fetch
        {
            public sealed record Query : IRequest<int>;

            public sealed partial class Handler(Stamp stamp) : HandlerBase(stamp)
            {
                private int Handle(Query request) => StampId;
            }
        }

        public static partial class Count
        {
            public sealed record Query : IRequest<IAsyncEnumerable<int>>;

            public sealed partial class Handler(Stamp stamp)
            {
                private async IAsyncEnumerable<int> Handle(Query request, [EnumeratorCancellation] CancellationToken cancellationToken)
                {
                    await Task.Yield();
                    yield return stamp.Id;
                }
            }
        }

        public sealed record Fetched(System.Collections.Concurrent.ConcurrentQueue<int> Ids) : INotification;

        public sealed partial class RecordFetched(Stamp stamp)
        {
            private ValueTask Handle(Fetched notification)
            {
                notification.Ids.Enqueue(stamp.Id);
                return default;
            }
        }

        public static partial class Version
        {
            public sealed record Query : IRequest<int>;

            public sealed partial class Handler
            {
                private static int _created;

                public Handler() => Interlocked.Increment(ref _created);

                private int Handle(Query request) => _created;
            }
        }
        """;

    [Test]
    public async Task A_Host_Composes_Library_Instance_Handlers_Through_The_Manifest(CancellationToken cancellationToken)
    {
        // OQ-99: a referenced class that is not a static invoker and has no Keryx [GeneratedCode] on its constructor or itself is an
        // instance handler class: constructed once per scope and pipeline like any referenced handler, or shared when its constructor has
        // no parameters (owner decision 78). Its base class is in the library (owner decision 80).
        var library = await CompileLibraryAsync("Lib", Library, cancellationToken);
        var lib = library.Assembly!;
        var fetchHandler = lib.GetType("Lib.Fetch+Handler", throwOnError: true)!;
        var attribute = fetchHandler.GetCustomAttribute<Keryx.Internal.KeryxHandlerAttribute>()!;
        await Assert.That(attribute).IsNotNull();
        await Assert.That(attribute.StaticInvoker).IsFalse();
        await Assert.That(lib.GetType("Lib.Version+Handler", throwOnError: true)!.GetCustomAttribute<Keryx.Internal.KeryxHandlerAttribute>()!.StaticInvoker).IsFalse();

        var hostResult = await HostBuilder.AddCompilationReferences(library).AddSources(Usings + "namespace Sample; public static class Marker { }").Build().GenerateAsync(cancellationToken);
        hostResult.AssertCompilationWasSuccessful();
        var host = hostResult.Assembly!;
        var mediatorSource = TestSources.HostSource(hostResult, Analyzers.Hosts.HostEmitter.MediatorHintName);
        await Assert.That(mediatorSource).Contains("[return: global::System.Runtime.CompilerServices.UnsafeAccessorType(\"Lib.Fetch+Handler, Lib\")]");
        await Assert.That(mediatorSource).Contains("[return: global::System.Runtime.CompilerServices.UnsafeAccessorType(\"Lib.Count+Handler, Lib\")]");
        await Assert.That(mediatorSource).Contains("[return: global::System.Runtime.CompilerServices.UnsafeAccessorType(\"Lib.RecordFetched, Lib\")]");
        await Assert.That(mediatorSource).Contains("[return: global::System.Runtime.CompilerServices.UnsafeAccessorType(\"Lib.Version+Handler, Lib\")]");
        await Assert.That(mediatorSource).Matches(@"public static readonly object Instance = __HandlerAccess\d+\.Create\(\);");

        var stampType = lib.GetType("Lib.Stamp", throwOnError: true)!;
        await using var provider = BuildProvider(host, services => services.AddTransient(stampType));
        var scopes = new List<int[]>();
        for (var i = 0; i < 2; i++)
        {
            await using var scope = provider.CreateAsyncScope();
            var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
            var fetched = new System.Collections.Concurrent.ConcurrentQueue<int>();
            await mediator.Publish((INotification)Create(lib, "Lib.Fetched", fetched), cancellationToken);
            await mediator.Publish((INotification)Create(lib, "Lib.Fetched", fetched), cancellationToken);
            int[] ids =
            [
                await mediator.Send((IRequest<int>)Create(lib, "Lib.Fetch+Query"), cancellationToken),
                await mediator.Send((IRequest<int>)Create(lib, "Lib.Fetch+Query"), cancellationToken),
                await Single(mediator.Stream((IRequest<IAsyncEnumerable<int>>)Create(lib, "Lib.Count+Query"), cancellationToken)),
                await Single(mediator.Stream((IRequest<IAsyncEnumerable<int>>)Create(lib, "Lib.Count+Query"), cancellationToken)),
                .. fetched,
                await mediator.Send((IRequest<int>)Create(lib, "Lib.Version+Query"), cancellationToken),
            ];
            for (var pair = 0; pair < 6; pair += 2)
            {
                await Assert.That(ids[pair + 1]).IsEqualTo(ids[pair]).Because($"pipeline {pair / 2} builds its handler once per scope");
            }

            await Assert.That(ids[6]).IsEqualTo(1).Because("the parameterless handler is shared by the process");
            scopes.Add([ids[0], ids[2], ids[4]]);
        }

        await Assert.That(scopes.SelectMany(static ids => ids).Distinct().Count()).IsEqualTo(6);

        static async Task<int> Single(IAsyncEnumerable<int> items)
        {
            var all = new List<int>();
            await foreach (var item in items)
            {
                all.Add(item);
            }

            return all.Single();
        }
    }

    private static T Property<T>(Type type, string name) => (T)type.GetProperty(name, BindingFlags.Public | BindingFlags.Static)!.GetValue(null)!;
}
