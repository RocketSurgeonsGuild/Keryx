using Keryx.Analyzers;
using Keryx.Analyzers.Diagnostics;
using Keryx.Analyzers.Hosts;
using Microsoft.CodeAnalysis;

namespace Keryx.Tests.Diagnostics;

/// <summary>
///     The rules of instance handler classes (owner decisions 72 to 80; ADR 0001, Instance handler classes): the candidates beside a request
///     and the targeted KRX003 instead of KRX001 (OQ-101), KRX002 for an instance method, KRX026, KRX007 on the constructor Keryx calls,
///     <c>required</c> members (OQ-102), positional records and abstract classes, KRX013, KRX016 and KRX018 on constructor parameters,
///     KRX015 on inherited members, base classes, KRX025 lifted for instance handler classes (owner decision 79), and KRX027 on their
///     mutable state (owner decision 77; OQ-104). Each rule with a positive and a negative case.
/// </summary>
[Timeout(ModuleInitializer.TestTimeout)]
public class InstanceHandlerAnalyzerTests : AnalyzerTest
{
    private const string Services = """
        public interface IOrders { }
        public interface IClock { }
        internal interface IHidden { }

        """;

    [Test]
    [Arguments(
        "public static partial class Ship { public sealed record Command : IRequest; public sealed partial class Handler(IOrders orders, [FromKeyedServices(\"utc\")] IClock clock) { private ValueTask Handle(Command request, CancellationToken cancellationToken) => default; } }"
    )]
    [Arguments(
        "public static partial class Ship { public sealed record Command : IRequest; public sealed partial class Handler { private readonly IOrders _orders; public Handler(IOrders orders) : this(orders, 1) { } private Handler(IOrders orders, int retries) => _orders = orders; private ValueTask Handle(Command request) { _ = _orders; return default; } } }"
    )]
    [Arguments("public static partial class Ship { public sealed record Command : IRequest; public sealed partial class Handler { private void Handle(Command request) { } } }")]
    [Arguments(
        "public static partial class Ship { public sealed record Command : IRequest<int>; public sealed partial record Handler { public Handler(IOrders orders) { } private int Handle(Command request) => 1; } }"
    )]
    [Arguments("public partial class Ship { public sealed record Command : IRequest<int>; private int Handle(Command request) => 1; }")]
    [Arguments("public sealed record Ping : IRequest<int>; public partial class PingHandler(IOrders orders) { private Task<int> HandleAsync(Ping request) => Task.FromResult(1); }")]
    [Arguments(
        "public sealed record Items : IRequest<IAsyncEnumerable<int>>; public partial class ItemsHandler(IOrders orders) { private async IAsyncEnumerable<int> Handle(Items request, [System.Runtime.CompilerServices.EnumeratorCancellation] CancellationToken ct) { await Task.Yield(); yield return 1; } }"
    )]
    [Arguments("public sealed record Placed : INotification; public partial class OnPlaced(IOrders orders, int retries = 3) { [HandlerOrder(1)] private Task Handle(Placed notification) => Task.CompletedTask; }")]
    [Arguments(
        "public abstract class HandlerBase(IClock clock) { protected IClock Clock { get; } = clock; } public sealed record Ping : IRequest<int>; public partial class PingHandler(IOrders orders, IClock clock) : HandlerBase(clock) { private int Handle(Ping request) => 1; }"
    )]
    public async Task A_Valid_Instance_Handler_Reports_Nothing(string source, CancellationToken cancellationToken)
    {
        var result = await Builder.WithAnalyzer<HandlerAnalyzer>()
                                  .WithAnalyzer<MissingHandlerAnalyzer>()
                                  .AddSources(Usings + Services + source)
                                  .Build()
                                  .GenerateAsync(cancellationToken);

        // Unread primary-constructor parameters (CS9113) are the test sources' business; Keryx reports nothing and everything compiles.
        await Assert.That(result.FinalDiagnostics.Where(static d => d.Id.StartsWith("KRX", StringComparison.Ordinal) || d.Severity == DiagnosticSeverity.Error).Select(static d => d.ToString())).IsEmpty();
    }

    [Test]
    public async Task An_Internal_Constructor_Is_Allowed_In_A_Host_Only(CancellationToken cancellationToken)
    {
        const string source = "public sealed record Ping : IRequest<int>; public partial class PingHandler { internal PingHandler(IOrders orders) { } private int Handle(Ping request) => 1; }";
        var library = await AnalyzeAsync<HandlerAnalyzer>(Services + source, cancellationToken, projectName: "Library");
        var host = await AnalyzeAsync<HandlerAnalyzer>(Services + source, cancellationToken, projectName: "Host", host: true);

        await Assert.That(Messages(library, "KRX007"))
                    .IsEquivalentTo(["'PingHandler' is an instance handler class whose constructor is not public; a host that references this assembly calls it, and this assembly is not a host"]);
        await Assert.That(Ids(host)).IsEmpty();
    }

    [Test]
    public async Task KRX026_An_Instance_Handler_That_Injects_A_Service(CancellationToken cancellationToken)
    {
        var diagnostics = await AnalyzeAsync<HandlerAnalyzer>(
            Services + "public static partial class Ship { public sealed record Command : IRequest; public sealed partial class Handler { private ValueTask Handle(Command request, IClock clock, CancellationToken ct) => default; } }",
            cancellationToken
        );

        await Assert.That(Ids(diagnostics)).IsEquivalentTo(["KRX026"]);
        await Assert.That(Messages(diagnostics, "KRX026"))
                    .IsEquivalentTo(
                         [
                             "Handler 'Ship.Handler.Handle(Ship.Command, IClock, CancellationToken)' is an instance method and injects 'clock'; an instance handler takes its services through its class's constructor",
                         ]
                     );
        await Assert.That(diagnostics[0].Properties[Descriptors.ParameterNameProperty]).IsEqualTo("clock");
        await Assert.That(diagnostics[0].Descriptor.HelpLinkUri).IsEqualTo(Descriptors.HelpLinkBase + "krx026");
        // Reported on the parameter.
        await Assert.That(diagnostics[0].Location.SourceTree!.ToString().Substring(diagnostics[0].Location.SourceSpan.Start, diagnostics[0].Location.SourceSpan.Length)).IsEqualTo("clock");
    }

    [Test]
    public async Task KRX026_Is_Not_Reported_For_A_Static_Handler_Or_A_Token(CancellationToken cancellationToken)
    {
        var diagnostics = await AnalyzeAsync<HandlerAnalyzer>(
            Services
          + """
            public static partial class Ship { public sealed record Command : IRequest; private static ValueTask Handle(Command request, IClock clock, CancellationToken ct) => default; }
            public static partial class Dock { public sealed record Command : IRequest; public sealed partial class Handler { private ValueTask Handle(CancellationToken ct, Command request) => default; } }
            """,
            cancellationToken
        );

        await Assert.That(Ids(diagnostics)).IsEmpty();
    }

    [Test]
    [Arguments("values", "Span<int> values", false)]
    [Arguments("pointer", "int* pointer", true)]
    public async Task KRX026_Only_For_A_Ref_Struct_Or_Pointer_Parameter(string name, string parameter, bool @unsafe, CancellationToken cancellationToken)
    {
        // OQ-108's interim: KRX013's "stored in a field" reason is about a static handler's injected parameters, so a ref struct or
        // pointer parameter of an instance Handle gets KRX026 only (moving it to the constructor brings KRX013 there).
        var result = await Builder.WithAllowUnsafe(@unsafe)
                                  .WithAnalyzer<HandlerAnalyzer>()
                                  .AddSources(Usings + $"public sealed record Ping : IRequest<int>; public partial class H {{ private {( @unsafe ? "unsafe " : "" )}int Handle(Ping request, {parameter}) => 1; }}")
                                  .Build()
                                  .GenerateAsync(cancellationToken);
        var diagnostics = result.AnalyzerResults[typeof(HandlerAnalyzer)].Diagnostics;

        await Assert.That(Ids(diagnostics)).IsEquivalentTo(["KRX026"]);
        await Assert.That(Messages(diagnostics, "KRX026").Single()).Contains($"injects '{name}'");
    }

    [Test]
    [Arguments("public Handler(IOrders orders) { } public Handler(IOrders orders, IClock clock) { }", "is an instance handler class with 2 non-private constructors ('Ship.Handler.Handler(IOrders)', 'Ship.Handler.Handler(IOrders, IClock)'); a host calls exactly one, so keep one and make the others private", 2)]
    [Arguments("internal Handler(IOrders orders) { } public Handler() { }", "is an instance handler class with 2 non-private constructors ('Ship.Handler.Handler(IOrders)', 'Ship.Handler.Handler()'); a host calls exactly one, so keep one and make the others private", 2)]
    [Arguments("protected Handler(IOrders orders) { }", "is an instance handler class whose constructor is protected; a host calls it, so make it public (or internal, in a host)", 1)]
    [Arguments("private protected Handler(IOrders orders) { }", "is an instance handler class whose constructor is protected; a host calls it, so make it public (or internal, in a host)", 1)]
    [Arguments("private Handler(IOrders orders) { }", "is an instance handler class, but it has no non-private constructor for a host to call; declare one (or none, for the implicit parameterless one)", 1)]
    public async Task KRX007_The_Constructor_Keryx_Calls(string constructors, string reason, int count, CancellationToken cancellationToken)
    {
        var diagnostics = await AnalyzeAsync<HandlerAnalyzer>(
            Services + $"public static partial class Ship {{ public sealed record Command : IRequest; public partial class Handler {{ {constructors} private ValueTask Handle(Command request) => default; }} }}",
            cancellationToken,
            host: true
        );

        await Assert.That(Ids(diagnostics)).IsEquivalentTo(Enumerable.Repeat("KRX007", count).ToArray());
        await Assert.That(Messages(diagnostics, "KRX007").Distinct()).IsEquivalentTo([$"'Ship.Handler' {reason}"]);
    }

    [Test]
    [Arguments("internal Handler(IOrders orders) { }")]
    [Arguments("protected internal Handler(IOrders orders) { }")]
    [Arguments("public Handler(IOrders orders) { } private Handler() { }")]
    public async Task KRX007_Not_Reported_For_A_Constructor_A_Host_Can_Call(string constructors, CancellationToken cancellationToken)
    {
        var diagnostics = await AnalyzeAsync<HandlerAnalyzer>(
            Services + $"public static partial class Ship {{ public sealed record Command : IRequest; public partial class Handler {{ {constructors} private ValueTask Handle(Command request) => default; }} }}",
            cancellationToken,
            host: true
        );

        await Assert.That(Ids(diagnostics)).IsEmpty();
    }

    [Test]
    [Arguments("public abstract partial class H { private int Handle(Ping request) => 1; }", "'H' is an instance handler class, so a host constructs it, but it is abstract")]
    [Arguments(
        "public partial class H { public required int Count { get; init; } private int Handle(Ping request) => 1; }",
        "'H' is an instance handler class, so a host constructs it, but it has required members ('Count') that the host's 'new' does not set"
    )]
    [Arguments(
        "public abstract class Base { public required int Count; } public partial class H : Base { private int Handle(Ping request) => 1; }",
        "'H' is an instance handler class, so a host constructs it, but it has required members ('Count') that the host's 'new' does not set"
    )]
    [Arguments(
        "public partial class H { [System.Diagnostics.CodeAnalysis.SetsRequiredMembers] public H() { Count = 1; } public required int Count { get; init; } private int Handle(Ping request) => 1; }",
        "'H' is an instance handler class, so a host constructs it, but it has required members ('Count') that the host's 'new' does not set"
    )]
    [Arguments(
        "public sealed partial record H(IOrders Orders) { private int Handle(Ping request) => 1; }",
        "'H' is a positional record class; its parameters would become public properties and take part in equality, so take the services through an ordinary constructor, or make it a class with a primary constructor"
    )]
    public async Task KRX007_A_Class_A_Host_Cannot_Construct(string source, string message, CancellationToken cancellationToken)
    {
        var diagnostics = await AnalyzeAsync<HandlerAnalyzer>(Services + "public sealed record Ping : IRequest<int>;\n" + source, cancellationToken);

        // A required field is also mutable state (KRX027, a warning), since it cannot be readonly.
        await Assert.That(Ids(diagnostics).Where(static id => id != "KRX027")).IsEquivalentTo(["KRX007"]);
        await Assert.That(Messages(diagnostics, "KRX007")).IsEquivalentTo([message]);
    }

    [Test]
    public async Task KRX007_Required_Members_Inherited_From_A_Referenced_Base(CancellationToken cancellationToken)
    {
        // OQ-102: a required member a base class from another assembly declares is KRX007 too, since the host's new H(...) cannot set it.
        var bases = await CompileLibraryAsync("Bases", "namespace Bases; public abstract class Base { public required int Count { get; init; } }", cancellationToken, kind: LibraryKind.Plain);
        var result = await Builder.AddCompilationReferences(bases)
                                  .WithAnalyzer<HandlerAnalyzer>()
                                  .AddSources(Usings + "public sealed record Ping : IRequest<int>; public partial class H : Bases.Base { private int Handle(Ping request) => 1; }")
                                  .Build()
                                  .GenerateAsync(cancellationToken);

        await Assert.That(Messages(result.AnalyzerResults[typeof(HandlerAnalyzer)].Diagnostics, "KRX007"))
                    .IsEquivalentTo(["'H' is an instance handler class, so a host constructs it, but it has required members ('Count') that the host's 'new' does not set"]);
    }

    [Test]
    [Arguments("ref IOrders orders", "Handler parameter 'orders' is 'ref'; the host passes constructor parameters by value")]
    [Arguments("in int retries", "Handler parameter 'retries' is 'in'; the host passes constructor parameters by value")]
    [Arguments("params IOrders[] orders", "Handler parameter 'orders' is 'params'; the host passes constructor parameters one by one")]
    [Arguments("CancellationToken token", "Handler parameter 'token' is a CancellationToken; the token is per call, so take it in Handle")]
    public async Task KRX013_A_Constructor_Parameter_The_Host_Cannot_Pass(string parameter, string message, CancellationToken cancellationToken)
    {
        var diagnostics = await AnalyzeAsync<HandlerAnalyzer>(
            Services + $"public sealed record Ping : IRequest<int>; public partial class H({parameter}) {{ private int Handle(Ping request) => 1; }}",
            cancellationToken
        );

        await Assert.That(Ids(diagnostics)).IsEquivalentTo(["KRX013"]);
        await Assert.That(Messages(diagnostics, "KRX013")).IsEquivalentTo([message]);
    }

    [Test]
    public async Task KRX013_A_Ref_Struct_Constructor_Parameter(CancellationToken cancellationToken)
    {
        var diagnostics = await AnalyzeAsync<HandlerAnalyzer>(
            "public sealed record Ping : IRequest<int>; public partial class H { public H(Span<int> values) { } private int Handle(Ping request) => 1; }",
            cancellationToken
        );

        await Assert.That(Messages(diagnostics, "KRX013"))
                    .IsEquivalentTo(["Handler parameter 'values' is a ref struct; a constructor parameter is a service the pipeline context resolves and holds"]);
    }

    [Test]
    public async Task KRX016_Constructor_Parameter_Types(CancellationToken cancellationToken)
    {
        const string source = "public sealed record Ping : IRequest<int>; public partial class H(IHidden hidden) { private int Handle(Ping request) => 1; }";
        var library = await AnalyzeAsync<HandlerAnalyzer>(Services + source, cancellationToken, projectName: "Library");
        var host = await AnalyzeAsync<HandlerAnalyzer>(Services + source, cancellationToken, projectName: "Host", host: true);
        var restricted = await AnalyzeAsync<HandlerAnalyzer>(
            "public sealed record Ping : IRequest<int>; public static partial class Outer { private interface IPrivate { } public partial class H(IPrivate value) { private int Handle(Ping request) => 1; } }",
            cancellationToken,
            projectName: "Restricted",
            host: true
        );

        await Assert.That(Messages(library, "KRX016"))
                    .IsEquivalentTo(
                         [
                             "'IHidden' must be public, because the instance handler class's constructor takes it through parameter 'hidden', a host that references this assembly calls that constructor, and this assembly is not a host",
                         ]
                     );
        await Assert.That(Ids(host)).IsEmpty();
        await Assert.That(Messages(restricted, "KRX016"))
                    .IsEquivalentTo(
                         [
                             "'Outer.IPrivate' must be at least internal, because the instance handler class's constructor takes it through parameter 'value' and the host's generated pipeline context, outside the class, passes it",
                         ]
                     );
    }

    [Test]
    [Arguments("[FromKeyedServices] IOrders orders", "Parameter 'orders' uses [FromKeyedServices] without a key; give the key as a compile-time constant")]
    [Arguments("[FromKeyedServices(new[] { 1 })] IOrders orders", "Parameter 'orders' uses a [FromKeyedServices] key that is not a compile-time constant")]
    public async Task KRX018_Constructor_Parameter_Keys(string parameter, string message, CancellationToken cancellationToken)
    {
        var diagnostics = await AnalyzeAsync<HandlerAnalyzer>(
            Services + $"public sealed record Ping : IRequest<int>; public partial class H({parameter}) {{ private int Handle(Ping request) => 1; }}",
            cancellationToken
        );

        await Assert.That(Messages(diagnostics, "KRX018")).IsEquivalentTo([message]);
    }

    [Test]
    [Arguments("public class Base { public void InvokeAsync() { } }", "inherits 'InvokeAsync' from 'Base', a name Keryx generates in handler classes")]
    [Arguments("public class Base { protected int __keryx_count; }", "inherits '__keryx_count' from 'Base', a name Keryx generates in handler classes")]
    [Arguments("public class Root { internal int InvokeAsync; } public class Base : Root { }", "inherits 'InvokeAsync' from 'Root', a name Keryx generates in handler classes")]
    [Arguments(
        "public sealed record Rang : INotification; public partial class Base { private ValueTask Handle(Rang notification) => default; }",
        "inherits 'InvokeAsync' from 'Base', a name Keryx generates in handler classes"
    )]
    public async Task KRX015_A_Reserved_Name_Inherited_From_A_Base_Class(string declaration, string reason, CancellationToken cancellationToken)
    {
        // Owner decision 80: the generated InvokeAsync would hide the inherited member (CS0108); a base handler class gets one generated.
        var diagnostics = await AnalyzeAsync<HandlerAnalyzer>(
            "public sealed record Ping : IRequest<int>; " + declaration + " public partial class H : Base { private int Handle(Ping request) => 1; }",
            cancellationToken
        );

        await Assert.That(Messages(diagnostics, "KRX015")).IsEquivalentTo([$"'H' {reason}"]);
    }

    [Test]
    public async Task KRX015_Not_Reported_For_A_Private_Inherited_Member(CancellationToken cancellationToken)
    {
        var diagnostics = await AnalyzeAsync<HandlerAnalyzer>(
            "public sealed record Ping : IRequest<int>; public class Base { private readonly int InvokeAsync = 1; private readonly int __keryx_count = 2; public int Sum() => InvokeAsync + __keryx_count; } public partial class H : Base { private int Handle(Ping request) => 1; }",
            cancellationToken
        );

        await Assert.That(Ids(diagnostics)).IsEmpty();
    }

    [Test]
    public async Task KRX015_A_Reserved_Name_Inherited_From_A_Referenced_Base(CancellationToken cancellationToken)
    {
        var bases = await CompileLibraryAsync("Bases", "namespace Bases; public abstract class Base { public int InvokeAsync() => 1; }", cancellationToken, kind: LibraryKind.Plain);
        var result = await Builder.AddCompilationReferences(bases)
                                  .WithAnalyzer<HandlerAnalyzer>()
                                  .AddSources(Usings + "public sealed record Ping : IRequest<int>; public partial class H : Bases.Base { private int Handle(Ping request) => 1; }")
                                  .Build()
                                  .GenerateAsync(cancellationToken);

        await Assert.That(Messages(result.AnalyzerResults[typeof(HandlerAnalyzer)].Diagnostics, "KRX015"))
                    .IsEquivalentTo(["'H' inherits 'InvokeAsync' from 'Base', a name Keryx generates in handler classes"]);
        // The generator skips it, so nothing generated hides the inherited member.
        await Assert.That(result.Results[typeof(HandlerGenerator)].SyntaxTrees.Select(static t => Path.GetFileName(t.FilePath))).DoesNotContain(static name => name.StartsWith("H.", StringComparison.Ordinal));
    }

    [Test]
    [Arguments(false)]
    [Arguments(true)]
    public async Task A_Base_Class_Is_Allowed_For_An_Instance_Handler_Only(bool instance, CancellationToken cancellationToken)
    {
        // Owner decision 80 for instance handler classes; a static handler's class keeps decision 57's object-only rule (KRX007).
        var handle = instance ? "private int Handle(Ping request) => 1;" : "private static int Handle(Ping request) => 1;";
        var diagnostics = await AnalyzeAsync<HandlerAnalyzer>(
            $"public sealed record Ping : IRequest<int>; public abstract class Base {{ protected Base(int seed) {{ }} }} public partial class H() : Base(1) {{ {handle} }}",
            cancellationToken
        );

        await Assert.That(Ids(diagnostics)).IsEquivalentTo(instance ? [] : (string[])["KRX007", "KRX007"]);
    }

    [Test]
    [Arguments(false, "public sealed partial class H : IDisposable { public void Dispose() { } private int Handle(Ping request) => 1; }")]
    [Arguments(false, "public sealed partial class H : IAsyncDisposable { public ValueTask DisposeAsync() => default; private int Handle(Ping request) => 1; }")]
    [Arguments(
        false,
        "public sealed partial class H(IOrders orders) : IDisposable, IAsyncDisposable { public void Dispose() { } public ValueTask DisposeAsync() => default; private int Handle(Ping request) => orders is null ? 0 : 1; }"
    )]
    [Arguments(false, "public abstract class Resource : IDisposable { public void Dispose() { } } public sealed partial class H : Resource { private int Handle(Ping request) => 1; }")]
    [Arguments(true, "public sealed partial class H : IDisposable { public void Dispose() { } private int Handle(Ping request) => 1; }")]
    [Arguments(true, "public sealed partial class H : IAsyncDisposable { public ValueTask DisposeAsync() => default; private int Handle(Ping request) => 1; }")]
    [Arguments(
        true,
        "public sealed partial class H(IOrders orders) : IDisposable, IAsyncDisposable { public void Dispose() { } public ValueTask DisposeAsync() => default; private int Handle(Ping request) => orders is null ? 0 : 1; }"
    )]
    [Arguments(true, "public abstract class Resource : IDisposable { public void Dispose() { } } public sealed partial class H : Resource { private int Handle(Ping request) => 1; }")]
    [Arguments(true, "public sealed partial class H : IDisposable { internal H(IOrders orders) { } public void Dispose() { } private int Handle(Ping request) => 1; }")]
    public async Task KRX025_Is_Not_Reported_For_A_Disposable_Instance_Handler_Class(bool host, string source, CancellationToken cancellationToken)
    {
        // Owner decision 79 (closes OQ-106): an instance handler class may implement IDisposable or IAsyncDisposable, directly or through a
        // base class, in a library and in a host (the last case with an internal constructor, which only a host allows); a host disposes each
        // instance it builds with the scope. The handler generator generates it, and a host composes it and compiles.
        var result = await ( host ? Builder.WithGenerator<HostGenerator>().WithKeryxHost() : Builder )
                          .WithAnalyzer<HandlerAnalyzer>()
                          .AddSources(Usings + Services + "public sealed record Ping : IRequest<int>; " + source)
                          .Build()
                          .GenerateAsync(cancellationToken);

        await Assert.That(Ids(result.AnalyzerResults[typeof(HandlerAnalyzer)].Diagnostics)).IsEmpty();
        await Assert.That(result.Results.Values.SelectMany(static r => r.SyntaxTrees).Where(static t => t.ToString().Contains("partial class H", StringComparison.Ordinal))).IsNotEmpty();
        await Assert.That(result.FinalDiagnostics.Where(static d => d.Severity == DiagnosticSeverity.Error).Select(static d => d.ToString())).IsEmpty();
        if (host)
        {
            await Assert.That(result.Results[typeof(HostGenerator)].SyntaxTrees.Any(static t => t.ToString().Contains("__KeryxHandlerDisposer", StringComparison.Ordinal))).IsTrue();
        }
    }

    [Test]
    [Arguments("public static partial class Ship { public sealed record Command : IRequest; public sealed partial class Handler { private ValueTask Handle() => default; } }", new[] { "KRX003" })]
    [Arguments(
        "public static partial class Ship { public sealed record Command : IRequest; public sealed record Other : IRequest<int>; public sealed partial class Handler { private ValueTask Handle(IRequest request) => default; } }",
        new[] { "KRX003" }
    )]
    // A parameter that is not the request is also a service the instance handler injects (KRX026).
    [Arguments(
        "public partial class Ship { public sealed record Command : IRequest; public sealed partial class Handler(IOrders orders) { private ValueTask Handle(int value) => default; } }",
        new[] { "KRX003", "KRX026" }
    )]
    public async Task KRX003_Instead_Of_KRX001_For_A_Class_Beside_The_Request(string source, string[] ids, CancellationToken cancellationToken)
    {
        // Owner decision 75, OQ-101: an instance Handle in a class beside the requests that omits or mistypes the request is a candidate, so
        // it gets KRX003 on the method, and every request its container nests counts as handled (no KRX001).
        var result = await Builder.WithAnalyzer<HandlerAnalyzer>()
                                  .WithAnalyzer<MissingHandlerAnalyzer>()
                                  .AddSources(Usings + Services + source)
                                  .Build()
                                  .GenerateAsync(cancellationToken);

        await Assert.That(Ids(result.AnalyzerResults[typeof(HandlerAnalyzer)].Diagnostics)).IsEquivalentTo(ids);
        await Assert.That(Ids(result.AnalyzerResults[typeof(MissingHandlerAnalyzer)].Diagnostics)).IsEmpty();
    }

    [Test]
    public async Task The_Static_Clause_Keeps_KRX003_And_KRX001(CancellationToken cancellationToken)
    {
        // OQ-101: a static Handle on the request's containing type that omits the request keeps both diagnostics.
        var result = await Builder.WithAnalyzer<HandlerAnalyzer>()
                                  .WithAnalyzer<MissingHandlerAnalyzer>()
                                  .AddSources(Usings + "public static partial class Ship { public sealed record Command : IRequest; private static ValueTask Handle() => default; }")
                                  .Build()
                                  .GenerateAsync(cancellationToken);

        await Assert.That(Ids(result.AnalyzerResults[typeof(HandlerAnalyzer)].Diagnostics)).IsEquivalentTo(["KRX003"]);
        await Assert.That(Ids(result.AnalyzerResults[typeof(MissingHandlerAnalyzer)].Diagnostics)).IsEquivalentTo(["KRX001"]);
    }

    [Test]
    [Arguments("public sealed record Command : IRequest { public void Handle() { } }")]
    [Arguments("public sealed record Command : IRequest; public sealed record Shipped : INotification { public void Handle() { } }")]
    [Arguments("public sealed record Command : IRequest; public void Handle() { }")]
    public async Task Instance_Handle_Methods_That_Are_Not_Candidates(string members, CancellationToken cancellationToken)
    {
        // A message type's own instance Handle() is a domain method, not a handler, and so is an instance Handle() on the type that nests
        // the request (an event-handler method, say): only a class beside the request, or a message parameter, makes an instance Handle a
        // candidate. No handler diagnostics, and the request is still KRX001.
        var result = await Builder.WithAnalyzer<HandlerAnalyzer>()
                                  .WithAnalyzer<MissingHandlerAnalyzer>()
                                  .AddSources(Usings + $"public class Ship {{ {members} }}")
                                  .Build()
                                  .GenerateAsync(cancellationToken);

        await Assert.That(Ids(result.AnalyzerResults[typeof(HandlerAnalyzer)].Diagnostics)).IsEmpty();
        await Assert.That(Ids(result.AnalyzerResults[typeof(MissingHandlerAnalyzer)].Diagnostics)).IsEquivalentTo(["KRX001"]);
    }

    [Test]
    public async Task A_Notification_Handler_Beside_A_Request_Does_Not_Cover_It(CancellationToken cancellationToken)
    {
        var result = await Builder.WithAnalyzer<HandlerAnalyzer>()
                                  .WithAnalyzer<MissingHandlerAnalyzer>()
                                  .AddSources(
                                       Usings
                                     + "public sealed record Shipped : INotification; public static partial class Ship { public sealed record Command : IRequest; public sealed partial class OnShipped { private ValueTask Handle(Shipped notification) => default; } }"
                                   )
                                  .Build()
                                  .GenerateAsync(cancellationToken);

        await Assert.That(Ids(result.AnalyzerResults[typeof(HandlerAnalyzer)].Diagnostics)).IsEmpty();
        await Assert.That(Ids(result.AnalyzerResults[typeof(MissingHandlerAnalyzer)].Diagnostics)).IsEquivalentTo(["KRX001"]);
    }

    [Test]
    [Arguments(false)]
    [Arguments(true)]
    public async Task The_Generator_Skips_An_Instance_Handler_Every_Rule_Rejects(bool host, CancellationToken cancellationToken)
    {
        var result = await ( host ? Builder.WithGenerator<HostGenerator>().WithKeryxHost() : Builder )
                          .AddSources(
                               Usings
                             + Services
                             + """
                               public sealed record A : IRequest<int>;
                               public sealed record B : IRequest<int>;
                               public sealed record C : IRequest<int>;
                               public sealed record D : IRequest<int>;
                               public partial class Injects { private int Handle(A request, IClock clock) => 1; }
                               public partial class TwoConstructors { public TwoConstructors() { } public TwoConstructors(IClock clock) { } private int Handle(B request) => 1; }
                               public partial class TokenConstructor(CancellationToken token) { private int Handle(C request) => 1; }
                               public sealed partial record Positional(IClock Clock) { private int Handle(D request) => 1; }
                               """
                           )
                          .Build()
                          .GenerateAsync(cancellationToken);

        await Assert.That(result.Results[typeof(HandlerGenerator)].SyntaxTrees.Select(static t => Path.GetFileName(t.FilePath))).IsEquivalentTo(["KeryxManifest.g.cs"]);
        await Assert.That(result.FinalDiagnostics.Where(static d => d.Severity == DiagnosticSeverity.Error).Select(static d => d.ToString())).IsEmpty();
    }

    private const string StateMessage =
        "; one instance serves every call of its pipeline in a scope (every call in the process when its constructor has no parameters), concurrent calls included, so it should hold only what its constructor assigns";

    [Test]
    [Arguments("public sealed partial class H { private int _count; private int Handle(Ping request) => ++_count; }", "declares the non-readonly field '_count'", "_count")]
    [Arguments("public sealed partial class H(IOrders orders) { public IOrders Orders { get; set; } = orders; private int Handle(Ping request) => 1; }", "declares the settable property 'Orders'", "Orders")]
    [Arguments("public sealed partial class H { public int Calls { get; private set; } private int Handle(Ping request) => ++Calls; }", "declares the settable property 'Calls'", "Calls")]
    [Arguments(
        "public sealed partial class H(IOrders orders) { private int Handle(Ping request) { orders = null!; return 1; } }",
        "writes its primary-constructor parameter 'orders' in a member, which makes it a field every call shares",
        "orders"
    )]
    [Arguments("public sealed partial class H(int count) { private int Handle(Ping request) => count += 1; }", "writes its primary-constructor parameter 'count' in a member, which makes it a field every call shares", "count")]
    [Arguments("public sealed partial class H(string? name) { private int Handle(Ping request) => (name ??= \"x\").Length; }", "writes its primary-constructor parameter 'name' in a member, which makes it a field every call shares", "name")]
    [Arguments("public sealed partial class H(int count) { private int Handle(Ping request) => count--; }", "writes its primary-constructor parameter 'count' in a member, which makes it a field every call shares", "count")]
    [Arguments("public sealed partial class H(int count) { private int Handle(Ping request) => Interlocked.Increment(ref count); }", "writes its primary-constructor parameter 'count' in a member, which makes it a field every call shares", "count")]
    [Arguments("public sealed partial class H(int count) { private int Handle(Ping request) => int.TryParse(\"1\", out count) ? count : 0; }", "writes its primary-constructor parameter 'count' in a member, which makes it a field every call shares", "count")]
    [Arguments("public sealed partial class H(int count) { private int Handle(Ping request) { (count, _) = (1, 2); return count; } }", "writes its primary-constructor parameter 'count' in a member, which makes it a field every call shares", "count")]
    [Arguments(
        "public sealed partial class H(int count) { private readonly Func<int> _next = () => count++; private int Handle(Ping request) => _next(); }",
        "writes its primary-constructor parameter 'count' in a member, which makes it a field every call shares",
        "count"
    )]
    [Arguments("public sealed partial class H { public event EventHandler? Changed; private int Handle(Ping request) => Changed is null ? 0 : 1; }", "declares the field-like event 'Changed'", "Changed")]
    public async Task KRX027_Mutable_State_Of_An_Instance_Handler_Class(string source, string what, string member, CancellationToken cancellationToken)
    {
        // Owner decision 77: one instance serves every call of its pipeline in a scope, concurrent calls included (a parameterless one, the
        // first case, every call in the process). Reported on the member, or on the primary-constructor parameter; a warning, so the handler
        // is generated as usual. A write in a lambda in a field initializer captures the parameter; a field-like event has a backing field.
        var result = await Builder.WithAnalyzer<HandlerAnalyzer>()
                                  .AddSources(Usings + Services + "public sealed record Ping : IRequest<int>; " + source)
                                  .Build()
                                  .GenerateAsync(cancellationToken);
        var diagnostics = result.AnalyzerResults[typeof(HandlerAnalyzer)].Diagnostics;

        await Assert.That(Ids(diagnostics)).IsEquivalentTo(["KRX027"]);
        await Assert.That(Messages(diagnostics, "KRX027")).IsEquivalentTo([$"Instance handler class 'H' {what}{StateMessage}"]);
        var diagnostic = diagnostics.Single();
        await Assert.That(diagnostic.Severity).IsEqualTo(DiagnosticSeverity.Warning);
        await Assert.That(diagnostic.Location.SourceTree!.GetText(cancellationToken).ToString(diagnostic.Location.SourceSpan)).IsEqualTo(member);
        await Assert.That(result.Results.Values.SelectMany(static r => r.SyntaxTrees).Where(static t => t.ToString().Contains("partial class H", StringComparison.Ordinal))).IsNotEmpty();
    }

    [Test]
    [Arguments("public abstract class Base { protected int Seen; }", "inherits the non-readonly field 'Seen' from 'Base'")]
    [Arguments("public abstract class Base { public string? Name { get; set; } }", "inherits the settable property 'Name' from 'Base'")]
    [Arguments(
        "public abstract class Base(int count) { protected int Next() => count++; }",
        "inherits the state of 'Base', whose members write its primary-constructor parameter 'count'"
    )]
    public async Task KRX027_Mutable_State_Of_A_Base_Class_In_The_Same_Compilation(string declaration, string what, CancellationToken cancellationToken)
    {
        // Owner decision 80: the base class's members are state of the instance too. Reported on the handler class, naming the member.
        var diagnostics = await AnalyzeAsync<HandlerAnalyzer>(
            $"public sealed record Ping : IRequest<int>; {declaration} public sealed partial class H() : Base{( declaration.Contains("(int count)", StringComparison.Ordinal) ? "(1)" : "" )} {{ private int Handle(Ping request) => 1; }}",
            cancellationToken
        );

        await Assert.That(Messages(diagnostics, "KRX027")).IsEquivalentTo([$"Instance handler class 'H' {what}{StateMessage}"]);
        var diagnostic = diagnostics.Single();
        await Assert.That(diagnostic.Location.SourceTree!.GetText(cancellationToken).ToString(diagnostic.Location.SourceSpan)).IsEqualTo("H");
    }

    [Test]
    [Arguments("public sealed partial class H(IOrders orders) { public IOrders Orders { get; init; } = orders; private int Handle(Ping request) => 1; }")]
    [Arguments("public sealed partial class H(IOrders orders) { private readonly IOrders _orders = orders; private int Handle(Ping request) => _orders is null ? 0 : 1; }")]
    [Arguments("public sealed partial class H { private static int _calls; public static int Calls { get; set; } private int Handle(Ping request) => Interlocked.Increment(ref _calls) + Calls; }")]
    [Arguments("public sealed partial class H(int count) { private int Handle(Ping request) => Read(in count) + count; private static int Read(in int value) => value; }")]
    [Arguments("public sealed partial class H(int count) { private int Handle(Ping request) { var f = (int count) => count++; return f(count); } }")]
    [Arguments("public sealed partial class H(int count) { private int Handle(Ping request) { var total = count; foreach (var count2 in new[] { 1 }) { total += count2; } return total; } private static int Local() { int count = 0; count++; return count; } }")]
    [Arguments("public sealed class Box { public int count; } public sealed partial class H(int count) { private int Handle(Ping request) => new Box { count = count }.count; }")]
    [Arguments("public sealed partial class H(int count) { private int Handle(Ping request) => count; public int Count => count; }")]
    [Arguments("public partial class H { private int _count; private static int Handle(Ping request) => 1; }")]
    [Arguments("public sealed partial class H(int count) { private readonly int _x = count++; private int Handle(Ping request) => _x; }")]
    [Arguments("public sealed partial class H(int count) { public int First { get; } = count++; private int Handle(Ping request) => First; }")]
    [Arguments("public sealed partial class H { public event EventHandler? Changed { add { } remove { } } private int Handle(Ping request) => 1; }")]
    [Arguments("public sealed partial class H { public static event EventHandler? Changed; private int Handle(Ping request) => Changed is null ? 0 : 1; }")]
    public async Task KRX027_Is_Not_Reported(string source, CancellationToken cancellationToken)
    {
        // An init property, a readonly field, static members (OQ-104), a parameter only read or passed as 'in', a lambda parameter or a local
        // with the parameter's name, a member of another object in an initializer, a static handler's class (KRX027 is about instances a host
        // shares; a static handler's class is not constructed by its own host), a parameter written only in a field or property initializer
        // (which runs once, while the instance is constructed, and does not capture it), and an event with explicit accessors or a static one.
        var diagnostics = await AnalyzeAsync<HandlerAnalyzer>(Services + "public sealed record Ping : IRequest<int>; " + source, cancellationToken);

        await Assert.That(Ids(diagnostics)).IsEmpty();
    }

    [Test]
    public async Task KRX027_Is_Not_Reported_For_A_Base_Class_In_A_Referenced_Assembly(CancellationToken cancellationToken)
    {
        // Only a base declared in the same compilation, which its author can change there (ADR, KRX027).
        var bases = await CompileLibraryAsync("Bases", "namespace Bases; public abstract class Base { protected int Seen; public int Count { get; set; } }", cancellationToken, kind: LibraryKind.Plain);
        var result = await Builder.AddCompilationReferences(bases)
                                  .WithAnalyzer<HandlerAnalyzer>()
                                  .AddSources(Usings + "public sealed record Ping : IRequest<int>; public sealed partial class H : Bases.Base { private int Handle(Ping request) => 1; }")
                                  .Build()
                                  .GenerateAsync(cancellationToken);

        await Assert.That(Ids(result.AnalyzerResults[typeof(HandlerAnalyzer)].Diagnostics)).IsEmpty();
    }

    [Test]
    public async Task KRX027_Names_A_Base_Member_That_Shadows_A_Primary_Constructor_Parameter(CancellationToken cancellationToken)
    {
        // CS9179: 'count' in the member binds to the base's field, not to the parameter, so KRX027 reports the inherited field (the state the
        // member writes) and not the parameter.
        var diagnostics = await AnalyzeAsync<HandlerAnalyzer>(
            "public sealed record Ping : IRequest<int>; public abstract class Base { protected int count; } public sealed partial class H(int count) : Base { private int Handle(Ping request) => count++; }",
            cancellationToken
        );

        await Assert.That(Messages(diagnostics, "KRX027")).IsEquivalentTo([$"Instance handler class 'H' inherits the non-readonly field 'count' from 'Base'{StateMessage}"]);
    }

    [Test]
    [Arguments("public sealed partial class H { private int _count; private int Handle(Ping request) => ++_count; }", "declares the non-readonly field '_count'")]
    [Arguments("public sealed partial class H(int count) { private int Handle(Ping request) => count += 1; }", "writes its primary-constructor parameter 'count' in a member, which makes it a field every call shares")]
    [Arguments("public sealed partial class H(IOrders orders) { internal int Calls { get; set; } private int Handle(Ping request) => orders is null ? 0 : ++Calls; }", "declares the settable property 'Calls'")]
    [Arguments("public sealed partial class H { internal H(IOrders orders) { _orders = orders; } private readonly IOrders _orders; private int Handle(Ping request) => _orders is null ? 0 : 1; }", null)]
    [Arguments("public sealed partial class H(int count) { private readonly int _x = count++; private int Handle(Ping request) => _x; }", null)]
    public async Task KRX027_In_A_Host(string source, string? what, CancellationToken cancellationToken)
    {
        // The same rule in a host, which composes the handler (an internal constructor is allowed there): a warning, so the host still
        // compiles.
        var result = await Builder.WithGenerator<HostGenerator>()
                                  .WithKeryxHost()
                                  .WithAnalyzer<HandlerAnalyzer>()
                                  .AddSources(Usings + Services + "public sealed record Ping : IRequest<int>; " + source)
                                  .Build()
                                  .GenerateAsync(cancellationToken);
        var diagnostics = result.AnalyzerResults[typeof(HandlerAnalyzer)].Diagnostics;

        await Assert.That(Messages(diagnostics, "KRX027")).IsEquivalentTo(what is null ? (string[])[] : [$"Instance handler class 'H' {what}{StateMessage}"]);
        await Assert.That(Ids(diagnostics).Where(static id => id != "KRX027")).IsEmpty();
        await Assert.That(result.FinalDiagnostics.Where(static d => d.Severity == DiagnosticSeverity.Error).Select(static d => d.ToString())).IsEmpty();
    }
}
