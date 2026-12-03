using Keryx.Benchmarks.Common;
using Microsoft.Extensions.Logging;

namespace Keryx.Benchmarks.HandlerShapes.KeryxHost;

/// <summary>
///     What the async shapes' handlers (<see cref="AsyncStaticShape" />, <see cref="AsyncContainerShape" />, <see cref="AsyncInstanceShape" />)
///     call in place of the synchronous lookup: the repository lookup as an awaitable call, the shape an async data-access method has, and the
///     rest of <see cref="PingedWork.Lookup" />'s body after it. Here rather than in Keryx.Benchmarks.Common, which every other subject shares.
/// </summary>
public static class ShapeWork
{
    /// <summary>
    ///     <see cref="IPongRepository.FindName" /> (its <see cref="Probe" /> hit included), returned as a completed
    ///     <see cref="ValueTask{TResult}" />: it completes synchronously, as SQLite's async methods do, so a handler that awaits it runs its own
    ///     state machine and never waits.
    /// </summary>
    public static ValueTask<string?> FindNameAsync(this IPongRepository repository, int id) => new(repository.FindName(id));

    /// <summary>
    ///     Logs the pong an async notification handler looked up with <see cref="FindNameAsync" />: the handler's <see cref="Probe" /> hit and
    ///     the log message's, as <see cref="PingedWork.Lookup" /> makes them (with the lookup's, three per handler).
    /// </summary>
    public static void Logged(int id, string? name, ILogger logger)
    {
        Probe.Hit();
        RequestLog.Pinged(logger, id, name ?? throw new KeyNotFoundException($"No pong with id {id}."));
    }
}
