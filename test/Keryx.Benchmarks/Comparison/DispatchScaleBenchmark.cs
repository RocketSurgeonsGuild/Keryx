namespace Keryx.Benchmarks.Comparison;

/// <summary>
///     The base of the dispatch-scaling scenarios (owner decision 54; DispatchScaleBenchmarks.cs, written by
///     test/benchmark-subjects/GenerateDispatchScale.cs): hosts with 20, 50 and 1,000 request types (owner decision 68 dropped 100), one
///     project per library and size (test/benchmark-subjects/Keryx.Benchmarks.Dispatch{N}.*), each type with its own synchronous handler
///     doing the same work, so only the dispatch differs. Every benchmark sends the next request of <see cref="DispatchSequence" />'s
///     sequence through the library's generic entry point, so the branch predictor cannot learn one target; one request per call, so the
///     times are per call. The derived class builds its size's containers (<see cref="Subjects.Dispatch" />), which no other scenario
///     builds, and its request arrays, in setup.
/// </summary>
public abstract class DispatchScaleBenchmark : ComparisonBenchmark
{
    private int _next;

    /// <summary>The number of request types (and handlers) of this scenario's hosts.</summary>
    internal abstract int Size { get; }

    /// <summary>The handler numbers (1 to <see cref="Size" />) of the requests, in send order: <see cref="DispatchSequence.Handlers" />.</summary>
    internal int[] Handlers { get; private set; } = [];

    /// <summary>Starts the sequence again from its first request (<c>--verify</c> runs the whole sequence once from there).</summary>
    internal void Rewind() => _next = 0;

    private protected sealed override void Resolve(Subjects subjects)
    {
        Handlers = DispatchSequence.Handlers(Size);
        ResolveDispatch(subjects);
        Rewind();
    }

    /// <summary>Builds this size's containers and the request arrays (<see cref="Sequence{T}" />).</summary>
    private protected abstract void ResolveDispatch(Subjects subjects);

    /// <summary>The position of the next request in the sequence, wrapping after the last.</summary>
    private protected int Next() => _next++ & DispatchSequence.Mask;

    /// <summary>One library's requests for the sequence: <paramref name="create" /> called with each handler number and the request value.</summary>
    private protected T[] Sequence<T>(Func<int, int, T> create)
    {
        var requests = new T[DispatchSequence.Length];
        for (var i = 0; i < requests.Length; i++)
        {
            requests[i] = create(Handlers[i], DispatchSequence.Value);
        }

        return requests;
    }
}

/// <summary>
///     The request sequence of the dispatch-scaling scenarios (owner decision 54): 1,024 handler numbers over <c>N</c> request types, from a
///     fixed seed, so every library at a given <c>N</c> sends the same requests in the same order. Every type appears at least once (the
///     sequence starts as 1 to <c>N</c> followed by random picks, then is shuffled), so <c>--verify</c> can check that each request reaches its
///     own handler.
/// </summary>
internal static class DispatchSequence
{
    /// <summary>The number of requests in the sequence: a power of two, so the next position is a mask.</summary>
    public const int Length = 1024;

    /// <summary><see cref="Length" /> - 1.</summary>
    public const int Mask = Length - 1;

    /// <summary>The value of every request.</summary>
    public const int Value = 21;

    /// <summary>What every handler returns, <see cref="Value" /> * 2.</summary>
    public const int Result = Value * 2;

    /// <summary>
    ///     The seed of <see cref="Random(int)" />, whose seeded sequence is the same on every runtime and platform (it keeps the .NET Framework
    ///     algorithm for a seed).
    /// </summary>
    private const int Seed = 54;

    /// <summary>The handler numbers (1 to <paramref name="size" />) of the sequence of <paramref name="size" /> request types.</summary>
    public static int[] Handlers(int size)
    {
        if (size is < 1 or > Length)
        {
            throw new ArgumentOutOfRangeException(nameof(size), size, $"The sequence covers 1 to {Length} request types.");
        }

        var random = new Random(Seed);
        var handlers = new int[Length];
        for (var i = 0; i < Length; i++)
        {
            handlers[i] = i < size ? i + 1 : random.Next(1, size + 1);
        }

        random.Shuffle(handlers);
        return handlers;
    }
}
