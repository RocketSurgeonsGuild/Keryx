using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using BenchmarkDotNet.Attributes;
using Keryx.Benchmarks.Common;

namespace Keryx.Benchmarks.Comparison;

/// <summary>
///     <c>Keryx.Benchmarks --verify</c>: calls every comparison benchmark twice (cold, then warm) with <see cref="Probe" /> on and checks its
///     result (a real-world scenario's <see cref="Pong" />: id and name) and the number of probe hits (handler and behavior calls; in the
///     real-world scenarios also validator calls, repository lookups, SQLite queries and formatted log messages) against the scenario's
///     <see cref="ExpectAttribute" />, so a library that is not configured to run the scenario's behaviors fails here instead of looking fast
///     in the results. The same check runs in the NativeAOT build (this project published with NativeAOT and run with <c>--verify</c>), where a
///     subject that is n/a under NativeAOT (<see cref="NativeAot" />) is reported and skipped instead of called. Each dispatch-scaling benchmark
///     (<see cref="DispatchScaleBenchmark" />) also runs its whole request sequence once, and every handler's hits must match its request
///     type's count in the sequence (<see cref="CheckSequenceAsync" />). Under the JIT it also checks that the call site of
///     <c>SendSyncDepth0.Keryx_Intercepted</c> is intercepted (<see cref="CheckInterceptionAsync" />), which the hit counts cannot show.
/// </summary>
internal static class Verification
{
    /// <summary>
    ///     Every comparison scenario, listed rather than found by scanning the assembly so the NativeAOT build can call them without trim
    ///     warnings. <see cref="ScenarioListValidator" /> fails a benchmark run that finds a <see cref="ComparisonBenchmark" /> missing here.
    /// </summary>
    public static readonly IReadOnlyList<Scenario> Scenarios =
    [
        Scenario.Of<DispatchScale1000>(),
        Scenario.Of<DispatchScale20>(),
        Scenario.Of<DispatchScale50>(),
        Scenario.Of<HandlerShapesBehaviors>(),
        Scenario.Of<HandlerShapesBehaviorsScopePerRequest>(),
        Scenario.Of<HandlerShapesPublish1ScopePerRequest>(),
        Scenario.Of<HandlerShapesPublish5ScopePerRequest>(),
        Scenario.Of<PublishTo1>(),
        Scenario.Of<PublishTo100>(),
        Scenario.Of<PublishTo25>(),
        Scenario.Of<PublishTo5>(),
        Scenario.Of<PublishTo50>(),
        Scenario.Of<RealWorldBehaviors>(),
        Scenario.Of<RealWorldBehaviorsScopePerRequest>(),
        Scenario.Of<RealWorldPing>(),
        Scenario.Of<RealWorldPingScopePerRequest>(),
        Scenario.Of<RealWorldPublish100ScopePerRequest>(),
        Scenario.Of<RealWorldPublish1ScopePerRequest>(),
        Scenario.Of<RealWorldPublish25ScopePerRequest>(),
        Scenario.Of<RealWorldPublish50ScopePerRequest>(),
        Scenario.Of<RealWorldPublish5ScopePerRequest>(),
        Scenario.Of<RealWorldPublishAsync1>(),
        Scenario.Of<RealWorldPublishAsync100>(),
        Scenario.Of<RealWorldPublishAsync25>(),
        Scenario.Of<RealWorldPublishAsync5>(),
        Scenario.Of<RealWorldPublishAsync50>(),
        Scenario.Of<RealWorldPublishBehavior100ScopePerRequest>(),
        Scenario.Of<RealWorldPublishBehavior1ScopePerRequest>(),
        Scenario.Of<RealWorldPublishBehavior25ScopePerRequest>(),
        Scenario.Of<RealWorldPublishBehavior50ScopePerRequest>(),
        Scenario.Of<RealWorldPublishBehavior5ScopePerRequest>(),
        Scenario.Of<RealWorldPublishParallel1>(),
        Scenario.Of<RealWorldPublishParallel100>(),
        Scenario.Of<RealWorldPublishParallel25>(),
        Scenario.Of<RealWorldPublishParallel5>(),
        Scenario.Of<RealWorldPublishParallel50>(),
        Scenario.Of<RealWorldSqlite>(),
        Scenario.Of<ReferencedShapesBehaviors>(),
        Scenario.Of<ReferencedShapesBehaviorsScopePerRequest>(),
        Scenario.Of<ReferencedShapesPublish1ScopePerRequest>(),
        Scenario.Of<ReferencedShapesPublish5ScopePerRequest>(),
        Scenario.Of<SendSyncDepth0>(),
        Scenario.Of<SendSyncDepth1>(),
        Scenario.Of<SendSyncDepth3>(),
        Scenario.Of<SendSyncDepth8>(),
        Scenario.Of<SendUnitYieldTask>(),
        Scenario.Of<SendUnitYieldValueTask>(),
        Scenario.Of<SendYieldDepth0>(),
        Scenario.Of<SendYieldDepth1>(),
        Scenario.Of<SendYieldDepth3>(),
        Scenario.Of<SendYieldDepth8>(),
        Scenario.Of<StreamDepth0>(),
        Scenario.Of<StreamDepth3>(),
    ];

    public static async Task<int> RunAsync()
    {
        Probe.EnsureCounting();

        var runtime = NativeAot.IsActive ? "NativeAOT" : "JIT";
        var failures = new List<string>();
        var notApplicable = new List<(string Benchmark, string Scenario, string Reason)>();
        var checkedCount = 0;
        if (await CheckInterceptionAsync() is { } interception)
        {
            failures.Add(interception);
        }

        foreach (var scenario in Scenarios.OrderBy(static scenario => scenario.Type.Name, StringComparer.Ordinal))
        {
            var expect = scenario.Type.GetCustomAttribute<ExpectAttribute>()
             ?? throw new InvalidOperationException($"{scenario.Type.Name} has no [Expect].");
            var benchmark = scenario.Create();
            benchmark.CreateSubjects();
            try
            {
                foreach (var method in scenario.Benchmarks)
                {
                    if (NativeAot.IsActive && NativeAot.NotApplicable(method.Name) is { } reason)
                    {
                        notApplicable.Add((method.Name, scenario.Type.Name, reason));
                        continue;
                    }

                    var isBaseline = method.GetCustomAttribute<BenchmarkAttribute>()!.Baseline;
                    var hits = isBaseline && expect.BaselineHits >= 0 ? expect.BaselineHits : expect.Hits;
                    for (var run = 0; run < 2; run++)
                    {
                        _ = Probe.Take();
                        try
                        {
                            var (result, name) = await InvokeAsync(benchmark, method);
                            var actualHits = Probe.Take();
                            if (result != expect.Result || name != expect.Name || actualHits != hits)
                            {
                                failures.Add(
                                    $"{scenario.Type.Name}.{method.Name} (call {run + 1}): result {result} {name}, expected {expect.Result} {expect.Name}; hits {actualHits}, expected {hits}"
                                );
                            }
                        }
                        catch (Exception exception)
                        {
                            var thrown = exception is TargetInvocationException { InnerException: { } inner } ? inner : exception;
                            failures.Add($"{scenario.Type.Name}.{method.Name} (call {run + 1}): threw {thrown}");
                            break;
                        }
                    }

                    if (benchmark is DispatchScaleBenchmark dispatch)
                    {
                        failures.AddRange(await CheckSequenceAsync(dispatch, method, expect));
                    }

                    checkedCount++;
                }
            }
            finally
            {
                benchmark.Cleanup();
            }
        }

        foreach (var subject in notApplicable.GroupBy(static skipped => (skipped.Benchmark, skipped.Reason)))
        {
            Console.WriteLine($"n/a under NativeAOT: {subject.Key.Benchmark} in {subject.Count()} scenarios. {subject.Key.Reason}");
        }

        foreach (var failure in failures)
        {
            Console.Error.WriteLine("FAILED: " + failure);
        }

        var skipped = notApplicable.Count == 0 ? "" : $", {notApplicable.Count} n/a";
        var outcome = failures.Count == 0 ? "all passed" : $"{failures.Count} failed";
        Console.WriteLine($"Verified {checkedCount} comparison benchmarks ({runtime}{skipped}): {outcome}.");
        return failures.Count == 0 ? 0 : 1;
    }

    /// <summary>
    ///     <c>SendSyncDepth0.Keryx_Intercepted</c> measures a call that the Keryx host's generated interceptor routes to the typed overload
    ///     (owner decision 61), and its hits are those of generic dispatch, so a build whose <c>InterceptorsNamespaces</c> lost
    ///     <c>Keryx.Generated</c> (or whose <c>KeryxInterceptCalls</c> is false) would measure generic dispatch unnoticed. This calls the same
    ///     call site with a receiver that is not the host's mediator, which the interceptor gives the interface call, and checks that the
    ///     interceptors' class is on the receiver's call stack. It finds it only through the non-inlined fallback helper
    ///     (<c>__Send0Fallback</c>, owner decision 65) that makes that call: the interceptor is <c>AggressiveInlining</c>, which optimized
    ///     code inlines and a stack trace's text leaves out even at Tier 0, where it is still a frame. Under the JIT only: whether the call is
    ///     intercepted is decided when the host compiles, the same for both runtimes.
    /// </summary>
    private static async Task<string?> CheckInterceptionAsync()
    {
        if (NativeAot.IsActive)
        {
            return null;
        }

        var receiver = new StackRecorder();
        _ = await KeryxHost.Intercepted.Send(receiver, new KeryxHost.Ping0(1));
        return receiver.Stack?.Contains("KeryxInterceptors", StringComparison.Ordinal) == true
            ? null
            : "SendSyncDepth0.Keryx_Intercepted: the call in Keryx.Benchmarks.KeryxHost's Intercepted.Send is not intercepted (no generated "
            + "interceptor on the call stack), so the row would measure generic dispatch; call stack:" + Environment.NewLine + receiver.Stack;
    }

    /// <summary>An <c>IMediator</c> that keeps the call stack of the last <c>Send</c> it receives, for <see cref="CheckInterceptionAsync" />.</summary>
    private sealed class StackRecorder : Keryx.IMediator
    {
        public string? Stack { get; private set; }

        public ValueTask<TResponse> Send<TResponse>(Keryx.IRequest<TResponse> request, CancellationToken cancellationToken = default)
        {
            Stack = Environment.StackTrace;
            return new(default(TResponse)!);
        }

        public ValueTask Send(Keryx.IRequest request, CancellationToken cancellationToken = default)
        {
            Stack = Environment.StackTrace;
            return default;
        }

        public IAsyncEnumerable<TItem> Stream<TItem>(Keryx.IRequest<IAsyncEnumerable<TItem>> request, CancellationToken cancellationToken = default) =>
            throw new NotSupportedException();

        public IAsyncEnumerable<TItem> Stream<TResponse, TItem>(Keryx.IRequest<TResponse> request, CancellationToken cancellationToken = default) =>
            throw new NotSupportedException();

        public ValueTask<TResult> Send<TResult, T1>(Keryx.IRequest<Keryx.Kesult<TResult, T1>> request, CancellationToken cancellationToken = default) =>
            throw new NotSupportedException();

        public ValueTask<TResult> Send<TResult, T1, T2>(Keryx.IRequest<Keryx.Kesult<TResult, T1, T2>> request, CancellationToken cancellationToken = default) =>
            throw new NotSupportedException();

        public ValueTask<TResult> Send<TResult, T1, T2, T3>(Keryx.IRequest<Keryx.Kesult<TResult, T1, T2, T3>> request, CancellationToken cancellationToken = default) =>
            throw new NotSupportedException();

        public ValueTask<TResult> Send<TResult, T1, T2, T3, T4>(Keryx.IRequest<Keryx.Kesult<TResult, T1, T2, T3, T4>> request, CancellationToken cancellationToken = default) =>
            throw new NotSupportedException();

        public ValueTask<TResult> Send<TResult, T1, T2, T3, T4, T5>(Keryx.IRequest<Keryx.Kesult<TResult, T1, T2, T3, T4, T5>> request, CancellationToken cancellationToken = default) =>
            throw new NotSupportedException();

        public ValueTask<TResult> Send<TResult, T1, T2, T3, T4, T5, T6>(Keryx.IRequest<Keryx.Kesult<TResult, T1, T2, T3, T4, T5, T6>> request, CancellationToken cancellationToken = default) =>
            throw new NotSupportedException();

        public ValueTask<TResult> Send<TResult, T1, T2, T3, T4, T5, T6, T7>(Keryx.IRequest<Keryx.Kesult<TResult, T1, T2, T3, T4, T5, T6, T7>> request, CancellationToken cancellationToken = default) =>
            throw new NotSupportedException();

        public ValueTask<TResult> Send<TResult, T1, T2, T3, T4, T5, T6, T7, T8>(Keryx.IRequest<Keryx.Kesult<TResult, T1, T2, T3, T4, T5, T6, T7, T8>> request, CancellationToken cancellationToken = default) =>
            throw new NotSupportedException();

        public ValueTask Publish<TNotification>(TNotification notification, CancellationToken cancellationToken = default)
            where TNotification : Keryx.INotification =>
            throw new NotSupportedException();
    }

    /// <summary>
    ///     A dispatch-scaling benchmark (owner decision 54) over its whole request sequence, once from the start: every call returns the
    ///     expected result and reaches the handler of its own request type (each handler passes its own number to
    ///     <see cref="Probe.Hit(int)" />, read back per call with <see cref="Probe.TakeLastHandler" />), and each handler is hit exactly as
    ///     often as its request type appears in the sequence, so a library that sends a request to another type's handler fails here, even
    ///     when two crossed types appear equally often.
    /// </summary>
    private static async Task<List<string>> CheckSequenceAsync(DispatchScaleBenchmark benchmark, MethodInfo method, ExpectAttribute expect)
    {
        var failures = new List<string>();
        var name = $"{benchmark.GetType().Name}.{method.Name} (sequence)";
        var expected = new int[Probe.MaxHandler + 1];
        foreach (var handler in benchmark.Handlers)
        {
            expected[handler]++;
        }

        benchmark.Rewind();
        _ = Probe.Take();
        _ = Probe.TakeHandlers();
        try
        {
            var crossed = 0;
            for (var call = 0; call < benchmark.Handlers.Length; call++)
            {
                _ = Probe.TakeLastHandler();
                var (result, _) = await InvokeAsync(benchmark, method);
                if (result != expect.Result)
                {
                    failures.Add($"{name}: call {call + 1} returned {result}, expected {expect.Result}");
                    break;
                }

                // Rewind set the position to 0, so call i sends a request of type Handlers[i].
                var hit = Probe.TakeLastHandler();
                if (hit != benchmark.Handlers[call] && crossed++ < 5)
                {
                    failures.Add($"{name}: call {call + 1}: request of type {benchmark.Handlers[call]} reached handler {hit}");
                }
            }

            if (crossed > 5)
            {
                failures.Add($"{name}: {crossed} calls in all reached another type's handler");
            }
        }
        catch (Exception exception)
        {
            var thrown = exception is TargetInvocationException { InnerException: { } inner } ? inner : exception;
            failures.Add($"{name}: threw {thrown}");
            return failures;
        }

        var total = Probe.Take();
        if (total != benchmark.Handlers.Length * expect.Hits)
        {
            failures.Add($"{name}: {total} hits over {benchmark.Handlers.Length} calls, expected {benchmark.Handlers.Length * expect.Hits}");
        }

        var actual = Probe.TakeHandlers();
        var wrong = Enumerable.Range(1, Probe.MaxHandler).Where(handler => actual[handler] != expected[handler]).ToList();
        if (wrong.Count > 0)
        {
            var shown = string.Join(", ", wrong.Take(5).Select(handler => $"handler {handler} hit {actual[handler]}, expected {expected[handler]}"));
            failures.Add($"{name}: {wrong.Count} handlers hit the wrong number of times ({shown}{( wrong.Count > 5 ? ", ..." : "" )})");
        }

        benchmark.Rewind();
        return failures;
    }

    private static async ValueTask<(int Result, string? Name)> InvokeAsync(ComparisonBenchmark benchmark, MethodInfo method) =>
        method.Invoke(benchmark, null) switch
        {
            ValueTask<int> value => (await value, null),
            Task<int> task => (await task, null),
            ValueTask<Pong> pong => Read(await pong),
            Task<Pong> pong => Read(await pong),
            ValueTask value => (await Done(value), null),
            Task task => (await Done(new ValueTask(task)), null),
            var other => throw new InvalidOperationException($"{method.Name} returned {other?.GetType().Name ?? "null"}."),
        };

    private static (int Result, string? Name) Read(Pong pong) => (pong.Id, pong.Name);

    private static async ValueTask<int> Done(ValueTask task)
    {
        await task;
        return -1;
    }


    /// <summary>A comparison scenario: its type, how to create it, and its <c>[Benchmark]</c> methods in name order.</summary>
    internal sealed class Scenario
    {
        private readonly Func<ComparisonBenchmark> _create;

        private Scenario(Type type, Func<ComparisonBenchmark> create, IReadOnlyList<MethodInfo> benchmarks)
        {
            Type = type;
            _create = create;
            Benchmarks = benchmarks;
        }

        public Type Type { get; }
        public IReadOnlyList<MethodInfo> Benchmarks { get; }

        public ComparisonBenchmark Create() => _create();

        /// <summary>
        ///     The annotation keeps <typeparamref name="T" />'s public methods (the benchmarks) for reflection in a trimmed or NativeAOT build.
        /// </summary>
        public static Scenario Of<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicMethods)] T>()
            where T : ComparisonBenchmark, new() =>
            new(
                typeof(T),
                static () => new T(),
                [
                    .. typeof(T)
                      .GetMethods()
                      .Where(static method => method.IsDefined(typeof(BenchmarkAttribute)))
                      .OrderBy(static method => method.Name, StringComparer.Ordinal),
                ]
            );
    }
}
