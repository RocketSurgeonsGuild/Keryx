# Sample libraries

Class libraries the sample hosts reference, to exercise cross-assembly discovery (ADR 0001, Cross-assembly discovery). Each but the
last references Keryx itself, so the handler generator runs there and the library carries its manifest (`[assembly: KeryxManifest]` and a
`[KeryxHandler]` on each public or internal handler class, or on the generated `Invoker` of a static container).

- `Keryx.Samples.Orders` (`net10.0`): the order operations, each a static container (a `static partial` class) with its request nested
  in it (`PlaceOrder.Command`, `GetOrder.Query`, `CancelOrder.Command` and the stream request `ListOrders.Query`; all `sealed`, as
  KRX024 requires) and their `OrderSummary` response. `PlaceOrder`, `CancelOrder` and `ListOrders` hold a static handler method that
  injects services as method parameters, so Keryx generates a nested `Invoker` for each (`PlaceOrder.Invoker`), which a referencing host
  constructs with the services and a unit test calls (`new PlaceOrder.Invoker(store, publisher).InvokeAsync(command, ct)`). `GetOrder`
  nests an instance handler class instead, `GetOrder.Handler(IOrderStore store)`, which takes its service through its primary
  constructor; a referencing host builds it once per scope and a unit test constructs it (`new GetOrder.Handler(store).InvokeAsync(query,
  ct)`). A request's handler lives in the request's own assembly
  (KRX001 there, KRX023 elsewhere). The library also declares the order notifications (`IOrderEvent`, `OrderPlaced`,
  `OrderCancelled`), which stay top-level since a notification may be handled in any assembly, and their handlers: `RecordPlacedOrder`,
  a static container, and the polymorphic `AuditOrderEvents` (typed with `IOrderEvent`), a non-static class, the older shape that keeps
  its generated constructor and `InvokeAsync` on the class itself. It also declares two static request behaviors (`Logging`, an open
  behavior method marked `[GlobalBehavior]` and applied in every host that references the library, which injects `IActivityLog`; and
  `ValidateQuantity`, a closed behavior method attached to one handler). It handles one event of the payment service, `PaymentReceived` (`SettleOrder`, whose handler takes
  `Received<PaymentReceived>` and responds with a `Receipt`), and declares a global behavior that runs for received events only (`Inbox`,
  constrained to `IReceived`).
- `Keryx.Samples.Payments.Contracts` (`net10.0`): two events of a payment service, `PaymentReceived` and `PaymentRefused`. It does not
  reference Keryx (`SampleReferencesKeryx` is `false` in its project file), as another team's contracts package would not; the order
  library handles one and the host the other (ADR 0001, Received events).
