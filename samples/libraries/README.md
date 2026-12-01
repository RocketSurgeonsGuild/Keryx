# Sample libraries

Class libraries the sample hosts reference, to exercise cross-assembly discovery (ADR 0001, Cross-assembly discovery). Each references
Keryx itself, so the handler generator runs there and the library carries its manifest (`[assembly: KeryxManifest]` and a
`[KeryxHandler]` on each public handler class, or on the generated `Invoker` of a static container).

- `Keryx.Samples.Orders` (`net10.0`): the order operations, each a static container (a `static partial` class) with its request nested
  next to the handler method (`PlaceOrder.Command`, `GetOrder.Query`, `CancelOrder.Command` and the stream request `ListOrders.Query`;
  all `sealed`, as KRX024 requires) and their `OrderSummary` response. Their handlers inject services as method parameters, so Keryx
  generates a nested `Invoker` for each (`PlaceOrder.Invoker`), which a referencing host constructs with the services and a unit test
  calls (`new PlaceOrder.Invoker(store, publisher).InvokeAsync(command, ct)`). A request's handler lives in the request's own assembly
  (KRX001 there, KRX023 elsewhere). The library also declares the order notifications (`IOrderEvent`, `OrderPlaced`,
  `OrderCancelled`), which stay top-level since a notification may be handled in any assembly, and their handlers: `RecordPlacedOrder`,
  a static container, and the polymorphic `AuditOrderEvents` (typed with `IOrderEvent`), a non-static class, the older shape that keeps
  its generated constructor and `InvokeAsync` on the class itself. It also declares two static request behaviors (`Logging`, an open
  behavior method marked `[GlobalBehavior]` and applied in every host that references the library, which injects `IActivityLog`; and
  `ValidateQuantity`, a closed behavior method attached to one handler).
