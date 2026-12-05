using System.Collections.Immutable;
using Keryx.Analyzers.Handlers;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Operations;

namespace Keryx.Analyzers.Diagnostics;

/// <summary>
///     KRX044: a stream request passed to a <c>Send</c> of an <c>ISender</c> (also through <c>IMediator</c> or the host's mediator), or to
///     <c>SendFull</c>. Reported on the invocation.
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
        int request;
        if (method.Name == "Send"
         && ( SymbolEqualityComparer.Default.Equals(method.ContainingType, sender)
            || method.ContainingType.AllInterfaces.Contains(sender, SymbolEqualityComparer.Default) ))
        {
            request = 0;
        }
        else if (method.Name == "SendFull" && SymbolEqualityComparer.Default.Equals(method.ContainingType, symbols.KesultExtensions))
        {
            // The extension in its static form takes the sender first; in its reduced form the sender is the receiver.
            request = method.ReducedFrom is null ? 1 : 0;
        }
        else
        {
            return;
        }

        if (method.Parameters.Length <= request
         || method.Parameters[request].Type is not INamedTypeSymbol parameter
         || !SymbolEqualityComparer.Default.Equals(parameter.OriginalDefinition, symbols.RequestOfT))
        {
            return;
        }

        var response = parameter.TypeArguments[0];
        if (MessageType.StreamItem(response, symbols) is null)
        {
            return;
        }

        var argument = invocation.Arguments.FirstOrDefault(a => a.Parameter?.Ordinal == request)?.Value;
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
