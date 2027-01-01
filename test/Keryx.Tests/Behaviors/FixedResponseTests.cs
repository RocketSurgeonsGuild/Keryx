using Keryx.Analyzers.Diagnostics;
using Keryx.Analyzers.Hosts;
using Keryx.Tests.Hosts;
using Microsoft.CodeAnalysis;
using Microsoft.Extensions.DependencyInjection;

namespace Keryx.Tests.Behaviors;

/// <summary>
///     An open behavior method with a fixed response or item type (ADR 0001, Behavior methods, Matching): generic in the message and
///     <c>next</c> only, as in <c>where TRequest : IRequest&lt;Outcome&gt;</c> with <c>INext&lt;Outcome&gt;</c>. It applies to every message
///     that responds with exactly that type and can answer with a value of it. As a global behavior it is skipped for all others, and attached
///     to one of them it is KRX009. The generated code compiles without warnings and runs, for a behavior of the host and of a library.
/// </summary>
[Timeout(ModuleInitializer.TestTimeout)]
public class FixedResponseTests : HostTest
{
    /// <summary>The behaviors, shared by the host and the library of the cross-assembly test.</summary>
    private const string Behaviors = """
        public sealed record Outcome(string Text);
        public interface IDelivery { string Id { get; } }

        public sealed class Inbox
        {
            public HashSet<string> Handled { get; } = [];
        }

        /// <summary>Answers a repeated delivery itself: it can, as it knows the response.</summary>
        [RequestBehavior]
        [GlobalBehavior]
        public static class Once
        {
            public static async ValueTask<Outcome> Handle<TRequest, TNext>(TRequest request, TNext next, Inbox inbox, CancellationToken cancellationToken)
                where TRequest : IRequest<Outcome>, IDelivery
                where TNext : struct, INext<Outcome> =>
                inbox.Handled.Add(request.Id) ? await next.InvokeAsync(cancellationToken) : new Outcome("repeated " + typeof(TRequest).Name);
        }

        [StreamBehavior]
        [GlobalBehavior]
        public static class Ended
        {
            public static async IAsyncEnumerable<Outcome> Handle<TRequest, TNext>(TRequest request, TNext next, [EnumeratorCancellation] CancellationToken cancellationToken)
                where TRequest : IStreamRequest<Outcome>
                where TNext : struct, IStreamNext<Outcome>
            {
                await foreach (var item in next.InvokeAsync(cancellationToken))
                {
                    yield return item;
                }

                yield return new Outcome("end of " + typeof(TRequest).Name);
            }
        }

        """;

    private const string Messages = """
        public sealed record Launched(string Id) : IRequest<Outcome>, IDelivery;
        public static partial class LaunchedHandler { private static Outcome Handle(Launched request) => new("launched " + request.Id); }

        public sealed record Held(string Id) : IRequest<Outcome>, IDelivery;
        public static partial class HeldHandler { private static Outcome Handle(Held request) => new("held " + request.Id); }

        // The response, but not the other constraint; another response; and none.
        public sealed record Asked(string Id) : IRequest<Outcome>;
        public static partial class AskedHandler { private static Outcome Handle(Asked request) => new("asked " + request.Id); }

        public sealed record Counted(string Id) : IRequest<int>, IDelivery;
        public static partial class CountedHandler { private static int Handle(Counted request) => 1; }

        public sealed record Removed(string Id) : IRequest, IDelivery;
        public static partial class RemovedHandler { private static void Handle(Removed request) { } }

        public sealed record Outcomes : IStreamRequest<Outcome>;
        public static partial class OutcomesHandler
        {
            private static async IAsyncEnumerable<Outcome> Handle(Outcomes request)
            {
                await Task.Yield();
                yield return new Outcome("first");
            }
        }

        public sealed record Names : IStreamRequest<string>;
        public static partial class NamesHandler
        {
            private static async IAsyncEnumerable<string> Handle(Names request)
            {
                await Task.Yield();
                yield return "name";
            }
        }

        """;

    private const string Host = "using System.Runtime.CompilerServices;\nnamespace Sample;\n" + Behaviors + Messages;
    private const string Library = "using System.Runtime.CompilerServices;\nnamespace Lib;\n" + Behaviors;
    private const string ReferencingHost = "using Lib;\nnamespace Sample;\n" + Messages;

    [Test]
    public async Task A_Global_Behavior_Is_Called_For_The_Messages_It_Fits_Only(CancellationToken cancellationToken)
    {
        var result = await HostBuilder.WithAnalyzer<BehaviorAnalyzer>().AddSources(Usings + Host).Build().GenerateAsync(cancellationToken);

        // Neither class is partial, and none needs to be: nothing is generated into it for requests with no response (KRX028).
        await Assert.That(result.AnalyzerResults[typeof(BehaviorAnalyzer)].Diagnostics).IsEmpty();
        await AssertGeneratedAsync(result, "Sample");
    }

    [Test]
    public async Task A_Referenced_Global_Behavior_Is_Called_For_The_Same_Messages(CancellationToken cancellationToken)
    {
        var library = await CompileLibraryAsync("Lib", Usings + Library, cancellationToken);
        var result = await HostBuilder.AddCompilationReferences(library).AddSources(Usings + ReferencingHost).Build().GenerateAsync(cancellationToken);

        await AssertGeneratedAsync(result, "Lib");
    }

    [Test]
    public async Task The_Generated_Pipelines_Run(CancellationToken cancellationToken)
    {
        var host = await CompileHostAsync(Host, cancellationToken);
        await using var provider = BuildProvider(host, services => services.AddSingleton(host.GetType("Sample.Inbox", throwOnError: true)!));
        await using var scope = provider.CreateAsyncScope();
        var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
        async Task<string?> Send(string type, string id) => ( await mediator.Send((dynamic)Create(host, type, id), cancellationToken) )?.ToString();

        await Assert.That(await Send("Sample.Launched", "1")).IsEqualTo("Outcome { Text = launched 1 }");
        await Assert.That(await Send("Sample.Launched", "1")).IsEqualTo("Outcome { Text = repeated Launched }");
        await Assert.That(await Send("Sample.Held", "2")).IsEqualTo("Outcome { Text = held 2 }");
        await Assert.That(await Send("Sample.Held", "1")).IsEqualTo("Outcome { Text = repeated Held }");
        // Not through the behavior, although the IDs are known.
        await Assert.That(await Send("Sample.Asked", "1")).IsEqualTo("Outcome { Text = asked 1 }");
        await Assert.That(await Send("Sample.Counted", "1")).IsEqualTo("1");

        var items = new List<string>();
        await foreach (var item in (IAsyncEnumerable<object>)mediator.Stream((dynamic)Create(host, "Sample.Outcomes"), cancellationToken)) items.Add($"{item}");
        await foreach (var item in mediator.Stream((IStreamRequest<string>)Create(host, "Sample.Names"), cancellationToken)) items.Add(item);
        await Assert.That(items)
                    .IsEquivalentTo(["Outcome { Text = first }", "Outcome { Text = end of Outcomes }", "name"], TUnit.Assertions.Enums.CollectionOrdering.Matching);
    }

    [Test]
    public async Task An_Attached_Behavior_That_Does_Not_Fit_Is_KRX009_And_Skipped(CancellationToken cancellationToken)
    {
        static string Attach(string source, string handler) =>
            source.Replace($"class {handler} {{ private", $"class {handler} {{ [Behavior(typeof(Once))] private", StringComparison.Ordinal);

        var source = Host.Replace("[GlobalBehavior]\n", "", StringComparison.Ordinal);
        source = Attach(Attach(Attach(Attach(source, "LaunchedHandler"), "AskedHandler"), "CountedHandler"), "RemovedHandler");
        var result = await HostBuilder.WithAnalyzer<BehaviorAnalyzer>().AddSources(Usings + source).Build().GenerateAsync(cancellationToken);

        await Assert.That(
                         result.AnalyzerResults[typeof(BehaviorAnalyzer)]
                               .Diagnostics.Select(static d => $"{d.Id}: {d.GetMessage(System.Globalization.CultureInfo.InvariantCulture)}")
                               .Order(StringComparer.Ordinal)
                     )
                    .IsEquivalentTo(
                         [
                             "KRX009: Behavior 'Once' does not fit 'AskedHandler.Handle(Asked)': 'Asked' does not satisfy the constraint 'TRequest : IDelivery'",
                             "KRX009: Behavior 'Once' does not fit 'CountedHandler.Handle(Counted)': its request behavior method is for the response type 'Outcome', but the target's is 'int'",
                             "KRX009: Behavior 'Once' does not fit 'RemovedHandler.Handle(Removed)': its request behavior method is for requests that respond with 'Outcome', but 'Removed' is a request with no response",
                         ],
                         TUnit.Assertions.Enums.CollectionOrdering.Matching
                     );
        var mediator = TestSources.HostSource(result, HostEmitter.MediatorHintName);
        await Assert.That(CalledFor(mediator, "global::Sample.Once.Handle<")).IsEquivalentTo(["Launched"]);
    }

    private static async Task AssertGeneratedAsync(Rocket.Surgery.Extensions.Testing.SourceGenerators.GeneratorTestResults result, string behaviors)
    {
        result.AssertCompilationWasSuccessful();
        await Assert.That(result.FinalDiagnostics.Where(static d => d.Severity >= DiagnosticSeverity.Warning).Select(static d => d.ToString())).IsEmpty();
        var mediator = TestSources.HostSource(result, HostEmitter.MediatorHintName);
        await Assert.That(CalledFor(mediator, $"global::{behaviors}.Once.Handle<")).IsEquivalentTo(["Launched", "Held"]);
        await Assert.That(CalledFor(mediator, $"global::{behaviors}.Ended.Handle<")).IsEquivalentTo(["Outcomes"]);
    }

    /// <summary>The messages the generated code calls a behavior method for: its first type argument, which the link follows.</summary>
    private static IEnumerable<string> CalledFor(string mediator, string call) =>
        mediator.Split(call).Skip(1).Select(static rest => rest[..rest.IndexOf(',', StringComparison.Ordinal)].Replace("global::Sample.", "", StringComparison.Ordinal)).Distinct();
}
