using System.Reflection;
using Microsoft.Extensions.DependencyInjection;

namespace Keryx.Tests.Hosts;

/// <summary>
///     Disposable instance handler classes (owner decision 79; ADR 0001, Instance handler classes, Disposal; open-questions OQ-94 and OQ-95):
///     a host that composes one has a transient handler disposer, which the pipeline context that builds such a handler resolves after the
///     handler's services and hands the instance, so the container disposes every disposable handler the scope's contexts built (race losers
///     included) before the services they were given, in reverse order of resolution, synchronously or asynchronously as the scope is
///     disposed; a handler that implements only <c>IAsyncDisposable</c> in a synchronously disposed scope fails that disposal as Microsoft's
///     container does; a failing disposal is handled as the container handles any service's; a disposable handler without constructor parameters is built per
///     scope; a handler built after the scope ended is not built (the container throws <c>ObjectDisposedException</c>); the scope state is
///     never disposable; and a library's disposable instance handler is disposed by the host that composes it.
/// </summary>
[Timeout(ModuleInitializer.TestTimeout)]
public class InstanceHandlerDisposalTests : HostTest
{
    private const string Source = """
        namespace Sample;

        using System.Collections.Concurrent;
        using System.Runtime.CompilerServices;

        public sealed class Stamp
        {
            private static int _next;
            public int Id { get; } = Interlocked.Increment(ref _next);
        }

        public static class Events
        {
            public static readonly ConcurrentQueue<string> Lines = new();
        }

        /// <summary>Holds two first uses of a pipeline in their constructors until both have started, so both build a handler.</summary>
        public static class Gate
        {
            private static int _expected;
            private static int _arrived;

            public static void Expect(int count)
            {
                Volatile.Write(ref _arrived, 0);
                Volatile.Write(ref _expected, count);
            }

            public static void Arrive()
            {
                var expected = Volatile.Read(ref _expected);
                if (expected > 0)
                {
                    Interlocked.Increment(ref _arrived);
                    SpinWait.SpinUntil(() => Volatile.Read(ref _arrived) >= expected, TimeSpan.FromSeconds(10));
                }
            }
        }

        public static partial class Open
        {
            public sealed record Query : IRequest<int>;

            public sealed partial class Handler(Stamp stamp) : IDisposable
            {
                public void Dispose() => Events.Lines.Enqueue("dispose Open");

                private int Handle(Query request) => stamp.Id;
            }
        }

        public static partial class OpenAsync
        {
            public sealed record Query : IRequest<int>;

            public sealed partial class Handler(Stamp stamp) : IAsyncDisposable
            {
                public async ValueTask DisposeAsync()
                {
                    await Task.Yield();
                    Events.Lines.Enqueue("dispose async OpenAsync");
                }

                private int Handle(Query request) => stamp.Id;
            }
        }

        public static partial class OpenBoth
        {
            public sealed record Query : IRequest<int>;

            public sealed partial class Handler(Stamp stamp) : IDisposable, IAsyncDisposable
            {
                public void Dispose() => Events.Lines.Enqueue("dispose OpenBoth");

                public ValueTask DisposeAsync()
                {
                    Events.Lines.Enqueue("dispose async OpenBoth");
                    return default;
                }

                private int Handle(Query request) => stamp.Id;
            }
        }

        /// <summary>A disposable handler without constructor parameters: built per scope, not shared (OQ-94).</summary>
        public static partial class Quiet
        {
            public sealed record Query : IRequest<int>;

            public sealed partial class Handler : IDisposable
            {
                private static int _created;
                private readonly int _id = Interlocked.Increment(ref _created);

                public static int Created => _created;

                public void Dispose() => Events.Lines.Enqueue("dispose Quiet");

                private int Handle(Query request) => _id;
            }
        }

        public static partial class Count
        {
            public sealed record Query : IRequest<IAsyncEnumerable<int>>;

            public sealed partial class Handler(Stamp stamp) : IDisposable
            {
                public void Dispose() => Events.Lines.Enqueue("dispose Count");

                private async IAsyncEnumerable<int> Handle(Query request, [EnumeratorCancellation] CancellationToken cancellationToken)
                {
                    await Task.Yield();
                    yield return stamp.Id;
                }
            }
        }

        public sealed record Opened : INotification;

        public sealed partial class OnOpened(Stamp stamp) : IDisposable
        {
            public void Dispose() => Events.Lines.Enqueue("dispose OnOpened");

            private ValueTask Handle(Opened notification) => stamp is null ? default : default;
        }

        public sealed partial class OnOpenedPlain(Stamp stamp)
        {
            private ValueTask Handle(Opened notification) => stamp is null ? default : default;
        }

        /// <summary>Never published: its context is never built, so its handler is never disposed.</summary>
        public sealed record Unused : INotification;

        public sealed partial class OnUnused(Stamp stamp) : IDisposable
        {
            public void Dispose() => Events.Lines.Enqueue("dispose OnUnused");

            private ValueTask Handle(Unused notification) => stamp is null ? default : default;
        }

        public static partial class First
        {
            public sealed record Query : IRequest<int>;

            public sealed partial class Handler(Stamp stamp) : IDisposable
            {
                public void Dispose()
                {
                    Events.Lines.Enqueue("dispose First");
                    throw new InvalidOperationException("first");
                }

                private int Handle(Query request) => stamp.Id;
            }
        }

        public static partial class Second
        {
            public sealed record Query : IRequest<int>;

            public sealed partial class Handler(Stamp stamp) : IDisposable
            {
                public void Dispose()
                {
                    Events.Lines.Enqueue("dispose Second");
                    throw new InvalidOperationException("second");
                }

                private int Handle(Query request) => stamp.Id;
            }
        }

        /// <summary>First's, Second's and Open's handlers' disposal as plain services (<see cref="Scenarios.ThrowingDisposals" />).</summary>
        public sealed class FailFirst : IDisposable
        {
            public void Dispose()
            {
                Events.Lines.Enqueue("dispose First");
                throw new InvalidOperationException("first");
            }
        }

        public sealed class FailSecond : IDisposable
        {
            public void Dispose()
            {
                Events.Lines.Enqueue("dispose Second");
                throw new InvalidOperationException("second");
            }
        }

        public sealed class OpenService : IDisposable
        {
            public void Dispose() => Events.Lines.Enqueue("dispose Open");
        }

        public static partial class Race
        {
            public sealed record Query : IRequest<int>;

            public sealed partial class Handler : IDisposable
            {
                private static int _created;
                private readonly int _id;

                public Handler(Stamp stamp)
                {
                    _id = Interlocked.Increment(ref _created) * 1000 + stamp.Id * 0;
                    Gate.Arrive();
                }

                public static int Created => _created;

                public void Dispose() => Events.Lines.Enqueue("dispose Race " + _id);

                private int Handle(Query request) => _id;
            }
        }

        public sealed record Raced(ConcurrentQueue<int> Ran) : INotification;

        public sealed partial class OnRaced : IDisposable
        {
            private static int _created;
            private readonly int _id;

            public OnRaced()
            {
                _id = Interlocked.Increment(ref _created);
                Gate.Arrive();
            }

            public static int Created => _created;

            public void Dispose() => Events.Lines.Enqueue("dispose OnRaced " + _id);

            private ValueTask Handle(Raced notification)
            {
                notification.Ran.Enqueue(_id);
                return default;
            }
        }

        [PublishStrategy(PublishStrategy.Parallel)]
        public sealed record Fanned : INotification;

        public sealed partial class OnFanned(Stamp stamp) : IDisposable
        {
            public void Dispose() => Events.Lines.Enqueue("dispose OnFanned");

            private ValueTask Handle(Fanned notification) => stamp is null ? default : default;
        }

        public sealed partial class OnFannedPlain(Stamp stamp)
        {
            private ValueTask Handle(Fanned notification) => stamp is null ? default : default;
        }

        /// <summary>A polymorphic disposable handler of two notifications: one instance per publish context, each disposed.</summary>
        public interface ITagged : INotification { }

        public sealed record TaggedA : ITagged;

        public sealed record TaggedB : ITagged;

        public sealed partial class OnTagged(Stamp stamp) : IDisposable
        {
            public void Dispose() => Events.Lines.Enqueue("dispose OnTagged");

            private ValueTask Handle(ITagged notification) => stamp is null ? default : default;
        }

        /// <summary>Scoped disposable services that handlers take: the container disposes each handler before them.</summary>
        public sealed class Conn : IDisposable
        {
            public bool IsDisposed { get; private set; }

            public void Dispose()
            {
                IsDisposed = true;
                Events.Lines.Enqueue("dispose Conn");
            }
        }

        public sealed class Conn2 : IDisposable
        {
            public bool IsDisposed { get; private set; }

            public void Dispose()
            {
                IsDisposed = true;
                Events.Lines.Enqueue("dispose Conn2");
            }
        }

        public static partial class Get
        {
            public sealed record Query : IRequest<int>;

            public sealed partial class Handler(Conn conn) : IDisposable
            {
                public void Dispose() => Events.Lines.Enqueue("dispose Get, conn " + (conn.IsDisposed ? "disposed" : "open"));

                private int Handle(Query request) => 1;
            }
        }

        public static partial class Put
        {
            public sealed record Query : IRequest<int>;

            public sealed partial class Handler(Conn2 conn) : IDisposable
            {
                public void Dispose() => Events.Lines.Enqueue("dispose Put, conn " + (conn.IsDisposed ? "disposed" : "open"));

                private int Handle(Query request) => 2;
            }
        }

        public sealed record Got : INotification;

        public sealed partial class OnGot(Conn conn) : IDisposable
        {
            public void Dispose() => Events.Lines.Enqueue("dispose OnGot, conn " + (conn.IsDisposed ? "disposed" : "open"));

            private ValueTask Handle(Got notification) => default;
        }

        /// <summary>A notification whose disposable handler's constructor throws while <see cref="OnLate.Fail" /> is set.</summary>
        public sealed record Late : INotification;

        public sealed partial class OnLate : IDisposable
        {
            private static int _created;

            public OnLate()
            {
                Interlocked.Increment(ref _created);
                if (Fail)
                {
                    throw new InvalidOperationException("late");
                }
            }

            public static bool Fail { get; set; }
            public static int Created => _created;

            public void Dispose() => Events.Lines.Enqueue("dispose OnLate");

            private ValueTask Handle(Late notification) => default;
        }

        public static class Scenarios
        {
            public static string[] Lines => [.. Events.Lines];
            public static int QuietCreated => Quiet.Handler.Created;
            public static int RaceCreated => Race.Handler.Created;
            public static int RacedCreated => OnRaced.Created;
            public static int LateCreated => OnLate.Created;

            public static void Clear() => Events.Lines.Clear();

            /// <summary>Every pipeline with a disposable handler once (Opened twice), in a scope disposed with Dispose.</summary>
            public static async Task SyncScope(IServiceProvider root)
            {
                using var scope = root.CreateScope();
                await Use(scope.ServiceProvider.GetRequiredService<IMediator>());
            }

            /// <summary>The same, and OpenAsync's handler, in a scope disposed with DisposeAsync.</summary>
            public static async Task AsyncScope(IServiceProvider root)
            {
                await using var scope = root.CreateAsyncScope();
                var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
                await Use(mediator);
                await mediator.Send(new OpenAsync.Query());
            }

            /// <summary>OpenAsync's handler, which implements only IAsyncDisposable, and Open's, in a scope disposed with Dispose.</summary>
            public static async Task<string> SyncScopeWithAnAsyncOnlyHandler(IServiceProvider root)
            {
                try
                {
                    using var scope = root.CreateScope();
                    var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
                    await mediator.Send(new OpenAsync.Query());
                    await mediator.Send(new Open.Query());
                }
                catch (Exception exception)
                {
                    return exception.GetType().Name + ": " + exception.Message;
                }

                return "no exception";
            }

            /// <summary>
            ///     First's handler (and Second's, with both), whose Dispose throws, then Open's; or, with <paramref name="services" />, the
            ///     same as plain transient services resolved from the scope in the same order, to compare with what the container does.
            /// </summary>
            public static async Task<string> ThrowingDisposals(IServiceProvider root, bool both, bool asynchronously, bool services)
            {
                try
                {
                    var scope = root.CreateAsyncScope();
                    try
                    {
                        if (services)
                        {
                            scope.ServiceProvider.GetRequiredService<FailFirst>();
                            if (both)
                            {
                                scope.ServiceProvider.GetRequiredService<FailSecond>();
                            }

                            scope.ServiceProvider.GetRequiredService<OpenService>();
                        }
                        else
                        {
                            var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
                            await mediator.Send(new First.Query());
                            if (both)
                            {
                                await mediator.Send(new Second.Query());
                            }

                            await mediator.Send(new Open.Query());
                        }
                    }
                    finally
                    {
                        if (asynchronously)
                        {
                            await scope.DisposeAsync();
                        }
                        else
                        {
                            ((IDisposable)scope).Dispose();
                        }
                    }
                }
                catch (AggregateException exception)
                {
                    var messages = new List<string>();
                    foreach (var inner in exception.InnerExceptions)
                    {
                        messages.Add(inner.Message);
                    }

                    return "AggregateException: " + string.Join(", ", messages);
                }
                catch (Exception exception)
                {
                    return exception.GetType().Name + ": " + exception.Message;
                }

                return "no exception";
            }

            /// <summary>
            ///     Two first uses of Race's pipeline at once in one scope, then two of Raced's publish at once in the same scope: the results the
            ///     sends returned and the ids of the handler instances the publishes ran.
            /// </summary>
            public static async Task<int[]> Races(IServiceProvider root)
            {
                await using var scope = root.CreateAsyncScope();
                var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
                Gate.Expect(2);
                var sends = await Task.WhenAll(Task.Run(() => mediator.Send(new Race.Query()).AsTask()), Task.Run(() => mediator.Send(new Race.Query()).AsTask()));
                Gate.Expect(2);
                var ran = new ConcurrentQueue<int>();
                await Task.WhenAll(Task.Run(() => mediator.Publish(new Raced(ran)).AsTask()), Task.Run(() => mediator.Publish(new Raced(ran)).AsTask()));
                Gate.Expect(0);
                return [.. sends, .. ran];
            }

            /// <summary>Get's and Put's handlers and OnGot, which take scoped disposable services, in a scope disposed with Dispose.</summary>
            public static async Task Dependencies(IServiceProvider root)
            {
                using var scope = root.CreateScope();
                var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
                await mediator.Send(new Get.Query());
                await mediator.Send(new Put.Query());
                await mediator.Publish(new Got());
            }

            /// <summary>
            ///     A mediator kept past its scope: a send whose context is first built after the scope was disposed, and a publish whose handler
            ///     is first built then (its constructor threw in the scope's only earlier publish).
            /// </summary>
            public static async Task<string[]> AfterDisposal(IServiceProvider root)
            {
                var outcomes = new List<string>();
                IMediator mediator;
                using (var scope = root.CreateScope())
                {
                    mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
                    await mediator.Send(new Open.Query());
                    OnLate.Fail = true;
                    outcomes.Add(await Outcome(() => mediator.Publish(new Late()).AsTask()));
                    OnLate.Fail = false;
                }

                outcomes.Add(await Outcome(() => mediator.Send(new Quiet.Query()).AsTask()));
                outcomes.Add(await Outcome(() => mediator.Publish(new Late()).AsTask()));
                return [.. outcomes];
            }

            /// <summary>
            ///     The handler disposer by hand: one disposed synchronously, then asynchronously, then synchronously again, which disposes its
            ///     handler once; and one disposed before it is handed a handler, which disposes that handler at once and throws.
            /// </summary>
            public static string[] Disposer(Stamp stamp)
            {
                var disposer = new KeryxMediator.__KeryxHandlerDisposer();
                disposer.Set(new Open.Handler(stamp));
                disposer.Dispose();
                disposer.DisposeAsync().AsTask().GetAwaiter().GetResult();
                disposer.Dispose();
                var late = new KeryxMediator.__KeryxHandlerDisposer();
                late.Dispose();
                try
                {
                    late.Set(new OpenBoth.Handler(stamp));
                    return ["no exception"];
                }
                catch (ObjectDisposedException exception)
                {
                    return [exception.GetType().Name];
                }
            }

            private static async Task<string> Outcome(Func<Task> call)
            {
                try
                {
                    await call();
                    return "ok";
                }
                catch (AggregateException exception)
                {
                    var inner = new List<string>();
                    foreach (var failure in exception.InnerExceptions)
                    {
                        inner.Add(failure.GetType().Name);
                    }

                    return "AggregateException: " + string.Join(", ", inner);
                }
                catch (Exception exception)
                {
                    return exception.GetType().Name;
                }
            }

            private static async Task Use(IMediator mediator)
            {
                await mediator.Send(new Open.Query());
                await mediator.Send(new OpenBoth.Query());
                await mediator.Send(new Quiet.Query());
                await foreach (var _ in mediator.Stream(new Count.Query()))
                {
                }

                await mediator.Publish(new Opened());
                await mediator.Publish(new Opened());
                await mediator.Publish(new Fanned());
                await mediator.Publish(new TaggedA());
                await mediator.Publish(new TaggedB());
                await mediator.Publish(new TaggedA());
            }
        }
        """;

    private async Task<(Assembly Host, ServiceProvider Provider, Type Scenarios)> StartAsync(CancellationToken cancellationToken)
    {
        var host = await CompileHostAsync(Source, cancellationToken);
        var provider = BuildProvider(
            host,
            services =>
            {
                services.AddTransient(host.GetType("Sample.Stamp", throwOnError: true)!);
                services.AddScoped(host.GetType("Sample.Conn", throwOnError: true)!);
                services.AddScoped(host.GetType("Sample.Conn2", throwOnError: true)!);
                foreach (var name in (string[])["Sample.FailFirst", "Sample.FailSecond", "Sample.OpenService"])
                {
                    services.AddTransient(host.GetType(name, throwOnError: true)!);
                }
            }
        );
        return (host, provider, host.GetType("Sample.Scenarios", throwOnError: true)!);
    }

    [Test]
    public async Task A_Synchronously_Disposed_Scope_Disposes_Every_Disposable_Handler_It_Built(CancellationToken cancellationToken)
    {
        // In reverse order of first use, as the container disposes the disposers it resolved (requests, the stream, then the publishes, the
        // parallel one included); once per handler instance the scope built, however often it ran, so the polymorphic handler twice (one per
        // publish context); OpenBoth through Dispose; nothing for a pipeline the scope never used (OnUnused).
        var (_, provider, scenarios) = await StartAsync(cancellationToken);
        await using var _ = provider;

        for (var i = 0; i < 2; i++)
        {
            await (Task)scenarios.GetMethod("SyncScope")!.Invoke(null, [provider])!;
            await Assert.That(Property<string[]>(scenarios, "Lines"))
                        .IsEquivalentTo(
                             ["dispose OnTagged", "dispose OnTagged", "dispose OnFanned", "dispose OnOpened", "dispose Count", "dispose Quiet", "dispose OpenBoth", "dispose Open"],
                             TUnit.Assertions.Enums.CollectionOrdering.Matching
                         );
            scenarios.GetMethod("Clear")!.Invoke(null, []);
        }

        // Open question OQ-94: the disposable handler without constructor parameters is built per scope, not shared.
        await Assert.That(Property<int>(scenarios, "QuietCreated")).IsEqualTo(2);
    }

    [Test]
    public async Task An_Asynchronously_Disposed_Scope_Disposes_Asynchronously_Where_A_Handler_Can(CancellationToken cancellationToken)
    {
        // DisposeAsync awaits DisposeAsync() where a handler implements IAsyncDisposable (OpenBoth too), and calls Dispose() otherwise.
        var (_, provider, scenarios) = await StartAsync(cancellationToken);
        await using var _ = provider;

        await (Task)scenarios.GetMethod("AsyncScope")!.Invoke(null, [provider])!;

        await Assert.That(Property<string[]>(scenarios, "Lines"))
                    .IsEquivalentTo(
                         [
                             "dispose async OpenAsync",
                             "dispose OnTagged",
                             "dispose OnTagged",
                             "dispose OnFanned",
                             "dispose OnOpened",
                             "dispose Count",
                             "dispose Quiet",
                             "dispose async OpenBoth",
                             "dispose Open",
                         ],
                         TUnit.Assertions.Enums.CollectionOrdering.Matching
                     );
    }

    [Test]
    public async Task A_Handler_Is_Disposed_Before_The_Scoped_Services_It_Was_Given(CancellationToken cancellationToken)
    {
        // OQ-95: each context resolves its handler's disposer after the handler's services, so the container, which disposes in reverse
        // order of resolution, disposes every handler while what it was given is still open, also when a later context resolves services of
        // its own after an earlier context's disposer (Put's Conn2), and for a publish handler built on first use (OnGot).
        var (_, provider, scenarios) = await StartAsync(cancellationToken);
        await using var _ = provider;

        await (Task)scenarios.GetMethod("Dependencies")!.Invoke(null, [provider])!;

        await Assert.That(Property<string[]>(scenarios, "Lines"))
                    .IsEquivalentTo(
                         ["dispose OnGot, conn open", "dispose Put, conn open", "dispose Conn2", "dispose Get, conn open", "dispose Conn"],
                         TUnit.Assertions.Enums.CollectionOrdering.Matching
                     );
    }

    [Test]
    public async Task A_Synchronously_Disposed_Scope_Cannot_Dispose_A_Handler_That_Is_Only_Async_Disposable(CancellationToken cancellationToken)
    {
        // OQ-95: as Microsoft's container throws for a service that implements only IAsyncDisposable in a synchronously disposed scope. Open's
        // handler, resolved later, is disposed first; the container stops at the failure, as it does for any service.
        var (_, provider, scenarios) = await StartAsync(cancellationToken);
        await using var _ = provider;

        var outcome = await (Task<string>)scenarios.GetMethod("SyncScopeWithAnAsyncOnlyHandler")!.Invoke(null, [provider])!;

        await Assert.That(outcome).IsEqualTo("InvalidOperationException: 'Sample.OpenAsync+Handler' implements only IAsyncDisposable; dispose the scope with DisposeAsync.");
        await Assert.That(Property<string[]>(scenarios, "Lines")).IsEquivalentTo(["dispose Open"]);
    }

    [Test]
    [Arguments(false, false)]
    [Arguments(false, true)]
    [Arguments(true, false)]
    [Arguments(true, true)]
    public async Task A_Throwing_Handler_Disposal_Is_Handled_As_Any_Services(bool both, bool asynchronously, CancellationToken cancellationToken)
    {
        // OQ-95: each handler is disposed by its own disposer, which the container disposes like any service, so a handler's failing
        // disposal is handled exactly as the container handles a service's: the same exception and the same disposals as plain transient
        // services resolved in the same order (the container's own rules, which differ between its versions: whether it goes on disposing
        // after a failure and combines several into one AggregateException). In every version Open's handler, resolved last, is disposed
        // first, and the first failure is the last-resolved throwing handler's (Second's before First's).
        var (_, provider, scenarios) = await StartAsync(cancellationToken);
        await using var _ = provider;
        var method = scenarios.GetMethod("ThrowingDisposals")!;

        var control = await (Task<string>)method.Invoke(null, [provider, both, asynchronously, true])!;
        var controlLines = Property<string[]>(scenarios, "Lines");
        scenarios.GetMethod("Clear")!.Invoke(null, []);
        var outcome = await (Task<string>)method.Invoke(null, [provider, both, asynchronously, false])!;
        var lines = Property<string[]>(scenarios, "Lines");

        await Assert.That(outcome).IsEqualTo(control);
        await Assert.That(lines).IsEquivalentTo(controlLines, TUnit.Assertions.Enums.CollectionOrdering.Matching);
        await Assert.That(lines[..2]).IsEquivalentTo(["dispose Open", both ? "dispose Second" : "dispose First"], TUnit.Assertions.Enums.CollectionOrdering.Matching);
        await Assert.That(outcome).StartsWith(both ? "InvalidOperationException: second" : "InvalidOperationException: first").Or.StartsWith("AggregateException: second, first");
    }

    [Test]
    public async Task The_Handler_That_Loses_A_First_Use_Race_Is_Disposed_With_The_Scope(CancellationToken cancellationToken)
    {
        // Owner decision 81 and OQ-95: two first uses of a pipeline at once in one scope both build its context, so the request handler's
        // constructor runs twice; the context that loses the exchange is discarded and every call uses the winner's handler. Two publishes
        // at once both build the handler on first use; the losing one is discarded. Every instance has its own disposer, so the losers are
        // disposed with the scope too, the publish's two before the request's two (reverse order of resolution).
        var (_, provider, scenarios) = await StartAsync(cancellationToken);
        await using var _ = provider;

        var results = await (Task<int[]>)scenarios.GetMethod("Races")!.Invoke(null, [provider])!;

        await Assert.That(Property<int>(scenarios, "RaceCreated")).IsEqualTo(2);
        await Assert.That(Property<int>(scenarios, "RacedCreated")).IsEqualTo(2);
        await Assert.That(results.Length).IsEqualTo(4);
        await Assert.That(results[1]).IsEqualTo(results[0]).Because("both sends use the handler of the context that won");
        await Assert.That(results[3]).IsEqualTo(results[2]).Because("both publishes use the handler that won");
        var lines = Property<string[]>(scenarios, "Lines");
        await Assert.That(lines.Length).IsEqualTo(4);
        await Assert.That(lines[..2]).IsEquivalentTo(["dispose OnRaced 1", "dispose OnRaced 2"]);
        await Assert.That(lines[2..]).IsEquivalentTo(["dispose Race 1000", "dispose Race 2000"]);
    }

    [Test]
    public async Task A_Handler_First_Needed_After_Its_Scope_Ended_Is_Not_Built(CancellationToken cancellationToken)
    {
        // OQ-95: a mediator kept past its scope. A context first built then resolves its handler's disposer from the disposed scope, so the
        // container throws ObjectDisposedException before the handler is built (Quiet's); a publish context that already exists and builds
        // its handler then (OnLate's, whose constructor threw in the scope) fails that handler with it, collected like any handler failure.
        // Nothing built after the scope ended is left undisposed.
        var (_, provider, scenarios) = await StartAsync(cancellationToken);
        await using var _ = provider;

        var outcomes = await (Task<string[]>)scenarios.GetMethod("AfterDisposal")!.Invoke(null, [provider])!;

        await Assert.That(outcomes)
                    .IsEquivalentTo(
                         ["AggregateException: InvalidOperationException", "ObjectDisposedException", "AggregateException: ObjectDisposedException"],
                         TUnit.Assertions.Enums.CollectionOrdering.Matching
                     );
        await Assert.That(Property<int>(scenarios, "QuietCreated")).IsEqualTo(0);
        await Assert.That(Property<int>(scenarios, "LateCreated")).IsEqualTo(1);
        await Assert.That(Property<string[]>(scenarios, "Lines")).IsEquivalentTo(["dispose Open"]);
    }

    [Test]
    public async Task The_Handler_Disposer_Disposes_Once_And_Disposes_A_Late_Handler_At_Once(CancellationToken cancellationToken)
    {
        // OQ-95: the first disposal wins, synchronous or asynchronous; a handler handed to a disposer that was already disposed (the scope
        // ended while a context built it) is disposed at once, and Set throws ObjectDisposedException, as the container does for a service
        // resolved while its scope is disposed.
        var (host, provider, scenarios) = await StartAsync(cancellationToken);
        await using var _ = provider;

        var outcome = (string[])scenarios.GetMethod("Disposer")!.Invoke(null, [Create(host, "Sample.Stamp")])!;

        await Assert.That(outcome).IsEquivalentTo(["ObjectDisposedException"]);
        await Assert.That(Property<string[]>(scenarios, "Lines")).IsEquivalentTo(["dispose Open", "dispose OpenBoth"], TUnit.Assertions.Enums.CollectionOrdering.Matching);
    }

    [Test]
    public async Task The_Scope_State_Is_Never_Disposable(CancellationToken cancellationToken)
    {
        // Owner decision 79 and OQ-95: a host with disposable instance handlers has the transient handler disposer and the same scope state as
        // one without, so the container never tracks the state and a scope that builds no disposable handler pays nothing; a host without
        // them has no disposer at all (the existing host snapshots are unchanged).
        var withDisposable = await CompileHostAsync(Source, cancellationToken);
        var withoutResult = await HostBuilder.WithProjectName("PlainHost")
                                             .AddSources(
                                                  Usings
                                                + "namespace Sample; public sealed class Stamp { } public static partial class Fetch { public sealed record Query : IRequest<int>; public sealed partial class Handler(Stamp stamp) { private int Handle(Query request) => stamp is null ? 0 : 1; } }"
                                              )
                                             .Build()
                                             .GenerateAsync(cancellationToken);
        withoutResult.AssertCompilationWasSuccessful();
        var without = withoutResult.Assembly!;

        foreach (var host in (Assembly[])[withDisposable, without])
        {
            var stateType = host.GetType("Sample.KeryxMediator+__KeryxScopeState", throwOnError: true)!;
            await Assert.That(typeof(IDisposable).IsAssignableFrom(stateType)).IsFalse();
            await Assert.That(typeof(IAsyncDisposable).IsAssignableFrom(stateType)).IsFalse();
        }

        var disposer = withDisposable.GetType("Sample.KeryxMediator+__KeryxHandlerDisposer", throwOnError: true)!;
        await Assert.That(typeof(IDisposable).IsAssignableFrom(disposer) && typeof(IAsyncDisposable).IsAssignableFrom(disposer)).IsTrue();
        await Assert.That(without.GetType("Sample.KeryxMediator+__KeryxHandlerDisposer")).IsNull();
    }

    private const string Library = """
        #nullable enable
        using System;
        using System.Collections.Concurrent;
        using System.Threading;
        using System.Threading.Tasks;
        using Keryx;

        namespace Lib;

        public static class Events
        {
            public static readonly ConcurrentQueue<string> Lines = new();
        }

        public sealed class Stamp
        {
            private static int _next;
            public int Id { get; } = Interlocked.Increment(ref _next);
        }

        public static partial class Lease
        {
            public sealed record Query : IRequest<int>;

            public sealed partial class Handler(Stamp stamp) : IDisposable
            {
                public void Dispose() => Events.Lines.Enqueue("dispose Lease");

                private int Handle(Query request) => stamp.Id;
            }
        }

        public sealed record Leased : INotification;

        public sealed partial class OnLeased : IAsyncDisposable
        {
            public ValueTask DisposeAsync()
            {
                Events.Lines.Enqueue("dispose async OnLeased");
                return default;
            }

            private ValueTask Handle(Leased notification) => default;
        }
        """;

    [Test]
    public async Task A_Host_Disposes_A_Librarys_Disposable_Instance_Handlers(CancellationToken cancellationToken)
    {
        // OQ-99: a referenced instance handler class is recognized as one, and its disposability is read from the class as the host resolves
        // it, so the host disposes it with the scope (the notification's handler, used last, first); the parameterless disposable one is
        // built per scope (OQ-94).
        var library = await CompileLibraryAsync("Lib", Library, cancellationToken);
        var lib = library.Assembly!;
        var host = await CompileHostAsync("namespace Sample; public static class Marker { }", cancellationToken, library);
        await using var provider = BuildProvider(host, services => services.AddTransient(lib.GetType("Lib.Stamp", throwOnError: true)!));

        for (var i = 0; i < 2; i++)
        {
            await using var scope = provider.CreateAsyncScope();
            var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
            _ = await mediator.Send((IRequest<int>)Create(lib, "Lib.Lease+Query"), cancellationToken);
            await mediator.Publish((INotification)Create(lib, "Lib.Leased"), cancellationToken);
        }

        var lines = (System.Collections.Concurrent.ConcurrentQueue<string>)lib.GetType("Lib.Events", throwOnError: true)!.GetField("Lines")!.GetValue(null)!;
        await Assert.That(lines.ToArray())
                    .IsEquivalentTo(
                         ["dispose async OnLeased", "dispose Lease", "dispose async OnLeased", "dispose Lease"],
                         TUnit.Assertions.Enums.CollectionOrdering.Matching
                     );
    }

    private static T Property<T>(Type type, string name) => (T)type.GetProperty(name, BindingFlags.Public | BindingFlags.Static)!.GetValue(null)!;
}
