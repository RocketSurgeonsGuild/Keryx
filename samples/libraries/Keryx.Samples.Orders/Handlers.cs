using System.Runtime.CompilerServices;

namespace Keryx.Samples.Orders;

// Each request is nested in the class of its handler: the class names the operation, the nested type is its message (Command or Query),
// and the handler method sits next to it. A request's handler lives in the request's own assembly (KRX023), and a request without one
// is KRX001, whose code fix adds the Handle stub next to the nested request.

/// <summary>Places an order; the response is the new order's number.</summary>
public partial class PlaceOrder
{
    public sealed record Command(string Sku, int Quantity) : IRequest<int>;

    [Behavior(typeof(ValidateQuantity))]
    private static async ValueTask<int> Handle(Command request, IOrderStore store, IPublisher publisher, CancellationToken cancellationToken)
    {
        var number = store.Add(request.Sku, request.Quantity);
        await publisher.Publish(new OrderPlaced(number, request.Sku), cancellationToken).ConfigureAwait(false);
        return number;
    }
}

/// <summary>Looks an order up by number; the response is <see langword="null" /> for an unknown number.</summary>
public partial class GetOrder
{
    public sealed record Query(int Number) : IRequest<OrderSummary?>;

    private static OrderSummary? Handle(Query request, IOrderStore store) => store.Find(request.Number);
}

/// <summary>Cancels an order. A request without a response: its handler returns nothing.</summary>
public partial class CancelOrder
{
    public sealed record Command(int Number) : IRequest;

    private static ValueTask Handle(Command request, IOrderStore store, IPublisher publisher, CancellationToken cancellationToken) =>
        store.Remove(request.Number) ? publisher.Publish(new OrderCancelled(request.Number), cancellationToken) : default;
}

/// <summary>Streams every open order, oldest first.</summary>
public partial class ListOrders
{
    public sealed record Query : IStreamRequest<OrderSummary>;

    private static async IAsyncEnumerable<OrderSummary> Handle(
        Query request,
        IOrderStore store,
        [EnumeratorCancellation] CancellationToken cancellationToken
    )
    {
        foreach (var order in store.All.ToArray())
        {
            await Task.Yield();
            cancellationToken.ThrowIfCancellationRequested();
            yield return order;
        }
    }
}

/// <summary>One order.</summary>
public sealed record OrderSummary(int Number, string Sku, int Quantity)
{
    public override string ToString() => $"#{Number} {Quantity} x {Sku}";
}

/// <summary>Runs after the other handlers of <see cref="OrderPlaced" /> (<c>[HandlerOrder(1)]</c>).</summary>
public partial class RecordPlacedOrder
{
    [HandlerOrder(1)]
    private static ValueTask Handle(OrderPlaced notification, IActivityLog log)
    {
        log.Write($"placed #{notification.Number} ({notification.Sku})");
        return default;
    }
}

/// <summary>A polymorphic handler: receives every concrete <see cref="IOrderEvent" /> a host knows, including the host's own.</summary>
public partial class AuditOrderEvents
{
    private static ValueTask Handle(IOrderEvent notification, IActivityLog log)
    {
        log.Write($"audit {notification.GetType().Name} #{notification.Number}");
        return default;
    }
}
