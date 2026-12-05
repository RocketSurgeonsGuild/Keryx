using System.Collections.Immutable;
using Keryx.Analyzers.Handlers;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Operations;

namespace Keryx.Analyzers.Diagnostics;

/// <summary>
///     KRX044: a stream request passed to <c>Send</c> of an <c>ISender</c>
///     (also through <c>IMediator</c> or the host's mediator). Reported on the invocation.
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class StreamSendAnalyzer : DiagnosticAnalyzer
{
    /// <inheritdoc />
    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics { get; } = [Descriptors.StreamRequestSent];

    /// <inheritdoc />
    public override void Initialize(AnalysisContext context)
    {
        context.EnableConcurrentExecution();
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        context.RegisterCompilationStartAction(
            static startContext =>
            {
                if (!KeryxSymbols.SupportsLanguageVersion(startContext.Compilation)
                 || KeryxSymbols.Create(startContext.Compilation) is not { Sender: { } sender } symbols)
                {
                    return;
                }

                startContext.RegisterOperationAction(operationContext => Analyze(operationContext, sender, symbols), OperationKind.Invocation);
            }
        );
    }

    private static void Analyze(OperationAnalysisContext context, INamedTypeSymbol sender, KeryxSymbols symbols)
    {
        var invocation = (IInvocationOperation)context.Operation;
        var method = invocation.TargetMethod;
        if (method is not { Name: "Send", TypeArguments: [var response], Parameters: [{ Type: INamedTypeSymbol parameter }, ..] }
         || !SymbolEqualityComparer.Default.Equals(parameter.OriginalDefinition, symbols.RequestOfT)
         || !( SymbolEqualityComparer.Default.Equals(method.ContainingType, sender)
            || method.ContainingType.AllInterfaces.Contains(sender, SymbolEqualityComparer.Default) ))
        {
            return;
        }

        if (MessageType.StreamItem(response, symbols) is null)
        {
            return;
        }

        var argument = invocation.Arguments.FirstOrDefault(static a => a.Parameter?.Ordinal == 0)?.Value;
        while (argument is IConversionOperation conversion)
        {
            argument = conversion.Operand;
        }

        context.ReportDiagnostic(
            Diagnostic.Create(
                Descriptors.StreamRequestSent,
                invocation.Syntax.GetLocation(),
                ( argument?.Type ?? parameter ).ToDisplayString(SymbolDisplayFormat.CSharpShortErrorMessageFormat),
                response.ToDisplayString(SymbolDisplayFormat.CSharpShortErrorMessageFormat)
            )
        );
    }
}
