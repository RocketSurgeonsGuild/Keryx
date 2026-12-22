using Keryx.Samples.Payments.Contracts;

namespace Keryx.Samples.Orders;

// Events of the payment service, whose contracts do not reference Keryx. A received event is the one request whose handler may live in any
// assembly: PaymentReceived is handled here, PaymentRefused in the host.

/// <summary>What became of a received event, for the code that took it off the queue: acknowledge it, or put it aside.</summary>
public enum Receipt
{
    Handled,
    Rejected,
}

/// <summary>
///     Handles a payment. The handler takes <c>Received&lt;PaymentReceived&gt;</c> and chooses the response with its return type, so a host
///     sends <c>new Received&lt;PaymentReceived, Receipt&gt;(payment)</c>.
/// </summary>
public static partial class SettleOrder
{
    private static Receipt Handle(Received<PaymentReceived> received, IOrderStore store, IActivityLog log)
    {
        if (store.Find(received.Event.OrderNumber) is not { } order)
        {
            return Receipt.Rejected;
        }

        log.Write($"paid #{order.Number}");
        return Receipt.Handled;
    }
}

/// <summary>
///     Runs for received events and for no other request, which <see cref="IReceived" /> limits it to: where an application would check that
///     it has not handled the event before.
/// </summary>
[RequestBehavior]
[GlobalBehavior]
[BehaviorOrder(Phase.Caching)]
public static class Inbox
{
    public static ValueTask<TResponse> Handle<TRequest, TResponse, TNext>(TRequest request, TNext next, IActivityLog log, CancellationToken cancellationToken)
        where TRequest : IRequest<TResponse>, IReceived
        where TNext : struct, INext<TResponse>
    {
        log.Write("inbox");
        return next.InvokeAsync(cancellationToken);
    }
}
