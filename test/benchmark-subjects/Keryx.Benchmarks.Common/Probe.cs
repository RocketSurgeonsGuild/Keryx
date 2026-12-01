using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace Keryx.Benchmarks.Common;

/// <summary>
///     Counts handler and behavior calls during <c>Keryx.Benchmarks --verify</c>, which checks that every subject really runs the
///     scenario's handlers and behaviors (ADR 0001, Benchmarks). In an ordinary build, <see cref="Enabled" /> is read once, from an
///     <see cref="AppContext" /> switch only the verify run sets (under the JIT and in the NativeAOT publish). The builds BenchmarkDotNet
///     makes (JIT and NativeAOT) have no probe (owner decisions 34 and 62, open-questions-v1 OQ-73 and OQ-89): the benchmark runner sets the
///     MSBuild property <c>KeryxBenchmarksProbe=false</c> in its own environment before BenchmarkDotNet builds. Every other build of the
///     benchmark subjects defines <c>KERYX_BENCHMARKS_PROBE</c> (<c>test/benchmark-subjects/Directory.Build.props</c>), and
///     <see cref="Hit()" /> and <see cref="Hit(int)" /> are <see cref="ConditionalAttribute" /> methods of that symbol, so without it the
///     compiler drops every call of them, in each calling project, and no measured handler or behavior calls the probe: under NativeAOT
///     even an empty call kept ILC from inlining the handler or behavior into its caller. Without the symbol <see cref="Enabled" /> is a
///     <c>const</c> <c>false</c> too. A NativeAOT build could not fold the <c>static readonly</c> field: it has no tiers and cannot run this
///     class's static constructor at compile time.
/// </summary>
public static class Probe
{
    /// <summary>The <see cref="AppContext" /> switch that turns the probe on. Set it before anything touches <see cref="Probe" />.</summary>
    public const string SwitchName = "Keryx.Benchmarks.Probe";

    /// <summary>The highest handler number <see cref="Hit(int)" /> takes: the largest dispatch-scaling host has 1,000 request types.</summary>
    public const int MaxHandler = 1000;

    private static int _hits;

#if KERYX_BENCHMARKS_PROBE
    // Calls per handler number (index 0 unused), for the dispatch-scaling scenarios (owner decision 54).
    private static readonly int[] HandlerHits = new int[MaxHandler + 1];

    // The handler number of the last Hit(int) (0 after TakeLastHandler), so --verify can check which handler each single call reached.
    private static int _lastHandler;
#endif

#if !KERYX_BENCHMARKS_PROBE
    /// <summary>Whether calls are counted: never in a build without <c>KERYX_BENCHMARKS_PROBE</c> (the benchmark builds).</summary>
    public const bool Enabled = false;
#else
    /// <summary>Whether calls are counted (only in a verify run).</summary>
    public static readonly bool Enabled = AppContext.TryGetSwitch(SwitchName, out var enabled) && enabled;
#endif

    /// <summary>
    ///     Records one handler or behavior call. A call compiled without <c>KERYX_BENCHMARKS_PROBE</c> (with
    ///     <c>KeryxBenchmarksProbe=false</c>, the benchmark builds) is removed by the compiler, arguments included.
    /// </summary>
    [Conditional("KERYX_BENCHMARKS_PROBE")]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void Hit()
    {
#if KERYX_BENCHMARKS_PROBE
        if (Enabled)
        {
            Interlocked.Increment(ref _hits);
        }
#endif
    }

    /// <summary>
    ///     Records one call of the handler numbered <paramref name="handler" /> (1 to <see cref="MaxHandler" />), counted both in the total
    ///     <see cref="Take" /> reads and per handler (<see cref="TakeHandlers" />): the dispatch-scaling scenarios' handlers (owner decision 54)
    ///     each pass their own number, so <c>--verify</c> can check that every request reached its own handler. Removed by the compiler where
    ///     it is called, like <see cref="Hit()" />, in a build without <c>KERYX_BENCHMARKS_PROBE</c>.
    /// </summary>
    [Conditional("KERYX_BENCHMARKS_PROBE")]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void Hit(int handler)
    {
#if !KERYX_BENCHMARKS_PROBE
        _ = handler;
#else
        if (Enabled)
        {
            Interlocked.Increment(ref _hits);
            Interlocked.Increment(ref HandlerHits[handler]);
            Interlocked.Exchange(ref _lastHandler, handler);
        }
#endif
    }

    /// <summary>
    ///     Whether this build has no probe (built without <c>KERYX_BENCHMARKS_PROBE</c>, under <c>KeryxBenchmarksProbe=false</c>, as the
    ///     builds BenchmarkDotNet makes are). Every comparison benchmark's <c>[GlobalSetup]</c> fails unless it is true, so a benchmark run
    ///     (the CI Dry jobs included, JIT and NativeAOT) fails when the property does not reach BenchmarkDotNet's build. A method rather than a
    ///     <c>const</c>, which would make the caller's other branch unreachable (CS0162, an error here).
    /// </summary>
    public static bool IsCompiledOut()
    {
#if !KERYX_BENCHMARKS_PROBE
        return true;
#else
        return false;
#endif
    }

    /// <summary>Returns the calls recorded since the last call and starts counting again.</summary>
    public static int Take() => Interlocked.Exchange(ref _hits, 0);

    /// <summary>
    ///     Returns the calls of each handler number recorded by <see cref="Hit(int)" /> since the last call (index <c>i</c> holds handler
    ///     <c>i</c>'s; index 0 is always 0) and starts counting them again. Empty in a build without the probe.
    /// </summary>
    public static int[] TakeHandlers()
    {
#if !KERYX_BENCHMARKS_PROBE
        return [];
#else
        var hits = new int[MaxHandler + 1];
        for (var handler = 0; handler < hits.Length; handler++)
        {
            hits[handler] = Interlocked.Exchange(ref HandlerHits[handler], 0);
        }

        return hits;
#endif
    }

    /// <summary>
    ///     Returns the number of the handler the last <see cref="Hit(int)" /> since the previous call recorded (0 when there was none) and
    ///     clears it: <c>--verify</c> clears it before each call of a dispatch-scaling sequence and reads it after, so a dispatch that sends
    ///     one request type to another type's handler fails even when the two types appear equally often. Always 0 in a build without the
    ///     probe.
    /// </summary>
    public static int TakeLastHandler()
    {
#if !KERYX_BENCHMARKS_PROBE
        return 0;
#else
        return Interlocked.Exchange(ref _lastHandler, 0);
#endif
    }

    /// <summary>
    ///     Throws unless calls are being counted: the probe must be compiled in (no <c>KeryxBenchmarksProbe=false</c>) and its switch set.
    ///     A method rather than a read of <see cref="Enabled" /> at the call site, which would be a constant in a build without the probe.
    /// </summary>
    public static void EnsureCounting()
    {
#if !KERYX_BENCHMARKS_PROBE
        throw new InvalidOperationException(
            "This build has no verification probe (KeryxBenchmarksProbe=false); build without it to verify."
        );
#else
        if (!Enabled)
        {
            throw new InvalidOperationException($"Set the {SwitchName} AppContext switch before verifying.");
        }
#endif
    }
}
