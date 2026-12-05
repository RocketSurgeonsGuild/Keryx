using System.Runtime.CompilerServices;

namespace Keryx.Samples.Orders;

// Each request is nested in the class of its handler: the class names the operation, the nested type is its message (Command or Query),
// and the handler method sits next to it. A request's handler lives in the request's own assembly (KRX023), and a request without one
// is KRX001, whose code fix adds the Handle stub next to the nested request.
//
// Most operations are static containers (static partial classes): their handlers inject services as method parameters, and Keryx
// generates a nested Invoker (PlaceOrder.Invoker) with a constructor that takes them and an InvokeAsync that runs the handler, which a
// host that references this library constructs and a unit test calls: new PlaceOrder.Invoker(store, publisher).InvokeAsync(command, ct).
// GetOrder holds an instance handler class instead: its Handler takes its services through its constructor, and its instance Handle takes
// only the request (and a token). A host builds it once per scope and pipeline; a unit test constructs it:
// new GetOrder.Handler(store).InvokeAsync(query, ct). AuditOrderEvents keeps the older shape, a non-static class whose generated
// constructor and InvokeAsync are on the class itself.

/// <summary>Places an order; the response is the new order's number.</summary>
public static partial class PlaceOrder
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
public static partial class GetOrder
{
    public sealed record Query(int Number) : IRequest<OrderSummary?>;

    /// <summary>
    ///     An instance handler class: the host's pipeline context constructs it with the store, once per scope, and every <c>GetOrder</c>
    ///     of the scope uses that instance, so it holds only what its constructor assigns (KRX027 otherwise).
    /// </summary>
    public sealed partial class Handler(IOrderStore store)
    {
        private OrderSummary? Handle(Query request) => store.Find(request.Number);
    }
}

/// <summary>Cancels an order. A request without a response: its handler returns nothing.</summary>
public static partial class CancelOrder
{
    public sealed record Command(int Number) : IRequest;

    private static ValueTask Handle(Command request, IOrderStore store, IPublisher publisher, CancellationToken cancellationToken) =>
        store.Remove(request.Number) ? publisher.Publish(new OrderCancelled(request.Number), cancellationToken) : default;
}

/// <summary>Streams every open order, oldest first.</summary>
public static partial class ListOrders
{
    public sealed record Query : IRequest<IAsyncEnumerable<OrderSummary>>;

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
internal static partial class RecordPlacedOrder
{
    [HandlerOrder(1)]
    private static ValueTask Handle(OrderPlaced notification, IActivityLog log)
    {
        log.Write($"placed #{notification.Number} ({notification.Sku})");
        return default;
    }
}

/// <summary>
///     A polymorphic handler: receives every concrete <see cref="IOrderEvent" /> a host knows, including the host's own. A non-static class:
///     the generated constructor and <c>InvokeAsync</c> are on <c>AuditOrderEvents</c> itself (<c>new AuditOrderEvents(log)</c>).
/// </summary>
internal partial class AuditOrderEvents
{
    private static ValueTask Handle(IOrderEvent notification, IActivityLog log)
    {
        log.Write($"audit {notification.GetType().Name} #{notification.Number}");
        return default;
    }
}
