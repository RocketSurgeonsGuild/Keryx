using Keryx.Samples.Orders;

namespace Keryx.Samples.Host;

/// <summary>A request of the host itself, nested in the class of its handler.</summary>
public static partial class Ping
{
    public sealed record Query(string Message) : IRequest<string>;

    private static string Handle(Query request) => "pong: " + request.Message;
}

/// <summary>A notification type of the host: the library's polymorphic <c>AuditOrderEvents</c> receives it too.</summary>
public sealed record OrderShipped(int Number) : IOrderEvent;

/// <summary>The host's own handler of a library notification type.</summary>
public partial class PrintPlacedOrder
{
    private static ValueTask Handle(OrderPlaced notification, IActivityLog log)
    {
        log.Write($"host saw #{notification.Number}");
        return default;
    }
}
