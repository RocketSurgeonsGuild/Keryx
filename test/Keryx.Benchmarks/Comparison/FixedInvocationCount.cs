using System.Collections.Immutable;
using BenchmarkDotNet.Configs;
using BenchmarkDotNet.Engines;
using BenchmarkDotNet.Environments;
using BenchmarkDotNet.Jobs;
using BenchmarkDotNet.Order;
using BenchmarkDotNet.Reports;
using BenchmarkDotNet.Running;

namespace Keryx.Benchmarks.Comparison;

/// <summary>
///     Gives the NativeAOT jobs of the direct call's synchronous publishes (<see cref="PublishTo1.Baseline" />, owner decision 39,
///     open-questions-v1 OQ-77; <see cref="PublishTo25.Baseline" />, <see cref="PublishTo50.Baseline" /> and
///     <see cref="PublishTo100.Baseline" />, owner decision 52, OQ-81) a fixed invocation count, so a full NativeAOT run measures every
///     benchmark with no manual step. <see cref="PublishTo1.Baseline" /> is a call to a handler that returns <c>default</c>:
///     BenchmarkDotNet 0.15.8's pilot stage measures its first 16 calls as 0 ns and throws an <see cref="OverflowException" />, and a fixed
///     invocation count skips the pilot. The publishes to 25, 50 and 100 handlers have the same shape; their pilot measured them in the
///     third full run, and the fixed count is a safeguard against the same failure. Every other benchmark and job keeps its settings: a
///     JIT job (whose pilot measures it), a job that is not <see cref="RunStrategy.Throughput" /> (the Dry job runs one invocation and no
///     pilot) and a job that already sets an invocation count (<c>--invocationCount</c>) are left as they are.
/// </summary>
/// <remarks>
///     BenchmarkDotNet has no per-case job hook, but every benchmark case of a type passes through the config's orderer
///     (<see cref="IOrderer.GetExecutionOrder" />) before it is built and run, so this orderer replaces those cases there. The
///     replacements' jobs differ from their classes' other cases in the invocation count, which would put each in a logical group of its
///     own (the default logical group key includes the job), leaving the class's other rows without a baseline. So every key and every
///     summary order is computed from the original cases, through <see cref="DefaultOrderer" />, and mapped back: each row sits in its
///     class's group, in its declared place, and is the baseline its class's ratios are computed against.
/// </remarks>
internal sealed class FixedInvocationCount : IOrderer
{
    /// <summary>
    ///     Calls per iteration, about what decision 32's pilot chose for the benchmark when it could still measure it (158,640,064 calls
    ///     per 200 ms iteration, with the verification probe in the call); a multiple of the default unroll factor, 16.
    /// </summary>
    public const long PublishTo1BaselineInvocationCount = 160_000_000;

    /// <summary>
    ///     Calls per iteration, about what the third full run's NativeAOT pilot chose (114,758,688 calls per 200 ms iteration); a multiple
    ///     of 16.
    /// </summary>
    public const long PublishTo25BaselineInvocationCount = 115_000_000;

    /// <summary>
    ///     Calls per iteration, about what the third full run's NativeAOT pilot chose (115,062,864 calls per 200 ms iteration); a multiple
    ///     of 16.
    /// </summary>
    public const long PublishTo50BaselineInvocationCount = 115_000_000;

    /// <summary>
    ///     Calls per iteration, about what the third full run's NativeAOT pilot chose (1,252,912 calls per 200 ms iteration); a multiple of
    ///     16.
    /// </summary>
    public const long PublishTo100BaselineInvocationCount = 1_250_000;

    public static readonly FixedInvocationCount Instance = new();

    private readonly IOrderer _inner = DefaultOrderer.Instance;
    private readonly Dictionary<BenchmarkCase, BenchmarkCase> _originals = new(ReferenceEqualityComparer.Instance);
    private readonly Dictionary<BenchmarkCase, BenchmarkCase> _replacements = new(ReferenceEqualityComparer.Instance);
    private readonly Lock _lock = new();

    private FixedInvocationCount() { }

    public bool SeparateLogicalGroups => _inner.SeparateLogicalGroups;

    /// <summary>
    ///     The fixed invocation count <paramref name="benchmarkCase" /> gets, or <see langword="null" /> when it keeps its job: the
    ///     <c>Baseline</c> of <see cref="PublishTo1" />, <see cref="PublishTo25" />, <see cref="PublishTo50" /> or
    ///     <see cref="PublishTo100" /> in a NativeAOT <see cref="RunStrategy.Throughput" /> job with no invocation count of its own.
    /// </summary>
    public static long? InvocationCountFor(BenchmarkCase benchmarkCase) =>
        benchmarkCase.Descriptor.WorkloadMethod.Name == nameof(PublishTo1.Baseline)
     && benchmarkCase.Job.Environment.Runtime is NativeAotRuntime
     && benchmarkCase.Job.Run.RunStrategy == RunStrategy.Throughput
     && !benchmarkCase.Job.HasValue(RunMode.InvocationCountCharacteristic)
            ? BaselineInvocationCount(benchmarkCase.Descriptor.Type)
            : null;

    private static long? BaselineInvocationCount(Type type) =>
        type == typeof(PublishTo1) ? PublishTo1BaselineInvocationCount
        : type == typeof(PublishTo25) ? PublishTo25BaselineInvocationCount
        : type == typeof(PublishTo50) ? PublishTo50BaselineInvocationCount
        : type == typeof(PublishTo100) ? PublishTo100BaselineInvocationCount
        : null;

    public IEnumerable<BenchmarkCase> GetExecutionOrder(
        ImmutableArray<BenchmarkCase> benchmarksCase,
        IEnumerable<BenchmarkLogicalGroupRule>? order = null
    ) => _inner.GetExecutionOrder(benchmarksCase, order).Select(Replace).ToArray();

    public IEnumerable<BenchmarkCase> GetSummaryOrder(ImmutableArray<BenchmarkCase> benchmarksCases, Summary summary) =>
        _inner.GetSummaryOrder(Originals(benchmarksCases), summary).Select(Replacement).ToArray();

    public string? GetHighlightGroupKey(BenchmarkCase benchmarkCase) => _inner.GetHighlightGroupKey(Original(benchmarkCase));

    public string? GetLogicalGroupKey(ImmutableArray<BenchmarkCase> allBenchmarksCases, BenchmarkCase benchmarkCase) =>
        _inner.GetLogicalGroupKey(Originals(allBenchmarksCases), Original(benchmarkCase));

    public IEnumerable<IGrouping<string, BenchmarkCase>> GetLogicalGroupOrder(
        IEnumerable<IGrouping<string, BenchmarkCase>> logicalGroups,
        IEnumerable<BenchmarkLogicalGroupRule>? order = null
    ) => _inner.GetLogicalGroupOrder(logicalGroups, order);

    private BenchmarkCase Replace(BenchmarkCase benchmarkCase)
    {
        if (InvocationCountFor(benchmarkCase) is not { } invocationCount) return benchmarkCase;
        lock (_lock)
        {
            if (_replacements.TryGetValue(benchmarkCase, out var existing)) return existing;
            var job = benchmarkCase.Job.WithInvocationCount(invocationCount).Freeze();
            var replacement = BenchmarkCase.Create(benchmarkCase.Descriptor, job, benchmarkCase.Parameters, benchmarkCase.Config);
            _replacements.Add(benchmarkCase, replacement);
            _originals.Add(replacement, benchmarkCase);
            return replacement;
        }
    }

    private BenchmarkCase Original(BenchmarkCase benchmarkCase)
    {
        lock (_lock) return _originals.GetValueOrDefault(benchmarkCase, benchmarkCase);
    }

    private BenchmarkCase Replacement(BenchmarkCase benchmarkCase)
    {
        lock (_lock) return _replacements.GetValueOrDefault(benchmarkCase, benchmarkCase);
    }

    private ImmutableArray<BenchmarkCase> Originals(ImmutableArray<BenchmarkCase> benchmarkCases) => [.. benchmarkCases.Select(Original)];
}
