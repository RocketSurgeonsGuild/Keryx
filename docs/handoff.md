# Keryx implementation brief

Nov 25, 2026 · @David

This brief replaces the original "mediator library" handoff prompt. It is written so an agent with no other context can implement any
single phase from this file plus the ADR.

## Read first

1. [docs/adr/0001-keryx-mediator.md](adr/0001-keryx-mediator.md): the authoritative design. If this brief and the ADR disagree, the ADR
   wins.
2. [CONTEXT.md](../CONTEXT.md): the glossary. Use its terms.
3. [docs/adr/open-questions.md](adr/open-questions.md): decided points and their history, and the open ones with their interim
   behavior. Add new questions under Open with an interim behavior. The points decided during the v1 work, up to the v0.1.0 tag
   (OQ-1 to OQ-92 and the owner decisions recorded without a number), are archived in
   [docs/adr/open-questions-v1.md](adr/open-questions-v1.md); an OQ number from 1 to 92 in this brief refers to an entry there.

If the ADR is ambiguous, or you believe part of it is wrong, do not deviate silently. Add an entry to `open-questions.md` with the
question, the interim behavior you are using and a proposal, continue with the safest option, and say so in your phase summary.

## Summary of the design

- Library name **Keryx**; namespace `Keryx`; generated-code-only types in `Keryx.Internal`; diagnostics `KRX001`+.
- One NuGet package `Keryx`: `Keryx.dll` (`netstandard2.0;net10.0;net11.0`) plus `Keryx.Analyzers.dll` (`netstandard2.0`; generators,
  analyzers and code fixes in one assembly) and `System.Text.Json.dll` under `analyzers/dotnet/cs`. `Keryx.dll` depends on
  `Microsoft.Extensions.DependencyInjection.Abstractions` (10.0.x for `net10.0`, 8.0.x for `netstandard2.0`); `net11.0` gets it from the
  shared framework, so that dependency group is empty (OQ-56).
  `build/Keryx.props` defaults `LangVersion` to `latest`; Keryx needs C# 14 or later in every project that references it (KRX022, OQ-52);
  `netstandard2.0` targets stay supported.
- Handlers are `private` `Handle`/`HandleAsync` methods on `partial` classes (`public` outside a host): static ones, below, and instance
  ones (instance handler classes, next item). The generator emits the other
  half: a constructor for injected dependencies (a field `__keryx_p_<parameterName>` for each, a prefix no other generated member uses,
  so any parameter name compiles; owner decision 50, OQ-79), a public `InvokeAsync` (handler only, no behaviors) and a `[KeryxHandler]`
  manifest attribute; in a host, a handler with injected parameters also gets `internal static __keryx_InvokeAsync`, the invoker with
  the services as parameters, which the host's pipelines call (owner decision 44). A handler class that implements `IDisposable` or
  `IAsyncDisposable` is KRX025 (owner decision 45). A handler class derives from `object` directly (it may implement interfaces); any
  other base class is KRX007 (owner decision 57, OQ-84), so no generated member hides an inherited one. A handler class named like a
  generated member (`InvokeAsync`, a `__keryx_` name) is KRX015, like a member with such a name (owner decision 55, OQ-83). The
  generator skips such handlers. (Instance handler classes, below, may derive from a base class and be disposable: decisions 79 and 80.)
- Two more handler shapes are designed (owner decisions 69 to 81, 2026-12-01; ADR, thirty-eighth amendment, Handlers and "Instance handler
  classes"; the implementation steps are in [whats-left.md](whats-left.md), and OQ-93 to OQ-111 hold the interim choices). A **static
  container**, a `static partial` class that groups a request with its handler, may hold a static handler with injected services (KRX014
  lifted) or nest an instance handler class beside the request: for an injecting static handler the generator puts the fields, constructor
  and `InvokeAsync` on a nested generated `Invoker` that carries `[KeryxHandler]`, and a host's own pipelines still call the container's
  static entry; existing non-static classes keep their generated members. Static containers are implemented (step 2 of the plan in
  whats-left.md): `HandlerEmitter.WriteInvokerClass`, `HandlerModel.HasInvokerClass`, KRX014 retired with its code fix, KRX015 for a member
  or container named `Invoker` (OQ-96), the KRX001 code fix's new file a static container, and the host naming a referenced `Invoker` by its
  container (`ReferencedHandlerModel.Container`, `HostHandlerModel.SortName`; OQ-100, OQ-105); the host composes a referenced `Invoker`
  through the unchanged referenced-handler path. Instance handler classes are implemented (steps 3, 5 and 6 of the plan in
  [whats-left.md](whats-left.md)), disposal, lazy construction in publish contexts, KRX027 and KRX001's _Add handler class_ included; see
  `HandlerAnalysis.AnalyzeInstanceClass` and `AnalyzeMutableState`, `HandlerModel.Instance`, `HostHandlerModel.Shared`/`Instance`/
  `DisposedWithScope`/`BuiltOnFirstUse`, `HostEmitter.WriteSharedHandlers`, `WriteHandlerDisposer` and `WriteHandlerOnFirstUse`,
  `MoveToConstructorCodeFixProvider` and `MissingHandlerCodeFixProvider`. The handler-shape benchmarks are done (step 7, decisions 81
  and 83): the six shapes in `test/benchmark-subjects/Keryx.Benchmarks.HandlerShapes.KeryxHost` (`Keryx.Benchmarks.KeryxHost` unchanged),
  `Comparison/HandlerShapeBenchmarks.cs`, measured under the JIT and NativeAOT (README, Handler shapes: an instance handler costs a scope
  24 B for a request, 40 B per publish handler, the same time from the long-lived scope), the per-scope bytes pinned in
  `HostAllocationTests`, and `[MethodImpl(AggressiveInlining)]` on the instance `InvokeAsync`/`__SendN` tried and not generated (no gain).
  Left: the docs pass (step 8); OQ-93 to OQ-105 and OQ-108 to OQ-111 are open. An **instance
  handler class** has an instance `Handle` that takes only the request and an optional `CancellationToken` (KRX026) and exactly one
  non-private constructor (KRX007); one beside its request whose `Handle` omits or mistypes it gets KRX003 instead of KRX001. Its pipeline
  context constructs it once per scope and pipeline, on first use (a notification's lazily, inside the publish loop, so a throwing
  constructor is that handler's failure; one with no constructor parameters once per process unless it is disposable, OQ-94), never
  registers it in DI; mutable state is warning KRX027; it may derive from a base class (KRX015 checks inherited members) and may be
  disposable (KRX025 lifted for it), in which case the host disposes each instance with the scope that built it, through a transient handler
  disposer the context resolves after the handler's services (OQ-95; the scope state is never disposable). Decision 44 holds for static
  handlers only. No manifest or `FormatVersion` change.
- A host (net10.0+; the `KeryxHost` MSBuild property, `true` by default for executables, test projects and Android apps that target
  net10.0 or later, OQ-61 and OQ-62) gets an internal transient `KeryxMediator : IMediator` (`ISender` + `IPublisher`) with typed overloads,
  exact-type dispatch (type patterns on the sealed request types, KRX024) with `Unsafe.As`, and an internal `AddKeryx()` that registers the mediator with generated factory
  lambdas (nothing for handlers or behaviors: a pipeline context resolves the services its handlers and behaviors inject, each once,
  shared by all of them, owner decision 43, calls the host's own handler's static entry with them, and constructs a referenced handler
  with `new` over them, owner decision 42); `KeryxMediator`, `IMediator`, `ISender` and `IPublisher` are transient factories that each create a
  mediator over the scope (`sp => new KeryxMediator(sp)`), and the pipeline contexts live in a scoped `KeryxMediator.__KeryxScopeState`
  that every mediator of the scope shares, resolved by the first call that needs a context, one `object?` field per pipeline with a
  context (owner decisions 46 and 47, superseding decision 35's one mediator per scope), at every host size: the size-bounded layout
  decision 47 asked for, and decision 49's bounded layouts above 32 pipelines with a context (a read of slot 0 only, or 16-field pages
  allocated on first use), measured slower on the long-lived path, so none was adopted (OQ-78, decided). Mediator identity is per resolve, contexts are per scope. A singleton that
  injects a mediator passes `ValidateOnBuild` and fails at its first pipeline context under `ValidateScopes`: a trade-off accepted and
  documented, as MediatR's is, with no generator warning (owner decision 38, OQ-76, changed in shape by decision 46). The host also
  intercepts its own calls of `ISender.Send`, `ISender.Stream` and `IPublisher.Publish` through `ISender`, `IPublisher` or `IMediator`
  whose argument's static type has a typed overload, routing them to it when the receiver is its `KeryxMediator` and making the
  interface call otherwise (C# interceptors in `Keryx.Generated`, which `build/Keryx.targets` adds to `InterceptorsNamespaces` unless
  `KeryxInterceptCalls` is `false`; owner decision 61).
- Behaviors are `static` classes marked with kind attributes (`[RequestBehavior]`, `[StreamBehavior]`, `[NotificationBehavior]`); for each
  kind the class declares one `static` `Handle`/`HandleAsync` behavior method, fully open (its message type parameter constrained to the
  kind's message interface) or fully closed, called directly by the generated pipeline. Attached per target, per assembly or globally;
  ordered by `Phase` (with `Caching = 450`), `Order`, `RunsAfter`/`RunsBefore` (`typeof` form only, naming the class), type name. No
  behavior instance exists: pipelines are flat link structs over a per-scope pipeline context that holds the handler and the behaviors'
  injected services, each distinct service (type and key) once, numbered by a stable sort (OQ-64), and the unkeyed `IServiceProvider` in
  its own `ServiceProvider` field (OQ-63); a pipeline that resolves nothing has no context (OQ-65). Generated code is written as text
  through an indented writer, `CodeWriter` (OQ-71).
- Streams: a `[StreamBehavior]` wraps the stream (Immediate.Handlers `StreamingBehavior` model with a struct `IStreamNext<TItem>` link:
  get the inner stream from `next`, re-yield it with `await foreach`). There are no hook behaviors.
- Notifications: zero or more handlers, polymorphic, `[HandlerOrder]`, sequential by default or `[PublishStrategy(Parallel)]`, run all
  then `AggregateException`, notification behaviors (`[NotificationBehavior]`, once per publish, also with zero handlers); handlers are
  called directly, without per-handler pipelines, and `[Behavior]` on a notification handler method is KRX042.
- Cross-assembly: the host reads `[KeryxHandler]` types, global behavior classes and request types from references with
  `Specular.Scanning.Sources`, caching the projected manifest per MVID in Specular's ScanCache. A request's handler lives in the
  request's own assembly (KRX001 everywhere, hosts included; KRX023 for a handler of another assembly's request); notifications may be
  handled anywhere, and so may an event declared by an assembly that does not reference Keryx, as `Received<TEvent>` (added 2026-12-22,
  Keryx issue 60). The host-only assembly attributes outside a host are KRX043. `KeryxContracts` and `ExternallyHandled` were removed in
  the second rework; their designs are in `docs/future-requirements.md`.

## Repository layout

Follow the current Specular layout (`RocketSurgeonsGuild/Specular`, `origin/main`, commit 92746cd). A shallow clone may exist at
`/private/tmp/claude-501/-Users-david-Development-RocketSurgeonsGuild-Keryx/017970f3-2a4b-4b8c-befb-9898fc1dffd8/scratchpad/specular-src`;
if not, clone `https://github.com/RocketSurgeonsGuild/Specular` (depth 1) into a scratch directory. Do **not** use the Indago-era Specular
worktree branch (Nuke, husky); it is outdated.

```
global.json                     .NET 11 SDK 11.0.100, rollForward latestFeature, MTP test runner, Rocket.Surgery.Sdk msbuild-sdk
Directory.Build.props/.targets  Rocket.Surgery.Sdk import, package metadata, TreatWarningsAsErrors=true (everywhere, always)
Directory.Packages.props        CPM, every package pinned exactly
NuGet.config, GitVersion.yml, GitReleaseManager.yaml, .editorconfig, LICENSE, Readme.md
.config/mise.toml, .config/hk.pkl
build/Build.cs                  ModularPipelines file-based build, `mise run build`
.github/workflows/              hand-written (build, lint, samples, release-drafting, aot, benchmarks), modelled on Specular's
Keryx.slnx
src/Keryx/                      Keryx.dll + packaging; packs Keryx.Analyzers (its GetKeryxPackageFiles target) into analyzers/dotnet/cs
src/Keryx/build/Keryx.props      LangVersion default (latest), CompilerVisibleProperty KeryxHost;KeryxInterceptCalls;RootNamespace;
                                TargetFrameworkIdentifier;TargetFrameworkVersion, packed to build/
src/Keryx/build/Keryx.targets    KeryxHost default (Exe/WinExe, IsTestProject or AndroidApplication, and .NETCoreApp 10.0 or later:
                                true, else false; the project's value wins), the KeryxInterceptCalls default (true), Keryx.Generated
                                appended to InterceptorsNamespaces in a host whose KeryxInterceptCalls is not false (owner decision
                                61), the Specular.Scanning scan cache wiring; buildTransitive/ and buildMultiTargeting/ import build/
src/Keryx.Analyzers/            generators + DiagnosticAnalyzers + CodeFixProviders (CodeFixes/; Workspaces, RS1038 suppressed),
                                AnalyzerReleases.*.md
test/Keryx.Tests/               TUnit, TUnit.Assertions.Should, Verify.TUnit, Rocket.Surgery.Extensions.Testing.SourceGenerators
test/Keryx.Benchmarks/          BenchmarkDotNet; Prototype/ for the Phase 4 gate prototype, Comparison/ for the comparison suite
test/benchmark-subjects/        one small project per compared library (Keryx host, baseline, Mediator, MediatR, ...), and one
                                fan-out project per library (Keryx.Benchmarks.FanOut.*) that GenerateFanOut.cs writes, and one
                                dispatch-scaling project per library and size (Keryx.Benchmarks.Dispatch{N}.*) that
                                GenerateDispatchScale.cs writes
samples/hosts/, samples/libraries/
docs/adr/, CONTEXT.md
```

Do not copy Specular's docs site, multi-Roslyn `*.supports` projects, Uno/MAUI/Blazor samples, icons or spec-kit files.

## Engineering rules

- `IIncrementalGenerator` only. Pipeline models are value-equatable records with equatable arrays (reuse Specular's `EquatableArray` once
  the package is referenced). No `Compilation`, `ISymbol`, `SyntaxNode` or `Location` in cached models. Every step has a tracking name.
- Emit generated sources with `RegisterSourceOutput`, never `RegisterImplementationSourceOutput`.
- The analyzers never reference `Keryx.dll`. Keryx types are found by metadata name through one `KnownTypeNames` class, covered by a test.
- Code fixes live in `Keryx.Analyzers` (its `CodeFixes` folder). Never touch a code-fix type, or any Workspaces type, from a generator or
  analyzer code path: the command-line compiler does not ship Workspaces (ADR, Package and assemblies).
- Read `[BehaviorOrder]`, `[RunsAfter]`, `[RunsBefore]` and `[GlobalBehavior]` from the behavior class and its behavior methods through
  one helper: a method's attribute overrides the class's for that method's kind, and `typeof(X)` names the class (ADR, Ordering).
- Behaviors are never instantiated and never registered in DI. The generated pipeline context resolves each behavior method's injected
  services (with the handler parameter rules) in its constructor, and links call the static method with explicit type arguments.
- Two generators: `HandlerGenerator` (every project; never reports diagnostics, silently skips malformed input) and `HostGenerator`
  (only when `build_property.KeryxHost` is `true`; reports the host-only rules, carrying an equatable `LocationInfo` instead of `Location`).
  Per-assembly rules come from `DiagnosticAnalyzer`s; KRX001, same-assembly KRX005 and in-source KRX008 are compilation-end diagnostics
  (tagged `CompilationEnd`). Both generators emit nothing when the parse options are below C# 14
  (`KeryxSymbols.MinimumLanguageVersion`), so KRX022 is the only error such a project sees.
- Generated code is deterministic, starts with `// <auto-generated/>`, enables nullable, uses `global::` names, and is AOT and trimming
  safe. `[GeneratedCode("Keryx", version)]` goes on generated members of user partial types, never on the partial declaration; type level
  only on types Keryx owns. Hint names are the sanitised fully qualified metadata name of the handler class, a hash of the exact name,
  and `.Keryx.g.cs` (ADR, Incremental generation rules). No runtime reflection anywhere, including DI activation.
- Generated sources are written as text through `CodeWriter` (`src/Keryx.Analyzers/CodeWriter.cs`; owner decision 21, OQ-71, which
  replaced the `SyntaxFactory` emitters of decision 5 for generator time), in every generator, only inside `RegisterSourceOutput`. The
  models carry strings (`global::` type names, C# expressions for default values and service keys, escaped identifiers and literals); the
  emitters write them as they are and build each expression as a string, with no parsing. The writer owns the layout: the header
  (`// <auto-generated/>`, `#nullable enable`, the obsolete-type `#pragma`, which suppresses nothing else), four spaces per level, `\n`
  line endings, `Member` for the blank line between members that are not both plain fields, `CloseStatement` for the blank line after a
  statement that ends with a block, `Arrow` for the break after `=>`, `Parameters` for one constructor parameter per line, `Switch` and
  `Section`, `Directive` for the `#nullable` islands of oblivious fits (OQ-58) at column 0; no stray `;` after a type declaration. A new
  construct uses these; `CodeWriterTests` pins each layout rule, and the snapshots pin the rest. On the large host of OQ-71 the host and
  handler generators take 51 ms and 29 ms (warm compiler server), against 58 ms and 33 ms for the text emitters before decision 5 and
  97 ms and 46 ms for the `SyntaxFactory` emitters, measured the same way.
- Warnings are errors everywhere. Fix warnings; suppress only with a justification comment.
- Performance: meet the **Performance contract** in the ADR. Prove it with allocation tests (`GC.GetAllocatedBytesForCurrentThread` over a
  synchronous region after warm-up; tests of `async` behaviors compile the test host optimized; a test of what a scope costs uses the
  shared scope-window helper, which measures 1,000-scope windows until two consecutive ones allocate the same and no window before
  them allocated less, and fails with both numbers and the smallest window's at its cap, OQ-80; it returns every window's bytes, and a test that compares scenarios puts the compared sequences in its
  failure message, OQ-85) and BenchmarkDotNet `[MemoryDiagnoser]` numbers.
- Tests: generator output as Verify snapshots; analyzer and code-fix tests through `Rocket.Surgery.Extensions.Testing.SourceGenerators`;
  runtime behavior tests compile and run generated code. Test compilations use C# 14 or later. Every test compilation goes through the
  testing library (decided 2026-11-26), the way Dovetail and Specular use it: the shared `GeneratorTestContextBuilder` in a load context
  of the test's own; referenced libraries built with the library itself (`CompileLibraryAsync`, each with a distinct project name, then
  `AddCompilationReferences`), loaded into that context, where a host resolves them by name; compilation options through its builder
  (`WithNullableContext`, `WithAllowUnsafe`, `WithOptimizationLevel`, `WithDiagnosticOption`, and `dotnet_diagnostic.*.severity` as
  global or per-file options); `build_property.*` options through named builder helpers (`BuildProperties`); incremental tests through
  `WithIncrementalTracking()` and `RerunAsync`; `UseParameters` for every snapshotted argument row; one snapshot shape per kind of
  output (host-generator output is `{ Mediator, AddKeryx }` through `HostTest.VerifyHost`, handler-generator, analyzer and code-fix
  results are `Verify(result)`). Only `KnownTypeNamesTests` builds a Roslyn compilation by hand.

## Git workflow

- The ADR, this brief, `CONTEXT.md` and `open-questions.md` are the initial commit on `main`, pushed to
  `git@github.com:RocketSurgeonsGuild/Keryx.git`.
- All phases happen on one feature branch, one commit per phase, each commit passing `mise run build` (build + tests). Commits go through
  the hk hook; never `--no-verify`. Formatting changes from the hook belong in the phase commit. The hook's `dotnet-format` step runs
  `dotnet format whitespace` only (decided 2026-11-26): the style and analyzer passes rewrote code on commit, and the build's analyzers
  (warnings as errors) enforce style instead.
- After Phase 0, push the branch and open a **draft** PR to `main`, so CI runs on every later phase. Mark it ready for review after the
  last phase (Phase 8); that step is left to the owner. Never merge it.
- Continue from one phase to the next without waiting. A failed Phase 4 gate does not stop work (decided 2026-11-26): record the numbers,
  commit Phase 4 and continue.
- After each phase, give a short summary: what was built, test status, decisions made, entries added to `open-questions.md`.

Phases 0 to 8 were first built with interface-based behaviors. The design review of 2026-11-26 replaced them with static behaviors, and
that rework landed as two further commits on the branch (7d2fd01: the C# 14 floor, the DI abstractions dependency, `ExternallyHandled`
and KRX043; f54dc49: static behaviors, hook and per-handler behaviors removed). The owner's second rework followed, one commit per step:
d8ad015 (requests handled in their own assembly, KRX023; `KeryxContracts` and `ExternallyHandled` removed; the sample order requests moved
next to their handlers; whitespace-only pre-commit formatting), 5afb535 (the `KeryxHost` MSBuild property replaces `KeryxHostAttribute`),
4b0658f (every test compilation through the testing library 11.0.2; jump-table dispatch tests), eca51b5 (one context field per shared
service) and 1fddbdd (`SyntaxFactory` emitters, switch-statement dispatch, primary-constructor links); the follow-up (2e8e4e1, 6e7465a,
bd2029b, 38c8f74) sealed the requests, dropped the contexts of pipelines that resolve nothing and built the syntax's whitespace in, and
the owner's decisions of 2026-11-27 then returned the emitters to text (100bfe1: `CodeWriter`, OQ-71; OQ-69 accepted) and dropped the
contexts of publish pipelines that resolve nothing (febb1a6, OQ-70), keep the generic `Stream` depth-0 slowdown on the release list
(decision 22), default `KeryxHost` only for .NET 10 executables, test projects and Android apps (7a94d0d, OQ-61 and OQ-62), limit
`ExcludeHandler` to notification handlers and drop the host's cross-assembly KRX005 (98bcacd: KRX039, OQ-59 and OQ-60), and hold the
unkeyed `IServiceProvider` in its own context field and number shared services by a stable sort (4df2f3d, OQ-63 and OQ-64). The phases
below describe the resulting design as what each phase builds.

## Phases

The order is fixed. Phase 3 should build the host on a handler model (request type, response type, handler class, kind, injected
parameters, attached behaviors) that Phase 7 can fill from manifests without rewriting Phase 3's emitter.

### Phase 0: scaffold

Solution, all projects (empty), Directory.Build/Packages props, global.json, mise/hk config, `build/Build.cs`, GitHub workflows, `.editorconfig`,
`AnalyzerReleases.Shipped.md`/`Unshipped.md`. `mise run build` succeeds with one trivial test per test project. Packing produces a `Keryx`
package with the analyzer assembly in `analyzers/dotnet/cs`.

**Done when:** clean clone → `mise run build` passes locally; the draft PR's CI passes.

### Phase 1: abstractions

Every public type in the ADR's Core types, Behaviors, Ordering, Notifications and Attribute reference sections, plus `Keryx.Internal`
(`KeryxHandlerAttribute`, `KeryxManifestAttribute`, `HandlerKind`; `UnitAdapter` was removed with `Unit` on 2026-12-04), for `netstandard2.0;net10.0;net11.0`. XML docs on
every public member.

- **Behaviors.** The link interfaces `INext<T>`, `INext` and `IStreamNext<T>`, the `Phase` enum, and the three kind attributes
  `RequestBehaviorAttribute`, `StreamBehaviorAttribute` and `NotificationBehaviorAttribute`. There are no behavior interfaces and no
  per-handler notification kind. `next` is a struct type argument constrained to a link interface, never a delegate: typed next
  delegates were rejected (owner decision 4 of the second rework; ADR, Alternatives considered) because a delegate call is indirect and
  not inlined, and a delegate bound to a pipeline context is allocated per scope. `GlobalBehavior`, `BehaviorOrder`, `RunsAfter` and
  `RunsBefore` target classes and methods; `RunsAfter`/`RunsBefore` have only the `typeof` form (a static class cannot be a type
  argument).
- **Host attributes.** `ExcludeBehavior` and `ExcludeHandler` (handlers of notifications and received events only, by type or, for an
  internal class, by name and assembly (OQ-117); a request or stream request handler is KRX039, owner decision 23, Phase 7). There is no `KeryxContracts` or `ExternallyHandled`
  (removed in the second rework, 2026-11-26; see `docs/future-requirements.md`), and no `KeryxHost` attribute: a host is the `KeryxHost`
  MSBuild property (Phase 3).
- **Package.** `Keryx.csproj` references `Microsoft.Extensions.DependencyInjection.Abstractions` per TFM (10.0.x for `net10.0`, 11.0.x
  for `net11.0`, 8.0.x for `netstandard2.0`), pinned in `Directory.Packages.props` (OQ-8). The .NET 11 shared framework carries the
  assembly, so the SDK's package pruning drops the reference for `net11.0` and nothing keeps it (OQ-56). The comment in
  `src/Keryx/build/Keryx.props` gives the C# 14 floor as the reason for the `LangVersion` default.

**Done when:** the abstractions compile for all three TFMs; unit tests cover `Unit` equality and `UnitAdapter` (including a zero-allocation
test on net10+); the public API snapshot lists the three kind attributes and no behavior interface, `KeryxContractsAttribute`,
`ExternallyHandledAttribute`, `KeryxHostAttribute`, generic `RunsAfter<T>`/`RunsBefore<T>`, `PublishBehaviorAttribute` or
`NotificationHandlerBehaviorAttribute`; the `KnownTypeNames` test passes; the packed `Keryx` package lists
`Microsoft.Extensions.DependencyInjection.Abstractions` in the `net10.0` and `netstandard2.0` dependency groups with the versions
above, and its `net11.0` dependency group is empty (OQ-56); a target in `Keryx.csproj` checks that in the packed nuspec after every pack.

### Phase 2: handlers, diagnostics, code fixes

Handler-candidate selection, handler partial generation (constructor, `InvokeAsync`, return adaptation, keyed/default parameter copying,
static invoker, `[KeryxHandler]` and `[assembly: KeryxManifest(FormatVersion = 1)]`). Analyzer rules KRX001–KRX007, KRX011–KRX018,
KRX021, KRX022, KRX023 and KRX024, and the shape checks for notification handlers (KRX040, KRX041). KRX001 applies in every assembly, hosts
included; KRX023 (a handler of a request or stream request declared in another assembly, decided in the second rework) is reported on
the handler's request parameter, and the generators skip that handler like any handler error. KRX024 (owner decision 14 of the second
rework) is reported by `MessageTypeAnalyzer` on a request or stream request class or record that is neither sealed nor abstract (or
closed: the `closed` modifier's text on the declaring syntax, `IsClosedTypeAttribute` in metadata, Roslyn 5.0 APIs only), in libraries and
hosts; a handler of an abstract or closed request base is KRX003. Roslyn does not return `IsClosedTypeAttribute` for a metadata type, so
a closed base from a referenced assembly is treated, and named in KRX003, as abstract (OQ-69, decided: accepted). KRX022 (language version below C# 14, OQ-52) is
reported once per compilation from the parse options; with it, the handler generator emits nothing for that project (no manifest, no
partials), so the only error the user sees is KRX022. Code fixes for KRX001 (add a handler stub, also in a host; a top-level request's new
file holds a static container), KRX002, KRX004 and KRX024 (make the type `sealed`, keeping `partial` and the other modifiers), in
`src/Keryx.Analyzers/CodeFixes`; KRX014 and its _Remove `static`_ fix are retired (owner decision 69).

**Done when:** snapshot tests cover every handler shape (nested/top-level, static/instance, every return type, keyed and default
parameters, notifications including polymorphic parameters); every diagnostic has a positive and a negative test (KRX022: C# 13 is
reported, C# 14 and `latest` are not, in a `netstandard2.0` project as well); every code fix has a before/after test; the incremental test
(ADR, Incremental generation rules) passes for the handler pipeline.

### Phase 3: host, request/response, no behaviors

The `KeryxHost` MSBuild property (ADR, Opting in): `build/Keryx.targets` defaults it after the project body and the target framework
inference (`true` for `OutputType` `Exe`/`WinExe`, `IsTestProject` or `AndroidApplication` when `TargetFrameworkIdentifier` is
`.NETCoreApp` and `TargetFrameworkVersion` is 10.0 or later, else `false`, owner decisions 25 and 26, OQ-61 and OQ-62; a value the project
sets wins, so KRX031 means an explicit `true` below `net10.0`), `build/Keryx.props` makes it a
`CompilerVisibleProperty`, `buildTransitive/` imports `build/` for transitive consumers, and every generator and analyzer reads
`build_property.KeryxHost` (unset is not a host; tests set it with the `WithKeryxHost()` builder helper). Host diagnostics without a source
location are reported with `Location.None`. KRX031 (via `build/Keryx.props` and the `System.Runtime` fallback), `KeryxMediator` (transient,
over a scoped state whose lazy pipeline contexts are created with `Interlocked.CompareExchange`), typed overloads (`IRequest` overloads return `ValueTask`), generic
`Send` with exact-type dispatch (after a null check, `if (request is null) { throw __RequestIsNull(); }`, which throws what
`ArgumentNullException.ThrowIfNull` throws and which a dispatching method with 1,000 types did not inline, owner decision 58 and OQ-88;
a switch statement with a type pattern per sealed request type, `case global::X r: return
__Dispatch0<TResponse>(r, cancellationToken);`, ending `default: throw __HandlerNotFound(request.GetType());`, and above the threshold a switch on
the index of `request.GetType()`; switch statements with one `return` per section, never switch expressions, which lose the arms' tail
calls, owner decision 16 and OQ-67; a struct request's section has no designation, `case global::S: return __Dispatch1<TResponse>(request,
cancellationToken);`, and its arm takes `IRequest<TResponse>` and unboxes, so `Send` holds no struct local and every arm stays a tail call;
a request or stream request type that is not sealed, reachable only with KRX024 suppressed, is never composed: no section, no typed overload,
so sending it throws not-found, owner decision 18 and OQ-68; typed overloads of sealed requests have no runtime type check), `Unsafe.As` result reinterpretation, `FrozenDictionary` above
the threshold, `KeryxHandlerNotFoundException`, `AddKeryx()` with factory registrations for the mediator, and pipeline contexts that
resolve each handler's injected parameters (including value-type and keyed optional parameters; no handler registrations since owner
decision 42), host namespace from `RootNamespace` with the sanitised assembly-name fallback. The host's own request types are KRX001's (the
analyzer runs in hosts too), so the host generator does not collect them; KRX030 is Phase 7's, for referenced request types. Same-assembly
handlers only. Like the handler generator, `HostGenerator` emits nothing when the parse options are below C# 14, so KRX022 stays the only
error a host with an old `LangVersion` sees. Interceptors (owner decision 61; ADR, Mediator): `InterceptedCalls` finds the host's own
calls of `ISender.Send`, `ISender.Stream` and `IPublisher.Publish` through an `ISender`, `IPublisher` or `IMediator` receiver whose
argument's static type (before its conversion) is composed with a typed overload, and `HostEmitter.Interceptors` writes
`KeryxInterceptors.Keryx.g.cs`: a `file static class` in `Keryx.Generated` with one non-generic interceptor per (method, type argument,
argument type), each with every call's `[InterceptsLocation(version, data)]`, calling the typed overload when the receiver
`is KeryxMediator` (`Unsafe.As` for a class, an unbox for a struct) and the interface call otherwise, and a `file`
`InterceptsLocationAttribute`. Each interceptor is `AggressiveInlining` and makes the interface call through a non-inlined helper of the
same class (`__Send0Fallback(sender, request, cancellationToken)` for `Send0`), so its fast path, inlined into the caller, saves no
callee-saved registers, and ILC also inlines it in a plain NativeAOT publish, which tail-called it before (owner decision 65, OQ-91; under
NativeAOT about 1 ns stays between it and the typed overload, accepted as a matter of ILC's code generation by owner decision 67, OQ-92,
decided).
`build/Keryx.targets` defaults `KeryxInterceptCalls` to `true` and adds `Keryx.Generated` to
`InterceptorsNamespaces` in a host unless it is `false`; `build/Keryx.props` makes it compiler visible; the generator emits nothing when it
is `false` or the parse options' `InterceptorsNamespaces` lacks the namespace, so CS9137 never appears. Its call candidates check the
tree's parse options for the namespace first, so a library or a host that opted out does no semantic work per call, and the interceptors
depend on a projection of the host model to its typed overloads (`TypedOverloadsModel`), so an edit that only moves locations in the host
model leaves them cached. An argument after a user-defined conversion (allowed for `Publish<TNotification>`), a call in an expression
tree (a lambda or a query over `IQueryable`, read from the operation tree) and a type argument the file cannot name are not intercepted;
a file name in a location comment has its line-ending characters replaced with `?`.

**Done when:** runtime tests send through typed and generic paths (value-type and reference-type responses, `IRequest`, struct requests);
allocation tests show 0 B after warm-up for synchronous handlers (class requests on both paths; struct requests on the typed path); a
concurrency test covers concurrent first use in one scope; a micro-benchmark compares lazy pipeline contexts against
`GetRequiredService` per call and sets the dispatch threshold (record the numbers in `open-questions-v1.md` OQ-15); generic `Send` is
tested on both sides of the threshold (decided 2026-11-26): the generated shape (type compares at the threshold, an index lookup
governing a `switch` above it), the compiled IL (a `switch` opcode above the threshold and none at or below it, read with
System.Reflection.Metadata), every request dispatched to its own handler above it, and a type derived from a handled request, with no
handler of its own, not dispatched to the base handler, as an unknown type is not (for notifications; a request or stream request type
that is not sealed, the only one a derived type can come from, is not dispatched at all: `KeryxHandlerNotFoundException` for it while its
sealed siblings still dispatch); Verify snapshots of the generated mediator per kind at and one above the
threshold; the JIT code of the generic `Send`, `Stream` and `Publish<T>` (`DOTNET_JitDisasm`, `Keryx.Benchmarks --verify`) keeps every
arm's tail call and tests each sealed type with one method-table compare; a host with
`LangVersion` 13 reports KRX022 and generates no host sources; MSBuild evaluation tests (`BuildFiles/KeryxHostPropertyTests`, the
package's files imported from `obj/*.nuget.g.props` and `.nuget.g.targets` as restore does) cover the `KeryxHost` defaults through
`build/` and `buildTransitive/` (executables and test projects on `net8.0`, `net48`, `net10.0` and `net11.0`, Android apps on
`net10.0-android` and `net8.0-android` with `AndroidApplication` set as the Android SDK leaves it, each inner build and the outer build of
a `net8.0;net10.0` test project), the project's own value, and the compiler-visible property, and the `KeryxInterceptCalls` default
and the interceptors namespace; `Hosts/InterceptorTests` snapshot the interceptors, check which calls are intercepted and which not, and
run an intercepting host (the same results and exceptions as generic dispatch, the typed overload on the stack, a recorder receiving the
interface call, KRX021 still reported), and the sample host checks, under the JIT, that its intercepted `Ping` reached the typed overload
and its cast one generic dispatch; `dotnet pack`
ships `build/`, `buildMultiTargeting/` and `buildTransitive/` (the `_KeryxCheckPackedBuildFiles` target in `Keryx.csproj` fails the pack
otherwise).

### Phase 4: behaviors

First, the gate: a **hand-written** prototype of a depth-1/3/8 struct pipeline (flat links over a pipeline context, static behavior
methods called directly) in `test/Keryx.Benchmarks/Prototype`, measured against the ADR's Phase 4 gate criteria. Where
`DisassemblyDiagnoser` does not run (macOS), judge criterion 2 from `Keryx.Benchmarks --prototype-disasm` with `DOTNET_JitDisasm` (OQ-36);
the Linux benchmarks job (Phase 8) adds the `DisassemblyDiagnoser` output. If the gate fails, do not stop (decided 2026-11-26): record the
measured numbers and the disassembly findings in `open-questions.md`, report them in the phase summary, and carry on with the struct-based
pipeline as designed. Do not switch to the hook fallback on your own.

Then request behaviors, as the ADR's Behaviors, Ordering and Performance contract sections describe them:

- **Discovery and shapes.** A behavior is a non-generic `static` class with kind attributes, declaring one `static` `Handle`/`HandleAsync`
  behavior method per kind, fully open or fully closed, with the message, `next` and an optional `CancellationToken` found by type and every
  other parameter injected. A method's kind follows from its signature (`next` constraint and message type). An open method's message
  type parameter must be constrained to the kind's message interface (`TRequest : IRequest<TResponse>`, `TRequest : IStreamRequest<TItem>`,
  `TNotification : INotification`), directly or through an interface that derives from it (`TRequest : ICommand<TResponse>`,
  `TNotification : IDomainEvent`; OQ-57); a constraint to an unrelated interface is KRX019. The response or item type parameter may be
  written annotated, `TResponse?` (`TItem?`), in `next`, the return type and the message constraint (OQ-58). KRX019 is the
  static-behavior shape rule (ADR, Behavior methods). KRX013 and KRX018 cover behavior method parameters; KRX016 covers behavior classes and methods (public outside a host, at
  least `internal` and not file-local in a host). KRX020 is retired the way KRX010 was (no descriptor, analyzer or release entry). The
  `AnalyzerReleases.Unshipped.md` descriptions of KRX019 and KRX042 match the ADR's rows.
- **Scopes and matching.** Three scopes (per target, `[assembly: Behavior]`, `[GlobalBehavior]` on the class or on a behavior method, from
  the host's own compilation). `typeof(X)` names the class and resolves to its method of the target's kind; constraints are checked on the
  method's type parameters after substitution (`IMethodSymbol.Construct` does not validate them), with the nullability of their type
  arguments; closed methods match exactly, with nullable annotations in `next` and the return type (ADR, Matching). An open method that writes `TResponse?` has the
  annotated type substituted there, and `next` and the return type must carry exactly the target's response with its nullability: it fits
  an annotated, oblivious or value type response and not a non-annotated reference one; `struct`-constrained, it fits only a nullable
  value type (OQ-58). A fit through an oblivious response is called with nullable warnings disabled, so generated code never warns.
  KRX009 for an attached behavior that does not fit its target. KRX042 for `[Behavior]` or
  `[GlobalBehavior]` where it has no effect, including `[GlobalBehavior]` on a class without a kind attribute or on a method that is not a
  behavior method.
- **Ordering.** `Phase`, `Order`, `typeof` `RunsAfter`/`RunsBefore` edges and the class name, read through the one helper (a method's
  `[BehaviorOrder]`, `[RunsAfter]`/`[RunsBefore]` list and `[GlobalBehavior]` override the class's for that kind). KRX008 is reported once
  per pair of behavior classes, and once per kind where a method overrides the class's ordering.
- **Host control.** `ExcludeBehavior` removes a class from pipelines of every kind; KRX035 lists every applied global, once per class and
  kind it makes global (OQ-57); KRX036 for an
  `ExcludeBehavior` that names nothing in any pipeline.
- **Generation.** Flat link structs for request/response pipelines. The pipeline context resolves each behavior method's injected services
  (keyed and optional forms included) in its constructor and holds them beside the handler; links call the static method with explicit type
  arguments and the arguments in declared order. `AddKeryx()` registers no behaviors. Links follow owner decision 11 of the second rework
  (ADR, Generated pipeline shape): one non-generic `readonly struct` per position with a primary constructor
  (`LinkK(__PipelineN pipeline, TRequest request)`, `notification` for a publish pipeline), an expression-bodied `InvokeAsync`, a
  target-typed `new(...)` at every behavior call and at the entry (`TNext` stays an explicit type argument), a one-line `<summary>` naming
  where `next` goes, and `global::` names without `using` aliases. Owner decision 16 (OQ-65): only a pipeline that resolves something has
  a context. A request or stream pipeline whose handler's invoker is static and whose behaviors inject nothing, and a publish pipeline
  whose handlers' invokers are all static (or that has no handlers) and whose behaviors inject nothing (owner decision 20, OQ-70), have no
  context field, no `__CreatePipelineN` and no `Volatile.Read` at the entry, and their links are nested in a `private static class` of the
  same name. Every link takes only the parameters it reads or passes on
  (`(pipeline, request)`, `(request)`, or nothing for the last link of a publish pipeline without handlers, called as `new()`), so no link
  raises CS9113 and the mediator's header suppresses nothing but the obsolete-type warnings. The publish strategy of a publish pipeline
  without a context is static, in that class (Phase 6). The gate prototype is written the same way and `--prototype-disasm` must still show
  0 B and every link inlined.
- **Shared services** (owner decisions 9 and 43; ADR, Injected parameters). Every pipeline context (request, stream, publish)
  resolves each distinct service (type and key) once, into one field, whatever the number of behavior and handler parameters that inject
  it: its behavior methods, the host's own handlers (through their static entries) and the referenced handlers it constructs share it. The
  fields are `Service0`, `Service1`, ... numbered by a stable ordinal sort of (service type, then key: none first, then the key's literal
  text), so any edit that keeps the set of services keeps every name (owner decision 28, OQ-64). The model computes this
  (`PipelineBehaviors.ShareServices`: the request or stream handler model's `ContextServices` and the publish composition's
  `NotificationPipeline.Services`, with each behavior's and handler's `ServiceSlots` indexing into them); the emitter only writes it. A
  required consumer makes the service required for all; when every consumer is optional it is resolved once into a nullable field and
  each call site applies its own default. A service only referenced handlers' constructors take is a constructor local, not a field
  (`ContextServiceModel.Held`). A transient shared by several behavior methods or handlers is one instance per scope and pipeline, a
  notification's handlers included. The unkeyed `IServiceProvider` is not a numbered service (owner decision 27, OQ-63): the context holds
  the provider it is built with in its own `ServiceProvider` field (never resolved; the model's `ContextServiceProvider`, slot
  `PipelineBehaviors.ServiceProviderSlot`) when a behavior method or one of the host's own handlers (through its static entry) injects it;
  a referenced handler's constructor receives the context's constructor provider directly; otherwise there is no such field. A keyed `IServiceProvider` is an ordinary keyed service; `IServiceScope` has no special case.

**Done when:**

- snapshot tests for request pipelines of depth 0–8 show static calls with explicit type arguments, injected services held by the pipeline
  context, and no behavior registrations in `AddKeryx()`;
- KRX019 has a positive test for each shape case (class not `static`, generic class, kind attribute without a method, two methods of one
  kind, partially open method, extra type parameter, `next` without the `struct` constraint, wrong return type, closed method whose `next`
  does not carry the request's response, a method whose `next` constraint and message type belong to different kinds, and an open method of
  each kind whose message type parameter lacks the kind's message constraint or is constrained to an unrelated interface) and negative
  tests (one class with all three kinds; `Handle` and `HandleAsync` side by side; an open method of each kind with the message constraint
  plus further constraints; a closed method, which needs no message constraint); a message constraint through a derived interface of
  each kind is accepted, matched to the targets of that interface only, and its generated code compiles and runs (OQ-57); an open method
  that writes `TResponse?` (`TItem?`) is not KRX019 and has snapshot and compile-and-run tests for `string?`, an oblivious `string`, `int`
  and `int?`, with the non-annotated `string` case skipped as a global behavior and KRX009 as an attached one, for requests and streams
  (OQ-58), and partially annotated methods (only the message constraint, only `next` and the return type, `class`-constrained) and
  closed methods with an annotated `next` or return type compile without warnings for every fit; KRX013, KRX016 and KRX018 have positive and negative tests on behavior methods; KRX020 is not reported
  anywhere;
- KRX009, KRX035 (including a global behavior marked only on a method, and one class global for three kinds listed once per kind), KRX036 for `ExcludeBehavior` and KRX042 (the `[GlobalBehavior]`
  cases) have positive and negative tests, and `[assembly: Behavior(typeof(X))]` naming a non-behavior reports nothing;
- matching tests cover open and closed methods of every kind, each constraint kind and nullable annotations; ordering tests cover every
  sort rule and every KRX008 case with `typeof` edges, a method-level `[BehaviorOrder]` and `[RunsAfter]` overriding the class's for one
  kind, a two-kind class whose method overrides `[RunsAfter]` (KRX008 reported per kind), and `[GlobalBehavior]` on a method only;
  `ExcludeBehavior` removes a class from pipelines of every kind;
- allocation tests show 0 B per `Send` at depths 1, 3 and 8 (typed and generic), with behaviors that take injected services (and the
  scope's `IServiceProvider`) and with
  `async` behaviors whose work completes synchronously, on an optimized (Release) test host;
- `PipelineGeneratorTests.Should_Give_No_Context_To_A_Pipeline_That_Resolves_Nothing` snapshots request, stream and publish pipelines
  that resolve nothing (no context, links in a static class) beside ones that resolve a service, with every link taking only what it
  reads or passes on, and the host compiles without warnings with no CS9113 suppression (OQ-65);
- `Behaviors/SharedServiceTests`: a snapshot of request, stream and publish pipelines whose four behaviors each inject `IClock` shows one
  field per context; keyed and unkeyed services of one type stay separate; a required consumer makes a service required for optional
  consumers too; consumers that are all optional keep their own defaults (generated code and at run time); every behavior of a pipeline
  receives the same instance of a transient, and every `IServiceProvider` (required or optional, of request, stream and publish behaviors
  and of request and notification handlers) receives the scope's provider; a snapshot of request, stream and publish pipelines whose
  behaviors inject only `IServiceProvider` shows one `ServiceProvider` field per context and no `ServiceN`, a keyed `IServiceProvider` is
  a numbered keyed service beside it, and a handler's context field holds the scope's provider (OQ-63); services are numbered by type and key,
  not first use, and adding a behavior that injects services the pipeline already shares, in any order, leaves the pipeline's context
  services (model and fields) unchanged (OQ-64);
- the gate's three criteria are recorded in the phase summary and in `open-questions-v1.md`. A failed gate does not block this line: if
  criterion 1 (0 B at depths 1, 3 and 8) failed, follow `open-questions-v1.md` OQ-22 for the 0 B allocation tests.

### Phase 5: streaming

Stream dispatch (typed and generic), no-behavior pass-through (the handler's enumerable returned as is), `[StreamBehavior]` behavior
methods that wrap the stream, called directly through flat `IStreamNext<TItem>` link structs (`StreamLinkK`) with their injected services
read from the pipeline context (each distinct service once, shared as Phase 4's "Shared services" describes), the token rules (two tokens linked once, at the outermost element), synchronous validation of null and
unknown requests. Stream behaviors use the same scopes, matching, ordering and diagnostics as request behaviors. There are no hook
behaviors and no fused segments.

**Done when:**

- runtime tests cover stream behaviors that re-yield, filter, map, call `next` twice and do not call it, exceptions from the handler and
  from stream behaviors, a synchronous throw from an outermost non-iterator stream behavior (it comes from the `Stream()` call itself),
  and cancellation through both tokens with a stream behavior outermost;
- KRX019 tests cover the stream-kind shape cases (Phase 4 list);
- scope tests (per target, `[assembly: Behavior]`, `[GlobalBehavior]`) and constraint-matching tests for open stream behavior methods,
  substituted with `TRequest`/`TItem`, and ordering tests by `Phase`, `Order` and `RunsAfter`/`RunsBefore`;
- generator snapshot tests of stream pipelines at depths 0, 1, 3 and 8: the `StreamLinkK` structs and each behavior method called
  directly with explicit type arguments;
- allocation tests show 0 extra with no behaviors, one iterator per stream behavior per `Stream` call, and 0 per item; the two-token test
  asserts exactly one linked `CancellationTokenSource` in total with a stream behavior outermost when two distinct cancellable tokens are
  supplied, and none when one token is `default` or the two are equal;
- generic `Stream` is tested on both sides of the dispatch threshold, as generic `Send` is (Phase 3): the generated shape and the
  compiled IL at the threshold and one above, every stream request streaming from its own handler above it, and an unknown type, or a
  stream request type that is not sealed (KRX024 suppressed, so the host does not compose it; OQ-68), throwing
  `KeryxHandlerNotFoundException` when `Stream` is called while its sealed siblings still stream.

### Phase 6: notifications

Publish dispatch (typed and generic; generic `Publish` keeps exact-type `when` guards, `case var _ when notificationType ==
typeof(X):`, ending `default: return default;`, because notification types need not be sealed and a type pattern would send an unknown
derived notification to its base type's pipeline), handler lists with polymorphic expansion and `[HandlerOrder]`, sequential and
parallel strategies, run-all-then-`AggregateException` (also for one failure and on cancellation), boxing-free generic `Publish` for
struct notifications (its null check is `if (notification is null) { throw new ArgumentNullException(nameof(notification)); }`, not
`ThrowIfNull(object)`, which would box; decision 64 found that, unlike `Send`'s, it needs no helper, OQ-88), KRX037. Parallel publish
exactly as the ADR's Publish strategy section defines it. `open-questions-v1.md` OQ-3, OQ-4, OQ-5, OQ-17 and OQ-18 record the decisions
this phase follows.

`[NotificationBehavior]` wraps the whole publish once, also with zero handlers, uses `INext` and returns `ValueTask`; it is attached with
`[Behavior]` on the notification type, `[assembly: Behavior]` in the notification type's assembly or `[GlobalBehavior]`, and its
`TNotification` is the concrete published type; the publish pipeline context shares its behaviors' injected services as Phase 4's "Shared
services" describes. Handlers in a publish are called directly under both strategies: there are no per-handler pipelines or links. The
publish strategy (`RunHandlers`, and `RunHandlersAsync` for the sequential strategy) is a method of the pipeline context; a publish pipeline
that resolves nothing (every handler's invoker static, nothing injected; owner decision 20, OQ-70) has no context, and its strategy is
`static` in `private static class __NotificationN`, called as `__NotificationN.RunHandlers(notification, cancellationToken)` from the entry
or the last link. The handler generator writes no `Behaviors` for a notification handler, and the analyzer reports KRX042 for `[Behavior]`
on a notification handler method.

**Done when:** tests cover zero/one/many handlers, polymorphic handlers, ordering, both strategies, failures in several handlers and
cancellation; notification behavior tests cover all three scopes, zero handlers, both strategies, an exception propagating unwrapped and a
synchronous throw from the outermost behavior; an `[assembly: Behavior]` naming a `[NotificationBehavior]` applies in the notification
type's assembly, and in an assembly that declares notification handlers but not the notification type it changes no publish pipeline;
KRX042 has positive tests for `[Behavior]` on a notification handler method (exact-type and polymorphic), and it changes no generated
code; snapshot tests of publish pipelines at depths 0, 1, 3 and 8 show the handlers called directly under both strategies, and snapshots
of a publish pipeline that resolves nothing (sequential and parallel, with and without behaviors) show no context and a static strategy;
allocation tests show 0 B for a sequential publish (with behaviors that take injected services) and for a parallel publish with
synchronous handlers, with and without a context;
generic `Publish<TNotification>` is tested on both sides of the dispatch threshold, as generic `Send` is (Phase 3): the generated shape and
the compiled IL at the threshold and one above, every notification type reaching its own handlers above it, and an unknown type or a type
derived from a handled notification type (unknown to the host) running nothing.

### Phase 7: cross-assembly discovery

Reference `Specular.Scanning.Sources` 0.4.3-beta.2 (exact, `PrivateAssets=all`) plus `System.Text.Json` and
`System.Collections.Immutable` as it requires; ship `System.Text.Json.dll` beside the analyzer; let Specular's pack helper add its cache
targets to the package. One `context.Scan<KeryxReferenceModel>("Keryx", requests, transform)` call over the three scans in the ADR
(an `IncrementalValuesProvider<ScanRequest>`, results read by position); projection cached in ScanCache with a source-generated
`JsonSerializerContext` and the `ProjectionDataVersion` constant, bumped whenever the projection changes. Merge own and referenced handlers
into the Phase 3 model.

- The scan finds global behavior classes whose `[GlobalBehavior]` is on the class or only on a behavior method; KRX035 lists both.
- Host rules KRX030 for referenced request types, including those declared in another host (OQ-16), KRX032,
  KRX033, and KRX034, which also covers the injected parameter types of a referenced behavior method (OQ-47), per kind: KRX034 names the
  behavior method and its kind, and the class stays in the pipelines of the kinds whose methods resolve (OQ-57). `ExcludeHandler` for referenced notification handlers, with KRX036 for one that removes nothing.
- A request's handler lives in the request's own assembly (second rework): KRX030 is a safety net for referenced request types (an
  internal handler of a referenced host, a library built with KRX001 suppressed); a host's handler of a referenced request is KRX023.
  `ExcludeHandler` names only notification handlers: naming a request or stream request handler, referenced or the host's own, is the
  host error KRX039 on the attribute, and the handler stays (owner decision 23, OQ-59); tests swap a request handler's behavior through
  its injected services. The host has no cross-assembly KRX005 (owner decision 24, OQ-60): KRX005 is the analyzer's rule within one
  assembly, and two manifests naming handlers of one request (possible only by hand) leave the request undispatched.
  There is no `ExternallyHandled`. Outside a host, `ExcludeHandler` and `ExcludeBehavior` have no effect and the analyzer reports
  warning KRX043 on each (OQ-54). KRX023, KRX039 and KRX043 have descriptors, help links and `AnalyzerReleases.Unshipped.md` entries,
  and the `AnalyzerReleases.Unshipped.md` descriptions of KRX005, KRX034 and KRX036 match the ADR's rows.
- A referenced request or stream request type that is not sealed (its library suppressed KRX024) is the host error KRX038, without a
  location, naming the type and its assembly; the host composes no part of it (no dispatch section, no typed overload; sending it throws
  `KeryxHandlerNotFoundException`), and it counts as handled, so there is no KRX030 on top. The host's own type that is not sealed is its
  KRX024, not KRX038, and is not composed either (owner decision 18, OQ-68).
- A `[Behavior]` on a referenced notification type that does not fit the type as the host resolves it is KRX009 without a location,
  naming the notification type and the behavior; the behavior is skipped and the rest of the publish pipeline kept
  (OQ-55).
- Samples: `samples/hosts/` (an ASP.NET Core or console host) and `samples/libraries/` (a contracts library with the order
  notifications, targeting `netstandard2.0`, and a handler library with the order requests next to their handlers, a global static
  behavior and notification handlers). Every open behavior method in the samples constrains its message type parameter; `samples/hosts/README.md` and
  `samples/libraries/README.md` name the static behavior classes. CI job: publish the sample host with `PublishAot=true`, fail on
  IL2xxx/IL3xxx, run it.

**Done when:** the samples build and run end to end; tests cover a host with project and metadata references, a missing reference
(KRX034), a missing injected parameter type of a referenced behavior method (KRX034; a two-kind class whose other kind still runs and is
the only kind KRX035 lists, as a global, attached and `[assembly: Behavior]` behavior, reported once), a referenced global behavior that writes `TResponse?` (fits and runs for the same targets as in source), a newer format version (KRX032), a Keryx reference
without a manifest (KRX033), duplicate handlers inside one referenced assembly (no host diagnostic, not dispatched), exclusion of a
referenced notification handler (including one whose types the host cannot resolve, and KRX036 for `ExcludeHandler`), KRX039 for a
referenced or own request and stream request handler named in `ExcludeHandler` (the handler still dispatched; a referenced one the host
cannot resolve is KRX034), a referenced global behavior marked only on a method, KRX023 for a host's handler of a referenced request
(also when the host names the referenced handler in `ExcludeHandler`, then beside KRX039), KRX030
for a referenced request without a handler, KRX038 for a referenced request and stream request type that is not sealed (not for the
host's own type, an abstract or closed base, a sealed type or a notification; at run time not dispatched while a sealed sibling is),
KRX043 for `ExcludeHandler` and `ExcludeBehavior` in a library (and not in a host), host
KRX009 for a
`[Behavior]` on a referenced notification type that no longer fits (the other publish behaviors still run; a fitting one reports nothing),
and a test host that references an app host (KRX030 for an app request whose handler is internal, nothing for one whose handler is
public); the incremental test shows downstream steps cached after an unrelated edit and `Modified` after a manifest change, and a
`ProjectionDataVersion` bump invalidates the cache; the AOT job passes.

### Phase 8: benchmarks, README, notes

The benchmark suite in the ADR's Benchmarks section (baseline, Keryx, Mediator 3.0.2 scoped and singleton, MediatR 15.x without a key,
Immediate.Handlers 4.4.0, ZeroAlloc.Mediator 7.0.1), each library in its own project under `test/benchmark-subjects`. The Keryx subject uses
static behavior methods with the message constraint; there is no hook-behavior stream variant (OQ-51). Beside the depth scenarios,
real-world `Ping` -> `Pong` scenarios (owner decision 30): a plain handler from the long-lived scope and with a scope per request (create
the scope, resolve the entry point, send, dispose, inside the measured method), a logging behavior (Microsoft.Extensions.Logging to an
in-memory provider that formats every message, bounded) and a validation behavior (a hand-written `IValidator<TRequest>`) around a handler
with a scoped repository, from the long-lived scope and per request, and a handler running a parameterized query against an in-memory
Microsoft.Data.Sqlite database seeded once per process; and (decision 30d) `Pinged` notifications to 1 and 5 handlers (a repository lookup
and a log message each) published per request scope, again with the logging behavior as a notification behavior (Keryx only: the other
libraries' behaviors wrap requests only), to handlers that await the SQLite query published sequentially, and with each library's parallel
strategy (Keryx `PublishStrategy.Parallel`, Mediator and MediatR `TaskWhenAllPublisher`, ZeroAlloc.Mediator `[ParallelNotification]`;
Mediator's is per assembly, so `Keryx.Benchmarks.MediatorParallel` is its own subject project). The same publishes go to 25, 50 and 100
handlers too (owner decision 41: `PublishTo{25,50,100}`, `RealWorldPublish{25,50,100}ScopePerRequest`,
`RealWorldPublishBehavior{25,50,100}ScopePerRequest`, `RealWorldPublishAsync{25,50,100}`, `RealWorldPublishParallel{25,50,100}`), from
fan-out projects of their own, one per library and configuration (`test/benchmark-subjects/Keryx.Benchmarks.FanOut.*`, so no other subject's
generated code or scope state changes; OQ-78), whose code and benchmark classes `test/benchmark-subjects/GenerateFanOut.cs` writes from one
list (`dotnet run --file test/benchmark-subjects/GenerateFanOut.cs`; CI runs it with `-- --check`); `Subjects` builds their containers only
for those classes (`FanOutBenchmark`), and ZeroAlloc.Mediator's comes in under the extern alias `ZeroAllocFanOut` (open-questions-v1, "Publish
to 25, 50 and 100 handlers"). The handler-shape classes (`HandlerShapes{Behaviors,BehaviorsScopePerRequest,Publish1ScopePerRequest,
Publish5ScopePerRequest}`, owner decisions 81 and 83) run the real-world scenarios with Keryx's handlers in each handler shape, from
`test/benchmark-subjects/Keryx.Benchmarks.HandlerShapes.KeryxHost`, whose container `Subjects` builds only for them
(`HandlerShapeBenchmark`). `DispatchScale{20,50,1000}` (owner decision 54; owner decision 68 dropped the 100-type host, which measured
Keryx the same as 50) send a fixed-seed sequence of 1,024 requests over that many request types through each library's generic entry point,
from one project per library and size (`test/benchmark-subjects/Keryx.Benchmarks.Dispatch{N}.*`, written with the classes by
`test/benchmark-subjects/GenerateDispatchScale.cs`, which CI also runs with `-- --check`, failing also on files, folders and `Keryx.slnx`
entries in the subject folders it does not write), against a hand-written dispatch of Keryx's shape as the floor; `--verify` also runs the
whole sequence and checks that every call reaches its own request type's handler (`Probe.TakeLastHandler`) and each handler's hits;
ZeroAlloc.Mediator, whose `IMediator` has a `Send` overload per request type and no generic one, is n/a there, as Immediate.Handlers is
(owner decision 59, OQ-86); the NativeAOT Dry job's non-zero bytes for some Keryx rows are the benchmark process's floor, not Keryx's code:
the runtime's finalizer thread trims each `ArrayPool<T>.Shared` the process has used (336 B a pool; 672 B at 20 types, 1,008 B where a
`FrozenDictionary` adds `ArrayPool<int>`) while BenchmarkDotNet's allocation window is open, so a NativeAOT row's bytes are its GC line's
less that floor (owner decision 60, OQ-87).
Measured 2026-11-28 at 5d005c2, class by class under the JIT and then NativeAOT with the README's job and the quiet-machine guard (each
class that another process overlapped ran again), and again for owner decision 58 (2026-11-29, before and after its change, interleaved),
whose run the README's table per size shows with both runtimes: Keryx allocates 0 B per call at every size under both, measures 1.14 and
1.32 times the floor under the JIT at 20 and 50 types and 1.77 at 1,000 (2.15 before decision 58's null check); decision 58 found the rest
outside the generated code (the caller's resolution of the generic virtual `Send`, and under NativeAOT a call from the arm to a handler ILC
did not inline; OQ-88), the second because the benchmark handlers called the verification probe, whose body the benchmark builds compiled
out but not its call. Owner decision 62 (OQ-89, decided) drops the call: ILC now inlines those handlers into Keryx's arms, and under
NativeAOT Keryx measures 1.15 times the floor at 20 types (4.65 against 13.2 ns before, in an adjacent pair) and 0.99 and 0.98 times above
the threshold (inline dispatch sections, which measured faster under NativeAOT while the probe call was there, are rejected for both
runtimes by owner decision 66, OQ-90, decided 2026-11-30: re-measured for owner decision 63 at dccae16, they are slower than the arms under
NativeAOT, 4.84 against 4.46 and 4.49 ns at 20 types and 5.6 against 2.6 to 2.9 ns in the comparison host's generic `Send` (`SendSyncDepth0`
and `SendSyncDepth8`), because ILC builds each inlined core's result in a zeroed stack frame, and under the JIT in those two, while at 20
types under the JIT they measure as the arms; no `PublishAot` variant, which BenchmarkDotNet's NativeAOT toolchain would not have measured
since it sets `PublishAot` only in its generated project, not in the subjects it references; the generated code is unchanged); from 20 types
(type-pattern switch) to 50 (index switch) the floor goes from 3.87 to 9.10 ns under the JIT and from 4.03 to 20.9 ns under NativeAOT (Keryx
4.41 to 12.0 and 4.65 to 20.8 ns), and since these sizes change the shape and the number of types together they do not show how much of that
step is the shape; Keryx's is the fastest generic entry point at every size under the JIT and at 20 and 1,000 types under NativeAOT, and at
50 types under NativeAOT it measures what Mediator singleton's does (20.8 against 20.9 ns, in the adjacent re-pair), which was faster there
before decision 62 (21.1 against 32.8 ns). Decisions 54, 58, 62, 63, 66 and 68 are done (63: OQ-90 re-measured; 66: OQ-90 decided, the arms
kept; 68, 2026-12-01: the 100-type host and its five subject projects removed, no re-measurement). `SendSyncDepth0.Keryx_Intercepted` (owner
decision 61) measures an intercepted `IMediator.Send`: since owner decision 65 (OQ-91, decided 2026-11-30) 0.31 and 0.32 ns under the JIT
and 1.49 and 1.51 ns under NativeAOT (1.90 and 1.89 ns before, in adjacent pairs), against the typed overload's 0.00 and 0.51 ns; the
NativeAOT remainder is accepted as a matter of ILC's code generation, with no generator change (owner decision 67, OQ-92, decided
2026-11-30).
The same bodies in every subject, 104 real-world benchmarks that `--verify` counts (416 comparison benchmarks in all with the fan-out,
dispatch-scaling and handler-shape ones and `SendSyncDepth0.Keryx_Intercepted`, owner decision 61; 378 and 38 n/a under NativeAOT), the setup
confirmed by the owner (decision 33, OQ-72) and written in the ADR's Benchmarks section ("Real-world setup rules"); every logging
behavior and the baseline read the message type's name once per type through `MessageName<T>` in `Keryx.Benchmarks.Common` (decision 36,
OQ-75). The comparison suite also runs with BenchmarkDotNet's NativeAOT toolchain (owner decisions 29 and 31, `--runtimes nativeaot10.0`): a
subject that cannot run there is n/a with the reason found by building and running it (MediatR 15, in every scenario;
`Comparison/NativeAot.cs`), and `--verify` runs in the benchmark project published with NativeAOT (`-p:KeryxBenchmarksNativeAot=true`), with
no trim or AOT warning in Keryx's own code and none suppressed (open-questions-v1, "NativeAOT benchmark run"). The verification probe is
compiled out of the builds BenchmarkDotNet makes, calls included (decisions 34 and 62, OQ-73 and OQ-89): `Program.cs` sets
`KeryxBenchmarksProbe=false` in its environment before BenchmarkDotNet builds; every other build of the subjects and Common defines
`KERYX_BENCHMARKS_PROBE` (`test/benchmark-subjects/Directory.Build.props`), on which `Probe.Hit()` and `Probe.Hit(int)` are `[Conditional]`,
so the benchmark builds have no call in their IL and `Probe.Enabled` is a `const` `false` there; `--verify` builds without the property and
keeps the calls. Every comparison benchmark's `[GlobalSetup]` throws unless `Probe.IsCompiledOut()` (Common was built without the symbol)
and, after building the subjects, when a loaded subject carries the assembly metadata `KeryxBenchmarksProbe`, which
`test/benchmark-subjects/Directory.Build.targets` gives every project compiled with the symbol, so a benchmark build with the probe in any
subject fails the run (the CI Dry jobs enforce it; `--inProcess` runs the runner's probe-on build and fails too; `--verify` calls
`CreateSubjects()` instead). The benchmarks workflow runs the suite with `--verify` and `--job Dry`, a NativeAOT job publishes it with
NativeAOT, runs `--verify` in that binary and runs it with `--job Dry --runtimes nativeaot10.0` (the Phase 4 prototype is JIT-only and left
out there; run `--runtimes nativeaot10.0` on its own, since side by side with the JIT the NativeAOT rows get no ratios), and a Linux job
runs `--filter *PipelinePrototype*` with `DisassemblyDiagnoser` (OQ-36), whose output is the CI evidence for gate criterion 2. The README's
tables come from one full local run of the comparison suite under the JIT and right after it under NativeAOT (owner decision 32:
IterationCount=15, IterationTime=200ms, LaunchCount=1, WarmupCount=5, built from a clean copy of the measured commit, nothing else running;
the README states the date, commit and environment and shows the NativeAOT times beside the JIT times); the run of 2026-11-27 at 1652e50 is
recorded in open-questions-v1 ("Full benchmark run") and raised OQ-74 (the `IMediator` forwarding registration's scope entry; decided:
transient forwarders, owner decision 35) and OQ-75 (the benchmark behaviors' type names under NativeAOT; decided: `MessageName<T>`, owner
decision 36). Decision 37's full run (2026-11-27, at 3575a50, after decisions 34 to 36, recorded in the same entry) showed that with a scope
per request Keryx's `IMediator` rows allocate what its typed rows allocate, and under NativeAOT the typed `Send` stays at 1.40 to 1.41 ns at
every depth and the behavior rows allocate what they allocate under the JIT. It raised OQ-77: BenchmarkDotNet 0.15.8 cannot measure the
direct call's NativeAOT `Publish` to one handler with the job (its pilot reads 0 ns and throws). Decided (owner decision 39): the runner's
config gives that benchmark's NativeAOT job a fixed invocation count, 160,000,000 calls per iteration, which skips the pilot
(`Comparison/FixedInvocationCount.cs`, an orderer, the one place BenchmarkDotNet lets the config change a single case; it keeps the case in
its class's logical group, so it stays the baseline), while the JIT and Dry jobs and every other benchmark keep their settings, so a full
NativeAOT run of `--filter '*Comparison*'` no longer fails on it (proved on `PublishTo1`). The direct call's `Publish` to 25, 50 and 100
handlers (decision 41) has the same shape; the third run's pilot measured all three, and owner decision 52 (OQ-81, decided) gives their
NativeAOT jobs fixed counts as a safeguard, 115,000,000, 115,000,000 and 1,250,000 calls per iteration (about what that pilot chose), proved
by a NativeAOT run of the three classes (0.66, 0.66 and 159 ns). The current tables are that third full run (2026-11-28, at bdaf06f, after
owner decisions 41 to 46; same entry), run class by class under the JIT and then NativeAOT with a guard that waits for a quiet machine and
re-runs a class another build or benchmark overlapped (none did): with a scope per request Keryx's typed `Send` of `Ping` measures 29.9 ns
and 192 B (the direct call 49.9 ns and 368 B), the behaviors 268 ns and 1,048 B, and a publish to 5 handlers 316 ns and 816 B, below the
direct call and ZeroAlloc.Mediator; the 25, 50 and 100 handler classes have their tables. Its NativeAOT half has since been replaced by
owner decision 62's NativeAOT run of every comparison class (2026-11-29 and 30, at 68f4e36 with the probe's calls dropped, OQ-89), whose
before/after pairs (adjacent, 3 to 12 minutes apart) moved only the dispatch-scaling rows, the direct call's synchronous `Send`, Keryx's
(typed at depth 0, `IMediator` at depths 0 and 8) and Immediate.Handlers'; the JIT tables stay. It raised OQ-82: under the JIT the typed
`Send` with a yielding handler measured 1.11 to 1.47 times the direct call in every yielding class, reproduced, while `IMediator` did not.
Decided (owner decision 53): an interleaved bisect of three of those classes over 2c97e91, the rework's commits, bdaf06f and HEAD (four
rounds on a quiet machine) found the same generated typed path and the same Tier-1 code of the benchmark method at every commit; the depth
rows did not reproduce, and `SendUnitYieldTask`'s typed row moved only at bdaf06f, which changed no Keryx code, so it is the thread-pool hop
of `Task.Yield()` and is closed with no code change. Owner decision 49 (OQ-78): `KeryxContextPadding=true` (an environment variable, like
`KeryxDispatchPadding`) compiles 40 more pipelines with a context into the Keryx benchmark host (`ContextPadding.cs`; 50 in all, every kind
still below the dispatch threshold), on which a read of slot 0 only and 16-field pages were measured against the per-field scope state,
interleaved; both regressed the long-lived rows (the slot-0 read 0.6 to 1.2 ns per call for every pipeline but one, the pages 0.35 to 0.5 ns
on the generic `Send`), so the generator did not change.

README, written to the ADR: install, the `Microsoft.Extensions.DependencyInjection.Abstractions` dependency, minimum SDK (.NET 10) and
C# 14, handler rules, quick start (`AddKeryx()` registers neither handlers nor behaviors), behaviors (the three kind attributes, `[NotificationBehavior]`
wrapping the whole publish, examples with the message constraint, attaching per target on a request or stream handler method or on the
notification type), streaming (stream behaviors only), notifications (handlers have no behaviors of their own), hosts (the transient mediator over a
scoped state; pipeline contexts call the host's own handlers through their static entries and construct only referenced handlers; a host referenced by another host keeps the handlers it wants composed public, enforced by KRX030;
KRX043), where requests are handled (their own assembly; KRX023) and what contracts assemblies hold (notifications), testing handlers
through `InvokeAsync`, a diagnostics table matching the ADR with help links (KRX020 retired, KRX023, KRX024, KRX038 and KRX043 included), and benchmark results from a local run with machine details (JIT and NativeAOT; decision 32's rules, the third full run at bdaf06f, and
the dispatch-scaling tables from their own run for owner decision 58; the NativeAOT tables and the dispatch-scaling NativeAOT columns
from decision 62's run without the probe's calls). A short "what is left" note in
`docs/whats-left.md`.

**Done when:** benchmarks run locally and in CI with `--job Dry`, under the JIT and under NativeAOT, and `Keryx.Benchmarks --verify`
passes in both builds; the Linux `PipelinePrototype`
job runs, and its output (the static behavior method and `next.InvokeAsync` called directly) is recorded with the gate result in
`open-questions-v1.md`; the README is complete, its tables come from a local run, and every hit of a grep of `Readme.md` for the removed
names (`PipelineBehavior`, `IStreamHookBehavior`, `PublishBehavior`, `NotificationHandlerBehavior`, per-handler, per-publish,
`RunsAfter<`, hook) is checked against the ADR; `git grep` in `src/`, `test/` (including `test/benchmark-subjects`) and `samples/` finds no
`IRequestPipelineBehavior`, `IStreamHookBehavior`, `INotificationPipelineBehavior`, `INotificationHandlerPipelineBehavior`,
`NotificationHandlerBehavior`, `PublishBehavior` or generic `RunsAfter<T>`/`RunsBefore<T>` (the other libraries' subjects keep those
libraries' own `IPipelineBehavior` and `IStreamPipelineBehavior`), and no hook-behavior code, test or benchmark variant is left; the
`AnalyzerReleases.Unshipped.md` descriptions match the README's diagnostics table and the ADR; `docs/whats-left.md` is current, and its
before-release list keeps the comparison re-run on the release candidate, including the generic `Stream` depth-0 row that measured 20 to
60 ns slower after the type patterns (owner decision 22: tracked for the release, not investigated now); `mise run build` passes and the
draft PR's CI is green. Marking the PR ready for review is left to the owner.
