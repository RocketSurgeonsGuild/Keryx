using System.Collections.Concurrent;
using Keryx.Samples.Orders;
using Keryx.Samples.Payments.Contracts;

namespace Keryx.Samples.Host;

/// <summary>A request of the host itself, nested in the class of its handler.</summary>
public static partial class Ping
{
    public sealed record Query(string Message) : IRequest<string>;

    /// <summary>The call stack of the last <c>Ping</c>, which the scenario reads to tell an intercepted call from generic dispatch.</summary>
    public static string? LastStack { get; private set; }

    private static string Handle(Query request)
    {
        LastStack = Environment.StackTrace;
        return "pong: " + request.Message;
    }
}

/// <summary>A notification type of the host: the library's polymorphic <c>AuditOrderEvents</c> receives it too.</summary>
public sealed record OrderShipped(int Number) : IOrderEvent;

/// <summary>
///     The host's own handler of a library notification type, in a static container: the host's pipelines call it through its generated
///     static entry with the services they resolved, and never construct its <c>Invoker</c>.
/// </summary>
internal static partial class PrintPlacedOrder
{
    private static ValueTask Handle(OrderPlaced notification, IActivityLog log)
    {
        log.Write($"host saw #{notification.Number}");
        return default;
    }
}

/// <summary>
///     An instance handler class of the host that is disposable: the host's pipeline context builds it on the first publish of
///     <see cref="OrderShipped" /> in a scope, inside the publish (so a throwing constructor would fail only this handler), every publish of
///     the scope uses that instance, and the scope disposes it. It holds only what its constructor assigns (KRX027 otherwise): the queue is
///     safe for concurrent publishes. It writes its summary to the singleton log when disposed; a handler disposes only what it created, never
///     the services it was given.
/// </summary>
internal sealed partial class SummarizeShipments(IActivityLog log) : IDisposable
{
    private readonly ConcurrentQueue<int> _shipped = new();

    public void Dispose() => log.Write("shipped in this scope: " + string.Join(", ", _shipped.Select(static number => "#" + number)));

    private ValueTask Handle(OrderShipped notification)
    {
        _shipped.Enqueue(notification.Number);
        return default;
    }
}

/// <summary>The host's own handler of an event of the payment service: an instance handler class, with a response of its own choice.</summary>
public sealed partial class HoldOrder(IActivityLog log)
{
    private async Task<string> Handle(Received<PaymentRefused> received, CancellationToken cancellationToken)
    {
        await Task.Yield();
        cancellationToken.ThrowIfCancellationRequested();
        log.Write($"held #{received.Event.OrderNumber}");
        return received.Event.Reason;
    }
}
