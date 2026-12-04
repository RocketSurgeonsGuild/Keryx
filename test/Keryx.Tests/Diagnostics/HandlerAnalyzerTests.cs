using Keryx.Analyzers;
using Keryx.Analyzers.Diagnostics;
using Keryx.Analyzers.Hosts;
using Microsoft.CodeAnalysis;
using Rocket.Surgery.Extensions.Testing.SourceGenerators;

namespace Keryx.Tests.Diagnostics;

/// <summary>
///     KRX002-KRX007 (KRX003 for request bases, abstract and closed), KRX012 (handler classes), KRX013, KRX015-KRX018, KRX023, KRX025, KRX027 and
///     KRX040, each with a positive and a negative case; static containers that inject services (KRX014 retired, owner decision 69).
/// </summary>
[Timeout(ModuleInitializer.TestTimeout)]
public class HandlerAnalyzerTests : AnalyzerTest
{
    private const string Ping = "public sealed record Ping : IRequest<string>;\n";

    [Test]
    public async Task A_Valid_Handler_Reports_Nothing(CancellationToken cancellationToken)
    {
        var diagnostics = await AnalyzeAsync<HandlerAnalyzer>(
            Ping + """
            public interface IService { }

            public partial class PingHandler
            {
                static PingHandler() { }

                private static ValueTask<string> Handle(CancellationToken ct, Ping request, IService service) => new("pong");
            }
            """,
            cancellationToken
        );

        await Assert.That(Ids(diagnostics)).IsEmpty();
    }

    [Test]
    [Arguments("public static ValueTask<string> Handle(Ping request) => new(\"\");")]
    [Arguments("public ValueTask<string> Handle(Ping request) => new(\"\");")]
    [Arguments("internal static ValueTask<string> HandleAsync(Ping request) => new(\"\");")]
    [Arguments("protected ValueTask<string> HandleAsync(Ping request) => new(\"\");")]
    public async Task KRX002_Handler_Not_Private(string handler, CancellationToken cancellationToken)
    {
        var diagnostics = await AnalyzeAsync<HandlerAnalyzer>(Ping + $"public partial class PingHandler {{ {handler} }}", cancellationToken);

        await Assert.That(Ids(diagnostics)).IsEquivalentTo(["KRX002"]);
        await Assert.That(diagnostics[0].Properties["Reason"]).IsEqualTo("Modifiers");
    }

    [Test]
    [Arguments("public sealed record Ping : IRequest<string>;", "private static int Handle(Ping request) => 1;")]
    [Arguments("public sealed record Ping : IRequest<string>;", "private static ValueTask Handle(Ping request) => default;")]
    [Arguments("public sealed record Ping : IRequest<string>;", "private static void Handle(Ping request) { }")]
    [Arguments("public sealed record Ping : IRequest;", "private static async void Handle(Ping request) { await Task.Yield(); }")]
    [Arguments("public sealed record Ping : IStreamRequest<int>;", "private static IEnumerable<int> Handle(Ping request) => [];")]
    [Arguments("public sealed record Ping : INotification;", "private static int Handle(Ping request) => 1;")]
    [Arguments("public sealed record Ping : INotification;", "private static void Handle(Ping request) { }")]
    public async Task KRX002_Wrong_Return_Type(string request, string handler, CancellationToken cancellationToken)
    {
        var diagnostics = await AnalyzeAsync<HandlerAnalyzer>($"{request}\npublic static partial class PingHandler {{ {handler} }}", cancellationToken);

        await Assert.That(Ids(diagnostics)).IsEquivalentTo(["KRX002"]);
        await Assert.That(diagnostics[0].Properties["Reason"]).IsEqualTo("ReturnType");
    }

    [Test]
    [Arguments("public sealed record Ping : IRequest<string>;", "private static ValueTask<string> Handle(Ping request) => default;")]
    [Arguments("public sealed record Ping : IRequest<string>;", "private static Task<string> Handle(Ping request) => Task.FromResult(\"\");")]
    [Arguments("public sealed record Ping : IRequest<string>;", "private static string Handle(Ping request) => \"\";")]
    [Arguments("public sealed record Ping : IRequest;", "private static ValueTask Handle(Ping request) => default;")]
    [Arguments("public sealed record Ping : IRequest;", "private static Task Handle(Ping request) => Task.CompletedTask;")]
    [Arguments("public sealed record Ping : IRequest;", "private static void Handle(Ping request) { }")]
    [Arguments("public sealed record Ping : IRequest;", "private static Task<Unit> Handle(Ping request) => Task.FromResult(Unit.Value);")]
    [Arguments("public sealed record Ping : IRequest<Unit>;", "private static ValueTask Handle(Ping request) => default;")]
    [Arguments("public sealed record Ping : IRequest<Unit>;", "private static Task Handle(Ping request) => Task.CompletedTask;")]
    [Arguments("public sealed record Ping : IRequest<Unit>;", "private static void Handle(Ping request) { }")]
    [Arguments("public sealed record Ping : IRequest<Unit>;", "private static Unit Handle(Ping request) => Unit.Value;")]
    [Arguments("public sealed record Ping : IStreamRequest<int>;", "private static IAsyncEnumerable<int> Handle(Ping request) => null!;")]
    [Arguments("public sealed record Ping : INotification;", "private static ValueTask Handle(Ping request) => default;")]
    [Arguments("public sealed record Ping : INotification;", "private static Task Handle(Ping request) => Task.CompletedTask;")]
    public async Task KRX002_Allowed_Return_Types(string request, string handler, CancellationToken cancellationToken)
    {
        var diagnostics = await AnalyzeAsync<HandlerAnalyzer>($"{request}\npublic static partial class PingHandler {{ {handler} }}", cancellationToken);

        await Assert.That(Ids(diagnostics)).IsEmpty();
    }

    [Test]
    [Arguments("public static partial class Ping { public sealed record Query : IRequest<int>; private static int Handle() => 1; }")]
    [Arguments("public sealed record A : IRequest<int>; public sealed record B : IRequest<int>; public static partial class H { private static int Handle(A a, B b) => 1; }")]
    [Arguments("public static partial class H { private static int Handle(IRequest<int> request) => 1; }")]
    [Arguments("public abstract record Base : IRequest<int>; public static partial class H { private static int Handle(Base request) => 1; }")]
    [Arguments("public interface IQuery : IRequest<int> { } public static partial class H { private static int Handle(IQuery request) => 1; }")]
    public async Task KRX003_No_Single_Concrete_Request_Parameter(string source, CancellationToken cancellationToken)
    {
        var diagnostics = await AnalyzeAsync<HandlerAnalyzer>(source, cancellationToken);

        await Assert.That(Ids(diagnostics)).IsEquivalentTo(["KRX003"]);
    }

    [Test]
    [Arguments("public abstract record Base : IRequest<int>;", "Base", "the abstract type 'Base'")]
    [Arguments("public abstract class Query<T> : IRequest<T> { }", "Query<int>", "the abstract type 'Query<int>'")]
    [Arguments("public closed record Base : IRequest<int>;", "Base", "the closed type 'Base'")]
    [Arguments("public interface IQuery : IRequest<int> { }", "IQuery", "the interface 'IQuery'")]
    public async Task KRX003_Handler_Of_A_Request_Base(string declaration, string parameter, string what, CancellationToken cancellationToken)
    {
        // A request base is never dispatched: each sealed case has its own handler (KRX024). 'closed' needs C# 15 (preview).
        var diagnostics = await AnalyzeAsync<HandlerAnalyzer>(
            TestSources.ClosedTypeAttribute + declaration + $" public static partial class H {{ private static int Handle({parameter} request) => 1; }}",
            cancellationToken,
            Microsoft.CodeAnalysis.CSharp.LanguageVersion.Preview
        );

        await Assert.That(Messages(diagnostics, "KRX003"))
                    .IsEquivalentTo([$"Handler 'H.Handle({parameter})' must take a sealed request type, not {what}; each sealed request type has its own handler"]);
    }

    [Test]
    [Arguments("public abstract record Items : IStreamRequest<int>;", "the abstract type 'Items'")]
    [Arguments("public closed record Items : IStreamRequest<int>;", "the closed type 'Items'")]
    public async Task KRX003_Handler_Of_A_Stream_Request_Base(string declaration, string what, CancellationToken cancellationToken)
    {
        // Stream request bases follow the request rule: each sealed stream request type has its own handler. 'closed' needs C# 15 (preview).
        var diagnostics = await AnalyzeAsync<HandlerAnalyzer>(
            TestSources.ClosedTypeAttribute + declaration + " public static partial class H { private static IAsyncEnumerable<int> Handle(Items request) => null!; }",
            cancellationToken,
            Microsoft.CodeAnalysis.CSharp.LanguageVersion.Preview
        );

        await Assert.That(Messages(diagnostics, "KRX003"))
                    .IsEquivalentTo([$"Handler 'H.Handle(Items)' must take a sealed request type, not {what}; each sealed request type has its own handler"]);
    }

    [Test]
    public async Task KRX003_Handler_Of_A_Closed_Request_Base_From_A_Referenced_Assembly(CancellationToken cancellationToken)
    {
        // A closed type in metadata is abstract, so it is a request base like an abstract one: the handler that takes it is KRX003, not
        // KRX023 (which is about requests). Roslyn does not return the IsClosedTypeAttribute of a metadata type from GetAttributes, so the
        // message cannot tell it from an abstract type (OQ-69).
        var shapes = await CompileLibraryAsync(
            "Shapes",
            TestSources.ClosedTypeAttribute
          + """
            namespace Shapes
            {
                public closed record Shape : Keryx.IRequest<int>;
                public sealed record Circle(int Radius) : Shape;
                public static partial class CircleHandler { private static int Handle(Circle request) => request.Radius; }
            }
            """,
            cancellationToken,
            languageVersion: Microsoft.CodeAnalysis.CSharp.LanguageVersion.Preview
        );
        var result = await Builder.AddCompilationReferences(shapes)
                                  .WithLanguageVersion(Microsoft.CodeAnalysis.CSharp.LanguageVersion.Preview)
                                  .WithAnalyzer<HandlerAnalyzer>()
                                  .AddSources(Usings + "public static partial class H { private static int Handle(Shapes.Shape request) => 1; }")
                                  .Build()
                                  .GenerateAsync(cancellationToken);
        var diagnostics = result.AnalyzerResults[typeof(HandlerAnalyzer)].Diagnostics;

        await Assert.That(Ids(diagnostics)).IsEquivalentTo(["KRX003"]);
        await Assert.That(Messages(diagnostics, "KRX003"))
                    .IsEquivalentTo(["Handler 'H.Handle(Shape)' must take a sealed request type, not the abstract type 'Shape'; each sealed request type has its own handler"]);
    }

    [Test]
    [Arguments("public interface IEvent : INotification { } public static partial class H { private static ValueTask Handle(IEvent e) => default; }")]
    [Arguments("public static partial class H { private static ValueTask Handle(INotification e) => default; }")]
    [Arguments("public abstract record Event : INotification; public static partial class H { private static ValueTask Handle(Event e) => default; }")]
    public async Task KRX003_Polymorphic_Notification_Parameters_Are_Allowed(string source, CancellationToken cancellationToken)
    {
        var diagnostics = await AnalyzeAsync<HandlerAnalyzer>(source, cancellationToken);

        await Assert.That(Ids(diagnostics)).IsEmpty();
    }

    [Test]
    public async Task KRX004_Handler_Class_Or_Containing_Type_Not_Partial(CancellationToken cancellationToken)
    {
        var diagnostics = await AnalyzeAsync<HandlerAnalyzer>(
            Ping + """
            public static class Outer
            {
                public class Inner
                {
                    private static string Handle(Ping request) => "";
                }
            }
            """,
            cancellationToken
        );

        await Assert.That(Ids(diagnostics)).IsEquivalentTo(["KRX004", "KRX004"]);
        await Assert.That(diagnostics.All(static d => d.Properties.ContainsKey("AddPartial"))).IsTrue();
    }

    [Test]
    public async Task KRX004_Internal_Handler_Class_Is_Fine_Outside_A_Host(CancellationToken cancellationToken)
    {
        // A host reaches a referenced internal handler class through unsafe accessors, so the class and its containing types may be internal.
        var diagnostics = await AnalyzeAsync<HandlerAnalyzer>(
            Ping + """
            public static partial class Outer
            {
                internal static partial class Inner
                {
                    private static string Handle(Ping request) => "";
                }
            }

            internal static partial class TopLevel
            {
                private static string Handle(Other request) => "";
            }

            public sealed record Other : IRequest<string>;
            """,
            cancellationToken
        );

        await Assert.That(Ids(diagnostics)).IsEmpty();
    }

    [Test]
    public async Task KRX004_Internal_Handler_Class_Is_Fine_In_A_Host(CancellationToken cancellationToken)
    {
        var diagnostics = await AnalyzeAsync<HandlerAnalyzer>(
            Ping + """
            internal static partial class Outer
            {
                internal static partial class Inner
                {
                    private static string Handle(Ping request) => "";
                }

                protected internal static partial class ProtectedInternal
                {
                    private static string Handle(Ping request) => "";
                }
            }
            """,
            cancellationToken,
            host: true
        );

        await Assert.That(Ids(diagnostics)).IsEmpty();
    }

    [Test]
    [Arguments("internal static partial class Outer { private static partial class H { private static string Handle(Ping request) => \"\"; } }")]
    [Arguments("public partial class Outer { protected static partial class H { private static string Handle(Ping request) => \"\"; } }")]
    [Arguments("public partial class Outer { private protected static partial class H { private static string Handle(Ping request) => \"\"; } }")]
    [Arguments("public partial class Outer { private partial class Middle { internal static partial class H { private static string Handle(Ping request) => \"\"; } } }")]
    public async Task KRX004_Private_Or_Protected_Handler_Class_In_A_Host(string source, CancellationToken cancellationToken)
    {
        var diagnostics = await AnalyzeAsync<HandlerAnalyzer>(Ping + source, cancellationToken, host: true);

        await Assert.That(Ids(diagnostics)).IsEquivalentTo(["KRX004"]);
        await Assert.That(diagnostics[0].Properties.ContainsKey("MakeInternal")).IsTrue();
    }

    [Test]
    public async Task KRX004_Private_Handler_Class_Outside_A_Host_Is_Reported_Once(CancellationToken cancellationToken)
    {
        var diagnostics = await AnalyzeAsync<HandlerAnalyzer>(
            Ping + "public partial class Outer { private static partial class H { private static string Handle(Ping request) => \"\"; } }",
            cancellationToken
        );

        await Assert.That(Ids(diagnostics)).IsEquivalentTo(["KRX004"]);
    }

    [Test]
    [Arguments("public partial struct H { private static string Handle(Ping request) => \"\"; }")]
    [Arguments("public partial record struct H { private static string Handle(Ping request) => \"\"; }")]
    [Arguments("public partial interface H { private static string Handle(Ping request) => \"\"; }")]
    public async Task KRX004_Handler_Class_Is_Not_A_Class(string handler, CancellationToken cancellationToken)
    {
        var diagnostics = await AnalyzeAsync<HandlerAnalyzer>(Ping + handler, cancellationToken);

        await Assert.That(Ids(diagnostics)).IsEquivalentTo(["KRX004"]);
    }

    [Test]
    [Arguments("file partial class H { private static string Handle(Ping request) => \"\"; }")]
    [Arguments("file static partial class Outer { internal static partial class H { private static string Handle(Ping request) => \"\"; } }")]
    public async Task KRX004_File_Local_Type_In_The_Containing_Chain(string handler, CancellationToken cancellationToken)
    {
        // In a host, so only the file-local rule applies (outside a host the type is also not public).
        var diagnostics = await AnalyzeAsync<HandlerAnalyzer>(Ping + handler, cancellationToken, host: true);

        await Assert.That(Ids(diagnostics)).IsEquivalentTo(["KRX004"]);
        await Assert.That(Messages(diagnostics, "KRX004").Single()).Contains("cannot be file-local");
    }

    [Test]
    public async Task KRX006_Class_With_Two_Handlers(CancellationToken cancellationToken)
    {
        var diagnostics = await AnalyzeAsync<HandlerAnalyzer>(
            Ping + """
            public sealed record Pong : IRequest<string>;

            public static partial class Handlers
            {
                private static string Handle(Ping request) => "";
                private static string HandleAsync(Pong request) => "";

                public static partial class Nested
                {
                    private static string Handle(Pong request) => "";
                }
            }
            """,
            cancellationToken
        );

        await Assert.That(Ids(diagnostics)).IsEquivalentTo(["KRX006", "KRX006"]);
    }

    [Test]
    public async Task KRX006_Helpers_Named_Handle_Are_Not_Handlers(CancellationToken cancellationToken)
    {
        var diagnostics = await AnalyzeAsync<HandlerAnalyzer>(
            Ping + """
            public interface IHandle { void Handle(Ping request); }

            public partial class PingHandler : IHandle
            {
                private static string Handle(Ping request) => "";
                private static void Handle(string text) { }
                private static void Handle<T>(T value) { }
                void IHandle.Handle(Ping request) { }
            }

            public class Implicit : IHandle
            {
                public void Handle(Ping request) { }
            }
            """,
            cancellationToken
        );

        await Assert.That(diagnostics.Select(static d => d.ToString())).IsEmpty();
    }

    [Test]
    [Arguments("public abstract class A { protected abstract string Handle(Ping request); }")]
    [Arguments("public abstract class A { public abstract ValueTask<string> HandleAsync(Ping request); }")]
    [Arguments("public interface IA { string Handle(Ping request); }")]
    public async Task Abstract_Handle_Methods_Are_Not_Handlers(string source, CancellationToken cancellationToken)
    {
        var diagnostics = await AnalyzeAsync<HandlerAnalyzer>(Ping + source, cancellationToken);

        await Assert.That(diagnostics.Select(static d => d.ToString())).IsEmpty();
    }

    [Test]
    [Arguments("public partial class H { public H() { } private static string Handle(Ping request) => \"\"; }")]
    [Arguments("public partial record H(int Value) { private static string Handle(Ping request) => \"\"; }")]
    [Arguments("public partial class H(int value) { private static string Handle(Ping request) => \"\"; }")]
    public async Task KRX007_Constructor(string source, CancellationToken cancellationToken)
    {
        var diagnostics = await AnalyzeAsync<HandlerAnalyzer>(Ping + source, cancellationToken);

        await Assert.That(Ids(diagnostics)).IsEquivalentTo(["KRX007"]);
    }

    /// <summary>
    ///     A handler class derives from object directly (owner decision 57, OQ-84): no base, interfaces only, a record class without a base
    ///     record, and a static class, with and without injected parameters, in a library and in a host.
    /// </summary>
    [Test]
    [Arguments(false, "public partial class H { private static string Handle(Ping request, IServiceProvider services) => \"\"; }")]
    [Arguments(false, "public partial class H { private static string Handle(Ping request) => \"\"; }")]
    [Arguments(false, "public interface IMarker { } public interface IOther : IMarker { } public partial class H : IOther, IComparable { public int CompareTo(object? other) => 0; private static string Handle(Ping request, IServiceProvider services) => \"\"; }")]
    [Arguments(false, "public partial record H { private static string Handle(Ping request, IServiceProvider services) => \"\"; }")]
    [Arguments(false, "public sealed partial record H : IComparable { public int CompareTo(object? other) => 0; private static string Handle(Ping request) => \"\"; }")]
    [Arguments(false, "public static partial class H { private static string Handle(Ping request) => \"\"; }")]
    [Arguments(true, "public partial class H { private static string Handle(Ping request, IServiceProvider services) => \"\"; }")]
    [Arguments(true, "public interface IMarker { } public partial class H : IMarker { private static string Handle(Ping request, IServiceProvider services) => \"\"; }")]
    [Arguments(true, "public static partial class H { private static string Handle(Ping request) => \"\"; }")]
    public async Task KRX007_A_Handler_Class_That_Derives_From_Object_Is_Allowed(bool host, string source, CancellationToken cancellationToken)
    {
        var result = await ( host ? Builder.WithGenerator<HostGenerator>().WithKeryxHost() : Builder )
                          .WithAnalyzer<HandlerAnalyzer>()
                          .AddSources(Usings + Ping + source)
                          .Build()
                          .GenerateAsync(cancellationToken);

        await Assert.That(Ids(result.AnalyzerResults[typeof(HandlerAnalyzer)].Diagnostics)).IsEmpty();
        await Assert.That(result.Results[typeof(HandlerGenerator)].SyntaxTrees.Select(static t => Path.GetFileName(t.FilePath))).Contains(static name => name.StartsWith("H.", StringComparison.Ordinal));
        result.AssertCompilationWasSuccessful();
    }

    /// <summary>
    ///     A handler class (or record class) with any base class other than object is KRX007, which names the base (owner decision 57, OQ-84):
    ///     a user base class (one with members named like generated ones among them), another handler class, an abstract base, a base record,
    ///     a framework class and a base from a referenced assembly, with and without injected parameters, in a library and in a host. The
    ///     generator skips the class, so nothing generated fails to compile (CS0108 on a generated member that hides an inherited one).
    /// </summary>
    [Test]
    [Arguments(false, "public class Base { } public partial class H : Base { private static string Handle(Ping request) => \"\"; }", "Base")]
    [Arguments(false, "public class Base { public void InvokeAsync() { } protected IServiceProvider __keryx_p_services = null!; } public partial class H : Base { private static string Handle(Ping request, IServiceProvider services) => \"\"; }", "Base")]
    [Arguments(false, "public partial class BaseHandler { private static ValueTask Handle(Rang notification) => default; } public partial class H : BaseHandler { private static ValueTask Handle(Rang notification, IServiceProvider services) => default; }", "BaseHandler")]
    [Arguments(false, "public abstract class Base { public required int Count; } public partial class H : Base { private static string Handle(Ping request, IServiceProvider services) => \"\"; }", "Base")]
    [Arguments(false, "public abstract record BaseRecord; public sealed partial record H : BaseRecord { private static string Handle(Ping request) => \"\"; }", "BaseRecord")]
    [Arguments(false, "public partial class H : Exception, IComparable { public int CompareTo(object? other) => 0; private static string Handle(Ping request) => \"\"; }", "Exception")]
    [Arguments(true, "public class Base { } public partial class H : Base { private static string Handle(Ping request, IServiceProvider services) => \"\"; }", "Base")]
    [Arguments(true, "internal partial class BaseHandler { private static ValueTask Handle(Rang notification) => default; } internal partial class H : BaseHandler { private static ValueTask Handle(Rang notification) => default; }", "BaseHandler")]
    [Arguments(true, "public abstract class Base { } public partial class H : Base { private static string Handle(Ping request) => \"\"; }", "Base")]
    public async Task KRX007_A_Handler_Class_With_A_Base_Class(bool host, string source, string baseName, CancellationToken cancellationToken)
    {
        var result = await ( host ? Builder.WithGenerator<HostGenerator>().WithKeryxHost() : Builder )
                          .WithAnalyzer<HandlerAnalyzer>()
                          .AddSources(Usings + Ping + "public sealed record Rang : INotification;\n" + source)
                          .Build()
                          .GenerateAsync(cancellationToken);

        await AssertBaseClassReportedAsync(result, baseName);
    }

    [Test]
    [Arguments(false)]
    [Arguments(true)]
    public async Task KRX007_A_Handler_Class_With_A_Base_Class_From_A_Referenced_Assembly(bool host, CancellationToken cancellationToken)
    {
        var bases = await CompileLibraryAsync("Bases", "namespace Bases; public abstract class Base { }", cancellationToken, kind: LibraryKind.Plain);
        var result = await ( host ? Builder.WithGenerator<HostGenerator>().WithKeryxHost() : Builder )
                          .AddCompilationReferences(bases)
                          .WithAnalyzer<HandlerAnalyzer>()
                          .AddSources(Usings + Ping + "public partial class H : Bases.Base { private static string Handle(Ping request, IServiceProvider services) => \"\"; }")
                          .Build()
                          .GenerateAsync(cancellationToken);

        await AssertBaseClassReportedAsync(result, "Base");
    }

    /// <summary>
    ///     A handler class whose base class does not resolve (an error type) is invalidated without a diagnostic of its own (owner decision
    ///     57, OQ-84): the compiler reports CS0246, HandlerAnalyzer reports nothing, the generator skips the class, and in a host its request
    ///     still counts as handled (no KRX030).
    /// </summary>
    [Test]
    [Arguments(false)]
    [Arguments(true)]
    public async Task KRX007_Not_Reported_For_An_Unresolved_Base_Class(bool host, CancellationToken cancellationToken)
    {
        var result = await ( host ? Builder.WithGenerator<HostGenerator>().WithKeryxHost() : Builder )
                          .WithAnalyzer<HandlerAnalyzer>()
                          .AddSources(Usings + Ping + "public partial class H : MissingBase { private static string Handle(Ping request, IServiceProvider services) => \"\"; }")
                          .Build()
                          .GenerateAsync(cancellationToken);

        await Assert.That(Ids(result.AnalyzerResults[typeof(HandlerAnalyzer)].Diagnostics)).IsEmpty();
        await Assert.That(result.Results[typeof(HandlerGenerator)].SyntaxTrees.Select(static t => Path.GetFileName(t.FilePath))).DoesNotContain(static name => name.StartsWith("H.", StringComparison.Ordinal));
        await Assert.That(result.FinalDiagnostics.Select(static d => d.Id)).DoesNotContain("KRX030");
        await Assert.That(result.FinalDiagnostics.Where(static d => d.Severity == DiagnosticSeverity.Error).Select(static d => d.Id)).IsEquivalentTo(["CS0246"]);
    }

    private static async Task AssertBaseClassReportedAsync(GeneratorTestResults result, string baseName)
    {
        var diagnostics = result.AnalyzerResults[typeof(HandlerAnalyzer)].Diagnostics;
        await Assert.That(Ids(diagnostics)).IsEquivalentTo(["KRX007"]);
        await Assert.That(Messages(diagnostics, "KRX007"))
                    .IsEquivalentTo(
                         [
                             $"'H' derives from '{baseName}', but a static handler's class derives from object directly (it may implement interfaces), because Keryx generates its members and constructor; an instance handler class may derive from a base class",
                         ]
                     );
        // The generator skips the class, and KRX007 is the only error: nothing generated fails to compile.
        await Assert.That(result.Results[typeof(HandlerGenerator)].SyntaxTrees.Select(static t => Path.GetFileName(t.FilePath))).DoesNotContain(static name => name.StartsWith("H.", StringComparison.Ordinal));
        await Assert.That(result.FinalDiagnostics.Where(static d => d.Severity == DiagnosticSeverity.Error).Select(static d => d.Id)).IsEquivalentTo(["KRX007"]);
    }

    [Test]
    [Arguments(
        "public abstract partial class H { private static string Handle(Ping request, IServiceProvider services) => \"\"; }",
        "'H' has injected parameters, so a host constructs it, but it is abstract"
    )]
    [Arguments(
        "public partial class H { public required string Name { get; init; } private static string Handle(Ping request, IServiceProvider services) => \"\"; }",
        "'H' has injected parameters, so a host constructs it, but it has required members ('Name') that the generated constructor does not set"
    )]
    [Arguments(
        "public partial record H { public required int Count; public required string Name { get; init; } private static string Handle(Ping request, IServiceProvider services) => \"\"; }",
        "'H' has injected parameters, so a host constructs it, but it has required members ('Count', 'Name') that the generated constructor does not set"
    )]
    public async Task KRX007_A_Constructed_Handler_Class_Is_Abstract_Or_Has_Required_Members(string source, string message, CancellationToken cancellationToken)
    {
        // OQ-34: the host's generated factory constructs the class with `new`, which CS0144/CS9035 would reject in generated code.
        var diagnostics = await AnalyzeAsync<HandlerAnalyzer>(Ping + source, cancellationToken);

        await Assert.That(Ids(diagnostics)).IsEquivalentTo(["KRX007"]);
        await Assert.That(Messages(diagnostics, "KRX007")).IsEquivalentTo([message]);
    }

    [Test]
    [Arguments("public abstract partial class H { private static string Handle(Ping request) => \"\"; }")]
    [Arguments("public partial class H { public required string Name { get; init; } private static string Handle(Ping request) => \"\"; }")]
    public async Task KRX007_A_Static_Invoker_Is_Never_Constructed(string source, CancellationToken cancellationToken)
    {
        var diagnostics = await AnalyzeAsync<HandlerAnalyzer>(Ping + source, cancellationToken);

        await Assert.That(Ids(diagnostics)).IsEmpty();
    }

    [Test]
    [Arguments("public partial class H<T> { private static string Handle(Ping request) => \"\"; }")]
    [Arguments("public partial class Outer<T> { public partial class H { private static string Handle(Ping request) => \"\"; } }")]
    public async Task KRX012_Generic_Handler_Class(string source, CancellationToken cancellationToken)
    {
        var diagnostics = await AnalyzeAsync<HandlerAnalyzer>(Ping + source, cancellationToken);

        await Assert.That(Ids(diagnostics)).IsEquivalentTo(["KRX012"]);
    }

    [Test]
    [Arguments("ref int value")]
    [Arguments("in int value")]
    [Arguments("out int value")]
    [Arguments("params int[] values")]
    [Arguments("CancellationToken first, CancellationToken second")]
    [Arguments("ReadOnlySpan<char> span")]
    [Arguments("TypedReference reference")]
    public async Task KRX013_Parameter_Kind(string parameters, CancellationToken cancellationToken)
    {
        var diagnostics = await AnalyzeAsync<HandlerAnalyzer>(Ping + $"public partial class H {{ {Handler(parameters)} }}", cancellationToken);

        await Assert.That(Ids(diagnostics)).IsEquivalentTo(["KRX013"]);
    }

    [Test]
    [Arguments("ref int value")]
    [Arguments("in int value")]
    [Arguments("out int value")]
    [Arguments("params int[] values")]
    [Arguments("ReadOnlySpan<char> span")]
    public async Task KRX013_Parameter_Kind_In_A_Static_Container(string parameters, CancellationToken cancellationToken)
    {
        // An invalid parameter is not an injected service, so it does not reserve the Invoker name either (OQ-96): only KRX013.
        var diagnostics = await AnalyzeAsync<HandlerAnalyzer>(
            Ping + $"public static partial class H {{ public static int Invoker; {Handler(parameters)} }}",
            cancellationToken
        );

        await Assert.That(Ids(diagnostics)).IsEquivalentTo(["KRX013"]);
    }

    [Test]
    [Arguments("int* pointer")]
    [Arguments("delegate*<int, int> function")]
    public async Task KRX013_Pointer_Parameter(string parameter, CancellationToken cancellationToken)
    {
        var result = await Builder.WithAllowUnsafe()
                                  .WithNullableContext(NullableContextOptions.Enable)
                                  .WithAnalyzer<HandlerAnalyzer>()
                                  .AddSources(Usings + Ping + $"public partial class H {{ private static unsafe string Handle(Ping request, {parameter}) => \"\"; }}")
                                  .Build()
                                  .GenerateAsync(cancellationToken);

        await Assert.That(Ids(result.AnalyzerResults[typeof(HandlerAnalyzer)].Diagnostics)).IsEquivalentTo(["KRX013"]);
        // The generator skips the handler, so the generated code cannot fail to compile (CS0214, CS8345).
        await Assert.That(result.Results[typeof(HandlerGenerator)].SyntaxTrees.Select(static t => Path.GetFileName(t.FilePath))).IsEquivalentTo(["KeryxManifest.g.cs"]);
        await Assert.That(result.Results[typeof(HandlerGenerator)].Diagnostics).IsEmpty();
        await Assert.That(result.FinalDiagnostics.Where(static d => d.Severity == Microsoft.CodeAnalysis.DiagnosticSeverity.Error && d.Id != "KRX013")).IsEmpty();
    }

    [Test]
    public async Task KRX013_Parameter_Messages(CancellationToken cancellationToken)
    {
        var diagnostics = await AnalyzeAsync<HandlerAnalyzer>(
            Ping + "public partial class H { private static string Handle(Ping request, ReadOnlySpan<char> span, IServiceProvider services) => \"\"; }",
            cancellationToken
        );

        await Assert.That(Messages(diagnostics, "KRX013"))
                    .IsEquivalentTo(["Handler parameter 'span' is a ref struct; an injected service is stored in a field of the handler class"]);
    }

    private static string Handler(string parameters) =>
        $"private static string Handle(Ping request, {parameters}) {{ {( parameters.StartsWith("out", StringComparison.Ordinal) ? "value = 0; " : "" )}return \"\"; }}";

    /// <summary>
    ///     A static container may hold a handler that injects services (owner decision 69; KRX014 is retired): the generator gives it a
    ///     nested <c>Invoker</c>, so the compilation, generated code included, has no error, in a library and in a host. A static container
    ///     whose handler injects nothing is fine as before.
    /// </summary>
    [Test]
    [Arguments(false, "private static string Handle(Ping request, IServiceProvider services, CancellationToken ct) => \"\";")]
    [Arguments(true, "private static string Handle(Ping request, IServiceProvider services, CancellationToken ct) => \"\";")]
    [Arguments(false, "private static string Handle(Ping request, CancellationToken ct) => \"\";")]
    [Arguments(true, "private static string Handle(Ping request, CancellationToken ct) => \"\";")]
    public async Task A_Static_Container_May_Inject_Services(bool host, string handler, CancellationToken cancellationToken)
    {
        var result = await ( host ? Builder.WithGenerator<HostGenerator>().WithKeryxHost() : Builder )
                          .WithAnalyzer<HandlerAnalyzer>()
                          .AddSources(Usings + Ping + $"public static partial class H {{ {handler} }}")
                          .Build()
                          .GenerateAsync(cancellationToken);

        await Assert.That(Ids(result.AnalyzerResults[typeof(HandlerAnalyzer)].Diagnostics)).IsEmpty();
        result.AssertCompilationWasSuccessful();
    }

    /// <summary>
    ///     OQ-96: in a static container whose handler injects services, the generated nested class is named <c>Invoker</c>, so a member of
    ///     that name (a field, a property, a method or a nested type, which would be CS0102 in the generated partial) is KRX015, in a library
    ///     and in a host. The generator skips the handler, so KRX015 is the only error.
    /// </summary>
    [Test]
    [Arguments(false, "public static int Invoker;")]
    [Arguments(true, "public static int Invoker;")]
    [Arguments(false, "public static int Invoker { get; set; }")]
    [Arguments(false, "public static void Invoker() { }")]
    [Arguments(true, "public static void Invoker<T>() { }")]
    [Arguments(false, "internal sealed class Invoker { }")]
    [Arguments(true, "public static partial class Invoker { }")]
    public async Task KRX015_Member_Named_Invoker_In_A_Static_Container_That_Injects(bool host, string member, CancellationToken cancellationToken)
    {
        var result = await ( host ? Builder.WithGenerator<HostGenerator>().WithKeryxHost() : Builder )
                          .WithAnalyzer<HandlerAnalyzer>()
                          .AddSources(Usings + Ping + $"public static partial class H {{ {member} private static string Handle(Ping request, IServiceProvider services) => \"\"; }}")
                          .Build()
                          .GenerateAsync(cancellationToken);
        var diagnostics = result.AnalyzerResults[typeof(HandlerAnalyzer)].Diagnostics;

        await Assert.That(Ids(diagnostics)).IsEquivalentTo(["KRX015"]);
        await Assert.That(Messages(diagnostics, "KRX015"))
                    .IsEquivalentTo(["'H' declares 'Invoker', the name of the class Keryx generates in a static container whose handler injects services; rename it"]);
        await Assert.That(result.Results[typeof(HandlerGenerator)].SyntaxTrees.Select(static t => Path.GetFileName(t.FilePath))).IsEquivalentTo(["KeryxManifest.g.cs"]);
        await Assert.That(result.FinalDiagnostics.Where(static d => d.Severity == DiagnosticSeverity.Error).Select(static d => d.Id)).IsEquivalentTo(["KRX015"]);
    }

    /// <summary>
    ///     OQ-96: a static container named <c>Invoker</c> whose handler injects services could not hold the generated nested <c>Invoker</c>
    ///     (CS0542), so it is KRX015, in a library and in a host, nested or not.
    /// </summary>
    [Test]
    [Arguments(false, "public static partial class Invoker { private static string Handle(Ping request, IServiceProvider services) => \"\"; }", "Invoker")]
    [Arguments(true, "public static partial class Invoker { private static string Handle(Ping request, IServiceProvider services) => \"\"; }", "Invoker")]
    [Arguments(false, "public static partial class Outer { public static partial class Invoker { private static string Handle(Ping request, IServiceProvider services) => \"\"; } }", "Outer.Invoker")]
    public async Task KRX015_Static_Container_Named_Invoker_That_Injects(bool host, string source, string className, CancellationToken cancellationToken)
    {
        var result = await ( host ? Builder.WithGenerator<HostGenerator>().WithKeryxHost() : Builder )
                          .WithAnalyzer<HandlerAnalyzer>()
                          .AddSources(Usings + Ping + source)
                          .Build()
                          .GenerateAsync(cancellationToken);
        var diagnostics = result.AnalyzerResults[typeof(HandlerAnalyzer)].Diagnostics;

        await Assert.That(Ids(diagnostics)).IsEquivalentTo(["KRX015"]);
        await Assert.That(Messages(diagnostics, "KRX015"))
                    .IsEquivalentTo([$"'{className}' is named 'Invoker', the name of the class Keryx generates in a static container whose handler injects services; rename it"]);
        await Assert.That(result.Results[typeof(HandlerGenerator)].SyntaxTrees.Select(static t => Path.GetFileName(t.FilePath))).IsEquivalentTo(["KeryxManifest.g.cs"]);
        await Assert.That(result.FinalDiagnostics.Where(static d => d.Severity == DiagnosticSeverity.Error).Select(static d => d.Id)).IsEquivalentTo(["KRX015"]);
    }

    /// <summary>
    ///     OQ-96: the name <c>Invoker</c> is free where Keryx generates no <c>Invoker</c>: in a static container whose handler injects
    ///     nothing, and in a non-static handler class, which keeps its generated members on itself (owner decision 71). Nor is an injected
    ///     parameter named <c>Invoker</c> reserved: the constructor's parameter takes the name and the field is <c>__keryx_p_Invoker</c>.
    /// </summary>
    [Test]
    [Arguments(false, "public static partial class H { public static int Invoker; private static string Handle(Ping request) => \"\"; }")]
    [Arguments(false, "public static partial class Invoker { private static string Handle(Ping request) => \"\"; }")]
    [Arguments(true, "public partial class H { public static int Invoker; private static string Handle(Ping request, IServiceProvider services) => \"\"; }")]
    [Arguments(false, "public partial class Invoker { private static string Handle(Ping request, IServiceProvider services) => \"\"; }")]
    [Arguments(false, "public static partial class H { private static string Handle(Ping request, IServiceProvider Invoker) => \"\"; }")]
    [Arguments(true, "public static partial class H { private static string Handle(Ping request, IServiceProvider Invoker) => \"\"; }")]
    public async Task KRX015_Not_Reported_Where_No_Invoker_Is_Generated(bool host, string source, CancellationToken cancellationToken)
    {
        var result = await ( host ? Builder.WithGenerator<HostGenerator>().WithKeryxHost() : Builder )
                          .WithAnalyzer<HandlerAnalyzer>()
                          .AddSources(Usings + Ping + source)
                          .Build()
                          .GenerateAsync(cancellationToken);

        await Assert.That(Ids(result.AnalyzerResults[typeof(HandlerAnalyzer)].Diagnostics)).IsEmpty();
        result.AssertCompilationWasSuccessful();
    }

    /// <summary>
    ///     OQ-96: a generic nested type named <c>Invoker</c> (<c>Invoker&lt;T&gt;</c>) has another arity than the generated non-generic
    ///     <c>Invoker</c>, so the two coexist and it is not KRX015: the container compiles with its generated <c>Invoker</c>, in a library
    ///     and in a host. A generic method of that name still collides (<c>KRX015_Member_Named_Invoker_In_A_Static_Container_That_Injects</c>).
    /// </summary>
    [Test]
    [Arguments(false)]
    [Arguments(true)]
    public async Task KRX015_Not_Reported_For_A_Generic_Nested_Type_Named_Invoker(bool host, CancellationToken cancellationToken)
    {
        var result = await ( host ? Builder.WithGenerator<HostGenerator>().WithKeryxHost() : Builder )
                          .WithAnalyzer<HandlerAnalyzer>()
                          .AddSources(
                               Usings
                             + Ping
                             + "public static partial class H { public sealed class Invoker<T> { } private static string Handle(Ping request, IServiceProvider services) => \"\"; }"
                           )
                          .Build()
                          .GenerateAsync(cancellationToken);

        await Assert.That(Ids(result.AnalyzerResults[typeof(HandlerAnalyzer)].Diagnostics)).IsEmpty();
        result.AssertCompilationWasSuccessful();
        var generated = result.Results[typeof(HandlerGenerator)].SyntaxTrees.Single(static t => Path.GetFileName(t.FilePath).StartsWith("H.", StringComparison.Ordinal)).ToString();
        await Assert.That(generated).Contains("internal sealed class Invoker\n");
    }

    /// <summary>
    ///     OQ-96: the <c>Invoker</c> Keryx generates is not KRX015. The test harness's analyzer run does not see the generator's output,
    ///     which a real build's does, so this adds a first run's generated sources to a second compilation without the generator, in a
    ///     library and in a host. Run as in a build, the analyzer reports nothing; Roslyn would also drop a report on the <c>Invoker</c>,
    ///     since the analyzer does not report in generated code and the <c>Invoker</c> is in a generated file and carries
    ///     <c>[GeneratedCode]</c>. The class rules run directly on the container then pin the analyzer's own skip of Keryx's generated
    ///     members, which the generator relies on too (it skips a handler with any KRX015).
    /// </summary>
    [Test]
    [Arguments(false)]
    [Arguments(true)]
    public async Task KRX015_Not_Reported_For_The_Generated_Invoker(bool host, CancellationToken cancellationToken)
    {
        const string source = Usings + Ping + "public static partial class H { private static string Handle(Ping request, IServiceProvider services) => \"\"; }";
        var generated = await ( host ? Builder.WithKeryxHost() : Builder ).AddSources(source).Build().GenerateAsync(cancellationToken);
        generated.AssertCompilationWasSuccessful();
        var trees = generated.Results[typeof(HandlerGenerator)].SyntaxTrees;

        var builder = ( host ? GeneratorBuilderConstants.References.WithKeryxHost() : GeneratorBuilderConstants.References ).WithAnalyzer<HandlerAnalyzer>().AddSources(source);
        foreach (var tree in trees)
        {
            builder = builder.AddSource(Path.GetFileName(tree.FilePath), tree.ToString());
        }

        var result = await builder.Build().GenerateAsync(cancellationToken);

        result.AssertCompilationWasSuccessful();
        await Assert.That(Ids(result.AnalyzerResults[typeof(HandlerAnalyzer)].Diagnostics)).IsEmpty();

        var container = result.FinalCompilation.GetTypeByMetadataName("H")!;
        await Assert.That(container.GetTypeMembers("Invoker").Select(static t => t.Arity)).IsEquivalentTo([0]);
        var symbols = KeryxSymbols.Create(result.FinalCompilation)!;
        var issues = new Analyzers.Handlers.IssueCollector();
        var signatures = Analyzers.Handlers.HandlerAnalysis.GetCandidates(container, symbols).Select(m => Analyzers.Handlers.HandlerAnalysis.AnalyzeMethod(m, symbols, issues)).ToArray();
        Analyzers.Handlers.HandlerAnalysis.AnalyzeClass(container, signatures, symbols, issues);
        await Assert.That(signatures.SelectMany(static h => h.InjectedParameters)).IsNotEmpty();
        await Assert.That(issues.Issues.Select(static i => i.Descriptor.Id)).IsEmpty();
    }

    [Test]
    [Arguments("public void InvokeAsync() { }", "InvokeAsync")]
    [Arguments("private int __keryx_value;", "__keryx_value")]
    [Arguments("public int InvokeAsync { get; set; }", "InvokeAsync")]
    public async Task KRX015_Reserved_Member(string member, string name, CancellationToken cancellationToken)
    {
        var diagnostics = await AnalyzeAsync<HandlerAnalyzer>(
            Ping + $"public partial class H {{ {member} private static string Handle(Ping request, IServiceProvider services) => \"\"; }}",
            cancellationToken
        );

        await Assert.That(Ids(diagnostics)).IsEquivalentTo(["KRX015"]);
        await Assert.That(Messages(diagnostics, "KRX015")).IsEquivalentTo([$"'H' declares '{name}', a name Keryx generates in handler classes"]);
    }

    /// <summary>
    ///     A handler class named like a member Keryx generates in it is KRX015 (owner decision 55, OQ-83), since a member cannot be named like
    ///     its enclosing type (CS0542): <c>InvokeAsync</c> with and without injected parameters, <c>__keryx_p_&lt;parameter&gt;</c> and
    ///     <c>__keryx_InvokeAsync</c>, in a library and in a host (where <c>__keryx_InvokeAsync</c> is the static entry). The generator
    ///     skips the class, so KRX015 is the only error.
    /// </summary>
    [Test]
    [Arguments(false, "public partial class InvokeAsync { private static string Handle(Ping request, IServiceProvider sp) => \"\"; }", "InvokeAsync")]
    [Arguments(true, "public partial class InvokeAsync { private static string Handle(Ping request, IServiceProvider sp) => \"\"; }", "InvokeAsync")]
    [Arguments(false, "public static partial class InvokeAsync { private static string Handle(Ping request) => \"\"; }", "InvokeAsync")]
    [Arguments(true, "public static partial class InvokeAsync { private static string Handle(Ping request) => \"\"; }", "InvokeAsync")]
    [Arguments(false, "public partial class __keryx_p_sp { private static string Handle(Ping request, IServiceProvider sp) => \"\"; }", "__keryx_p_sp")]
    [Arguments(true, "public partial class __keryx_p_sp { private static string Handle(Ping request, IServiceProvider sp) => \"\"; }", "__keryx_p_sp")]
    [Arguments(false, "public partial class __keryx_InvokeAsync { private static string Handle(Ping request, IServiceProvider sp) => \"\"; }", "__keryx_InvokeAsync")]
    [Arguments(true, "public partial class __keryx_InvokeAsync { private static string Handle(Ping request, IServiceProvider sp) => \"\"; }", "__keryx_InvokeAsync")]
    [Arguments(true, "public static partial class Outer { public static partial class __keryx_anything { private static string Handle(Ping request) => \"\"; } }", "Outer.__keryx_anything")]
    public async Task KRX015_Handler_Class_Named_Like_A_Generated_Member(bool host, string source, string className, CancellationToken cancellationToken)
    {
        var result = await ( host ? Builder.WithGenerator<HostGenerator>().WithKeryxHost() : Builder )
                          .WithAnalyzer<HandlerAnalyzer>()
                          .AddSources(Usings + Ping + source)
                          .Build()
                          .GenerateAsync(cancellationToken);
        var diagnostics = result.AnalyzerResults[typeof(HandlerAnalyzer)].Diagnostics;

        await Assert.That(Ids(diagnostics)).IsEquivalentTo(["KRX015"]);
        await Assert.That(Messages(diagnostics, "KRX015")).IsEquivalentTo([$"'{className}' is named like a member Keryx generates in handler classes; rename it"]);
        await Assert.That(diagnostics.Single().Location.SourceSpan).IsEqualTo(result.FinalCompilation.GetTypeByMetadataName(className.Replace('.', '+'))!.Locations.Single().SourceSpan);
        // The generator skips the class: no CS0542 in a generated partial, and its request counts as handled (no KRX030 in a host).
        await Assert.That(result.Results[typeof(HandlerGenerator)].SyntaxTrees.Select(static t => Path.GetFileName(t.FilePath))).IsEquivalentTo(["KeryxManifest.g.cs"]);
        await Assert.That(result.FinalDiagnostics.Where(static d => d.Severity == DiagnosticSeverity.Error).Select(static d => d.Id)).IsEquivalentTo(["KRX015"]);
    }

    /// <summary>A class name is reserved only when it is <c>InvokeAsync</c> or starts with <c>__keryx_</c> (owner decision 55, OQ-83).</summary>
    [Test]
    [Arguments(false, "Invoke")]
    [Arguments(true, "Invoke")]
    [Arguments(false, "InvokeAsyncHandler")]
    [Arguments(false, "_keryx_Handler")]
    [Arguments(true, "Keryx_InvokeAsync")]
    public async Task KRX015_Not_Reported_For_Other_Handler_Class_Names(bool host, string className, CancellationToken cancellationToken)
    {
        var result = await ( host ? Builder.WithGenerator<HostGenerator>().WithKeryxHost() : Builder )
                          .WithAnalyzer<HandlerAnalyzer>()
                          .AddSources(Usings + Ping + $"public partial class {className} {{ private static string Handle(Ping request, IServiceProvider sp) => \"\"; }}")
                          .Build()
                          .GenerateAsync(cancellationToken);

        await Assert.That(Ids(result.AnalyzerResults[typeof(HandlerAnalyzer)].Diagnostics)).IsEmpty();
        result.AssertCompilationWasSuccessful();
    }

    /// <summary>
    ///     KRX015 is about members: an injected parameter may take any name, the generated members' own included, because its field is
    ///     <c>__keryx_p_&lt;parameterName&gt;</c>, which no other generated member takes (owner decision 50, OQ-79), in a library and a host.
    /// </summary>
    [Test]
    [Arguments(false)]
    [Arguments(true)]
    public async Task KRX015_Not_Reported_For_Injected_Parameter_Names(bool host, CancellationToken cancellationToken)
    {
        var diagnostics = await AnalyzeAsync<HandlerAnalyzer>(
            Ping
          + "public partial class H { private static string Handle(Ping request, IServiceProvider InvokeAsync, IServiceProvider __keryx_InvokeAsync,"
          + " IServiceProvider __keryx_p_InvokeAsync, IServiceProvider cancellationToken, IServiceProvider @class, CancellationToken ct) => \"\"; }",
            cancellationToken,
            host: host
        );

        await Assert.That(Ids(diagnostics)).IsEmpty();
    }

    [Test]
    public async Task KRX016_Injected_Type_Not_Public_Outside_A_Host(CancellationToken cancellationToken)
    {
        var diagnostics = await AnalyzeAsync<HandlerAnalyzer>(
            Ping + "internal interface IHidden { } public partial class H { private static string Handle(Ping request, IHidden hidden) => \"\"; }",
            cancellationToken
        );

        await Assert.That(Ids(diagnostics)).IsEquivalentTo(["KRX016"]);
    }

    [Test]
    public async Task KRX016_Polymorphic_Notification_Type_Not_Public_Outside_A_Host(CancellationToken cancellationToken)
    {
        var diagnostics = await AnalyzeAsync<HandlerAnalyzer>(
            "internal interface IHiddenEvent : INotification { } public static partial class H { private static ValueTask Handle(IHiddenEvent e) => default; }",
            cancellationToken
        );

        await Assert.That(Ids(diagnostics)).IsEquivalentTo(["KRX016"]);
    }

    [Test]
    public async Task KRX016_Attached_Behavior_Not_Public_Outside_A_Host(CancellationToken cancellationToken)
    {
        var diagnostics = await AnalyzeAsync<HandlerAnalyzer>(
            Ping
          + "[RequestBehavior] internal static class Hidden { public static ValueTask<string> Handle<TNext>(Ping r, TNext n) where TNext : struct, INext<string> => n.InvokeAsync(default); }"
          + " public static partial class H { [Behavior(typeof(Hidden))] private static string Handle(Ping request) => \"\"; }",
            cancellationToken
        );

        await Assert.That(Ids(diagnostics)).IsEquivalentTo(["KRX016"]);
    }

    [Test]
    public async Task KRX016_Internal_Types_Are_Fine_In_A_Host(CancellationToken cancellationToken)
    {
        var diagnostics = await AnalyzeAsync<HandlerAnalyzer>(
            Ping + "internal interface IHidden { } public partial class H { private static string Handle(Ping request, IHidden hidden) => \"\"; }",
            cancellationToken,
            host: true
        );

        await Assert.That(Ids(diagnostics)).IsEmpty();
    }

    [Test]
    [Arguments(
        "internal static partial class H { private sealed record Secret : IRequest<int>; private static int Handle(Secret request) => 1; }",
        "'H.Secret' must be at least internal, because the handler 'H.Handle(H.Secret)' takes it and the host's generated mediator and AddKeryx(), outside the handler class, use it"
    )]
    [Arguments(
        "public sealed record Q : IRequest<int>; internal partial class H { private interface IHidden { } private static int Handle(Q request, IHidden hidden) => 1; }",
        "'H.IHidden' must be at least internal, because the handler injects it through parameter 'hidden' and the host's generated mediator and AddKeryx(), outside the handler class, use it"
    )]
    public async Task KRX016_Signature_Type_Narrower_Than_Internal_In_A_Host(string source, string message, CancellationToken cancellationToken)
    {
        // OQ-24: the host skips such a handler, so the analyzer must say why.
        var diagnostics = await AnalyzeAsync<HandlerAnalyzer>(source, cancellationToken, host: true);

        await Assert.That(Ids(diagnostics)).IsEquivalentTo(["KRX016"]);
        await Assert.That(Messages(diagnostics, "KRX016")).IsEquivalentTo([message]);
    }

    [Test]
    [Arguments("private static ValueTask<string?> Handle(Ping request) => default;")]
    [Arguments("private static string? Handle(Ping request) => null;")]
    public async Task KRX017_Nullability_Only_Difference(string handler, CancellationToken cancellationToken)
    {
        var diagnostics = await AnalyzeAsync<HandlerAnalyzer>(Ping + $"public static partial class H {{ {handler} }}", cancellationToken);

        await Assert.That(Ids(diagnostics)).IsEquivalentTo(["KRX017"]);
        await Assert.That(Messages(diagnostics, "KRX017"))
                    .IsEquivalentTo(["Handler 'H.Handle(Ping)' returns 'string?', but request 'Ping' responds with 'string'"]);
    }

    [Test]
    public async Task KRX017_Oblivious_Nullability_Matches(CancellationToken cancellationToken)
    {
        var diagnostics = await AnalyzeAsync<HandlerAnalyzer>(
            Ping + "#nullable disable\npublic static partial class H { private static ValueTask<string> Handle(Ping request) => default; }",
            cancellationToken
        );

        await Assert.That(Ids(diagnostics)).IsEmpty();
    }

    [Test]
    [Arguments("[FromKeyedServices] IServiceProvider services")]
    [Arguments("[FromKeyedServices(new[] { 1, 2 })] IServiceProvider services")]
    public async Task KRX018_Key_Is_Not_A_Constant(string parameter, CancellationToken cancellationToken)
    {
        var diagnostics = await AnalyzeAsync<HandlerAnalyzer>(
            Ping + $"public partial class H {{ private static string Handle(Ping request, {parameter}) => \"\"; }}",
            cancellationToken
        );

        await Assert.That(Ids(diagnostics)).IsEquivalentTo(["KRX018"]);
    }

    [Test]
    [Arguments("[FromKeyedServices(\"key\")] IServiceProvider services")]
    [Arguments("[FromKeyedServices(42)] IServiceProvider services")]
    [Arguments("[FromKeyedServices(typeof(Ping))] IServiceProvider services")]
    public async Task KRX018_Constant_Keys(string parameter, CancellationToken cancellationToken)
    {
        var diagnostics = await AnalyzeAsync<HandlerAnalyzer>(
            Ping + $"public partial class H {{ private static string Handle(Ping request, {parameter}) => \"\"; }}",
            cancellationToken
        );

        await Assert.That(Ids(diagnostics)).IsEmpty();
    }

    /// <summary>A library that declares a request, a stream request and a notification, for KRX023 (no handlers: KRX001 is its own).</summary>
    private const string MessagesLibrary = """
        namespace Messages;
        public sealed record Ping : Keryx.IRequest<string>;
        public sealed record Numbers : Keryx.IStreamRequest<int>;
        public sealed record Happened : Keryx.INotification;
        """;

    [Test]
    [Arguments(false, "private static string Handle(Messages.Ping request) => \"\";", "Ping")]
    [Arguments(false, "private static async IAsyncEnumerable<int> Handle(Messages.Numbers request) { yield return 1; await Task.Yield(); }", "Numbers")]
    [Arguments(true, "private static string Handle(Messages.Ping request) => \"\";", "Ping")]
    public async Task KRX023_Handler_Of_A_Request_Declared_In_Another_Assembly(
        bool host,
        string handler,
        string request,
        CancellationToken cancellationToken
    )
    {
        // A library and a host alike: a request's handler lives in the request's own assembly (decision 2026-11-26, KeryxContracts removed).
        var result = await ( host ? Builder.WithKeryxHost() : Builder )
                          .AddCompilationReferences(await CompileLibraryAsync("Messages", MessagesLibrary, cancellationToken))
                          .WithAnalyzer<HandlerAnalyzer>()
                          .AddSources(Usings + "public static partial class H { " + handler + " }")
                          .Build()
                          .GenerateAsync(cancellationToken);
        var diagnostics = result.AnalyzerResults[typeof(HandlerAnalyzer)].Diagnostics;

        await Assert.That(Ids(diagnostics)).IsEquivalentTo(["KRX023"]);
        await Assert.That(Messages(diagnostics, "KRX023"))
                    .IsEquivalentTo(
                         [
                             $"Handler 'H.Handle({request})' handles '{request}', which is declared in assembly 'Messages'; a request or stream request is handled in the assembly that declares it",
                         ]
                     );
        var diagnostic = diagnostics.Single();
        await Assert.That(diagnostic.Severity).IsEqualTo(Microsoft.CodeAnalysis.DiagnosticSeverity.Error);
        await Assert.That(diagnostic.Location.SourceTree!.GetText(cancellationToken).ToString(diagnostic.Location.SourceSpan)).IsEqualTo("request");
        await Assert.That(diagnostic.Descriptor.HelpLinkUri).IsEqualTo(Descriptors.HelpLinkBase + "krx023");
        // The handler generator skips the handler, as it does for every handler error: no partial, so no manifest entry either.
        await Assert.That(result.Results.Values.SelectMany(static r => r.SyntaxTrees).Where(static t => t.ToString().Contains("class H", StringComparison.Ordinal))).IsEmpty();
    }

    [Test]
    [Arguments("public sealed record Ping : IRequest<string>; public static partial class H { private static string Handle(Ping request) => \"\"; }")]
    [Arguments("public static partial class H { private static ValueTask Handle(Messages.Happened notification) => default; }")]
    [Arguments("public sealed record Local : Messages.IBase; public static partial class H { private static string Handle(Local request) => \"\"; }")]
    public async Task KRX023_Own_Requests_And_Notifications_From_Anywhere(string source, CancellationToken cancellationToken)
    {
        // Notifications are unaffected: a handler of a notification declared in another assembly is fine. A request declared here is fine
        // even when its request interface comes from another assembly.
        var result = await Builder
                          .AddCompilationReferences(await CompileLibraryAsync("Messages", MessagesLibrary + "public interface IBase : Keryx.IRequest<string> { }", cancellationToken))
                          .WithAnalyzer<HandlerAnalyzer>()
                          .AddSources(Usings + source)
                          .Build()
                          .GenerateAsync(cancellationToken);

        await Assert.That(Ids(result.AnalyzerResults[typeof(HandlerAnalyzer)].Diagnostics)).IsEmpty();
    }

    [Test]
    [Arguments(false, "public partial class H : IDisposable { public void Dispose() { } private static string Handle(Ping request) => \"\"; }", "System.IDisposable")]
    [Arguments(false, "public partial class H : IAsyncDisposable { public ValueTask DisposeAsync() => default; private static string Handle(Ping request, IServiceProvider services) => \"\"; }", "System.IAsyncDisposable")]
    [Arguments(false, "public interface IResource : IAsyncDisposable { } public partial class H : IResource { public ValueTask DisposeAsync() => default; private static ValueTask Handle(Rang notification) => default; }", "System.IAsyncDisposable")]
    [Arguments(true, "public partial class H : IDisposable { public void Dispose() { } private static string Handle(Ping request, IServiceProvider services) => \"\"; }", "System.IDisposable")]
    public async Task KRX025_Disposable_Handler_Class(bool host, string source, string disposable, CancellationToken cancellationToken)
    {
        // Directly or through another interface (a static handler's class has no base class, KRX007), with and without injected parameters,
        // in a library and in a host: Keryx never disposes the object of a static handler's class (owner decision 45). An instance handler
        // class may be disposable (owner decision 79; InstanceHandlerAnalyzerTests).
        var result = await ( host ? Builder.WithGenerator<HostGenerator>().WithKeryxHost() : Builder )
                          .WithAnalyzer<HandlerAnalyzer>()
                          .AddSources(Usings + Ping + "public sealed record Rang : INotification;\n" + source)
                          .Build()
                          .GenerateAsync(cancellationToken);
        var diagnostics = result.AnalyzerResults[typeof(HandlerAnalyzer)].Diagnostics;

        await Assert.That(Ids(diagnostics)).IsEquivalentTo(["KRX025"]);
        await Assert.That(Messages(diagnostics, "KRX025"))
                    .IsEquivalentTo(
                         [
                             $"Handler class 'H' implements '{disposable}'; a static handler's class is stateless and is never disposed, so inject the disposable service instead, or make 'Handle' an instance method (an instance handler class may be disposable)",
                         ]
                     );
        var diagnostic = diagnostics.Single();
        await Assert.That(diagnostic.Severity).IsEqualTo(DiagnosticSeverity.Error);
        await Assert.That(diagnostic.Location.SourceTree!.GetText(cancellationToken).ToString(diagnostic.Location.SourceSpan)).IsEqualTo("H");
        await Assert.That(diagnostic.Descriptor.HelpLinkUri).IsEqualTo(Descriptors.HelpLinkBase + "krx025");
        // The handler generator skips the handler, as it does for every handler error: no partial, so no manifest entry either.
        await Assert.That(result.Results.Values.SelectMany(static r => r.SyntaxTrees).Where(static t => t.ToString().Contains("partial class H", StringComparison.Ordinal))).IsEmpty();
        if (!host)
        {
            return;
        }

        // In a host the composer leaves the skipped handler out as well: KRX025 is the only error, so the generated code compiles (a
        // mediator that still called H's static entry, which was not generated, would fail with CS0117), and nothing dispatches Ping or
        // reaches H.
        await Assert.That(result.FinalDiagnostics.Where(static d => d.Severity == DiagnosticSeverity.Error).Select(static d => d.Id)).IsEquivalentTo(["KRX025"]);
        await Assert.That(result.Results[typeof(HostGenerator)].Diagnostics).IsEmpty();
        var mediator = TestSources.HostSource(result, HostEmitter.MediatorHintName);
        await Assert.That(mediator).DoesNotContain("global::H");
        await Assert.That(mediator).DoesNotContain("global::Ping");
    }

    [Test]
    [Arguments("public partial class H { private static string Handle(Ping request, IDisposable resource, IAsyncDisposable other) => \"\"; }")]
    [Arguments("public sealed class Resource : IDisposable { public void Dispose() { } } public partial class H { private static string Handle(Ping request, Resource resource) => \"\"; }")]
    [Arguments("public static partial class H { private static string Handle(Ping request) => \"\"; } public sealed class Helper : IDisposable { public void Dispose() { } }")]
    public async Task KRX025_Disposable_Services_Are_Fine(string source, CancellationToken cancellationToken)
    {
        // Injecting a disposable service is what KRX025 asks for: the container that created it disposes it.
        var diagnostics = await AnalyzeAsync<HandlerAnalyzer>(Ping + source, cancellationToken);

        await Assert.That(Ids(diagnostics)).IsEmpty();
    }

    [Test]
    [Arguments("public static partial class H { [HandlerOrder(1)] private static string Handle(Ping request) => \"\"; }")]
    [Arguments("public static class Helpers { [HandlerOrder(1)] public static void Run() { } }")]
    public async Task KRX040_HandlerOrder_Not_On_A_Notification_Handler(string source, CancellationToken cancellationToken)
    {
        var diagnostics = await AnalyzeAsync<HandlerAnalyzer>(Ping + source, cancellationToken);

        await Assert.That(Ids(diagnostics)).IsEquivalentTo(["KRX040"]);
    }

    [Test]
    public async Task KRX040_HandlerOrder_On_A_Notification_Handler(CancellationToken cancellationToken)
    {
        var diagnostics = await AnalyzeAsync<HandlerAnalyzer>(
            "public sealed record Placed : INotification; public static partial class H { [HandlerOrder(1)] private static ValueTask Handle(Placed e) => default; }",
            cancellationToken
        );

        await Assert.That(Ids(diagnostics)).IsEmpty();
    }

    [Test]
    public async Task Reports_Nothing_Below_CSharp_14(CancellationToken cancellationToken)
    {
        var diagnostics = await AnalyzeAsync<HandlerAnalyzer>(
            "public sealed class Ping : IRequest<string> { } public class H { public string Handle(Ping request) => \"\"; }",
            cancellationToken,
            Microsoft.CodeAnalysis.CSharp.LanguageVersion.CSharp13
        );

        await Assert.That(Ids(diagnostics)).IsEmpty();
    }

    [Test]
    public async Task Reports_Every_Rule_With_Its_Message(CancellationToken cancellationToken)
    {
        var result = await Builder
                          .WithAnalyzer<HandlerAnalyzer>()
                          .AddSources(
                               Usings + """
                               namespace Sample;

                               public sealed record Ping : IRequest<string>;
                               public sealed record Pong : IRequest<string>;
                               public interface IService { }
                               internal interface IHidden { }

                               public static class NotPartial
                               {
                                   internal partial class Handler
                                   {
                                       public Handler() { }
                                       public void InvokeAsync() { }
                                       public string Handle(Ping request, ref int value, IHidden hidden, [FromKeyedServices] IService service) => "";
                                   }
                               }

                               public static partial class Twice
                               {
                                   [HandlerOrder(1)]
                                   private static ValueTask<string?> Handle(Pong request, IService service) => default;
                                   private static int HandleAsync(Pong request, CancellationToken a, CancellationToken b) => 1;
                               }

                               public partial class Disposable : IDisposable
                               {
                                   public void Dispose() { }
                                   private static string Handle(Ping request) => "";
                               }

                               public sealed record Rang : INotification;

                               public partial class InvokeAsync : Exception
                               {
                                   private static ValueTask Handle(Rang notification) => default;
                               }

                               public static partial class Invoker
                               {
                                   private static ValueTask Handle(Rang notification, IService service) => default;
                               }

                               public static partial class Reserved
                               {
                                   public static int Invoker;
                                   private static ValueTask Handle(Rang notification, IService service) => default;
                               }

                               public sealed record Rung : INotification;

                               public partial class WithConstructor
                               {
                                   public WithConstructor() { }
                                   private static ValueTask Handle(Rung notification, IHidden hidden, [FromKeyedServices] IService service) => default;
                               }

                               public static partial class Ship
                               {
                                   public sealed record Command : IRequest;

                                   public sealed partial class Handler
                                   {
                                       public Handler(IService service) { }
                                       public Handler(IService service, IService other) { }
                                       private ValueTask Handle(Command request, CancellationToken cancellationToken) => default;
                                   }

                                   public sealed partial class Beside(CancellationToken token, IHidden hidden, [FromKeyedServices] IService service)
                                   {
                                       private ValueTask Handle() => default;
                                   }
                               }

                               public abstract class HandlerBase
                               {
                                   public void InvokeAsync() { }
                                   public required int Count { get; init; }
                               }

                               public sealed partial class OnRung : HandlerBase
                               {
                                   private ValueTask Handle(Rung notification) => default;
                               }

                               public sealed partial record Positional(IService Service)
                               {
                                   private ValueTask Handle(Rung notification) => default;
                               }

                               public partial class Hidden
                               {
                                   internal Hidden() { }
                                   private ValueTask Handle(Rung notification) => default;
                               }

                               public sealed partial class Stateful(IService service) : IDisposable
                               {
                                   private int _calls;
                                   public IService Service { get; set; } = service;
                                   public void Dispose() { }

                                   private ValueTask Handle(Rung notification)
                                   {
                                       _calls++;
                                       service = Service;
                                       return default;
                                   }
                               }
                               """
                           )
                          .Build()
                          .GenerateAsync(cancellationToken);

        await Verify(Sorted(result.AnalyzerResults[typeof(HandlerAnalyzer)].Diagnostics));
    }
}
