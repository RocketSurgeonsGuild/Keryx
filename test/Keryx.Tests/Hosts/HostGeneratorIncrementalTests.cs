using Keryx.Analyzers;
using Keryx.Analyzers.Hosts;
using Microsoft.CodeAnalysis;
using Rocket.Surgery.Extensions.Testing.SourceGenerators;

namespace Keryx.Tests.Hosts;

/// <summary>
///     The incremental rules for the host pipeline (ADR 0001, Incremental generation rules): an unrelated edit leaves every named step,
///     both host sources and the interceptors <c>Cached</c> or <c>Unchanged</c>; adding a request handler, a global behavior or a notification
///     type a polymorphic handler receives produces <c>Modified</c> host sources, and adding an intercepted call only <c>Modified</c>
///     interceptors. The diagnostics
///     output reads the compilation to report on syntax trees (OQ-35), so it reruns on every edit and is not asserted; the diagnostics
///     themselves are a cached step. With references, every step after the scan stays cached on an unrelated edit, and swapping in a reference
///     whose manifest changed produces <c>Modified</c> host sources. The source has instance handler classes (a request handler with constructor
///     parameters, a parameterless one and a disposable notification handler), so the unrelated edit covers their host entries and the
///     disposal path too; an edit inside a handler's <c>Dispose</c> leaves the host sources cached, and making a handler disposable modifies
///     them.
/// </summary>
[Timeout(ModuleInitializer.TestTimeout)]
public class HostGeneratorIncrementalTests : HostTest
{
    private const string Source = """
        using System;
        using System.Threading;
        using System.Threading.Tasks;
        using Keryx;

        namespace Sample;

        public interface IClock { }

        public partial class CreateOrder
        {
            public sealed record Command(string Sku) : IRequest<Guid>;

            private static ValueTask<Guid> Handle(Command request, IClock clock, CancellationToken ct) => new(Guid.Empty);
        }

        public static partial class Ping
        {
            public sealed record Query : IRequest<string>;

            private static string Handle(Query request) => "pong";
        }

        public interface IDomainEvent : INotification { }
        public sealed record OrderPlaced : IDomainEvent;
        public sealed record Unheard : INotification;

        public static partial class AuditDomainEvents
        {
            private static ValueTask Handle(IDomainEvent notification) => default;
        }

        public static partial class Ship
        {
            public sealed record Command : IRequest<string>;

            public sealed partial class Handler(IClock clock)
            {
                private string Handle(Command request) => clock is null ? "none" : "shipped";
            }
        }

        public static partial class Stamp
        {
            public sealed record Query : IRequest<int>;

            public sealed partial class Handler
            {
                private int Handle(Query request) => 1;
            }
        }

        public sealed partial class OnOrderPlaced(IClock clock) : IDisposable
        {
            public void Dispose() { }

            private ValueTask Handle(OrderPlaced notification) => clock is null ? default : default;
        }

        public sealed record Booked(int Id);

        /// <summary>The handler of a received event, whose request is a constructed type.</summary>
        public static partial class OnBooked
        {
            private static int Handle(Received<Booked> received) => received.Event.Id;
        }

        /// <summary>A call the host intercepts (owner decision 61).</summary>
        public static class Caller
        {
            public static ValueTask<string> Ping(ISender sender) => sender.Send(new Ping.Query());
        }
        """;

    /// <summary>Steps fed directly by the compilation always run, and are not asserted (ADR 0001).</summary>
    private static readonly string[] CompilationFedSteps =
    [
        TrackingNames.HostCompilation,
        TrackingNames.HostScanInputs,
        TrackingNames.HostScanRequests,
        TrackingNames.HostCompositionAndCompilation,
        TrackingNames.HostDiagnosticsAndCompilation,
    ];

    private static readonly string[] NamedSteps =
    [
        TrackingNames.HostLanguageVersion,
        TrackingNames.HostCompilation,
        TrackingNames.HostBuildProperties,
        TrackingNames.HostSettingsInputs,
        TrackingNames.HostSettings,
        TrackingNames.HostHandlerCandidates,
        TrackingNames.HostHandlerEntries,
        TrackingNames.HostHandlers,
        TrackingNames.HostHandlerList,
        TrackingNames.HostNotificationCandidates,
        TrackingNames.HostNotificationModels,
        TrackingNames.HostNotifications,
        TrackingNames.HostNotificationList,
        TrackingNames.HostScanInputs,
        TrackingNames.HostScanRequests,
        TrackingNames.HostScanRequest,
        TrackingNames.HostSettingsAndHandlers,
        TrackingNames.HostSettingsHandlersAndNotifications,
        TrackingNames.HostCompositionInputs,
        TrackingNames.HostCompositionAndCompilation,
        TrackingNames.HostSources,
        TrackingNames.HostDiagnostics,
        TrackingNames.HostDiagnosticsAndCompilation,
        TrackingNames.HostInterceptorsNamespace,
        TrackingNames.HostInterceptCallsProperty,
        TrackingNames.HostInterceptionInputs,
        TrackingNames.HostInterception,
        TrackingNames.HostCallCandidates,
        TrackingNames.HostCallModels,
        TrackingNames.HostCalls,
        TrackingNames.HostCallList,
        TrackingNames.HostTypedOverloads,
        TrackingNames.HostTypedOverloadsAndCalls,
        TrackingNames.HostInterceptorInputs,
        TrackingNames.HostInterceptors,
    ];

    [Test]
    public async Task Every_Named_Step_Runs(CancellationToken cancellationToken)
    {
        var result = ( await GenerateAsync(cancellationToken) ).RunResult<HostGenerator>();

        await Assert.That(result.Exception).IsNull();
        await Assert.That(result.TrackedSteps.Keys.Where(static k => k.StartsWith("Keryx.", StringComparison.Ordinal))).IsEquivalentTo(NamedSteps);
        await Assert.That(result.GeneratedSources.Select(static s => s.HintName))
                    .IsEquivalentTo([HostEmitter.MediatorHintName, HostEmitter.ServiceCollectionExtensionsHintName, HostEmitter.InterceptorsHintName]);
    }

    [Test]
    public async Task An_Unrelated_Edit_Leaves_Every_Step_And_Output_Cached_Or_Unchanged(CancellationToken cancellationToken)
    {
        var first = await GenerateAsync(cancellationToken);
        var result = ( await first.RerunWithSourceAsync("Unrelated.cs", Unrelated, cancellationToken) ).RunResult<HostGenerator>();

        foreach (var (name, steps) in result.TrackedSteps)
        {
            if (!NamedSteps.Contains(name) || CompilationFedSteps.Contains(name))
            {
                continue;
            }

            var reasons = steps.Reasons();
            await Assert.That(reasons).IsNotEmpty().Because(name);
            await Assert.That(reasons.All(static r => r.IsCachedOrUnchanged())).IsTrue().Because($"{name}: {reasons.Describe()}");
        }

        var outputs = SourceOutputSteps(result).Reasons();
        await Assert.That(outputs).IsNotEmpty();
        await Assert.That(outputs.All(static r => r.IsCachedOrUnchanged())).IsTrue().Because(outputs.Describe());
        var interceptors = InterceptorOutputSteps(result).Reasons();
        await Assert.That(interceptors).IsNotEmpty();
        await Assert.That(interceptors.All(static r => r.IsCachedOrUnchanged())).IsTrue().Because(interceptors.Describe());
    }

    /// <summary>A new call in another file adds an interceptor; the host sources stay cached, since the composition did not change.</summary>
    [Test]
    public async Task Adding_A_Call_Modifies_Only_The_Interceptors(CancellationToken cancellationToken)
    {
        var first = await GenerateAsync(cancellationToken);
        var second = await first.RerunWithSourceAsync(
            "Order.cs",
            "namespace Sample; public static class Order { public static System.Threading.Tasks.ValueTask<System.Guid> Create(Keryx.IMediator mediator) => mediator.Send(new CreateOrder.Command(\"sku\")); }",
            cancellationToken
        );
        var result = second.RunResult<HostGenerator>();

        await Assert.That(InterceptorOutputSteps(result).Reasons()).Contains(IncrementalStepRunReason.Modified);
        await Assert.That(SourceOutputSteps(result).Reasons().All(static r => r.IsCachedOrUnchanged())).IsTrue();
        await Assert.That(second.GeneratedSources<HostGenerator>()[HostEmitter.InterceptorsHintName])
                    .Contains("global::System.Runtime.CompilerServices.Unsafe.As<global::Sample.CreateOrder.Command>(request)");
    }

    /// <summary>
    ///     An edit that only moves a notification type in its own file changes the host model (the notification's location, kept for its
    ///     diagnostics) but not the typed overloads, so the interceptors and their output stay cached. A handler's location is not in the host
    ///     model, so moving one stops earlier.
    /// </summary>
    [Test]
    public async Task Moving_A_Notification_Type_Leaves_The_Interceptors_Cached(CancellationToken cancellationToken)
    {
        const string shipped = "namespace Sample; public sealed record Shipped : IDomainEvent;";
        var first = await ( await GenerateAsync(cancellationToken) ).RerunWithSourceAsync("Shipped.cs", shipped, cancellationToken);
        var result = ( await first.RerunWithChangedSourceAsync("Shipped.cs", "\n\n" + shipped, cancellationToken) ).RunResult<HostGenerator>();

        await Assert.That(result.TrackedSteps[TrackingNames.HostSources].Reasons()).Contains(IncrementalStepRunReason.Modified);
        // The join after the projection is what the projection keeps from rerunning: without it the host model would reach it as Modified.
        foreach (var name in (string[])[TrackingNames.HostTypedOverloads, TrackingNames.HostTypedOverloadsAndCalls, TrackingNames.HostInterceptorInputs, TrackingNames.HostInterceptors])
        {
            var reasons = result.TrackedSteps[name].Reasons();
            await Assert.That(reasons).IsNotEmpty().Because(name);
            await Assert.That(reasons.All(static r => r.IsCachedOrUnchanged())).IsTrue().Because($"{name}: {reasons.Describe()}");
        }

        var interceptors = InterceptorOutputSteps(result).Reasons();
        await Assert.That(interceptors).IsNotEmpty();
        await Assert.That(interceptors.All(static r => r.IsCachedOrUnchanged())).IsTrue().Because(interceptors.Describe());
    }

    /// <summary>An edit in a file whose only call is not intercepted (its argument is typed <c>IRequest&lt;T&gt;</c>) leaves the interceptors cached.</summary>
    [Test]
    public async Task Editing_A_File_Without_An_Intercepted_Call_Leaves_The_Interceptors_Cached(CancellationToken cancellationToken)
    {
        const string generic = "namespace Sample; public static class Generic { public static System.Threading.Tasks.ValueTask<string> Send(Keryx.ISender sender, Keryx.IRequest<string> request) => sender.Send(request); }";
        var first = await ( await GenerateAsync(cancellationToken) ).RerunWithSourceAsync("Generic.cs", generic, cancellationToken);
        var result = ( await first.RerunWithChangedSourceAsync("Generic.cs", "// edited\n" + generic, cancellationToken) ).RunResult<HostGenerator>();

        var reasons = result.TrackedSteps[TrackingNames.HostInterceptors].Reasons();
        await Assert.That(reasons).IsNotEmpty();
        await Assert.That(reasons.All(static r => r.IsCachedOrUnchanged())).IsTrue().Because(reasons.Describe());
        await Assert.That(InterceptorOutputSteps(result).Reasons()).DoesNotContain(IncrementalStepRunReason.Modified);
    }

    [Test]
    public async Task Adding_A_Handler_Modifies_The_Host_Sources(CancellationToken cancellationToken)
    {
        var first = await GenerateAsync(cancellationToken);
        var second = await first.RerunWithSourceAsync(
            "Pong.cs",
            "namespace Sample; public sealed record Pong : Keryx.IRequest<int>; public static partial class PongHandler { private static int Handle(Pong request) => 1; }",
            cancellationToken
        );
        var result = second.RunResult<HostGenerator>();

        await Assert.That(SourceOutputSteps(result).Reasons()).Contains(IncrementalStepRunReason.Modified);
        await Assert.That(second.GeneratedSources<HostGenerator>()[HostEmitter.MediatorHintName]).Contains("Send(global::Sample.Pong request");
    }

    [Test]
    public async Task Editing_A_Disposable_Handlers_Dispose_Body_Leaves_The_Host_Sources_Cached(CancellationToken cancellationToken)
    {
        var first = await GenerateAsync(cancellationToken);
        var edited = Source.Replace("public void Dispose() { }", "public void Dispose() { _ = clock; }", StringComparison.Ordinal);
        await Assert.That(edited).IsNotEqualTo(Source);
        var result = ( await first.RerunWithChangedSourceAsync("Host.cs", edited, cancellationToken) ).RunResult<HostGenerator>();

        var outputs = SourceOutputSteps(result).Reasons();
        await Assert.That(outputs).IsNotEmpty();
        await Assert.That(outputs.All(static r => r.IsCachedOrUnchanged())).IsTrue().Because(outputs.Describe());
    }

    [Test]
    public async Task Making_An_Instance_Handler_Disposable_Modifies_The_Host_Sources(CancellationToken cancellationToken)
    {
        // Owner decision 79: Ship's handler becomes disposable, so its context resolves the handler disposer for it.
        var first = await GenerateAsync(cancellationToken);
        var edited = Source.Replace("partial class Handler(IClock clock)", "partial class Handler(IClock clock) : IDisposable", StringComparison.Ordinal)
                           .Replace("private string Handle(Command request)", "public void Dispose() { } private string Handle(Command request)", StringComparison.Ordinal);
        await Assert.That(edited).IsNotEqualTo(Source);
        var second = await first.RerunWithChangedSourceAsync("Host.cs", edited, cancellationToken);
        var result = second.RunResult<HostGenerator>();

        await Assert.That(SourceOutputSteps(result).Reasons()).Contains(IncrementalStepRunReason.Modified);
        await Assert.That(second.GeneratedSources<HostGenerator>()[HostEmitter.MediatorHintName]).Contains("__disposer.Set(Handler);");
    }

    [Test]
    public async Task Adding_A_Global_Behavior_Modifies_The_Host_Sources(CancellationToken cancellationToken)
    {
        var first = await GenerateAsync(cancellationToken);

        // A global behavior in another file changes every pipeline although no handler's syntax changed.
        var second = await first.RerunWithSourceAsync(
            "Audit.cs",
            """
            namespace Sample;

            [Keryx.RequestBehavior]
            [Keryx.GlobalBehavior]
            public static partial class Audit
            {
                public static System.Threading.Tasks.ValueTask<TResponse> Handle<TRequest, TResponse, TNext>(TRequest request, TNext next, System.Threading.CancellationToken cancellationToken)
                    where TRequest : Keryx.IRequest<TResponse>
                    where TNext : struct, Keryx.INext<TResponse> => next.InvokeAsync(cancellationToken);
            }
            """,
            cancellationToken
        );
        var result = second.RunResult<HostGenerator>();

        await Assert.That(SourceOutputSteps(result).Reasons()).Contains(IncrementalStepRunReason.Modified);
        await Assert.That(second.GeneratedSources<HostGenerator>()[HostEmitter.MediatorHintName])
                    .Contains("global::Sample.Audit.Handle<global::Sample.CreateOrder.Command, global::System.Guid, ");
    }

    [Test]
    public async Task Adding_A_Notification_Type_A_Polymorphic_Handler_Receives_Modifies_The_Host_Sources(CancellationToken cancellationToken)
    {
        var first = await GenerateAsync(cancellationToken);

        // No handler's syntax changes, but the polymorphic AuditDomainEvents now receives one more concrete type.
        var second = await first.RerunWithSourceAsync("Shipped.cs", "namespace Sample; public sealed record Shipped : IDomainEvent;", cancellationToken);
        var result = second.RunResult<HostGenerator>();

        await Assert.That(SourceOutputSteps(result).Reasons()).Contains(IncrementalStepRunReason.Modified);
        // AuditDomainEvents' invoker is static, so the new publish pipeline resolves nothing and has no context (OQ-70).
        await Assert.That(second.GeneratedSources<HostGenerator>()[HostEmitter.MediatorHintName])
                    .Contains("global::Sample.AuditDomainEvents.InvokeAsync(notification, cancellationToken)");
        await Assert.That(second.GeneratedSources<HostGenerator>()[HostEmitter.MediatorHintName]).Contains("private static class __Notification1");
    }

    [Test]
    public async Task With_References_An_Unrelated_Edit_Leaves_Every_Step_After_The_Scan_Cached_Or_Unchanged(CancellationToken cancellationToken)
    {
        var contracts = await CompileLibraryAsync("Contracts", CrossAssemblyTests.Contracts, cancellationToken);
        var orders = await CompileLibraryAsync("Orders", CrossAssemblyTests.Orders, cancellationToken, references: [contracts]);
        var first = await GenerateAsync(cancellationToken, contracts, orders);
        await Assert.That(first.GeneratedSources<HostGenerator>()[HostEmitter.MediatorHintName]).Contains("Send(global::Orders.CreateOrder request");

        var result = ( await first.RerunWithSourceAsync("Unrelated.cs", Unrelated, cancellationToken) ).RunResult<HostGenerator>();

        foreach (var name in (string[])[Specular.Scanning.ScanTrackingNames.Output, .. NamedSteps.Except(CompilationFedSteps)])
        {
            var reasons = result.TrackedSteps[name].Reasons();
            await Assert.That(reasons).IsNotEmpty().Because(name);
            await Assert.That(reasons.All(static r => r.IsCachedOrUnchanged())).IsTrue().Because($"{name}: {reasons.Describe()}");
        }

        var outputs = SourceOutputSteps(result).Reasons();
        await Assert.That(outputs).IsNotEmpty();
        await Assert.That(outputs.All(static r => r.IsCachedOrUnchanged())).IsTrue().Because(outputs.Describe());
    }

    [Test]
    public async Task Swapping_In_A_Reference_With_A_Changed_Manifest_Modifies_The_Host_Sources(CancellationToken cancellationToken)
    {
        var contracts = await CompileLibraryAsync("Contracts", CrossAssemblyTests.Contracts, cancellationToken);
        var orders = await CompileLibraryAsync("Orders", CrossAssemblyTests.Orders, cancellationToken, references: [contracts]);
        var first = await GenerateAsync(cancellationToken, contracts, orders);

        // The same library, rebuilt with one more handler: its manifest changed. A second build of Orders needs a load context of its own.
        var rebuilt = await CompileLibraryAsync(
            "Orders",
            CrossAssemblyTests.Orders + "\npublic sealed record Archive : IRequest;\npublic static partial class ArchiveHandler { private static void Handle(Archive request) { } }\n",
            cancellationToken,
            references: [contracts],
            ownLoadContext: true
        );
        var second = await first.RerunAsync(c => c.ReplaceReference(orders.MetadataReference!, rebuilt.MetadataReference!), cancellationToken: cancellationToken);
        var result = second.RunResult<HostGenerator>();

        await Assert.That(result.TrackedSteps[Specular.Scanning.ScanTrackingNames.Output].Reasons()).Contains(IncrementalStepRunReason.Modified);
        await Assert.That(SourceOutputSteps(result).Reasons()).Contains(IncrementalStepRunReason.Modified);
        await Assert.That(second.GeneratedSources<HostGenerator>()[HostEmitter.MediatorHintName]).Contains("Send(global::Orders.Archive request");
    }

    private const string Unrelated = "namespace Sample; public sealed class Unrelated { public int Value { get; set; } }";

    /// <summary>The runs of the output that adds the host sources (fed by <see cref="TrackingNames.HostSources" />).</summary>
    private static IEnumerable<IncrementalGeneratorRunStep> SourceOutputSteps(GeneratorRunResult result) =>
        result.TrackedOutputSteps.SelectMany(static s => s.Value).Where(static s => s.Inputs.Any(static i => i.Source.Name == TrackingNames.HostSources));

    /// <summary>The runs of the output that adds the interceptors (fed by <see cref="TrackingNames.HostInterceptors" />).</summary>
    private static IEnumerable<IncrementalGeneratorRunStep> InterceptorOutputSteps(GeneratorRunResult result) =>
        result.TrackedOutputSteps.SelectMany(static s => s.Value).Where(static s => s.Inputs.Any(static i => i.Source.Name == TrackingNames.HostInterceptors));

    /// <summary>
    ///     A host from <see cref="Source" />, with nullable enabled and the interceptors namespace (as <c>build/Keryx.targets</c> gives a
    ///     host), tracking the incremental steps.
    /// </summary>
    private Task<GeneratorTestResults> GenerateAsync(CancellationToken cancellationToken, params GeneratorTestResults[] references) =>
        HostBuilder.WithNullableContext(NullableContextOptions.Enable)
                   .WithFeature("InterceptorsNamespaces", InterceptedCalls.Namespace)
                   .WithIncrementalTracking()
                   .AddCompilationReferences(references)
                   .AddSource("Host.cs", Source)
                   .Build()
                   .GenerateAsync(cancellationToken);
}
