# Sample hosts

Applications (executables that target `net10.0` and `net11.0`, so Keryx makes them hosts: their `KeryxHost` MSBuild property defaults
to `true`) that compose the sample libraries (ADR 0001, Cross-assembly discovery).

- `Keryx.Samples.Host`: a console host over `Keryx.Samples.Orders`. Its generated `KeryxMediator` and `AddKeryx()` compose the
  library's handlers (constructing the library's static containers' generated `Invoker`s and the class `AuditOrderEvents`), its global
  `Logging` behavior and its notification handlers with the host's own `Ping` handler (and its nested `Ping.Query` request), its
  `OrderShipped` notification and its own handler of the library's `OrderPlaced` (`PrintPlacedOrder`, a static container the host calls
  through its generated static entry; a host may handle a notification declared anywhere, while a request is handled in its own
  assembly), and its `SummarizeShipments`, a disposable instance handler class of `OrderShipped` that the host builds on a scope's first
  publish of it and the scope disposes, writing its summary. It also handles an event of another service, `PaymentRefused` of
  `Keryx.Samples.Payments.Contracts`, as `Received<PaymentRefused>` (`HoldOrder`), and sends one the library handles (`PaymentReceived`).
  It runs a short scenario (send, stream and publish through `IMediator` and
  the typed entry points, a validation failure, and a scope of its own whose disposal disposes `SummarizeShipments`) and exits with a
  non-zero code when anything is off.
  Its calls through `IMediator` whose argument is a composed type (`PlaceOrder.Command`, `ListOrders.Query`, `OrderShipped`, one
  `Ping.Query`) are intercepted and routed to the typed overloads (`KeryxInterceptCalls`, on by default); the calls whose argument is
  cast to the interface (`GetOrder.Query`, the second `ListOrders.Query` stream, the `IOrderEvent` publish and one `Ping.Query`) take
  generic dispatch. Under the JIT it checks, from the `Ping` handler's call stack, that the intercepted `Ping.Query` reached the typed
  `Send(Ping.Query)` and not generic `Send<TResponse>`, and that the cast one went through generic dispatch (the interceptor is
  `AggressiveInlining`, which a stack trace's text leaves out, so its own frame is not checked; Native AOT may inline the frames away,
  so the native binary skips the check).

Run it with `dotnet run --project samples/hosts/Keryx.Samples.Host -f net10.0`. Two CI checks run the hosts here, each for `net10.0`
and `net11.0`. The `samples` check (`.github/workflows/samples.yml`, required on `main`) builds every sample project in Release and
runs every host under the JIT, the only run that makes the interception stack check. The Native AOT check (`.github/workflows/aot.yml`)
publishes every host, fails on any IL2xxx/IL3xxx warning, and runs the native binary, which skips the stack check. A host sets
`PublishAot` in its project file: as a global property it would also reach every library it references (NETSDK1207 for one that
targets `netstandard`).
