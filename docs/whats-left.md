# What is left

Nov 27, 2026 · first written at the end of Phase 8 ([docs/handoff.md](handoff.md)); rewritten after the static-behavior rework, after the
owner's second rework, and again after its follow-up (owner decisions 14 to 18); updated for owner decisions 19 to 22 and 23 to 28
(2026-11-27), and checked against the code by the docs sweep after OQ-59 to OQ-64; updated for owner decision 30 (real-world benchmark
scenarios, 2026-11-27) and decisions 29 and 31 (the NativeAOT benchmark run and its CI job, 2026-11-27); updated for decision 32 (the
README's numbers from a full local run under the JIT and NativeAOT, 2026-11-27) and decision 35 (transient `IMediator`, `ISender`
and `IPublisher` forwarders, OQ-74); updated for decisions 33, 34 and 36 (the real-world setup rules in the ADR, the verification probe
compiled out of the benchmark builds, `MessageName<T>`; OQ-72, OQ-73 and OQ-75); updated for decision 37 (the second full benchmark
run, at 3575a50; OQ-77); updated for decisions 38 and 39 (OQ-76 and OQ-77 decided: the `ValidateOnBuild` trade-off accepted and
documented, a fixed invocation count for the direct call's NativeAOT `Publish` to one handler); updated for owner decisions 46 and 47,
with 48 (2026-11-28: a transient mediator over a scoped state, one field per pipeline context; the size-bounded layout is OQ-78);
updated for owner decisions 42, 44 and 45, with 48 (2026-11-28: no handler registrations, a static entry for the host's own handlers,
KRX025 for a disposable handler class; OQ-79); updated for owner decision 43, with 48 (2026-11-28: a context's handlers and behaviors
share its services); updated for owner decision 41, with 48 (2026-11-28: publish to 25, 50 and 100 handlers in the benchmarks;
OQ-80 and OQ-81); updated for the third full benchmark run (2026-11-28, at bdaf06f, after the scope-cost rework: every README table
refreshed, the fan-out tables added; OQ-81 measured, OQ-82 raised); updated for owner decision 50 (2026-11-28: injected-parameter
fields named `__keryx_p_<parameterName>`, OQ-79 decided; OQ-83 raised, and OQ-84 by its review); updated for owner decision 51
(2026-11-28: scope allocation probes warm up until two windows agree, OQ-80 decided; OQ-85 raised); updated for owner decision 52
(2026-11-28: fixed NativeAOT invocation counts for the direct call's publish to 25, 50 and 100 handlers, OQ-81 decided); updated for
owner decision 53 (2026-11-28: the typed `Send` with a yielding handler bisected, the thread-pool hop, OQ-82 decided); updated for owner
decision 49 (2026-11-28: bounded scope state layouts above 32 pipelines with a context measured and not adopted, OQ-78 decided);
updated for owner decision 54 (2026-11-28: the dispatch-scaling benchmark code; OQ-86 and OQ-87 raised), and again for its measured
run (2026-11-28, at 5d005c2: the README's tables per size under the JIT and NativeAOT; decision 54 done); updated for owner decisions
55 and 57 (2026-11-28: KRX015 on handler class names, handler classes derive from `object`; OQ-83 and OQ-84 decided); updated for
owner decision 56 (2026-11-28: the scope probes report every window in their failure messages; OQ-85 decided); updated for owner
decision 59 (2026-11-28: ZeroAlloc.Mediator n/a in the dispatch-scaling benchmarks; OQ-86 decided); updated for owner decision 60
(2026-11-28: the NativeAOT benchmark process's allocation floor found outside the measured code; OQ-87 decided); updated for owner
decision 58 (2026-11-28: where Keryx's generic `Send` spends its time in the dispatch-scaling benchmarks, the null check of generic
`Send` and `Stream` changed, the README's dispatch-scaling tables re-measured; OQ-88 raised and decided); updated for owner decision 61
(2026-11-29: hosts intercept their own `ISender`/`IPublisher`/`IMediator` calls and route them to the typed overloads; OQ-91 raised);
updated for decision 64 (2026-11-30: generic `Publish`'s null check checked for decision 58's prolog cost and unaffected, no change;
recorded in OQ-88); updated for decision 63 (2026-11-30: the inline dispatch sections re-measured under NativeAOT and the JIT, with a
recommendation; OQ-90 stays open); updated for owner decision 66 (2026-11-30: OQ-90 decided, the arms kept on both runtimes with no
`PublishAot` variant; comments and docs only); updated for owner decision 65 (2026-11-30: the interceptors inline, their fallback in a
non-inlined helper; OQ-91 decided, OQ-92 raised); updated for owner decision 67 (2026-11-30: OQ-92 decided, the NativeAOT gap between
an intercepted `Send` and the typed overload accepted; docs only); updated for owner decision 68 (2026-12-01: the dispatch-scaling
benchmarks measure 20, 50 and 1,000 request types, the 100-type host removed; no re-measurement); updated for owner decisions 69 to 81 (2026-12-01: static containers
and instance handler classes written into the ADR; OQ-93 to OQ-104 raised; the implementation is planned below); updated for the
static containers step (2026-12-01: decisions 69 to 71 implemented; OQ-105 raised); updated for the instance handler step (2026-12-01:
decisions 72 to 75, 78 and 80 implemented, without disposal, lazy publish construction and KRX027; OQ-106 to OQ-108 raised); updated for
the disposal step (2026-12-01: decisions 76, 77 and 79 implemented with the KRX001 code fix and the samples; OQ-106 and OQ-107 closed,
OQ-109 to OQ-111 raised; the lazy construction's null check measured; after review, disposal through a transient handler disposer).

Phases 0 to 8 are implemented on `feature/v1` (draft pull request #1) for the current design: abstractions, handlers, the host, request,
stream and notification pipelines, cross-assembly discovery, the samples with the Native AOT job, the benchmark suite and the README.
Two reworks followed the first build, each decided by the owner on 2026-11-26 and recorded in
[open-questions-v1.md](adr/open-questions-v1.md) under **Decided**, and a follow-up to the second applied the owner's later decisions of the same
day; the owner's decisions 19 to 22 of 2026-11-27 answered the questions the follow-up raised, and decisions 23 to 28 of the same day
answered OQ-59 to OQ-64, the questions the second rework had left open. The brief's phases describe the resulting design as what they
build, so there is no separate rework phase. This note lists the current state, every commit since the second rework, what still needs
a person, and what is left before a release.

## Done: the static-behavior rework

- **7d2fd01:** the C# 14 floor (KRX022 below it; both generators emit nothing there; `netstandard2.0` stays supported, OQ-52); the
  `Keryx` package depends on `Microsoft.Extensions.DependencyInjection.Abstractions` per TFM (OQ-8); KRX030 no longer skips request types
  declared in a referenced host (OQ-16); the host-only assembly attributes outside a host are warning KRX043 (OQ-54). (It also added
  `[assembly: ExternallyHandled]`, removed again in the second rework.)
- **f54dc49:** behaviors are `static` classes with the three kind attributes (`[RequestBehavior]`, `[StreamBehavior]`,
  `[NotificationBehavior]`) and static `Handle`/`HandleAsync` behavior methods, replacing the five behavior interfaces; an open behavior
  method constrains its message type parameter to the kind's message interface (KRX019); the pipeline context holds the behaviors'
  injected services and `AddKeryx()` registers no behaviors; the generic `RunsAfter<T>`/`RunsBefore<T>` and the closed forms of exclusion
  and edges are gone, and KRX020 is retired; stream hook behaviors and fused hook segments are removed; per-handler notification behaviors
  are removed (`[NotificationBehavior]` wraps the whole publish once, handlers are called directly, `[Behavior]` on a notification handler
  method is KRX042); the host reports KRX009 for a `[Behavior]` on a referenced notification type that no longer fits it (OQ-55) and
  KRX034 for unresolvable injected parameter types of referenced behavior methods (OQ-47).
- **a2f0ff6, 0db88ba, 73382c0:** the Phase 4 gate and the comparison benchmarks re-run for static behaviors, with the README rewritten;
  OQ-56 to OQ-58 decided (an empty `net11.0` dependency group, KRX034 per behavior kind, annotated response type parameters).

## Done: the second rework (owner decisions, 2026-11-26)

One commit per step, each with build and tests green:

- **d8ad015, requests are handled in their own assembly:** `[assembly: KeryxContracts]` and `[assembly: ExternallyHandled]` are removed
  (their designs are kept in [future-requirements.md](future-requirements.md)); KRX001 applies in every assembly, hosts included; a handler
  of a request declared in another assembly is the new error KRX023; host KRX030 covers referenced requests only. The sample order
  requests moved to `Keryx.Samples.Orders`; `Keryx.Samples.Contracts` keeps the notifications. The pre-commit `dotnet format` step is
  `dotnet format whitespace` only.
- **5afb535, a host is an MSBuild property:** `KeryxHostAttribute` is removed; `build/Keryx.targets` defaults `KeryxHost` to `true` for
  `OutputType` `Exe`/`WinExe` and `IsTestProject` (else `false`; the project's own value wins; decisions 25 and 26, below, added
  `AndroidApplication` and the .NET 10 condition), and the generators and analyzers read
  `build_property.KeryxHost`; the package ships `buildTransitive/` (and keeps `buildMultiTargeting/`), and a pack-time check fails if any
  of the three build folders is missing; host diagnostics without a source location use `Location.None`; KRX031, KRX043 and
  `KeryxHandlerNotFoundException` name the property; `ReferenceScan` drops the referenced-host flag (`ProjectionDataVersion` 3).
- **4b0658f, test compilations go through the testing library:** every generator, analyzer and code-fix test compiles through
  `Rocket.Surgery.Extensions.Testing.SourceGenerators` 11.0.2, which can set compilation options and track incremental steps, so no
  interim harness is left (only `KnownTypeNamesTests` builds a Roslyn compilation by hand); jump-table dispatch is tested for requests,
  stream requests and notifications at and above the threshold, at run time, in the generated syntax and in the compiled IL.
- **eca51b5, shared services:** a pipeline context (request, stream, publish) has one `ServiceN` field per distinct service (type and
  key) its behavior methods inject, computed in the model; a transient shared by several behavior methods of a pipeline is one instance
  per scope and pipeline. (Decisions 27 and 28, below, moved the unkeyed `IServiceProvider` to its own field and numbered the services
  by type and key.)
- **1fddbdd, generated code with `SyntaxFactory`:** `HandlerEmitter` and `HostEmitter` built their output with Roslyn's `SyntaxFactory`
  through `GeneratedSyntax` (one `NormalizeWhitespace` per compilation unit, a layout pass and the header; 38c8f74 below built the
  whitespace in, and 100bfe1 replaced the `SyntaxFactory` emitters with text emitters that write the same bytes); links are one
  `readonly struct` per position with a primary constructor and target-typed `new(pipeline, request)`. The commit title says
  "switch-expression dispatch", but the code it committed does not use switch expressions: generic dispatch was written as `switch`
  statements with exact-type `when` guards, one `return` per section, because the switch expressions decision 7 named lost the arms' tail
  calls and measured slower (OQ-67, then open). 6e7465a below replaced the guards of `Send` and `Stream` with type patterns.
- **02fb58e, docs:** decision 4 recorded with no code change (`next` stays a struct implementing `INext<TResponse>`, `INext` or
  `IStreamNext<TItem>`; typed next delegates are rejected in the ADR's Alternatives considered), and the docs aligned with the commits
  above.

## Done: the follow-up (owner decisions 14 to 18, 2026-11-26)

Applied on 2026-11-27, one commit per step, each with build and tests green and each folding its decisions into the ADR, the brief,
open-questions.md, CONTEXT.md and the README:

- **2e8e4e1, dispatch snapshots (decision 15):** Verify snapshots of the generated mediator for each kind at and one above the jump-table
  threshold (32 and 33 messages), and of a host with every kind above it, committed on the output of the time so that 6e7465a shows its
  dispatch change as a snapshot diff.
- **6e7465a, requests are sealed (decision 14; decision 16 for OQ-67; decision 18 for OQ-68):** a request or stream request class or
  record that is neither sealed nor abstract (or C# 15 `closed`) is the new error KRX024, with the code fix _Make sealed_ (not offered for a
  type that declares its own `virtual` or `protected` members); a handler of an abstract or closed request base is KRX003; notifications are
  not affected. Generic `Send` and `Stream` are switch statements with a type pattern per sealed request type
  (`case global::X r: return __Dispatch0<TResponse>(r, cancellationToken);`, `default: throw __HandlerNotFound(request.GetType());`), the
  index switch above the threshold stays keyed on `GetType()`, typed overloads of request types have no runtime type check, and
  `Publish<T>` keeps exact-type guards and ends `default: return default;`. A struct request's section has no pattern variable and its arm
  unboxes, so every arm stays a tail call. OQ-67 is decided (switch statements, not switch expressions), and so is OQ-68: a request or
  stream request type that is not sealed (KRX024 suppressed) is never composed, and a referenced one is the new host error KRX038. OQ-69
  (a closed base from a referenced assembly) was raised, and decision 19 below answered it.
- **bd2029b, pipelines that resolve nothing get no context (decision 16 for OQ-65):** a request or stream pipeline whose handler's invoker
  is static and whose behaviors inject nothing, and a publish pipeline without handlers whose behaviors inject nothing, have no pipeline
  context: the entry calls the outermost behavior method directly and the links sit in a `private static class`. Every link takes only
  what it reads or passes on (`(pipeline, request)`, `(request)`, or nothing), so the mediator no longer suppresses CS9113 and its header
  pragma is the obsolete-type one alone. OQ-65 is decided; OQ-70 (a publish pipeline with handlers that resolves nothing keeps its
  context) was raised, and decision 20 below answered it.
- **38c8f74, generated syntax with its whitespace (decision 16 for OQ-66):** `GeneratedSyntax` built every token with its spaces and every
  line from the depth its container gave it, so `Render` wrote the tree as built: no `NormalizeWhitespace` and no layout pass. Type names
  were parsed once per file and constant attribute lists built once (all of it removed by 100bfe1 below). Every snapshot is byte for byte
  unchanged (a temporary two-way render of 7,472 generated files found no difference); two shapes no snapshot covers now read `int[,]` and
  `Dictionary<,>` where normalization wrote `int[, ]` and `Dictionary<, >`, and `GeneratedSyntaxTests` pinned each layout rule against the
  helpers. OQ-66 is decided; OQ-71 (generator time still above the target) was raised, and decision 21 below answered it.
- **e8f8655, docs:** whats-left.md rewritten around the follow-up's commits and measurements; the README, ADR and brief noted that
  context-free pipelines (OQ-65), built-in whitespace (OQ-66), KRX024/KRX038 and the type-pattern dispatch changed their earlier text, and
  the Orders sample's requests are listed as sealed.

Measured in the second rework and its follow-up (Apple M4 Max, macOS 27.2, .NET SDK 11.0.100, BenchmarkDotNet 0.15.8 default job,
net10.0; JIT code with `DOTNET_TieredCompilation=0` and `DOTNET_JitDisasm`; details in the open-questions-v1 entries named, raw results in
the session scratchpad of the follow-up, `followup-*/`, which is not kept in the repository):

- the Phase 4 gate prototype written with primary-constructor links: Tier 1 code byte for byte the same as before, 0 B at depths 1, 3
  and 8, depth 3 at 0.67x the nested calls ("Links with primary constructors"); unchanged by OQ-65, because every link of the prototype
  reads or passes on its context;
- generic dispatch (OQ-67): switch statements compile to the same code as the earlier `if` chains; switch expressions lost every tail
  call of the linear `Send<int>` (10 to none, 43 to one above the threshold) and cost up to about 0.3 ns per generic `Publish` and 0.3 to
  1.8 ns per generic `Send`;
- type patterns on sealed requests ("Requests are sealed"): every tail call kept (10, 43, 2 and 35 for linear and above-threshold `Send`
  and `Publish`); the linear `Send<int>` loads the method table once and compares it with each type, 512 bytes instead of 784; in
  interleaved reruns generic `Send` with a synchronous handler measured 0.4 to 0.7 ns faster at every depth, and generic `Stream` at depth
  0 20 to 60 ns slower (3 to 9%), for a reason not found in its code (the benchmark method's code is the same; code placement is the
  suspect, not verified); everything else within noise, allocations unchanged;
- pipelines without a context (OQ-65): `StreamDepth3` allocates 648 B instead of 680 B (typed and generic); generic `Send`, `Stream` and
  `Publish` keep every tail call, the linear generic `Stream<int>` shrinks from 352 to 308 bytes, and the synchronous `Send` rows
  measured within noise or slightly faster;
- generator time on a host of 300 requests with five behaviors each, 30 stream requests and 30 notifications (`ReportAnalyzer`, Release,
  median of ten builds): 66 ms for the host generator and 35 ms for the handler generator with the text emitters, 384 ms and 102 ms with
  the normalized `SyntaxFactory` emitters (OQ-66); with the whitespace built in, 109 ms and 48 ms on a warm compiler server (372 ms and
  93 ms before, measured the same way). Re-measured on 2026-11-27 with ten extra warm-up builds (OQ-71): 97 ms and 46 ms with
  `SyntaxFactory` and explicit trivia, 58 ms and 33 ms with the text emitters before 1fddbdd, 51 ms and 29 ms with the text emitters of
  decision 21 (raw results in the session scratchpad, `text-before/` and `text-after/`).

## Done: owner decisions 19 to 22 (2026-11-27)

Each code change is one commit, with build and tests green:

- **100bfe1, text emitters (decision 21 for OQ-71; decision 19 recorded):** every generator writes its source as text through `CodeWriter`
  (`src/Keryx.Analyzers/CodeWriter.cs`, the writer removed in 1fddbdd, recovered and extended with the layout rules the `SyntaxFactory`
  helpers had: blank lines between members, after a statement that ends with a block, the break after `=>`, one constructor parameter per
  line, switch sections, directives at column 0). `GeneratedSyntax` is removed and `GeneratedSyntaxTests` became `CodeWriterTests`. No
  snapshot changed; every source the test suite generates (734 distinct, on both target frameworks, plus three hosts of keywords, unusual
  type shapes, escaped keys and literals, and every kind above the jump-table threshold, built for the check only), the large host's 393
  sources and the samples' and benchmark host's 168 are byte for byte what `SyntaxFactory` wrote. Decision 5 ("Generated code is built with
  SyntaxFactory") and OQ-66's implementation are marked superseded.
- **OQ-69 (decision 19, recorded in 100bfe1):** accepted with no code change: a closed request base from a referenced assembly is
  treated, and named in KRX003, as abstract; the attribute lookup stays in case a compiler returns it.
- **febb1a6, publish pipelines that resolve nothing (decision 20 for OQ-70):** a publish pipeline whose handlers' invokers are all static
  and whose behaviors inject nothing has no context: its `RunHandlers` (and `RunHandlersAsync`) are static members of
  `private static class __NotificationN`, called as `__NotificationN.RunHandlers(notification, cancellationToken)`, with no
  `__notificationN` field and no `__CreateNotificationN`. The notification jump-table snapshots changed accordingly; new snapshots cover
  such a pipeline sequential and parallel, with and without behaviors, and the allocation tests add six 0 B rows. Measured in interleaved
  runs: typed `PublishTo1` and `PublishTo5` about 0.3 ns faster (linear and above the threshold), generic `PublishTo5` 3.03 to 2.74 ns,
  the other generic rows within noise, 0 B everywhere; generic `Publish<__Canon>` keeps its 2 and 35 tail calls and its code shrinks (392
  to 300 bytes linear, 2,856 to 1,468 above the threshold). Raw results in the session scratchpad, `oq70-before/` and `oq70-after/`.
- **Generic `Stream` at depth 0 (decision 22):** the 20 to 60 ns (3 to 9%) slowdown of generic `Stream` with no stream behaviors measured
  after the type patterns (6e7465a; cause not verified, code placement suspected) is tracked for the release and is on the list below; it is
  not investigated now. The docs sweep after the text emitters and OQ-70 recorded it and checked the ADR, the brief, open-questions.md,
  CONTEXT.md, the README, the samples' READMEs and the analyzer release notes against the code.

## Done: owner decisions 23 to 28 (2026-11-27)

One commit per pair of decisions, in the order they landed, each with build and tests green and each folding its decisions into the
ADR, the brief, open-questions.md, CONTEXT.md where a term changed, the README and this note:

- **7a94d0d, `KeryxHost` only where a host can run (decision 25 for OQ-61, decision 26 for OQ-62):** `build/Keryx.targets` (which
  `buildTransitive/` and `buildMultiTargeting/` import) defaults `KeryxHost` to `true` only when the project is an `Exe`/`WinExe`, a test
  project or an Android app (`AndroidApplication`) **and** targets `.NETCoreApp` 10.0 or later; a value the project sets still wins, so
  KRX031 now means an explicit `<KeryxHost>true</KeryxHost>` below `net10.0`, and its message says to target `net10.0` or stop setting the
  property. The README no longer tells `net8.0` or multi-targeting projects to set `false`. `KeryxHostPropertyTests` import the package's
  files from `obj/*.nuget.g.props`/`.targets`, where restore puts them, and gain rows for `net8.0`, `net48`, `net10.0` and `net11.0`
  executables and test projects, explicit values, Android apps (`net10.0-android`, `net8.0-android`, `AndroidApplication` set as the Android
  SDK leaves it, so the rows do not need the workload) and each inner and the outer build of a `net8.0;net10.0` test project. Checked by
  hand with the packed package: a `net8.0` console app referencing a `netstandard2.0` Keryx library builds (it did not before: KRX031); a
  `net8.0;net10.0` test project referencing it builds, with `AddKeryx()` generated in its `net10.0` build only; a `net10.0` app runs; a
  `net8.0` app with `<KeryxHost>true</KeryxHost>` gets KRX031.
- **98bcacd, `ExcludeHandler` names only notification handlers (decision 23 for OQ-59):** naming a request or stream request handler,
  referenced or the host's own, is the new host error KRX039 (the next free ID in the host range; KRX036 is a warning about an exclusion
  without effect, and this one is an error), reported on the attribute; the handler is not excluded and stays dispatched, and the exclusion
  is not also KRX036. There is no exception to KRX023 for hosts: a test swaps what a request handler does through the services it injects
  (ADR, Host control; README, Testing handlers). The tests that excluded request handlers now assert KRX039 (referenced request and stream
  request handlers, the host's own, a referenced one beside the host's KRX023 replacement, and one the host cannot resolve, which is KRX034
  since it is no longer skipped); the exclusion of a notification handler the host cannot resolve keeps its test.
- **98bcacd, no host KRX005 (decision 24 for OQ-60):** the host's cross-assembly KRX005, the `DuplicateHandlerInHost` descriptor and its
  hand-written-manifest test are removed; KRX005 is the analyzer's rule within one assembly. Duplicates inside one referenced assembly still
  leave the request undispatched, with no host diagnostic (the test says so).
- **4df2f3d, a fixed `IServiceProvider` field (decision 27 for OQ-63):** a pipeline context (request, stream, publish) whose behavior
  methods inject the unkeyed `IServiceProvider` holds it in a dedicated `ServiceProvider` field, assigned the provider the context is built
  with and never resolved, outside the numbered `ServiceN` fields; a context without such a behavior has no field, and a behavior that
  injects only the provider gives a static-handler pipeline a context. The model carries it as `ContextServiceProvider` (and slot
  `PipelineBehaviors.ServiceProviderSlot`); `ContextServiceModel` lost `IsServiceProvider`. A handler's injected `IServiceProvider` was
  already the provider directly (its factory passes `serviceProvider`); a keyed `IServiceProvider` is an ordinary keyed service and
  `IServiceScope` has no special case. Tests: a snapshot of request, stream and publish pipelines whose two behaviors each inject the
  provider (required and optional), a keyed provider beside the unkeyed one, a handler that injects both, and at run time every behavior and
  handler provider is the scope's; the allocation test's injecting behaviors also take the provider and still allocate 0 B.
- **4df2f3d, stable service numbering (decision 28 for OQ-64):** `PipelineBehaviors.ShareServices` numbers a context's services by an
  ordinal sort of (service type, then key: none first, then the key's literal text) instead of first use, so any edit that keeps the set
  keeps every name. `SharedServiceTests` replaces the renumbering test with one that asserts unchanged `ContextServices` and fields for a
  set-preserving reorder, and adds a test of the order itself. Snapshots that changed: the keyed `IClock` keys (`"earth"` before `"utc"`),
  the all-optional consumers (sorted by type) and the required-consumer one (the provider moved to `ServiceProvider`).
- **Docs sweep after OQ-59 to OQ-64:** the ADR, the brief, open-questions.md, CONTEXT.md, the README, the samples' READMEs,
  future-requirements.md and the analyzer release notes checked against the code after 7a94d0d, 98bcacd and 4df2f3d. The ADR's Alternatives
  considered gained the two designs OQ-63 and OQ-64 replaced (the provider as a numbered service, first-use numbering); the brief's rework
  summary names the three commits; future-requirements.md no longer says a host can exclude a request handler; the sample host README says
  the host default needs `net10.0` or later. No code or snapshot changed.

## Done: the full benchmark run (owner decision 32, 2026-11-27)

No code changed: the README's Benchmarks section (and these notes) were rewritten from one full local run of the comparison suite at
1652e50, built from a clean `git archive` copy with nothing else running, with the README's settings (IterationCount=15,
IterationTime=200ms, LaunchCount=1, WarmupCount=5): under the JIT (238 benchmarks, 25 min 29 s) and right after it under NativeAOT (215
benchmarks, MediatR's 23 n/a, 21 min 58 s), both exit 0, after `--verify` passed in both builds (238; 215 and 23 n/a). Every existing
table is refreshed, the real-world scenarios have three tables, and the NativeAOT section shows the NativeAOT times beside the JIT times.
The reports are in the session scratchpad (`bench-final/jit`, `bench-final/aot`); the allocations are the exact bytes per call from the
logs' `// GC:` lines, since the CSV reports round a column to KB once every row in it is 1 KB or more. The run found two open questions
(below): OQ-74, Keryx's `IMediator` rows with a scope per request pay for the forwarding registration's scope entry (360 B and 800 B per
publish scope, confirmed with a probe), and OQ-75, the benchmark behaviors' `typeof(T).Name` allocates under NativeAOT (96 B per behavior
row) while the direct call uses `nameof`. Generic `Stream` at depth 0 (decision 22) did not show its slowdown (open-questions-v1, "Generic
`Stream` at depth 0 is tracked for the release").

## Done: transient `IMediator`, `ISender` and `IPublisher` forwarders (owner decision 35, 2026-11-27)

OQ-74 is decided: `AddKeryx()` registers the three interfaces as transient factories that forward to the scoped `KeryxMediator`
(`TryAddTransient<IMediator>(static serviceProvider => serviceProvider.GetRequiredService<KeryxMediator>())`), so a scope still has one
mediator and resolving an interface adds no entry to it. The 34 Verify snapshots that contain `AddKeryx()` change in its doc summary and
the three registration lines only. `HostRuntimeTests` checks the lifetimes, one instance per scope behind all four service types,
different instances across scopes and scope validation from the root; a new allocation test asserts that a new scope resolving
`IMediator`, `ISender`, `IPublisher` or all four, or resolving one of them and then sending or publishing through a handler with a scoped
service, allocates the same as the same work starting from `KeryxMediator` (with the scoped forwarders, all four allocated 736 B per scope
against 376 B and every send and publish row 808 B against 448 B; a single interface resolved alone does not cross the scope's capacity
boundary and matches either way). A new test pins the trade-off found while doing it, OQ-76 (decided: decision 38 accepts it):
`ValidateOnBuild` no longer reports
a singleton that injects one of the interfaces, which fails when first resolved instead. 1,576 tests pass (788 per target framework).
Measured in decision 37's run (below): the `IMediator` rows with a scope per request now allocate what the typed rows allocate.

## Done: benchmark probe compiled out, `MessageName<T>`, real-world setup rules (owner decisions 33, 34 and 36, 2026-11-27)

- **OQ-72** (decision 33): the real-world setup is confirmed as implemented, including the behavior-scenario baseline that does the
  behaviors' work inline, the singleton SQLite connection, the separate notification-behavior pair and the Mediator parallel project; the
  rules are in the ADR's Benchmarks section ("Real-world setup rules"), beside OQ-51's. No code changed for it.
- **OQ-73** (decision 34): the builds BenchmarkDotNet makes (JIT and NativeAOT) have no verification probe. `Program.cs` sets
  `KeryxBenchmarksProbe=false` in its environment before BenchmarkDotNet builds; under it `Keryx.Benchmarks.Common` defines
  `KERYX_BENCHMARKS_NO_PROBE`, `Probe.Enabled` is a `const` `false` and `Probe.Hit()` is empty. `--verify` builds without it (JIT and the
  NativeAOT publish) and keeps counting; `Probe.EnsureCounting()` fails a verify run of a probe-less build. Checked with `--keepFiles`:
  BenchmarkDotNet's JIT build has `Enabled` as a literal and a one-`ret` `Hit`; its NativeAOT build has no `Probe` static constructor or
  static-base helper, and the baseline's `PingHandler.Handle` is 80 B of code against 128 B in the `--verify` publish, which keeps the
  class-initialization check, the field load and the branch. Enforced on every run since: `ComparisonBenchmark.Setup()` (the shared
  `[GlobalSetup]`) throws unless `Probe.IsCompiledOut()`, so the CI Dry jobs (JIT and NativeAOT) fail if the probe comes back; `--verify`
  calls `CreateSubjects()` instead.
- **OQ-75** (decision 36): `MessageName<T>.Value` in `Keryx.Benchmarks.Common` is the name every real-world logging behavior (Keryx,
  Mediator scoped, MediatR, Immediate.Handlers, ZeroAlloc.Mediator) and the baseline (with its concrete types) pass to `RequestLog`.
- `--verify`: 238 passed under the JIT (net10.0 and net11.0), 215 passed and 23 n/a in the NativeAOT publish; full Dry runs pass (JIT 271
  benchmarks, NativeAOT 242); 1,576 tests pass; no snapshot changed. Measured in decision 37's run (below).

## Done: the second full benchmark run (decision 37, 2026-11-27)

No code changed: the README's Benchmarks tables and notes were refreshed from a full local run of the comparison suite at 3575a50 (after
decisions 34 to 36), built from a clean `git archive` copy, with the README's settings, under the JIT and then NativeAOT, after
`--verify` passed in both builds (238; 215 and 23 n/a). Another session on the machine built, tested and benchmarked during the run, so
the five JIT classes it overlapped were run again on their own and the NativeAOT run went one class at a time, each waiting until no
other build, test or benchmark was busy and repeated when one started during it; every kept run had none (open-questions-v1, "Full
benchmark run", second run). What it shows: Keryx's `IMediator` rows with a scope per request allocate what its typed rows allocate
(OQ-74; 560 B and 1,336 B for the per-request publishes, against 920 B and 2,136 B before); under NativeAOT, without the probe, Keryx's
typed `Send` measures 1.40 to 1.41 ns at every depth and the direct call 1.34 to 1.35 ns (OQ-73); the NativeAOT behavior rows allocate
what they allocate under the JIT (OQ-75). It raised OQ-77: BenchmarkDotNet 0.15.8 cannot measure the direct call's NativeAOT `Publish`
to one handler with the job (its pilot reads 0 ns and throws), so that cell was from a run of that benchmark alone with a fixed
invocation count (decided since: decision 39, below, puts the count in the runner's config). The reports are in the session scratchpad
(`bench-final-2/jit`, `bench-final-2/aot`); a script checks that every README table row matches the generated tables.

## Done: OQ-76 and OQ-77 decided (owner decisions 38 and 39, 2026-11-27)

- **OQ-76** (decision 38): the trade-off of the transient forwarders is accepted, as MediatR's is: `ValidateOnBuild` does not report a
  singleton that injects `IMediator`, `ISender` or `IPublisher`, and with `ValidateScopes` it fails when first resolved. No code changed
  and no generator warning; the caveat stays in the ADR (Generated host, DI registration) and the README (Hosts), and
  `HostRuntimeTests.A_Singleton_Taking_A_Mediator_Interface_Passes_Build_Validation_And_Fails_When_Resolved` pins it.
- **OQ-77** (decision 39): `Program.cs`'s config gives the NativeAOT job of `PublishTo1.Baseline` a fixed invocation count,
  160,000,000 calls per iteration, which skips BenchmarkDotNet's pilot (`Comparison/FixedInvocationCount.cs`). BenchmarkDotNet 0.15.8
  has no per-case job hook, so it is an orderer, through which every benchmark case passes before it is built; it replaces that one
  case and computes logical group keys and the summary order from the original cases, so the row stays in its class's group and is its
  baseline. It leaves JIT jobs, jobs that are not `Throughput` (the Dry job) and jobs with `--invocationCount` given as they are.
  Proved: `PublishTo1` under NativeAOT with the README's settings, waiting for a quiet machine and watched throughout (no other build,
  test or benchmark ran), exit 0, 1 min 47 s; the Baseline row measured 0.0427 ns (0 B, ratio 1.02 against itself; the other rows'
  ratios against it), with 15 iterations of 160,000,000 calls each taking 187.6 to 190.5 ms (5.7 to 8.6 ms after the overhead), and
  the other eight rows on the usual pilot-chosen counts. Dry runs of `PublishTo1` under the JIT and NativeAOT still run one invocation
  per benchmark. The README's NativeAOT cell is now 0.04 ns (0.06 ns before). Build, 1,576 tests and `--verify` (238, net10.0 and
  net11.0) pass. The reports are in the session scratchpad (`oq77/aot-measured-1`, `oq77/dry-jit`, `oq77/dry-aot`).

## Done: a transient mediator over a scoped state (owner decisions 46 and 47, with 48, 2026-11-28)

`KeryxMediator` is a transient 32 B object (the provider and a lazily resolved `__state`); `AddKeryx()` registers it and `IMediator`,
`ISender` and `IPublisher` as `sp => new KeryxMediator(sp)`, and the pipeline contexts live in a scoped `KeryxMediator.__KeryxScopeState`,
one `object?` field per pipeline with a context, which every mediator of the scope shares and the first call that needs a context
resolves. Mediator identity is per resolve, contexts are per scope; a singleton that captures a mediator fails at its first context
use under `ValidateScopes` (decision 35 and OQ-74 superseded in part, decision 38 and OQ-76 changed in shape). Decision 47's slot cache
(four write-once slots and an overflow) was built and measured: 40 B less per scope with a context, but 2 to 4 ns slower on the
long-lived generic `Send` with behaviors in three interleaved rounds, so the per-field layout stays (OQ-78; decision 49 measured bounded
layouts above 32 pipelines with a context and kept it, below).
Measured (JIT, the README's job, against a run of the code before it): `RealWorldPingScopePerRequest` 448 to 192 B, 55.4 to 29.9 ns
typed and 67.4 to 34.8 ns through `IMediator` (the direct call 368 B, ZeroAlloc.Mediator 208 B); scopes that use one context 24 B more
and about 7 to 13 ns slower (the state's resolve); the long-lived rows unchanged within noise. `HostRuntimeTests`,
`HostAllocationTests` and `HostConcurrencyTests` pin the new guarantees (several mediators and several pipelines racing in one scope,
requests, streams and publishes, each state field holding its own pipeline's context); 41 snapshots change in the mediator and
`AddKeryx()` only, and one is new. Build, 1,582 tests and `--verify` (238 under the JIT, net10.0 and net11.0, on both variants and on
the final tree) pass. Details, numbers and how the runs were kept quiet: open-questions-v1, "The mediator is transient over a scoped state"; the reports are
in the session scratchpad (`rework-scope/state/`).

## Done: no handler registrations, static entries, KRX025 (owner decisions 42, 44 and 45, with 48, 2026-11-28)

`AddKeryx()` registers the mediator service types and the scope state only. In a host, the handler generator gives each own handler
with injected parameters an `internal static __keryx_InvokeAsync` that takes the services as parameters; its pipeline context holds
those services (`HandlerServiceN`, `Handler{i}ServiceN`) and calls it, so the mediator never constructs the host's handler classes. A
referenced handler is constructed by its context with `new` over the same resolutions. A handler class that implements `IDisposable`
or `IAsyncDisposable` is KRX025 (and a referenced one that became disposable through a base class is left out with KRX034). Decision
43 (sharing the handler's services with the behaviors' `ServiceN` fields) is the next step; until then a service both inject is resolved
twice per context. Bytes per scope, exact (probe and BenchmarkDotNet agree), before then after: `RealWorldBehaviorsScopePerRequest`
1,432 to 1,048 B, `RealWorldPublish5ScopePerRequest` 1,360 to 880 B, `RealWorldPublish1ScopePerRequest` 584 to 560 B, the publish
behavior pair 736 to 712 B and 1,512 to 1,032 B; everything else unchanged. Time (JIT, the README's job, typed then `IMediator`):
behaviors per scope 337 and 340 ns to 266 and 270 ns (ZeroAlloc.Mediator 247 ns), the publish to 5 handlers 563 and 573 ns to 405 and
402 ns (the direct call 446 ns, ZeroAlloc.Mediator 366 ns); the long-lived rows within noise, `RealWorldBehaviors` typed 121.0 to
122.5 ns over three interleaved rounds (one round beyond the error). 43 snapshots change (handler partials in a host gain the static
entry; contexts hold services instead of handlers; `AddKeryx()` loses the handler registrations and its summary changes; two diagnostic
descriptions and the KRX025 entry). Build, 1,606 tests and `--verify` (238, net10.0 and net11.0) pass. Details: open-questions-v1,
"Handlers are not registered"; the reports are in the session scratchpad (`rework-scope/handlers/`).

## Done: handlers and behaviors share a context's services (owner decision 43, with 48, 2026-11-28)

Each pipeline context resolves a (service type, key) once for its behaviors and its handlers together, by decision 9's rules and
decision 28's numbering (`PipelineBehaviors.ShareServices` with the handlers as consumers: in the handler model for a request or stream
pipeline, in the composition for a publish pipeline). The host's own handlers' static entries receive the `ServiceN` fields, a
referenced handler is constructed over them (a service only its constructor takes is a constructor local), and the `HandlerServiceN`
and `Handler{i}ServiceN` fields are gone. A transient dependency is one instance per context, shared by a notification's handlers or
a request's handler and its behaviors (accepted). Bytes per scope, exact (probe and BenchmarkDotNet agree), before then after:
`RealWorldPublish5ScopePerRequest` 880 to 816 B, the publish behavior pair 712 to 704 B and 1,032 to 960 B; everything else unchanged.
Time (JIT, the README's job, typed then `IMediator`): the publish to 5 handlers 397 and 398 ns to 311 and 314 ns (305 ns typed over
three interleaved rounds; the direct call 444 ns, ZeroAlloc.Mediator 364 ns; the deep dive projected 355 to 375 ns), with the
notification behavior 478 and 481 ns to 381 and 390 ns; the long-lived rows within noise (`RealWorldBehaviors` typed 121.5 to 122.2 ns
over three rounds; `SendSyncDepth0`/`8` and `PublishTo1` move between two levels in both trees). 18 snapshots change (field names and
counts, the static entries' arguments, context summaries) and one is new. Build, 1,612 tests and `--verify` (238, net10.0 and net11.0)
pass. Details: open-questions-v1, "Handlers and behaviors share a context's services"; the reports are in the session scratchpad
(`rework-scope/shared/`).

## Done: publish to 25, 50 and 100 handlers (owner decision 41, with 48, 2026-11-28)

The sync publish, the per-request publish (with Keryx's notification-behavior variant) and the async SQLite publish, sequential and
parallel, also go to 25, 50 and 100 handlers, for every subject with a publish API: fifteen classes (`PublishTo{25,50,100}`,
`RealWorldPublish{25,50,100}ScopePerRequest`, `RealWorldPublishBehavior{25,50,100}ScopePerRequest`, `RealWorldPublishAsync{25,50,100}`,
`RealWorldPublishParallel{25,50,100}`), with the subjects and n/a cells of their 5 handler counterparts. Because the scope state is not
bounded (OQ-78; decision 49 kept it so), the notifications are not in the benchmark host: each library has a fan-out project of its own
(`test/benchmark-subjects/Keryx.Benchmarks.FanOut.*`, seven projects), so no existing subject's generated code changes.
`test/benchmark-subjects/GenerateFanOut.cs` (a file-based C# program) writes those projects' code and the fifteen classes from one list, so
every subject has the same handlers; CI's Dry job runs it with `-- --check`. Every subject compiles and runs 100 handlers,
ZeroAlloc.Mediator included (under an extern alias in the runner); MediatR stays n/a under NativeAOT, its reason checked for the fan-out
containers. `--verify` passes 352 benchmarks under the JIT (238 before) and 317 in the NativeAOT publish (35 n/a); the Dry job of
`*Publish*` ran 190 (JIT) and 170 (NativeAOT) benchmarks. The existing rows are unchanged: in four probe runs of each tree, 183 of the 188
synchronous existing benchmarks read the same bytes per call in every run, and the other five (ZeroAlloc.Mediator's
`RealWorldPublish5ScopePerRequest` `IMediator` row once, and four SQLite query rows, Keryx's generic `RealWorldPublishAsync1` among them)
vary from run to run (by 15 to 120 B) within one tree, so the probe cannot tell a change there; the benchmark host's generated source is
byte-identical. Keryx's fan-out rows allocate 2,112, 3,712 and 6,912 B per request scope (ZeroAlloc.Mediator 2,760, 5,160 and 9,960 B; the
direct call 5,792, 12,360 and 26,280 B). No time was measured: the README's tables get the new columns from the next measured run (done
since: the third full
benchmark run, below). Build,
1,612 tests (one full run first failed an allocation test that passed on every re-run: OQ-80, decided since by decision 51) and
`--verify` pass; no snapshot changed.
Whether BenchmarkDotNet's NativeAOT pilot can measure `PublishTo{25,50,100}.Baseline` was not checked then (OQ-81; the third run's
pilot measured them, and decision 52 gives them fixed counts since). Details: open-questions-v1,
"Publish to 25, 50 and 100 handlers"; the reports are in the session scratchpad (`fanout/`).

## Done: the third full benchmark run (2026-11-28, at bdaf06f)

No code changed: every README Benchmarks table and its notes were refreshed from a full local run of the comparison suite at bdaf06f
(after owner decisions 41 to 46), built from a clean `git archive` copy, with the README's settings, under the JIT (352 benchmarks,
51 min 22 s of runs) and then NativeAOT (317, MediatR's 35 n/a, 69 min 53 s), after `--verify` passed in both builds (352; 317 and 35
n/a). Each class ran on its own after 30 s with no other build, test or benchmark busy and was watched every 3 s; nothing overlapped, so
no class was run again. The 25, 50 and 100 handler classes have their first tables (three per runtime view), and the notes on the
scope-per-request rows describe what the rework changed against decision 37's run and ZeroAlloc.Mediator. With a scope per request
(JIT, typed): `Ping` 29.9 ns and 192 B (55.1 ns and 448 B before; the direct call 49.9 ns and 368 B, ZeroAlloc.Mediator 50.0 ns and
208 B), the behaviors 268 ns and 1,048 B (328 ns and 1,408 B; ZeroAlloc.Mediator 250 ns and 928 B, still ahead), the publish to 1 and 5
handlers 144 and 316 ns with 560 B and 816 B (164 and 570 ns, 560 B and 1,336 B; ZeroAlloc.Mediator 126 and 364 ns), and 1,136, 2,240
and 4,615 ns with 25, 50 and 100 handlers (ZeroAlloc.Mediator 1,687, 3,322 and 6,956 ns); the long-lived rows within the run-to-run
spread. Under NativeAOT the pilot measured `PublishTo{25,50,100}.Baseline` (OQ-81's case did not occur). It raised OQ-82: under the JIT
Keryx's typed `Send` with a yielding handler measured 1.11 to 1.47 times the direct call in all six yielding classes, reproduced in a
re-run, while `IMediator` did not (decided below: the thread-pool hop). A script checks that each of the README's 22 tables (202 rows) is one of the generated tables.
Details: open-questions-v1, "Full benchmark run" (third run); the reports are in the session scratchpad (`bench-final-3/jit`,
`bench-final-3/aot`).

## Done: handler fields that cannot collide with generated members (owner decision 50, 2026-11-28)

The handler partial's field for each injected parameter, and the static entry's parameter for it, is `__keryx_p_<parameterName>`
(`__keryx_<parameterName>` before), a prefix no other generated member uses, so a parameter named `InvokeAsync` no longer collides with
a host's static entry `__keryx_InvokeAsync` (OQ-79, which was CS0102 in a host). Checking every generated member against the scheme
found one more collision: the constructor's parameters keep the handler method's names, so a parameter named like another one's field
hid it; the constructor now assigns its fields through `this.`. KRX015 is unchanged, and its description now names the scheme. A test
compiles a library and a host whose request, notification and stream handlers inject parameters named like the generated members, the
invokers' parameters, the handler method and keywords, and runs them through the host's contexts, the static entries and the public
constructors; another pins that KRX015 does not report such parameters. 15 snapshots change (the 14 handler partials with injected
parameters, renames and `this.` only, and the KRX015 description). No benchmark was measured: the benchmark hosts' generated sources are
the same as before once the rename is undone. Build, 1,618 tests and `--verify` (352, net10.0 and net11.0) pass. A handler class named
like a generated member still failed with CS0542, OQ-83, and one that inherited an accessible member named `InvokeAsync` or starting
with `__keryx_` got CS0108 in its generated partial, OQ-84 (raised by the review); both are decided (decisions 55 and 57, below).
Details: open-questions-v1, OQ-79 (at the end).

## Done: scope allocation probes that wait for two equal windows (owner decision 51, 2026-11-28)

The allocation tests that measure what a scope costs (`HostAllocationTests`' `ScopeProbe` and `HandlerProbe`, three tests) share one
helper compiled into their test hosts, `ScopeWindows.Measure`: it runs windows of 1,000 scopes until two consecutive windows allocate the
same and reports that window, and after 100 windows fails with the scenario and the last two windows' bytes (OQ-80). A new test checks
that failure with a scope whose allocation grows every time and a cap of three. The other allocation probes measure calls in one scope
and are unchanged. In 779 logged settlements, under 2 to 10 stray burners from a load-script fault, under 32 burners and with the
class run alongside the whole suite, every scenario settled after two or three windows on the same bytes as in every other run; the
third window is needed where a scenario first resolves a service type, whose first window carries the container's one-time cost of
that call site. Disabling the container's dynamic
engine changed no settled value, so OQ-80's inferred cause (measuring before the compiled call sites are in) cannot explain its one
failure, which the old probe did not repeat in 15 runs under load either; that is OQ-85 (decided since by decision 56, below). Build,
1,620 tests (repeated quiet and under load) and `--verify` (352) pass; no snapshot changed, no benchmark was measured. Details:
open-questions-v1, OQ-80 (at the end); the logs are in the session scratchpad (`oq80/`).

## Done: fixed NativeAOT invocation counts for the fan-out direct call (owner decision 52, 2026-11-28)

`Comparison/FixedInvocationCount.cs` now gives the NativeAOT `Throughput` jobs of `PublishTo25`, `PublishTo50` and
`PublishTo100.Baseline` fixed invocation counts as well as `PublishTo1.Baseline`'s (OQ-81): 115,000,000, 115,000,000 and 1,250,000 calls
per iteration, multiples of 16 near what the third full run's NativeAOT pilot chose (114,758,688, 115,062,864 and 1,252,912), so none of
them can hit OQ-77's 0 ns pilot failure. The rules are decision 39's: JIT jobs, the Dry job and a job with `--invocationCount` keep their
settings, and each case stays in its class's logical group as its baseline. Proved by a NativeAOT run of the three classes with the
README's settings after 30 s with no other dotnet process busy, watched every 3 s (nothing overlapped, nothing re-run), MSBuild node reuse
off: each exit 0, nine benchmarks; the Baseline rows show their `InvocationCount` (the others `Default`), ran no pilot, measured 0.66,
0.66 and 159 ns (the README's 100 handler cell moves from 160 ns) with ratio 1.00 and the other rows' ratios against them. Dry runs of
`PublishTo1`, `PublishTo25`, `PublishTo50` and `PublishTo100` under the JIT and NativeAOT run one invocation per benchmark with no
`InvocationCount`. Build, 1,620 tests and `--verify` (352, net10.0 and net11.0) pass; no snapshot changed. Details: open-questions-v1,
OQ-81 (at the end); the reports are in the session scratchpad (`oq81/`).

## Done: the typed `Send` with a yielding handler bisected (owner decision 53, 2026-11-28)

OQ-82 is closed with no code change. Four interleaved rounds of `SendYieldDepth0`, `SendYieldDepth3` and `SendUnitYieldTask`
(`Baseline`, `Keryx_Typed`, `Keryx_Generic`) ran under the JIT with the README's settings at 2c97e91 (before the rework), 737ffa7,
4599b45, 86794a7, bdaf06f (the fan-out runner) and 97df404 (HEAD), each from a `git archive` copy, the order rotating every round. Each
run waited for 30 s with no other dotnet process busy and was watched every 3 s; none of the 24 runs overlapped another process, and
MSBuild node reuse was off. The depth classes did not show the pattern at any commit: at HEAD typed measured 904 and 944 ns, `IMediator`
910 and 943 ns, the direct call 925 and 969 ns. `SendUnitYieldTask`'s typed row moved once, at bdaf06f, from 1,027 to 1,098 ns (means of
four rounds) to 1,198 and 1,195 ns at bdaf06f and HEAD, still below `IMediator` (1,222 to 1,277 ns at every commit); bdaf06f changed
only the benchmark runner. The generated typed paths and handler partials of the six yielding requests are byte-identical at all six
commits (bdaf06f's whole generated tree is 86794a7's), and `DOTNET_JitDisasm` shows the same Tier-1 code for `Keryx_Typed` and
`Keryx_Generic` in all three classes at each of them (embedded addresses and PGO counts masked). So the cause is the thread-pool hop
of `Task.Yield()`. The README keeps the third run's rows, and its notes give the bisect. Build, 1,620 tests and `--verify` (352,
net10.0 and net11.0) pass; no snapshot changed. Details: open-questions-v1, OQ-82 (at the end); the reports are in the session scratchpad
(`oq82/`).

## Done: bounded scope state layouts measured, per-field kept (owner decision 49, 2026-11-28)

OQ-78 is decided with no generator change. `KeryxContextPadding=true` (like `KeryxDispatchPadding`) compiles 40 more pipelines with a
context into the Keryx benchmark host (`ContextPadding.cs`: 14 requests, 13 streams and 13 notifications whose handlers inject one
service; 50 in all, every kind below 32 types), a 416 B scope state. On it, in `git worktree` copies, the generator emitted, above 32
pipelines with a context, an inlined read of slot 0 only with the rest in the create method (an overflow array, or pages), and pages of 16
fields allocated on first use (as a prototype and in the shape that would ship). Measured under the JIT with the README's job,
interleaved, three to six rounds per row set, each run after 35 s with no other dotnet process busy and watched every 3 s (one first run
overlapped the language server and was set aside; no measured row of a kept run overlapped), MSBuild node reuse off. The slot-0 read made
every pipeline but the first one a scope used 0.6 to 1.2 ns slower per long-lived call (typed `Send` 0.45 to 1.20 ns, typed `Publish` 0.75
to 1.53 ns). The pages kept the typed calls (0.46 against 0.44 ns) and saved 224 B in a scope whose contexts share a page (560 B against
784 B; up to 64 B more when a scope touches every page), but the long-lived generic `Send` lands on a slower level (0.5 ns or more up)
more often under them: over six rounds, the first pipeline's in four paged rounds against one per-field round (means 3.29 against 2.81 ns)
and another pipeline's in five against one (4.56 against 4.21 ns). `RealWorldBehaviors` generic was within round-to-round noise (rounds
127.0 to 131.0 against 128.5 to 133.1 ns, means 128.9 and 130.9, while the direct call, the same code under both, moved 1.2 ns). By
decision 49's rule the per-field layout stays at every size; the 25/50/100-handler benchmarks stay in their own host.
`HostConcurrencyTests` gains a race of 38 pipelines with a context in one scope (above the threshold), which every prototype passed; a
check that each scope starts empty and builds its own contexts was added after the prototypes were measured and passes on the kept layout.
Build, 1,622 tests and `--verify` (352, net10.0 and net11.0, and padded) pass; no snapshot changed. Details: open-questions-v1, OQ-78 (at the
end); the reports are in the session scratchpad (`oq78/`, `results.md`).

## Done: the dispatch-scaling benchmark code (owner decision 54, 2026-11-28)

`DispatchScale20`, `DispatchScale50`, `DispatchScale100` and `DispatchScale1000` (`Comparison/DispatchScaleBenchmarks.cs`) send the next
request of a 1,024-request sequence (`Comparison/DispatchScaleBenchmark.cs`, `DispatchSequence`: every type once plus random picks,
shuffled, from one fixed seed, so every library at a size sends the same sequence) through each library's generic entry point from the
long-lived scope: `Baseline` (the floor, a hand-written dispatch of Keryx's shape over the same types calling static handlers that are not
inlined), `Keryx_Generic`, `MediatorScoped_Generic`, `MediatorSingleton_Generic` (from the root), `MediatR_Generic` and
`ZeroAlloc_IMediator` (behind a caller-side dispatch: its `IMediator` has no generic `Send`; removed by decision 59, OQ-86, below);
Immediate.Handlers is n/a. Each size is one project per library (`test/benchmark-subjects/Keryx.Benchmarks.Dispatch{N}.*`, 24 projects
in `Keryx.slnx`, 20 since decision 59), written
with their project files, `test/Keryx.Benchmarks/DispatchScaleSubjects.props` and the classes by
`test/benchmark-subjects/GenerateDispatchScale.cs`, whose `-- --check` (which also checks that `Keryx.slnx` lists every project) CI runs in
the step that checks the fan-out files. Keryx's generic `Send` is the type-pattern switch at 20 and the index switch at 50, 100 and 1,000;
Mediator 3.0.2 looks up a `FrozenDictionary<Type, object>` of handler wrappers at every size; MediatR is reflection and n/a under NativeAOT.
`Probe.Hit(int)` counts per handler number and keeps the last one (`Probe.TakeLastHandler`), and `--verify` runs every subject over its
whole sequence and checks, call by call, that each request reached its own type's handler, then each handler's hits (crossing two
handlers' probe numbers in the `Dispatch1000.Baseline` and `Dispatch20.KeryxHost` subjects, two types that appear equally often, fails
it; the totals alone did not); `GenerateDispatchScale.cs -- --check` also fails on a `.cs` or `.csproj` file, folder or `Keryx.slnx`
entry under `Keryx.Benchmarks.Dispatch*` it does not write (without `--check` it deletes the files and folders):
376 comparison benchmarks pass under the JIT (net10.0 and net11.0), 337 under NativeAOT with 39 n/a. Build and 1,622 tests pass. Dry runs
of the four classes pass under the JIT (24 benchmarks, 42 s) and NativeAOT (20, 113 s, one native build of 107 s). The solution's clean
build went from 16 to 38 s (no-op 2.3 to 3.3 s; the 1,000-type ZeroAlloc.Mediator subject's generator is the longest project), the test
run from 48 to 52 s, CI's benchmark build from 16 to 33 s and the NativeAOT publish from 47 to 104 s. The README's tables for them come
with the measured run. The NativeAOT Dry job's `Allocated` column is not 0 B for some Keryx rows (720 B for
`DispatchScale1000.Keryx_Generic` in the first Dry run, 1,008 B for `DispatchScale100` and `DispatchScale1000` and 0 B for the others
in a rerun; MediatorScoped's 20-type row 3,192 B, then 8,048 B), and it is not Keryx's code: the Dry job's GC line covers one call made
after the measured one (BenchmarkDotNet's extra statistics iteration), not the first call, which builds the static type table (215,840 B
at 1,000 types, 29,720 B at 100); a NativeAOT probe of the same subjects (`GC.GetTotalAllocatedBytes(precise: true)` around each `Send`
of the seed-54 sequence, three runs) reads 0 B for every later call of Keryx and of the baseline at 100 and 1,000 types; and in the
alloc-check runs (102,400 calls per iteration) Keryx's GC lines equal the baseline's byte for byte at every size, 672 B per iteration
at 20 types and 1,008 B at 50, 100 and 1,000, the NativeAOT process's per-iteration floor: the runtime's finalizer thread trimming each
`ArrayPool<T>.Shared` the process has used while BenchmarkDotNet's allocation window is open (OQ-87, decided below). The measured run's
README tables take Keryx's bytes from the GC lines (the `tables.py` approach) and set them against the baseline's at the same size, not
from the rounded column.

## Done: the dispatch-scaling benchmarks measured (owner decision 54, 2026-11-28, at 5d005c2)

The four `DispatchScale` classes ran with the README's job (IterationCount=15, IterationTime=200ms, LaunchCount=1, WarmupCount=5) from a
clean `git archive` of 5d005c2 (`--verify` under the JIT: 376 comparison benchmarks pass), under the JIT and then under NativeAOT on its
own, one class at a time, every run exit 0. Before each class four `ps` samples 10 s apart had to show no dotnet-related process outside
the run busy (under 40% CPU in sum, none over 20%; language servers, other sessions' MSBuild and compiler nodes and the MCP servers
counted whenever they used CPU), a watcher sampled every 3 s during the run, and a class that such a process overlapped (over 20% CPU)
ran again: `DispatchScale50` three times under each runtime (the C# language server, another session's `VBCSCompiler`, the NuGet MCP
server), `DispatchScale20` and `DispatchScale100` twice under NativeAOT (the Claude desktop app, which the watcher's pattern also
caught); every reported number is from a run with no overlap. MSBuild node reuse, the MSBuild server and shared compilation were off.
No NativeAOT pilot failed, so no fixed invocation count was needed and the harness did not change. The README's "Send across 20, 50,
100 and 1,000 request types" has a table per size with the JIT and NativeAOT rows and notes, the bytes exact from the GC lines (the
`tables.py` approach; under NativeAOT the 0 B rows' GC lines show 672 or 1,008 B over one iteration's 2.4 to 41.8 million calls, the
floor's too, OQ-87's process floor, explained below). Keryx allocates 0 B per call at every size under both runtimes. Below
`DispatchThreshold`
(20 types, the type-pattern switch) it measures 4.34 ns under the JIT against the floor's 3.85 ns; above it (50, 100 and 1,000 types, the `FrozenDictionary` index
switch) 10.5, 12.3 and 24.9 ns against 8.94, 10.3 and 13.2 ns. Under NativeAOT it is 9.4 to 12.7 ns above the floor at every size
(13.9 against 3.97 ns at 20 types, 35.8 against 23.1 ns at 1,000). From 20 types (type switch) to 50 (index switch) the floor goes
from 3.85 to 8.94 ns under the JIT and from 3.97 to 21.7 ns under NativeAOT; these sizes change the shape and the number of types
together, so they do not show how much of that step is the shape (Mediator singleton, the same lookup at every size, also rises, 16.7
to 19.7 ns and 17.1 to 21.9 ns). Mediator singleton measures 16.7 to 33.7 ns (JIT) and 17.1 to 82.3 ns (NativeAOT), 0 B, faster than
Keryx only under NativeAOT at 50 types (21.9 against 32.7 ns); Keryx's is the fastest generic entry point at every other size and
runtime; Mediator scoped 72.1 to 233 ns and 91.3 to 296 ns with 64 B and 48 B; MediatR 68.6 to 189 ns with 261 to 264 B
(n/a under NativeAOT); ZeroAlloc.Mediator behind the hand-written dispatch 22.6 to 150 ns and 53.8 to 148 ns with 24 B (a row
decision 59 removed, below). Not
investigated, and noted in the README: Keryx's ratio to the floor at 1,000 types under the JIT (1.89, against 1.13 to 1.20 below), its
constant gap under NativeAOT, and ZeroAlloc.Mediator's jump at 1,000 types. No new open question. Nothing was committed by the run;
the reports, logs and `ps` traces are in the session scratchpad (`dispatch-scaling/jit`, `dispatch-scaling/aot`).

## Done: KRX015 on handler class names, handler classes derive from `object` (owner decisions 55 and 57, 2026-11-28)

KRX015 also reports a handler class whose own name is `InvokeAsync` or starts with `__keryx_` ("is named like a member Keryx generates in
handler classes; rename it"), which failed with CS0542 in its generated partial (OQ-83). KRX007 also reports a handler class or record
class whose base class is not `object`, naming the base; interfaces stay allowed. That closes OQ-84 (an inherited member named like a
generated one, CS0108) and a handler class deriving from another, and replaces KRX007's base-constructor rule; required members can only
be declared now. Both apply in libraries and hosts, and the handler generator skips such handlers. No sample or benchmark subject had a
handler class with a base class; the tests that had one are updated (a referenced handler whose base class became disposable is now one
whose interface did). New tests cover the four class names in a library and a host, other names that are not reserved, every kind of base
class (a referenced assembly's included), an unresolved base (the compiler's CS0246 only) and the allowed shapes. One snapshot changes
(`Reports_Every_Rule_With_Its_Message`: the two descriptors and two new diagnostics); no generated source changes, so nothing was
measured. Build, 1,684 tests, `--verify` (376, net10.0 and net11.0) and both generators' `--check` pass. Details: open-questions-v1, OQ-83
and OQ-84 (at the end).

## Done: scope probes report window sequences on failure (owner decision 56, 2026-11-28)

`ScopeWindows.Measure` returns every window's bytes in order, ending with the two equal windows, and `ScopeProbe` and `HandlerProbe`
return each scenario's sequence. The three tests that compare scenarios give every comparison the sequences of the scenarios it compares
as its failure reason, for example `windows of 1,000 scopes: publish: two mediators: 480,000 B, 480,000 B; publish: KeryxMediator:
448,040 B, 448,000 B, 448,000 B` (from a forced failure in a scratch copy), so a recurrence of OQ-80's one failure shows which windows
carried the extra bytes and whether they repeated; its cause stays unknown. The sequence's array is allocated before the first window
and copied after the last, and three runs on each target framework before and after the change settled every scenario on the same bytes.
No assertion, snapshot or generated source changed, and nothing was benchmarked. Build, 1,684 tests, `--verify` (376, net10.0
and net11.0) and both generators' `--check` pass. Details: open-questions-v1, OQ-85 (at the end).

## Done: ZeroAlloc.Mediator n/a in the dispatch-scaling benchmarks (owner decision 59, 2026-11-28)

ZeroAlloc.Mediator's `IMediator` has a `Send` overload per request type, chosen at compile time, and no generic entry point, so it is n/a
in the dispatch-scaling scenarios, as Immediate.Handlers is (OQ-86 decided). `GenerateDispatchScale.cs` no longer writes the
`ZeroAlloc_IMediator` benchmark of the four `DispatchScale` classes, the `ZeroAllocDispatch.cs` caller-side dispatch or the four
`Keryx.Benchmarks.Dispatch{20,50,100,1000}.ZeroAllocMediator` projects (deleted, with their `Keryx.slnx` entries, their extern aliases in
`DispatchScaleSubjects.props` and `Library.ZeroAllocDispatch`); the baseline's dispatch is unchanged. The README's four tables keep a
ZeroAlloc.Mediator row marked n/a with the reason; the other rows' numbers stay from the run at 5d005c2, since their code did not
change, and nothing was measured. `--verify` passes 372 comparison benchmarks under the JIT (net10.0 and net11.0, 376 before) and 333
in the NativeAOT publish with 39 n/a (337 before); build, 1,684 tests and both generators' `--check` pass. Details: open-questions-v1,
OQ-86 (at the end).

## Done: the NativeAOT benchmark process's allocation floor (owner decision 60, 2026-11-28)

The 672 B (20 request types) or 1,008 B (above) that BenchmarkDotNet's NativeAOT GC lines show for rows that allocate nothing are not in
the measured code (OQ-87 decided). BenchmarkDotNet 0.15.8's GC-stats iteration ends its forced collections with a `GC.Collect()` and
then reads `GC.GetTotalAllocatedBytes(precise: true)`, which counts every thread, around the benchmark's calls. That collection queues
the `Gen2GcCallback` finalizer of every `ArrayPool<T>.Shared` the process has used, and the finalizer thread runs each pool's `Trim`
inside the window, 336 B apiece (a `GCMemoryInfo` read and a `ConditionalWeakTable` enumerator). BenchmarkDotNet's own code uses two
pools (`char` and a reference-type pool, 672 B), and a `FrozenDictionary` adds `ArrayPool<int>` (1,008 B): the floor's and Keryx's type
table from 50 types and Mediator's at every size. Under the JIT `MeasureWithGc` is compiled at its one call, after the collections, so
the trims end before the first read. The source was found with lldb in the NativeAOT benchmark executable that BenchmarkDotNet kept
(breakpoints on every allocation helper during the window show only the finalizer thread's trims; one stop at `MeasureWithGc`'s entry,
which holds the benchmark's thread, takes the GC line to 0 B in every run) and a scratch harness that repeats the iteration (336 B per
pool under NativeAOT, 0 B once it waits for pending finalizers); an `EventListener` gets `AllocationTick` under NativeAOT, but only
every 100 KB and without type names, which cannot show 336 B. BenchmarkDotNet's `FinalizerBlocker`, an undocumented unit-test hook
behind an environment variable that would hold the finalizer thread across the window, stays off: turned on, under NativeAOT it puts
1,568 B in the window in most rows instead. Nothing in Keryx changed. In the README the dispatch-scaling note and the
NativeAOT notes say where the bytes come from, and six NativeAOT cells of the real-world publish to 100 handlers, where an iteration has
about 1,400 calls and the floor moved BenchmarkDotNet's rounded column by 1 B, now show the GC lines less the floor: Mediator's four
116,001 B as 116,000 B and ZeroAlloc.Mediator's static class's two 123,201 B as 123,200 B. Allocation runs only, no timing, each after
the quiet check; build, 1,684 tests, `--verify` (372, net10.0 and net11.0) and both generators' `--check` pass. Details: open-questions-v1,
OQ-87 (at the end).

## Done: where Keryx's generic `Send` spends its time in the dispatch-scaling benchmarks (owner decision 58, 2026-11-28)

Decision 54's run showed Keryx's generic `Send` a constant 9 to 13 ns above the hand-written floor under NativeAOT and 1.89 times it at
1,000 types under the JIT. Read from both runtimes' code and measured hop by hop in the benchmark runner (OQ-88): at 1,000 types neither
the JIT nor ILC inlined `ArgumentNullException.ThrowIfNull(request)` into the generic `Send`, so every call made that call. Generic `Send`
and `Stream` now check with `if (request is null) { throw __RequestIsNull(); }` (the same exception, from a non-inlined helper, so the
JIT code on a request's path up to 100 types is unchanged), and in an interleaved before/after run Keryx measured 23.1 ns against
27.6 ns under the JIT at 1,000 types (the floor 13.1 ns), the other sizes and NativeAOT within noise. The rest is outside the generated
code: the caller's resolution of the generic virtual `IMediator.Send<TResponse>` (1.6 to 2.7 ns where measurable), and under NativeAOT a
second call, from Keryx's arm to the handler, because ILC does not inline a handler that makes a call (these handlers called the
verification probe; OQ-89, since decided, below); the JIT inlines them. Inline sections in place of the arms were generated and measured,
and rejected under the JIT, which zeroed a frame of results on every call (10.1 against 4.4 ns at 20 types); under NativeAOT they
measured 6.97 against 13.2 and 13.4 ns (OQ-90, since decided by owner decision 66: the 10.1 ns was measured with the first version of the
null check, and re-measured without the probe call and with the shipped null check the sections are slower than the arms under NativeAOT,
and under the JIT the same as the arms at 20 types and slower in the comparison host's generic `Send`; the arms stay, below). One new
test (a null request throws what `ThrowIfNull` throws, on both sides of the threshold, for `Send` and `Stream`); the 44 host mediator
snapshots changed in the two null checks and the helper, each checked by script against its committed version. The README's four
dispatch-scaling tables are the new run's (every row), with notes on each cost; the comparison rows whose generated `Send` or `Stream`
changed measured the same before and after. Build, 1,692 tests, `--verify` (372, net10.0 and net11.0) and both generators' `--check`
pass. Details: open-questions-v1, OQ-88 (at the end).
The review of the step (2026-11-29) compared the JIT code of `Send<int>` at 50 types too (the same on a request's path), ran the JIT
`DispatchScale50` pair twice more (Keryx 10.4 → 11.6 and 10.7 → 9.92 ns, the same code at other addresses), quoted only the runs
nothing overlapped for the hop-by-hop probes, measured the inline sections under NativeAOT (OQ-90) and raised OQ-89 (the probe call).

## Done: the benchmark builds drop the verification probe's calls (owner decision 62, 2026-11-29)

OQ-89: `Probe.Hit()` and `Probe.Hit(int)` are `[Conditional("KERYX_BENCHMARKS_PROBE")]`, and `test/benchmark-subjects/Directory.Build.props`
defines the symbol for every subject and `Keryx.Benchmarks.Common` (the projects that call the probe) unless `KeryxBenchmarksProbe=false`,
which the runner sets before BenchmarkDotNet builds; the symbol replaces `KERYX_BENCHMARKS_NO_PROBE`. No subject source changed and both
generators' `--check` pass unchanged. BenchmarkDotNet's JIT and NativeAOT builds have no `Probe::Hit` call in their IL (7,132 in the
runner's own build, which `--verify` runs and which keeps every count), and in ILC's object every arm of Keryx's generic `Send` in the
dispatch-scaling hosts is now the handler's body, where at 68f4e36 each called the handler. Every comparison benchmark's setup also fails
when a loaded subject was compiled with the symbol (assembly metadata from `test/benchmark-subjects/Directory.Build.targets`), checked
both ways with JIT and NativeAOT Dry runs. Measured as before/after pairs (68f4e36 and 68f4e36 with the change, two `git worktree`
copies) under the measurement rule, on a machine in use, counting a measurement only when nothing overlapped the benchmark process it
came from; after the review four classes whose pairs' measurements were 16 minutes to two hours apart ran again as adjacent pairs, and
`tables.py pairs` now fails on a gap over 15 minutes (every pair 3 to 12 minutes apart). Under NativeAOT Keryx's generic `Send` went
from 13.2 to 4.65 ns at 20 types (the floor 4.03 ns) and to 0.90 to 0.99 times the floor at 50, 100 and 1,000 types; the direct call's
synchronous `Send` went from 1.38 to 0.49 ns, Keryx's typed one at depth 0 from 1.44 to 0.56 ns, its `IMediator` one from 3.22 to 2.73
and 2.86 ns at depths 0 and 8, and Immediate.Handlers' by 1.6 to 2.1 ns; the other NativeAOT pairs (`PublishTo1`, `RealWorldPing`,
`RealWorldBehaviors`, `StreamDepth0`) and the JIT pairs (`SendSyncDepth0`, `DispatchScale20`, `DispatchScale1000`, `RealWorldPing`) did
not move. Every other comparison class ran on the changed copy under NativeAOT, and the README's NativeAOT tables, its dispatch-scaling
NativeAOT columns and their notes are that run (the JIT tables stay). No test or snapshot changed; build, 1,692 tests, `--verify` (372
under the JIT, net10.0 and net11.0; 333 and 39 n/a in the NativeAOT publish) and both generators' `--check` pass. Details:
open-questions-v1, OQ-89 (at the end).

## Done: hosts intercept their own calls (owner decision 61, 2026-11-29)

In a host, the host generator intercepts its own calls of `ISender.Send<TResponse>`, `ISender.Stream<TItem>` and
`IPublisher.Publish<TNotification>` through an `ISender`, `IPublisher` or `IMediator` receiver whose argument's static type (before its
conversion) has a typed overload on `KeryxMediator`, with C# interceptors: one non-generic interceptor per (method, type argument,
argument type), carrying every call's versioned `[InterceptsLocation]`, in a `file static class KeryxInterceptors` in `Keryx.Generated`
with a `file` `InterceptsLocationAttribute` (`src/Keryx.Analyzers/Hosts/InterceptedCalls.cs`, `HostEmitter.Interceptors.cs`). When the
receiver `is KeryxMediator` it calls the typed overload (`Unsafe.As` for a class, an unbox for a struct); otherwise the original interface
call. Not intercepted: a `KeryxMediator` receiver or one of another type (an interface derived from `ISender`, a type parameter), an
argument typed as an interface or a base, an argument after a user-defined conversion, a type the host does not compose, a type argument
the file cannot name, a call in an expression tree (a lambda or a query over `IQueryable`); libraries' calls stay generic. The call
candidates check the parse options for the namespace first, so a library or an opted-out host does no semantic work per call, and the
interceptors depend on a projection of the host model to its typed overloads, so a location-only edit leaves them cached.
`build/Keryx.targets` defaults the new `KeryxInterceptCalls` to `true` and adds `Keryx.Generated` to `InterceptorsNamespaces` in a host
unless it is `false`; `build/Keryx.props` makes it compiler visible; the generator emits nothing when it is `false` or the parse options'
`InterceptorsNamespaces` lacks the namespace (only that feature: `InterceptorsPreviewNamespaces` alone is CS9137). 39 new tests per target
framework (`Hosts/InterceptorTests` with one new snapshot, three incremental tests, 13 build-files cases); no existing snapshot changed;
the sample host has five intercepted calls, keeps one generic call per method and checks under the JIT that its intercepted `Ping` took
the typed overload. `SendSyncDepth0.Keryx_Intercepted` calls an `AggressiveInlining` wrapper in the Keryx host subject whose
`mediator.Send` the host intercepts; `--verify` fails under the JIT unless that call site is intercepted. Measured as before/after pairs
(1c6b9f4 and 1c6b9f4 with the change, two `git worktree` copies, per-case overlap rule): under the JIT 0.32 to 0.38 ns (the README shows
the median, 0.38) against the typed overload's 0.00 and `IMediator`'s 2.46 to 2.49 ns; under NativeAOT 1.91 and 1.92 ns against 0.52 to
0.59 and 2.65 to 2.98 ns, since ILC tail-calls the interceptor, whose fallback keeps a frame (OQ-91; in BenchmarkDotNet's build ILC had
inlined it with a saved register pair; decided by owner decision 65, below). The README's synchronous
`Send` tables have the intercepted row (depth 0). The review fixes leave the benchmark host's generated interceptors byte for byte the
same, so the measurements stand. Build, 1,770 tests, `--verify` (373 under the JIT, net10.0 and net11.0; 334 and 39 n/a in the NativeAOT
publish) and both generators' `--check` pass. Details: open-questions-v1, "Hosts intercept their own calls" (at the end).

## Done: generic `Publish`'s null check checked (decision 64, 2026-11-30)

Generic `Publish<TNotification>` still throws `new ArgumentNullException(nameof(notification))` in the method itself, the shape whose
cold block made the JIT save and restore a register in `Send` (decision 58). A scratch harness with hosts of 20 and 40 notification types
(the `JumpTableDispatchTests` shape, both sides of the threshold) and the benchmark host as built (10 notification types in generic
`Publish`, below the threshold, no dispatch or context padding; `PublishTo1`'s `Pinged1` among them) was built as it is and with a
non-inlined `__NotificationIsNull()` helper, from two `git worktree` copies. The Tier 1 code (`DOTNET_JitDisasm`) and ILC's code of
`Publish<__Canon>` have the same prolog and the same instructions in both in every host; only the throw block differs (68 bytes under
the JIT). At 20 and 40 types it is the trailing block and the path keeps its offsets; in the benchmark host the JIT places it after the
first arm, so with the helper the later arms sit 0x44 bytes earlier. So nothing changed: no code, no snapshot, no README number, and no
benchmark was run. Details and the saved listings: open-questions-v1, OQ-88 (its last update).

## Done: OQ-90 closed, the dispatch arms kept (owner decision 66, 2026-11-30)

Generic `Send` keeps its non-inlined arms under the JIT and NativeAOT alike: no inline `Unsafe.BitCast` sections and no `PublishAot`
variant. The decision rests on decision 63's re-measurement at dccae16 (nothing new was measured): under NativeAOT the sections
measured 4.84 ns against the arms' 4.46 and 4.49 ns at 20 types and 5.60 to 5.65 against 2.60 to 2.90 ns for the comparison host's
generic `Send` in `SendSyncDepth0` and `SendSyncDepth8` (ILC builds each inlined core's result in a stack frame it zeroes on every
call), under the JIT 3.93 to 4.63 against 2.55 to 3.04 ns in those two and the same as the arms at 20 types; and BenchmarkDotNet's
NativeAOT toolchain sets `PublishAot` only in its generated project, so a switch on it would not have reached the benchmark hosts. The
reasons the re-measurement contradicted are rewritten (decision 58's 10.1 against 4.4 ns under the JIT, measured with the first null
check, and "faster under NativeAOT", measured while the probe call was there): the ADR's status (the thirtieth amendment's sentence and
a thirty-fourth amendment), Generic entry points and Alternatives considered, the `<remarks>` of `WriteDispatchArm` in `HostEmitter.cs`
(a comment), the README's dispatch-scaling note, handoff.md and OQ-88's line. No generated code or snapshot changed. Build, 1,770
tests, `--verify` (373 under the JIT, net10.0 and net11.0; 334 and 39 n/a in the NativeAOT publish) and both generators' `--check`
pass. Details: open-questions-v1, OQ-90 (at the end).

## Done: the interceptors inline (owner decision 65, OQ-91, 2026-11-30)

Each generated interceptor is `[MethodImpl(MethodImplOptions.AggressiveInlining)]` and makes its interface-call fallback through a
non-inlined private helper of the same `file static class` (`__Send0Fallback(sender, request, cancellationToken)`, `__Stream0Fallback`,
`__Publish0Fallback(publisher, notification, cancellationToken)`), the same call with the same arguments and type argument
(`HostEmitter.Interceptors.cs`). No behavior, diagnostic or public API change. ILC's object code (a BenchmarkDotNet NativeAOT Dry build
with `--keepFiles`, and a plain NativeAOT publish) and the JIT's Tier 1 code show the fast path inlined into
`SendSyncDepth0.Keryx_Intercepted` with no saved registers; only the helper saves callee-saved registers. The listing OQ-91 was raised
on was of a plain publish; in BenchmarkDotNet's build (`IlcOptimizationPreference=Speed`) ILC had already inlined the interceptor, with
one saved pair. Measured as adjacent before/after pairs (a210ba5 and a210ba5 with the change, two `git worktree` copies, the README's job,
two rounds per runtime, each case's two sides from one attempt pair nothing overlapped): under NativeAOT 1.90 → 1.49 and 1.89 → 1.51 ns, the
typed overload 0.51 ns; under the JIT 0.33 → 0.31 and 0.32 → 0.32 ns, the typed overload 0.00 ns; 0 B. The gap to the typed overload does
not close under NativeAOT: about 1 ns stays, where ILC builds the inlined fast path's `ValueTask<int>` on the stack with narrow stores and
one 16-byte load (accepted by owner decision 67, OQ-92, decided). The interceptor snapshot changed only by the attributes, the fallback
calls and the helpers; the intercepting host's test, the sample host and `--verify` no longer depend on the interceptor's own frame (a stack
trace's text leaves out an `AggressiveInlining` method), and two tests check another receiver's path: that each intercepted call reaches it
from the fallback helper, and that its exceptions and a `null` argument come through unchanged and synchronously. The README's intercepted
rows and notes are the new numbers. Build, 1,772 tests, `--verify` (373 under the JIT, net10.0 and net11.0; 334 and 39 n/a in the NativeAOT
publish) and both generators' `--check` pass. Details: open-questions-v1, OQ-91 (at the end).

## Done: OQ-92 closed, the NativeAOT gap accepted (owner decision 67, 2026-11-30)

The about 1 ns between an intercepted `Send` and the typed overload under NativeAOT (1.49 and 1.51 against 0.51 ns, measured for decision 65) stays. ILC builds the inlined fast path's `ValueTask<int>` on the stack with narrow stores and one 16-byte load, two other shapes of
the interceptor gave identical code, and the intercepted `Send` is still 1.1 to 1.2 ns faster than `IMediator.Send`, so the gap is
treated as a matter of ILC's code generation, not the generator's. No code, snapshot or benchmark changed and nothing was re-measured.
The ADR (a thirty-sixth amendment; the thirty-fifth amendment's sentence, Mediator and Benchmarks say the gap is accepted), the
README's note on the intercepted row, handoff.md and OQ-91's line say so. Build and 1,772 tests pass. Details: open-questions-v1, OQ-92 (at
the end).

## Planned: static containers and instance handler classes (owner decisions 69 to 81, 2026-12-01)

The owner decided on 2026-12-01 to support two more handler shapes, both additive: a **static container** (a `static partial` class
whose static handler injects services, with a generated nested `Invoker`; KRX014 lifted) and an **instance handler class** (an
instance `Handle` with constructor injection, built by its pipeline context once per scope and pipeline). The research is in the session
scratchpad's `instance-handlers.noindex` folder; the decisions are recorded in open-questions.md ("Static containers and instance handler
classes") and the design is in the ADR (thirty-eighth amendment; Handlers, Instance handler classes; Diagnostics;
Generated pipeline shape; Mediator; DI registration; Cross-assembly discovery; Performance contract). The steps of this run, in order:

1. **Spec** (done, docs only): the ADR, open-questions.md (the Decided entry, OQ-93 to OQ-104 Open with their interim choices),
   CONTEXT.md (static container, `Invoker`, instance handler class; handler, handler class, invoker, pipeline context, scope state),
   this section and handoff.md. No code, test or snapshot changed.
2. **Static containers** (decisions 69 to 71; done, 2026-12-01): KRX014 retired (descriptor, `HandlerAnalysis`, the release notes' entry,
   its _Remove `static`_ fix and that fix's test and snapshot); `HandlerEmitter.WriteInvokerClass` writes the nested `public sealed class
   Invoker` (`internal` with internal members when the signature is not effectively public) with `[GeneratedCode]` at type level, the
   `__keryx_p_` fields, the constructor with keys and defaults and `this.` assignments, the instance `InvokeAsync` and the `[KeryxHandler]`
   entry, in every assembly, and the static entry on the container in a host (`HandlerModel.HasInvokerClass`); KRX015 for a member named
   `Invoker` (field, property, method or non-generic nested type) or a container named `Invoker` in a static container whose handler
   injects services (OQ-96), not where no `Invoker` is generated nor for a generic nested `Invoker<T>`; the host names a referenced
   `Invoker` by its container (OQ-100): the scan records the container (`ReferencedHandlerModel.Container`, `ProjectionDataVersion` 4),
   `ExcludeHandler` matches either, KRX009 names `Container.Handle`, the handler order's tie break uses `HostHandlerModel.SortName`;
   `ExcludeHandler` naming the host's own `Invoker` is KRX039 like naming the container (OQ-105, raised), and a handler named by both the
   container and its `Invoker` uses both exclusions (no KRX036; KRX039 on each for a request handler). The KRX001 code fix's new file for a
   top-level request holds a `public static partial class` (from step 6, since it needs nothing else). Non-static handler classes generate
   the same text as before (every existing handler snapshot unchanged). Tests: two handler-generator snapshots (library; host with internal
   cases), analyzer tests (a static container may inject; KRX015 `Invoker` positive and negative, a generic nested `Invoker<T>`, and the
   generated `Invoker` seen by the analyzer; `Reports_Every_Rule_With_Its_Message`), incremental tests (a static container's `Invoker`
   output Modified only by its own signature edit, Cached or Unchanged on a body edit), `HandlerRuntimeTests` (every return shape and the
   compiled `[KeryxHandler]` and constructor metadata on an `Invoker`), `HostAllocationTests` (0 B per call and the per-scope bytes of the
   host's own static container with a service), `HostRuntimeTests` (own containers through the static entry and referenced ones through
   their `Invoker`, per scope, in two scopes; unit tests constructing `Invoker`s in C#; the OQ-79 odd parameter names as static containers,
   one named `Invoker`) and `CrossAssemblyTests` (a referenced static container composes to the same host text as the non-static class, but
   for the class it constructs, and runs the same; KRX009, the handler order and `ExcludeHandler` by container, `Invoker` or both,
   referenced and own; a test host constructing an app host's `Invoker`). Samples: the order operations and `RecordPlacedOrder` are static
   containers, `AuditOrderEvents` keeps the non-static shape, the host's `PrintPlacedOrder` is a static container, and `Ping` a static
   container without services. The host of `main` (7c600e7, whose host generator is v0.1.0's) was built against the new
   `Keryx.Samples.Orders` and passed its scenario, generating the same `KeryxMediator` as this branch. Build, 1,858 tests, `--verify` (JIT
   373, NativeAOT 334 and 39 n/a), both generators' `--check`, the samples' build and runs and their NativeAOT publish and runs pass.
   Nothing measured.
3. **Instance handler classes, rules, partials and host construction** (decisions 72 to 75, 78 and 80, with the KRX026 and KRX002 fixes
   of step 6; done, 2026-12-01). What shipped: `HandlerAnalysis` makes an instance `Handle` in a class beside a request a candidate
   (`IsBesideRequest`; not a message type's own method, nor one on the type that nests the request), with KRX001 covered by
   `RequestsCoveredBeside` (OQ-101's interim; the static clause unchanged); KRX002 asks for `private` only, and its fix keeps the method
   static or instance; new KRX026 (on the parameter, not on one KRX013 already reports, OQ-108) with _Move to the constructor_
   (`MoveToConstructorCodeFixProvider`: a new or existing primary constructor, before its optional parameters, or an ordinary
   constructor and a `private readonly` field, created for a `record class`; not offered when the name is taken, declared or inherited, for
   a positional record, or when another constructor or a derived class calls the target); `AnalyzeInstanceClass`: KRX007 for no or several
   non-private constructors, a protected one, a non-public one outside a host, `abstract`, `required` members declared or inherited
   (OQ-102's interim) and a positional record; KRX013 (`ref`/`in`/`out`/`params`, ref struct or pointer, `CancellationToken`), KRX016
   (public outside a host, at least internal in one) and KRX018 on its parameters; KRX015 on accessible inherited names and on a base
   handler class's `InvokeAsync`; a base class allowed (static handlers keep the object-only rule, whose message now says so); KRX025 still
   reported for instance handler classes until step 5 (OQ-106). The handler model has `Instance` and `ConstructorAccess`; the generated half
   is the instance `InvokeAsync` with `[KeryxHandler]` only for a public constructor over effectively public types (OQ-103's interim). In a
   host, `HostModelFactory` gives an own instance handler the referenced-handler path (constructor parameters as services, held only when a
   behavior shares them), `Shared` for a parameterless one (`__SharedHandler{n}` holders with an explicit static constructor, numbered over
   the shared classes in ordinal order, OQ-97's interim; no context for a pipeline that needs nothing else), referenced instance handlers by
   OQ-99's interim rule (`IsInstanceHandlerClass`), KRX034 on a referenced instance handler's base chain, a publish context that builds its
   instance handlers in its constructor (OQ-107's interim, until step 4's lazy construction), and `AddKeryx()`'s summary names instance
   handler classes when the host has one. Tests: `InstanceHandlerAnalyzerTests` (55 cases: KRX026 only for a ref struct or pointer
   parameter, OQ-108; KRX007 not reported for an internal, `protected internal` or chaining constructor in a host),
   `HandlerAnalyzerTests.Reports_Every_Rule_With_Its_Message` (instance cases added), `MoveToConstructorCodeFixTests` (15 cases: not
   offered for an inherited name, a positional record, a `this(...)` chain to the target, a derived class or a name the target
   constructor declares; a throw-expression body), `HandlerModifiersCodeFixTests` (instance and static), handler-generator snapshots
   (library and host, OQ-103), incremental tests (`HandlerGeneratorIncrementalTests`: an instance handler's body and constructor body
   edits leave every step and output cached, a constructor made internal in a host modifies only its output and drops
   `[KeryxHandler]`; `HostGeneratorIncrementalTests`' source has instance handler classes), a host snapshot
   (`HostGeneratorTests.Should_Construct_Instance_Handlers_In_Their_Contexts_And_Share_Parameterless_Ones`; a publish context's summary
   says "the handlers it constructs" only when it builds an instance handler class), `InstanceHandlerRuntimeTests` (once per scope and
   pipeline through every mediator of a scope, decision 43 sharing with a behavior and between notification handlers, a polymorphic
   per-scope handler built once per publish context, the shared instance built once per process, a base class, a unit test
   constructing the class, a throwing shared constructor under both publish strategies, throwing per-scope request and stream
   constructors that fail `Send` and `Stream` synchronously before the behavior and are retried by the next call, a throwing per-scope
   notification constructor failing the whole publish under OQ-107, a host-internal constructor over an internal service, library
   instance handlers composed through the manifest),
   `CrossAssemblyTests.KRX034_For_An_Instance_Handlers_Base_Class_Whose_Assembly_The_Host_Does_Not_Reference`, allocation tests (0 B
   per `Send`, `Stream` and `Publish` after warm-up for instance and shared handlers, typed and generic, behind behaviors at depths 1, 3
   and 8, and sequential and parallel publishes; in `HostAllocationTests` a scope pays one handler object, three pointers, over a static
   entry for a request and over a static handler for a notification, and a shared handler nothing). Build, 2,028 tests (1,014 on each of
   net10.0 and net11.0), `--verify` (JIT 373 on net10.0 and on net11.0, NativeAOT 334 and 39 n/a), both generators' `--check`, the
   samples' build and runs and their NativeAOT publish and runs pass (logs in the session scratchpad's `instance-step.noindex`).
   Nothing measured with BenchmarkDotNet (step 7).
   The original plan of this step: candidates beside the request, not on message types (a
   nested request record's own instance `Handle()` gets no diagnostic), with the targeted KRX003 instead of KRX001 (OQ-101: every
   unhandled request the container nests counts as handled; the static clause unchanged); KRX002 (`private`, static or instance);
   KRX007's constructor rules (a class primary constructor allowed, a positional record not; `required` members declared or inherited,
   tested in the class, a same-compilation base and a referenced base, OQ-102); KRX013, KRX016 and KRX018 on constructor parameters;
   new KRX026 and KRX027 (OQ-104: each reported shape, and an `init` property, a read or `in` parameter, a `readonly` field and a static
   field not reported); KRX015 on inherited members, KRX025 narrowed to static handlers, base classes; the instance `InvokeAsync`
   partial, with `[KeryxHandler]` only for a public constructor over effectively public types (OQ-103, snapshots of a host's handler
   with an `internal` constructor and with an `internal` service); the analyzer release notes and the
   `Reports_Every_Rule_With_Its_Message` snapshots.
4. **Instance handlers in the host** (decisions 73, 76, 78; done in step 3 except lazy construction in publish contexts with
   aggregated constructor failures, OQ-98 and OQ-107, the measured null check, the first-use race tests and KRX027, which move to
   step 5): own instance handlers take the referenced-handler path (context
   construction, decision 43 sharing), lazy construction in publish contexts with aggregated constructor failures (OQ-98; the null
   check measured under the measurement rule), the shared parameterless instance in a holder with an explicit static constructor
   (OQ-97; a `HostRuntimeTests` case where it throws under both publish strategies and the others still run), referenced instance
   handlers classified after static invokers and generated constructors (OQ-99), KRX034 on the base chain; `ExcludeHandler` by
   container or `Invoker` (OQ-100); decision 44 narrowed in code comments; HostRuntimeTests (lifetimes, failures, the first-use race).
5. **Disposal, lazy publish construction and KRX027** (decisions 76, 77, 79 and 81's first-use race tests; done, 2026-12-01, with the
   KRX001 fix of step 6 and the samples). What shipped: KRX025 reports only a static handler's class (new message; OQ-106 closed), and a
   host leaves out a referenced disposable class with KRX034 only when it is not an instance handler class (OQ-99). `HostHandlerModel` has
   `Disposable`/`AsyncDisposable` (`DisposedWithScope`) and `BuiltOnFirstUse`; a disposable parameterless instance handler is not shared
   (OQ-94). In a host with a disposable instance handler (`HostComposition.HasDisposableHandlers`), `HostEmitter.WriteHandlerDisposer`
   generates `KeryxMediator.__KeryxHandlerDisposer` (both interfaces, one handler, `Set`, first disposal wins, a late `Set` disposes at
   once and throws `ObjectDisposedException`) and `AddKeryx()` registers it transient; a request or stream context resolves one in its
   constructor after the handler's services and hands it the handler, and a publish context that builds a disposable handler on first use
   holds the provider and does the same in `__CreateHandler{i}` (OQ-95's revised interim; the review replaced a first interim, a disposable
   scope state with `Discard` and a lock-guarded list, which made every scope of such a host pay 96 B and disposed handlers after their
   services). The scope state is never disposable; hosts without a disposable handler generate the same text as before (every existing host
   snapshot but the one with a publish
   instance handler unchanged). A publish context builds its instance handlers on first use, inside the handler's slot of either strategy
   (`__GetHandler{i}`/`__CreateHandler{i}`), holding their services (OQ-98; OQ-107 closed). New warning KRX027
   (`HandlerAnalysis.AnalyzeMutableState`, analyzer only; OQ-104's interim, OQ-109 raised for its syntactic detection of written
   primary-constructor parameters). Tests: `InstanceHandlerDisposalTests` (10 tests), `InstanceHandlerAnalyzerTests` (KRX025 lifted, KRX027
   positive, base class and negative cases, library and host), `HandlerAnalyzerTests` (KRX025 message,
   `Reports_Every_Rule_With_Its_Message` with KRX027),
   `InstanceHandlerRuntimeTests.A_Throwing_Constructor_Fails_The_Call_And_The_Next_Call_Retries` (a sequential and a parallel publish: the
   throwing handler alone in the `AggregateException`, the others run), `HostAllocationTests` (a publish instance handler's scope bytes, now
   four pointers; a host with a disposable handler: nothing more for a scope that builds none, and for one that builds one the container's
   tracking, 88 B on 64-bit, plus the 24 B disposer, and a pointer more for a publish context),
   snapshots (`HostGeneratorTests.Should_Dispose_Disposable_Instance_Handlers_With_The_Scope`, new; the instance handler host snapshot
   changed for the lazy publish), `CrossAssemblyTests` (KRX034's message; a referenced instance handler that became disposable composed),
   `HostGeneratorIncrementalTests` (a disposable handler in the source; an edit in its `Dispose` cached; becoming disposable modifies the
   host sources). Measured under the measurement rule (adjacent interleaved
   before/after pairs from worktrees of 0cf5179 and of this change, two attempts in opposite orders, one case per run; 20 runs re-run for
   overlapping system daemons; raw results in the session scratchpad's `lazy-publish.noindex`): 0 B everywhere; JIT pairs within noise in
   both directions; NativeAOT one handler unchanged, five about 0.17 ns slower (about 0.03 ns per handler); the shared holder's
   class-initialization check (OQ-97) not measurable in one controls run of the after build (ADR, Instance handler classes, Failures). The
   review's changes (the handler disposer, KRX027's field-like events, initializer writes and base-class shadowing, and tests) change no
   generated code of a host without a disposable instance handler, and no measured host has one, so nothing was re-measured; the per-scope
   bytes of the disposer are pinned in `HostAllocationTests` (probe windows saved in the session scratchpad's
   `disposal-allocation.noindex`). KRX027 also reports a field-like instance event, does not count a write in a field or property
   initializer outside a lambda, names a base class's member that shadows a primary-constructor parameter instead of the parameter, and
   walks a declaration's members once (OQ-104, OQ-109).
6. **Code fixes** (decisions 71, 72 and 75; done, 2026-12-01): KRX001 writes a static container (step 2) and offers _Add handler class_
   (`public sealed partial class Handler` with an instance stub nested beside a nested request, `Handler2` when the name is taken, OQ-110;
   for a top-level request a new `{RequestName}Handler` static container nesting `Handler`); KRX002 and KRX026 in step 3. Tests:
   `MissingHandlerCodeFixTests` (both actions in every snapshot, a new one for the taken name). The research's "Use constructor injection"
   refactoring in both directions is not in the ADR's code-fix list, so it was not built (OQ-111, raised).
   Samples: `Keryx.Samples.Orders`' `GetOrder` nests an instance handler class (`GetOrder.Handler(IOrderStore store)`) beside the static
   containers with method injection, and the host has `SummarizeShipments`, a disposable instance handler class of `OrderShipped`, with a
   scenario that disposes its scope and checks the summary it writes; built and run under the JIT and published and run under NativeAOT
   with the workflows' commands.
7. **Benchmarks and allocation pins** (decisions 81 and 83; decided 2026-12-02, measured and done 2026-12-03). Owner decision 83
   ("Separate host") put the six handler shapes (static `Handle` in a non-static class, static container, instance handler class, each
   synchronous and `async`) in a host of their own, `test/benchmark-subjects/Keryx.Benchmarks.HandlerShapes.KeryxHost` (one class per
   shape, `StaticShape`, `ContainerShape`, `InstanceShape` and the `Async*` ones, with same-named nested `TypicalPing`,
   `TypicalPinged1`/`5`, handlers and validators, a copy of the real-world logging and validation behaviors, `ShapeWork` and
   `KeryxHandlerShapesSetup`), so `Keryx.Benchmarks.KeryxHost` and `Keryx.Benchmarks.Common` are unchanged (the main host's 82 generated
   files identical to `2568f1b`'s, with and without `KeryxContextPadding`). `Comparison/HandlerShapeBenchmarks.cs`:
   `HandlerShapesBehaviors`, `HandlerShapesBehaviorsScopePerRequest`, `HandlerShapesPublish1ScopePerRequest` and
   `HandlerShapesPublish5ScopePerRequest`, Typed and Generic categories with the static row as each one's baseline; `Subjects` builds the
   host's container only for them (`Library.KeryxHandlerShapes`); `--verify` covers them (416 comparison benchmarks under the JIT, 378 and
   38 n/a under NativeAOT). `HostAllocationTests.Each_Handler_Shape_Costs_A_Scope_What_Its_Objects_Cost` pins each shape's per-scope bytes
   in the benchmark host's layouts (a request whose handler and behavior share the Clock, one whose handler alone takes a service, a
   publish to one and to five handlers taking two services; container, async static and async container equal to static, async instance to
   instance; instance +4, +3, +5 and +25 pointers). Measured with the README's job under the measurement rule, from `git worktree` copies
   in the session scratchpad's `handler-shapes.noindex` (raw results, scripts and disassembly in its `measure` folder): the four classes
   twice under the JIT and twice under NativeAOT from one build, each class's rows from one run that nothing overlapped (classes re-run
   whole: up to 7 attempts per run under the JIT, 2 under NativeAOT); BenchmarkDotNet measured exactly the pinned differences (24, 40 and
   200 B), so no pin changed. Results in the README (Handler shapes) and the ADR (a thirty-ninth amendment; Performance contract,
   Benchmarks). `[MethodImpl(AggressiveInlining)]`: on the instance `InvokeAsync`, the same machine code under both runtimes (ILC object
   files and JIT Tier 1 listings without Dynamic PGO compared, function by function), so its NativeAOT pair was not run; on `__SendN` of
   an instance request, NativeAOT inlined `__SendN` and two rounds of adjacent pairs measured no gain (instance rows -1.0% to +3.2%,
   static-container controls -2.2% to +1.9%); the JIT code was the same, and the JIT pairs were stopped after the NativeAOT verdict. Not
   generated (decision 81). Two rounds of adjacent JIT pairs of `2568f1b` and the change on the real-world rows of
   `Keryx.Benchmarks.KeryxHost` measured the same bytes and Keryx's rows within -1.4% to +2.4%. A shared parameterless instance handler
   (decision 78) has no benchmark row: its `Handle` cannot take the repository (decision 72), and `HostAllocationTests` already pins it at
   nothing per scope. The editor's C# language server woke for about three minutes after each BenchmarkDotNet build on the measuring
   machine, so each run held its first (discarded) benchmark process until the quiet check passed again.
8. **Docs**: the README (handler shapes, testing, diagnostics table, benchmarks), the samples' READMEs, handoff.md and this file; the
   decisions' Decided entry updated with what shipped.

## Done: the dispatch-scaling sizes are 20, 50 and 1,000 (owner decision 68, 2026-12-01)

The owner dropped the 100-type dispatch-scaling host ("Drop 100, keep 1,000"): Keryx measured the same there as at 50 types under both
runtimes (JIT 12.2 against 12.0 ns, NativeAOT 20.6 against 20.8 ns), and 1,000 types, Keryx's largest JIT ratio to the floor (1.77),
shows how the other libraries scale more clearly. `DispatchScale100` and the five `Keryx.Benchmarks.Dispatch100.*` subject projects are
removed; `GenerateDispatchScale.cs` generates 20, 50 and 1,000 only, and its output (`DispatchScaleSubjects.props`,
`Comparison/DispatchScaleBenchmarks.cs`), `Keryx.slnx` and `Verification.Scenarios` follow. Nothing was re-measured: the README keeps its
20, 50 and 1,000-type tables and its notes quote those columns. The ADR (a thirty-seventh amendment; Benchmarks), the README, handoff.md,
the CI workflow's comment and open-questions ("Dispatch-scaling sizes", Decided) say so. Build and 1,772
tests pass; `--verify` passes 368 benchmarks under the JIT (net10.0 and net11.0; 373 before) and 330 with 38 n/a in the NativeAOT publish
(334 and 39 before); both generators' `--check` pass; a Dry job of `*DispatchScale*` under the JIT ran the 15 benchmarks of the three
classes.

## Done: received events (Keryx issue 60, 2026-12-22)

`IReceived`, `Received<TEvent>` and `Received<TEvent, TResponse>` (`src/Keryx/Received.cs`): an event whose assembly does not reference
Keryx has one handler, in the host or a referenced library (ADR, Received events; open-questions, "Received events", and OQ-113 to OQ-117
for the owner). `MessageType.ClassifyParameter` reads the request a handler implies; the host reports duplicates across assemblies
(`HostComposer`, KRX005) and `ReceivedEventAnalyzer` a send with no handler (KRX030). `HandlerExclusions` reads `ExcludeHandler`, by type or
by name, of the host and of the hosts it references. Tests: `ReceivedEventTests`; the sample host and the
order library handle events of `Keryx.Samples.Payments.Contracts`, under the JIT and Native AOT. Left: a release with it.

## Decisions for the owner

OQ-93 to OQ-105 and OQ-108 to OQ-111 are open ([open-questions.md](adr/open-questions.md)), raised while writing owner decisions 69 to 81
into the ADR (OQ-105 while implementing static containers, OQ-108 while implementing instance handler classes, OQ-109 to OQ-111 while
implementing disposal, KRX027 and the code fixes; OQ-106 and OQ-107 were closed by that step); each has an interim choice that the
implementation follows: OQ-111 (the "Use constructor injection" refactoring of the research; interim: not built), OQ-109 (KRX027 finds a
written primary-constructor parameter by syntax, conservatively), OQ-110 (_Add handler class_ names the class `Handler2`, ... when `Handler`
is taken), OQ-108 (no KRX026 on a parameter KRX013 already reports; KRX003 and KRX026 both for a non-request parameter beside a request),
OQ-93 (handlers registered in DI, a documented follow-up; interim: not registered), OQ-94 (a disposable parameterless instance handler;
interim: built per scope and disposed with it), OQ-95 (how a disposable instance handler is disposed with the scope; revised interim: not by
a disposable scope state, as decision 79's wording says, but by a transient handler disposer each context resolves per instance after the
handler's services, so scopes without disposable handlers pay nothing and handlers are disposed before their services; race losers disposed
too; failures as the container handles any service's), OQ-96 (the `Invoker` name; interim: KRX015 for a member or container named
`Invoker`), OQ-97 (the shared instance's holder; interim: one generated holder class per handler class, with an explicit static
constructor), OQ-98 (the services of lazily built notification handlers; interim: resolved with the context, held in fields), OQ-99
(recognizing a referenced instance handler; interim: not a static invoker and no Keryx `[GeneratedCode]` on its constructor or class),
OQ-100 (naming a static container's handler; interim: the container, in `ExcludeHandler` (or its `Invoker`), KRX009 and handler order),
OQ-101 (which requests a malformed class beside them covers; interim: KRX003 only, every unhandled request its container nests counted as
handled, the static clause unchanged), OQ-102 (`required` members; interim: declared or inherited, KRX007 even with
`[SetsRequiredMembers]`), OQ-103 (the manifest entry of a non-public constructor; interim: no `[KeryxHandler]`), OQ-104 (KRX027 and static
members; interim: not reported) and OQ-105 (`ExcludeHandler` naming the host's own static container's `Invoker`; interim: as naming the
container, KRX039 for a request or stream request handler, on each attribute when the container and its `Invoker` both name it).

Decisions 81 (the handler-shape benchmarks and allocation pins; `AggressiveInlining` tried, not generated) and 83 (their own benchmark
host) are done (above, step 7 of the static containers and instance handler classes plan).
Decision 68 (the dispatch-scaling sizes: 20, 50 and 1,000) is done (above).
Decision 67 (OQ-92 decided: the NativeAOT gap accepted) is done (above).
Decision 65 (OQ-91 decided: the interceptors inline, their fallback in a helper) is done (above).
Decision 66 (OQ-90 decided: the dispatch arms kept on both runtimes) and decision 63 (the inline dispatch sections re-measured) are
done (above).
Decision 64 (generic `Publish`'s null check checked, unaffected, no change) is done (above).
Decision 61 (hosts intercept their own calls) is done (above).
Decision 62 (the benchmark builds drop the probe's calls) is done and OQ-89 decided (above). Decision 58 (where Keryx's generic `Send`
spends its time in the dispatch-scaling benchmarks) is done and OQ-88 decided (above).
Decision 54 (the dispatch-scaling benchmarks) is done, code and measured run (above), and OQ-86 (decision 59: ZeroAlloc.Mediator n/a
there) and OQ-87 (decision 60: the NativeAOT benchmark process's allocation floor is the finalizer thread's `ArrayPool` trims, outside
the measured code) are decided (above). OQ-83 and OQ-84 (decisions 55 and 57: KRX015 on
handler class names, a handler class derives from `object`, KRX007) and OQ-85 (decision 56: the scope probes report every window in
their failure messages) are decided (above). OQ-78 (decision 49: bounded scope state layouts above
32 pipelines with a context measured slower on the long-lived path, one field per pipeline kept), OQ-82 (decision 53: the typed `Send` with
a yielding handler is the thread-pool hop, closed with no code change), OQ-81 (decision 52: fixed NativeAOT invocation counts for
`PublishTo{25,50,100}.Baseline`) and OQ-80 (decision 51: the scope allocation probes wait for two equal windows) are decided (above). OQ-76
(decision 38: the `ValidateOnBuild` trade-off accepted, no generator warning) and OQ-77 (decision 39: a fixed invocation count for the
direct call's NativeAOT `Publish` to one handler) are decided (above), as are OQ-74 (decision 35), OQ-72 (decision 33), OQ-73 (decision 34)
and OQ-75 (decision 36), and decision 37's run is done.

OQ-65, OQ-66 and OQ-67 (decision 16), OQ-68 (decision 18), OQ-69 (decision 19), OQ-70 (decision 20), OQ-71 (decision 21), OQ-59
(decision 23: `ExcludeHandler` names only notification handlers, a request handler is KRX039), OQ-60 (decision 24: no host KRX005), OQ-61
(decision 25), OQ-62 (decision 26), OQ-63 (decision 27: a fixed `ServiceProvider` field) and OQ-64 (decision 28: stable service
numbering) are decided and applied; decision 22 keeps the generic `Stream` depth-0 slowdown on the release list below.

## Gates and checks

- **Phase 4 gate, instance behaviors:** passed on all three criteria (OQ-36). Criterion 2 (the behavior method and `next.InvokeAsync`
  called directly) was judged from a `DOTNET_JitDisasm` listing, accepted as equivalent evidence because BenchmarkDotNet's
  `DisassemblyDiagnoser` does not run on macOS.
- **Phase 4 gate, static design:** passed on all three criteria again (OQ-36): 0 B at depths 1, 3 and 8; every static behavior method
  and `next.InvokeAsync` inlined with no generic-virtual-method lookup (`DOTNET_JitDisasm`); depth 3 at 0.66x the nested-call baseline
  (1.08 ns against 1.63 ns), and 0.67x with the primary-constructor links. OQ-22 stays moot. The Linux `DisassemblyDiagnoser` evidence
  comes from the benchmarks workflow's `prototype-disassembly` job; its output is still to be added to OQ-36.
- **Phase checks:** the tests, allocation tests (on an optimized test host for `async` behaviors), incremental tests, IL and jump-table
  dispatch tests and the AOT job pass.
- **Benchmarks in CI:** `.github/workflows/benchmarks.yml` builds the suite, runs `--verify` and every benchmark with `--job Dry` on the
  pull request; the `native-aot` job (decision 31) installs clang and zlib1g-dev, publishes the suite with NativeAOT, runs `--verify` in
  that binary and runs every benchmark but the JIT-only prototype with `--job Dry --runtimes nativeaot10.0`; and the
  `prototype-disassembly` job runs
  `--filter *PipelinePrototype*` on Linux with `DisassemblyDiagnoser` and uploads the `pipeline-prototype-disassembly` artifact.
- **Real-world benchmark scenarios** (owner decision 30, 2026-11-27): `RealWorldPing`, `RealWorldPingScopePerRequest`,
  `RealWorldBehaviors`, `RealWorldBehaviorsScopePerRequest` and `RealWorldSqlite` run a plain handler, a logging and a validation
  behavior around a handler with a scoped repository, and a SQLite query, from the long-lived scope and with a scope per request; for
  decision 30d, `RealWorldPublish{1,5}ScopePerRequest`, `RealWorldPublishBehavior{1,5}ScopePerRequest` (the notification logging
  behavior, Keryx only), `RealWorldPublishAsync{1,5}` (handlers awaiting the SQLite query, sequential) and `RealWorldPublishParallel{1,5}`
  (each library's parallel strategy) publish a `Pinged` notification to 1 and 5 handlers. 104 benchmarks in all, for every subject that
  has an API for them. `--verify` checks their `Pong` and counts handler, behavior, validator, repository, query and log calls (238
  comparison benchmarks pass on net10.0 and net11.0), and the Dry job, which already runs every benchmark, covers them (a Dry run of
  `*RealWorld*` runs 104). Their per-library setup and n/a cells are in the ADR's Benchmarks section (decision 33, OQ-72). Measured in the
  full runs of decisions 32 and 37 and in the third full run (2026-11-28, at bdaf06f, whose numbers the README shows); the 25, 50 and
  100 handler classes of decision 41 were first measured in the third run.
- **NativeAOT benchmark run** (owner decisions 29 and 31, 2026-11-27; open-questions-v1, "NativeAOT benchmark run"): the comparison suite
  runs with BenchmarkDotNet's NativeAOT toolchain (`--runtimes nativeaot10.0`, on its own: side by side with the JIT the NativeAOT rows get
  no ratios) with the same scenarios and subjects. Built and run under NativeAOT, MediatR 15 is n/a in every scenario (`AddMediatR` throws
  at startup with the suite's behaviors; without behaviors the container cannot construct MediatR's `Mediator`), and every other subject
  runs every scenario it runs under the JIT; `Comparison/NativeAot.cs` holds the reason, `Subjects` skips MediatR's containers there and the
  runner's config leaves its benchmarks out of NativeAOT jobs. `--verify` runs in the suite published with NativeAOT
  (`-p:KeryxBenchmarksNativeAot=true`): 378 benchmarks pass and 38 are listed n/a since owner decision 83's handler-shape classes (330
  and 38 since owner decision 68; 334 and 39 before it, with
  decision 61's intercepted row; 333 and 39 after owner decision 59; 317 and 35 after the fan-out classes of decision 41, 337 and 39 after
  decision 54's dispatch-scaling classes; 215 and 23 n/a when the NativeAOT job was added); its scenarios are listed (no assembly scan, no
  trim warnings), and a benchmark run fails when one is missing from the list. No trim or AOT
  warning in Keryx's own code, none suppressed; the benchmark and subject projects build with the trim, AOT and single-file analyzers. The
  Phase 4 prototype is JIT-only (left out of NativeAOT jobs: BenchmarkDotNet rejects its Linux `DisassemblyDiagnoser` there). Local Dry
  runs of every benchmark pass under NativeAOT (242) and the JIT (271), and the NativeAOT job's
  steps pass on Linux (linux-arm64 container: `--verify` 215 passed, 23 n/a; Dry run 242, exit 0); those Dry and Linux counts predate the
  fan-out classes of decision 41, whose Dry job of `*Publish*` ran 190 (JIT) and 170 (NativeAOT) benchmarks. Measured in decision 37's run
  and in the third full run (README, NativeAOT: 317 benchmarks, MediatR's 35 n/a), without the probe (decision 34, OQ-73); one benchmark,
  the direct call's `Publish` to one handler, has a fixed invocation count in its NativeAOT job because BenchmarkDotNet's pilot cannot
  measure it, set by the runner's config, so a full NativeAOT run needs no manual step (decision 39, OQ-77).
- **Performance contract against the comparison run** (README, Benchmarks; the third full run, 2026-11-28, at bdaf06f): Keryx
  allocates 0 B per `Send` with a synchronous handler at 0, 1, 3 and 8 behaviors (typed and generic) and per sequential `Publish` to 1,
  5, 25, 50 and 100 handlers; with a yielding `IRequest<T>` handler it allocates what the direct call allocates (the handler's state
  machine); a `Stream` with no behaviors allocates what the handler's iterator allocates, and with behaviors one iterator per stream
  behavior. The one generated async path, `UnitAdapter.ToUnit`, is checked by `SendUnitYieldValueTask` and `SendUnitYieldTask`: typed
  and `IMediator` both allocate 96 B, the same as the handler awaited directly, so the adapter adds 0 B in steady state. The generic
  `Send` allocates 0 B per call in hosts with 20, 50 and 1,000 request types too (and with 100, measured before owner decision 68), below
  and above `DispatchThreshold`, under the JIT and NativeAOT (the dispatch-scaling runs, 2026-11-28 at 5d005c2 and 2026-11-29 for owner
  decision 58; owner decision 54). The numbers
  come from one machine (Apple M4 Max) with a 15-iteration job, not BenchmarkDotNet's default job; re-run on other hardware before
  quoting them. Generic `Send` with a synchronous handler measures 2.44 to 2.68 ns (2.69 to 3.37 ns in decision 37's run, 3.22 to
  3.51 ns before the type patterns), three stream behaviors allocate 648 B (OQ-65), and the typed `Publish` measures 0.50 and 0.33 ns
  (OQ-70). The same allocations hold under NativeAOT, the real-world behavior and fan-out rows included, except in the SQLite and
  async-handler rows, 16 B less per query, the same change as the direct call's. With a scope per request, the typed overload and
  `IMediator` allocate 192 B for `Ping`, 176 B less than the direct call's 368 B (ZeroAlloc.Mediator 208 B), because a scope that uses
  no pipeline context resolves no scope state (owner decision 46); scopes that use a context allocate 1,048 B for the behaviors (the
  direct call 920 B, ZeroAlloc.Mediator 928 B) and 560 B and 816 B for the publishes to 1 and 5 handlers (the direct call 456 B and
  1,232 B, ZeroAlloc.Mediator 456 B and 840 B), and 2,112, 3,712 and 6,912 B for 25, 50 and 100 handlers (ZeroAlloc.Mediator 2,760,
  5,160 and 9,960 B), after owner decisions 42 to 44 (no handler registrations, static entries, shared context services). Decision 37's
  run, before them, measured 448 B, 1,408 B, 560 B and 1,336 B. Open-questions, "Full benchmark run" (third run), and the entries of
  those decisions. Under the JIT the typed overload's yielding rows measure slower than the direct call's in this run; a bisect found the
  same generated and JIT code at every commit, so that is the thread-pool hop (owner decision 53, OQ-82).
- **Publish baseline:** the direct call is non-async with an `async` fallback for handlers that do not complete synchronously; the
  README's Publish table shows 0.01 ns (inlined) and 0.64 ns for 1 and 5 handlers, against Keryx typed at 0.50 ns and 0.33 ns; under
  NativeAOT 0.07 ns (a fixed invocation count, decision 39, OQ-77) and 0.66 ns against 0.48 and 0.68 ns. With 25, 50 and 100 handlers
  the direct call measures 0.55, 0.55 and 197 ns under the JIT (0.66, 0.66 and 159 ns under NativeAOT, with decision 52's fixed counts:
  OQ-81)
  and Keryx typed 0.44, 56.6 and 272 ns (0.71, 0.71 and 277 ns).

## Before a first release

- Add the `DisassemblyDiagnoser` findings from the `prototype-disassembly` job to OQ-36.
- Mark pull request #1 ready for review after Phase 8 (the handoff's last step, left to the owner).
- Publish to nuget.org: the build workflow pushes packages on a `v*` tag through trusted publishing (`NUGET_USER` secret, `nuget`
  environment). Then set `PackageValidationBaselineVersion` (Directory.Build.props) to the released version.
- Add `icons/keryx-icon-512.png`; the package picks it up when the file exists.
- Keryx depends on a prerelease, `Specular.Scanning.Sources` 0.4.3-beta.2 (pinned exactly); move to a stable version when one ships.
- Re-run the comparison benchmarks (JIT and NativeAOT) on the release candidate and update the README's numbers (its tables are from
  the third full run at bdaf06f, 2026-11-28, and the dispatch-scaling tables from their own run for owner decision 58, 2026-11-29).
- Generic `Stream` at depth 0 (owner decision 22, tracked for the release, not investigated now): after the type patterns (6e7465a)
  `StreamDepth0` through `IMediator` measured 20 to 60 ns (3 to 9%) slower than before, while its typed row, `StreamDepth3` and the generic
  `Stream<int>` dispatch code did not get worse (open-questions-v1, "Requests are sealed"); code placement is the unverified suspect. The full
  runs of decisions 32 and 37 and the third run did not show it (`IMediator` 637.8, 639.2 and 630.3 ns, typed 631.9, 648.2 and 629.5 ns,
  direct call 632.5, 645.8 and 630.4 ns), but none was a before-and-after comparison. Check it on the release candidate and decide then
  whether it needs work.
- Build one `net10.0-android` app that references the packed Keryx (decision 25): `KeryxHostPropertyTests` evaluate the targets with
  `AndroidApplication` and `OutputType` set as the Android SDK leaves them, and the SDK's import order was checked in a preprocessed
  project (OQ-61), but no full Android app build with Keryx has run.

## Out of scope for v1

From the ADR's non-goals: runtime-registered handlers, generic request types other than Keryx's own `Received<TEvent, TResponse>` (use a
generic abstract base with closed subtypes), and
behavior methods other than fully open or fully closed. Full type-parameter unification for behaviors and user-defined phases are
future work. Requests handled outside their own assembly (`[assembly: KeryxContracts]`, `[assembly: ExternallyHandled]`) are kept as
designs in [future-requirements.md](future-requirements.md).
