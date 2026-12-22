using System.Runtime.CompilerServices;
using Keryx;
using Keryx.Samples.Host;
using Keryx.Samples.Orders;
using Keryx.Samples.Payments.Contracts;
using Microsoft.Extensions.DependencyInjection;

var log = new ActivityLog();
var services = new ServiceCollection();
services.AddSingleton<IOrderStore>(new InMemoryOrderStore());
services.AddSingleton<IActivityLog>(log);
services.AddKeryx();

await using var provider = services.BuildServiceProvider(new ServiceProviderOptions { ValidateScopes = true, ValidateOnBuild = true });
await using var scope = provider.CreateAsyncScope();
var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
// The host's own mediator type has typed overloads, which skip type dispatch. The host's calls through IMediator whose argument is a
// composed type are intercepted and routed to them too (KeryxInterceptCalls, on by default); a call whose argument is cast to the
// interface takes generic dispatch.
var typed = scope.ServiceProvider.GetRequiredService<KeryxMediator>();

var failures = new List<string>();

var apples = await mediator.Send(new PlaceOrder.Command("apple", 3));
var pears = await typed.Send(new PlaceOrder.Command("pear", 1));
Check(pears == apples + 1, $"order numbers {apples} and {pears}");

// Generic dispatch: the argument's static type is the interface, so this call is not intercepted.
var found = await mediator.Send((IRequest<OrderSummary?>)new GetOrder.Query(apples));
Check(found is { Sku: "apple", Quantity: 3 }, $"GetOrder returned {found}");
Check(await typed.Send(new GetOrder.Query(-1)) is null, "GetOrder of an unknown number");

await typed.Send(new CancelOrder.Command(pears));
var open = new List<OrderSummary>();
await foreach (var order in mediator.Stream(new ListOrders.Query()))
{
    open.Add(order);
}

Check(open.Count == 1 && open[0].Number == apples, $"open orders: {string.Join(", ", open.Select(static order => order.ToString()))}");
var streamed = 0;
await foreach (var order in mediator.Stream((IStreamRequest<OrderSummary>)new ListOrders.Query()))
{
    streamed += order.Number == apples ? 1 : 100;
}

Check(streamed == 1, "the generic stream of open orders");

await mediator.Publish(new OrderShipped(apples));
await mediator.Publish((IOrderEvent)new OrderShipped(pears));
Check(await typed.Send(new Ping.Query("hello")) == "pong: hello", "Ping");

// An intercepted call reaches the typed overload, not generic dispatch, which the handler's call stack shows: a call written against
// IMediator under the typed Send(Ping.Query). The interceptor itself is AggressiveInlining: optimized code inlines it, and a stack
// trace's text leaves it out even at Tier 0, so its frame is not checked. Checked under the JIT only: Native AOT may inline the frames
// away, and the interception is decided at compile time, the same for both.
Check(await mediator.Send(new Ping.Query("intercepted")) == "pong: intercepted", "intercepted Ping");
if (RuntimeFeature.IsDynamicCodeSupported)
{
    var stack = Ping.LastStack ?? "";
    Check(stack.Contains("KeryxMediator.Send(Ping", StringComparison.Ordinal) && !stack.Contains("Send[TResponse]", StringComparison.Ordinal), "intercepted Ping stack:" + Environment.NewLine + stack);
}

Check(await mediator.Send((IRequest<string>)new Ping.Query("generic")) == "pong: generic", "generic Ping");
if (RuntimeFeature.IsDynamicCodeSupported)
{
    var stack = Ping.LastStack ?? "";
    Check(!stack.Contains("KeryxInterceptors", StringComparison.Ordinal) && stack.Contains("Send[TResponse]", StringComparison.Ordinal), "generic Ping stack:" + Environment.NewLine + stack);
}

try
{
    _ = await mediator.Send(new PlaceOrder.Command("nothing", 0));
    failures.Add("an order of 0 items was accepted");
}
catch (ArgumentOutOfRangeException)
{
    // ValidateQuantity, attached to the PlaceOrder handler in the library.
}

string[] expected =
[
    "-> PlaceOrder.Command",
    $"host saw #{apples}",
    $"audit OrderPlaced #{apples}",
    $"placed #{apples} (apple)",
    "<- PlaceOrder.Command",
    "-> PlaceOrder.Command",
    $"host saw #{pears}",
    $"audit OrderPlaced #{pears}",
    $"placed #{pears} (pear)",
    "<- PlaceOrder.Command",
    "-> GetOrder.Query",
    "<- GetOrder.Query",
    "-> GetOrder.Query",
    "<- GetOrder.Query",
    "-> CancelOrder.Command",
    $"audit OrderCancelled #{pears}",
    "<- CancelOrder.Command",
    $"audit OrderShipped #{apples}",
    $"audit OrderShipped #{pears}",
    "-> Ping.Query",
    "<- Ping.Query",
    "-> Ping.Query",
    "<- Ping.Query",
    "-> Ping.Query",
    "<- Ping.Query",
    "-> PlaceOrder.Command",
];
Check(log.Entries.SequenceEqual(expected), "activity log:" + Environment.NewLine + "  " + string.Join(Environment.NewLine + "  ", log.Entries));

// A scope of its own: the host's SummarizeShipments, a disposable instance handler class, is built on the scope's first OrderShipped
// publish and disposed with the scope, which writes its summary.
var logged = log.Entries.Count;
await using (var shipping = provider.CreateAsyncScope())
{
    var shipper = shipping.ServiceProvider.GetRequiredService<IPublisher>();
    await shipper.Publish(new OrderShipped(7));
    await shipper.Publish(new OrderShipped(8));
}

string[] shipped = ["audit OrderShipped #7", "audit OrderShipped #8", "shipped in this scope: #7, #8"];
Check(log.Entries.Skip(logged).SequenceEqual(shipped), "shipping scope's log:" + Environment.NewLine + "  " + string.Join(Environment.NewLine + "  ", log.Entries.Skip(logged)));

// Events of the payment service, whose contracts do not reference Keryx: one handled in the library, one in this host. Every global
// behavior runs, and Inbox runs for these only (the log above has no "inbox"). The request is sent through the intercepted call, the
// typed overload and generic dispatch.
logged = log.Entries.Count;
Check(await mediator.Send(new Received<PaymentReceived, Receipt>(new(apples, 3.5m))) == Receipt.Handled, "a payment for an open order");
Check(await typed.Send(new Received<PaymentReceived, Receipt>(new(pears, 1m))) == Receipt.Rejected, "a payment for a cancelled order");
Check(await mediator.Send((IRequest<string>)new Received<PaymentRefused, string>(new(apples, "no funds"))) == "no funds", "a refused payment");
string[] received =
[
    "-> Received<PaymentReceived>",
    "inbox",
    $"paid #{apples}",
    "<- Received<PaymentReceived>",
    "-> Received<PaymentReceived>",
    "inbox",
    "<- Received<PaymentReceived>",
    "-> Received<PaymentRefused>",
    "inbox",
    $"held #{apples}",
    "<- Received<PaymentRefused>",
];
Check(log.Entries.Skip(logged).SequenceEqual(received), "received events' log:" + Environment.NewLine + "  " + string.Join(Environment.NewLine + "  ", log.Entries.Skip(logged)));

// Nothing in this process handles an event sent with another response; the build reports it for a sender that names both types (KRX030).
try
{
    _ = await SendReceived<PaymentRefused, int>(mediator, new(apples, "no funds"));
    failures.Add("an event with no handler of its response was accepted");
}
catch (KeryxHandlerNotFoundException)
{
}

foreach (var entry in log.Entries)
{
    Console.WriteLine(entry);
}

if (failures.Count > 0)
{
    foreach (var failure in failures)
    {
        Console.Error.WriteLine("FAILED: " + failure);
    }

    return 1;
}

Console.WriteLine("Keryx sample host: every check passed.");
return 0;

static ValueTask<TResponse> SendReceived<TEvent, TResponse>(ISender sender, TEvent received)
    where TEvent : notnull =>
    sender.Send(new Received<TEvent, TResponse>(received));

void Check(bool condition, string what)
{
    if (!condition)
    {
        failures.Add(what);
    }
}
