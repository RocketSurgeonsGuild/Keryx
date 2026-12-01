namespace Keryx.Samples.Orders;

// Notifications stay top-level: a notification may have any number of handlers, in any assembly that references it (the host handles
// OrderPlaced too), so it has no single handler class to nest in.

/// <summary>Something that happened to an order. Handlers typed with this interface receive every order event (polymorphic handlers).</summary>
public interface IOrderEvent : INotification
{
    int Number { get; }
}

/// <summary>Published when an order is placed.</summary>
public sealed record OrderPlaced(int Number, string Sku) : IOrderEvent;

/// <summary>Published when an order is cancelled.</summary>
public sealed record OrderCancelled(int Number) : IOrderEvent;
