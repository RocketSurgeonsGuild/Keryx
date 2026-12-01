# Open questions

This file collects questions raised while writing or implementing [ADR 0001](0001-keryx-mediator.md). Each entry states the gap, what the
implementation does until it is decided (the safest option), and a proposed answer. The ADR stays authoritative. When an entry is
decided, fold the answer into the ADR and move the entry to **Decided** with the date.

Implementers: add new entries at the end of **Open**, tell the user, and continue with the stated interim behavior. Do not change the ADR
on your own. Every open entry has an **Interim** line; that is what the code does until the entry is decided.

Entries that were Open with Interim and Proposal text keep it as a record and end with a **Decision** line; earlier entries state the
decision directly. Where the two disagree, the Decision line and the ADR win. Entries decided on 2026-11-26 after the review of the
whole design follow the "Static behaviors" and "Stream hook behaviors removed" entries; the owner's second round of decisions the same
day added "One notification behavior kind" and "Message constraint on open behavior methods" after those two, and decided OQ-52 to
OQ-54 (at the end). OQ-55 was raised afterwards, while reviewing that round, and decided the same day (at the end). OQ-56 to OQ-58 were
raised while implementing the static-behavior rework and decided by the owner the same day (at the end). The owner's decisions for the
second rework (2026-11-26) follow OQ-58 at the end, starting with "Requests are handled in their own assembly"; OQ-59 and OQ-60 were
raised while implementing it and were decided by the owner on 2026-11-27 (at the end), and OQ-61 and OQ-62 were raised while
implementing "A host is an MSBuild property" and were decided by the owner on 2026-11-27 (at the end). "Test compilations go through the
testing library" and "Jump-table dispatch has tests" (decisions 6, 8, 10 and 13) follow, and "A pipeline context resolves each shared
service once" (decision 9) follows; OQ-63 and OQ-64 were raised while implementing it and were decided by the owner on 2026-11-27 (at
the end). "Generated code is built with SyntaxFactory", "Generic dispatch is a switch expression" and "Links with primary constructors"
(decisions 5, 7 and 11) follow; OQ-65 to OQ-67 were raised while implementing them. "`next` stays a struct link
interface" (decision 4, which keeps the design as it was) follows. OQ-67, decided by the owner (decision 16), and "Requests are sealed"
(decision 14) follow; OQ-68 and OQ-69 were raised while implementing them, and OQ-68, decided by the owner (decision 18),
follows. OQ-65, decided by the owner (decision 16), follows; OQ-70 was raised while implementing it. OQ-66, decided by
the owner (decision 16), follows; OQ-71 was raised while implementing it. OQ-69, OQ-71 and OQ-70, decided by the owner on 2026-11-27
(decisions 19, 21 and 20), follow; decision 21 supersedes "Generated code is built with SyntaxFactory" and OQ-66's implementation.
"Generic `Stream` at depth 0 is tracked for the release" (decision 22, 2026-11-27) follows. OQ-61 and OQ-62, decided by the owner on
2026-11-27 (decisions 25 and 26), follow, then OQ-59 and OQ-60 (decisions 23 and 24, the same day), and OQ-63 and OQ-64 (decisions 27
and 28, the same day). "Real-world benchmark scenarios" (decision 30, 2026-11-27) and "NativeAOT benchmark run" (decisions 29 and 31,
the same day) follow; OQ-72 was raised while implementing the first and OQ-73 while implementing the second. "Full benchmark run"
(decision 32, the same day) follows; OQ-74 and OQ-75 were raised while doing it. OQ-74, decided by the owner on 2026-11-27 (decision 35),
follows; OQ-76 was raised while implementing it. OQ-72, OQ-73 and OQ-75, decided by the owner the same day (decisions 33, 34
and 36), follow. Decision 37's run (the same day) is recorded in "Full benchmark run" and in those entries; OQ-77 was raised while
doing it. OQ-76 and OQ-77, decided by the owner the same day (decisions 38 and 39), follow. "The mediator is transient over a scoped
state" (owner decisions 46 and 47, 2026-11-28; it supersedes decision 35's one-mediator-per-scope guarantee and changes decision 38's
trade-off) and "Handlers are not registered" (owner decisions 42, 44 and 45, the same day) follow; OQ-78 was raised while implementing
decision 47 and OQ-79 while implementing decision 44 (both are decided, below). "Handlers and behaviors share a context's services" (owner decision
43, the same day) follows, and "Publish to 25, 50 and 100 handlers" (owner decision 41, with decision 48's note, the same day) comes
last; OQ-80 and OQ-81 were raised while implementing it (both decided, below). The full run after those
decisions is recorded in "Full benchmark run" (third run, 2026-11-28); it measured OQ-81's cases and raised OQ-82 (decided, below).
OQ-79, decided by the owner on 2026-11-28 (decision 50), follows; OQ-83 was raised while implementing it and OQ-84 by its review (both
decided, at the end).
OQ-80, decided by the owner the same day (decision 51), follows; OQ-85 was raised while implementing it (decided, at the end). OQ-81,
decided by the owner the same day (decision 52), follows, then OQ-82, decided by the owner the same day (decision 53), and OQ-78,
decided by the owner the same day (decision 49), comes after them. OQ-86 was raised while implementing owner decision 54 (the
dispatch-scaling benchmarks, the same day) and OQ-87 by its review (both decided, at the end); decision 54's measured run (the same
day, at 5d005c2) is in the README and in [whats-left.md](../whats-left.md), and OQ-87 records its GC lines. OQ-83 and OQ-84, decided
by the owner the same day (decisions 55 and 57), follow OQ-78, then OQ-85, decided by the owner the same day (decision 56), and OQ-86
and OQ-87, decided by the owner the same day (decisions 59 and 60), come at the end. OQ-88, raised and decided by owner decision 58 the
same day (where Keryx's generic `Send` spends its time in the dispatch-scaling benchmarks; the null check of generic `Send` and
`Stream` changed), follows them; decision 64's check of generic `Publish`'s null check (2026-11-30, no change) is an update at its
end. OQ-89 and OQ-90 were raised by the review of decision 58's step (2026-11-29); OQ-89, decided by the
owner the same day (decision 62: the benchmark builds drop the verification probe's calls), comes at the end.
"Hosts intercept their own calls" (owner decision 61, 2026-11-29) comes after OQ-89; OQ-91 was raised while implementing it.
OQ-90, re-measured for owner decision 63 and decided by the owner on 2026-11-30 (decision 66: the arms stay, on both runtimes), follows,
then OQ-91, decided by the owner the same day (decision 65: the interceptors inline, their fallback in a helper); OQ-92, raised while
implementing it and decided by the owner the same day (decision 67: the NativeAOT gap is accepted), follows. "Dispatch-scaling sizes"
(owner decision 68, 2026-12-01: the 100-type host dropped) comes last.

## Open

No question is open.

## Decided

### OQ-1: Cancellation during a publish (2026-11-26)

Cancelling the publish token does not skip handlers. Every handler is still invoked with the (possibly cancelled) token; an
`OperationCanceledException` a handler throws is collected like any other failure into the `AggregateException`. Folded into the ADR
(Notifications, Cancellation).

### OQ-2: Single notification handler failure (2026-11-25)

Always `AggregateException`, even when exactly one handler fails. Folded into the ADR (Notifications, Failures).

### OQ-6: Typed `Send` overload for `IRequest` (2026-11-26)

Typed overloads for `IRequest` return `ValueTask<Unit>`, not plain `ValueTask`, so there is no second async adapter. The yielding-path
rule stays strict: generated adapters add 0 bytes in steady state (`UnitAdapter` uses `PoolingAsyncValueTaskMethodBuilder` on net10+).
Folded into the ADR (Generated host, Performance contract, Answered open questions).

### OQ-7: Synchronous `void` handlers for `IRequest` (2026-11-25)

Allowed when the method is synchronous. `async void` stays an error (KRX002). The invoker calls the handler and returns a completed
`ValueTask<Unit>`. Folded into the ADR (Handler rules, return adaptation).

### OQ-12: Behavior interface name (2026-11-25, revised 2026-11-26)

On 2026-11-25 the decision was to keep `IPipelineBehavior<TRequest, TResponse>` with no rename. Revised on 2026-11-26: every behavior
interface follows the pattern of the notification ones, and the names that had no `Pipeline` in them gain it:

| Before                                   | After                                           |
| ---------------------------------------- | ----------------------------------------------- |
| `IPipelineBehavior<TRequest, TResponse>` | `IRequestPipelineBehavior<TRequest, TResponse>` |
| `INotificationBehavior<TNotification>`   | `INotificationPipelineBehavior<TNotification>`  |
| `INotificationHandlerBehavior<T>`        | `INotificationHandlerPipelineBehavior<T>`       |
| `IStreamBehavior<TRequest, TItem>`       | `IStreamPipelineBehavior<TRequest, TItem>`      |
| `IStreamWrapBehavior<TRequest, TItem>`   | `IStreamWrapPipelineBehavior<TRequest, TItem>`  |

Shapes and semantics are unchanged. Applied to code, tests, the public API snapshot, `KnownTypeNames`, the ADR, the brief and the
glossary; the source files are named after the interfaces. Folded into the ADR (Behaviors, Alternatives considered).
The stream rows were superseded later the same day by "Stream behaviors: wrap model" below: `IStreamPipelineBehavior` changed shape,
`IStreamWrapPipelineBehavior` was removed, and the hooks moved to `IStreamHookBehavior`.
**Superseded 2026-11-26** by "Static behaviors" below: the behavior interfaces are removed, and behaviors are static classes marked
with kind attributes, which are `[RequestBehavior]`, `[StreamBehavior]` and `[NotificationBehavior]` since "One notification behavior
kind" below.

### Stream allocation exceptions (2026-11-26)

Per `Stream` call: one iterator per fused hook segment (one when there is no `IStreamWrapPipelineBehavior`), plus one linked
`CancellationTokenSource` only when two distinct cancellable tokens are supplied, plus whatever a wrap behavior's own enumerable
allocates; 0 per item. Allocation tests include the two-token case. Folded into the ADR (Streaming, Performance contract).
Restated for the wrap model by "Stream behaviors: wrap model" below, and again by "Stream hook behaviors removed" below (one iterator
per stream behavior; fused hook segments are gone).

### Parallel publish (2026-11-26)

Start each handler pipeline in handler order on the calling thread without awaiting (no `Task.Run`), catching synchronous throws. 0 B
when all complete synchronously; otherwise one array plus `AsTask()` per pending `ValueTask`, then `Task.WhenAll`. `AggregateException`
in handler order from synchronous and asynchronous failures. Folded into the ADR (Notifications, Publish strategy; Performance contract).
Since "One notification behavior kind" (below) handlers are called directly; there are no per-handler pipelines.

### OQ-20: C# language version floor (2026-11-26)

The question: `init` properties on `KeryxHandlerAttribute`, `KeryxManifestAttribute` and `BehaviorOrderAttribute` need C# 9 when set
through an attribute named argument, and a `netstandard2.0` project defaults to C# 7.3, so generated code would not compile there.

Decided: keep the `init` properties. The floor is **C# 11**, because the generic `RunsAfter<T>`/`RunsBefore<T>` attributes (decided
below) need it too. The package's `build/Keryx.props` sets `<LangVersion>latest</LangVersion>` when the consuming project leaves
`LangVersion` empty, as `Specular.Scanning.Sources` does for its own default; a value the project or its `Directory.Build.props` sets
still wins. A project below C# 11 gets error **KRX022** (Phase 2 implements the analyzer; the generators emit nothing there).
`ManifestContractTests` keeps pinning the C# 8 failure of the `init` named arguments. Verified by packing: a `netstandard2.0` project
with no `LangVersion` that references the package evaluates `LangVersion` to `latest` and compiles `[RunsAfter<T>]` and
`[BehaviorOrder(..., Order = n)]`; with `LangVersion` 10 in its `Directory.Build.props` it keeps 10 and fails with CS8936. Folded into
the ADR (Package and assemblies, Diagnostics, Alternatives considered, Consequences).
**Note 2026-11-26:** the generic ordering attributes were removed with "Static behaviors" below, so the C# 11 reason given here is
gone; OQ-52 below raises the floor to C# 14.

### Generic `RunsAfter<T>`/`RunsBefore<T>` (2026-11-26)

`RunsAfterAttribute<TBehavior>` and `RunsBeforeAttribute<TBehavior>` sit beside the `typeof` forms, with the same `AttributeUsage`
(class, `AllowMultiple`) and a `BehaviorType` property that returns `typeof(TBehavior)`. They name only closed or non-generic behaviors,
because C# forbids an unbound generic type as a type argument (CS7003); open behaviors keep `typeof(X<,>)`. The generator treats both
forms identically: the behavior comes from the constructor argument of the `typeof` form and from the type argument of the generic form.
`KnownTypeNames` has `RunsAfterAttributeOfT` (``Keryx.RunsAfterAttribute`1``) and `RunsBeforeAttributeOfT`
(``Keryx.RunsBeforeAttribute`1``). `RunsAfterBeforeFormsTests` checks that both forms, compiled against the `netstandard2.0`
`Keryx.dll` and read back from metadata, give the same edges. Folded into the ADR (Ordering, Attribute reference, Manifest).
**Superseded 2026-11-26** by "Static behaviors" below: a static class cannot be a type argument (CS0718), so the generic forms cannot
name a behavior and are removed. Only the `typeof` forms remain; the ADR lists the generic forms under Alternatives considered.

### One analyzer assembly (2026-11-26)

`Keryx.Analyzers.CodeFixes` is folded into `Keryx.Analyzers`: one analyzer assembly holds the generators, the analyzers and the code
fixes (in its `CodeFixes` folder), and references `Microsoft.CodeAnalysis.CSharp.Workspaces`. The package ships
`Keryx.Analyzers.dll` and `System.Text.Json.dll` in `analyzers/dotnet/cs`, and `Specular.Scanning.Cache.targets` in `build/`. RS1038 is
suppressed in `Keryx.Analyzers.csproj` with a comment. The accepted risk: the command-line compiler does not ship Workspaces, so a
code-fix type reached from a generator or analyzer code path fails command-line builds; code-fix types are never touched from those
paths. Folded into the ADR (Package and assemblies, Repository layout, Diagnostics and code fixes, Alternatives considered,
Consequences).

### Stream behaviors: wrap model (2026-11-26)

Stream behaviors follow the Immediate.Handlers `StreamingBehavior` model
(`src/Immediate.Handlers.Shared/StreamingBehavior.cs`: the behavior receives the request, calls `Next(request, ct)` to get the inner
`IAsyncEnumerable`, and re-yields it with `await foreach`), adapted to Keryx's struct links:

- `IStreamPipelineBehavior<TRequest, TItem>` is the wrap shape:
  `IAsyncEnumerable<TItem> Handle<TNext>(TRequest request, TNext next, CancellationToken cancellationToken) where TNext : struct,
  IStreamNext<TItem>`, still with `where TRequest : IStreamRequest<TItem>`. The link holds the request, as `INext<T>` links do, so
  `IStreamNext<TItem>.InvokeAsync(CancellationToken)` takes only the token and returns `IAsyncEnumerable<TItem>`.
- `IStreamNext<TItem>` is new, named after `INext<T>`; `KnownTypeNames.IStreamNext` is ``Keryx.IStreamNext`1``.
- `IStreamWrapPipelineBehavior` is removed (merged into `IStreamPipelineBehavior`).
- The fused hooks (`OnStartAsync`/`OnItem`/`OnCompleteAsync`/`OnErrorAsync`, with the outward semantics decided before) are kept as the
  optional zero-extra-iterator form `IStreamHookBehavior<TRequest, TItem>` (`KnownTypeNames.IStreamHookBehavior`). Hook behaviors between
  two wrap behaviors are fused into one segment. The name was given with the decision; it does not follow the
  `I{Kind}PipelineBehavior` pattern of OQ-12.
- Phases, scopes, constraints, ordering and diagnostics apply to both kinds. Both are sorted in one list; a class implementing both
  interfaces is KRX019 (more than one behavior interface closing).
- Allocation contract per `Stream` call: one iterator per wrap behavior plus one per fused hook segment, plus one linked
  `CancellationTokenSource` only when two distinct cancellable tokens are supplied; 0 per item; with no behaviors the handler's enumerable
  is returned as is.

Applied to `src/Keryx` (`IStreamPipelineBehavior.cs`, `IStreamHookBehavior.cs`, `IStreamNext.cs`), `KnownTypeNames`, the shape tests,
the public API snapshot, the ADR, the brief (Phase 5) and the glossary. Exceptions raised outside a fused segment are OQ-21. Folded into
the ADR (Behaviors, Streaming, Performance contract, Alternatives considered).
**Partly superseded 2026-11-26:** the hooks part (`IStreamHookBehavior`, fused hook segments, one iterator per segment, a class
implementing both interfaces) is reversed by "Stream hook behaviors removed" below, and `IStreamPipelineBehavior` becomes a static
`[StreamBehavior]` by "Static behaviors" below. The wrap model itself (a behavior gets the inner stream from a struct
`IStreamNext<TItem>` link and re-yields it) stands.

### Phase 4 gate does not stop work (2026-11-26)

A failed Phase 4 performance gate no longer stops implementation. The Phase 4 implementer records the measured numbers for each gate
criterion (allocations at depths 1, 3 and 8; the `DisassemblyDiagnoser` findings for the `Handle` and `next.InvokeAsync` calls; mean time
at depth 3 against the nested-call baseline) in a new entry in this file, commits Phase 4 with the struct-based pipeline as designed, and
continues to Phase 5. The hook fallback is still not adopted without a decision. Folded into the ADR (Phase 4 gate, Alternatives
considered) and the brief (Git workflow, Phase 4).

### Static behaviors (2026-11-26)

Replaces OQ-11 and the interface-based behavior model of Phases 4 to 8.

- A behavior is a `static` class. Its behavior methods are `static` methods named `Handle` or `HandleAsync`, written by the user and
  called directly by the host's generated pipeline. No generated half, no `partial` requirement.
- Accessibility: the class and method are `public` to be used from another assembly (a library's attached, assembly or global behaviors
  read by a host); `internal` is allowed inside a host for its own use. Narrower is KRX016.
- No behavior instance ever exists, so nothing is allocated for the behavior itself per scope or per call. A behavior method's injected
  parameters are resolved once per DI scope into the generated pipeline context (which already holds the handler), and the link calls
  `Behavior.Handle(request, next, injected..., cancellationToken)`. A transient service injected into a behavior is therefore cached per
  scope per pipeline, as it was when behaviors were scoped instances.
- Kind attributes on the class, one per kind, three kinds: `[RequestBehavior]` (was `IRequestPipelineBehavior`), `[StreamBehavior]`
  (was `IStreamPipelineBehavior`, the wrap model) and `[NotificationBehavior]` (per publish; was `INotificationPipelineBehavior`). As
  first decided there were four: the per-publish kind was named `[PublishBehavior]`, and a per-handler kind,
  `[NotificationHandlerBehavior]` (was `INotificationHandlerPipelineBehavior`), sat beside it; "One notification behavior kind" below
  removed the per-handler kind and renamed the per-publish one.
- One class may carry several kind attributes. For each one it declares exactly one behavior method of that kind; a kind attribute with
  no matching method, or two methods of one kind, is a compile error. KRX019 becomes the static-behavior shape rule (class not static,
  kind attribute without a valid method, more than one method per kind, partially open method, and so on).
- `typeof(X)` in `[Behavior]`, `[ExcludeBehavior]`, `[RunsAfter]` and `[RunsBefore]` names the class and means "the behavior of X whose
  kind fits the target or pipeline".
- Generics: the method carries the type parameters (non-generic static class). A behavior method is fully open (every message and
  response or item position is a method type parameter; constraints decide matching, and the message type parameter must be
  constrained to the kind's message interface, per "Message constraint on open behavior methods" below) or fully closed (generic only
  in `TNext`). Partially open methods are rejected.
- Signature rules mirror handlers: the message, `next` and an optional `CancellationToken` are found by type, in any order; every other
  parameter is an injected service, with the handler parameter rules (KRX013, KRX018). `next` is a method type parameter constrained
  `struct, INext<TResponse>` (request), `struct, IStreamNext<TItem>` (stream) or `struct, INext` (notification).
  Return `ValueTask<TResponse>`, `IAsyncEnumerable<TItem>` or `ValueTask`, synchronous or `async`.
- `[BehaviorOrder]`, `[RunsAfter]`/`[RunsBefore]` and `[GlobalBehavior]` go on the class and apply to every behavior it holds; the same
  attribute on a behavior method overrides the class's for that kind only.
- Removed from the public API: `IRequestPipelineBehavior`, `IStreamPipelineBehavior`, `IStreamHookBehavior`,
  `INotificationPipelineBehavior`, `INotificationHandlerPipelineBehavior`. Kept: `INext<T>`, `IStreamNext<T>`, `INext`, `Phase`.
- Removed: the generic `RunsAfterAttribute<T>`/`RunsBeforeAttribute<T>` (a static class cannot be a type argument, CS0718), reversing
  "Generic `RunsAfter<T>`/`RunsBefore<T>`" above; and the closed forms that matched one closing only (closed `ExcludeBehavior`, closed
  `RunsAfter` edges): every reference names the whole class.
- KRX020 (exactly one public behavior constructor) is retired.
- The Phase 4 gate is re-run after the rework. (Done 2026-11-26: it passed on all three criteria; numbers and disassembly in OQ-36.)

Details added while folding these decisions into the ADR, which follow from them and were confirmed by the owner in the second round
of decisions the same day:

- A method's `[RunsAfter]` (or `[RunsBefore]`) list replaces the class's list of that attribute for that kind. `[GlobalBehavior]` on a
  method makes only that kind global; on both the class and a method, every kind is global.
- KRX019 also rejects an open position inside a constructed type (`INext<Result<T>>`; full type-parameter unification is future work),
  a closed method whose `next` does not carry the message's response or item type, and a `Handle`/`HandleAsync` method whose kind the
  class does not carry or that has no valid `next` parameter.
- KRX042 also covers `[GlobalBehavior]` on a class without a kind attribute or on a method that is not a behavior method.
- The host's global-behavior scan also finds classes whose `[GlobalBehavior]` is only on a method. Specular.Scanning's type filter has
  no method-attribute filter, but it can express this: `WithAnyAttribute` on the three kind attributes (then checking the attributes in
  the transform) or a `CustomTypeFilter` through `Where`.
- C# does not allow two methods that differ only in their constraints (CS0111), so a class holding two kinds with the same parameter
  list names one method `Handle` and the other `HandleAsync`.
- `ExternallyHandledAttribute` exposes the type as a property named `RequestType`.
    - **Amended (2026-11-26):** `KeryxContracts` and `ExternallyHandled` are removed ("Requests are handled in their own assembly", at
      the end); their designs are kept in [future-requirements.md](../future-requirements.md).

Folded into the ADR (Status, Handlers, Injected parameters, Diagnostics and code fixes, Behaviors, Ordering, Streaming, Notifications,
Generated host, Cross-assembly discovery, Attribute reference, Performance contract, Phase 4 gate, Alternatives considered,
Consequences) and the glossary. Implemented in the static-behavior rework (7d2fd01 and f54dc49).

### Stream hook behaviors removed (2026-11-26)

`IStreamHookBehavior`, fused hook segments and all hook semantics are removed. Streams have wrap behaviors (`[StreamBehavior]`) only.
This reverses the "hooks stay optional (`IStreamHookBehavior`)" part of "Stream behaviors: wrap model" above, and makes OQ-21, OQ-38
and OQ-39 moot. Allocation contract per `Stream` call: one iterator per stream behavior, plus one linked `CancellationTokenSource` only
when two distinct cancellable tokens are supplied; with no behaviors the handler's enumerable is returned as is. The comparison
benchmarks drop the Keryx hook-behavior stream variant. Folded into the ADR (Streaming, Performance contract, Benchmarks, Alternatives
considered) and the glossary. Implemented in the static-behavior rework (f54dc49).

### One notification behavior kind (2026-11-26)

Decided by the owner in the second round of decisions, on top of "Static behaviors" above.

- Only one notification behavior kind remains: the per-publish kind, renamed `[NotificationBehavior]` (was `[PublishBehavior]`, and
  before that `INotificationPipelineBehavior`). It wraps the whole `Publish` call once (`next` constrained `struct, INext`, returning
  `ValueTask`) and runs even with zero handlers (OQ-18).
- Per-handler notification behaviors (`[NotificationHandlerBehavior]`, formerly `INotificationHandlerPipelineBehavior`) are removed
  entirely. The handlers of a publish are called without per-handler pipelines.
- A notification behavior is attached with `[Behavior]` on the notification type, with `[assembly: Behavior]` in the notification
  type's assembly (OQ-3), or with `[GlobalBehavior]`. `[Behavior]` on a notification handler method has no effect and is KRX042 (the
  no-effect placement warning).
- The behavior kinds are therefore `[RequestBehavior]`, `[StreamBehavior]` and `[NotificationBehavior]`. A method's kind is fully
  determined by its signature (`next` constraint and message type), so a class may still carry several kind attributes, with one method
  per kind.
- Why: one notification kind keeps a method's kind inferred purely from its signature; publish-wide concerns run once per publish; a
  handler that needs a retry can do it itself.

This makes OQ-53 moot, OQ-40 moot, and the per-handler part of OQ-43 moot. Folded into the ADR (Status, Behavior kinds, Behavior
methods, Three ways to attach a behavior, Matching, Ordering, Notifications, Manifest, Attribute reference, Performance contract,
KRX009 and KRX042 rows, Alternatives considered, Consequences) and the glossary. Implemented in the static-behavior rework (f54dc49).

### Message constraint on open behavior methods (2026-11-26)

Decided by the owner in the second round of decisions. An open behavior method must constrain its message type parameter to the kind's
message interface: `TRequest : IRequest<TResponse>` for `[RequestBehavior]`, `TRequest : IStreamRequest<TItem>` for `[StreamBehavior]`
and `TNotification : INotification` for `[NotificationBehavior]`. An open method without it is KRX019. A closed method names a concrete
message type, so the rule does not apply to it. Folded into the ADR (Behavior kinds, Behavior methods, KRX019 row, the examples).
Implemented in the static-behavior rework (f54dc49).

### OQ-3: Assembly scope for notification behaviors (2026-11-26)

"Per assembly" was defined for request handlers only. The ADR applies `[assembly: Behavior]` to per-handler notification behaviors in the
**handler's** assembly and to per-publish notification behaviors in the **notification type's** assembly.

- **Interim:** as the ADR says (handler's assembly for per-handler behaviors, notification type's assembly for per-publish behaviors).
- **Proposal:** confirm.
- **Decision:** Accepted as proposed. `[assembly: Behavior]` applies notification handler behaviors in the handler's assembly and publish
  behaviors in the notification type's assembly. Folded into the ADR (Notifications, Behaviors). Per-handler notification behaviors
  were removed later the same day ("One notification behavior kind", above), so only the notification type's assembly remains: it is
  where `[assembly: Behavior]` applies `[NotificationBehavior]`s.

### OQ-4: Notification behavior signature (2026-11-26)

The ADR adds a non-generic `INext` (`ValueTask InvokeAsync(CancellationToken)`) for notification behaviors, rather than reusing
`INext<Unit>`, so notification behaviors return plain `ValueTask`.

- **Interim:** non-generic `INext`, as in the ADR.
- **Proposal:** confirm. The alternative (`INext<Unit>`, `ValueTask<Unit>`) reuses one interface but makes every notification behavior
  return `Unit`.
- **Decision:** Accepted as proposed. Publish and notification handler behaviors take the non-generic `INext` and return plain `ValueTask`.
  Folded into the ADR (Behavior kinds, Notifications). Since "One notification behavior kind" (above) this is the one
  `[NotificationBehavior]` kind.

### OQ-5: `IPublisher.Publish` shape (2026-11-26)

The ADR uses `ValueTask Publish<TNotification>(TNotification, CancellationToken) where TNotification : INotification`. A non-generic
`Publish(INotification)` overload was not added.

- **Interim:** generic form only.
- **Proposal:** keep only the generic form. With a value-type `TNotification`, the generated dispatch compares `typeof(TNotification)`
  (folded by the JIT) and converts with `Unsafe.As`, so a struct notification passed by its own type is never boxed by dispatch. A
  non-generic overload would box every struct notification. Base-typed calls (`Publish<IDomainEvent>(e)`) still work through the
  `GetType()` path for reference-type `TNotification`.
- **Decision:** Accepted as proposed. `IPublisher` has only the generic `Publish<TNotification>`; no non-generic overload. Folded into the
  ADR (Notifications).

### OQ-8: `Microsoft.Extensions.DependencyInjection.Abstractions` dependency (2026-11-26)

Generated host code uses `IServiceCollection`, `IServiceProvider` extensions and keyed-service APIs. The ADR does not say whether the
`Keryx` package depends on `Microsoft.Extensions.DependencyInjection.Abstractions`.

- **Interim:** `Keryx` takes no DI dependency. Hosts reference it themselves (every ASP.NET Core and generic host app already does).
- **Proposal:** add a host error when the host compilation cannot resolve `Microsoft.Extensions.DependencyInjection.IServiceCollection`, or
  add the dependency to the package (per-TFM versions, as Specular's CPM does). Needs a decision.
- **Decision:** The `Keryx` package depends on `Microsoft.Extensions.DependencyInjection.Abstractions`, per TFM: 10.0.x for `net10.0`,
  11.0.x for `net11.0` and 8.0.x for `netstandard2.0` (the oldest version with keyed services). No host error is added. Folded into the ADR
  (Package and assemblies, Injected parameters, Consequences); implemented in the static-behavior rework (7d2fd01).
  **Revised 2026-11-26** by OQ-56 (below): the `net11.0` dependency group is empty, because the .NET 11 shared framework carries the
  assembly.

### OQ-9: Analyzer packing folder and Roslyn pin (2026-11-26)

The analyzers compile against `Microsoft.CodeAnalysis.CSharp` 5.0.0, while the Specular template pins 5.12.0 in CPM for everything else
(tests need the newer Roslyn through `Rocket.Surgery.Extensions.Testing.SourceGenerators`).

- **Interim:** analyzer projects use 5.0.0; tests use the newer version. Pack to `analyzers/dotnet/cs`. No multi-Roslyn `*.supports`
  projects in v1.
- **Proposal:** confirm, or pack to `analyzers/dotnet/roslyn5.0/cs` as Specular does.
- **Decision:** Confirmed as built. The analyzers compile against `Microsoft.CodeAnalysis.CSharp` 5.0.0 and pack to `analyzers/dotnet/cs`;
  no Roslyn-versioned folder and no `*.supports` projects in v1. Folded into the ADR (Package and assemblies).

### OQ-10: Per-assembly relief for KRX030 (2026-11-26)

KRX030 (request visible to the host with no handler) can only be lowered globally through `.editorconfig`. A host that references one
contracts assembly handled out of process, and another it does handle, cannot keep the error for the second.

- **Interim:** global severity only.
- **Proposal:** add `[assembly: KeryxIgnoreUnhandledFrom(typeof(MarkerInThatAssembly))]` on the host. Needs a decision.
- **Decision:** Relief is per request type, not per assembly. The host attribute `[assembly: ExternallyHandled(typeof(X))]`
  (`AllowMultiple`) turns KRX030 off for `X`; naming a type the host does handle, or a type that is not a request or stream request, has no
  effect and is KRX036. `KeryxIgnoreUnhandledFrom` is not added. Folded into the ADR (Host control, Diagnostics, Attribute reference,
  Alternatives considered); implemented in the static-behavior rework (7d2fd01).
- **Superseded (2026-11-26):** `ExternallyHandled` is removed ("Requests are handled in their own assembly", at the end); its design is
  kept in [future-requirements.md](../future-requirements.md).

### OQ-11: Behavior constructors (2026-11-26)

The ADR requires exactly one public constructor on each behavior (KRX020), because the host emits explicit factories. Behaviors with
several constructors (for example one for tests) are rejected.

- **Interim:** exactly one public constructor (KRX020).
- **Proposal:** confirm, or pick the constructor with the most parameters as MS.DI does.
- **Decision:** Moot. Behaviors are static classes with static behavior methods and have no constructors (Static behaviors, above), so
  KRX020 is retired. Folded into the ADR (Behaviors, Diagnostics, Alternatives considered).

### OQ-13: Code-fix additions (2026-11-26)

Not in the original ADR, added while writing it:

- KRX001 offers a second action, "Mark this assembly as a contracts assembly". KRX001 is never reported in a host, so this action never
  appears there.
- KRX002 has a code fix that makes the method `private static`.

- **Interim:** both code fixes are implemented.
- **Proposal:** confirm.
- **Decision:** Accepted as proposed: both code fixes stay. Folded into the ADR (Code fixes).
- **Superseded (2026-11-26):** the "Mark this assembly as a contracts assembly" action is removed with `[assembly: KeryxContracts]`
  ("Requests are handled in their own assembly", at the end; design in [future-requirements.md](../future-requirements.md)); the KRX002
  fix stays.

### OQ-14: Host namespace and target framework source (2026-11-26)

Generated host types go in the host's root namespace, read from `RootNamespace` through `CompilerVisibleProperty`. KRX031 needs the
target framework, which a `Compilation` does not carry. Both come from `build/Keryx.props` in the package, which exposes
`RootNamespace;TargetFrameworkIdentifier;TargetFrameworkVersion`.

- **Interim:** as the ADR says. Namespace falls back to the sanitised assembly name; KRX031 falls back to the referenced `System.Runtime`
  version when the properties are absent.
- **Proposal:** confirm; an explicit `[assembly: KeryxHost(Namespace = "...")]` override can be added later if needed.
- **Decision:** Accepted as proposed. An explicit `[assembly: KeryxHost(Namespace = "...")]` override can still be added later. Folded into
  the ADR (Which projects may target what, Opting in).

### OQ-15: Dispatch threshold (2026-11-26)

The ADR switches from a linear type-check chain to a `FrozenDictionary` lookup above 16 request types. The number is a guess.

- **Interim:** 32 (`HostEmitter.DispatchThreshold`), set from the Phase 3 benchmark below.
- **Proposal:** change the ADR's "more than 16 request types" to 32, and add the dispatch-shape rule below to its Generic entry points
  section.

Phase 3 measurements (2026-11-26; BenchmarkDotNet 0.15.8 `--job short`, .NET 10.0.15 Arm64 RyuJIT, Apple M4 Max, macOS 27.2, default
runtime settings with Dynamic PGO on; `test/Keryx.Benchmarks/Host`). All rows allocate 0 B.

| Request types | Linear, last type | Linear, middle type | FrozenDictionary + switch, last | middle  |
| ------------- | ----------------- | ------------------- | ------------------------------- | ------- |
| 8             | 1.86 ns           | 2.25 ns             | 4.50 ns                         | 4.48 ns |
| 16            | 2.94 ns           | 2.12 ns             | 4.59 ns                         | 4.58 ns |
| 24            | 3.91 ns           | 2.51 ns             | 4.52 ns                         | 4.80 ns |
| 32            | 5.10 ns           | 3.04 ns             | 4.54 ns                         | 4.56 ns |
| 48            | 7.03 ns           | 3.97 ns             | 4.74 ns                         | 4.80 ns |
| 64            | 8.92 ns           | 5.02 ns             | 4.49 ns                         | 4.49 ns |

The lookup is flat at about 4.5 ns; the chain costs about 0.13 ns per compare. The worst case crosses over between 24 and 32 types, the
average near 56. At 32 the chain's worst case is 0.6 ns slower than the lookup and its average 1.5 ns faster, hence 32.

Lazy pipeline context against resolving per call (`PipelineContextBenchmarks`, same machine and job): `Volatile.Read` of the scope's context
measured below BenchmarkDotNet's resolution (reported as 0 ns, like the direct handler call), against 10.76 ns for
`GetRequiredService<THandler>()` on a scoped registration per call; both 0 B.

Dispatch shape found while measuring: a first version wrote every arm inline in the generic `Send` (`var response = ...;
return Unsafe.As<ValueTask<X>, ValueTask<TResponse>>(ref response);`) and kept the `FrozenDictionary` lookup's `out` local in the same
method. Under Dynamic PGO that measured about 45 ns per call for every count, both shapes, whichever arm was taken (about 1.5 to 8 ns with
`DOTNET_TieredPGO=0`): the Tier1 code zeroed a 1 KB frame (one `ValueTask` per arm) in the prolog of every call and could not tail-call the
arms. The generator therefore emits each arm as its own non-inlined `__Dispatch{n}<TResponse>` method holding the `Unsafe.As`, and the
lookup as a non-inlined `__RequestIndex(Type)` returning -1 for an unknown type, so generic `Send` holds no address-taken locals; the
table above is for that shape.

- **Decision:** The threshold is 32 (the ADR's "more than 16 request types" becomes 32), and the ADR documents the non-inlined per-arm
  `__Dispatch{n}`/`__RequestIndex` shape found while measuring. Folded into the ADR (Generic entry points).

### OQ-16: A host that references another host (2026-11-26)

A test project that is a host and references the app host sees the app's public request types, but the app host may keep its handlers
`internal`, and internal handlers carry no manifest. Without a rule, the test host would get KRX030 for every such request.

- **Interim:** KRX030 skips request types declared in an assembly that carries `[assembly: KeryxHost]`. The referencing host dispatches
  such a request only if the referenced host's handler is public; otherwise it throws `KeryxHandlerNotFoundException` at run time.
- **Proposal:** keep the interim. Alternative: require a host that is referenced by another host to keep its handlers public, with an
  analyzer warning for internal handlers in a host that grants `InternalsVisibleTo`.
- **Decision:** A host referenced by another host keeps the handlers it wants composed `public`. Enforcement is KRX030 only: the referencing
  host no longer skips KRX030 for request types declared in a referenced host, and nothing new is reported in the referenced host. Folded
  into the ADR (Host control, KRX030 row, Alternatives considered); implemented in the static-behavior rework (7d2fd01).

### OQ-17: Struct notifications delivered to interface-typed handlers (2026-11-26)

A polymorphic handler typed as an interface or `INotification` cannot receive a struct notification without boxing it. The performance
contract promised 0 extra allocations for a sequential publish, which cannot hold for this case without dropping polymorphic delivery of
struct notifications.

- **Interim:** box once per `Publish` and reuse that box for every interface-typed handler; Info KRX037 reports it; the performance
  contract lists it as a documented exception.
- **Proposal:** keep the interim. Alternative: make "struct notification with an interface-typed handler" an error, which narrows the
  polymorphic-handler decision.
- **Decision:** Kept as the interim: box once per `Publish`, reuse the box for every interface-typed handler, Info KRX037, documented
  exception in the Performance contract. Folded into the ADR (Notifications, Performance contract).

### OQ-18: Per-publish behaviors when a notification has zero handlers (2026-11-26)

The ADR said both "zero handlers: `Publish` completes immediately" and "`INotificationPipelineBehavior` wraps the whole `Publish` call". The
verification pass picked one reading.

- **Interim:** for a notification type the host knows, the per-publish pipeline runs even with zero handlers. `Publish` completes
  immediately only when there are neither handlers nor per-publish behaviors, or when the runtime type is unknown.
- **Proposal:** confirm (logging and outbox behaviors then see every publish).
- **Decision:** Accepted as proposed: the publish pipeline runs even with zero handlers. Folded into the ADR (Notifications, Zero handlers).
  The per-publish behavior is now `[NotificationBehavior]` ("One notification behavior kind", above).

### OQ-19: Shapes of the attributes the ADR lists only in the Attribute reference table (2026-11-26)

The ADR gives exact declarations for `BehaviorOrder`, `RunsAfter`/`RunsBefore`, `PublishStrategy`, `HandlerOrder`, `KeryxHandler` and
`KeryxManifest`, but only a table row (targets, "multiple") for `KeryxHost`, `KeryxContracts`, `Behavior`, `GlobalBehavior`,
`ExcludeBehavior` and `ExcludeHandler`. Their property names and `AttributeUsage.Inherited` are unstated, and Phase 1 fixes them in the
public API snapshot.

- **Interim:** sealed attributes with a primary constructor, as the declared ones are. `Behavior(Type)` and `ExcludeBehavior(Type)` expose
  `BehaviorType` (as `RunsAfter`/`RunsBefore` do); `ExcludeHandler(Type)` exposes `HandlerType`. `KeryxHost`, `KeryxContracts` and
  `GlobalBehavior` have no members. `AllowMultiple` follows the table ("multiple" → `true`, otherwise `false`); `Inherited` keeps the
  default (`true`) everywhere, like the attributes the ADR declares. The generator reads attributes through Roslyn, which ignores
  `Inherited`, so it has no effect on Keryx itself.
- **Proposal:** confirm and copy the declarations into the ADR's Attribute reference. Alternative: `Inherited = false` on the class-level
  attributes (`GlobalBehavior`, `BehaviorOrder`, `RunsAfter`/`RunsBefore`, `PublishStrategy`), so reflection-based tooling does not
  report a derived class as a global behavior or a parallel notification when the generator does not treat it as one.
- **Decision:** Accepted as proposed (`Inherited` keeps its default). The declarations are in the ADR's Attribute reference, together with
  the behavior kind attributes and `ExternallyHandled`; with static behaviors, `GlobalBehavior`, `BehaviorOrder`, `RunsAfter` and
  `RunsBefore` also target methods. Folded into the ADR (Attribute reference, Ordering).
- **Amended (2026-11-26):** `KeryxContracts` and `ExternallyHandled` are removed ("Requests are handled in their own assembly", at the
  end); their designs are kept in [future-requirements.md](../future-requirements.md).

### OQ-21: Hook behaviors and exceptions raised outside their fused segment (2026-11-26)

With the wrap model (decided 2026-11-26, below), a wrap behavior splits hook behaviors into separate fused segments, each its own
iterator. An exception raised outside a segment, in an outer wrap behavior or in a hook of an outer segment, never passes through the
inner segment's iterator: the outer code stops enumerating and disposes it. Before the wrap model, all hooks shared one iterator and
`OnErrorAsync` saw every exception from any hook.

- **Interim:** a segment's `OnErrorAsync` observes exceptions from its inner stream (inner behaviors and the handler) and from its own
  hooks. An exception raised outside the segment reaches it as an early dispose, so its hooks run `OnCompleteAsync`. This is what nested
  iterators do on their own and costs nothing extra. Within one segment, the previously decided semantics are unchanged.
- **Proposal:** confirm. The alternative (inner hooks also see outer exceptions through `OnErrorAsync`) would need shared state between
  segments per `Stream` call, an extra allocation the stream contract does not allow.
- **Decision:** Moot: hook behaviors removed (Stream hook behaviors removed, above).

### OQ-22: Phase 4 0 B allocation tests after a failed allocation gate (2026-11-26)

The Phase 4 "Done when" requires allocation tests at depths 1, 3 and 8 to show 0 B, and the Performance contract promises 0 B for a
synchronous `Send` at any depth. The decision "Phase 4 gate does not stop work" (below) says a failed gate does not block Phase 4. If the
gate fails on criterion 1 (0 B at depths 1, 3 and 8), the generated pipeline allocates the same way, those tests fail, and with warnings
as errors and CI Phase 4 cannot be committed. How the tests behave in that case is not decided.

- **Interim:** keep the 0 B assertions, but mark the failing ones skipped, with a skip reason that points to the Phase 4 gate-results
  entry in this file (which records the measured bytes). Do not loosen the assertions to the measured value and do not delete them. If
  the gate passes criterion 1, nothing is skipped.
- **Proposal:** re-enable the skipped tests once the allocation is fixed, and keep the Performance contract at 0 B. Alternative: record
  the measured allocation as a documented exception in the Performance contract and assert that value instead.
- **Decision:** Moot. The Phase 4 gate passed criterion 1 (OQ-36) and the generated pipelines allocate 0 B, so no test was skipped. The
  gate was re-run after the static-behavior rework and passed criterion 1 again (0 B at depths 1, 3 and 8; OQ-36), so it stays moot.

### OQ-23: Hint name of a nested handler class (2026-11-26)

The ADR's hint-name rule replaces `+` (and any character outside `[A-Za-z0-9_.]`) in the fully qualified metadata name with `_`, but its
example names `MyApp.Orders.Create.Keryx.g.cs`, which matches the rule only when `Orders` is a namespace. For the nested-class grouping the
ADR recommends (`public static partial class Orders { public partial class Create { ... } }`), the rule gives
`MyApp.Orders_Create.Keryx.g.cs`.

- **Interim:** follow the rule: `MyApp.Orders+Create` becomes `MyApp.Orders_Create.Keryx.g.cs`. The assembly manifest goes to the fixed
  hint name `KeryxManifest.g.cs`, which cannot collide with a handler hint name because it does not end in `.Keryx.g.cs`. OQ-28 adds
  a hash before `.Keryx.g.cs` (`MyApp.Orders_Create.<hash>.Keryx.g.cs`) so that sanitised names cannot collide.
- **Proposal:** confirm the rule and change the example to a namespace-qualified class, or add a nested example.
- **Decision:** Accepted, with OQ-28's hash: the ADR's example now shows a namespace-qualified class and a nested one. Folded into the ADR
  (Incremental generation rules).

### OQ-24: Types the generated public constructor and invoker mention (2026-11-26)

KRX016 lists request, response, notification and behavior types. The generated constructor also takes every injected parameter type, and
the generated invoker takes a polymorphic notification handler's base type or interface. Outside a host the handler class is public, so an
internal injected type makes the generated public constructor fail to compile (CS0051), and a host could not construct the handler anyway.
Inside a host a public handler class may use internal request or service types, and the ADR says nothing about its generated members.

- **Interim:** outside a host, KRX016 also covers injected parameter types and polymorphic notification parameter types (reported on the
  parameter) and the behavior types attached with `[Behavior]` on the handler method (reported on the attribute); the handler generator
  skips such a handler. In a host, a public handler class whose request, response or injected types are internal gets `internal`
  generated members and no `[KeryxHandler]` attribute, like the host's internal handlers; a handler whose signature uses a type narrower
  than `internal` (its request, response or an injected type) is skipped, and KRX016 reports that type in the host ("must be at least
  internal", on the parameter or the return type), so the skipped handler is never silent. Its request still counts as handled, so it does
  not also get KRX030. Generated member accessibility follows the signature alone (`public` only when every type it mentions is
  effectively public), so a `protected internal` handler class with internal signature types also gets `internal` members rather than
  public ones that fail with CS0051.
- **Proposal:** confirm and extend the KRX016 row of the ADR ("... and every type the generated constructor and invoker mention; in a
  host, every type a handler's signature mentions is at least `internal`").
- **Decision:** Accepted as proposed. Folded into the ADR (Handler classes, KRX016 row).

### OQ-25: Where KRX021 is reported (2026-11-26)

KRX021 says a struct request is boxed when sent through `ISender`, but not where the diagnostic goes: on the struct's declaration (every
struct request, sent or not) or where it is boxed.

- **Interim:** at the call site: the request argument of an `ISender.Send`/`ISender.Stream` call (including through `IMediator`) whose
  argument is a value type converted to the interface. A struct request that is never sent through `ISender` reports nothing.
- **Proposal:** confirm. The alternative (Info on every struct request declaration) also fires in hosts that only use the typed overloads.
- **Decision:** Accepted as proposed: KRX021 is reported at the call site. Folded into the ADR (KRX021 row).

### OQ-26: Handler candidate and handler class edge cases (2026-11-26)

The handler rules leave a few shapes open. Phase 2 implements these, all on the side that reports or skips rather than generating code
that does not compile:

- **Abstract methods** named `Handle`/`HandleAsync` (an interface's own members, abstract class members) are not handler candidates, like
  interface implementations and overrides: they declare a contract and have no body to call.
- **Interfaces and file-local types.** KRX004 also reports a handler class that is an interface, and any file-local (`file`) type in the
  containing chain: Keryx cannot generate the other half of a file-local type from another file.
- **Generic containing types.** A handler class nested in a generic type is reported as "has type parameters" (KRX012), like a generic
  handler class, because the host cannot construct it.
- **`IRequest<Unit>` written directly** counts as `IRequest`: its handler may also return `ValueTask`, `Task` or synchronous `void`.

- **Interim:** as listed.
- **Proposal:** confirm and fold into the ADR's Handlers section.
- **Decision:** Accepted as proposed. Folded into the ADR (Which methods are handler candidates, Handler classes, KRX004 and KRX012 rows).

### OQ-27: KRX022 as a compilation-end diagnostic (2026-11-26)

The ADR names KRX001, same-assembly KRX005 and in-source KRX008 as compilation-end diagnostics. KRX022 is "reported once per compilation"
from the parse options, which an analyzer can only do from a compilation action, and RS1037 then requires the `CompilationEnd` tag. In the
IDE it therefore appears only with full-solution analysis or on build, like KRX001.

- **Interim:** KRX022 is reported from `RegisterCompilationAction` with `Location.None` and carries `CompilationEnd`. Every other Keryx
  analyzer and both generators stay silent below C# 11, so KRX022 is the only Keryx error there.
- **Proposal:** confirm and list KRX022 with the compilation-end diagnostics in the ADR. The alternative (reporting it from a syntax-tree
  action on one chosen tree) shows it in the IDE, but on an arbitrary file.
- **Decision:** Accepted as proposed. Folded into the ADR (Diagnostics and code fixes, KRX022 row).

### OQ-28: Hint names that the sanitised metadata name merges (2026-11-26)

The ADR's hint-name rule (see also OQ-23) is not injective. In one namespace a nested `Orders.Cancel` (`Sample.Orders+Cancel`) and a
top-level `Orders_Cancel` both become `Sample.Orders_Cancel.Keryx.g.cs`, because `+` and `_` both map to `_`. Roslyn also compares hint
names case-insensitively, so classes `Ping` and `ping` collide. `AddSource` then throws, the generator fails with CS8785, and no handler in
the compilation gets its partial.

- **Interim:** the hint name is the sanitised metadata name, then 8 lowercase hex digits of the 32-bit FNV-1a hash of the UTF-8 bytes of
  the exact (ordinal) metadata name, then `.Keryx.g.cs`: `Sample.Orders_Cancel.1a2b3c4d.Keryx.g.cs`. The sanitised prefix keeps the name
  readable; the hash keeps names apart that differ only in `+`/`_`, other replaced characters, or case. The manifest keeps
  `KeryxManifest.g.cs`.
- **Proposal:** amend the ADR rule (Incremental generation rules) to append the hash, and change its example. Escaping alone (`_` as
  `__`, `+` as `_p`) would not be enough, because it still collides on case.
- **Decision:** Accepted as proposed. Folded into the ADR (Incremental generation rules).

### OQ-29: Accessibility floor of a handler class in a host (2026-11-26)

The ADR says only that "a host may keep handlers `internal` for its own mediator". A handler class, or a type containing it, that is
`private`, `protected` or `private protected` cannot be reached by the host's generated `KeryxMediator`/`AddKeryx` (Phase 3), which live
outside the class. Nothing reported it, and the handler generator still generated its partial.

- **Interim:** KRX004 is also reported in a host when the handler class or any containing type is narrower than `internal` (with the
  "make public" code fix), and the handler generator skips such a handler in a host. `protected internal` counts as `internal`.
- **Proposal:** fold into the KRX004 row: "... is not `public` outside a host, or is narrower than `internal` in a host".
- **Decision:** Accepted as proposed. Folded into the ADR (Handler classes, KRX004 row, Code fixes).

### OQ-30: Injected parameter types a field cannot hold (2026-11-26)

KRX013 lists `ref`, `in`, `out`, `params` and a second `CancellationToken`. An injected service is stored in a `private readonly` field of
the handler class, which a ref struct (`Span<T>`, `ReadOnlySpan<T>`, `TypedReference`, any `ref struct`), a pointer or a function
pointer cannot be. Without a rule the generated half fails to compile (CS8345, CS0214), which goes against reporting or skipping
(OQ-26).

- **Interim:** report KRX013 on such a parameter ("is a ref struct; an injected service is stored in a field of the handler class") and
  skip the handler. A parameter that breaks KRX013 for any reason is not counted as an injected service, so a static handler class does not
  also get KRX014 (whose "remove static" fix would not help) and the base-constructor part of KRX007 does not apply.
- **Proposal:** extend the KRX013 row: "Handler parameter is `ref`, `in`, `out` or `params`, an injected parameter is a ref struct or a
  pointer, or there is more than one `CancellationToken`."
- **Decision:** Accepted as proposed; the rule also covers behavior methods' injected parameters. Folded into the ADR (Injected parameters,
  KRX013 row).

### OQ-31: A typed overload called with a derived request (2026-11-26)

Typed overloads "skip type dispatch" (ADR, Mediator), and "a handler for a base request never receives a derived request" (ADR,
Requests and notifications). The two conflict for a request class that is not sealed: `Animal` and `Dog : Animal` are both requests, and
`mediator.Send(animal)` with an `Animal`-typed variable that holds a `Dog` binds to the `Send(Animal)` overload at compile time, which would
hand the `Dog` to `Animal`'s handler.

- **Interim:** the typed overload of a request class that is not sealed compares `request.GetType()` with its own type (a method-table
  compare, no allocation) and, when they differ, sends through the generic entry point, which dispatches on the exact runtime type (or
  throws `KeryxHandlerNotFoundException`). Sealed classes and structs skip the check.
- **Proposal:** confirm and add one sentence to the ADR's Mediator section ("A typed overload for a request class that is not sealed checks
  the runtime type first").
- **Decision:** Accepted as proposed; it covers notification types that are not sealed too (OQ-43). Folded into the ADR (Mediator).

### OQ-32: What the host generator emits when KRX031 is reported (2026-11-26)

KRX031 reports a host that targets a framework older than `net10.0`. The ADR does not say whether the host generator still emits the
mediator and `AddKeryx()`, which use `Unsafe.As`, `FrozenDictionary` and `ArgumentNullException.ThrowIfNull` and so fail to compile there.

- **Interim:** like KRX022, the host generator emits nothing in such a host and reports KRX031 on `[assembly: KeryxHost]` (KRX030 is still
  reported), so the user sees KRX031 instead of compiler errors in generated files. The handler generator is unaffected.
- **Proposal:** confirm and add "the host generator emits nothing there" to the KRX031 row.
- **Decision:** Accepted as proposed. Folded into the ADR (Opting in, KRX031 row).

### OQ-33: Host namespace sanitisation for keywords and empty segments (2026-11-26)

The ADR's fallback rule (characters not valid in an identifier become `_`, a segment that starts with a digit gets a `_` prefix) leaves
two cases that still give an invalid namespace: a segment that is a C# keyword (`Contoso.namespace`, from an assembly named that way) and
an empty segment (`My..App`). It also does not say whether `RootNamespace` itself is sanitised.

- **Interim:** the same sanitisation runs on `RootNamespace` and on the assembly-name fallback (a valid namespace is unchanged); an empty
  segment becomes `_` and a keyword segment is escaped with `@` (`Contoso.@namespace`).
- **Proposal:** confirm and add both cases to the rule in the ADR's Opting in section.
- **Decision:** Accepted as proposed. Folded into the ADR (Opting in).

### OQ-34: Handler classes a host cannot construct with `new` (2026-11-26)

**Superseded in part** (2026-11-28) by owner decisions 42 and 44 ("Handlers are not registered", at the end): `AddKeryx()` has no handler
factories. A host constructs a referenced handler with `new` in its pipeline context and never constructs its own (it calls their static
entry), so the KRX007 rules below now protect referenced construction and unit tests; they stay as decided.

A handler class with injected parameters is constructed by the host's generated factory (`new Handler(...)` in `AddKeryx()`). Two shapes
pass every rule and still break that factory with a compiler error in generated code: an `abstract` handler class (CS0144) and a handler
class that has, or inherits, a `required` field or property (CS9035, because the generated constructor does not set it). The handler
partial alone compiles, so outside a host nothing shows until a host composes the handler.

- **Interim:** KRX007 also reports a handler class with injected parameters that is abstract, or that it or a base type declares
  `required` members ("has injected parameters, so a host constructs it, but it is abstract" / "... but it has required members ..."), and
  the handler generator skips it. The host then counts its request as handled by a malformed handler, so no KRX030 is added.
  `[SetsRequiredMembers]` is not put on the generated constructor, which does not set them. A static invoker (no injected parameters) is
  never constructed, so neither case applies to it.
- **Proposal:** extend the KRX007 row: "..., or has injected parameters and is abstract, declares or inherits `required` members, or has a
  base type without an accessible parameterless instance constructor."
- **Decision:** Accepted as proposed. Folded into the ADR (Handler classes, KRX007 row).

### OQ-35: Where host diagnostics are reported, and KRX030 severity in `.editorconfig` (2026-11-26)

The ADR has host diagnostics turned back into a `Location` with `Location.Create` from the equatable `LocationInfo`, and says KRX030's
severity "can be changed in `.editorconfig`". `Location.Create(path, span, lineSpan)` gives a location without a syntax tree, so the
compiler applies only global options to it: `dotnet_diagnostic.KRX030.severity` under `[*.cs]` in an `.editorconfig` had no effect (only an
`is_global` config did).

- **Interim:** the host generator computes its diagnostics from its cached models (still carrying `LocationInfo`) in a step of their own,
  and only the output that reports them is combined with the compilation, to find the syntax tree by file path and report with
  `Location.Create(tree, span)`. Per-tree `.editorconfig` severity then applies to KRX030 (and KRX031). The source output does not read the
  compilation and stays cached on unrelated edits; the diagnostics output reruns on every compilation, which costs one dictionary of the
  compilation's trees, built only when there is something to report.
- **Proposal:** amend the Diagnostics section: "turned back into a `Location` on the compilation's syntax tree when reporting (in an output
  that combines the cached diagnostics with the compilation)".
- **Decision:** Accepted as proposed. Folded into the ADR (Diagnostics and code fixes).

### OQ-36: Phase 4 gate disassembly where `DisassemblyDiagnoser` is not available (2026-11-26)

The Phase 4 gate's second criterion reads "`DisassemblyDiagnoser` output shows the behavior `Handle` called directly ... and
`next.InvokeAsync` called directly". BenchmarkDotNet 0.15.8 supports `DisassemblyDiagnoser` only on Windows and Linux; on macOS its
validation rejects the run ("Only Windows and Linux are supported in DisassemblyDiagnoser without Mono").

- **Interim:** `PipelinePrototypeBenchmarks` adds the diagnoser through a config only on Windows and Linux. Elsewhere the same pipelines are
  run to Tier 1 by `Keryx.Benchmarks --prototype-disasm` (an unoptimized delegate loop, so the benchmark methods tier up on their own as under
  BenchmarkDotNet) with `DOTNET_JitDisasm` set, and the gate is judged from that listing. With the instance behaviors of Phases 4 to 8
  the gate **passed** on all three criteria (re-run 2026-11-26 after a review found the first baseline handicapped; BenchmarkDotNet
  0.15.8 default job, .NET 10.0.15 Arm64 RyuJIT, Apple M4 Max, macOS 27.2, Dynamic PGO on; `test/Keryx.Benchmarks/Prototype`,
  `--filter *PipelinePrototype*`):

    | Depth | Nested-call baseline | Struct pipeline | Ratio | Allocated (both) |
    | ----- | -------------------- | --------------- | ----- | ---------------- |
    | 1     | 0.52 ns              | 0.67 ns         | 1.28  | 0 B              |
    | 3     | 1.65 ns              | 1.09 ns         | 0.66  | 0 B              |
    | 8     | 2.09 ns              | 2.09 ns         | 1.00  | 0 B              |

    Baseline and measurement: each depth has its own nested-call chain (`NestedCallDepth1`, `NestedCallDepth3`, `NestedCallDepth8`) of
    sealed, non-generic classes, each behavior holding the next one (or the handler) in a readonly field and calling it directly, with no
    runtime depth check and no extra arguments. Every benchmark runs 1,000 sends per invocation (`OperationsPerInvoke = 1000`), so the
    depth-1 times are above BenchmarkDotNet's resolution; the first run's 0.00 ns at depth 1 measured nothing.

    Disassembly (Tier 1, Dynamic PGO): `SendDepth3` and `SendDepth8` inline every behavior's `Handle<TLink>` and every
    `Link_k.InvokeAsync` down to the handler's invoker; the only call left is the cold `CreateDepthN()` that builds the pipeline context. No
    generic-virtual-method lookup and no runtime generic dictionary lookup appears, although each behavior is closed over a reference-type
    request and so runs as shared canonical code (`Behavior1<__Canon, int>.Handle<Link1>`): the struct link type argument is exact. The
    baselines inline completely too, so neither side makes a call per send. The remaining difference is the shape of the loads: the struct
    pipeline reads every behavior from the pipeline context (independent loads), while a nested-call chain reaches each behavior through the
    previous one (a dependent load per level), the likely reason the struct pipeline is faster at depth 3. At depth 1 the struct pipeline pays the
    lazy pipeline-context read (a `Volatile.Read` and a null check) that the baseline does not have; depth 1 is not a gate criterion.
    Criterion 1 (0 B at depths 1, 3 and 8) also holds for the generated pipelines (`PipelineAllocationTests`), so OQ-22 does not apply.

    **Static design (re-run 2026-11-26 after the static-behavior rework, f54dc49): passed on all three criteria.** Same machine, job and
    filter as above; the machine ran nothing else during the run. The prototype now has eight `static` behavior classes (`Behavior1` to
    `Behavior8`), each with one open, message-constrained static method `Handle<TRequest, TResponse, TNext>(request, next, counter, ct)`
    (`TNext : struct, INext<TResponse>`), no behavior instance and no interface; a lazily created sealed pipeline context per depth holds
    the handler and each behavior method's injected `CallCounter`; each flat `readonly struct` link calls the next behavior method with
    explicit type arguments (`Behavior2.Handle<Ping, int, Link2>(...)`) and the last calls `PingHandler.InvokeAsync`. The baselines are
    unchanged.

    | Depth | Nested-call baseline | Struct pipeline, static behaviors | Ratio | Allocated (both) | Instance behaviors (above) |
    | ----- | -------------------- | --------------------------------- | ----- | ---------------- | -------------------------- |
    | 1     | 0.52 ns              | 0.70 ns                           | 1.35  | 0 B              | 0.67 ns (1.28)             |
    | 3     | 1.63 ns              | 1.08 ns                           | 0.66  | 0 B              | 1.09 ns (0.66)             |
    | 8     | 2.07 ns              | 2.33 ns                           | 1.13  | 0 B              | 2.09 ns (1.00)             |

    Disassembly (`DOTNET_JitDisasm`, Tier 1, "optimized using Synthesized PGO", Arm64): in `StructPipeline_Depth3` (164 bytes) and
    `StructPipeline_Depth8` (244 bytes) every static behavior method (`BehaviorN.Handle<Ping, int, LinkN>`) and every `LinkN.InvokeAsync`,
    down to `PingHandler.InvokeAsync`, is inlined into the benchmark loop (the JIT reports 16 and 31 single-block inlinees); depth 1 (132
    bytes) is the same with one behavior. The loop body is one load of the lazy context and, per behavior, a load of its injected
    `CallCounter` from the context and the increment, then the handler's body. The only call is the cold `CreateDepthN()`. No
    generic-virtual-method lookup, runtime generic dictionary lookup or interface dispatch appears: at Tier 0 the behavior methods are
    shared canonical code because `Ping` is a reference type, but the struct `TNext` argument is exact, so `next.InvokeAsync` is a direct
    constrained call that inlines at Tier 1. The baselines inline completely too (`NestedCalls_Depth3`, 116 bytes), and the load shape
    explains depth 3 as before (independent loads from the context against a dependent load per level). The listing does not explain the
    depth-8 ratio of 1.13 (0.26 ns per send): the struct pipeline touches nine objects (the context and eight counters) where the
    baseline touches eight behaviors (244 bytes against 196, neither with a call); depth 8 is not a timing criterion. Static calls inline at
    least as well as the instance behaviors did, as the ADR expected.

    Criteria: (1) 0 B at depths 1, 3 and 8, pass, so OQ-22 stays moot; (2) behavior method and `next.InvokeAsync` called directly, pass
    on the `DOTNET_JitDisasm` listing; (3) depth 3 at 0.66x the baseline (1.08 ns against 1.63 ns), pass. The Linux run with
    `DisassemblyDiagnoser` is the `prototype-disassembly` job of `.github/workflows/benchmarks.yml` (artifact
    `pipeline-prototype-disassembly`); its output is to be added here after the job's first CI run.

- **Proposal:** accept a `DOTNET_JitDisasm` listing as equivalent evidence for criterion 2, and when the gate is re-run in CI, run it on a
  Linux runner so `DisassemblyDiagnoser` output is available too.
- **Decision:** A `DOTNET_JitDisasm` listing is accepted as equivalent evidence for criterion 2, and the benchmarks CI job re-runs the
  pipeline prototype on a Linux runner with `DisassemblyDiagnoser` (Phase 8 of the brief). Folded into the ADR (Phase 4 gate).

### OQ-37: Behavior edge cases (2026-11-26)

The ADR's behavior rules leave some shapes open. Phase 4 implements these, each on the side that reports or skips rather than generating
code that does not compile:

- **Struct behaviors** implementing a behavior interface are KRX019: a behavior is resolved as a scoped service and held by the pipeline
  context, so it is a class.
- **An explicit interface implementation** of `Handle` (or a hook method) is KRX019: generated code calls the method on the concrete type,
  where an explicit implementation is not accessible. A method inherited from a non-virtual base class implementation is fine.
- **An abstract behavior class** reports KRX019 only, not also KRX020 for its protected constructors.
- **Behavior constructor parameters** follow the handler parameter rules where they can break the generated factory: a `ref`/`in`/`out`,
  `params`, pointer or ref struct parameter is KRX020 ("has a constructor parameter 'x' that ..."), and a `[FromKeyedServices]` key that is not
  a constant (or the parameterless form) is KRX018. The host skips such a behavior.
- **Behaviors in a host narrower than `internal`** (a `private` nested behavior attached to a method, or a `private` nested
  `[GlobalBehavior]`) are KRX016 ("must be at least internal"), like OQ-24 for handlers, and the host skips them.
- **Nullable value types and interface constraints:** a constraint type that is an interface never holds for `Nullable<T>` (CS0313),
  although `ClassifyConversion` reports a boxing conversion from `T?` to `T`'s interfaces.
- **Annotated reference types and type constraints:** a type constraint that is not annotated (`where TResponse : IEquatable<TResponse>`)
  does not hold for an annotated argument (`string?`), because the compiler reports CS8631, an error in generated code, although
  `ClassifyConversion` ignores nullability. An oblivious constraint accepts anything; a constraint that is a type parameter takes its
  argument's annotation.
- **`new()` and `required` members:** a type with `required` members (declared on it or a base type) does not satisfy `new()` (CS9040)
  unless its parameterless constructor carries `[SetsRequiredMembers]`.
- **Constraint types nested in generic types** (`Outer<TResponse>.IMarker`, `Outer<TResponse>.Inner<TRequest>`) are substituted through
  their containing type.
- **The handler manifest attribute** (`[KeryxHandler(..., Behaviors = ...)]`) is written under `#nullable disable`: a `typeof` operand drops
  nullable annotations, so a closed behavior over `string?` would be named over `string` and break a nullable constraint (CS8631).
  Attribute metadata keeps no annotations either way.
- **Closed behaviors and nullability:** "identical" type arguments include nullable annotations when both sides are annotated
  (`IRequestPipelineBehavior<Find, string>` does not fit a request that responds with `string?`), because the link implements
  `INext<string?>` and the mismatch would be a nullability warning, and so an error, in generated code. Oblivious annotations match
  anything.
- **KRX008 in the analyzer** compares behavior classes: an edge to one closing of a generic in-source behavior counts as an edge to the
  class for contradictions and cycles. The host still sorts per pipeline, where a closed edge matches only its closing (ADR, Ordering).
  The host reports a contradiction once per pair of behavior classes, whichever side declares it, and a cycle once per set of behavior
  classes; a cycle is a strongly connected component of the edges left unsorted, so a behavior that only waits on a cycle is not named
  in it, and a cycle of in-source behaviors stays the analyzer's even when a referenced behavior waits on it.
- **KRX009 for a polymorphic notification handler** (parameter typed as a base type or interface) checks only the behavior kind; the
  constraints are checked against each concrete published type when Phase 6 composes notification pipelines.
- **`[assembly: Behavior(typeof(X))]` naming a type that is not a behavior** reports nothing (it matches no target, like any assembly
  behavior that does not fit).
- **KRX035** lists every `[GlobalBehavior]` the behavior rules accept and no `ExcludeBehavior` removes entirely, whether or not it matches a
  target (an exclusion of one closing of an open global leaves it listed). It is reported on the `[GlobalBehavior]` attribute.
- **KRX036 for `ExcludeBehavior`** is not reported for an exclusion that names a notification behavior until Phase 6 composes
  notification pipelines. Stream pipelines are composed already (their behaviors count as used), although the host dispatches streams
  only from Phase 5. (Phase 6 composes notification pipelines, so KRX036 now covers notification behavior exclusions too.)
- **Allocation tests of `async` behaviors** compile the test host with optimizations on: a Debug build compiles an `async` method's state
  machine to a class, allocated on every call even when it completes synchronously. That allocation is the behavior's own (ADR, Performance
  contract: "provided the behaviors' own work completes synchronously"); Keryx's generated pipeline allocates nothing in either build.

- **Interim:** as listed.
- **Proposal:** confirm and fold into the ADR's Behaviors and Ordering sections and the KRX016, KRX019, KRX020, KRX035 and KRX036 rows.
- **Decision:** Rewritten for static behaviors (Static behaviors, above). No longer apply: struct behaviors, explicit interface
  implementations, abstract behavior classes and behavior constructor parameters (there are no behavior instances, interfaces or
  constructors), and the `#nullable disable` note on the manifest attribute (behavior classes are not generic, so `typeof` names no
  closing). Still apply, restated for behavior methods: the constraint items (`Nullable<T>` and interface constraints, annotated reference
  types, `new()` and `required`, constraint types nested in generic types), closed methods and nullability, KRX008 per pair of behavior
  classes, `[assembly: Behavior(typeof(X))]` naming a non-behavior reporting nothing, KRX035, KRX036 for `ExcludeBehavior`, behaviors
  narrower than `internal` in a host and file-local behaviors (KRX016), and allocation tests of `async` behaviors on an optimized test host.
  Folded into the ADR (Behavior methods, Three ways to attach a behavior, Ordering, Notifications, Performance contract, KRX016, KRX019,
  KRX035 and KRX036 rows); implemented in the static-behavior rework (f54dc49). The KRX009 item for a polymorphic notification
  handler became moot when per-handler notification behaviors were removed ("One notification behavior kind", above): nothing is
  attached to a notification handler.

### OQ-38: Terminal hook calls in a fused segment that throw, and disposing the inner stream (2026-11-26)

The ADR's hook semantics say when `OnCompleteAsync` and `OnErrorAsync` run, but not what happens when one of them throws, whether the
remaining (outer) hooks of the segment still get their terminal call, or where the segment disposes the enumerator of its inner stream
(the guarded region lists `next.InvokeAsync(ct)`, `GetAsyncEnumerator(ct)`, `MoveNextAsync`, `Current` and the hook calls, not
`DisposeAsync`).

- **Interim:** the terminal pass nests like `using` statements, so every hook whose `OnStartAsync` completed gets exactly one terminal
  call even when an inner one throws. Its kind is decided once, before the pass: `OnErrorAsync` when the guarded region threw, otherwise
  `OnCompleteAsync`; an exception thrown during the pass does not change the kind for the outer hooks. An exception from `OnCompleteAsync`
  or `OnErrorAsync` propagates with C# `finally` semantics (it replaces the exception being rethrown, and the last one thrown wins). The
  inner enumerator is disposed before any terminal hook call: on normal completion inside the guarded region (so an exception from that
  `DisposeAsync` reaches `OnErrorAsync`), and on early dispose or after a fault first in the terminal pass (an exception from it then
  propagates like a terminal hook's, and the hooks still get their call).
- **Proposal:** confirm and add to the ADR's Hook semantics. Alternatives: switch the outer hooks to `OnErrorAsync` once a terminal call
  throws, or collect terminal-call exceptions into an `AggregateException`; both need more generated state.
- **Decision:** Moot: hook behaviors removed (Stream hook behaviors removed, above).

### OQ-39: `ConfigureAwait` in fused hook segments (2026-11-26)

A fused hook segment awaits the hooks' `OnStartAsync`, `OnCompleteAsync` and `OnErrorAsync` and the inner enumerator's `MoveNextAsync` and
`DisposeAsync`. The ADR does not say whether these awaits capture the caller's synchronization context.

- **Interim:** every await in a generated segment uses `ConfigureAwait(false)`, as library code usually does: hooks and inner elements may
  continue on a thread-pool thread after an asynchronous hook or item. Wrap behaviors, which users write, await however they choose, and
  the consumer's own `await foreach` still resumes on its context.
- **Proposal:** confirm and state it in the ADR's Streaming section. The alternative (capturing the context) keeps thread-affine hooks on
  the caller's context but costs a context switch per asynchronous step in UI and legacy ASP.NET hosts.
- **Decision:** Moot: hook behaviors removed (Stream hook behaviors removed, above).

### OQ-40: Attached behaviors whose constraints a polymorphic handler's concrete type does not satisfy (2026-11-26)

`TNotification` of a per-handler behavior is always the concrete published type, so a behavior attached with `[Behavior]` to a
polymorphic handler (`Handle(IDomainEvent e)`) is closed once per concrete type the handler receives. The ADR says an attached behavior
that does not fit its target is KRX009, but a polymorphic handler has several targets, and a constrained behavior (`where T : IAudited`)
may fit some of them and not others. OQ-37 already leaves the constraints out of the analyzer's KRX009 for such a handler.

- **Interim:** the host skips the behavior for each concrete type it does not fit, silently, and applies it to the ones it fits. No
  diagnostic, also when it fits none of them.
- **Proposal:** keep skipping per concrete type, and have the host report KRX009 (or a new warning) only when an attached behavior fits
  none of the concrete types the handler receives, which is almost certainly a mistake.
- **Decision:** Moot. Per-handler notification behaviors were removed ("One notification behavior kind", above), so no behavior is
  attached to a polymorphic handler, and `[Behavior]` on a notification handler method is KRX042. Decided earlier the same day: the
  host skips an attached behavior for each concrete type it does not fit, and reports KRX009 only when the behavior fits none of the
  concrete types the polymorphic handler receives. The per-type skipping (the interim) was implemented; the KRX009 report never was.
  The static-behavior rework (f54dc49) removed both with the per-handler behaviors.

### OQ-41: `ConfigureAwait` in generated publish code (2026-11-26)

The sequential strategy's slow path awaits each handler pipeline after the first one that did not complete synchronously, and the
parallel strategy awaits `Task.WhenAll`. The ADR does not say whether these awaits capture the caller's synchronization context, so
whether later handlers run on it.

- **Interim:** every await in generated publish code uses `ConfigureAwait(false)`, as in fused hook segments (OQ-39): after a handler
  yields, the next handlers of a sequential publish may run on a thread-pool thread. Handlers and behaviors, which users write, await
  however they choose, and the caller's own `await Publish(...)` still resumes on its context.
- **Proposal:** confirm together with OQ-39 and state it in the ADR's Notifications section. The alternative keeps thread-affine handlers
  on the caller's context at the cost of a context switch per yielding handler.
- **Decision:** Keep `ConfigureAwait(false)` in generated publish code. Folded into the ADR (Notifications). Since "One notification
  behavior kind" (above) handlers are called directly; there are no per-handler pipelines.

### OQ-42: Which notification types the host knows before cross-assembly discovery (2026-11-26)

Polymorphic expansion needs every concrete notification type the host knows. Phase 6 reads the host's own source; Phase 7 adds the
referenced assemblies through the scan. Until then a handler in the host can still take a notification type declared in a referenced
assembly (typically a contracts assembly).

- **Interim:** the host knows (a) every concrete notification type declared in its own source that generated code can reach (at least
  `internal`; narrower ones are skipped like OQ-24 handlers), and (b) the parameter type of each of its own notification handlers when
  that is itself a concrete notification, wherever it is declared. A referenced type known this way gets its per-publish behaviors from
  `[Behavior]` on the type, the `[assembly: Behavior]`s of its own assembly read from metadata (OQ-3) and the host's globals. Referenced
  types reach polymorphic handlers only through (b) until Phase 7. A typed `Publish` overload is generated for every known type, also for
  one that has neither handlers nor per-publish behaviors (it completes immediately).
- **Proposal:** keep (a) and (b) and add the scanned referenced notification types in Phase 7, as the ADR's third scan describes.
  (Phase 7 does so: the public concrete notification types of every referenced assembly that references Keryx, from the third scan, and
  the concrete notification types referenced handlers take, are known too, each with a typed `Publish` overload.)
- **Decision:** Accepted as proposed, with the scanned referenced notification types Phase 7 added. Folded into the ADR (Notifications,
  Known notification types). The per-publish behavior is now `[NotificationBehavior]` ("One notification behavior kind", above).

### OQ-43: Exceptions from per-publish behaviors, and derived notifications of unknown types (2026-11-26)

The ADR says `Publish` throws one `AggregateException` when any handler fails, and that a type the host does not know runs no handlers.
It does not say what a per-publish behavior's own exception looks like, or what happens to a notification whose runtime type derives from
a known type but is itself unknown.

- **Interim:** handler failures, including failures of per-handler behaviors (they are part of the handler's pipeline), are collected into
  the `AggregateException`. A per-publish behavior wraps the whole publish, so an exception it throws (or lets through from `next`, which
  is already the `AggregateException`) propagates as it is, not wrapped again; a synchronous throw from the outermost per-publish behavior
  throws from `Publish` itself, like a request behavior's from `Send`. A notification whose runtime type is unknown runs nothing, even
  when it derives from a known type with handlers: the typed overload of a non-sealed type checks the runtime type and redispatches, as
  typed `Send` does for requests (OQ-31).
- **Proposal:** confirm and add both to the ADR's Notifications section.
- **Decision:** Accepted as proposed. Folded into the ADR (Notifications). The part about failures of per-handler behaviors is moot:
  per-handler notification behaviors were removed ("One notification behavior kind", above). A per-publish behavior is now a
  `[NotificationBehavior]`.

### OQ-44: File-local types in a host (2026-11-26)

A file-local (`file`) type, or any type nested in one, has declared accessibility `internal` or wider, but generated code in another file
cannot name it. OQ-42 generates a typed `Publish` overload for every notification type declared in the host's source, so a
`file sealed record Hidden : INotification;` made the generated mediator fail to compile (CS0234) with no Keryx diagnostic. Behaviors
(global, assembly or attached) that are file-local hit the same problem. Handler classes do not: KRX004 reports them (OQ-26).

- **Interim:** a file-local type anywhere in the containing chain counts as narrower than `internal`. A file-local notification type is
  unknown to the host (no overload, no dispatch, polymorphic handlers do not receive it), like a `private` nested one (OQ-42), and a
  file-local behavior is skipped by the host and reported where the host already reports a behavior narrower than `internal` (KRX016
  with "at least internal", for `[GlobalBehavior]` and attached behaviors).
- **Proposal:** confirm, and say in the ADR that "narrower than `internal`" includes file-local types.
- **Decision:** Accepted as proposed, for behavior classes and behavior methods too. Folded into the ADR (Handler classes, Behavior methods,
  Notifications, KRX016 row).

### OQ-45: `ExcludeHandler` naming a type that is not a referenced handler class (2026-11-26)

The ADR's Attribute reference says `ExcludeHandler` makes the "host ignore a referenced handler class", and KRX036 covers an exclusion that
"names a type that is not part of any pipeline". It does not say what happens when the type is one of the host's own handler classes,
which is part of a pipeline.

- **Interim:** `ExcludeHandler` removes only handler classes that come from references (their `[KeryxHandler]` manifest entries). Naming
  the host's own handler class, or any type that is not a referenced handler class the host would otherwise compose, has no effect and is
  KRX036 on the attribute. Excluding a referenced handler without providing another one leaves its request unhandled (KRX030). The
  exclusion is matched against the manifest's name of the handler class (assembly and metadata name) before anything else of the entry is
  resolved, so an excluded handler whose types the host cannot resolve (its request, attached behaviors or constructor parameters, as in a
  test host without the handler's infrastructure) reports no KRX034, and the exclusion counts as used (no KRX036).
- **Proposal:** confirm, and say "a referenced handler class" in the KRX036 row. Alternative: let `ExcludeHandler` remove the host's own
  handlers too (deleting the handler does the same).
- **Decision:** Accepted as proposed. Folded into the ADR (Host control, KRX036 row).
- **Amended (2026-11-26):** with KRX023, a host can no longer provide its own handler for a referenced request it excludes (OQ-59).
- **Amended (2026-11-27):** `ExcludeHandler` names only notification handlers; naming a request or stream request handler is KRX039 and
  excludes nothing (OQ-59, decided).

### OQ-46: Where the host composes its pipelines once references take part (2026-11-26)

The ADR has the scan's transform project each referenced assembly's attributes into equatable records cached per MVID, and the host's
own handlers come from its syntax pipeline. It does not say where pipelines are composed. Composing (closing behaviors, checking
constraints, polymorphic expansion) needs symbols, and the host's own handlers need the references' global behaviors and notification
types, which a syntax-provider transform cannot see (it never sees the scan's output).

- **Interim:** the transform produces only the per-assembly projection, which names types by assembly and metadata name (handler classes
  with their `[KeryxHandler]` arguments, global behaviors, request and notification types, the assembly's `[assembly: Behavior]`s, the
  manifest's format version and whether the assembly is a host). One composition step combines the settings, the host's own handler
  entries and notification type names from the syntax pipeline, and the projection with the compilation, resolves the names, and composes
  every pipeline, own and referenced, into one equatable `HostModel`. It is fed by the compilation, so it runs on every compilation, as the
  syntax transforms that composed the host's own handlers did before; the source output stays cached while the model is unchanged
  (`Unchanged`), and the incremental tests assert that. The syntax pipeline's handler step now carries only what identifies a handler
  (the request it handles, its class's metadata name and its location).
- **Proposal:** confirm and describe the composition step in the ADR's How the host reads it section.
- **Decision:** Accepted as proposed. Folded into the ADR (How the host reads it).

### OQ-47: What KRX034 covers, and what the host does with the handler (2026-11-26)

KRX034 is "a type named in a manifest cannot be resolved or is not accessible from the host". Generated code also names types the host
derives from a referenced handler (its response or item type, and its generated constructor's parameter types), which can come from an
assembly the host does not reference just as well.

- **Interim:** KRX034 is reported for every type a referenced manifest names (the handler class, `TargetType`, `Behaviors`, global
  behaviors, `[assembly: Behavior]` types, request and notification types) that does not resolve, has a type argument that does not
  resolve, or is not accessible from the host, and also for a missing response, item or constructor parameter type of a referenced
  handler, and for a missing parameter type of a public constructor of any behavior from another assembly that the host would register
  (global, `[assembly: Behavior]`, attached through `KeryxHandler.Behaviors`, and `[Behavior]` on a referenced notification type, which is
  read from the type rather than the manifest; the generated factory names those types too). Each type is reported once per manifest
  assembly, on `[assembly: KeryxHost]`, naming the assembly to reference (the one the metadata names for the missing type). The handler is
  left out of the host; when its request type resolves, the request still counts as handled, so KRX030 does not add a second error. A
  global or assembly behavior that fails is left out (and a global one is not listed by KRX035); an attached behavior that fails leaves its
  handler out too, so the handler's pipeline does not change silently.
  KRX034 also covers a referenced handler whose entry resolves but no longer describes a handler the host can compose with the types it
  resolves (its `Kind` does not fit the target, for example a request that became a stream request in the contracts assembly the host
  references, or a handler class without exactly one public constructor), through a second descriptor with the same ID and its own message
  ("Handler 'X' in the Keryx manifest of 'Lib' does not fit the types this host resolves: ...; build 'Lib' against the assemblies this host
  references"). The handler is left out, and its request still counts as handled, as above; before this, such a handler was dropped with no
  diagnostic and `Send` threw `KeryxHandlerNotFoundException` at run time.
- **Proposal:** confirm and extend the KRX034 row: "..., or a type the generated code derives from it (response type, constructor
  parameters, behavior constructor parameters), or a manifest entry that does not fit the types the host resolves (version skew)".
  Alternative for the entry that does not fit: no diagnostic of its own, and its request no longer counts as handled, so KRX030 reports it
  (whose severity is configurable, so it can be silenced, and which says nothing for a notification handler).
- **Decision:** Accepted as proposed, with the second descriptor for a manifest entry that does not fit (not the alternative). With static
  behaviors, "public constructor of a behavior" becomes "injected parameters of a behavior method". Folded into the ADR (How the host reads
  it, KRX034 row).

### OQ-48: What the host reads from an assembly that has KRX032 or KRX033 (2026-11-26)

The ADR names the two diagnostics but not what the host composes from such an assembly.

- **Interim:** nothing. An assembly whose manifest has a newer format version (KRX032, error) or that references Keryx without a manifest
  (KRX033, warning) contributes no handlers, global behaviors, assembly behaviors, request types or notification types; so its request
  types get no KRX030 and its notification types are unknown to the host.
- **Proposal:** confirm. Alternative for KRX033: still read its request types, so KRX030 reports them as unhandled.
- **Decision:** Accepted as proposed. Folded into the ADR (How the host reads it).

### OQ-49: KRX005 across assemblies (2026-11-26)

KRX005 in the host names "both handlers and assemblies"; the ADR does not give the message, the location, or what the host dispatches.

- **Interim:** a request or stream request type with handlers in more than one assembly of the composed set (the host's own included) is
  KRX005 with its own message ("Request type 'X' has more than one handler in this host: 'A' (assembly 'Lib'), 'B' (assembly 'Host')"),
  through a second descriptor with the same ID that is not a compilation-end diagnostic. It is reported on the host's own handler when one
  of them is the host's, otherwise on `[assembly: KeryxHost]`. The host dispatches none of the handlers, as for a duplicate in its own
  source, so the error is not joined by errors in generated code. Duplicates inside one referenced assembly are not reported again (that
  assembly's analyzer reported them).
- **Proposal:** confirm and give the message in the KRX005 row.
- **Decision:** Accepted as proposed. Folded into the ADR (KRX005 row).
- **Amended (2026-11-26):** with KRX023, generated manifests can no longer make two assemblies handle one request, and the host skips
  its own handlers of referenced requests; the host check was removed on 2026-11-27 (OQ-60, decided).

### OQ-50: KRX009 in the host (2026-11-26)

The ADR has the host report "KRX008/KRX009 for pairs involving referenced behaviors", but not where, with what target name, or how a
polymorphic referenced handler is checked. A behavior that a referenced handler's manifest attaches (`KeryxHandler.Behaviors`) can stop
fitting when the host resolves the target or the behavior to another version than the library was built against.

- **Interim:** for each referenced handler the host composes, each attached behavior from its manifest that does not fit the target as
  the host resolves it is KRX009 (error, the analyzer's descriptor, which is not a compilation-end diagnostic), with the analyzer's reasons
  ("it is not a Keryx behavior", the wrong kind, constraints that do not hold), on `[assembly: KeryxHost]`, naming the target
  `HandlerClass.Handle` (the method is private, so its signature is not visible). As in the analyzer, a polymorphic notification handler is
  checked for the behavior kind only and the host keeps skipping the behavior per concrete type (OQ-40). A behavior class the behavior
  rules reject is the library's KRX019/KRX020 and is not reported again. The behavior is skipped and the handler kept, as for the host's own
  handlers (the error fails the build either way). Assembly and global behaviors that do not fit are skipped silently, as the ADR says.
- **Proposal:** confirm, and say in the Diagnostics section where the host reports KRX009 and how it names the target.
- **Decision:** Accepted as proposed; a behavior class the rules reject is the library's KRX019 (KRX020 is retired). Folded into the ADR
  (Diagnostics and code fixes, KRX009 row). The polymorphic notification handler part is moot (OQ-40): a notification handler's
  manifest attaches no behaviors.

### OQ-51: How the comparison benchmarks set up each library (2026-11-26)

The ADR's Benchmarks section names the libraries, versions and scenarios, but not how each library is configured, which request shape
they share, what the baseline does at a behavior depth, or what a scenario a library cannot express shows. Each choice changes the
numbers.

- **Interim** (`test/Keryx.Benchmarks/Comparison`, one project per library in `test/benchmark-subjects`):
    - Every library sends the same `sealed record` class requests and notifications, with the same handler bodies. ZeroAlloc.Mediator's
      ZAM003 (use a `readonly record struct`) is suppressed in its project, so all libraries are compared on one request shape.
    - Lifetimes are each library's defaults (MediatR, ZeroAlloc.Mediator: transient handlers; Immediate.Handlers: its generated
      registrations), except Mediator, which runs twice as the ADR says (scoped and singleton). Scoped mediators and handlers are resolved
      once, from one scope that lives for the whole benchmark, as in a request that sends many times; per-scope setup is not measured.
    - Behaviors are pass-through and complete synchronously. Each library attaches them its own way: Keryx and Immediate.Handlers per
      handler, Mediator and MediatR as constrained open behaviors selected by marker interfaces, ZeroAlloc.Mediator with one
      `[PipelineBehavior(AppliesTo = ...)]` class per request and position.
    - The baseline is the handler called directly at every depth (it never models behaviors), so the ratio column is the whole cost of
      the mediator and its behaviors. The Publish baseline calls the handlers in turn from a non-async method and falls back to an
      `async` continuation only when a handler does not complete synchronously, so it has no state machine of its own and stays the floor.
    - `SendUnitYieldValueTask` and `SendUnitYieldTask` are Keryx only: an `IRequest` whose handler returns non-generic `ValueTask`/`Task`
      and yields, against the same handler awaited directly. They are the benchmark the Performance contract names for
      `UnitAdapter.ToUnit` ("must add 0 bytes in steady state"), not a comparison.
    - "Typed" is each library's per-request entry point (Keryx and Mediator typed overloads, Immediate.Handlers' generated `Handler`,
      ZeroAlloc.Mediator's static `Mediator` and its typed `IMediator`), "generic" the `IMediator`/`ISender` generic method. A scenario a
      library has no API for is left out and shown as n/a: Immediate.Handlers has no generic entry point and no notifications,
      MediatR no typed entry point, ZeroAlloc.Mediator no generic entry point and no stream behaviors.
    - Keryx runs the 3-behavior stream twice: with `IStreamPipelineBehavior` wrap behaviors (the shape the other libraries use) and with
      `IStreamHookBehavior` hook behaviors (fused into one iterator).
    - ZeroAlloc.Mediator's generator is a separate package, `ZeroAlloc.Mediator.Generator`, pinned to the same 7.0.1.
    - Besides building and the Dry job, CI runs `Keryx.Benchmarks --verify`, which calls every comparison benchmark with a call counter
      on and fails when a library does not run the scenario's handlers and behaviors (the counter is a `static readonly` switch, a
      constant in benchmark runs).
    - The README's numbers come from local runs with `--launchCount 1 --warmupCount 5 --iterationCount 15 --iterationTime 200`
      (BenchmarkDotNet's default job needed about two hours for the 130 benchmarks); the Publish and `IRequest` tables were re-run after
      the Publish baseline change.
- **Proposal:** confirm, and add the setup rules (shared request shape, default lifetimes, baseline without behaviors, n/a for
  scenarios a library cannot express, `--verify` in CI) to the ADR's Benchmarks section.
- **Decision:** Accepted as proposed, and the setup rules are in the ADR's Benchmarks section. The Keryx hook-behavior stream variant is
  dropped with hook behaviors in the static-behavior rework (f54dc49). Folded into the ADR (Benchmarks).

### OQ-52: C# language floor without the generic ordering attributes (2026-11-26)

OQ-20 set the floor at C# 11 because the generic `RunsAfter<T>`/`RunsBefore<T>` attributes need it. Static behaviors removed those
attributes (a static class cannot be a type argument), so the only language need the ADR still states is the `init` properties set
through attribute named arguments (C# 9). The 2026-11-26 decisions did not say whether the floor, and KRX022, should change.

- **Interim:** keep C# 11 and KRX022 as they are. `build/Keryx.props` defaults `LangVersion` to `latest`, so a project that does not set
  it never sees KRX022.
- **Proposal:** keep C# 11, which costs nothing for projects that take the default and leaves generated code free to use C# 10 and 11
  features. Alternative: lower the floor and KRX022 to C# 9, after checking that the generated code compiles there.
- **Decision:** first decided as "keep C# 11", then changed by the owner the same day: the floor rises to **C# 14**, the default
  language of the .NET 10 SDK that Keryx already requires. KRX022 reports a language version below C# 14, and the generators emit
  nothing there. `netstandard2.0` stays a supported target for contracts and handler libraries (dropping it was considered and
  rejected); only the language version rises. Folded into the ADR (Status, Package and assemblies, Diagnostics, Alternatives
  considered, Consequences). Implemented in the static-behavior rework (7d2fd01).

### OQ-53: A behavior class with both notification kinds (2026-11-26)

The publish and notification handler kinds had the same behavior method shape (`next` constrained `struct, INext`, returning
`ValueTask`), so the method's kind could not follow from its signature. The 2026-11-26 decisions said that a class declares exactly one
behavior method per kind attribute it carries, but not how a class that carries both `[PublishBehavior]` and
`[NotificationHandlerBehavior]` tells its two methods apart, or what a method-level `[BehaviorOrder]`, `[RunsAfter]`/`[RunsBefore]` or
`[GlobalBehavior]` means on a method that serves both kinds.

- **Interim:** in such a class, its one `INext` method is the behavior of both kinds; two `INext` methods are KRX019 (two methods of
  one kind). A behavior that must differ per kind goes in two classes. A method-level ordering or `[GlobalBehavior]` attribute on that
  method applies to both kinds.
- **Proposal:** keep the interim. Alternative: let a behavior method carry the kind attribute itself, so `Handle` and `HandleAsync` can
  serve one kind each.
- **Decision:** Moot. Only one notification kind remains, `[NotificationBehavior]` ("One notification behavior kind", above), so every
  kind has its own method shape and a method's kind follows from its signature. Folded into the ADR (Behavior methods, Ordering,
  Alternatives considered).

### OQ-54: `[assembly: ExternallyHandled]` outside a host (2026-11-26)

`ExternallyHandled` is a host attribute, and KRX036 covers it only in a host (a handled type or a type that is not a request). The ADR
did not say what happens when a library or contracts assembly carries it; the KRX040–KRX049 placement range had no entry for it.

- **Interim:** only the host generator reads it, so outside a host it has no effect and nothing is reported (as with `ExcludeHandler` and
  `ExcludeBehavior`).
- **Proposal:** add a placement warning (KRX043) for the host-only assembly attributes (`ExternallyHandled`, `ExcludeHandler`,
  `ExcludeBehavior`) in an assembly without `[assembly: KeryxHost]`. Alternative: keep ignoring them.
- **Decision:** Accepted as proposed. KRX043 (warning, analyzer) is reported on `[assembly: ExternallyHandled]`,
  `[assembly: ExcludeHandler]` and `[assembly: ExcludeBehavior]` in an assembly without `[assembly: KeryxHost]`. Folded into the ADR
  (Host control, Diagnostics, Attribute reference, Alternatives considered); implemented in the static-behavior rework (7d2fd01).
- **Amended (2026-11-26):** `ExternallyHandled` is removed ("Requests are handled in their own assembly", at the end); KRX043 covers
  `ExcludeHandler` and `ExcludeBehavior`.

### OQ-55: An attached behavior on a referenced notification type that does not fit (2026-11-26)

The host reports KRX009 for a behavior that a referenced request or stream handler's manifest attaches and that no longer fits the target
as the host resolves it (ADR, Diagnostics and code fixes). Since per-handler notification behaviors were removed ("One notification
behavior kind", below), the only per-target attachment for a notification is `[Behavior]` on the notification type, which the host reads
from the type rather than a manifest. The library's analyzer checks it against the types that library compiled against; when the
behavior class lives in a third assembly that changed since (version skew), the ADR does not say what the host does if the behavior no
longer fits the notification type as the host resolves it. KRX034 covers only types that do not resolve or are not accessible.

- **Interim:** the host skips the behavior for that notification type silently and keeps the rest of its publish pipeline (what the
  code does today: the host composes a notification type's behaviors with the same skip rule as assembly and global behaviors).
- **Proposal:** treat it like a referenced handler's attached behavior: KRX009 (the analyzer's descriptor), with the analyzer's reasons,
  on `[assembly: KeryxHost]`, naming the notification type; the behavior is skipped and the rest of the publish pipeline is kept. A
  behavior class the behavior rules reject is the library's KRX019 and is not reported again.
- **Decision:** Accepted as proposed: KRX009 in the host, on `[assembly: KeryxHost]`, naming the notification type and the behavior,
  with the analyzer's reasons; the behavior is skipped and the rest of the publish pipeline is kept. Folded into the ADR (Diagnostics
  and code fixes). Implemented in the static-behavior rework (f54dc49).

### OQ-56: The `net11.0` dependency on `Microsoft.Extensions.DependencyInjection.Abstractions` (2026-11-26)

OQ-8 makes the `Keryx` package depend on `Microsoft.Extensions.DependencyInjection.Abstractions` 11.0.x for `net11.0`. The .NET 11 shared
framework (`Microsoft.NETCore.App`) now carries `Microsoft.Extensions.DependencyInjection.Abstractions.dll`, so the SDK's package pruning
drops the `PackageReference` for `net11.0`, and `dotnet pack` writes an empty `net11.0` dependency group. The ADR and the brief's Phase 1
"Done when" list expect the package in every TFM's group.

- **Interim:** `Keryx.csproj` removes the package from `PrunePackageReference` (target `_KeryxKeepDependencyInjectionAbstractions`), so
  the `net11.0` group lists `Microsoft.Extensions.DependencyInjection.Abstractions` 11.0.0 as the ADR says. A `net11.0` consumer's own
  restore prunes it again (the framework already provides the assembly), so it changes nothing at run time.
- **Proposal:** keep the interim (the package lists the dependency for every TFM, as decided), or let pruning drop it for `net11.0` and
  say in the ADR (Package and assemblies) that `net11.0` gets the assembly from the shared framework. Needs a decision.
- **Decision (2026-11-26):** drop the `net11.0` dependency. `Microsoft.NETCore.App` 11.0.0 (runtime and reference pack) ships
  `Microsoft.Extensions.DependencyInjection.Abstractions.dll`, so `Keryx.csproj` no longer keeps the package out of pruning (the
  `_KeryxKeepDependencyInjectionAbstractions` target is gone) and the packed `net11.0` dependency group is empty; `net10.0` (10.0.x) and
  `netstandard2.0` (8.0.x) keep the package dependency. Verified with `dotnet pack` and the nuspec; a target in `Keryx.csproj` checks
  the packed nuspec after every pack. Folded into the ADR (Package and assemblies; Injected parameters; Consequences), the brief (Phase 1)
  and the README.

### OQ-57: Which behavior methods KRX034 checks, and message constraints implied through another interface (2026-11-26)

Two details of the static-behavior rework that the ADR does not settle:

1. **KRX034 for a referenced behavior class with several kinds.** The ADR (How the host reads it; KRX034) says the host checks "the
   injected parameter types of a referenced behavior method the host calls". A global or `[assembly: Behavior]` class is resolved before
   the host knows which of its kinds any pipeline uses, and KRX035 lists a global behavior per class, so checking only the methods a
   pipeline calls would make KRX035 and KRX034 depend on which targets exist.
2. **Message constraint through a derived interface.** An open behavior method's message type parameter "must be constrained to the
   kind's message interface" (Behavior methods; KRX019). The ADR does not say whether a constraint to an interface that itself implements
   it (`where TRequest : ICommand<TResponse>` with `ICommand<T> : IRequest<T>`, `where TNotification : IDomainEvent` with
   `IDomainEvent : INotification`) counts.

- **Interim:** (1) a referenced behavior class is left out of every pipeline, with KRX034, when an injected parameter type of any of its
  behavior methods (any kind it carries) cannot be resolved; a global one is then not listed by KRX035. (2) The constraint counts when
  the constraint type is the kind's message interface or implements it (with the response or item type parameter for requests and
  streams); the compiler guarantees the same conversion either way.
- **Proposal:** keep both. Alternative for (1): check per kind, leaving the class in the pipelines of the kinds whose methods resolve.
  Alternative for (2): require the kind's message interface itself in the constraint list.
- **Decision (2026-11-26):** (1) per kind, the alternative. KRX034 is reported for the behavior method whose injected parameter type
  cannot be resolved, naming the method and its kind; the referenced class stays in the pipelines of the kinds whose methods resolve.
  Global and `[assembly: Behavior]` classes are checked for every kind they apply to, whatever targets exist; an attached behavior for
  the kind of its target. KRX035 lists a global behavior per class and kind ("Global request behavior 'Audit' from assembly …"),
  leaving out a kind KRX034 removes. (2) A message constraint through a derived interface counts, as the interim did: the constraint
  type is the kind's message interface or implements it with the method's response or item type parameter; a constraint to an unrelated
  interface is KRX019. Folded into the ADR (Behavior methods, Generic shape; KRX019; KRX034; KRX035; How the host reads it; Host
  control) and the brief (Phases 4 and 7).

### OQ-58: An open behavior method that annotates its response type parameter (2026-11-26)

A fully open behavior method has its message and response (or item) positions as method type parameters (Behavior methods, Generic
shape). The ADR does not say whether `TResponse?` counts as that type parameter: `where TRequest : IRequest<TResponse?>`,
`where TNext : struct, INext<TResponse?>` (`IStreamNext<TItem?>`) or a return type of `ValueTask<TResponse?>`
(`IAsyncEnumerable<TItem?>`). Matching substitutes the bare type parameter and ignores the annotation, but `IRequest<>` and `INext<>` are
invariant, so for a request that responds with `string` the generated code fails with CS8631 (`Ping` does not satisfy
`IRequest<string?>`; the link is `INext<string>`, not `INext<string?>`) or CS8619, and nothing reports it. As a global or assembly
behavior, it breaks every host it reaches.

- **Interim:** KRX019. An open request or stream behavior method whose `next` constraint, return type or message constraint carries
  `TResponse?` (`TItem?`) is rejected: "carries its response type parameter as 'TResponse?'; an open behavior method's 'next', return
  type and message constraint carry the bare type parameter 'TResponse', not 'TResponse?'". The host skips the class, so generated code
  never names it.
- **Proposal:** keep the interim and say in the ADR (Behavior methods, Generic shape; KRX019) that the open positions are the bare type
  parameters. Alternative: accept the annotation and make matching substitute `string?` where the method writes `TResponse?`, then
  check each substituted constraint with its nullability against the target (a `TResponse?` method would then fit only requests that
  respond with an annotated or oblivious type).
- **Decision (2026-11-26):** accept `TResponse?` / `TItem?`, nullability-aware (the alternative). The KRX019 rejection is removed.
  Matching substitutes the annotated type where the method writes the annotation and checks the substituted constraints, `next` and the
  return type with nullability against the target: a `TResponse?` method fits a request whose response is annotated (`string?`),
  nullable-oblivious or a value type (`T?` on an unconstrained `T` substituted with `int` is `int`; on a `struct`-constrained `T` it is
  `Nullable<T>` and fits only a nullable value type response exactly), and does not fit a non-annotated reference response. A global or
  assembly behavior that does not fit is skipped for that target; an attached one is KRX009. A fit through an oblivious response is
  called between `#nullable disable warnings` and `#nullable restore warnings`, so generated code compiles without warnings for every
  fit. A closed method's `next` and return type are checked with nullability the same way (an annotated position over an oblivious
  response fits with the pragma; `ValueTask<string?>` over a `string` response does not fit). Folded into the ADR (Behavior methods, Generic shape; KRX019; Matching) and the brief (Phases 4 and 7).

### Requests are handled in their own assembly (2026-11-26)

Owner decision 1 of the second rework. `KeryxContractsAttribute` and `ExternallyHandledAttribute` are removed, with everything tied to
them: their `KnownTypeNames` and `KeryxSymbols` entries, `KeryxSymbols.IsContracts`, the KRX001 code-fix action "Mark this assembly as a
contracts assembly", the host's `ExternallyHandled` model and KRX030 filtering, the `ExternallyHandled` reasons of KRX036 (whose title is
now "An exclusion has no effect") and its mention in KRX043, and the `AnalyzerReleases.Unshipped.md` notes. Their designs (and OQ-10 and
OQ-54, which shaped them) are kept in [future-requirements.md](../future-requirements.md).

- A request's or stream request's handler lives in the request's own assembly. KRX001 applies in every assembly, hosts included.
- A handler of a request or stream request declared in another assembly is the new error **KRX023** ("Handler 'H.Handle(Ping)' handles
  'Ping', which is declared in assembly 'Messages'; a request or stream request is handled in the assembly that declares it"), reported
  by `HandlerAnalyzer` on the handler's request parameter, in libraries and hosts. Like every handler error, the generators skip the
  handler (no partial, no manifest entry, not composed by a host); in a host it still counts as handling its request, so KRX030 is not
  added on top. KRX023 is the next free ID in the per-assembly range (KRX010 and KRX020 are retired).
- Notifications are unaffected: declared anywhere, handled in any assembly.
- Host KRX030 stays as a safety net for **referenced** requests (a referenced handler the host excludes, an internal handler of a
  referenced host, a library built with KRX001 suppressed). The host's own request types are KRX001's, so the host's syntax pipeline for
  them (`HostModelFactory.CreateRequest` and the `Keryx.Host.Request*` and `Keryx.Host.DiagnosticsInputs` tracking names) is removed and
  a request without a handler in a host is reported once. Without `ExternallyHandled`, the only relief for KRX030 is its severity in
  `.editorconfig`; a test host that references an app host with internal handlers gets KRX030 for those requests (OQ-16).
- Consequences raised while implementing it: a host can no longer replace an excluded referenced request handler with its own (OQ-59,
  decided 2026-11-27: `ExcludeHandler` names only notification handlers, KRX039), and the host's cross-assembly KRX005 can no longer be
  reached from generated manifests (OQ-60, decided 2026-11-27: removed).

Folded into the ADR (status; Package and assemblies; Handlers; Diagnostics and code fixes: KRX001, KRX005, KRX023, KRX030, KRX031, KRX036,
KRX043 and the KRX001 code fix; How the host reads it; Host control; Attribute reference; Alternatives considered; Consequences;
Answered open questions), the brief (Phases 1, 2, 3, 7 and 8), CONTEXT.md (Contracts assembly) and the README. Tests: KRX023 positive
(library and host, request and stream request) and negative (own request, a notification declared in another assembly, an own request
whose request interface comes from another assembly); KRX001 in a host; the code fix in a host; KRX030 for a referenced request only;
cross-assembly tests with the request types moved into the handler library.

### Sample order requests next to their handlers (2026-11-26)

Owner decision 2 of the second rework. `PlaceOrder`, `GetOrder`, `CancelOrder` and `ListOrders` (with their `OrderSummary` response) move
from `Keryx.Samples.Contracts` to `Keryx.Samples.Orders` (`Requests.cs`, namespace `Keryx.Samples.Orders`), next to their handlers.
`Keryx.Samples.Contracts` stays `netstandard2.0` and keeps the order notifications (`IOrderEvent`, `OrderPlaced`, `OrderCancelled`,
now in `OrderEvents.cs`), without `[assembly: KeryxContracts]`. Folded into the sample project files, `samples/libraries/README.md`, the
brief (Phase 7) and the README. The AOT job (`.github/workflows/aot.yml`) publishes every host under `samples/hosts/` and names no
library, so it is unchanged; the sample host builds and runs ("every check passed").

### Pre-commit formatting is whitespace only (2026-11-26)

Owner decision 12 of the second rework. The `dotnet-format` step of `.config/hk.pkl` runs `dotnet format whitespace` (check:
`--verify-no-changes`), not `dotnet format` with its style and analyzer passes, whose code fixes had rewritten code on commit four times
(conflict markers, `NotImplementedException` switch arms, a rewritten conditional, a stray `case ...: break;` that skipped a nullability
mismatch in `BehaviorMatching.PositionsFit`). The `--exclude-diagnostics` list, which only those passes read, is gone. The build's
analyzers, with warnings as errors, enforce style. The same config serves the CI lint job (`hk check`/`hk fix`). Verified by running the
hook on a staged change. Folded into the ADR (Repository layout) and the brief (Git workflow).

### A host is an MSBuild property (2026-11-26)

Owner decision 3 of the second rework. `KeryxHostAttribute` is removed (with its `KnownTypeNames` and `KeryxSymbols` entries and
`KeryxSymbols.IsHost`). A project is a host when its `KeryxHost` MSBuild property is `true`, the pattern Dovetail uses:

- `build/Keryx.targets` sets `KeryxHost` when the project leaves it empty, after the project body (NuGet imports it from
  `nuget.g.targets`, so `OutputType` and `IsTestProject` are known): `true` for `OutputType` `Exe` or `WinExe` and for `IsTestProject`,
  else `false` (until OQ-61 and OQ-62's decisions, 2026-11-27, which added `AndroidApplication` and the `net10.0` condition; see the
  end). A value the project or its `Directory.Build.props` sets wins. `build/Keryx.props` adds it to `CompilerVisibleProperty`
  (with `RootNamespace`, `TargetFrameworkIdentifier`, `TargetFrameworkVersion`). The package now ships `buildTransitive/Keryx.props` and
  `.targets`, which import `build/`, so a project that gets Keryx transitively gets the same defaults; `buildMultiTargeting/` stays.
- Every generator and analyzer reads `build_property.KeryxHost` (`KeryxBuildProperties.IsHost`; `true`, case-insensitive and trimmed, is
  a host; unset or anything else is not): `HandlerGenerator` (a new `Keryx.HostProperty` step), `HostGenerator` (`HostBuildProperties.IsHost`;
  the scan requests now combine the compilation with the build properties, a new `Keryx.Host.ScanInputs` step), `HandlerAnalyzer`,
  `MessageTypeAnalyzer`, `BehaviorAnalyzer` and `HostOnlyAttributeAnalyzer` (KRX043 keys on the property).
- Host diagnostics that fell back to the attribute's location are reported with `Location.None`: KRX031, KRX030 (a referenced request),
  KRX032, KRX033, KRX034, KRX005 across assemblies, KRX009 for a referenced target, KRX008 without an in-source edge, KRX035 for a
  referenced global, KRX037 for a referenced notification type, and KRX036 when its attribute has no location. Consequence: their severity follows only project-wide configuration (a global AnalyzerConfig such as `.globalconfig`,
  `<NoWarn>`, `<WarningsAsErrors>`); a per-file `.editorconfig` section, which applied on the attribute's file (OQ-35), no longer does.
- KRX031's message names the property and suggests `<KeryxHost>false</KeryxHost>` (until OQ-62's decision, which changed the suggestion); KRX043's and `KeryxHandlerNotFoundException`'s
  messages name the property.
- `ReferenceScan` no longer projects whether a referenced assembly is a host (the composition never read it; a host is not visible in
  metadata any more), and `ProjectionDataVersion` is 3.
- In the repository: the sample host is an `Exe` (default); `test/benchmark-subjects/Keryx.Benchmarks.KeryxHost`, a class library, sets
  `<KeryxHost>true</KeryxHost>`. `Keryx.Tests` and `Keryx.Benchmarks` are an `Exe`/test project but reference the analyzers as an
  assembly (or not at all) and import none of the package's build files, so `KeryxHost` is never set there and neither is a host; no
  `<KeryxHost>false</KeryxHost>` is needed (their project files say why).

Folded into the ADR (status; Which projects may target what; Repository layout; Diagnostics and code fixes: KRX005, KRX009, KRX030, KRX031,
KRX034, KRX035, KRX043; Opting in; How the host reads it; Host control; Attribute reference; Alternatives considered; Consequences), the
brief (Summary, Repository layout, Phases 1, 3 and 7), CONTEXT.md (host), the README (Requirements, Quick start, testing, Hosts,
Contracts and handler libraries, KRX030, KRX031, KRX043) and `samples/hosts/README.md`. Tests: every `[assembly: KeryxHost]` in test
sources became the `build_property.KeryxHost` option (`BuildProperties.WithKeryxHost()`, `BuildProperties.Host` for direct Roslyn
drivers, `host:` parameters on the analyzer and code-fix helpers); host generator off for unset, `false`, empty and non-boolean values and
on for `true` in any case; `HostModelFactory.CreateSettings` keyed on the property; KRX043 with the property unset and `false`, and not
in a host; KRX031 and referenced-host diagnostics with `Location.None`; KRX030 severity from a global option but not a per-file one;
MSBuild evaluation tests (`BuildFiles/KeryxHostPropertyTests`) of the defaults through `build/` and `buildTransitive/`, the project's
own and `Directory.Build.props` values, and the compiler-visible property. `dotnet pack` lists `build/`, `buildMultiTargeting/` and
`buildTransitive/`, and a target in `Keryx.csproj` (`_KeryxCheckPackedBuildFiles`, after `GenerateNuspec`) fails the pack if any of
their `Keryx.props`/`Keryx.targets` is missing from the nuspec. Checked by hand: a consumer solution from the packed package (an `Exe` that references a class library
that references Keryx) generates the mediator in the `Exe` only (`KeryxHost` true there through `buildTransitive/`, false in the
library) and runs. Gaps raised: OQ-61 (apps whose `OutputType` is not `Exe`) and OQ-62 (executables and test projects below `net10.0` are hosts by
default and fail with KRX031).

### Test compilations go through the testing library (2026-11-26)

Owner decisions 6, 10 and 13 of the second rework. Every generator, analyzer and code-fix test compiles through
`Rocket.Surgery.Extensions.Testing.SourceGenerators`, the way Dovetail and Specular use it; the hand-built `CSharpCompilation` and
`CSharpGeneratorDriver` paths are gone. `Directory.Packages.props` pins the package at 11.0.2 (RocketSurgeonsGuild/Testing#2430), which
adds what 11.0.1 lacked, so no interim harness is kept: `DirectCompilation.cs` and `Hosts/TestLibraries.cs` are deleted, and so are
`HostTest.LibraryLoadContext`, `LoadHost`, `CompileLibrary` and `BuildProperties.Host`/`Provider`.
`Rocket.Surgery.Extensions.Testing.TUnit` stays at 11.0.1: its 11.0.2 needs `Microsoft.Extensions.DependencyInjection.Abstractions`
11.0.0, above the 10.0.15 that `Keryx` pins (NU1605).

- One shared builder (`GeneratorBuilderConstants`: `References`, and `Builder` with the handler generator) cloned per test into a load
  context of the test's own (`GeneratorTest`).
- Referenced libraries are built with the library: `GeneratorTest.CompileLibraryAsync(name, source, ...)` (kinds `Handlers`, `Plain`,
  `Host`; nullable enabled; a distinct project name per library; errors fail with the library's diagnostics), passed on with
  `AddCompilationReferences`. Every library is loaded into the test's load context, where the host resolves it by name; a second build
  of the same assembly name (another version of it) takes `ownLoadContext: true`. An IDE project reference is
  `FinalCompilation.ToMetadataReference()`.
- Compilation options through the builder: `WithNullableContext` (the nullable-oblivious handler test, libraries, incremental tests),
  `WithAllowUnsafe` (KRX013 pointer parameters), `WithOptimizationLevel(Release)` (`CompileReleaseHostAsync`, which now generates and
  analyzes under Release too), `WithDiagnosticOption` (KRX030 severity), and `dotnet_diagnostic.KRX030.severity` as a global or per-file
  option (KRX030 without a location takes only the global one).
- No custom "compiles" helper: 11.0.2's `AssertCompilationWasSuccessful` lists the failing diagnostics (and fails when emit fails);
  libraries assert at `DiagnosticSeverity.Error`.
- `build_property.*` options through named builder helpers in `BuildProperties`: `WithKeryxHost`, `WithRootNamespace`,
  `WithTargetFramework`, `WithIntermediateOutputPath` (the scan-cache tests, which feed the cache file back with `AddAdditionalText`).
- Incremental tests (`HandlerGeneratorIncrementalTests`, `Hosts/HostGeneratorIncrementalTests`) build with `WithIncrementalTracking()`
  and rerun with `RerunAsync` (an added source, a replaced tree, a replaced reference), through the shared `IncrementalRuns` helpers; the
  host ones now set `RootNamespace` like every other host test.
- `ManifestContractTests` compile the netstandard2.0 library through the library too (`CreateWithoutDefaultReferences`, the emit result
  from `EmitResult`); `BehaviorMatchingTests` share one compilation built through it; only `KnownTypeNamesTests` builds a Roslyn
  compilation by hand.
- Code-fix tests take each action's changes from the library (`CodeActionTestResult.Changes`) and re-verify every fixed project through
  the library with the handler generator and the analyzer; the generator diagnostics are no longer discarded (no snapshot changed).
- `UseParameters` on every snapshotted argument row (already the case); the snapshots' temp directory is scrubbed to `{TempPath}`. Shared
  references (`TestReferences`), the shared usings and the generated-source reader (`TestSources`) live outside the tests.
- One snapshot shape per kind of output (the review's convention 10). Host-generator output is always the single object
  `{ Mediator, AddKeryx }` in one `.verified.txt`, through `HostTest.VerifyHost(result)`; generator diagnostics are asserted by the test,
  not snapshotted. Handler-generator output, and analyzer and code-fix results, stay `Verify(result)`. Before, host output was snapshotted
  four ways (the mediator string, `{ Mediator }`, `{ Mediator, AddKeryx }` and `Verify(result)`); the shapes change now so that the
  SyntaxFactory step's snapshot diff stays formatting only (decision 6).

Deliberate snapshot changes, with identical generated code in every one: the nullable-oblivious handler test snapshots `Verify(result)`
(its `.verified.txt` plus one `#hint.verified.cs` per generated file) instead of one string. The host snapshots take the one host shape:
the stream and publish pipeline depth rows, `HostGeneratorTests.Should_Dispatch_Through_A_FrozenDictionary_Above_The_Threshold` and
`AnnotatedResponseTests.Should_Generate_Pipelines_For_Annotated_Response_Type_Parameters` add `AddKeryx` next to the mediator they held;
`HostGeneratorTests.Should_Generate_The_Mediator_And_AddKeryx` and `Should_Generate_An_Empty_Mediator_For_A_Host_Without_Handlers` move
from `Verify(result)` to the host shape. The handler partials and manifest the first of these snapshotted move unchanged to a new test,
`HostGeneratorTests.Should_Generate_The_Handlers_Of_A_Host` (handler generator only, `Verify(result)`); the empty host's manifest is the
one `HandlerGeneratorTests` already snapshots. No test was removed. Found while
migrating, in the testing library: a project name with a dot emits an assembly named after its first segment (emit passes the project
name as the output file name), so a library meant to be read back by assembly name uses a name without a dot. Folded into the ADR
(Repository layout) and the brief (Engineering rules).

### Jump-table dispatch has tests (2026-11-26)

Owner decision 8 of the second rework, ahead of the switch-expression change it guards (decision 7). `Hosts/JumpTableDispatchTests`
(non-sealed record messages, each with its own handler):

- generic `Stream` above the threshold: every `S{n}` streams from its own handler through `IMediator.Stream`, and an unknown type throws
  `KeryxHandlerNotFoundException` when `Stream` is called;
- for requests, stream requests and notifications above the threshold: a type derived from a handled one, compiled into another assembly
  against the host (so the host does not know it), is not dispatched to the base type's handler (`KeryxHandlerNotFoundException` for a
  request or stream request, no handler run for a notification), while the base type is; and the not-found path of each kind;
- the boundary for streams and notifications (the request kind's already existed): at `DispatchThreshold` the generic method compares
  types and has no table, one above it a lookup governs the dispatch and the table exists;
- the IL of the generic `Send`, `Stream` and `Publish<TNotification>`, read from the emitted image with System.Reflection.Metadata, has one
  `switch` opcode above the threshold and none at or below it, for each kind.

The text asserts that would break on the switch-expression change are structural now: `GenericDispatch.Of(mediator, method)` reads, from
the syntax of the generic method, the index method a `switch` statement or expression is governed by, the number of `requestType ==
typeof(X)`/`notificationType == typeof(X)` comparisons (in an `if` or a `when` guard alike) and the mediator's `FrozenDictionary` tables;
`HostGeneratorTests` (both request boundary tests), `StreamGeneratorTests` and `NotificationGeneratorTests` use it. All pass on today's
generated code. Folded into the ADR (Generic entry points), the brief (Phases 3, 5 and 6) and the README (Hosts, Notifications). Owner
decision 15 later added Verify snapshots of the generated dispatch per kind at and one above the threshold (2e8e4e1), and decision 14
sealed the request and stream request messages: the derived-type test keeps its notification row, and a request or stream request type
that is not sealed is tested as not dispatched at all ("Requests are sealed" and OQ-68, at the end).

### A pipeline context resolves each shared service once (2026-11-26)

Owner decision 9 of the second rework. A pipeline context (request, stream and publish) has one field per distinct service its behavior
methods inject, not one per behavior parameter (before: `Behavior{k}Service{j}` per behavior, so a depth-8 pipeline whose odd steps
inject `IClock` resolved and held it four times). The model does it, not the emitter: `PipelineBehaviors.Compose` calls
`PipelineBehaviors.ShareServices`, which walks the pipeline in sorted order (outermost first, each method's injected parameters in declared
order) and returns the distinct services as `ContextServiceModel`s (equatable: service type, key, value-type shape, `IServiceProvider`,
required) and, on each `PipelineBehaviorModel`, `ServiceSlots`: the index of the service each injected parameter receives. The pipeline
models carry the list (`HostHandlerModel.ContextServices`, `HostNotificationModel.ContextServices`); the emitter writes one field per entry
and reads each argument by slot.

- Identity is (service type without a top-level nullable annotation, `[FromKeyedServices]` key).
- A service with any required consumer is resolved with `GetRequiredService`/`GetRequiredKeyedService`, and every consumer receives
  that instance as is. A service whose consumers are all optional is resolved once with `GetService`/`GetKeyedService` into a nullable
  field (`T?`; a value type through the type pattern, into `Nullable<T>`), and each call site applies its own default
  (`ctx.ServiceN ?? <default>`, `GetValueOrDefault()` for a value type's `default`, nothing for a `null` default). A single optional
  consumer therefore applies its default per call (`?? 3`) instead of once at resolution; no allocation either way.
- Fields are named `Service0`, `Service1`, ... in order of first use. Names stay stable across edits that change neither the set of
  services nor the order of their first uses (adding a behavior that injects only `IClock` to a pipeline that already shares it changes no
  field). An edit that keeps the set but changes that order renumbers the fields, which the decision's "stable across edits that do not
  change the set" does not allow; that conflict is OQ-64 (decided at the end: numbered by a stable sort of type and key since).
- The unkeyed `IServiceProvider` is the context's own provider, never resolved; where it is held is OQ-63 (decided at the end: a
  dedicated `ServiceProvider` field since).
- Consequence: a transient service that several behavior methods of one pipeline inject is one instance per pipeline context (per scope
  and pipeline), not one per behavior method.

Tests (`Behaviors/SharedServiceTests`): a snapshot of a host whose request, stream and publish pipelines each have four behaviors
injecting `IClock` (one field per context, twelve calls reading it); keyed and unkeyed `IClock` (and two keys) stay separate; a required
consumer between optional ones makes `IClock`, `int` and `int?` required for all, and an `IServiceProvider` (optional or not) is one
field assigned the scope's provider; all-optional consumers with different defaults (keyed
`string`, `int`, `int?`, `IClock?`, `TimeSpan`), in generated code and at run time with and without registrations; at run time every
behavior of a request (required and optional consumers, keyed and unkeyed), stream and publish pipeline receives the same transient
instance, and the required and optional `IServiceProvider` parameters both receive the scope's own provider; at run time a keyed optional
`int` falls back to each consumer's own default when missing and reaches both when registered; an incremental rerun that adds an outermost
global behavior injecting `IClock` leaves the pipeline's `ContextServices` (model) and its fields unchanged; and a rerun that adds an
outermost behavior injecting (`IClock`, `IStore`) to a pipeline sharing `IClock`, `ILog`, `IStore` swaps `Service1` and `Service2`
(OQ-64). The depth, stream, publish and static-handler snapshots changed only in field names and counts and the
optional `retries` default moving to the call site; `CrossAssemblyTests` asserts `Service0`. Folded into the ADR (Injected parameters,
Behavior methods, Generated pipeline shape, Mediator), the brief (Phases 4, 5 and 6), CONTEXT.md (pipeline context) and the README
(Behaviors, Hosts).
**Extended** (2026-11-28) by owner decision 43 ("Handlers and behaviors share a context's services", at the end): the same rules now
fold the handlers' injected services into the context's shared services.

### Generated code is built with SyntaxFactory (2026-11-26)

**Superseded** (2026-11-27) by owner decision 21 (OQ-71, at the end): the generators write text through `CodeWriter` again and
`GeneratedSyntax` is removed. The history follows.

Owner decision 5 of the second rework. `HandlerEmitter` and `HostEmitter` (with `HostEmitter.Streams` and `HostEmitter.Notifications`) build
their sources with Roslyn's `SyntaxFactory`, following Dovetail (`Joinery.Dovetail.Analyzers/Helpers.cs`, `Support/ExportDovetails.cs`,
`Support/ImportDovetails.cs`); `CodeWriter` is gone. The shared helpers are `src/Keryx.Analyzers/GeneratedSyntax.cs`: types and names from
the models' `global::` strings (`TypeName`, `Qualified`; the models' default values and service keys, which are C# expressions, through
`Code`), small builders (members, invocations, `ref`/`out var` arguments, target-typed `new`, switch-expression arms, removed with OQ-66), the
`[GeneratedCode("Keryx", version)]`, `[MethodImpl(NoInlining)]` and pooling builder attributes, documentation lines (comment trivia, so
normalization leaves the XML as written), the nullable directives, and `Render`. Syntax is built only inside `RegisterSourceOutput` (the
emitters are called from the source outputs; the models still carry strings). Until OQ-66 was decided (at the end: the syntax is now
built with its whitespace and nothing normalizes it, writing the same bytes for every snapshot), `Render` normalized each compilation unit once
(`NormalizeWhitespace`, four spaces, `\n`), ran a layout pass where normalization alone is hard to read or wrong (blank lines between
members except plain fields; a break after `=>` with the body indented; the closing brace of a switch expression on its own line, which
normalization writes as `throw x};`; the space before `is` after `)`, which it drops; a constructor's parameters one per line; a comment in
an empty block indented as content; no space after the `?` of a nullable type unless a name or keyword follows, so `typeof(int?)`,
`string?[]` and `int?[]?`), and added the header trivia (`// <auto-generated/>`, `#nullable enable`, the obsolete-type `#pragma`, which in
the mediator also disabled CS9113 for the link parameters some links did not read until OQ-65 was decided) last. No type declaration carries a `;`, and
nullable types render `T?`. The `[GeneratedCode]` attributes and the `#nullable disable warnings` islands of oblivious fits (OQ-58) are
unchanged. `GeneratedSyntaxTests` pins each layout rule.

Every handler-generator snapshot changed in whitespace only (token-for-token equal), and so did the host snapshots apart from the shapes
of decisions 7 and 11 (below). Runtime, allocation, IL-switch and jump-table tests pass unchanged. Generator time on a large host is
OQ-66 (decided at the end): 66 to 384 ms for the host generator, 35 to 102 ms for the handler generator; 109 ms and 48 ms once the
whitespace was built in (warm compiler server). Folded into the ADR (Incremental generation rules, Alternatives considered), the brief
(Engineering rules).

### Generic dispatch is a switch expression (2026-11-26)

Owner decision 7 of the second rework: generic `Send`, `Stream` and `Publish<TNotification>` dispatch with switch expressions,
`return requestType switch { _ when requestType == typeof(X) => ..., _ => throw __HandlerNotFound(requestType) };` (`Publish` ends with
`_ => default`), exact-type `when` guards and never type patterns, and above `DispatchThreshold`
`return __RequestIndex(requestType) switch { 0 => ..., _ => ... };`; the change must not regress. Implemented and measured: the switch
expressions keep the method-table compares and the jump table but lose the arms' tail calls, and they measured slower (OQ-67, open). So
the generated code uses the decision's sections in a switch statement with one `return` each until OQ-67 is decided:
`switch (requestType) { case var _ when requestType == typeof(X): return __Dispatch0(request, cancellationToken); ... }`, above the
threshold `switch (__RequestIndex(requestType)) { case 0: return ...; }`, then `throw __HandlerNotFound(requestType);` (`Publish`:
`return default;`). The value-type branch of `Publish` is
`switch (typeof(TNotification)) { case var _ when typeof(TNotification) == typeof(X): return ...; }` then `return default;` (a plain
`return default;` when no notification type is a struct). With no type to dispatch, the entry point throws or returns directly. The typed
overloads keep their single `if` (a two-way check, not a chain). `Hosts/GenericDispatch` reads both shapes, so the boundary tests are
unchanged, and the IL tests still find one `switch` opcode above the threshold and none at or below it. `DispatchBenchmarks` is written in
the switch-statement shape. The before and after numbers of the comparison benchmarks (linear and above the threshold; the new
`KeryxDispatchPadding` switch of `Keryx.Benchmarks.KeryxHost` compiles 32 more request, stream request and notification types) are in
OQ-67. Folded into the ADR (Generic entry points, Alternatives considered), the brief (Phase 3) and the README (Hosts, Benchmarks). Owner decision 16 later decided OQ-67 for the switch statements (OQ-67, at the end), and decision 14 replaced the
exact-type guards of `Send` and `Stream` with type patterns ("Requests are sealed", at the end).

### Links with primary constructors (2026-11-26)

Owner decision 11 of the second rework. Each link is one non-generic `readonly struct` per position, written
`LinkK(__PipelineN pipeline, TRequest request) : INext<TResponse>` (`notification` in a publish pipeline, `StreamLinkK` for streams), with
an expression-bodied `InvokeAsync`, a target-typed `new(pipeline, request)` at every behavior call and at the entry call (`TNext` stays an
explicit type argument), a one-line `<summary>` naming where `next` goes, and `global::` names without `using` aliases. Every pipeline
context that existed before stays (no pipeline with behaviors is without one, so "pipelines without a context drop the `pipeline`
parameter" applies to none), and every link takes both parameters. A parameter its `InvokeAsync` does not read (the context in the last
link of a pipeline whose handler's invoker is static; both in the last link of a notification type without handlers) is not captured, so
every link holds the fields it held before and the machine code is unchanged; the mediator's header suppresses the CS9113 such a parameter
raises (`#pragma warning disable CS0612, CS0618, CS9113`). Trimming link parameters and dropping contexts that hold nothing is OQ-65
(open). `NotificationGeneratorTests` and `NotificationBehaviorTests` cover a notification type with a behavior that injects nothing and no
handlers (snapshot, typed and generic publish). The Phase 4 gate prototype (`test/Keryx.Benchmarks/Prototype/PrototypePipeline.cs`) is
written the same way: `--prototype-disasm` gives Tier 1 code for `SendDepth1`, `SendDepth3` and `SendDepth8` byte for byte the same as
before (112, 144 and 224 bytes; 6, 12 and 27 inlinees; the only call the context's slow-path creation), and
`--filter '*PipelinePrototype*' --job short` allocates nothing at any depth, with depth 3 at 0.67x the nested calls. The allocation tests
pass unchanged. Rejected shapes (stage-generic links, a runtime-provided generic link, composed chain types, a single index link) are in
the ADR's Alternatives considered. Folded into the ADR (Generated pipeline shape, Streaming, Behavior methods, Injected parameters,
Alternatives considered), the brief (Phase 4) and CONTEXT.md (link). Owner decision 16 later decided OQ-65 (at the end): pipelines that
resolve nothing have no context, and each link takes only what it reads or passes on, so the CS9113 suppression is gone.

### `next` stays a struct link interface (2026-11-26)

Owner decision 4 of the second rework. `INext<TResponse>`, `INext` and `IStreamNext<TItem>` stay as they are: a behavior method takes
`next` as a method type parameter constrained `struct` and the kind's interface, and the generated links are structs that implement it.
Each closing of a behavior method over a link is its own specialization, so `next.InvokeAsync` is a direct call the JIT can inline, and
nothing is allocated for `next` (the Phase 4 gate, OQ-36, re-run with the primary-constructor links: 0 B at depths 1, 3 and 8, every link
and behavior method inlined). Typed next delegates (a `delegate ValueTask<TResponse> RequestNext<TResponse>(CancellationToken)` passed to
the behavior method instead of `TNext`, and their stream and notification counterparts) were considered and rejected: a delegate call is
an indirect call that the JIT does not inline, one per pipeline step, and each delegate bound to a pipeline context is a heap object
allocated per scope (per pipeline and position, or per call when it captures the request). Nothing in the code changes. Folded into the
ADR (Behavior kinds, Alternatives considered), the brief (Phase 1) and the README (Behaviors).

### OQ-67: Switch-expression dispatch loses the arms' tail calls (2026-11-26)

Owner decision 7 ("Generic dispatch is a switch expression", at the end) asks for switch expressions in generic `Send`, `Stream` and
`Publish<TNotification>` and says the change must not regress. C# lowers a switch expression to one result local that every arm stores
and a single return, and the JIT does not turn that back into tail calls. Measured on the comparison host (`Keryx.Benchmarks.KeryxHost`)
with every pipeline context kept (OQ-65's interim), so the dispatch shape is the only difference: BenchmarkDotNet 0.15.8 default job,
net10.0, Apple M4 Max, macOS 27.2, 2026-11-26; "before" is the text emitters' `if` chains, each row from two interleaved runs of the three
builds (before, switch expressions, switch statements).

- **JIT code** (`DOTNET_TieredCompilation=0`, `DOTNET_JitDisasm`, `Keryx.Benchmarks --verify`): with switch expressions the method-table
  compares (ten `cmp` in the linear `Send<int>`) and the jump table survive, but the linear `Send<int>` goes from 10 tail calls (`br`) to
  none, the above-threshold one from 43 to 1, and `Publish<__Canon>` from 2 to 0 (35 to 1 above the threshold); each zeroes a `ValueTask`
  slot in its prolog (the effect OQ-15 measured with one local per arm). With switch statements of the same sections (one `return` each)
  the code of all four generic entry points, linear and above the threshold, is instruction for instruction the code of the `if` chains.
- **Linear** (10 request types): `Publish` generic 2.80/2.81 ns (1 handler) and 3.07/3.04 ns (5 handlers) before, 3.16/3.10 and
  3.34/3.32 ns with switch expressions (+0.3 ns), 2.89/2.79 and 3.09/3.15 ns with switch statements. `Send` sync generic: before
  2.99 to 3.48 ns, switch expressions 3.14 to 4.21 ns (one run of depths 0 and 1 +0.6 to 1.0 ns, the other within noise), switch
  statements 2.98 to 3.54 ns. `DispatchBenchmarks` (hand-written, one full run each): the switch-expression chain 4 to 9% slower than the
  `if` chain at the middle request from 16 types up (32 types: 2.94 to 3.19 ns), the switch statement 2 to 3% (3.02 ns).
- **Above the threshold** (42 request types, `KeryxDispatchPadding=true`): `Send` sync generic before 6.25 to 6.70 ns, switch expressions
  6.38 to 8.23 ns, switch statements 6.36 to 6.83 ns; `Publish` generic noisy in every build (6.10 to 7.02 ns).
- `Stream` changed by neither shape beyond noise (it was never a tail call: the arm's result is cast), and allocates the same (120 B at
  depth 0, 680 B at depth 3).
- The yielding `Send` rows (`SendYieldDepth*`, `SendUnitYield*`, about 1 µs) are bimodal from run to run whatever the build: in the
  interleaved runs above the threshold, before measured 881 ns to 1.39 µs, switch expressions 905 ns to 1.42 µs and switch statements 900 ns
  to 1.56 µs, and within one run two depths of the same build differ by 400 ns. Their spread is about 0.4 µs; they show no regression of the
  dispatch either way.

- **Interim:** switch statements, `switch (requestType) { case var _ when requestType == typeof(X): return __Dispatch0(...); ... }` and
  `switch (__RequestIndex(requestType)) { case 0: return ...; }`, then `throw __HandlerNotFound(requestType);` (`return default;` in
  `Publish`; the value-type branch `switch (typeof(TNotification)) { case var _ when typeof(TNotification) == typeof(X): return ...; }`).
  They keep the exact-type guards, the compares, the IL `switch` opcode above the threshold and the arms' tail calls, and do not regress.
- **Proposal:** keep the switch statements. Alternative: the switch expressions as decided, at up to about 0.3 ns per generic `Publish`
  and an occasional 0.3 to 1.8 ns per generic `Send` with a synchronous handler, and nothing through the typed overloads. Needs a decision.
- **Decision:** switch statements (owner decision 16, 2026-11-26), superseding decision 7's switch expressions. With "Requests are
  sealed" (below) the linear sections of generic `Send` and `Stream` are type patterns, `switch (request) { case global::Sample.Ping r:
  return __Dispatch0<TResponse>(r, cancellationToken); ... default: throw __HandlerNotFound(request.GetType()); }`; above the threshold
  `var requestType = request.GetType(); switch (__RequestIndex(requestType)) { case 0: return ...; ... default: throw
  __HandlerNotFound(requestType); }`; `Publish<TNotification>` keeps exact-type guards and ends `default: return default;` (both its
  branches). The tail calls are kept (JIT code below, under "Requests are sealed"). Folded into the ADR (status, Generic entry points,
  Alternatives considered), the brief (Phase 3) and the README (Hosts).

### Requests are sealed (2026-11-26)

Owner decision 14 of the second rework. Request and stream request types (types implementing `IRequest`, `IRequest<T>` or
`IStreamRequest<T>`) are sealed or part of a closed hierarchy; notifications and interfaces deriving the message interfaces are not
affected.

- A request or stream request class or record that is neither `sealed` nor abstract is the new error **KRX024** ("Request type 'Get' is
  not sealed; make it sealed, or abstract (or closed) if it is the base of other request types"; "Stream request type" for a stream
  request), reported by `MessageTypeAnalyzer` on the type, in libraries and hosts. KRX024 is the next free ID in the per-assembly range
  (KRX010, the draft's "request is not sealed", stays retired; KRX020 too). Structs are always sealed. The code fix _Make sealed_
  (`SealRequestCodeFixProvider`, equivalence key `Keryx.MakeSealed`) adds `sealed` to the declaration the diagnostic is on, after its
  accessibility and `new` modifiers, keeping `partial` and the rest (one part of a partial type is enough). It is not offered when the
  type declares a `virtual` or `protected` (`protected internal`, `private protected`) member that does not override one, including a
  record's own `PrintMembers` or copy constructor: sealing would not compile (CS0549, CS8879) or would warn (CS0628); a second code-fix
  snapshot covers those shapes and an `override` that still gets the fix.
- Abstract bases (`abstract record Command : IRequest<Unit>`, `abstract record Query<T> : IRequest<T>`) and C# 15 closed types are
  allowed as request bases. The compiler makes a closed type abstract, in source and in metadata, so every rule treats it as an abstract
  base. The analyzers build against Roslyn 5.0, so `MessageType.IsClosed` reads the `closed` modifier's token text on the declaring
  syntax and, for a metadata type, looks for `IsClosedTypeAttribute`; Roslyn 5.12 does not return that attribute from `GetAttributes`,
  so a referenced closed base is named as abstract (OQ-69, decided at the end: accepted).
- A handler of an abstract or closed request base reuses **KRX003** ("Handler 'H.Handle(Shape)' must take a sealed request type, not the
  closed type 'Shape'; each sealed request type has its own handler"; "the abstract type", "the interface" for the other shapes); each
  sealed case has its own handler (KRX001).
- Dispatch: generic `Send` and `Stream` use type-pattern switch statements (OQ-67 above); each arm `__Dispatch{n}<TResponse>` takes the
  request as its exact type (called with an explicit `<TResponse>`, which a parameter of the concrete type cannot infer), and above the
  threshold the section reinterprets it with `Unsafe.As` (or unboxes a struct) at the call. Typed overloads of sealed requests have no
  runtime type check. `Publish<TNotification>` keeps exact-type guards, because notification types are not sealed: a type pattern would
  send a derived notification the host does not know to its base type's pipeline. A request type that is not sealed reaches a host only
  with KRX024 suppressed; it is never composed, and a referenced one is the host error KRX038 (OQ-68, at the end). Review follow-up: a
  struct request's section has no pattern variable (`case global::S:`), and its arm takes `IRequest<TResponse>` and unboxes inside, as
  before this decision; with the pattern variable the struct was unboxed into a local of `Send`, which a 32-byte struct with references
  made the JIT zero (64 bytes) in the prolog of every generic `Send` and copy for its arm, which then was no tail call (a probe host with
  `readonly record struct Big(string A, string B, string C, long D)` and five class requests: 4 of 5 tail calls; with the fix 6 of 6, a
  0x20 frame and no zeroing, `DOTNET_TieredCompilation=0`, net10.0 arm64). A struct stream request's section likewise has no designation
  and is unboxed as the arm's argument. The comparison host has no struct request, and its generic `Send`, `Stream` and `Publish` code is
  instruction for instruction unchanged (10 / 43 / 2 / 35 tail calls).
- Tests: KRX024 positive (class, record, `IRequest`, stream request, a non-sealed case of an abstract base, a partial type, a nested type,
  in a host) and negative (sealed, structs, abstract bases with sealed cases, a sealed partial type, interfaces, notifications);
  closed bases with C# preview (sealed cases, a closed base of a closed base, a case that is not sealed); KRX003 for an abstract, generic
  abstract, closed and interface request base, for an abstract and a closed stream request base, and for a closed base from a referenced
  assembly; the code-fix snapshots; host runtime tests
  for the sealed cases of an abstract base (typed and generic, requests and streams) and of a closed base declared in the host or a
  referenced library; the KRX024-suppressed tests of OQ-68; `GenericDispatch` counts type-pattern sections as type tests. On .NET 10 a
  compilation with a closed type needs `IsClosedTypeAttribute` defined (CS0656); the tests add it there (`TestSources.ClosedTypeAttribute`).
  Updated fixtures that used requests that were not sealed: the host snapshot's `Animal`, `StreamGeneratorTests`' `Shapes` (now an
  abstract base with a sealed `Circles`), `HostRuntimeTests`' `Animal`/`Dog` (an abstract base with `Dog` and `Cat`),
  `StreamRuntimeTests`' `Shape`/`Square` (with `Circle`), `HostAllocationTests`' `Base` (with `Case`), the empty host's `Split`, and
  `JumpTableDispatchTests` (request and stream messages sealed; the derived-type test is for notifications only, OQ-68).
- Snapshots: every host snapshot with requests or streams changed only in the generic `Send`/`Stream` dispatch, the arms' signatures and
  calls, the dropped typed-overload checks of the two fixtures above, the `default:` sections, and `Publish`'s `return default;` moving
  into `default:`; `MessageTypeAnalyzerTests.Reports_Every_Rule_With_Its_Message` gained the two KRX024 messages; the code-fix snapshot is
  new. The jump-table snapshots of decision 15 (committed in 2e8e4e1 on the earlier output) show the change as a diff.
- Measured (comparison host `Keryx.Benchmarks.KeryxHost`, BenchmarkDotNet 0.15.8 default job, net10.0, Apple M4 Max, macOS 27.2,
  2026-11-26; the machine carried other load during the full runs, so their rows are noisy and two interleaved reruns decide):
  JIT code (`DOTNET_TieredCompilation=0`, `DOTNET_JitDisasm`, `--verify`): tail calls 10 / 43 / 2 / 35 for linear `Send<int>`,
  above-threshold `Send<int>`, linear `Publish<__Canon>` and above-threshold `Publish<__Canon>`, the same as before; the linear
  `Send<int>` loads the request's method table once and compares it with each sealed type's (no cast helper call), 512 bytes instead
  of 784; the above-threshold `Send` and both `Publish` are instruction for instruction the same as before. Interleaved reruns (before,
  sealed, before, sealed): linear `Send` sync generic 2.96 to 3.54 ns before, 2.53 to 2.85 ns sealed (0.4 to 0.7 ns faster at every
  depth); linear `Publish` generic 2.85 to 3.27 and 2.98 to 3.08 ns before, 2.75 to 2.77 and 2.98 to 3.06 ns sealed; above the threshold
  `Send` 6.20 to 7.08 ns before and 6.25 to 6.98 ns sealed, `Publish` 6.08 to 6.72 and 6.23 to 6.72 ns, within noise (the code is the
  same). One row is slower beyond noise: `StreamDepth0` through generic `Stream` (100 items, no stream behaviors) measured 691, 717, 713,
  693 and 668 ns in five runs against 656, 657, 659, 661 and 649 ns before (+20 to +60 ns, 3 to 9%), while its typed row and
  `StreamDepth3` (generic and typed) did not move. The generic `Stream<int>` code got shorter (352 bytes instead of 356: the type pattern
  reads the method table instead of calling `GetType()`), the benchmark method's Tier 1 code is the same, and a `--job short` run of
  both builds measured 662 and 656 ns, so the cause is not the dispatch instructions; code placement in the rebuilt host assembly is the
  likely suspect, not verified. Allocation is unchanged (0 B for every synchronous row, 120 B and 680 B for the streams).

Folded into the ADR (status; Requests and notifications; Handler rules; Diagnostics and code fixes: KRX003, KRX010, KRX024 and the KRX024
code fix; Mediator; Generic entry points; Alternatives considered; Consequences), the brief (Phases 2, 3 and 6), CONTEXT.md (request,
stream request, request base) and the README (Requests and handlers, Hosts, Diagnostics).

### OQ-68: A request type that is not sealed, when KRX024 is suppressed (2026-11-26)

Owner decision 14 ("Requests are sealed", at the end) makes every non-abstract request and stream request type sealed (KRX024, an error),
and generic `Send` and `Stream` test each request type with a type pattern, which a derived type also matches. KRX024 is an analyzer
diagnostic, so a project can still lower its severity (`dotnet_diagnostic.KRX024.severity = none`), and a host can reference a library
built that way. The decision does not say what the host generates for such a type: a bare type pattern would send a derived request
statically unknown to the host (or one with a handler of its own placed after it) to the base type's handler, which breaks exact-type
dispatch silently.

- **Interim:** the host keeps exact-type dispatch for a request or stream request type that is not sealed (its model already carries
  whether the type is sealed): its generic section is `case global::X r when r.GetType() == typeof(global::X):` (above the threshold the
  index lookup is by exact type anyway), and its typed overload keeps the runtime type check of OQ-31 (`if (request.GetType() !=
  typeof(X)) return Send<T>((IRequest<T>)request, cancellationToken);`). Sealed types, the only ones a project without the suppression
  has, get the bare type pattern and no check. Covered by `HostRuntimeTests.A_Request_That_Is_Not_Sealed_Keeps_Exact_Type_Dispatch_When_KRX024_Is_Suppressed`
  and the request and stream rows of `JumpTableDispatchTests.A_Derived_Type_Is_Not_Dispatched_To_Its_Base_Types_Handler_Above_The_Threshold`.
- **Proposal:** keep the interim: it costs nothing for sealed types and keeps the semantics when the rule is bypassed. Alternatives: make
  KRX024 not configurable in effect by having the host report an error for a referenced request type that is not sealed (a new host
  diagnostic), or generate the bare type pattern and document that suppressing KRX024 changes dispatch. Needs a decision.
- **Decision:** the host reports an error (owner decision 18, 2026-11-26), so turning KRX024 off in a library cannot reach dispatch. The
  new host diagnostic **KRX038** (Error, the next free ID in the host range): "Request type 'Get' from assembly 'Open' is not sealed, so
  this host does not dispatch it; make it sealed in 'Open' (KRX024)" ("Stream request type" for a stream request), reported by
  `HostGenerator` without a location (like KRX030, its severity is set for the whole host) for each referenced request or stream request
  type it would compose that is neither sealed nor a struct. The host's own types are KRX024 in the host and are not reported again. Such
  a type is not composed: no dispatch section and no typed overload, so sending it throws `KeryxHandlerNotFoundException`, and its request
  counts as handled (no KRX030 on top). The same applies to the host's own type that is not sealed when KRX024 is suppressed in the host.
  So the generated code keeps only bare type patterns: the interim's guarded sections and the typed overloads' runtime type check are
  removed, and no generated path depends on a request type that is not sealed (`HostHandlerModel.MessageIsSealed` is gone). Abstract
  and closed bases (never composed, KRX003 for a handler) and notifications are not affected. Tests: `CrossAssemblyTests.KRX038_For_A_Referenced_Request_Type_That_Is_Not_Sealed`
  (a library built with `MessageTypeAnalyzer` and KRX024 = none; KRX038 for its request and stream request types, not for its sealed
  type, the sealed cases of its abstract and closed bases, its notification type or the host's own type that is not sealed; none
  composed); `HostRuntimeTests.A_Request_Type_That_Is_Not_Sealed_Is_Not_Dispatched` (KRX038 turned off too: not-found for the referenced
  request and stream request and the host's own type, the sealed siblings dispatch) replaces
  `A_Request_That_Is_Not_Sealed_Keeps_Exact_Type_Dispatch_When_KRX024_Is_Suppressed`; `JumpTableDispatchTests.A_Request_Type_That_Is_Not_Sealed_Is_Not_Dispatched_Above_The_Threshold`
  (request and stream) replaces the request and stream rows of the derived-type test, which keeps its notification row as
  `A_Derived_Notification_Is_Not_Dispatched_To_Its_Base_Types_Handler_Above_The_Threshold`. No snapshot showed the guarded sections, so
  none changed for this. Folded into the ADR (status; Requests and notifications; Diagnostics and code fixes: KRX038; HostGenerator's
  host rules; Mediator; Generic entry points), `AnalyzerReleases.Unshipped.md`, the README (Requests and handlers, Diagnostics) and the
  brief (Phases 3 and 7).

### OQ-65: Which pipelines have no context, and which link parameters are dropped (2026-11-26)

Owner decision 11 ("Links with primary constructors", at the end) sets every link's signature as
`LinkK(__PipelineN pipeline, TRequest request)` (`notification` in a publish pipeline), says "pipelines without a context drop the
`pipeline` parameter", and says the machine code must stay identical. Before the decision every pipeline with behaviors had a context,
created once per scope, even when it held nothing (a static invoker and no injected services: "nothing but its links"; or a notification
type with behaviors but no handlers whose behaviors inject nothing), so no pipeline with links was without one. Two things are not decided:
whether those pipelines should lose their context, and whether a link should drop a parameter its `InvokeAsync` never reads (with primary
constructors, such a parameter is warning CS9113, an error under warnings-as-errors in the user's project).

- **Interim:** every pipeline context that existed before stays, and every link takes `(pipeline, request)` (`(pipeline, notification)` in a
  publish pipeline). A primary constructor parameter that `InvokeAsync` does not read is not captured, so each link holds exactly the fields
  it held before (the context only where it reads or passes it on; nothing in the last link of a notification type without handlers), and
  the field layout and machine code are unchanged. The mediator's header pragma is `#pragma warning disable CS0612, CS0618, CS9113`.
  Checked: all 117 links of the host snapshots hold the same fields as before the rework.
- **Proposal:** take only what a link reads or passes on (the last link of a pipeline whose handler's invoker is static takes the request
  alone, the last link of a publish pipeline without handlers takes nothing, `new()`), which removes the CS9113 suppression; and give no
  context to a pipeline with nothing to resolve (a request or stream pipeline whose handler's invoker is static and whose behaviors inject
  nothing, or a publish pipeline without handlers whose behaviors inject nothing): no `__pipelineN` field, no `__CreatePipelineN`, the entry
  calls the outermost behavior method directly, and the links are nested in a `private static class __PipelineN`. That changes machine
  code: measured with it (2026-11-26, the comparison host, whose pipelines are all of that kind), `SendSyncDepth0` generic went from 3.41 to
  3.01 ns and `StreamDepth3` allocated 648 B instead of 680 B (smaller links captured by the stream behaviors' iterators). Alternative: keep
  the interim. Needs a decision.
- **Decision:** adopt the proposal (owner decision 16, 2026-11-26: "keep it"): pipelines that resolve nothing get no context, their links
  are in a private static class and take only the message, and every link takes only the parameters it reads or passes on. Implemented in
  `HostEmitter` for requests, streams and notifications. A request or stream pipeline has a context when its handler's invoker is not
  static or its behaviors inject a service; a publish pipeline when it has handlers or its behaviors inject a service. Without one there
  is no `__pipelineN` field and no `__CreatePipelineN`, the entry calls the outermost behavior method directly (no `Volatile.Read`), and
  the links sit in `private static class __PipelineN` (`__StreamPipelineN`, `__NotificationN`). Each link's parameters are computed from
  the end of the pipeline backwards: the end reads the request and, when the handler is resolved into the context, the context (a publish
  end reads both when there are handlers, nothing otherwise); a call of a behavior method needs the message, the context when it injects a
  service, and whatever the link it constructs takes. So a link is `(pipeline, request)`, `(request)` or, as the last link of a publish
  pipeline without handlers, has no parameter list (`new()`); the entry declares `var pipeline = ...` only when its call needs it. No link
  has an unread parameter, so `GeneratedSyntax.MediatorPragma` is removed and the mediator's header is the obsolete-type pragma alone
  (`#pragma warning disable CS0612, CS0618`). A publish pipeline with handlers that resolves nothing (static invokers, nothing injected)
  keeps its context, because the publish strategy is an instance method of it and the proposal did not list it: OQ-70 (then open;
  decided 2026-11-27, at the end).
  Snapshots: every host snapshot's header loses CS9113 (35 files); the pipelines without a context (`AnnotatedResponseTests`, the
  `Unattended` notification of `NotificationGeneratorTests.Should_Generate_Publish_Pipelines`) become static link classes, and the last
  links of static handlers lose `pipeline` (`PipelineGeneratorTests.Should_Generate_Pipelines_For_Static_Handlers_Struct_Requests_And_IRequest`,
  the `SharedServiceTests`, `StreamGeneratorTests`); new `PipelineGeneratorTests.Should_Give_No_Context_To_A_Pipeline_That_Resolves_Nothing`
  covers every shape and asserts the host compiles without warnings and without a CS9113 suppression. `NotificationAllocationTests` adds
  a publish without a context (typed and generic, 0 B); the request (`Echo`) and stream allocation tests already covered such pipelines.
  Measured (BenchmarkDotNet 0.15.8 default job, net10.0, Apple M4 Max, macOS 27.2, 2026-11-27; the comparison host, whose request and
  stream pipelines all resolve nothing): `StreamDepth3` allocates 648 B instead of 680 B (typed and generic, every run); generic
  `SendSyncDepth0` 2.44 ns in both interleaved runs against 2.47 and 2.95 ns at HEAD (the full run against the earlier "Requests are
  sealed" run, 3.77 to 2.46 ns, is mostly that run's noise); typed `SendSyncDepth8` 0.45 and 0.47 ns against 0.61 and 0.49 ns; every
  other Keryx row within noise, 0 B wherever it was 0 B. Generic JIT code (`DOTNET_TieredCompilation=0`): `Send<int>` keeps its 10 (linear)
  and 43 (above the threshold) tail calls and `Publish<__Canon>` its 2 and 35; the inlined stream pipelines no longer read a context, so
  `Stream<int>` shrinks from 352 to 308 bytes (1260 to 1208 above the threshold); `Publish<__Canon>` above the threshold shrinks from 2884
  to 2856 bytes because the mediator's remaining fields moved within reach of an immediate offset. The Phase 4 gate prototype holds a
  handler and services, so every link reads or passes the context on and its shape is unchanged: `--prototype-disasm` gives the same Tier
  1 code as before (112, 144 and 224 bytes; 6, 12 and 27 inlinees). Folded into the ADR (Generated pipeline shape, Streaming, Mediator,
  Incremental generation rules, Alternatives considered), the brief (Engineering rules, Phase 4), CONTEXT.md (link, pipeline context)
  and the README (Hosts, Benchmarks).

### OQ-66: Generator time of the SyntaxFactory emitters on large hosts (2026-11-26)

Owner decision 5 ("Generated code is built with SyntaxFactory", at the end) prescribes one `NormalizeWhitespace` per compilation unit. On a
host of 300 requests, each with five behaviors (two of them injecting a service), plus 30 stream requests and 30 notifications, the host
generator's time in a Release build (`ReportAnalyzer`, median of ten warm compiler-server builds) went from 66 ms with the text emitters to
384 ms, and the handler generator's (330 handler files) from 35 ms to 102 ms. Skipping `GeneratedSyntax.Render`'s layout pass changed
nothing measurable (368 ms), nor did caching parsed type names (402 ms): the time is `NormalizeWhitespace` over the one large
`KeryxMediator` compilation unit (re-measured after the generated shape returned to switch statements and every pipeline context: 366 ms and
101 ms). The source output runs only when the composition model changes (an edit that changes no handler, behavior or notification leaves it
cached), so the cost is paid on a full build and on edits to the pipelines.

- **Interim:** as decided: one `NormalizeWhitespace` per compilation unit.
- **Proposal:** accept the cost. Alternatives, if it matters for very large hosts: normalize each top-level member of the mediator on its
  own and assemble the unit (bounded work per member, against the decision's one call per unit), or build the syntax with its trivia and
  skip normalization (Dovetail's pattern without `NormalizeWhitespace`). Needs a decision.
- **Decision:** build the syntax with its whitespace and skip normalization (owner decision 16, 2026-11-26): no `NormalizeWhitespace`
  and no layout fix-up pass, with generator time back near the 66 ms / 35 ms baseline as the target and the snapshots unchanged.
  `GeneratedSyntax.Render` now writes the header and the tree as built. Within a line, every helper creates its tokens with the spaces
  they need (`Modifiers`, `Param`, `Assign`, `Return`, `Throw`, the binary operators, `Conditional`, `Is`, `New`, `NewArray`,
  `StaticLambda`, `Named`; the emitters' remaining direct `SyntaxFactory` statements and operators moved to helpers). Lines are laid out
  by the containers from a depth: `WithBody` for a type (members one level deeper, a blank line between two members unless both are
  fields without attributes, documentation lines and attribute lists at the member's depth), `Body` for a block (a blank line after a
  statement that ends with a block; the nullable island of an oblivious fit, OQ-58), `Switch`, `If`, `Try`/`Catch`, `ForEach`,
  `Expression` (the break after `=>`), `Where`, `Constructor` (one parameter per line from two), `Namespace` and `CompilationUnitOf`; a
  container gives each line it starts a line feed and indentation as the leading trivia of its first token, set through the typed `With`
  methods of the nodes the helpers build, never by rewriting a tree. The emitters pass each construct's depth (`KeryxMediator`'s members at
  2, a pipeline context's at 3, a link's `InvokeAsync` at 4; a handler's from its namespace and containing types). The link body written
  with nullable warnings disabled keeps the layout the fix-up pass gave it, a blank line after `=>` and the body at the member's depth after
  `#nullable disable warnings` (`NullableObliviousExpression`), so that its bytes do not change either. The switch-expression helpers
  (`SwitchOn` and its arms), unused since OQ-67, are removed. Without normalization, the time left was mostly the parser: the emitters
  parse type names from the models' strings (`TypeName`, `Qualified`), 28,606 times for the large host; each text is now parsed once per
  file (a per-thread cache that `Render` empties), and the constant attribute lists are built once.
  Output: every Verify snapshot is unchanged byte for byte, and no snapshot was re-accepted. While the change was made, a temporary check
  (not committed) rendered every generated file both ways from the same tree, normalized with the old layout pass and as built, and failed
  on any difference: none in the 7,040 files the test suite generates, the 393 of the large host or the 39 of the solution's own builds;
  the large host's generated sources also equal the baseline's (`diff -r`). Byte for byte for every snapshot is not byte for byte for
  every input: a review built hosts with shapes no snapshot covers and found two differences, both improvements that compile to the same
  thing. (a) Normalization wrote a multi-dimensional rank with a space, `ValueTask<int[, ]>` for a handler returning `int[,]` or
  `int[][,]` (in the handler's `InvokeAsync`, the typed `Send`, `Unsafe.As`, `__SendN`, the behavior call's type arguments and the link's
  `INext<...>`); the type name is now written as parsed, `int[,]`. (b) Normalization wrote an unbound generic `typeof` in a service key,
  `[FromKeyedServices(typeof(Dictionary<,>))]`, as `typeof(global::System.Collections.Generic.Dictionary<, >)` (in the handler
  constructor's attribute and in `AddKeryx`'s `GetRequiredKeyedService`); it is now `Dictionary<,>`. Every other shape tried was
  byte-identical (keyword namespaces and identifiers, `record struct` and `readonly record struct` nesting, 13-deep nesting, the global
  namespace, oblivious fits, struct notifications, keyed and default-valued services, `string?[]` and `int?[]?`), and so was the large host.
  `GeneratedSyntaxTests` are rewritten against the helpers (20 cases): the spacing of nullable types and arrays of them (`string?[]`,
  `int?[]?`), multi-dimensional ranks and unbound generic service keys as written (`int[,]`, `int[][,]`, `Dictionary<,>`), switch sections (type patterns, `when` guards,
  constants, `default`), the blank line after `if`/`else if`, `try`/`catch` (with a comment in an empty block) and `foreach`, blank lines
  between members but not plain fields, the break after `=>`, constraint clauses, constructor parameters one per line, documentation and
  attribute lines, the nullable islands, the assembly attribute and the header.
  Measured on the large host above (`ReportAnalyzer`, Release, median of ten builds; Apple M4 Max, macOS 27.2, .NET SDK 11.0.100,
  2026-11-27; `time_gen.sh` with `gen_bighost.py`, kept with the results in the session scratchpad under `followup-trivia/`). Step 5's
  method (one warm-up build, then runs 2 to 11): host generator 384 to 207 ms, handler generator 102 to 78 ms. The "after" runs were still
  getting faster (287 ms at run 2, 107 ms at run 11) while the compiler server JIT-compiled the new analyzer, so the same was measured after
  ten more warm-up builds: host 372 to 109 ms, handler 93 to 48 ms. In process (the same generators on the same host, run 40 times, median
  of the last 20), the host generator spends 50 ms in `HostEmitter.Mediator` (13 ms of it writing the text) instead of 350 to 420 ms, and
  about 60 ms outside the emitters, the same before and after (handler models, composition, the reference scan, the generated source added
  to the compilation). So the target of about 66 ms and 35 ms is not reached: OQ-71 (then open). Folded into the ADR (status, Incremental
  generation rules, Alternatives considered), the brief (Engineering rules) and the README (Hosts).
- **Superseded** (2026-11-27): owner decision 21 (OQ-71, at the end) replaced the `SyntaxFactory` emitters, and with them this
  implementation, by text emitters that write the same bytes; the measurements above stay as the record of why.

### OQ-69: A closed request base from a referenced assembly (2026-11-27)

Owner decision 14 ("Requests are sealed", at the end) says to detect closed types without new Roslyn APIs: the `closed` modifier's text on
the declaring syntax for a type in source, and `IsClosedTypeAttribute` in metadata for a referenced type. Checked with Roslyn 5.12 (the
tests' compiler; the .NET 11 SDK's compiler was not checked): `GetAttributes()` of a metadata type does not return `IsClosedTypeAttribute`, as it does not
return the compiler's other marker attributes, so a closed type from a referenced assembly cannot be told from an abstract one through
the Roslyn 5.0 API. The compiler makes a closed type abstract (`IsAbstract` is `true` in source and in metadata), so every rule (not a
request, no handler, KRX003 for a handler that takes it, no KRX024) already treats it as a request base; only KRX003's wording ("the
closed type" or "the abstract type") depends on telling them apart. Also observed: a closed type in a compilation against .NET 10 reference
assemblies needs `System.Runtime.CompilerServices.IsClosedTypeAttribute` defined (CS0656 otherwise); the tests add it on .NET 10.

- **Interim:** `MessageType.IsClosed` reads the modifier from syntax and, for a metadata type, looks for the attribute anyway (so it works
  with a compiler that returns it); today a referenced closed base is treated, and named in KRX003, as abstract.
  `HandlerAnalyzerTests.KRX003_Handler_Of_A_Closed_Request_Base_From_A_Referenced_Assembly` pins that.
- **Proposal:** accept: the behavior is right and only a message differs. Alternatives: read Roslyn's own closed-type API through
  reflection when the running compiler has it, or raise the analyzers' Roslyn floor to a version that exposes it. Needs a decision.
- **Decision:** accept (owner decision 19, 2026-11-27): a closed request base from a referenced assembly is treated, and named in KRX003,
  as abstract. The interim stays as the implementation: `MessageType.IsClosed` reads the `closed` modifier from syntax and, for a metadata
  type, still looks for `IsClosedTypeAttribute`, so a compiler that returns it gets the closed wording. No code changed. Folded into the
  ADR (Requests are sealed) and the brief (Phase 2); the README's KRX003 row already names abstract and closed bases alike.

### OQ-71: Generator time after OQ-66 (2026-11-27)

Owner decision 16 decided OQ-66: build the syntax with its whitespace, with generator time "back near the 66 ms / 35 ms baseline" on the
large host (300 requests with five behaviors each, 30 stream requests, 30 notifications) as the target. With the whitespace built in, no
normalization and each type name parsed once per file, the output is byte for byte what it was for every snapshot (two shapes no snapshot covers now read `int[,]` and `Dictionary<,>`
where normalization wrote `int[, ]` and `Dictionary<, >`; OQ-66) and the generators measured 109 ms (host)
and 48 ms (handler) once the compiler server had JIT-compiled the analyzer, against 372 ms and 93 ms before (OQ-66, at the end). In
process, about 60 ms of the host generator is outside the emitters (handler models, composition, the reference scan, adding the 29,000-line
mediator to the compilation) and unchanged by OQ-66; building the mediator's tree takes about 37 ms and writing it 13 ms. The 66 ms
baseline was measured with the text emitters at an earlier commit, so how much of the difference is `SyntaxFactory` itself (one node and
its red wrapper per construct, where the text emitters appended strings) and how much is code added since is not separated.

- **Interim:** as implemented: the whitespace built in, type names parsed once per file, constant attribute lists built once.
- **Proposal:** accept the time: the emitters are now under half of the host generator's time, the source output runs only when the
  composition changes, and a host of this size is far above the samples. Alternatives: build repeated subtrees once per file (the
  parameter lists and link shapes every pipeline repeats) for perhaps a further 10 to 20 ms, or measure the text emitters' commit again on
  this machine to separate the costs before deciding. Needs a decision.
- **Decision:** text emitters everywhere (owner decision 21, 2026-11-27, "Use text-based emitters everywhere"). It supersedes owner
  decision 5 ("Generated code is built with SyntaxFactory", above) and the implementation of OQ-66's decision (syntax built with explicit
  trivia, above); both entries keep their history with a note. Every generator writes its source as text through `CodeWriter`
  (`src/Keryx.Analyzers/CodeWriter.cs`), the indented writer removed in 1fddbdd, recovered and extended: it writes the header, lines at
  the current depth (four spaces, `\n`), `{`/`}` blocks, `///` documentation lines, directives at column 0, a blank line between members
  unless both are fields without attributes (`Member`), a blank line after a statement that ends with a block when another follows
  (`CloseStatement`), the break after `=>` (`Arrow`, and `NullableObliviousArrow` for the OQ-58 island), a constructor's parameters one
  per line from two (`Parameters`), and switch sections (`Switch`, `Section`). The emitters (`HandlerEmitter`, `HostEmitter`,
  `HostEmitter.Streams`, `HostEmitter.Notifications`) build each expression as a string from the models' strings, which are written as
  they are (no parsing). `GeneratedSyntax` and its `SyntaxFactory` helpers are removed; `GeneratedSyntaxTests` became `CodeWriterTests`
  (the header and pragma, the manifest, switch sections, the blank-line rules, the break after `=>`, constructor parameters, documentation
  and attribute lines, a nested type without `;`, the nullable islands, and, through a generated host, `string?[]`, `int?[]?`, `int[,]`,
  `int[][,]`, the `where` line of generic `Publish`, a `Dictionary<,>` service key, escaped string and char keys and an `@`-escaped
  parameter). Code fixes keep editing Roslyn syntax; that is not emission.
  Output: no Verify snapshot changed and none was re-accepted. A temporary check (not committed) wrote every source the generators
  produced during the whole test suite, on net10.0 and net11.0, at HEAD and with the text emitters, and compared them: 734 distinct
  sources (6,056 files at HEAD), identical byte for byte, including three hosts added for the check only (keywords as the root namespace,
  namespaces, types, records, parameters and handler classes; `string?[]`, `int?[]?`, `int[,]`, `int[][,]`, nested generics and tuples
  as responses and items; `typeof(Dictionary<,>)`, `typeof(List<>)` and `typeof(int?)` service keys; string and char keys with quotes,
  backslashes, control characters and U+2028; enum and `long` keys; `NaN`, infinity, `decimal`, `long.MinValue` and `'\0'` defaults; struct
  requests and notifications, boxed and parallel handlers; 34 of each kind, above the jump-table threshold). The large host below (393
  files) and the solution's own builds (the samples and the benchmark host, 168 files) generate the same bytes too.
  Measured on the large host (300 requests with five behaviors each, 30 stream requests, 30 notifications; `ReportAnalyzer`, Release,
  median of runs 2 to 11 of `time_gen.sh` with `gen_bighost.py`; Apple M4 Max, macOS 27.2, .NET SDK 11.0.100, 2026-11-27; results in the
  session scratchpad under `text-before/` and `text-after/`, not kept in the repository), with ten extra warm-up builds so the compiler
  server has JIT-compiled the analyzer: host generator 97 ms with `SyntaxFactory` and explicit trivia (HEAD), 58 ms with the text
  emitters of eca51b5 (the commit before 1fddbdd, re-measured on this machine to compare like with like), 51 ms with the new text
  emitters; handler generator 46, 33 and 29 ms. With step 5's method (one warm-up build): 150, 57 and 78 ms, and 54, 32 and 40 ms; the
  new emitters were still getting faster during those runs (278 ms at run 2, 52 ms at run 11) while the server JIT-compiled them. So the
  target of the 66 ms / 35 ms baseline is met. Folded into the ADR (status, Incremental generation rules, Alternatives considered), the
  brief (Summary, Engineering rules), the README (Hosts) and whats-left.md.

### OQ-70: A publish pipeline whose handlers resolve nothing (2026-11-27)

Owner decision 16 decided OQ-65 by adopting its proposal: a pipeline that resolves nothing gets no context. The proposal named the
pipelines that have nothing to resolve as "a request or stream pipeline whose handler's invoker is static and whose behaviors inject
nothing, or a publish pipeline without handlers whose behaviors inject nothing", and that is what was measured. A publish pipeline whose
handlers all have static invokers and whose behaviors inject nothing (with or without behaviors) also resolves nothing, but it was not in
that list: its context holds no field, only the publish strategy (`RunHandlers`, and for the sequential strategy `RunHandlersAsync`), which
is an instance method of the context. Giving it no context means making the strategy static in a static class of the same name, which
changes the publish code (every `PublishTo` comparison benchmark is such a pipeline) and was neither proposed nor measured.

- **Interim:** such a publish pipeline keeps its context: `__NotificationN` is created once per scope with an empty constructor, its
  strategy runs on it, and its links take `(pipeline, notification)` because the last one calls `pipeline.RunHandlers`. Every link still
  takes only what it reads or passes on, so nothing raises CS9113. The ADR (Generated pipeline shape) says so.
- **Proposal:** give it no context too: `RunHandlers` and `RunHandlersAsync` become `static` members of `private static class
  __NotificationN`, the entry (or the last link) calls `__NotificationN.RunHandlers(notification, cancellationToken)`, and the mediator has
  no `__notificationN` field and no `__CreateNotificationN`; measure `PublishTo1` and `PublishTo5` (typed and generic) before and after.
  Alternative: keep the interim (one empty context per scope and type, a `Volatile.Read` per publish). Needs a decision.
- **Decision:** adopt the proposal (owner decision 20, 2026-11-27): a publish pipeline whose handlers all have static
  invokers and whose behaviors inject nothing, with or without behaviors, gets no context. `HostEmitter.HasContext` for a publish
  pipeline is now "a behavior injects a service, or a handler's invoker is not static" (a type without handlers is the case OQ-65 already
  covered). Such a pipeline's `RunHandlers` and, for the sequential strategy, `RunHandlersAsync` are `static` members of
  `private static class __NotificationN`; without behaviors the entry is `__PublishN(...) => __NotificationN.RunHandlers(notification,
  cancellationToken)`, with behaviors the last link calls the same; the mediator has no `__notificationN` field and no
  `__CreateNotificationN`, and the links take only the notification (`LinkK(TNotification notification)`, `new(notification)`). Behavior
  is unchanged: the strategy bodies are the same code (handler order, every failure in one `AggregateException`, cancellation collected
  like any failure, the parallel start-all-then-await), only `static`. The runtime tests already published through such pipelines
  (`NotificationRuntimeTests`' `Failing`, `OneFailure`, `Cancellable`, `Fanout`, `FanoutFailing` and `CancellableParallel` have only
  static handlers) and pass unchanged.
  Snapshots: the three `JumpTableDispatchTests` snapshots with notifications (`kind=Notification` at 32 and 33, and every kind above the
  threshold), whose handlers are all static, lose the 32 or 33 `__notificationN` fields and `__CreateNotificationN` methods and the
  empty context constructors; each `__PublishN` becomes an expression-bodied call of `__NotificationN.RunHandlers`, and each
  `__NotificationN` becomes a static class with static strategy methods (net10.0 and net11.0 output identical; re-accepted after reading
  each diff, which has no other change). No other snapshot changed: every other publish pipeline in a snapshot has a handler with
  injected parameters or a behavior that injects a service, or no handlers. New
  `NotificationGeneratorTests.Should_Give_No_Context_To_A_Publish_Pipeline_That_Resolves_Nothing` snapshots such a pipeline with and
  without two behaviors, sequential and parallel (four snapshots), and asserts no field, no create method and no `pipeline`.
  `HostGeneratorIncrementalTests.Adding_A_Notification_Type_A_Polymorphic_Handler_Receives_Modifies_The_Host_Sources` asserted the new
  type's `__CreateNotification1`; its handler is static, so it now asserts the static class and the direct handler call.
  `NotificationAllocationTests` adds six rows (typed and generic): sequential with a behavior, parallel without and with a behavior, all
  without a context, 0 B (the sequential `Tick` rows were already such a pipeline).
  Measured (BenchmarkDotNet 0.15.8 default job, net10.0, Apple M4 Max, macOS 27.2, 2026-11-27; `--filter '*Comparison.PublishTo*Keryx_*'`,
  rounds interleaved before, after, before, after; HEAD 100bfe1 against the change; results in the session scratchpad under
  `oq70-before/` and `oq70-after/`, compared in `oq70-after/comparison.txt`, not kept in the repository). Every row 0 B before and after.
  Typed `PublishTo1` 0.67 and 0.65 ns to 0.35 and 0.42 ns, typed `PublishTo5` 0.80 and 0.75 ns to 0.46 and 0.51 ns; generic
  `PublishTo5` 3.03 and 3.03 ns to 2.74 and 2.75 ns, generic `PublishTo1` within noise (2.77 and 2.76 ns against 2.79 and 2.74 ns). Above
  the threshold (`KeryxDispatchPadding=true`): typed `PublishTo1` 0.70 and 0.69 ns to 0.40 and 0.40 ns, typed `PublishTo5` 0.55 and
  0.71 ns to 0.36 and 0.47 ns, generic rows within noise (6.02 and 5.96 ns against 5.92 and 5.96 ns; 6.04 and 6.01 ns against 5.99 and
  5.90 ns). Generic JIT code (`DOTNET_TieredCompilation=0`, `DOTNET_JitDisasm`, the `--verify` run): `Publish<__Canon>` keeps its 2
  (linear) and 35 (above the threshold) tail calls and shrinks from 392 to 300 bytes and from 2,856 to 1,468 bytes, its calls from 7 to 5
  and from 40 to 6 (the context reads and the non-inlined create calls are gone). Folded into the ADR (status, Generated pipeline shape,
  Notifications, Mediator, Alternatives considered), the brief (Phases 4 and 6), CONTEXT.md (pipeline context), the README (Hosts,
  Benchmarks) and whats-left.md.

### Generic `Stream` at depth 0 is tracked for the release (2026-11-27)

Owner decision 22. "Requests are sealed" (above) measured one row slower beyond noise after the type patterns: `StreamDepth0` through
generic `Stream` (100 items, no stream behaviors) at 668 to 717 ns in five runs against 649 to 661 ns before (+20 to +60 ns, 3 to 9%),
while its typed row and `StreamDepth3` (typed and generic) did not move and the generic `Stream<int>` code got shorter; code placement in
the rebuilt host assembly is the suspect, not verified. Decision: track it for the release and do not investigate it now. It stays on the
before-release list in [whats-left.md](../whats-left.md) (check it when the comparison benchmarks are re-run on the release candidate,
then decide whether it needs work). No code changed. Folded into the ADR (status, Benchmarks), the brief (Phase 8), the README
(Benchmarks) and whats-left.md (owner decisions 19 to 22, Gates and checks, Before a first release).

**Measured again** (2026-11-27, decision 32's full run at 1652e50, "Full benchmark run" at the end): the slowdown does not show.
`StreamDepth0` measured 637.8 ns through `IMediator` (standard deviation 5.0 ns), 631.9 ns through the typed overload (2.4 ns) and 632.5 ns
for the direct call (1.8 ns): 6 ns (1%) between generic and typed, and all three below the 649 to 661 ns the reruns measured before the
type patterns. That run is not an interleaved before-and-after comparison, so the item stays on the before-release list as decided.
Decision 37's run at 3575a50 (the same day) does not show it either: `IMediator` 639.2 ns (3.3 ns), typed 648.2 ns (3.1 ns), direct call
645.8 ns (2.2 ns).

### OQ-61: Apps whose `OutputType` is not `Exe` or `WinExe` (2026-11-27)

"A host is an MSBuild property" (below) defaults `KeryxHost` to `true` for `OutputType` `Exe` or `WinExe` and for test projects. Some app
models build an application without either: the .NET for Android SDK rewrites an app's `OutputType` from `Exe` to `Library` and marks it
with `AndroidApplication` (Dovetail, whose pattern this follows, checks `AndroidApplication` for that reason), and other workloads may do
the same. Such an app is not a host by default.

- **Interim:** the rule as decided: only `Exe`, `WinExe` and `IsTestProject`. An app that needs the mediator sets
  `<KeryxHost>true</KeryxHost>`; without it, `AddKeryx()` is missing (a compile error in the app, not a silent failure). The README's Hosts
  section says how to set it.
- **Proposal:** also default `KeryxHost` to `true` when `AndroidApplication` is `true`, as Dovetail does, and list further app models
  when they are found. Alternative: keep the interim and document Android in the README.
- **Decision:** adopt the proposal (owner decision 25, 2026-11-27), subject to OQ-62's framework condition: `KeryxHost` also defaults to
  `true` when `AndroidApplication` is `true`, as Dovetail does. The .NET for Android SDK sets it, and rewrites `OutputType` from `Exe` to
  `Library`, in `Microsoft.Android.Sdk.DefaultProperties.targets`, which the workload import in `Microsoft.NET.Sdk.BeforeCommon.targets`
  brings in before `nuget.g.targets` imports the package's targets (checked in a preprocessed `net10.0-android` project on a machine
  with the Android SDK pack). No other app model was found that rewrites `OutputType` and needs the mediator; one found later is a new
  entry. `KeryxHostPropertyTests.KeryxHost_Defaults_To_Android_Apps` evaluates `net10.0-android` (true), `net8.0-android` (false, OQ-62),
  `AndroidApplication` `false` (false), a project's own `false` (false), `net10.0` with `AndroidApplication` (true) and the
  `buildTransitive/` route; each row sets `OutputType` `Library` and `AndroidApplication` as the Android SDK leaves them, so it evaluates
  the same with the Android workload installed or not (checked here with `MSBuildEnableWorkloadResolver=false`). Folded with OQ-62 (below).

### OQ-62: Executables and test projects below `net10.0` (2026-11-27)

"A host is an MSBuild property" (below) defaults `KeryxHost` to `true` for every `Exe`, `WinExe` or test project, whatever it targets,
and the package's new `buildTransitive/` files apply that default to projects that get Keryx transitively. KRX031 is an error, so a
`net8.0` or .NET Framework executable or test project that runs the Keryx generators (its own reference, or a `ProjectReference` to a
project that references Keryx) now fails to build although it never asked to be a host. Before the change it built, because it had no
`[assembly: KeryxHost]`. Reproduced in review with the packed package: a `netstandard2.0` library with a request and handler, and a
`net8.0` console app that only references that library, fails with KRX031. The common library-author setup is hit too: a
`netstandard2.0` Keryx library whose test project multi-targets `net8.0;net10.0` (or `net48`) fails in every inner build below
`net10.0`. OQ-61 covers only app models whose `OutputType` is not `Exe`.

- **Interim:** the rule as decided. The README's Hosts section and KRX031 row tell such a project to set `<KeryxHost>false</KeryxHost>`,
  per target framework in a multi-targeting test project:
  `<KeryxHost Condition="!$([MSBuild]::IsTargetFrameworkCompatible('$(TargetFramework)','net10.0'))">false</KeryxHost>`.
- **Proposal:** in `build/Keryx.targets`, default to `true` only when the target framework can host. `TargetFrameworkIdentifier` and
  `TargetFrameworkVersion` are already inferred before `nuget.g.targets` is imported, so the condition becomes
  `('$(OutputType)' == 'Exe' or '$(OutputType)' == 'WinExe' or '$(IsTestProject)' == 'true') and '$(TargetFrameworkIdentifier)' == '.NETCoreApp' and $([MSBuild]::VersionGreaterThanOrEquals('$(TargetFrameworkVersion.TrimStart(vV))', '10.0'))`.
  KRX031 then fires only for an explicit `<KeryxHost>true</KeryxHost>`. If adopted, `KeryxHostPropertyTests` gains rows for a `net8.0`
  `Exe` (false), a `net10.0` `Exe` (true) and a `net8.0` project with `<KeryxHost>true</KeryxHost>` (true). Needs a decision.
- **Decision:** adopt the proposal (owner decision 26, 2026-11-27). In `build/Keryx.targets` (which `buildTransitive/` and
  `buildMultiTargeting/` import, so all three routes get it) `KeryxHost` defaults to `true` only when (`OutputType` is `Exe` or `WinExe`,
  or `IsTestProject` or `AndroidApplication` is `true`) **and** `TargetFrameworkIdentifier` is `.NETCoreApp` **and**
  `TargetFrameworkVersion` (without its `v`) is 10.0 or later; otherwise `false`. A value the project sets still wins, so KRX031 fires only
  for an explicit `<KeryxHost>true</KeryxHost>` below `net10.0`. Where the inputs come from: `nuget.g.targets` is imported by
  `Microsoft.Common.CurrentVersion.targets`, after the project body and after `Microsoft.NET.TargetFrameworkInference.targets`
  (`Microsoft.NET.Sdk.BeforeCommon.targets`) has inferred the identifier and version from `TargetFramework`. The identifier is compared
  first, and MSBuild stops at the first false operand of `and`, so the outer build of a multi-targeting project (no target framework,
  hence no version) is `false` without calling `VersionGreaterThanOrEquals` on an empty string. KRX031's message no longer suggests
  `<KeryxHost>false</KeryxHost>`; it says to target `net10.0` or newer or stop setting `KeryxHost` to `true`, and its description states the
  default (`HostGeneratorTests.KRX031_Is_Reported_Without_A_Location_And_Nothing_Is_Generated` asserts the new message).
  Tests: `KeryxHostPropertyTests` now imports the package's files from `obj/Consumer.csproj.nuget.g.props` and `.nuget.g.targets`, where
  restore puts them and where `Microsoft.Common.props` and `Microsoft.Common.CurrentVersion.targets` import them (before, it imported them
  from `Directory.Build.props` and `Directory.Build.targets`), with `buildMultiTargeting/` for the outer build of a multi-targeting project
  as NuGet's generated files do; so the evaluation position the default depends on is the real one. New
  `KeryxHost_Defaults_Only_Where_A_Host_Can_Run` rows: `net8.0` `Exe` false, `net10.0` `Exe` true, `net11.0` `Exe` true, `net8.0` `WinExe`
  false, `net8.0` and `net48` test projects false, `net48` `Exe` false, a `netstandard2.0` test project false, `net8.0` with an explicit
  `true` true (with and without `Exe`), `net10.0` `Exe` with an explicit `false` false, and `buildTransitive/` rows for `net8.0` and
  `net10.0`; `A_Multi_Targeting_Test_Project_Is_A_Host_Per_Inner_Build` evaluates a `net8.0;net10.0` test project's inner builds (with
  `TargetFramework` as a global property, as the outer build dispatches them: false and true) and its outer build (false, no error),
  through `build/` and `buildTransitive/`. `HostGeneratorTests.Should_Report_No_KRX031_Outside_A_Host_Below_Net10` covers the generator
  half: `net8.0`, `netstandard2.0` and `net48` with `KeryxHost` unset or `false`, and a referenced request without a handler, generate
  nothing and report neither KRX031 nor KRX030. The existing rows (on `net10.0`) are unchanged. The harness retries a `dotnet msbuild` run once
  when it exits non-zero without printing anything: one such run (exit 1, empty output) was seen in about fifteen runs of the class, right
  after a solution build, and could not be reproduced with 100 parallel evaluations.
  Checked by hand with the packed package (`dotnet pack`, version `0.0.0-hostcheck.2611271`, a scratch feed and packages folder; a
  `netstandard2.0` library with a request and handler, consumers that reference it by `ProjectReference` and so get Keryx transitively):
  a `net8.0` console app builds (`KeryxHost` false; with HEAD's `build/Keryx.targets` swapped into the same package it failed with
  KRX031); a test project multi-targeting `net8.0;net10.0` builds (`KeryxHost` false in `net8.0`, true in `net10.0`, which compiles a call
  to the generated `AddKeryx()` under `#if NET10_0_OR_GREATER`; with HEAD's targets its `net8.0` build failed with KRX031); a `net10.0`
  console app builds and sends a request through the mediator; a `net8.0` app with `<KeryxHost>true</KeryxHost>` fails with KRX031 and the
  new message. Folded into the ADR (status; Which projects may target what; Diagnostics and code fixes: KRX031; Opting in; Alternatives
  considered; Consequences), the brief (Summary, Repository layout, Phase 3), CONTEXT.md (host, the owner's edit), the README
  (Requirements, testing, Hosts, KRX031) and whats-left.md.

### OQ-59: A host replacing an excluded referenced request handler (2026-11-27)

Before the second rework, a host (typically a test host) replaced a referenced handler by excluding it with
`[assembly: ExcludeHandler(typeof(X))]` and handling the request itself (ADR, Host control; OQ-45). With "Requests are handled in their own
assembly" (below), a host's handler of a request declared in a referenced assembly is KRX023, hosts included, and the generators skip it
like any handler error. So a host can still exclude a referenced request handler (the request is then KRX030), but it cannot provide its
own; a test host that cannot resolve a handler's infrastructure (the case OQ-45 describes) is left with KRX030. Notification handlers
are unaffected: a host may exclude a referenced notification handler and handle the notification itself.

- **Interim:** KRX023 applies in a host as in any assembly, as decided. The host's handler of a referenced request is reported and
  skipped; it counts as handling the request, so KRX030 is not added on top, and nothing dispatches the request. The ADR (Host control)
  and the README say that `ExcludeHandler` can no longer replace a referenced request handler. Tests:
  `CrossAssemblyTests.ExcludeHandler_Cannot_Replace_A_Referenced_Request_Handler` and
  `ExcludeHandler_Skips_A_Referenced_Handler_The_Host_Cannot_Resolve` (now KRX030).
- **Proposal:** allow it as the one exception to KRX023: in a host, a handler of a request declared in another assembly is allowed when
  the host excludes that request's referenced handler with `ExcludeHandler` (KRX023 is still reported otherwise, and KRX036 still covers
  an exclusion that names nothing). This keeps test hosts able to replace handlers that need infrastructure they do not have.
  Alternative: keep the interim and document replacing through DI (a handler's injected services) as the way to swap behavior in tests.
  Needs a decision.
- **Decision:** no exception to KRX023 (owner decision 23, 2026-11-27): a host's handler of a request or stream request declared in
  another assembly stays KRX023, hosts included, and a test swaps a request handler's behavior through its injected services (DI). As a
  follow-up the owner limited `ExcludeHandler` to **notification** handlers: naming a request or stream request handler, referenced or
  the host's own, is an error, and the handler is not excluded. It got a new ID, **KRX039** (Error, the next free ID in the host range),
  rather than an extension of KRX036: KRX036 is a warning that an exclusion removes nothing, while this is an error about what
  `ExcludeHandler` may name, and one ID with two severities would read worse than two. Message: "[assembly: ExcludeHandler(typeof(X))]
  names a request handler, which a host cannot exclude; ExcludeHandler names only notification handlers" ("stream request handler" for
  a stream handler); reported on the attribute. A referenced handler is recognized by its manifest entry's kind, the host's own by its
  handler candidate (a request or stream request parameter). The named handler is composed as if the exclusion were not there (so its
  request is dispatched, and a referenced one the host cannot resolve is KRX034, no longer skipped), and the exclusion counts as used (no
  KRX036). Excluding a referenced notification handler, and KRX036 for the host's own notification handler or a type that is not a
  handler, are unchanged. Tests: `CrossAssemblyTests.KRX039_ExcludeHandler_Cannot_Replace_A_Referenced_Request_Handler` (KRX039 beside the
  host's KRX023 replacement; the referenced handler is dispatched), `KRX039_For_Referenced_Request_And_Stream_Request_Handlers_Which_Stay_In_The_Host`
  (replaces `ExcludeHandler_Without_A_Replacement_Leaves_The_Request_Unhandled`; severity, location, help link, both dispatched, no
  KRX030 or KRX036), `KRX039_For_The_Hosts_Own_Request_And_Stream_Request_Handlers`, `KRX039_Does_Not_Skip_A_Referenced_Request_Handler_The_Host_Cannot_Resolve`
  (KRX039 and KRX034); `ExcludeHandler_Skips_A_Referenced_Handler_The_Host_Cannot_Resolve` now excludes a notification handler whose
  injected type the host does not reference (no diagnostics, nothing generated names it). Folded into the ADR (status; Diagnostics and
  code fixes: the host-rule list, KRX030, KRX036 and KRX039 rows; Host control; Attribute reference; Alternatives considered;
  Consequences), the brief (Summary, Host attributes, Phase 7), the README (Testing handlers, Contracts and handler libraries, KRX005,
  KRX030, KRX036 and KRX039), `AnalyzerReleases.Unshipped.md` (KRX036, KRX039) and whats-left.md. CONTEXT.md needs no change (no term
  changed).

### OQ-60: KRX005 across assemblies once KRX023 exists (2026-11-27)

The host reports KRX005 when a request or stream request has handlers in more than one assembly of its composed set (OQ-49). With
KRX023, every request handler lives in its request's assembly: the handler generator skips a handler of another assembly's request, so no
generated manifest describes one, and the host skips its own such handlers. Two assemblies of the composed set can then no longer handle
one request, and the host check is reachable only through a manifest that Keryx did not generate (written by hand, or by a Keryx build
from before KRX023).

- **Interim:** keep the host's cross-assembly KRX005 unchanged as a safety net. Its test
  (`CrossAssemblyTests.KRX005_For_Two_Referenced_Assemblies_That_Handle_One_Request`) now builds the two libraries with hand-written
  manifests. The ADR's KRX005 row says the host check is a safety net.
- **Proposal:** keep it (cheap, and it guards against manifests built with another rule). Alternative: remove the host's KRX005 and the
  `DuplicateHandlerInHost` descriptor, leaving KRX005 to the analyzer within one assembly. Needs a decision.
- **Decision:** remove it (owner decision 24, 2026-11-27): the host's cross-assembly KRX005, the `DuplicateHandlerInHost` descriptor and
  its hand-written-manifest test (`KRX005_For_Two_Referenced_Assemblies_That_Handle_One_Request`) are gone; KRX005 stays the analyzer's
  rule within one assembly. Manifests that Keryx did not generate and that name handlers of one request in two assemblies leave the request
  undispatched (the composition keeps only request types with exactly one handler, as for duplicates in one assembly), with no host
  diagnostic. `KRX005_Is_Not_Reported_Again_For_Duplicates_Inside_One_Referenced_Assembly` became
  `Duplicates_Inside_One_Referenced_Assembly_Are_Its_Own_KRX005` (no host diagnostic, the request not dispatched).
  `AnalyzerReleases.Unshipped.md` only changes KRX005's notes: the rule stays, and nothing has shipped, so there is no "Removed Rules" or
  "Changed Rules" entry to add. Folded into the ADR (status; the host-rule list and ID ranges; KRX005 row; Host control; Alternatives
  considered), the brief (Phase 7), the README (KRX005), future-requirements.md and whats-left.md.

### OQ-63: A behavior's `IServiceProvider` in a pipeline context (2026-11-27)

Owner decision 9 ("A pipeline context resolves each shared service once", at the end) says that `IServiceProvider` needs no field. A
behavior method's unkeyed `IServiceProvider` parameter receives the scope's provider (ADR, Injected parameters), which is resolved by
nothing: it is the provider the pipeline context is built with. But the links that call behavior methods reach only the pipeline context
and the message, and the context does not otherwise keep the provider, so the call site has nowhere else to read it from.

- **Interim:** the provider is a shared service like any other: one `ServiceN` field (assigned `serviceProvider` in the constructor, never
  resolved, always counted as required), shared by every behavior method of the pipeline that injects it. A context whose behaviors do
  not inject it has no such field. A keyed `IServiceProvider` is an ordinary keyed service. The ADR (Injected parameters) says so.
- **Proposal:** keep the interim (one field, only when used, consistent with the other shared services). Alternative: give every pipeline
  context whose behaviors inject `IServiceProvider` a fixed `ServiceProvider` field outside the numbered services, or reach the provider
  through the mediator (the context would hold the mediator instead). Needs a decision.
- **Decision:** a fixed `ServiceProvider` field (owner decision 27, 2026-11-27). A pipeline context (request, stream, publish) whose
  behavior methods inject the unkeyed `IServiceProvider` (required or optional) holds it in a dedicated `ServiceProvider` field, assigned
  from the constructor's provider and never resolved, outside the numbered `ServiceN` services and shared by every behavior method that
  injects it; a context whose behaviors do not inject it has no such field. A behavior that injects only the provider gives its pipeline
  a context (a static handler's pipeline included). The same rule applies to handlers: a handler's injected `IServiceProvider` is the
  provider directly (the generated factory already passed `serviceProvider` to the constructor, and the handler's own field holds it), so
  nothing changed there. A keyed `IServiceProvider` is an ordinary keyed service. `IServiceScope` is not supported as a special case: it
  is not injectable through DI, and an injected one stays an ordinary resolved service. In the model, `PipelineBehaviors.ShareServices`
  leaves the unkeyed provider out of `ContextServices`, gives its parameters the slot `PipelineBehaviors.ServiceProviderSlot` (-1) and
  sets `ContextServiceProvider` on `HostHandlerModel`/`HostNotificationModel`; `ContextServiceModel` lost `IsServiceProvider` (only the
  unkeyed provider was special, and it is no longer a context service). Tests (`Behaviors/SharedServiceTests`):
  `Should_Hold_The_Scope_Provider_In_One_ServiceProvider_Field` (snapshot: request, stream and publish pipelines with static handlers and
  two behaviors each injecting the provider, one required and one optional; one field per context, six reads, no `ServiceN`, nothing
  resolves `IServiceProvider`); `Should_Resolve_A_Keyed_IServiceProvider_As_An_Ordinary_Keyed_Service` (a keyed provider, required and
  optional, is `Service0` resolved with `GetRequiredKeyedService`, beside the unkeyed `ServiceProvider`);
  `Should_Pass_The_Scope_Provider_To_A_Handler_That_Injects_It` (the factory passes `serviceProvider` and resolves the keyed one; no
  `ServiceProvider` field in a context whose behaviors do not inject it); `Should_Give_A_Service_Four_Behaviors_Share_One_Field` asserts
  no `ServiceProvider` field; `Should_Resolve_A_Service_With_A_Required_Consumer_As_Required_For_All` reads `pipeline.ServiceProvider`
  instead of `Service3`; at run time every behavior's provider (request, stream and publish, required and optional) and a request and a
  notification handler's provider are the scope's (`Behaviors_Of_One_Pipeline_Receive_The_Same_Instance_Of_A_Transient`).
  `PipelineAllocationTests`' injecting behaviors also take the provider: still 0 B at depths 1, 3 and 8. The link and context shapes are
  unchanged (one more field read), so `--prototype-disasm` was not re-run. Folded into the ADR (status; Injected parameters; Generated
  pipeline shape; Alternatives considered, added by the docs sweep after OQ-59 to OQ-64), the brief (Phase 4), CONTEXT.md (pipeline
  context), the README (Injected parameters, Behavior methods) and whats-left.md.

### OQ-64: Shared service field names and set-preserving edits (2026-11-27)

Owner decision 9 ("A pipeline context resolves each shared service once", at the end) names a pipeline context's fields "by service, in
first-use order (e.g. Service0, Service1), stable across edits that do not change the set". The two cannot both hold: numbering by first
use depends on the order of the behaviors and their parameters, not only on the set. A pipeline whose behaviors inject `IClock`, `ILog` and
`IStore` (`Service0` to `Service2`) gains an outermost behavior injecting (`IClock`, `IStore`): the set and the service used first are
unchanged, but the first-use order becomes `IClock`, `IStore`, `ILog`, so `Service1` and `Service2` swap. Behavior is unaffected (each
behavior parameter still receives its own service, and the fields are private to the generated context); what changes is the generated
text and the order of the model's `ContextServices`.

- **Interim:** first-use order, as the decision's naming rule says. Names are stable for edits that change neither the set nor the order
  of first uses. `SharedServiceTests.Adding_A_Behavior_That_Uses_Shared_Services_In_Another_Order_Renumbers_The_Context_Services` pins
  the swap. The ADR (Injected parameters) and the brief (Phase 4) state the narrower guarantee.
- **Proposal:** number the services by a stable ordinal sort of (service type, key) instead of first use, so any edit that keeps the set
  keeps every name (the incremental test would then assert unchanged `ContextServices`). Cost: the numbering no longer follows the
  pipeline, so `Service0` is not necessarily the outermost behavior's first service. Alternative: keep first-use order and drop the
  stability clause from the decision. Needs a decision.
- **Decision:** a stable ordinal sort (owner decision 28, 2026-11-27). A pipeline context's services are numbered by (service type's fully
  qualified name without a top-level nullable annotation, ordinally; then the key: none first, then the key's C# literal text ordinally),
  so any edit that keeps the set keeps every name; `Service0` is no longer necessarily the outermost behavior's first service.
  `PipelineBehaviors.ShareServices` collects the distinct services (merging required consumers as before), sorts them with
  `PipelineBehaviors.CompareServices` and indexes each behavior's parameters into the sorted list; it no longer sorts the behaviors.
  `SharedServiceTests.Adding_A_Behavior_That_Uses_Shared_Services_In_Another_Order_Renumbers_The_Context_Services` is replaced by
  `Adding_A_Behavior_That_Uses_Shared_Services_In_Another_Order_Keeps_The_Context_Services` (the rerun's `ContextServices` equal the
  first run's, and so do the fields), and `Should_Number_The_Services_By_Type_And_Key_Not_By_First_Use` pins the order (types, then no key,
  then keys). Snapshots that changed, each reviewed: `Should_Keep_Keyed_And_Unkeyed_Services_Of_One_Type_Apart` (`"earth"` is now
  `Service1` and `"utc"` `Service2`), `Should_Resolve_A_Service_With_Only_Optional_Consumers_Once_And_Apply_Each_Default` (fields sorted
  by service type: `IClock`, `TimeSpan`, `int`, `int?` (`Nullable<int>`) and the keyed `string`, each held nullable; the call sites read the renumbered fields with the same
  defaults) and `Should_Resolve_A_Service_With_A_Required_Consumer_As_Required_For_All` (OQ-63's change only; its three services were
  already in sorted order). No other host snapshot changed: their pipelines share one service, or already used them in sorted order.
  Folded into the ADR (status; Injected parameters; Generated pipeline shape; Alternatives considered, added by the docs sweep after
  OQ-59 to OQ-64), the brief (Phase 4), CONTEXT.md (pipeline context), the README (Behavior methods) and whats-left.md.

### Real-world benchmark scenarios (2026-11-27)

Owner decision 30. The comparison suite gains real-world `Ping` -> `Pong` scenarios for every subject (direct call, Keryx typed and
`IMediator`, Mediator scoped and singleton, MediatR, Immediate.Handlers, ZeroAlloc.Mediator static and `IMediator`), each where the
library has an API for it, under JIT and NativeAOT (the NativeAOT run is decision 29): (a) a scope per request: create a DI scope, resolve
the mediator (or the library's entry point) from it, `Send(Ping)`, dispose the scope, which shows the first-call-per-scope cost (the
pipeline context for Keryx) that the other scenarios hide; (b) typical behaviors: a logging behavior through
Microsoft.Extensions.Logging with an in-memory provider that really formats the messages, a validation behavior calling a hand-written
`IValidator<Ping>`, and a handler that injects a scoped repository doing a dictionary lookup, run both from a long-lived scope and per
request; (c) a data-access handler running a small parameterized query against an in-memory Microsoft.Data.Sqlite database, created and
seeded once per benchmark process, with the connection choice documented and the README noting that SQLite's async methods complete
synchronously; (d) (added by the owner on 2026-11-27 while (a) to (c) were being implemented, required in the same commit)
notifications, 1 and 5 handlers each, for every subject with a publish API: a real-world `Pinged` notification published per request
scope (scope created, entry point resolved, publish, scope disposed inside the measured call), every handler doing a scoped repository
lookup and a Microsoft.Extensions.Logging message to the bounded in-memory provider, plus the same logging behavior as a notification
behavior where the library supports notification behaviors (n/a otherwise, with the reason); the same handlers made async, each awaiting
the SQLite query from (c) (or `Task.Yield`, if that reads better, saying which), published sequentially; and that async publish with each
library's parallel strategy (Keryx's parallel publish strategy, Mediator's `TaskWhenAllPublisher` or equivalent, MediatR's
`TaskWhenAllPublisher`, the others n/a with the reason) next to the sequential one; `--verify` counts every handler call for each. The
handler bodies and behaviors are the same for every library, each in its `test/benchmark-subjects` project, and `--verify` counts
handler and behavior calls for the new scenarios. Owner decision 31's first part (the Benchmarks workflow's Dry job covers the new
scenarios) needed no change: the Dry job already runs `--filter '*'`.

Implemented as `RealWorldPing`, `RealWorldPingScopePerRequest`, `RealWorldBehaviors`, `RealWorldBehaviorsScopePerRequest` and
`RealWorldSqlite` (`Comparison/RealWorldBenchmarks.cs`, 48 benchmarks), and for (d) `RealWorldPublish1ScopePerRequest`/`5`,
`RealWorldPublishBehavior1ScopePerRequest`/`5` (the notification behavior, Keryx only), `RealWorldPublishAsync1`/`5` (awaiting the
SQLite query, not `Task.Yield`) and `RealWorldPublishParallel1`/`5` (`Comparison/RealWorldPublishBenchmarks.cs`, 56 benchmarks), 104 in
all; Mediator's parallel publisher is a generator option, so it got a subject project of its own (`Keryx.Benchmarks.MediatorParallel`).
How each library is set up, the connection choice, the parallel publishers and the n/a cells are OQ-72 (decided, owner decision 33).
`--verify` (238 comparison benchmarks, net10.0 and net11.0) and a Dry-job run of `*RealWorld*` (104 benchmarks) pass; no measured run yet
(the README's numbers come from the full local run of decision 32). Folded into the ADR (Benchmarks), the brief (Phase 8), the README
(Benchmarks) and whats-left.md.

### NativeAOT benchmark run (2026-11-27)

Owner decisions 29 and 31. The comparison suite (`test/Keryx.Benchmarks`) also runs with BenchmarkDotNet's NativeAOT toolchain (net10.0),
next to the JIT run, with the same scenarios and subjects. A subject library that cannot run a scenario under NativeAOT shows n/a with
the reason (a build, trim or AOT warning, or a runtime failure), verified, not assumed. `--verify` works in the NativeAOT build too, or an
equivalent check proves that each NativeAOT subject really runs the handlers and behaviors (29). A new job in the Benchmarks workflow
builds the suite and dry-runs it with the NativeAOT toolchain on Linux, numbers never published from shared runners, so NativeAOT breakage
fails the pull request (31; its first part, the Dry job covering the real-world scenarios, is under "Real-world benchmark scenarios").

Implemented:

- **Running it.** `dotnet run -c Release -f net10.0 -- --filter '*Comparison*' --runtimes nativeaot10.0` with the usual job options, on its
  own. `--runtimes net10.0 nativeaot10.0` runs both in one summary but gives no NativeAOT ratios: BenchmarkDotNet 0.15.8 makes the first of
  several runtimes the baseline job and then counts as the baseline only the case that is both the `Baseline` method and in that job
  (`BaseliningStrategy`, checked by decompiling). The comparison, prototype and Host benchmark classes group by job
  (`BenchmarkLogicalGroupRule.ByJob`), so such a run shows `?` in the NativeAOT rows' ratio columns instead of ratios against the JIT's
  `Baseline` (checked with a Dry run of `*RealWorldPing*` and `*PipelineContext*` both ways: side by side, the JIT rows' ratios and `?`;
  `--runtimes nativeaot10.0` alone, the NativeAOT `Baseline` at 1.00). BenchmarkDotNet 0.15.8 needs no extra configuration for it: its
  NativeAOT toolchain publishes a generated project that references `Keryx.Benchmarks` with `PublishAot` and the SDK's ILCompiler (.NET
  10.0.15 here). `Program.cs` passes a config with two additions: `NativeAot.Filter` leaves the n/a subjects and the Phase 4 pipeline
  prototype out of NativeAOT jobs (JIT jobs keep every benchmark), and `ScenarioListValidator` (below). The prototype is JIT-only: it is
  disassembly evidence for the JIT's code, and on Linux and Windows its `GateConfig` adds `DisassemblyDiagnoser`, whose validator in
  BenchmarkDotNet 0.15.8 returns a critical error for any NativeAOT job ("Currently NativeAOT has no DisassemblyDiagnoser support"),
  stopping the whole run. Config filters run before validation, so the validator never sees a NativeAOT case.
- **n/a, verified by building and running** (`Comparison/NativeAot.cs`, which `Subjects`, `--verify` and the filter read): MediatR
  15.0.0, in every scenario (`MediatR_Generic`, 23 benchmarks). With the suite's behaviors, `AddMediatR` throws at startup
  (`AddOpenStreamBehavior`: "StreamPass1`2 must implement MediatR.IStreamPipelineBehavior`2"); without any behaviors (the parallel publish
  container) the validated container cannot construct MediatR's own `Mediator` ("A suitable constructor for type 'MediatR.Mediator' could
  not be located"); the publish reports MediatR.dll's trim and AOT warnings (IL2104, IL3053). Under NativeAOT, `Subjects` does not build
  MediatR's two containers. Every other subject (the direct call, Keryx typed and `IMediator`, Mediator scoped, singleton and its parallel
  assembly, Immediate.Handlers, ZeroAlloc.Mediator static and `IMediator`) runs every scenario it runs under the JIT, with the same results
  and hit counts: 215 of the 238 comparison benchmarks. The n/a cells of OQ-72 (entry points a library does not have) are the same under
  both.
- **The NativeAOT check.** `dotnet publish -c Release -f net10.0 --use-current-runtime -p:KeryxBenchmarksNativeAot=true -o aot` publishes
  `Keryx.Benchmarks` itself with NativeAOT; `aot/Keryx.Benchmarks --verify` calls every benchmark twice with the probe on and checks its
  result and hit count exactly as under the JIT, and lists the n/a ones with the reason instead of calling them (215 verified, 23 n/a).
  `Verification` lists the scenarios (`Verification.Scenarios`, each `Scenario.Of<T>()`, whose `[DynamicallyAccessedMembers(PublicMethods)]`
  keeps the benchmark methods) instead of scanning the assembly, so it has no trim warnings, and reports a benchmark that throws as a
  failure instead of stopping. `ScenarioListValidator` fails any BenchmarkDotNet run that finds a comparison scenario missing from that
  list (checked by leaving one out: the run exits 1).
- **Warnings.** `PublishAot` is set only for that publish (`KeryxBenchmarksNativeAot=true`, `net10.0`): in a JIT build it also writes the
  AOT feature switches into the runtimeconfig (`RuntimeFeature.IsDynamicCodeSupported` false, EventSource off, and more), so a JIT run
  would no longer measure what an ordinary JIT app runs (with it, the JIT build's `--verify` reported NativeAOT). Every build of the
  benchmark and subject projects runs the trim, AOT and single-file analyzers instead (`EnableTrimAnalyzer`, `EnableAotAnalyzer`,
  `EnableSingleFileAnalyzer`), and none reports anything. In the publish, Keryx and the subject projects are project references, whose
  trim and AOT warnings ILC reports one by one, and those stay errors: there are none, and nothing in Keryx's own code is suppressed. The
  package assemblies' warnings stay warnings (`WarningsNotAsErrors`): BenchmarkDotNet and its dependencies (CommandLine,
  Gee.External.Capstone, Microsoft.CodeAnalysis, TraceEvent: IL2104, IL3053, IL3000, IL3002) and MediatR (IL2104, IL3053).
- **CI.** The workflow's `native-aot` job (ubuntu-latest) installs clang and zlib1g-dev (the ILCompiler's linker prerequisites), builds,
  publishes with NativeAOT and runs `--verify` in the binary, then runs every benchmark once with `--job Dry --runtimes nativeaot10.0`
  (the filter leaves out MediatR and the prototype).
- **Checked locally** (macOS arm64, .NET SDK 11.0.100): `--verify` under the JIT, 238 passed; in the NativeAOT publish, 215 passed and 23
  n/a; a NativeAOT Dry run of every benchmark (`--filter '*'`, one generated executable: the 215 comparison benchmarks, the Host dispatch
  and pipeline-context benchmarks, 242 in all; the prototype is JIT-only) and the JIT Dry run (271) both passed. The same NativeAOT job
  steps (build, NativeAOT publish, `--verify`, `--filter '*' --job Dry --runtimes nativeaot10.0`) were run on Linux in the
  `mcr.microsoft.com/dotnet/sdk:11.0` image with the .NET 10 runtime, clang and zlib1g-dev (linux-arm64; CI is linux-x64), where
  `GateConfig` does add the diagnoser: no warning in Keryx or the subjects, `--verify` 215 passed and 23 n/a, and the Dry run 242
  benchmarks, exit 0. Nothing was measured: the NativeAOT numbers come from decision 32's full local run. The verification probe's cost in
  NativeAOT builds is OQ-73 (decided, owner decision 34: compiled out of the benchmark builds).

Folded into the ADR (status; Benchmarks), the brief (Phase 8), the README (Benchmarks) and whats-left.md.

### Full benchmark run (2026-11-27)

Owner decision 32 (session default). The README's existing tables are refreshed from a full local JIT run at the commit that adds the new
scenarios, with the same settings (IterationCount=15, IterationTime=200ms, LaunchCount=1, WarmupCount=5), and gain sections for the
real-world scenarios (30d's notification benchmarks included) and for the NativeAOT run; the benchmarks run with nothing else heavy
running on the machine.

Done:

- **The runs.** At 1652e50 (the NativeAOT commit, after the real-world scenarios' 1a14841), built from a clean `git archive` copy so the
  working tree was not used, on an Apple M4 Max (macOS 27.2.1, .NET SDK 11.0.100, .NET 10.0.15). Nothing else was building, testing or
  benchmarking (checked with `ps`; the run script also waited before each run until no `dotnet` process was busy). `--verify` passed
  first: 238 under the JIT; in the NativeAOT publish, 215 passed and 23 were n/a (MediatR). Then `--filter '*Comparison*'` with those
  settings under the JIT (238 benchmarks, 25 min 29 s, exit 0) and right after with `--runtimes nativeaot10.0` (215 benchmarks, MediatR's
  23 left out, 21 min 58 s, exit 0). The reports (CSV, GitHub markdown and HTML per scenario, and the logs) are in the session
  scratchpad, `bench-final/jit` and `bench-final/aot`; every number in the README comes from them. The allocations are the exact bytes
  per call from each benchmark's `// GC:` line in the logs (total bytes over total operations, rounded, as BenchmarkDotNet computes
  them), because the CSV and markdown reports give a column in KB with two decimals once every row in it is 1 KB or more.
- **README.** Every existing table is refreshed from the JIT run, with the date, commit and environment. The real-world scenarios have
  three tables (requests; publish per request scope with and without the notification behavior; async handlers sequential and parallel)
  and notes. The NativeAOT section shows, for every scenario, the JIT and NativeAOT time side by side with the allocations (for the
  yielding ones the allocations are the meaningful column, since the hop dominates the time), and MediatR n/a with its reason. The "since
  that run" paragraphs became what this run shows, and the how-to-read notes were brought up to date (the yield range, the direct call's
  113 to 114 B, comparing real-world rows with the direct call, the NativeAOT floor of 1.49 to 1.52 ns for `Send` and the `Publish` rows
  that still measure about a nanosecond or less, the probe of OQ-73 and the type names of OQ-75).
- **What the run shows of earlier caveats.** Keryx's `IMediator` `Send` with a synchronous handler measured 2.44 to 2.74 ns (3.22 to 3.51
  ns in the 2026-11-26 run, before the type patterns); three stream behaviors allocate 648 B (OQ-65); the typed `Publish` measured 0.34
  and 0.44 ns (OQ-70); the generic `Stream` depth-0 slowdown of decision 22 does not show ("Generic `Stream` at depth 0 is tracked for
  the release", above).
- **Found while reading the results.** Keryx's `IMediator` rows with a scope per request pay for the forwarding registration (OQ-74), and
  the behavior rows under NativeAOT for the type names in the log messages (OQ-75); both open then, measured as they are (since decided:
  owner decisions 35 and 36).

**Second run** (decision 37, session default, 2026-11-27): after decisions 34 to 36 landed, the full comparison suite again under the JIT
and then NativeAOT, with the README's settings, from a clean `git archive` of 3575a50 (HEAD: decision 35 is 3e36d59, decisions 34 and 36 are
3575a50), on the same machine and SDK; every README table and note those decisions affect is refreshed from it. Done:

- **`--verify` first:** 238 passed under the JIT; in the NativeAOT publish, 215 passed and 23 n/a (MediatR).
- **JIT:** `--filter '*Comparison*'` (238 benchmarks, 25 min 33 s, exit 0). Another session on the machine (a different repository)
  built and benchmarked from 18:01:29 to about 18:08, over the end of the run, so the five classes it overlapped (`SendYieldDepth1`, `3`
  and `8`, `StreamDepth0`, `StreamDepth3`, 53 benchmarks; `SendYieldDepth1` only in its last seconds) were run again on their own. No
  other build ran during the rest of the run (no `bin/` assembly under the development folders or the scratchpads was written between
  17:39:50 and 18:01:20). The first attempt at those reruns also overlapped that session's tests and benchmarks and was discarded.
- **Guarded runs.** From then on each class ran on its own (`bench-final-2/run3.sh`, then `run4.sh`): it waited until no dotnet-related
  process was busy for three samples 10 s apart, a watcher sampled every 3 s for any busy build, test or benchmark process outside the
  script's own process tree, and a class was run again whenever the watcher saw one during it (`SendYieldDepth1` took 3 attempts,
  `SendYieldDepth8` 7, NativeAOT `SendSyncDepth1` 2; some JIT repeats were the runner's own reused MSBuild nodes, which `run4.sh` turns
  off; every kept run has no sample). The JIT reruns took 6 min 5 s; the NativeAOT run, class
  by class (each class builds its own NativeAOT executable), 215 benchmarks in 40 min 53 s of runs, MediatR's 23 left out.
- **OQ-77** (decided since: owner decision 39, at the end): under NativeAOT, BenchmarkDotNet could not measure `PublishTo1.Baseline`
  with the job (its pilot read 0 ns and threw); that cell is from a run of that benchmark alone with a fixed invocation count, and the
  other eight rows of the class are from the class's run (`merge_publishto1.py` writes the merged report the tables read).
- **Reports.** In the session scratchpad: `bench-final-2/jit` (the whole-suite run's `BenchmarkRun-20261127-174001.log`, the per-class
  logs of the reruns, `results`, and `results-first-run` with the overlapped first reports) and `bench-final-2/aot` (`results`, the
  per-class logs, `publishto1-baseline`, and `tables-input`, the merged input), with `status.txt` and `overlap.log`. The tables come from
  `bench-final-2/tables.py`, `bench-final/tables.py` with one change: it also reads the logs of one-class runs, a class's latest run
  winning, so the exact bytes are again the `// GC:` lines of the run each CSV report comes from. `check_readme.py` checks that each of
  the README's 16 Benchmarks tables (148 rows) is one of the generated tables, row for row.
- **What it shows.** OQ-74: Keryx's `IMediator` rows with a scope per request allocate what the typed rows allocate, under both runtimes
  (`RealWorldPublish1ScopePerRequest` and `5`: 560 B and 1,336 B, against 920 B and 2,136 B before); `IMediator` `Ping` per request
  measures 67.9 ns against the typed overload's 55.1 ns (80.4 against 54.3 ns before), and the publishes 172 and 580 ns against 164 and
  570 ns (219 and 634 ns before). OQ-73: under NativeAOT Keryx's typed `Send` measures 1.40 to 1.41 ns at every depth (1.59 to 2.67 ns
  with the probe) and the direct call's floor 1.34 to 1.35 ns (1.49 to 1.52 ns). OQ-75: Keryx's behavior rows allocate the same under
  NativeAOT as under the JIT (520 B, 1,408 B, 712 B, 1,488 B; 96 B more each before), and the other libraries' behavior rows lost the same
  96 B. Generic `Stream` at depth 0 does not show decision 22's slowdown (`IMediator` 639.2 ns, typed 648.2 ns, direct call 645.8 ns).
  Most JIT times that do not depend on these changes moved by a few percent between the two runs (the SQLite rows about 7% slower, the
  yielding ones by a few hundred nanoseconds), the allocations not at all.

Folded into the ADR (status; Benchmarks), the brief (Phase 8), the README (Benchmarks) and whats-left.md.

**Third run** (session step after owner decisions 41 to 48, 2026-11-28): the full comparison suite under the JIT and then NativeAOT,
with the README's settings, from a clean `git archive` of bdaf06f (HEAD: decision 46 is 737ffa7, decisions 42, 44 and 45 4599b45,
decision 43 86794a7, decision 41 bdaf06f), on the same machine, OS and SDK (BenchmarkDotNet's environment block is unchanged); every
README table is refreshed from it, the fan-out classes of decision 41 get their tables, and the notes on the scope-per-request rows are
rewritten for the rework. Done:

- **`--verify` first:** 352 passed under the JIT; in the NativeAOT publish (27 trim and AOT warnings, as before, none in Keryx's or the
  subjects' code), 317 passed and 35 n/a (MediatR).
- **Guarded runs, class by class** (`bench-final-3/run.sh`): 42 classes under the JIT, then the same 42 under NativeAOT
  (`--runtimes nativeaot10.0`, on its own). Before each class the script waited for three samples 10 s apart (30 s) with no
  dotnet-related process busy (the IDE's language servers and the idle MCP tools left out of the sum), and while it ran a watcher sampled
  every 3 s for any busy build, test or benchmark process outside the script's own process tree, to run the class again on a hit.
  MSBuild node reuse, the MSBuild server and shared compilation were off for the benchmark builds. No class waited and the watcher
  recorded nothing (`overlap.log` is empty), so every class ran once: JIT 352 benchmarks, 51 min 22 s of runs (06:30 to 07:43); NativeAOT
  317 benchmarks, MediatR's 35 left out, 69 min 53 s (07:43 to 09:14); every run exit 0.
- **OQ-81 measured:** the NativeAOT pilot measured `PublishTo25`, `PublishTo50` and `PublishTo100.Baseline` (first 16 calls 10.4, 18.2
  and 284 ns per call; rows 0.66, 0.66 and 160 ns), so the classes needed no manual step; `PublishTo1.Baseline` ran with decision 39's
  fixed count from the runner's config, 0.07 ns. OQ-81 stays open for the owner, with that result.
- **Reports.** In the session scratchpad, `bench-final-3/jit` and `bench-final-3/aot` (`results` with the CSV, GitHub markdown and HTML
  reports, the per-class BenchmarkDotNet logs and `run-<class>-1.log`), `status.txt`, the empty `overlap.log`, `verify.log` in each,
  and `jit/yield-check` (below). The tables come from `bench-final-3/tables.py`, `bench-final-2/tables.py` with the fan-out groups added
  (three tables per runtime view) and times of 10 µs and more written in microseconds; the bytes are again the exact `// GC:` lines.
  `check_readme.py` checks that each of the README's 22 Benchmarks tables (202 rows) is one of the generated tables, row for row.
- **What it shows of the rework** (JIT, typed overload, against decision 37's run): with a scope per request `Ping` 55.1 ns and 448 B to
  29.9 ns and 192 B (the direct call 49.9 ns and 368 B, ZeroAlloc.Mediator 50.0 ns and 208 B); the behaviors 328 ns and 1,408 B to
  268 ns and 1,048 B (ZeroAlloc.Mediator 250 ns and 928 B, still ahead); the publish to 1 and 5 handlers 164 and 570 ns to 144 and 316 ns,
  560 B and 1,336 B to 560 B and 816 B (ZeroAlloc.Mediator 126 and 364 ns, 456 B and 840 B; the direct call 122 and 443 ns), and with the
  notification behavior 251 and 672 ns to 220 and 392 ns. `IMediator` allocates what the typed overload allocates everywhere and
  measures within 5 ns of it per request (34.2 ns for `Ping`, against 67.9 ns before). The long-lived rows did not move beyond the
  run-to-run spread (`RealWorldBehaviors` 126 to 122 ns, the direct call 120 to 117 ns; generic `Send` 2.44 to 2.68 ns). Under NativeAOT
  the same rows measure 54.2, 385, 225 and 421 ns typed (84.3, 445, 252 and 876 ns before), with the JIT's bytes.
- **The fan-out classes** (first measured run): per request scope Keryx measures 1,136, 2,240 and 4,615 ns with 25, 50 and 100 handlers
  (ZeroAlloc.Mediator 1,687, 3,322 and 6,956 ns; the direct call 1,981, 4,124 and 8,586 ns), with the bytes decision 41's probe measured
  for every row; the sync publish to 100 handlers 272 ns (the direct call 197 ns, Mediator 340 to 381 ns); the async publishes within
  10% of the direct call for every subject.
- **Found:** Keryx's typed overload with a yielding handler measured 1.11 to 1.47 times the direct call in all six yielding classes
  under the JIT, while `IMediator` did not, and a re-run of three of them reproduced it (`bench-final-3/jit/yield-check`); OQ-82,
  decided by the owner (decision 53, at the end): the same generated and Tier-1 code at every commit, the thread-pool hop.
  Generic `Stream` at depth 0 does not show decision 22's slowdown (`IMediator` 630.3 ns, typed 629.5 ns, the direct call 630.4 ns).

Folded into the README (Benchmarks: every table, the date, commit and run notes, the fan-out tables, the scope-per-request and NativeAOT
notes), the ADR (Benchmarks: which run the tables are), the brief (Phase 8) and whats-left.md.

### OQ-74: `IMediator`, `ISender` and `IPublisher` each take a scope entry (2026-11-27)

**Superseded in part** (2026-11-28) by owner decision 46 ("The mediator is transient over a scoped state", at the end): `KeryxMediator`,
`IMediator`, `ISender` and `IPublisher` are all transient factories that create a mediator (`new KeryxMediator(sp)`), so the guarantee
below that all four resolve to one instance per scope no longer holds; the pipeline contexts are still one per scope and pipeline,
held by a scoped state every mediator of the scope shares. The forwarding factories, the test
`AddKeryx_Registers_One_Scoped_Mediator_Behind_Every_Interface` and the allocation test described below are replaced. The history
follows.

Decision 32's run ("Full benchmark run", at the end) measured Keryx's `IMediator` rows with a scope per request slower than its typed
overload: `RealWorldPingScopePerRequest` 80.4 ns against 54.3 ns (448 B both), `RealWorldPublish1ScopePerRequest` 219 ns and 920 B against
161 ns and 560 B, and `RealWorldPublish5ScopePerRequest` 634 ns and 2,136 B against 557 ns and 1,336 B (the notification-behavior pair
the same: 360 B and 800 B more). The generated typed and generic `Publish` both call the same private `__PublishN` (read in the emitted
host source), so the difference is in resolving the entry point: `AddKeryx()` registers `IMediator`, `ISender` and `IPublisher` each as a
scoped factory that returns `GetRequiredService<KeryxMediator>()`, and the container caches a scoped factory's result as an entry of its
own in the scope, so resolving `IMediator` runs a second factory and adds a second entry to the scope's resolved services, whose storage
grows when the count crosses a capacity boundary. A probe (a bare `ServiceCollection` with a scoped class, a scoped forwarding factory for
its interface and 1 or 5 more scoped services, Microsoft.Extensions.DependencyInjection 10.0.15, `GC.GetAllocatedBytesForCurrentThread`
over 1,000 scopes) measured 384 B per scope through the class and 744 B through the interface with 1 service, 840 B and 1,640 B with 5:
exactly the 360 B and 800 B above. With the forwarding factory registered transient, the interface measured 384 B and 840 B, the same as
the class. A scope that resolves fewer services (`RealWorldPingScopePerRequest`) or already crossed the boundary
(`RealWorldBehaviorsScopePerRequest`, 1,408 B both ways) shows only the time.

- **Interim:** unchanged: the three interfaces were scoped forwarding factories (ADR, the services `AddKeryx()` registers). The README
  reported the rows as measured and pointed here.
- **Proposal:** register `IMediator`, `ISender` and `IPublisher` as transient factories that return the scope's `KeryxMediator`
  (`TryAddTransient<IMediator>(static serviceProvider => serviceProvider.GetRequiredService<KeryxMediator>())`): still one instance per
  scope, because the factory only forwards to the scoped registration, and nothing new in the scope, because the container tracks a
  transient result only when it is disposable and `KeryxMediator` is not. A registration snapshot and an allocation test (resolve
  `IMediator` and `KeryxMediator` in new scopes and compare) would cover it; the ADR's registration table keeps "the scoped mediator",
  with a note that the interfaces forward to it.
- **Decision** (owner decision 35, 2026-11-27): adopt the proposal. `AddKeryx()` registers `IMediator`, `ISender` and `IPublisher` as
  transient factories that forward to the scoped `KeryxMediator`
  (`TryAddTransient<IMediator>(static serviceProvider => serviceProvider.GetRequiredService<KeryxMediator>())`, the same for `ISender` and
  `IPublisher`): still one mediator per scope, and no extra scope entry. Done in `HostEmitter.ServiceCollectionExtensions` (the three
  lines and the `AddKeryx()` doc summary); the 34 Verify snapshots that contain `AddKeryx()` change in those seven lines only.
  Tests: `HostRuntimeTests.AddKeryx_Registers_One_Scoped_Mediator_Behind_Every_Interface` checks the lifetimes (the three interfaces
  transient, the mediator and the handlers scoped, all factories), that `IMediator`, `ISender`, `IPublisher` and `KeryxMediator` resolve
  to the same instance in one scope whichever is resolved first and to a different one in another scope, and that resolving any of the
  three from the root provider still fails scope validation; `HostAllocationTests.Resolving_An_Interface_In_A_New_Scope_Allocates_The_Same_As_Resolving_The_Mediator`
  measures 1,000 new scopes that each resolve `KeryxMediator`, `IMediator`, `ISender`, `IPublisher` or all four, and then, as a real
  request scope does, scopes that resolve one of them and send a request or publish a notification whose handler takes a scoped service,
  and asserts that each row allocates what the same work starting from `KeryxMediator` allocates. Checked once with the three
  registrations reverted to `TryAddScoped` (both target frameworks): the rows that resolve a single interface and nothing else pass either
  way (376 B per scope, like `KeryxMediator`: the scope's resolved services grow only when their count crosses a capacity boundary, and
  two entries do not cross it), so they alone would not catch a return to scoped forwarders; the rows that fail are "all four" (736 B
  against 376 B) and every send and publish row, `IMediator` and `ISender` then `Send`, `IMediator` and `IPublisher` then `Publish` (808 B
  against 448 B). With the transient forwarders every row matches its baseline. A consequence for `ValidateOnBuild` was found while
  implementing this and is OQ-76 (decided since: owner decision 38, at the end). Measured in decision 37's run ("Full benchmark
  run", at the end): with a scope per request
  Keryx's `IMediator` rows allocate what its typed rows allocate under the JIT and NativeAOT (`RealWorldPublish1ScopePerRequest` and `5`
  560 B and 1,336 B, against 920 B and 2,136 B in decision 32's run), and measure 172 ns and 580 ns against 164 ns and 570 ns (219 ns and
  634 ns before); `RealWorldPingScopePerRequest` through `IMediator` 67.9 ns against 55.1 ns typed (80.4 ns against 54.3 ns before).

Folded into the ADR (status; Injected parameters; DI registration), the brief (the host), the README (Hosts, Injected parameters,
Benchmarks notes) and whats-left.md.

### OQ-72: How the real-world benchmark scenarios set up each library (2026-11-27)

Decision 30 ("Real-world benchmark scenarios", below) names the scenarios and the subjects, but, as OQ-51 found for the first scenarios,
not the setup each number depends on: what the baseline does when the scenario has behaviors, the lifetimes of the new services, where
the SQLite connection comes from, how each library attaches the logging and validation behaviors and gets their services, how each
library publishes the notification scenarios (30d) sequentially and in parallel, and which subjects cannot run a scenario.

- **Interim** (`test/Keryx.Benchmarks/Comparison/RealWorldBenchmarks.cs` and `RealWorldPublishBenchmarks.cs`, `RealWorld.cs` and
  `RealWorldPublish.cs` in each project under `test/benchmark-subjects`, the shared services in `Keryx.Benchmarks.Common`):
    - **Messages.** Each subject declares `Ping`, `TypicalPing` and `QueryPing` (`sealed record` with an `int Id`) with its library's
      request interface; every library returns the same `Pong(int Id, string Name)` record from `Keryx.Benchmarks.Common`. The
      benchmarks send id 42.
    - **Scenarios.** `RealWorldPing` (a handler that returns a new `Pong`, no behaviors), `RealWorldBehaviors` (decision 30b) and
      `RealWorldSqlite` (30c) send through the entry point resolved once from the scope that lives for the whole benchmark, like the
      other comparison scenarios. `RealWorldPingScopePerRequest` and `RealWorldBehaviorsScopePerRequest` (30a, and 30a with 30b) create
      a scope from the container's `IServiceScopeFactory` (read once in setup, as ASP.NET Core holds it), resolve the entry point from it
      (Keryx's `KeryxMediator` or `IMediator`, Mediator's `Mediator` class or `IMediator`, MediatR's `IMediator`, Immediate.Handlers'
      generated `Handler`, ZeroAlloc.Mediator's `IMediator`, the baseline's handler class), send, await and dispose the scope inside the
      measured method; every one of those methods is `async`, so each row carries the same state machine. The SQLite scenario has no
      per-request variant: with the singleton connection below, it would add only the scope cost the `Ping` pair already shows.
    - **Logging behavior** (outermost). It injects `ILogger<TRequest>` and writes two source-generated messages per request
      (`RequestLog.Handling` with the request type's name, `RequestLog.Handled` with the `Pong`, formatted through its `ToString`; the
      subjects read the name with `typeof(TRequest).Name`, the baseline writes `nameof`, which differs under NativeAOT: OQ-75). The
      only provider is `InMemoryLoggerProvider` at `Information`: it calls the formatter for every message, as a console or file provider
      does, and keeps the last 1,024 messages in a ring buffer, so nothing grows across iterations. MediatR's license category stays
      filtered.
    - **Validation behavior** (inside logging). It injects `IValidator<TRequest>`, a hand-written interface in `Keryx.Benchmarks.Common`
      that returns an error message or `null`, calls it, and throws `ValidationException` on an error. Each subject's
      `TypicalPingValidator` checks the same rule (the id names a stored pong) and is registered scoped, the lifetime FluentValidation's
      assembly scan uses.
    - **Handler with a scoped repository.** `IPongRepository` (`PongRepository` in `Keryx.Benchmarks.Common`, registered scoped): a
      `Dictionary<int, string>` lookup over 100 pongs. Keryx's handler method injects it (the generated handler class is registered
      scoped by `AddKeryx()`); Mediator, MediatR and ZeroAlloc.Mediator take it in the constructor of a handler with the library's default
      lifetime (transient, scoped for Mediator scoped); Immediate.Handlers injects it as a `HandleAsync` parameter.
    - **How each library attaches the behaviors.** Keryx: `[Behavior]` on the handler method, the two static behavior classes ordered by
      `[BehaviorOrder(Phase.Observability)]` and `[BehaviorOrder(Phase.Validation)]`, injecting the services as behavior method
      parameters (held in the pipeline context). Immediate.Handlers: `[Behaviors]` on the handler class, services in the behavior
      constructors. Mediator scoped and MediatR: constrained open behaviors selected by `ILogged` and `IValidated` marker interfaces,
      listed before the pass-through ones, services in the constructors. ZeroAlloc.Mediator: two
      `[PipelineBehavior(Order = 100 and 101, AppliesTo = typeof(TypicalPing))]` classes with `where TState : IServiceProvider?` that
      resolve the logger and the validator from the state on every call, the library's documented way for a behavior to get services
      (its generated `IMediator` passes the provider it was resolved from).
    - **SQLite.** Microsoft.Data.Sqlite 11.0.0. A named shared-cache in-memory database (`Mode=Memory;Cache=Shared`) is created and seeded
      with 100 rows once per process by a connection that is never closed (`PongDatabase`). Each container registers a singleton
      `SqliteConnection` opened to it, and every handler runs the same query helper, `PongDatabase.FindNameAsync`: a new command,
      `SELECT name FROM pongs WHERE id = $id` with `AddWithValue`, `ExecuteScalarAsync`. A singleton open connection keeps the
      measurement about the mediator plus a realistic query, with no pool open per call; the benchmarks are single-threaded, so the
      shared connection is never used concurrently. SQLite's async methods complete synchronously. `Subjects` resolves every
      container's connection right after building the container (`RealWorldServices.OpenPongDatabase`), which also creates and seeds the
      database the first time, so no subject opens its connection or seeds the database inside a measured call (before, only the subjects
      whose handler class was resolved in setup had an open connection; the others opened it, and the first one seeded the database, in
      their first benchmark call).
    - **Baseline.** A hand-written handler class per request, registered scoped and called directly (from the long-lived scope, or
      resolved from a new scope per request). In the behavior scenarios it does the behaviors' work inline (the two log messages, the
      validator, the lookup), unlike the other scenarios' baseline, which never models behaviors (OQ-51): here the work is far larger than
      the mediator, so the ratio column shows the mediator's cost on top of the same work.
    - **Notification scenarios (30d).** Each subject with a publish API declares the notifications in `RealWorldPublish.cs`:
      `TypicalPinged1`/`TypicalPinged5` (handlers inject the scoped `IPongRepository` and `ILogger<TNotification>`), and
      `QueryPinged1`/`QueryPinged5` (handlers inject the singleton `SqliteConnection` and `ILogger<TNotification>`); Keryx adds
      `LoggedPinged1`/`LoggedPinged5` (the `TypicalPinged` handlers' twins, with `[Behavior(typeof(LoggingBehavior))]` on the type) and
      Keryx and ZeroAlloc.Mediator add `ParallelQueryPinged1`/`ParallelQueryPinged5` (their parallel strategy is an attribute on the
      type). Every handler is one call to the same body in `Keryx.Benchmarks.Common`, `PingedWork.Lookup` (look the pong up, write
      `RequestLog.Pinged`) or `PingedWork.QueryAsync` (await `PongDatabase.FindNameAsync`, write `RequestLog.Pinged`), returned in the
      library's handler shape (MediatR's `Task` through `AsTask()`, which allocates nothing for a completed `ValueTask`). The logger
      category is the notification type in every subject, as the request behaviors use the request type.
        - `RealWorldPublish1ScopePerRequest`/`5`: a scope per request, as the `Send` ones, around `Publish(TypicalPinged)`.
        - `RealWorldPublishBehavior1ScopePerRequest`/`5`: the same with the notification logging behavior: Keryx's `LoggingBehavior`
          also carries `[NotificationBehavior]`, a fully open method that injects `ILogger<TNotification>` and writes
          `RequestLog.Publishing` and `RequestLog.Published` around `next`. The baseline's `LoggedPinged` publisher writes the two messages
          inline.
        - `RealWorldPublishAsync1`/`5`: `Publish(QueryPinged)` from the long-lived scope with each library's default sequential strategy
          (Keryx sequential, Mediator's `ForeachAwaitPublisher`, MediatR's `ForeachAwaitPublisher`, ZeroAlloc.Mediator's sequential
          publish). The awaited operation is the SQLite query, not `Task.Yield`: the query is the realistic await, and a yield would
          measure thread-pool scheduling more than the mediator. Because SQLite completes synchronously, these rows measure each
          library's async-handler path on completed tasks, not overlapping I/O.
        - `RealWorldPublishParallel1`/`5`: the same handlers with each library's parallel strategy. Keryx: `[PublishStrategy(Parallel)]`
          on `ParallelQueryPinged`. Mediator: `NotificationPublisherType = typeof(TaskWhenAllPublisher)`, a generator option fixed per
          assembly (the generated wrapper holds the concrete publisher type), so it is a new subject project,
          `Keryx.Benchmarks.MediatorParallel`, with Mediator's default singleton lifetime and only the `QueryPinged` handlers; its rows
          are named `MediatorSingleton_*`. MediatR: `NotificationPublisherType = typeof(TaskWhenAllPublisher)` in a second container
          (`MediatRSetup.AddMediatRParallelBenchmarks`, the same handlers, no behaviors) publishing the same `QueryPinged` types.
          ZeroAlloc.Mediator: `[ParallelNotification]` on `ParallelQueryPinged` (its generated publish starts every handler, keeps the
          completed ones in place and awaits the rest with `Task.WhenAll`). The baseline starts every handler before awaiting any, with
          no failure aggregation (the floor); with one handler it is the sequential call.
        - Baseline: hand-written handler classes with the same bodies and a publisher class that takes them in its constructor
          (`TypicalPinged5Publisher` and so on, all scoped), resolved from the scope per request or once from the long-lived scope, and
          written as an application would (`async`, awaiting each handler).
        - ZeroAlloc.Mediator's static `Mediator` gets the `QueryPinged` and `ParallelQueryPinged` handlers, which have constructor
          dependencies, from the factories `ZeroAllocSetup.UseStaticFactories` registers, like the SQLite request handler.
    - **`--verify`.** The probe also counts validator calls, repository lookups, SQLite queries and formatted log messages, and a
      real-world benchmark's result is checked by its `Pong` (`ExpectAttribute.Result` for the id, `Name` for the name): `RealWorldPing`
      1 hit; `RealWorldBehaviors` 7 (2 behaviors, 2 messages, validator, handler, lookup; the baseline 5); `RealWorldSqlite` 2 (handler,
      query). A real-world notification handler makes 3 (itself, its lookup or query, its message), so the publish scenarios expect 3 and
      15 hits, the notification-behavior pair 6 and 18 (the behavior and its 2 messages; the baseline, which writes the messages inline,
      5 and 17). A parallel publish's handlers all complete synchronously here, so the counts are exact after the call.
    - **n/a cells**, each checked, not assumed:
        - Mediator singleton in both behavior scenarios: with the singleton lifetime Mediator registers handlers and behaviors as
          singletons, which cannot take the scoped repository and validator. Building that subject's container with the scenario
          (`ValidateOnBuild`) fails with "Cannot consume scoped service 'Keryx.Benchmarks.Common.IPongRepository' from singleton
          'Keryx.Benchmarks.MediatorSingleton.TypicalPingHandler'" (and the same for the validator in `ValidationBehavior`), so the subject
          leaves `TypicalPing` out.
        - ZeroAlloc.Mediator's static `Mediator` in both behavior scenarios. The generated static `Send(TypicalPing)` passes a literal
          `null` as the behaviors' `TState` (read in the generated source; the library's docs say the same), so this subject's behavior
          body, which resolves the logger and the validator from the state, gets no services. The library's
          static-path mechanism for behavior services is an `IPipelineBehaviorStateInitializer`, run by `PipelineBehaviorStateActivation`
          when the container is first used: it hands a process-wide bridge the container, and the bridge opens a new scope for each
          request that needs scoped services (as its validation bridge does). Using it would take a different behavior body
          (`state ?? the bridge's container`, plus that scope) and put a scope creation inside every call of the long-lived scenario,
          unlike every other subject. The mechanism `RealWorldSqlite` uses does not apply: `SetFactory` supplies a handler instance (the
          static `Send` would take a `TypicalPingHandler` factory too), but behaviors are static methods the generated code calls with
          the state, never created through a factory. Pointing a static field of our own at the long-lived scope would work, but it is a
          workaround outside the library's API, so the cell stays n/a.
        - ZeroAlloc.Mediator's static `Mediator` in every scope-per-request scenario (`RealWorldPingScopePerRequest`,
          `RealWorldBehaviorsScopePerRequest`, `RealWorldPublish1ScopePerRequest`/`5` and the behavior pair): the static class has no
          scope to resolve it from.
        - Mediator singleton in `RealWorldPublish1ScopePerRequest`/`5`: the same reason as for `TypicalPing`; its singleton
          notification handlers cannot take the scoped repository, so that subject leaves `TypicalPinged` out.
        - Every library but Keryx in the notification-behavior pair, each checked: Mediator's generated `Publish` goes straight to its
          notification publisher (a `TypicalPinged1` given the `ILogged` marker, which the open `LoggingBehavior` is constrained to,
          still published without it); MediatR's `Publish` hands the handlers to its `INotificationPublisher`, and its pipeline behaviors
          wrap `Send` only (decompiled `Mediator.PublishNotification`); ZeroAlloc.Mediator's generator ignores a
          `[PipelineBehavior(AppliesTo = typeof(TypicalPinged1))]` behavior (the build succeeds and the generated publish never calls
          it), its behaviors have the request shape `Handle<TRequest, TResponse, TState>`. A custom notification publisher is a strategy,
          not a behavior, so none is written.
        - Mediator scoped in the parallel pair: one Mediator assembly carries the `TaskWhenAllPublisher`, and its lifetime is the
          default, singleton.
        - Immediate.Handlers in every notification scenario: it has no notifications.
        - MediatR has no typed entry point and Immediate.Handlers no generic one, as in OQ-51.
    - **ZeroAlloc.Mediator's static path with a constructor dependency.** In `RealWorldSqlite` it gets the handler through the library's
      documented factory, `Mediator.Configure(c => c.SetFactory(...))` (`ZeroAllocSetup.UseStaticFactories`), which resolves the transient
      handler from the long-lived scope on every call. ZAM008 (a handler without a parameterless constructor) is suppressed in that
      project for this reason.
    - **Effect on the existing scenarios.** Every container now also registers logging, the repository and the connection (opened in
      setup), and every comparison benchmark's setup builds the two parallel-publish containers too, and the
      logging and validation behaviors join the Mediator scoped and MediatR open behavior lists (their marker constraints exclude every
      other request). The existing scenarios' setup is otherwise unchanged; their README tables were re-run at the commit that adds these
      scenarios (decision 32, "Full benchmark run", at the end).
- **Proposal:** confirm, and add these setup rules to the ADR's Benchmarks section beside OQ-51's, in particular the behavior-scenario
  baseline that does the behaviors' work inline, the singleton connection, the separate notification-behavior pair (so the per-request
  publish compares every library on the same work) and the Mediator parallel assembly. Alternative for the baseline: the handler alone, as in the
  other scenarios, which makes the ratio mostly the cost of logging. Needs a decision.
- **Decision** (owner decision 33, 2026-11-27): confirm the setup as recorded in the interim above, including the behavior-scenario
  baseline that does the behaviors' work inline, the singleton SQLite connection, the separate notification-behavior pair and the Mediator
  parallel project, and add the setup rules to the ADR's Benchmarks section beside OQ-51's. No code changed for it: the rules are in the
  ADR ("Real-world setup rules", after the first scenarios' rules), with the n/a cells and their reasons; the checks behind each n/a cell
  stay recorded here. One detail of the interim changed the same day: the logging behaviors and the baseline read the type name through
  `MessageName<T>` (owner decision 36, OQ-75, below) instead of `typeof(T).Name` and `nameof`.

Folded into the ADR (status; Benchmarks), the brief (Phase 8), the README (Benchmarks) and whats-left.md.

### OQ-73: The verification probe in NativeAOT benchmark builds (2026-11-27)

Every subject's handlers and behaviors call `Probe.Hit()` (`Keryx.Benchmarks.Common`), which counts calls only in a `--verify` run, where
an AppContext switch turns it on. Under the JIT, `Probe.Enabled` is a `static readonly` field that Tier 1 code reads as a constant, so in a
benchmark run `Hit()` compiles to nothing. The NativeAOT compiler has no tiers: it folds a `static readonly` field only when it can run the
class's static constructor at compile time, and `Probe`'s reads the AppContext switch, so a NativeAOT benchmark keeps a static-base
access, a field load and a branch in every handler and behavior call. Every subject makes the same calls in a scenario (the baseline
makes fewer in the behavior scenarios), but the cost is inside every NativeAOT number and grows with the depth. It has not been measured
(this step measured nothing), and the generated code was not inspected, so "not folded" follows from how the compiler preinitializes
statics, not from an observation.

- **Interim:** the probe stays as it is; the NativeAOT run (decision 29) includes it. The NativeAOT numbers decision 32's run put in
  the README (2026-11-27, "Full benchmark run" at the end) include it, and the README says so.
- **Proposal:** compile the probe out of the builds BenchmarkDotNet makes: an MSBuild property (for example
  `KeryxBenchmarksProbe=false`) that `Program.cs` sets in its own environment before BenchmarkDotNet builds, so its JIT and NativeAOT
  builds see it the way they see `KeryxDispatchPadding`, under which `Probe.Enabled` is a `const` `false`; `--verify`, under the JIT and
  in the NativeAOT publish, keeps the switch. Alternative: measure first (the depth-8 scenarios under NativeAOT with and without the
  property) and keep the probe if the difference is within noise. Needs a decision.
- **Decision** (owner decision 34, 2026-11-27): adopt the proposal: compile the probe out of the builds BenchmarkDotNet makes (JIT and
  NativeAOT); `--verify`, under the JIT and in the NativeAOT publish, keeps the AppContext switch. Done:
    - **The property.** `Keryx.Benchmarks.Common.csproj` defines `KERYX_BENCHMARKS_NO_PROBE` when `KeryxBenchmarksProbe` is `false`;
      under it `Probe.Enabled` is `public const bool Enabled = false` and `Probe.Hit()` has an empty body (`#if`, so the probe-on build is
      unchanged). `Probe.EnsureCounting()` replaces `Verification`'s read of `Probe.Enabled`: a `const` read there would make the rest of
      the method unreachable (CS0162, an error here), and it fails a verify run of a probe-less build with a message saying so (checked:
      `KeryxBenchmarksProbe=false dotnet run -- --verify` throws "This build has no verification probe").
    - **Setting it.** `Program.cs` calls `Environment.SetEnvironmentVariable("KeryxBenchmarksProbe", "false")` just before
      `BenchmarkSwitcher` runs, not in `--verify` or `--prototype-disasm`; BenchmarkDotNet's `dotnet restore`, `build` and `publish`
      inherit the environment, where MSBuild reads it as a property, as with `KeryxDispatchPadding`. BenchmarkDotNet 0.15.8 passes
      `ArtifactsPath` and `OutDir` to both toolchains' builds (its build log shows them), so the rebuilt Common, subject and benchmark
      projects go to the generated project's folder, never over the runner's own binaries, which stay probe-on (checked: the runner's
      `bin/Release/net10.0/Keryx.Benchmarks.Common.dll` and its `obj` copy have the same modification time before and after a Dry run).
    - **No probe in the benchmark builds** (checked with `--keepFiles`). JIT (`--filter '*RealWorldPing*' --job Dry`): in the generated
      project's `Keryx.Benchmarks.Common.dll`, `Enabled` is `.field public static literal bool Enabled = bool(false)`, `Hit` is a single
      `ret` and `Probe` has no static constructor; the runner's own build has `static initonly bool Enabled`, a `Hit` that loads it and
      branches around `Interlocked.Increment`, and a `.cctor` that reads the switch. NativeAOT (`--runtimes nativeaot10.0`, the same filter,
      with `StripSymbols=false` and `IlcGenerateMapFile=true` in the environment, against the `--verify` publish built with the same two
      properties): in the `--verify` binary `Probe` has a static constructor and a `__GetNonGCStaticBase` helper, and the baseline's
      `PingHandler.Handle` (128 B of code) starts with the class-initialization check (a load and a branch to that helper), then loads
      `Enabled` and branches around an atomic add; in the benchmark binary neither the constructor nor the helper exists, and
      `PingHandler.Handle` is 80 B: the `Pong` allocation and the return.
    - **`--verify` still counts.** JIT net10.0 and net11.0: 238 passed; the NativeAOT publish: 215 passed, 23 n/a. Full Dry runs pass:
      JIT 271 benchmarks, NativeAOT 242.
    - **Enforced on every run** (review finding, after the inspection above). The inspection proves one build; a BenchmarkDotNet
      upgrade, an MSBuild change or a toolchain that reuses the runner's probe-on binaries would bring the probe back silently, since the
      probe-on build runs the same benchmarks without error. `Probe.IsCompiledOut()` (a method, not a `const`, so its callers have no
      unreachable code) is true only under `KERYX_BENCHMARKS_NO_PROBE`, and `ComparisonBenchmark.Setup()`, the `[GlobalSetup]` every
      comparison benchmark shares, throws `InvalidOperationException` ("This benchmark build carries the verification probe;
      KeryxBenchmarksProbe=false did not reach BenchmarkDotNet's build.") unless it is, so both CI Dry jobs (JIT and
      `--runtimes nativeaot10.0`) now enforce the guarantee on every pull request. `--verify`, which runs the probe-on build, calls
      `CreateSubjects()` (what `Setup()` does after the check) instead. `--inProcess` measures the runner's own probe-on build, so it fails
      too, deliberately: its numbers would include the probe. Checked: full Dry runs pass (JIT 271 benchmarks, NativeAOT 242), `--verify`
      passes (238 under the JIT, net10.0 and net11.0; 215 and 23 n/a in the NativeAOT publish), and `--filter '*RealWorldPing.*' --job Dry
      --inProcess` fails with that message.

    Measured in decision 37's run ("Full benchmark run", above): under NativeAOT, Keryx's typed `Send` with a synchronous handler
    measures 1.40 to 1.41 ns at depths 0 to 8 (1.59 to 2.67 ns in decision 32's run, with the probe), `IMediator` 3.10 to 3.17 ns (3.26
    to 5.19 ns) and the direct call 1.34 to 1.35 ns (1.49 to 1.52 ns).

Folded into the ADR (status; Benchmarks), the brief (Phase 8), the README (Benchmarks) and whats-left.md.

Owner decision 62 (OQ-89, 2026-11-29) removed the probe's calls too, not only its body: `Probe.Hit()` and `Probe.Hit(int)` are
`[Conditional("KERYX_BENCHMARKS_PROBE")]`, a symbol `test/benchmark-subjects/Directory.Build.props` defines unless
`KeryxBenchmarksProbe=false`, and that symbol replaced `KERYX_BENCHMARKS_NO_PROBE`; the property, the runner's setting of it,
`IsCompiledOut()` and the guard are as above.

### OQ-75: Type names in the benchmark behaviors' log messages under NativeAOT (2026-11-27)

Every subject's real-world logging behavior reads the message type's name with `typeof(TRequest).Name` (Keryx's notification behavior
with `typeof(TNotification).Name`) for its two messages, while the baseline, which does the behaviors' work inline (OQ-72), writes
`nameof(TypicalPing)`. Under the JIT a type's name is cached and the read allocates nothing; under NativeAOT every read allocates a new
string: a probe (`typeof(TypicalPing).Name` in a shared generic method, 1,000 reads) measured 0 B per read under the JIT and 48 B
published with NativeAOT. Two reads per request or publish make Keryx's NativeAOT behavior rows 96 B larger than its JIT rows in decision
32's run (`RealWorldBehaviors` 520 to 616 B, `RealWorldBehaviorsScopePerRequest` 1,408 to 1,504 B,
`RealWorldPublishBehavior1ScopePerRequest` 712 to 808 B), and the same reads are in the other libraries' behavior rows, but not in the
direct call's. Under NativeAOT, those rows' distance from the direct call therefore includes two string allocations that belong to the
benchmark code, not to the library.

- **Interim:** as measured; the README's NativeAOT section says so.
- **Proposal:** read the name once per type, the same way in every subject and in the baseline: a `MessageName<T>` static class in
  `Keryx.Benchmarks.Common` (`public static readonly string Value = typeof(T).Name;`) that every logging behavior, and the baseline with
  its concrete types, passes to `RequestLog`, so no row allocates for it under either runtime; then re-run the behavior rows under
  NativeAOT. Alternative: keep `typeof(T).Name` and read it in the baseline too, so every row pays the same. Needs a decision.
- **Decision** (owner decision 36, 2026-11-27): adopt the proposal. `MessageName<T>` (`Keryx.Benchmarks.Common/MessageName.cs`,
  `public static readonly string Value = typeof(T).Name`) is what every real-world logging behavior passes to `RequestLog`: Keryx's request
  and notification behavior methods, Mediator scoped's, MediatR's, Immediate.Handlers' and ZeroAlloc.Mediator's
  (`MessageName<TRequest>.Value`, `MessageName<TMessage>.Value`, `MessageName<TNotification>.Value`), and the baseline with its concrete
  types (`MessageName<TypicalPing>.Value` in `TypicalPingHandler`, `MessageName<TypicalPinged1>.Value` and
  `MessageName<TypicalPinged5>.Value` in the two logged publishers), so no row allocates for the name under either runtime. The strings
  are the same as before, so `--verify`'s results and hit counts are unchanged (238 passed under the JIT, 215 and 23 n/a in the NativeAOT
  publish). Measured in decision 37's run ("Full benchmark run", above): under NativeAOT Keryx's behavior rows allocate what they
  allocate under the JIT (`RealWorldBehaviors` 520 B, `RealWorldBehaviorsScopePerRequest` 1,408 B,
  `RealWorldPublishBehavior1ScopePerRequest` 712 B and `5` 1,488 B; 96 B more each in decision 32's run), and the other libraries'
  behavior rows are 96 B smaller than then.

Folded into the ADR (status; Benchmarks), the README (Benchmarks) and whats-left.md.

### OQ-76: `ValidateOnBuild` no longer reports a singleton that injects `IMediator`, `ISender` or `IPublisher` (2026-11-27)

**Superseded in part** (2026-11-28) by owner decision 46 ("The mediator is transient over a scoped state", at the end): the trade-off
stays accepted and documented, as MediatR's is, with no generator warning, but it changes shape. A singleton that injects `KeryxMediator`,
`IMediator`, `ISender` or `IPublisher` now passes `ValidateOnBuild` and is resolved: it gets a mediator over the root provider. Under
`ValidateScopes` its first call that needs a pipeline context throws ("Cannot resolve scoped service '…KeryxMediator+__KeryxScopeState'
from root provider"), while calls through pipelines without a context run. The pinning test is now
`HostRuntimeTests.A_Singleton_Taking_A_Mediator_Fails_At_Its_First_Pipeline_Context`. The history follows.

Decision 35 (OQ-74, Decided) makes the three interfaces transient factories that forward to the scoped `KeryxMediator`. With the scoped
forwarders, a singleton that injects one of them was rejected when the provider was built with `ValidateOnBuild`: "Cannot consume scoped
service 'IMediator' from singleton '…'". `ValidateOnBuild` cannot see inside a factory, so with the transient forwarders the provider
builds, and with `ValidateScopes` the singleton fails the first time it is resolved, with the less direct "Cannot resolve scoped service
'…KeryxMediator' from root provider". A probe (Microsoft.Extensions.DependencyInjection 10.0.15, `ValidateScopes` and `ValidateOnBuild`
on, a scoped class, a scoped or transient forwarding factory for its interface and a singleton that takes the interface) showed both
outcomes. ASP.NET Core turns both options on in the Development environment, as do the sample host and the benchmark subjects, so a
hosted service or other singleton that injects `IMediator` now passes the startup check, and one resolved lazily fails later. Without
validation nothing changes: the singleton captures the root provider's mediator either way. Resolving an interface from the root still
throws under `ValidateScopes`. MediatR registers its `IMediator`, `ISender` and `IPublisher` transient by default, with the same effect.
Neither OQ-74 nor decision 35 named this trade-off.

- **Interim:** the transient forwarders as decided; the caveat is in the ADR (DI registration) and the README (Hosts), and
  `HostRuntimeTests.A_Singleton_Taking_A_Mediator_Interface_Passes_Build_Validation_And_Fails_When_Resolved` pins it: with
  `ValidateScopes` and `ValidateOnBuild` the provider builds, and resolving a singleton that takes `IMediator`, `ISender` or `IPublisher`
  throws `InvalidOperationException` naming `KeryxMediator`.
- **Proposal:** accept the trade-off, as MediatR does, and keep the caveat documented. Alternative: have the host generator report a
  singleton consumer where it can see one (a `services.AddSingleton<T>()` in the host whose `T` takes one of the interfaces), as a
  warning; it cannot see registrations made elsewhere or by reflection. Needs a decision.
- **Decision** (owner decision 38, 2026-11-27): accept the trade-off, documented, as MediatR does. No generator warning and no code
  change: the caveat stays in the ADR (Generated host, DI registration, now stating that the trade-off is accepted) and the README
  (Hosts), and `HostRuntimeTests.A_Singleton_Taking_A_Mediator_Interface_Passes_Build_Validation_And_Fails_When_Resolved` keeps pinning
  it.

Folded into the ADR (status; DI registration), the brief (the host), the README (Hosts) and whats-left.md.

### OQ-77: BenchmarkDotNet cannot measure the direct call's NativeAOT `Publish` to one handler (2026-11-27)

Decision 37's NativeAOT run ("Full benchmark run", at the end) could not measure `PublishTo1.Baseline` with the README's job. With the
verification probe compiled out (decision 34, OQ-73) the benchmark, `B.Handlers.Publish(_baseline)`, is a call to a handler that returns
`default`. BenchmarkDotNet 0.15.8's pilot stage measured its first 16 calls as 0 ns (`WorkloadPilot 1: 16 op, 0.00 ns`, below the
clock's resolution) and threw `System.OverflowException` ("Negating the minimum value of a twos complement number is invalid.") in
`EnginePilotStageSpecific.GetShouldRunIteration`; the benchmark process exited with code 255, the class's eight other benchmarks ran, the
report shows the row as NA and the run exits 1. Decision 32's run measured it (0.17 ns, with the probe's field load and branch in the
call), and so does the JIT (0.01 ns; there the pilot read 1,125 ns for its first 16 calls). CI does not see it:
`--job Dry` runs one invocation and no pilot. So a full NativeAOT run of `--filter '*Comparison*'` with the README's settings now fails
on this one benchmark.

- **Interim:** the README's cell comes from a run of that benchmark alone with `--invocationCount 160000000`, which skips the pilot
  (decision 32's pilot chose 158,640,064 calls per iteration for it), the rest of the job unchanged: 0.06 ns, 0 B. The other eight rows
  are from the class's run with the README's job, and the README says so.
- **Proposal:** have `Program.cs`'s config give NativeAOT jobs of `PublishTo1.Baseline` a fixed invocation count (the README's job
  otherwise), so a full run measures every benchmark with no manual step and exits 0, and say so in the README. Alternative: keep the
  manual step, documented, until a BenchmarkDotNet release handles a 0 ns pilot measurement. Needs a decision.
- **Decision** (owner decision 39, 2026-11-27): adopt the proposal. `Program.cs`'s config gives the NativeAOT job of
  `PublishTo1.Baseline` a fixed invocation count, 160,000,000 calls per iteration (about what decision 32's pilot chose), the README's job
  otherwise, so a full NativeAOT run of `--filter '*Comparison*'` measures every benchmark with no manual step and exits 0. Done:
    - **How.** BenchmarkDotNet 0.15.8 has no hook that changes one case's job, but `BenchmarkConverter` passes every case of a type
      through the config's orderer (`IOrderer.GetExecutionOrder`) before the cases are built and run. `Comparison/FixedInvocationCount.cs`
      is that orderer (`Program.cs`: `.WithOrderer(FixedInvocationCount.Instance)`), wrapping `DefaultOrderer`: it replaces the one case
      whose descriptor is `PublishTo1.Baseline`, whose runtime is `NativeAotRuntime`, whose run strategy is `Throughput` and whose job sets
      no invocation count, with the same case on `job.WithInvocationCount(160_000_000)`. The default logical group key includes the job's
      display text, so the replacement alone would be a group of its own and the class's other rows would have no baseline; the orderer
      therefore computes the logical group keys, the highlight keys and the summary order from the original cases and maps them back,
      which keeps the row in its class's group, in its declared place, as the baseline. A JIT job, the Dry job (`ColdStart`, one
      invocation, no pilot) and a job with `--invocationCount` given are left as they are, as is every other benchmark. The invocation
      count goes into the job the generated benchmark program runs, not into the build, so the case stays in the class's NativeAOT build.
    - **Proof run** (2026-11-27 at 23:58, from the working tree with this change, on the machine and SDK of decision 37's run):
      `--filter '*Comparison.PublishTo1.*' --runtimes nativeaot10.0` with the README's settings (IterationCount=15, IterationTime=200ms,
      LaunchCount=1, WarmupCount=5). The script waited until no dotnet-related process was busy (three samples 10 s apart) and a watcher
      sampled every 3 s for a busy build, test or benchmark process outside its own process tree: none during the run. Exit 0, 1 min 47 s,
      9 benchmarks. The Baseline row: `InvocationCount` 160000000 (the other rows `Default`), 0.0427 ns, error 0.0062 ns, 0 B, ratio 1.02
      (the mean of the per-iteration ratios against itself; the other rows' ratios are against it, so the group holds); each of its 15
      iterations ran 160,000,000 calls in 187.6 to 190.5 ms, 5.7 to 8.6 ms after the overhead is subtracted. BenchmarkDotNet flags the
      row as indistinguishable from an empty method (`ZeroMeasurement`) and possibly bimodal. The other eight rows had their pilot-chosen
      counts (for example Keryx's typed overload 124,732,064 calls, 0.50 ns). The whole suite was not run again: every other class ran
      with the README's job in decision 37's run, and nothing else in it changed.
    - **JIT and Dry unaffected.** Dry runs of `PublishTo1` (`--job Dry`) under the JIT and with `--runtimes nativeaot10.0` both exit 0,
      the Baseline running `1 op` with the Dry job's characteristics and no `InvocationCount`. A JIT job never matches (the runtime test);
      decision 37's JIT run measured the row with the pilot.
    - **README.** The NativeAOT cell is the proof run's 0.04 ns (0.06 ns in decision 37's run, from the separate run with
      `--invocationCount 160000000` this replaces); the class's other cells stay decision 37's. The run instructions drop the separate
      step, and the NativeAOT caveat says the runner sets the count. Build, the 1,576 tests and `--verify` (238 under the JIT, net10.0 and
      net11.0) pass. The reports are in the session scratchpad, `oq77/aot-measured-1` (with `run.log`), `oq77/dry-jit` and `oq77/dry-aot`.

Folded into the ADR (status; Benchmarks, NativeAOT), the brief (Phase 8), the README (Benchmarks) and whats-left.md.

### The mediator is transient over a scoped state (2026-11-28)

Owner decisions 46 and 47, with 48 (the deep dive into ZeroAlloc.Mediator's lead with a scope per request, its "Rank 6 D" and "Rank 5 E").

- **Decision 46** (owner; it reverses decision 35's same-instance guarantee, OQ-74): `KeryxMediator` becomes a small transient object,
  the provider that resolved it and a lazily resolved reference to the scope's state; a generated scoped `__KeryxScopeState` holds the
  pipeline contexts and is resolved from the mediator's provider by the first call that needs a context (thread-safe, one state per scope,
  one context per pipeline per scope as before). `IMediator`, `ISender`, `IPublisher` and `KeryxMediator` are registered transient as
  `sp => new KeryxMediator(sp)`, with no forwarder hop. Accepted: mediator identity is per resolve, contexts stay per scope, and a
  singleton that captures the mediator fails at its first context use under `ValidateScopes` (OQ-74 and OQ-76 carry superseded notes).
- **Decision 47** (session, no behavior change): bound the state's size with a few write-once slots and an overflow, or chunked pages,
  chosen by measurement; keep one field per pipeline if that regresses the long-lived rows beyond noise, and record why.
- **Decision 48**: verify the bytes exactly and measure the targeted rows on a quiet machine against decision 37's run
  (`bench-final-2/jit` in the session scratchpad).

Done:

- **Generated code** (`HostEmitter`, `HostEmitter.Streams`, `HostEmitter.Notifications`; `CodeWriter.AggressiveInliningAttribute`).
  `KeryxMediator` has two fields, `__serviceProvider` and `__state` (`__KeryxScopeState?`; a host without a pipeline that has a context
  has neither the field nor the state). Each pipeline with a context gets an accessor, `[MethodImpl(AggressiveInlining)] __GetPipelineN()`
  (`__GetStreamPipelineN`, `__GetNotificationN`): `var state = Volatile.Read(ref __state) ?? __ResolveState();` then
  `Unsafe.As<__PipelineN?>(Volatile.Read(ref state.__pipelineN)) ?? __CreatePipelineN(state)`; the non-inlined `__CreatePipelineN(state)` is
  `Unsafe.As<__PipelineN>(Interlocked.CompareExchange(ref state.__pipelineN, new __PipelineN(__serviceProvider), null) ??
  state.__pipelineN)`, the exchange the mediator's own field had before. The non-inlined `__ResolveState()` resolves the state with
  `GetRequiredService<__KeryxScopeState>(__serviceProvider)` and keeps it with `Volatile.Write` (two callers of one mediator store the same
  scoped instance). `__KeryxScopeState` is an `internal sealed` class nested in the mediator, with one `public object? __pipelineN` field
  per pipeline with a context (requests, then streams, then notifications): `AddKeryx()` must name it, and the context classes are
  private, so the fields are `object` and the accessor reinterprets them with `Unsafe.As` (each field only ever holds its own context).
  `AddKeryx()` registers `TryAddTransient(sp => new KeryxMediator(sp))`, the same for `IMediator`, `ISender` and `IPublisher`, then, when
  the host has a pipeline with a context, `TryAddScoped(sp => new KeryxMediator.__KeryxScopeState())`; the handler registrations are
  unchanged. Neither the mediator nor the state is disposable, so the container tracks neither; the state is the scope's one entry for
  Keryx.
- **Layout (decision 47), by measurement: one field per pipeline.** The slot cache was implemented first (four `object?` slots taken in
  order of first use, an accessor that type-tests each slot in turn, a non-inlined create method that offers the context to the state's
  `Add`, which keeps the first context of each type in the first free slot, and an overflow array indexed by pipeline position for a host
  with more than four, allocated with `Interlocked.CompareExchange` on first need) and passed the same tests, the two-pipelines-racing
  test included. It saved 40 B per scope that uses a context in the benchmark host (a 56 B state against 96 B), but regressed the
  long-lived generic `Send` with behaviors by 2 to 4 ns in every round (below), so decision 47's rule keeps the per-field layout. The
  bound that decision 47 wanted is OQ-78 (open). The emitted per-field code is the measured variant's, token for token, except the field
  names and the state's summary (checked by diffing the benchmark host's generated mediator, emitted from the per-field variant's
  source and from the final tree: `rework-scope/state/final/generated-mediator.diff`, whose only changes are the ten `SlotN` fields
  renamed `__pipelineN`, `__streamPipelineN` and `__notificationN` in the accessors, the create methods and the state, and the state's
  summary).
- **Bytes, exact** (BenchmarkDotNet's allocation counts, from its `// GC:` lines, total bytes over total operations, and
  `HostAllocationTests`). Per scope in the benchmark host, before, then per field (kept), then the slot cache: `RealWorldPingScopePerRequest`
  (no context, so no state) 448, 192, 192 B, typed and `IMediator`, against ZeroAlloc.Mediator's 208 B and the direct call's 368 B: the
  scope (128 B), a 32 B mediator and the 32 B `Pong`; the mediator no longer takes a scope entry (184 B of the scope's first resolved-services
  arrays) and is 32 B instead of 104 B. With a context: `RealWorldBehaviorsScopePerRequest` 1,408, 1,432, 1,392 B;
  `RealWorldPublish1ScopePerRequest` 560, 584, 544 B; `RealWorldPublish5ScopePerRequest` 1,336, 1,360, 1,320 B;
  `RealWorldPublishBehavior1ScopePerRequest` 712, 736, 696 B; `RealWorldPublishBehavior5ScopePerRequest` 1,488, 1,512, 1,472 B, typed and
  `IMediator` alike: the 72 B the mediator saves, against a 96 B state (16 B and ten fields) that takes the scope entry the mediator had.
  The long-lived rows allocate what they allocated (0 B for `PublishTo1`/`5` and `SendSyncDepth0`/`8`, 32 B for `RealWorldPing`, 520 B for
  `RealWorldBehaviors`, all of it the `Pong` and the behaviors' work), and `HostAllocationTests.Synchronous_Sends_Allocate_Nothing_After_Warm_Up`
  still measures 0 B for every scenario.
- **Time** (JIT, BenchmarkDotNet 0.15.8, Apple M4 Max, .NET 10.0.15, the README's job: IterationCount=15, IterationTime=200ms,
  LaunchCount=1, WarmupCount=5; `before` from a clean `git archive` of 2c97e91, the variants from the working tree). Typed, then `IMediator`:
  `RealWorldPingScopePerRequest` 55.4 and 67.4 ns before, 29.9 and 34.8 ns now (the direct call 49.2 ns, ZeroAlloc.Mediator 52.2 ns);
  `RealWorldBehaviorsScopePerRequest` 322 and 331 ns, now 336 and 339 ns; `RealWorldPublish1ScopePerRequest` 162 and 168 ns, now 174 and
  180 ns; `RealWorldPublish5ScopePerRequest` 555 and 572 ns, now 579 and 566 ns; `RealWorldPublishBehavior1ScopePerRequest` 247 and 252 ns,
  now 254 and 265 ns; `RealWorldPublishBehavior5ScopePerRequest` 651 and 670 ns, now 639 and 646 ns. A scope that uses one context pays one
  more container call (the state's resolve, about 7 to 13 ns), as the deep dive predicted; one that uses none saves the mediator's scope
  entry and, through `IMediator`, the forwarder. Long-lived: `RealWorldBehaviors` 121.9 and 126.5 ns before, 122.2 and 124.8 ns now (means
  of three interleaved rounds; the slot cache 121.4 and 128.5 ns); `RealWorldPing` 2.32 and 6.47 ns, now 2.25 and 5.80 ns; `PublishTo1`
  0.56 and 3.85 ns, now 0.46 and 3.30 ns; `PublishTo5` 0.51 and 3.27 ns, now 0.37 and 3.20 ns; `SendSyncDepth0` 0.00 and 2.76 ns, now 0.00
  and 2.43 ns; `SendSyncDepth8` 0.53 and 3.01 ns, now 0.52 and 2.73 ns. No long-lived row regressed beyond noise; only `RealWorldBehaviors`,
  of these, reads a context (the others' handlers are static). Decision 37's run (`bench-final-2/jit`) measured the before rows within 1 to
  15 ns of this session's before run (for example `RealWorldPingScopePerRequest` 55.1 and 67.9 ns, `RealWorldBehaviors` 126.5 and 132.9 ns).
- **How it was measured** (decision 48's rule). A script sampled `ps` every 5 s and started a run only after 35 s with no busy
  dotnet-related process outside its own process tree (MSBuild, the compiler server, test hosts, benchmark processes, language servers),
  then sampled every 3 s during the run and logged any busy one with the benchmark it overlapped. MSBuild node reuse and the MSBuild and
  compiler servers were off for the benchmark builds. This machine's Keryx language server woke for about 25 s after each BenchmarkDotNet
  build: in the first runs of the two variants it overlapped the three `PublishTo1` rows, and a short MSBuild node and compiler-server burst
  outside the script's tree overlapped the slot cache's `RealWorldPublish5ScopePerRequest` ZeroAlloc.Mediator row and `SendSyncDepth8` typed row;
  those rows were measured again, and the re-runs and the three interleaved `RealWorldBehaviors` rounds started with a scratch-only
  benchmark whose 45 s `[GlobalSetup]` absorbed the language server's burst (no busy sample outside it). The before run had no overlap.
  Every number above is from a run with no overlap. `--verify` passed (238 under the JIT) on each variant under net10.0 and net11.0 and
  on the final tree under both (the logs are named in the last bullet).
- **Tests** (1,582, both target frameworks). `HostRuntimeTests.AddKeryx_Registers_Transient_Mediators_Over_One_Scope_State` replaces
  `AddKeryx_Registers_One_Scoped_Mediator_Behind_Every_Interface`: the four service types are transient factories and the state and the
  handlers scoped; every resolve is a new `KeryxMediator`, the mediators of one scope share its state (the same `__state` reference) and so
  its contexts (the same handler identity whichever mediator uses the pipeline first, also for a mediator resolved afterwards), another
  scope has its own; from the root a mediator resolves, a pipeline without a context runs, and one with a context throws naming
  `__KeryxScopeState` under `ValidateScopes`. `A_Singleton_Taking_A_Mediator_Fails_At_Its_First_Pipeline_Context` replaces
  `A_Singleton_Taking_A_Mediator_Interface_Passes_Build_Validation_And_Fails_When_Resolved` (OQ-76). The `Inspect` handler reports that its
  injected `IMediator`, `ISender` and `IPublisher` (and the one it resolves itself) are `KeryxMediator` instances instead of the same
  instance. `HostAllocationTests.A_Mediator_Adds_Only_Itself_To_A_Scope_And_Shares_The_Scope_State` replaces
  `Resolving_An_Interface_In_A_New_Scope_Allocates_The_Same_As_Resolving_The_Mediator`: over 1,000 scopes, resolving any of the four adds
  exactly a four-pointer mediator (32 B) to an empty scope, four resolves add four, a send or publish through any of them allocates the
  same, and a second mediator that sends or publishes in the scope adds only itself. `HostConcurrencyTests` keeps its 16-caller race,
  now spread over four mediator instances of the scope, and adds `Pipelines_Racing_In_One_Scope_Each_Keep_One_Context`: six pipelines
  with a context first used at once by 24 callers through four mediators, in each of 50 scopes, so pipelines race each other for the state
  and callers race for each context; every pipeline ends with one identity, a different one per pipeline, the state's field for each holds
  that pipeline's context, and a later mediator reuses them. `Request_Stream_And_Publish_Pipelines_Racing_In_One_Scope_Each_Keep_Their_Own_Context`
  does the same with two request pipelines (and a static one between them), two streams and two publish pipelines, all with a context,
  each first used at once through four mediators in each of 50 scopes, and checks by name that every state field holds its own
  pipeline's context (`__pipelineN` a `__PipelineN`, `__streamPipelineN` a `__StreamPipelineN`, `__notificationN` a `__NotificationN`):
  the fields are `object` read with `Unsafe.As`, so a wrong one would misbehave without throwing. `HostRuntimeTests.Source` gains a stream
  (`CountMe`) and a notification (`SeenBy`) whose handlers inject `Identity`: the lifetime test checks that the mediators of one scope reach
  the same stream and publish contexts, another scope other ones, and that a root mediator of each of the four service types throws naming
  `__KeryxScopeState` for that stream and publish under `ValidateScopes`; the singleton test checks the same for the captured senders'
  stream and the captured `IPublisher`'s publish, next to the publish of a notification without a pipeline, which still runs. The two
  `AddKeryx_Registers_No_*Behaviors` tests list `__KeryxScopeState`.
- **Snapshots.** The 41 Verify snapshots that contain the mediator or `AddKeryx()` change in those parts only (checked line by line: the
  removed lines are the mediator's summary and constructor documentation, its context fields, the `Volatile.Read(ref __pipelineN) ??
  __CreatePipelineN()` reads and the old create methods, and the scoped mediator and forwarder registrations; the added lines are the
  shapes above), the same on both target frameworks. New: `HostGeneratorTests.Should_Give_The_Scope_State_One_Field_Per_Pipeline_With_A_Context`
  (two request pipelines, a stream and a publish pipeline with a context, and one without).
- The reports, scripts and logs are in the session scratchpad, `rework-scope/state/` (`results.md` collects the tables; `before`,
  `perfield`, `slot`, `rerun-*`, `behaviors-*-{1,2,3}`). The `--verify` logs: `perfield/verify.log` and `slot/verify.log` (net10.0, from
  the benchmark runs), `perfield/verify-net11.0.log` and `slot/verify-net11.0.log`, and `final/verify-net10.0.log` and
  `final/verify-net11.0.log` (the final working tree; `run_verify.sh` made the last four); `final/generated-mediator.diff` is the diff of
  the benchmark host's generated mediator between the per-field variant and the final tree (`final/gen-*`).

Folded into the ADR (status; Injected parameters; Generated pipeline shape; Mediator; DI registration; Consequences), the brief (the
host), CONTEXT.md (mediator, pipeline context, scope state), the README (Injected parameters, Hosts, Benchmarks notes) and whats-left.md.

### Handlers are not registered (2026-11-28)

Owner decisions 42, 44 and 45, with 48 (the deep dive into ZeroAlloc.Mediator's lead with a scope per request, its "Rank 1 A" and
"Rank 4 C"; decision 43, "Rank 2 B", which shares a context's services between its handlers and behaviors, is a later step).

- **Decision 42** (owner): `AddKeryx()` registers no handler class, own or referenced. A pipeline or publish context that needs a
  handler object constructs it, `new H(<resolved constructor arguments>)`, with the creation expression and resolution rules the
  `AddKeryx()` factory used. Accepted: the mediator's handler is not a DI instance; a polymorphic notification handler gets one instance
  per context; a user registration of a handler class no longer affects the mediator (swap services, not handler classes).
- **Decision 44** (owner, own handlers only): for handlers the host compiles itself, the handler generator emits a static entry
  (`__keryx_`-prefixed, reserved by KRX015) that takes the injected services as parameters and forwards to the private `Handle` with
  `InvokeAsync`'s return adaptation; the context holds the services and calls it, so no handler object is created. Referenced handlers
  stay on decision 42's construction (no new public surface, no manifest or `FormatVersion` change). The class, its constructor and
  `InvokeAsync` stay. Accepted: the mediator never runs an own handler class's constructor.
- **Decision 45** (owner): a handler class that implements `IDisposable` or `IAsyncDisposable`, directly or through a base type or
  interface, is an error (the next free per-assembly ID, KRX025); the generators skip it like any handler error. Nothing in Keryx
  disposes handler objects.
- **Decision 48**: verify the bytes exactly and measure the targeted rows on a quiet machine against decision 37's run.

Done:

- **Handler partials** (`HandlerEmitter`). In a host, a handler with injected parameters also gets
  `internal static <invoker return type> __keryx_InvokeAsync(<message> request, <type> __keryx_<name>, ..., CancellationToken cancellationToken)`
  (`HandlerAnalysis.StaticEntryName`): its parameters carry the names of the generated fields, so its body is the invoker's call of
  `Handle`, with the same return adaptation (one `WriteInvoker` writes both). It is `internal` whatever the class's accessibility, and only
  a host emits it, so libraries' partials and manifests are unchanged; the generated constructor and the public (or internal)
  `InvokeAsync` stay for unit tests and for referenced use. A static invoker (no injected parameters) gets nothing new.
- **Host model** (`HostHandlerModel.StaticEntry`): true for the host's own handler with injected parameters (`HostModelFactory.CreateHandler`),
  false for a referenced one (`CreateReferencedHandler`) and for a static invoker. `HostComposition.ConstructedHandlers` is gone.
- **Pipeline contexts** (`HostEmitter.WriteHandlerFields`, `HandlerInvocation`). For an own handler the context has one field per
  injected service, `HandlerService{j}` in a request or stream context and `Handler{i}Service{j}` in a publish context (the parameter's
  type), assigned with the resolution `AddKeryx()`'s factory used (`Resolve`: required, optional with the default, keyed, value types by
  type pattern, the unkeyed `IServiceProvider` as the provider itself), and the pipeline calls
  `H.__keryx_InvokeAsync(request, pipeline.HandlerService0, ..., cancellationToken)` (in a publish context, the fields directly). A
  pipeline method without behaviors whose handler takes more than one service reads the context into a local once. For a referenced
  handler the context keeps its `Handler` (`Handler{i}`) field, now `new H(<resolutions>)`, and calls its `InvokeAsync`. Pattern variables
  (`__valueN`) continue after the shared services' numbers and across a publish context's handlers, so a constructor never declares one
  twice (`SharedServiceTests.Should_Give_Every_Value_Type_Resolution_Of_A_Context_Its_Own_Pattern_Variable`). The handler's services are not
  merged with the behaviors' `ServiceN` fields (that is decision 43): a pipeline whose handler and behaviors inject the same service has
  both fields for now. **Superseded** (2026-11-28) by decision 43 ("Handlers and behaviors share a context's services", below): the
  `HandlerServiceN` and `Handler{i}ServiceN` fields are gone, the handlers' services are the context's `ServiceN` fields, and pattern
  variables are numbered by service.
- **Registrations.** `AddKeryx()` registers the four mediator service types and the scope state only; its summary says that handlers
  and behaviors are not registered.
- **KRX025** (`Descriptors.DisposableHandlerClass`, `HandlerAnalysis.DisposableInterface`, reported by `HandlerAnalyzer` among the
  class rules; release tracking, help link `#krx025`): "Handler class '{0}' implements '{1}'; a handler class is stateless and is never
  disposed, so inject the disposable service instead", on the class, in libraries and hosts. The issue is an error, so the handler
  generator skips the handler and the host composes nothing for it. As a safety net for a manifest entry whose class became disposable
  (a base class from a contracts assembly built differently from the one the host references), `CreateReferencedHandler` reports the
  host's KRX034 "does not fit" form ("the class implements 'System.IDisposable', which a handler class may not (KRX025)") and leaves the
  handler out.
- **Bytes, exact** (a `GC.GetAllocatedBytesForCurrentThread` probe over 10,000 calls after 200,000 warm-up calls, the smallest of ten
  repeats, built from a clean `git archive` of 737ffa7 and from the working tree, `rework-scope/handlers/bytes-{before,after}.txt`;
  BenchmarkDotNet's allocation column agrees). Per scope, typed and `IMediator` alike, before then after:
  `RealWorldBehaviorsScopePerRequest` 1,432 then 1,048 B (the report's target, exactly: the handler's scope entry goes, so the scope's
  resolved services stay within their first arrays, 360 B, and the 24 B handler object goes; the 40 B context holds the repository where
  it held the handler); `RealWorldPublish5ScopePerRequest` 1,360 then 880 B (the five handler entries' growth, 360 B, and five 32 B
  handlers go; the context grows from 56 to 96 B, ten service fields where it had five handler fields; with decision 43's sharing two
  fields would remain, 816 B); `RealWorldPublish1ScopePerRequest` 584 then 560 B (the 32 B handler goes, the context grows by 8 B);
  `RealWorldPublishBehavior1ScopePerRequest` 736 then 712 B; `RealWorldPublishBehavior5ScopePerRequest` 1,512 then 1,032 B. Unchanged:
  `RealWorldPingScopePerRequest` 192 B (a static handler), the long-lived rows (`RealWorldPing` 32 B, `RealWorldBehaviors` 520 B,
  `PublishTo1`/`5` 0 B) and every other subject. With 1,000 warm-up calls the probe once measured 120 B more for the `IMediator` row of
  `RealWorldPublishBehavior5ScopePerRequest`, which a longer warm-up removed (a tiering effect of the probe, not of the code). The
  direct call's `RealWorldPublish1ScopePerRequest` row reads 466 to 469 B in the probe and 456 B in BenchmarkDotNet, in both trees.
  `HostAllocationTests.An_Own_Handler_With_Services_Costs_A_Scope_What_A_Behavior_With_Them_Costs` pins the shape: over 1,000 scopes, a
  send whose own handler injects a scoped `Clock` allocates exactly what a send whose behavior injects it allocates.
- **Time** (JIT, BenchmarkDotNet 0.15.8, Apple M4 Max, .NET 10.0.15, the README's job: IterationCount=15, IterationTime=200ms,
  LaunchCount=1, WarmupCount=5; `before` from a clean `git archive` of 737ffa7, `after` from a copy of the working tree, which was not
  committed). Typed, then `IMediator`, before then after: `RealWorldBehaviorsScopePerRequest` 336.7 and 339.7 ns, then 266.1 and
  269.9 ns (the direct call 211.8 and 212.1 ns, ZeroAlloc.Mediator 249.3 and 247.4 ns; the re-run, below); `RealWorldPublish1ScopePerRequest`
  174.1 and 178.1 ns, then 142.6 and 146.5 ns (the direct call 122.5 ns, ZeroAlloc.Mediator 128.2 ns); `RealWorldPublish5ScopePerRequest`
  562.6 and 572.7 ns, then 405.4 and 402.2 ns (the direct call 446.0 ns, ZeroAlloc.Mediator 366.1 ns); `RealWorldPublishBehavior1ScopePerRequest`
  257.6 and 260.4 ns, then 226.4 and 231.9 ns (the direct call 200.2 ns); `RealWorldPublishBehavior5ScopePerRequest` 636.1 and 653.5 ns,
  then 480.5 and 486.3 ns (the direct call 517.8 ns); `RealWorldPingScopePerRequest` (no context) 29.4 and 33.4 ns, then 30.2 and
  33.9 ns. The deep dive predicted about 45 to 58 ns for the behaviors and 130 to 150 ns for the publish to 5 handlers from decision 42
  alone; the measured savings are 71 and 157 ns with decision 44 too. Long-lived, before then after: `RealWorldPing` 2.23 and 5.77 ns,
  then 2.22 and 5.77 ns; `PublishTo1` 0.38 and 3.30 ns, then 0.38 and 3.29 ns (the re-run); `PublishTo5` 0.47 and 3.98 ns, then 0.44 and
  3.23 ns; `SendSyncDepth0` 0.00 and 2.44 ns both; and in three interleaved rounds each (before, after, before, ...):
  `RealWorldBehaviors` typed 120.8, 121.9, 120.2 ns, then 124.0, 122.6, 120.9 ns (errors 0.6 to 1.0 ns; means 121.0 and 122.5 ns;
  the direct call 115.7 and 113.9 ns), `IMediator` 124.8, 127.7, 126.1 ns, then 125.5, 127.5, 126.6 ns; `SendSyncDepth8` typed 0.55,
  0.57, 0.56 ns, then 0.52, 0.78, 0.79 ns, `IMediator` 2.73, 2.74, 2.74 ns, then 2.72, 2.75, 2.75 ns. Of these only `RealWorldBehaviors`
  runs code this change touched (its handler injects the repository: the link now calls the static entry with the context's field
  instead of the handler's `InvokeAsync`); its typed row is 1.5 ns slower on average, beyond the error in the first round only, and its
  `IMediator` row did not move. `SendSyncDepth8`'s pipeline (a static handler) is generated identically before and after, so its
  sub-nanosecond typed difference is layout, not code. Against decision 37's run (`bench-final-2/jit`) the before rows are within
  noise or a few nanoseconds faster (for example `RealWorldPublish5ScopePerRequest` 570.2 and 579.8 ns there).
- **How it was measured** (decision 48's rule). The script of the previous step: it sampled `ps` every 5 s and started a run only after
  35 s with no busy dotnet-related process outside its own process tree (MSBuild, the compiler server, test hosts, benchmark processes,
  language servers), sampled every 3 s during the run and logged any busy one with the benchmark it overlapped; MSBuild node reuse and
  the MSBuild and compiler servers were off for the benchmark builds; no file in the repository was edited during a run (an edit wakes
  this machine's language server). A first before run was stopped when the language server woke on this step's edits. In the full runs
  a compiler-server burst overlapped the before run's `RealWorldBehaviorsScopePerRequest` `IMediator` row and the language server's
  burst after BenchmarkDotNet's build overlapped the after run's three `PublishTo1` rows; both classes were run again in both trees
  (`rerun-before`, `rerun-after`) after a scratch-only benchmark with a 45 s `[GlobalSetup]` that absorbed the burst (no busy sample
  outside it), and so were the six interleaved rounds (`rounds-{before,after}-{1,2,3}`, no busy sample outside the settle benchmark).
  Every number above is from a run with no overlap. `--verify` passed (238 under the JIT) on the working tree under net10.0 and net11.0
  and in both benchmark builds.
- **Tests** (1,606, both target frameworks). `HostRuntimeTests.Contexts_Call_Own_Handlers_Without_Constructing_Them_And_Construct_Referenced_Handlers`:
  a host's own request and notification handlers and a library's, each with a field initializer that counts constructions and
  registrations of all six classes that throw: over two scopes, sending and publishing twice each constructs the own handlers 0 times
  and each referenced one once per scope, the transient service each injects is one per scope and pipeline, and an own handler's public
  constructor and `InvokeAsync` still work. The library's `Fetched` also has an own handler in the host (`OnFetched`, static entry) and
  the library's polymorphic `AnyEventHandler` (on `IEvent`, which `Fetched` and `Refetched` implement), so one publish context holds an
  own handler's services next to two constructed referenced handlers: both logging handlers run in every publish, `OnFetched` is
  constructed 0 times, and `AnyEventHandler` once per publish context per scope (two per scope, four in all), the semantics decision 42
  accepted in place of the one instance per scope that `NotificationRuntimeTests.Notification_Handlers_Are_Registered_And_Resolved_Once_Per_Scope`
  pinned. `SharedServiceTests.Should_Give_Every_Value_Type_Resolution_Of_A_Context_Its_Own_Pattern_Variable` (snapshot): a request
  whose behavior injects `int? limit = null` and whose own handler injects `int retries = 3`, and a library notification with two own
  handlers (`int retries = 3` and `= 4`) and a referenced one (`long? x = null`): the context constructors declare `__value0`, `__value1`
  (and `__value2`) once each, the generated code compiles, and one send and one publish apply each default, or the registered value. `AddKeryx_Registers_Transient_Mediators_Over_One_Scope_State` checks that `AddKeryx()` adds
  exactly the four mediator service types and the state; `PipelineRuntimeTests.AddKeryx_Registers_No_Behaviors` lists no handler;
  `NotificationRuntimeTests.Notification_Handlers_Are_Not_Registered` replaces `..._Are_Registered_And_Resolved_Once_Per_Scope`. The
  context-identity tests (`HostRuntimeTests`, `HostConcurrencyTests`) used transient handler registrations to see each context
  construction; the contexts now resolve the transient `Identity` themselves, so they use the plain registrations, and the concurrency
  test reads the identity from the context's `HandlerService0`. `HostAllocationTests.An_Own_Handler_With_Services_Costs_A_Scope_What_A_Behavior_With_Them_Costs`
  (above). `HandlerAnalyzerTests.KRX025_Disposable_Handler_Class` (direct, through a base class, through an interface, with and without
  injected parameters, a notification handler, in a library and a host: one KRX025 on the class, the message, the help link, no partial;
  in the host, with the host generator running, KRX025 is the only error of the final compilation and the mediator names neither the
  handler nor its request)
  and `KRX025_Disposable_Services_Are_Fine` (injected disposable services, a disposable type beside a static handler);
  `Reports_Every_Rule_With_Its_Message` gains a disposable handler class. `CrossAssemblyTests.KRX034_For_A_Referenced_Handler_Whose_Base_Class_Became_Disposable`.
  `SharedServiceTests.Should_Pass_The_Scope_Provider_To_A_Handler_That_Injects_It`, `CrossAssemblyTests.A_Host_Composes_The_Handlers_Of_Its_Project_References`
  and `CodeWriterTests.Writes_Type_Names_Identifiers_And_Literals_As_The_Models_Hold_Them` assert the resolutions in the mediator instead of
  `AddKeryx()`. `IMediator`'s remarks said the generated implementation is scoped; they now say transient (decision 46's change, missed
  then).
- **Snapshots** (43 changed and one new, the mixed publish context above, the same on both target frameworks, each diff read; `rework-scope/handlers/snapdiff2.txt` and `snapdiff4.txt`).
  Every host snapshot changes `AddKeryx()`'s summary and loses its handler registrations; the contexts of pipelines with an injecting own
  handler hold `HandlerServiceN` (`Handler{i}ServiceN`) fields resolved as the registrations did, and their entries and last links call
  `__keryx_InvokeAsync` (a pipeline method without behaviors whose handler takes two or more services reads the context into a local);
  the context summaries say what they hold ("the services its handler injects"; a publish context whose handlers are all static now
  names only its behaviors' services); the six handler partials of a host gain the static entry (library partials do not change); the
  two `Reports_Every_Rule_With_Its_Message` snapshots change the KRX007 and KRX016 descriptions (no more "a host constructs the class"
  and "AddKeryx() use them"), and the handler one gains KRX025.
- The reports, scripts and logs are in the session scratchpad, `rework-scope/handlers/` (`before`, `after`, `rerun-*`, `rounds-*`,
  `bytes-{before,after}.txt` and the `probe-*` projects, `verify/verify-net{10,11}.0.log`, `test5.log`).

Folded into the ADR (status; Handler classes; Example; Injected parameters; Diagnostics, KRX015 and KRX025 rows; Generated pipeline
shape; Mediator; DI registration; Hosts; Performance contract; Consequences), the brief (handlers, the host, Phase 3 and Phase 4),
CONTEXT.md (invoker and static entry, pipeline context), the README (quick start, handler classes, testing, Hosts, diagnostics,
Benchmarks notes) and whats-left.md. OQ-34 carries a superseded note. A parameter named `InvokeAsync` is OQ-79 (decided by owner
decision 50, at the end).

### Handlers and behaviors share a context's services (2026-11-28)

Owner decision 43, with 48 (the deep dive into ZeroAlloc.Mediator's lead with a scope per request, its "Rank 2 B").

- **Decision 43** (owner): each distinct (service type, key) is resolved once per pipeline context and shared by the context's
  handlers and behaviors: the handlers' constructor (injected) services are folded into the context's `ContextServices` with decision
  9's rules (a required consumer makes it required for all; when all are optional it is resolved once into a nullable field and each
  call site applies its own default) and decision 28's stable numbering. Accepted: a transient dependency is one instance per context,
  shared across a notification's handlers or a request's handler and its behaviors. The ADR is amended (Injected parameters, the
  consequence paragraph), and a test pins a shared transient between a handler and a behavior and between two notification handlers.
- **Decision 48**: verify the bytes exactly and measure the targeted rows on a quiet machine (the publish to 5 handlers per scope was
  projected at about 355 to 375 ns); the long-lived rows must not regress beyond noise.

Done:

- **Model** (`PipelineBehaviors.ShareServices`). It takes the pipeline's behaviors and its handlers as `HandlerConsumer`s (the
  handler's injected parameters, and whether the context reads them on every call: an own handler's static entry) and returns the
  behaviors with their slots, the distinct services, the `ServiceProvider` flag and each handler's slots. A request or stream pipeline
  shares in its handler model (`HostModelFactory.CreateHandler` and `CreateReferencedHandler` pass the handler to
  `PipelineBehaviors.For`), so `HostHandlerModel.ContextServices` now holds the handler's services too and the new
  `HostHandlerModel.ServiceSlots` indexes into it. A publish pipeline shares in the composition, the only place that knows which
  handlers a notification type runs (`HostComposition.NotificationPipelines`): `NotificationPipeline.Services` and `ServiceProvider`
  hold the notification behaviors' and every handler's services, the behaviors' slots are renumbered over that set, and
  `NotificationHandlerPipeline.ServiceSlots` holds each handler's; `HostNotificationModel.ContextServices` stays the notification
  behaviors' own set. `ContextServiceModel.Held` says whether a behavior or a static entry reads the service on every call; a service
  only referenced handlers' constructors take is not held (below). The unkeyed `IServiceProvider` sets the `ServiceProvider` flag only
  for held consumers.
- **Emitter.** The `HandlerServiceN` and `Handler{i}ServiceN` fields are gone: an own handler's static entry receives the context's
  `ServiceN` fields (and `ServiceProvider` for the unkeyed `IServiceProvider`), with each call site's default applied as behaviors'
  are (`pipeline.Service0 ?? 3`); a referenced handler is constructed after the services, `Handler = new H(Service0)`, and a service
  only its constructor takes is a constructor local, `var __service1 = ...;` then `new H(__service1)`, so a referenced handler's context
  is no larger than before (the handler holds the reference); its unkeyed `IServiceProvider` is the constructor's provider. Pattern
  variables are numbered by service (`__valueN` for service N), so a constructor never declares one twice. Fields are declared
  `ServiceProvider`, `ServiceN`, then the referenced handlers'. The context summaries name what they hold ("the services its handler and
  its behaviors inject"; a publish context's summary no longer names behaviors it does not have).
- **Bytes, exact** (the `GC.GetAllocatedBytesForCurrentThread` probe of the previous step: 10,000 calls after 200,000 warm-up calls,
  the smallest of ten repeats; built from a clean `git archive` of 4599b45 and from a copy of the working tree with this step's code,
  which was not committed; `rework-scope/shared/bytes-{before,after}.txt`; BenchmarkDotNet's allocation column agrees). Per scope, typed
  and `IMediator` alike, before then after: `RealWorldPublish5ScopePerRequest` 880 then 816 B (the five handlers' ten fields, a 96 B
  context, become two, 32 B: exactly the 816 B "Handlers are not registered" projected); `RealWorldPublishBehavior5ScopePerRequest`
  1,032 then 960 B (eleven fields, the behavior's logger among them, become two); `RealWorldPublishBehavior1ScopePerRequest` 712 then
  704 B (three fields become two: the handler's logger is the behavior's). Unchanged: `RealWorldPublish1ScopePerRequest` 560 B,
  `RealWorldBehaviorsScopePerRequest` 1,048 B (the handler and the behaviors share no service there: the context holds the repository,
  the validator and the logger either way, now as `Service0` to `Service2`), `RealWorldPingScopePerRequest` 192 B, the long-lived rows
  and every other subject. `HostAllocationTests.A_Service_Shared_In_A_Context_Costs_A_Scope_What_One_Consumer_Costs` pins it over 1,000
  scopes: a send whose handler and behavior inject a scoped `Clock` allocates exactly what one whose handler alone injects it allocates,
  and a publish to two handlers that inject it exactly what a publish to one handler allocates (both failed before: 8 B per scope).
- **Time** (JIT, BenchmarkDotNet 0.15.8, Apple M4 Max, .NET 10.0.15, the README's job: IterationCount=15, IterationTime=200ms,
  LaunchCount=1, WarmupCount=5; `before` from the clean `git archive` of 4599b45, `after` from the copy of the working tree). Typed,
  then `IMediator`, before then after: `RealWorldPublish5ScopePerRequest` 397.3 and 398.1 ns, then 310.5 and 314.3 ns (errors 1 to 2
  ns; the direct call 451.5 and 444.1 ns, ZeroAlloc.Mediator 369.9 and 363.7 ns), and in three interleaved rounds (before, after, ...)
  typed 400.6, 392.8, 400.5 ns, then 306.7, 303.6, 305.5 ns (means 398.0 and 305.3 ns), `IMediator` 396.7, 395.9, 405.9 ns, then
  306.3, 306.1, 313.2 ns, ZeroAlloc.Mediator 364.9 to 368.5 ns in every round: about 93 ns faster, below the deep dive's projection
  of 355 to 375 ns and about 60 ns below ZeroAlloc.Mediator; `RealWorldPublishBehavior5ScopePerRequest` 478.0 and 480.5 ns, then
  380.6 and 389.7 ns (the direct call 514.0 and 510.3 ns); `RealWorldPublishBehavior1ScopePerRequest` 226.4 and 233.5 ns, then 218.9
  and 225.7 ns (the direct call 200.3 and 201.7 ns). Unchanged within noise, as their bytes are: `RealWorldPublish1ScopePerRequest`
  144.5 and 144.4 ns, then 143.3 and 146.2 ns; `RealWorldBehaviorsScopePerRequest` 262.0 and 269.6 ns, then 260.5 and 270.8 ns
  (ZeroAlloc.Mediator 246.4 and 246.9 ns); `RealWorldPingScopePerRequest` 30.1 and 33.2 ns, then 29.3 and 33.5 ns; the async SQLite
  publishes, whose contexts also shrank (`RealWorldPublishAsync1`/`5`, `RealWorldPublishParallel1`/`5`: 1.33 to 1.40 µs and 6.68 to 6.78
  µs both before and after, errors 0.03 to 0.10 µs) and `RealWorldSqlite` (1.27 to 1.28 µs both). Long-lived, before then after:
  `RealWorldPing` 2.22 and 5.78 ns, then 2.23 and 5.75 ns; `PublishTo5` 0.55 and 3.28 ns, then 0.50 and 3.25 ns; `RealWorldBehaviors`
  (its context's fields are renumbered: the repository is `Service0` now) in three interleaved rounds typed 120.2, 122.7, 121.5 ns,
  then 121.3, 121.2, 124.1 ns (means 121.5 and 122.2 ns, errors 0.4 to 1.0 ns; only the third round differs beyond its error),
  `IMediator` 127.2, 128.2, 125.6 ns, then 127.6, 127.4, 125.0 ns. In the full runs `SendSyncDepth0` and `SendSyncDepth8` through
  `IMediator` read 2.52 and 2.72 ns before, 2.99 and 2.88 ns after, and `PublishTo1` typed 0.46 then 0.41 ns, so those three classes ran
  three more interleaved rounds: `SendSyncDepth0` `IMediator` 2.50, 2.51, 3.08 ns before and 3.00, 2.53, 2.49 ns after,
  `SendSyncDepth8` `IMediator` 2.77, 2.76, 2.76 ns and 3.26, 2.72, 2.76 ns, `PublishTo1` typed 0.47, 0.40, 0.48 ns and 0.40, 0.47,
  0.41 ns: each moves between two levels about 0.5 ns apart (0.07 ns for `PublishTo1`) in both trees, from run to run, and their
  pipelines (static handlers) are generated identically before and after, so the differences are layout, not this change. No long-lived
  row regressed beyond noise. Against decision 37's run (`bench-final-2/jit`) the publish to 5 handlers was 570.2 and 579.8 ns and
  1,336 B.
- **How it was measured** (decision 48's rule). The script of the previous steps: it sampled `ps` every 5 s and started a run only
  after 35 s with no busy dotnet-related process outside its own process tree (MSBuild, the compiler server, test hosts, benchmark
  processes, language servers), sampled every 3 s during the run and logged any busy one with the benchmark it overlapped; MSBuild node
  reuse and the MSBuild and compiler servers were off for the benchmark builds; no file in the repository was edited during a run (the
  docs were drafted in the scratchpad and copied in afterwards). Each run started with a scratch-only benchmark with a 45 s
  `[GlobalSetup]` (`AaaSettle`, in the measured copies only) that absorbed the language server's burst after BenchmarkDotNet's build:
  every busy sample of every run fell inside it, so no measured benchmark overlapped anything, and nothing had to be run again for an
  overlap. `--verify` passed (238 under the JIT) in both measured trees and on the final working tree under net10.0 and net11.0.
- **Tests** (1,612, both target frameworks). `SharedServiceTests.Handlers_And_Behaviors_Of_One_Context_Receive_The_Same_Instance_Of_A_Transient`:
  a library's transient `Clock` that numbers its instances, injected by global request, stream and notification behaviors of a host,
  an own request handler, a library request handler (constructed by its context), an own stream handler, two own notification handlers
  and a library one of a library notification: over two scopes, sending, streaming and publishing twice each, every behavior and
  handler of one context receives the same instance on every call in the scope, each context its own, and a new scope new ones.
  `SharedServiceTests.Should_Give_A_Service_A_Handler_And_Its_Behaviors_Share_One_Field` (snapshot): a request whose handler requires
  `IClock` where its behavior takes it optionally and whose behavior requires `IStore` where the handler takes it optionally, with an
  `ILog?` only the handler injects (a held nullable field), a stream and a notification whose handlers (one optional) share `IClock`
  with their behaviors: one field per service, resolved as required where any consumer requires it, no `HandlerService` field.
  `HostAllocationTests.A_Service_Shared_In_A_Context_Costs_A_Scope_What_One_Consumer_Costs` (above). Changed:
  `Should_Pass_The_Scope_Provider_To_A_Handler_That_Injects_It` (the handler's unkeyed provider is the `ServiceProvider` field, its keyed
  one `Service0`), `Should_Give_Every_Value_Type_Resolution_Of_A_Context_Its_Own_Pattern_Variable` (the own handlers' `int` with defaults
  3 and 4 is one optional `Service0` with `?? 3` and `?? 4` at the calls, and the referenced `NotedHandler`'s `int retries = 5` shares it
  as `Service0 ?? 5`; the referenced handlers' `long?` is one constructor local, passed bare to `NotedHandler` (default `null`) and as
  `__service1 ?? 6` to `NotedLimitHandler`; with nothing registered each consumer gets its own default, with services registered every
  one gets the registered value),
  `CrossAssemblyTests.A_Host_Composes_The_Handlers_Of_Its_Project_References` (`Handler = new global::Orders.CreateOrderHandler(Service0);`,
  the `IJournal` it shares with the `Journaled` behavior) and `HostConcurrencyTests` (reads the identity from `Service0`).
- **Snapshots** (18 changed and one new, the same on both target frameworks, each diff read; `rework-scope/shared/snapdiff1.txt` and
  `snapdiff2.txt`). The request, stream and publish depth snapshots, `Should_Generate_The_Mediator_And_AddKeryx`,
  `Should_Give_The_Scope_State_One_Field_Per_Pipeline_With_A_Context`, `Should_Generate_Publish_Pipelines` and
  `Should_Give_Every_Value_Type_Resolution_Of_A_Context_Its_Own_Pattern_Variable`: `HandlerServiceN`/`Handler{i}ServiceN` become
  `ServiceN` (one field where a handler and a behavior, or two handlers, shared a service), the calls of the static entries pass them
  (with call-site defaults for all-optional services, as the `Lookup` handler's `int retries = 3` and `Mode` now do), the contexts' summaries
  change, and the publish summaries without behaviors no longer mention them. Nothing else changes (registrations, handler partials,
  dispatch).
- The reports, scripts and logs are in the session scratchpad, `rework-scope/shared/` (`before`, `after`, `rounds-{before,after}-{1,2,3}`,
  `sync-{before,after}-{1,2,3}`, `compare-full.md`, `bytes-{before,after}.txt` and the `probe-*` projects, `verify-{before,after}`,
  `benchhost-gen.diff`, the generated benchmark host code before and after, `test5.log` and the final logs).

Folded into the ADR (status; Injected parameters, Shared services and the consequence paragraph; Behavior methods; Generated pipeline
shape; Mediator; Performance contract; Consequences), the brief (the host summary, Phase 4's shared services), CONTEXT.md (pipeline
context), the README (Behavior methods, Hosts, the Benchmarks notes) and whats-left.md. Decision 9's entry ("A pipeline context resolves
each shared service once") carries an extended note and "Handlers are not registered" a superseded note on its fields. No new open
question.

### Publish to 25, 50 and 100 handlers (2026-11-28)

Owner decision 41 (2026-11-27), with decision 48's note (2026-11-28): the comparison suite publishes to 25, 50 and 100 notification
handlers, beside 1 and 5, in three scenario families, for every subject with a publish API: the sync publish from the long-lived scope
(`PublishToN`), the real-world publish per request scope (a repository lookup and a log message per handler, and Keryx's variant with
the notification logging behavior), and the async publish to handlers that await the SQLite query, sequential and parallel. `--verify`
counts them; the README's tables get them after a measured run. Decision 48: they can share the benchmark host once its state size is
bounded (decision 47); confirm that the existing Keryx rows do not change because of them.

Decision 47's bound did not land (OQ-78, open: one field per pipeline with a context), so, by OQ-78's interim, the fan-out
notifications are not in `Keryx.Benchmarks.KeryxHost`: their twelve pipelines with a context would have added 96 B to every Keryx
scope-per-request row there, and their fifteen notification types would have been added to its generic `Publish` dispatch. They are in
projects of their own, one per library and configuration, for every library, so no subject's existing generated code changes (Mediator's
generic `Publish`, for example, is a type switch over every notification of its assembly) and every library's fan-out rows come from an
assembly that holds only the fan-out notifications. What was done:

- **Subjects.** Seven projects, `test/benchmark-subjects/Keryx.Benchmarks.FanOut.{Baseline, KeryxHost, MediatorScoped,
  MediatorSingleton, MediatorParallel, MediatRHandlers, ZeroAllocMediator}`, each `FanOut.cs` written by
  `test/benchmark-subjects/GenerateFanOut.cs`, a file-based C# program (`dotnet run --file test/benchmark-subjects/GenerateFanOut.cs`;
  `-- --check` fails when a file differs from what it writes, and CI's benchmark Dry job runs it so). It writes the messages and the
  handler classes (`Handler001` to `Handler100`) of every subject from one list, with the bodies of the 1 and 5 handler scenarios
  (`Probe.Hit()` for the sync publish, `PingedWork.Lookup` and `PingedWork.QueryAsync` for the real-world ones), each library's setup,
  the baseline's handler and publisher classes (a publisher takes its handlers in its constructor; the sync baseline keeps its non-async
  path with an `async` fallback), and the fan-out Keryx host's notification logging behavior (the body of
  `Keryx.Benchmarks.KeryxHost.LoggingBehavior`'s). Each project's configuration is its 1 and 5 handler counterpart's: Keryx a host with
  `KeryxHost` true; Mediator scoped, singleton, and singleton with `TaskWhenAllPublisher`; MediatR's default container and a second one
  with `TaskWhenAllPublisher`; ZeroAlloc.Mediator's defaults, with `SetFactory` for the async handlers of the static path.
- **Scenarios.** Fifteen classes in `test/Keryx.Benchmarks/Comparison/FanOutBenchmarks.cs`, written by the same program:
  `PublishTo{25,50,100}`, `RealWorldPublish{25,50,100}ScopePerRequest`, `RealWorldPublishBehavior{25,50,100}ScopePerRequest`,
  `RealWorldPublishAsync{25,50,100}` and `RealWorldPublishParallel{25,50,100}`, with the subjects and the n/a cells of their 5 handler
  counterparts. They derive from `FanOutBenchmark` (hand-written), for which `Subjects` also builds the fan-out containers; no other
  scenario builds them, so the other classes' setup is what it was. `[Expect]`: `Hits = N` for the sync publish, `3N` for the
  per-request, async and parallel publishes (each handler, its lookup or query, its log message), `3N + 3` with the behavior (its call
  and two messages; the baseline `3N + 2`). ZeroAlloc.Mediator's generated static `Mediator`, `IMediator` and `AddMediator()` are
  internal with the same names in every assembly, so the runner references its fan-out project under the extern alias `ZeroAllocFanOut`.
- **Every subject runs 100 handlers.** Each builds (the NativeAOT publish too, with no new trim or AOT warning) and passes `--verify`
  with 25, 50 and 100 handlers, ZeroAlloc.Mediator 7.0.1 included (its static path and its `IMediator`, sequential and
  `[ParallelNotification]`). MediatR is n/a under NativeAOT here as everywhere, verified for the fan-out containers: a scratch NativeAOT
  publish with them enabled failed every fan-out scenario's setup with "A suitable constructor for type 'MediatR.Mediator' could not be
  located", the reason `NativeAot.MediatRReason` gives for a container without behaviors (all fifteen classes, `mediatr-aot-verify.log`).
- **Verification.** `--verify` checks 352 comparison benchmarks under the JIT (238 before, 114 new: the `[Benchmark]` methods of
  `FanOutBenchmarks.cs`) and 317 in the NativeAOT publish (35 MediatR n/a), all passing (`verify-jit.log`, `verify-aot.log`, the second
  from a NativeAOT publish of the final working tree, `aot-publish-2.log`, with the same 27 trim and AOT warnings as the first, none in
  Keryx's or the subjects' code); the BenchmarkDotNet Dry job of `--filter '*Publish*'` ran 190 benchmarks under the JIT and 170 under
  NativeAOT (`--runtimes nativeaot10.0`), every one successful (`dry-jit.log`, `dry-aot.log`).
- **The existing rows are unchanged.** Bytes per call (`GC.GetAllocatedBytesForCurrentThread` over 10,000 calls after 20,000 warm-up
  calls, the smallest of ten repeats) of every comparison benchmark that completes synchronously, from a clean `git archive` of HEAD
  (86794a7) and from the working tree, four runs of each (`bytes-before.txt`, `bytes-before-{2,3,4}.txt`, the same for `after`;
  `compare_bytes.py` compares them): 183 of the 188 such rows of the existing classes read the same in all eight runs (the 50 yielding
  ones are not synchronous), every Keryx row among them but one. The other five are not stable from run to run within one tree, so the
  probe cannot tell a change there: ZeroAlloc.Mediator's `RealWorldPublish5ScopePerRequest` `IMediator` row read 960 B in the first
  before run and 840 B in the other seven (its container's call-site compilation); three rows of the SQLite query publish to one
  handler, `RealWorldPublishAsync1` `Baseline` (before 1,176, 1,224, 1,224 and 1,224 B; after 1,176 B in all four), `Keryx_Generic`
  (before 1,176, 1,225, 1,176 and 1,224 B; after 1,176 B in all four) and `MediatR_Generic` (1,952 B in seven runs, 1,937 B in one before
  run); and `RealWorldSqlite.MediatR_Generic` (1,408 B in all four before runs; after 1,408, 1,393, 1,344 and 1,408 B). A fractional
  reading (1,225 B is 1,225.34) means the smallest of the ten repeats did not reach a steady per-call count; the SQLite rows of the
  existing classes did not change code in this step (the fan-out notifications are in projects of their own), and every after reading of
  `Keryx_Generic` and `Baseline` is one the before tree also gave. `Keryx.Benchmarks.KeryxHost`'s generated source (81 files) is
  byte-identical before and after (`gen-before/`, `gen-after/`).
- **The fan-out rows' bytes** (same probe; for 25, 50 and 100 handlers). Per request scope: Keryx 2,112, 3,712 and 6,912 B (typed and
  `IMediator`), 2,256, 3,856 and 7,064 B with the behavior; the direct call 5,792, 12,360 and 26,280 B (5,952, 12,520 and 26,448 B with
  the behavior's messages); ZeroAlloc.Mediator 2,760, 5,160 and 9,960 B; MediatR 9,152, 17,480 and 34,120 B; Mediator scoped 9,832,
  21,152 and 45,368 B. Sync publish: 0 B for every subject but ZeroAlloc.Mediator's `IMediator` (600, 1,200 and 2,400 B) and MediatR
  (6,944, 13,472 and 26,512 B). Async and parallel: 29,400, 58,800 and 117,600 B for the direct call, Keryx and Mediator, 30,200,
  60,400 and 120,800 B for ZeroAlloc.Mediator, and MediatR 36,544 to 146,056 B; each of the 114 fan-out rows read the same in all
  four after runs. No time was measured in this step.
- **Not checked yet:** BenchmarkDotNet 0.15.8's NativeAOT pilot on `PublishTo{25,50,100}.Baseline`, which like `PublishTo1.Baseline`
  (OQ-77) may compile to almost nothing; decision 39's fixed invocation count applies to `PublishTo1.Baseline` only. That gap is OQ-81
  (open).

Folded into the ADR (Benchmarks: the scenarios, a setup rule for the fan-out projects, CI), the brief (Phase 8), the README (Benchmarks)
and whats-left.md; OQ-78's interim notes where the benchmarks went. No term changes. OQ-80 (an allocation test that failed once under
the full test run) and OQ-81 (the NativeAOT pilot on the fan-out direct-call publish) were raised while doing it. The reports are in the
session scratchpad (`fanout/`).

### OQ-79: An injected parameter named `InvokeAsync` in a host's own handler (2026-11-28)

Owner decision 44 gives a host's own handler with injected parameters a static entry named `__keryx_InvokeAsync` (the `__keryx_` prefix
KRX015 reserves). The handler generator also names each injected parameter's field `__keryx_<parameterName>`, so a handler method with
an injected parameter named `InvokeAsync` (`Handle(Ping request, IClock InvokeAsync)`) gets a field and a method with the same name in a
host, and the generated partial does not compile (CS0102). Outside a host there is no static entry, so the library compiles. Any
`__keryx_` name would collide with some parameter name, so the static entry's name cannot avoid it alone.

- **Interim:** nothing reports it; such a handler fails to compile in a host only, with CS0102 in generated code. No test covers it.
- **Proposal:** KRX015 also reports an injected handler parameter named `InvokeAsync` ("parameter 'InvokeAsync' would take the name of
  the generated static entry; rename it"), in libraries and hosts alike so a library cannot ship a handler a host cannot compile, and the
  handler generator skips such a handler like any handler error. Alternative: name the fields differently from the static entry (for
  example `__keryx_p_<parameterName>`), which changes every handler partial. Needs a decision.
- **Decision** (owner decision 50, 2026-11-28): adopt the alternative. The handler partial's injected-parameter fields get a prefix of
  their own, `__keryx_p_<parameterName>` (`HandlerAnalysis.InjectedFieldPrefix`; the static entry's parameters, which are named like the
  fields, follow), that no other generated member uses; KRX015 is unchanged (it still reserves `InvokeAsync` and every `__keryx_` name).
  Every generated member name in the handler partial was checked against the scheme: `InvokeAsync` has no prefix and the static entry
  `__keryx_InvokeAsync` has `I` where a field has `p_`, so no field can take either name; two fields cannot share a name because two
  parameters cannot; the invokers' own parameters (`request` or `notification`, `cancellationToken`) never start with the prefix, and
  in the static entry the injected parameters are the fields' names, not the user's. The check found one more collision, in the
  constructor, whose parameters keep the handler method's names: a parameter named like another one's field (`__keryx_p_InvokeAsync`
  next to `InvokeAsync`) hid that field, so `__keryx_p_InvokeAsync = InvokeAsync;` assigned the parameter instead: CS0029 when the two
  types differ (the test below failed so), a field silently left `null` when they are the same. The old scheme had it too (a parameter
  named `__keryx_clock` next to `clock`). The constructor now assigns every field through `this.` (`this.__keryx_p_clock = clock;`).
  The class's own name can still collide (CS0542), which is OQ-83 (decided, at the end). The check covered the members the partial declares,
  not those the class inherits: a base class member named `InvokeAsync` or starting with `__keryx_` is hidden by the generated one
  (CS0108), which KRX015 does not report, OQ-84 (decided, at the end).
- **Tests:** `HostRuntimeTests.Injected_Parameter_Names_Never_Collide_With_Generated_Members` compiles a library and a host that each
  declare a request, a notification and a stream handler, each with seven injected parameters named like the generated members
  (`InvokeAsync`, `__keryx_InvokeAsync`, `__keryx_p_InvokeAsync`, `__keryx_p_notification`), the invokers' parameters (`request`,
  `notification`, `cancellationToken`), the handler method (`Handle`) and keywords (`@class`, `@event`, `@this`, `@return`, `@yield`,
  `@namespace`, `value`); each parameter has its own service type, and the host sends, publishes and streams to the library's handlers
  (constructed by their contexts) and its own (through their static entries) and gets every service in its own parameter, as do the
  public constructor and `InvokeAsync` of both. It checks the fields' names, the `this.` assignments and that only the host's partial
  has the static entry. `HandlerAnalyzerTests.KRX015_Not_Reported_For_Injected_Parameter_Names` (library and host) pins that KRX015 does
  not report such parameters; `CodeWriterTests` expects `this.__keryx_p_class = @class;`. Build, 1,618 tests (809 per target framework)
  and `--verify` (352 under the JIT, net10.0 and net11.0) pass.
- **Snapshots** (15 changed, the same on both target frameworks, each diff read): the 14 handler partials with injected parameters (the
  four of `HostGeneratorTests.Should_Generate_The_Handlers_Of_A_Host`, with the static entry, and ten of `HandlerGeneratorTests`) rename
  every field and static entry parameter from `__keryx_<name>` to `__keryx_p_<name>` and assign the fields with `this.`, and nothing
  else (checked by undoing both and comparing with the old snapshot); handler partials without injected parameters and every mediator
  snapshot do not change (the pipelines call the static entry and the constructor positionally). `Reports_Every_Rule_With_Its_Message`
  changes KRX015's description, which now names the field scheme and the static entry.
- **Measured:** no benchmark. The generated sources of `Keryx.Benchmarks.KeryxHost` (81 files) and `Keryx.Benchmarks.FanOut.KeryxHost`
  (878 Keryx files) built from a `git worktree` of 5a23468 and from the working tree are the same once the rename and the `this.` are
  undone (26 and 702 files differ before that), so the compiled code differs in field and parameter names only (the session
  scratchpad's `oq79-gen-head/`, `oq79-gen-work/`).

Folded into the ADR (status, twentieth amendment; Handler classes; Example; Diagnostics, the KRX015 row), the brief (handlers), the
README (handler classes, the KRX015 row) and whats-left.md. No term changes. OQ-83 (a handler class named like a generated member) was
raised while doing it, and OQ-84 (a handler class that inherits a member with a generated member's name) by its review.

### OQ-80: An allocation test failed once under the full test run (2026-11-28)

While implementing decision 41 (benchmark projects only; nothing `Keryx.Tests` compiles or references changed), one full
`dotnet test --solution Keryx.slnx` run failed
`HostAllocationTests.A_Mediator_Adds_Only_Itself_To_A_Scope_And_Shares_The_Scope_State` on net10.0: `publish: two mediators` minus
`publish: KeryxMediator` was 60,008 B over 1,000 scopes where the test expects 32,000 (one 32 B mediator per scope). The same test
passed in the next full run (1,612 of 1,612; the session scratchpad's `fanout/test2.log`) and in three runs of `HostAllocationTests` on
their own (12 of 12 each, both target frameworks; `fanout/test-hostalloc-{1,2,3}.log`, re-run after the first three, whose output was not
kept). The probe's `Region` warms up
with 100 scopes and keeps the smallest of five 1,000-scope repeats; Microsoft.Extensions.DependencyInjection compiles a call site on
the thread pool after its second resolution and swaps it in when that finishes, so under a busy machine (the full run uses every core)
a region can be measured before the compiled call sites are in, and two regions compared with each other can then differ by more than
the mediator. The cause is inferred, not reproduced; no earlier run in this session's logs failed it.

- **Interim:** nothing changes; the test stays as it is, and a run that fails it is re-run.
- **Proposal:** make `Region` warm up until two consecutive 1,000-scope windows allocate the same (with a cap, failing with both numbers
  when the cap is reached), so every region is measured on the container's final call sites; the other allocation probes with the same
  shape get the same helper. Alternative: keep the interim (re-run on failure). Needs a decision.

- **Decision** (owner decision 51, 2026-11-28): adopt the proposal. The allocation probe's region warms up until two consecutive
  1,000-scope windows allocate the same (capped; at the cap it fails with both numbers), and every allocation probe with that shape uses
  the same helper.
- **Implemented:** `HostAllocationTests.ScopeWindows`, source compiled into each test host that measures what a scope costs.
  `ScopeWindows.Measure(scenario, scopes, work, cap = 100)` runs windows of 1,000 scopes (each created, given the scenario's work and
  disposed) and returns the bytes of a window that allocated the same as the one before it; if the `cap`-th window still differs from
  its predecessor it throws `InvalidOperationException` ("{scenario}: no two consecutive windows of 1000 scopes allocated the same in
  {cap} windows; the last two allocated {previous} B and {current} B."). The probes with that shape, both in `HostAllocationTests`, use
  it in place of their own warm-up and smallest-of-five: `ScopeProbe` (14 scenarios, for
  `A_Mediator_Adds_Only_Itself_To_A_Scope_And_Shares_The_Scope_State`) and `HandlerProbe` (6 scenarios, for
  `An_Own_Handler_With_Services_Costs_A_Scope_What_A_Behavior_With_Them_Costs` and
  `A_Service_Shared_In_A_Context_Costs_A_Scope_What_One_Consumer_Costs`). The other allocation probes (`HostAllocationTests.Probe`,
  `PipelineAllocationTests`, `NotificationAllocationTests`, `StreamAllocationTests`, the `FrozenDictionary` probe, `UnitAdapterTests`)
  do not have that shape: they measure calls in one scope that resolve nothing inside the region and keep the smallest of several
  repeats after a warm-up call, so they are unchanged. A new test,
  `A_Scope_Window_Measurement_That_Never_Settles_Fails_At_The_Cap_With_The_Last_Two_Windows`, gives the helper a scope that allocates a
  byte array one byte longer each time and a cap of three windows, and checks the message (windows two and three, more than 1,500,000 B
  and exactly 1,000,000 B apart) and that exactly 3,000 scopes ran, since any later pair of windows also passes the message checks and
  only the count shows the helper stopped at the cap. No assertion changed.
- **Measured** (the session scratchpad's `oq80/`; the load is `yes` processes, 32 of them where it says so, on 16 cores; the measured
  windows were logged by a temporary line in the helper, not kept):
    - The helper settles after two or three windows. In 779 logged settlements (10 runs of `HostAllocationTests` and 5 full runs with the
      class's `[NotInParallel]` temporarily removed, so it ran alongside the rest of the suite in one process; some under 32 burners;
      `windows-quiet.tsv` from `instr-quiet-{1..5}.log`, `windows-b32.tsv` from `instr-b32-{1..5}.log` and `windows-par-new.tsv` from
      `par-new-{1,2,3}.log` and `par-new-b32-{1,2}.log`, all run before the load-script fault below was fixed, so none was quiet:
      `windows-quiet.tsv` is a batch with no burners asked for that ran under the fault's 2 to 10 stray ones) every settlement took 2 or 3 windows and every scenario settled on the
      same bytes in every run, on both target frameworks (for 1,000 scopes: `scope` 128,000 B; `KeryxMediator`, `IMediator`, `ISender`,
      `IPublisher` 160,000 B; `all four` 256,000 B; every `send:` and `publish:` scenario with one mediator 448,000 B and with two 480,000
      B; `ping` 184,000 B; the other five `HandlerProbe` scenarios 472,000 B). Three windows were needed exactly where a scenario resolves a
      service type its host had not resolved before (`KeryxMediator` and the three interfaces, `send: KeryxMediator`,
      `publish: KeryxMediator`, `ping`, `handler service`) and in 3 of 60 `one handler` settlements.
    - The call-site compilation does not change what a scope allocates. With the container's dynamic engine disabled
      (`Microsoft.Extensions.DependencyInjection.DisableDynamicEngine` set in the test runtimeconfig, so every call site stays on the runtime
      resolver; `windows-rt.tsv`) against the default (`windows-dyn.tsv`), two runs each, every scenario settled on the same bytes; only
      the first window differs, by the one-time cost of building the new call sites (for `KeryxMediator`, 160,680 to 160,696 B with the
      dynamic engine, 160,568 to 160,576 B without; the dynamic engine also counts resolutions and queues each compilation to the
      thread pool, from the measuring thread). So the cause OQ-80 inferred (a region measured before the compiled call sites are in)
      cannot make two regions differ in steady state here, and the old probe's 100-scope warm-up already absorbed the first-window cost.
    - The failure was not reproduced with the old probe (HEAD, 6bca1f6): 10 runs of `HostAllocationTests` under 32 burners
      (`before-host-b32-{1..10}.log`, 12 of 12 each) and 5 full runs with `[NotInParallel]` removed (`par-old-{1,2,3}.log`,
      `par-old-b32-{1,2}.log`, 1,618 of 1,618 each) passed.
    - With the helper: 1,620 tests (810 per target framework) pass in every full run: `dotnet test --solution Keryx.slnx` twice
      (`full-final-{1,2}.log`, the second quiet), twice more quiet (`final-full-quiet-{1,2}.log`), three times under 32 burners
      (`final-full-b32-{1,2,3}.log`), and five times with `[NotInParallel]` removed and the logging line in (`par-new-{1,2,3}.log`,
      `par-new-b32-{1,2}.log`); `HostAllocationTests` (7 tests per target framework) passes 10 times quiet
      (`final-host-quiet-{1..10}.log`) and 10 times under 32 burners (`final-host-b32-{1..10}.log`). A fault in the first version of the
      load script (`seq 1 0` counts down on macOS) started two burners in runs meant to have none and left some running, so up to ten extra
      burners ran during the `b32` and `par-` runs, the instrumented ones and `full-final-1.log`; the quiet runs listed here ran after they
      were stopped. No other dotnet process was busy (sampled before each batch). `--verify` passes (352 benchmarks under the JIT, net10.0 and
      net11.0; `verify-jit-2.log`, `verify-jit-net11.log`). No benchmark was measured; no snapshot changed.

Folded into the ADR (status, twenty-first amendment; Performance contract), the brief (Performance), the README (Building) and
whats-left.md. No term changes. OQ-85 (why the one full run read 28 B per scope too many) was raised while doing it.

### OQ-81: NativeAOT pilot on the fan-out direct-call publish (2026-11-28)

Decision 41's `PublishTo25`, `PublishTo50` and `PublishTo100` ("Publish to 25, 50 and 100 handlers", at the end) have a `Baseline` of
the same shape as `PublishTo1.Baseline` (OQ-77): `B.Handlers.Publish` calls 25, 50 or 100 static handlers that each call `Probe.Hit()`
and return `default`, and in the builds BenchmarkDotNet makes `Probe.Hit()` is empty (decision 34), so under NativeAOT the call may fold
to almost nothing. `FixedInvocationCount.Applies` (`Comparison/FixedInvocationCount.cs`, decision 39) matches `typeof(PublishTo1)` only,
so these three cases get the pilot. If BenchmarkDotNet 0.15.8's pilot reads their first 16 calls as 0 ns, it throws the
`OverflowException` OQ-77 describes, the row is NA and a measured `--runtimes nativeaot10.0` run exits 1. No measured NativeAOT run has
included them, and nothing tests or guards against it: the Dry job runs one invocation and no pilot.

- **Interim:** nothing changes. If the measured NativeAOT run fails on `PublishTo{25,50,100}.Baseline`, the rest of those classes are
  kept and those rows are re-run on their own with `--invocationCount` (as OQ-77's interim did), or the run is repeated with a `--filter`
  that leaves them out, and the README says which.
- **Proposal:** extend `FixedInvocationCount.Applies` to the `Baseline` cases of `PublishTo25`, `PublishTo50` and `PublishTo100`, each
  with a count about what its JIT pilot chooses (a multiple of 16), so a full NativeAOT run needs no manual step. Alternative: first run
  the pilot alone for those three cases under NativeAOT (`--filter '*Comparison.PublishTo{25,50,100}.Baseline' --runtimes nativeaot10.0`
  with the README's job) and extend the orderer only for the ones that fail. Needs a decision.
- **Measured since** (2026-11-28, the full run after the scope-cost rework; "Full benchmark run", third run): under NativeAOT with the
  README's job, `PublishTo25`, `PublishTo50` and `PublishTo100` each ran with the pilot and exited 0, every row measured. The pilot's
  first 16 calls read 10.4, 18.2 and 284 ns per call for `PublishTo25`, `PublishTo50` and `PublishTo100.Baseline`, so it did not read
  0 ns; the rows measured 0.66 ns, 0.66 ns and 160 ns (`PublishTo1.Baseline`, with its fixed count, 0.07 ns). So the alternative
  above has been done and found no case that fails; the updated proposal is to leave `FixedInvocationCount` as it is (only
  `PublishTo1.Baseline`) and close this entry. Still needs the owner's decision.
- **Decision** (owner decision 52, 2026-11-28): extend `FixedInvocationCount` to the NativeAOT `Baseline` cases of `PublishTo25`,
  `PublishTo50` and `PublishTo100` as a safeguard, each with a count near what its pilot chose in the third run (a multiple of 16), by
  decision 39's rules (NativeAOT, `Throughput`, no explicit count; grouping preserved), proved by a measured NativeAOT run of those three
  classes on a quiet machine.
- **Implemented:** `Comparison/FixedInvocationCount.cs`. `Applies` became `InvocationCountFor(BenchmarkCase)`, which returns the case's
  fixed count or `null`: a `Baseline` workload of `PublishTo1`, `PublishTo25`, `PublishTo50` or `PublishTo100` on a `NativeAotRuntime`
  with `RunStrategy.Throughput` and no `InvocationCount` of its own; the orderer's replacement uses that count, and the logical group,
  highlight and summary order still come from the original cases. The counts are constants next to `PublishTo1BaselineInvocationCount`
  (160,000,000, unchanged): `PublishTo25BaselineInvocationCount` and `PublishTo50BaselineInvocationCount` 115,000,000 and
  `PublishTo100BaselineInvocationCount` 1,250,000, from the third run's NativeAOT pilot (`bench-final-3/aot`, the class logs: it chose
  114,758,688, 115,062,864 and 1,252,912 calls per 200 ms iteration, at 1.74, 1.74 and 160.6 ns per call before the overhead).
  `Program.cs`'s comment names the three. Nothing else changed: no generator, test or snapshot.
- **Measured** (2026-11-28, 11:59 to 12:07, from a copy of the working tree with this change, the session scratchpad's `oq81/src`; script
  `oq81/run.sh`). Before each class the script waited until no dotnet-related process was busy (three samples 10 s apart; 30 s of
  sampling before the batch showed none either), and a watcher sampled every 3 s for a busy build, test or benchmark process outside its
  own process tree; MSBuild node reuse, the MSBuild server and shared compilation were off for the benchmark builds. Nothing overlapped
  (`oq81/overlap.log` is empty), so nothing was re-run. `--filter '*Comparison.PublishTo{25,50,100}.*' --runtimes nativeaot10.0` with the
  README's settings (LaunchCount=1, WarmupCount=5, IterationCount=15, IterationTime=200ms), one class per run: each exit 0, 9
  benchmarks, 134, 119 and 110 s. Each `Baseline` row shows its `InvocationCount` (115000000, 115000000, 1250000; the other rows
  `Default`), ran no pilot stage (its log goes from the jitting stage to the overhead and workload iterations), and measured 0.6598 ns
  (error 0.0068 ns), 0.6617 ns (0.0098 ns) and 159.2 ns (0.59 ns), 0 B, ratio 1.00 with the class's other ratios against it (the
  grouping holds: for example Keryx's typed overload 1.06, 0.98 and 1.75). The iterations ran 199.9 to 202.0 ms, 199.9 to 208.0 ms and
  199.5 to 203.1 ms (75.2 to 77.2 ms and 74.8 to 77.8 ms after the overhead for 25 and 50 handlers). The README's cells were 0.66,
  0.66 and 160 ns (the third run, with the pilot); the 100 handler cell is now 159 ns, from this run, and the 25 and 50 handler cells
  are unchanged. The other rows of these classes keep the third run's cells: this run measured them within 4% of those, except Keryx's
  typed overload with 50 handlers (0.65 ns against 0.71 ns, a sub-nanosecond row) and ZeroAlloc.Mediator's `IMediator` with 25
  handlers (832 ns against 740 ns, a row whose error is 21 to 31 ns in both runs).
- **JIT and Dry unaffected.** `--job Dry` runs of `PublishTo1`, `PublishTo25`, `PublishTo50` and `PublishTo100` under the JIT and with
  `--runtimes nativeaot10.0` (same script, same guard; nothing overlapped) all exit 0, each `Baseline` running `1 op` with the Dry job's
  characteristics (`RunStrategy=ColdStart`) and no `InvocationCount`, and no report has an `InvocationCount` column. A JIT job never
  matches (the runtime test).
- **Checks.** Build (no warnings), the 1,620 tests (810 per target framework) and `--verify` (352 under the JIT, net10.0 and net11.0)
  pass; no snapshot changed. The reports are in the session scratchpad: `oq81/aot-measured` (`results` with the CSV, GitHub markdown and
  HTML reports, the BenchmarkDotNet logs and `run-<class>-1.log`), `oq81/dry-jit`, `oq81/dry-aot`, `oq81/status.txt`,
  `oq81/overlap.log`, `oq81/build.log`, `oq81/test.log` and `oq81/verify-net{10,11}.0.log`.

Folded into the ADR (status, twenty-second amendment; Benchmarks, NativeAOT), the brief (Phase 8), the README (Benchmarks, the
NativeAOT notes, the 100 handler direct-call cell and the run instructions) and whats-left.md. No term changes.

### OQ-82: Keryx's typed `Send` with a yielding handler measures slower under the JIT (2026-11-28)

The full run after the scope-cost rework ("Full benchmark run", third run, at bdaf06f) shows a pattern decision 37's run showed in one class
only (above): under the JIT, Keryx's typed overload measured 1,064 to 1,180 ns in all six yielding classes (`SendYieldDepth0`, `1`, `3`,
`8`, `SendUnitYieldValueTask`, `SendUnitYieldTask`), 1.11 to 1.47 times the direct call (796 to 966 ns), while its `IMediator` rows measured
862 to 946 ns and every other subject 804 to 1,006 ns; the allocations are the same as the direct call's (112 to 113 B, 96 B). A re-run of
`SendYieldDepth0`, `SendYieldDepth3` and `SendUnitYieldTask` on the quiet machine reproduced it: typed 1,259.8, 1,221.5 and 1,176.4 ns
(standard deviations 110.8, 78.0 and 54.3 ns), `IMediator` 880.3, 837.8 and 878.0 ns, the direct call 929.8, 895.6 and 860.5 ns (the session
scratchpad's `bench-final-3/jit/yield-check`). Decision 37's run at 3575a50 showed it in one class only (`SendUnitYieldTask`: typed 1,202
ns, the direct call 907 ns, 1.33 times); in the other five typed was below the direct call or within 3% of it (`SendUnitYieldValueTask`:
1,229 ns against 1,195 ns), and `IMediator` measured above typed in all six (typed 1,202 to 1,297 ns, the direct call 907 to 1,391 ns,
`IMediator` 1,304 to 1,730 ns), so the evidence that the pattern is new to the rework rests on five classes; the NativeAOT run of bdaf06f
does not show it (typed 771 to 839 ns, the direct call 676 to 895 ns). The commits between the two runs are the scope-cost rework (737ffa7,
decision 46; 4599b45, decisions 42, 44 and 45; 86794a7, decision 43) and the fan-out benchmarks (bdaf06f, which changed no code the yielding
classes run). The time of these rows is a thread-pool hop of `Task.Yield()` and moves by a few hundred nanoseconds between runs, so this may
be how the hop lands for the typed benchmark method rather than work Keryx adds, but it is the only row that moved in every class, twice,
and the `IMediator` path that ends in the same pipeline did not.

- **Interim:** nothing changes. The README reports it in the notes on reading the yielding rows; the release run checks it again.
- **Proposal:** measure the three classes at 737ffa7, 4599b45 and 86794a7 (and 2c97e91, before the rework) interleaved on a quiet
  machine to find the commit, then compare the typed `Send` path the yielding pipeline compiles to (generated source and a
  `DOTNET_JitDisasm` listing of the benchmark method) before and after it, and fix it if the generated code is the cause; if it is not
  (the same code, the hop alone), record that and close this. Needs a decision.
- **Decision** (owner decision 53, 2026-11-28): bisect and fix. Measure `SendYieldDepth0`, `SendYieldDepth3` and `SendUnitYieldTask`
  under the JIT at 2c97e91, 737ffa7, 4599b45 and 86794a7 (and HEAD), interleaved, on a quiet machine, to find the commit where the typed
  `Send` with a yielding handler slows; compare the generated typed path and a `DOTNET_JitDisasm` listing of the benchmark method
  before and after; fix it if the generated code is the cause (no regression elsewhere), else record that it is the thread-pool hop
  and close.
- **Measured** (2026-11-28, 12:31 to 13:12; the session scratchpad's `oq82/`, script `oq82/scripts/run.sh`). Each commit ran from a
  `git archive` copy (`oq82/src-<commit>`): the five above, with 97df404 as HEAD, and bdaf06f, the one commit between 86794a7 and HEAD
  that changed the benchmark runner (the fan-out classes). Four rounds; each round ran every commit once, the order rotated and reversed
  from round to round; one BenchmarkDotNet invocation per commit per round ran the `Baseline`, `Keryx_Typed` and `Keryx_Generic` rows of
  the three classes (`--filter`) with the README's settings (LaunchCount=1, WarmupCount=5, IterationCount=15, IterationTime=200ms).
  Before each invocation the script waited until no dotnet-related process was busy (three samples 10 s apart), and a watcher sampled
  every 3 s for a busy build, test or benchmark process outside its own process tree; MSBuild node reuse, the MSBuild server and shared
  compilation were off. The watcher saw one sample in the 41 minutes (12:36:38, another process's MSBuild node at 31% CPU), between two
  invocations (4599b45 ended at 12:36:23, 86794a7 started at 12:36:53 after its quiet wait), so none of the 24 invocations overlapped and
  none was re-run. Means of the four rounds (ns; `oq82/summary-rounds1-4.md` has every round with its standard deviations):

    | Class, row                       | 2c97e91 | 737ffa7 | 4599b45 | 86794a7 | bdaf06f | 97df404 |
    | -------------------------------- | ------: | ------: | ------: | ------: | ------: | ------: |
    | `SendYieldDepth0`, direct call   |   1,131 |   1,019 |   1,169 |   1,131 |     912 |     925 |
    | `SendYieldDepth0`, typed         |     900 |     871 |     931 |   1,053 |     895 |     904 |
    | `SendYieldDepth0`, `IMediator`   |     896 |     888 |     966 |     996 |     883 |     910 |
    | `SendYieldDepth3`, direct call   |     904 |     925 |     920 |   1,016 |     916 |     969 |
    | `SendYieldDepth3`, typed         |     947 |     899 |     915 |     947 |     930 |     944 |
    | `SendYieldDepth3`, `IMediator`   |     893 |     906 |     935 |     935 |     956 |     943 |
    | `SendUnitYieldTask`, direct call |   1,006 |   1,034 |   1,062 |   1,026 |     988 |   1,026 |
    | `SendUnitYieldTask`, typed       |   1,098 |   1,095 |   1,078 |   1,027 |   1,198 |   1,195 |
    | `SendUnitYieldTask`, `IMediator` |   1,273 |   1,277 |   1,228 |   1,272 |   1,246 |   1,222 |

    In `SendYieldDepth0` and `SendYieldDepth3` no commit shows the pattern: at HEAD the typed overload measured 904 and 944 ns, `IMediator`
    910 and 943 ns, the direct call 925 and 969 ns, and the typed rows of the eight rounds at bdaf06f and HEAD stayed between 847 and 969
    ns; the third run's 1,129 and 1,069 ns, and its re-run's 1,260 and 1,222 ns, did not come back at any commit. The rework commits' means
    move within the rounds' spread (86794a7's 1,053 ns includes a round in which all three rows of `SendYieldDepth0` measured 1,274 to 1,333
    ns). In `SendUnitYieldTask` the typed row moved once, at bdaf06f: 1,157 to 1,243 ns in all eight rounds at bdaf06f and HEAD, against 959
    to 1,204 ns in the sixteen rounds at the four commits before it, while `IMediator` and the direct call did not move; the typed overload
    measured 0.81 to 0.88 times `IMediator` before and 0.96 to 0.98 times after, still below it. bdaf06f changed no Keryx code and no
    generated code (`oq82/gen-bdaf06f` is `oq82/gen-86794a7`, byte for byte), only `test/Keryx.Benchmarks` (the fan-out project
    references, `Subjects(bool fanOut)`, the fan-out classes, which these classes do not build).

- **Generated code** (`oq82/gen-<commit>`, emitted with `EmitCompilerGeneratedFiles` from each copy's benchmark host): the host
  generator's members for the six yielding requests (the typed `Send` overloads, `__Send7` to `__Send12`, `__Dispatch7` to
  `__Dispatch12` and the link structs, extracted to `oq82/typed-yield-<commit>.cs`) and the six yielding handler partials are
  byte-identical at 2c97e91, 737ffa7, 4599b45, 86794a7, bdaf06f and 97df404 (bdaf06f's copy was built the same way after the measured
  rounds, not as a measured run; its whole generated tree is byte-identical to 86794a7's, and 97df404's differs from it only in the
  parameter field names of the handler partials with injected parameters, 6bca1f6, which the yielding handlers do not have); `src/Keryx`
  changed only a doc comment (`IMediator.cs`) between 2c97e91 and HEAD. At every commit the typed path of `YieldPing0` is `Send`
  (`ArgumentNullException.ThrowIfNull`), `__Send7`, the handler's `InvokeAsync`, the handler; the yielding pipelines have no context
  (static handlers, behaviors that inject nothing), so the rework's scope state is never read on them.
- **JIT** (`oq82/disasm/<commit>`, script `oq82/scripts/disasm.sh`): `DOTNET_JitDisasm` (with `DOTNET_JitDisasmDiffable=1`) of every
  method of the three classes and of `UnitAdapter`, from one short BenchmarkDotNet run per commit (WarmupCount=3, IterationCount=3; not
  a measured run). With the embedded address bits (`movk ..., LSL #32`) and the PGO call counts masked (`norm/`), the Tier-1 code of
  `Keryx_Typed` and `Keryx_Generic` is the same at all six commits in all three classes (`oq82/disasm-comparison.txt`). The only
  differences are `UnitAdapter.ToUnit`'s block layout, which also differs between the typed and the `IMediator` process of one commit
  (at four of the six commits), and is the same in the typed process at 2c97e91, 86794a7, bdaf06f and HEAD, whose typed rows measured
  1,098, 1,027, 1,198 and 1,195 ns; and one direct-call listing (`SendYieldDepth3.Baseline` at 737ffa7, a thread-static helper call
  in place of the inline thread-local read).
- **Closed** (no code change): the generated code is not the cause. `Keryx_Typed` runs the same generated path and the same Tier-1 code
  before and after the rework; the depth rows did not reproduce, and the one row that moved reproducibly moved at a commit that changed
  neither Keryx nor its generated code. The time is the thread-pool hop of `Task.Yield()`, and how it lands for each benchmark process. The
  typed benchmark method inlines the start of the handler's async state machine (636 bytes of Tier-1 code at depth 0, against 96 for
  `IMediator`, which calls the generated dispatch through the interface), so the two rows do not run the same code around the hop; that may
  be why they land differently (unverified), and neither allocates more. The README keeps the third run's yielding rows and says so in its
  notes; the release run no longer checks this entry. No generator, test or snapshot changed.
- **Checks.** Build (no warnings), the 1,620 tests (810 per target framework) and `--verify` (352 under the JIT, net10.0 and net11.0)
  pass; no snapshot changed. The reports are in the session scratchpad: `oq82/runs/round{1,2,3,4}/<commit>` (`results` with the
  CSV, GitHub markdown and HTML reports, the BenchmarkDotNet logs and `run-1.log`), `oq82/summary-rounds1-4.md` (from
  `oq82/scripts/summarize.py`), `oq82/status.txt`, `oq82/overlap.log`, `oq82/disasm`, `oq82/disasm-comparison.txt`, `oq82/gen-<commit>`,
  `oq82/typed-yield-<commit>.cs`, `oq82/build.log`, `oq82/test.log` and `oq82/verify-net{10,11}.0.log`.

Folded into the ADR (status, twenty-third amendment; Benchmarks), the brief (Phase 8), the README (Benchmarks, the notes on the
yielding rows) and whats-left.md. No term changes.

### OQ-78: The scope state has one field per pipeline with a context (2026-11-28)

Owner decision 47 asked for a scope state whose size does not grow with the host: a few write-once slots read with `Volatile.Read` and a
type test on the sealed context class, with an overflow allocated on need (or chunked pages above a threshold), chosen by measurement,
and to keep one field per pipeline "if the slot cache regresses the long-lived rows beyond noise". The slot cache was built and measured
(four slots, each read in turn by an inlined accessor, then an overflow array indexed by pipeline position; "The mediator is transient
over a scoped state", at the end): it saves 40 B per scope that uses a context in the benchmark host (ten pipelines with a context, so
56 B of state against 96 B), but the long-lived `RealWorldBehaviors` generic `Send` measured 128.3, 129.1 and 128.2 ns in three rounds
interleaved with the per-field layout (124.5, 124.9, 125.1 ns) and the code before decision 46 (127.1, 127.0, 125.5 ns), 1.105 to 1.110
times its direct call against 1.064 to 1.078: about 2 to 4 ns, every round, beyond the runs' error (under 1.1 ns). The typed overload
did not move (121.4 ns mean against 122.2 and 121.9). So the per-field layout stays, and the state grows by 8 B per pipeline with a
context: in a scope that uses any context, a host with 10, 25, 50 or 100 such pipelines allocates a 96, 216, 416 or 816 B state. A host
with many pipelines (decision 41's 25, 50 and 100 notification handlers in the benchmark host, which decision 48 expected to share it
"now that the state size is bounded") pays that once per scope; the long-lived path is unaffected.

- **Interim:** one `object?` field per pipeline with a context in `KeryxMediator.__KeryxScopeState`, read with `Volatile.Read` and
  `Unsafe.As`, set once with `Interlocked.CompareExchange` (what this step ships). The 25/50/100-handler benchmarks of decision 41 would
  add 8 B to every Keryx scope-per-request row of the benchmark host per new pipeline with a context; put them in a host of their own (or
  behind a build property like `KeryxDispatchPadding`) until this is decided. They are in a host of their own,
  `Keryx.Benchmarks.FanOut.KeryxHost` ("Publish to 25, 50 and 100 handlers", at the end), whose twelve pipelines with a context make a
  112 B state; the benchmark host's state and rows did not change.
- **Proposal:** keep the per-field layout up to a threshold of pipelines with a context (for example 32, `DispatchThreshold`), and
  above it measure a variant that reads only slot 0 inline and finds the
  others in the non-inlined create method (smaller inlined code; the four-slot chain is the suspect for the generic row, unverified), or
  chunked pages of 16 fields allocated on first use. Alternative: accept the per-field layout for every size and document the 8 B per
  pipeline. Needs a decision.
- **Decision** (owner decision 49, 2026-11-28): threshold and measure. Keep one field per pipeline with a context up to 32 such pipelines
  (`DispatchThreshold`); above it, prototype and measure a bounded layout (a read of slot 0 only, inlined, with the rest found in the
  non-inlined create method, and/or chunked 16-field pages allocated on first use) on a host with more than 32 pipelines with a context,
  and adopt the best one above the threshold only if the long-lived rows (generic and typed `Send`/`Publish`, `RealWorldBehaviors`) do not
  regress beyond noise against the per-field layout at the same size; otherwise keep the per-field layout and record the numbers. Below the
  threshold nothing changes.
- **The host.** `Keryx.Benchmarks.KeryxHost` gains a build property, `KeryxContextPadding` (an MSBuild property, set as an environment
  variable so BenchmarkDotNet's own build sees it, like `KeryxDispatchPadding`), that compiles `ContextPadding.cs`: 14 request, 13 stream
  request and 13 notification types whose handlers inject one singleton `ContextPadService`, so each pipeline has a context. With it the
  host has 50 pipelines with a context (16 requests, 13 streams, 21 notifications) and 27, 15 and 23 types of each kind, all below the
  dispatch threshold, so the dispatch stays the linear compares and only the scope state's size changes: a 416 B state (16 B and 50
  fields) instead of the default build's 96 B. The default build and every row of the README are unchanged.
- **Prototypes** (in `git worktree` copies of 03a2ab8 in the session scratchpad, `oq78/prototypes/<variant>.diff`; generated mediators in
  `oq78/gen-<variant>`), each applied only above the threshold, so a host of 32 or fewer pipelines with a context emits what it emitted:
    - **slot0**: the state holds `object? __slot0` and `object?[]? __overflow`; the inlined accessor is
      `Volatile.Read(ref state.__slot0) as __PipelineN ?? __CreatePipelineN(state)`, and the non-inlined method offers a new context to slot 0
      with `Interlocked.CompareExchange`, returns slot 0's context when it is this pipeline's, and otherwise reads or sets the pipeline's
      element of the overflow (50 elements, indexed by pipeline position, allocated with `CompareExchange` on first need). A 32 B state;
      the overflow costs 424 B more on the second pipeline a scope uses.
    - **slot0miss**: slot0, measured with the long-lived scope's slot 0 taken first by another pipeline (`CtxRequest00`, in the
      benchmark's setup), so the measured pipelines are found through the create method.
    - **pages**: the state holds four `__KeryxScopePage?` references; a page is 16 `object?` slots, allocated on first use with
      `CompareExchange`; the inlined accessor reads the page and then its slot (`page is null ? null : ...`), the create method allocates
      the page if needed and sets the slot. A 48 B state and a 144 B page per page used.
    - **paged** (the shape that would ship): pages as nested classes `__KeryxScopeState.__Page0` to `__Page3` that keep the pipelines' own
      field names (`page.__pipeline20`), the last page sized to its fields (two); the same reads and writes as pages.
    - **slot0pages**: slot0's inlined read, with the other pipelines on pages instead of the overflow array (a 56 B state).
- **The prototypes were checked.** Each emitter (per-field, slot0, which slot0miss shares, pages, paged and slot0pages) passed
  `HostConcurrencyTests`, the new above-threshold race (below) included, before it was measured; `--verify` passed (352 comparison
  benchmarks under the JIT) on perfield, slot0, pages and slot0miss with the padding.
- **How it was measured** (decision 48's rule; JIT, BenchmarkDotNet 0.15.8, Apple M4 Max, .NET 10, the README's job: IterationCount=15,
  IterationTime=200ms, LaunchCount=1, WarmupCount=5; scripts `oq78/run_bench*.sh` and `oq78/run_ctx.sh`). Before each run the script
  waited until no dotnet-related process outside its own process tree had been busy for 35 s (`ps` every 5 s), sampled every 3 s during
  the run and logged any busy one with the benchmark it overlapped (`overlap.log` in each run), and ran the runs one at a time; MSBuild node
  reuse, the MSBuild server and the compiler server were off. This machine's C# language server wakes for about 30 s after each
  BenchmarkDotNet build: it overlapped the first rows of the first per-field run, which was stopped and set aside
  (`oq78/aborted/perfield-1-overlapped`), and every later run started with a scratch-only benchmark whose 60 s `[GlobalSetup]` absorbed
  it. In the kept runs the only busy samples fell in the build or in that settle benchmark; no measured row overlapped, so none was
  re-run. Three round sets, each interleaved with the order rotated from round to round: the README rows (12 runs), rows that do nothing
  but read a context (`oq78/staging/ContextLayout.cs`, scratch only: a long-lived scope's typed and generic `Send` of the pipeline used
  first and of another one, `Publish` and `Stream`, and scopes that use one to 27 contexts; 12 runs), and three more rounds of the
  long-lived context rows and `RealWorldBehaviors`, per-field against paged (6 runs). `oq78/results.md` has every round.
- **Measured: the README rows** (means of three rounds, ns; perfield, slot0, pages, slot0miss). The long-lived rows whose handlers are
  static read no context and did not move (`PublishTo1`/`5`, `SendSyncDepth0`/`8`, `RealWorldPing`, typed and generic, within 0.2 ns but
  for one 6.04 ns round of `PublishTo1` generic under pages). `RealWorldBehaviors` typed 122.3, 121.4, 122.4, 122.3; generic 129.9,
  128.6, 131.0, 130.6 (the direct call 114.3 to 115.4); `RealWorldPublishAsync1`/`5` moved within their 1.3 and 6.6 µs rounds' spread.
  These rows are too slow to show a 1 ns accessor. With a scope per request the bounded layouts save their bytes:
  `RealWorldBehaviorsScopePerRequest` 1,368, 984, 1,144, 984 B and 276.3, 261.5, 267.9, 261.3 ns typed; `RealWorldPublish1ScopePerRequest` 880, 496, 656, 496 B and 154.2,
  141.3, 149.7, 140.7 ns; `RealWorldPublish5ScopePerRequest` 1,136, 752, 912, 752 B and 321.6, 306.3, 313.3, 307.5 ns (per-field, each
  is 320 B above the default build's row, the padding's 416 B state against 96 B; BenchmarkDotNet's `// GC:` lines, total bytes over
  total operations).
- **Measured: the context rows** (means of three rounds, ns; perfield, slot0, paged, slot0pages). From the long-lived scope: the first
  pipeline's typed `Send` 0.44, 0.51, 0.46, 0.43 and generic 2.88, 2.76, 3.30, 2.88; another pipeline's typed `Send` 0.45, 1.20, 0.43,
  1.04 and generic 4.15, 4.84, 4.49, 5.25; typed `Publish` 0.75, 1.53, 0.73, 1.57 and generic 4.50, 5.68, 4.51, 5.48; typed `Stream`
  5.37, 6.44, 5.41, 6.34 and generic 9.45, 10.65, 9.60, 10.31 (each run's error 0.01 to 0.12 ns). Under the slot-0 layouts every
  pipeline but the one that won slot 0 pays 0.6 to 1.2 ns per call in every round, a call into the create method. Per scope, one
  context: 784, 400, 560, 424 B and 85.5, 75.0, 84.5, 75.8 ns; two neighbors 808, 848, 584, 592 B; two on different pages 832, 872,
  752, 616 B; a request, a stream and a notification 856, 896, 920, 784 B and 115.6, 121.4, 124.5, 121.7 ns; 27 contexts 3,016, 3,056,
  3,080, 3,088 B and 535.3, 576.8, 560.6, 580.2 ns. The pages save 224 B for a scope whose contexts sit on one page and cost up to 64 B
  more than the fields for one that touches every page.
- **Measured: per-field against paged**, six rounds (the context rows of round sets 2 and 3): typed rows equal (first pipeline 0.46 and
  0.43, another 0.46 and 0.44, `Publish` 0.78 and 0.77, `Stream` 5.34 and 5.38); generic `Send` of the first pipeline 2.81 against 3.29
  (rounds 2.71 to 3.22 against 2.73 to 3.89) and of another one 4.21 against 4.56 (five of six per-field rounds at most 4.21, five of six
  paged rounds at least 4.61); generic `Publish` 4.50 and 4.52, generic `Stream` 9.44 and 9.53. `RealWorldBehaviors` (round set 3)
  typed 121.1 and 121.3, generic 128.9 and 130.9 (the direct call 114.9 and 116.1).
- **Outcome: one field per pipeline at every size.** The slot-0 read slows every pipeline but one on the long-lived scope (0.6 to 1.2 ns
  per call, typed and generic); the pages leave the typed rows as they were, but the long-lived generic `Send` lands on its slower level
  (0.5 ns or more above the faster one) more often under them: of the six rounds per layout, the first pipeline's in four `paged` rounds
  against one per-field round, another pipeline's in five against one (means 0.48 and 0.35 ns slower). Each run's error is far below that
  step, but both layouts show both levels, so the signal is how often each lands on the slow one, not a single round. `RealWorldBehaviors`
  generic was within round-to-round noise in both round sets that ran it: the `pages` prototype in round set 1 (rounds 129.6 to 130.3
  per-field against 129.9 to 132.2 ns) and `paged` in round set 3 (127.0 to 131.0 against 128.5 to 133.1 ns, while the direct call, whose
  code is the same under both, moved from 114.87 to 116.10 ns). By decision 49's rule (no regression beyond noise on the long-lived rows)
  neither is adopted, on the generic `Send` rows: the generator is unchanged, below and above the threshold, and the scope state keeps one
  `object?` field per pipeline with a context (8 B each, in every scope that uses a context: 96 B in the benchmark host, 416 B with 50).
  The 25/50/100-handler benchmarks stay in their own fan-out host (decision 41's note in decision 48 assumed a bounded state).
- **Tests.** `HostConcurrencyTests.Pipelines_Above_The_Threshold_Racing_In_One_Scope_Each_Keep_One_Context` (new): 34 request, 2 stream
  and 2 publish pipelines with a context, every pipeline first used at once by one caller per mediator (four mediators) in each of 20
  scopes, started in an order that changes with the scope; every pipeline ends with one identity, a different one per pipeline, the state
  has the 38 fields in pipeline order and each holds its own pipeline's context, and a later mediator reuses them. It ran against every
  prototype (with a layout-independent check of the state then) and passes on the kept layout. After the measurements it also checks one
  context per pipeline per scope: each scope's state starts empty, every identity the race answers was created in that scope (above the
  `Identity.Created` count read before it), the scope created between 38 and 152 identities (one per pipeline, at most one per caller),
  and the later mediator's calls create none; that check passes on the kept layout and was not run on the prototypes. Build (no warnings),
  the 1,622 tests (811 per target framework) and `--verify` (352 under the JIT, net10.0 and net11.0, and net10.0 with
  `KeryxContextPadding=true`) pass. The reports are in the session scratchpad's `oq78/`: `results.md` (every table), the runs
  `perfield-{1,2,3}`, `slot0-{1,2,3}`, `pages-{1,2,3}`, `slot0miss-{1,2,3}`, `ctx-<variant>-{1,2,3}` and `lg-{perfield,paged}-{1,2,3}`
  (each with `results`, `run.log`, `status.txt` and `overlap.log`; `verify.log` in the first round), `prototypes/`, `gen-<variant>`,
  `staging/ContextLayout.cs`, `test-<variant>.log`, `final-build.log`, `final-test.log` and
  `final-verify-{net10.0,net11.0,padded-net10.0}.log`.
- **Snapshots.** None changed: the emitter's output is the same (only a doc comment of `WriteScopeState` changed).

Folded into the ADR (status, twenty-fourth amendment; Mediator; Alternatives considered), the brief (the host; Phase 8), the
README (Hosts, the notes on the scope-per-request rows, Benchmarks: `KeryxContextPadding`) and whats-left.md. No term changes (CONTEXT.md's
scope state already says one field per pipeline with a context).

### OQ-83: A handler class named like a generated member (2026-11-28)

While implementing owner decision 50 (OQ-79, at the end), every generated member name in the handler partial was checked against the
field scheme. No injected parameter's name can collide with a generated member any more, but the class's own name can: C# forbids a
member named like its enclosing type (CS0542), and the generator adds members named `InvokeAsync` (every handler class),
`__keryx_InvokeAsync` (a host's own handler with injected parameters) and `__keryx_p_<parameterName>` (each injected parameter). KRX015
checks the class's members, not its name. A probe compiled four handler classes with the handler generator, outside a host and in one,
with nothing but the compiler's diagnostics: `public partial class InvokeAsync` with an injected `IServiceProvider sp`, and the same class
`static` without one, fail with CS0542 ("'InvokeAsync': member names cannot be the same as their enclosing type") in both; a class named
`__keryx_p_sp` that injects `sp` fails with CS0542 on its field in both; a class named `__keryx_InvokeAsync` that injects a service
compiles outside a host and fails in a host, on the static entry. The errors are in generated code, and nothing reports them first. The
class names before decision 50 collided the same way (`InvokeAsync` since the first handler generator, `__keryx_<parameterName>` with
the old fields, `__keryx_InvokeAsync` since decision 44).

- **Interim:** nothing reports it; such a handler fails to compile with CS0542 in its generated partial. No test covers it (the probe was
  not kept).
- **Proposal:** KRX015 also reports a handler class whose own name is `InvokeAsync` or starts with `__keryx_` ("'{0}' is named like a
  member Keryx generates in handler classes; rename it"), in libraries and hosts alike, so a library cannot ship a handler a host cannot
  compile, and the handler generator skips such a handler like any handler error (positive tests for the four names above, a negative one
  for a class named `Invoke`). Alternative: leave it to the compiler and list the reserved class names in the README's KRX015 row. Needs
  a decision.
- **Decision** (owner decision 55, 2026-11-28): adopt the proposal. KRX015 also reports a handler class named `InvokeAsync` or starting
  with `__keryx_` ("'{0}' is named like a member Keryx generates in handler classes; rename it"), in libraries and hosts alike, and the
  handler generator skips it like any handler error. Decided together with OQ-84 (owner decision 57, below): a handler class derives from
  `object`, so KRX015 stays on the members the class declares plus its own name.
- **Implemented:** `HandlerAnalysis.AnalyzeClass` reports KRX015 on the class's location when `IsReservedName(type.Name)` (`InvokeAsync`,
  or the `__keryx_` prefix), the same test the member check now uses. The descriptor's message format is `'{0}' {1}`, so the member
  case reads as before ("'H' declares 'InvokeAsync', a name Keryx generates in handler classes") and the class case as decided; the
  title is "Handler class declares a member name Keryx generates, or is named like one", and the description names the class-name rule.
  Only the handler class's own name counts: a containing type named `InvokeAsync` gets no generated member of that name. KRX015 is an
  error, so the handler generator (`HandlerModelFactory`) and the host (`HostModelFactory.CreateHandler`, which goes through it) skip
  the handler; its request still counts as handled, so no KRX001 or KRX030 joins it.
- **Tests:** `HandlerAnalyzerTests.KRX015_Handler_Class_Named_Like_A_Generated_Member`, in a library and a host each: `InvokeAsync` with
  an injected `IServiceProvider sp`, `static` `InvokeAsync` without one, `__keryx_p_sp` that injects `sp`, `__keryx_InvokeAsync` with an
  injected service, and (host) a nested `Outer.__keryx_anything`. Each asserts KRX015 alone with the decided message on the class's
  location, that the handler generator emitted only `KeryxManifest.g.cs`, and that KRX015 is the only error of the final compilation (no
  CS0542). `KRX015_Not_Reported_For_Other_Handler_Class_Names`: `Invoke` (library and host), `InvokeAsyncHandler`, `_keryx_Handler`,
  `Keryx_InvokeAsync` (host) report nothing and compile. `KRX015_Reserved_Member` now checks the member messages too.
- **Snapshots:** `HandlerAnalyzerTests.Reports_Every_Rule_With_Its_Message` (the one snapshot that changed in this step, shared by both
  target frameworks, diff read): KRX015's and KRX007's titles, descriptions and message format (OQ-84 below), and two new diagnostics from
  a class added to its source, `public partial class InvokeAsync : Exception` with a notification handler: KRX007 ("'InvokeAsync' derives
  from 'Exception', ...") and KRX015 ("'InvokeAsync' is named like a member Keryx generates in handler classes; rename it"). Every other
  diagnostic in it is unchanged; no generated source changed.
- **Measured:** no benchmark: no generated code changes (every snapshot of generated source is unchanged, and the benchmark subjects,
  samples and both generators' `--check` are unaffected).

Folded with OQ-84 into the ADR (status, twenty-sixth amendment; Handler classes; Diagnostics, the KRX015 row), the brief (summary),
the README (handler classes, the KRX015 row) and whats-left.md. No term changes.

### OQ-84: A handler class that inherits a member with a generated member's name (2026-11-28)

Raised by a review of owner decision 50 (OQ-79, at the end). KRX015 checks the members a handler class declares itself
(`type.GetMembers()`), not the ones it inherits, so a base class member named `InvokeAsync` or starting with `__keryx_` is hidden by
the generated member of the same name, and the generated partial gets CS0108 ("hides inherited member"), a warning that breaks the
build under `TreatWarningsAsErrors`. A probe compiled eight cases with the handler generator and the handler analyzer, outside a host
and in one (the session scratchpad's `oq84-probe/`, source and output; the probe was not kept as a test): a base with a public
`InvokeAsync(Ping, CancellationToken)`, and one with a property `int InvokeAsync`, give CS0108 on the generated `InvokeAsync` in both;
a base with a `protected IServiceProvider __keryx_p_sp` under a handler that injects `sp` gives CS0108 on the field in both; a base with
an `internal static __keryx_InvokeAsync(Ping, IServiceProvider, CancellationToken)` gives CS0108 on the static entry in a host only.
None is reported by the analyzer. Two cases do not collide: a base `InvokeAsync(int)` is an overload (nothing reported), and a `private`
base field is not inherited (nothing). A handler class that derives from another handler class of the same notification (both Keryx
classes, so the base's members are Keryx-generated) gets CS0108 on `InvokeAsync`, and in a host with injected parameters also on the
static entry, so a check that skips Keryx-generated members would miss it. The old `__keryx_<parameterName>` fields had the same gap.

- **Interim:** nothing reports it; such a handler fails with CS0108 in its generated partial when warnings are errors, and otherwise
  compiles with the generated member hiding the base's. No test covers it.
- **Proposal:** KRX015 also walks the handler class's base types up to `object` and reports each member that the class can access
  (`Compilation.IsSymbolAccessibleWithin`), is not implicitly declared, and is named `InvokeAsync` or starts with `__keryx_`, in
  libraries and hosts alike ("'{0}' inherits '{1}' from '{2}', a name Keryx generates in handler classes"), at the base member's source
  location or the handler's; Keryx-generated base members are reported too, which forbids a handler class deriving from an accessible
  handler class (or only when the request type matches). Open points: whether an overload with another signature (`InvokeAsync(int)`)
  is reported, which is safe but stricter than the compiler; whether a handler class may derive from another handler class at all.
  Alternative: the generator adds `new` to a generated member that hides an inherited one, which compiles but silently hides the base's
  member. Tests: the probe's cases, as `HandlerAnalyzerTests` positives and negatives in a library and a host. Needs a decision.
- **Decision** (owner decision 57, 2026-11-28): neither proposal. A handler class must derive from `object` directly: a handler class
  (or record class) with any other base class is an error (KRX007 extended; the message names the base type), in libraries and hosts
  alike, and the handler generator skips it. Interfaces stay allowed (KRX025 still covers `IDisposable`/`IAsyncDisposable`). This removes
  the inherited-member CS0108 gap and the derived-handler case, so KRX015 stays on declared members plus the class name (OQ-83, owner
  decision 55). The KRX007 rule about a base type with an accessible parameterless instance constructor and inherited `required` members
  is simplified accordingly: required members can only be declared. Every existing test, sample and benchmark subject with a handler
  class that has a base class is updated.
- **Implemented:** `HandlerAnalysis.AnalyzeClass` reports KRX007 on the class's location for a `class` or `record class` whose `BaseType`
  is not `System.Object`: "'{0}' derives from '{base}', but a handler class derives from object directly (it may implement interfaces),
  because Keryx generates its members and constructor". An unresolved base (an error type, which the compiler reports) invalidates the
  handler without a diagnostic of its own. The base-constructor rule is removed (with it the last use of `KeryxSymbols` in
  `AnalyzeClass`, whose parameter is dropped), and `RequiredMembers` reads the class's own members only. The abstract rule and the
  required-member rule for a class with injected parameters stay. KRX007's title is "Handler class declares a constructor, derives from a
  base class, or cannot be constructed", and its description says the class derives from object. A static class and a record class
  without a base record derive from `object`, so neither is affected. The host's check of referenced handler classes (KRX034, KRX025 in
  the resolved assemblies) is unchanged: a referenced handler class's base is `object` in its own assembly's metadata.
- **Updated tests:** the search for handler classes with a base class (a grep of every `.cs` file for partial classes and records with a
  base list, then the build of every project in `Keryx.slnx`, samples, `Keryx.Benchmarks` and every benchmark subject included, and the
  full test run) found them only in tests; no sample or benchmark subject has one (both generators' `--check` pass unchanged).
  `HandlerAnalyzerTests.KRX007_Constructor` loses its base-without-parameterless-constructor case and
  `KRX007_Allowed_Constructors_And_Base_Types` (three base-class cases that were allowed) is replaced by the negatives below;
  `KRX007_A_Constructed_Handler_Class_Is_Abstract_Or_Has_Required_Members` replaces its inherited-`required` case with a record class
  that declares two required members (`'Count', 'Name'`); `KRX025_Disposable_Handler_Class` drops its "through a base class" case (the
  "through another interface" case stays); `HostGeneratorTests.A_Handler_Class_The_Host_Cannot_Construct_Is_KRX007_And_Not_Generated`
  keeps its inherited-`required` case (now KRX007 for the base) and adds a base with an `InvokeAsync` property;
  `CrossAssemblyTests.KRX034_For_A_Referenced_Handler_Whose_Base_Class_Became_Disposable` becomes
  `..._Whose_Interface_Became_Disposable` (a contracts interface that gains `IDisposable` in the version the host resolves; same KRX034
  message).
- **Tests:** `HandlerAnalyzerTests.KRX007_A_Handler_Class_With_A_Base_Class` (positives): a user base class, a base with members named
  `InvokeAsync` and `__keryx_p_services` (the probe's CS0108 cases), a base handler class of the same notification (library and host), an
  abstract base with a `required` field, an abstract base record, `Exception` with an interface, and (host) a plain and an abstract base;
  `KRX007_A_Handler_Class_With_A_Base_Class_From_A_Referenced_Assembly` (library and host). Each asserts KRX007 alone with the message
  naming the base, no handler partial for the class, and KRX007 as the only error of the final compilation (no CS0108). Negatives,
  `KRX007_A_Handler_Class_That_Derives_From_Object_Is_Allowed`: no base (with and without injected parameters), interfaces only (an
  interface chain plus `IComparable`), a record class with and without an interface, and a static class, in a library and a host; each
  reports nothing, generates the partial and compiles without warnings. `KRX007_Not_Reported_For_An_Unresolved_Base_Class` (library
  and host, `H : MissingBase`) pins the error-type branch: HandlerAnalyzer reports nothing, no handler partial for `H`, the final
  compilation's only error is the compiler's CS0246, and (host) no KRX030, since the request counts as handled; making the branch report
  KRX007 instead fails all four runs. A base whose only constructors take arguments was tried and is not a test: the class's implicit
  constructor fails with CS7036 in the user's code, before anything Keryx generates. With OQ-83's tests, build, 1,684 tests (842 per
  target framework, 31 more than the 811 before), `--verify` (376 comparison benchmarks under the JIT,
  net10.0 and net11.0) and both generators' `--check` pass.
- **Snapshots:** `HandlerAnalyzerTests.Reports_Every_Rule_With_Its_Message` only (with OQ-83, above).
- **Measured:** no benchmark (no generated code changes).

Folded with OQ-83 into the ADR (status, twenty-sixth amendment; Handler classes, the base-class and constructed-class rules and KRX025;
Injected parameters; Diagnostics, the KRX007, KRX015 and KRX025 rows), the brief (summary), the README (handler classes, the KRX007,
KRX015 and KRX025 rows), `AnalyzerReleases.Unshipped.md` (the KRX007 and KRX015 notes) and whats-left.md. No term changes (CONTEXT.md's
handler class needs no base-class wording).

### OQ-85: Why one full test run read 28 B per scope too many is not known (2026-11-28)

Raised while implementing owner decision 51 (OQ-80, at the end). OQ-80's failure (`publish: two mediators` minus
`publish: KeryxMediator` read 60,008 B over 1,000 scopes where 32,000 B is expected, so `publish: two mediators` read about 28 B per scope
more than its steady state, in the smallest of five windows after a 100-scope warm-up) was attributed to a region measured before the
container's compiled call sites were in. Measuring with the container's dynamic engine disabled shows that compiled and runtime call
sites allocate the same per scope in every one of these scenarios (OQ-80, "Measured"), so that cause cannot make the steady state
differ, and the failure did not recur in 10 runs of the class and 5 full runs with the old probe, under load. Something allocated on the
measuring thread in all five windows of that one region, and it is not known what (28,008 B is not a whole number of objects per
scope). The scope-window helper reports a window only when the next one allocates the same, so a cost that varies from window to window
is not reported, but one that repeats exactly in two consecutive windows would be.

- **Interim:** the helper as decided; a run that fails one of these tests is re-run and its log kept.
- **Proposal:** make the scope probes return each scenario's window sequence with its bytes, and have the three tests include the
  sequences of the scenarios they compare in their failure messages, so a recurrence shows which windows carried the extra bytes and
  whether they repeated. Alternative: close this as not reproducible. Needs a decision.
- **Decision** (owner decision 56, 2026-11-28): adopt the proposal. The scope probes return each scenario's window sequence with its
  bytes, and the three tests that compare scenarios include those sequences in their failure messages. What allocated the extra 28 B
  per scope in OQ-80's one failure stays unknown; the failure has not recurred, and a recurrence now reports its windows.
- **Implemented:** `HostAllocationTests.ScopeWindows.Measure` returns `long[]`, every window's bytes in order, ending with the two equal
  windows (the last element is the settled window), in place of the settled window's bytes. The array (`cap` elements) is allocated
  before the first window and written between windows, after one window's closing `GC.GetAllocatedBytesForCurrentThread` and before
  the next one's opening read, and the returned copy (`AsSpan(0, n).ToArray()`) is made after the last window, so no window counts
  either; `Window` itself is unchanged. The cap's exception and its message are unchanged. `ScopeProbe.Measure` and
  `HandlerProbe.Measure` return `Dictionary<string, long[]>`. On the test side, `WindowSequences` wraps a probe's result: its indexer
  gives a scenario's settled window and `Of(scenarios)` formats the named scenarios' sequences
  (`windows of 1,000 scopes: {scenario}: {bytes} B, ...; {scenario}: ...`, invariant culture). Every assertion of the three tests
  (`A_Mediator_Adds_Only_Itself_To_A_Scope_And_Shares_The_Scope_State`,
  `An_Own_Handler_With_Services_Costs_A_Scope_What_A_Behavior_With_Them_Costs`,
  `A_Service_Shared_In_A_Context_Costs_A_Scope_What_One_Consumer_Costs`) that compares scenarios has a `.Because(...)` with the
  sequences of exactly the scenarios it compares (both sides of an equality, the scenario and its baseline in the loop, the two sides of
  a `IsGreaterThan`); the `Count` checks compare no scenarios and have none. No assertion's condition changed.
- **Tests:** no new test; the existing seven `HostAllocationTests` per target framework pass, among them
  `A_Scope_Window_Measurement_That_Never_Settles_Fails_At_The_Cap_With_The_Last_Two_Windows` (the cap's message and its 3,000 scopes are
  unchanged). A forced failure in a scratch copy (the last assertion of
  `A_Mediator_Adds_Only_Itself_To_A_Scope_And_Shares_The_Scope_State` expecting 28,008 B more, OQ-80's excess) reads on net10.0:
  `Expected to be 60008, because windows of 1,000 scopes: publish: two mediators: 480,000 B, 480,000 B; publish: KeryxMediator: 448,040 B,
  448,000 B, 448,000 B but found 32000` (the session scratchpad's `oq85/after-run-{1,2,3}.log`; the scratch change is
  `oq85/scratch-after-forced-failure.diff`). Build, 1,684 tests (842 per target framework, as before), `--verify`
  (376 comparison benchmarks under the JIT, net10.0 and net11.0) and both generators' `--check` pass (`oq85/build-2.log`, `oq85/test-full-2.log`, `oq85/verify-net{10,11}.log`,
  `oq85/check-{fanout,dispatch}.log`).
- **Snapshots:** none changed (no generated source or diagnostic changed).
- **Measured:** no benchmark (test code only). The windows allocate what they did: `HostAllocationTests` ran three times on each target
  framework at HEAD (b495cb6) and three times with this change, each with a temporary line that wrote every scenario's result to a file
  (`oq85/dump-before/`, `oq85/dump-after/`, logs `oq85/{before,after}-run-{1,2,3}.log`), and every scenario settled on the same bytes in
  every run before and after, on net10.0 and net11.0 (for 1,000 scopes: `scope` 128,000 B; `KeryxMediator`, `IMediator`, `ISender`,
  `IPublisher` 160,000 B; `all four` 256,000 B; one-mediator `send:` and `publish:` 448,000 B, two-mediator 480,000 B; `ping` 184,000 B;
  the other five `HandlerProbe` scenarios 472,000 B, the same as OQ-80 recorded). Of the 156 settlements after the change, 96 took two
  windows and 60 three, where the first window carried a new call site's one-time cost (for example `KeryxMediator` 160,680, 160,000,
  160,000 B). These are thread allocation counters in tests, not benchmarks (the measurement rule's quiet machine is not needed; a `ps`
  sample before the runs showed no other busy dotnet process).

Folded into the ADR (status, twenty-seventh amendment, and the twenty-first's note; Performance contract), the brief (Performance), the
README (Building) and whats-left.md. No term changes.

### OQ-86: ZeroAlloc.Mediator has no generic `Send` for the dispatch-scaling benchmarks (2026-11-28)

Raised while implementing owner decision 54 (the dispatch-scaling benchmarks: `Send` of a seeded sequence of 1,024 requests over 20, 50,
100 and 1,000 request types through each library's generic entry point). The decision lists ZeroAlloc.Mediator's `IMediator` among the
generic entry points, but ZeroAlloc.Mediator 7.0.1 has none: its generated `IMediator` and static `Mediator` class have one `Send`
overload per request type, chosen at compile time, and no `Send(IRequest<TResponse>)` or `Send(object)`. Checked in the generator's
output for `Keryx.Benchmarks.ZeroAllocMediator` and for the 1,000-type subject (2,000 `Send` methods, an overload per type in the static
class and in `MediatorService`, none generic), and in the package's README ("Dispatch is a generated, strongly-typed overload per request
type"). A request whose type is known only at run time, as every request of the scenario's sequence is, cannot be sent through it
without a dispatch the caller writes. Immediate.Handlers, which the decision makes n/a for having no generic entry point, is in the same
position.

- **Interim:** the `ZeroAlloc_IMediator` rows stay, behind a caller-side dispatch generated into each ZeroAlloc.Mediator subject
  (`ZeroAllocDispatch.cs`, `ZeroAllocDispatch.Send(IMediator, IRequest<int>)`): the baseline's dispatch (a type pattern per sealed type
  up to 32 types, a `FrozenDictionary<Type, int>` index switch above, as Keryx's generated `Send`), each arm calling `IMediator`'s
  overload for its type in a method that is not inlined. Those rows measure the baseline's dispatch plus ZeroAlloc.Mediator's typed
  `IMediator` call, not a dispatch of the library's own; the scenario classes' summaries and the subject's header say so.
- **Proposal:** keep the rows, labelled in the README as ZeroAlloc.Mediator's `IMediator` behind a hand-written dispatch: they show what
  an application that sends requests of run-time types pays with that library. Alternative: n/a, as Immediate.Handlers (drop the
  benchmark method and `ZeroAllocDispatch.cs`; the ZeroAlloc.Mediator subject projects then have no use and go too). Needs a decision.
- **Decision** (owner decision 59, 2026-11-28): the alternative. ZeroAlloc.Mediator is n/a in the dispatch-scaling benchmarks, like
  Immediate.Handlers (no generic entry point). `ZeroAlloc_IMediator` goes from the `DispatchScale` classes, with `ZeroAllocDispatch.cs`
  and the `Keryx.Benchmarks.Dispatch{N}.ZeroAllocMediator` projects, through the generator; the README marks ZeroAlloc.Mediator n/a in
  the dispatch-scaling tables with the reason, and the other rows' numbers stay, since their code is unchanged.
- **Implemented:** `test/benchmark-subjects/GenerateDispatchScale.cs` drops `ZeroAllocMediator` from `Libraries.All` (whose summary now
  gives the reason) and with it the ZeroAlloc.Mediator project file, its `Dispatch.cs`, `ZeroAllocDispatch.cs`, the extern alias of
  each size in `DispatchScaleSubjects.props` and `DispatchScaleBenchmarks.cs`, and the class's `_zeroAlloc` sequence, `_zeroAllocMediator`
  container and `ZeroAlloc_IMediator` method; its header, the shared dispatch writer's comment and each class's summary say that
  ZeroAlloc.Mediator and Immediate.Handlers are n/a (owner decision 59, OQ-86). Run without `--check`, the script rewrote
  `DispatchScaleSubjects.props` and `Comparison/DispatchScaleBenchmarks.cs` and deleted the four
  `Keryx.Benchmarks.Dispatch{20,50,100,1000}.ZeroAllocMediator` folders (the decision says six projects; there were four, one per size
  the script writes); `Keryx.slnx` loses their four entries, and `Library.ZeroAllocDispatch` goes from
  `Comparison/Subjects.cs`. The baseline's, Keryx's, Mediator's and MediatR's subjects and benchmark methods are byte for byte the same
  (the diff of `DispatchScaleBenchmarks.cs` only removes lines, besides the summaries). `NativeAot.cs` needs no change: its filter and
  `Skips` name MediatR only, and ZeroAlloc.Mediator ran under NativeAOT. The other ZeroAlloc.Mediator subjects
  (`Keryx.Benchmarks.ZeroAllocMediator`, `Keryx.Benchmarks.FanOut.ZeroAllocMediator`) and their rows are unchanged.
- **Tests:** no test covers the benchmark subjects; build, 1,684 tests (842 per target framework, as before), `--verify` (372
  comparison benchmarks under the JIT, net10.0 and net11.0, 376 before: one fewer in each of the four classes; 333 in the NativeAOT
  publish with MediatR's 39 n/a, 337 before) and both generators' `--check` pass (the session scratchpad's `oq86/build.log`,
  `oq86/test.log`, `oq86/verify-net{10.0,11.0}.log`, `oq86/aot-publish.log`, `oq86/verify-aot.log`, `oq86/check-{dispatch,fanout}.log`).
- **Snapshots:** none changed (no generated source or diagnostic changed).
- **Measured:** no benchmark. The README's dispatch-scaling numbers are from the run at 5d005c2, whose other rows' code is unchanged;
  its ZeroAlloc.Mediator row in each of the four tables is n/a.

Folded into the ADR (status, twenty-eighth amendment, and the twenty-fifth's note; Benchmarks, dispatch scaling and the n/a cells), the
brief (Benchmarks), the README ("Send across 20, 50, 100 and 1,000 request types": the subjects, the four tables and the notes; the
NativeAOT section's `--verify` count) and whats-left.md. No term changes (CONTEXT.md has no dispatch-scaling term).

**Update** (2026-12-01, owner decision 68): the suite now measures 20, 50 and 1,000 request types; the 100-type host and its subject
projects are gone ("Dispatch-scaling sizes", at the end). The text above is the record of the four-size suite.

### OQ-87: What allocates the NativeAOT benchmark process's per-iteration floor is not known (2026-11-28)

Raised by the review of owner decision 54's code. The NativeAOT Dry job reported 720 B for `DispatchScale1000.Keryx_Generic` (0 B for
the baseline at the same size and for Keryx at 20, 50 and 100 types, and under the JIT); a rerun of the four classes from the same build
reported 1,008 B for Keryx at 100 and 1,000 types and 0 B at 20 and 50, and moved MediatorScoped's 20-type row from 3,192 to 8,048 B.
The Dry job's GC line is BenchmarkDotNet's extra statistics iteration, one call made after the measured one, so the first call, which
builds Keryx's static `FrozenDictionary<Type, int>` (215,840 B at 1,000 types, 29,720 B at 100), is not in it. Checked:

- A NativeAOT probe (the `Dispatch1000.KeryxHost`, `Dispatch100.KeryxHost` and `Dispatch1000.Baseline` subjects published with
  `KeryxBenchmarksProbe=false`, the seed-54 sequence, `GC.GetTotalAllocatedBytes(precise: true)` around each `Send`, three runs) reads
  0 B for every call after the first, for Keryx and the baseline, in the first pass and the second.
- The alloc-check runs (NativeAOT, 102,400 calls per iteration) give Keryx and the baseline identical GC lines at every size: 672 B per
  iteration at 20 types, 1,008 B at 50, 100 and 1,000.

So the bytes are not allocated by Keryx's dispatch: they are a per-iteration amount of the BenchmarkDotNet NativeAOT process (its
`GetTotalAllocatedBytes` is process-wide), the same for a row that allocates nothing, and with one call per iteration it shows up in the
rounded column of whichever rows it lands on. What allocates it (a runtime or BenchmarkDotNet thread, and why it differs between 20 and
50 types and from run to run) is not known.

- **Interim:** the README's NativeAOT tables for the dispatch-scaling rows take bytes from the GC lines over the measured run's
  invocations (the `tables.py` approach), set against the baseline's at the same size; a row whose bytes equal the baseline's allocates
  0 B per call. The Dry job's `Allocated` column is not read as a per-call allocation.
- **Proposal:** keep the interim rule and, before the measured run, look for the floor's source with an allocation listener in the
  NativeAOT benchmark process (an `EventListener` on the GC's `AllocationTick` events around the Baseline row's iterations), and record
  it here. Needs a decision only if the floor turns out to come from the measured code.
- **Measured run** (owner decision 54, 2026-11-28, at 5d005c2, NativeAOT with the README's job): the README's tables use the interim
  rule. The GC lines over one iteration each (the GC-stats iteration) give the baseline and Keryx the same bytes at every size, 672 B
  at 20 types and 1,008 B at 50, 100 and 1,000, and Mediator singleton 1,008 B at every size, over 2.4 to 41.8 million operations per
  row, so those rows show 0 B per call. The allocation listener was not run, so the floor's source is still not known.

- **Decision** (owner decision 60, 2026-11-28): find what allocates the floor, for example with an `EventListener` on the GC's
  `AllocationTick` events (or what NativeAOT supports) in the NativeAOT benchmark process around the Baseline row's iterations, and
  record it here: Decided if it is outside the measured code, left open with the finding for the owner if it is in it.
- **Finding:** outside the measured code. The runtime's finalizer thread allocates the floor, trimming `ArrayPool<T>.Shared`, while
  BenchmarkDotNet's allocation window is open:
    - BenchmarkDotNet 0.15.8's GC-stats iteration (`Engine.GetExtraStats`, read decompiled from the package) runs `ForceGcCollect`
      (`GC.Collect()`, `GC.WaitForPendingFinalizers()`, `GC.Collect()`) and then `MeasureWithGc`, which reads
      `GC.GetTotalAllocatedBytes(precise: true)` before and after `WorkloadAction`. Nothing else runs between the two reads on the
      benchmark's thread, and that counter counts every thread. Between the collections and `MeasureWithGc` it enters
      `Engine.FinalizerBlocker.MaybeStart()`, which would collect until a finalizer of its own runs and park the finalizer thread in it
      until the window closes, but it is a no-op unless the environment variable
      `BENCHMARKDOTNET_UNITTEST_BLOCK_FINALIZER_FOR_MEMORYDIAGNOSER` is `BENCHMARKDOTNET_UNITTEST_BLOCK_FINALIZER_FOR_MEMORYDIAGNOSER_ACTIVE`
      (BenchmarkDotNet's unit-test hook, not documented), and the benchmarks do not set it.
    - Every `ArrayPool<T>.Shared` the process has rented from registers a `Gen2GcCallback`, whose finalizer runs after each full
      collection and calls the pool's `Trim`. Each trim allocates a `GCMemoryInfo` read (`Utilities.GetMemoryPressure`, 288 B) and the
      enumerator of its thread-local buckets' `ConditionalWeakTable` (48 B): 336 B. The second `GC.Collect()` queues those finalizers and
      nothing waits for them, so under NativeAOT they run while the window is open, 336 B per pool.
    - BenchmarkDotNet's own code uses two pools in the benchmark process: `ArrayPool<char>.Shared` (its `RuntimeInformation` parses a type
      name) and one reference-type `ArrayPool<T>.Shared` (LINQ's `ToArray` in its `CharacteristicHelper`), so 672 B. A `FrozenDictionary`
      built in the process adds `ArrayPool<int>.Shared` (`KeysAndValuesFrozenDictionary`'s constructor rents from it): the floor's and
      Keryx's `FrozenDictionary<Type, int>` type table above `DispatchThreshold`, built on the first `Send`, and Mediator's
      `ContainerMetadata`, at 20 types too, so 1,008 B for those rows. At 20 types neither the floor nor Keryx builds one: 672 B.
    - Under the JIT the window opens later. `MeasureWithGc` (`NoInlining | AggressiveOptimization`) runs once per process and is compiled
      at that call, after the collections, so the trims are done before the first read and the JIT's GC lines show 0 B.
    - The same race explains the Keryx and baseline rows' moves: the Dry job's 720 B, the rerun's 1,008 B and 0 B, and one plain run
      below that read 48 B. A trim that straddles the first read counts in part (720 B is two trims and one more enumerator, 48 B one
      enumerator). It cannot explain MediatorScoped's 20-type row going from 3,192 to 8,048 B in the one-call Dry job: the floor is at
      most 1,008 B and moves in pieces of 288 and 48 B, so that 4,856 B is not attributed. It is a recorded unknown, not an open
      question: the row allocates per call, and the README's tables take it from the measured run (48 B per call under NativeAOT).
- **Evidence** (the session scratchpad's `oq87/`, from a `git worktree` of 650bb28; the scripts are `run.sh`, `evidence.sh`,
  `lldb-gen.sh`, `summarize.py` and `scan_gc.py`):
    - An allocation listener cannot attribute it. Under NativeAOT (`EventSourceSupport=true`) an `EventListener` does receive the runtime's
      `AllocationTick` events (99 for 10 MB, as under the JIT), but they fire about every 100 KB and their type name is empty there, so
      336 B never shows (`listener/`, `evidence/listener.txt`). The benchmark process was examined with lldb instead.
    - The NativeAOT benchmark executable that BenchmarkDotNet published (`--keepFiles`) runs on its own with BenchmarkDotNet's console
      host and reads 672 B (`DispatchScale20` Baseline and Keryx) or 1,008 B (`DispatchScale20.MediatorSingleton_Generic`, Baseline at
      50, 100 and 1,000 types and Keryx at 50 and 1,000) in each of three runs (`evidence/gc-plain.txt`). With one lldb stop at
      `MeasureWithGc`'s entry, which holds the benchmark's thread while the finalizer runs, it reads 0 B in every run (three each of
      `DispatchScale20` and `DispatchScale50` Baseline and Keryx, and of `DispatchScale1000.Baseline`; `evidence/gc-stop.txt`).
    - Breakpoints on every NativeAOT allocation helper from `GetExtraStats` to `ExceptionsStats.Stop` (`evidence/trace-*-summary.txt`):
      between `MeasureWithGc`'s entry and the window's end only the `.NET Finalizer` thread allocates, in `Gen2GcCallback.Finalize` →
      `SharedArrayPool<T>.Trim` → `GC.GetGCMemoryInfo` and the `ConditionalWeakTable` enumerator, for `char` and the reference-type pool
      in `DispatchScale20.Baseline`, and for `int` too in `DispatchScale50.Baseline` and `DispatchScale20.MediatorSingleton_Generic`.
      The benchmark's thread allocates nothing there.
    - A one-shot breakpoint on `SharedArrayPool<int>.Rent` stops in `FrozenDictionary.CreateFromDictionary` from Keryx's generated
      `KeryxMediator` static constructor at 50 and 1,000 types and from Mediator's `ContainerMetadata` at 20, and never stops for the
      baseline or Keryx at 20 types (`evidence/rent-int.txt`).
    - A scratch harness that repeats the GC-stats iteration around a loop that allocates nothing (`harness/`, `evidence/harness.txt`):
      under NativeAOT 336 B per pool in every window (336, 672 and 1,008 B with one, two and three pools), and 0 B in every window with a
      `GC.WaitForPendingFinalizers()` after the second collection; under the JIT 0 B in the first window, where `MeasureWithGc` is
      compiled, and 336 B per pool after it. `ArrayPoolEventSource`'s `BufferTrimPoll` events put every trim on the finalizer thread, inside
      the window whenever bytes appear. The sizes of the two objects were measured on one thread (`sizes/`, `evidence/sizes.txt`).
    - BenchmarkDotNet's `FinalizerBlocker` (`decomp/FinalizerBlocker.cs`, the nested type of `ilspycmd -t BenchmarkDotNet.Engines.Engine`)
      does not remove the floor under NativeAOT. With its variable set, five NativeAOT runs of nine rows (the eight above and
      `DispatchScale100.Keryx_Generic`) read 1,568 B in 39 of the 45 GC lines and 760 B in the other six, at every size and whatever the
      pools (`runs/blocker-1/` to `runs/blocker-5/`, `evidence-blocker/gc-blocker.txt`). The harness with the blocker copied around the
      window (`blocker.sh`, `evidence-blocker/harness-blocker.txt`) runs every trim before the window, and the window still reads 760 to
      1,488 B in its first pass (BenchmarkDotNet's GC-stats iteration is a process's first and only one) and 0, 104 or 368 B after it;
      under the JIT 0 B in every pass, and after the first pass the benchmark's thread allocates the same 96 B under both, the blocker's
      setup. The likely source is the finalizer thread parking itself in the blocker (its `lock` and `Monitor.Wait`, after it signals the
      benchmark's thread); that is not traced.
- **What it changes:** nothing in Keryx: no code, test or snapshot. The interim rule is the README's reading, now explained: under
  NativeAOT a row's bytes per call are its GC line's total less the floor (336 B per pool) over its operations. Elsewhere the README
  shows BenchmarkDotNet's column, which divides the GC line by the iteration's operations, so the floor shows only where an iteration
  has few calls. In the third full run's NativeAOT GC lines (`scan-bench-final-3-aot.txt`) 259 of the 317 rows carry exactly 672 or
  1,008 B more than their calls allocate (none under the JIT), and in six cells, at about 1,400 calls per iteration, that moves the
  rounded column by 1 B: Mediator's four `116,001 B` in the sequential publish to 100 handlers that await the query (1,008 B over 1,376
  or 1,408 calls) and the two `123,201 B` of ZeroAlloc.Mediator's static class there and in the parallel one (672 B over 1,328 calls). The
  README now shows them as 116,000 B and 123,200 B, the GC lines less the floor, and says why. The NativeAOT job could turn on
  BenchmarkDotNet's `FinalizerBlocker` with `Job.WithEnvironmentVariables`, but the benchmarks do not: it is BenchmarkDotNet's
  undocumented unit-test hook, and under NativeAOT it swaps the floor for a larger one that no longer follows the pools (1,568 B in most
  rows, above), so the README's reading would still subtract a floor. A `GC.WaitForPendingFinalizers()` after the second collection
  (the harness's settle case) closes the race, but that is in BenchmarkDotNet's engine.
- **Tests:** none added or changed (no code changed). Build, 1,684 tests (842 per target framework, as before), `--verify` (372
  comparison benchmarks under the JIT, net10.0 and net11.0) and both generators' `--check` pass (`oq87/final/build.log`,
  `oq87/final/test.log`, `oq87/final/verify-net{10.0,11.0}.log`, `oq87/final/check-{fanout,dispatch}.log`).
- **Snapshots:** none changed.
- **Measured:** allocations only, no timing. Each run started after four `ps` samples 10 s apart showed no dotnet-related process outside
  its own tree busy (under 40% CPU in sum, none over 20%), was watched every 3 s, and MSBuild node reuse, the MSBuild server and shared
  compilation were off for its builds. BenchmarkDotNet's NativeAOT run of eight dispatch-scaling rows with `--keepFiles`
  (`runs/aot-final/`, LaunchCount=1, WarmupCount=3, IterationCount=5, IterationTime=100ms; no overlap) gave the same GC lines as the
  measured run: 672 B for Baseline and Keryx at 20 types, 1,008 B for Mediator singleton at 20, Baseline at 50, 100 and 1,000 types and
  Keryx at 50 and 1,000, except `DispatchScale1000.Baseline` at 720 B (the race). `evidence.sh` ran three times: the first two
  overlapped other processes (the NuGet and binlog MCP servers starting, the Claude desktop app's renderer) and the third once (the
  renderer, during the second lldb-stop run of `DispatchScale1000.Baseline`, run again three times with no overlap,
  `runs/evidence-rerun/`); every GC line of the three agrees with those above, except one plain `DispatchScale20.Baseline` run in the
  first that read 48 B (the race). The blocker harness ran once with no overlap (`runs/blocker/`). The five `FinalizerBlocker` runs
  (the same job, with the variable set) each overlapped other processes in three or four samples (VS Code's C# language server, the
  Claude desktop app's renderer, the NuGet and binlog MCP servers), again after each rerun; they count allocations only, and all five
  agree.

Folded into the ADR (status, twenty-ninth amendment, and the twenty-fifth's note; Benchmarks, dispatch scaling and NativeAOT), the brief
(Benchmarks), the README (the dispatch-scaling note, the NativeAOT notes and the six cells) and whats-left.md. No term changes
(CONTEXT.md has no benchmark-floor term).

### OQ-88: Where Keryx's generic `Send` spends its time in the dispatch-scaling benchmarks (2026-11-28)

Raised and decided by owner decision 58 (2026-11-28), on two findings of decision 54's measured run at 5d005c2: under NativeAOT Keryx's
generic `IMediator.Send` measured a constant 9 to 13 ns above the hand-written floor at every size (13.95 against 3.97 ns at 20 types),
and under the JIT 1.89 times the floor at 1,000 types (24.9 against 13.2 ns) although both have the same shape (1.20 times at 100).
The decision: find where the time goes (disassembly, a comparison with the floor's code, microbenchmarks of each hop), fix it in the
generator if that changes no observable behavior (public API, semantics, diagnostics), re-measure interleaved, and otherwise record
the finding, or an Open question with the measurements and a proposal if the only fix changes behavior.

- **What each path executes.** Read from `DOTNET_JitDisasm` (Tier 1) and from the ILC object files of the NativeAOT builds
  (`llvm-objdump` with ILC's symbols), at 20, 100 and 1,000 types:
    - The floor: the benchmark method calls the static `Send(object)`; at 20 types a chain of method-table compares (the JIT orders
      Keryx's as a binary search), above the threshold `GetType()`, the non-inlined `IndexOf` and a jump table; each section tail-calls
      the non-inlined handler.
    - Keryx: the benchmark method calls `IMediator.Send<int>`, a generic virtual method. Under the JIT the call site calls the runtime's
      virtual-function-pointer helper and then the pointer it returns (Tier 1 with no class profile: not devirtualized); under NativeAOT
      it calls `TypeLoaderExports.GVMLookupForSlot` (a hashed cache lookup with an acquire load and a barrier) and then the pointer.
      `Send<int>` checks for null with `ArgumentNullException.ThrowIfNull(request)`, dispatches as the floor does and tail-calls the
      section's non-inlined arm `__Dispatch{n}<int>`. Under the JIT the arm inlines the core, the handler's `InvokeAsync` and the
      handler itself, so the handler body is in the arm; under NativeAOT the arm calls the handler (`bl Ping0001Handler.Handle`), keeps
      the result on the stack for `Unsafe.As`, and returns.
    - At 1,000 types neither the JIT nor ILC inlined `ThrowIfNull` into `Send<int>` (a call with the `"request"` string on every `Send`);
      at 20, 50 and 100 types both inlined it to one `cbz`.
    - ILC does not inline the benchmark handlers into the arm because each calls `Probe.Hit(n)`, the verification probe, which is empty in
      the benchmark builds but still a call: in a scratch NativeAOT build a copy of the handler without the call was inlined, and a copy
      calling an empty `AggressiveInlining` method, in its own assembly or another, was not (`aotdisasm/ilc-inline-experiment.s`). The
      floor's handlers are not inlined by design, so the floor makes one call after `Send` and Keryx under NativeAOT two.
- **Hop by hop** (BenchmarkDotNet in the benchmark runner with the README's job and the seed-54 sequence, scratch classes not in the
  repository: `GvmProbe20`/`GvmProbe1000` and hand-written dispatches over the floor's own types that add one of Keryx's steps at a time;
  the numbers are from the run of each that nothing overlapped):
    - The interface call: Keryx through `IMediator` against the same mediator through its class (a direct call of the same `Send<int>`):
      4.77 against 3.18 ns at 20 types and 24.8 against 22.4 ns at 1,000 under the JIT (the sixth run; the five before it overlapped another
      process and are not used), 13.1 against 10.5 ns at 20 and 38.7 against 40.2 ns at 1,000 under NativeAOT. A trivial generic virtual
      method costs 2.40 ns against 0.85 ns for a non-generic interface method under the JIT (2.69 against 1.67 ns under NativeAOT).
      `ISender` measured as `IMediator`.
    - One more non-inlined call per section (`NonGenericHop`: the floor with each section calling a method that tail-calls the
      handler): 12.5 against 3.87 ns at 20 types and 25.7 against 14.2 ns at 1,000 under the JIT, 12.0 against 4.17 ns and 35.8 against
      25.8 ns under NativeAOT. The same with Keryx's generic arm shape (`Unsafe.As` of a stack local): the same within 0.9 ns. So under
      NativeAOT Keryx's extra arm call accounts for most of the constant gap (10.5 ns for its class at 20 types against the floor's 4.2).
    - `ThrowIfNull` (`FloorThrowIfNull`, the floor with `ThrowIfNull` first, against `FloorNullCheck`, the floor with an `if` first, and
      `FloorOriginal`, the floor with no check): at 1,000 types 20.7 against 17.7 ns under the JIT (`FloorOriginal` 14.2 ns); under
      NativeAOT no difference (21.7 against 23.2 ns; `FloorOriginal` 25.8 ns). At 20 types the same runs measured the other way: 2.91
      against 3.97 ns under the JIT (`FloorOriginal` 3.87 ns) and 2.80 against 4.29 ns under NativeAOT (`FloorOriginal` 4.17 ns). That is
      where the code lands, not the check: `FloorThrowIfNull` also measured faster than `FloorOriginal`, which has no check at all, and at
      20 types both runtimes compile Keryx's `ThrowIfNull` to the one `cbz` the `if` compiles to (above). The generated code settles it:
      at 20 types its JIT code on a request's path did not change, and `DispatchScale20` measured 4.92 → 4.41 ns under the JIT and 13.3
      → 13.2 ns under NativeAOT before and after (Measured, below).
    - Code placement: an exact copy of the floor's code (`FloorCopy`) measured 17.2 against 14.2 ns at 1,000 types under the JIT and
      within 0.3 ns at 20 types.
    - The sequence: with 65,536 requests over the 20 types (`LongSequence20`, so the order does not repeat within the predictor's reach)
      the floor measured 9.62 ns under the JIT and 9.72 ns under NativeAOT, Keryx through `IMediator` 9.43 and 19.9 ns, its class 8.31
      and 17.2 ns, the extra hop 18.9 and 21.0 ns. With the 1,024-request sequence the predictor learns much of the order, which the
      floor's 3.9 ns at 20 types shows.
- **Decision and change:** generic `Send<TResponse>` and `Stream<TItem>` start with `if (request is null) { throw __RequestIsNull(); }`
  in place of `ArgumentNullException.ThrowIfNull(request)`, with a non-inlined `__RequestIsNull()` that returns
  `new ArgumentNullException("request")`. The exception is the same (type, parameter name, message) and still thrown synchronously
  before dispatch; nothing public changes and no diagnostic changes. Up to 100 types the JIT code on a request's path is the same as
  before (compared at 20, 50 and 100 types: only the cold throw block differs); at 1,000 types the call is a `cbz`. A first version threw
  `new ArgumentNullException(nameof(request))` in `Send` itself; its cold block made the JIT save and restore a callee-saved register
  on every call at 20 types, so the exception moved to the helper.
- **Not changed, outside the generated code:** the interface call is the caller's resolution of a generic virtual method, which the public
  API (`ISender.Send<TResponse>`) makes generic; every library's generic `IMediator.Send` measured here is one too. The extra call under
  NativeAOT is ILC not inlining a handler that makes a call (in these benchmarks the probe call, which the benchmark builds kept although
  its body was empty: OQ-89, raised by the review of this step and decided since, below); the JIT inlines these handlers, and a handler that
  neither inlines (an `async` one, or one that does real work) pays the arm's call under both runtimes, against a floor whose handlers are
  never inlined.
- **Tried and rejected under the JIT:** inline sections (`return Unsafe.BitCast<ValueTask<X>, ValueTask<TResponse>>(__Send0(r,
  cancellationToken));`, no arm, no address-taken local). A hand-written dispatch of that shape over non-inlined handlers measured 3.83
  ns at 20 types under the JIT (the floor 3.87) and 5.96 ns under NativeAOT (the floor 4.17), but 295 and 343 ns at 1,000 types.
  Generated for the sections up to the threshold (snapshots reviewed, tests green), the JIT inlined the cores into `Send<int>` and
  zeroed a 0x170-byte frame of their results on every call: `DispatchScale20` measured 10.1 ns against 4.4 ns before (one interleaved
  run of each, `measure-inline-arms/jit`). That rejection was made on the JIT's numbers alone. After the review of this step the same
  generated change, on top of the shipped null check (`inline/` against `after/`, two `git worktree` copies), was measured under
  NativeAOT with `DispatchScale20`, interleaved, twice, under the same guard (`measure-inline-arms/aot` and `aot2`; every number from a
  run nothing overlapped): Keryx 13.2 ns with the arms against 6.97 ns with inline sections, and 13.4 against 6.97 ns (the floor 4.01
  and 4.01, 4.02 and 3.97 ns; 0 B in all four). Under NativeAOT inline sections remove most of the gap the arm's extra call makes, and
  under the JIT they cost 5.7 ns, so the arms stay as the one shape for both runtimes, and NativeAOT-only inline sections are OQ-90
  (open then; decided 2026-11-30 by owner decision 66: re-measured without the probe call, the sections were slower under NativeAOT
  too, and the arms stay on both runtimes, at the end). `Unsafe.BitCast` in the arm methods compiled to the same ILC code as
  `Unsafe.As`. Both are in the ADR's Alternatives considered.
- **Tests:** `JumpTableDispatchTests.A_Null_Request_Throws_What_ThrowIfNull_Throws_On_Both_Sides_Of_The_Threshold` (requests and
  stream requests, at 32 and 33 types): the generic method's first statement is the `if` and it does not call `ThrowIfNull`, and a null
  request throws an `ArgumentNullException` synchronously with the parameter name `request` and `ThrowIfNull`'s message. Build, 1,692
  tests (846 per target framework, four more than before), `--verify` (372 comparison benchmarks, net10.0 and net11.0) and both
  generators' `--check` pass.
- **Snapshots:** the 44 that hold a generic `Send` or `Stream` (every host mediator snapshot), each changed in exactly three places:
  the two null checks and the added `__RequestIsNull()` helper. Checked by a script that rebuilds each expected snapshot from its
  committed version with those three edits and compares it to the received one (`tools/snapcheck2.py`; net10.0 and net11.0 equal).
- **Measured** (2026-11-29, the README's job; before = 990e62a, after = 990e62a with this change, from two `git worktree` copies, each
  class or row pair run on before and then on after before the next; the quiet-machine guard of the README; no NativeAOT pilot failed).
  Under the JIT: `DispatchScale1000` Keryx 27.6 → 23.1 ns (floor 12.9 and 13.1); `DispatchScale20`, `50` and `100` 4.92 → 4.41, 10.5 →
  12.0 and 11.5 → 12.2 ns, with the same code on the request's path; the other libraries' rows, whose code did not change, moved by up
  to 6.5 ns. `DispatchScale50` (+1.5 ns, ratio 1.06 → 1.32) was checked again after the review of this step: the Tier 1 listing of
  `Send<int>` at 50 types (the hop harness with a 50-type case, `jitdisasm/cmp50-{before,after}-send-tier1.asm`) is the same before and
  after on the request's path, instruction for instruction and at the same offsets, and differs only in the cold throw block (the
  `ThrowIfNull` call against the helper call and throw) and so in the code size (2,404 against 2,372 bytes); and the pair, run twice
  more interleaved under the same guard (`measure-rerun2/jit`, `measure-rerun3/jit`), measured Keryx 10.4 → 11.6 ns and 10.7 → 9.92
  ns (the floor 9.10 → 9.32 and 8.61 → 9.71 ns). Over the three pairs the after side measured 9.92 to 12.0 ns and the before side 10.4
  to 10.7 ns, 0.6 ns slower on average, with the sign not the same in every pair: a measured difference of the same code at different
  addresses (as `FloorCopy` above), not of the code on the request's path. The
  comparison rows whose generated `Send` or `Stream` changed in source, with the typed rows and `Publish` beside them (Baseline and Keryx
  only): `SendSyncDepth0` generic 2.50 → 2.44 ns, `SendSyncDepth8` 2.68 → 2.69 ns, `StreamDepth0` 634 → 631 ns, `PublishTo1` 3.19 → 3.21
  ns, `RealWorldPing` 5.76 → 5.80 ns, `RealWorldBehaviors` 126 → 129 ns, typed 0.00 → 0.00, 0.49 → 0.57, 620 → 636, 0.48 → 0.37, 2.22 →
  2.20 and 123 → 122 ns (typed code unchanged). Under NativeAOT: `DispatchScale20`, `50`, `100` and `1000` Keryx 13.3 → 13.2, 33.8 → 32.8,
  34.8 → 33.9 and 36.9 → 36.0 ns; the comparison rows, Keryx generic `SendSyncDepth0` 3.28 → 3.53 ns (run again: 3.50 → 3.19 ns),
  `SendSyncDepth8` 3.26 → 3.20 ns, `StreamDepth0` 924 → 920 ns, `PublishTo1` 6.20 → 6.31 ns, `RealWorldPing` 4.95 → 5.10 ns (run again:
  4.87 → 4.96 ns) and `RealWorldBehaviors` 151 → 155 ns (typed, unchanged code, 149 → 152 ns), all within their run-to-run spread; the
  other libraries' dispatch-scaling rows moved by up to 3.7 ns with unchanged code. A first round of the same pairs with the inline-`new`
  version (`measure-after1/`, `measure-after1-rerun/`) gave the same picture (JIT `DispatchScale1000` 28.2 → 23.9 ns; NativeAOT 36.2 →
  36.4 ns at 1,000 types), and its one suspicious row, `SendSyncDepth8` generic under the JIT (2.68 → 3.20 ns), measured 2.68 → 2.68 ns
  when the pair ran again.
- **Evidence** (the session scratchpad's `dispatchperf/`): `jitdisasm/` (Tier 1 listings: `k1000-callsites.asm` for the interface call site,
  `k1000.asm` and `send-20-100.asm` for `Send<int>` and the arms before, `cmp-before-send.asm` and `cmp-after2-send.asm` for the
  before/after comparison at 20, 100 and 1,000 types, `cmp50-{before,after}-send-tier1.asm` at 50, `after-d20-send.asm` for the rejected
  inline sections); `aotdisasm/` (`bdn-probe.o` and `.nm`, the benchmark runner's NativeAOT object, with `bdn-probe-d20-arm.s`,
  `bdn-probe-d1000-send.s`, `bdn-gvmlookup.s` and `ilc-inline-experiment.s`); `probe58-src/` and `tools/gen_shapes.py` (the scratch
  benchmark classes); `probe/` and `shapes2/` (their runs, the numbers above from the run of each that nothing overlapped, in `results/`;
  `status.txt` lists the overlapped runs before it; `shapes/` is an earlier set whose runs all overlapped); `hops/` (a standalone harness;
  `hops-cmp-{before,after}/` and `hops-cmp50-{before,after}/` its copies for the listings); `measure/` (the final pairs, `tables.md` per
  side) and `measure-rerun2/` (two NativeAOT pairs run again, and a JIT `DispatchScale50` pair) and `measure-rerun3/jit` (another),
  `measure-after1/` and `measure-after1-rerun/` (the first round), `measure-inline-arms/` (the inline sections: `jit/`, and `aot/` and
  `aot2/` from the review); `run.sh`, `interleave.sh`, `interleave2.sh` and `review-measure.sh`.

Folded into the ADR (status, thirtieth amendment; Generic entry points; Benchmarks, dispatch scaling; Alternatives considered), the
README ("Send across 20, 50, 100 and 1,000 request types": the run, the four tables and the notes), handoff.md and whats-left.md. No
term changes (CONTEXT.md has no dispatch term that changed).

**Update** (2026-11-29 and 30, owner decision 62, OQ-89): the benchmark builds no longer call the verification probe, and ILC inlines
every dispatch-scaling handler into Keryx's arm, so under NativeAOT a request takes one call after `Send`, as the floor's does. In that
step's adjacent NativeAOT pairs Keryx's generic `Send` measured 13.2 → 4.65 ns at 20 types (the floor 4.03 ns after), 33.5 → 20.8, 33.4
→ 20.6 and 35.9 → 24.1 ns at 50, 100 and 1,000 (the floor 20.9, 23.0 and 24.7 ns after). What is left at 20 types, 0.6 ns (1.15 times
the floor; under the JIT 1.14 times in the README's run), is the caller's resolution of the generic virtual
`IMediator.Send<TResponse>` (above) against the floor's static call; above the threshold Keryx measured at or below the floor (0.90 to
0.99 times), which was not investigated.

**Update** (2026-11-30, decision 64, the orchestrator's default within decision 58's scope): generic `Publish<TNotification>` was
checked for the cost found in `Send` above and is unaffected, so nothing changed. It still checks with `if (notification is null) {
throw new ArgumentNullException(nameof(notification)); }` in the method itself (not `ThrowIfNull(object)`, which would box a struct
notification), the shape whose cold block made the JIT save and restore a register in `Send` at 20 types.

- **How.** A scratch harness, built twice from two `git worktree` copies: once with the generated code as it is, once with the helper
  pattern (`throw __NotificationIsNull();`, with a non-inlined `__NotificationIsNull()` that returns
  `new ArgumentNullException("notification")`). It holds hosts with 20 and 40 notification types in the `JumpTableDispatchTests`
  notification shape (unsealed records, one static handler each), below and above the 32-type threshold, and the benchmark host
  `Keryx.Benchmarks.KeryxHost` as built, with no dispatch or context padding: its generic `Publish` dispatches 10 notification types
  (`Pinged`, `TypicalPinged`, `LoggedPinged`, `QueryPinged` and `ParallelQueryPinged`, each 1 and 5, `PublishTo1`'s `Pinged1` among
  them) through the below-threshold exact-type `when` chain. Each host's generic `Publish` is called through `IPublisher` or `IMediator`
  until Tier 1.
- **The JIT.** The Tier 1 code of `Publish<__Canon>` (`DOTNET_JitDisasm`, arm64; Dynamic PGO at 20 types and in the benchmark host,
  Synthesized PGO at 40 types, as the listings report) has the same prolog and saves the same registers in both builds in every host. It
  saves x19 and x20 (in the benchmark host x21 too) because the notification and the token have to survive the helper call that
  `notification.GetType()` makes when the method table has no cached type object yet, and every arm restores them before it tail-calls
  its core. At 20 and 40 types the notification's path has the same instructions at the same offsets and only the trailing throw block
  differs (at 20 types the helper build also has an extra block label at 0x1C). In the benchmark host the JIT places the throw block
  after the first arm, at offset 0xC4, so with the helper the later arms keep the same instructions but sit 0x44 bytes earlier. The throw
  block is `CORINFO_HELP_NEWSFAST`, the resource string and the constructor, against the helper call. With the helper the method is 68
  bytes smaller (1,308 → 1,240 and 1,684 → 1,616 bytes at 20 and 40 types, 1,240 → 1,172 in the benchmark host).
- **NativeAOT.** ILC's code of the same builds, published for NativeAOT and read from the object files, is the same: the same prolog
  (x19 to x22 saved either way) and the same path. Only the cold block differs, by 7 instructions at 20 and at 40 types and by 6 in the
  benchmark host.
- **Not run.** No benchmark was run, since no code changed. A value-type `TNotification` was not listed, and neither was the benchmark
  host built with `KeryxDispatchPadding=true` (42 types, above the threshold); the 40-type host covers that path.
- **Evidence.** The session scratchpad's `publishnull.noindex/`: `jitdisasm/{before,after}-{PubNull20,PubNull40,KeryxHost10}-tier1.asm`,
  with each run's full output in `jitdisasm/{before,after}-publish-all.asm`;
  `aotdisasm/{before,after}-{PubNull20,PubNull40,KeryxHost10}-publish.s`; `helper-variant.patch` (the helper pattern); the harness in
  `harness/`, `tools/make_hosts.py` (the scratch hosts) and `tools/split_tier1.py`. The benchmark host's listings were first saved as
  `KeryxHost55`, a count of its notification types that included `Padding.cs` (32, behind `KERYX_DISPATCH_PADDING`) and
  `ContextPadding.cs` (13, behind `KERYX_CONTEXT_PADDING`), neither of which the harness built; the first version of this update and
  commit `dbb35b1` repeated that count as "20, 40 and 55 types".

**Update** (2026-12-01, owner decision 68): the 100-type host is no longer in the suite ("Dispatch-scaling sizes", at the end); the
measurements above at 100 types are kept as the record, and the README's tables are now 20, 50 and 1,000 types.

### OQ-89: The verification probe's call still keeps ILC from inlining the benchmark handlers (2026-11-29)

Raised by the review of owner decision 58's step (OQ-88). Owner decision 34 (OQ-73) compiles the verification probe's body out of the
builds BenchmarkDotNet makes: under `KeryxBenchmarksProbe=false`, `Keryx.Benchmarks.Common` is built with `KERYX_BENCHMARKS_NO_PROBE`,
`Probe.Enabled` is a `const` `false` and `Probe.Hit()` and `Probe.Hit(int)` are empty `AggressiveInlining` methods. The call stays: every
benchmark subject's handlers and behaviors are compiled in their own projects, which do not define the symbol, and call `Probe.Hit`
whatever its body. Under the JIT that costs nothing (Tier 1 inlines the empty method and then the handler into its caller). Under
NativeAOT it keeps ILC from inlining the handler:

- **The call blocks inlining.** In a scratch NativeAOT build of the 20-type dispatch-scaling host (the session scratchpad's
  `dispatchperf/aotdisasm/ilc-inline-experiment.cs` and `.s`), a copy of `Ping0001Handler.Handle` without the probe call was inlined
  into its non-inlined caller (`ViaLocalNoProbe`: the body is `ldr`, `lsl`, no call), and copies calling `Probe.Hit(1)`, `Probe.Hit()`
  or an empty `AggressiveInlining` method of the same assembly were not (`ViaLocal`, `ViaLocalHitNoArg`, `ViaLocalLocalHit`: each a
  `bl` to the handler). The generated `InvokeAsync` was inlined and the handler it calls was not (`ViaInvokeAsync`). In the benchmark
  runner's own NativeAOT object (`aotdisasm/bdn-probe-d20-arm.s`) the handler's code has no call left, since the empty `Probe.Hit` was
  inlined into it, and Keryx's arm still calls the handler: ILC decides on the handler's IL, which has the call.
- **What it costs in the dispatch-scaling rows.** Keryx's generic `Send` calls a non-inlined arm per request type (ADR 0001, Generic
  entry points), and under the JIT the arm inlines the handler, so the arm is the only call after `Send`, as the floor's handler call
  is (the floor's handlers are not inlined, by design). Under NativeAOT the arm calls the handler too. A hand-written dispatch over the
  floor's types with that extra hop (`NonGenericHop`, OQ-88's probes, the NativeAOT run nothing overlapped in `shapes2/aot`) measured
  12.0 ns against the floor's 4.17 ns at 20 types and 35.8 against 25.8 ns at 1,000; with 65,536 requests over the 20 types
  (`LongSequence20`) 21.0 against 9.72 ns, where Keryx measured 19.9 ns through `IMediator` and 17.2 ns through its class. That is the
  main part of the constant 9 to 12 ns by which Keryx's generic `Send` is above the floor under NativeAOT in the README's dispatch-scaling
  tables; the rest is the generic virtual call (OQ-88).
- **Elsewhere.** Every subject's handlers and behaviors call the probe, so any NativeAOT row in which ILC would otherwise inline a
  handler or behavior, for any library, also measures that call. Which rows that is was not measured.
- **Interim:** the benchmarks keep the call. The README's dispatch-scaling note and its NativeAOT note and the ADR's Benchmarks section
  say that the probe's body is compiled out of the benchmark builds and its call is not. Nothing in Keryx's generated code changes.
- **Proposal:** remove the call from the IL of the benchmark builds, not only its body, in one of two ways: (a) put
  `[Conditional("KERYX_BENCHMARKS_PROBE")]` on `Probe.Hit()` and `Probe.Hit(int)` (both return `void`) and define
  `KERYX_BENCHMARKS_PROBE` in every benchmark subject's build unless `KeryxBenchmarksProbe=false` (in
  `test/benchmark-subjects/Directory.Build.props`), so the compiler drops each call in the benchmark builds and no subject's source
  changes (the generators' `--check` output stays the same); or (b) wrap each handler's and behavior's `Probe.Hit` call in
  `#if !KERYX_BENCHMARKS_NO_PROBE`, emitted by `GenerateDispatchScale.cs` and `GenerateFanOut.cs` and added by hand to the other
  subjects, with the symbol defined for every subject. Prefer (a), one attribute and one property. `Probe.IsCompiledOut()` and its
  `[GlobalSetup]` guard stay; `--verify` keeps the calls. Then re-measure the NativeAOT half of the comparison suite (every class, since
  every subject calls the probe) and the dispatch-scaling classes, and update the README's NativeAOT tables, its dispatch-scaling
  NativeAOT columns and their notes. The JIT rows are not expected to move (the JIT already inlines the empty call); measure a few to
  confirm.
- **Decision** (owner decision 62, 2026-11-29): proposal (a). `[Conditional("KERYX_BENCHMARKS_PROBE")]` on `Probe.Hit()` and
  `Probe.Hit(int)`; `KERYX_BENCHMARKS_PROBE` defined in every project that calls the probe unless `KeryxBenchmarksProbe=false`; `--verify`
  keeps the calls and checks every count. Prove with ILC's code that the dispatch-scaling handlers are now inlined into Keryx's arms and
  with IL that BenchmarkDotNet's builds have no call, then re-measure the NativeAOT half of the comparison suite (every class), every
  dispatch-scaling class under NativeAOT and a few JIT rows as before/after pairs, and update the README's NativeAOT tables and notes.
- **Change.** `Probe.Hit()` and `Probe.Hit(int)` carry `[Conditional("KERYX_BENCHMARKS_PROBE")]` (both return `void`), so the compiler drops
  each call, arguments included, wherever it is compiled without the symbol. `test/benchmark-subjects/Directory.Build.props` defines
  `KERYX_BENCHMARKS_PROBE` for every project under it unless `KeryxBenchmarksProbe` is `false`: every benchmark subject and
  `Keryx.Benchmarks.Common`, which are the projects that call the probe (a grep finds no call in `Keryx.Benchmarks`, which only reads the
  counts). The same symbol replaces `KERYX_BENCHMARKS_NO_PROBE` (OQ-73) in `Probe.cs`: without it `Probe.Enabled` is a `const` `false`,
  `Hit`'s body is empty and `IsCompiledOut()` is true, so `Keryx.Benchmarks.Common.csproj` no longer defines a symbol of its own. No subject
  source changed, and both generators' `--check` pass with the files as they were. `--verify` (the runner's own build, which never sets the
  property) keeps every call and checks every count; `Probe.IsCompiledOut()` and the `[GlobalSetup]` guard stay, and the CI Dry jobs still
  run them. Since each calling project decides on its own calls, `IsCompiledOut()` only says how Common was built, so after the review of
  this step (2026-11-30) the guard checks the subjects too: `test/benchmark-subjects/Directory.Build.targets` gives every project
  compiled with `KERYX_BENCHMARKS_PROBE`, whatever defined it (the props file or a project's own `DefineConstants`), the assembly
  metadata `KeryxBenchmarksProbe`, and `ComparisonBenchmark.Setup()`, after building the subjects, throws when a loaded
  `Keryx.Benchmarks.*` assembly carries it (the loaded assemblies, since NativeAOT cannot list an assembly's references; under the JIT
  every subject a benchmark call runs is loaded by then, and under NativeAOT every assembly of the executable is listed).
- **IL** (`ilspycmd -il`, call sites of `Probe::Hit` per assembly; `oq89.noindex/il/`). The runner's own build: 7,132 in 35 assemblies
  (1,000 in each 1,000-type subject, 175 or 176 in each fan-out subject, 22 to 46 in each comparison subject, 5 in Common, none in
  `Keryx.Benchmarks`). BenchmarkDotNet's builds, kept with `--keepFiles` from Dry runs of `DispatchScale20` and `SendSyncDepth8`: none in
  any assembly of the JIT build or of the NativeAOT build. At 68f4e36, BenchmarkDotNet's NativeAOT build of the same filter had all 7,132.
- **ILC's code** (llvm-objdump of the object ILC wrote for BenchmarkDotNet's NativeAOT build, at 68f4e36 and with this change;
  `oq89.noindex/aotdisasm/`, `arms.py` lists the arms each host's `Send<Int32>` branches to and the handler calls in them). In the 20, 50,
  100 and 1,000-type hosts, every arm called its handler before (20, 50, 100 and 1,000 `bl ...Ping{n}Handler__Handle`), and none does
  after: each arm is the handler's body (load the request's value, shift it, build the `ValueTask<int>`, return), as under the JIT. The
  1,170 handler bodies of those hosts are gone from the object; the floor's handlers, `NoInlining` by design, keep theirs.
- **Tests:** no test changed. Build, 1,692 tests, `--verify` (372 comparison benchmarks under the JIT, net10.0 and net11.0; 333 and 39 n/a
  in the NativeAOT publish) and both generators' `--check` pass. No snapshot changed (no generator code changed). The subject guard was
  checked both ways with Dry runs of `DispatchScale20` and `SendSyncDepth0` (`oq89.noindex/guard/`): as committed, every case runs under
  the JIT and NativeAOT; with `KERYX_BENCHMARKS_PROBE` defined unconditionally in `Keryx.Benchmarks.Dispatch20.KeryxHost.csproj` (a
  scratch copy), the JIT run fails `DispatchScale20`'s 5 cases and the NativeAOT run all 14, each naming that subject.
- **Measured** (2026-11-29 and 30, the README's job; before = 68f4e36, after = 68f4e36 with this change, two `git worktree` copies under
  the session scratchpad's `oq89.noindex/`, where Spotlight does not index; MSBuild node reuse, the MSBuild server and shared compilation
  off). Each class ran on one copy and then on the other before the next class, the side that went first alternating. Each run started
  after four samples 10 s apart in which no developer process outside the run's tree (dotnet, MSBuild, the compiler server, ILC, language
  servers, MCP servers, Spotlight's `mds`, `mds_stores` and `mdworker`) was over 20% CPU or 40% in sum, no other process over 50% and the
  5-minute load average under 6, and ps was sampled every 3 s while it ran. The machine was in use and busy with macOS background work
  (Photos and media analysis, CoreSpotlight, `biomesyncd`, browsers, the Claude desktop app), so the rule for an overlapped run tightened
  to what was measured as the night went on, and every number quoted comes from a measurement nothing overlapped:
    - until 18:50 a run counted as overlapped when any sample of it, the build included, had such a process (most of the JIT pairs and
      `DispatchScale20`; up to nine attempts a side);
    - from 18:50 when a sample in which one of BenchmarkDotNet's benchmark processes ran, or the sample either side of it, had one
      (`attempt_ok.py`; the runs before were judged again by this rule, and each side takes its first attempt that passes);
    - from 21:35 per benchmark case: BenchmarkDotNet runs each case in a process of its own, a case's measurement comes from the first
      attempt in which nothing overlapped its own process, and a re-run runs only the cases still missing (`cases.py`; `cases.txt` in a
      run's folder says which attempt each case comes from). A run that spanned a suspension of the machine counted as overlapped.
      Every attempt's report, log, watcher samples and overlaps are kept (`runs/<jit|aot>/<class>/<side>/`, `status.txt` per side);
      `pairs.md` holds the before/after tables, `tables.py` makes them.
    - **Adjacency** (the review of this step, 2026-11-30). Since each side took its own first passing attempt, or each case its own, a
      pair's two measurements of a case were not always close in time: under NativeAOT `SendSyncDepth8`'s were 16 minutes to two hours
      apart (the before side's direct call, Keryx `IMediator` and ZeroAlloc `IMediator` came from its sixth attempt, run about two hours
      after the after side's), `DispatchScale20`'s 39, `DispatchScale1000`'s 18 and `SendSyncDepth0`'s up to 37, besides
      `DispatchScale50`'s 48 (re-paired the morning before the review). `tables.py pairs` now gives each case's gap between the starts of
      the two attempts it comes from and fails listing every case over 15 minutes, and those four classes ran again as adjacent pairs
      (`pair-adjacent.sh` and `run1.sh`: one attempt of each side back to back under the same guard, the side that goes first alternating
      by round, a round counted only when nothing overlapped either side's benchmark processes, and otherwise run again whole; 1 to 3
      rounds each; `runs/aot/<class>-r2/`, the after copy with the subject guard above, which no measured code calls). Every pair now
      compares measurements 3 to 12 minutes apart (the NativeAOT pairs at most 11), and the numbers below and the README's are those pairs'.
    - **JIT pairs** (the JIT rows should not move: Tier 1 already inlined the empty call): `SendSyncDepth0` Keryx typed 0.00 → 0.00 ns,
      `IMediator` 2.48 → 2.45 ns, the direct call 0.00 → 0.00 ns; `DispatchScale20` Keryx 4.36 → 4.29 ns (floor 3.88 → 3.85 ns);
      `DispatchScale1000` 23.6 → 23.5 ns (floor 13.1 → 12.8 ns); `RealWorldPing` typed 2.25 → 2.20 ns, `IMediator` 6.35 → 5.81 ns, the
      direct call 2.23 → 2.22 ns. The other libraries' rows moved by under 2 ns but three: MediatR at 20 types (89.0 → 69.4 ns; the
      README's run measured 70.3 ns, so the before side was the outlier), ZeroAlloc.Mediator's static class at depth 0 (8.60 → 9.90
      ns, a standard deviation of 2.7 ns on the after side) and Mediator scoped at 1,000 types (231 → 236 ns, +2.1%). Nothing moved that
      the change could move, so the README keeps its JIT tables.
    - **NativeAOT, dispatch scaling** (adjacent pairs, before → after, the floor in brackets): Keryx's `IMediator` 13.2 → 4.65 ns at 20
      types (4.03 → 4.03), 33.5 → 20.8 ns at 50 (20.6 → 20.9), 33.4 → 20.6 ns at 100 (22.5 → 23.0) and 35.9 → 24.1 ns at 1,000 (23.3 →
      24.7): 3.28 → 1.15, 1.63 → 0.99, 1.48 → 0.90 and 1.54 → 0.98 times the floor. The first pairs of 20, 50 and 1,000 types measured
      the same (12.8 → 4.45, 33.6 → 19.8 and 35.6 → 24.9 ns). Mediator scoped and singleton moved by up to 6.6 and 1.0 ns: their
      handlers lost the call too, but ILC calls them through an interface either way.
    - **NativeAOT, comparison classes as pairs** (`SendSyncDepth0`, `SendSyncDepth8`, `PublishTo1`, `RealWorldPing`,
      `RealWorldBehaviors`, `StreamDepth0`): the direct call's synchronous `Send` 1.38 → 0.49 ns at depths 0 and 8 (ILC now inlines its
      handler into the benchmark), Keryx's typed `Send` 1.44 → 0.56 ns at depth 0 and 1.43 → 1.45 ns at depth 8, its `IMediator` `Send`
      3.22 → 2.73 ns at depth 0 and 3.22 → 2.86 ns at depth 8 (the first, non-adjacent pairs: 3.15 → 2.69 and 3.22 → 3.20 ns), and
      Immediate.Handlers 20.8 → 18.7 ns at depth 0 and 24.8 → 23.2 ns at depth 8 (20.4 → 18.7 and 24.3 → 23.0 ns in the first pairs).
      Every other row of those six classes, every library's, stayed within its run-to-run spread (the largest moves: Mediator scoped's
      `IMediator` with behaviors 249 → 260 ns, the stream rows by up to 24 ns of about 920), and no row's bytes changed. So outside the
      dispatch-scaling classes the probe call cost something where a handler is otherwise small enough for ILC to inline: the direct
      call's synchronous `Send`, Keryx's typed `Send` with no behaviors, and Keryx's generic and Immediate.Handlers' `Send` with and
      without behaviors (0.4 to 0.5 and 1.6 to 2.1 ns), where what ILC now inlines was not looked at.
    - **NativeAOT, the other classes** (the after copy only, 36 classes, for the README's tables): 13 classes needed one attempt and 23
      needed 2 to 5, re-running only the cases that overlapped (the paired sides needed 1 to 14, the most before the per-case rule); no
      attempt failed and every case of every class has a measurement nothing overlapped. They are not compared with the README's earlier
      NativeAOT run (bdaf06f, another commit, before decision 58). The rows that the pairs say the probe call could affect measure as the
      pairs do: the direct call's synchronous `Send` 0.50 ns at depths 1 and 3, Keryx's typed `Send` 0.56 ns at both, its `IMediator`
      `Send` 2.77 and 2.81 ns; with 8 behaviors ILC no longer inlines Keryx's whole typed pipeline into the benchmark (1.45 ns, as before
      the change). Outside the yielding scenarios Keryx's NativeAOT rows allocate what its JIT rows allocate, except in the SQLite and
      async-handler rows (16 B less), as in the earlier run.
- **What is left of Keryx's NativeAOT gap in the dispatch-scaling rows.** At 20 types Keryx's generic `Send` measures 0.6 ns above the
  floor (1.15 times; under the JIT 1.12 times in this step's JIT pair, 1.14 in the README's run): what is left is the caller's resolution
  of the generic virtual `IMediator.Send<TResponse>` (`GVMLookupForSlot`, OQ-88) against the floor's static call; both now make one call
  after the dispatch. Above the threshold Keryx measured at or below the floor (0.90 to 0.99 times), where differences of a nanosecond or
  two are code placement and run-to-run spread (OQ-88); why it measured below was not investigated. OQ-90's inline sections were
  proposed to remove the arm's call to the handler, which ILC now inlines.

Folded into the ADR (status, thirty-first amendment; Generic entry points; Benchmarks: the probe, dispatch scaling and the README's
runs; Alternatives considered), the README (the NativeAOT tables and notes, the dispatch-scaling NativeAOT columns and notes, the
benchmark run description), handoff.md, whats-left.md and OQ-73, OQ-88 and OQ-90 (a line each). No term changes (CONTEXT.md has no
probe or benchmark-build term).

### Hosts intercept their own calls (2026-11-29)

Owner decision 61 (2026-11-29): hosts route their own `ISender`/`IPublisher`/`IMediator` calls to the typed overloads through C#
interceptors. The owner first asked for generated extension methods on `ISender`/`IPublisher`, one per request type; those would never
bind, because C# considers extension methods only when no instance method applies, and the generic `Send<TResponse>`, `Stream<TItem>`
and `Publish<TNotification>` apply to every request (C# 14 extension blocks follow the same rule). The owner chose interceptors, on by
default with an opt-out.

- **Decision.** In a host's own source, the host generator intercepts every invocation of `ISender.Send<TResponse>`,
  `ISender.Stream<TItem>` and `IPublisher.Publish<TNotification>` through `ISender`, `IPublisher` or `IMediator` receivers when the
  argument's static type (before its conversion to the parameter type) is a composed type with a typed overload on `KeryxMediator`: a
  sealed request or stream request, or a notification. A `KeryxMediator` receiver already binds the typed overload and is not
  intercepted; libraries' call sites stay generic. Each interceptor is non-generic with the constructed signature, calls the typed
  overload when the receiver `is KeryxMediator` (`Unsafe.As` for a sealed reference request, an unbox for a struct) and makes the
  original interface call otherwise; observable behavior, exceptions (null arguments included) and diagnostics are the generic path's,
  and KRX021 still reports a boxed struct request. One interceptor per (method, argument type) with every `[InterceptsLocation]` for it
  (`SemanticModel.GetInterceptableLocation`, the versioned form), in a `file static class` in the fixed namespace `Keryx.Generated`, with
  a generated `file` `InterceptsLocationAttribute`. The build props add `Keryx.Generated` to `InterceptorsNamespaces` in a host; a new
  `KeryxInterceptCalls` property (a `CompilerVisibleProperty`, default `true`) set to `false` turns interception off.
- **Change.** `InterceptedCalls` (`src/Keryx.Analyzers/Hosts/InterceptedCalls.cs`) finds the calls: a syntax provider over invocations
  of a member named `Send`, `Stream` or `Publish` (member access or `?.` binding) projects each, from its `IInvocationOperation`, to an
  equatable model when the target method's definition is `ISender.Send`, `ISender.Stream` or `IPublisher.Publish`, the receiver's own
  static type (any implicit conversion stripped) is `ISender`, `IPublisher` or `IMediator`, the argument's type before its implicit
  conversion is a non-generic class or struct, the type argument can be written in the generated file (no type parameter, file-local,
  anonymous or inaccessible type), the call is not in an expression tree (the compiler intercepts there too, which would change the
  tree; found by a test), and `GetInterceptableLocation` gives a location. Only a conversion that keeps the object (identity, implicit
  reference or boxing) is looked through: after a user-defined conversion, which `Publish<TNotification>` allows, the object passed is
  the conversion's result, so the call is not intercepted (the review found that `Publish<NoteB>(noteA)` with an implicit conversion
  handed `NoteA`'s handler the `NoteB` through `Unsafe.As`, and that a struct-to-class conversion did not compile). The expression-tree
  test reads the operation tree, an anonymous function whose parent converts it to a `LambdaExpression` type, so the lambdas a query
  expression over `IQueryable` makes count too (the review found them intercepted when the test read lambda syntax). The syntax
  predicate also requires the tree's parse options to allow the namespace (read once per `ParseOptions` instance), so a project that is
  not a host or that opted out does no semantic work per call (a review finding). A projection of the composed host to its typed
  overloads (`TypedOverloadsModel`: the mediator namespace and its requests, streams and every notification type it knows from
  `HostComposition.Create`, as sorted (method, type, struct) entries, none where no mediator is emitted) feeds the step that keeps the
  calls whose argument type has one, so an edit that only moves a location in the host model stops at the projection (a review finding),
  and groups them by (method, argument type, type argument), so one interceptor serves every call with the same constructed signature;
  type arguments that differ only in nullability (a call in an oblivious context) get their own interceptors, and the file turns
  nullable warnings off (`#nullable disable warnings`), since an oblivious type argument does not convert to the typed overload's
  annotated return type without one. `HostEmitter.Interceptors` writes `KeryxInterceptors.Keryx.g.cs`: the `file sealed class
  InterceptsLocationAttribute` in `System.Runtime.CompilerServices` (with a constructor, so its parameters are not unread
  primary-constructor parameters) and the `file static class KeryxInterceptors` in `Keryx.Generated`, one
  `Send{n}`/`Stream{n}`/`Publish{n}` per group with its `this` parameter typed as the method's interface (`ISender` for `Send` and
  `Stream`, `IPublisher` for `Publish`), a location comment (`// Program.cs(20,29)`, a file name's control characters, U+2028 and U+2029
  shown as `?`: the review found that a file name with a line break ended the comment and broke the build) above each attribute, `if
  (sender is global::App.KeryxMediator mediator) { return mediator.Send(...); }` and then the original call. A `Publish` whose type
  argument is the argument's own type passes it as it is; with another type argument (`Publish<INotification>(placed)`) the interceptor
  converts it back with `Unsafe.As` (or unboxes a struct), and the typed overload of a notification class that is not sealed still
  dispatches on the runtime type. Interception is on when `build_property.KeryxInterceptCalls` is not `false` (case-insensitive) and the
  parse options' `InterceptorsNamespaces` feature lists `Keryx.Generated` or a parent of it, and only where the mediator is emitted.
  Only that feature counts: a test found that with only the older `InterceptorsPreviewNamespaces` the compiler reports CS9137, so a host
  whose namespaces lost `Keryx.Generated` gets no interceptors instead. `build/Keryx.targets` sets `KeryxInterceptCalls` to `true` when
  empty and appends `Keryx.Generated` to `InterceptorsNamespaces` in a host whose `KeryxInterceptCalls` is not `false` (unless it is
  listed already); `build/Keryx.props` adds `KeryxInterceptCalls` to the compiler-visible properties. They are in the targets because
  `KeryxHost` is only known there and the project's own values must come first; the Csc task reads `InterceptorsNamespaces` when
  `CoreCompile` runs. `buildTransitive/` imports `build/`, so both apply. Twelve new tracking names (`Keryx.Host.InterceptorsNamespace`
  to `Keryx.Host.Interceptors`, `Keryx.Host.TypedOverloads` among them).
- **Tests** (`Hosts/InterceptorTests`, 23 per target framework). One snapshot, `Should_Generate_Interceptors`: a request, a struct
  request, a stream request, a sealed and a non-sealed notification, each through `ISender` or `IPublisher` and through `IMediator`,
  `Publish<INotification>` of a sealed notification, and a struct notification as itself and as `INotification` (passed as it is, and
  unboxed). Which calls are intercepted, by line: through `ISender`, `IMediator`, `IPublisher`, with named arguments, through `?.`, in a
  lambda converted to a delegate and in a query over an array, and not through a `KeryxMediator` receiver (its typed overload, its
  generic method, its `Publish`), an argument typed or cast as `IRequest<T>`, an abstract request base, `INotification`, a request type
  that is not sealed or has no handler, a receiver of another class, of an interface derived from `ISender` or of a type parameter, a
  call in a generic method, in an expression tree or in a query over `IQueryable`, an argument after a user-defined conversion (class to
  class, struct to class, class to struct), and a private nested interface as the type argument. No interceptors without a host, with
  `KeryxInterceptCalls` `false` (or `False`), without the namespace, with another namespace or a child of it, or with only
  `InterceptorsPreviewNamespaces`; interceptors with the namespace alone, after another, through its parent `Keryx`, and with the
  property `true`. A host compiled with interceptors and run: the mediator returns what generic dispatch returns for each call, the
  handler's stack has the interceptor and the typed `Send` (not `Send[TResponse]`), annotated and oblivious nullable responses, the
  struct request, the stream, and every publish (the non-sealed notification's derived instance reaches both handlers, in the same order
  as generic `Publish`; the struct notification as itself and boxed; `Publish<NoteB>(noteA)`, not intercepted, reaches `NoteB`'s handler
  with the converted object), each against generic `Publish` with the call's own type argument; a null argument throws the generic
  path's `ArgumentNullException` (parameter and message) for `Send`, `Stream` and each `Publish`, each `Publish` against generic
  `Publish` with the type argument the call has without interception (called through reflection), and a null receiver a
  `NullReferenceException`; a recorder `IMediator` receives every intercepted call as the interface call with the same type argument
  (`Publish Placed INotification`, `Publish Beeped Beeped`, `Publish Beeped INotification`); KRX021 is still reported once, on the
  struct request's argument. No call-candidate outputs in a project that is not a host or a host with `KeryxInterceptCalls` `false`
  (neither gets the namespace), and some in a host; no host sources, interceptors included, with the namespace and calls to intercept,
  below C# 14 (KRX022 the only error) or below `net10.0` (KRX031 the only diagnostic); a host file named with `\n` and U+2028 compiles,
  its comment showing `?`. `HostGeneratorIncrementalTests` include the new steps (cached on an unrelated edit), and new tests show that
  a new call modifies only the interceptors, that moving a notification type in its own file (which changes the host model's locations)
  leaves the projection, the joins after it and the interceptors cached, and that an edit in a file whose only call is not intercepted
  leaves them cached. `BuildFiles/KeryxHostPropertyTests`: 13 new cases (the default, the project's `false`/`False`/`true`, a
  `Directory.Build.props` value, the namespace after the project's own and not twice, none in a library or a project with `KeryxHost`
  `false`, through `build/` and `buildTransitive/`), and `KeryxInterceptCalls` is compiler visible. The sample host
  (`samples/hosts/Keryx.Samples.Host`) has five intercepted `IMediator` calls (four interceptors) and keeps one call per method on the
  generic path (its argument cast to the interface); under the JIT it checks from its `Ping` handler's call stack that the intercepted
  `Ping` went through the interceptor to the typed overload and the cast one through generic `Send<TResponse>` (the review found that no
  sample call took generic dispatch any more and nothing checked the interception); it passes under the JIT and in the Native AOT
  publish. No existing snapshot changed. Build, 1,770 tests (885 per target framework), `--verify` (373 under the JIT, net10.0 and
  net11.0, with the interception check below; 334 and 39 n/a in the NativeAOT publish) and both generators' `--check` pass.
- **Benchmarks.** The comparison call sites are in `Keryx.Benchmarks`, which is not a host, so its rows stay generic.
  `SendSyncDepth0.Keryx_Intercepted` calls `Keryx.Benchmarks.KeryxHost.Intercepted.Send(KeryxGeneric, _keryx)`, an `AggressiveInlining`
  method in the Keryx host subject whose `mediator.Send(request)` the host intercepts, so the wrapper folds into the benchmark and the
  measured path is the interceptor's type check and the typed overload. It is in `--verify` and the scenario list with its class, and
  `--verify` under the JIT fails unless that call site is intercepted: before any benchmark it calls it once with a receiver that is not
  the host's mediator and looks for the interceptor on that receiver's call stack (the hit counts are the same on the generic path, so a
  build that lost the namespace would otherwise measure generic dispatch unnoticed; a review finding). With `KeryxInterceptCalls=false` it
  fails.
  Measured (2026-11-30, the README's job; before = 1c6b9f4, after = 1c6b9f4 with this change, two `git worktree` copies under the
  session scratchpad's `intercept.noindex/`; MSBuild node reuse, the MSBuild server and shared compilation off; `pair2.sh`, `cases.py`,
  `tables.py`, `pairs.md`). Each attempt started after four samples 10 s apart with no developer process outside the run's tree
  (dotnet, MSBuild, compilers, ILC, language servers, MCP servers, Rider, Spotlight's `mds` processes) over 20% CPU or 40% in sum, no
  other process over 50% and the 5-minute load average under 6, and ps was sampled every 3 s while it ran. A round is one attempt of each
  side back to back, the side that goes first alternating; a case counts only from an attempt in which nothing overlapped its own
  BenchmarkDotNet process, the paired cases from one attempt pair, and a round ran both sides again until every case had such a
  measurement (the machine was in use: up to four attempt pairs per round under the JIT, one under NativeAOT). A first runner that
  counted any overlap during an attempt, the build included, and a NativeAOT start whose watcher cut the command lines before the case
  name are kept (`runs/`, `runs2/aot-cut/`); no number comes from them. Before → after:
    - **JIT** (three rounds): Keryx typed 0.00 → 0.00 ns in each; `IMediator` (`Keryx_Generic`) 3.00 → 2.49, 2.43 → 2.49 and 3.03 →
      2.46 ns (the same generated mediator on both sides; the before side moved between 2.4 and 3.0 ns from round to round); the direct
      call 0.00 to 0.02 ns on both. **Intercepted 0.32, 0.38 and 0.38 ns**.
    - **NativeAOT** (two rounds): typed 0.51 → 0.59 and 0.51 → 0.52 ns; `IMediator` 2.65 → 2.65 and 2.67 → 2.98 ns; the direct call
      0.59 → 0.59 and 0.59 → 0.60 ns. **Intercepted 1.92 and 1.91 ns**: ILC tail-calls the interceptor, whose fallback keeps a frame
      (OQ-91; that listing was of a plain publish, and in BenchmarkDotNet's build ILC had inlined the interceptor with one saved register
      pair, as OQ-91's correction says; decided by owner decision 65, 1.49 and 1.51 ns since).
    - 0 B in every case.
      The review fixes leave the benchmark host's generated interceptors byte for byte the same (its `KeryxInterceptors.Keryx.g.cs` compared
      before and after them), and the benchmark's own code is unchanged, so these measurements stand. The README's JIT cell is the median of
      the three rounds, 0.38 ns.
- **Folded** into the ADR (status, thirty-second amendment; Opting in; Which projects may target what; Package and assemblies; Mediator;
  Incremental generation rules, the hint names; Benchmarks), the README (Installation, Quick start, Hosts, the synchronous `Send` tables
  under the JIT and NativeAOT), CONTEXT.md (**interceptor**), handoff.md, whats-left.md and samples/hosts/README.md.

### OQ-90: Inline dispatch sections measured faster under NativeAOT and slower under the JIT (2026-11-29)

Raised by the review of owner decision 58's step (OQ-88). Owner decision 58 measured inline `Unsafe.BitCast` sections in place of the
arm methods (each section `return Unsafe.BitCast<ValueTask<X>, ValueTask<TResponse>>(__Send{n}(r, cancellationToken));`, for class
requests up to `DispatchThreshold`; struct requests and the index switch above the threshold keep their arms) and rejected them on the
JIT's numbers. Measured under NativeAOT too after the review, they help there:

- **Measured** (`DispatchScale20`, the README's job, the shipped generator against the same with inline sections, two `git worktree` copies
  of 990e62a, interleaved, two rounds, the quiet-machine guard, every number from a run nothing overlapped; the session scratchpad's
  `dispatchperf/measure-inline-arms/`). Under NativeAOT: Keryx 13.2 → 6.97 ns and 13.4 → 6.97 ns, the floor 4.01 and 4.01, 4.02 and 3.97 ns,
  0 B in all four (`aot/`, `aot2/`). Under the JIT (decision 58's earlier pair, `jit/`: the arms of 990e62a against inline sections with the
  first version of the null check): 4.4 → 10.1 ns, the floor 3.99 and 3.93 ns, because the JIT inlines every core into `Send<TResponse>` and
  zeroes a 0x170-byte frame of their results on every call. A hand-written dispatch of the inline shape measured 295 ns (JIT) and 343 ns
  (NativeAOT) at 1,000 types, so the inline shape is for the type-pattern switch only.
- **Why it helps under NativeAOT.** Keryx's arm calls the handler, which ILC does not inline (OQ-89), so a request takes two calls after
  `Send` there and one with inline sections, as the floor does. That measurement includes the probe call of OQ-89; with the call
  removed, ILC may inline the handler into the arm and the difference may shrink.
- **Since OQ-89** (decided 2026-11-29, owner decision 62): the benchmark builds no longer call the probe, and ILC inlines every
  dispatch-scaling handler into its arm, so a request takes one call after `Send` under NativeAOT too. In that step's adjacent pair
  (2026-11-30) `DispatchScale20` measured Keryx 13.2 → 4.65 ns under NativeAOT (the floor 4.03 and 4.03 ns), with the arms; the inline
  sections were not measured again there (that is this entry's next step, owner decision 63).
- **Re-measured** (owner decision 63, 2026-11-30). Two `git worktree` copies of dccae16: the arms as shipped, and the same with the inline
  sections (decision 58's patch re-applied to `Send`'s emitter only, since the null check it also carried had shipped; the generated
  `KeryxMediator` of `Keryx.Benchmarks.Dispatch20.KeryxHost` and `Keryx.Benchmarks.KeryxHost` differs only in the sections). The README's
  job, two rounds per class, the side that runs first alternating by round, both sides of a case from one attempt pair run back to back,
  under the measurement rule: before each attempt four samples 10 s apart with no developer process outside the run's tree over 20% CPU
  (40% in sum), no other process over 50% and the 5-minute load under 6; ps every 3 s during it; a case counts only from an attempt pair
  in which nothing overlapped its benchmark process on either side, and the pair ran again otherwise (MSBuild node reuse, the MSBuild
  server and shared compilation off, artifacts in a `.noindex` folder). Under NativeAOT (arms → inline, round 1 and round 2):
    - `DispatchScale20` `Keryx_Generic`: 4.49 → 4.84 and 4.46 → 4.84 ns (the floor 4.11 → 4.19 and 4.14 → 4.20 ns), 0 B.
    - `SendSyncDepth0` `Keryx_Generic`: 2.67 → 5.64 and 2.60 → 5.62 ns; `Keryx_Typed` 0.51 → 0.56 and 0.49 → 0.57 ns; the direct call
      0.62 → 0.48 and 0.61 → 0.49 ns (the same code on both sides: where it lands), 0 B.
    - `SendSyncDepth8` `Keryx_Generic`: 2.82 → 5.65 and 2.90 → 5.60 ns; `Keryx_Typed` 1.43 → 1.44 and 1.44 → 1.45 ns; the direct call
      0.61 → 0.50 and 0.62 → 0.51 ns, 0 B.
    - `RealWorldPing` `Keryx_Generic`: 4.96 → 5.58 and 4.94 → 5.60 ns; `Keryx_Typed` 3.42 → 3.49 and 3.44 → 3.47 ns; the direct call
      3.46 → 3.47 and 3.44 → 3.48 ns, 32 B in all.
    - `RealWorldBehaviors` `Keryx_Generic`: 157.1 → 156.3 and 157.8 → 156.3 ns (errors 2.1 to 3.3 ns); `Keryx_Typed` 151.0 → 152.4 and
      152.2 → 154.0 ns; the direct call 137.4 → 139.2 and 138.3 → 140.9 ns, 520 B in all.

    Under the JIT, to check decision 58's JIT finding: `DispatchScale20` `Keryx_Generic` 4.50 → 4.39 and 4.92 → 4.41 ns (the floor 3.98 →
    4.08 and 3.98 → 3.96 ns), so at 20 types the inline sections no longer measure slower under the JIT. Decision 58's 10.1 ns was
    measured with the first version of the null check, `throw new ArgumentNullException(...)` in `Send` itself, whose cold block OQ-88
    found makes the JIT save registers in the prolog; with `__RequestIsNull()` the sections measure as the arms there. This pair's JIT
    code was not disassembled, so how much of decision 58's 0x170-byte frame came from that check is not shown. Because the ADR's reason
    changes, the comparison host was measured under the JIT too: `SendSyncDepth0` `Keryx_Generic` 2.55 → 4.63 and 3.04 → 4.28 ns,
    `SendSyncDepth8` 2.76 → 3.93 and 2.79 → 4.35 ns (`Keryx_Typed` 0.00 ns at depth 0 and 0.45 to 0.55 ns at depth 8 on both sides), 0 B.
    Every case of every round came from an attempt pair nothing overlapped; 11 of the 16 class rounds needed more than one pair (under
    NativeAOT `DispatchScale20` and `RealWorldPing` round 1, `SendSyncDepth0` round 2, and `SendSyncDepth8` and `RealWorldBehaviors` both
    rounds, two or three pairs; under the JIT `SendSyncDepth0` and `SendSyncDepth8` both rounds, two to four), mostly for macOS services
    (`corespotlightd`, `mediaanalysisd`, `biomesyncd`) and the Claude app's renderer and terminal shell. Saved in the session scratchpad's
    `oq90.noindex/` (`aot-pairs.txt`, `jit-pairs.txt`, the reports and logs under `runs/`, `pair.sh`, `cases.py`, `tables.py`,
    `inline-sections.patch`, `generated-arms-vs-inline.diff`).

- **Why they no longer help** (objdump of the objects ILC wrote for a NativeAOT Dry run of each copy, `oq90.noindex/disasm/`). With the
  arms, `Send<int>` has no frame beyond the frame pointer and link register: it compares the method table and branches to the arm, into
  which ILC has inlined the handler, so a request takes one jump after `Send`. With inline sections ILC inlines each core into `Send`, and
  the reinterpreted `ValueTask` goes through the stack: at 20 types `Send` keeps a 32-byte frame, zeroes 16 bytes of it on every call and
  builds the result there (0.35 to 0.38 ns more than the arms); in the comparison host, whose 13 request types have pipelines with behaviors
  and asynchronous handlers, it keeps a 0x150-byte frame, saves three register pairs and zeroes 280 bytes of it (four turns of a 64-byte
  loop and 24 bytes more) on every call, whichever request is sent (about 3 ns more, twice the arms). In that copy ILC also folds
  `Send<int>` into the identical `Send<Unit>`, in both hosts.
- **`PublishAot` and BenchmarkDotNet** (a NativeAOT Dry run with `--keepFiles` in a third copy, `oq90.noindex/publishaot-probe/`, whose
  `SOURCES.txt` gives where each saved file came from). The .NET SDK already makes `PublishAot` compiler visible
  (`build_property.PublishAot` is in every project's generated `.editorconfig`), so the proposal would not need `build/Keryx.props` for
  it. BenchmarkDotNet 0.15.8's NativeAOT toolchain sets `<PublishAot>true</PublishAot>` in its generated
  `BenchmarkDotNet.Autogenerated.csproj` only, not on the `dotnet restore` and `dotnet publish` command lines (the saved BenchmarkDotNet
  log, lines 5 and 7: no `/p:PublishAot`), so it is not a global property and does not reach the projects that one references. The
  generated `.editorconfig`s of that publish agree: `build_property.PublishAot` is `true` for the generated project and empty for
  `Keryx.Benchmarks.KeryxHost` and `Keryx.Benchmarks.Dispatch20.KeryxHost` (both files record an intermediate path under that publish's
  `ArtifactsPath`) and for `Keryx.Benchmarks`, so a generator switch on it would have emitted the arms for every benchmark host. The same
  holds for any host that is a class library referenced by a NativeAOT application whose project file sets `PublishAot`: only a project
  whose own project file (or imports) sets `PublishAot` sees it; a `-p:PublishAot=true` on the command line is a global property and was
  not tested here.
- **Interim** (until 2026-11-30): the arms, for both runtimes, as the ADR says. Nothing changes.
- **Proposal** (2026-11-29, before the re-measurement): after OQ-89 is decided and its NativeAOT rows re-measured, measure the inline
  sections again under NativeAOT (`DispatchScale20`, `SendSyncDepth0` and `SendSyncDepth8` generic, `RealWorldPing`, `RealWorldBehaviors`).
  If they still help, emit them only for a host compiled for NativeAOT, from `build_property.PublishAot` (made a `CompilerVisibleProperty`
  in `build/Keryx.props`), with the arms otherwise. Nothing public and no behavior changes; the host snapshots get a NativeAOT variant. The
  cost: a project that sets `PublishAot` in its project file also runs the inline shape in its JIT builds (`dotnet run`, tests), where it
  measured 5.7 ns slower per generic `Send` at 20 types; and whether BenchmarkDotNet's NativeAOT toolchain sets `PublishAot` for the
  compilation of the benchmark subjects has to be checked, or the benchmarks would not measure the shipped NativeAOT shape. If they no
  longer help, close this with the arms.
- **Recommendation** (2026-11-30): close this with the arms, for both runtimes, and no `PublishAot` variant. Since OQ-89 the arms measure
  4.46 and 4.49 ns at 20 types under NativeAOT against 4.84 ns with inline sections, and in the comparison host, whose request types have
  mixed pipelines, generic `Send` takes half the time with the arms under NativeAOT (2.60 to 2.90 against 5.60 to 5.65 ns) and 0.55 to 0.71
  times it under the JIT; nothing measured faster with the sections beyond noise (`RealWorldBehaviors`' generic row, 1 ns of 157 within
  errors of 2 to 3 ns; the JIT's `DispatchScale20`, 0.1 and 0.5 ns, where the arms' own two rounds differ by 0.4 ns). A `PublishAot` switch
  would also not reach a host compiled as a library whose application sets `PublishAot` in its project file, which is the benchmarks' case,
  so the suite would not have measured it (a `-p:PublishAot=true` on the command line was not tested). Deciding it so leaves the generated
  code and the snapshots as they are. It changes the places that give decision 58's JIT reason (10.1 ns against 4.4 ns at 20 types, 0x170
  bytes zeroed) or call NativeAOT-only emission open: the ADR's status paragraph (the sentence on inline sections, "under NativeAOT they
  measured faster, OQ-90, open"), Generic entry points (the inline-sections sentence) and Alternatives considered ("Inline `Unsafe.BitCast`
  sections"); the README's dispatch-scaling note on inline sections; and the `<remarks>` of `WriteDispatchArm` in
  `src/Keryx.Analyzers/Hosts/HostEmitter.cs` (a comment only, so no emitted code or snapshot changes). In each, the inline sections are
  rejected on both runtimes' numbers, the JIT reason becomes the comparison host's numbers (decision 58's 10.1 ns came with the first null
  check), and the NativeAOT clause gives this entry's result in place of "open (OQ-90)".
- **Decision** (owner decision 66, 2026-11-30: "Close: keep the arms"): the recommendation. Generic `Send` keeps its non-inlined arms
  under the JIT and NativeAOT alike; no inline sections, no `PublishAot` variant (no `CompilerVisibleProperty` for it), and no change
  to the generated code or to any snapshot. The reasons that the re-measurement contradicted are rewritten: the inline sections are
  rejected on both runtimes' numbers (the Re-measured bullets above), the JIT reason is the comparison host's (3.93 to 4.63 against 2.55
  to 3.04 ns), decision 58's 10.1 ns against 4.4 ns at 20 types and its 0x170-byte frame are given as measured with the first version of
  the null check, and the NativeAOT clause gives this entry's result in place of "open (OQ-90)".
- **Measurements:** none new; the decision rests on the Re-measured bullets above (owner decision 63, the session scratchpad's
  `oq90.noindex/`: `aot-pairs.txt`, `jit-pairs.txt`, `runs/`, `disasm/` and `publishaot-probe/`).
- **Tests:** no new test, since nothing that is compiled or emitted changed (the `<remarks>` of `WriteDispatchArm` is a comment).
  Build, 1,770 tests (885 per target framework), `--verify` (373 under the JIT on net10.0 and net11.0; 334 and 39 n/a in
  the NativeAOT publish) and both generators' `--check` pass, and no snapshot changed.
- **Folded** into the ADR (status, the thirtieth amendment's sentence on inline sections and a thirty-fourth amendment; Generic entry
  points, the inline-sections sentence; Alternatives considered, "Inline `Unsafe.BitCast` sections"), the `<remarks>` of
  `WriteDispatchArm` in `src/Keryx.Analyzers/Hosts/HostEmitter.cs`, the README (the dispatch-scaling note "One more call under NativeAOT,
  gone since"), handoff.md, whats-left.md and OQ-88 (a line). No term changes (CONTEXT.md has no dispatch-arm term).

### OQ-91: ILC calls the interceptor instead of inlining it (2026-11-30)

Raised while implementing owner decision 61 ("Hosts intercept their own calls", Decided). The intercepted benchmark row,
`SendSyncDepth0.Keryx_Intercepted`, measured under NativeAOT 1.92 and 1.91 ns, against the typed overload's 0.52 and 0.59 ns and
generic `Send`'s 2.65 and 2.98 ns in the same runs (under the JIT 0.32 to 0.38 ns, against 0.00 and 2.46 to 2.49 ns).

- **Why** (llvm-objdump of the object ILC wrote for a NativeAOT publish of the changed copy with `KeryxBenchmarksProbe=false`; the session
  scratchpad's `intercept.noindex/aotdisasm/intercepted-excerpt.s`). ILC inlines the `AggressiveInlining` wrapper into the benchmark and
  then tail-calls the interceptor (`b ...KeryxInterceptors__Send0`). The interceptor inlines the typed path to the handler's body (`ldr`,
  `lsl`, build the `ValueTask<int>`), but its interface-call fallback, a generic virtual call, makes it keep a 64-byte frame that saves
  three register pairs on every call, the fast path included. So an intercepted `Send` under NativeAOT is a call, a frame and a
  method-table compare more than the typed overload, and still one call and the generic dispatch less than `IMediator.Send`.
- **Correction** (2026-11-30, while implementing decision 65): the listing above is of a plain NativeAOT publish of `Keryx.Benchmarks`,
  with ILC's default optimization preference. The project BenchmarkDotNet generates for its NativeAOT job sets
  `IlcOptimizationPreference` to `Speed` (and `IlcInstructionSet` to `native`), and there ILC had already inlined the interceptor into the
  benchmark, keeping a 48-byte frame that saved one register pair (`x19`, `x20`) for the inlined fallback; the measured 1.92 and 1.91 ns
  are of that code. The JIT's Tier 1 code was the same shape (inlined, `x19` and `x20` saved). Both listings are in the session
  scratchpad's `oq91.noindex/disasm/` (`bdn-aot-excerpt.s`, `publish-aot-excerpt.s`, `jit-excerpt.s`, the before sides).
- **Interim** (until 2026-11-30): the interceptors as decided: no inlining attribute, the fallback in the interceptor's body. Nothing else
  changes.
- **Proposal:** move the fallback into a non-inlined `file` helper (`return __Send0Fallback(sender, request, cancellationToken);`, the
  same interface call) so the interceptor's fast path needs no saved registers, and mark the interceptor `AggressiveInlining`, then
  measure `Keryx_Intercepted` again under both runtimes as before/after pairs. No behavior, diagnostic or public API changes (the
  fallback still makes the original interface call with the same arguments); the interceptor snapshot changes.
- **Decision** (owner decision 65, 2026-11-30: "Helper + inline"): the proposal. Each interceptor is
  `[MethodImpl(MethodImplOptions.AggressiveInlining)]` and ends with `return __Send0Fallback(sender, request, cancellationToken);` (the
  name follows the interceptor's: `__Stream0Fallback`, `__Publish0Fallback(publisher, notification, cancellationToken)`, and so on), a
  `[MethodImpl(MethodImplOptions.NoInlining)]` private static method of the same `file static class` whose body is the interface call the
  interceptor made before, with the same arguments and the same (inferred) type argument. No behavior, diagnostic or public API changes:
  the same results and exceptions (a `null` receiver is still the interface call's `NullReferenceException`, now thrown in the helper), and
  a test double still receives the generic interface method. `src/Keryx.Analyzers/Hosts/HostEmitter.Interceptors.cs` (`WriteInterceptor`
  and the summary of `Interceptors`).
- **Object code** (llvm-objdump of ILC's object file; `oq91.noindex/disasm.sh`, a BenchmarkDotNet NativeAOT `--job Dry` run with
  `--keepFiles`, Program.cs setting `KeryxBenchmarksProbe=false`; and `publish.sh`, a plain NativeAOT publish with the property, as the
  listing above was made). After the change, in both builds, `SendSyncDepth0.Keryx_Intercepted` holds the whole fast path: `sub sp, sp,
  #0x20` and `stp x29, x30` (the frame record only, the typed overload's own prolog), the receiver's `null` check and method-table
  compare, the request's `null` check, the handler's `ldr`/`lsl`, and `ret`; another receiver tail-branches (`b`) to `__Send0Fallback`,
  which alone keeps the 64-byte frame and three saved pairs. No callee-saved register is saved on the fast path, against one pair before
  (BenchmarkDotNet's build) or a tail call to the interceptor and three pairs (the plain publish). The JIT's Tier 1 code
  (`DOTNET_JitDisasm` through BenchmarkDotNet's `--envVars`, `jitdisasm.sh`) is the same: before, `stp x19, x20` and the fallback's
  generic-virtual-method lookup inlined; after, `stp fp, lr` only and `br` to the helper.
- **Measured** (2026-11-30, the README's job, `SendSyncDepth0`'s `Baseline`, `Keryx_Typed`, `Keryx_Generic` and `Keryx_Intercepted`;
  before = a210ba5, after = a210ba5 with the change, two `git worktree` copies under the session scratchpad's `oq91.noindex/`, `pair.sh`
  (copied from OQ-90's), `cases.py`, `tables.py`, `aot-pairs.txt`, `jit-pairs.txt`, `runs/`). Each attempt started after four samples
  10 s apart with no developer process outside the run's tree over 20% CPU or 40% in sum, no other process over 50% and the 5-minute load
  average under 6; ps was sampled every 3 s while it ran; MSBuild node reuse, the MSBuild server and shared compilation were off. A round
  is one attempt of each side back to back (the side that goes first alternating), and each case's before and after numbers come from
  one such attempt pair in which nothing overlapped that case's BenchmarkDotNet process on either side; otherwise the pair ran again
  (Spotlight's indexer was busy: under NativeAOT, round 1's `Baseline` overlapped in pairs 1 to 3 and comes from pair 4, the other cases
  from pair 1; under the JIT, round 1's `Keryx_Intercepted` comes from pair 2, the others from pair 1; round 2 from pair 1 on both
  runtimes). Before → after:
    - **NativeAOT** (two rounds): **intercepted 1.90 → 1.49 and 1.89 → 1.51 ns**; typed 0.56 → 0.51 ns in both; `Keryx_Generic` 2.72 →
      2.68 and 2.72 → 2.62 ns; the direct call 0.50 → 0.61 ns in both (its code is the same on both sides, so 0.1 ns is code placement).
    - **JIT** (two rounds): **intercepted 0.33 → 0.31 and 0.32 → 0.32 ns**; typed 0.00 ns; `Keryx_Generic` 3.00 → 2.45 and 2.47 → 2.48 ns
      (the same generated mediator on both sides); the direct call 0.01 to 0.04 ns.
    - 0 B in every case.
      So the change takes 0.4 ns off the intercepted `Send` under NativeAOT and leaves the JIT's as it was, which had inlined the interceptor
      already. The gap to the typed overload does not close: about 1.0 ns stays under NativeAOT, where the inlined fast path builds its
      `ValueTask<int>` on the stack (accepted, OQ-92, decided), and 0.3 ns under the JIT (the receiver's type check).
- **Tests:** the interceptor snapshot (`Hosts/snapshots/InterceptorTests.Should_Generate_Interceptors.verified.txt`) changes only by the
  attribute on each of the eight interceptors, the fallback call in each and the eight helpers.
  `The_Host_Mediator_Gives_The_Results_Of_The_Generic_Path` no longer looks for the interceptor's frame on the handler's stack: the
  runtime's stack-trace text leaves out a method marked `AggressiveInlining` even where it is still a frame (Tier 0; checked with a probe
  whose `StackTrace.GetFrames()` lists the method while `ToString()` omits it), and optimized code inlines it. It checks the call site's
  frame (`Calls.SendThroughSender(ISender sender, Ping request)`) under
  the typed `Send(Ping request)` and no `Send[TResponse]`. The sample host's check changed the same way (`KeryxMediator.Send(Ping` and no
  `Send[TResponse]`), and `--verify`'s interception check finds the fallback helper's frame, which is never inlined. After the step's
  review, `Another_Receiver_Gets_The_Interface_Call` also checks, with a `StackRecorder` double, that each of its ten intercepted calls
  reaches another receiver from a `KeryxInterceptors.__...Fallback` frame and that the same receiver called without interception
  (`ISender.Send` and generic `Publish` through reflection) has no frame of the interceptors' class, and
  `Another_Receiver_Throws_Through_The_Interceptors_What_It_Throws` checks that a receiver's own exception (a `Thrower` double, through
  `Send`, the struct `Send`, `Stream` and two `Publish` calls) comes out as the same instance, synchronously, and that a `null` argument
  reaches the `Recorder` (its own `NullReferenceException`, not the typed overload's `ArgumentNullException`); the two doubles are in a
  source of their own, so the snapshot's sources are unchanged. Build, 1,772 tests (886 per target framework), `--verify` (373 under
  the JIT on net10.0 and net11.0; 334 and 39 n/a in the NativeAOT publish) and both generators' `--check` pass.
- **Folded** into the ADR (status, a thirty-fifth amendment; Mediator, the interceptors paragraph and its measured sentence; Benchmarks,
  the intercepted row), the README (the synchronous `Send` tables' intercepted row under the JIT and NativeAOT and their notes),
  handoff.md, whats-left.md, the summary of `HostEmitter.Interceptors`, the `CheckInterceptionAsync` comment in
  `test/Keryx.Benchmarks/Comparison/Verification.cs`, the sample host's comment and `samples/hosts/README.md`, and the decision 61 entry
  (a line). No term changes
  (CONTEXT.md's **interceptor** still holds).

### OQ-92: The inlined interceptor still builds its result on the stack under NativeAOT (2026-11-30)

Raised while implementing owner decision 65 (OQ-91, Decided). With the fallback in a non-inlined helper, ILC inlines the interceptor into
`SendSyncDepth0.Keryx_Intercepted` with no saved registers, and the intercepted `Send` measured 1.49 and 1.51 ns under NativeAOT, against
1.90 and 1.89 ns before, but the typed overload measured 0.51 ns in the same runs, so about 1 ns is left (under the JIT 0.31 and 0.32 ns
against 0.00 ns, as before the change).

- **What is left** (ILC's object code; the session scratchpad's `oq91.noindex/disasm/bdn-aot-excerpt.s`). Beyond the typed path's code,
  the inlined fast path has a `null` check of the receiver and its method-table compare, and it builds the handler's `ValueTask<int>` on
  the stack: `str xzr, [sp]` twice, `str w0, [sp, #0x8]`, `strh wzr, [sp, #0xc]`, `strb w0, [sp, #0xe]`, then `ldp x0, x1, [sp]`, where
  the typed overload's code (and the JIT's code of the same interceptor) stores and reloads only the 32-bit result at the same width
  (`str w0, [sp, #0xc]` and `ldr w1, [sp, #0xc]` under ILC, `str w0, [fp, #0x1C]` and `ldr w1, [fp, #0x1C]` in the JIT's Tier 1 code;
  `disasm/after-jit-Keryx_Intercepted.s`) before `orr x1, x1, #0x1000000000000`. The `x1` half of the inlined path's `ldp` spans the
  three narrower stores and cannot be forwarded from them, which is a likely cause of most of the nanosecond; that is not verified.
  Writing the interceptor as one conditional expression, or with the fallback first (`if (sender is not KeryxMediator mediator) return
  ...Fallback(...)`), gives ILC's identical code (`oq91.noindex/expA.patch`, `expB.patch`, `disasm/expA-intercepted.s`,
  `disasm/expB-intercepted.s`; neither was kept), so no shape of the generated interceptor tried changes it.
- **Interim** (until 2026-11-30): the interceptors as decision 65 made them. Nothing changes.
- **Proposal:** accept the gap: an intercepted `Send` costs 1.0 ns more than the typed overload under NativeAOT and 1.1 to 1.2 ns less
  than `IMediator.Send`, and nothing more is generated per call. If it matters, look at ILC's handling of a struct result merged from an
  inlined callee and a tail call (a runtime question, not a generator one) before changing the generated code again.
- **Decision** (owner decision 67, 2026-11-30: "Accept and close"): the proposal. The gap stays: an intercepted `Send` costs about 1 ns
  more than the typed overload under NativeAOT (1.49 and 1.51 against 0.51 ns, above), and still 1.1 to 1.2 ns less than
  `IMediator.Send`. It is treated as a matter of ILC's code generation (it builds the inlined fast path's `ValueTask<int>` on the stack;
  why is not verified), not of the generator: no change to the generated interceptors, to any snapshot or to the benchmarks, and nothing
  was re-measured.
- **Tests:** none needed, since no code changed. Build and 1,772 tests (886 per target framework) pass.
- **Folded** into the ADR (status, the thirty-fifth amendment's sentence on the gap and a thirty-sixth amendment; Mediator, the
  interceptors paragraph's measured sentence; Benchmarks, the intercepted row's last sentence), the README (the note on the synchronous
  `Send` tables' intercepted row), handoff.md, whats-left.md and OQ-91 (a line). No term changes.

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
