using System.Runtime.CompilerServices;

namespace Keryx.Benchmarks.KeryxHost;

/// <summary>
///     The call site of <c>SendSyncDepth0.Keryx_Intercepted</c> (owner decision 61): an <c>IMediator.Send</c> call compiled in this host, so
///     the host generator intercepts it and routes it to <c>KeryxMediator</c>'s typed <c>Send(Ping0)</c> when the receiver is the host's
///     mediator. The benchmark runner is not a host, so its own calls stay generic; it calls this method instead, which is
///     <c>AggressiveInlining</c> so the JIT and ILC fold it into the benchmark method, leaving the interceptor's receiver type check and the
///     typed overload as the measured path.
/// </summary>
public static class Intercepted
{
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ValueTask<int> Send(IMediator mediator, Ping0 request) => mediator.Send(request);
}
