# ADR 0001: Keryx, a source-generated mediator

Nov 25, 2026 · @David

## Status and decision

**Status:** Accepted, 2026-11-25; amended 2026-11-26 (verification fixes and the decisions recorded in open-questions-v1.md, including the
`I…PipelineBehavior` interface names, the generic `RunsAfter<T>`/`RunsBefore<T>` forms, one analyzer assembly with the code fixes in it,
the C# 11 floor, stream behaviors that wrap the stream with optional fused hook behaviors, and a Phase 4 gate that reports instead of
stopping; the interface names, generic ordering forms and hook behaviors were replaced by the second amendment); amended again
2026-11-26 after a review of the whole design: behaviors are `static` classes marked with kind attributes and called as static methods,
replacing the behavior interfaces and their instances (KRX020 retired); stream hook behaviors are removed; ordering attributes have only
the `typeof` form; a host can mark request types as handled elsewhere with `[assembly: ExternallyHandled]` (removed by the fifth amendment); the `Keryx` package depends
on `Microsoft.Extensions.DependencyInjection.Abstractions`; the dispatch threshold is 32; and every open question up to OQ-51 is folded
in. Amended a third time 2026-11-26, after the owner's second round of decisions: only one notification behavior kind remains,
`[NotificationBehavior]` (the per-publish kind, until then `[PublishBehavior]`), and per-handler notification behaviors
(`[NotificationHandlerBehavior]`) are removed; an open behavior method must constrain its message type parameter to the kind's message
interface (KRX019); the language floor rises to C# 14, the .NET 10 SDK's default (OQ-52); and the host-only assembly attributes outside a host are warning KRX043 (OQ-54).
Amended a fourth time 2026-11-26 (OQ-56 to OQ-58): the `net11.0` dependency group is empty, because the .NET 11 shared framework carries
`Microsoft.Extensions.DependencyInjection.Abstractions`; KRX034 and KRX035 are per behavior kind; a message constraint through a derived
interface counts; and an open behavior method may write its response or item type parameter annotated (`TResponse?`), matched with
nullability. Amended a fifth time 2026-11-26, the owner's second rework: `[assembly: KeryxContracts]` and
`[assembly: ExternallyHandled]` are removed (their designs are kept in [future-requirements.md](../future-requirements.md)); a request's
or stream request's handler lives in the request's own assembly, so KRX001 applies in every assembly, hosts included, a handler of a
request declared in another assembly is the new error KRX023, and host KRX030 covers only referenced requests, as a safety net. The same
rework removes `[assembly: KeryxHost]`: a project is a host when its `KeryxHost` MSBuild property is `true`, which the package's
`build/Keryx.targets` defaults for executables and test projects, and host diagnostics without a source location of their own are reported
without a location. In the same rework a pipeline context resolves each distinct service its behavior methods inject once, into one
field shared by every behavior method of the pipeline; the generators built their output with Roslyn's `SyntaxFactory` instead of text
for a time, with its whitespace built in rather than normalized afterwards (open-questions-v1 OQ-66, decided), until the sixth amendment;
generic dispatch is written as `switch` statements, not switch expressions, so the arms keep their tail calls (open-questions-v1 OQ-67,
decided); request and stream request types are sealed, or abstract or closed bases of sealed ones (KRX024, with a code fix), a handler
of an abstract or closed request type is KRX003, a host composes only sealed request types (a referenced one that is not sealed is
KRX038, open-questions-v1 OQ-68, decided), and generic `Send` and `Stream` test each sealed request type with a type pattern
(`Publish` keeps exact-type guards, because notification types need not be sealed); links are written with primary constructors and target-typed `new(...)`, a pipeline that resolves nothing has no pipeline context, and
each link takes only what it reads or passes on (open-questions-v1 OQ-65, decided); and `next` stays a struct
implementing `INext<TResponse>`, `INext` or `IStreamNext<TItem>` (typed next delegates rejected).
Amended a sixth time 2026-11-27 (owner decisions 19 to 22): a closed request base from a referenced assembly is treated, and named in
KRX003, as abstract (open-questions-v1 OQ-69, decided); a publish pipeline whose handlers' invokers are all static and whose behaviors inject
nothing has no pipeline context either, its publish strategy being static (open-questions-v1 OQ-70, decided); and the generators write
their output as text through an indented writer again (`CodeWriter`), every generated source unchanged, because `SyntaxFactory` measured
slower (open-questions-v1 OQ-71, decided); the generic `Stream` slowdown at depth 0 measured after the type patterns is tracked for the
release rather than investigated (open-questions-v1, "Generic `Stream` at depth 0 is tracked for the release").
Amended a seventh time 2026-11-27 (owner decisions 25 and 26): `build/Keryx.targets` defaults `KeryxHost` to `true` only where a host
can run, for an executable, test project or Android app (`AndroidApplication`) that targets .NET 10 or later, so a project below
`net10.0` is a host, and gets KRX031, only when it sets `KeryxHost` to `true` itself (open-questions-v1 OQ-61 and OQ-62, decided).
Amended an eighth time 2026-11-27 (owner decisions 23 and 24): `ExcludeHandler` names only notification handlers, and naming a request or
stream request handler is the new error KRX039, which leaves the handler in place: a request's handler is never replaced, hosts
included, and a test swaps what it does through the services it injects (open-questions-v1 OQ-59, decided); and the host no longer reports
KRX005 across assemblies, which generated manifests cannot reach since KRX023, so KRX005 is the analyzer's rule within one assembly
(open-questions-v1 OQ-60, decided).
Amended a ninth time 2026-11-27 (owner decisions 27 and 28): a pipeline context holds the unkeyed `IServiceProvider` its behavior
methods inject in a dedicated `ServiceProvider` field, the provider it is built with, outside its numbered services, as a handler holds
its own (open-questions-v1 OQ-63, decided); and those services are numbered by a stable ordinal sort of (service type, key), so any edit
that keeps the set of services keeps every field name (open-questions-v1 OQ-64, decided).
Amended a tenth time 2026-11-27 (owner decision 30): the comparison benchmarks gain real-world `Ping` -> `Pong` scenarios, a scope per
request, typical logging and validation behaviors around a handler with a scoped repository, a SQLite query, and `Pinged` notifications
to 1 and 5 handlers published per request scope (with a notification logging behavior where the library has one), to async handlers
sequentially, and with each library's parallel strategy (Benchmarks; open-questions-v1, "Real-world benchmark scenarios"; their per-library
setup is OQ-72, decided (owner decision 33, below)).
Amended an eleventh time 2026-11-27 (owner decisions 29 and 31): the comparison suite also runs with BenchmarkDotNet's NativeAOT toolchain,
with the subjects that cannot run there shown n/a with a verified reason (MediatR), `--verify` checks the NativeAOT build, and a CI job
builds and dry-runs the suite under NativeAOT (Benchmarks; open-questions-v1, "NativeAOT benchmark run"; the verification probe's cost in
NativeAOT builds is OQ-73, decided (owner decision 34, below)).
Amended a twelfth time 2026-11-27 (owner decision 32): the README's benchmark tables come from one full local run of the comparison
suite, under the JIT and then under NativeAOT, with the settings and machine stated (Benchmarks; open-questions-v1, "Full benchmark run";
what that run found, the `IMediator` scope entry and the benchmark behaviors' type names under NativeAOT, is OQ-74, decided (owner
decision 35, below), and OQ-75, decided (owner decision 36, below)).
Amended a thirteenth time 2026-11-27 (owner decision 35, OQ-74): `AddKeryx()` registers `IMediator`, `ISender` and `IPublisher` as
transient factories that forward to the scoped `KeryxMediator`, so resolving them adds no scope entry, and `ValidateOnBuild` no longer
reports a singleton that depends on one of them (Injected parameters; Generated host, DI registration; that trade-off is OQ-76, decided
(owner decision 38, below)).
Amended a fourteenth time 2026-11-27 (owner decisions 33, 34 and 36): the real-world benchmark scenarios' setup is confirmed as
implemented and written down beside the first scenarios' rules (open-questions-v1 OQ-72, decided); the verification probe is compiled out of
the builds BenchmarkDotNet makes, under the JIT and NativeAOT, while `--verify` keeps it (OQ-73, decided); and every logging behavior and
the baseline read the message type's name once per type, through one `MessageName<T>` cache (OQ-75, decided) (Benchmarks).
Amended a fifteenth time 2026-11-27 (owner decisions 38 and 39): the `ValidateOnBuild` trade-off of the transient forwarders is accepted
and documented, as MediatR's is, with no generator warning (Generated host, DI registration; open-questions-v1 OQ-76, decided); and the
benchmark runner gives the NativeAOT job of the direct call's `Publish` to one handler a fixed invocation count, so a full NativeAOT run
of the comparison suite measures every benchmark with no manual step (Benchmarks; OQ-77, decided).
Amended a sixteenth time 2026-11-28 (owner decisions 46 and 47, with 48): `KeryxMediator` is a small transient object over a scoped
state that holds the pipeline contexts, shared by every mediator of the scope; `KeryxMediator`, `IMediator`, `ISender` and `IPublisher`
are transient factories that create a mediator, so mediator identity is per resolve while contexts stay per scope and pipeline, which
reverses decision 35's one-mediator-per-scope guarantee and changes decision 38's trade-off (Generated host, Mediator and DI
registration; Injected parameters; open-questions-v1, "The mediator is transient over a scoped state"). The state keeps one field per
pipeline with a context: the size-bounded slot cache decision 47 asked for measured slower on the long-lived scope, and the bound is
OQ-78 (decided by the twenty-fourth amendment).
Amended a seventeenth time 2026-11-28 (owner decisions 42, 44 and 45, with 48): `AddKeryx()` registers no handler class. A pipeline
context resolves the services the host's own handler injects and calls the handler's generated static entry `__keryx_InvokeAsync`, so
the mediator never constructs the host's own handler classes, and constructs a referenced handler with `new` over the same resolutions;
a handler class that implements `IDisposable` or `IAsyncDisposable` is the new error KRX025 (Handler classes; Example; Injected
parameters; Generated pipeline shape; Mediator; DI registration; Diagnostics; open-questions-v1, "Handlers are not registered"). An injected
parameter named `InvokeAsync` collided with the static entry in a host (OQ-79, decided by the twentieth amendment).
Amended an eighteenth time 2026-11-28 (owner decision 43, with 48): a pipeline context resolves each distinct service (type and key)
once for its behavior methods and its handlers together, by the shared-service rules of decision 9 and the stable numbering of decision
28: the host's own handlers receive the context's `ServiceN` fields through their static entries, referenced handlers through the
constructor the context calls. A transient dependency is one instance per context, shared by a notification's handlers and behaviors
or by a request's handler and its behaviors (Injected parameters; Generated pipeline shape; Mediator; Performance contract;
Consequences; open-questions-v1, "Handlers and behaviors share a context's services").
Amended a nineteenth time 2026-11-28 (owner decision 41, with 48): the comparison suite also publishes to 25, 50 and 100 handlers in
the sync, per-request (with Keryx's behavior variant), async and parallel publish scenarios, from fan-out projects of their own per
library that one program writes, so no existing subject changes (Benchmarks; open-questions-v1, "Publish to 25, 50 and 100 handlers").
Amended a twentieth time 2026-11-28 (owner decision 50, OQ-79): the field the handler generator adds for each injected parameter, and
the static entry's parameter for it, is `__keryx_p_<parameterName>`, a prefix no other generated member uses, so no parameter name can
collide with `InvokeAsync`, the static entry `__keryx_InvokeAsync` or another parameter's field; the generated constructor, whose
parameters keep the handler method's names, assigns the fields through `this.` (Handler classes; Example; open-questions-v1, OQ-79). A
handler class whose own name is a generated member's (`InvokeAsync`, `__keryx_InvokeAsync`, `__keryx_p_<parameterName>`) failed
with CS0542 in the generated partial, OQ-83, and one that inherited an accessible member with such a name got CS0108 there, OQ-84;
both are KRX015 and KRX007 since the twenty-sixth amendment.
Amended a twenty-first time 2026-11-28 (owner decision 51, OQ-80): an allocation test that measures what a scope costs runs windows of
1,000 scopes until two consecutive windows allocate the same, through one helper, and fails with the last two windows' bytes when a
cap is reached (Performance contract; open-questions-v1, OQ-80). Why one full test run read 28 B per scope too many is not known
(OQ-85); since the twenty-seventh amendment such a failure reports every window.
Amended a twenty-second time 2026-11-28 (owner decision 52, OQ-81): the runner's config also gives the NativeAOT jobs of the direct
call's `Publish` to 25, 50 and 100 handlers fixed invocation counts (115,000,000, 115,000,000 and 1,250,000 calls per iteration), as a
safeguard against the pilot failure of the `Publish` to one handler, each kept in its class's logical group (Benchmarks, NativeAOT;
open-questions-v1, OQ-81).
Amended a twenty-third time 2026-11-28 (owner decision 53, OQ-82), with no design change: the third run's slower typed `Send` with a
yielding handler under the JIT is the thread-pool hop of `Task.Yield()`, not Keryx's code. An interleaved bisect over the rework's
commits found the same generated typed path and the same Tier-1 code of the benchmark method at every commit, and the release run no
longer checks it (Benchmarks; open-questions-v1, OQ-82).
Amended a twenty-fourth time 2026-11-28 (owner decision 49, OQ-78), with no design change: the scope state keeps one field per pipeline
with a context at every size. Above `DispatchThreshold` (32) pipelines with a context, two bounded layouts were built and measured
against it on a 50-pipeline host, interleaved: an inlined read of slot 0 only, which slowed every other pipeline's long-lived call by 0.6
to 1.2 ns, and pages of 16 fields allocated on first use, which saved 224 B in a scope whose contexts share a page but slowed the
long-lived generic `Send` by 0.35 to 0.5 ns, so neither is adopted (Mediator; Alternatives considered; open-questions-v1, OQ-78).
Amended a twenty-fifth time 2026-11-28 (owner decision 54), with no design change: the comparison suite also sends a fixed-seed
sequence of 1,024 requests through each library's generic entry point in hosts with 20, 50, 100 and 1,000 request types, one
compilation per library and size that one program writes, against a hand-written dispatch of Keryx's shape as the floor, measured
under the JIT and NativeAOT: Keryx's generic `Send` allocates 0 B per call at every size, on both sides of `DispatchThreshold`
(Benchmarks; open-questions-v1 OQ-86 and OQ-87, decided by the twenty-eighth and twenty-ninth amendments). The thirty-seventh amendment
dropped the 100-type host.
Amended a twenty-sixth time 2026-11-28 (owner decisions 55 and 57, OQ-83 and OQ-84): a handler class derives from `object` directly
(it may implement interfaces); any other base class is KRX007, which names the base, so no generated member can hide an inherited one
(CS0108), no handler class derives from another and the generated constructor needs no base constructor; the KRX007 rules on a base
type's parameterless constructor and on inherited `required` members are gone with it. KRX015 also reports a handler class whose own
name is `InvokeAsync` or starts with `__keryx_` (a member cannot be named like its enclosing type, CS0542). Both apply in libraries and
hosts alike, and the handler generator skips such a handler (Handler classes; Diagnostics; open-questions-v1, OQ-83 and OQ-84).
Amended a twenty-seventh time 2026-11-28 (owner decision 56, OQ-85): the scope-window helper returns each scenario's window sequence
with its bytes, and the tests that compare scenarios include the sequences of the scenarios they compare in their failure messages, so
a recurrence of OQ-80's failure shows which windows carried the extra bytes and whether they repeated; what a window measures is
unchanged (Performance contract; open-questions-v1, OQ-85).
Amended a twenty-eighth time 2026-11-28 (owner decision 59, OQ-86), with no design change: ZeroAlloc.Mediator is n/a in the
dispatch-scaling benchmarks, as Immediate.Handlers is: its `IMediator` has a `Send` overload per request type, chosen at compile time,
and no generic entry point, so its row, which sent through a caller-side dispatch of the floor's shape, and its subject projects are
gone; the other rows' code and numbers are unchanged (Benchmarks; open-questions-v1, OQ-86).
Amended a twenty-ninth time 2026-11-28 (owner decision 60, OQ-87), with no design change: the bytes that BenchmarkDotNet's NativeAOT
benchmark process reports for rows that allocate nothing (672 B at 20 request types, 1,008 B above) are the runtime's finalizer thread
trimming each `ArrayPool<T>.Shared` the process has used, 336 B a pool, after BenchmarkDotNet's last forced collection and while its
process-wide allocation counter runs; they are not Keryx's code. Under NativeAOT a row's bytes per call are its GC line's total less
that floor (Benchmarks; open-questions-v1, OQ-87).
Amended a thirtieth time 2026-11-28 (owner decision 58, OQ-88): generic `Send` and `Stream` check for a null request with an `if` that
throws the `ArgumentNullException` from a non-inlined helper, in place of `ArgumentNullException.ThrowIfNull(request)`, which neither
the JIT nor ILC inlined into a dispatching method with 1,000 request types; the exception is the same. The investigation of the
dispatch-scaling findings also found two costs outside the generated code: the caller's resolution of the generic virtual
`ISender.Send<TResponse>`, and under NativeAOT a call from the arm to a handler that ILC does not inline, which the arm methods keep
(inline sections were measured and rejected on both runtimes, OQ-90, decided by the thirty-fourth amendment); ILC did not inline
the benchmark handlers because they called the verification probe, whose call the benchmark builds kept (OQ-89, decided by the
thirty-first amendment) (Generic entry points; Benchmarks; Alternatives considered; open-questions-v1, OQ-88).
Amended a thirty-first time 2026-11-29 (owner decision 62, OQ-89), with no design change: the builds BenchmarkDotNet makes no longer call
the verification probe. `Probe.Hit()` and `Probe.Hit(int)` are `[Conditional("KERYX_BENCHMARKS_PROBE")]`, a symbol every benchmark
subject's build defines unless `KeryxBenchmarksProbe=false`, so the compiler drops each call there and `--verify` keeps them. ILC then
inlines the dispatch-scaling handlers into Keryx's arms, so under NativeAOT a request takes one call after the generic `Send`, as under
the JIT and as the hand-written floor's does: at 20 types Keryx's generic `Send` measured 4.65 against 13.2 ns before (the floor 4.03
ns), and at 50 to 1,000 types at or below the floor. The README's NativeAOT tables are a new run without the call. Every comparison
benchmark's setup also fails when a loaded benchmark subject was compiled with the symbol, whatever defined it (Benchmarks;
open-questions-v1, OQ-89).
Amended a thirty-second time 2026-11-29 (owner decision 61): a host intercepts its own calls of `ISender.Send<TResponse>`,
`ISender.Stream<TItem>` and `IPublisher.Publish<TNotification>` through an `ISender`, `IPublisher` or `IMediator` receiver whose message
argument's static type has a typed overload, with C# interceptors that call the typed overload when the receiver is the host's
`KeryxMediator` and make the interface call otherwise, so code written against the interfaces skips type dispatch in the host that
compiles it (generated extension methods, asked for first, would never bind: C# considers an extension method only when no instance
method applies). `build/Keryx.targets` adds `Keryx.Generated` to `InterceptorsNamespaces` in a host unless the new `KeryxInterceptCalls`
property is `false`, and the host generator emits no interceptors when the property is `false` or the parse options lack that namespace
(Opting in; Mediator; Benchmarks; open-questions-v1, "Hosts intercept their own calls" and OQ-91).
Amended a thirty-third time 2026-11-30 (decision 64, OQ-88), with no design change: generic `Publish<TNotification>` keeps its null
check, which throws `new ArgumentNullException(nameof(notification))` in the method itself. Its Tier 1 code and ILC's code at 20 and 40
notification types and in the benchmark host as built (10 types, below the threshold) have the same prolog and the same instructions
with or without a non-inlined helper; only the throw block differs (Generic entry points; open-questions-v1, OQ-88).
Amended a thirty-fourth time 2026-11-30 (owner decision 66, OQ-90), with no design change: generic `Send` keeps its non-inlined arms
under the JIT and NativeAOT alike, with no `PublishAot` variant. Re-measured since the benchmark builds dropped the probe call, inline
`Unsafe.BitCast` sections measured slower than the arms under NativeAOT, where ILC builds each inlined core's result in a stack frame it
zeroes on every call (4.84 against 4.46 and 4.49 ns at 20 types; 5.60 to 5.65 against 2.60 to 2.90 ns in the comparison host's generic
`Send` in `SendSyncDepth0` and `SendSyncDepth8`), and under the JIT in those two (3.93 to 4.63 against 2.55 to 3.04 ns), and as the arms
at 20 types under the JIT; decision 58's 10.1 ns against 4.4 ns was measured with the first version of the null check. A switch on
`PublishAot` would also not reach a host compiled as a library whose application sets it (Generic entry points; Alternatives considered;
open-questions-v1, OQ-90).
Amended a thirty-fifth time 2026-11-30 (owner decision 65, OQ-91), with no behavior, diagnostic or public API change: each interceptor
is `AggressiveInlining` and makes its interface-call fallback through a non-inlined `file` helper (`__Send0Fallback(sender, request,
cancellationToken)` and the `Stream` and `Publish` equivalents), the same call with the same arguments and type argument, so its fast
path, inlined into the caller, saves no callee-saved registers (the JIT and BenchmarkDotNet's ILC build had inlined it before, saving a
register pair for the inlined fallback), and ILC also inlines it in a plain NativeAOT publish, which tail-called it before. Under
NativeAOT the intercepted `Send` measured 1.49 and 1.51 ns against 1.90 and 1.89 ns before, still about 1 ns above the typed overload
(accepted, OQ-92, decided by the thirty-sixth amendment); under the JIT 0.31 and 0.32 ns, as before (Mediator; Benchmarks;
open-questions-v1, OQ-91).
Amended a thirty-sixth time 2026-11-30 (owner decision 67, OQ-92), with no design change: the about 1 ns an intercepted `Send` costs over
the typed overload under NativeAOT is accepted. ILC builds the inlined fast path's `ValueTask<int>` on the stack, and the two other
shapes of the interceptor tried gave identical code, so the gap is treated as a matter of ILC's code generation, not the generator's;
the generated code, the snapshots and the benchmarks are unchanged (Mediator; Benchmarks; open-questions-v1, OQ-92).
Amended a thirty-seventh time 2026-12-01 (owner decision 68), with no design change: the dispatch-scaling benchmarks measure hosts with
20, 50 and 1,000 request types; the 100-type host and its five subject projects are removed. 20 is below `DispatchThreshold` (32), 50 just
above it, and 1,000 is the stress point (Keryx's largest ratio to the floor under the JIT). Keryx measured the same at 100 types as at 50
under both runtimes (12.2 against 12.0 ns under the JIT, 20.6 against 20.8 ns under NativeAOT), and 1,000 shows how the other libraries
scale more clearly. Nothing was re-measured; the remaining tables keep their numbers (Benchmarks).
Amended a thirty-eighth time 2026-12-01 (owner decisions 69 to 81), additively: two more handler shapes. A **static container**, a
`static partial` class that groups a request with its handler, may hold a static `Handle` that injects services (KRX014 lifted and
retired) or nest an instance handler class beside the request; for an injecting static handler the generator puts the constructible
part, the `__keryx_p_` fields, the public constructor and `InvokeAsync`, on a generated nested `Invoker` class that carries
`[KeryxHandler]`, which a referencing host constructs as it constructs any referenced handler, while a host's own static handler keeps its
static entry; existing non-static handler classes with a static `Handle` keep their generated members. An **instance handler class**
declares an instance `Handle` that takes only the request and an optional `CancellationToken` (KRX026 otherwise) and takes its services
through exactly one non-private constructor (KRX007); a class beside the request whose instance `Handle` omits or mistypes it gets a
targeted KRX003 instead of KRX001; its pipeline context constructs it once per scope and pipeline, on first use, and caches it (not
registered in DI; DI registration is the open follow-up OQ-93); a notification's instance handlers are constructed lazily inside the
publish loop, so a throwing constructor is that handler's failure; one with no constructor parameters is one shared instance per process
(unless it is disposable: then it is built per scope, OQ-94); mutable instance state is warning KRX027; it may derive from a base class
(KRX015 then checks inherited members) and may be disposable (KRX025 lifted for it), in which case the host disposes each instance it
builds with the scope that built it, through a transient handler disposer (open-questions OQ-95). Owner decision 44's "never constructs
an own handler class" is narrowed to handler classes whose `Handle` is static. The manifest and `FormatVersion` (1) do not change
(Handlers, Instance handler classes; Injected parameters; Diagnostics; Generated pipeline shape; Mediator; DI registration;
Cross-assembly discovery; Performance contract; Alternatives considered; Consequences; open-questions, "Static containers and instance
handler classes" and OQ-93 to OQ-111).
Amended a thirty-ninth time 2026-12-03 (owner decisions 81 and 83), with no design change: the handler-shape benchmarks run the
real-world scenarios with Keryx's handlers in each handler shape (static, static container and instance handler class; synchronous and
`async`) from a host of their own, `Keryx.Benchmarks.HandlerShapes.KeryxHost`, which leaves `Keryx.Benchmarks.KeryxHost`'s generated code
byte for byte unchanged. An instance handler costs a scope 24 B for `TypicalPing`, 40 B for one `TypicalPinged1` handler and 200 B for
five, as `HostAllocationTests` pins; these measured values replace the Performance contract's research estimates.
`[MethodImpl(AggressiveInlining)]` on the instance `InvokeAsync` and `__SendN` was tried and is not generated (Instance handler classes;
Performance contract; Benchmarks; open-questions, "Benchmarks and allocation pins").
Amended 2026-12-04 (Keryx issue 6, the owner's decisions of that day): the `Unit` type and `UnitAdapter` are removed. `IRequest` is its
own interface, not `IRequest<Unit>`; `ISender` has `Send(IRequest)`, which returns a plain `ValueTask`, as every send path of a request
with no response does; such a request runs request behavior methods whose `next` is the non-generic `INext`; and from an open request
behavior method with a response Keryx generates that method into the `partial` behavior class, with the new warning KRX028 and its two
code fixes where it cannot (Behaviors, Requests with no response).
Amended 2026-12-22 (Keryx issue 60): one generic request, Keryx's own `Received<TEvent, TResponse>`, carries an event that arrived from
outside the process to its one handler, which may live in the host or in any library the host references, since the assembly that declares
the event does not reference Keryx. This reverses, for that type only, the "generic request types" non-goal and the rule that a request is
handled in its own assembly; every other generic request is still KRX012 and every other request handled elsewhere is still KRX023. The host
reports two handlers of one event across its assemblies (KRX005) and an event it sends without a handler (KRX030), and `ExcludeHandler` may
name such a handler, or any handler class that is internal to its library, by its metadata name (Received events; open-questions OQ-113 to
OQ-117).
The replaced designs are listed under Alternatives considered. This replaces the draft "Source-generated mediator library" ADR (working
title "Mediator"). Every placeholder name is replaced with the Keryx name, and every open question in the draft is answered below.

**Decision:** Build a .NET mediator named **Keryx**. Handlers are plain `private` methods on `partial` classes: `static` methods whose
services are injected as method parameters, or instance methods of a handler class that takes its services through its constructor
(owner decision 69). A Roslyn
analyzer and source generator, shipped in the same NuGet package, emits all dispatch code. Pipelines are generated as straight-line
code with no runtime reflection, no delegate chains and no closures. Discovery across assemblies uses type-level attributes that the
generator emits, found in the host with `Specular.Scanning.Sources`.

**Why:** Reflection-based mediators resolve handlers at run time and wrap each behavior in a delegate, which allocates on every call.
A source generator can resolve all of that at compile time and still give developers behaviors, ordering and constraints.

**Goals**

- A measurable allocation contract per `Send`, `Stream` and `Publish`, with behaviors included (see Performance contract).
- Handlers are ordinary methods. There is no handler interface to implement.
- Compile-time errors for missing, malformed or conflicting handlers, with code fixes.
- Behaviors can be applied per target (handler or notification type), per assembly or globally, can be limited by generic constraints, and
  run in a deterministic, declared order.
- Request/response, `IAsyncEnumerable` streaming and notifications (publish/subscribe) are all first class.
- Native AOT and trimming safe. No runtime reflection, including in DI registration.

**Non-goals for v1:** runtime-registered handlers, generic request types other than Keryx's own
`Received<TEvent, TResponse>` (Received events), behaviors with type-parameter shapes other than those listed
under Behaviors.

## Packaging and repository

### Package and assemblies

One NuGet package, **`Keryx`**, contains:

| Assembly                                       | TFM                              | Contents                                                                                                                                                                                                                                                                                                                                                                  |
| ---------------------------------------------- | -------------------------------- | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| `Keryx.dll` (`lib/`)                           | `netstandard2.0;net10.0;net11.0` | All public types: interfaces, attributes, `Phase`, exceptions, runtime helpers. `IsAotCompatible` on net10+.                                                                                                                                                                                                                                                              |
| `Keryx.Analyzers.dll` (`analyzers/dotnet/cs`)  | `netstandard2.0`                 | Incremental generators (`HandlerGenerator`, `HostGenerator`), `DiagnosticAnalyzer`s and `CodeFixProvider`s. References `Microsoft.CodeAnalysis.CSharp`, `Microsoft.CodeAnalysis.CSharp.Workspaces` (code fixes only) and `System.Text.Json` (shipped beside it); `Specular.Scanning.Sources` is compiled in as source (`PrivateAssets=all`). No reference to `Keryx.dll`. |
| `System.Text.Json.dll` (`analyzers/dotnet/cs`) | `netstandard2.0`                 | Needed at analyzer run time by `Specular.Scanning.Sources` and by the ScanCache JSON context.                                                                                                                                                                                                                                                                             |

- The code fixes live in `Keryx.Analyzers.dll` with the generators and analyzers (decided 2026-11-26). An assembly that contains an
  analyzer or generator and references Workspaces triggers RS1038; `Keryx.Analyzers.csproj` suppresses it in `NoWarn`, with a comment
  giving the reason. The risk RS1038 guards against is real: the command-line compiler does not ship
  `Microsoft.CodeAnalysis.Workspaces`, and only the IDE instantiates a `CodeFixProvider`. So code-fix types (the `CodeFixes` folder) are
  never touched from a generator or analyzer code path: no shared static state, no shared base types, no signatures that mention a
  Workspaces type. Code fixes may use generator and analyzer types, never the reverse. Breaking the rule fails only on the command line,
  with a `FileNotFoundException` for the Workspaces assembly.
- `Keryx.Analyzers.dll` has **no assembly reference** to `Keryx.dll`. It identifies Keryx types by metadata name through one internal
  `KnownTypeNames` constants class (for example `"Keryx.IRequest`1"`). A test compiles against the real `Keryx.dll`and checks that every
  entry resolves with`Compilation.GetTypeByMetadataName`.
- Every project that references the `Keryx` package runs the generator, including contracts projects. A request's handler lives in the
  request's own assembly, so a project that declares requests handles them (KRX001; a handler elsewhere is KRX023). A contracts project
  declares notifications and shared types, which may be handled in any assembly. A project that only declares events for others to receive
  needs no Keryx reference (Received events).
- Analyzers do not flow through a package that depends on Keryx (NuGet's default `PrivateAssets` includes `analyzers`, so the dependency is
  packed with `exclude="Build,Analyzers"`); through a `ProjectReference` to a project that references the package they do (measured
  2026-11-26 with the .NET 11 SDK). The package's `buildTransitive/` files flow in both cases, so a transitive consumer gets the same
  `LangVersion`, `KeryxHost` and `KeryxInterceptCalls` defaults and the same interceptors namespace (Opting in). Every project that declares
  requests or handlers, and every host, must still reference `Keryx` directly. The host warns (KRX033) about a reference that uses Keryx
  types but carries no manifest.
- The analyzer project compiles against `Microsoft.CodeAnalysis.CSharp` and `Microsoft.CodeAnalysis.CSharp.Workspaces` 5.0.0, while
  the tests use the newer Roslyn they need. The analyzer assembly is packed to `analyzers/dotnet/cs`, with no Roslyn-versioned folder
  and no multi-Roslyn `*.supports` projects in v1. Consumers need the .NET 10 SDK (Roslyn 5.0) or newer, whatever TFM they target.
  `Specular.Scanning.Sources` sets the same floor and requires C# 14 in the generator project.
- Every project that references Keryx compiles with **C# 14 or later**, the default language of the .NET 10 SDK that Keryx already
  requires (open-questions-v1 OQ-20 and OQ-52). `netstandard2.0` stays a supported target for contracts and handler libraries; only the
  language version rises. Generated code and Keryx's own source may use any C# 14 feature. The package's `build/Keryx.props` sets
  `LangVersion` to `latest` when the project leaves it empty (a `netstandard2.0` project would otherwise get C# 7.3), the same way
  `Specular.Scanning.Sources` defaults its own. A `LangVersion` the project or its `Directory.Build.props` sets still wins; one below C# 14
  is error KRX022, and the generators emit nothing in that project.
- `Keryx.dll` depends on `Microsoft.Extensions.DependencyInjection.Abstractions` for `net10.0` (10.0.x) and `netstandard2.0` (8.0.x, the
  oldest version with keyed services). Generated host code uses `IServiceCollection`, the `IServiceProvider` extensions and the
  keyed-service APIs, so every host gets them through the package. `net11.0` gets the assembly from the shared framework:
  `Microsoft.NETCore.App` 11.0 (runtime and reference pack) carries `Microsoft.Extensions.DependencyInjection.Abstractions.dll`, so the
  SDK's package pruning drops the reference and the package's `net11.0` dependency group is empty (open-questions-v1 OQ-56).
- On `netstandard2.0`, `Keryx.dll` also depends on `Microsoft.Bcl.AsyncInterfaces` and `System.Threading.Tasks.Extensions`.

### Which projects may target what

- Contracts (notifications and shared types) and handler libraries (requests and stream requests with their handlers, notification
  handlers) may target `netstandard2.0`. Their generated code (the
  handler partial and its attribute) uses only APIs available there.
- A host (a project whose `KeryxHost` MSBuild property is `true`, see Opting in) must target `net10.0` or newer. Its generated dispatch uses `Unsafe.As`, `FrozenDictionary` and, where
  it helps, `PoolingAsyncValueTaskMethodBuilder`. A host on an older TFM is error KRX031. `KeryxHost` defaults to `true` only on
  `net10.0` or newer (Opting in), so a project below it is a host only when it sets the property to `true` itself; a `net8.0` or .NET
  Framework executable or test project that uses a Keryx library, and the older inner builds of a multi-targeting test project, are not
  hosts and build.
- The package's `build/Keryx.props` exposes `<CompilerVisibleProperty Include="KeryxHost;KeryxInterceptCalls;RootNamespace;TargetFrameworkIdentifier;TargetFrameworkVersion" />`
  to the generators and analyzers. KRX031 fires unless `TargetFrameworkIdentifier` is `.NETCoreApp` with version 10.0 or newer. When the properties
  are absent (for example in a test harness), the host generator falls back to the referenced `System.Runtime` assembly version
  (10.0 or newer passes).

### Repository layout

The repository follows the current Specular layout (`RocketSurgeonsGuild/Specular` `origin/main`, commit 92746cd), not the older
Indago-era branch:

- `global.json`: .NET 11 SDK (`11.0.100`, `rollForward: latestFeature`, `allowPrerelease: true`), `test.runner:
  Microsoft.Testing.Platform`, `msbuild-sdks` entry for `Rocket.Surgery.Sdk`.
- Root `Directory.Build.props` imports `Rocket.Surgery.Sdk` and sets package metadata. **`TreatWarningsAsErrors` is `true` everywhere,
  always** (src, test, samples, benchmarks, local and CI).
- Central package management in `Directory.Packages.props`; every package pinned exactly.
- Build: `build/Build.cs` file-based ModularPipelines app run with `mise run build`. Tooling in `.config/mise.toml`, git hooks in
  `.config/hk.pkl`, whose C# formatting step is `dotnet format whitespace` only (decided 2026-11-26; style comes from the build's
  analyzers). Hand-written GitHub workflows.
- Folders: `src/`, `test/`, `samples/` (singular `test`), each with its own `Directory.Build.props`/`.targets`.
- Projects: `src/Keryx`, `src/Keryx.Analyzers` (generators, analyzers and, in its `CodeFixes` folder, code fixes), `test/Keryx.Tests`,
  `test/Keryx.Benchmarks`, `samples/hosts/*`, `samples/libraries/*`.
- Tests: TUnit on Microsoft.Testing.Platform, `TUnit.Assertions.Should`, `Verify.TUnit` snapshots in `snapshots/`,
  `Rocket.Surgery.Extensions.Testing.SourceGenerators` (11.0.2 or later) for generator, analyzer and code-fix tests. Every test
  compilation goes through it, including referenced libraries, compilation options, severity options and incremental reruns; no test
  drives a `CSharpGeneratorDriver` or emits a compilation by hand (decided 2026-11-26). Each kind of generated output has one snapshot
  shape: the host generator's is the object `{ Mediator, AddKeryx }`, the handler generator's is `Verify(result)`.
- The analyzer project has `AnalyzerReleases.Shipped.md` and `AnalyzerReleases.Unshipped.md` from the start (RS2008).

Specular-specific parts are not copied: the Astro docs site, the multi-Roslyn `*.supports` projects, Uno/MAUI/Blazor samples and
workloads, Specular icons, spec-kit files.

## Core types

All public types live in the `Keryx` namespace. Types used only by generated code live in `Keryx.Internal` and are marked
`[EditorBrowsable(EditorBrowsableState.Never)]`.

```csharp
namespace Keryx;

// Requests are invariant on purpose: generated dispatch reinterprets ValueTask<TExact> as ValueTask<TResponse>.
public interface IRequest<TResponse> { }
// A request with no response. Its own interface, not a closing of IRequest<TResponse>: there is no Unit type.
public interface IRequest { }
public interface IStreamRequest<TItem> { }
public interface INotification { }

public interface ISender
{
    ValueTask<TResponse> Send<TResponse>(IRequest<TResponse> request, CancellationToken cancellationToken = default);
    ValueTask Send(IRequest request, CancellationToken cancellationToken = default);
    IAsyncEnumerable<TItem> Stream<TItem>(IStreamRequest<TItem> request, CancellationToken cancellationToken = default);
}

public interface IPublisher
{
    ValueTask Publish<TNotification>(TNotification notification, CancellationToken cancellationToken = default)
        where TNotification : INotification;
}

public interface IMediator : ISender, IPublisher { }

public sealed class KeryxHandlerNotFoundException : InvalidOperationException
{
    public KeryxHandlerNotFoundException(Type requestType);
    public Type RequestType { get; }
}
```

## Requests and notifications

**What counts as a request.** A request is a non-abstract class, record or struct, with no type parameters and not nested in a generic
type, whose interfaces contain **exactly one** closing of `IRequest<>` or `IStreamRequest<>` (never both). Abstract types, closed types
(C# 15 `closed`, which are implicitly abstract) and interfaces that derive from these interfaces are never requests and never need
handlers; they are fine as shared base types (a **request base**), and interfaces that derive the message interfaces stay usable as
behavior constraints.

**Requests are sealed.** Every request and stream request class or record is `sealed` (a struct always is): one that is neither sealed
nor abstract (or closed) is KRX024, with the code fix _Make sealed_. A hierarchy of requests is an abstract or closed request base with
sealed cases (`abstract record Command : IRequest`, `abstract record Query<T> : IRequest<T>`, `closed record Shape : IRequest<int>`),
and each sealed case has its own handler; a handler that takes the base is KRX003. The analyzers build against Roslyn 5.0, which has no
API for closed types, so a closed type is recognized by its `closed` modifier (the token text) on the declaring syntax, and by the
`IsClosedTypeAttribute` the compiler writes into metadata for a type from a referenced assembly. The compiler makes a closed type
abstract, in source and in metadata, so every rule treats it as an abstract request base; telling the two apart only changes the wording
of KRX003. Roslyn does not return the metadata attribute from `GetAttributes`, so a referenced closed base is treated, and named in
KRX003, as abstract (open-questions-v1 OQ-69, decided: only the wording differs; the attribute is still read in case a compiler returns
it). KRX024 is an analyzer diagnostic, so a project can still turn it off; turning it off cannot reach dispatch: a
host composes only sealed request and stream request types, and leaves one that is not sealed out (no typed overload, no dispatch
section, so sending it throws `KeryxHandlerNotFoundException`). A referenced one is the host error KRX038; the host's own one is its
KRX024 (owner decision 18, open-questions-v1 OQ-68). Notifications are not restricted:
handlers of a base notification type or interface receive the derived notifications the host knows (see Notifications).

**What counts as a notification.** A non-abstract class, record or struct, not generic, that implements `INotification` and is not also a
request (KRX011).

A `ref struct` cannot be boxed, stored in a link or captured by an async method, so a `ref struct` that implements a request or
notification interface is KRX012 and is never a request, notification or handler parameter.

**Where a request is handled.** A request's or stream request's one handler lives in the assembly that declares the request: KRX001
reports a request without a handler in its assembly (in every assembly, hosts included), and a handler of a request declared in another
assembly is KRX023. Notifications are not affected: a notification may be declared in one assembly and handled in any number of others.
Designs that let a request be handled in another assembly (`[assembly: KeryxContracts]`, `[assembly: ExternallyHandled]`) were removed
on 2026-11-26 and are kept in [future-requirements.md](../future-requirements.md). The one exception is a received event, whose event type
is declared by an assembly that knows nothing of Keryx (Received events, below).

**Dispatch is by exact runtime type.** Every concrete request type needs its own handler. A handler for a base request never receives a
derived request. Because every request type is sealed, a type pattern on it matches the exact type only, which is how generic dispatch
tests it (Generic entry points). The draft's MED010 ("request is not sealed") was retired with the reason that exact-type dispatch made
sealing irrelevant; the sealed rule returned on 2026-11-26 as KRX024 (owner decision 14 of the second rework).

**Struct requests** are allowed. The generic `ISender.Send` path boxes them at the call site; only the host's typed overloads avoid it
(Info KRX021). That box is the caller's, and is not counted against Keryx in the Performance contract.

**Generic requests** (`GetById<T>`) are not supported in v1 (KRX012), except Keryx's own `Received<TEvent, TResponse>` (Received events). The supported pattern is a generic abstract base plus sealed closed
subtypes, each with its own handler. Generic _response_ types (`IRequest<List<Order>>`, `IRequest<Result<Order>>`) are fully supported.

**Requests with no response** implement `IRequest`, which is its own interface and not a closing of `IRequest<TResponse>`: Keryx has no
`Unit` type (amended 2026-12-04; until then `IRequest` was `IRequest<Unit>`). Their handlers return `ValueTask`, `Task` or synchronous
`void`. Every send path returns a plain `ValueTask` for them: `ISender.Send(IRequest)`, the typed overloads and the interceptors. A type
that implements `IRequest` and a closing of `IRequest<TResponse>` is KRX011, like one that implements two closings. Their pipelines run
the request behavior methods whose `next` is the non-generic `INext`, which Keryx generates from an open method with a response
(Behaviors, Requests with no response).

### Received events

An event that arrives from outside the process (a queue, a subscription, a webhook) is handled once, by one handler that says what became
of it. Its type is declared by another service's contracts, which do not reference Keryx, so it cannot implement `IRequest<TResponse>`, and
its handler cannot live in its assembly. Keryx wraps it in the one generic request it supports (Keryx issue 60):

```csharp
public interface IReceived                                         // for behavior constraints; only Keryx implements it
{
    object Event { get; }
}

public abstract class Received<TEvent> : IReceived                 // what the handler takes
    where TEvent : notnull
{
    public TEvent Event { get; }
}

public sealed class Received<TEvent, TResponse>(TEvent @event)     // what is sent
    : Received<TEvent>(@event), IRequest<TResponse>
    where TEvent : notnull;
```

```csharp
// In the host, or in a library the host references.
public static partial class OnRocketLaunched
{
    private static async ValueTask<Outcome> Handle(Received<RocketLaunched> received, IMissions missions, CancellationToken ct) => ...;
}

Outcome outcome = await sender.Send(new Received<RocketLaunched, Outcome>(launched), ct);
```

- **The response** is the handler's to choose, with its return type: `T` of `ValueTask<T>` or `Task<T>`, else the return type itself. The
  request is `Received<TEvent, TResponse>` of that response, which the generators construct from the handler and use wherever a pipeline
  names its message: the manifest entry, the invoker, typed overloads, dispatch, links and interceptors. The handler method takes it as its
  base, `Received<TEvent>`. The response is therefore part of the request's type and `Send` infers it: `ISender` has no new member, and the
  generic path stays type safe. A handler with no response (`void`, `Task`, `ValueTask`) is KRX002; "nothing to say" is a response type the
  application picks. A handler may also take `Received<TEvent, TResponse>` itself, and then returns that response like any request handler.
- **Nullability.** A manifest names the request with `typeof`, which has no nullable annotations, so the constructed request has none
  either: a handler that returns `ValueTask<string?>` handles `Received<TEvent, string>` and is KRX017, like any handler whose response
  differs from its request's in nullability. A nullable value type (`int?`) is another type and is kept.
- **Where it is handled:** in any assembly that references Keryx, host or library. KRX023 does not apply, and neither do KRX001 and
  KRX012, which report declarations: only the closed request exists. Outside a host the event and the response must be public (KRX016,
  reported on the handler, since no request declaration carries it).
- **One handler per event**, whatever it responds with: two handlers of one event would each see it only if the sender happened to name
  their response. Two in one assembly are KRX005 from the analyzer. Two in the host's composed set (the host and a library, or two
  libraries) are KRX005 from the host, which names every handler and its assembly, at the host's own handler if it has one; the host
  dispatches none of them. `[assembly: ExcludeHandler(typeof(X))]` chooses: it may name a referenced handler of a received event, as it may
  name a notification handler, and unlike any other request handler (KRX039). A handler class that is internal to its library, the default
  to write, has no `typeof` in the host and is excluded by name, `[assembly: ExcludeHandler("Orders.OnPaid", "Orders")]`. Two events are the
  same when their types are at run time: tuple element names, `dynamic` for `object` and nullable annotations make no other event.
- **A host that references a host** leaves out the handlers of received events the referenced host excludes (OQ-117). Otherwise a test host
  would run the library handler its app replaced whenever the app's own handler is internal, since that one is not in the app's manifest.
  Now the event has no handler there (KRX030 on a send).
- **No handler.** There is no declaration to report and a library cannot know its hosts, so the host reports KRX030 where it sends
  `Received<TEvent, TResponse>` through `ISender` (or `IMediator`, or its own mediator type) with no composed handler of that event and
  response. The check is an analyzer that compares the static type of the argument with the typed overloads of the generated mediator, so it
  also sees a sender another generator wrote. It does not see a library's sends, a request held as `IRequest<T>` or a sender that is generic
  in the event or the response; those throw `KeryxHandlerNotFoundException` when they are sent.
- **Behaviors** apply as to any request: global and assembly behaviors match through their constraints, and `[Behavior]` attaches to the
  handler method. `IReceived` limits an open behavior to received events (`where TRequest : IRequest<TResponse>, IReceived`) and gives it
  the event as an `object` (a struct event is boxed on each read), and `Received<TEvent>` limits it to one event. `IReceived` has an
  internal member, so no type outside Keryx implements it (CS0535) and nothing else can pass for a received event. A behavior limited so never fits a request with no response, so Keryx writes no copy of it for
  one and reports no KRX028.
- **Dispatch is by exact type**, as for every request: `Received<TEvent, TResponse>` is sealed, and a sender names the event's own type, not
  a base type of it.
- **Classes, not records.** An unsealed record has a `protected` copy constructor, through which another assembly could derive from
  `Received<TEvent>`; the class has only a `private protected` one, so the hierarchy is closed.
- **Under Native AOT** nothing is closed at run time: every `Received<TEvent, TResponse>` a host dispatches is written out in its generated
  code. `samples/hosts/Keryx.Samples.Host` handles one event in a library and one in the host, and CI publishes and runs it.

## Handlers

### Which methods are handler candidates

A method is a **handler candidate** when all of these hold:

- It is named `Handle` or `HandleAsync` (equivalent; the code fix emits `Handle`).
- It is not an interface implementation (implicit or explicit), not an override, not `abstract` (an interface's own members and
  abstract class members declare a contract and have no body to call) and not generic.
- Either it has a parameter whose type is a request or notification type (for notification handlers, also an interface or base type
  that derives from `INotification`, or `INotification` itself), or it is `static` on a type that directly nests a request type, or it
  is an instance method of a class nested directly in a type that directly nests a request type, that is a class **beside** the request
  (owner decision 75), unless that class is itself a request, stream request or notification type.
- No parameter type is a `ref struct` request or notification (KRX012).
- It is not a behavior method (a method of a class that carries a behavior kind attribute; see Behaviors).

Every other method is ignored, so `Handle` helpers, MediatR handlers kept during a migration and behavior methods never produce
handler diagnostics. An instance `Handle` on the type that nests the request itself is a candidate only through its request
parameter, so an unrelated instance `Handle()` on a class that also nests a request (an event-handler method, say) does not become one,
and neither does an instance `Handle()` on a message type nested beside the request (a domain method on a sibling request record or
notification, say). A nested `Handler` class beside the request whose instance `Handle` mistypes or omits the request is a candidate, so
it gets a targeted KRX003 on the method **instead of** KRX001 on the request (owner decision 75): KRX001 counts every request that the
candidate's containing type directly nests, and that no other candidate handles, as handled by a malformed handler, as it does for the
other handlers the generators skip, so only the KRX003 is reported (open-questions OQ-101 covers a container that nests several
requests). A static `Handle` on the request's containing type that omits or mistypes the request keeps its behavior since the first
design: KRX003 on the method and KRX001 on the request (OQ-101).

A candidate whose method is `static` is a **static handler**; one whose method is an instance method is an **instance handler**, and its
class is an **instance handler class** (Instance handler classes). The rules below apply to both unless they say otherwise.

### Handler rules

- Declared `private` (KRX002, with a code fix that makes it `private` and keeps it static or instance). A static handler's services are
  its injected method parameters; an instance handler's are its class's constructor parameters (Instance handler classes). An instance
  method in a `static` class does not compile (CS0708), so a static container's handler is always static.
- Return type:
    - request `IRequest<T>`: `ValueTask<T>`, `Task<T>` or synchronous `T`;
    - request `IRequest`: additionally `ValueTask`, `Task`, or synchronous `void` (`async void` is KRX002);
    - stream request `IStreamRequest<T>`: `IAsyncEnumerable<T>` (the method may be an `async` iterator);
    - notification: `ValueTask` or `Task`.
      A wrong return type is KRX002. A response type that differs only in nullability from the request's `TResponse` is warning KRX017.
- Exactly one request/notification parameter (KRX003). For requests it must be the concrete (sealed) request type, not `IRequest<T>`,
  an abstract or closed request base or an interface, declared in the handler's own assembly (KRX023); a received event is taken as
  `Received<TEvent>`, in any assembly (Received events). For notifications it may be the concrete type or a base type/interface deriving from `INotification`
  (polymorphic handler, see Notifications).
- At most one `CancellationToken`, in any position. `ref`, `in`, `out` and `params` parameters are errors (KRX013).
- Every other parameter of a static handler is injected from dependency injection (see Injected parameters). An instance handler takes
  only the request or notification and an optional `CancellationToken`; any other parameter is KRX026 (owner decision 72; not on a
  parameter KRX013 already reports, open-questions OQ-108), with a _Move to the constructor_ code fix. Both kinds of service would be
  resolved at the same moment and live as long, a referenced instance handler's `InvokeAsync(request, cancellationToken)` has no slot for
  method services, and its unit tests could not pass them.
- An `async` iterator stream handler must put `[EnumeratorCancellation]` on its token. The compiler already enforces this (CS8425), and
  warnings are errors. Non-iterator stream handlers (returning an existing `IAsyncEnumerable`) must not use the attribute (CS8424).

### Handler classes

- Every type in the containing chain is `partial` (KRX004, with a code fix). No type in the chain is file-local (`file`), because Keryx
  cannot generate the other half of a file-local type from another file (KRX004).
- The handler class and every containing type are `internal` or `public`; `internal` is the default to write, and what KRX004's code
  fix adds. A library's internal handler classes are in its manifest like its public ones, when their signature is public. The
  generated members are internal either way, and a referencing host reaches them through unsafe accessors (Internal handler classes,
  below). A host's own internal handlers are for its own mediator and are left out of its
  manifest. A handler class or containing type narrower than `internal` (`private`, `protected`, `private protected`) is KRX004,
  because generated code outside the class cannot reach it; `protected internal` counts as `internal`. The handler generator skips such
  a handler.
- The handler class is a `class` or a `record class`. Structs, record structs and interfaces are errors (KRX004). A handler class that
  has type parameters or is nested in a generic type is KRX012, because the host cannot construct it.
- A static handler's class must not declare an instance constructor (KRX007; the message adds that making `Handle` an instance method
  injects services through the constructor). Static constructors are allowed. A class or record primary constructor counts as an
  instance constructor, so a static handler's class has none. An instance handler class declares the constructor Keryx calls, which may
  be a class primary constructor; only a positional `record class` is KRX007 there (Instance handler classes, owner decision 74).
- A static handler's class (or record class) derives from `object` directly; it may implement interfaces (KRX025 still covers
  `IDisposable` and `IAsyncDisposable`). Any other base class, a user class, another handler class, an abstract class, a base record or a
  class from a referenced assembly, is KRX007, which names the base (owner decision 57, OQ-84), in libraries and hosts alike, and the
  handler generator skips such a handler. So no inherited member can collide with a generated one (CS0108 on a generated member that
  hides it), and the generated constructor never depends on a base constructor. An instance handler class may derive from a base class
  (owner decision 80; Instance handler classes).
- A non-static handler class whose static handler has injected parameters is constructed (with `new`, by the pipeline contexts of a host
  that references it, and by unit tests), so it must not be `abstract` and must not declare `required` members (the generated
  constructor does not set them, and carries no `[SetsRequiredMembers]`; with no base class it inherits none) (KRX007); an instance
  handler class must not declare or inherit any (Instance handler classes). The handler
  generator skips such a handler, and KRX001 and the host count its request as handled by a malformed handler, so no KRX001 or KRX030 is
  added. A static invoker (no injected parameters) is never constructed, so none of this applies to it, and neither does it to a static
  container, whose constructible part is the generated `Invoker` (below). An instance handler class is always constructed and has its own
  rules (Instance handler classes).
- Generated member accessibility follows the handler's signature alone: the constructor and `InvokeAsync` are `public` only when every
  type they mention is effectively public. Outside a host that is required (KRX016 covers injected parameter types and a polymorphic
  handler's parameter type too). In a host, a public handler class whose request, response or injected types are `internal` gets
  `internal` generated members and no `[KeryxHandler]` attribute, like the host's internal handlers; a handler whose signature uses a
  type narrower than `internal` is skipped and KRX016 reports that type ("must be at least internal"), and its request still counts as
  handled. An instance handler class's `[KeryxHandler]` also depends on its constructor (open-questions OQ-103): it is emitted only
  when the constructor Keryx calls is `public` and its parameter types are effectively public, so a host's handler with an `internal`
  constructor, or one that takes an `internal` service, is a host-internal handler (no `[KeryxHandler]`, so no manifest entry another
  host would fail to construct), while its `InvokeAsync` keeps the accessibility its signature gives it.
- **Static containers** (owner decisions 69 to 71). A **static container** is a `static partial` class that groups a request with its
  handler: either it declares the static handler itself, and is then the handler class (with a generated `Invoker` when that handler
  injects services, below), or it nests an instance handler class beside the request (Instance handler classes). A handler class may be
  a `static partial` class whatever its static handler injects; KRX014, which made a static class with injected parameters an error, is
  lifted and retired. A static class can have no
  constructor, fields or instance members, so for a static container whose handler injects services the generator emits a nested
  `public sealed class Invoker` (`CreateOrder.Invoker`; `internal` when the handler's signature is not effectively public, as for any
  generated member) that holds the `__keryx_p_<parameterName>` fields, the constructor and the instance `InvokeAsync`, and carries
  `[KeryxHandler]` (Example). `InvokeAsync` calls the container's private `Handle`, which a nested class can reach. A referencing host
  constructs the `Invoker` as it constructs any referenced handler, so existing hosts keep working, and unit tests construct it
  (`new CreateOrder.Invoker(fakeRepo).InvokeAsync(command, ct)`). In a host, the container also gets the static entry
  `__keryx_InvokeAsync`, which its own pipelines call, as for every static handler with injected services, so the host never constructs
  the `Invoker`. A static container whose handler injects nothing gets the `public static InvokeAsync` on itself and no `Invoker`, as
  before. In a static container whose handler injects services, a member named `Invoker`, or the container itself named `Invoker`
  (CS0542), is KRX015 (open-questions OQ-96); a generic nested type `Invoker<T>` has another arity and coexists with the generated
  class. A non-static handler class with a static `Handle` and injected parameters keeps the generated fields, constructor and
  `InvokeAsync` on the class itself (owner decision 71: v0.1.0 is tagged, so nothing that compiles today changes); the docs and the code
  fixes write new handlers as static containers or as instance handler classes nested in them.
- One handler method per class, counting direct members only (KRX006). Grouping is done with nested classes, for example a
  `public static partial class Orders` containing `public partial class Create` and `public partial class Cancel`.
- One handler per request type per application: one per assembly (KRX005), in the request's own assembly (KRX023). A received event has one handler too, in any of the application's assemblies (KRX005, from the host across assemblies). Notifications may have any number of handlers, including none.
- Where the handler lives is a convention of the code fix only. Any class in the same assembly may host a request's handler.
- A user member named `InvokeAsync` or starting with `__keryx_` in a handler class is an error (KRX015): every other name the generator
  adds starts with that prefix. Each injected parameter's field is `__keryx_p_<parameterName>` (owner decision 50, OQ-79), and the
  static entry a host gives its own handlers is `__keryx_InvokeAsync` (Example). No generated member other than the fields starts with
  `__keryx_p_`, and the constructor's parameters and the handler method's arguments are never members, so a handler method's
  parameter may have any name, `InvokeAsync`, `__keryx_InvokeAsync`, another parameter's field name or a keyword included; the
  constructor assigns the fields through `this.`, because one of its parameters may have another parameter's field name. A handler
  class whose own name is `InvokeAsync` or starts with `__keryx_` is KRX015 too ("is named like a member Keryx generates in handler
  classes; rename it"; owner decision 55, OQ-83), since a member cannot be named like its enclosing type (CS0542), in libraries and
  hosts alike, and the generator skips it. KRX015 checks the members a static handler's class declares; such a class has no base class
  (KRX007), so it inherits none with such a name. An instance handler class gets only `InvokeAsync` (no fields, constructor or static
  entry), and its base classes may declare members, so KRX015 there also checks the accessible members it inherits (owner decision 80),
  which a generated `InvokeAsync` would otherwise hide (CS0108). The `__keryx_` prefix stays reserved in every handler class.
- A static handler's class must not implement `IDisposable` or `IAsyncDisposable`, directly or through another interface (KRX025,
  owner decision 45, 2026-11-28). Static handlers are stateless, and nothing in Keryx disposes their objects: a host never constructs its
  own static handlers' classes, and a referenced one (or a static container's `Invoker`) is constructed by a pipeline context that only
  disposes instance handlers. A static handler that needs a disposable resource injects it into its handler method, and the container
  that created it disposes it. The handler generator skips such a handler like any handler error; a host that reads a manifest entry
  whose class is disposable in the assemblies it resolves (an interface from a contracts assembly built differently) and that is not an
  instance handler class, that is a static invoker (`StaticInvoker = true`) or a constructed static handler (Keryx's `[GeneratedCode]`
  on its constructor or class), leaves it out with KRX034, as today (open-questions OQ-99). An instance handler class may be disposable (owner decision 79; Instance
  handler classes, Disposal).

### Example

Three shapes: a non-static handler class with a static handler (the only shape with injected services before owner decision 69, kept
by decision 71), a static container (decisions 69 and 70) and an instance handler class (decisions 69 and 72 to 75). The first:

```csharp
public partial class CreateOrder
{
    public sealed record Command(string Sku, int Quantity) : IRequest<Guid>;

    private static async ValueTask<Guid> Handle(Command request, IOrderRepository orders, CancellationToken ct)
    {
        // ...
    }
}
```

The generator emits the other half of the class, with `RegisterSourceOutput` (never `RegisterImplementationSourceOutput`, so the IDE sees
it in other projects):

```csharp
// <auto-generated/>
#nullable enable
#pragma warning disable CS0612, CS0618

[global::Keryx.Internal.KeryxHandler(typeof(global::CreateOrder.Command), global::Keryx.Internal.HandlerKind.Request)]
public partial class CreateOrder
{
    [global::System.CodeDom.Compiler.GeneratedCode("Keryx", "1.0.0")]
    private readonly global::IOrderRepository __keryx_p_orders;

    /// <summary>Creates the handler with the services its handler method injects.</summary>
    [global::System.CodeDom.Compiler.GeneratedCode("Keryx", "1.0.0")]
    public CreateOrder(global::IOrderRepository orders)
    {
        this.__keryx_p_orders = orders;
    }

    /// <summary>Runs the handler only. No behaviors run.</summary>
    [global::System.CodeDom.Compiler.GeneratedCode("Keryx", "1.0.0")]
    public global::System.Threading.Tasks.ValueTask<global::System.Guid> InvokeAsync(global::CreateOrder.Command request, global::System.Threading.CancellationToken cancellationToken) =>
        Handle(request, __keryx_p_orders, cancellationToken);
}
```

- `[GeneratedCode]` goes on each generated member, never on the partial declaration of a user type. On a partial declaration it would
  apply to the whole type and mark the user's own `Handle` as generated code, hiding it from analyzers and coverage. Types Keryx owns
  outright (`KeryxMediator`, pipeline contexts, link structs, `KeryxServiceCollectionExtensions`) carry it at type level.
- A handler with no injected parameters gets a `public static InvokeAsync` and no constructor. No handler class is registered in DI
  (owner decision 42, 2026-11-28).
- **Static entry** (owner decision 44, 2026-11-28). In a host, a static handler with injected parameters also gets
  `internal static ValueTask<Guid> __keryx_InvokeAsync(CreateOrder.Command request, IOrderRepository __keryx_p_orders, CancellationToken cancellationToken)`:
  the injected services as parameters, named like the fields, and the body of `InvokeAsync` (the same call of `Handle` and return
  adaptation). The host's pipeline contexts hold the services and call it, so the mediator never constructs the host's own static
  handlers' classes or runs their constructors (an instance handler class has no static entry; owner decision 73). It is `internal` whatever the class's accessibility and exists only in a host, so a library's
  partials, public surface and manifest do not change; a host constructs a referenced handler with its public constructor instead (DI
  registration).
- `InvokeAsync` is supported public API: "runs the handler only, no behaviors". It has no `[EditorBrowsable(Never)]`. Unit tests call it
  directly (`new CreateOrder(fakeRepo).InvokeAsync(cmd, ct)`). Pipeline tests make the test project a host.
- Return adaptation happens once, in `InvokeAsync`:
    - `Task<T>` → `new ValueTask<T>(task)` (no allocation);
    - synchronous `T` → `new ValueTask<T>(result)`;
    - synchronous `void` for `IRequest` → call the handler, then `return default;` (a completed `ValueTask`, no allocation);
    - non-generic `ValueTask` for `IRequest` or a notification → returned as it is;
    - non-generic `Task` for `IRequest` or a notification → `new ValueTask(task)` (no allocation). Keryx generates no async method for
      any of them (the `UnitAdapter` of the first design is removed with `Unit`).
- Constructor parameters copy `[FromKeyedServices(key)]` and default values from the handler's parameters, so the host can read them from
  metadata.

**Static container.** The same handler in a `static partial` class:

```csharp
public static partial class CreateOrder
{
    public sealed record Command(string Sku, int Quantity) : IRequest<Guid>;

    private static async ValueTask<Guid> Handle(Command request, IOrderRepository orders, CancellationToken ct)
    {
        // ...
    }
}
```

The generator writes the constructible part on a nested `Invoker`, which Keryx owns outright and so carries `[GeneratedCode]` at type
level, and, in a host, the static entry on the container:

```csharp
public static partial class CreateOrder
{
    /// <summary>Runs <c>CreateOrder</c>'s handler with the services its handler method injects. No behaviors run.</summary>
    [global::Keryx.Internal.KeryxHandler(typeof(global::CreateOrder.Command), global::Keryx.Internal.HandlerKind.Request)]
    [global::System.CodeDom.Compiler.GeneratedCode("Keryx", "1.0.0")]
    public sealed class Invoker
    {
        private readonly global::IOrderRepository __keryx_p_orders;

        /// <summary>Creates the invoker with the services the handler method injects.</summary>
        public Invoker(global::IOrderRepository orders)
        {
            this.__keryx_p_orders = orders;
        }

        /// <summary>Runs the handler only. No behaviors run.</summary>
        public global::System.Threading.Tasks.ValueTask<global::System.Guid> InvokeAsync(global::CreateOrder.Command request, global::System.Threading.CancellationToken cancellationToken) =>
            Handle(request, this.__keryx_p_orders, cancellationToken);
    }

    // Host only, as for every static handler with injected services:
    [global::System.CodeDom.Compiler.GeneratedCode("Keryx", "1.0.0")]
    internal static global::System.Threading.Tasks.ValueTask<global::System.Guid> __keryx_InvokeAsync(global::CreateOrder.Command request, global::IOrderRepository __keryx_p_orders, global::System.Threading.CancellationToken cancellationToken) =>
        Handle(request, __keryx_p_orders, cancellationToken);
}
```

The `Invoker`'s constructor and `InvokeAsync` follow the rules of the non-static shape's (accessibility, keys and defaults copied from the
handler's parameters, return adaptation, `this.` assignments). Behaviors, `[HandlerOrder]` and keys are copied onto the `Invoker`'s
`[KeryxHandler]` and constructor exactly as they are onto a non-static class's. A host names such a handler by its container
(`CreateOrder.Handle` in KRX009, the container's name in the handler-order tie break, the container in `ExcludeHandler`; open-questions
OQ-100).

**Instance handler class.** The documented shape nests the handler class in a static container beside the request:

```csharp
public static partial class ShipOrder
{
    public sealed record Command(Guid Id) : IRequest;

    public sealed partial class Handler(IOrderRepository orders, TimeProvider clock)
    {
        [Behavior(typeof(ValidateShipment))]
        private async ValueTask Handle(Command request, CancellationToken cancellationToken)
        {
            // ...
        }
    }
}
```

The generated partial has the manifest attribute and an instance `InvokeAsync`, and nothing else: no fields, no constructor and no
static entry, in a library or a host alike:

```csharp
public static partial class ShipOrder
{
    [global::Keryx.Internal.KeryxHandler(typeof(global::ShipOrder.Command), global::Keryx.Internal.HandlerKind.Request, Behaviors = new global::System.Type[] { typeof(global::ValidateShipment) })]
    public partial class Handler
    {
        /// <summary>Runs the handler only. No behaviors run.</summary>
        [global::System.CodeDom.Compiler.GeneratedCode("Keryx", "1.0.0")]
        public global::System.Threading.Tasks.ValueTask InvokeAsync(global::ShipOrder.Command request, global::System.Threading.CancellationToken cancellationToken) =>
            Handle(request, cancellationToken);
    }
}
```

Its accessibility, `[KeryxHandler]` (none for a host's internal handler) and return adaptation are the other shapes'. Unit tests
construct the class with their fakes and call `InvokeAsync` (`new ShipOrder.Handler(fakeRepo, fakeClock).InvokeAsync(command, ct)`).
Neither the generated instance `InvokeAsync` nor the host's `__SendN` that calls it carries `[MethodImpl(MethodImplOptions.AggressiveInlining)]`
(owner decision 81: kept only if it measured better under NativeAOT): both runtimes already inline `InvokeAsync`, so the attribute changed
no machine code there, and on `__SendN` it changed only NativeAOT's code and measured no gain (Benchmarks, handler shapes; README, Handler
shapes).

### Instance handler classes

An instance handler class is any `partial` class whose handler is an instance method (owner decisions 69 and 72 to 81). Nested in a
static container beside its request is the documented shape and what the code fixes write; a non-static container that nests its own
request and declares the instance `Handle` itself, or a top-level class, is an instance handler class as well (owner decision 75). Every
rule of Handler classes that is not reserved to static handlers applies (partial chain, accessibility, a `class` or `record class`, no
type parameters, one handler per class, KRX015); a class primary constructor is allowed, and only a positional `record class` is KRX007
(below).

**The constructor Keryx calls** (owner decision 74). Exactly one non-private instance constructor, ordinary or primary; when the class
declares none, the implicit parameterless one. Private constructors are allowed beside it (a public one may chain to them);
compiler-synthesized constructors (a record's copy constructor, the implicit parameterless one once another exists) are ignored. Outside a
host the constructor must be `public`, because a referencing host calls it; in a host it may be `internal` (or `protected internal`).
Several non-private constructors, a `protected` or `private protected` one, `required` members, declared or inherited from a base
class (the host's `new` does not set them; a `[SetsRequiredMembers]` constructor does not exempt the class, open-questions OQ-102), a
positional `record class` (its parameters would become public properties and take part in equality) and an `abstract` class are KRX007,
and the generators skip the handler. A host's handler whose constructor is not `public`, or takes a service that is not effectively
public, gets no `[KeryxHandler]` (Handler classes; open-questions OQ-103). Its parameters follow the injected-parameter rules (Injected parameters): KRX013 (`ref`, `in`,
`out`, `params`, a ref struct or pointer type, and a `CancellationToken`, which is per call and belongs on `Handle`), KRX016 (types
effectively public outside a host, at least `internal` in one) and KRX018 (constant keys).

**Lifetime** (owner decision 73). An instance handler is not registered in DI (decision 42 stands; DI-registered handlers are the open
follow-up OQ-93). Its pipeline context constructs it, `new H(<resolved constructor arguments>)` with the context's shared services
(Injected parameters), **once per scope and pipeline, on first use**, and caches it:

- In a request or stream pipeline the context's constructor builds it, after resolving its services, and holds it in its `Handler` field;
  every call of the pipeline in the scope, through any mediator of the scope, concurrent ones included, uses that instance.
- In a publish pipeline each instance handler is built **lazily inside the publish loop**, the first time the publish strategy
  reaches it in that scope, and cached in the context's `Handler{i}` field (owner decision 76); its constructor's services are resolved with
  the context's other services when the context is created, as decision 43 requires, and held in `ServiceN` fields until then
  (open-questions OQ-98). A polymorphic notification handler gets one instance per publish context that runs it, as referenced handlers
  do (decision 42).
- One with **no constructor parameters** that is not disposable is **one shared instance per process** (owner decision 78): a static
  readonly field in generated code, read by every pipeline that runs it; it needs no context, so a pipeline whose other parts resolve
  nothing has none, and it costs nothing per scope. It lives in a generated holder class of its own with an explicit static constructor
  (so not `beforefieldinit`: the runtime runs the initializer exactly at the field's first read, which is inside the handler's slot), so
  a throwing constructor affects only that handler: every use then throws the runtime's `TypeInitializationException` with the
  constructor's exception inside, for the life of the process, and a publish collects it as that handler's failure (open-questions
  OQ-97). A disposable one is constructed per scope and pipeline instead (open-questions OQ-94).

**Failures** (owner decision 76). A constructor that throws fails only its own handler. In a request or stream pipeline the exception
propagates from `Send` or `Stream` synchronously, before any behavior runs, like a resolution failure; the context is not stored, so the
next call retries. In a publish pipeline the construction runs inside the handler's slot of the publish strategy, so its exception is
collected into the `AggregateException` like any handler exception, every other handler still runs, and the next publish retries (the
field stays empty). A service that cannot be resolved still fails context construction, and so the whole publish, as it always has. The
generated shape: the slot calls an inlined accessor, `Volatile.Read(ref Handler{i}) ?? __CreateHandler{i}()`, and the non-inlined create
method builds the handler and stores it with `Interlocked.CompareExchange`. Measured (2026-12-01, Apple M4 Max, .NET 10.0.15,
BenchmarkDotNet 0.15.8 with the README's settings, a long-lived scope, synchronous handlers with one singleton service; before and after
as adjacent interleaved pairs, two attempts in opposite orders, under the measurement rule; the raw results are not kept in the repository,
whats-left.md says where they were): every publish allocates 0 B before and after. Under the JIT the pairs move in both directions within
run-to-run noise: typed `Publish` to one instance handler 1.07 to 0.69 ns and 0.80 to 0.95 ns, to five 2.27 to 1.77 ns and 2.30 to
2.24 ns, five in parallel 4.14 to 4.30 ns and 3.40 to 3.92 ns, generic to one 0.87 to 0.80 ns and 0.76 to 0.81 ns. Under NativeAOT one
handler measures the same (1.13 to 1.09 ns, 1.03 to 1.04 ns; generic 1.17 to 1.11 ns, 1.12 to 1.27 ns), and five cost about 0.17 ns more
in both attempts (2.24 to 2.40 ns, 2.23 to 2.40 ns; in parallel 5.22 to 5.38 ns, 5.25 to 5.35 ns), about 0.03 ns per handler for the read
and null test. The shared parameterless handler's holder (OQ-97) showed no class-initialization cost in one controls run of the after
build (not a before/after pair): a publish to it measured 0.50 ns against 0.49 ns for a static invoker under NativeAOT, and 0.73 ns
against 0.87 ns under the JIT.

**First use and concurrency** (owner decisions 77 and 81). One instance serves every call of its pipeline in the scope, concurrent calls
included, and a shared parameterless instance serves the whole process. An instance handler should therefore hold only what its
constructor assigns: non-readonly instance fields, field-like instance events (whose backing field is one), instance properties with a
`set` accessor (an `init` accessor is not reported: only an object initializer can use it, and the host's `new` has none) and
primary-constructor parameters that are reassigned are warning KRX027. A primary-constructor parameter is reassigned when any member body
writes it: an assignment (`=`, a compound assignment, `??=`), an increment or decrement, or passing it as a `ref` or `out` argument (an
`in` argument and a read are not writes). A write in a field or property initializer runs once, while the instance is constructed, and
is not one, unless it is inside a lambda or local function there; where a base class has an accessible member of the parameter's name,
the name binds to that member (CS9179), so KRX027 reports the member if it is mutable state, not the parameter. Static fields and
properties are not reported (open-questions OQ-104). When two calls in one scope first use a pipeline at once, the context that loses the
`Interlocked.CompareExchange` is discarded with its handler, and two publishes can likewise both build a lazily constructed handler, so a
constructor can run twice per scope: constructors should only assign. A discarded instance that is disposable is disposed with the
scope like the one used (Disposal; open-questions OQ-95).

**Disposal** (owner decision 79). An instance handler class may implement `IDisposable` or `IAsyncDisposable` (KRX025 is lifted for
it). A host that composes a disposable instance handler (its own or a referenced one) disposes every instance its contexts build with the
scope that built it (open-questions OQ-95). The host generates a handler disposer, `KeryxMediator.__KeryxHandlerDisposer`, which
implements both `IDisposable` and `IAsyncDisposable`, and `AddKeryx()` registers it transient with a generated factory. A context that
builds a disposable handler resolves one disposer from the scope for each instance it builds, after the handler's services and before
the handler's constructor runs, and hands it the instance: a request or stream context in its constructor, a publish context in the
create method that builds the handler on first use (from the scope's provider, which such a context holds; one pointer). Microsoft's
container tracks every disposable transient it resolves in a scope and disposes the scope's disposables in reverse order of resolution,
so each handler is disposed with the scope before the services it was given, as any service is before its dependencies, and an instance
built by a context that lost a first-use race, or by a lazy publish construction that lost its race, is disposed too, since it has its
own disposer. `DisposeAsync` awaits the handler's `DisposeAsync()` when it has one and calls `Dispose()` otherwise; `Dispose` calls
`Dispose()`, and for a handler that implements only `IAsyncDisposable` it throws `InvalidOperationException` ("'X' implements only
IAsyncDisposable; dispose the scope with DisposeAsync."), as Microsoft's container does for such a service. A disposer's first disposal
wins. A handler's failing disposal is handled as the container handles any service's (Microsoft.Extensions.DependencyInjection 11 goes
on disposing the scope's other disposables and rethrows one failure as it is and several as one `AggregateException`; version 10 stops at
the first). A context first built after its scope was disposed (by a mediator kept past its scope) never builds its handler: resolving the
disposer throws `ObjectDisposedException` first, which a publish collects as that handler's failure; a handler handed to a disposer that
was disposed while it was built is disposed at once, and that construction throws `ObjectDisposedException`. The scope state is never
disposable. A host without disposable instance handlers has no disposer and is generated as before, and in a host with one, a scope that
builds no disposable handler resolves no disposer and allocates exactly what it would without it; a scope that builds one pays, per
instance, the disposer (24 B on 64-bit) and, for the scope's first disposable service of any kind, Microsoft's container's list of the
scope's disposables (88 B on 64-bit: a 32 B `List<object>` and its 56 B first array of four), pinned in `HostAllocationTests`.

**Base classes** (owner decision 80). An instance handler class may derive from any accessible base class with an accessible
constructor; the user's constructor chains to it. KRX015 checks the accessible members it inherits; KRX025's lift and KRX027 cover what
it inherits (KRX027 reports a base class's members when the base is declared in the same compilation). A host that references the
handler must resolve its base chain, which KRX034 checks. A static handler's class keeps decision 57's `object`-only rule.

**Services.** An instance handler's constructor parameters are consumers of the context's shared services exactly as a static handler's
injected parameters are (decision 43): a service a behavior of the pipeline also injects is resolved once and passed to both, and a
transient is one instance per context. A service only the constructor takes is a local of the context's constructor in a request or
stream context, so the context holds the handler and not the service.

**Decision 44, narrowed** (owner decision 73). The mediator never runs the constructor of an own handler class whose `Handle` is static:
such a handler is called through its static entry. An own instance handler class is constructed by its pipeline context, like a
referenced one.

Other interactions. An instance `async` iterator stream handler's state machine captures `this` instead of copying service parameters,
so a `Stream` still allocates one iterator. Behaviors, typed overloads, generic dispatch and interceptors are unchanged: only what the
last link (or the pipeline method) calls changes. A mediator resolved from the root provider builds instance handlers in the root's
state, so their constructor services live for the process, as a root-resolved context's services do today.

### Internal handler classes

The members Keryx generates into a handler class are `internal`, whatever the class is (owner, 2026-12-04): the constructor,
`InvokeAsync`, a static container's `Invoker` class with its constructor and `InvokeAsync`, and a host's static entry. A handler class
of an assembly that is not a host may itself be `internal` (as may the types that contain it), so the projects that reference the
library see its messages and not their handlers. Everything the host's generated code names stays public: the message, the response,
the injected parameter types and an instance handler class's constructor with its parameter types (KRX016, OQ-103).

A reference assembly, which a project reference compiles against, leaves out the internal members of an assembly that names no
friend, so a host cannot read the generated constructor from the handler class. The manifest entry carries it instead (manifest
format 2): `KeryxHandler.Services` lists the parameter types of the constructor the host calls, `ServiceKeys` and `ServiceDefaults`
their `[FromKeyedServices]` keys and default values as C# expressions (omitted when no parameter has one), and `Instance = true` marks
an instance handler class, which the host used to tell by the absence of `[GeneratedCode]` on a public constructor. A `typeof` keeps no
top-level nullable annotation, so the host annotates a reference-type parameter whose default is `null` again.

A host composes such a handler like any referenced handler (owner decisions 42 and 73: constructed by its pipeline context, once per
scope, or shared, or disposed with the scope). Only how generated code reaches the class differs. Unless the library names the host in
`[InternalsVisibleTo]` (`IAssemblySymbol.GivesAccessTo`; such a host names the class and its members directly), the host emits one
accessor class per referenced handler class, public or internal, and holds the handler as `object`:

```csharp
private static class __HandlerAccess0
{
    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    [return: UnsafeAccessorType("Orders.CreateOrder+Handler, Orders")]
    public static extern object Create(global::Orders.IOrderRepository service0);

    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "InvokeAsync")]
    public static extern ValueTask<int> InvokeAsync(
        [UnsafeAccessorType("Orders.CreateOrder+Handler, Orders")] object handler,
        global::Orders.CreateOrder.Command message,
        CancellationToken cancellationToken);
}
```

A static invoker has no `Create` and a `StaticMethod` accessor called with `null`. `[UnsafeAccessorType]` is .NET 10, which every host
targets (KRX031). The runtime binds an accessor at its first call and the call is direct afterwards; NativeAOT resolves it at compile
time and keeps the target. A member the runtime does not find (the library loaded is not the one the host was built against) is a
`MissingMethodException` at the handler's first use. The handlers run the same pipelines, share the same context services and count
the same toward the Performance contract; the Benchmarks section's referenced-handler-shape scenarios measure the accessors, and
measured them against `new` and a direct call while public handler classes still had public members.

A manifest of format 1 (a library built with a Keryx whose generated members were public) is still read: the host takes the
constructor from the class's one public constructor, calls a public handler class directly and an internal one through accessors.

The generated members of every handler class (the constructor, `InvokeAsync`, an `Invoker`'s constructor and `InvokeAsync`, a host's
static entry) carry `[Experimental("KRX050")]` where the compilation has the attribute (.NET 8 and later; with .NET 10's `Message`),
so code that uses one outside generated code is the compiler error KRX050. A host's generated files disable KRX050 in their header
pragma, beside CS0612 and CS0618; an accessor names no symbol, so it needs nothing. An `Invoker` class itself is not marked, because
`ExcludeHandler(typeof(C.Invoker))` names it (OQ-100): in the container's own assembly, or in a host the library names in
`[InternalsVisibleTo]`; any other host names the container. A test that calls the invoker directly suppresses KRX050, and one in
another assembly also needs `[InternalsVisibleTo]`.

### Injected parameters

The host's generated pipeline contexts resolve the injected parameters of static handlers and of behavior methods, and the constructor
parameters of instance handler classes (see Generated pipeline shape); `AddKeryx()` registers none of them (owner decision 42). There is
no reflection-based activation. The same rules apply to every injected parameter of a handler and of a behavior method and to every
constructor parameter of an instance handler class (a `CancellationToken` constructor parameter is KRX013: the token is the call's).

| Parameter                            | Generated resolution                                                                                                                                                                                                                           |
| ------------------------------------ | ---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| plain `T`                            | `sp.GetRequiredService<T>()`                                                                                                                                                                                                                   |
| `T` with a default value             | reference type: `sp.GetService<T>() ?? <default>`; value type (including `Nullable<T>`): `sp.GetService(typeof(T)) is T __v ? __v : <default>` (no reflection, no allocation). A nullable annotation alone does not make a parameter optional. |
| `[FromKeyedServices(key)] T`         | `sp.GetRequiredKeyedService<T>(key)`; the key must be a compile-time constant (KRX018). The parameterless (`InheritKey`) form is KRX018. With a default value, the same optional forms as above using `GetKeyedService`.                       |
| `IServiceProvider`                   | the scope's provider itself, never resolved (counts as an injected parameter; in a pipeline context, the `ServiceProvider` field). `[FromKeyedServices(key)] IServiceProvider` is an ordinary keyed service.                                   |
| `IMediator`, `ISender`, `IPublisher` | a new transient mediator over the same scope, which shares the scope's pipeline contexts (no cycle: handlers are resolved lazily)                                                                                                              |
| `CancellationToken`                  | the call's token, never injected                                                                                                                                                                                                               |

An injected service is stored in a field (of the pipeline context, and of the handler class or `Invoker` when a referenced handler or a
test constructs it, or of an instance handler class), so an injected parameter that is a `ref struct` (`Span<T>`, `TypedReference`, any `ref struct`), a pointer or a function pointer is
KRX013 and the handler or behavior is skipped. A parameter that breaks KRX013 for any reason does not count as an injected service, so a
non-static handler class does not get the constructed-class part of KRX007 (abstract, `required` members) for it.

**Shared services in a pipeline context.** A pipeline context (request, stream or publish; see Generated pipeline shape) resolves each
service its behavior methods and its handlers inject **once** (owner decisions 9 and 43): it has one field per distinct service, not one
per behavior or handler parameter. Its consumers are the behavior methods, the host's own static handlers, which receive the field
through their static entries, and the handlers it constructs (referenced handlers, static containers' `Invoker`s and instance handler
classes, own or referenced), whose constructors receive it; a service that only constructors take is resolved into a local of the
context's constructor instead of a field, except for a notification's lazily constructed instance handlers, whose services the context
holds until it builds them (Instance handler classes, open-questions OQ-98). A service is
identified by its type (without a top-level nullable annotation) and its `[FromKeyedServices]` key, so keyed and unkeyed services of one
type, or two keys, stay separate. When the consumers of a service differ:

- if **any** consumer is required (no default value), the context resolves it as required (`GetRequiredService`/`GetRequiredKeyedService`)
  and every consumer, optional ones included, receives that instance;
- if **all** consumers are optional, the context resolves it once with `GetService`/`GetKeyedService` into a nullable field (`T?`, a
  `Nullable<T>` for a value type, matched with the type pattern above), and each call site applies its own parameter's default:
  `pipeline.Service0 ?? <default>`.

The fields are named `Service0`, `Service1`, ... by a stable ordinal sort of the services (decided 2026-11-27, OQ-64): by service type
(its fully qualified name, without a top-level nullable annotation), then by key, no key first and then the key's C# literal text.
That text keeps the key's type: a `byte`, `sbyte`, `short` or `ushort` key is written with a cast (`(byte)1`), because MS.DI compares
keys with `object.Equals` and `(byte)1` and `1` are different keys (the same text goes into a handler's `[FromKeyedServices]`).
**Any edit that keeps the set of services keeps every name**, whatever the order of the behaviors or of their parameters (adding a
behavior that injects only services the pipeline already has, in any order, for example); so `Service0` is not necessarily the outermost
behavior's first service. The model computes the shared services (each behavior's and each handler's parameters refer to a service by
index: `PipelineBehaviors.ShareServices`, for a request or stream pipeline in its handler model, for a publish pipeline in the
composition, which knows its handlers); the emitter only writes them out.

**`IServiceProvider` is not a numbered service** (decided 2026-11-27, OQ-63). A behavior method's unkeyed `IServiceProvider`, required or
optional, receives the scope's provider the context is built with. The rule is shared with handlers: a pipeline context holds it in a
dedicated `ServiceProvider` field, assigned from its constructor's provider and never resolved, outside the `ServiceN` fields, when a
behavior method or one of the host's own handlers (through its static entry) injects it, and that one field serves every behavior method
and static entry that injects it; a handler the context constructs in its constructor receives the context's constructor provider
directly, and a lazily constructed instance notification handler that takes it gives the context the `ServiceProvider` field; otherwise
the context has no such field. It is never a resolved or numbered service. A
keyed `IServiceProvider` (`[FromKeyedServices(key)] IServiceProvider`) is an ordinary keyed service. `IServiceScope` has no special case: it
is not injectable through DI, and an injected one is an ordinary resolved service.

**Consequence:** a transient service that several consumers of one pipeline context inject is **one instance per pipeline context**,
that is per scope and pipeline, not one per behavior method or handler (owner decision 43, accepted): the behaviors of a pipeline share
it, a request's or stream request's handler shares it with its behaviors, and every handler of a notification shares it with the other
handlers and the notification behaviors. Consumers that need separate instances inject a factory (or `IServiceProvider`) and create them.
A handler's injected services, and an instance handler class's constructor services, are resolved by the pipeline context, once per
scope and pipeline (owner decisions 42, 44 and 73), so its transient services behave as scoped within the pipeline, and a polymorphic
notification handler that several publish pipelines run receives each pipeline's instances (and, as an instance handler, is one
instance per pipeline).

Keyed services need `Microsoft.Extensions.DependencyInjection.Abstractions` 8.0 or newer, which the `Keryx` package brings on `net10.0`
and `netstandard2.0` and the shared framework provides on `net11.0` (see Package and assemblies).

## Diagnostics and code fixes

`Keryx.Analyzers` contains two generators, a set of analyzers and the code fixes:

- **`HandlerGenerator`** runs in every project. It emits handler partials and the manifest. It **never** reports diagnostics; it silently
  skips malformed handlers.
- **`HostGenerator`** is active only in a host (`build_property.KeryxHost` is `true`, see Opting in). It emits the mediator and `AddKeryx()`, and reports the host-only
  rules (KRX008 for pairs involving referenced behaviors, KRX009 for behaviors a referenced handler's manifest
  attaches, KRX030–KRX039). Its cached models carry an equatable `LocationInfo` (file path,
  `TextSpan`, `LinePositionSpan`). The host computes its diagnostics from the cached models in a step of their own; only the output that
  reports them is combined with the compilation, to find the syntax tree by file path and turn the `LocationInfo` back into a `Location`
  on that tree (`Location.Create(tree, span)`). Per-file `.editorconfig` severities then apply to host diagnostics (a `Location` without
  a tree would see only global options). The source output does not read the compilation and stays cached on unrelated edits. Host
  diagnostics are reported at the source location when the symbol is in source, otherwise without a location (`Location.None`): a host
  is an MSBuild property, so there is no attribute to report on. A diagnostic without a location takes only the project-wide severity (a
  global AnalyzerConfig file such as `.globalconfig`, `<NoWarn>`, `<WarningsAsErrors>`), not a per-file `.editorconfig` section.
- **`DiagnosticAnalyzer`s** report every per-assembly rule.
- **`CodeFixProvider`s** (the `CodeFixes` folder) offer the code fixes below. Only the IDE loads them (see Package and assemblies).

KRX001, same-assembly KRX005 and in-source KRX008 need the whole compilation. Their descriptors carry
`WellKnownDiagnosticTags.CompilationEnd` and are reported from `RegisterCompilationStartAction`/`RegisterCompilationEndAction` (RS1037).
KRX022 is reported once per compilation from the parse options, from `RegisterCompilationAction` with `Location.None`, so it carries
`CompilationEnd` too. In the IDE these appear only with full-solution analysis or on build; the README says so, and code-fix tests run
the analyzer with compilation-end diagnostics enabled.

The host reports KRX009 for referenced handlers too: each behavior that a referenced request or stream handler's manifest attaches
(`KeryxHandler.Behaviors`; a notification handler attaches none) and that does not fit the target as the host resolves it is KRX009 (the
analyzer's descriptor, not a compilation-end diagnostic), with the analyzer's reasons, without a location, naming the target
`HandlerClass.Handle` (the method is private, so its signature is not visible). The behavior is skipped and the handler kept. A behavior
class that the behavior rules reject is the library's KRX019 and is not reported again. The same holds for a `[Behavior]` on a
referenced notification type (open-questions-v1 OQ-55): when the behavior does not fit the notification type as the host resolves it, the
host reports KRX009 without a location, naming the notification type and the behavior, skips the behavior and keeps the rest of
the publish pipeline.

Every ID has a help link. IDs are grouped: KRX001–KRX029 per-assembly rules (KRX008 and KRX009 are also checked by the host across
assemblies), KRX030–KRX039 host-only rules, KRX040–KRX049 attribute placement rules, KRX050 the generated members of a handler class.

| ID     | Severity             | Reported by                         | Condition                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                   |
| ------ | -------------------- | ----------------------------------- | ----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| KRX001 | Error                | analyzer                            | A request or stream request type has no handler in its assembly. Reported in every assembly, hosts included: a request's handler lives in the request's own assembly (see Requests and notifications; a handler elsewhere is KRX023). A request is not reported when a class nested beside it has an instance `Handle` that gets KRX003 (owner decision 75: the targeted KRX003 instead of KRX001; open-questions OQ-101).                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                  |
| KRX002 | Error                | analyzer                            | Handler candidate is not `private`, or has a return type not allowed for its request kind. A static or an instance method is allowed; the code fix keeps it as it is (an instance method in a `static` class does not compile, CS0708). A handler of a received event names its response with its return type, so `void`, `Task` and `ValueTask` are not allowed there (Received events).                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                   |
| KRX003 | Error                | analyzer                            | Handler candidate has no request/notification parameter, more than one, or a request parameter typed as `IRequest<T>`, an abstract or closed request base (C# 15 `closed`) or an interface. Each sealed case of a request base has its own handler. A static `Handle` on a request's containing type and an instance `Handle` in a class beside the request (not a message type) are candidates without a request parameter, so a mistyped or missing one is KRX003 there; for the instance one it replaces KRX001 on the requests its containing type nests (owner decision 75, open-questions OQ-101), while the static one also leaves KRX001.                                                                                                                                                                                                                                                                                                                                                                                                                                                           |
| KRX004 | Error                | analyzer                            | Handler class or a containing type is not `partial`, is file-local, is narrower than `internal`, or is a struct, record struct or interface.                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                |
| KRX005 | Error                | analyzer; host for received events  | Two handlers exist for the same request type in one assembly (compilation end). The host does not check across assemblies (open-questions-v1 OQ-60): since KRX023 a request's handler lives in the request's assembly, so generated manifests cannot make two assemblies handle one request; if manifests Keryx did not generate do, the host dispatches neither handler and reports nothing. Duplicates inside one referenced assembly are that assembly's analyzer's to report. The exception is a received event, which any assembly may handle: its handlers are counted per event, whatever they respond with, by the analyzer in one assembly and by the host across its composed set ("Request type 'Received<X>' has more than one handler in this host: 'A.Handle' in 'One', 'B.Handle' in 'Two'"), at the host's own handler or without a location; the host dispatches none of them (Received events).                                                                                                                                                                                           |
| KRX006 | Error                | analyzer                            | A class directly contains more than one handler method.                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                     |
| KRX007 | Error                | analyzer                            | Static handler: the handler class declares an instance constructor (a class or record primary constructor included) (the message suggests an instance `Handle` to inject through a constructor), derives from a class other than `object` (interfaces are allowed; the message names the base), or is non-static, has injected parameters and is `abstract` or declares `required` members. Instance handler (owner decision 74): the class has more than one non-private constructor, its one non-private constructor is not `public` outside a host or is `protected`/`private protected`, it declares or inherits `required` members (a `[SetsRequiredMembers]` constructor does not exempt it; open-questions OQ-102), it is a positional `record class` (a class primary constructor is allowed), or it is `abstract`. Libraries and hosts alike; the handler generator skips the handler.                                                                                                                                                                                                             |
| KRX008 | Error                | host (analyzer for in-source pairs) | Behavior ordering has a cycle, or `RunsAfter`/`RunsBefore` contradicts phase or order. Checked once per pair of behavior classes (see Ordering).                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                            |
| KRX009 | Error                | analyzer, host                      | A behavior attached by attribute to a request or stream handler method or a notification type does not fit its target: the type is not a behavior class, the class has no behavior method of the target's kind, the method's constraints do not hold, or a closed method's message or response (or item) type is not identical to the target's.                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                             |
| KRX010 | —                    | —                                   | Retired (was the draft's "request is not sealed", dropped because dispatch was by exact type; the rule returned as KRX024).                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                 |
| KRX011 | Error                | analyzer                            | A type implements more than one closing of `IRequest<>`/`IStreamRequest<>`, both kinds, or a request interface and `INotification`.                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                         |
| KRX012 | Error                | analyzer                            | A request, stream request or notification type has type parameters, is nested in a generic type, or is a `ref struct`; or a handler class has type parameters or is nested in a generic type. Keryx's own `Received<TEvent, TResponse>` is the one generic request (Received events).                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                       |
| KRX013 | Error                | analyzer                            | A handler or behavior method parameter, or a constructor parameter of an instance handler class, is `ref`, `in`, `out` or `params`, an injected parameter (or constructor parameter) is a ref struct or a pointer, there is more than one `CancellationToken`, or an instance handler class's constructor takes a `CancellationToken` (the token is per call; take it in `Handle`).                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                         |
| KRX014 | —                    | —                                   | Retired (was "`static` handler class has injected parameters"; lifted by owner decision 69: a static container's injecting handler gets a generated `Invoker`).                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                             |
| KRX015 | Error                | analyzer                            | Handler class declares a member named `InvokeAsync` or a `__keryx_` member (the generated fields, `__keryx_p_<parameter>`, and the static entry use the prefix), or is itself named `InvokeAsync` or `__keryx_...` ("is named like a member Keryx generates in handler classes; rename it"); an instance handler class inherits an accessible member with such a name (owner decision 80); a static container whose handler injects services declares a member named `Invoker` (not a generic nested type `Invoker<T>`, which coexists with it) or is itself named `Invoker` (open-questions OQ-96). Libraries and hosts alike; the handler generator skips the handler.                                                                                                                                                                                                                                                                                                                                                                                                                                    |
| KRX016 | Error                | analyzer                            | Outside a host, a request, response (including generic arguments), notification, behavior class or behavior method that a pipeline needs, or a type the generated constructor or invoker mentions (injected parameter types, a polymorphic handler's parameter type), or an instance handler class's constructor parameter type, is not effectively public. In a host, such a type or behavior is narrower than `internal` ("must be at least internal"); file-local types count as narrower than `internal`. The event and the response of a received event are reported on its handler (Received events).                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                 |
| KRX017 | Warning              | analyzer                            | Handler response type differs from the request's `TResponse` only in nullability.                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                           |
| KRX018 | Error                | analyzer                            | `[FromKeyedServices]` key on a handler or behavior method parameter, or on an instance handler class's constructor parameter, is not a compile-time constant, or uses the parameterless form.                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                               |
| KRX019 | Error                | analyzer                            | Behavior class has an unsupported shape (see Behavior methods): the class is not `static` or is generic; a kind attribute has no valid behavior method of that kind; the class declares more than one behavior method of one kind; a behavior method is partially open, has other type parameters, has a `next` parameter that is not a method type parameter constrained `struct` and the kind's `next` interface, has a `next` constraint and message type of different kinds, or has a return type the kind does not allow; an open behavior method's message type parameter is not constrained to the kind's message interface (`TRequest : IRequest<TResponse>`, `TRequest : IStreamRequest<TItem>`, `TNotification : INotification`) or to an interface that derives from it with the same response or item type parameter (`TRequest : ICommand<TResponse>`); or a closed behavior method's `next` does not carry the message's response or item type. Writing the response or item type parameter annotated (`TResponse?`) is not KRX019 (see Matching).                                            |
| KRX020 | —                    | —                                   | Retired (was "behavior class does not have exactly one public constructor"; behaviors are static classes and have no constructors).                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                         |
| KRX021 | Info                 | analyzer                            | A struct request is boxed when sent through `ISender`; only the host's typed overload avoids it. Reported at the call site, on the request argument of an `ISender.Send`/`ISender.Stream` call (also through `IMediator`) that converts a value type to the interface.                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                      |
| KRX022 | Error                | analyzer                            | The project compiles with a C# language version below 14 (Keryx needs C# 14 or later; see Package and assemblies). Reported once per compilation (compilation end), in every project that references Keryx; the generators emit nothing there. Fix: remove the `LangVersion` setting (the package then defaults it to `latest`) or set it to 14 or later.                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                   |
| KRX023 | Error                | analyzer                            | A handler takes a request or stream request type declared in another assembly. A request's one handler lives in the assembly that declares it, so that assembly checks it is handled (KRX001) and every host composes the same handler. Reported on the handler's request parameter, in libraries and hosts alike; the generators skip the handler, and a host counts it as handling its request (no KRX030 on top). Notifications and received events (`Received<TEvent>`) are not affected.                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                               |
| KRX024 | Error                | analyzer                            | A request or stream request class or record is neither `sealed` nor abstract (or closed). A request hierarchy is an abstract or closed base with sealed cases; generic `Send` and `Stream` test each sealed type with a type pattern. Reported on the type, in libraries and hosts alike. Notifications are not affected. Code fix: make it `sealed`.                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                       |
| KRX025 | Error                | analyzer                            | A static handler's class implements `IDisposable` or `IAsyncDisposable`, directly or through another interface. Static handlers are stateless and Keryx never disposes their objects; inject the disposable service instead. Reported on the class, in libraries and hosts alike; the handler generator skips the handler. Not reported for an instance handler class, which a host disposes with the scope (owner decision 79).                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                            |
| KRX026 | Error                | analyzer                            | An instance handler method takes a parameter other than its request or notification and one `CancellationToken` ("Handler 'X.Handler.Handle' is an instance method and injects 'clock'; an instance handler takes its services through its class's constructor"; owner decision 72). Reported on the parameter, but not on one KRX013 already reports for its kind (`ref`, `in`, `out`, `params`); a ref struct or pointer parameter gets KRX026 only (open-questions OQ-108). Reported in libraries and hosts alike; the generators skip the handler. Code fix: _Move to the constructor_.                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                 |
| KRX027 | Warning              | analyzer                            | An instance handler class has mutable instance state: a non-readonly instance field, a field-like instance event (its backing field), an instance property with a `set` accessor (not `init`), or a primary-constructor parameter that a member body writes (assignment, compound assignment, `??=`, `++`/`--`, a `ref` or `out` argument), declared in the class or in a base class declared in the same compilation (owner decision 77). Static fields and properties are not reported (open-questions OQ-104). A written parameter is found by syntax, conservatively: a write that a same-named parameter, local or member (a base class's too, which the name then binds to) could also mean is not counted, nor one in a field or property initializer outside a lambda, which runs once while the instance is constructed (open-questions OQ-109). One instance serves every call of its pipeline in a scope, concurrent calls included, and a parameterless one the whole process. Reported on the member (on the class, naming the member, for a base class's); the handler is generated as usual. |
| KRX028 | Warning              | analyzer                            | An open request behavior method with a response (`Handle<TRequest, TResponse, TNext>`) for which Keryx cannot generate the method for requests with no response (Behaviors, Requests with no response): the class or a type that contains it is not `partial` or is file-local, the body uses the response, or both `Handle` and `HandleAsync` are taken. Reported on the method, with the first reason; the behavior then applies only to requests with a response. Not reported when the class declares that method itself, or for a method whose constraints limit it to requests with a response. Code fixes: make the class and its containing types `partial`; write the method into the class, rewritten as far as possible, to finish by hand.                                                                                                                                                                                                                                                                                                                                                      |
| KRX030 | Error (configurable) | host; analyzer for received events  | A **referenced** request or stream request type has no handler anywhere in the composed set: a safety net, since each assembly checks its own requests (KRX001). Covers request types in referenced assemblies (from the scan), including types declared in another host; it catches an internal handler of a referenced host, or a library built with KRX001 suppressed. The host's own request types are KRX001's. Reported without a location (a referenced type has no source location), so its severity is set for the whole host: a global AnalyzerConfig file (`.globalconfig`, `is_global = true`), `<NoWarn>` or `<WarningsAsErrors>`, not a per-file `.editorconfig` section. Also, from an analyzer in a host, a received event the host sends (`Received<TEvent, TResponse>`) that no composed handler of that event answers with that response, reported on the argument (Received events).                                                                                                                                                                                                    |
| KRX031 | Error                | host                                | A host (`KeryxHost` is `true`) targets a framework older than `net10.0`. `KeryxHost` defaults to `true` only on `net10.0` or newer (Opting in), so this is a project that sets it to `true` itself; the message says to target `net10.0` or newer or stop setting `KeryxHost` to `true`. Reported without a location. The host generator emits nothing there (KRX030 is still reported).                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                    |
| KRX032 | Error                | host                                | A referenced assembly's manifest has a newer `FormatVersion` than this Keryx understands. The message says to upgrade Keryx in this project.                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                |
| KRX033 | Warning              | host                                | A referenced assembly references Keryx but has no `[assembly: KeryxManifest]` (the generator did not run there).                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                            |
| KRX034 | Error                | host                                | A type named in a manifest, or one the generated code derives from it (a referenced handler's response, item or constructor parameter type, a referenced instance handler class's base classes, an injected parameter type of a referenced behavior method), cannot be resolved, has a type argument that cannot be resolved, or is not accessible from the host (missing reference). Reported once per type and manifest assembly, without a location, naming the assembly to reference. For a behavior method's injected parameter type it is reported per behavior method, naming the method and its kind; the class stays in the pipelines of its other kinds. A second message covers a manifest entry that resolves but does not fit the types the host resolves (version skew, for example a notification type that is no longer a notification in the contracts assembly the host references). See How the host reads it.                                                                                                                                                                           |
| KRX035 | Info                 | host                                | Lists every global behavior applied in this host and the assembly it came from, once per behavior class and kind it makes global ("Global request behavior 'Audit' …"): every `[GlobalBehavior]` the behavior rules accept and no `ExcludeBehavior` removes, whether or not it matches a target, except a kind whose behavior method KRX034 leaves out. Reported on the `[GlobalBehavior]` attribute when the behavior is in source, otherwise without a location.                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                          |
| KRX036 | Warning              | host                                | An exclusion has no effect: `ExcludeHandler` names a type that is not a referenced handler class of a notification or a received event the host would compose (a request or stream request handler is KRX039); for a referenced static container's handler, either the container or its `Invoker` names it and neither is KRX036 (open-questions OQ-100), or `ExcludeBehavior` names a type that is not part of any pipeline.                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                               |
| KRX037 | Info                 | host                                | A struct notification is delivered to a handler typed as a base interface or `INotification`, so it is boxed once per `Publish` (see Notifications).                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                        |
| KRX038 | Error                | host                                | A **referenced** request or stream request type that the host would compose is not sealed (its assembly suppressed KRX024). Generic `Send` and `Stream` test each request type with a type pattern, which a derived type also matches, so the host leaves the type out: no dispatch section and no typed overload, and sending it throws `KeryxHandlerNotFoundException`. The host's own types are KRX024's, and the same exclusion applies to them when KRX024 is suppressed in the host. Reported without a location, so its severity is set for the whole host (as KRX030). Abstract and closed bases and notifications are not affected.                                                                                                                                                                                                                                                                                                                                                                                                                                                                |
| KRX039 | Error                | host                                | `[assembly: ExcludeHandler(typeof(X))]` names a request or stream request handler, referenced or the host's own ("[assembly: ExcludeHandler(typeof(X))] names a request handler, which a host cannot exclude; ExcludeHandler names only handlers of notifications and received events"). A request's one handler lives in its request's assembly (KRX023) and every host composes it, so the handler is not excluded: it is composed as if the exclusion were not there, and the exclusion is not also KRX036. A test changes what a request handler does through the services it injects (Host control). Reported on the attribute (open-questions-v1 OQ-59). The handler of a received event is not tied to an assembly, so a referenced one can be excluded; naming the host's own has no effect and is KRX036.                                                                                                                                                                                                                                                                                          |
| KRX040 | Warning              | analyzer                            | `[HandlerOrder]` on a method that is not a notification handler.                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                            |
| KRX041 | Warning              | analyzer                            | `[PublishStrategy]` on a type that is not a notification.                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                   |
| KRX042 | Warning              | analyzer                            | `[Behavior]` on a class or struct that is not a notification type, on a method that is not a handler candidate, or on a notification handler method (notification behaviors wrap the whole publish, so it has no effect there); or `[GlobalBehavior]` on a class without a behavior kind attribute, or on a method that is not a behavior method.                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                           |
| KRX043 | Warning              | analyzer                            | `[assembly: ExcludeHandler]` or `[assembly: ExcludeBehavior]` in a project that is not a host (`KeryxHost` is not `true`). Only a host reads them, so they have no effect there. Reported on the attribute.                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                 |
| KRX050 | Error                | compiler (`[Experimental]`)         | Code uses a member Keryx generated into a handler class (constructor, `InvokeAsync`, an `Invoker`'s constructor or `InvokeAsync`, a host's static entry). Host-generated code suppresses it; a test that calls them suppresses it itself.                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                   |

**Code fixes**

- **KRX001**: _Add handler stub_, in libraries and hosts alike. Nested request: the stub goes into the containing class, next to the
  request. Top-level request: a new `public partial class {RequestName}Handler` in a new file `{RequestName}Handler.cs` beside the
  request, in the request's namespace, with a numeric suffix if the name is taken. The stub is
  `private static ValueTask<TResponse> Handle(Request request, CancellationToken ct) => throw new NotImplementedException();`. `IRequest`
  gets a `ValueTask` stub. Stream requests get an `IAsyncEnumerable<TItem>` stub. (The second action, _Mark this assembly as a contracts
  assembly_, went with `[assembly: KeryxContracts]`; see [future-requirements.md](../future-requirements.md).) Since owner decisions
  69 to 71 the new file's class is a `public static partial class {RequestName}Handler` (a static container), and a second action, _Add
  handler class_, writes an instance handler instead: for a nested request, a `public sealed partial class Handler` with no constructor
  and the instance stub `private ValueTask<TResponse> Handle(Request request, CancellationToken cancellationToken) => throw new NotImplementedException();`,
  nested next to the request; for a top-level request, the documented shape in the new file: a static container
  `public static partial class {RequestName}Handler` that nests `public sealed partial class Handler` with the same stub (owner
  decision 75: an instance handler class nested in a static container is what the code fixes produce). When the request's containing
  type already has a member named `Handler` (or is named so), the class is `Handler2`, `Handler3`, ... (open-questions OQ-110). A
  refactoring between a static `Handle` with injected parameters and an instance handler class ("Use constructor injection", both ways) is
  not offered (open-questions OQ-111).
- **KRX002**: make the method `private`, keeping it static or instance.
- **KRX004**: add the missing `partial` modifiers and, for a type narrower than `internal`, `internal`.
- **KRX014**: retired with the rule (owner decision 69); its _Remove `static`_ fix is gone.
- **KRX026**: _Move to the constructor_: removes the parameter from `Handle` and adds it, with its attributes (`[FromKeyedServices]`)
  and default value, to the class's primary constructor, creating one when a non-record class declares no constructor; when the class
  declares an ordinary constructor, or is a `record class` with none (a primary constructor would make it a positional record, KRX007),
  the parameter goes on that ordinary constructor, created when needed, and a `private readonly` field it assigns carries the
  service. Uses of the parameter in `Handle` read the primary-constructor parameter or the field. Not offered when the name is already
  a constructor parameter or a member of the class (or an accessible member of a base class), for a positional record class, when code
  that calls the target constructor would miss the new argument (another constructor's `this(...)`, every other constructor of a class
  with a primary one, a derived class), or when the target constructor already declares the name. An expression-bodied constructor
  becomes a block, a throw expression a throw statement, with the assignment before any `return` or `throw`.
- **KRX024**: _Make sealed_: adds `sealed` to the class or record declaration the diagnostic is on (one part of a partial type is
  enough), after its accessibility and `new` modifiers; `partial`, `unsafe` and every other modifier are kept. It is not offered when a
  part of the type declares a `virtual` or `protected` (`protected internal`, `private protected`) member that does not override one,
  such as a record's own `PrintMembers` or copy constructor: sealing would not compile (CS0549, CS8879) or would warn (CS0628), and how
  to change the member is the author's choice.

## Behaviors

### Behavior kinds

A behavior is a `static` class marked with one or more **kind attributes**. There are three kinds. Each kind attribute says which
pipeline the class's behavior method of that kind wraps:

| Kind attribute           | Wraps                                | Message type parameter (open method) | `next` constraint            | Return type               |
| ------------------------ | ------------------------------------ | ------------------------------------ | ---------------------------- | ------------------------- |
| `[RequestBehavior]`      | one `Send` of a request              | `TRequest : IRequest<TResponse>`     | `struct, INext<TResponse>`   | `ValueTask<TResponse>`    |
| `[StreamBehavior]`       | the inner stream of a stream request | `TRequest : IStreamRequest<TItem>`   | `struct, IStreamNext<TItem>` | `IAsyncEnumerable<TItem>` |
| `[NotificationBehavior]` | one whole `Publish` call             | `TNotification : INotification`      | `struct, INext`              | `ValueTask`               |

Notification handlers have no behaviors of their own: the handlers of one publish are called without per-handler pipelines (see
Notifications).

`next` is always a generated `readonly struct` link (see Generated pipeline shape) passed as the method's `TNext` type argument, so each
closing of a behavior method is specialized for its link and `next.InvokeAsync` is a direct call the JIT can inline; nothing is
allocated for it. Typed next delegates were considered and rejected (Alternatives considered).

```csharp
public interface INext<TResponse>
{
    ValueTask<TResponse> InvokeAsync(CancellationToken cancellationToken);
}

public interface INext
{
    ValueTask InvokeAsync(CancellationToken cancellationToken);
}

public interface IStreamNext<TItem>
{
    IAsyncEnumerable<TItem> InvokeAsync(CancellationToken cancellationToken);
}

[AttributeUsage(AttributeTargets.Class)]
public sealed class RequestBehaviorAttribute : Attribute;

[AttributeUsage(AttributeTargets.Class)]
public sealed class StreamBehaviorAttribute : Attribute;

[AttributeUsage(AttributeTargets.Class)]
public sealed class NotificationBehaviorAttribute : Attribute;
```

```csharp
[RequestBehavior]
[BehaviorOrder(Phase.Observability)]
public static class Audit
{
    public static async ValueTask<TResponse> Handle<TRequest, TResponse, TNext>(
        TRequest request, TNext next, IAuditLog log, CancellationToken cancellationToken)
        where TRequest : IRequest<TResponse>
        where TNext : struct, INext<TResponse>
    {
        var response = await next.InvokeAsync(cancellationToken);
        log.Record(request, response);
        return response;
    }
}

[RequestBehavior]
public static class CheckStock
{
    public static ValueTask<Guid> Handle<TNext>(CreateOrder.Command request, TNext next, IStock stock, CancellationToken ct)
        where TNext : struct, INext<Guid>
        => stock.Has(request.Sku, request.Quantity) ? next.InvokeAsync(ct) : throw new OutOfStockException(request.Sku);
}
```

A request with no response (`IRequest`) has no `TResponse`: it runs request behavior methods of a second shape, which Keryx generates
from the first (Requests with no response, below).

### Behavior methods

A **behavior method** is a `static` method named `Handle` or `HandleAsync` (equivalent) in a class that carries a kind attribute. The
user writes it; the host's generated pipeline calls it directly. Nothing is generated for it, with one exception: for an open
request behavior method Keryx generates the method for requests with no response into the class, which is `partial` for that (Requests
with no response; KRX028).

- **The class** is `static` and not generic, and carries at least one kind attribute. One class may carry several. For each kind
  attribute it carries, it declares exactly one behavior method of that kind.
- **A method's kind** follows from its signature alone: its `next` constraint (`INext<TResponse>` for the request kind,
  `IStreamNext<TItem>` for the stream kind, `INext` for the notification kind) and its message type, which is the kind's message (a
  concrete request, stream request or notification type for a closed method, or a type parameter constrained to the kind's message
  interface for an open one). Each kind has its own method shape, so the methods of a class that carries several kind attributes never
  compete for one kind. A method counts only for the kinds its class's attributes name.
- **Parameters** mirror a handler's: the message, `next` and an optional `CancellationToken` are found by type, in any order. `next` is
  a method type parameter constrained `struct` and the kind's `next` interface (table above). Every other parameter is an injected
  service, resolved with the handler parameter rules (Injected parameters): `[FromKeyedServices]` with a constant key (KRX018), and no
  `ref`, `in`, `out`, `params`, ref struct or pointer parameters and no second `CancellationToken` (KRX013).
- **Return type:** `ValueTask<TResponse>` (request), `IAsyncEnumerable<TItem>` (stream) or `ValueTask` (notification). The method may
  be synchronous or `async` (an `async` iterator for the stream kind).
- **Generic shape.** The method carries the type parameters; the class does not. A behavior method is either:
    - **fully open:** every message and response (or item) position is a method type parameter, and the method has no other type
      parameters besides `TNext`: `Handle<TRequest, TResponse, TNext>` (request), `Handle<TRequest, TItem, TNext>` (stream),
      `Handle<TNotification, TNext>` (notification). The message type parameter must be constrained to the kind's message interface
      (table above): `where TRequest : IRequest<TResponse>`, `where TRequest : IStreamRequest<TItem>` or
      `where TNotification : INotification`; without it the method is KRX019. A constraint to an interface that derives from it counts
      (open-questions-v1 OQ-57): `where TRequest : ICommand<TResponse>` with `ICommand<T> : IRequest<T>`, `where TRequest : IListing<TItem>`
      with `IListing<T> : IStreamRequest<T>`, `where TNotification : IDomainEvent` with `IDomainEvent : INotification`; the derived
      interface must pass on the method's response or item type parameter, and it narrows the method to the targets that implement it.
      The compiler guarantees the same conversion either way. A constraint to an unrelated interface is KRX019. The response (or item)
      type parameter may be written annotated, `TResponse?` (`TItem?`), in `next`, the return type and the message constraint
      (open-questions-v1 OQ-58); on a type parameter constrained to `struct`, `TResponse?` is `Nullable<TResponse>`. Matching substitutes
      the annotated type there and checks it with its nullability (see Matching). Further constraints on those type parameters narrow
      where it applies (see Matching); or
    - **fully closed:** generic only in `TNext`. The message parameter is a concrete request, stream request or notification type, and
      the `next` constraint carries exactly that request's response or item type (for an `IRequest`, the non-generic `INext` and a `ValueTask` return type).

    A partially open method (some positions open and some closed, or an open position inside a constructed type such as
    `INext<Result<T>>`) is KRX019. Full type-parameter unification is future work.

- **Accessibility.** A behavior used from another assembly (a library's attached, assembly or global behavior read by a host) has a
  `public` class and method. Inside a host, `internal` is enough for the host's own pipelines. A behavior class or method narrower than
  that is KRX016, and the host skips it; file-local types count as narrower than `internal`.
  Any other shape is KRX019: a class that is not `static` or is generic, a kind attribute without a valid behavior method of that kind,
  two behavior methods of one kind, a partially open method or one with other type parameters, an open method whose message type
  parameter lacks the kind's message constraint (directly or through an interface that derives from it), a `next` parameter without the `struct` and interface constraint, a return type the
  kind does not allow, and a `static` `Handle`/`HandleAsync` method whose kind the class does not carry, that has no valid `next`
  parameter, or whose `next` constraint and message type belong to different kinds. C# does not allow two methods of one class that
  differ only in their constraints (CS0111), so a class that holds behaviors of two kinds with the same parameter list names one
  `Handle` and the other `HandleAsync`.

No behavior instance ever exists, so nothing is allocated for a behavior itself, per scope or per call. A behavior method's injected
parameters are resolved once per DI scope into the generated pipeline context (see Generated pipeline shape), which already holds the
handler, and the link calls the method as
`Audit.Handle<CreateOrder.Command, Guid, Link2>(request, new(pipeline, request), pipeline.Service0, ct)`, with the arguments in the method's
declared order. The call is a direct static call: no interface, no virtual or generic virtual dispatch. A transient service injected into a
behavior is created once per scope and pipeline, however many behavior methods of the pipeline inject it: they share the context's one
instance with each other and with the pipeline's handlers (Injected parameters, Shared services in a pipeline context). Nothing is registered in DI for a behavior, so a behavior cannot be
replaced through DI; exclude it with `ExcludeBehavior` and attach another.

### Requests with no response

Amended 2026-12-04 (Keryx issue 6). An `IRequest` has no response type, so `Handle<TRequest, TResponse, TNext>` cannot be closed over
it. Its pipeline runs **request behavior methods for requests with no response**: `next` is a method type parameter constrained
`struct, INext` (the non-generic interface a notification behavior uses), the return type is `ValueTask`, and the method is fully open
(`Handle<TRequest, TNext>` with `where TRequest : IRequest`, or an interface that derives from it) or closed over one `IRequest` type.
A `Handle`/`HandleAsync` whose `next` is `INext` is this kind when its message is constrained to (or is) an `IRequest`, and a
notification behavior method otherwise. A class that carries `[RequestBehavior]` declares at most one method of each of the two shapes,
and at least one of them (KRX019 otherwise). A closed method over a request with a response whose `next` is `INext`, or the reverse, is
KRX019.

**Keryx generates the method.** For a behavior class that declares only an open method with a response, the handler generator writes
the other one into the class, in `{class}.IRequest.Keryx.g.cs`, in the assembly that declares the behavior, so a referencing host finds
it in metadata like any behavior method. The generated method is the source text of the original with these edits:

- the response type parameter is removed from the type parameter list;
- a type syntax that names `ValueTask<TResponse>`, `Task<TResponse>`, `INext<TResponse>`, `IRequest<TResponse>`,
  `ConfiguredValueTaskAwaitable<TResponse>` or `ConfiguredTaskAwaitable<TResponse>` loses its type argument list (the non-generic type is
  declared next to the generic one, so the name as written still binds), and
  `[AsyncMethodBuilder(typeof(PoolingAsyncValueTaskMethodBuilder<>))]` becomes the non-generic builder;
- `return await X;` becomes `{ await X; return; }`; `_ = await X;` becomes `await X;`; `return default;`, `return default!;` and
  `return default(TResponse);` become `return;`;
- a local whose only uses are `return` statements (`var response = await next.InvokeAsync(ct); ...; return response;`) is dropped: its
  declaration becomes the `await`, and each `return response;` becomes `return;`.

Everything else is copied as it is, with its trivia: the attributes (so `[BehaviorOrder]`, `[RunsAfter]` and a method-level
`[GlobalBehavior]` hold for both methods), the modifiers, the parameters and the body. The file repeats the namespaces of the original,
block or file scoped as written, with their `using` directives and extern aliases, and the partial declarations of the class and the
types that contain it, and takes the nullable context the method has in its file. The method keeps its name, unless the class already
declares a method of that name with the copy's arity and parameter count (a notification behavior method written alike, which would
differ only in its constraints, CS0111): then it takes the other of `Handle`/`HandleAsync`.

**When it cannot (KRX028, warning).** The rewrite is checked with the semantic model of the original: every type syntax and every
expression whose type mentions the response type parameter must be one of the forms above, a member of a task type that its non-generic
form also has (`InvokeAsync`, `ConfigureAwait`, `AsTask`, `Preserve`, `WaitAsync`, `IsCompleted` and the like), or `new ValueTask<TResponse>(task)`
over a `Task<TResponse>`; a generic call must not take the response as a type argument, written or inferred. Anything else uses the
response (its value, `typeof(TResponse)`, a service typed over it, a lambda that returns it), and Keryx generates nothing. So does a
class, or a type that contains it, that is not `partial` or is file-local. The method is then reported as KRX028 with the first reason,
and the behavior applies only to requests with a response. Two code fixes: _make the class partial_ (offered for that reason), and
_write the method for requests with no response_, which inserts the rewritten text after the original, as far as the rewrite goes, and
leaves what uses the response for the user to finish (it may not compile until they do; owner decision of 2026-12-04). A hand-written
method always wins: with one in the class Keryx generates nothing and reports nothing.

**No copy and no diagnostic** for a method whose constraints already limit it to requests with a response: any constraint on the
response type parameter (`where TResponse : struct`, `class`, `notnull`, a type), or a message constraint other than
`IRequest<TResponse>` itself that carries the response (`where TRequest : ICommand<TResponse>`). A closed method is never copied.

**In a host.** A generator does not see another generator's output, so the host generator plans the same copy for the behaviors of its
own source (`BehaviorCopies.Plan`, shared with the handler generator, the analyzer and the code fix) and calls the method by the name
and type arguments the handler generator gives it; for a referenced behavior it reads the generated method from metadata. Matching
(below) checks an open method for requests with no response against the message constraints alone; for a planned copy it reads
`IRequest<TResponse>` in the source method's constraints as `IRequest`. A behavior class without a method for requests with no response
does not match an `IRequest`: skipped silently in the assembly and global scopes, KRX009 when attached to the handler.

Alternatives considered for this amendment: a hidden `Unit`-like type argument generated per assembly (keeps the adapter and its async
state machine on every such send, which is what the amendment removes); requiring the user to write both methods, with only a code fix
(every behavior then carries two methods; rejected by the owner in favor of generation, with the code fix kept for the bodies that
cannot be generated); a generated sibling class instead of a `partial` behavior class (the copy could not use the class's private
members).

### Three ways to attach a behavior

- **Per target:**
    - request and stream behaviors: `[Behavior(typeof(Audit))]` on the handler method;
    - notification behaviors: `[Behavior(...)]` on the notification type. `[Behavior]` on a notification handler method has no effect
      and is KRX042, because a notification handler has no pipeline of its own.
- **Per assembly:** `[assembly: Behavior(typeof(Transaction))]` applies to every matching target in that assembly (for a notification
  behavior, the notification types declared there).
- **Global:** `[GlobalBehavior]` on the behavior class applies each of its behaviors to every matching target in the host's composed
  set, from any referenced assembly. `[GlobalBehavior]` on a behavior method makes only that method's kind global; on both the class and
  a method, every kind is global.

`typeof(X)` in `[Behavior]`, `[ExcludeBehavior]`, `[RunsAfter]` and `[RunsBefore]` always names the behavior class. It means "the
behavior of X whose kind fits the target (or pipeline)": `[Behavior(typeof(X))]` attaches the method of X whose kind matches the
target, and every reference names the whole class, never one closing of a method.

The applied set for a target is the union of the three scopes, de-duplicated by behavior class, minus the host's
`[assembly: ExcludeBehavior(typeof(X))]` entries, each of which removes X from every pipeline of every kind. Scope decides _whether_ a
behavior applies, never _where_ it sits; phases decide that.

### Matching

A behavior matches a target as follows:

- The class has a behavior method whose kind fits the target: `[RequestBehavior]` for a request, `[StreamBehavior]` for a stream
  request, `[NotificationBehavior]` for a notification type's publish pipeline.
- **Open methods:** the message and response (or item) type parameters are substituted with the target's types (request: `TRequest`,
  `TResponse`; stream: `TRequest`, `TItem`; notification: the concrete published type), and then every constraint must hold. Constraint
  types that mention other type parameters (`where TRequest : IRequest<TResponse>`) are checked after substitution, with nullability:
  their type arguments must match the target's own base type or interface with the same annotations (`IRequest<>` and `INext<>` are
  invariant; `out` and `in` type parameters, and `IEquatable<T>` as the compiler treats it, allow the usual widening). `TNext` is always
  the generated link and is not part of matching. The generated link implements `INext<TResponse>` (`IStreamNext<TItem>`) over the
  target's exact response or item type, so the method's `next` and the type argument of its return type, after substitution, must be
  that type with the same nullability.
- **Annotated response or item type parameters** (open-questions-v1 OQ-58). Where the method writes `TResponse?` (`TItem?`), the
  substituted type is annotated: `string?` for `string`, while a value type stays as it is (`T?` on an unconstrained `T` substituted with
  `int` is `int`). `TResponse` itself is the target's response without its annotation, as C# infers it (or the response as it is, when
  that is what fits); on a type parameter constrained to `struct`, `TResponse?` is `Nullable<TResponse>`, and `TResponse` is the
  underlying type of a nullable value type response, which must match exactly. So a method that writes `TResponse?` fits a request
  whose response is annotated (`string?`), nullable-oblivious (declared under `#nullable disable`) or a value type (`int`, and `int?`),
  and does not fit a non-annotated reference response (`string` in a nullable-enabled context); a `struct`-constrained one fits only a
  nullable value type response (`int?`). A method that does not fit follows the rules below: a global or assembly behavior is skipped
  for that target, an attached one is KRX009. Generated code enables nullable and names an oblivious response without an annotation, so
  the call of a method that fits only through an oblivious response is emitted between `#nullable disable warnings` and
  `#nullable restore warnings`, as the oblivious declaration has them; every other fit compiles without nullability warnings
  (CS8619, CS8620, CS8631). The match is stored in the host's incremental model as text and flags, never as symbols.
- **Closed methods:** the message type and the response (or item) type must be identical to the target's (request: `TRequest` and
  `TResponse`; stream: `TRequest` and `TItem`; notification: the concrete published type). Assignable is not enough. The method's
  `next` and the type argument of its return type are checked with nullability like an open method's after substitution: annotations
  count when both sides are annotated (a method over `string` does not fit a request that responds with `string?`, because the link
  implements `INext<string?>` and the mismatch would be a nullability error in generated code, and a method that returns
  `ValueTask<string?>` does not fit a request that responds with `string`); an oblivious annotation on the method's side matches anything,
  and an annotated one over an oblivious response fits and is called with nullable warnings disabled, as above (OQ-58).

Keryx checks constraints itself, because `IMethodSymbol.Construct` does not validate them:

- `class`, `struct`, `unmanaged`, `new()` and `notnull` as the compiler defines them. Nullable annotations count for `notnull` and `class`
  (not `class?`), because CS8714/CS8634 are errors when warnings are errors.
- A type constraint holds only when the conversion from the type argument to the constraint type is an identity conversion, an implicit
  reference conversion (`IsImplicit && IsReference`) or a boxing conversion. User-defined, numeric and nullable conversions do not count,
  even though `Compilation.ClassifyConversion` reports them as implicit.
- A constraint type that is an interface never holds for `Nullable<T>` (CS0313), although `ClassifyConversion` reports a boxing
  conversion from `T?` to `T`'s interfaces.
- A type constraint that is not annotated (`where TResponse : IEquatable<TResponse>`) does not hold for an annotated argument
  (`string?`), because the compiler reports CS8631 although `ClassifyConversion` ignores nullability. An oblivious constraint accepts
  anything; a constraint that is a type parameter takes its argument's annotation.
- A type with `required` members (declared on it or a base type) does not satisfy `new()` (CS9040) unless its parameterless constructor
  carries `[SetsRequiredMembers]`.
- Constraint types nested in generic types (`Outer<TResponse>.IMarker`, `Outer<TResponse>.Inner<TRequest>`) are substituted through
  their containing type.

Assembly and global behaviors that do not match are skipped silently, and `[assembly: Behavior(typeof(X))]` naming a type that is not a
behavior class reports nothing (it matches no target). A behavior attached explicitly to a request or stream handler method or a
notification type that does not match is KRX009.

### Generated pipeline shape

For each pipeline the host emits:

- a sealed **pipeline context** class, created lazily once per scope, that holds each distinct service the pipeline's behavior methods
  and its handlers inject, once (one `ServiceN` field per service type and key, numbered in a stable order and shared by every behavior
  method and handler that injects it, owner decision 43; see Injected parameters), resolved in its constructor; the host's own static
  handler is called through its static entry with those fields, and a referenced handler (a static container's `Invoker` included) or
  an instance handler class, own or referenced, is constructed with `new` over them (`Handler`; for a publish pipeline `Handler{i}`, by
  handler position), its constructor-only services resolved into constructor locals (`__serviceN`); a publish context builds an instance
  handler lazily instead, on its first use in the publish loop, into a non-readonly `Handler{i}` field written with
  `Interlocked.CompareExchange`, so its constructor-only services are held in `ServiceN` fields (owner decision 76, open-questions OQ-98),
  and a shared parameterless instance handler is read from its generated holder and gives the context nothing to hold (owner decision 78);
  when a behavior method or an own handler injects the unkeyed `IServiceProvider`, also a `ServiceProvider` field that holds the provider
  the context is built with (OQ-63); and for a publish pipeline the publish strategy that runs the handlers. Fields are declared in that
  order: `ServiceProvider`, then `Service0`, `Service1`, ..., then the referenced handlers' fields. Only a pipeline that resolves or holds something has one (decided 2026-11-26, OQ-65;
  for publish pipelines with handlers, 2026-11-27, OQ-70): a request or stream pipeline whose handler's invoker is static (or whose
  handler is a shared parameterless instance) and whose behaviors inject nothing has no context, nor does a publish pipeline whose
  handlers' invokers are all static or shared instances (or that has no handlers) and whose behaviors inject nothing. A behavior that injects only the unkeyed `IServiceProvider` gives its pipeline a context. Such a pipeline has no `__pipelineN` (`__streamPipelineN`, `__notificationN`) field in the scope state and no
  `__GetPipelineN`/`__CreatePipelineN` (Mediator): without behaviors it calls the static invoker directly, with behaviors its entry calls the outermost behavior
  method directly and its links are nested in a `private static class` of the same name (`__PipelineN`, `__StreamPipelineN`,
  `__NotificationN`). A publish pipeline without a context that has handlers keeps its publish strategy in that static class, as static
  members (`RunHandlers`, and `RunHandlersAsync` for the sequential strategy), and its entry (without behaviors) or its last link calls
  `__NotificationN.RunHandlers(notification, cancellationToken)`;
- one small **link** struct per position, a `readonly struct` with a primary constructor and an expression-bodied `InvokeAsync`, with a
  one-line summary that names where its `next` goes (decided 2026-11-26):

    ```csharp
    /// <summary>The <c>next</c> of <c>Sample.Step1</c>: <c>Sample.Step2</c>.</summary>
    public readonly struct Link1(__Pipeline0 pipeline, global::Sample.Ping request) : global::Keryx.INext<string>
    {
        public global::System.Threading.Tasks.ValueTask<string> InvokeAsync(global::System.Threading.CancellationToken cancellationToken) =>
            global::Sample.Step2.Handle<global::Sample.Ping, string, Link2>(request, new(pipeline, request), cancellationToken, pipeline.Service0);
    }
    ```

    Its `InvokeAsync(ct)` calls the behavior method at position k+1 with a target-typed `new(...)`, the next link, as `next` (the link type
    stays the explicit type argument for `TNext`) and that method's injected services read from the context; the last link calls the
    handler (its static `InvokeAsync`, the host's own static handler's `__keryx_InvokeAsync` with the services the context holds for it,
    a constructed handler's `InvokeAsync` on the context's `Handler` field, or a shared instance's `InvokeAsync` on its holder's field; in
    a publish pipeline, it runs the handlers under the publish strategy). The entry of the pipeline calls the
    outermost behavior method the same way, after reading the context only when that call reads or passes it on. A link takes exactly the
    parameters it reads or passes on (decided 2026-11-26, OQ-65): the context when its call injects a service, when the context holds
    the handler or its services (its last link) or when the publish strategy runs on the context (the last link of a publish pipeline with a
    context), or when a later link takes the context; the message
    (`notification` in a publish pipeline) whenever anything after it runs, which is always except in the last link of a publish pipeline
    without handlers. So a link is `LinkK(__PipelineN pipeline, TRequest request)`, `LinkK(TRequest request)` (`new(request)`) or, as the
    last link of a publish pipeline without handlers, `LinkK` without a parameter list (`new()`); a behavior method always takes the
    message, so no link takes the context alone. No link has an unread primary constructor parameter, so the generated mediator raises no
    CS9113 and its header pragma is the obsolete-type one alone (`#pragma warning disable CS0612, CS0618`). Types are `global::`-qualified;
    there are no `using` aliases.

    ```csharp
    /// <summary>The links of the pipeline of <c>Sample.Count</c>, which has no context: its handler's invoker is static and its behaviors inject nothing.</summary>
    private static class __Pipeline0
    {
        /// <summary>The <c>next</c> of <c>Sample.Step1</c>: the handler.</summary>
        public readonly struct Link1(global::Sample.Count request) : global::Keryx.INext<int>
        {
            public global::System.Threading.Tasks.ValueTask<int> InvokeAsync(global::System.Threading.CancellationToken cancellationToken) =>
                global::Sample.CountHandler.InvokeAsync(request, cancellationToken);
        }
    }
    ```

Links are **flat**: each one holds at most two fields regardless of pipeline depth, so struct copying does not grow with depth. A behavior
may call `next` more than once (retry). The `CancellationToken` is passed as the `InvokeAsync` argument, never stored in a link. The
spelling does not change the machine code of a pipeline with a context whose links all read or pass it on: the Phase 4 gate prototype,
written that way, still allocates nothing and inlines every link and behavior method (open-questions-v1, "Links with primary
constructors"). A pipeline without a context reads no field at its entry and its links hold the message alone: three stream behaviors
allocate 648 B instead of 680 B per `Stream`, and the JIT code of an inlined pipeline shrinks (OQ-65). A publish to static handlers
skips the `Volatile.Read` of an empty context and still allocates nothing (OQ-70 has the measurements).

Stream pipelines use the same shape with `IStreamNext<TItem>` links (see Streaming), and the publish pipeline of a notification type
with `INext` links (see Notifications).

A request pipeline whose handler is an instance handler class (Instance handler classes) holds the handler, not the services only its
constructor takes; a service a behavior injects too stays a field and is passed to the constructor (owner decision 43):

```csharp
private sealed class __Pipeline6
{
    public readonly global::Sample.ILogger<global::Sample.Ping> Service0;          // the behavior's, and the constructor's
    public readonly global::Sample.PingHandler Handler;

    public __Pipeline6(global::System.IServiceProvider serviceProvider)
    {
        var __service1 = global::Microsoft.Extensions.DependencyInjection.ServiceProviderServiceExtensions.GetRequiredService<global::Sample.IPongRepository>(serviceProvider);
        Service0 = global::Microsoft.Extensions.DependencyInjection.ServiceProviderServiceExtensions.GetRequiredService<global::Sample.ILogger<global::Sample.Ping>>(serviceProvider);
        Handler = new global::Sample.PingHandler(__service1, Service0);
    }

    /// <summary>The <c>next</c> of <c>Sample.Logging</c>: the handler.</summary>
    public readonly struct Link1(__Pipeline6 pipeline, global::Sample.Ping request) : global::Keryx.INext<global::Sample.Pong>
    {
        public global::System.Threading.Tasks.ValueTask<global::Sample.Pong> InvokeAsync(global::System.Threading.CancellationToken cancellationToken) =>
            pipeline.Handler.InvokeAsync(request, cancellationToken);
    }
}
```

This is the code a referenced handler gets: an own instance handler takes the referenced-handler path (no static entry), and the
static entry stays for static handlers, own static containers included.

## Ordering

Behaviors are ordered by a fixed `Phase` enum with gaps, then by an optional number inside the phase, then by explicit relationships.
Lower values run first, so the lowest phase is the outermost wrapper.

```csharp
public enum Phase
{
    Outermost     = 0,    // exception handling
    Observability = 100,  // logging, tracing, metrics
    Security      = 200,  // authorization
    Validation    = 300,
    Default       = 400,  // used when no phase is declared
    Caching       = 450,
    Transaction   = 500,
    Innermost     = 600
}

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
public sealed class BehaviorOrderAttribute(Phase phase) : Attribute
{
    public Phase Phase { get; } = phase;
    public int Order { get; init; }   // default 0
}

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true)]
public sealed class RunsAfterAttribute(Type behaviorType) : Attribute { public Type BehaviorType { get; } = behaviorType; }

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true)]
public sealed class RunsBeforeAttribute(Type behaviorType) : Attribute { public Type BehaviorType { get; } = behaviorType; }
```

`[BehaviorOrder]`, `[RunsAfter]` and `[RunsBefore]` go on the behavior class and apply to every behavior method it holds. The same
attribute on a behavior method overrides the class's for that method's kind only: a method's `[BehaviorOrder]` replaces the class's,
and a method's `[RunsAfter]` (or `[RunsBefore]`) list replaces the class's list of that attribute. `typeof(X)` names the behavior class
`X`; in a pipeline it means `X`'s behavior of that pipeline's kind. There is no generic attribute form: a static class cannot be a type
argument (CS0718).

Position belongs to the behavior. Attachment sites cannot override phase or order in v1. Users can pick values between phases, such as
`(Phase)250`.

**Sort rules**, per pipeline, at compile time:

1. Phase ascending.
2. Within a phase, `Order` ascending.
3. Within equal (phase, order), `RunsAfter`/`RunsBefore` edges are sorted topologically.
4. Any remaining tie is broken by ordinal fully qualified behavior class name.

`RunsAfter`/`RunsBefore` are also checked against every (phase, order) bucket: an edge that agrees with phase and order is a no-op; an
edge that contradicts them is KRX008; a cycle is KRX008. An edge to a behavior class that has no behavior in a given pipeline is
ignored. Contradictions are checked once per pair of behavior classes (and kind, where a method overrides the class's ordering), not
once per pipeline, and reported once per pair whichever side declares the edge. A cycle is reported once per set of behavior classes:
it is a strongly connected component of the edges left unsorted, so a behavior that only waits on a cycle is not named in it. The
analyzer reports pairs and cycles of in-source behaviors; the host reports those that involve a referenced behavior, and a cycle of
in-source behaviors stays the analyzer's even when a referenced behavior waits on it.

## Streaming

A stream request implements `IStreamRequest<TItem>`. Its handler follows the normal handler rules and returns `IAsyncEnumerable<TItem>`.

**No stream behaviors:** `Stream` returns the handler's enumerable as is. No extra allocation.

**Stream behaviors wrap the stream.** A `[StreamBehavior]` follows the Immediate.Handlers `StreamingBehavior` model, adapted to struct
links. Its behavior method calls `next.InvokeAsync(ct)` to get the inner `IAsyncEnumerable<TItem>` and returns the stream the outer
behavior or the caller enumerates, usually by re-yielding the inner stream with `await foreach` in an `async` iterator. It can do
anything an iterator can: filter, map, buffer, catch, retry by calling `next` again, or not call `next` at all (for example to serve
cached items).

```csharp
[StreamBehavior]
public static class SkipNulls
{
    public static async IAsyncEnumerable<TItem> Handle<TRequest, TItem, TNext>(
        TRequest request, TNext next, [EnumeratorCancellation] CancellationToken cancellationToken)
        where TRequest : IStreamRequest<TItem>
        where TNext : struct, IStreamNext<TItem>
    {
        await foreach (var item in next.InvokeAsync(cancellationToken))
        {
            if (item is not null)
            {
                yield return item;
            }
        }
    }
}
```

**Links.** As for requests, the host emits one flat `readonly struct StreamLinkK(__StreamPipelineN pipeline, TRequest request) : IStreamNext<TItem>`
per position, with an expression-bodied `InvokeAsync(ct)` that returns the result of the stream behavior method at position k+1, called
with a target-typed `new(...)` as `next` and its injected services from the pipeline context, or the handler's `InvokeAsync` at the end.
A link takes only what it reads or passes on (decided 2026-11-26, OQ-65; see Generated pipeline shape): the request always, the context
only when it or a later link reads it, so the last link of a pipeline whose handler's invoker is static is `StreamLinkK(TRequest
request)`. A stream pipeline whose handler's invoker is static and whose stream behaviors inject nothing has no context: `Stream()` calls
the outermost stream behavior method with `new(request)`, and the links, each `StreamLinkK(TRequest request)`, are nested in a
`private static class __StreamPipelineN`. A stream behavior written as an iterator captures its `next` in its iterator, so a smaller link
makes that iterator smaller (680 B to 648 B per `Stream` for three behaviors, OQ-65). The token is an argument, never stored in a link.

**Cancellation.** The outermost element of the pipeline receives the `Stream(request, ct)` token as its argument and the consumer's
`WithCancellation` token through `GetAsyncEnumerator`; every inner element receives one token, as its argument, and is enumerated
without a second one (a stream behavior enumerates `next.InvokeAsync(ct)` without `WithCancellation`). So two tokens meet in exactly
one place:

- A stream behavior written as an `async` iterator puts `[EnumeratorCancellation]` on its `cancellationToken` (CS8425 warns when it is
  missing) and passes that token to `next.InvokeAsync`. When it is outermost, the compiler-generated iterator links the two tokens only
  when both can be cancelled and differ; that link allocates one `CancellationTokenSource` (a documented exception in the Performance
  contract).
- With no stream behaviors the handler is outermost, and an `async` iterator handler links the two tokens the same way in its own
  iterator. Below a stream behavior, the handler is called with the token its caller passed on, so it never links tokens a second time.

Null and unknown stream requests are validated synchronously in a non-iterator wrapper before the first behavior is called. `Stream()`
then calls the outermost element directly, so a non-iterator stream behavior's method (and any non-iterator element it calls eagerly,
down to the first iterator) runs, and can throw, at the `Stream()` call. Iterator stream behaviors and iterator handlers stay lazy until
the first `MoveNextAsync`. Deferring the outermost call would need one more iterator per `Stream` call, which the Performance contract
does not allow.

Phases, scopes, constraints, ordering and diagnostics work exactly as for request behaviors.

## Notifications

A notification implements `INotification`. `IPublisher.Publish` dispatches on the notification's runtime type (see Generic entry points
for how this avoids boxing struct notifications). `Publish` has only the generic form,
`Publish<TNotification>(TNotification, CancellationToken) where TNotification : INotification`: a non-generic `Publish(INotification)`
overload would box every struct notification. Base-typed calls (`Publish<IDomainEvent>(e)`) work through the `GetType()` path for a
reference-type `TNotification`.

**Handlers.** Same rules as request handlers, returning `ValueTask` or `Task`. Any number of handlers per notification, across
assemblies. Zero handlers is valid. An instance notification handler is constructed lazily, inside the publish strategy's slot for it,
on its first use in the scope, so a constructor that throws is that handler's failure, collected like any other (owner decision 76;
Instance handler classes).

**Known notification types.** The host knows:

- every concrete notification type declared in its own source that generated code can reach (at least `internal`; narrower and
  file-local types are skipped, like handlers);
- the public concrete notification types of every referenced assembly that references Keryx (the third scan in How the host reads it);
- the parameter type of each of its own and referenced notification handlers when that is itself a concrete notification, wherever it
  is declared.

A typed `Publish` overload is generated for every known type, also for one that has neither handlers nor notification behaviors (it
completes immediately). A known type declared in another assembly gets its notification behaviors from `[Behavior]` on the type, the
`[assembly: Behavior]`s of its own assembly and the host's globals.

**Zero handlers.** For a notification type the host knows, the publish pipeline (its notification behaviors) still runs when there are no
handlers, so logging and outbox behaviors see every publish. `Publish` completes immediately only when the type has neither handlers nor
notification behaviors, or when the runtime type is unknown to the host. A notification whose runtime type is unknown runs nothing, even
when it derives from a known type with handlers: the typed overload of a type that is not sealed checks the runtime type and redispatches,
as typed `Send` does (see Mediator).

**Polymorphic handlers.** A handler whose parameter is a base class or interface (`Handle(IDomainEvent e)`), or `INotification` itself
(a catch-all), receives every known concrete notification that converts to that type. The host expands each concrete notification's
handler list at compile time. A struct notification delivered to a handler typed as an interface or `INotification` is boxed **once per
`Publish`**, and that one box is reused for every such handler (Info KRX037). Making that case an error instead would narrow polymorphic
delivery for struct notifications, so the box is a documented exception in the Performance contract.

**Handler order.** `[HandlerOrder(int)]` on the handler method (default 0), ascending; ties by ordinal fully qualified handler class name
(a static container's, not its `Invoker`'s; open-questions OQ-100).
Exact-type and polymorphic handlers share one ordering.

**Publish strategy.** Sequential by default: handlers are awaited one after another in order. A notification opts into concurrent
execution with `[PublishStrategy(PublishStrategy.Parallel)]`:

- Each handler is started in handler order on the calling thread without awaiting it (no `Task.Run`). A synchronous throw while
  starting a handler is caught and recorded, and the remaining handlers still start.
- Only the `ValueTask`s that have not completed are collected. If none are pending, parallel publish allocates nothing.
- Otherwise Keryx allocates one array plus one `AsTask()` per pending `ValueTask`, and awaits `Task.WhenAll`.
- Failures, synchronous and asynchronous, are combined into the `AggregateException` in handler order.

Every await in generated publish code (the sequential strategy's slow path after the first handler that did not complete
synchronously, and the parallel strategy's `Task.WhenAll`) uses `ConfigureAwait(false)`: after a handler yields, the next handlers of a
sequential publish may run on a thread-pool thread. Handlers and behaviors await however they choose, and the caller's own
`await Publish(...)` still resumes on its context.

The publish strategy is generated per notification type and calls each handler's invoker directly. It is a method of the type's
pipeline context when the publish resolves something (a handler whose invoker is not static, or a service a behavior injects); otherwise
it is a static method of `private static class __NotificationN` and the publish reads no context (decided 2026-11-27, open-questions-v1
OQ-70; see Generated pipeline shape). Either way it behaves the same: handler order, failures and cancellation as below.

**Failures.** Every handler runs, whatever the others do. If any handler fails, `Publish` throws one `AggregateException` containing every
failure, in handler order. This holds even when exactly one handler fails: callers always see the same exception shape. The exception
list is allocated only when a failure happens. A notification behavior wraps the whole publish, so an exception it throws (or lets
through from `next`, which is already the `AggregateException`) propagates as it is, not wrapped again; a synchronous throw from the
outermost notification behavior throws from `Publish` itself, like a request behavior's from `Send`.

**Cancellation.** Cancelling the publish token does not skip handlers. Every handler is still invoked, with the (possibly cancelled)
token, so each can observe it. An `OperationCanceledException` thrown by a handler is collected like any other failure into the
`AggregateException`.

**Behaviors.**

- A `[NotificationBehavior]` wraps the whole `Publish` call, including all handlers and the strategy, once per publish (also with zero
  handlers). The last link of the publish pipeline runs the handlers under the publish strategy. Attached with `[Behavior]` on the
  notification type, per assembly (`[assembly: Behavior]` in the notification type's assembly) or globally.
- It uses the non-generic `INext` and returns plain `ValueTask`, as a request behavior method for requests with no response does; the
  message constraint (`INotification` or `IRequest`) tells the two apart.
- It uses phases, order, constraints and exclusion exactly like request behaviors.
- `TNotification` is always the **concrete published type**. Constraints are checked against it.
- Handlers in a publish are called directly, without per-handler pipelines, under either strategy. There is no per-handler behavior:
  `[Behavior]` on a notification handler method has no effect and is KRX042. A handler that needs a per-handler concern, such as a
  retry, does it itself.

```csharp
public enum PublishStrategy { Sequential, Parallel }

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct)]
public sealed class PublishStrategyAttribute(PublishStrategy strategy) : Attribute { public PublishStrategy Strategy { get; } = strategy; }

[AttributeUsage(AttributeTargets.Method)]
public sealed class HandlerOrderAttribute(int order) : Attribute { public int Order { get; } = order; }
```

## Generated host

### Opting in

A project is a host when its `KeryxHost` MSBuild property is `true`. The package's `build/Keryx.targets` sets it when the project leaves it
empty, to `true` only where a host can run (OQ-61, OQ-62):

- the project is an executable (`OutputType` `Exe` or `WinExe`), a test project (`IsTestProject` is `true`) or an Android app
  (`AndroidApplication` is `true`: the .NET for Android SDK turns an app's `OutputType` `Exe` into `Library` and sets
  `AndroidApplication`, which is why Dovetail checks it too), **and**
- it targets .NET 10 or later (`TargetFrameworkIdentifier` is `.NETCoreApp` and `TargetFrameworkVersion` is 10.0 or newer), the
  framework a host needs (KRX031).

Everything else is `false`: class libraries, a `net8.0` or .NET Framework executable or test project (each inner build of a
multi-targeting project on its own, so a `net8.0;net10.0` test project is a host in its `net10.0` build only), and the outer build of a
multi-targeting project, which has no target framework. A value the project or its `Directory.Build.props` sets wins, so KRX031 is
reported only for a project that sets `KeryxHost` to `true` itself below `net10.0`:

```xml
<!-- A class library that is a host (the benchmark subjects' Keryx host does this). An executable or test project that references
     Keryx but is not a host sets it to false. -->
<PropertyGroup>
    <KeryxHost>true</KeryxHost>
</PropertyGroup>
```

Every input is known where the default is computed. NuGet imports a package's targets from `nuget.g.targets`, which
`Microsoft.Common.CurrentVersion.targets` imports after the project body (`OutputType`, `IsTestProject`, `AndroidApplication`) and after
the .NET SDK's `Microsoft.NET.Sdk.BeforeCommon.targets`, which infers `TargetFrameworkIdentifier` and `TargetFrameworkVersion` from
`TargetFramework` and imports the workload SDKs (the Android SDK's `Microsoft.Android.Sdk.DefaultProperties.targets` sets
`AndroidApplication` and rewrites `OutputType` there). The condition checks the identifier before it compares the version, so the outer
build of a multi-targeting project (no version) is `false` without comparing an empty version. `BuildFiles/KeryxHostPropertyTests`
evaluate the package's files from `obj/*.nuget.g.props` and `.nuget.g.targets`, where restore puts them.

`build/Keryx.props` makes it compiler visible, and every generator and analyzer reads `build_property.KeryxHost`; unset (a compilation
without the package's build files, such as a hand-wired analyzer) or anything but `true` (case-insensitive) is not a host. The package
ships `buildTransitive/` files that import `build/`, so a project that gets Keryx only through another package or project, whose
analyzers flow to it, gets the same default; `buildMultiTargeting/` imports `build/` for the outer build of a multi-targeting project.

`build/Keryx.targets` also sets `KeryxInterceptCalls` to `true` when the project leaves it empty and, in a host whose
`KeryxInterceptCalls` is not `false`, appends `Keryx.Generated` to `InterceptorsNamespaces` (after the namespaces the project lists, and
not a second time), the namespace of the host's interceptors (Mediator; owner decision 61). Both are in the targets, not the props:
`KeryxHost` is only known there, and a `KeryxInterceptCalls` or `InterceptorsNamespaces` the project body or its `Directory.Build.props`
sets must come first; the Csc task reads `InterceptorsNamespaces` when `CoreCompile` runs, after evaluation. `build/Keryx.props` makes
`KeryxInterceptCalls` compiler visible, and the host generator emits interceptors unless `build_property.KeryxInterceptCalls` is `false`
(case-insensitive; unset counts as `true`). `BuildFiles/KeryxHostPropertyTests` cover the default, the project's value, the namespace in
a host and not in a project that is not one, after the project's own namespaces, through `build/` and `buildTransitive/`:

```xml
<!-- A host whose ISender/IPublisher/IMediator calls stay generic. -->
<PropertyGroup>
    <KeryxInterceptCalls>false</KeryxInterceptCalls>
</PropertyGroup>
```

A host must target `net10.0` or newer (KRX031). Generated host types are `internal`, in the host's root namespace (read from the
`RootNamespace` MSBuild property through `CompilerVisibleProperty`, falling back to the assembly name). Both are sanitised into a valid
namespace (a valid one is unchanged): characters that are not valid in an identifier become `_`, a segment that starts with a digit gets
a `_` prefix, an empty segment becomes `_` (`My..App` → `My._.App`), and a segment that is a C# keyword is escaped with `@`
(`Contoso.@namespace`). Several hosts in one solution, including a test project that references the app host, do not collide. An
explicit namespace property (for example `KeryxHostNamespace`) can be added later if needed.

In a host that targets an older framework the host generator emits nothing and reports KRX031 (KRX030 for referenced requests is still
reported), so the user sees KRX031 instead of compiler errors in generated files. The handler generator is unaffected.

### Mediator

```csharp
internal sealed partial class KeryxMediator : IMediator
{
    public KeryxMediator(IServiceProvider serviceProvider);

    // ISender / IPublisher members, plus typed overloads per request and notification:
    public ValueTask<Guid> Send(CreateOrder.Command request, CancellationToken cancellationToken = default);
    public ValueTask Send(DeleteOrder.Command request, CancellationToken cancellationToken = default);         // IRequest
    public IAsyncEnumerable<Order> Stream(ListOrders.Query request, CancellationToken cancellationToken = default);
    public ValueTask Publish(OrderCreated notification, CancellationToken cancellationToken = default);
}
```

- **Lifetime: transient, over a scoped state** (owner decision 46, 2026-11-28, which reverses decision 35's one instance per scope). The
  mediator holds two references: the provider that resolved it and, from its first call that needs a pipeline context, the scope state
  (`KeryxMediator.__KeryxScopeState`, registered scoped), which it resolves from that provider once (`__ResolveState()`, then
  `Volatile.Write` into its `__state` field). The state holds one lazily created pipeline context per pipeline that resolves something
  (its handler's services or a handler it constructs, the same for the handlers of a notification type whose invokers are not static,
  or the injected services of its behaviors), one
  `object?` field each; any other pipeline has no context and no field (Generated pipeline shape, OQ-65, OQ-70), and a host without any
  context has no state. Every mediator resolved in a scope shares the scope's state and so its contexts: mediator identity is per
  resolve, contexts are per scope and pipeline. After the first call in a scope, nothing is resolved or allocated per call; a mediator
  resolved later in the same scope resolves the state once more (the container returns the same scoped instance). A scope that uses no
  context allocates the 32 B mediator and nothing else for Keryx. Singletons and hosted services that need the mediator create a scope
  with `IServiceScopeFactory`; a singleton that captures one gets a mediator over the root provider (DI registration). A handler's and a
  behavior method's transient dependencies behave as scoped, because the pipeline context resolves them once per scope and pipeline and
  holds them (or the referenced handler it constructed with them): one instance for every behavior method and handler of the pipeline
  that injects the service (owner decision 43).
- **Concurrent first use.** One scope can use its mediators concurrently (parallel publish, handlers that send in parallel, user
  `Task.WhenAll` over `Send`, several mediator instances of the scope). A pipeline reads its context through an inlined accessor,
  `__GetPipeline17()`: `var state = Volatile.Read(ref __state) ?? __ResolveState();` then
  `Unsafe.As<__Pipeline17?>(Volatile.Read(ref state.__pipeline17)) ?? __CreatePipeline17(state)`, where the non-inlined
  `__CreatePipeline17(state)` is `Unsafe.As<__Pipeline17>(Interlocked.CompareExchange(ref state.__pipeline17, new __Pipeline17(__serviceProvider), null) ?? state.__pipeline17)`,
  so every caller in the scope, through any of its mediators, uses the same context; this is allocation-free after warm-up. The state's
  fields are `object` because the state is `internal` (`AddKeryx()` names it) and the context classes are private; `Unsafe.As` is safe
  because a field only ever holds its own context. Two callers of one mediator that both resolve the state store the same scoped instance.
  A losing race may construct, and discard, one extra context, so transient dependencies can be created more than once under concurrent
  first use, and so can an instance handler, whose constructor should therefore only assign (owner decision 81); a discarded disposable
  instance handler is disposed with the scope (open-questions OQ-95). Concurrency tests cover one pipeline raced through several mediators and several pipelines first used at once in one scope.
  The state's size grows by 8 B per pipeline with a context, in every scope that uses one, at every host size: size-bounded layouts
  (write-once slots and an overflow, owner decision 47; above `DispatchThreshold` pipelines with a context, a read of slot 0 only or
  pages of 16 fields allocated on first use, owner decision 49) measured slower on the long-lived scope and were not adopted
  (Alternatives considered; open-questions-v1 OQ-78).
- **Typed overloads** skip type dispatch. They exist only on the internal host mediator, so they are a host-only optimization; libraries
  call through `IMediator`/`ISender`/`IPublisher`.
- Every request and stream request type is sealed (KRX024), so their typed overloads call the pipeline directly, without a runtime
  type check. A typed overload for a notification class that is not sealed checks the runtime type first: it compares
  `notification.GetType()` with its own type (a method-table compare, no allocation) and, when they differ, goes through the generic
  entry point, which dispatches on the exact runtime type. So a base-typed variable that holds a derived notification reaches the
  derived type's pipeline. Sealed classes and structs skip the check. A request or stream request type that is not sealed (a project
  suppressed KRX024) is never composed: a referenced one is KRX038 in the host, the host's own one is KRX024 there, and neither gets a
  typed overload or a dispatch section, so sending one throws `KeryxHandlerNotFoundException` and no generated path depends on a request
  type that is not sealed (owner decision 18, open-questions-v1 OQ-68).
- A typed overload for an `IRequest` returns `ValueTask`, exactly as the pipeline produces it. There is no adapter.
- **Interceptors** (owner decision 61, 2026-11-29). A typed overload binds only where the receiver's static type is `KeryxMediator`;
  code written against `IMediator`, `ISender` or `IPublisher` binds the generic methods. So the host generator intercepts, in the host's
  own source, every call of `ISender.Send<TResponse>`, `ISender.Stream<TItem>` and `IPublisher.Publish<TNotification>` whose receiver's
  static type is `ISender`, `IPublisher` or `IMediator` and whose message argument's static type, before its conversion to the parameter
  type, has a typed overload: a composed request or stream request type (all sealed) or a notification type the host knows. Not
  intercepted: a receiver typed as `KeryxMediator` (it binds the typed overload already) or as anything else; an argument typed as
  `IRequest<T>`, `IStreamRequest<T>`, a request base or `INotification`, or cast to one; an argument that reaches the parameter through a
  user-defined conversion (`Publish<NoteB>(noteA)` with an implicit conversion from `NoteA`: the object passed is the conversion's
  result, so the argument's type proves nothing about it; only identity, implicit reference and boxing conversions are looked through); a
  request type the host does not compose; a call whose type argument the generated file cannot name (a type parameter, a file-local or
  inaccessible type, such as a private nested interface); a call in an expression tree, a lambda converted to one or the lambdas a query
  expression over `IQueryable` makes, whose shape would change (read from the operation tree, so both count). Libraries' call sites are
  compiled in the library and stay generic. The call candidates check the syntax tree's parse options for the namespace before any
  semantic work, so a project without it (a library, a host that opted out) pays nothing per call, and the interceptors depend on the
  host's typed overloads only (a projection of the composed host), so an edit that only moves locations in the host model leaves them
  cached. A file name in an interceptor's location comment has its line-ending characters (control characters, U+2028, U+2029) replaced
  with `?`, so a file name cannot end the comment.
  Each interceptor is non-generic, with the constructed signature of the method it replaces and the method's interface as its `this`
  parameter (`ValueTask<Guid> Send0(this ISender sender, IRequest<Guid> request, CancellationToken cancellationToken)`, `IPublisher` for
  `Publish`), one per (method, type argument, argument type), carrying the `[InterceptsLocation(version, data)]` of every call it replaces
  (`SemanticModel.GetInterceptableLocation`, the versioned form). They are in a `file static class KeryxInterceptors` in the fixed
  namespace `Keryx.Generated`, in `KeryxInterceptors.Keryx.g.cs`, with a generated `file` `InterceptsLocationAttribute` and nullable
  warnings off (a call in an oblivious context has an oblivious type argument). When the receiver `is KeryxMediator`, the interceptor
  calls the typed overload with the argument as its own type: `Unsafe.As<X>(request)` for a class (the argument's static type proves it,
  and a request type is sealed, so it is the exact type), an unbox for a struct (boxed by the call's conversion to the interface). Any
  other receiver (a test double, a decorator, another host's mediator) gets the original interface call, with the same arguments and
  type argument, made by a non-inlined `file` helper next to the interceptor (`__Send0Fallback(sender, request, cancellationToken)`),
  while the interceptor itself is `[MethodImpl(MethodImplOptions.AggressiveInlining)]`: without the generic virtual call in its body, its
  fast path inlined into the caller saves no callee-saved registers, and ILC also inlines it in a plain NativeAOT publish, which
  tail-called it before (owner decision 65, OQ-91).
  Nothing observable changes: the typed overloads check for `null` as generic dispatch does (the same `ArgumentNullException`, parameter
  and message), a typed overload of a notification class that is not sealed dispatches on the runtime type, a `null` receiver is the
  interface call's `NullReferenceException`, and analyzers see the call as written (KRX021 still reports a struct request's box, which
  the call still makes). `KeryxInterceptCalls` set to `false` turns interception off (Opting in). The generator also emits none when the
  parse options' `InterceptorsNamespaces` feature lists neither `Keryx.Generated` nor a parent of it (the older
  `InterceptorsPreviewNamespaces` alone does not count: the compiler reports CS9137 with only that one), so a project that replaces the
  property after the package's targets gets no interceptors instead of CS9137. Under the JIT an intercepted `Send` measured 0.31 and
  0.32 ns against the typed overload's 0.00 and generic `Send`'s 2.45 and 2.48 ns; under NativeAOT 1.49 and 1.51 ns against 0.51 and 2.62
  to 2.68 ns: inlined, but with the result built on the stack by mixed-width stores and one 16-byte load. That remaining gap is
  accepted as a matter of ILC's code generation, with no generator change (Benchmarks; open-questions-v1 OQ-91 and OQ-92, decided).

### Generic entry points

- `Send(IRequest)` dispatches the requests with no response as `Send<TResponse>` dispatches the others (below), over its own set of
  types (`__NoResponseRequestIndex` and `__noResponseRequestTypes` above the threshold). A pipeline of such a request returns `ValueTask`,
  which is what `Send(IRequest)` returns, so nothing is reinterpreted: the section of a class request calls its pipeline method directly
  (`case global::Sample.Delete r: return __Send3(r, cancellationToken);`), and only a struct request has an arm, which unboxes it
  outside the dispatching method. A request type is in exactly one of the two switches, so a request with no response sent as
  `IRequest<TResponse>` does not compile, and one the host does not know throws `KeryxHandlerNotFoundException` from either.
- `Send<TResponse>(IRequest<TResponse>)` starts with `if (request is null) { throw __RequestIsNull(); }`, where the non-inlined
  `__RequestIsNull()` returns `new ArgumentNullException("request")`, the exception `ArgumentNullException.ThrowIfNull(request)` throws
  (owner decision 58, open-questions-v1 OQ-88): in a `Send` with 1,000 request types neither the JIT nor ILC inlined the call of
  `ThrowIfNull` (up to 100 they did, to the same check), and under the JIT that call measured about 3 ns per `Send` at 1,000 types. The
  exception is made in a helper, not with a `new` in `Send`, whose cold throw block made the JIT save and restore a register on every
  call. `Stream<TItem>` starts the same way. Then a switch statement with a type pattern per request
  type, each section returning its arm,
  `switch (request) { case global::Sample.Ping r: return __Dispatch0<TResponse>(r, cancellationToken); ... default: throw __HandlerNotFound(request.GetType()); }`.
  Every request type is sealed (KRX024), so the pattern matches the exact type only, and the JIT compiles the type test of a sealed class
  to one method-table compare (for a struct, the compare of the boxed object's method table). With more than 32 request
  types, it looks the exact runtime type up in a `FrozenDictionary<Type, int>` and switches on the index,
  `var requestType = request.GetType(); switch (__RequestIndex(requestType)) { case 0: return __Dispatch0<TResponse>(Unsafe.As<global::Sample.Ping>(request), cancellationToken); ... default: throw __HandlerNotFound(requestType); }`,
  which compiles to a jump table. A switch statement with one `return` per section, never a switch expression (owner decision 16,
  2026-11-26, open-questions-v1 OQ-67): C# lowers a switch expression to one result local that every arm stores and a single return, and the
  JIT then neither tail-calls the arms nor avoids zeroing that result in the prolog, which measured slower; the statement keeps every
  arm's tail call. A request type that is not sealed (KRX024 suppressed) is never composed (KRX038, OQ-68), so every section is a bare
  type pattern and no exact-type guard remains. The threshold
  comes from the Phase 3 benchmark (open-questions-v1 OQ-15): the lookup costs a flat 4.5 ns, the chain about 0.13 ns per compare, and at
  32 types the chain's worst case is 0.6 ns slower than the lookup and its average 1.5 ns faster.
- Each arm is its own non-inlined `__Dispatch{n}<TResponse>(X request, CancellationToken)` method that takes a class request as its
  exact type and holds the `Unsafe.As` of the response below (called with an explicit `<TResponse>`, which a parameter of type `X` cannot
  infer), and the lookup is a non-inlined
  `__RequestIndex(Type)` that returns -1 for an unknown type, so the generic `Send` holds no address-taken locals. Arms written inline
  in `Send` made the Tier 1 code zero a frame with one `ValueTask` per arm in the prolog of every call and kept it from tail-calling the
  arms (about 45 ns per call under Dynamic PGO, for every request count). The arm costs a call between `Send` and the handler: in the
  dispatch-scaling benchmarks a hand-written dispatch with one more non-inlined hop per arm measured about 8 ns per call more at 20 types
  and 10 to 12 ns more at 1,000, under the JIT and NativeAOT alike (owner decision 58, open-questions-v1 OQ-88). The JIT inlines a small
  handler into its arm, so there the arm is the only hop, as a hand-written dispatch's handler call is. ILC does not inline a handler
  whose body calls another method, even an empty one: the benchmark handlers' verification probe call was enough, and while the
  benchmark builds kept it the generic `Send` made one call more than a hand-written dispatch under NativeAOT. Since the builds drop the
  call (owner decision 62, OQ-89) ILC inlines those handlers into their arms too. A handler that is not inlined (an `async` one, or one
  that does real work) pays the arm's call under both runtimes. Inline sections that reinterpret the core's result with `Unsafe.BitCast`
  (no address-taken local) were measured and rejected on both runtimes' numbers: under NativeAOT ILC builds each inlined core's result
  in a stack frame of `Send` that it zeroes on every call, and they measured slower than the arms there and, in a host whose pipelines
  have behaviors and asynchronous handlers, under the JIT too, so the arms are the one shape for both (Alternatives considered;
  open-questions-v1 OQ-90).
- The arm result `ValueTask<X>` is reinterpreted as `ValueTask<TResponse>` with
  `Unsafe.As<ValueTask<X>, ValueTask<TResponse>>(ref vt)`. This is safe because `IRequest<>` is invariant and a request implements
  exactly one closing (KRX011). Never `(ValueTask<TResponse>)(object)vt`, which boxes.
- Below the threshold the type pattern gives the arm a class request as its exact type; above it, the section reinterprets it with
  `Unsafe.As<X>(request)` at the call of the arm. A struct request's section has no designation (`case global::S:`), and its arm,
  `__Dispatch{n}<TResponse>(IRequest<TResponse> request, CancellationToken)`, unboxes the request itself, on both sides of the threshold:
  a pattern variable would unbox the struct into a local of `Send`, which the JIT zeroes in the prolog of every call when the struct holds
  references and whose copy (a struct larger than two registers is passed by reference to a copy) keeps that arm from being a tail call.
- `Stream<TItem>` uses the same dispatch, with the arm inline (`return Unsafe.As<IAsyncEnumerable<TItem>>(__Stream0(r, cancellationToken));`):
  the result is a reference type and needs only a reference cast. A struct stream request's section has no designation either, and the
  arm unboxes `request` as its argument (`__Stream0((global::S)(object)request, cancellationToken)`).
- `Publish<TNotification>`: when `typeof(TNotification).IsValueType`, generated arms compare `typeof(TNotification) == typeof(X)` (folded
  by the JIT, because value-type instantiations are not shared) and convert with `Unsafe.As<TNotification, X>(ref notification)`, so a
  struct notification is never boxed by dispatch
  (`switch (typeof(TNotification)) { case var _ when typeof(TNotification) == typeof(X): return ...; default: return default; }`). Only
  for a reference-type `TNotification` does dispatch call `notification.GetType()`: notification types need not be sealed (a handler of
  a base type receives the derived types the host knows, and a derived type the host does not know runs nothing), so a type pattern,
  which a derived type also matches, would send an unknown derived notification to its base type's pipeline. `Publish` therefore keeps
  exact-type guards, `switch (notificationType) { case var _ when notificationType == typeof(X): return ...; default: return default; }`
  (a method-table compare each), and above the threshold the same index switch as `Send`, ending `default: return default;`. It starts
  with `if (notification is null) { throw new ArgumentNullException(nameof(notification)); }`, not `ThrowIfNull(object)`, which would
  box a struct notification. Unlike `Send`'s, this throw needs no helper: the method saves the same registers either way, because the
  notification and the token survive `GetType()`'s helper call, and with a helper only the throw block changed, under the JIT and ILC
  alike (decision 64, open-questions-v1 OQ-88).
- Above the threshold (for `Publish`, with a reference-type `TNotification`) the lookup is by exact type as well: a type derived from a
  dispatched type, with no handler of its own, is not in the table, so it takes the default arm (nothing to run for a notification;
  for a request or a stream request, only an unknown type or one the host does not compose, because a composed one is sealed) and never
  reaches the base type's handler. Tests cover both sides of the threshold for
  `Send`, `Stream` and `Publish<TNotification>`, in the generated syntax, in the compiled IL (a `switch` opcode above the threshold, none
  at or below it) and at run time (decided 2026-11-26).
- A `null` argument throws `ArgumentNullException`. An unknown request type throws `KeryxHandlerNotFoundException` naming the type, with
  a hint to reference the handler's assembly from the host. Both throw synchronously, before any behavior runs; behaviors never observe
  them.

### DI registration

```csharp
internal static class KeryxServiceCollectionExtensions
{
    public static IServiceCollection AddKeryx(this IServiceCollection services);
}
```

`AddKeryx()` uses `TryAdd*`, so a second call does nothing. It registers, all with generated factory lambdas:

- `KeryxMediator`, `IMediator`, `ISender` and `IPublisher`, each a transient factory, `sp => new KeryxMediator(sp)` (owner decision 46;
  before it, decision 35's scoped `KeryxMediator` with transient forwarders, open-questions-v1 OQ-74): every resolve creates a mediator over
  the provider that resolves it, and the mediators of one scope share that scope's state. Microsoft's container tracks a transient
  result only when it is disposable, and `KeryxMediator` is not, so resolving a mediator adds no entry to the scope's resolved services
  (whose storage grows when the count crosses a capacity boundary), whichever service type and however many times;
- `KeryxMediator.__KeryxScopeState`, scoped, when a pipeline has a context (Mediator): the scope's one Keryx entry, resolved by a
  mediator's first call that needs a context, and not disposable either;
- `KeryxMediator.__KeryxHandlerDisposer`, transient, only in a host that composes a disposable instance handler class (owner decision 79;
  Instance handler classes, Disposal; open-questions OQ-95): disposable, so the container tracks each one a context resolves for a
  disposable handler it builds and disposes it, and with it the handler, when the scope ends, before the services the handler was given.
  A scope that builds no disposable handler resolves none, so Microsoft's container adds nothing to its disposables.

**Handler classes are not registered** (owner decision 42, 2026-11-28; before it, every handler class with injected parameters was
registered scoped and the contexts resolved it). A pipeline context resolves what a handler injects itself: for the host's own static
handler it holds the services and calls the handler's static entry (owner decision 44), so no handler object exists; for a referenced handler
it constructs one, `new H(<resolutions>)`, with the creation expression and resolution rules the registration's factory had (the
generated public constructor; no manifest or `FormatVersion` change). Accepted consequences: the mediator's handler is not a DI instance
(resolving a handler class from the container fails unless the application registers it); a polymorphic notification handler that
several publish pipelines run gets one instance (or one set of services) per context; and a registration of a handler class, before or
after `AddKeryx()`, no longer affects the mediator. To change what a handler does, register other implementations of the services it
injects (Hosts, `ExcludeHandler`). A scope that uses a context no longer adds an entry per handler class to the container's resolved
services, and constructs no own handler: per scope in the benchmark host, a request with behaviors allocates 384 B less and a publish to
five handlers 480 B less (open-questions-v1, "Handlers are not registered").

**Instance handler classes are not registered either** (owner decision 73): the context constructs one per scope and pipeline with
`new` over its resolutions, as it constructs a referenced handler (Instance handler classes). Registering a handler class in DI, so the
container owns its lifetime and disposal and a test can replace it, is a documented follow-up, not part of this design (open-questions
OQ-93).

A mediator resolved from the root provider resolves the state there. With `ValidateScopes` that throws `InvalidOperationException`
("Cannot resolve scoped service '…KeryxMediator+__KeryxScopeState' from root provider") at the mediator's first call that needs a
pipeline context; a call through a pipeline without a context runs. So a singleton that depends on `KeryxMediator`, `IMediator`, `ISender`
or `IPublisher` passes `ValidateOnBuild` and is resolved, and fails at its first context use. MediatR, whose `IMediator` is transient by
default, has the same kind of trade-off. Without scope validation such a singleton uses the root provider's state and contexts, as a
root-resolved mediator always did. The trade-off is accepted, as MediatR accepts it, and documented here and in the README (Hosts); the
host generator does not warn about such a singleton (owner decision 38, open-questions-v1 OQ-76, both changed in shape by decision 46), and
`HostRuntimeTests.A_Singleton_Taking_A_Mediator_Fails_At_Its_First_Pipeline_Context` pins it.

Behaviors are not registered: they are static, and the pipeline contexts resolve their injected services.

## Cross-assembly discovery

### Manifest

Each assembly that runs the generator carries its manifest **in compiled metadata**, so it works for project references and for NuGet
packages built elsewhere:

- `[assembly: KeryxManifest(FormatVersion = 2)]`.
- On every generated handler partial whose signature is public (the class itself is public or, outside a host, internal), one
  type-level attribute; for a static container whose handler injects services, on its generated `Invoker` instead (owner decision 70),
  the class a host constructs:

```csharp
namespace Keryx.Internal;

public enum HandlerKind { Request, Stream, Notification }

[AttributeUsage(AttributeTargets.Class), EditorBrowsable(EditorBrowsableState.Never)]
public sealed class KeryxHandlerAttribute(Type targetType, HandlerKind kind) : Attribute
{
    public Type TargetType { get; } = targetType;     // request, stream request, or notification parameter type (may be a base/interface)
    public HandlerKind Kind { get; } = kind;
    public Type[] Behaviors { get; init; } = [];        // attached behavior classes, in declared order; none for notification handlers
    public int Order { get; init; }                    // [HandlerOrder] for notification handlers
    public bool StaticInvoker { get; init; }
}

[AttributeUsage(AttributeTargets.Assembly), EditorBrowsable(EditorBrowsableState.Never)]
public sealed class KeryxManifestAttribute : Attribute
{
    public int FormatVersion { get; init; }
}
```

- Global behaviors need no extra attribute: the kind attributes, `[GlobalBehavior]`, `[BehaviorOrder]` and `[RunsAfter]`/`[RunsBefore]`
  are already on the public behavior class and its public behavior methods. Notification behaviors attached to a notification type are
  on the public notification type. Assembly-level `[Behavior]` attributes are read from the assembly.
- Response type, handler constructor parameters, behavior methods' injected parameters and keyed-service keys are derived from the public
  request, handler and behavior types; they are not duplicated in the attribute.
- Host-internal handlers are not described by a manifest.

Private `Handle` methods and their attributes are not visible across assemblies (Roslyn imports public metadata only, and reference
assemblies strip private members). That is why the generator copies everything the host needs onto the public partial.

**Static containers and instance handlers need no manifest change** (owner decisions 69 to 81). A static container's `Invoker` and an
instance handler class have the public surface a host already composes for a referenced handler: `[KeryxHandler]` without
`StaticInvoker`, exactly one public constructor whose parameters carry `[FromKeyedServices]` and defaults, and a public instance
`InvokeAsync(request, cancellationToken)`. No attribute, attribute property or `FormatVersion` is added. (Manifest format 2 replaces
this paragraph: the generated members are internal, the entry lists the constructor and `Instance`; Internal handler classes, above.
What follows is how a host reads a format 1 manifest.) A host classifies a referenced
handler class in this order (open-questions OQ-99): `StaticInvoker = true` is a static invoker; otherwise Keryx's `[GeneratedCode]` on
its public constructor or on the class (an `Invoker`), which reference assemblies keep, makes it a constructed static handler;
otherwise it is an instance handler class, whose constructor the user wrote. Only the last is treated as an instance handler: built
lazily in a publish context, shared when its constructor has no parameters and it is not disposable, disposed when disposable. A
disposable class in the first two groups is still KRX034, as today.

### How the host reads it

- The host's **own** handlers come from its syntax pipeline (`ForAttributeWithMetadataName` and syntax providers). A generator never sees
  its own output, so the host does not read its own manifest.
- The host's own notification types also come from the syntax pipeline (for polymorphic expansion), not from the scan. Its own request
  types are KRX001's (the analyzer), so the host does not collect them.
- **Referenced** assemblies are read with `Specular.Scanning.Sources`, through **one**
  `context.Scan<KeryxReferenceModel>("Keryx", requests, transform)` call. `requests` is an `IncrementalValuesProvider<ScanRequest>` holding
  three requests in a fixed order (built from one `CompilationProvider.Select` followed by `SelectMany`). Each request is pruned to the
  assemblies that reference Keryx (`DependenciesFromAssemblyOf(<Keryx marker type>)`) and excludes the host itself
  (`NotFromAssembly(compilation.Assembly)`); `Keryx.dll` declares no handlers or requests, so it is not scanned:
    1. types `WithAttribute(KeryxHandlerAttribute)`: handler classes;
    2. global behaviors: behavior classes that carry `[GlobalBehavior]` on the class or on a behavior method;
    3. non-abstract types `AssignableTo` `IRequest<>`, `IStreamRequest<>` or `INotification`: every referenced request and notification
       type, used for KRX030 (referenced request types) and for polymorphic notification expansion.
- Inside the transform, results are read by position (`scan.Results[0..2]`). The transform reads attribute arguments and each referenced
  assembly's attributes (`KeryxManifest`, assembly-level `Behavior`), projects them into equatable records, and stores the
  projection per assembly in Specular's **ScanCache** (keyed by MVID) using a source-generated `JsonSerializerContext`. The cache's data
  version is a generator constant, `ProjectionDataVersion`, bumped whenever the projected record, its derivation or its JSON contract
  changes. The referenced assembly's `FormatVersion` is stored as a field inside the projection, so KRX032 works on cache hits. Later
  builds and IDE edits reuse the projection while the reference is unchanged.
- The projection names types by assembly and metadata name: handler classes with their `[KeryxHandler]` arguments (and, for a static
  container's generated `Invoker`, the container, which `ExcludeHandler`, KRX009 and the handler order name; OQ-100), global behaviors,
  request and notification types, the assembly's `[assembly: Behavior]`s and the manifest's format version. Whether a referenced
  assembly is a host is not visible in its metadata (a host is an MSBuild property) and the host does not need it. An assembly whose manifest has a newer format version (KRX032) or that references Keryx without a manifest (KRX033) contributes
  nothing: no handlers, behaviors, request types or notification types, so its request types get no KRX030 and its notification types
  are unknown to the host.
- **One composition step** combines the host's settings, its own handler entries and notification types from the syntax pipeline, and
  the projections with the compilation. It resolves the names, closes and matches behaviors, expands polymorphic handlers, and composes
  every pipeline, own and referenced, into one equatable `HostModel`. Composing needs symbols, and the host's own handlers need the
  references' global behaviors and notification types, which a syntax transform cannot see. The step is fed by the compilation, so it
  runs on every compilation; the source output stays cached while the model is unchanged. The syntax pipeline's handler step carries only
  what identifies a handler (the request it handles, its class's metadata name and its location).
- Two `Scan` calls must never share the consumer id `"Keryx"`: each writes the whole cache file.
- Only compile references count (`compilation.References`). A reference hidden from the host (`PrivateAssets`, disabled transitive
  references) hides its handlers too.
- The host merges its own handlers with the referenced manifests, applies `[assembly: ExcludeHandler(typeof(X))]` and
  `[assembly: ExcludeBehavior(typeof(X))]`, composes every pipeline from the three behavior scopes, orders it and emits dispatch.
- Every type a referenced manifest names (the handler class, `TargetType`, `Behaviors`, global behaviors, `[assembly: Behavior]` types,
  request and notification types), and every type the generated code derives from it (a referenced handler's response or item type and
  constructor parameter types, a referenced instance handler class's base classes (owner decision 80), the injected parameter types of a referenced behavior method the host calls, including behaviors from
  `[Behavior]` on a referenced notification type), must resolve and be accessible from the host; otherwise it is KRX034. The handler is
  left out of the host; when its request type resolves, the request still counts as handled, so KRX030 does not add a second error.
  Injected parameter types are checked per behavior method, that is per kind (open-questions-v1 OQ-57): KRX034 names the behavior method
  and its kind, and the class is left out of the pipelines of that kind only, staying in those of the kinds whose methods resolve. A
  global or `[assembly: Behavior]` class is resolved before the host knows which of its kinds any pipeline uses, so every behavior method
  of the kinds it applies to is checked (for a global, the kinds its `[GlobalBehavior]` makes global), whatever targets exist; KRX035
  then lists the global for the kinds that resolve. An attached behavior is checked for the kind of the handler it is attached to (a
  `[Behavior]` on a referenced notification type, for the notification kind); one that fails leaves its handler out too, so the
  handler's pipeline does not change silently. A referenced handler whose entry resolves but no longer
  describes a handler the host can compose (its `Kind` does not fit the target, for example a notification type that is no longer a
  notification in the contracts assembly the host references; a request handler cannot drift this way, since it lives in its request's
  assembly) is KRX034 with its own message, and is left out the same way.

### Host control

- Global behaviors from every referenced assembly apply automatically. The host removes any of them with `ExcludeBehavior`, and Info
  KRX035 lists every applied global and its source assembly, once per kind it makes global.
- `ExcludeHandler` removes a referenced **notification** handler (for example in a test host without the handler's infrastructure), and the
  host may handle the notification with its own handler. It removes only notification handler classes that come from references (their
  `[KeryxHandler]` entries); naming the host's own notification handler class, or any type that is not a handler class, has no effect and is
  KRX036. A referenced static container's handler is named by the container or by its generated `Invoker`, whose name the manifest carries;
  either removes it, and neither is KRX036, also when both name it (open-questions OQ-100). The exclusion is matched against the manifest's
  name of the handler class (assembly and metadata name, or the container's for an `Invoker`) before anything else of the entry is resolved,
  so an excluded handler whose types the host cannot resolve reports no KRX034, and the exclusion counts as used (no KRX036). A handler
  class the host cannot name in C#, because it is internal to its library, is excluded by that metadata name and assembly:
  `[assembly: ExcludeHandler("Orders.Payments+OnPaid", "Orders")]`. KRX036 and KRX039 cover a name as they cover a type.
- `ExcludeHandler` never names a request or stream request handler (open-questions-v1 OQ-59): naming one, referenced or the host's own, is
  error KRX039, and the handler stays in the host. Each attribute that names it gets KRX039 (a static container's handler named by both the
  container and its `Invoker` gets two; open-questions OQ-105). A request's one handler lives in its request's assembly, and a host's
  handler of a referenced request is KRX023 like anywhere else, so a host never replaces a request handler. A test changes what a request
  handler does through the services it injects: it registers other implementations of them in the service collection it builds the mediator
  from (with Microsoft's container the last registration of a service wins), so the handler's pipeline context resolves the test's. A test
  host that cannot resolve a referenced request handler's types references the assembly that declares them, as the application does. The
  handler of a received event is not tied to an assembly, so `ExcludeHandler` removes a referenced one like a notification handler's, and the
  host or another library may handle the event instead (Received events). A host that references this one leaves the same handlers of
  received events out; it repeats the exclusion of a notification handler.
- The host does not check that a request has one handler across assemblies (open-questions-v1 OQ-60). Since KRX023 a request's handler lives
  in the request's assembly, so generated manifests cannot make two assemblies handle one request and the host check (KRX005 across
  assemblies) was removed; KRX005 is the analyzer's rule within one assembly. A received event is the exception: any assembly may handle it,
  so the host checks those and reports KRX005 (Received events). If manifests Keryx did not generate name two handlers of one
  request, the host dispatches neither.
- A referenced request or stream request type with no handler in the host's composed set is KRX030, an error; the host's own request
  types are KRX001's. Each assembly handles its own requests, so KRX030 is a safety net: it catches an internal
  handler of a referenced host, or a library built with KRX001 suppressed. It has no location, so its severity is changed for the whole
  host, in a global AnalyzerConfig file (`.globalconfig`) or with `<NoWarn>`; there is no per-type relief (`ExternallyHandled` was removed on 2026-11-26, see [future-requirements.md](../future-requirements.md)).
- **A host referenced by another host** (typically a test project that references the app host): the referenced host's internal
  handlers carry no manifest, so the referencing host composes only the handlers the referenced host keeps `public`. A host that is
  referenced by another host keeps the handlers it wants composed `public`. KRX030 enforces it: the referencing host reports every
  request type declared in the referenced host that has no handler it can compose, as for any other reference. Nothing extra is reported
  in the referenced host.
- `[assembly: ExcludeHandler]` and `[assembly: ExcludeBehavior]` are read only by a host. In a
  project that is not a host they have no effect, and the analyzer reports warning KRX043 on each of them.

### Versioning

- `KeryxManifest.FormatVersion` starts at 1 and is 2 since the generated members became internal (2026-12-04): a format 2 entry
  lists the constructor the host calls (`Services`, `ServiceKeys`, `ServiceDefaults`) and `Instance`, because a host can no longer read
  them from the class. A host reads every format version up to its own (a format 1 library's public members directly) and reports
  KRX032 for a newer one, so a host on an older Keryx reports KRX032 for a format 2 library; upgrading Keryx in the host fixes it.
- Static containers and instance handler classes keep `FormatVersion` at 1 (owner decisions 69 to 81): what they put in metadata is a
  shape every Keryx host already composes, so an older host composes a newer library's `Invoker` or instance handler as a referenced
  handler, built in the context's constructor and never disposed or shared. So in an older host a referenced notification instance
  handler whose constructor throws fails the whole publish (in the context's constructor) instead of being collected as that handler's
  failure (decision 76); a request or stream handler fails its call either way. Two cases an older host does not handle report an error,
  not a silent change: it leaves out a disposable instance handler class with KRX034 ("is disposable"), and it does not check an
  instance handler's base chain, so a base it cannot resolve fails its generated code with CS0012. Upgrading Keryx in the host fixes
  both. Writing `FormatVersion = 2` would have made every newer library unreadable to older hosts for the sake of those two cases.
- Within a major version, manifest attribute shapes and the generated `InvokeAsync`/constructor signatures change only additively.
- The analyzers and `Keryx.dll` ship in one package, so they are always in lockstep within one project.
- `EnablePackageValidation` with a baseline once a stable version exists.

## Attribute reference

| Attribute                                                         | Targets                                                                             | Purpose                                                                                                                                                                                                                                                                                                                       |
| ----------------------------------------------------------------- | ----------------------------------------------------------------------------------- | ----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| `[RequestBehavior]`, `[StreamBehavior]`, `[NotificationBehavior]` | class (static behavior class)                                                       | Behavior kind: the class declares one behavior method of each kind it carries. Shape errors are KRX019.                                                                                                                                                                                                                       |
| `[Behavior(Type)]`                                                | method (request or stream handler), class/struct (notification), assembly; multiple | Attaches the named behavior class's behavior of the target's kind. Elsewhere, including on a notification handler method, it is KRX042.                                                                                                                                                                                       |
| `[GlobalBehavior]`                                                | class (behavior), method (behavior method)                                          | Applies the class's behaviors (on a method: that kind only) to every matching target in every host that references it. On a non-behavior it is KRX042.                                                                                                                                                                        |
| `[BehaviorOrder(Phase) { Order }]`                                | class (behavior), method (behavior method)                                          | Behavior position. On a method it overrides the class's for that kind.                                                                                                                                                                                                                                                        |
| `[RunsAfter(Type)]`, `[RunsBefore(Type)]`                         | class (behavior), method (behavior method); multiple                                | Relative order inside a (phase, order) bucket, naming a behavior class. On a method the list overrides the class's for that kind.                                                                                                                                                                                             |
| `[assembly: ExcludeBehavior(Type)]`                               | assembly; multiple                                                                  | Host removes a behavior class from all pipelines of every kind. Outside a host: no effect (KRX043).                                                                                                                                                                                                                           |
| `[assembly: ExcludeHandler(Type)]`, `(string, string)`            | assembly; multiple                                                                  | Host ignores a referenced handler class of a notification or a received event, named by its type or by its metadata name and assembly (for a static container's handler, the container or its `Invoker`; open-questions OQ-100). A request or stream request handler is KRX039 and stays. Outside a host: no effect (KRX043). |
| `[PublishStrategy(PublishStrategy)]`                              | class/struct (notification)                                                         | Sequential (default) or parallel publish.                                                                                                                                                                                                                                                                                     |
| `[HandlerOrder(int)]`                                             | method                                                                              | Notification handler order.                                                                                                                                                                                                                                                                                                   |
| `[KeryxHandler(...)]`, `[assembly: KeryxManifest]`                | generated only                                                                      | Manifest, in `Keryx.Internal`.                                                                                                                                                                                                                                                                                                |

The attributes not declared in an earlier section:

```csharp
[AttributeUsage(AttributeTargets.Method | AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Assembly, AllowMultiple = true)]
public sealed class BehaviorAttribute(Type behaviorType) : Attribute { public Type BehaviorType { get; } = behaviorType; }

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
public sealed class GlobalBehaviorAttribute : Attribute;

[AttributeUsage(AttributeTargets.Assembly, AllowMultiple = true)]
public sealed class ExcludeBehaviorAttribute(Type behaviorType) : Attribute { public Type BehaviorType { get; } = behaviorType; }

[AttributeUsage(AttributeTargets.Assembly, AllowMultiple = true)]
public sealed class ExcludeHandlerAttribute : Attribute
{
    public ExcludeHandlerAttribute(Type handlerType);
    public ExcludeHandlerAttribute(string handlerTypeName, string assemblyName);   // an internal class: "Orders.Payments+OnPaid", "Orders"

    public Type? HandlerType { get; }
    public string? HandlerTypeName { get; }
    public string? AssemblyName { get; }
}
```

Every public attribute is sealed. `AllowMultiple` follows the table ("multiple"); `Inherited` keeps its default (`true`) everywhere. The
generator reads attributes through Roslyn, which ignores `Inherited`, so it has no effect on Keryx itself.

## Incremental generation rules

- `IIncrementalGenerator` only. Pipeline models are value-equatable records with equatable arrays. No `Compilation`, `ISymbol`,
  `SyntaxNode` or `Location` in cached models.
- Every pipeline step has a tracking name. The incremental test runs the generator with step tracking on (the testing library's
  `WithIncrementalTracking()`), reruns it after an unrelated edit (`RerunAsync` with a new file that has no Keryx types), and asserts
  that every named step after the scan step, and every source output, reports `Cached` or `Unchanged`. It also asserts the reverse: swapping in a reference with a changed manifest produces `Modified`. Steps fed
  directly by `CompilationProvider` always run and are not asserted.
- Generated code is written as text through an indented writer, `CodeWriter` (owner decision 21, 2026-11-27, open-questions-v1 OQ-71), in
  every generator; nothing builds, parses or normalizes syntax for the output. A writer exists only inside `RegisterSourceOutput`, for one
  file: the models carry strings (types and names fully qualified with `global::`, default values and service keys as C# expressions,
  identifiers already `@`-escaped, literals already escaped), and the emitters write them as they are, building each expression as a
  string where it is used. The writer lays out the lines (four spaces per level, `\n` line endings): the header (`// <auto-generated/>`,
  `#nullable enable`, the `#pragma` for obsolete types) and a blank line; each member of a type on its own line, with a blank line between
  two members unless both are fields without attributes, its documentation comment lines and attribute lists at its depth; a block's
  statements one level deeper than its braces, with a blank line after a statement that ends with a block (`if`, `try`, `foreach`,
  `switch`) when another follows; a switch's labels one level and their statements two levels deeper; an expression-bodied member breaks
  after `=>` with the body one level deeper; a constraint clause on its own line; a constructor with more than one parameter takes one per
  line; preprocessor directives (the `#nullable` islands of OQ-58) at column 0. Type names keep the text of the models (`typeof(int?)`,
  `string?[]`, `int?[]?`, `int[,]`, `Dictionary<,>`). No warning other than the obsolete-type ones is suppressed: no link has an unread
  primary constructor parameter (OQ-65). No type declaration carries a stray `;`. Code fixes edit the user's Roslyn syntax; that is not
  emission and is unaffected.
- Generated code is deterministic (ordinal sorting everywhere, no timestamps or GUIDs), starts with `// <auto-generated/>`, enables
  nullable and uses `global::`-qualified names. `[GeneratedCode("Keryx", version)]` goes on each generated member of a user's partial type,
  and at type level only on types Keryx owns outright (see Handlers, Example). A snapshot test asserts that a user's partial declaration
  carries no `[GeneratedCode]`.
- Hint names are the fully qualified metadata name of the handler class, including containing types, sanitised (drop `global::`,
  replace `+`, `` ` `` and any character outside `[A-Za-z0-9_.]` with `_`), then 8 lowercase hex digits of the 32-bit FNV-1a hash of the
  UTF-8 bytes of the exact (ordinal) metadata name, then `.Keryx.g.cs`. Class `Create` in namespace `MyApp.Orders` gets
  `MyApp.Orders.Create.<hash>.Keryx.g.cs`; class `Create` nested in `public static partial class Orders` (`MyApp.Orders+Create`) gets
  `MyApp.Orders_Create.<hash>.Keryx.g.cs`. The sanitised prefix keeps the name readable and keeps `Orders.Create` and
  `Customers.Create` apart; the hash keeps apart names the sanitising merges (a nested `Orders.Cancel` and a top-level `Orders_Cancel`)
  and names that differ only in case, which Roslyn compares case-insensitively. Escaping alone would still collide on case. The
  manifest goes to `KeryxManifest.g.cs`, and host files use fixed names (`KeryxMediator.Keryx.g.cs`,
  `KeryxServiceCollectionExtensions.Keryx.g.cs`, `KeryxInterceptors.Keryx.g.cs`); none can collide with a handler hint name.
- No runtime reflection anywhere: no `MakeGenericType`, no `Activator`, no reflection-based DI activation.

## Performance contract

These replace the draft's "minimal allocations" and the handoff's "must not allocate beyond the handler":

- **Send, synchronous handler:** after one warm-up call in the same scope, Keryx allocates 0 bytes per call, at any behavior depth,
  provided the behaviors' own work completes synchronously. Holds for the typed overloads and, for class requests, the generic entry point,
  for value-type and reference-type responses. A struct request sent through `ISender` is boxed at the call site (KRX021); that box is not
  counted against Keryx. Behaviors are static methods, so no behavior instance is allocated, per scope or per call; the pipeline context,
  created once per scope and pipeline, holds the services its handlers and behaviors inject, each once (and a handler it constructs:
  a referenced handler or an instance handler class), and a pipeline that resolves nothing has none (open-questions-v1 OQ-65). Both new
  handler shapes keep 0 B per call (owner decisions 69 to 81): a static container's handler is today's static entry in its own host and
  today's referenced handler elsewhere, and an instance handler is built once per scope and pipeline (or once per process), never per
  call; building one per call allocated 32 B per `Send` under NativeAOT in the research micro-benchmark and was rejected.
- **Instance handlers, per scope:** an instance handler class with constructor parameters costs one object per scope and pipeline
  (24 B minimum: a 16 B header plus 8 B per field it holds), plus the context's `Handler` field, less the context fields of services only its constructor takes;
  a notification's instance handlers cost one each per publish context, and a lazily built one keeps its constructor-only services in
  context fields as well (open-questions OQ-98). Measured on the benchmark host's real-world scenarios written in each handler shape
  (Benchmarks, handler shapes; owner decisions 81 and 83; 2026-12-03, Apple M4 Max, .NET 10.0.15, two runs under each runtime, typed): a
  scope that sends `TypicalPing` through two behaviors to an instance handler allocates 24 B more than with today's static handler
  (1,136 B against 1,112 B: the 24 B handler holds the repository, whose context field it replaces) and measured the same (JIT 265 and
  266 ns against 268 and 269 ns, NativeAOT 395 and 392 ns against 385 and 392 ns); a publish per scope to one instance handler 40 B more
  (664 B against 624 B) and 5 to 8 ns more under both runtimes, to five 200 B more (1,080 B against 880 B) and 28 to 43 ns (JIT) or 26 to
  30 ns (NativeAOT) more, each handler built on first use; from the long-lived scope every synchronous shape allocates and measures the
  same (JIT 122 to 127 ns, NativeAOT 148 to 151 ns). A static container costs exactly what a static handler costs, and an `async`
  `Handle` that completes synchronously allocates nothing more in any shape and adds about 8 ns (JIT) and 10 ns (NativeAOT), its state
  machine. These replace the research micro-benchmark's estimates (24 B and 4.7 ns under the JIT, 24 B and 5.7 ns under NativeAOT, per
  scope, for one request handler with no behaviors): the bytes held, and behind two behaviors the time is within run-to-run variation.
  `HostAllocationTests` pins the host's own instance handlers' scope bytes in the benchmark host's layouts, the differences
  BenchmarkDotNet measured (3, 5 and 25 pointers: one handler object of three pointers over a static entry's scope for a request whose
  constructor-only service it holds, plus the handler field and the services a publish context keeps for building its handlers on first
  use). Building a notification's instance handlers on first use (owner decision 76) adds no allocation and, per handler, no cost outside
  run-to-run noise under the JIT and about 0.03 ns under NativeAOT; the measured pairs are under Instance handler classes, Failures. A
  parameterless non-disposable instance handler costs nothing per scope (owner decision 78). A host with a disposable
  instance handler (owner decision 79) costs nothing in a scope that builds none of them: such a scope allocates exactly what it does in
  a host without one. A scope that builds a disposable handler pays, per instance, its transient disposer (24 B on 64-bit) and, for the
  scope's first disposable service of any kind, Microsoft's container's list of the scope's disposables (88 B on 64-bit: a 32 B
  `List<object>` and its 56 B first array of four); a publish context that builds one on first use holds the scope's provider too (8 B).
  `HostAllocationTests` pins all of it (open-questions OQ-95).
- **Send, yielding handler:** Keryx-generated code allocates nothing beyond the state-machine boxes of async methods the user wrote
  (handler and behaviors). Keryx generates no async method on the send path: the pipeline of a request with no response returns its
  handler's `ValueTask` as it is (a `Task` wrapped in one), so it adds 0 bytes in steady state; a benchmark checks it (amended
  2026-12-04: until then the handler's task went through `UnitAdapter.ToUnit`, the one generated async path). A request behavior method
  Keryx generates for requests with no response is `async` exactly when the method it is written from is.
- **Stream:** with no stream behaviors, `Stream` returns the handler's enumerable as is: 0 extra allocations. With stream behaviors, per
  `Stream` call: one iterator per stream behavior (its own `async` iterator). Links are structs and add nothing. Documented exception: one
  linked `CancellationTokenSource` when the `Stream()` token and the `WithCancellation` token are both cancellable and differ. 0 per item.
  The count assumes each stream behavior calls `next` once and allocates nothing else itself; a stream behavior that calls `next` again
  also creates the inner iterators again, and what a stream behavior allocates beyond its own iterator is its own.
- **Publish:** 0 extra allocations for a sequential publish with synchronously completing handlers. Notification behaviors wrap the
  whole publish once, and handlers are called without per-handler pipelines. Parallel: 0 B when every handler completes synchronously;
  otherwise one array plus one `AsTask()` per pending `ValueTask`, plus what `Task.WhenAll` allocates.
  The exception list only on failure. Documented exception: a struct notification delivered to interface-typed handlers is boxed once per
  `Publish` (KRX037).
- Allocation tests warm up first, measure only a region that completes synchronously (`IsCompletedSuccessfully`, then `.Result`), and
  use `GC.GetAllocatedBytesForCurrentThread`. They cover value-type and reference-type responses through both entry points, class and
  struct requests (asserting the split above), and streams both with a default token on one side and with two distinct cancellable tokens
  (asserting exactly the one linked `CancellationTokenSource` in total, with a stream behavior outermost). Tests of `async` behaviors
  compile the test host with optimizations on: a Debug build compiles an `async` method's state machine to a class, allocated on every
  call even when it completes synchronously, and that allocation is the behavior's own. A test that measures what a scope costs (each
  scope created, used and disposed in the measured region) warms up until two consecutive windows of 1,000 scopes allocate the same and
  compares that window, through one helper shared by every such test, and fails with the last two windows' bytes after a cap (100
  windows); the first window of a scenario that resolves a service for the first time carries the container's one-time cost of that call
  site (open-questions-v1 OQ-80). The helper returns every window's bytes in order, and a test that compares scenarios puts the compared
  scenarios' window sequences in its failure message (open-questions-v1 OQ-85). BenchmarkDotNet `[MemoryDiagnoser]` results are the
  authoritative evidence; the thread-counter tests are regression guards.

### Phase 4 gate

Before behaviors are generated, a hand-written prototype of the struct-based pipeline is benchmarked. It passes when all of these hold:

1. 0 B allocated for a synchronous pipeline at depths 1, 3 and 8;
2. `DisassemblyDiagnoser` output shows the behavior method and `next.InvokeAsync` called directly (no generic-virtual-method lookup);
3. mean time at depth 3 within 1.25× of a hand-written nested-call baseline.

Where BenchmarkDotNet's `DisassemblyDiagnoser` does not run (it supports only Windows and Linux), a `DOTNET_JitDisasm` listing of the same
pipelines run to Tier 1 (`Keryx.Benchmarks --prototype-disasm`) is equivalent evidence for criterion 2. The benchmarks CI job re-runs the
prototype (`--filter *PipelinePrototype*`) on a Linux runner with `DisassemblyDiagnoser`.

The gate passed on all three criteria with the instance behaviors of Phases 4 to 8 (open-questions-v1 OQ-36), and criterion 1 also held for
the generated pipelines. It was re-run after the static-behavior rework, with the prototype's behaviors written as static
behavior methods, and passed on all three criteria again (OQ-36): 0 B at every depth, every behavior method and link inlined with no
generic-virtual-method lookup, and depth 3 at 0.66× the baseline. Static calls inline at least as well as the instance behaviors did.
It was re-run once more after the links moved to primary constructors and target-typed `new(pipeline, request)` (decided 2026-11-26),
with the prototype written in that spelling: the Tier 1 code of every depth is byte for byte the same, it allocates nothing, and depth 3
runs at 0.67× the baseline. Dropping the contexts of pipelines that resolve nothing (OQ-65) left the prototype as it was, because it holds a
handler and services, so every link reads or passes on its context; its Tier 1 code is unchanged.

A failed gate does **not** stop implementation (decided 2026-11-26). The measured numbers and the disassembly findings are recorded in
`docs/adr/open-questions-v1.md`, the work is committed with the struct-based pipeline as designed, and work continues. The ADR's fallback
(generator-inlined before/after hooks for simple behaviors) is **not** adopted without a decision.

## Benchmarks

`test/Keryx.Benchmarks` (BenchmarkDotNet, net10.0, `[MemoryDiagnoser]`) compares, each library in its own small class library
(`test/benchmark-subjects`):

- a hand-written direct-call baseline;
- Keryx;
- Mediator (martinothamar) 3.0.2, scoped and singleton lifetimes (and a singleton assembly with its `TaskWhenAllPublisher` for the
  real-world parallel publish);
- MediatR 15.x, pinned exactly, run without a license key (allowed for benchmarking), with the `LuckyPennySoftware.MediatR.License` log
  category filtered; no key is ever committed;
- Immediate.Handlers 4.4.0;
- ZeroAlloc.Mediator 7.0.1 (its generator, `ZeroAlloc.Mediator.Generator`, pinned to the same version).

Scenarios: `Send` through the typed overload and the generic entry point (and, at depth 0 only, Keryx's `IMediator.Send` from a call site
compiled in the Keryx host, which the host intercepts: owner decision 61, below); 0, 1, 3 and 8 behaviors; synchronous and `Task.Yield`
handlers; `Stream` of 100 items with 0 and 3 stream behaviors; `Publish` to 1, 5, 25, 50 and 100 handlers (the last three: owner decision
41, below); the generic `Send` across 20, 50 and 1,000 request types (owner decisions 54 and 68, below); and, Keryx only, the real-world
behaviors and publish-per-scope scenarios with its handlers written in each handler shape (`HandlerShapes*`, owner decisions 81 and 83,
below). Keryx also runs
`SendUnitYieldValueTask` and `SendUnitYieldTask` (an `IRequest` whose `ValueTask`/`Task` handler yields, against the same handler awaited
directly), the benchmark the Performance contract names for a request with no response (the names keep `Unit` from the first design).

Real-world `Ping` -> `Pong` scenarios (owner decision 30, 2026-11-27), for every subject where the library has an API for them:

- **Scope per request:** create a DI scope, resolve the mediator (or the library's entry point) from it, `Send(Ping)`, dispose the scope,
  all inside the measured method. It shows the first-call-per-scope cost (the pipeline context for Keryx) that the scenarios above hide.
  The plain `Ping` (a handler that returns a new `Pong`) runs both from the long-lived scope and per request.
- **Typical behaviors:** a logging behavior through Microsoft.Extensions.Logging with an in-memory provider that formats every message
  (bounded, so it does not grow across iterations), a validation behavior calling a hand-written `IValidator<TRequest>`, and a handler
  that injects a scoped repository doing a dictionary lookup; run from the long-lived scope and per request.
- **Data access:** a handler that runs a parameterized scalar query against an in-memory Microsoft.Data.Sqlite database, created and
  seeded once per benchmark process (and every container's connection opened in setup, so neither is in a measured call); SQLite's async
  methods complete synchronously.
- **Notifications** (decision 30d), 1 and 5 handlers each, and 25, 50 and 100 (owner decision 41, 2026-11-27), for every subject with a
  publish API (Immediate.Handlers has none):
    - **Publish per request scope:** create a scope, resolve the entry point, publish a `Pinged` notification, dispose the scope, inside
      the measured method; each handler looks the pong up in the scoped repository and writes a log message. A second pair adds the same
      logging behavior as a notification behavior, where the library has notification behaviors (only Keryx; Mediator, MediatR and
      ZeroAlloc.Mediator wrap requests only).
    - **Async handlers:** the same handlers, but each awaits the SQLite query (not `Task.Yield`, so the await is the query's), published
      sequentially from the long-lived scope.
    - **Parallel strategy:** the async-handler publish with each library's parallel strategy, beside the sequential one: Keryx's
      `PublishStrategy.Parallel`, Mediator's `TaskWhenAllPublisher` (a generator option, so a subject assembly of its own), MediatR's
      `TaskWhenAllPublisher` (a second container), ZeroAlloc.Mediator's `[ParallelNotification]`.

The handler bodies and behaviors are the same in every subject (the notification handlers all call one body in the common project), and
`--verify` counts their handler, behavior, validator, repository, query and log calls. How each library is set up for them is in the
real-world setup rules below (owner decision 33, open-questions-v1 OQ-72).

Setup rules, which every number depends on:

- Every library sends the same `sealed record` class requests and notifications, with the same handler bodies (ZeroAlloc.Mediator's
  ZAM003, which asks for a `readonly record struct`, is suppressed in its project).
- Lifetimes are each library's defaults, except Mediator, which runs scoped and singleton. Scoped mediators and handlers are resolved
  once, from one scope that lives for the whole benchmark; per-scope setup is not measured.
- Behaviors are pass-through and complete synchronously. Each library attaches them its own way (Keryx and Immediate.Handlers per
  handler, Mediator and MediatR as constrained open behaviors selected by marker interfaces, ZeroAlloc.Mediator with one
  `[PipelineBehavior(AppliesTo = ...)]` class per request and position).
- The baseline calls the handler directly at every depth and never models behaviors, so the ratio is the whole cost of the mediator and
  its behaviors. The Publish baseline calls the handlers in turn from a non-async method, with an `async` fallback only when a handler
  does not complete synchronously.
- "Typed" is each library's per-request entry point, "generic" its `IMediator`/`ISender` generic method. A scenario a library has no API
  for is left out and shown as n/a.
- The verification probe that every handler and behavior calls (`Probe.Hit()`, counted by `--verify`) is compiled out of the builds
  BenchmarkDotNet makes, under the JIT and NativeAOT, calls included (owner decisions 34 and 62, open-questions-v1 OQ-73 and OQ-89): the
  benchmark runner sets the MSBuild property `KeryxBenchmarksProbe=false` in its own environment before BenchmarkDotNet builds. Every other
  build of the benchmark subjects and `Keryx.Benchmarks.Common` defines `KERYX_BENCHMARKS_PROBE`
  (`test/benchmark-subjects/Directory.Build.props`), and `Probe.Hit()` and `Probe.Hit(int)` are `[Conditional]` on it, so under the property
  the compiler drops every call where it is compiled and `Probe.Enabled` is a `const` `false`: no measured handler or behavior calls the
  probe, reads a static field or branches on it (a NativeAOT build cannot fold the `static readonly` switch the way the JIT's Tier 1 does,
  and ILC does not inline a handler that calls even an empty method). `--verify`, under the JIT and in the NativeAOT publish, builds without
  the property and keeps the calls and the AppContext switch. Every comparison benchmark's `[GlobalSetup]` throws unless
  `Probe.IsCompiledOut()` is true (Common was built without the symbol) and, since each calling project decides on its own calls, unless
  no loaded benchmark subject carries the assembly metadata `KeryxBenchmarksProbe`, which `test/benchmark-subjects/Directory.Build.targets`
  gives every project compiled with the symbol, whatever defined it. So a benchmark build that still has the probe in any subject (the
  property did not reach BenchmarkDotNet's build, a project defined the symbol itself, or a toolchain such as `--inProcess` reused the
  runner's own binaries) fails the run, and the CI Dry jobs (JIT and NativeAOT) enforce it on every pull request.

Real-world setup rules (owner decision 33, 2026-11-27, open-questions-v1 OQ-72, where each n/a cell's check is recorded), beside the rules
above:

- **Messages.** Each subject declares `Ping`, `TypicalPing` and `QueryPing` (`sealed record` with an `int Id`) with its library's request
  interface, and every library returns the same `Pong(int Id, string Name)` from the common project; the benchmarks send id 42.
- **Scopes.** The long-lived scenarios send through the entry point resolved once from the scope that lives for the whole benchmark. The
  per-request ones read the container's `IServiceScopeFactory` once in setup, as ASP.NET Core holds it, and inside the measured method,
  which is `async` for every subject, create a scope, resolve the library's entry point from it (Keryx's `KeryxMediator` or `IMediator`,
  Mediator's class or `IMediator`, MediatR's `IMediator`, Immediate.Handlers' generated `Handler`, ZeroAlloc.Mediator's `IMediator`, the
  baseline's handler or publisher class), send or publish, await and dispose the scope. The SQLite scenario has no per-request variant.
- **Logging behavior** (outermost). It injects `ILogger<TRequest>` and writes two source-generated messages per request, the request
  type's name before the handler and the `Pong` after it; every subject's behavior and the baseline read the name through
  `MessageName<T>.Value` in the common project, read once per type (owner decision 36, open-questions-v1 OQ-75), since under NativeAOT
  every `typeof(T).Name` read allocates a string. The only logging provider formats every message, as a console or file provider does,
  and keeps the last 1,024 in a ring buffer.
- **Validation behavior** (inside logging). It calls a hand-written `IValidator<TRequest>` from the common project and throws on an
  error; each subject's validator checks the same rule and is registered scoped, the lifetime FluentValidation's assembly scan uses.
- **Handler.** It injects the scoped `IPongRepository` (a dictionary lookup over 100 pongs), in each library's way and with its default
  handler lifetime.
- **Attaching the behaviors.** Each library its own way: Keryx's `[Behavior]` with `[BehaviorOrder(Phase.Observability)]` and
  `[BehaviorOrder(Phase.Validation)]`, services as behavior method parameters; Immediate.Handlers' `[Behaviors]`, services in the
  behaviors' constructors; Mediator scoped and MediatR as constrained open behaviors selected by `ILogged` and `IValidated` marker
  interfaces; ZeroAlloc.Mediator's `[PipelineBehavior(Order, AppliesTo)]` classes, which resolve the logger and the validator from the
  state its `IMediator` passes, the library's documented way.
- **SQLite.** One named shared-cache in-memory database, created and seeded once per process by a connection that is never closed. Each
  container registers a singleton `SqliteConnection` opened to it in setup, and every handler runs the same query helper (a new command,
  one parameter, `ExecuteScalarAsync`): the measurement is the mediator plus a realistic query, with no pool open per call; the benchmarks
  are single-threaded, so the connection is never used concurrently. ZeroAlloc.Mediator's static class gets this handler, which has a
  constructor dependency, from the library's documented factory (`SetFactory`), resolved from the long-lived scope on every call.
- **Baseline.** A hand-written handler class per request, registered scoped and called directly. In the behavior scenarios it does the
  behaviors' work inline (the two log messages, the validator, the lookup), unlike the baseline of the scenarios above: there the work is
  far larger than the mediator, so the ratio shows the mediator's cost on top of the same work. For notifications, a publisher class that
  takes the handlers in its constructor and awaits each in turn, written as an application would; for the parallel publish it starts
  every handler before awaiting any, with no failure aggregation (the floor).
- **Notifications.** The per-request publish pair (handlers that look the pong up and write one message) is the same work in every
  library with a publish API. A separate pair adds the logging behavior as a notification behavior, where only Keryx has one, so the
  first pair still compares every library on the same work (the baseline writes the behavior's two messages inline). The async pair awaits
  the SQLite query in each handler with each library's default sequential strategy; the parallel pair uses each library's parallel
  strategy: Keryx's `PublishStrategy.Parallel`, Mediator's `TaskWhenAllPublisher` (a generator option fixed per assembly, so a subject
  assembly of its own with Mediator's default singleton lifetime), MediatR's `TaskWhenAllPublisher` (a second container) and
  ZeroAlloc.Mediator's `[ParallelNotification]`.
- **Fan-out (25, 50 and 100 handlers, owner decision 41).** The sync publish, the per-request publish (with Keryx's behavior variant),
  and the async and parallel publishes to 25, 50 and 100 handlers use the bodies, configurations and n/a cells of their 5 handler
  counterparts, but the notifications live in projects of their own, one per library and configuration
  (`test/benchmark-subjects/Keryx.Benchmarks.FanOut.*`), so they change no other subject's generated code or scope state (for Keryx:
  open-questions-v1 OQ-78) and every library's fan-out rows come from an assembly holding only them. One program,
  `test/benchmark-subjects/GenerateFanOut.cs`, writes those projects' code and the fan-out benchmark classes from one list, so every
  subject has the same handlers; its handlers are named `Handler001` to `Handler100`. The runner builds the fan-out containers only for the
  fan-out scenarios, and references ZeroAlloc.Mediator's fan-out project under an extern alias (its generated types are internal with the
  same names in every assembly).
- **Handler shapes (Keryx only, owner decisions 81 and 83, 2026-12-02).** `RealWorldBehaviors`, `RealWorldBehaviorsScopePerRequest` and
  `RealWorldPublish1` and `5ScopePerRequest` with Keryx's handlers written in each handler shape: a static `Handle` with injected
  parameters in a non-static class (today's shape, the one every other Keryx row measures), the same `Handle` in a static container, and
  an instance handler class with constructor injection, each also with an `async` `Handle` that awaits a lookup that completes
  synchronously (`HandlerShapesBehaviors`, `HandlerShapesBehaviorsScopePerRequest`, `HandlerShapesPublish1ScopePerRequest`,
  `HandlerShapesPublish5ScopePerRequest`). The other libraries have one handler shape each and are not in them. The subjects live in a Keryx
  host of their own, `test/benchmark-subjects/Keryx.Benchmarks.HandlerShapes.KeryxHost`, for the reason the fan-out notifications do: in
  `Keryx.Benchmarks.KeryxHost` their pipelines would have grown every scope-per-request row's scope state and their types its generic
  dispatch, and that host's generated mediator is unchanged by them. Each shape's types are nested in a class of their own with the same
  names (`StaticShape.TypicalPing`, `ContainerShape.TypicalPing`, ...), so the logging behavior's messages cost the same in every shape;
  the behaviors and the work are the real-world scenarios'. Each class has two categories with the static row as the baseline: the typed
  overloads (the comparison) and `IMediator`, whose rows also carry each shape's position in the host's linear generic dispatch (static
  last). The runner builds this host's container only for these scenarios.
- **Dispatch scaling (20, 50 and 1,000 request types, owner decisions 54 and 68).** `Send` of the next request of a sequence of 1,024
  (`DispatchSequence`: every type once and random picks for the rest, shuffled, all from one fixed seed, so every library at a given size
  sends the same requests in the same order and every handler is reached), one request per call, from the long-lived scope, to synchronous
  handlers with the same body (`Value * 2`, and a probe call with the handler's number). Each size is its own compilation per library
  (`test/benchmark-subjects/Keryx.Benchmarks.Dispatch{N}.*`; one program, `test/benchmark-subjects/GenerateDispatchScale.cs`, writes their
  code and project files, the runner's references to them and the benchmark classes `DispatchScale{20,50,1000}`), because a generator's
  dispatch depends on the number of requests in its assembly: Keryx's generic `Send` is the type-pattern switch at 20 types and the
  `FrozenDictionary` index switch at 50 and 1,000. Until owner decision 68 (2026-12-01) the suite also had a 100-type host; it was dropped
  because Keryx measured the same there as at 50 types under both runtimes, and the numbers below leave it out. The subjects are each
  library's generic entry point: Keryx's `IMediator`, Mediator's `IMediator` scoped and singleton (a `FrozenDictionary<Type, object>` lookup
  of the request's handler wrapper at every size) and MediatR's `IMediator` (a `ConcurrentDictionary` of wrappers by request type).
  Immediate.Handlers and ZeroAlloc.Mediator have no generic entry point and are n/a: ZeroAlloc.Mediator's `IMediator` has a `Send` overload
  per request type, chosen at compile time, so a request whose type is known only at run time cannot be sent through it without a dispatch
  the caller writes (owner decision 59, open-questions-v1 OQ-86). The baseline, the floor, is a hand-written dispatch over the same types
  calling static handlers directly: Keryx's shape at each size, the handlers not inlined (an inlined handler would put its `ValueTask` in
  the dispatching method's frame, one per type, zeroed on every call) and the throw for an unknown type in a helper that is not inlined (its
  interpolated string's handler, an address-taken local, would keep every arm from being a tail call). `--verify` also runs every subject
  over the whole sequence once and checks, for every call, that the handler reached is its request type's (`Probe.TakeLastHandler`), and
  each handler's hits against its type's count in the sequence. MediatR is n/a under NativeAOT, as in every scenario.
  `GenerateDispatchScale.cs -- --check` also fails on a `.cs` or `.csproj` file in a `Keryx.Benchmarks.Dispatch*` folder it does not write,
  on such a folder of a size it does not generate, and on a `Keryx.slnx` entry for one, since the SDK would compile the file into the
  subject and change the dispatch being measured. Measured 2026-11-28 at 5d005c2 (the numbers below; the README's tables per size, "Send
  across 20, 50 and 1,000 request types", JIT and NativeAOT, are from owner decision 58's later run, OQ-88): Keryx allocates 0 B per call at
  every size under both runtimes. From 20 types (type switch) to 50 (index switch) the floor, which has Keryx's shape, goes from 3.85 to
  8.94 ns under the JIT and from 3.97 to 21.7 ns under NativeAOT, Keryx from 4.34 to 10.5 ns and from 13.9 to 32.7 ns; these sizes change
  the shape and the number of types together, so they do not show how much of the step is the shape (Mediator singleton, one
  `FrozenDictionary` lookup at every size, also goes from 16.7 to 19.7 ns and from 17.1 to 21.9 ns). From 50 to 1,000 types (20 times as
  many) the floor goes from 8.94 to 13.2 ns under the JIT and from 21.7 to 23.1 ns under NativeAOT; Keryx goes from 10.5 to 24.9 ns and from
  32.7 to 35.8 ns. Keryx is 1.13 and 1.18 times the floor under the JIT at 20 and 50 types and 1.89 at 1,000; under NativeAOT 10.0 to 12.7
  ns above it at every size (1.51 and 1.55 times above the threshold); owner decision 58 investigated both (below). Under the JIT Keryx's is
  the fastest generic entry point at every size; under NativeAOT at 50 types Mediator singleton's `IMediator` (21.9 ns) is faster than
  Keryx's (32.7 ns), and at 20 and 1,000 types Keryx's is faster (13.9 against 17.1, 35.8 against 82.3 ns). The other generic entry points
  measure 1.01 to 23 times the floor, and Mediator scoped (64 B under the JIT, 48 B under NativeAOT) and MediatR (261 to 264 B) allocate per
  call. Under NativeAOT a row's bytes are its GC line's total less the benchmark process's floor: 336 B for each `ArrayPool<T>.Shared` the
  process has used, which the finalizer thread allocates trimming the pools while BenchmarkDotNet's allocation window is open (672 B at 20
  types, 1,008 B where a `FrozenDictionary`, the floor's and Keryx's type table or Mediator's, adds `ArrayPool<int>`; OQ-87). Owner decision
  58 (OQ-88) found where Keryx's time goes. At 1,000 types neither runtime inlined `ThrowIfNull` into the generic `Send`; with the `if` that
  replaced it, Keryx measured 23.1 against 27.6 ns under the JIT at 1,000 types in an interleaved run (the floor 13.1 ns), and the same
  within noise elsewhere. The rest is outside the generated code: the caller resolves the generic virtual `IMediator.Send<TResponse>` on
  every call (1.6 ns at 20 types and 2.4 ns at 1,000 under the JIT, 2.7 ns at 20 under NativeAOT, against a call of the mediator's class),
  and under NativeAOT ILC did not inline the benchmark handlers, which called the probe (OQ-89), into Keryx's arm, so Keryx made one call
  more than the floor (7.8 ns at 20 types and 10 ns at 1,000 in a hand-written dispatch with that call). The 1,024-request sequence is
  partly learned by the branch predictor (the floor at 20 types: 3.9 ns, against 9.6 ns with 65,536 requests), and at 1,000 types an exact
  copy of the floor's code measured 3.0 ns slower than the floor under the JIT (17.2 against 14.2 ns). Owner decision 62 (OQ-89) removed the
  probe's call from the benchmark builds; ILC then inlined every handler into its arm, and in adjacent NativeAOT pairs (2026-11-29 and 30,
  before and after that change, each pair's two runs 3 to 5 minutes apart) Keryx went from 13.2 to 4.65 ns at 20 types (the floor 4.03 ns,
  1.15 times, about the JIT's ratio, 1.14 in the README's JIT run), and from 33.5 and 35.9 ns to 20.8 and 24.1 ns at 50 and 1,000 (the floor
  20.9 and 24.7 ns, 0.99 and 0.98 times); the README's NativeAOT columns are those runs. What is left at 20 types is the generic virtual
  call; why Keryx measured below the floor above the threshold was not investigated.
- **n/a cells**, each checked by building or running it: Mediator singleton in the behavior scenarios and the per-request publish (its
  singleton handlers cannot take the scoped repository and validator); ZeroAlloc.Mediator's static class in the behavior scenarios (its
  static `Send` passes no services to behaviors) and in every per-request scenario (it has no scope); every library but Keryx in the
  notification-behavior pair; Mediator scoped in the parallel pair (the parallel assembly is singleton); Immediate.Handlers in every
  notification scenario; and, as above, MediatR's typed and Immediate.Handlers' generic entry points, and ZeroAlloc.Mediator's in the
  dispatch-scaling scenarios.

**NativeAOT** (owner decisions 29 and 31, 2026-11-27). The comparison suite also runs with BenchmarkDotNet's NativeAOT toolchain on net10.0
(`--runtimes nativeaot10.0`, run on its own for its ratio columns), with the same scenarios and subjects. A subject that cannot run under
NativeAOT is n/a there with the reason found by building and running it, never assumed; the benchmark runner's config leaves those
benchmarks out of NativeAOT jobs only (`Comparison/NativeAot.cs`). MediatR 15 is the one such subject, in every scenario: `AddMediatR`
throws at startup with the suite's behaviors, and without behaviors the container cannot construct MediatR's `Mediator`. Every other subject
runs every scenario it runs under the JIT. The same config leaves the Phase 4 pipeline prototype out of NativeAOT jobs: it is JIT
disassembly evidence, and BenchmarkDotNet rejects its `DisassemblyDiagnoser` for a NativeAOT job on Linux and Windows. The benchmark classes
with a baseline group by job, so a run with several runtimes never computes one runtime's ratios against another's baseline (BenchmarkDotNet
0.15.8 then shows `?` for the runtimes after the first). Four benchmarks have a job of their own under NativeAOT (owner decisions 39 and
52, open-questions-v1 OQ-77 and OQ-81): the direct call's `Publish` to one handler is a call that returns `default`, which BenchmarkDotNet
0.15.8's pilot stage measures as 0 ns and then throws on, so the runner's config gives its NativeAOT job a fixed invocation count
(160,000,000 calls per iteration, which skips the pilot; `Comparison/FixedInvocationCount.cs`). The direct call's `Publish` to 25, 50 and
100 handlers has the same shape; the pilot measured it, and the config gives those three NativeAOT jobs fixed counts as a safeguard
(115,000,000, 115,000,000 and 1,250,000 calls per iteration, about what the pilot chose). Each case stays in its class's logical group,
so it is still the baseline of that class's ratios, and every other job (the JIT's, the Dry job, one with `--invocationCount` given) and
every other benchmark keeps its settings. Under NativeAOT every GC line also carries the benchmark process's floor, 336 B for each
`ArrayPool<T>.Shared` the process has used: BenchmarkDotNet's last forced collection queues the pools' trims on the finalizer thread and
nothing waits for them, so they run while its process-wide allocation counter is read (under the JIT that read comes later, after
`MeasureWithGc` is compiled). BenchmarkDotNet's `FinalizerBlocker`, which would hold the finalizer thread across that read, is an
undocumented unit-test hook behind an environment variable; the jobs leave it off, since under NativeAOT it puts a larger floor in
the window instead (1,568 B in most rows). It is not the library's, and the README leaves it out where it changes the rounded bytes per call
(open-questions-v1, OQ-87).
`--verify` runs in the NativeAOT build too: the benchmark project published with
NativeAOT (`-p:KeryxBenchmarksNativeAot=true`, which sets `PublishAot` for that publish only, since `PublishAot` writes the AOT feature
switches into a JIT build's runtimeconfig) checks every NativeAOT subject's results and handler and behavior calls, and lists the n/a ones.
Its scenarios are listed, not found by scanning the assembly, so the check has no trim warnings, and a benchmark run fails when a comparison
scenario is missing from the list. The benchmark and subject projects build with the trim, AOT and single-file analyzers on; in the
NativeAOT publish, warnings in Keryx and the subject projects are errors and none are suppressed, while the package assemblies' warnings
(BenchmarkDotNet and its dependencies, MediatR) stay warnings.

CI checks that the fan-out projects are what `GenerateFanOut.cs` writes and the dispatch-scaling projects what
`GenerateDispatchScale.cs` writes (`-- --check`), builds the benchmarks, runs
`Keryx.Benchmarks --verify` (every comparison benchmark is called with a call counter on, and the run fails when a library does not run
the scenario's handlers and behaviors), and runs every benchmark, the real-world scenarios included, with `--job Dry` only. Its NativeAOT job (Linux, with the ILCompiler's prerequisites installed) publishes the suite with NativeAOT, runs
`--verify` in that binary, and runs every benchmark but the JIT-only prototype once with `--job Dry --runtimes nativeaot10.0`, so
NativeAOT breakage fails the pull
request. Numbers are never published from shared runners. The README's numbers come from local runs, with the machine and job stated:
since owner decision 32 (2026-11-27), one full run of the comparison suite (`--filter '*Comparison*'`, IterationCount=15,
IterationTime=200ms, LaunchCount=1, WarmupCount=5) under the JIT and right after it under NativeAOT, built from a clean copy of the commit
it measures, with no other build, test or benchmark running on the machine (a class that one overlaps is run again on its own); the
README states the date, the commit and BenchmarkDotNet's environment block, shows the NativeAOT times beside the JIT times, and notes
anything in the numbers that is not the library's. The current tables are the third full run (2026-11-28, at bdaf06f, after owner
decisions 41 to 46: the transient mediator over a scoped state, no handler registrations, static entries and shared context services,
and the 25, 50 and 100 handler classes), run class by class with a guard that waits for a quiet machine and re-runs a class another
process overlapped (open-questions-v1, "Full benchmark run"); neither the verification probe nor the log messages' type names is in them
(decision 32's run included both under NativeAOT; OQ-73, OQ-75). The dispatch-scaling tables (owner decision 54) come from a later run
of the dispatch-scaling classes alone (four then, with the 100-type host that owner decision 68 dropped) for owner decision 58 (2026-11-29,
before and after its change, interleaved, OQ-88), with the same job and the same quiet-machine guard: four samples 10 s apart with no
dotnet-related process outside the run busy before each class, a watcher every 3 s, and a re-run of each class something overlapped; after a
burst of macOS background work each run also started only after no process of any kind was over 50% CPU and the load average was under 6,
and a run that spanned a suspension of the machine counted as overlapped. Every reported number is from a run nothing overlapped (decision
54's own run, at 5d005c2, used the same guard without the load check). The NativeAOT tables and the dispatch-scaling NativeAOT columns are
from a later NativeAOT run of every comparison class for owner decision 62 (2026-11-29 and 30, at 68f4e36 with that change, the benchmark
builds without the probe's calls; OQ-89), with the same job and guard; on a machine in use, a measurement counted only when nothing
overlapped the benchmark process it came from, and BenchmarkDotNet runs each case in a process of its own, so a re-run ran only the cases
still missing. Its before/after pairs compare runs at most 11 minutes apart: the four classes whose first pairs had measurements 16 minutes
to two hours apart (`DispatchScale20`, `DispatchScale1000`, `SendSyncDepth0`, `SendSyncDepth8`), and `DispatchScale50`, ran again as
adjacent pairs on 2026-11-30, and those classes' tables are from them. The JIT tables stay the third run's: the JIT pairs of that step
measured the same. Before a release the comparison benchmarks are re-run on the release candidate; that run also checks generic `Stream`
with no stream behaviors, which measured 20 to 60 ns (3 to 9%) slower after the type-pattern dispatch for a reason not found in its code
(owner decision 22, 2026-11-27: tracked for the release, not investigated now; open-questions-v1, "Generic `Stream` at depth 0 is tracked for
the release"). The full runs of decisions 32 and 37 and the third run did not show it (generic 637.8, 639.2 and 630.3 ns, typed 631.9, 648.2
and 629.5 ns, direct call 632.5, 645.8 and 630.4 ns), but none was a before-and-after comparison, so the release candidate's run checks it
again. The third run's typed `Send` with a yielding handler, slower than `IMediator` under the JIT, is the thread-pool hop: an interleaved
bisect found the same generated and Tier-1 code at every commit of the rework (owner decision 53; open-questions-v1, OQ-82, decided).

The comparison call sites are compiled in `Keryx.Benchmarks`, which is not a host, so every existing Keryx `IMediator` row stays a
generic call (owner decision 61). `SendSyncDepth0.Keryx_Intercepted` measures the interceptors: it calls
`Keryx.Benchmarks.KeryxHost.Intercepted.Send(IMediator, Ping0)`, an `AggressiveInlining` method in the Keryx host whose body,
`mediator.Send(request)`, the host intercepts, on the same `IMediator` as `Keryx_Generic`. The JIT and ILC fold the wrapper and the
interceptor into the benchmark, so the measured path is the receiver's type check and the typed overload; before owner decision 65 the
inlined interceptor saved a register pair for its fallback, since then none (a plain NativeAOT publish also tail-called it before; OQ-91).
It is in `--verify` and the scenario list with the class, and `--verify` under the JIT also fails unless that call site is intercepted:
it calls it once, before any benchmark, with a receiver that is not the host's mediator and looks for the interceptors' class (the
fallback helper's frame) on that receiver's call stack, since the hit counts are the same on the generic path and a build that lost the
interceptors namespace would otherwise measure generic dispatch unnoticed. Measured as
before/after pairs (2026-11-30, 1c6b9f4 and 1c6b9f4 with the change, two `git worktree` copies, the README's job, three JIT rounds and two
NativeAOT rounds, each case's measurement from a BenchmarkDotNet process nothing overlapped): under the JIT 0.32, 0.38 and 0.38 ns against
the typed overload's 0.00 ns and `Keryx_Generic`'s 2.46 to 2.49 ns (2.43 to 3.03 ns on the copy without the change, the same generated
mediator); under NativeAOT 1.92 and 1.91 ns against 0.52 and 0.59 ns and 2.65 and 2.98 ns (2.65 and 2.67 ns without the change); 0 B
everywhere (open-questions-v1, "Hosts intercept their own calls"). With the fallback helper and `AggressiveInlining` (owner decision 65,
2026-11-30, a210ba5 against a210ba5 with the change, two rounds per runtime, each case's two sides from one attempt pair nothing
overlapped): under NativeAOT 1.90 → 1.49 and 1.89 → 1.51 ns, the typed overload 0.56 → 0.51 ns in both and `Keryx_Generic` 2.72 → 2.68 and
2.72 → 2.62 ns; under the JIT 0.33 → 0.31 and 0.32 → 0.32 ns, the typed overload 0.00 ns; 0 B everywhere (open-questions-v1, OQ-91). The
remaining NativeAOT gap to the typed overload is accepted as a matter of ILC's code generation, with no generator change (owner decision
67; open-questions-v1, OQ-92, decided).

## AOT verification

CI publishes the sample host with `PublishAot=true`, treats every IL2xxx/IL3xxx warning as an error, and runs the published binary.

## Alternatives considered

- **Handler interface (`IRequestHandler<,>`):** rejected. It forces a public instance method and hides which methods are handlers from the
  analyzer.
- **`[UnsafeAccessor]` for private handlers:** rejected at first in favor of generated public partials, which work everywhere
  including AOT and across assemblies. Since .NET 10's `[UnsafeAccessorType]` a host reaches the internal generated members of
  referenced handler classes through accessors (Internal handler classes); the `Handle` method itself is still called by generated
  code in its own class.
- **Delegate-chain pipeline:** rejected because it allocates per call.
- **Typed next delegates** (a `delegate ValueTask<TResponse> RequestNext<TResponse>(CancellationToken)`, and its stream and
  notification counterparts, passed to the behavior method in place of the `TNext : struct, INext<TResponse>` type parameter):
  rejected 2026-11-26 (owner decision 4 of the second rework; open-questions-v1, "`next` stays a struct link interface"). A delegate call is
  an indirect call the JIT does not inline, one per pipeline step, and a delegate bound to the pipeline context is a heap object,
  allocated per scope (per pipeline and position, or per call when it captures the request). The struct link interfaces give a direct,
  inlinable call per closing and allocate nothing (Phase 4 gate).
- **Nested link structs** (each link embeds the next): rejected; struct copying grows with depth. Flat links instead.
- **Behaviors resolved through `IRequestPipelineBehavior<,>` with open-generic DI registration:** rejected; generic virtual dispatch per
  link and not AOT-safe for value-type responses.
- **Polymorphic request dispatch:** rejected; exact-type dispatch is simpler. Since 2026-11-26 request types are sealed (KRX024), so a
  request type has no derived types to dispatch.
- **Requests that need not be sealed, dispatched with exact-type guards** (`case var _ when requestType == typeof(X):`, after
  `var requestType = request.GetType();`, and a runtime type check in the typed overload of a request class that is not sealed): the
  design until owner decision 14 of the second rework (2026-11-26). Sealing every request type lets generic dispatch use type
  patterns, which the JIT compiles to the same method-table compare without the `GetType()` call, and removes the typed overloads'
  check; a request hierarchy is an abstract or closed base with sealed cases. Notifications keep the guards, because a handler of a base
  notification type is meant to receive derived types.
- **Integer `Order` only:** rejected because numbers collide across method, assembly and global scopes.
- **Open set of user-defined phases:** rejected for v1. A fixed enum with gaps keeps ordering globally consistent.
- **A manifest class with static data, or a JSON/string payload:** rejected. Method bodies and initializers are unreadable from metadata,
  and type names round-trip poorly. Type-level attributes bind `typeof` arguments directly.
- **Specular ScanCache as the manifest itself:** rejected as the _source_. The cache lives in the host's `obj/` and cannot be written by a
  library about itself. It is used as the host-side cache of the attribute-derived manifest.
- **A separate `Keryx.Analyzers.CodeFixes` assembly for the code fixes:** the original choice, to keep RS1038 quiet. Replaced on
  2026-11-26 by one analyzer assembly that holds the code fixes too; RS1038 is suppressed and the rule in Package and assemblies keeps
  code-fix types off every command-line code path.
- **MediatR-style interface names (`IPipelineBehavior`, `INotificationBehavior`, `IStreamBehavior`, ...):** used until 2026-11-26, then
  renamed to one pattern, `I{Kind}PipelineBehavior` (`IRequestPipelineBehavior`, `INotificationPipelineBehavior`,
  `INotificationHandlerPipelineBehavior`, `IStreamPipelineBehavior`, `IStreamWrapPipelineBehavior`), so every behavior interface follows
  the same pattern and names the pipeline it belongs to. The stream interfaces were reshaped later the same day (next entry), and all
  five interfaces were removed later the same day (Interface-based instance behaviors, below).
- **Hook-first stream behaviors** (`IStreamPipelineBehavior` as the fused `OnStart`/`OnItem`/`OnComplete`/`OnError` hooks, plus a
  separate `IStreamWrapPipelineBehavior` whose `Handle(request, IAsyncEnumerable<TItem> next, ct)` received the inner stream already
  built): used until 2026-11-26, then replaced by the Immediate.Handlers `StreamingBehavior` model. `IStreamPipelineBehavior` became the
  wrap shape with a struct `IStreamNext<TItem>` link, consistent with `INext<T>`, so a behavior decides when, whether and how often the
  rest of the pipeline is built; `IStreamWrapPipelineBehavior` is gone; the hooks stay as the optional `IStreamHookBehavior`, fused per
  segment. The hooks were removed later the same day (Stream hook behaviors, below).
- **Stopping implementation when the Phase 4 gate fails:** the original rule, replaced on 2026-11-26. A failed gate is recorded and
  reported, and work continues (see Phase 4 gate).
- **`set` instead of `init` on attribute properties, to lower the language floor to C# 8:** rejected 2026-11-26 (open-questions-v1 OQ-20).
  The generic ordering attributes needed C# 11 regardless at the time, and `build/Keryx.props` defaults `LangVersion` to `latest`.
- **Keeping the C# 11 floor, or lowering it to C# 9, once the generic ordering attributes were gone** (open-questions-v1 OQ-52): rejected
  2026-11-26. With the generic attributes removed (Generic `RunsAfter<T>`/`RunsBefore<T>`, below), only the `init` properties (C# 9)
  still need a newer language. The owner raised the floor to C# 14 instead: Keryx already requires the .NET 10 SDK, whose default
  language is C# 14, so the floor matches the toolchain and generated code may use every feature it offers. `netstandard2.0` targets
  stay supported; dropping them was considered and rejected.
- **Separate `Keryx.Abstractions` package:** rejected in favor of one `Keryx` package; contracts projects reference it too.
- **Interface-based instance behaviors** (`IRequestPipelineBehavior<TRequest, TResponse>`, `IStreamPipelineBehavior<TRequest, TItem>`,
  `INotificationPipelineBehavior<TNotification>`, `INotificationHandlerPipelineBehavior<TNotification>`): the design of Phases 4 to 8,
  replaced on 2026-11-26 by static behaviors. A behavior was a class implementing one interface closing, open with the interface's arity
  or closed and non-generic, registered in DI as each closed type it was used with, resolved once per scope into the pipeline context,
  and called through `Handle<TNext>` on the concrete type (implicit, non-virtual implementations, so the sealed interface slot gave a
  direct call; `abstract` classes and `virtual` implementations were KRX019). Exclusions and ordering edges could name an open
  `typeof(X<,>)`, matching every closing, or one closing, matching only that one. Replaced because a static behavior needs no instance:
  nothing is registered, resolved or allocated for the behavior itself per scope or per call, and the call is a plain static call. One
  class can hold the behaviors of several kinds, generics move to the method, and every reference names the whole class, so the closed
  forms of exclusion and edges are gone.
- **Exactly one public behavior constructor (KRX020):** the rule for instance behaviors, because the host emitted an explicit factory
  per behavior. Picking the constructor with the most parameters, as MS.DI does, was the alternative (open-questions-v1 OQ-11). Retired
  with instance behaviors on 2026-11-26: a static behavior has no constructor, and its method's parameters are the injected services.
- **Stream hook behaviors** (`IStreamHookBehavior<TRequest, TItem>` with `OnStartAsync`, `OnItem`, `OnCompleteAsync` and
  `OnErrorAsync`; each run of adjacent hook behaviors fused into one generated iterator, a fused hook segment): an optional
  zero-extra-iterator form beside the wrap behaviors, removed on 2026-11-26. Each segment needed rules of its own (exceptions raised
  outside the segment, terminal hook calls that throw, `ConfigureAwait` in the generated iterator; open-questions-v1 OQ-21, OQ-38, OQ-39),
  generated code of its own and a second stream behavior shape, while a wrap behavior does everything a hook did for one iterator.
- **Generic `RunsAfter<T>`/`RunsBefore<T>`:** added on 2026-11-26 beside the `typeof` forms and removed the same day. A static class
  cannot be a type argument (CS0718), so the generic form cannot name a static behavior.
- **KRX030 relief per referenced assembly** (`[assembly: KeryxIgnoreUnhandledFrom(typeof(MarkerInThatAssembly))]`, open-questions-v1 OQ-10):
  rejected 2026-11-26 in favor of naming each request type with `[assembly: ExternallyHandled(typeof(X))]`, which kept the error for
  every other request in the same assembly. `ExternallyHandled` itself was removed later the same day (below).
- **Requests handled in another assembly** (`[assembly: KeryxContracts]`, which turned KRX001 off in a contracts assembly that declared
  requests handled elsewhere, with a KRX001 code-fix action that added it; and `[assembly: ExternallyHandled(typeof(X))]`, which turned
  KRX030 off in a host for a request handled outside it, with KRX036 for a handled type or a non-request; open-questions-v1 OQ-10, OQ-54):
  the design until the owner's second rework on 2026-11-26, which put every request's handler in the request's own assembly (KRX001
  everywhere, KRX023). With that rule there is nothing for either attribute to turn off. Both designs are kept in
  [future-requirements.md](../future-requirements.md).
- **Other shapes of a received event** (Keryx issue 60, 2026-12-22):
    - _One type, `Received<TEvent, TResponse>`, which handlers take:_ every handler would state the response twice, and a constraint could
      not name an event without its response. It is still accepted as a handler's parameter.
    - _One type, `Received<TEvent>`, sent with `Send<TResponse>(Received<TEvent>)`:_ the caller would state a response nothing checks, the
      generic path would reinterpret a `ValueTask` of another type, and behaviors constrained to `IRequest<TResponse>` would not fit.
    - _An attribute that opens any generic request_ (`[GenericRequest]`, tried in LaunchPad's spike): KRX012 and KRX023 would then depend on
      user code, and a missing handler of a user's generic request has no one to report it.
    - _A non-generic envelope with the event as `object`:_ boxes and casts, and dispatch by exact type would need a second lookup.
- **KRX030 skipping request types declared in a referenced host:** the interim rule until 2026-11-26 (open-questions-v1 OQ-16). A test host
  that referenced an app host got no error for an app request whose handler was internal, and the request failed at run time with
  `KeryxHandlerNotFoundException`. Replaced by reporting KRX030 for them like for any other reference.
- **Per-handler notification behaviors** (`[NotificationHandlerBehavior]`, before that
  `INotificationHandlerPipelineBehavior<TNotification>`), beside the per-publish kind (`[PublishBehavior]`, before that
  `INotificationPipelineBehavior<TNotification>`): the design until 2026-11-26, when the per-handler kind was removed and the per-publish
  kind was renamed `[NotificationBehavior]`. A per-handler behavior wrapped each handler call, was attached with `[Behavior]` on the handler
  method or per assembly in the handler's assembly, and was closed once per concrete type a polymorphic handler received (open-questions-v1
  OQ-40). Removed because one notification kind keeps a behavior method's kind inferred purely from its signature (both kinds had the same
  `INext` method shape, open-questions-v1 OQ-53), publish-wide concerns run once per publish instead of once per handler, and a handler that
  needs a retry can do it itself.
- **Ignoring the host-only assembly attributes outside a host** (open-questions-v1 OQ-54): the interim rule until 2026-11-26. In a library
  or contracts assembly, `ExternallyHandled` (since removed), `ExcludeHandler` and `ExcludeBehavior` had no effect and nothing was
  reported. Replaced by warning KRX043.
- **Generated source built with Roslyn's `SyntaxFactory`** (shared helpers in `GeneratedSyntax`, the pattern Dovetail's generators use):
  owner decision 5 of the second rework (2026-11-26), in place from then until owner decision 21 (2026-11-27, open-questions-v1 OQ-71)
  returned to text. Tried and rejected for generator time: it wrote the same bytes (once normalization was replaced by syntax built with
  its whitespace, OQ-66), but on a host of 300 requests with five behaviors each, 30 stream requests and 30 notifications (`ReportAnalyzer`,
  Release, median of ten warm builds), the host generator went from 66 ms with the text emitters to 384 ms with one `NormalizeWhitespace`
  per compilation unit and 109 ms with the whitespace built in, the handler generator from 35 ms to 102 ms and 48 ms. Re-measured on one
  machine on 2026-11-27 with ten extra warm-up builds: 97 ms and 46 ms with `SyntaxFactory` and explicit trivia, 58 ms and 33 ms with the
  text emitters before decision 5, 51 ms and 29 ms with the text emitters of decision 21. Each node of a tree and the type names it
  parses cost more than appending the text the models already hold.
- **Normalizing the generated syntax** (one `NormalizeWhitespace` per compilation unit, then a layout pass for what normalization writes
  badly: blank lines between members, the break after `=>`, `T? []`, `)is`): how the `SyntaxFactory` emitters laid out their output from
  decision 5 until OQ-66 was decided (2026-11-26, owner decision 16). On a host of 300 requests with five behaviors each, it made the host
  generator about six times slower than the text emitters (open-questions-v1 OQ-66). Replaced by syntax built with its whitespace, which
  writes the same bytes for every snapshot (it differs only in writing `int[,]` and `Dictionary<,>` where normalization wrote `int[, ]`
  and `Dictionary<, >`), and that in turn by text (see the entry above).
- **`if` chains for generic dispatch** (`if (requestType == typeof(X)) { return __Dispatch0(...); }` per type, and a `switch` statement on
  the index above the threshold): the generated shape until 2026-11-26. Decision 7 of the second rework replaced them with switch
  expressions with exact-type `when` guards and an index switch expression. The compiled dispatch of the `if` chains and of switch
  statements of the same sections is the same: a chain of method-table compares, or a jump table, each arm a tail call. Type patterns
  (`X x`) were rejected while requests need not be sealed: they compile to `isinst`, which a derived type also matches; with sealed
  requests (decision 14) they are the request dispatch.
- **Switch expressions for generic dispatch** (owner decision 7, `return requestType switch { _ when ... => ..., _ => throw ... };`):
  rejected by owner decision 16 (2026-11-26, open-questions-v1 OQ-67). C# lowers a switch expression to one result local and a single
  return, so the JIT tail-calls none of the arms (the linear `Send<int>` went from 10 tail calls to none, and above the threshold
  from 43 to one) and zeroes that `ValueTask` in the prolog; it measured up to about 0.3 ns slower per generic `Publish` and 0.3 to 1.8 ns per generic
  `Send`. Switch statements with one `return` per section keep the tail calls.
- **Inline `Unsafe.BitCast` sections** (owner decision 58, open-questions-v1 OQ-88): each section calling its core and reinterpreting the
  result, `return Unsafe.BitCast<ValueTask<X>, ValueTask<TResponse>>(__Send0(r, cancellationToken));`, which takes the value and holds
  no address-taken local, so that the handler is one call from `Send` under NativeAOT too. A hand-written dispatch of that shape calling
  non-inlined handlers measured as the floor at 20 types under the JIT and 1.8 ns above it under NativeAOT (the arms' shape: 8 ns above),
  but 290 to 350 ns per call at 1,000 types under both. Generated for the class sections up to the threshold, it was rejected on both
  runtimes' numbers (owner decision 66, open-questions-v1 OQ-90; two `git worktree` copies of one commit, two interleaved rounds per class,
  the benchmark builds without the probe call). Under NativeAOT ILC inlines each core into `Send` and builds the reinterpreted result in
  a stack frame it zeroes on every call, so the sections measured slower than the arms: `DispatchScale20` 4.84 ns against 4.46 and 4.49
  ns (the floor 4.1 to 4.2 ns, a 32-byte frame with 16 bytes zeroed), and in the comparison host, whose 13 request types have pipelines
  with behaviors and asynchronous handlers, generic `Send` 5.60 to 5.65 ns against 2.60 to 2.90 ns (`SendSyncDepth0` and
  `SendSyncDepth8`; a 0x150-byte frame with 280 bytes zeroed, whichever request is sent). Under the JIT they measured as the arms at 20
  types (4.39 and 4.41 against 4.50 and 4.92 ns) and slower in the comparison host (3.93 to 4.63 against 2.55 to 3.04 ns). Two earlier
  measurements pointed the other ways and no longer hold: 10.1 against 4.4 ns at 20 types under the JIT, with a 0x170-byte frame zeroed
  on every call, was made with the first version of generic `Send`'s null check (`throw new` in `Send` itself, OQ-88), and 6.97 against
  13.2 and 13.4 ns under NativeAOT while the benchmark handlers' probe call kept ILC from inlining them into the arms (OQ-89). Emitting
  the sections for NativeAOT builds only, from `build_property.PublishAot`, was rejected too: besides measuring slower there, it would
  not reach a host compiled as a library whose application sets `PublishAot` in its project file (BenchmarkDotNet's NativeAOT toolchain
  sets it only in its generated project). So the arms are the one shape for both runtimes.
- **`Unsafe.BitCast` in the arm methods** in place of `Unsafe.As(ref ...)` (owner decision 58): ILC compiled the arm to the same code
  (the result still goes through the stack), so the arms keep `Unsafe.As`.
- **Other link shapes** (owner decision 11 of the second rework, 2026-11-26): stage-generic links (one generic link type per position,
  closed over the next stage), a runtime-provided generic link in `Keryx`, and composed chain types (the whole pipeline as nested
  generic type arguments) all share `__Canon` code over reference types, so a behavior method the JIT does not inline pays a
  generic-dictionary lookup per call; a single index link (one struct holding the position, whose `InvokeAsync` switches on it) is
  recursive and is not inlined. One non-generic link struct per position, as before, written with a primary constructor and
  target-typed `new(pipeline, request)` (Generated pipeline shape). The earlier spelling, with explicit `_pipeline`/`_request` fields, a
  constructor and `new LinkK(...)`, compiled to the same machine code and was dropped as noise.
- **A pipeline context for every pipeline with behaviors, and links that take both the context and the message** (OQ-65's interim,
  2026-11-26, until owner decision 16): a pipeline that resolved nothing still had a context, created once per scope, that held nothing
  but its links, and the links' unread parameters were warning CS9113, suppressed in the mediator's header. Dropping such contexts and
  taking only what each link reads or passes on removes the per-scope context, the `Volatile.Read` at the entry and the suppression, and
  made three stream behaviors' iterators smaller (648 B instead of 680 B per `Stream`) and the inlined pipelines' code shorter
  (Generated pipeline shape).
- **A context for every publish pipeline with handlers** (OQ-70's interim, 2026-11-26 to 2026-11-27, until owner decision 20): the
  publish strategy was an instance method of the context, so a notification type whose handlers' invokers are all static and whose
  behaviors inject nothing still had a context with an empty constructor, created once per scope and read with `Volatile.Read` on every
  publish. The strategy is now static in a static class for such a pipeline (Generated pipeline shape).
- **`[assembly: KeryxHost]`**, an assembly attribute that made the assembly a host: the design until the owner's second rework on
  2026-11-26, replaced by the `KeryxHost` MSBuild property (Opting in), the pattern Dovetail uses. The property needs no source edit in the
  common case (an executable or test project is a host by default), a project opts out without touching code, and the build decides
  before compilation, so the generators and analyzers read one analyzer config option instead of the compilation's attributes. Host
  diagnostics without a source location were reported on the attribute, where a per-file `.editorconfig` section applied to them; they
  are now reported without a location.
- **A `KeryxHost` default blind to the target framework and to Android** (2026-11-26 to 2026-11-27, until owner decisions 25 and 26):
  every `Exe`, `WinExe` or test project was a host whatever it targeted, and an Android app (`OutputType` rewritten to `Library`) was
  not. A `net8.0` or .NET Framework executable or test project that used a Keryx library, including transitively and in the older inner
  builds of a multi-targeting test project, failed with KRX031 although it never asked to be a host, and had to set
  `<KeryxHost>false</KeryxHost>` per target framework. The default now also needs .NET 10 or later and includes `AndroidApplication`
  (Opting in).
- **A host replacing an excluded referenced request handler** (open-questions-v1 OQ-59): the design until the second rework (2026-11-26),
  when a test host excluded a referenced request handler with `ExcludeHandler` and handled the request itself. KRX023 ended the second
  half; until owner decision 23 (2026-11-27) a host could still exclude a referenced request handler, leaving its request unhandled
  (KRX030). An exception to KRX023 for a host's handler of an excluded request was proposed and rejected: one handler per request, in the
  request's assembly, holds in every assembly, and a test swaps a handler's behavior through its injected services. Naming a request
  handler in `ExcludeHandler` is now KRX039.
- **KRX005 across a host's assemblies** (open-questions-v1 OQ-49, OQ-60): the host reported a request handled in more than one assembly of its
  composed set, with its own message naming each handler and assembly, until owner decision 24 (2026-11-27). Since KRX023 no generated
  manifest can describe such a handler, so only a hand-written manifest reached it; the check and its descriptor were removed.
- **The scope's `IServiceProvider` as a numbered shared service** (open-questions-v1 OQ-63's interim, 2026-11-26 to 2026-11-27, until
  owner decision 27): a pipeline context held the provider in one of its `ServiceN` fields, assigned from the constructor and counted as
  required. It is now the dedicated `ServiceProvider` field (Injected parameters), the same rule as a handler's provider. Reaching the
  provider through the mediator, with the context holding the mediator, was also proposed and not taken.
- **Shared services numbered in first-use order** (open-questions-v1 OQ-64's interim, 2026-11-26 to 2026-11-27, until owner decision 28):
  `Service0` was the outermost behavior's first service, but adding a behavior that used the same services in another order renumbered
  them although the set had not changed. The stable ordinal sort of (service type, key) keeps every name for any edit that keeps the set
  (Injected parameters).
- **A scoped mediator that holds the contexts** (2026-11-26 to 2026-11-28, until owner decision 46; with transient forwarding
  `IMediator`, `ISender` and `IPublisher` from decision 35, OQ-74): one mediator per scope behind all four service types, with one field
  per pipeline context. Every scope paid for a scope entry and a mediator of 8 B per context field even when it used no context (448 B
  for the benchmark's `Ping` per request, against 192 B now), and the interfaces cost a second container call.
- **A size-bounded scope state** (owner decision 47, measured 2026-11-28): four write-once `object?` slots taken in order of first use,
  read by an inlined accessor that type-tests each slot, plus an overflow array indexed by pipeline position. It saved 40 B per scope
  in the benchmark host but measured 2 to 4 ns slower on the long-lived scope's generic `Send` with behaviors in every round, so the
  state keeps one field per pipeline (Mediator; open-questions-v1 OQ-78).
- **A size-bounded scope state above the threshold** (owner decision 49, measured 2026-11-28 on the benchmark host with 50 pipelines with a
  context, `KeryxContextPadding`): one field per pipeline up to `DispatchThreshold` (32) pipelines with a context and, above it, either
  an inlined read of slot 0 only with the rest found in the non-inlined create method (an overflow array, or pages), or pages of 16 fields
  allocated on first use. The slot-0 read made every pipeline but the first one a scope used 0.6 to 1.2 ns slower per long-lived call; the
  pages kept the typed calls as they were and saved 224 B in a scope whose contexts share a page (up to 64 B more in one that touches every
  page), but made the long-lived generic `Send` 0.35 to 0.5 ns slower in most of six interleaved rounds. Decision 49 adopts a bounded
  layout only if the long-lived rows do not regress beyond noise, so the state keeps one field per pipeline at every size (Mediator;
  open-questions-v1 OQ-78).
- **Other instance-handler shapes** (the research behind owner decisions 69 to 81, 2026-12-01, in the session's
  `instance-handlers.noindex` folder; open-questions, "Static containers and instance handler classes"):
    - **Handlers resolved from DI** (scoped by default, an optional lifetime attribute): the only shape with container lifetimes,
      disposal and test replacement, but it reverses decisions 42 and 44 for the handlers that use it, needs `AddKeryx()` registrations
      and a manifest change, and measured 12.4 ns (JIT) and 26.3 ns (NativeAOT) more per scope than a context-built handler, with the
      container's resolved-services growth on top in a real host (decision 42 measured 384 B); a transient lifetime resolved per call
      allocates 32 B per `Send`. Kept as an open follow-up (open-questions OQ-93), not rejected.
    - **A handler class built per call**: 0 B under the JIT only because escape analysis removed the object; 32 B per `Send` under
      NativeAOT, which breaks the Performance contract. Rejected.
    - **A `readonly struct` handler built per call**: no per-scope cost, and the JIT compiled it to today's code, but it is a struct, not a
      class (`default(Handler)` exists, a lambda in `Handle` cannot capture the services), and an older host cannot compose a referenced one
      without a manifest change. Not adopted.
    - **A singleton handler held at the root** for handlers whose services are all singletons: it saves per-scope cost only where nothing
      is scoped and brings captive dependencies, which would need a runtime check, a new exception and several diagnostics. Not adopted.
    - **Method injection beside constructor injection on an instance handler**: both kinds of service would be resolved and held for the
      same scope, a referenced handler's `InvokeAsync` has no slot for method services, and its unit tests could not pass them. Rejected
      (KRX026, owner decision 72).
    - **KRX028, an info diagnostic suggesting a static `Handle` for an instance handler with no constructor parameters**: replaced by the
      shared instance (owner decision 78), which costs nothing per scope.
    - **Keeping KRX025 for instance handlers**: the research's recommendation; the owner chose to dispose them with the scope in the hosts
      that need it (owner decision 79; a transient handler disposer per instance, OQ-95).
    - **Decision 57's `object`-only rule for instance handlers**: the research's recommendation for a first release; the owner allowed base
      classes, with KRX015 checking inherited members (owner decision 80).

## Consequences

- Handler classes must be `partial` (and `public` outside a host). A static handler's class cannot have instance constructors; users
  who want constructor injection write an instance handler class, whose one non-private constructor Keryx calls (owner decisions 69 and
  74), and users who want a static container with injected services get a generated `Invoker` (decision 70). Two styles of handler,
  static and instance, are documented, analyzed and code-fixed, and an instance handler cannot also inject services into `Handle`
  (KRX026).
- Handler classes are not registered in DI (owner decisions 42 and 73): the mediator never constructs a host's own static handlers'
  classes (their pipelines call a generated static entry with the services the context resolved), constructs a referenced handler and
  an instance handler class once per scope and pipeline (a parameterless, non-disposable instance handler once per process), so a polymorphic
  notification handler gets one instance per publish pipeline, and registering a handler class does not change what the mediator runs;
  a test or an application swaps the services a handler injects instead. Static handlers' classes cannot be disposable (KRX025); an
  instance handler class can, and is disposed with its scope (decision 79). An instance handler is shared by the concurrent calls of its
  scope, and its constructor can run twice under concurrent first use (KRX027, decision 81). Its per-scope object partly gives back what
  decision 44 saved, for the handlers that use it.
- A transient service is one instance per pipeline context (owner decision 43): the behaviors and handlers of one pipeline that inject it
  share it, a notification's handlers included, per scope; a consumer that needs its own instance injects a factory.
- A request's handler lives in the request's own assembly (KRX023): requests cannot be shared through a contracts assembly and handled
  elsewhere, and a host cannot exclude or replace a request handler (KRX039, open-questions-v1 OQ-59); a test swaps what a request handler
  does through the services it injects. Notification handlers can be excluded and replaced. An event another service declares is handled in any
  assembly, as `Received<TEvent>`; a library that sends one cannot check at build time that a host handles it (Received events).
- Request and stream request classes and records are `sealed` (KRX024): a family of requests is an abstract or closed base with sealed
  cases, each with its own handler, and a handler cannot take the base. Notifications can be derived from.
- Behaviors are `static` classes whose methods are called directly; they cannot be swapped through DI (exclude one and attach another).
- Notification behaviors wrap a whole publish; a notification handler has no behaviors of its own, so per-handler concerns such as a
  retry go in the handler.
- The `Keryx` package brings `Microsoft.Extensions.DependencyInjection.Abstractions` into every project that references it, except on
  `net11.0`, where the shared framework carries it (OQ-56).
- An executable, test project or Android app that references Keryx and targets .NET 10 or later is a host unless it sets
  `<KeryxHost>false</KeryxHost>`; below `net10.0` none is a host unless it sets `<KeryxHost>true</KeryxHost>` (then KRX031), and a class
  library that should be one sets `<KeryxHost>true</KeryxHost>`. A host diagnostic without a source location takes only the project-wide severity.
- The mediator is transient over a scoped state: mediator identity is per resolve, pipeline contexts are per scope. Singletons need a
  scope to use any pipeline with a context.
- Typed `Send` overloads are only reachable inside the host.
- Pipelines produce more generated code, and generic struct specialization adds code size.
- Most mistakes surface as compile errors rather than runtime failures.
- Keryx depends on a prerelease of `Specular.Scanning.Sources` (0.4.3-beta.2) and requires the .NET 10 SDK.
- Every project that references Keryx compiles with C# 14 or later (KRX022), on any supported target framework; the package defaults `LangVersion` to `latest`.
- The code fixes share an assembly with the generators, so a code-fix type reached from a generator or analyzer path breaks command-line
  builds; the rule in Package and assemblies, not a compiler check, prevents it.
- The generator is the bulk of the work: discovery, manifest reading, ordering and constraint evaluation need thorough tests.

## Answered open questions

The draft listed these as open. They are decided:

| Question                                                 | Answer                                                                                                                                                                                                                                                                                                                                                                                                                                                      |
| -------------------------------------------------------- | ----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| A request in a contracts assembly triggers MED001 there. | A request's handler lives in the request's own assembly, so a request is never declared without its handler: KRX001 applies in every assembly, hosts included, and a handler elsewhere is KRX023 (2026-11-26; the earlier answer, `[assembly: KeryxContracts]`, is in future-requirements.md). Contracts assemblies declare notifications. The host reports KRX030 for a referenced request it cannot compose a handler for (error, severity configurable). |
| Where does caching sit relative to `Transaction`?        | `Phase.Caching = 450`: after `Default`, before `Transaction`, so a cache hit never opens a transaction.                                                                                                                                                                                                                                                                                                                                                     |
| Keyed services as handler parameters.                    | Supported in v1 through `[FromKeyedServices(key)]` with a constant key (KRX018).                                                                                                                                                                                                                                                                                                                                                                            |
| Requests with no response.                               | `IRequest` is its own interface and there is no `Unit`; handlers return `ValueTask`/`Task`/synchronous `void`; every send path, typed overloads included, returns `ValueTask`; request behaviors get a generated method for them (decided 2026-11-26 as `IRequest<Unit>`, replaced 2026-12-04, Keryx issue 6).                                                                                                                                              |
| Notifications as a v2 feature.                           | In v1: `INotification`, `IPublisher`, sequential default with opt-in parallel, run all then `AggregateException` (even for one failure, and on cancellation), polymorphic handlers, `[HandlerOrder]`, notification behaviors that wrap each publish.                                                                                                                                                                                                        |

New questions that come up during implementation go to `docs/adr/open-questions.md`. The entries decided during the v1 work, up to
the v0.1.0 tag (OQ-1 to OQ-92 and the owner decisions recorded without a number), are archived, unchanged, in
`docs/adr/open-questions-v1.md`; an OQ number from 1 to 92 in this ADR refers to an entry there.
