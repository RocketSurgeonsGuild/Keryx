using Keryx.Samples.Orders;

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
public static partial class PrintPlacedOrder
{
    private static ValueTask Handle(OrderPlaced notification, IActivityLog log)
    {
        log.Write($"host saw #{notification.Number}");
        return default;
    }
}
