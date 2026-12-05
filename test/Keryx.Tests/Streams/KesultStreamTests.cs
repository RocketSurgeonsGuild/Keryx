using System.Globalization;
using System.Reflection;
using Keryx.Analyzers.Diagnostics;
using Keryx.Tests.Hosts;
using Microsoft.Extensions.DependencyInjection;

namespace Keryx.Tests.Streams;

/// <summary>
///     Stream requests that respond with a <c>Kesult</c> (ADR 0001, Streaming): <c>Stream</c>, which throws for a failure, and
///     <c>TryStream</c>, which returns the result; which stream behaviors apply; exception mappings; and KRX044 to KRX046.
/// </summary>
[Timeout(ModuleInitializer.TestTimeout)]
public class KesultStreamTests : HostTest
{
    /// <summary>
    ///     A <c>Kesult</c> stream with eight failures: one mapped on its type, one mapped on the request over the type's own mapping, a type
    ///     the request maps, a mapped base with an unmapped and a mapped derived failure, a mapped value type, and an unmapped one. A sync
    ///     <c>Kesult</c> stream without mappings, a plain stream, and two requests that are not streams.
    /// </summary>
    private const string Messages = """
        public static class Log
        {
            public static readonly List<string> Entries = [];
            public static void Write(string entry) { lock (Entries) { Entries.Add(entry); } }
            public static string[] Take() { lock (Entries) { var entries = Entries.ToArray(); Entries.Clear(); return entries; } }
        }

        public sealed class MissingException(Missing missing) : Exception("missing " + missing.Id);
        public sealed class DefaultDeniedException(Denied denied) : Exception("default " + denied.Id);
        public sealed class ForbiddenException(Denied denied) : Exception("forbidden " + denied.Id);
        public sealed class ForeignException(Version version, string note = "n") : Exception("foreign " + version.Major + note);
        public sealed class FailureException(Failure failure) : Exception("failure " + failure);
        public sealed class SpecialException(Special special) : Exception("special " + special);
        public sealed class CodeException(int code) : Exception("code " + code);

        [StreamException(typeof(MissingException))] public sealed record Missing(int Id);
        [StreamException(typeof(DefaultDeniedException))] public sealed record Denied(int Id);
        [StreamException(typeof(FailureException))] public record Failure;
        public sealed record Plain : Failure;
        [StreamException(typeof(SpecialException))] public sealed record Special : Failure;
        public sealed record Unmapped;

        [StreamException<ForbiddenException>(typeof(Denied))]
        [StreamException<ForeignException>(typeof(Version))]
        [StreamException<CodeException>(typeof(int))]
        public sealed record Orders(int Case) : IRequest<Kesult<IAsyncEnumerable<int>, Missing, Denied, Version, Failure, Plain, Special, int, Unmapped>>;

        public static partial class OrdersHandler
        {
            private static async ValueTask<Kesult<IAsyncEnumerable<int>, Missing, Denied, Version, Failure, Plain, Special, int, Unmapped>> Handle(Orders request)
            {
                Log.Write("handler");
                await Task.Yield();
                return request.Case switch
                {
                    0 => new(new Missing(1)),
                    1 => new(new Denied(2)),
                    2 => new(new Version(3, 0)),
                    3 => new(new Failure()),
                    4 => new(new Plain()),
                    5 => new(new Special()),
                    6 => new(42),
                    7 => new(new Unmapped()),
                    _ => new(Items()),
                };
            }

            private static async IAsyncEnumerable<int> Items() { await Task.Yield(); yield return 1; yield return 2; }
        }

        public sealed record Quick(bool Found) : IRequest<Kesult<IAsyncEnumerable<int>, Unmapped>>;
        public static partial class QuickHandler
        {
            private static Kesult<IAsyncEnumerable<int>, Unmapped> Handle(Quick request) => request.Found ? new(Items()) : new(new Unmapped());

            private static async IAsyncEnumerable<int> Items() { await Task.Yield(); yield return 3; }
        }

        public sealed record Simple(int Id) : IRequest<IAsyncEnumerable<int>>;
        public static partial class SimpleHandler
        {
            private static async IAsyncEnumerable<int> Handle(Simple request) { await Task.Yield(); yield return request.Id; }
        }

        public sealed class Feed : IAsyncEnumerable<int>
        {
            public IAsyncEnumerator<int> GetAsyncEnumerator(CancellationToken cancellationToken = default) => throw new NotSupportedException();
        }

        public sealed record Custom : IRequest<Feed>;
        public static partial class CustomHandler { private static Feed Handle(Custom request) => new(); }

        public sealed record Count : IRequest<Kesult<int, Missing>>;
        public static partial class CountHandler { private static Kesult<int, Missing> Handle(Count request) => 4; }

        """;

    /// <summary>A stream behavior for every stream request, one for plain streams only, and the calls the tests make.</summary>
    private const string HostParts = """
        [StreamBehavior]
        [GlobalBehavior]
        [BehaviorOrder(Phase.Default, Order = 1)]
        public static class Every
        {
            public static async IAsyncEnumerable<TItem> Handle<TRequest, TResponse, TItem, TNext>(TRequest request, TNext next, [System.Runtime.CompilerServices.EnumeratorCancellation] CancellationToken cancellationToken)
                where TRequest : IRequest<TResponse>
                where TNext : struct, IStreamNext<TItem>
            {
                Log.Write("Every " + typeof(TResponse).Name.Split('`')[0]);
                await foreach (var item in next.InvokeAsync(cancellationToken))
                {
                    Log.Write("item " + item);
                    yield return item;
                }
            }
        }

        [StreamBehavior]
        [GlobalBehavior]
        [BehaviorOrder(Phase.Default, Order = 2)]
        public static class PlainOnly
        {
            public static IAsyncEnumerable<TItem> Handle<TRequest, TItem, TNext>(TRequest request, TNext next, CancellationToken cancellationToken)
                where TRequest : IRequest<IAsyncEnumerable<TItem>>
                where TNext : struct, IStreamNext<TItem>
            {
                Log.Write("PlainOnly");
                return next.InvokeAsync(cancellationToken);
            }
        }

        """;

    private const string Calls = """
        internal static class Calls
        {
            public static IAsyncEnumerable<int> Orders(ISender sender, int @case) => sender.Stream(new Orders(@case));
            public static IAsyncEnumerable<int> Typed(KeryxMediator mediator, int @case) => mediator.Stream(new Orders(@case));
            public static IAsyncEnumerable<int> Quick(IMediator mediator, int found) => mediator.Stream(new Quick(found != 0));
            public static IAsyncEnumerable<int> Simple(ISender sender, int id) => sender.Stream(new Simple(id));

            public static async Task<string> TryOrders(ISender sender, int @case)
            {
                var result = await sender.TryStream(new Orders(@case));
                return result.TryGetValue(out IAsyncEnumerable<int>? items) ? await Join(items) : "failure " + result.Value!.GetType().Name;
            }

            public static async Task<string> TryTyped(KeryxMediator mediator, int @case)
            {
                var result = await mediator.TryStream(new Orders(@case));
                return result.TryGetValue(out IAsyncEnumerable<int>? items) ? await Join(items) : "failure " + result.Value!.GetType().Name;
            }

            public static async Task<string> TryQuick(ISender sender, int found)
            {
                var result = await sender.TryStream(new Quick(found != 0));
                return result.TryGetValue(out IAsyncEnumerable<int>? items) ? await Join(items) : "failure " + result.Value!.GetType().Name;
            }

            private static async Task<string> Join(IAsyncEnumerable<int> items)
            {
                var list = new List<string>();
                await foreach (var item in items) { list.Add(item.ToString(System.Globalization.CultureInfo.InvariantCulture)); }
                return string.Join(",", list);
            }
        }

        """;

    [Test]
    [Arguments("Orders", 8, "1,2", "Every Kesult|handler|item 1|item 2")]
    [Arguments("Typed", 8, "1,2", "Every Kesult|handler|item 1|item 2")]
    [Arguments("Quick", 1, "3", "Every Kesult|item 3")]
    [Arguments("Simple", 5, "5", "Every IAsyncEnumerable|PlainOnly|item 5")]
    public async Task Stream_Yields_The_Items_Through_The_Behaviors_That_Fit(string call, int argument, string items, string log, CancellationToken cancellationToken)
    {
        var host = await CompileAsync(cancellationToken);
        await using var provider = BuildProvider(host);
        await using var scope = provider.CreateAsyncScope();

        var received = new List<string>();
        await foreach (var item in Stream(host, scope, call, argument).WithCancellation(cancellationToken))
        {
            received.Add(item.ToString(CultureInfo.InvariantCulture));
        }

        await Assert.That(string.Join(",", received)).IsEqualTo(items);
        await Assert.That(Log(host)).IsEqualTo(log);
    }

    [Test]
    [Arguments(0, "MissingException", "missing 1")]
    [Arguments(1, "ForbiddenException", "forbidden 2")]
    [Arguments(2, "ForeignException", "foreign 3n")]
    [Arguments(3, "FailureException", "failure")]
    [Arguments(4, "KeryxStreamUnavailableException", "Plain")]
    [Arguments(5, "SpecialException", "special")]
    [Arguments(6, "CodeException", "code 42")]
    [Arguments(7, "KeryxStreamUnavailableException", "Unmapped")]
    public async Task Stream_Throws_For_A_Failure_The_Exception_It_Maps_To(int @case, string exception, string message, CancellationToken cancellationToken)
    {
        var host = await CompileAsync(cancellationToken);
        await using var provider = BuildProvider(host);
        await using var scope = provider.CreateAsyncScope();

        // Calling Stream neither runs the handler nor throws: the failure is only known once the handler has been awaited.
        var stream = Stream(host, scope, "Orders", @case);
        Exception? thrown = null;
        try
        {
            await foreach (var _ in stream.WithCancellation(cancellationToken))
            {
            }
        }
        catch (Exception caught)
        {
            thrown = caught;
        }

        await Assert.That(thrown!.GetType().Name).IsEqualTo(exception);
        await Assert.That(thrown.Message).Contains(message);
    }

    [Test]
    [Arguments("TryOrders", 8, "1,2", "Every Kesult|handler|item 1|item 2")]
    [Arguments("TryTyped", 8, "1,2", "Every Kesult|handler|item 1|item 2")]
    [Arguments("TryOrders", 0, "failure Missing", "handler")]
    [Arguments("TryTyped", 7, "failure Unmapped", "handler")]
    [Arguments("TryQuick", 1, "3", "Every Kesult|item 3")]
    [Arguments("TryQuick", 0, "failure Unmapped", "")]
    public async Task TryStream_Returns_The_Result_And_Runs_Behaviors_Only_For_A_Success(
        string call,
        int argument,
        string result,
        string log,
        CancellationToken cancellationToken
    )
    {
        var host = await CompileAsync(cancellationToken);
        await using var provider = BuildProvider(host);
        await using var scope = provider.CreateAsyncScope();

        var received = await Call<Task<string>>(host, "Sample.Calls", call, scope.ServiceProvider.GetRequiredService<IMediator>(), argument);

        await Assert.That(received).IsEqualTo(result);
        await Assert.That(Log(host)).IsEqualTo(log);
    }

    [Test]
    [Arguments("public")]
    [Arguments("internal")]
    public async Task A_Host_Without_Behaviors_Streams_From_A_Referenced_Handler(string accessibility, CancellationToken cancellationToken)
    {
        var library = await CompileLibraryAsync(
            "Feeds",
            TestSources.Usings + "namespace Feeds {\n" + Messages.Replace("public static partial class", accessibility + " static partial class", StringComparison.Ordinal) + "}\n",
            cancellationToken
        );
        var result = await HostBuilder.AddCompilationReferences(library)
                                      .AddSources(TestSources.Usings + "using Feeds;\nnamespace Sample {\n" + Calls + "}\n")
                                      .Build()
                                      .GenerateAsync(cancellationToken);
        result.AssertCompilationWasSuccessful();
        await using var provider = BuildProvider(result.Assembly!);
        await using var scope = provider.CreateAsyncScope();
        var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();

        var received = new List<int>();
        await foreach (var item in Stream(result.Assembly!, scope, "Orders", 8).WithCancellation(cancellationToken))
        {
            received.Add(item);
        }

        await Assert.That(received.Count).IsEqualTo(2);
        await Assert.That(await Call<Task<string>>(result.Assembly!, "Sample.Calls", "TryOrders", mediator, 8)).IsEqualTo("1,2");
        await Assert.That(await Call<Task<string>>(result.Assembly!, "Sample.Calls", "TryOrders", mediator, 1)).IsEqualTo("failure Denied");
    }

    [Test]
    [Arguments("sender.Send(new Orders(1))", true)]
    [Arguments("sender.Send(new Simple(1))", true)]
    [Arguments("sender.Send(new Custom())", false)]
    [Arguments("sender.Send(new Count())", false)]
    public async Task KRX044_Reports_A_Stream_Request_Sent_With_Send(string call, bool reported, CancellationToken cancellationToken)
    {
        var result = await Builder.WithAnalyzer<StreamSendAnalyzer>()
                                  .AddSources(
                                       TestSources.Usings
                                     + "namespace Sample {\n"
                                     + Messages
                                     + "public static class Caller { public static void Call(ISender sender) { _ = " + call + "; } }\n}\n"
                                   )
                                  .Build()
                                  .GenerateAsync(cancellationToken);

        var diagnostics = result.AnalyzerResults[typeof(StreamSendAnalyzer)].Diagnostics;
        await Assert.That(diagnostics.Select(static d => d.Id)).IsEquivalentTo(reported ? ["KRX044"] : Array.Empty<string>());
    }

    [Test]
    public async Task KRX002_Reports_A_Kesult_Handler_That_Does_Not_Return_The_Response(CancellationToken cancellationToken)
    {
        var result = await Builder.WithAnalyzer<HandlerAnalyzer>()
                                  .AddSources(
                                       TestSources.Usings
                                     + """
                                       public sealed record Query : IRequest<Kesult<IAsyncEnumerable<int>, string>>;
                                       public static partial class H { private static IAsyncEnumerable<int> Handle(Query request) => null!; }
                                       """
                                   )
                                  .Build()
                                  .GenerateAsync(cancellationToken);

        var diagnostic = result.AnalyzerResults[typeof(HandlerAnalyzer)].Diagnostics.Single();
        await Assert.That(diagnostic.Id).IsEqualTo("KRX002");
        await Assert.That(diagnostic.GetMessage(CultureInfo.InvariantCulture)).Contains("returns ValueTask<Kesult<");
    }

    [Test]
    [Arguments("[StreamException(typeof(NoValue))] public sealed record Bad;", "KRX045")]
    [Arguments("[StreamException(typeof(string))] public sealed record Bad;", "KRX045")]
    [Arguments("[StreamException<NoValue>(typeof(Gone))] public sealed record Q : IRequest<Kesult<IAsyncEnumerable<int>, Gone>>;", "KRX045")]
    [Arguments(
        "[StreamException<Good>(typeof(Gone))] [StreamException<Good>(typeof(Gone))] public sealed record Q : IRequest<Kesult<IAsyncEnumerable<int>, Gone>>;",
        "KRX045"
    )]
    [Arguments("[StreamException<Good>(typeof(string))] public sealed record Q : IRequest<Kesult<IAsyncEnumerable<int>, Gone>>;", "KRX046")]
    [Arguments("[StreamException<Good>(typeof(Gone))] public sealed record Q : IRequest<Kesult<int, Gone>>;", "KRX046")]
    public async Task A_Mapping_That_Cannot_Work_Is_Reported(string declaration, string id, CancellationToken cancellationToken)
    {
        var result = await Builder.WithAnalyzer<StreamExceptionAnalyzer>()
                                  .AddSources(
                                       TestSources.Usings
                                     + "namespace Sample {\npublic sealed record Gone;\npublic sealed class NoValue : Exception;\npublic sealed class Good(object value) : Exception(value.ToString());\n"
                                     + declaration
                                     + "\n}\n"
                                   )
                                  .Build()
                                  .GenerateAsync(cancellationToken);

        await Assert.That(result.AnalyzerResults[typeof(StreamExceptionAnalyzer)].Diagnostics.Select(static d => d.Id)).IsEquivalentTo([id]);
    }

    private async Task<Assembly> CompileAsync(CancellationToken cancellationToken)
    {
        var result = await HostBuilder.WithAnalyzer<StreamExceptionAnalyzer>()
                                      .AddSources(TestSources.Usings + "namespace Sample {\n" + Messages + HostParts + Calls + "}\n")
                                      .Build()
                                      .GenerateAsync(cancellationToken);
        result.AssertCompilationWasSuccessful();
        await Assert.That(result.AnalyzerResults[typeof(StreamExceptionAnalyzer)].Diagnostics).IsEmpty();
        return result.Assembly!;
    }

    /// <summary>What ran, ordered, since the behaviors and the handler of a lazy stream interleave.</summary>
    private static string Log(Assembly host) => string.Join("|", Call<string[]>(host, "Sample.Log", "Take").Order(StringComparer.Ordinal));

    private static IAsyncEnumerable<int> Stream(Assembly host, AsyncServiceScope scope, string call, int argument) =>
        Call<IAsyncEnumerable<int>>(host, "Sample.Calls", call, scope.ServiceProvider.GetRequiredService<IMediator>(), argument);
}
