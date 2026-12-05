using System.Collections.Immutable;
using Keryx.Analyzers.Handlers;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Keryx.Analyzers.Diagnostics;

/// <summary>
///     KRX045 (a stream exception mapping that cannot be thrown) and KRX046 (a request mapping with no effect), on
///     <c>[StreamException]</c> and <c>[StreamException&lt;TException&gt;]</c>.
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class StreamExceptionAnalyzer : DiagnosticAnalyzer
{
    /// <inheritdoc />
    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics { get; } =
        [Descriptors.InvalidStreamException, Descriptors.UnusedStreamException];

    /// <inheritdoc />
    public override void Initialize(AnalysisContext context)
    {
        context.EnableConcurrentExecution();
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        context.RegisterCompilationStartAction(
            static startContext =>
            {
                if (!KeryxSymbols.SupportsLanguageVersion(startContext.Compilation)
                 || KeryxSymbols.Create(startContext.Compilation) is not { StreamExceptionAttribute: not null } symbols)
                {
                    return;
                }

                startContext.RegisterSymbolAction(symbolContext => Analyze(symbolContext, symbols), SymbolKind.NamedType);
            }
        );
    }

    private static void Analyze(SymbolAnalysisContext context, KeryxSymbols symbols)
    {
        var type = (INamedTypeSymbol)context.Symbol;
        var compilation = context.Compilation;

        // A mapping on a failure type is checked where the type is declared.
        if (KesultStreams.TypeMapping(type, symbols) is { } own && KesultStreams.Problem(own.Exception, type, type, compilation) is { } ownProblem)
        {
            Invalid(context, own, type, ownProblem, HandlerAnalysis.AttributeLocation(own.Attribute));
        }

        var kesult = KesultStreams.Response(type, symbols);
        var failures = kesult is null ? ImmutableArray<ITypeSymbol>.Empty : KesultStreams.Failures(kesult);
        var mapped = new List<ITypeSymbol>();
        foreach (var mapping in KesultStreams.RequestMappings(type, symbols))
        {
            var location = HandlerAnalysis.AttributeLocation(mapping.Attribute);
            if (mapping.Case is not { } failure || !failures.Contains(failure, SymbolEqualityComparer.Default))
            {
                context.ReportDiagnostic(
                    Diagnostic.Create(
                        Descriptors.UnusedStreamException,
                        location,
                        Display(type),
                        kesult is null
                            ? "it is not a request that responds with a Kesult stream"
                            : $"'{( mapping.Case is { } named ? Display(named) : "null" )}' is not a failure type of it"
                    )
                );
                continue;
            }

            if (mapped.Contains(failure, SymbolEqualityComparer.Default))
            {
                Invalid(context, mapping, failure, "the request maps the failure more than once", location);
                continue;
            }

            mapped.Add(failure);
            if (KesultStreams.Problem(mapping.Exception, failure, type, compilation) is { } problem)
            {
                Invalid(context, mapping, failure, problem, location);
            }
        }

        // A mapping on a failure type of a referenced assembly is checked against the request that throws it.
        foreach (var failure in failures)
        {
            if (!mapped.Contains(failure, SymbolEqualityComparer.Default)
             && !SymbolEqualityComparer.Default.Equals(failure.ContainingAssembly, compilation.Assembly)
             && KesultStreams.TypeMapping(failure, symbols) is { } mapping
             && KesultStreams.Problem(mapping.Exception, failure, type, compilation) is { } problem)
            {
                Invalid(context, mapping, failure, problem, type.Locations.FirstOrDefault());
            }
        }
    }

    private static void Invalid(SymbolAnalysisContext context, StreamExceptionMapping mapping, ITypeSymbol caseType, string problem, Location? location) =>
        context.ReportDiagnostic(
            Diagnostic.Create(
                Descriptors.InvalidStreamException,
                location,
                mapping.Exception is { } exception ? Display(exception) : "null",
                Display(caseType),
                problem
            )
        );

    private static string Display(ITypeSymbol type) => type.ToDisplayString(SymbolDisplayFormat.CSharpShortErrorMessageFormat);
}
