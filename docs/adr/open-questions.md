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

"Static containers and instance handler classes" (owner decisions 69 to 81, 2026-12-01) is the first entry decided after
v0.1.0; OQ-93 to OQ-104 were raised while writing those decisions into the ADR, OQ-105 while implementing static containers, and
OQ-106 to OQ-108 while implementing instance handler classes (Open, below).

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
  context), held by its pipeline context and disposed with the scope by the disposable scope state (OQ-95). A parameterless handler that
  is not disposable stays shared (decision 78). For a referenced handler the host decides from the class it resolves.
- **Proposal:** confirm. A disposable handler holds something it created; tying that to the scope gives it a defined end. The
  alternative, one shared instance disposed when the root provider is disposed, saves one object per scope and pipeline but needs a
  generated root singleton registered in `AddKeryx()` only for this case.

### OQ-95: What makes the scope state disposable, and how it disposes (2026-12-01)

Owner decision 79: "a host that composes a disposable instance handler makes its scope state disposable (registered so the container
disposes it with the scope), which disposes every handler instance it built; scopes/hosts without disposable handlers pay nothing." The
decision leaves open which hosts get a disposable state, how it is registered, and how disposal behaves.

- **Interim:**
    - **When.** `__KeryxScopeState` implements both `IDisposable` and `IAsyncDisposable` when the host composes at least one instance
      handler class that a pipeline context constructs and that implements either interface, directly or through a base class or
      interface: an own handler, or a referenced instance handler (OQ-99) whose class, as the host resolves it, is disposable. Otherwise
      the state is emitted as today. Both interfaces, so a scope disposed synchronously calls `Dispose` and one disposed with
      `DisposeAsync` calls `DisposeAsync`; Microsoft's container throws for a service that implements only `IAsyncDisposable` in a
      synchronously disposed scope, which the state must not cause.
    - **Registration.** Unchanged: `TryAddScoped(services, static sp => new KeryxMediator.__KeryxScopeState())`. Microsoft's container
      captures every disposable result of a scoped factory and disposes it with the scope; a state resolved from the root provider is
      disposed with the root.
    - **What it disposes.** Each context field of the state that holds a context with disposable handlers is read once; each disposable
      handler instance in it is disposed: `DisposeAsync()` (awaited) in `DisposeAsync` when the handler implements `IAsyncDisposable`, else
      `Dispose()`; `Dispose()` in `Dispose` when it implements `IDisposable`, and for a handler that implements only `IAsyncDisposable` a
      synchronous `Dispose` of the state throws `InvalidOperationException` ("'X' implements only IAsyncDisposable; dispose the scope with
      DisposeAsync"), after disposing the others, as Microsoft's container does for such a service. Order: pipelines in the state's field
      order, then handler position in a publish context; a handler cannot depend on another's disposal, since handlers cannot inject each
      other. Disposal is idempotent (an `Interlocked.Exchange` flag).
    - **Failures.** Every handler is disposed even when one throws; one exception is rethrown as it is, several as one
      `AggregateException` in disposal order.
    - **Discarded instances.** An instance built by a context that lost the first-use `CompareExchange`, or by a lazy publish construction
      that lost its race, is not used; when it is disposable, it is added (under a lock, on that rare path only) to a list the state keeps
      and disposes with the rest. Nothing is allocated for it on any other path.
    - **The container's order.** Microsoft's container disposes a scope's services in reverse order of resolution; the state is resolved
      before the services its contexts resolve, so those may be disposed before the handler's `Dispose` runs. Documented: a handler
      disposes only what it created.
    - **The cost, and decision 79's wording.** The decision says "scopes/hosts without disposable handlers pay nothing". Hosts without
      one pay nothing. In a host with one, the state is disposable in every scope, so every scope that uses any pipeline context pays
      Microsoft's container's disposables entry, the list it allocates for the scope's first disposable (the research's
      `context-constructed/design.md`, section 5.4) and a `Dispose` call, even when the scope builds no disposable
      handler. That is narrower than the decision's "scopes ... pay nothing", so it is recorded here as an open trade-off; the interim
      keeps the mechanism the decision names (a disposable scope state) and the per-scope bytes are pinned in `HostAllocationTests` when
      disposal is implemented.
- **Proposal:** confirm, and pin it in tests: a scope disposes a request's and a notification's instance handlers (sync and async), a
  host without disposable handlers emits the state unchanged (snapshot) and allocates the same per scope, a raced first use disposes the
  discarded instance, and the per-scope bytes of a scope that builds no disposable handler in a host that has one. Alternative, to make
  such scopes pay nothing as well: leave the state as it is and register a separate scoped disposer (a generated
  `KeryxMediator.__KeryxDisposables`, disposable, with a `TryAddScoped` factory) that a context resolves only when it builds a disposable
  handler and adds the instance to (race losers included, so no separate list), so only scopes that build one pay; a publish context
  with lazily built disposable handlers then holds the provider. As a side effect it is resolved after the handler's services, so the
  container disposes it, and the handlers, before them.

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

- **Interim:** KRX027 reports instance members only: a non-readonly instance field, an instance property with a `set` accessor (an
  `init` accessor is not reported), and a primary-constructor parameter that a member body writes (an assignment, a compound
  assignment, `??=`, `++` or `--`, or a `ref` or `out` argument). A static non-readonly field or settable static property is not
  reported: it is shared for any class, handler or not, and is not made shared by Keryx's lifetime. Tests: each reported shape; an
  `init` property, a parameter only read or passed as `in`, a `readonly` field and a static mutable field not reported.
- **Proposal:** confirm. Alternative: report static mutable members of an instance handler class too, with their own message.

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

## Decided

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

- **Spec** (this entry's step, docs only): folded into the ADR (status, a thirty-seventh amendment; the decision paragraph; Handlers:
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
