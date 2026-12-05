using Keryx.Analyzers.Diagnostics;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;
using Rocket.Surgery.Extensions.Testing.SourceGenerators;

namespace Keryx.Tests.Diagnostics;

/// <summary>
///     The compilation-wide rules: KRX001, KRX005 (same assembly), KRX021, KRX022 and KRX043, each with a positive and a negative case.
/// </summary>
[Timeout(ModuleInitializer.TestTimeout)]
public class CompilationRuleTests : AnalyzerTest
{
    [Test]
    [Arguments(false, "public sealed record Ping : IRequest<int>;")]
    [Arguments(false, "public sealed record Ping : IRequest<IAsyncEnumerable<int>>;")]
    [Arguments(false, "public static partial class Outer { public sealed record Ping : IRequest; }")]
    [Arguments(true, "public sealed record Ping : IRequest<int>;")]
    [Arguments(true, "public sealed record Ping : IRequest<IAsyncEnumerable<int>>;")]
    public async Task KRX001_Request_Without_Handler(bool host, string source, CancellationToken cancellationToken)
    {
        var diagnostics = await AnalyzeAsync<MissingHandlerAnalyzer>(source, cancellationToken, host: host);

        await Assert.That(Ids(diagnostics)).IsEquivalentTo(["KRX001"]);
        // Reported live: the IDE shows it without full-solution analysis.
        await Assert.That(diagnostics[0].Descriptor.CustomTags).DoesNotContain(WellKnownDiagnosticTags.CompilationEnd);
    }

    [Test]
    [Arguments("", true)]
    [Arguments("public partial class Handlers { private static int Handle(Outer.Ping request) => 1; }", false)]
    [Arguments("public partial class Handlers { private static ValueTask<int> HandleAsync(Outer.Ping request) => default; }", false)]
    // A broken candidate (KRX002) still counts, so the request is not also KRX001.
    [Arguments("public class Handlers { public int Handle(Outer.Ping request) => 1; }", false)]
    // Handle methods that take something else do not count.
    [Arguments("public partial class Handlers { private static int Handle(int request) => 1; }", true)]
    public async Task KRX001_Is_Reported_From_The_Request_Document_Alone(string handlerSource, bool reported, CancellationToken cancellationToken)
    {
        // The IDE analyses one document at a time and runs no compilation-end action there: KRX001 must come from the request's document,
        // whichever document holds the handler.
        var requestTree = CSharpSyntaxTree.ParseText(
            Usings + "public partial class Outer { public sealed record Ping : IRequest<int>; }",
            new CSharpParseOptions(LanguageVersion.Latest),
            "Request.cs",
            cancellationToken: cancellationToken
        );
        var handlerTree = CSharpSyntaxTree.ParseText(Usings + handlerSource, new CSharpParseOptions(LanguageVersion.Latest), "Handler.cs", cancellationToken: cancellationToken);
        var compilation = CSharpCompilation.Create(
            "Sample",
            [requestTree, handlerTree],
            [
                .. TestReferences.Framework,
                TestReferences.ComponentModel,
                MetadataReference.CreateFromFile(typeof(IRequest).Assembly.Location),
                MetadataReference.CreateFromFile(typeof(Microsoft.Extensions.DependencyInjection.FromKeyedServicesAttribute).Assembly.Location),
            ],
            new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary, nullableContextOptions: NullableContextOptions.Enable)
        );
        var analyzers = compilation.WithAnalyzers([new MissingHandlerAnalyzer()]);

        var diagnostics = await analyzers.GetAnalyzerSemanticDiagnosticsAsync(compilation.GetSemanticModel(requestTree), filterSpan: null, cancellationToken);

        await Assert.That(Ids(diagnostics)).IsEquivalentTo(reported ? (string[])["KRX001"] : []);
    }

    [Test]
    [Arguments(false, "public sealed record Ping : IRequest<int>; public static partial class H { private static int Handle(Ping p) => 1; }")]
    [Arguments(false, "public sealed record Ping : IRequest<int>; public class Broken { public string Handle(Ping p) => \"\"; }")]
    [Arguments(true, "public sealed record Ping : IRequest<int>; public static partial class H { private static int Handle(Ping p) => 1; }")]
    [Arguments(false, "public abstract record Base : IRequest<int>; public interface IQuery : IRequest<int> { }")]
    [Arguments(false, "public sealed record Happened : INotification;")]
    public async Task KRX001_Handled_Or_Not_Required(bool host, string source, CancellationToken cancellationToken)
    {
        var diagnostics = await AnalyzeAsync<MissingHandlerAnalyzer>(source, cancellationToken, host: host);

        await Assert.That(Ids(diagnostics)).IsEmpty();
    }

    [Test]
    public async Task KRX005_Two_Handlers_For_One_Request(CancellationToken cancellationToken)
    {
        var diagnostics = await AnalyzeAsync<MissingHandlerAnalyzer>(
            """
            public sealed record Ping : IRequest<int>;
            public static partial class First { private static int Handle(Ping p) => 1; }
            public static partial class Second { private static int Handle(Ping p) => 2; }
            """,
            cancellationToken
        );

        await Assert.That(Ids(diagnostics)).IsEquivalentTo(["KRX005", "KRX005"]);
        await Assert.That(Messages(diagnostics, "KRX005").Distinct())
                    .IsEquivalentTo(["Request type 'Ping' has more than one handler in this assembly: 'First.Handle', 'Second.Handle'"]);
    }

    [Test]
    public async Task KRX005_Notifications_May_Have_Many_Handlers(CancellationToken cancellationToken)
    {
        var diagnostics = await AnalyzeAsync<MissingHandlerAnalyzer>(
            """
            public sealed record Placed : INotification;
            public static partial class First { private static ValueTask Handle(Placed p) => default; }
            public static partial class Second { private static ValueTask Handle(Placed p) => default; }
            """,
            cancellationToken
        );

        await Assert.That(Ids(diagnostics)).IsEmpty();
    }

    [Test]
    [Arguments("sender.Send(new Ping())")]
    [Arguments("mediator.Send(new Ping())")]
    [Arguments("sender.Stream(new Numbers())")]
    public async Task KRX021_Struct_Request_Through_ISender(string call, CancellationToken cancellationToken)
    {
        var diagnostics = await AnalyzeAsync<StructRequestAnalyzer>(
            $$"""
            public readonly record struct Ping : IRequest<int>;
            public readonly record struct Numbers : IRequest<IAsyncEnumerable<int>>;
            public static class Caller
            {
                public static object Run(ISender sender, IMediator mediator) => {{call}};
            }
            """,
            cancellationToken
        );

        await Assert.That(Ids(diagnostics)).IsEquivalentTo(["KRX021"]);
    }

    [Test]
    public async Task KRX021_Class_Request_Through_ISender(CancellationToken cancellationToken)
    {
        var diagnostics = await AnalyzeAsync<StructRequestAnalyzer>(
            """
            public sealed record Ping : IRequest<int>;
            public static class Caller
            {
                public static ValueTask<int> Run(ISender sender) => sender.Send(new Ping());
            }
            """,
            cancellationToken
        );

        await Assert.That(Ids(diagnostics)).IsEmpty();
    }

    [Test]
    public async Task KRX022_Below_CSharp_14(CancellationToken cancellationToken)
    {
        var diagnostics = await AnalyzeAsync<LanguageVersionAnalyzer>("public sealed class Ping : IRequest<int> { }", cancellationToken, LanguageVersion.CSharp13);

        await Assert.That(Ids(diagnostics)).IsEquivalentTo(["KRX022"]);
        await Assert.That(Messages(diagnostics, "KRX022"))
                    .IsEquivalentTo(
                         [
                             "This project compiles with C# 13.0, but Keryx needs C# 14 or later; remove the LangVersion setting (the Keryx package then defaults it to 'latest') or set it to 14 or later",
                         ]
                     );
    }

    [Test]
    [Arguments(LanguageVersion.CSharp14)]
    [Arguments(LanguageVersion.Latest)]
    public async Task KRX022_CSharp_14_Or_Later(LanguageVersion languageVersion, CancellationToken cancellationToken)
    {
        var diagnostics = await AnalyzeAsync<LanguageVersionAnalyzer>("public sealed class Ping : IRequest<int> { }", cancellationToken, languageVersion);

        await Assert.That(Ids(diagnostics)).IsEmpty();
    }

    [Test]
    [Arguments(LanguageVersion.CSharp13, true)]
    [Arguments(LanguageVersion.CSharp14, false)]
    [Arguments(LanguageVersion.Latest, false)]
    public async Task KRX022_In_A_NetStandard_Library(LanguageVersion languageVersion, bool reported, CancellationToken cancellationToken)
    {
        // A netstandard2.0 contracts or handler library: compiled against the netstandard2.0 Keryx.dll, where the language floor is the same.
        var result = await GeneratorTestContextBuilder.CreateWithoutDefaultReferences()
                                                      .WithAssemblyLoadContext(AssemblyLoadContext)
                                                      .WithProjectName("Sample.Contracts")
                                                      .AddReferences(TestReferences.Framework)
                                                      .AddReferences(TestReferences.KeryxNetStandard)
                                                      .WithLanguageVersion(languageVersion)
                                                      .WithAnalyzer<LanguageVersionAnalyzer>()
                                                      .AddSources("public sealed class Ping : Keryx.IRequest<int> { }")
                                                      .Build()
                                                      .GenerateAsync(cancellationToken);
        var diagnostics = result.AnalyzerResults[typeof(LanguageVersionAnalyzer)].Diagnostics;

        await Assert.That(Ids(diagnostics)).IsEquivalentTo(reported ? (string[])["KRX022"] : []);
    }

    [Test]
    public async Task KRX022_Is_The_Only_Keryx_Error_Below_CSharp_14(CancellationToken cancellationToken)
    {
        var result = await Builder
                          .WithLanguageVersion(LanguageVersion.CSharp13)
                          .WithAnalyzer<LanguageVersionAnalyzer>()
                          .WithAnalyzer<HandlerAnalyzer>()
                          .WithAnalyzer<MessageTypeAnalyzer>()
                          .WithAnalyzer<MissingHandlerAnalyzer>()
                          .WithAnalyzer<StructRequestAnalyzer>()
                          .WithAnalyzer<HostOnlyAttributeAnalyzer>()
                          .AddSources(
                               """
                               using Keryx;
                               [assembly: ExcludeHandler(typeof(Ping))]
                               public sealed class Ping : IRequest<int> { }
                               public sealed class Both : IRequest<int>, INotification { }
                               public class Handler { public string Handle(Ping request) => ""; }
                               """
                           )
                          .Build()
                          .GenerateAsync(cancellationToken);

        var ids = result.AnalyzerResults.Values.SelectMany(static r => r.Diagnostics).Select(static d => d.Id).ToArray();
        await Assert.That(ids).IsEquivalentTo(["KRX022"]);
        await Assert.That(result.Results.Values.Single().SyntaxTrees).IsEmpty();
    }

    [Test]
    [Arguments("ExcludeHandler(typeof(Ping))", "ExcludeHandler", null)]
    [Arguments("ExcludeBehavior(typeof(Ping))", "ExcludeBehavior", null)]
    [Arguments("ExcludeHandler(typeof(Ping))", "ExcludeHandler", false)]
    [Arguments("ExcludeBehavior(typeof(Ping))", "ExcludeBehavior", false)]
    public async Task KRX043_Host_Only_Attribute_Outside_A_Host(string attribute, string name, bool? keryxHost, CancellationToken cancellationToken)
    {
        // A library (KeryxHost false, the default for a class library, or unset without the Keryx build files) is not a host, so the
        // attribute has no effect (OQ-54).
        var diagnostics = await AnalyzeAsync<HostOnlyAttributeAnalyzer>(
            $"[assembly: {attribute}]\npublic sealed record Ping : IRequest<int>;",
            cancellationToken,
            host: keryxHost
        );

        await Assert.That(Ids(diagnostics)).IsEquivalentTo(["KRX043"]);
        await Assert.That(Messages(diagnostics, "KRX043"))
                    .IsEquivalentTo([$"[assembly: {name}] has no effect, because this assembly is not a host (its KeryxHost MSBuild property is not true)"]);
        var diagnostic = diagnostics.Single();
        await Assert.That(diagnostic.Severity).IsEqualTo(DiagnosticSeverity.Warning);
        await Assert.That(diagnostic.Location.SourceTree!.GetText(cancellationToken).ToString(diagnostic.Location.SourceSpan)).IsEqualTo(attribute);
        await Assert.That(diagnostic.Descriptor.HelpLinkUri).IsEqualTo(Descriptors.HelpLinkBase + "krx043");
    }

    [Test]
    public async Task KRX043_Not_Reported_In_A_Host(CancellationToken cancellationToken)
    {
        var diagnostics = await AnalyzeAsync<HostOnlyAttributeAnalyzer>(
            """
            [assembly: ExcludeHandler(typeof(Ping))]
            [assembly: ExcludeBehavior(typeof(Ping))]
            public sealed record Ping : IRequest<int>;
            """,
            cancellationToken,
            host: true
        );

        await Assert.That(Ids(diagnostics)).IsEmpty();
    }

    [Test]
    public async Task KRX043_Reports_Each_Attribute(CancellationToken cancellationToken)
    {
        var diagnostics = await AnalyzeAsync<HostOnlyAttributeAnalyzer>(
            """
            [assembly: ExcludeHandler(typeof(Ping))]
            [assembly: ExcludeBehavior(typeof(Pong))]
            [assembly: ExcludeHandler(typeof(Pong)), ExcludeBehavior(typeof(Ping))]
            [assembly: System.Reflection.AssemblyMetadata("a", "b")]
            public sealed record Ping : IRequest<int>;
            public sealed record Pong : IRequest<int>;
            """,
            cancellationToken
        );

        await Assert.That(Ids(diagnostics)).IsEquivalentTo(["KRX043", "KRX043", "KRX043", "KRX043"]);
    }
}
