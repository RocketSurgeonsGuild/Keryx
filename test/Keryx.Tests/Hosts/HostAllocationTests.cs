using Keryx.Analyzers.Hosts;
using Microsoft.Extensions.DependencyInjection;

namespace Keryx.Tests.Hosts;

/// <summary>
///     The Performance contract for <c>Send</c> with synchronous handlers and no behaviors (ADR 0001, Performance contract): after one warm-up
///     call in the same scope, Keryx allocates 0 bytes per call on the typed overloads and, for class requests, on the generic entry point,
///     for value-type and reference-type responses. A struct request sent through <c>ISender</c> is boxed at the call site (KRX021); that box
///     is the caller's, and dispatching an already boxed struct allocates nothing.
/// </summary>
/// <remarks>
///     The measuring loops live in the compiled host (<c>Sample.Probe</c>), so no reflection runs inside the measured region. Each region
///     completes synchronously (<c>IsCompletedSuccessfully</c>, then <c>Result</c>) and is measured with
///     <c>GC.GetAllocatedBytesForCurrentThread</c>, several times, keeping the smallest: runtime caches shared with the rest of the process
///     (generic virtual method and cast caches) can grow on the measuring thread while other code fills them. For the same reason the class
///     runs alone (<c>[NotInParallel]</c> without a key: no other test runs at the same time). The probes that measure what a scope costs
///     use <see cref="ScopeWindows" /> instead (owner decision 51): windows of 1,000 scopes until two consecutive ones allocate the same
///     and no window before them allocated less, with a cap that fails with the last two windows' bytes and the smallest window's. They
///     return each scenario's window sequence, and the tests that compare scenarios put the compared sequences in their failure messages
///     (owner decision 56, OQ-85).
/// </remarks>
[Timeout(ModuleInitializer.TestTimeout)]
[NotInParallel]
public class HostAllocationTests : HostTest
{
    private const string Probe = """

        public static class Probe
        {
            public const int Iterations = 1_000;
            public const int Repeats = 5;

            public static global::System.Collections.Generic.Dictionary<string, long> Measure(IServiceProvider services)
            {
                var mediator = services.GetRequiredService<KeryxMediator>();
                ISender sender = mediator;

                var ping = new Ping();
                var add = new Add(1, 2);
                var echo = new Echo("echo");
                var count = new Count(1);
                var staticCount = new StaticCount(1);
                var tick = new Tick(1);
                var name = new Name(1);
                var touch = new Touch();
                var done = new Done();
                Base @case = new Case(1);
                IRequest<int> boxedTick = tick;
                IRequest<string> boxedName = name;
                var instanceEcho = new InstanceEcho("echo");
                var instanceCount = new InstanceCount(1);
                var sharedCount = new SharedCount(1);
                var instanceTick = new InstanceTick(1);
                var instanceTouch = new InstanceTouch();

                // Each delegate is created before its region, and each region starts with the first call in this scope.
                return new()
                {
                    ["typed class, reference response, static handler"] = Region(() => mediator.Send(ping)),
                    ["typed class, value response, static handler"] = Region(() => mediator.Send(add)),
                    ["typed class, reference response, injected handler"] = Region(() => mediator.Send(echo)),
                    ["typed class, value response, injected handler"] = Region(() => mediator.Send(count)),
                    ["typed class, value response, injected static container"] = Region(() => mediator.Send(staticCount)),
                    ["typed struct, value response, injected handler"] = Region(() => mediator.Send(tick)),
                    ["typed struct, reference response, static handler"] = Region(() => mediator.Send(name)),
                    ["typed IRequest, void handler"] = Region(() => mediator.Send(touch)),
                    ["typed IRequest, completed ValueTask handler"] = Region(() => mediator.Send(done)),
                    ["generic class, reference response, static handler"] = Region(() => sender.Send(ping)),
                    ["generic class, value response, static handler"] = Region(() => sender.Send(add)),
                    ["generic class, reference response, injected handler"] = Region(() => sender.Send(echo)),
                    ["generic class, value response, injected handler"] = Region(() => sender.Send(count)),
                    ["generic class, value response, injected static container"] = Region(() => sender.Send(staticCount)),
                    ["generic IRequest, void handler"] = Region(() => sender.Send(touch)),
                    ["generic IRequest, completed ValueTask handler"] = Region(() => sender.Send(done)),
                    ["typed sealed case of an abstract request base"] = Region(() => mediator.Send((Case)@case)),
                    ["generic sealed case of an abstract request base"] = Region(() => sender.Send(@case)),
                    ["generic on the mediator class, class request"] = Region(() => mediator.Send<string>(echo)),
                    ["generic struct, boxed by the caller beforehand, value response"] = Region(() => sender.Send(boxedTick)),
                    ["generic struct, boxed by the caller beforehand, reference response"] = Region(() => sender.Send(boxedName)),
                    ["typed class, reference response, instance handler"] = Region(() => mediator.Send(instanceEcho)),
                    ["typed class, value response, instance handler"] = Region(() => mediator.Send(instanceCount)),
                    ["typed class, value response, shared instance handler"] = Region(() => mediator.Send(sharedCount)),
                    ["typed struct, value response, instance handler"] = Region(() => mediator.Send(instanceTick)),
                    ["typed IRequest, void instance handler"] = Region(() => mediator.Send(instanceTouch)),
                    ["generic class, reference response, instance handler"] = Region(() => sender.Send(instanceEcho)),
                    ["generic class, value response, instance handler"] = Region(() => sender.Send(instanceCount)),
                    ["generic class, value response, shared instance handler"] = Region(() => sender.Send(sharedCount)),
                    ["generic IRequest, void instance handler"] = Region(() => sender.Send(instanceTouch)),
                };
            }

            /// <summary>The struct request boxed at each call site of ISender.Send: the caller's allocation, not Keryx's.</summary>
            public static long BoxedAtTheCallSite(IServiceProvider services)
            {
                ISender sender = services.GetRequiredService<KeryxMediator>();
                return Region(() => sender.Send(new Tick(1)));
            }

            public static long Region<T>(Func<ValueTask<T>> send)
            {
                _ = Complete(send());
                var smallest = long.MaxValue;
                for (var repeat = 0; repeat < Repeats; repeat++)
                {
                    var before = GC.GetAllocatedBytesForCurrentThread();
                    for (var i = 0; i < Iterations; i++)
                    {
                        _ = Complete(send());
                    }

                    smallest = Math.Min(smallest, GC.GetAllocatedBytesForCurrentThread() - before);
                }

                return smallest;
            }

            public static long Region(Func<ValueTask> send)
            {
                Complete(send());
                var smallest = long.MaxValue;
                for (var repeat = 0; repeat < Repeats; repeat++)
                {
                    var before = GC.GetAllocatedBytesForCurrentThread();
                    for (var i = 0; i < Iterations; i++)
                    {
                        Complete(send());
                    }

                    smallest = Math.Min(smallest, GC.GetAllocatedBytesForCurrentThread() - before);
                }

                return smallest;
            }

            private static void Complete(ValueTask task)
            {
                if (!task.IsCompletedSuccessfully)
                {
                    throw new InvalidOperationException("The send did not complete synchronously.");
                }
            }

            private static T Complete<T>(ValueTask<T> task) =>
                task.IsCompletedSuccessfully ? task.Result : throw new InvalidOperationException("The send did not complete synchronously.");
        }
        """;

    private const string Requests = """
        namespace Sample;

        public sealed class Clock { }

        public sealed record Ping : IRequest<string>;
        public static partial class PingHandler { private static string Handle(Ping request) => "pong"; }

        public sealed record Add(int Left, int Right) : IRequest<int>;
        public static partial class AddHandler { private static int Handle(Add request) => request.Left + request.Right; }

        public sealed record Echo(string Text) : IRequest<string>;
        public partial class EchoHandler { private static ValueTask<string> Handle(Echo request, Clock clock, CancellationToken ct) => new(request.Text); }

        public sealed record Count(int Value) : IRequest<int>;
        public partial class CountHandler { private static int Handle(Count request, Clock clock) => request.Value + 1; }

        /// <summary>A static container whose handler injects a service (owner decision 69): the host calls its static entry.</summary>
        public sealed record StaticCount(int Value) : IRequest<int>;
        public static partial class StaticCountHandler { private static int Handle(StaticCount request, Clock clock) => request.Value + 1; }

        public readonly record struct Tick(int Value) : IRequest<int>;
        public partial class TickHandler { private static int Handle(Tick request, Clock clock) => request.Value + 1; }

        public readonly record struct Name(int Value) : IRequest<string>;
        public static partial class NameHandler { private static string Handle(Name request) => "name"; }

        public sealed record Touch : IRequest;
        public static partial class TouchHandler { private static void Handle(Touch request) { } }

        public sealed record Done : IRequest;
        public partial class DoneHandler { private static ValueTask Handle(Done request, Clock clock) => default; }

        public sealed record Rang : INotification;
        public partial class RangHandler { private static ValueTask Handle(Rang notification, Clock clock) => default; }

        /// <summary>An abstract request base: its sealed case has its own handler (KRX024).</summary>
        public abstract record Base(int Value) : IRequest<int>;
        public sealed record Case(int Value) : Base(Value);
        public static partial class CaseHandler { private static int Handle(Case request) => request.Value + 1; }

        /// <summary>Instance handler classes (owner decisions 72, 73 and 78): built once per scope and pipeline, or shared.</summary>
        public sealed record InstanceEcho(string Text) : IRequest<string>;
        public sealed partial class InstanceEchoHandler(Clock clock) { private ValueTask<string> Handle(InstanceEcho request, CancellationToken ct) => new(clock is null ? "" : request.Text); }

        public sealed record InstanceCount(int Value) : IRequest<int>;
        public sealed partial class InstanceCountHandler(Clock clock) { private int Handle(InstanceCount request) => clock is null ? 0 : request.Value + 1; }

        public sealed record SharedCount(int Value) : IRequest<int>;
        public sealed partial class SharedCountHandler { private int Handle(SharedCount request) => request.Value + 1; }

        public readonly record struct InstanceTick(int Value) : IRequest<int>;
        public sealed partial class InstanceTickHandler(Clock clock) { private int Handle(InstanceTick request) => clock is null ? 0 : request.Value + 1; }

        public sealed record InstanceTouch : IRequest;
        public sealed partial class InstanceTouchHandler(Clock clock) { private void Handle(InstanceTouch request) => _ = clock; }

        public static class Registrations
        {
            public static void Required(IServiceCollection services) => services.AddScoped(static _ => new Clock());
        }
        """;

    [Test]
    public async Task Synchronous_Sends_Allocate_Nothing_After_Warm_Up(CancellationToken cancellationToken)
    {
        var host = await CompileHostAsync(Requests + Probe, cancellationToken);
        await using var provider = BuildProvider(host, HostRuntimeTests.Registrations(host));
        await using var scope = provider.CreateAsyncScope();

        var allocated = Call<Dictionary<string, long>>(host, "Sample.Probe", "Measure", scope.ServiceProvider);

        await Assert.That(allocated.Count).IsEqualTo(30);
        foreach (var (scenario, bytes) in allocated)
        {
            await Assert.That(bytes).IsEqualTo(0L).Because(scenario);
        }
    }

    [Test]
    public async Task A_Struct_Request_Sent_Through_ISender_Is_Boxed_By_The_Caller(CancellationToken cancellationToken)
    {
        var host = await CompileHostAsync(Requests + Probe, cancellationToken);
        await using var provider = BuildProvider(host, HostRuntimeTests.Registrations(host));
        await using var scope = provider.CreateAsyncScope();

        var allocated = Call<long>(host, "Sample.Probe", "BoxedAtTheCallSite", scope.ServiceProvider);

        // Exactly one box of a Tick per call (KRX021): object header and method table pointer plus the int, rounded up to the pointer size
        // (24 bytes on 64-bit). Dispatching the boxed request adds nothing (see the pre-boxed scenarios above).
        var box = ( ( IntPtr.Size * 2 ) + sizeof(int) + IntPtr.Size - 1 ) / IntPtr.Size * IntPtr.Size;
        await Assert.That(allocated).IsEqualTo(1_000L * box);
    }

    /// <summary>
    ///     The scope-window helper every probe that measures what a scope allocates compiles into its host (owner decision 51, OQ-80). A
    ///     window is 1,000 scopes that each run the scenario's work and are disposed. <c>Measure</c> runs windows until two consecutive ones
    ///     allocate the same and no window before them allocated less, and returns every window's bytes in order, so the last two are the
    ///     settled window and the one that agreed with it (owner decision 56, OQ-85: the tests that compare scenarios put these sequences in
    ///     their failure messages); after <c>cap</c> windows (1,000 unless the caller says otherwise) it throws with the last two windows'
    ///     bytes and the smallest window's. The first window of a scenario that resolves a service for the first time carries the
    ///     container's one-time cost of building that call site (and of queuing its compilation to the thread pool), so it is never the one
    ///     compared; nor is any other window that allocates differently from the next. Two windows that agree on more than an earlier window
    ///     are not settled either: on the Linux x64 build runners a scenario's second and third windows have allocated the same bytes above
    ///     its first (for example <c>488,632 B, 611,000 B, 611,000 B</c> where the scenario settles on 488,000 B in every other run), and
    ///     comparing that pair failed the build about one run in ten. The sequence's array is allocated before the first window and only
    ///     written between windows, and the returned copy is made after the last, so no window counts either.
    /// </summary>
    private const string ScopeWindows = """

        public static class ScopeWindows
        {
            public const int Scopes = 1_000;
            public const int Cap = 1_000;

            /// <summary>
            ///     Each window's bytes, in order, until two consecutive windows of 1,000 scopes allocate the same and no window before them
            ///     allocated less: the last element is the settled window.
            /// </summary>
            public static long[] Measure<T>(string scenario, IServiceScopeFactory scopes, Func<IServiceProvider, T> work, int cap = Cap)
            {
                if (cap < 2)
                {
                    throw new ArgumentOutOfRangeException(nameof(cap), cap, "Two windows are the fewest that can agree.");
                }

                var windows = new long[cap];
                windows[0] = Window(scopes, work);
                var smallest = windows[0];
                for (var window = 1; ; window++)
                {
                    windows[window] = Window(scopes, work);
                    if (windows[window] == windows[window - 1] && windows[window] <= smallest)
                    {
                        return windows.AsSpan(0, window + 1).ToArray();
                    }

                    smallest = Math.Min(smallest, windows[window]);
                    if (window == cap - 1)
                    {
                        throw new InvalidOperationException(
                            $"{scenario}: no two consecutive windows of {Scopes} scopes allocated the same, and no more than every window before them, in {cap} windows; the last two allocated {windows[window - 1]} B and {windows[window]} B, and the smallest {smallest} B."
                        );
                    }
                }
            }

            private static long Window<T>(IServiceScopeFactory scopes, Func<IServiceProvider, T> work)
            {
                var before = GC.GetAllocatedBytesForCurrentThread();
                for (var i = 0; i < Scopes; i++)
                {
                    using var scope = scopes.CreateScope();
                    _ = work(scope.ServiceProvider);
                }

                return GC.GetAllocatedBytesForCurrentThread() - before;
            }
        }
        """;

    /// <summary>
    ///     A scope probe's result (owner decision 56, OQ-85): each scenario's window sequence from <see cref="ScopeWindows" />. The indexer
    ///     gives a scenario's settled window, and <see cref="Of" /> formats the sequences of the scenarios an assertion compares for its
    ///     failure message, so a failure shows which windows carried the extra bytes and whether they repeated.
    /// </summary>
    private sealed class WindowSequences(Dictionary<string, long[]> windows)
    {
        public int Count => windows.Count;

        /// <summary>The bytes of the scenario's settled window of 1,000 scopes.</summary>
        public long this[string scenario] => windows[scenario][^1];

        /// <summary>
        ///     The scenarios' window sequences, for example <c>windows of 1,000 scopes: scope: 128,000 B, 128,000 B; KeryxMediator: 160,680 B,
        ///     160,000 B, 160,000 B</c>.
        /// </summary>
        public string Of(params string[] scenarios) => "windows of 1,000 scopes: " + string.Join("; ", scenarios.Select(Sequence));

        private string Sequence(string scenario) =>
            $"{scenario}: {string.Join(", ", windows[scenario].Select(static bytes => bytes.ToString("N0", System.Globalization.CultureInfo.InvariantCulture) + " B"))}";
    }

    private const string ScopeProbe = """

        public static class ScopeProbe
        {
            private static readonly Echo EchoRequest = new("echo");
            private static readonly Rang RangNotification = new();

            public static global::System.Collections.Generic.Dictionary<string, long[]> Measure(IServiceProvider root)
            {
                var scopes = root.GetRequiredService<IServiceScopeFactory>();
                var results = new global::System.Collections.Generic.Dictionary<string, long[]>();
                void Region(string scenario, Func<IServiceProvider, object> resolve) => results[scenario] = ScopeWindows.Measure(scenario, scopes, resolve);

                // A scope alone, then a scope that resolves one mediator, or one of each service type.
                Region("scope", static services => services);
                Region("KeryxMediator", static services => services.GetRequiredService<KeryxMediator>());
                Region("IMediator", static services => services.GetRequiredService<IMediator>());
                Region("ISender", static services => services.GetRequiredService<ISender>());
                Region("IPublisher", static services => services.GetRequiredService<IPublisher>());
                Region(
                    "all four",
                    static services =>
                    {
                        _ = services.GetRequiredService<IMediator>();
                        _ = services.GetRequiredService<ISender>();
                        _ = services.GetRequiredService<IPublisher>();
                        return services.GetRequiredService<KeryxMediator>();
                    }
                );

                // Resolving, then the scope's normal work: the scope state, the pipeline context, the handler and its scoped service join
                // the scope. A second mediator of the scope uses the same state and context.
                Region("send: KeryxMediator", static services => Send(services.GetRequiredService<KeryxMediator>()));
                Region("send: IMediator", static services => Send(services.GetRequiredService<IMediator>()));
                Region("send: ISender", static services => Send(services.GetRequiredService<ISender>()));
                Region(
                    "send: two mediators",
                    static services =>
                    {
                        _ = Send(services.GetRequiredService<ISender>());
                        return Send(services.GetRequiredService<IMediator>());
                    }
                );
                Region("publish: KeryxMediator", static services => Publish(services.GetRequiredService<KeryxMediator>()));
                Region("publish: IMediator", static services => Publish(services.GetRequiredService<IMediator>()));
                Region("publish: IPublisher", static services => Publish(services.GetRequiredService<IPublisher>()));
                Region(
                    "publish: two mediators",
                    static services =>
                    {
                        _ = Publish(services.GetRequiredService<IPublisher>());
                        return Publish(services.GetRequiredService<IMediator>());
                    }
                );
                return results;
            }

            private static object Send(ISender sender)
            {
                var sent = sender.Send(EchoRequest);
                return sent.IsCompletedSuccessfully ? sent.Result : throw new InvalidOperationException("The send did not complete synchronously.");
            }

            private static object Publish(IPublisher publisher)
            {
                var published = publisher.Publish(RangNotification);
                return published.IsCompletedSuccessfully ? publisher : throw new InvalidOperationException("The publish did not complete synchronously.");
            }
        }
        """;

    [Test]
    public async Task A_Mediator_Adds_Only_Itself_To_A_Scope_And_Shares_The_Scope_State(CancellationToken cancellationToken)
    {
        // KeryxMediator, IMediator, ISender and IPublisher are transient factories that create a mediator (owner decision 46): the container
        // does not track a transient result that is not disposable, so resolving one adds the mediator object to a scope, its provider and
        // its state field (four pointers on 64-bit, with the object header), and no entry to the scope's resolved services. The scope state is
        // the scope's one Keryx entry, resolved by the first call that needs a pipeline context and shared by every mediator of the scope, so
        // a second mediator that sends or publishes adds only itself.
        var host = await CompileHostAsync(Requests + ScopeProbe + ScopeWindows, cancellationToken);
        await using var provider = BuildProvider(host, HostRuntimeTests.Registrations(host));

        var allocated = new WindowSequences(Call<Dictionary<string, long[]>>(host, "Sample.ScopeProbe", "Measure", provider));

        await Assert.That(allocated.Count).IsEqualTo(14);
        const long scopes = 1_000;
        long mediator = 4 * IntPtr.Size;
        await Assert.That(allocated["KeryxMediator"] - allocated["scope"]).IsEqualTo(scopes * mediator).Because(allocated.Of("KeryxMediator", "scope"));
        await Assert.That(allocated["all four"] - allocated["scope"]).IsEqualTo(scopes * 4 * mediator).Because(allocated.Of("all four", "scope"));
        (string Scenario, string Baseline)[] same =
        [
            ("IMediator", "KeryxMediator"),
            ("ISender", "KeryxMediator"),
            ("IPublisher", "KeryxMediator"),
            ("send: IMediator", "send: KeryxMediator"),
            ("send: ISender", "send: KeryxMediator"),
            ("publish: IMediator", "publish: KeryxMediator"),
            ("publish: IPublisher", "publish: KeryxMediator"),
        ];
        foreach (var (scenario, baseline) in same)
        {
            await Assert.That(allocated[scenario]).IsEqualTo(allocated[baseline]).Because(allocated.Of(scenario, baseline));
        }

        await Assert.That(allocated["send: KeryxMediator"]).IsGreaterThan(allocated["KeryxMediator"]).Because(allocated.Of("send: KeryxMediator", "KeryxMediator"));
        await Assert.That(allocated["send: two mediators"] - allocated["send: KeryxMediator"])
            .IsEqualTo(scopes * mediator)
            .Because(allocated.Of("send: two mediators", "send: KeryxMediator"));
        await Assert.That(allocated["publish: KeryxMediator"]).IsGreaterThan(allocated["KeryxMediator"]).Because(allocated.Of("publish: KeryxMediator", "KeryxMediator"));
        await Assert.That(allocated["publish: two mediators"] - allocated["publish: KeryxMediator"])
            .IsEqualTo(scopes * mediator)
            .Because(allocated.Of("publish: two mediators", "publish: KeryxMediator"));
    }

    /// <summary>
    ///     Requests whose contexts each hold one scoped <c>Clock</c>: <c>Handled</c>'s for its handler (the host's own, called through its
    ///     static entry), <c>StaticHandled</c>'s for its static container's handler (also through its static entry), <c>Behaved</c>'s for its behavior, <c>Both</c>'s for its handler and its behavior, which share it (owner decision
    ///     43); and notifications whose contexts hold one: <c>Rung</c>'s for its one handler, <c>Rang</c>'s for its two handlers, which
    ///     share it, and <c>Rong</c>'s for its instance handler class. A ping without a context is the baseline of a scope that resolves the
    ///     mediator and sends.
    /// </summary>
    private const string HandlerServices = """
        namespace Sample;

        public sealed class Clock { }

        public sealed record Ping : IRequest<int>;
        public static partial class PingHandler { private static int Handle(Ping request) => 1; }

        public sealed record Handled : IRequest<int>;
        public partial class HandledHandler { private static int Handle(Handled request, Clock clock) => 1; }

        public sealed record StaticHandled : IRequest<int>;
        public static partial class StaticHandledHandler { private static int Handle(StaticHandled request, Clock clock) => 1; }

        public sealed record Behaved : IRequest<int>;
        public static partial class BehavedHandler { [Behavior(typeof(Clocked))] private static int Handle(Behaved request) => 1; }

        [RequestBehavior]
        public static partial class Clocked
        {
            public static ValueTask<int> Handle<TNext>(Behaved request, TNext next, Clock clock, CancellationToken cancellationToken)
                where TNext : struct, INext<int> =>
                next.InvokeAsync(cancellationToken);
        }

        public sealed record Both : IRequest<int>;
        public partial class BothHandler { [Behavior(typeof(BothClocked))] private static int Handle(Both request, Clock clock) => 1; }

        [RequestBehavior]
        public static partial class BothClocked
        {
            public static ValueTask<int> Handle<TNext>(Both request, TNext next, Clock clock, CancellationToken cancellationToken)
                where TNext : struct, INext<int> =>
                next.InvokeAsync(cancellationToken);
        }

        /// <summary>An instance handler class with the Clock (owner decision 73), and one without constructor parameters (decision 78).</summary>
        public sealed record InstanceHandled : IRequest<int>;
        public sealed partial class InstanceHandledHandler(Clock clock) { private int Handle(InstanceHandled request) => clock is null ? 0 : 1; }

        public sealed record SharedHandled : IRequest<int>;
        public sealed partial class SharedHandledHandler { private int Handle(SharedHandled request) => 1; }

        public sealed record Rung : INotification;
        public partial class OnRung { private static ValueTask Handle(Rung notification, Clock clock) => default; }

        public sealed record Rang : INotification;
        public partial class OnRangA { private static ValueTask Handle(Rang notification, Clock clock) => default; }
        public partial class OnRangB { private static ValueTask Handle(Rang notification, Clock clock) => default; }

        /// <summary>A notification whose one handler is an instance handler class with the Clock (owner decision 73).</summary>
        public sealed record Rong : INotification;
        public sealed partial class OnRong(Clock clock) { private ValueTask Handle(Rong notification) => clock is null ? default : default; }

        public static class Registrations
        {
            public static void Required(IServiceCollection services) => services.AddScoped(static _ => new Clock());
        }

        public static class HandlerProbe
        {
            public static global::System.Collections.Generic.Dictionary<string, long[]> Measure(IServiceProvider root)
            {
                var scopes = root.GetRequiredService<IServiceScopeFactory>();
                var results = new global::System.Collections.Generic.Dictionary<string, long[]>();

                // Each scope resolves the mediator and sends or publishes once.
                void Region(string scenario, Func<KeryxMediator, ValueTask<int>> send) =>
                    results[scenario] = ScopeWindows.Measure(scenario, scopes, services => Sent(send(services.GetRequiredService<KeryxMediator>())));

                Region("ping", static mediator => mediator.Send(new Ping()));
                Region("handler service", static mediator => mediator.Send(new Handled()));
                Region("static container service", static mediator => mediator.Send(new StaticHandled()));
                Region("instance handler service", static mediator => mediator.Send(new InstanceHandled()));
                Region("shared instance handler", static mediator => mediator.Send(new SharedHandled()));
                Region("behavior service", static mediator => mediator.Send(new Behaved()));
                Region("shared by handler and behavior", static mediator => mediator.Send(new Both()));
                Region("one handler", static mediator => Completed(mediator.Publish(new Rung())));
                Region("shared by two handlers", static mediator => Completed(mediator.Publish(new Rang())));
                Region("notification instance handler", static mediator => Completed(mediator.Publish(new Rong())));
                return results;
            }

            private static int Sent(ValueTask<int> sent) =>
                sent.IsCompletedSuccessfully ? sent.Result : throw new InvalidOperationException("The send did not complete synchronously.");

            private static ValueTask<int> Completed(ValueTask published) =>
                published.IsCompletedSuccessfully ? new(0) : throw new InvalidOperationException("The publish did not complete synchronously.");
        }
        """;

    [Test]
    public async Task An_Own_Handler_With_Services_Costs_A_Scope_What_A_Behavior_With_Them_Costs(CancellationToken cancellationToken)
    {
        // Owner decisions 42 and 44: the host's own handler is not registered and never constructed. Its context holds the Clock it injects
        // and calls its static entry, so a scope that sends it allocates exactly what one that sends a request whose behavior injects the
        // Clock does (the scope state, a context of one field, the Clock and its scope entry): no handler object, no scope entry for one.
        var host = await CompileHostAsync(HandlerServices + ScopeWindows, cancellationToken);
        await using var provider = BuildProvider(host, HostRuntimeTests.Registrations(host));

        var allocated = new WindowSequences(Call<Dictionary<string, long[]>>(host, "Sample.HandlerProbe", "Measure", provider));

        await Assert.That(allocated["handler service"]).IsEqualTo(allocated["behavior service"]).Because(allocated.Of("handler service", "behavior service"));
        await Assert.That(allocated["handler service"]).IsGreaterThan(allocated["ping"]).Because(allocated.Of("handler service", "ping"));
    }

    [Test]
    public async Task An_Own_Static_Container_With_Services_Costs_A_Scope_What_A_Behavior_With_Them_Costs(CancellationToken cancellationToken)
    {
        // Owner decision 70: the host's own static container is called through its static entry, like a non-static handler class (decision
        // 44), so its generated Invoker is never constructed: a scope that sends it allocates exactly what one that sends a request whose
        // handler class or behavior injects the Clock does.
        var host = await CompileHostAsync(HandlerServices + ScopeWindows, cancellationToken);
        await using var provider = BuildProvider(host, HostRuntimeTests.Registrations(host));

        var allocated = new WindowSequences(Call<Dictionary<string, long[]>>(host, "Sample.HandlerProbe", "Measure", provider));

        await Assert.That(allocated["static container service"])
            .IsEqualTo(allocated["handler service"])
            .Because(allocated.Of("static container service", "handler service"));
        await Assert.That(allocated["static container service"])
            .IsEqualTo(allocated["behavior service"])
            .Because(allocated.Of("static container service", "behavior service"));
    }

    [Test]
    public async Task An_Own_Instance_Handler_Costs_A_Scope_One_Handler_Object_And_A_Shared_One_Nothing(CancellationToken cancellationToken)
    {
        // Owner decision 73: the context of an instance handler class holds the handler, which it constructs once per scope over the Clock
        // it resolves (a constructor local: only the handler reads it), so a scope that sends it allocates what one whose handler takes the
        // Clock through its static entry does (a context of one field, the Clock and its scope entry) plus the handler object (header, method
        // table and the captured Clock: three pointers). Owner decision 78: a shared parameterless one has no context, so a scope that sends
        // it allocates what a scope that sends a static handler without services does.
        var host = await CompileHostAsync(HandlerServices + ScopeWindows, cancellationToken);
        await using var provider = BuildProvider(host, HostRuntimeTests.Registrations(host));

        var allocated = new WindowSequences(Call<Dictionary<string, long[]>>(host, "Sample.HandlerProbe", "Measure", provider));

        const long scopes = 1_000;
        await Assert.That(allocated["instance handler service"] - allocated["handler service"])
            .IsEqualTo(scopes * 3 * IntPtr.Size)
            .Because(allocated.Of("instance handler service", "handler service"));
        await Assert.That(allocated["shared instance handler"]).IsEqualTo(allocated["ping"]).Because(allocated.Of("shared instance handler", "ping"));
        // A publish context builds its instance handler on first use, inside the publish strategy (owner decision 76), so it holds the Clock
        // in a field until then (OQ-98) beside the handler's field: a scope that publishes to it allocates what one that publishes to a
        // handler taking the Clock through its static entry does (whose context holds the Clock), plus the handler object (three pointers)
        // and the context's handler field (one pointer).
        await Assert.That(allocated["notification instance handler"] - allocated["one handler"])
            .IsEqualTo(scopes * 4 * IntPtr.Size)
            .Because(allocated.Of("notification instance handler", "one handler"));
    }

    /// <summary>
    ///     What <see cref="HandlerServices" /> gains to compare hosts with and without disposable instance handler classes (owner decision 79):
    ///     the request <c>Leased</c> and the notification <c>LeasedOut</c>, whose handlers take the Clock and are disposable only in the host
    ///     with them, and a probe of its own that also measures a scope that resolves only a transient service, and one that resolves a
    ///     transient disposable service of the same size, both created by a factory, as the handler disposer is.
    /// </summary>
    private static string LeaseSource(bool disposable) =>
        $$"""

          public sealed class Tenant { }

          public sealed class DisposableTenant : IDisposable
          {
              public void Dispose() { }
          }

          public sealed record Leased : IRequest<int>;
          public sealed partial class LeasedHandler(Clock clock){{( disposable ? " : IDisposable" : "" )}} { public void Dispose() { } private int Handle(Leased request) => clock is null ? 0 : 1; }

          public sealed record LeasedOut : INotification;
          public sealed partial class OnLeasedOut(Clock clock){{( disposable ? " : IDisposable" : "" )}} { public void Dispose() { } private ValueTask Handle(LeasedOut notification) => clock is null ? default : default; }

          public static class LeaseRegistrations
          {
              public static void Required(IServiceCollection services)
              {
                  services.AddScoped(static _ => new Clock());
                  services.AddTransient(static _ => new Tenant());
                  services.AddTransient(static _ => new DisposableTenant());
              }
          }

          public static class LeaseProbe
          {
              public static global::System.Collections.Generic.Dictionary<string, long[]> Measure(IServiceProvider root)
              {
                  var scopes = root.GetRequiredService<IServiceScopeFactory>();
                  var results = new global::System.Collections.Generic.Dictionary<string, long[]>();

                  void Region(string scenario, Func<KeryxMediator, ValueTask<int>> send) =>
                      results[scenario] = ScopeWindows.Measure(scenario, scopes, services => Sent(send(services.GetRequiredService<KeryxMediator>())));

                  void Publishes(string scenario, Func<KeryxMediator, ValueTask> publish) =>
                      results[scenario] = ScopeWindows.Measure(scenario, scopes, services => Published(publish(services.GetRequiredService<KeryxMediator>())));

                  Region("ping", static mediator => mediator.Send(new Ping()));
                  Region("handler service", static mediator => mediator.Send(new Handled()));
                  Region("instance handler service", static mediator => mediator.Send(new InstanceHandled()));
                  Region("leased", static mediator => mediator.Send(new Leased()));
                  Publishes("instance publish", static mediator => mediator.Publish(new Rong()));
                  Publishes("leased publish", static mediator => mediator.Publish(new LeasedOut()));
                  results["transient service"] = ScopeWindows.Measure("transient service", scopes, static services => services.GetRequiredService<Tenant>());
                  results["transient disposable service"] = ScopeWindows.Measure("transient disposable service", scopes, static services => services.GetRequiredService<DisposableTenant>());
                  return results;
              }

              private static int Sent(ValueTask<int> sent) =>
                  sent.IsCompletedSuccessfully ? sent.Result : throw new InvalidOperationException("The send did not complete synchronously.");

              private static int Published(ValueTask published) =>
                  published.IsCompletedSuccessfully ? 0 : throw new InvalidOperationException("The publish did not complete synchronously.");
          }
          """;

    [Test]
    public async Task A_Disposable_Instance_Handler_Costs_Only_The_Scopes_That_Build_It_Its_Disposer(CancellationToken cancellationToken)
    {
        // Owner decision 79 (open-questions OQ-95): a host that composes a disposable instance handler class has a transient handler
        // disposer, which a context resolves only when it builds such a handler, and the same scope state as a host without one. So a scope
        // that uses any other context (a static handler's, a non-disposable instance handler's, a publish to one) or none allocates exactly
        // what it does in the host without disposable handlers, and one that builds the disposable handler pays its disposer (three pointers:
        // header, method table, the handler) and what Microsoft's container pays to track a disposable it resolves in a scope (its list of
        // the scope's disposables), measured in the same probe as a transient disposable service against a transient one: 88 B on 64-bit, a
        // List<object> (header, method table, items, size and version: 32 B) and its first array of four (header, method table, length and
        // four references: 56 B). A publish context that builds one on first use also holds the scope's provider to resolve the disposer
        // then (one pointer). The two hosts differ only in IDisposable on LeasedHandler and OnLeasedOut.
        var plain = await CompileHostAsync(HandlerServices + LeaseSource(disposable: false) + ScopeWindows, cancellationToken);
        var disposableResult = await HostBuilder.WithProjectName("DisposableHost")
                                                .AddSources(Usings + HandlerServices + LeaseSource(disposable: true) + ScopeWindows)
                                                .Build()
                                                .GenerateAsync(cancellationToken);
        disposableResult.AssertCompilationWasSuccessful();
        var disposable = disposableResult.Assembly!;
        await using var plainProvider = BuildProvider(plain, services => Call<object?>(plain, "Sample.LeaseRegistrations", "Required", services));
        await using var disposableProvider = BuildProvider(disposable, services => Call<object?>(disposable, "Sample.LeaseRegistrations", "Required", services));

        var before = new WindowSequences(Call<Dictionary<string, long[]>>(plain, "Sample.LeaseProbe", "Measure", plainProvider));
        var after = new WindowSequences(Call<Dictionary<string, long[]>>(disposable, "Sample.LeaseProbe", "Measure", disposableProvider));

        const long scopes = 1_000;
        var tracking = after["transient disposable service"] - after["transient service"];
        await Assert.That(tracking).IsGreaterThan(0).Because(after.Of("transient disposable service", "transient service"));
        if (IntPtr.Size == 8)
        {
            await Assert.That(tracking).IsEqualTo(scopes * 88).Because(after.Of("transient disposable service", "transient service"));
        }

        foreach (var scenario in (string[])["ping", "handler service", "instance handler service", "instance publish"])
        {
            await Assert.That(after[scenario]).IsEqualTo(before[scenario]).Because($"{after.Of(scenario)}; before: {before.Of(scenario)}");
        }

        await Assert.That(after["leased"] - before["leased"])
            .IsEqualTo(tracking + scopes * 3 * IntPtr.Size)
            .Because($"{after.Of("leased", "transient disposable service", "transient service")}; before: {before.Of("leased")}");
        await Assert.That(after["leased publish"] - before["leased publish"])
            .IsEqualTo(tracking + scopes * 4 * IntPtr.Size)
            .Because($"{after.Of("leased publish", "transient disposable service", "transient service")}; before: {before.Of("leased publish")}");
    }

    /// <summary>
    ///     What <see cref="HandlerServices" /> gains to pin what each handler shape costs a scope (owner decision 81), in the layouts of the
    ///     handler-shape benchmark host (<c>Keryx.Benchmarks.HandlerShapes.KeryxHost</c>), each shape also with an async <c>Handle</c> that
    ///     awaits a completed task. Requests whose behavior takes the Clock: <c>ShapeBoth</c> (a static <c>Handle</c> in a non-static class,
    ///     today's shape) and its static container (<c>ContainerBoth</c>) and instance handler class (<c>InstanceBoth</c>) variants, whose
    ///     handler takes the Clock too, sharing it with the behavior; and <c>ShapeOwn</c>, <c>ContainerOwn</c> and <c>InstanceOwn</c>, whose
    ///     handler alone takes the Shelf, as the benchmark host's TypicalPing handler alone takes the repository (its behaviors take the logger
    ///     and the validator). Notifications whose handlers take the Clock and the Shelf, as the benchmark host's TypicalPinged handlers take the
    ///     repository and the logger: one handler (<c>Paired</c>) and five (<c>Rings</c>), as static methods of non-static classes, static
    ///     containers and instance handler classes.
    /// </summary>
    private const string ShapeSource = """

        public sealed class Shelf { }

        [RequestBehavior]
        public static partial class ShapeClocked
        {
            public static ValueTask<TResponse> Handle<TRequest, TResponse, TNext>(TRequest request, TNext next, Clock clock, CancellationToken cancellationToken)
                where TRequest : IRequest<TResponse>
                where TNext : struct, INext<TResponse> =>
                next.InvokeAsync(cancellationToken);
        }

        public sealed record ShapeBoth : IRequest<int>;
        public partial class ShapeBothHandler { [Behavior(typeof(ShapeClocked))] private static int Handle(ShapeBoth request, Clock clock) => 1; }

        public sealed record ContainerBoth : IRequest<int>;
        public static partial class ContainerBothHandler { [Behavior(typeof(ShapeClocked))] private static int Handle(ContainerBoth request, Clock clock) => 1; }

        public sealed record InstanceBoth : IRequest<int>;
        public sealed partial class InstanceBothHandler(Clock clock) { [Behavior(typeof(ShapeClocked))] private int Handle(InstanceBoth request) => clock is null ? 0 : 1; }

        public sealed record AsyncBoth : IRequest<int>;
        public partial class AsyncBothHandler { [Behavior(typeof(ShapeClocked))] private static async ValueTask<int> Handle(AsyncBoth request, Clock clock) { await Task.CompletedTask; return 1; } }

        public sealed record AsyncContainerBoth : IRequest<int>;
        public static partial class AsyncContainerBothHandler { [Behavior(typeof(ShapeClocked))] private static async ValueTask<int> Handle(AsyncContainerBoth request, Clock clock) { await Task.CompletedTask; return 1; } }

        public sealed record AsyncInstanceBoth : IRequest<int>;
        public sealed partial class AsyncInstanceBothHandler(Clock clock) { [Behavior(typeof(ShapeClocked))] private async ValueTask<int> Handle(AsyncInstanceBoth request) { await Task.CompletedTask; return clock is null ? 0 : 1; } }

        public sealed record ShapeOwn : IRequest<int>;
        public partial class ShapeOwnHandler { [Behavior(typeof(ShapeClocked))] private static int Handle(ShapeOwn request, Shelf shelf) => 1; }

        public sealed record ContainerOwn : IRequest<int>;
        public static partial class ContainerOwnHandler { [Behavior(typeof(ShapeClocked))] private static int Handle(ContainerOwn request, Shelf shelf) => 1; }

        public sealed record InstanceOwn : IRequest<int>;
        public sealed partial class InstanceOwnHandler(Shelf shelf) { [Behavior(typeof(ShapeClocked))] private int Handle(InstanceOwn request) => shelf is null ? 0 : 1; }

        public sealed record AsyncOwn : IRequest<int>;
        public partial class AsyncOwnHandler { [Behavior(typeof(ShapeClocked))] private static async ValueTask<int> Handle(AsyncOwn request, Shelf shelf) { await Task.CompletedTask; return 1; } }

        public sealed record AsyncContainerOwn : IRequest<int>;
        public static partial class AsyncContainerOwnHandler { [Behavior(typeof(ShapeClocked))] private static async ValueTask<int> Handle(AsyncContainerOwn request, Shelf shelf) { await Task.CompletedTask; return 1; } }

        public sealed record AsyncInstanceOwn : IRequest<int>;
        public sealed partial class AsyncInstanceOwnHandler(Shelf shelf) { [Behavior(typeof(ShapeClocked))] private async ValueTask<int> Handle(AsyncInstanceOwn request) { await Task.CompletedTask; return shelf is null ? 0 : 1; } }

        public sealed record Paired : INotification;
        public partial class OnPaired { private static ValueTask Handle(Paired notification, Clock clock, Shelf shelf) => default; }

        public sealed record ContainerPaired : INotification;
        public static partial class OnContainerPaired { private static ValueTask Handle(ContainerPaired notification, Clock clock, Shelf shelf) => default; }

        public sealed record InstancePaired : INotification;
        public sealed partial class OnInstancePaired(Clock clock, Shelf shelf) { private ValueTask Handle(InstancePaired notification) => clock is null || shelf is null ? default : default; }

        public sealed record AsyncPaired : INotification;
        public partial class OnAsyncPaired { private static async ValueTask Handle(AsyncPaired notification, Clock clock, Shelf shelf) { await Task.CompletedTask; } }

        public sealed record AsyncContainerPaired : INotification;
        public static partial class OnAsyncContainerPaired { private static async ValueTask Handle(AsyncContainerPaired notification, Clock clock, Shelf shelf) { await Task.CompletedTask; } }

        public sealed record AsyncInstancePaired : INotification;
        public sealed partial class OnAsyncInstancePaired(Clock clock, Shelf shelf) { private async ValueTask Handle(AsyncInstancePaired notification) { await Task.CompletedTask; _ = (clock, shelf); } }

        public sealed record Rings : INotification;
        public partial class OnRingsA { private static ValueTask Handle(Rings notification, Clock clock, Shelf shelf) => default; }
        public partial class OnRingsB { private static ValueTask Handle(Rings notification, Clock clock, Shelf shelf) => default; }
        public partial class OnRingsC { private static ValueTask Handle(Rings notification, Clock clock, Shelf shelf) => default; }
        public partial class OnRingsD { private static ValueTask Handle(Rings notification, Clock clock, Shelf shelf) => default; }
        public partial class OnRingsE { private static ValueTask Handle(Rings notification, Clock clock, Shelf shelf) => default; }

        public sealed record ContainerRings : INotification;
        public static partial class OnContainerRingsA { private static ValueTask Handle(ContainerRings notification, Clock clock, Shelf shelf) => default; }
        public static partial class OnContainerRingsB { private static ValueTask Handle(ContainerRings notification, Clock clock, Shelf shelf) => default; }
        public static partial class OnContainerRingsC { private static ValueTask Handle(ContainerRings notification, Clock clock, Shelf shelf) => default; }
        public static partial class OnContainerRingsD { private static ValueTask Handle(ContainerRings notification, Clock clock, Shelf shelf) => default; }
        public static partial class OnContainerRingsE { private static ValueTask Handle(ContainerRings notification, Clock clock, Shelf shelf) => default; }

        public sealed record InstanceRings : INotification;
        public sealed partial class OnInstanceRingsA(Clock clock, Shelf shelf) { private ValueTask Handle(InstanceRings notification) => clock is null || shelf is null ? default : default; }
        public sealed partial class OnInstanceRingsB(Clock clock, Shelf shelf) { private ValueTask Handle(InstanceRings notification) => clock is null || shelf is null ? default : default; }
        public sealed partial class OnInstanceRingsC(Clock clock, Shelf shelf) { private ValueTask Handle(InstanceRings notification) => clock is null || shelf is null ? default : default; }
        public sealed partial class OnInstanceRingsD(Clock clock, Shelf shelf) { private ValueTask Handle(InstanceRings notification) => clock is null || shelf is null ? default : default; }
        public sealed partial class OnInstanceRingsE(Clock clock, Shelf shelf) { private ValueTask Handle(InstanceRings notification) => clock is null || shelf is null ? default : default; }

        public sealed record AsyncRings : INotification;
        public partial class OnAsyncRingsA { private static async ValueTask Handle(AsyncRings notification, Clock clock, Shelf shelf) { await Task.CompletedTask; } }
        public partial class OnAsyncRingsB { private static async ValueTask Handle(AsyncRings notification, Clock clock, Shelf shelf) { await Task.CompletedTask; } }
        public partial class OnAsyncRingsC { private static async ValueTask Handle(AsyncRings notification, Clock clock, Shelf shelf) { await Task.CompletedTask; } }
        public partial class OnAsyncRingsD { private static async ValueTask Handle(AsyncRings notification, Clock clock, Shelf shelf) { await Task.CompletedTask; } }
        public partial class OnAsyncRingsE { private static async ValueTask Handle(AsyncRings notification, Clock clock, Shelf shelf) { await Task.CompletedTask; } }

        public sealed record AsyncContainerRings : INotification;
        public static partial class OnAsyncContainerRingsA { private static async ValueTask Handle(AsyncContainerRings notification, Clock clock, Shelf shelf) { await Task.CompletedTask; } }
        public static partial class OnAsyncContainerRingsB { private static async ValueTask Handle(AsyncContainerRings notification, Clock clock, Shelf shelf) { await Task.CompletedTask; } }
        public static partial class OnAsyncContainerRingsC { private static async ValueTask Handle(AsyncContainerRings notification, Clock clock, Shelf shelf) { await Task.CompletedTask; } }
        public static partial class OnAsyncContainerRingsD { private static async ValueTask Handle(AsyncContainerRings notification, Clock clock, Shelf shelf) { await Task.CompletedTask; } }
        public static partial class OnAsyncContainerRingsE { private static async ValueTask Handle(AsyncContainerRings notification, Clock clock, Shelf shelf) { await Task.CompletedTask; } }

        public sealed record AsyncInstanceRings : INotification;
        public sealed partial class OnAsyncInstanceRingsA(Clock clock, Shelf shelf) { private async ValueTask Handle(AsyncInstanceRings notification) { await Task.CompletedTask; _ = (clock, shelf); } }
        public sealed partial class OnAsyncInstanceRingsB(Clock clock, Shelf shelf) { private async ValueTask Handle(AsyncInstanceRings notification) { await Task.CompletedTask; _ = (clock, shelf); } }
        public sealed partial class OnAsyncInstanceRingsC(Clock clock, Shelf shelf) { private async ValueTask Handle(AsyncInstanceRings notification) { await Task.CompletedTask; _ = (clock, shelf); } }
        public sealed partial class OnAsyncInstanceRingsD(Clock clock, Shelf shelf) { private async ValueTask Handle(AsyncInstanceRings notification) { await Task.CompletedTask; _ = (clock, shelf); } }
        public sealed partial class OnAsyncInstanceRingsE(Clock clock, Shelf shelf) { private async ValueTask Handle(AsyncInstanceRings notification) { await Task.CompletedTask; _ = (clock, shelf); } }

        public static class ShapeRegistrations
        {
            public static void Required(IServiceCollection services)
            {
                services.AddScoped(static _ => new Clock());
                services.AddScoped(static _ => new Shelf());
            }
        }

        public static class ShapeProbe
        {
            // One message of each type for all the scopes, as ScopeProbe has: a message a lambda creates is the JIT's to keep off the heap, and
            // whether it does depends on how far it inlines the handler (an async Handle holds its request in its state machine). The .NET 11.0.1
            // runtime no longer did for the async shapes, which counted the message (3 pointers) against them.
            private static readonly ShapeBoth ShapeBothMessage = new();
            private static readonly ContainerBoth ContainerBothMessage = new();
            private static readonly InstanceBoth InstanceBothMessage = new();
            private static readonly AsyncBoth AsyncBothMessage = new();
            private static readonly AsyncContainerBoth AsyncContainerBothMessage = new();
            private static readonly AsyncInstanceBoth AsyncInstanceBothMessage = new();
            private static readonly ShapeOwn ShapeOwnMessage = new();
            private static readonly ContainerOwn ContainerOwnMessage = new();
            private static readonly InstanceOwn InstanceOwnMessage = new();
            private static readonly AsyncOwn AsyncOwnMessage = new();
            private static readonly AsyncContainerOwn AsyncContainerOwnMessage = new();
            private static readonly AsyncInstanceOwn AsyncInstanceOwnMessage = new();
            private static readonly Paired PairedMessage = new();
            private static readonly ContainerPaired ContainerPairedMessage = new();
            private static readonly InstancePaired InstancePairedMessage = new();
            private static readonly AsyncPaired AsyncPairedMessage = new();
            private static readonly AsyncContainerPaired AsyncContainerPairedMessage = new();
            private static readonly AsyncInstancePaired AsyncInstancePairedMessage = new();
            private static readonly Rings RingsMessage = new();
            private static readonly ContainerRings ContainerRingsMessage = new();
            private static readonly InstanceRings InstanceRingsMessage = new();
            private static readonly AsyncRings AsyncRingsMessage = new();
            private static readonly AsyncContainerRings AsyncContainerRingsMessage = new();
            private static readonly AsyncInstanceRings AsyncInstanceRingsMessage = new();

            public static global::System.Collections.Generic.Dictionary<string, long[]> Measure(IServiceProvider root)
            {
                var scopes = root.GetRequiredService<IServiceScopeFactory>();
                var results = new global::System.Collections.Generic.Dictionary<string, long[]>();

                void Region(string scenario, Func<KeryxMediator, ValueTask<int>> send) =>
                    results[scenario] = ScopeWindows.Measure(scenario, scopes, services => Sent(send(services.GetRequiredService<KeryxMediator>())));

                void Publishes(string scenario, Func<KeryxMediator, ValueTask> publish) =>
                    results[scenario] = ScopeWindows.Measure(scenario, scopes, services => Published(publish(services.GetRequiredService<KeryxMediator>())));

                Region("static", static mediator => mediator.Send(ShapeBothMessage));
                Region("container", static mediator => mediator.Send(ContainerBothMessage));
                Region("instance", static mediator => mediator.Send(InstanceBothMessage));
                Region("async static", static mediator => mediator.Send(AsyncBothMessage));
                Region("async container", static mediator => mediator.Send(AsyncContainerBothMessage));
                Region("async instance", static mediator => mediator.Send(AsyncInstanceBothMessage));
                Region("static, own service", static mediator => mediator.Send(ShapeOwnMessage));
                Region("container, own service", static mediator => mediator.Send(ContainerOwnMessage));
                Region("instance, own service", static mediator => mediator.Send(InstanceOwnMessage));
                Region("async static, own service", static mediator => mediator.Send(AsyncOwnMessage));
                Region("async container, own service", static mediator => mediator.Send(AsyncContainerOwnMessage));
                Region("async instance, own service", static mediator => mediator.Send(AsyncInstanceOwnMessage));
                Publishes("one static", static mediator => mediator.Publish(PairedMessage));
                Publishes("one container", static mediator => mediator.Publish(ContainerPairedMessage));
                Publishes("one instance", static mediator => mediator.Publish(InstancePairedMessage));
                Publishes("one async static", static mediator => mediator.Publish(AsyncPairedMessage));
                Publishes("one async container", static mediator => mediator.Publish(AsyncContainerPairedMessage));
                Publishes("one async instance", static mediator => mediator.Publish(AsyncInstancePairedMessage));
                Publishes("five static", static mediator => mediator.Publish(RingsMessage));
                Publishes("five containers", static mediator => mediator.Publish(ContainerRingsMessage));
                Publishes("five instances", static mediator => mediator.Publish(InstanceRingsMessage));
                Publishes("five async statics", static mediator => mediator.Publish(AsyncRingsMessage));
                Publishes("five async containers", static mediator => mediator.Publish(AsyncContainerRingsMessage));
                Publishes("five async instances", static mediator => mediator.Publish(AsyncInstanceRingsMessage));
                return results;
            }

            private static int Sent(ValueTask<int> sent) =>
                sent.IsCompletedSuccessfully ? sent.Result : throw new InvalidOperationException("The send did not complete synchronously.");

            private static int Published(ValueTask published) =>
                published.IsCompletedSuccessfully ? 0 : throw new InvalidOperationException("The publish did not complete synchronously.");
        }
        """;

    [Test]
    public async Task Each_Handler_Shape_Costs_A_Scope_What_Its_Objects_Cost(CancellationToken cancellationToken)
    {
        // Owner decision 81: the per-scope bytes of each handler shape, behaviors included, in the handler-shape benchmark host's layouts
        // (ShapeSource). A static container is called through its static entry, like a static Handle in a non-static class (decisions 44 and
        // 70), so it costs a scope exactly what that does. An instance handler class (decision 73) costs, on top, its object (header, method
        // table and one pointer per service it captures) and the context's field that holds it, less the service fields the context no longer
        // needs: a request's context builds the handler when it is created and keeps only the services its behaviors take. So an instance
        // handler that shares the Clock with the behavior costs 4 pointers (a 3-pointer object and the handler field; the Clock stays for the
        // behavior, decision 43), and one whose Shelf only it takes costs 3 (the 3-pointer object; the handler field replaces the Shelf's), as
        // the benchmark host's TypicalPing (24 B on 64-bit). A publish context builds each instance handler on first use (decision 76), so it
        // keeps the services for that: an instance handler taking the Clock and the Shelf costs 5 pointers (a 4-pointer object and the handler
        // field), and five such handlers 25 (five objects and five handler fields; the services are held once for all of them, as for five
        // static handlers). An async Handle that completes synchronously allocates nothing more in any shape (with optimizations on, as the
        // benchmark host is built: a Debug build makes its state machine a class). BenchmarkDotNet measured the same differences in the
        // handler-shape benchmarks under the JIT and NativeAOT (2026-12-03, README, Handler shapes): TypicalPing per scope 1,136 B against
        // 1,112 B (3 pointers), one TypicalPinged1 handler 664 B against 624 B (5) and five 1,080 B against 880 B (25).
        var host = await CompileReleaseHostAsync(HandlerServices + ShapeSource + ScopeWindows, cancellationToken);
        await using var provider = BuildProvider(host, services => Call<object?>(host, "Sample.ShapeRegistrations", "Required", services));

        var allocated = new WindowSequences(Call<Dictionary<string, long[]>>(host, "Sample.ShapeProbe", "Measure", provider));

        const long scopes = 1_000;
        foreach (var service in (string[])["", ", own service"])
        {
            var baseline = "static" + service;
            foreach (var same in (string[])["container", "async static", "async container"])
            {
                await Assert.That(allocated[same + service]).IsEqualTo(allocated[baseline]).Because(allocated.Of(same + service, baseline));
            }

            await Assert.That(allocated["async instance" + service])
                .IsEqualTo(allocated["instance" + service])
                .Because(allocated.Of("async instance" + service, "instance" + service));
        }

        await Assert.That(allocated["instance"] - allocated["static"])
            .IsEqualTo(scopes * 4 * IntPtr.Size)
            .Because(allocated.Of("instance", "static"));
        await Assert.That(allocated["instance, own service"] - allocated["static, own service"])
            .IsEqualTo(scopes * 3 * IntPtr.Size)
            .Because(allocated.Of("instance, own service", "static, own service"));

        foreach (var (handlers, baseline, sameAsBaseline, instances, asyncInstances) in (
                     (int, string, string[], string, string)[])
                 [
                     (1, "one static", ["one container", "one async static", "one async container"], "one instance", "one async instance"),
                     (5, "five static", ["five containers", "five async statics", "five async containers"], "five instances",
                         "five async instances"),
                 ])
        {
            foreach (var same in sameAsBaseline)
            {
                await Assert.That(allocated[same]).IsEqualTo(allocated[baseline]).Because(allocated.Of(same, baseline));
            }

            await Assert.That(allocated[instances] - allocated[baseline])
                .IsEqualTo(scopes * handlers * 5 * IntPtr.Size)
                .Because(allocated.Of(instances, baseline));
            await Assert.That(allocated[asyncInstances]).IsEqualTo(allocated[instances]).Because(allocated.Of(asyncInstances, instances));
        }
    }

    [Test]
    public async Task A_Service_Shared_In_A_Context_Costs_A_Scope_What_One_Consumer_Costs(CancellationToken cancellationToken)
    {
        // Owner decision 43: a context resolves each service once for its behaviors and its handlers and holds it in one field. A request
        // whose handler and behavior inject the Clock costs a scope exactly what one whose handler alone injects it costs, and a publish to
        // two handlers that inject it exactly what a publish to one handler costs (the same context size, one Clock, one scope entry).
        var host = await CompileHostAsync(HandlerServices + ScopeWindows, cancellationToken);
        await using var provider = BuildProvider(host, HostRuntimeTests.Registrations(host));

        var allocated = new WindowSequences(Call<Dictionary<string, long[]>>(host, "Sample.HandlerProbe", "Measure", provider));

        await Assert.That(allocated["shared by handler and behavior"])
            .IsEqualTo(allocated["handler service"])
            .Because(allocated.Of("shared by handler and behavior", "handler service"));
        await Assert.That(allocated["shared by two handlers"]).IsEqualTo(allocated["one handler"]).Because(allocated.Of("shared by two handlers", "one handler"));
        await Assert.That(allocated["one handler"]).IsGreaterThan(allocated["ping"]).Because(allocated.Of("one handler", "ping"));
    }

    [Test]
    public async Task A_Scope_Window_Measurement_That_Never_Settles_Fails_At_The_Cap_With_The_Last_Two_Windows(CancellationToken cancellationToken)
    {
        // Owner decision 51: each scope allocates a byte array one byte longer than the last, so no two windows allocate the same. With a cap
        // of three windows the helper throws after the third, naming windows two and three: the k-th window's arrays are 1,000 * (k - 1) to
        // 1,000 * k - 1 bytes long, so window two allocates more than 1,500,000 B and window three exactly 1,000 * 1,000 B more than two (the
        // scopes themselves cost the same in each window). Every pair of consecutive windows after the first passes those two checks, so the
        // probe also reports how many scopes ran: exactly three windows' worth, which pins where the cap stops.
        var host = await CompileHostAsync(
            Requests
          + ScopeWindows
          + """

            public static class GrowingProbe
            {
                private static int Calls;

                public static string Measure(IServiceProvider root)
                {
                    try
                    {
                        _ = ScopeWindows.Measure("growing", root.GetRequiredService<IServiceScopeFactory>(), static _ => new byte[Calls++], cap: 3);
                        return $"{Calls}|settled";
                    }
                    catch (InvalidOperationException exception)
                    {
                        return $"{Calls}|{exception.Message}";
                    }
                }
            }
            """,
            cancellationToken
        );
        await using var provider = BuildProvider(host, HostRuntimeTests.Registrations(host));

        var result = Call<string>(host, "Sample.GrowingProbe", "Measure", provider);
        var separator = result.IndexOf('|', StringComparison.Ordinal);
        var scopes = int.Parse(result[..separator], System.Globalization.CultureInfo.InvariantCulture);
        var message = result[( separator + 1 )..];

        var match = System.Text.RegularExpressions.Regex.Match(
            message,
            @"^growing: no two consecutive windows of 1000 scopes allocated the same, and no more than every window before them, in 3 windows; the last two allocated (\d+) B and (\d+) B, and the smallest (\d+) B\.$"
        );
        await Assert.That(match.Success).IsTrue().Because(message);
        var previous = long.Parse(match.Groups[1].Value, System.Globalization.CultureInfo.InvariantCulture);
        var last = long.Parse(match.Groups[2].Value, System.Globalization.CultureInfo.InvariantCulture);
        var smallest = long.Parse(match.Groups[3].Value, System.Globalization.CultureInfo.InvariantCulture);
        await Assert.That(previous).IsGreaterThan(1_500_000L);
        await Assert.That(last - previous).IsEqualTo(1_000L * 1_000);
        await Assert.That(previous - smallest).IsEqualTo(1_000L * 1_000);
        await Assert.That(scopes).IsEqualTo(3 * 1_000).Because(message);
    }

    [Test]
    public async Task A_Scope_Window_Measurement_Does_Not_Settle_On_Two_Equal_Windows_Above_An_Earlier_One(CancellationToken cancellationToken)
    {
        // The build runners' failure: a scenario's second and third windows allocated the same bytes above its first. Here every scope of
        // windows two and three allocates one more object (three pointers on 64-bit, with the object header), and no other scope does, so
        // those two windows agree on 1,000 objects more than the first. The helper goes on to windows four and five, which agree on the
        // first window's bytes, and returns all five.
        var host = await CompileHostAsync(
            Requests
          + ScopeWindows
          + """

            public static class PlateauProbe
            {
                private static int Calls;

                public static long[] Measure(IServiceProvider root) =>
                    ScopeWindows.Measure(
                        "plateau",
                        root.GetRequiredService<IServiceScopeFactory>(),
                        static services => Calls++ / ScopeWindows.Scopes is 1 or 2 ? new object() : services
                    );
            }
            """,
            cancellationToken
        );
        await using var provider = BuildProvider(host, HostRuntimeTests.Registrations(host));

        var windows = Call<long[]>(host, "Sample.PlateauProbe", "Measure", provider);

        var sequence = string.Join(", ", windows);
        await Assert.That(windows.Length).IsGreaterThanOrEqualTo(5).Because(sequence);
        await Assert.That(windows[1] - windows[^1]).IsEqualTo(1_000L * 3 * IntPtr.Size).Because(sequence);
        await Assert.That(windows[2]).IsEqualTo(windows[1]).Because(sequence);
        await Assert.That(windows[^2]).IsEqualTo(windows[^1]).Because(sequence);
        await Assert.That(windows[^1]).IsEqualTo(windows.Min()).Because(sequence);
    }

    [Test]
    public async Task FrozenDictionary_Dispatch_Allocates_Nothing_After_Warm_Up(CancellationToken cancellationToken)
    {
        var count = HostEmitter.DispatchThreshold + 1;
        var last = $"R{count - 1:00}";
        var host = await CompileHostAsync(
            HostGeneratorTests.ManyRequests(count)
          + $$"""

              public static class Probe
              {
                  public static long[] Measure(IServiceProvider services)
                  {
                      ISender sender = services.GetRequiredService<KeryxMediator>();
                      var first = new R00(1);
                      var last = new {{last}}(1);
                      var results = new long[2];
                      results[0] = Region(() => sender.Send(first));
                      results[1] = Region(() => sender.Send(last));
                      return results;
                  }

                  private static long Region(Func<ValueTask<int>> send)
                  {
                      _ = send().Result;
                      var smallest = long.MaxValue;
                      for (var repeat = 0; repeat < 5; repeat++)
                      {
                          var before = GC.GetAllocatedBytesForCurrentThread();
                          for (var i = 0; i < 1_000; i++)
                          {
                              var task = send();
                              _ = task.IsCompletedSuccessfully ? task.Result : throw new InvalidOperationException();
                          }

                          smallest = Math.Min(smallest, GC.GetAllocatedBytesForCurrentThread() - before);
                      }

                      return smallest;
                  }
              }
              """,
            cancellationToken
        );
        await using var provider = BuildProvider(host);
        await using var scope = provider.CreateAsyncScope();

        await Assert.That(host.GetType("Sample.KeryxMediator")!.GetField("__requestTypes", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static)).IsNotNull();
        await Assert.That(Call<long[]>(host, "Sample.Probe", "Measure", scope.ServiceProvider)).IsEquivalentTo([0L, 0L]);
    }
}
