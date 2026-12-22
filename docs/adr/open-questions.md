# Open questions

This file collects questions raised while writing or implementing [ADR 0001](0001-keryx-mediator.md). Each entry states the gap, what the
implementation does until it is decided (the safest option), and a proposed answer. The ADR stays authoritative. When an entry is
decided, fold the answer into the ADR and move the entry to **Decided** with the date.

Implementers: add new entries at the end of **Open**, tell the user, and continue with the stated interim behavior. Do not change the ADR
on your own. Every open entry has an **Interim** line; that is what the code does until the entry is decided.

Entries that were Open with Interim and Proposal text keep it as a record and end with a **Decision** line; earlier entries
state the decision directly. Where the two disagree, the Decision line and the ADR win.

The entries decided during the v1 work, up to the v0.1.0 tag (OQ-1 to OQ-92 and the owner decisions recorded without an OQ number,
up to and including PR #3), are archived in [open-questions-v1.md](open-questions-v1.md), unchanged and with their numbers; a
reference to OQ-1 to OQ-92, or to one of those entries' headings, is to an entry there, and references elsewhere name that file as
"open-questions-v1". This file keeps the **Open** section and the entries decided after v0.1.0, and numbering continues here, from
OQ-93. They were split on 2026-12-01, when this file outgrew the 500 KB limit of the pre-commit large-files check.

"Dispatch-scaling sizes" (owner decision 68, 2026-12-01) and "Static containers and instance handler classes" (owner decisions 69 to
81, 2026-12-01) were decided after v0.1.0; OQ-93 to OQ-104 were raised while writing the latter decisions into the ADR, OQ-105 while implementing static containers,
OQ-113 to OQ-117 while implementing received events (Keryx issue 60, 2026-12-22),
OQ-106 to OQ-108 while implementing instance handler classes, and OQ-109 to OQ-111 while implementing disposal, lazy publish
construction, KRX027 and the code fixes, which also closed OQ-106 and OQ-107 (Decided, below).

## Open

### OQ-93: Handlers registered in DI, as an opt-in (2026-12-01)

Owner decision 73 keeps instance handler classes out of DI: the pipeline context constructs them once per scope and pipeline and caches
them, and DI registration ("approach B" of the research, `instance-handlers.noindex/di-resolved/design.md`) is a documented follow-up.
What it would add: `AddKeryx()` registers an opted-in handler class (scoped by default; an attribute such as
`[HandlerLifetime(ServiceLifetime.Transient)]` for another lifetime), the context resolves it instead of constructing it, and the
container owns its lifetime and disposal, so a test can replace the registration and a handler can be resolved from the container. Its
costs, from the research: decisions 42 and 44 reversed for those handlers; two sharing rules (a constructor service follows the
container's lifetime, a method or behavior service decision 43's once per context); a new attribute and a manifest change
(`FormatVersion = 2`, so an older host reports KRX032 instead of composing it the decision-42 way); +12.4 ns (JIT) and +26.3 ns
(NativeAOT) per scope over a context-built handler in the micro-benchmark, plus the container's resolved-services growth in a real host
(decision 42 measured 384 B per scope in the benchmark host); a transient lifetime resolved per call allocates 32 B per `Send`
(28.8 to 29.9 ns under the JIT), which breaks the Performance contract. Real decorators would still not work, because the service type is
the concrete class and `InvokeAsync` is not virtual. ASP.NET Core MVC's `AddControllersAsServices()` is the model: constructed by default,
container-owned on request.

- **Interim:** no handler class is registered; instance handler classes are built by their contexts (ADR, Instance handler classes).
- **Proposal:** keep it as a follow-up until a user needs container lifetimes, test replacement of a handler or container disposal that
  decision 79's disposable scope state does not give. If adopted: scoped by default, opt in per handler with an attribute in the
  attribute-placement range, `FormatVersion = 2` only in assemblies that use it, no transient lifetime under the 0 B contract.

### OQ-94: A disposable instance handler with no constructor parameters (2026-12-01)

Owner decision 78 makes an instance handler with no constructor parameters one shared instance per process, and decision 79 makes a
disposable instance handler disposed by the scope state; decision 79 asks what a disposable parameterless handler does ("likely:
constructed per scope instead, or disposed with the root"). A shared instance belongs to no scope, so the scope state cannot dispose it,
and disposing it with the root would need a root-registered disposable singleton that holds it, for an object that lives as long as the
process anyway.

- **Interim:** a parameterless instance handler class that implements `IDisposable` or `IAsyncDisposable` (directly or through a base
  class or interface) is not shared: it is constructed per scope and pipeline like one with constructor parameters (lazily in a publish
  context), held by its pipeline context and disposed with the scope through its handler disposer (OQ-95). A parameterless handler that
  is not disposable stays shared (decision 78). For a referenced handler the host decides from the class it resolves.
- **Proposal:** confirm. A disposable handler holds something it created; tying that to the scope gives it a defined end. The
  alternative, one shared instance disposed when the root provider is disposed, saves one object per scope and pipeline but needs a
  generated root singleton registered in `AddKeryx()` only for this case.
- **Implemented** (2026-12-01, the disposal step): `HostHandlerModel.Shared` is false for a disposable class, own or referenced. Tests:
  `InstanceHandlerDisposalTests` (a disposable request handler without constructor parameters built once per scope and disposed with each;
  a library's disposable notification handler without parameters disposed by the host) and the snapshot
  `HostGeneratorTests.Should_Dispose_Disposable_Instance_Handlers_With_The_Scope` (`new global::Sample.Version.Handler()` in its context).

### OQ-95: What makes the scope state disposable, and how it disposes (2026-12-01)

Owner decision 79: "a host that composes a disposable instance handler makes its scope state disposable (registered so the container
disposes it with the scope), which disposes every handler instance it built; scopes/hosts without disposable handlers pay nothing." The
decision leaves open which hosts get a disposable state, how it is registered, and how disposal behaves. Under Microsoft's container its
two clauses pull apart: a disposable scoped state is tracked in every scope that resolves it, so every scope that uses any pipeline context
would pay for disposal, and the state, resolved before the services its contexts resolve, would be disposed after them, so a handler's
`Dispose` would run after the services it was given.

- **Interim** (revised 2026-12-01 in review; the first interim is below, under Superseded): the decision's outcome, with a different
  mechanism than its wording names. The scope state is never disposable and is emitted as in a host without disposable handlers. A host
  that composes at least one instance handler class that a pipeline context constructs and that implements `IDisposable` or
  `IAsyncDisposable`, directly or through a base class or interface (an own handler, or a referenced instance handler, OQ-99, whose class
  is disposable as the host resolves it), also gets `KeryxMediator.__KeryxHandlerDisposer`, which implements both interfaces and holds
  one handler; `AddKeryx()` registers it with `TryAddTransient(services, static sp => new KeryxMediator.__KeryxHandlerDisposer())`.
    - **Who resolves it.** The context that builds a disposable handler resolves one disposer per instance, after the handler's services
      and before the handler's constructor runs, then hands it the instance (`Set`): a request or stream context in its constructor, a
      publish context in the create method that builds the handler on first use, from the provider such a context then holds (its
      `ServiceProvider` field). An instance built by a context that lost the first-use `CompareExchange`, or by a lazy publish construction
      that lost its race, has its own disposer, so it is disposed too; nothing else is needed for race losers.
    - **Order.** Microsoft's container tracks each disposable transient it resolves in a scope and disposes the scope's disposables in
      reverse order of resolution, so each handler is disposed before the services it was given (and the race losers in the same way).
    - **What it does.** `DisposeAsync` awaits the handler's `DisposeAsync()` when it implements `IAsyncDisposable`, else calls `Dispose()`;
      `Dispose` calls `Dispose()`, and throws `InvalidOperationException` ("'X' implements only IAsyncDisposable; dispose the scope with
      DisposeAsync") for a handler that implements only `IAsyncDisposable`, as Microsoft's container does for such a service. The first
      disposal wins (`Interlocked.Exchange` with a sentinel).
    - **Failures.** A handler's failing disposal is handled as the container handles any service's: Microsoft.Extensions.DependencyInjection
      11 goes on disposing and rethrows one failure as it is and several as one `AggregateException`; version 10 stops at the first.
    - **After the scope ended.** A context first built after its scope was disposed (a mediator kept past its scope) resolves the disposer
      from the disposed scope, so the container throws `ObjectDisposedException` before the handler is built; in a publish that is the
      handler's failure, collected like any other. A handler handed to a disposer that was disposed while the handler was built is disposed
      at once (`DisposeAsync` blocked on the thread pool for an `IAsyncDisposable`-only one, as the container does) and `Set` throws
      `ObjectDisposedException`, as the container does for a service resolved while its scope is disposed.
    - **The cost.** Hosts without a disposable instance handler have no disposer and are generated as before. In a host with one, a scope
      that builds no disposable handler resolves no disposer and allocates exactly what it would without it, which meets decision 79's
      "scopes ... pay nothing". A scope that builds one pays, per instance, the disposer (24 B on 64-bit) and, for the scope's first
      disposable service of any kind, the container's list of the scope's disposables (88 B on 64-bit: a 32 B `List<object>` and its 56 B
      first array of four); a publish context with such a handler holds the provider (8 B).
- **Proposal:** confirm the revised interim, which keeps decision 79's outcome (disposed with the scope, nothing paid without disposable
  handlers) but not its named mechanism (the scope state is not what becomes disposable). Alternatives: the first interim below (the
  decision's wording, at the cost recorded there); or one scoped `__KeryxDisposables` that a context resolves only when it builds a
  disposable handler and that disposes them all, combining their failures itself, which also pays nothing in other scopes but is resolved
  by the first such context, so a later context's services, resolved after it, are disposed before that context's handler.
- **Implemented** (2026-12-01, review of the disposal step): `HostEmitter.WriteHandlerDisposer` and its registration (only when
  `HostComposition.HasDisposableHandlers`), the disposer resolution in `WritePipelineContext` (request and stream contexts) and
  `WriteHandlerOnFirstUse` (publish contexts). Tests: `InstanceHandlerDisposalTests` (sync and async disposal in reverse order of first
  use, a parallel publish's and a polymorphic handler's instances, `DisposeAsync` preferred where a handler has both, a handler disposed
  before the scoped services it was given, the `InvalidOperationException` of a synchronously disposed scope with an
  `IAsyncDisposable`-only handler, throwing disposals handled exactly as for plain services, both race losers disposed, handlers first
  needed after the scope ended not built, the disposer's idempotence and its late `Set`, a library's disposable handlers, and the scope
  state never disposable), the snapshot `HostGeneratorTests.Should_Dispose_Disposable_Instance_Handlers_With_The_Scope`,
  `CrossAssemblyTests.A_Referenced_Instance_Handler_Whose_Interface_Became_Disposable_Is_Composed_And_Disposed`, the incremental tests,
  and `HostAllocationTests.A_Disposable_Instance_Handler_Costs_Only_The_Scopes_That_Build_It_Its_Disposer` (0 B more for a scope that
  sends to a static handler, to a non-disposable instance handler or publishes to one; for a scope that builds the disposable handler,
  the container's tracking, asserted at 88 B on 64-bit, plus three pointers, and one more for a publish context).
- **Superseded** (the first interim, implemented and replaced in the same step's review): `__KeryxScopeState` implemented both interfaces
  in a host with a disposable handler and disposed, in its field order, every disposable handler its contexts had built and a list of
  race losers handed to its `Discard`, aggregating failures itself. Every scope that used any context paid 96 B on 64-bit (the container's
  88 B list and an 8 B field), and the container disposed the services the contexts had resolved before the state, so a handler's
  `Dispose` ran after the services it was given were disposed. Both were raised in review against decision 79's "scopes ... pay nothing"
  and the ordinary order of disposal.

### OQ-96: The name of a static container's generated `Invoker` (2026-12-01)

Owner decision 70 names the generated nested class `Invoker` (`CreateOrder.Invoker`). A static container whose handler injects services
could already declare a member or nested type named `Invoker` (CS0102 in the generated partial), or be named `Invoker` itself (CS0542: a
member cannot be named like its enclosing type).

- **Interim:** KRX015 reports both, in a static container whose handler injects services only ("'Invoker' is the name of the class Keryx
  generates in a static container; rename it"), in libraries and hosts alike, and the handler generator skips the handler like any
  handler error. A static container whose handler injects nothing gets no `Invoker`, so the name is free there, and in a non-static
  handler class, which keeps its generated members on itself (decision 71). The `Invoker`'s own members are all generated
  (`__keryx_p_` fields, the constructor, `InvokeAsync`), so nothing inside it can collide; its constructor's parameters keep the handler
  method's names and assign through `this.` as decision 50 does. A generic nested type named `Invoker` (`Invoker<T>`) is not reported:
  it has another arity, so it coexists with the generated non-generic class (a generic method `Invoker<T>()` still collides and is
  reported). Keryx's own generated `Invoker` is skipped by its `[GeneratedCode]` (a build's analyzer sees it; Roslyn would also drop a
  report there, since the analyzer does not report in generated code). Not reported: code in the container that names an outer type
  called `Invoker` without qualification binds to the generated nested class instead and fails to compile there; the fix is to qualify
  it. Tests: `HandlerAnalyzerTests.KRX015_*Invoker*`.
- **Proposal:** confirm. Alternatives: a reserved name (`__keryx_Invoker`), which no user code could collide with but which unit tests
  would have to spell; or a name derived from the container (`CreateOrderInvoker`), which can collide just the same.

### OQ-97: Where a shared parameterless instance handler lives (2026-12-01)

Owner decision 78: "one shared instance per process (static readonly field in generated code), no pipeline context, no per-scope cost".
Owner decision 76 makes a throwing constructor that handler's failure only. A static readonly field's initializer runs in its type's
initializer, so a throwing constructor turns into `TypeInitializationException` for every use of that type, for the life of the process.

- **Interim:** each shared handler class gets its own generated holder, `private static class __SharedHandler{n}` with
  `public static readonly H Instance = new H();`, nested in `KeryxMediator`, one per handler class (a polymorphic notification handler
  that several publish pipelines run shares one instance), so a throwing constructor breaks only that holder: a request or stream call
  through it throws `TypeInitializationException` (its `InnerException` is the constructor's exception) on every call, and a publish
  collects that exception as the handler's failure, on every publish. The holder declares an explicit, empty static constructor
  (`static __SharedHandler{n}() { }`), so it is not `beforefieldinit`: ECMA-335 then runs the type initializer exactly at the first
  access of the field, which is inside the handler's slot of the publish strategy (or inside the request's call), and never earlier, for
  example when the publish method that contains the slot is entered or compiled. A `beforefieldinit` holder would let the runtime run it
  at any time before the first access, so its `TypeInitializationException` could escape the slot's `try` and fail the whole publish,
  against decision 76. The cost is the runtime's class-initialization check at the access where the code does not know the holder is
  initialized (the JIT drops it once the holder is initialized when it recompiles the method at Tier 1; under NativeAOT the check stays
  unless ILC preinitializes the holder, which is checked when it is implemented); it is measured with the null check decision 76 asks
  for. Constructors should only assign (decision 81). The holder is only in hosts whose own or referenced handlers include such a
  class.
- **Proposal:** confirm, and test it: a `HostRuntimeTests` case with a shared handler whose constructor throws, under both publish
  strategies, where the other handlers still run and the `AggregateException` holds the `TypeInitializationException`, and a request
  handler whose call throws it. Alternatives: read the field through a non-inlined accessor called from inside the slot (a call per use
  instead of the class-initialization check), or a lazily created static field (`Volatile.Read` and a `CompareExchange`, like a
  context), which retries after a throwing constructor but adds a null check per call.
- **Measured** (2026-12-01, with decision 76's null check, under the measurement rule; ADR, Instance handler classes, Failures): in one
  controls run of the after build (not a before/after pair), a typed publish to a shared parameterless instance handler measured 0.50 ns
  against 0.49 ns for a static invoker under NativeAOT, and 0.73 ns against 0.87 ns under the JIT, 0 B: no class-initialization cost
  shows on the long-lived path.

### OQ-98: The services of a notification's lazily built instance handlers (2026-12-01)

Owner decision 76 builds a notification's instance handlers lazily, inside the publish loop, so a throwing constructor is that handler's
failure. Decision 43 resolves each distinct service once per context, in the context's constructor, and a service only constructors take
is a constructor local today. A handler built later needs its services after the context's constructor has returned.

- **Interim:** a publish context resolves every service in its constructor, as today (so a service that cannot be resolved still fails
  the whole publish), and holds the services of its lazily built instance handlers in `ServiceN` fields (and the unkeyed
  `IServiceProvider` in its `ServiceProvider` field) until it builds them; each such service costs 8 B per publish context. The handler
  field is written with `Interlocked.CompareExchange` and read with `Volatile.Read`. Request and stream contexts build their instance
  handler in their constructor, so a constructor-only service stays a local there.
- **Proposal:** confirm. Alternative: resolve a lazily built handler's constructor-only services at its construction, from the held
  provider, so a resolution failure is also that handler's failure and the context holds no extra fields; a service two handlers'
  constructors share would then need a lazily resolved field of its own to stay one instance per context.
- **Implemented** (2026-12-01, the disposal step) as the interim: a publish context's consumer is held when it is an own static entry or
  an instance handler built on first use (`HostHandlerModel.BuiltOnFirstUse`). `HostAllocationTests` pins the scope cost of a publish to
  one such handler with the Clock: the handler object and the context's handler field over a publish to a static handler taking the Clock
  (whose context holds the Clock too). The null check decision 76 asked to measure: ADR, Instance handler classes, Failures. A publish
  context that builds a disposable instance handler on first use also holds the unkeyed provider, to resolve the handler's disposer then
  (OQ-95).
- **Measured** (2026-12-03, decision 81's benchmarks; README, Handler shapes): a publish per scope to one instance handler that takes the
  repository and the logger allocates 40 B more than to a static handler taking them (the 32 B handler and its field; under the interim
  the context holds the two services in either shape), to five such handlers 200 B more, and 5 to 8 ns and 26 to 43 ns more. The
  alternative would hold the provider instead of the two service fields (8 B less per such context here) and resolve the services once per
  handler built; it was not measured.

### OQ-99: How a host recognizes a referenced instance handler class (2026-12-01)

Instance handlers need no manifest change (ADR, Cross-assembly discovery), so a referenced instance handler class looks like any
referenced handler: `[KeryxHandler]` without `StaticInvoker`, one public constructor, an instance `InvokeAsync`. The new host behaviors
(lazy construction in a publish context, the shared parameterless instance, disposal) must apply to instance handlers only: a
non-static class's generated constructor and a static container's `Invoker` only assign fields and are never disposable.

- **Interim:** a host classifies a referenced handler class in this order. (1) `[KeryxHandler(StaticInvoker = true)]`: a static
  invoker (a static `InvokeAsync`, never constructed; its implicit public constructor carries no `[GeneratedCode]`, which is why this
  comes first). (2) Otherwise, `[GeneratedCode("Keryx", ...)]` on its public constructor (a non-static class with a static handler) or
  on the class itself (an `Invoker`, which carries it at type level): a constructed static handler. (3) Otherwise: an instance handler
  class, whose constructor the user wrote. Keryx generates those attributes and reference assemblies keep them. Only group 3 gets the
  new behaviors: built lazily in a publish context, shared when its constructor has no parameters and it is not disposable (OQ-94), and
  disposed by the scope state when disposable. Groups 1 and 2 are built as today, and a disposable class in either is still KRX034, as
  in today's host (which leaves out any disposable referenced handler class, static invoker or not).
- **Proposal:** confirm. Alternative: an additive `[KeryxHandler(Instance = true)]` property, which older hosts ignore, at the cost of the
  manifest shape.

### OQ-100: How a host names a static container's handler (2026-12-01)

A static container's `[KeryxHandler]` is on its generated `Invoker` (owner decision 70), so a referenced manifest names
`CreateOrder.Invoker`. Three places name a handler class: `[assembly: ExcludeHandler(typeof(X))]` (KRX036, KRX039), KRX009's target
(`HandlerClass.Handle`) and the handler-order tie break (ordinal fully qualified handler class name).

- **Interim:** a host treats a manifest entry whose class is a nested class named `Invoker` with Keryx's type-level `[GeneratedCode]`,
  inside a static class, as that static class's handler: `ExcludeHandler` matches either the container or the `Invoker`
  (`typeof(AuditOrders)` or `typeof(AuditOrders.Invoker)`), KRX009 names `AuditOrders.Handle`, and the handler-order tie break uses the
  container's name, so moving a handler between a non-static class and a static container of the same name keeps its order. An own
  static container's handler is named by the container already. A host that names one handler both ways uses both exclusions, so
  neither is KRX036 (KRX039 for a request handler: OQ-105).
- **Proposal:** confirm. Alternative: name the `Invoker` everywhere, which needs no recognition rule but makes users write a generated
  type's name in `ExcludeHandler` and shows it in diagnostics.

### OQ-101: Which requests a malformed handler class beside them covers (2026-12-01)

Owner decision 75: "An instance Handle in a class nested beside the request counts as a handler candidate (targeted KRX003 instead of
KRX001)." So such a candidate whose `Handle` omits or mistypes the request gets KRX003, and KRX001 is not added: KRX001 counts every
request that the candidate's containing type directly nests, and that no other candidate handles, as handled by a malformed handler, as
it does for the other handlers the generators skip (ADR, Which methods are handler candidates; the KRX001 and KRX003 rows). Two things
the decision leaves open:

- **A container that nests several requests.** The candidate takes no request (or a mistyped one), so which nested request it was meant
  for is unknown.
- **The older static clause.** A static `Handle` on a request's containing type that omits or mistypes the request is a candidate since
  the first design, and gets both KRX003 on the method and KRX001 on the request today.

- **Interim:** every request the containing type directly nests that no other candidate handles counts as handled, however many there
  are, so the targeted KRX003 is the only error ("instead of KRX001", whichever request was meant); fixing the `Handle` brings KRX001
  back for the requests it still does not take. The static clause keeps its behavior (both reported): decision 75 is about the instance
  clause, and nothing that reports today changes without a decision.
- **Proposal:** confirm. Alternatives: suppress KRX001 only when the container nests exactly one unhandled request (with several, the
  author sees which requests are unhandled, but gets two errors for one mistake); and let the static clause follow the instance one, so
  both clauses behave alike.

### OQ-102: `required` members of an instance handler class (2026-12-01)

Owner decision 74 makes "required members" KRX007. Decision 57 limited the check to the members a handler class declares, because a
handler class had no base class; decision 80 allows base classes for instance handler classes, and a base with `required` members makes
the host's generated `new H(...)` fail with CS9035 in generated code, in the handler's host or in any host that references it. C# lets a
constructor with `[SetsRequiredMembers]` be called without setting them.

- **Interim:** KRX007 reports an instance handler class that declares or inherits a `required` member, whether or not the constructor
  Keryx calls carries `[SetsRequiredMembers]`, as the decision's words say. The rule is checked where the class is compiled; a host
  does not check it again for a referenced class (as for every other handler-class rule), so a base in a third assembly that gains a
  `required` member after the library was built fails the host's generated code with CS9035 until the library is rebuilt. Tests: a
  `required` member declared in the class, inherited from a base in the same compilation and inherited from a base in a referenced
  assembly, each KRX007.
- **Proposal:** confirm. Alternative: exempt a class whose constructor Keryx calls carries `[SetsRequiredMembers]`, since the compiler
  then accepts `new H(...)`; it trusts the attribute's claim that the constructor sets them.

### OQ-103: The manifest entry of an instance handler class whose constructor is not public (2026-12-01)

Owner decision 74 lets a host's instance handler class have an `internal` (or `protected internal`) constructor. Generated member
accessibility follows the handler's signature (request, response), so a `public` class with a public signature would get a public
`InvokeAsync` and `[KeryxHandler]`, enter the host's manifest, and be composed by any host that references this one, which cannot call
the constructor (today's host leaves such an entry out with KRX034, "not exactly one public constructor"). A constructor parameter of an
`internal` type has the same effect.

- **Interim:** an instance handler class gets `[KeryxHandler]` only when the constructor Keryx calls is `public` and every parameter
  type of it is effectively public. Otherwise, in a host, it is a host-internal handler: no `[KeryxHandler]`, so no manifest entry, and
  its own host composes it as usual; its `InvokeAsync` keeps the accessibility its signature gives it, so a unit test in the host can
  still call it. Outside a host the case cannot arise (KRX007 requires a `public` constructor and KRX016 effectively public parameter
  types). Tests: a snapshot of a host with a public instance handler class whose constructor is `internal`, and one whose constructor
  takes an `internal` service, both without `[KeryxHandler]`.
- **Proposal:** confirm. Alternative: make such a class's `InvokeAsync` `internal` too, which says more plainly that it is host-internal
  but changes accessibility by something other than the signature.

### OQ-104: KRX027 and static members (2026-12-01)

Owner decision 77 reports "non-readonly fields, settable properties and reassigned primary-constructor parameters of an instance handler
class" (KRX027), because one instance serves concurrent calls. Static fields and properties are shared by every instance, and by all
code in the process, whatever the handler's lifetime.

- **Interim:** KRX027 reports instance members only: a non-readonly instance field, a field-like instance event (its backing field; added in
  review), an instance property with a `set` accessor (an `init` accessor is not reported), and a primary-constructor parameter that a
  member body writes (an assignment, a compound assignment, `??=`, `++` or `--`, or a `ref` or `out` argument). A static non-readonly field
  or settable static property is not reported: it is shared for any class, handler or not, and is not made shared by Keryx's lifetime.
  Tests: each reported shape; an `init` property, a parameter only read or passed as `in`, a `readonly` field and a static mutable field not
  reported.
- **Proposal:** confirm. Alternative: report static mutable members of an instance handler class too, with their own message.
- **Implemented** (2026-12-01, the disposal step) as the interim: `HandlerAnalysis.AnalyzeMutableState`, from `HandlerAnalyzer` only (the
  generators do not run it). Tests: `InstanceHandlerAnalyzerTests.KRX027_*` (each reported shape, a base class's members in the same
  compilation, not reported for an `init` property, a `readonly` field, static members, a read or `in` parameter, shadowing names, an
  object initializer, a static handler's class or a base class in a referenced assembly) and
  `HandlerAnalyzerTests.Reports_Every_Rule_With_Its_Message`. How a written parameter is found is OQ-109.

### OQ-105: `ExcludeHandler` naming a host's own static container's `Invoker` (2026-12-01)

OQ-100 lets `ExcludeHandler` name a referenced static container's handler by the container or by its generated `Invoker`, and says the
host's own static container is "named by the container already". A host's own static container whose handler injects services also
gets an `Invoker` (owner decision 70: it is generated in every assembly, so a host that references this host can construct it), so
`[assembly: ExcludeHandler(typeof(Own.Invoker))]` compiles in the host. The host composes from its compilation without the handler
generator's output, so while it composes, `Own.Invoker` is an error type (the generated class does not exist yet).

- **Interim:** naming the host's own static container's `Invoker` is the same as naming the container: a request or stream request
  handler is KRX039 ("names a stream request handler, which a host cannot exclude"), and the handler stays; a notification handler is
  KRX036, as naming any of the host's own notification handlers is (OQ-45). The host recognizes the operand by name: a type named
  `Invoker` directly inside the static class of one of its own handlers, which is either the error type (while composing) or Keryx's
  generated class. Naming one request or stream request handler both ways (the container and its `Invoker`, referenced or the host's
  own) reports KRX039 once per attribute, on each, and neither is KRX036; a repeated identical operand is reported once, as before.
  Tests: `CrossAssemblyTests.KRX039_For_A_Hosts_Own_Static_Container_Named_By_Its_Invoker`,
  `KRX036_For_A_Hosts_Own_Static_Containers_Notification_Handler_Named_By_Its_Invoker` and
  `ExcludeHandler_Naming_A_Static_Containers_Handler_Both_Ways_Is_Not_KRX036`.
- **Proposal:** confirm. Alternative: report the `Invoker` operand as KRX036 ("not part of any pipeline"), since the host never
  composes its own `Invoker`; that reads as if the exclusion of a request handler were merely ineffective, where KRX039 says why. For a
  handler named both ways: KRX039 once in total (on the first attribute) and the other attribute counted as used, which reports less
  but leaves an attribute that names a request handler without its own error.

### OQ-108: KRX026 next to KRX013 and KRX003 on one instance handler (2026-12-01)

KRX026 (owner decision 72) reports every parameter of an instance handler method other than its request or notification and one
`CancellationToken`. Such a parameter can also break KRX013 (`ref`, `in`, `out`, `params`), and a candidate beside a request whose only
other parameter is not the request gets KRX003 (no request parameter) for the same parameter. The decision does not say which reports.

- **Interim:** a parameter that KRX013 already reports for its kind (`ref`, `in`, `out`, `params`) gets no KRX026 too, so one mistake is
  one error and the _Move to the constructor_ fix is not offered for a parameter the constructor could not take either (fixing the
  KRX013 brings the KRX026 back); a ref struct or pointer parameter of an instance handler gets KRX026 only (the "stored in a field" reason
  of KRX013 is about static handlers' injected parameters). A candidate beside a request that takes, say, `Handle(int value)` gets both
  KRX003 (no request parameter) and KRX026 (it injects `value`): the two say different things, the request is missing and the method
  injects a service. Tests: `HandlerAnalyzerTests.Reports_Every_Rule_With_Its_Message`,
  `InstanceHandlerAnalyzerTests.KRX003_Instead_Of_KRX001_For_A_Class_Beside_The_Request`,
  `InstanceHandlerAnalyzerTests.KRX026_Only_For_A_Ref_Struct_Or_Pointer_Parameter`.
- **Proposal:** confirm. Alternative: report KRX026 on every such parameter whatever else it breaks, which is simpler to state but gives
  two errors for one `ref` parameter.

### OQ-109: How KRX027 finds a reassigned primary-constructor parameter (2026-12-01)

Owner decision 77 reports "reassigned primary-constructor parameters" of an instance handler class, and the ADR lists the writes
(an assignment, a compound assignment, `??=`, `++`/`--`, a `ref` or `out` argument) in the class or in a base class declared in the same
compilation. KRX027 runs in `HandlerAnalyzer`'s symbol action, which has no semantic model for the class's members, and the base class
case needs the base's member bodies, which an operation action registered for the handler class never sees. Roslyn's public API has no
"is this parameter captured and written" query.

- **Interim:** `HandlerAnalysis.AnalyzeMutableState` finds the writes by syntax, conservatively, in the declaration part that has the
  parameter list: an identifier with the parameter's name that is the left side of an assignment of any kind (a deconstruction included),
  the operand of `++` or `--`, or a `ref` or `out` argument. It does not count an identifier that something else with the same name could
  mean: a parameter of an enclosing method, accessor (`value`), local function or lambda, a local, pattern, loop, catch or query variable
  declared anywhere in the member, a member of the class with the parameter's name, an identifier after a dot, in an object or `with`
  initializer, or in a nested type. A parameter of the class that an accessible member of a base class shadows (CS9179) is not reported:
  the name binds to that member, which KRX027 reports when it is mutable state. A write in a field, field-like event or property
  initializer is not counted either (it runs once, while the instance is constructed, and does not capture the parameter), unless it is
  inside a lambda, anonymous method or local function there, which captures it (both added in review). So it can miss a write (for
  example through a `ref` local, `ref p` outside an argument, or in a member that also declares a local of that name), but it does not
  report a parameter that is only read. A record's parameters are not checked (a positional record class is KRX007). Reported once per
  parameter, on the parameter (on the handler class for a base class's). The declaration's members are walked once for all parameters.
  Tests: `InstanceHandlerAnalyzerTests.KRX027_*`.
- **Proposal:** confirm. Alternative: a semantic check, through a `SymbolStartAction` on the handler class with operation actions for its
  own members (exact for the class itself) plus a compilation-end pass for base classes (a compilation-end diagnostic is not shown live
  in the IDE).

### OQ-110: _Add handler class_ when the name `Handler` is taken (2026-12-01)

The KRX001 code fix's second action (ADR, Diagnostics and code fixes; owner decisions 72 and 75) writes `public sealed partial class
Handler` next to a nested request. The request's containing type may already have a member or nested type named `Handler`, or be named
`Handler` itself (CS0542). The ADR names the class and does not say what to do then.

- **Interim:** the action uses `Handler2`, `Handler3`, ... (the first name no member of the containing type has and that is not the
  containing type's own name), as the top-level case already numbers `{RequestName}Handler`. A top-level request's new static container
  takes its numbered name the same way, and nests `Handler`, which cannot collide in a new class. Test:
  `MissingHandlerCodeFixTests.Should_Add_A_Handler_Class_With_A_Suffix_When_Handler_Is_Taken`.
- **Proposal:** confirm. Alternative: name the class after the request (`CommandHandler`), which collides less but breaks the documented
  `Ship.Handler` shape.

### OQ-111: The "Use constructor injection" refactoring (2026-12-01)

The research behind owner decisions 69 to 81 (`instance-handlers.noindex/report.md`, recommendation 12) proposes a refactoring, "Use
constructor injection", offered both ways: from a static `Handle` with injected parameters (in a static container or a non-static
handler class) to an instance handler class whose primary constructor takes those services and whose instance `Handle` takes only the
request and the token, and back. The ADR's list of code fixes (Diagnostics and code fixes) and decisions 69 to 81 do not include it;
decision 71 says code fixes steer new code to the new shapes, and decision 72's KRX026 has its own _Move to the constructor_ fix for one
parameter of an instance `Handle`. The disposal step was asked to build "the code fixes and refactorings the spec lists (e.g. 'Use
constructor injection' both ways)".

- **Interim:** not built; the ADR's code-fix list does not include it. KRX026's _Move to the constructor_ fix and KRX001's _Add handler
  class_ action are the code fixes that produce instance handler classes.
- **Proposal:** decide whether to offer it. If yes: a refactoring (no diagnostic) on a handler method, both ways; static to instance
  moves the injected parameters to a primary constructor of a new `sealed partial class Handler` nested beside the request (or keeps the
  class and makes `Handle` an instance method when it is a non-static handler class), keeping `[FromKeyedServices]` and default values;
  instance to static moves the constructor parameters back to the method, only when the class holds nothing else. Alternative: leave it
  out; the shapes are simple to write by hand and KRX026's fix covers the common mistake.

### OQ-112: Internal handler classes through unsafe accessors, and KRX050 (2026-12-03)

Asked for by the owner as an alternative to OQ-93 for hiding handlers: a library's handler classes may be `internal`, and the members
Keryx generates into every handler class are an error to use outside generated code. Built in one change (ADR 0001, Internal handler
classes):

- KRX004 no longer asks for `public` outside a host; narrower than `internal` is still an error. A library's internal handler classes
  with a public signature are in its manifest (`FormatVersion` stays 1: the entry is unchanged). A host's own internal handlers stay out
  of its manifest.
- A host that cannot name a referenced handler class holds it as `object` and constructs and calls it through `[UnsafeAccessor]`
  methods with `[UnsafeAccessorType]` (.NET 10). Decisions 42, 43, 73, 78 and 79 are unchanged for those handlers. Measured against the
  same handlers in public classes (Readme, Referenced handler shapes): the same allocation in every row, and times within noise under
  the JIT (at most 1.5 % apart) and NativeAOT (at most 5 % apart, either way). OQ-93's DI resolution cost +12.4 ns (JIT) and +26.3 ns
  (NativeAOT) per scope; this costs nothing measurable.
- The generated constructor, `InvokeAsync`, an `Invoker`'s constructor and `InvokeAsync`, and a host's static entry carry
  `[Experimental("KRX050")]`; a host's generated files disable KRX050 in their header pragma.

- **Interim:** as built. Open points for the owner:
    1. Tests that call the invoker directly (Readme, Testing handlers) now suppress KRX050. Alternative: leave `InvokeAsync` unmarked and
       mark only the constructor and the static entry.
    2. An `Invoker` class is not marked, only its members, because `ExcludeHandler(typeof(C.Invoker))` names it (OQ-100), so it still shows
       in IntelliSense for a public static container.
    3. An accessor binds at run time: a library replaced after the host was built fails with `MissingMethodException` at the handler's
       first use. No build-time check is possible for a member the compiler cannot see.
    4. `private` nested handler classes are still KRX004; an accessor could reach them too.
- **Proposal:** keep it. If the accessors ever measure worse on another runtime, back out only the host's accessor path (KRX004's old
  rule returns) and keep KRX050.
- **Owner, 2026-12-04:** internal is the default. Built on top of the above:
    - The generated members are `internal` on every handler class, public ones included, so a referencing host reaches every referenced
      handler through accessors (directly when the library names it in `[InternalsVisibleTo]`).
    - A reference assembly drops internal members, so the host can no longer read the generated constructor from the class. The
      manifest entry lists it (`Services`, `ServiceKeys`, `ServiceDefaults`, `Instance`), and `FormatVersion` is 2. A host still reads
      format 1 (public members). A host on an older Keryx reports KRX032 for a format 2 library.
    - KRX004's code fix adds `internal`, and the Readme and samples write handler-only classes `internal`. A static container that
      nests a public request stays `public`.
    - This settles open point 2 for referenced code: an `Invoker` is internal, so a host names a referenced static container in
      `ExcludeHandler` by the container (or by the `Invoker` with `[InternalsVisibleTo]`). Open point 1 changes: a test in another
      assembly needs `[InternalsVisibleTo]` as well as the KRX050 suppression.
    - New open point: the keys and default values travel in the manifest as C# expression text the host pastes into its generated
      code. They are what the handler generator already wrote into the generated constructor; an alternative is typed attribute
      arguments (`object[]`) with a marker for "no key".

### OQ-113: What a transport knows about a received event (2026-12-22)

A transport has more than the event: a message ID, a delivery count, headers. An inbox behavior needs the message ID, and
`Received<TEvent>` carries only the event.

- **Interim:** the request carries the event only. The code that takes the event off the queue puts the rest in a scoped service before it
  sends, one DI scope per message, and behaviors and handlers inject it. Keryx has no opinion on its shape.
- **Proposal:** keep it. Every transport has other metadata, and a property on `Received<TEvent>` would put one of their models in Keryx.
  Alternative: a second, optional constructor parameter `IReadOnlyDictionary<string, object?>`; it can be added later without breaking
  anything.

### OQ-114: How far the check for an event with no handler reaches (2026-12-22)

KRX001 and KRX030 report a request type's declaration. `Received<TEvent, TResponse>` has none, so the only thing to check is a send.

- **Interim:** an analyzer in a host reports KRX030 where the host's own code, generated code included, passes a closed
  `Received<TEvent, TResponse>` to `Send` and no composed handler answers it. Not checked: a library's sends (its hosts are unknown), a
  request held as `IRequest<T>` and a sender that is generic in the event or the response; those throw `KeryxHandlerNotFoundException`. It
  is an analyzer and not the host generator because one generator does not see another's output; it reads the composed set from the typed
  overloads of the generated `KeryxMediator`.
- **Proposal:** keep it. A framework that declares its subscriptions elsewhere (a table of events, attributes) knows events nobody sends in
  source, and reports those itself. Alternative: record a library's sends in its manifest and let the host check them, which needs a new
  manifest entry (and format version) for a case a test finds.

### OQ-115: A nullable response of a received event's handler (2026-12-22)

The manifest names a request with `typeof`, which has no nullable reference annotations, so a host cannot know that a referenced handler
returns `string?`.

- **Interim:** the request a handler implies has no annotations anywhere in the event or response, in the host's own handlers too, so moving
  a handler between the host and a library changes nothing. A handler that returns `ValueTask<string?>` is warning KRX017 and is
  dispatched as `Received<TEvent, string>`.
- **Proposal:** keep it. An outcome that may be absent is better a case of the outcome. Alternative: write the annotations into the
  manifest (a string beside the `typeof`), which needs a new format version.

### OQ-116: What `IReceived` gives a behavior (2026-12-22)

A behavior for every received event (an inbox, a validator) is constrained to `IReceived`, and cannot name the event's type: a method with a
`TEvent` type parameter is KRX019. The interface shipped to review as an empty marker. Adding a member after a release would break any type
that implements it, and an application's own request could implement it and pass for a received event.

- **Interim:** `object Event { get; }`, and an internal member, so only Keryx implements the interface. Reading a struct event through it
  boxes the event; `Received<TEvent>.Event` does not.
- **Proposal:** keep it. Alternative: an open behavior shape that names the event
  (`Handle<TEvent, TResponse, TNext>(Received<TEvent, TResponse> request, ...)`), which boxes nothing and needs a new KRX019 shape; it can
  be added later without breaking anything.

### OQ-117: Which handlers `ExcludeHandler` can name, and in which hosts (2026-12-22)

A host chooses between two handlers of one event with `ExcludeHandler`. `typeof` cannot name a library's internal handler class, the
accessibility the ADR recommends, and a test host that references the app did not see what the app had chosen: with an internal handler in the
app it ran the library's handler, which the app excludes.

- **Interim:** `ExcludeHandler(string handlerTypeName, string assemblyName)` names a class by its metadata name, for notification handlers
  too, with KRX036 for a name that matches nothing. `HandlerType` is therefore nullable. A host leaves out the handlers of received events
  that a host it references excludes; it tells a host from a library by the generated `KeryxMediator`. It does not do so for notification
  handlers, whose exclusions a test host has always repeated.
- **Proposal:** keep both. Alternatives: the host's own handler wins without an attribute (a duplicate would no longer be reported, and two
  libraries would still need a choice); exclude by event and assembly (`typeof(Received<X>), "Orders"`), which does not name an internal class
  but does nothing for notifications.

## Decided

### Received events (Keryx issue 60, 2026-12-22)

The issue reverses, for one type, the ADR's "generic request types" non-goal and the rule that a request is handled in the assembly that
declares it: a handler for an event whose assembly does not reference Keryx. The ADR has the design (Requests and notifications, Received
events) and the shapes considered (Alternatives considered). The questions it settles:

- **How the response is fixed:** by the handler's return type. The generators construct `Received<TEvent, TResponse>` from it, and the
  handler takes its base `Received<TEvent>`.
- **How `Send` infers it:** from the request, which implements `IRequest<TResponse>`. `ISender` is unchanged.
- **Two assemblies that handle one event:** KRX005 from the host, for received events only, whatever each handler responds with; none is
  dispatched until `[assembly: ExcludeHandler]` leaves one (by name for an internal handler class, OQ-117). This brings back, for them, the check open-questions-v1 OQ-60 removed, and
  makes them an exception to open-questions-v1 OQ-59 (KRX039).
- **What stays:** KRX012 for every other generic request, KRX023 and KRX001 for every other request.

Tests: `ReceivedEventTests`, and the sample host, which handles one event in `Keryx.Samples.Orders` and one of its own, both declared by
`Keryx.Samples.Payments.Contracts`, which does not reference Keryx.

### Dispatch-scaling sizes (2026-12-01)

Owner decision 68 (2026-12-01: "Drop 100, keep 1,000"): the dispatch-scaling benchmarks measure hosts with 20, 50 and 1,000 request
types. 20 is below `DispatchThreshold` (32), 50 just above it, and 1,000 is the stress point: Keryx's largest ratio to the floor under the
JIT (1.77 times) and where decision 58's `ThrowIfNull` cost showed (OQ-88). The 100-type host told nothing the 50-type one does not:
Keryx measured the same at both under both runtimes (JIT 12.0 and 12.2 ns, NativeAOT 20.8 and 20.6 ns, in the README's runs), and
1,000 types shows how the other libraries scale more clearly.

- **Removed:** `DispatchScale100` and the five `Keryx.Benchmarks.Dispatch100.*` subject projects (Baseline, KeryxHost, MediatorScoped,
  MediatorSingleton, MediatRHandlers). `GenerateDispatchScale.cs` generates 20, 50 and 1,000 only, so its output
  (`DispatchScaleSubjects.props`, `Comparison/DispatchScaleBenchmarks.cs`) and `Keryx.slnx` no longer list them, and its `--check` would
  report a leftover `Dispatch100` folder or `Keryx.slnx` entry. `Verification.Scenarios` drops the class; `--verify` counts 368
  comparison benchmarks under the JIT (373 before).
- **Measured:** nothing. The README's 20, 50 and 1,000-type tables keep their numbers; its notes that quoted the 100-type column now
  quote the 50 and 1,000-type ones. Earlier entries' 100-type measurements (OQ-86, OQ-87, OQ-88, OQ-89) stay as the record.
- **Folded** into the ADR (status, a thirty-seventh amendment, and a line on the twenty-fifth; Benchmarks, the scenario list and dispatch
  scaling), the README ("Send across 20, 50 and 1,000 request types"), handoff.md, whats-left.md, the CI workflow's comment and the
  benchmark project's comments. No term changes.

### OQ-106: KRX025 for instance handler classes until the disposable scope state exists (2026-12-01)

Owner decision 79 lifts KRX025 for instance handler classes together with a disposable scope state that disposes the handler instances
the contexts built (OQ-94, OQ-95). The instance handler step implements construction (decisions 72 to 75, 78 and 80) and leaves
disposal to the next step, so between the two a disposable instance handler class would be built once per scope and never disposed.

- **Interim:** KRX025 still reports an instance handler class that implements `IDisposable` or `IAsyncDisposable` (directly or through a
  base class or interface), with its current message, and the handler generator skips it, as for a static handler's class; a host still
  leaves out a referenced disposable handler class with KRX034, whatever its group (OQ-99). Nothing is constructed that nothing disposes.
  Tests: `InstanceHandlerAnalyzerTests.KRX025_Still_Covers_A_Disposable_Instance_Handler_Class`.
- **Proposal:** lift it in the disposal step (step 5 of the plan in [whats-left.md](../whats-left.md)), as decision 79 says, together
  with the disposable scope state, and close this entry then.
- **Decision** (2026-12-01, closed by implementing owner decision 79 as the proposal said): KRX025 reports only a static handler's class
  (its message now says so and points at instance handler classes); a disposable instance handler class is generated and composed, own or
  referenced (a referenced disposable class is KRX034 only when it is not an instance handler class, OQ-99), and the host disposes it with
  the scope (OQ-95; first through the scope state, then, after review, through a handler disposer).
  `InstanceHandlerAnalyzerTests.KRX025_Still_Covers_A_Disposable_Instance_Handler_Class` became
  `KRX025_Is_Not_Reported_For_A_Disposable_Instance_Handler_Class`.

### OQ-107: A notification's instance handlers are built when the publish context is created, until lazy construction exists (2026-12-01)

Owner decision 76 builds a notification's instance handlers lazily inside the publish loop, so that a throwing constructor fails only that
handler (ADR, Instance handler classes, Lifetime and Failures; OQ-98 for their services). The instance handler step was asked to leave lazy
publish construction to the next step without leaving notification instance handlers half-working.

- **Interim:** a publish context constructs its instance handlers with constructor parameters in its own constructor, after resolving its
  services, into `readonly` `Handler{i}` fields, exactly as it constructs a referenced handler (decision 42), so a constructor-only service
  is a local of the context's constructor and a shared one a `ServiceN` field (decision 43). A throwing constructor therefore fails context
  creation, and so the whole publish, like a service that cannot be resolved, and the next publish retries (the context is not stored). A
  parameterless (shared) instance handler is already read inside its slot of the publish strategy (OQ-97), so its throwing constructor is
  collected as that handler's failure. Every other behavior of a notification instance handler (lifetime once per scope and pipeline,
  sharing, handler order, both strategies) is the specified one. Tests: `InstanceHandlerRuntimeTests` (the interim's failure pinned by
  `A_Throwing_Constructor_Fails_The_Call_And_The_Next_Call_Retries`: the whole publish fails, no handler runs, the next publish retries),
  `HostGeneratorTests.Should_Construct_Instance_Handlers_In_Their_Contexts_And_Share_Parameterless_Ones`, and the scope bytes in
  `HostAllocationTests.An_Own_Instance_Handler_Costs_A_Scope_One_Handler_Object_And_A_Shared_One_Nothing`.
- **Proposal:** implement decision 76's lazy construction (a non-readonly `Handler{i}` written with `Interlocked.CompareExchange`, its
  services held in fields, OQ-98) in step 5 of the plan ([whats-left.md](../whats-left.md)), with its null check measured, change the
  pinned failure and scope bytes on purpose, and close this entry then.
- **Decision** (2026-12-01, closed by implementing owner decision 76 as the proposal said): a publish context builds an instance handler
  class on first use inside its slot of the publish strategy, through an inlined `__GetHandler{i}()` (`Volatile.Read`) and a non-inlined
  `__CreateHandler{i}()` (`Interlocked.CompareExchange`), under both strategies.
  `InstanceHandlerRuntimeTests.A_Throwing_Constructor_Fails_The_Call_And_The_Next_Call_Retries` now pins a sequential and a parallel
  publish whose throwing handler is the only failure in the `AggregateException` while the handlers before and after it run, and the next
  publish retries; `HostAllocationTests` pins the scope bytes (four pointers over a static handler with the Clock instead of three). The
  null check, measured: ADR, Instance handler classes, Failures.

### Static containers and instance handler classes (2026-12-01)

Owner decisions 69 to 81 (2026-12-01, "Instance handlers and DI", all additive). The owner asked for instance `Handle` methods with
constructor injection while keeping the static container class, and for as much of the static handler's speed and allocation contract as
possible. The research behind the decisions, with design studies, a prior-art survey and a micro-benchmark, is in the session
scratchpad's `instance-handlers.noindex` folder (`report.md`, `critique.md`, `context-constructed/design.md`, `static-facade/design.md`,
`di-resolved/design.md`, `struct-handler/design.md`, `singleton-lifetime/design.md`, `prior-art/prior-art.md`, `bench/results.md`);
where it differs from the decisions, the decisions win (it recommended keeping KRX025, an `object`-only rule and an info KRX028).

The owner's decisions, as given:

- **69.** "Support both F and A. F: a static container class (static partial class) may hold a static Handle with injected method
  parameters (lift KRX014). A: an instance handler class with constructor injection and an instance Handle."
- **70.** "F's generated shape: a nested generated `Invoker` class (e.g. CreateOrder.Invoker) holding the __keryx_p_ fields, the public
  constructor and InvokeAsync, carrying [KeryxHandler]; hosts construct it as they construct referenced handlers today (existing hosts
  keep working); a host's own static handler still uses the static entry. Unit tests: new CreateOrder.Invoker(fake).InvokeAsync(cmd, ct)."
- **71.** "Existing non-static handler classes with a static Handle and method injection keep today's generated members on the class
  itself (no break; v0.1.0 is tagged). Docs and code fixes steer new code to static containers."
- **72.** "Instance Handle may NOT take injected services (forbid mixing): only the request and an optional CancellationToken. New KRX026
  with a 'Move to the constructor' code fix."
- **73.** "Instance handler lifetime: constructed by the pipeline context once per scope and pipeline, on first use, cached; not
  registered in DI. Decision 44 narrows to 'own handler classes whose Handle is static'. DI registration (approach B) is a documented open
  follow-up (new OQ)."
- **74.** "Constructor: exactly one non-private constructor, ordinary or primary (the implicit one when none is declared); public outside
  a host, may be internal inside one; several constructors, required members or a positional record class are KRX007."
- **75.** "Placement: any partial class may be an instance handler (nested in a static container, the documented shape and what code
  fixes produce, or a non-static container nesting its own request). An instance Handle in a class nested beside the request counts as a
  handler candidate (targeted KRX003 instead of KRX001)."
- **76.** "A throwing constructor is that handler's failure only: notification handlers are constructed lazily inside the publish loop
  (on first use), so the exception is aggregated like any handler exception; request and stream handlers fail the call. Measure the null
  check."
- **77.** "Mutable state: new warning KRX027 on non-readonly fields, settable properties and reassigned primary-constructor parameters
  of an instance handler class (one instance serves concurrent calls in a scope; also the shared instance of decision 78)."
- **78.** "Instance handler with no constructor parameters: one shared instance per process (static readonly field in generated code),
  no pipeline context, no per-scope cost. (No KRX028.)"
- **79.** "Disposal: instance handler classes may implement IDisposable/IAsyncDisposable (KRX025 lifted for them, stays for static
  handlers' classes): a host that composes a disposable instance handler makes its scope state disposable (registered so the container
  disposes it with the scope), which disposes every handler instance it built; scopes/hosts without disposable handlers pay nothing.
  Decide what a disposable parameterless (shared, decision 78) handler does (likely: constructed per scope instead, or disposed with the
  root) and record it."
- **80.** "Base classes: instance handler classes may derive from any accessible base class with an accessible constructor (user
  constructor chains); KRX015 also checks inherited members for generated names; static handler classes keep decision 57's object-only
  rule."
- **81.** "Defaults (owner did not object): test [MethodImpl(AggressiveInlining)] on the generated instance InvokeAsync/__SendN for
  NativeAOT and keep it only if measured better; document the first-use race (constructor may run twice; constructors should only
  assign); add instance and async variants to the real benchmark host (TypicalPing, TypicalPinged1/5, RealWorldBehaviors/Publish
  ScopePerRequest), JIT and NativeAOT, and pin per-scope bytes in HostAllocationTests, before shipping."

What the research measured (Apple M4 Max, .NET 10.0.15, one synchronous request handler returning `ValueTask<int>` with a singleton and a
scoped service, no behaviors; only runs no busy process overlapped): today's static entry 0.54 to 0.56 ns per long-lived `Send` under the
JIT and 1.03 to 1.06 ns under NativeAOT, 0 B; an instance handler built by the context 0.68 to 0.70 ns and 1.49 to 1.50 ns, 0 B, and
+24 B, +4.7 ns (JIT) and +5.7 ns (NativeAOT) per scope; a handler resolved from DI once per scope +17.1 and +32.0 ns per scope; a
transient resolved per call 32 B per `Send`; a class built per call 32 B per `Send` under NativeAOT. Async handlers were not measured.

- **Spec** (this entry's step, docs only): folded into the ADR (status, a thirty-eighth amendment; the decision paragraph; Handlers:
  candidates, rules, classes, the example with both new shapes, a new "Instance handler classes" subsection, Injected parameters;
  Diagnostics: KRX001, KRX002, KRX003, KRX007, KRX013, KRX014 retired, KRX015, KRX016, KRX018, KRX025, KRX034, KRX036, new KRX026 and
  KRX027, the code fixes; Generated pipeline shape; Notifications; Mediator; DI registration; Cross-assembly discovery: manifest, how the
  host reads it, host control, versioning; Attribute reference; Performance contract; Alternatives considered; Consequences), CONTEXT.md (handler, handler class, invoker, pipeline
  context, scope state, and the new static container, instance handler class and `Invoker` terms), whats-left.md (the planned steps)
  and handoff.md. The sub-decisions the decisions leave open are OQ-93 (DI registration, the follow-up decision 73 asks for) to OQ-104,
  Open, each with the interim the implementation follows. `FormatVersion` stays 1 (ADR, Versioning). No code, test or snapshot changed;
  the implementation follows in later steps of the same run (whats-left.md).
- **Static containers** (decisions 69 to 71; implemented 2026-12-01): KRX014 retired with its code fix; the generated nested `Invoker`
  (fields, constructor, instance `InvokeAsync`, `[KeryxHandler]`, type-level `[GeneratedCode]`) in every assembly and the static entry
  on the container in a host; KRX015 for a member or container named `Invoker` (OQ-96's interim); the host names a referenced `Invoker`
  by its container in `ExcludeHandler`, KRX009 and the handler order (OQ-100's interim), and the host's own `Invoker` in
  `ExcludeHandler` like its container (OQ-105, raised); a host that names one handler by both the container and its `Invoker` uses both
  exclusions (no KRX036; KRX039 on each for a request handler, OQ-105), and a generic nested `Invoker<T>` is not KRX015 (OQ-96). A host composes a referenced `Invoker` through its unchanged referenced-handler
  path: the host generator of `main` (7c600e7, v0.1.0's) composed the new sample library and generated the same mediator. Non-static
  handler classes generate the same text (decision 71). The KRX001 code fix writes a static container for a top-level request. The
  samples use static containers and keep one non-static class. Details in whats-left.md (step 2).
- **Instance handler classes** (decisions 72 to 75, 78 and 80; implemented 2026-12-01, without disposal, lazy publish construction and
  KRX027, which are the next step): an instance `Handle` is private and takes only its message and an optional token (KRX002 says
  `private`, its fix keeps static or instance; new KRX026 with the _Move to the constructor_ fix); candidates beside a request with the
  targeted KRX003 and no KRX001 (OQ-101's interim); KRX007 on the constructor Keryx calls (one non-private, public outside a host, not
  protected), `abstract`, `required` members declared or inherited (OQ-102's interim) and positional records; KRX013, KRX016 and KRX018
  on constructor parameters; KRX015 on inherited names; base classes allowed for instance handler classes only. The generated half is
  `[KeryxHandler]` (only for a public constructor over effectively public types, OQ-103's interim) and an instance `InvokeAsync`. In a
  host, an own instance handler takes the referenced-handler path (context construction once per scope and pipeline, decision 43
  sharing), a parameterless one is shared in a `__SharedHandler{n}` holder with an explicit static constructor (OQ-97's interim), a
  referenced one is recognized by OQ-99's interim rule, and KRX034 checks its base chain. KRX025 still covers instance handler classes
  (OQ-106) and a notification's instance handlers are built with their context (OQ-107); OQ-108 raised. Details in whats-left.md.
- **Disposal, lazy publish construction, KRX027 and code fixes** (decisions 76, 77 and 79; implemented 2026-12-01): KRX025 lifted for
  instance handler classes (OQ-106 closed); a host that composes a disposable instance handler class, own or referenced, disposes every
  instance its contexts build, race losers included, with the scope, through a transient handler disposer each context resolves after
  the handler's services (OQ-95's revised interim, after review replaced a disposable scope state; 0 B for a scope that builds none, the
  disposer and the container's tracking for one that does, pinned), a disposable parameterless handler built per scope (OQ-94);
  a publish context builds its instance handlers on first use inside the publish strategy, so a throwing constructor is that handler's
  failure under both strategies (OQ-107 closed; services held, OQ-98), measured with no allocation, no cost outside noise under the JIT
  and about 0.03 ns per handler under NativeAOT (ADR, Instance handler classes, Failures; the shared holder's class-initialization check
  of OQ-97 showed no cost in a controls run); new warning KRX027 (OQ-104's interim; OQ-109 raised); KRX001's _Add handler class_ (OQ-110
  raised; the "Use constructor injection" refactoring not built, OQ-111 raised); the
  samples show a static container with method injection, an instance handler class in the library (`GetOrder.Handler`) and a disposable
  one in the host (`SummarizeShipments`). Details in whats-left.md (step 5).
- **Benchmarks and allocation pins** (decisions 81 and 83; decided 2026-12-02, measured 2026-12-03): owner decision 83 ("Separate host",
  2026-12-02) reads decision 81's "real benchmark host" as real-world scenarios in a host like the real one: the six shapes (static,
  static container and instance handler class, each synchronous and `async`) live in
  `test/benchmark-subjects/Keryx.Benchmarks.HandlerShapes.KeryxHost`, with same-named nested types so type names do not reach the
  allocations, and `Keryx.Benchmarks.KeryxHost` generates byte for byte what it generated before. `HandlerShapesBehaviors`,
  `HandlerShapesBehaviorsScopePerRequest`, `HandlerShapesPublish1ScopePerRequest` and `HandlerShapesPublish5ScopePerRequest` (typed and
  `IMediator`, the static row the baseline of each) are in `--verify` (416 under the JIT, 378 and 38 n/a under NativeAOT). Measured with
  the README's job from one `git worktree` build, twice under the JIT and twice under NativeAOT (README, Handler shapes; ADR, Performance
  contract): per scope an instance handler costs 24 B for `TypicalPing` (1,136 B against 1,112 B, the same time), 40 B and 5 to 8 ns for
  one `TypicalPinged1` handler and 200 B and 26 to 43 ns for five; a static container costs what a static handler costs, every synchronous
  shape allocates and measures the same from the long-lived scope (JIT 122 to 127 ns, NativeAOT 148 to 151 ns), and an `async` `Handle`
  that completes synchronously allocates nothing more and adds about 8 ns (JIT) and 10 ns (NativeAOT), its state machine.
  `HostAllocationTests.Each_Handler_Shape_Costs_A_Scope_What_Its_Objects_Cost` pins the same differences (3, 5 and 25 pointers on 64-bit)
  in the benchmark host's layouts, with the async variants equal to their synchronous shapes. `[MethodImpl(AggressiveInlining)]` (decision
  81's default) is not generated: on the instance `InvokeAsync` it changed no machine code under either runtime, and on `__SendN` it
  changed only NativeAOT's code and two rounds of adjacent interleaved pairs measured no gain (instance rows -1.0% to +3.2%). Two rounds
  of adjacent pairs of `2568f1b` and the change on the real-world rows under the JIT measured the same bytes and Keryx's rows within -1.4%
  to +2.4%. The shared parameterless handler (decision 78) has no row: an instance `Handle` takes no services (decision 72), so it cannot
  do `TypicalPing`'s lookup, and `HostAllocationTests` already pins it at nothing per scope. The ADR (a thirty-ninth amendment; Instance
  handler classes, Performance contract, Benchmarks) records it. Details in whats-left.md (step 7).
