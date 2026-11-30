using Keryx;
using Keryx.Samples.Contracts;
using Keryx.Samples.Orders;

namespace Keryx.Samples.Host;

/// <summary>A request of the host itself, handled next to it.</summary>
public sealed record Ping(string Message) : IRequest<string>;

public static partial class PingHandler
{
    /// <summary>The call stack of the last <c>Ping</c>, which the scenario reads to tell an intercepted call from generic dispatch.</summary>
    public static string? LastStack { get; private set; }

    private static string Handle(Ping request)
    {
        LastStack = Environment.StackTrace;
        return "pong: " + request.Message;
    }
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
