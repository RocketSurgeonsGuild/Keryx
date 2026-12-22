using System.Globalization;
using Keryx.Analyzers;
using Keryx.Analyzers.Diagnostics;
using Keryx.Analyzers.Hosts;
using Microsoft.CodeAnalysis;
using Microsoft.Extensions.DependencyInjection;
using Rocket.Surgery.Extensions.Testing.SourceGenerators;

namespace Keryx.Tests.Hosts;

/// <summary>
///     Received events (ADR 0001, Received events): a handler takes <c>Received&lt;TEvent&gt;</c> of an event whose assembly does not reference
///     Keryx, in the host or in a library, and chooses the response; the host sends <c>Received&lt;TEvent, TResponse&gt;</c> through the same
///     pipelines as any request, and reports an event with no handler (KRX030) or several (KRX005).
/// </summary>
[Timeout(ModuleInitializer.TestTimeout)]
public class ReceivedEventTests : HostTest
{
    /// <summary>The events of another service: nothing here knows Keryx.</summary>
    private const string Events = """
        namespace Rockets;

        public sealed record RocketLaunched(string Id);
        public sealed record RocketLanded(string Id);
        public readonly record struct FuelLow(int Percent);
        """;

    /// <summary>A handler library: outcomes, a log, a global behavior for every request, one for received events only, and two handlers.</summary>
    private const string Library = """
        using System.Collections.Generic;
        using System.Threading;
        using System.Threading.Tasks;
        using Keryx;

        namespace Missions;

        public abstract record Outcome;
        public sealed record Handled(string Text) : Outcome;

        public sealed class Log
        {
            public List<string> Entries { get; } = new();
        }

        [RequestBehavior]
        [GlobalBehavior]
        [BehaviorOrder(Phase.Observability)]
        public static partial class Everything
        {
            public static async ValueTask<TResponse> Handle<TRequest, TResponse, TNext>(TRequest request, TNext next, Log log, CancellationToken cancellationToken)
                where TRequest : IRequest<TResponse>
                where TNext : struct, INext<TResponse>
            {
                log.Entries.Add("everything");
                return await next.InvokeAsync(cancellationToken);
            }
        }

        [RequestBehavior]
        [GlobalBehavior]
        [BehaviorOrder(Phase.Caching)]
        public static class Inbox
        {
            public static async ValueTask<TResponse> Handle<TRequest, TResponse, TNext>(TRequest request, TNext next, Log log, CancellationToken cancellationToken)
                where TRequest : IRequest<TResponse>, IReceived
                where TNext : struct, INext<TResponse>
            {
                log.Entries.Add("inbox");
                return await next.InvokeAsync(cancellationToken);
            }
        }

        public sealed record Status(string Id) : IRequest<string>;
        public sealed record Reset : IRequest;

        public static partial class StatusHandler { private static string Handle(Status request) => "status " + request.Id; }
        public static partial class ResetHandler { private static void Handle(Reset request) { } }

        public static partial class OnLaunched
        {
            private static async ValueTask<Outcome> Handle(Received<Rockets.RocketLaunched> received, Log log, CancellationToken cancellationToken)
            {
                await Task.Yield();
                log.Entries.Add("launched " + received.Event.Id);
                return new Handled(received.Event.Id);
            }
        }
        """;

    private const string LogRegistration = """
        public static class Probe
        {
            public static void Register(IServiceCollection services) => services.AddScoped<Missions.Log>();
        """;

    [Test]
    public async Task The_Events_Assembly_Does_Not_Reference_Keryx(CancellationToken cancellationToken)
    {
        var events = await CompileLibraryAsync("Rockets", Events, cancellationToken, kind: LibraryKind.Plain);

        await Assert.That(events.Assembly!.GetReferencedAssemblies().Select(static a => a.Name!)).DoesNotContain("Keryx");
    }

    [Test]
    public async Task Send_Reaches_The_Handler_In_The_Host_And_In_A_Library(CancellationToken cancellationToken)
    {
        var host = await CompileHostAsync(
            """
            namespace Sample;

            public partial class OnLanded
            {
                private static Task<int> Handle(Received<Rockets.RocketLanded> received, Missions.Log log)
                {
                    log.Entries.Add("landed " + received.Event.Id);
                    return Task.FromResult(received.Event.Id.Length);
                }
            }

            public sealed partial class OnFuelLow(Missions.Log log)
            {
                private string Handle(Received<Rockets.FuelLow> received)
                {
                    log.Entries.Add("fuel " + received.Event.Percent);
                    return received.Event.Percent + "%";
                }
            }

            """
          + LogRegistration
          + """

                public static async Task<string[]> Run(IServiceProvider services)
                {
                    var sender = services.GetRequiredService<ISender>();
                    var mediator = services.GetRequiredService<KeryxMediator>();
                    var log = services.GetRequiredService<Missions.Log>().Entries;
                    // The response type comes from the request alone, so Send needs no type argument.
                    Missions.Outcome outcome = await sender.Send(new Received<Rockets.RocketLaunched, Missions.Outcome>(new("r1")));
                    log.Add(outcome.ToString()!);
                    outcome = await mediator.Send(new Received<Rockets.RocketLaunched, Missions.Outcome>(new("r2")));
                    log.Add(outcome.ToString()!);
                    log.Add("" + await sender.Send(new Received<Rockets.RocketLanded, int>(new("abc"))));
                    log.Add(await mediator.Send(new Received<Rockets.FuelLow, string>(new(7))));
                    log.Add(await sender.Send(new Missions.Status("s")));
                    await sender.Send(new Missions.Reset());
                    return log.ToArray();
                }
            }
            """,
            cancellationToken,
            await CompileLibrariesAsync(cancellationToken)
        );

        await using var provider = BuildProvider(host, services => Call<object?>(host, "Sample.Probe", "Register", services));
        await using var scope = provider.CreateAsyncScope();
        var log = await Call<Task<string[]>>(host, "Sample.Probe", "Run", scope.ServiceProvider);

        // Every global behavior runs for a received event; the one limited to received events runs for nothing else.
        await Assert.That(log)
                    .IsEquivalentTo(
                         [
                             "everything", "inbox", "launched r1", "Handled { Text = r1 }",
                             "everything", "inbox", "launched r2", "Handled { Text = r2 }",
                             "everything", "inbox", "landed abc", "3",
                             "everything", "inbox", "fuel 7", "7%",
                             "everything", "status s",
                             "everything",
                         ],
                         TUnit.Assertions.Enums.CollectionOrdering.Matching
                     );
    }

    [Test]
    public async Task Behaviors_Are_Attached_And_Closed_Over_A_Received_Event(CancellationToken cancellationToken)
    {
        var host = await CompileHostAsync(
            """
            namespace Sample;

            /// <summary>Applies to one event's request, whose handler attaches it.</summary>
            [RequestBehavior]
            public static class Twice
            {
                public static async ValueTask<int> Handle<TNext>(Received<Rockets.RocketLanded, int> request, TNext next, CancellationToken cancellationToken)
                    where TNext : struct, INext<int> =>
                    2 * await next.InvokeAsync(cancellationToken);
            }

            /// <summary>Applies to the events a type constraint names, whatever the handler responds with.</summary>
            [RequestBehavior]
            [GlobalBehavior]
            public static class LandingsOnly
            {
                public static async ValueTask<TResponse> Handle<TRequest, TResponse, TNext>(TRequest request, TNext next, Missions.Log log, CancellationToken cancellationToken)
                    where TRequest : Received<Rockets.RocketLanded>, IRequest<TResponse>
                    where TNext : struct, INext<TResponse>
                {
                    log.Entries.Add("landing " + request.Event.Id);
                    return await next.InvokeAsync(cancellationToken);
                }
            }

            public partial class OnLanded
            {
                [Behavior(typeof(Twice))]
                private static int Handle(Received<Rockets.RocketLanded> received) => received.Event.Id.Length;
            }

            """
          + LogRegistration
          + """

                public static async Task<string[]> Run(IServiceProvider services)
                {
                    var sender = services.GetRequiredService<ISender>();
                    var log = services.GetRequiredService<Missions.Log>().Entries;
                    log.Add("" + await sender.Send(new Received<Rockets.RocketLanded, int>(new("abc"))));
                    await sender.Send(new Received<Rockets.RocketLaunched, Missions.Outcome>(new("r1")));
                    return log.ToArray();
                }
            }
            """,
            cancellationToken,
            await CompileLibrariesAsync(cancellationToken)
        );

        await using var provider = BuildProvider(host, services => Call<object?>(host, "Sample.Probe", "Register", services));
        await using var scope = provider.CreateAsyncScope();
        var log = await Call<Task<string[]>>(host, "Sample.Probe", "Run", scope.ServiceProvider);

        await Assert.That(log)
                    .IsEquivalentTo(
                         ["everything", "landing abc", "inbox", "6", "everything", "inbox", "launched r1"],
                         TUnit.Assertions.Enums.CollectionOrdering.Matching
                     );
    }

    [Test]
    public async Task Generates_The_Host_Of_A_Received_Event(CancellationToken cancellationToken)
    {
        var result = await GenerateAsync(OwnLandedHandler, await CompileLibrariesAsync(cancellationToken), cancellationToken);

        result.AssertCompilationWasSuccessful(DiagnosticSeverity.Warning);
        await Assert.That(Problems(result)).IsEmpty();
        await VerifyHost(result);
    }

    [Test]
    [Arguments("private static async ValueTask<Version> Handle(Received<Rockets.RocketLaunched> received) { await Task.Yield(); return new(1, 0); }", "Version")]
    [Arguments("private static Task<List<string?>> Handle(Received<Rockets.RocketLaunched> received) => Task.FromResult(new List<string?>());", "List<string>")]
    [Arguments("private static (int Count, string Name) Handle(Received<Rockets.RocketLaunched> received) => (1, received.Event.Id);", "(int, string)")]
    [Arguments("private static int? Handle(Received<Rockets.RocketLaunched> received) => null;", "int?")]
    [Arguments("private static string[] HandleAsync(Received<Rockets.RocketLaunched> received, CancellationToken cancellationToken) => [];", "string[]")]
    [Arguments("private static string Handle(Received<Rockets.RocketLaunched, string> received) => received.Event.Id;", "string")]
    public async Task The_Handler_Chooses_The_Response(string handler, string response, CancellationToken cancellationToken)
    {
        // The same handler in the host and, read from the manifest, in a library: 'Send' infers the response in both.
        var events = await CompileLibraryAsync("Rockets", Events, cancellationToken, kind: LibraryKind.Plain);
        var declaration = "namespace Handlers { public static partial class OnLaunched { " + handler + " } }";
        var library = await CompileLibraryAsync("Handlers", Usings + declaration, cancellationToken, references: [events]);
        var caller = "public static class Caller { public static async Task<" + response + "> Run(ISender sender) => await sender.Send(new Received<Rockets.RocketLaunched, " + response + ">(new(\"r\"))); }";

        var own = await GenerateAsync(declaration + caller, [events], cancellationToken);
        var referenced = await GenerateAsync(caller, [events, library], cancellationToken, ownLoadContext: true);

        foreach (var result in new[] { own, referenced })
        {
            result.AssertCompilationWasSuccessful(DiagnosticSeverity.Error);
            await Assert.That(Problems(result).Where(static p => !p.StartsWith("KRX017", StringComparison.Ordinal))).IsEmpty();
            await Assert.That(TestSources.HostSource(result, HostEmitter.MediatorHintName)).Contains("Send(global::Keryx.Received<global::Rockets.RocketLaunched, ");
        }
    }

    [Test]
    public async Task KRX017_A_Nullable_Response_Is_Not_Part_Of_The_Request(CancellationToken cancellationToken)
    {
        // A manifest names the request with typeof, which has no annotations, so the request's response is 'string' and the handler's '?' warns.
        var result = await GenerateAsync(
            "public static partial class OnLaunched { private static string? Handle(Received<Rockets.RocketLaunched> received) => null; }",
            [await CompileLibraryAsync("Rockets", Events, cancellationToken, kind: LibraryKind.Plain)],
            cancellationToken
        );

        await Assert.That(Problems(result))
                    .IsEquivalentTo(["KRX017: Handler 'OnLaunched.Handle(Received<RocketLaunched>)' returns 'string?', but request 'Received<RocketLaunched>' responds with 'string'"]);
        result.AssertCompilationWasSuccessful(DiagnosticSeverity.Error);
    }

    [Test]
    [Arguments("private static void Handle(Received<Rockets.RocketLaunched> received) { }", "void")]
    [Arguments("private static ValueTask Handle(Received<Rockets.RocketLaunched> received) => default;", "ValueTask")]
    [Arguments("private static async Task Handle(Received<Rockets.RocketLaunched> received) => await Task.Yield();", "Task")]
    public async Task KRX002_A_Handler_With_No_Response(string handler, string returnType, CancellationToken cancellationToken)
    {
        var result = await GenerateAsync(
            "public static partial class OnLaunched { " + handler + " }",
            [await CompileLibraryAsync("Rockets", Events, cancellationToken, kind: LibraryKind.Plain)],
            cancellationToken
        );

        await Assert.That(Problems(result))
                    .IsEquivalentTo(
                         [$"KRX002: Handler 'OnLaunched.Handle(Received<RocketLaunched>)' returns '{returnType}', but a handler of 'Received<RocketLaunched>' chooses the response with its return type: ValueTask<T>, Task<T> or T"]
                     );
    }

    [Test]
    public async Task KRX016_A_Library_Handler_Whose_Response_Or_Event_A_Host_Cannot_Name(CancellationToken cancellationToken)
    {
        const string source = """
            internal sealed record Hidden;
            internal sealed record Secret;
            public static partial class OnHidden { private static int Handle(Received<Hidden> received) => 1; }
            public static partial class OnLaunched { private static Secret Handle(Received<Rockets.RocketLaunched> received) => new(); }
            """;
        var events = await CompileLibraryAsync("Rockets", Events, cancellationToken, kind: LibraryKind.Plain);
        var library = await Analyzed(HostGenerators.AddCompilationReferences(events)).AddSources(Usings + source).Build().GenerateAsync(cancellationToken);

        await Assert.That(Problems(library))
                    .IsEquivalentTo(
                         [
                             "KRX016: 'Hidden' must be public, because the handler 'OnHidden.Handle(Received<Hidden>)' receives it and this assembly is not a host",
                             "KRX016: 'Secret' must be public, because the handler 'OnLaunched.Handle(Received<RocketLaunched>)' responds with it and this assembly is not a host",
                         ]
                     );

        // In a host nothing else names them.
        var host = await GenerateAsync(source, [events], cancellationToken, ownLoadContext: true);
        await Assert.That(Problems(host)).IsEmpty();
        host.AssertCompilationWasSuccessful(DiagnosticSeverity.Warning);
    }

    [Test]
    public async Task KRX005_Two_Handlers_Of_An_Event_In_One_Assembly_Whatever_They_Respond_With(CancellationToken cancellationToken)
    {
        var result = await GenerateAsync(
            """
            public static partial class First { private static int Handle(Received<Rockets.RocketLaunched> received) => 1; }
            public static partial class Second { private static string Handle(Received<Rockets.RocketLaunched> received) => ""; }
            """,
            [await CompileLibraryAsync("Rockets", Events, cancellationToken, kind: LibraryKind.Plain)],
            cancellationToken
        );

        // At both handlers, like the duplicate handlers of any request.
        await Assert.That(Problems(result).Distinct())
                    .IsEquivalentTo(["KRX005: Request type 'Received<RocketLaunched>' has more than one handler in this assembly: 'First.Handle', 'Second.Handle'"]);
        await Assert.That(TestSources.HostSource(result, HostEmitter.MediatorHintName)).DoesNotContain("Received<");
    }

    [Test]
    public async Task KRX005_The_Host_And_A_Library_Handle_The_Same_Event(CancellationToken cancellationToken)
    {
        var result = await GenerateAsync(
            "public static partial class Own { private static int Handle(Received<Rockets.RocketLaunched> received) => 1; }",
            await CompileLibrariesAsync(cancellationToken),
            cancellationToken
        );

        await Assert.That(Problems(result))
                    .IsEquivalentTo(["KRX005: Request type 'Received<RocketLaunched>' has more than one handler in this host: 'OnLaunched.Handle' in 'Missions', 'Own.Handle' in 'TestProject'"]);
        var diagnostic = result.Results[typeof(HostGenerator)].Diagnostics.Single(static d => d.Id == "KRX005");
        await Assert.That(diagnostic.Severity).IsEqualTo(DiagnosticSeverity.Error);
        // It points at the host's own handler, the one the developer can change.
        await Assert.That(diagnostic.Location.SourceTree!.GetText(cancellationToken).ToString(diagnostic.Location.SourceSpan)).IsEqualTo("Handle");
        await Assert.That(TestSources.HostSource(result, HostEmitter.MediatorHintName)).DoesNotContain("Received<");
    }

    [Test]
    public async Task KRX005_Two_Libraries_Handle_The_Same_Event_Until_The_Host_Excludes_One(CancellationToken cancellationToken)
    {
        var libraries = await CompileLibrariesAsync(cancellationToken);
        var other = await CompileLibraryAsync(
            "Other",
            "using Keryx; namespace Other; public partial class Launches { private static int Handle(Received<Rockets.RocketLaunched> received) => 1; }",
            cancellationToken,
            references: [libraries[0]]
        );
        GeneratorTestResults[] all = [.. libraries, other];

        // The duplicate is the one error: sending the event is not KRX030 as well.
        const string caller = "public static class Caller { public static async Task Run(ISender sender) => await sender.Send(new Received<Rockets.RocketLaunched, int>(new(\"r\"))); }";
        var both = await GenerateAsync(caller, all, cancellationToken);
        await Assert.That(Problems(both))
                    .IsEquivalentTo(["KRX005: Request type 'Received<RocketLaunched>' has more than one handler in this host: 'Launches.Handle' in 'Other', 'OnLaunched.Handle' in 'Missions'"]);
        await Assert.That(TestSources.HostSource(both, HostEmitter.MediatorHintName)).DoesNotContain("Received<");

        // A received event's handler can be excluded, unlike any other request's (KRX039): the host is where one of the two is chosen.
        var chosen = await GenerateAsync("[assembly: ExcludeHandler(typeof(Missions.OnLaunched))]" + caller, all, cancellationToken, ownLoadContext: true);
        await Assert.That(Problems(chosen)).IsEmpty();
        chosen.AssertCompilationWasSuccessful(DiagnosticSeverity.Warning);
        await Assert.That(TestSources.HostSource(chosen, HostEmitter.MediatorHintName))
                    .Contains("Send(global::Keryx.Received<global::Rockets.RocketLaunched, int> request")
                    .And.DoesNotContain("global::Missions.Outcome");

        // Without either, nothing handles it.
        var neither = await GenerateAsync(
            "[assembly: ExcludeHandler(typeof(Missions.OnLaunched))] [assembly: ExcludeHandler(typeof(Other.Launches))]" + caller,
            all,
            cancellationToken,
            ownLoadContext: true
        );
        await Assert.That(Problems(neither)).IsEquivalentTo(["KRX030: Request type 'Received<RocketLaunched, int>' has no handler in this host"]);
    }

    [Test]
    [Arguments("internal static partial class OnLaunched { private static Outcome Handle(Received<Rockets.RocketLaunched> received) => new(\"library\"); }", "Crews.OnLaunched")]
    [Arguments("internal sealed partial class OnLaunched(Outcome outcome) { private Outcome Handle(Received<Rockets.RocketLaunched> received) => outcome; }", "Crews.OnLaunched")]
    [Arguments("public static partial class Launches { internal static partial class OnLaunched { private static Outcome Handle(Received<Rockets.RocketLaunched> received, Outcome outcome) => outcome; } }", "Crews.Launches+OnLaunched")]
    public async Task An_Internal_Handler_Of_A_Library_Is_Excluded_By_Name(string handler, string name, CancellationToken cancellationToken)
    {
        var events = await CompileLibraryAsync("Rockets", Events, cancellationToken, kind: LibraryKind.Plain);
        var library = await CompileLibraryAsync(
            "Crews",
            "using Keryx; namespace Crews; public sealed record Outcome(string Text); " + handler,
            cancellationToken,
            references: [events]
        );
        const string own = """
            public static partial class Own { private static Crews.Outcome Handle(Received<Rockets.RocketLaunched> received) => new("host"); }
            public static class Caller { public static async Task<string> Run(ISender sender) => ( await sender.Send(new Received<Rockets.RocketLaunched, Crews.Outcome>(new("r"))) ).Text; }
            """;

        // The host cannot name the class in a typeof, so without the name it could not choose its own handler.
        await Assert.That(Problems(await GenerateAsync(own, [events, library], cancellationToken, ownLoadContext: true)).Select(static p => p[..6])).IsEquivalentTo(["KRX005"]);

        var chosen = await GenerateAsync($"[assembly: ExcludeHandler(\"{name}\", \"Crews\")]" + own, [events, library], cancellationToken);
        await Assert.That(Problems(chosen)).IsEmpty();
        chosen.AssertCompilationWasSuccessful(DiagnosticSeverity.Warning);
        await using var provider = BuildProvider(chosen.Assembly!);
        await using var scope = provider.CreateAsyncScope();
        await Assert.That(await Call<Task<string>>(chosen.Assembly!, "Caller", "Run", scope.ServiceProvider.GetRequiredService<ISender>())).IsEqualTo("host");
    }

    [Test]
    public async Task One_Of_Two_Internal_Handlers_Of_Libraries_Is_Chosen_By_Name(CancellationToken cancellationToken)
    {
        var events = await CompileLibraryAsync("Rockets", Events, cancellationToken, kind: LibraryKind.Plain);
        var first = await CompileLibraryAsync("First", InternalLaunches("First", 1), cancellationToken, references: [events]);
        var second = await CompileLibraryAsync("Second", InternalLaunches("Second", 2), cancellationToken, references: [events]);
        const string caller = "public static class Caller { public static async Task<int> Run(ISender sender) => await sender.Send(new Received<Rockets.RocketLaunched, int>(new(\"r\"))); }";

        var both = await GenerateAsync(caller, [events, first, second], cancellationToken, ownLoadContext: true);
        await Assert.That(Problems(both))
                    .IsEquivalentTo(["KRX005: Request type 'Received<RocketLaunched>' has more than one handler in this host: 'OnLaunched.Handle' in 'First', 'OnLaunched.Handle' in 'Second'"]);

        var chosen = await GenerateAsync("[assembly: ExcludeHandler(\"First.OnLaunched\", \"First\")]" + caller, [events, first, second], cancellationToken);
        await Assert.That(Problems(chosen)).IsEmpty();
        await using var provider = BuildProvider(chosen.Assembly!);
        await using var scope = provider.CreateAsyncScope();
        await Assert.That(await Call<Task<int>>(chosen.Assembly!, "Caller", "Run", scope.ServiceProvider.GetRequiredService<ISender>())).IsEqualTo(2);

        // With neither, the send has no handler.
        var neither = await GenerateAsync(
            "[assembly: ExcludeHandler(\"First.OnLaunched\", \"First\")] [assembly: ExcludeHandler(\"Second.OnLaunched\", \"Second\")]" + caller,
            [events, first, second],
            cancellationToken,
            ownLoadContext: true
        );
        await Assert.That(Problems(neither)).IsEquivalentTo(["KRX030: Request type 'Received<RocketLaunched, int>' has no handler in this host"]);
    }

    [Test]
    [Arguments("\"Missions.Nothing\", \"Missions\"", "KRX036: [assembly: ExcludeHandler(\"Missions.Nothing\", \"Missions\")] has no effect, because 'Missions.Nothing' is not part of any pipeline in this host")]
    [Arguments("\"Missions.OnLaunched\", \"Elsewhere\"", "KRX036: [assembly: ExcludeHandler(\"Missions.OnLaunched\", \"Elsewhere\")] has no effect, because 'Missions.OnLaunched' is not part of any pipeline in this host")]
    [Arguments("\"Missions.StatusHandler\", \"Missions\"", "KRX039: [assembly: ExcludeHandler(\"Missions.StatusHandler\", \"Missions\")] names a request handler, which a host cannot exclude; ExcludeHandler names only handlers of notifications and received events")]
    [Arguments("\"PingHandler\", \"TestProject\"", "KRX039: [assembly: ExcludeHandler(\"PingHandler\", \"TestProject\")] names a request handler, which a host cannot exclude; ExcludeHandler names only handlers of notifications and received events")]
    public async Task KRX036_And_KRX039_Cover_A_Handler_Excluded_By_Name(string arguments, string expected, CancellationToken cancellationToken)
    {
        var result = await GenerateAsync(
            $"[assembly: ExcludeHandler({arguments})] public sealed record Ping : IRequest<int>; public static partial class PingHandler {{ private static int Handle(Ping request) => 1; }}",
            await CompileLibrariesAsync(cancellationToken),
            cancellationToken
        );

        await Assert.That(Problems(result)).IsEquivalentTo([expected]);
    }

    [Test]
    [Arguments("ExcludeHandler(typeof(Missions.OnLaunched))")]
    [Arguments("ExcludeHandler(\"Missions.OnLaunched\", \"Missions\")")]
    public async Task A_Test_Host_Leaves_Out_The_Handlers_Its_App_Excludes(string exclusion, CancellationToken cancellationToken)
    {
        var libraries = await CompileLibrariesAsync(cancellationToken);
        const string caller = "public static class Caller { public static async Task<string> Run(ISender sender) => ( await sender.Send(new Received<Rockets.RocketLaunched, Missions.Outcome>(new(\"r\"))) ).ToString()!; }";

        // The app's public handler is the one the test host runs, with nothing to repeat.
        var app = await CompileLibraryAsync("App", App("public"), cancellationToken, references: libraries, kind: LibraryKind.Host);
        var test = await GenerateAsync(caller, [.. libraries, app], cancellationToken);
        await Assert.That(Problems(test)).IsEmpty();
        test.AssertCompilationWasSuccessful(DiagnosticSeverity.Error);
        await using var provider = BuildProvider(test.Assembly!, services => services.AddScoped(libraries[1].Assembly!.GetType("Missions.Log", throwOnError: true)!));
        await using var scope = provider.CreateAsyncScope();
        await Assert.That(await Call<Task<string>>(test.Assembly!, "Caller", "Run", scope.ServiceProvider.GetRequiredService<ISender>())).IsEqualTo("Handled { Text = app }");

        // An internal one is not in the app's manifest. The test host says so, instead of running the handler the app excluded.
        var hidden = await CompileLibraryAsync("Hidden", App("internal"), cancellationToken, references: libraries, kind: LibraryKind.Host);
        await Assert.That(Problems(await GenerateAsync(caller, [.. libraries, hidden], cancellationToken, ownLoadContext: true)))
                    .IsEquivalentTo(["KRX030: Request type 'Received<RocketLaunched, Outcome>' has no handler in this host"]);

        // Repeating the app's exclusion is not KRX036.
        var repeated = await GenerateAsync($"[assembly: {exclusion}]" + caller, [.. libraries, app], cancellationToken, ownLoadContext: true);
        await Assert.That(Problems(repeated)).IsEmpty();

        string App(string accessibility) =>
            $"using Keryx; [assembly: {exclusion}] namespace App; {accessibility} static partial class Own {{ private static Missions.Outcome Handle(Received<Rockets.RocketLaunched> received) => new Missions.Handled(\"app\"); }}";
    }

    [Test]
    public async Task A_Library_Excludes_Nothing(CancellationToken cancellationToken)
    {
        // KRX043 in the library: only a host chooses.
        var libraries = await CompileLibrariesAsync(cancellationToken);
        var library = await CompileLibraryAsync("Other", "[assembly: Keryx.ExcludeHandler(typeof(Missions.OnLaunched))]", cancellationToken, references: libraries);

        var result = await GenerateAsync("", [.. libraries, library], cancellationToken);

        await Assert.That(TestSources.HostSource(result, HostEmitter.MediatorHintName)).Contains("Send(global::Keryx.Received<global::Rockets.RocketLaunched, global::Missions.Outcome> request");
    }

    [Test]
    [Arguments("(int A, int B)", "(int C, int D)", "Received<(int A, int B)>")]
    [Arguments("List<dynamic>", "List<object>", "Received<List<dynamic>>")]
    [Arguments("List<string?>", "List<string>", "Received<List<string>>")]
    public async Task KRX005_Two_Spellings_Of_One_Event_Type(string first, string second, string request, CancellationToken cancellationToken)
    {
        // One type at run time, so one event: the host dispatches neither handler, and says why.
        var result = await GenerateAsync(
            $"public static partial class First {{ private static int Handle(Received<{first}> received) => 1; }} public static partial class Second {{ private static int Handle(Received<{second}> received) => 2; }}",
            [],
            cancellationToken
        );

        await Assert.That(Problems(result).Distinct()).IsEquivalentTo([$"KRX005: Request type '{request}' has more than one handler in this assembly: 'First.Handle', 'Second.Handle'"]);
        await Assert.That(TestSources.HostSource(result, HostEmitter.MediatorHintName)).DoesNotContain("Received<");
    }

    [Test]
    [Arguments("(int A, int B)", "(int, int)", "new((1, 2))")]
    [Arguments("List<dynamic>", "List<object>", "new([1, 2])")]
    public async Task A_Sender_May_Spell_The_Event_Type_Differently(string handled, string sent, string value, CancellationToken cancellationToken)
    {
        var result = await GenerateAsync(
            $$"""
              public static partial class OnEvent { private static {{handled}} Handle(Received<{{handled}}> received) => received.Event; }
              public static class Caller
              {
                  public static async Task<string> Run(ISender sender)
                  {
                      Received<{{sent}}, {{sent}}> received = {{value}};
                      return ReferenceEquals(await sender.Send(received), received.Event) || Equals(await sender.Send(received), received.Event) ? "handled" : "";
                  }
              }
              """,
            [],
            cancellationToken
        );

        await Assert.That(Problems(result)).IsEmpty();
        result.AssertCompilationWasSuccessful(DiagnosticSeverity.Error);
        await using var provider = BuildProvider(result.Assembly!);
        await using var scope = provider.CreateAsyncScope();
        await Assert.That(await Call<Task<string>>(result.Assembly!, "Caller", "Run", scope.ServiceProvider.GetRequiredService<ISender>())).IsEqualTo("handled");
    }

    [Test]
    public async Task A_Behavior_For_All_Received_Events_Reads_The_Event(CancellationToken cancellationToken)
    {
        var host = await CompileHostAsync(
            """
            namespace Sample;

            [RequestBehavior]
            [GlobalBehavior]
            public static class Seen
            {
                public static ValueTask<TResponse> Handle<TRequest, TResponse, TNext>(TRequest request, TNext next, List<object> seen, CancellationToken cancellationToken)
                    where TRequest : IRequest<TResponse>, IReceived
                    where TNext : struct, INext<TResponse>
                {
                    seen.Add(request.Event);
                    return next.InvokeAsync(cancellationToken);
                }
            }

            public static partial class OnLanded { private static int Handle(Received<Rockets.RocketLanded> received) => 1; }
            public static partial class OnFuelLow { private static int Handle(Received<Rockets.FuelLow> received) => 1; }

            public static class Probe
            {
                public static async Task<int> Run(ISender sender) =>
                    await sender.Send(new Received<Rockets.RocketLanded, int>(new("r1"))) + await sender.Send(new Received<Rockets.FuelLow, int>(new(7)));
            }
            """,
            cancellationToken,
            await CompileLibraryAsync("Rockets", Events, cancellationToken, kind: LibraryKind.Plain)
        );
        var seen = new List<object>();

        await using var provider = BuildProvider(host, services => services.AddSingleton(seen));
        await using var scope = provider.CreateAsyncScope();
        await Call<Task<int>>(host, "Sample.Probe", "Run", scope.ServiceProvider.GetRequiredService<ISender>());

        await Assert.That(seen.Select(static e => e.ToString()!)).IsEquivalentTo(["RocketLanded { Id = r1 }", "FuelLow { Percent = 7 }"], TUnit.Assertions.Enums.CollectionOrdering.Matching);
    }

    [Test]
    public async Task Only_Keryx_Implements_IReceived(CancellationToken cancellationToken)
    {
        // A behavior limited to received events would otherwise match an application's request too.
        var result = await GenerateAsync(
            "public sealed record Fake : IReceived, IRequest<int> { public object Event => this; } public static partial class OnFake { private static int Handle(Fake request) => 1; }",
            [],
            cancellationToken
        );

        await Assert.That(result.FinalDiagnostics.Where(static d => d.Severity == DiagnosticSeverity.Error).Select(static d => d.Id)).IsEquivalentTo(["CS0535"]);
    }

    [Test]
    public async Task KRX036_Excluding_The_Hosts_Own_Handler_Has_No_Effect(CancellationToken cancellationToken)
    {
        var result = await GenerateAsync(
            "[assembly: ExcludeHandler(typeof(Sample.OnLanded))]\n" + OwnLandedHandler,
            await CompileLibrariesAsync(cancellationToken),
            cancellationToken
        );

        await Assert.That(Problems(result).Select(static p => p[..6])).IsEquivalentTo(["KRX036"]);
        await Assert.That(TestSources.HostSource(result, HostEmitter.MediatorHintName)).Contains("Received<global::Rockets.RocketLanded, int>");
    }

    [Test]
    [Arguments("TRequest : IRequest<TResponse>, IReceived")]
    [Arguments("TRequest : Received<Rockets.RocketLanded>, IRequest<TResponse>")]
    public async Task KRX028_Is_Not_For_A_Behavior_Limited_To_Received_Events(string constraint, CancellationToken cancellationToken)
    {
        // The class is not partial, so Keryx could not write a method for requests with no response into it; it needs none.
        var result = await GenerateAsync(
            "[RequestBehavior] public static class Limited { public static ValueTask<TResponse> Handle<TRequest, TResponse, TNext>(TRequest request, TNext next, CancellationToken ct) where "
          + constraint
          + " where TNext : struct, INext<TResponse> => next.InvokeAsync(ct); }",
            [await CompileLibraryAsync("Rockets", Events, cancellationToken, kind: LibraryKind.Plain)],
            cancellationToken
        );

        await Assert.That(Problems(result)).IsEmpty();
    }

    [Test]
    public async Task An_Event_May_Be_Generic_Or_Nested(CancellationToken cancellationToken)
    {
        // The event is any closed type, and the manifest names it with its own arguments.
        var events = await CompileLibraryAsync(
            "Rockets",
            Events + "public sealed record Envelope<T>(T Value) { public sealed record Lost(int Attempts); }",
            cancellationToken,
            kind: LibraryKind.Plain
        );
        var library = await CompileLibraryAsync(
            "Handlers",
            """
            using System.Collections.Generic;
            using Keryx;
            using Rockets;

            namespace Handlers;

            public static partial class OnEnvelope { private static int Handle(Received<Envelope<RocketLaunched>> received) => 1; }
            public static partial class OnLost { private static int Handle(Received<Envelope<RocketLaunched>.Lost> received) => received.Event.Attempts; }
            public static partial class OnBatch { private static int Handle(Received<IReadOnlyList<RocketLaunched[]>> received) => received.Event.Count; }
            """,
            cancellationToken,
            references: [events]
        );
        var result = await GenerateAsync(
            """
            public static class Caller
            {
                public static async Task<int> Run(ISender sender) =>
                    await sender.Send(new Received<Rockets.Envelope<Rockets.RocketLaunched>, int>(new(new("r"))))
                  + await sender.Send(new Received<Rockets.Envelope<Rockets.RocketLaunched>.Lost, int>(new(20)))
                  + await sender.Send(new Received<IReadOnlyList<Rockets.RocketLaunched[]>, int>([[], []]));
            }
            """,
            [events, library],
            cancellationToken
        );

        result.AssertCompilationWasSuccessful(DiagnosticSeverity.Warning);
        await Assert.That(Problems(result)).IsEmpty();
        await using var provider = BuildProvider(result.Assembly!);
        await using var scope = provider.CreateAsyncScope();
        await Assert.That(await Call<Task<int>>(result.Assembly!, "Caller", "Run", scope.ServiceProvider.GetRequiredService<ISender>())).IsEqualTo(23);
    }

    [Test]
    [Arguments("sender.Send(new Received<Rockets.RocketLanded, int>(new(\"r\")))", "Received<RocketLanded, int>")]
    [Arguments("sender.Send(new Received<Rockets.RocketLaunched, int>(new(\"r\")))", "Received<RocketLaunched, int>")]
    [Arguments("mediator.Send(new Received<Rockets.RocketLanded, int>(new(\"r\")))", "Received<RocketLanded, int>")]
    public async Task KRX030_The_Host_Sends_An_Event_With_No_Handler(string call, string request, CancellationToken cancellationToken)
    {
        // No handler of the event, and a handler that responds with something else.
        var result = await GenerateAsync(
            "public static class Caller { public static async Task Run(ISender sender, IMediator mediator) => await " + call + "; }",
            await CompileLibrariesAsync(cancellationToken),
            cancellationToken
        );

        await Assert.That(Problems(result)).IsEquivalentTo([$"KRX030: Request type '{request}' has no handler in this host"]);
        var diagnostic = result.AnalyzerResults[typeof(ReceivedEventAnalyzer)].Diagnostics.Single();
        await Assert.That(diagnostic.Severity).IsEqualTo(DiagnosticSeverity.Error);
        await Assert.That(diagnostic.Location.SourceTree!.GetText(cancellationToken).ToString(diagnostic.Location.SourceSpan)).StartsWith("new Received<");
    }

    [Test]
    public async Task KRX030_Is_Not_A_Second_Error_And_Not_For_Libraries_Or_Generic_Senders(CancellationToken cancellationToken)
    {
        const string caller = """
            public static class Caller
            {
                public static async Task Run(ISender sender) => await sender.Send(new Received<Rockets.RocketLanded, int>(new("r")));
                public static ValueTask<TResponse> Any<TEvent, TResponse>(ISender sender, TEvent received) where TEvent : notnull =>
                    sender.Send(new Received<TEvent, TResponse>(received));
            }
            """;
        var libraries = await CompileLibrariesAsync(cancellationToken);

        // A handler that breaks a rule has that rule's error.
        var broken = await GenerateAsync(caller + "public static partial class OnLanded { private static void Handle(Received<Rockets.RocketLanded> received) { } }", libraries, cancellationToken);
        await Assert.That(Problems(broken).Select(static p => p[..6])).IsEquivalentTo(["KRX002"]);

        // A library cannot know the handlers of the hosts that reference it.
        var library = await Analyzed(HostGenerators.WithAssemblyLoadContext(NewLoadContext()).AddCompilationReferences(libraries)).AddSources(Usings + caller).Build().GenerateAsync(cancellationToken);
        await Assert.That(Problems(library)).IsEmpty();
    }

    [Test]
    public async Task Sending_An_Event_With_No_Handler_Throws(CancellationToken cancellationToken)
    {
        // A sender that is generic in the event is not checked at build time.
        var host = await CompileHostAsync(
            """
            namespace Sample;

            """
          + LogRegistration
          + """

                public static async Task<string> Run(IServiceProvider services)
                {
                    try
                    {
                        await Send<Rockets.RocketLanded, int>(services.GetRequiredService<ISender>(), new("r"));
                        return "sent";
                    }
                    catch (KeryxHandlerNotFoundException exception)
                    {
                        return exception.Message;
                    }
                }

                private static ValueTask<TResponse> Send<TEvent, TResponse>(ISender sender, TEvent received) where TEvent : notnull =>
                    sender.Send(new Received<TEvent, TResponse>(received));
            }
            """,
            cancellationToken,
            await CompileLibrariesAsync(cancellationToken)
        );

        await using var provider = BuildProvider(host, services => Call<object?>(host, "Sample.Probe", "Register", services));
        await using var scope = provider.CreateAsyncScope();

        await Assert.That(await Call<Task<string>>(host, "Sample.Probe", "Run", scope.ServiceProvider)).Contains("Received");
    }

    [Test]
    public async Task Other_Generic_Requests_And_Requests_Of_Other_Assemblies_Keep_Their_Diagnostics(CancellationToken cancellationToken)
    {
        var messages = await CompileLibraryAsync(
            "Messages",
            "namespace Messages; public sealed record Ping : Keryx.IRequest<string>;",
            cancellationToken,
            kind: LibraryKind.Plain
        );
        var result = await Analyzed(HostGenerators.AddCompilationReferences(messages))
                          .WithAnalyzer<MessageTypeAnalyzer>()
                          .AddSources(
                               Usings
                             + """
                               public sealed record Wrapped<T>(T Value) : IRequest<int>;
                               public static partial class OnWrapped { private static int Handle(Wrapped<string> request) => 1; }
                               public static partial class OnPing { private static string Handle(Messages.Ping request) => ""; }
                               public sealed record Unhandled : IRequest<int>;
                               public static class Outer<T> { public static partial class OnAny { private static int Handle(Received<T[]> received) => 1; } }
                               """
                           )
                          .Build()
                          .GenerateAsync(cancellationToken);

        var ids = Problems(result).Concat(result.AnalyzerResults[typeof(MessageTypeAnalyzer)].Diagnostics.Select(static d => d.Id)).Select(static p => p[..6]).ToArray();
        await Assert.That(ids).Contains("KRX012").And.Contains("KRX023").And.Contains("KRX001");
        await Assert.That(result.Results.Values.SelectMany(static r => r.SyntaxTrees).Where(static t => t.ToString().Contains("class On", StringComparison.Ordinal))).IsEmpty();
    }

    [Test]
    public async Task Intercepts_The_Send_Of_A_Received_Event(CancellationToken cancellationToken)
    {
        var result = await HostBuilder.WithFeature("InterceptorsNamespaces", InterceptedCalls.Namespace)
                                      .AddCompilationReferences(await CompileLibrariesAsync(cancellationToken))
                                      .AddSources(
                                           Usings
                                         + "public static class Caller { public static ValueTask<Missions.Outcome> Run(ISender sender) => sender.Send(new Received<Rockets.RocketLaunched, Missions.Outcome>(new(\"r\"))); }"
                                       )
                                      .Build()
                                      .GenerateAsync(cancellationToken);

        result.AssertCompilationWasSuccessful(DiagnosticSeverity.Warning);
        await Assert.That(TestSources.HostSource(result, HostEmitter.InterceptorsHintName)).Contains("global::Keryx.Received<global::Rockets.RocketLaunched, global::Missions.Outcome>");
    }

    private const string OwnLandedHandler = """
        namespace Sample;

        public static partial class OnLanded
        {
            private static int Handle(Received<Rockets.RocketLanded> received) => received.Event.Id.Length;
        }
        """;

    /// <summary>A library whose handler of <c>RocketLaunched</c> is internal, the accessibility the ADR recommends.</summary>
    private static string InternalLaunches(string name, int response) =>
        $"using Keryx; namespace {name}; internal static partial class OnLaunched {{ private static int Handle(Received<Rockets.RocketLaunched> received) => {response}; }}";

    /// <summary>The events and the handler library, compiled.</summary>
    private async Task<GeneratorTestResults[]> CompileLibrariesAsync(CancellationToken cancellationToken)
    {
        var events = await CompileLibraryAsync("Rockets", Events, cancellationToken, kind: LibraryKind.Plain);
        return [events, await CompileLibraryAsync("Missions", Library, cancellationToken, references: [events])];
    }

    private async Task<GeneratorTestResults> GenerateAsync(string host, GeneratorTestResults[] libraries, CancellationToken cancellationToken, bool ownLoadContext = false) =>
        await Analyzed(( ownLoadContext ? HostBuilder.WithAssemblyLoadContext(NewLoadContext()) : HostBuilder ).AddCompilationReferences(libraries))
             // An event type may name 'dynamic'.
             .AddReferences(typeof(System.Runtime.CompilerServices.DynamicAttribute).Assembly)
             .AddSources(Usings + host)
             .Build()
             .GenerateAsync(cancellationToken);

    /// <summary>The analyzers with a rule about a received event or its handler.</summary>
    private static GeneratorTestContextBuilder Analyzed(GeneratorTestContextBuilder builder) =>
        builder.WithAnalyzer<HandlerAnalyzer>().WithAnalyzer<MissingHandlerAnalyzer>().WithAnalyzer<BehaviorAnalyzer>().WithAnalyzer<ReceivedEventAnalyzer>();

    /// <summary>What the host generator and those analyzers report, without the list of the referenced global behaviors (KRX035).</summary>
    private static IEnumerable<string> Problems(GeneratorTestResults result) =>
        result.Results.Values.SelectMany(static r => r.Diagnostics)
              .Concat(
                   new[] { typeof(HandlerAnalyzer), typeof(MissingHandlerAnalyzer), typeof(BehaviorAnalyzer), typeof(ReceivedEventAnalyzer) }
                      .SelectMany(type => result.AnalyzerResults[type].Diagnostics)
               )
              .Where(static d => d.Id != "KRX035")
              .Select(static d => $"{d.Id}: {d.GetMessage(CultureInfo.InvariantCulture)}");
}
