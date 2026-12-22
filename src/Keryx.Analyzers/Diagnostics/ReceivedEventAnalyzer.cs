using System.Collections.Immutable;
using Keryx.Analyzers.Handlers;
using Keryx.Analyzers.Hosts;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Operations;

namespace Keryx.Analyzers.Diagnostics;

/// <summary>
///     KRX030 for a received event a host sends without a handler (ADR 0001, Received events). <c>Received&lt;TEvent, TResponse&gt;</c> has no
///     declaration of its own to report on, as a request has, and only a host knows every handler, so it is reported where the host sends it.
///     The analyzer reads the host's generated mediator, which has a typed <c>Send</c> for every received event the host composed, and it reads
///     generated code too, so a sender another generator wrote (an event host, for one) is checked like one written by hand.
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class ReceivedEventAnalyzer : DiagnosticAnalyzer
{
    private const string SendName = "Send";

    /// <inheritdoc />
    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics { get; } = [Descriptors.UnhandledRequestInHost];

    /// <inheritdoc />
    public override void Initialize(AnalysisContext context)
    {
        context.EnableConcurrentExecution();
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.Analyze | GeneratedCodeAnalysisFlags.ReportDiagnostics);
        context.RegisterCompilationStartAction(
            static startContext =>
            {
                if (!KeryxSymbols.SupportsLanguageVersion(startContext.Compilation)
                 || !KeryxBuildProperties.IsHost(startContext.Options.AnalyzerConfigOptionsProvider.GlobalOptions)
                 || KeryxSymbols.Create(startContext.Compilation) is not { Sender: { } sender } symbols
                 // Without a mediator the host generated nothing (KRX031, for one), which has an error of its own.
                 || Mediator(symbols, sender, startContext.CancellationToken) is not { } mediator)
                {
                    return;
                }

                var composed = new Lazy<HashSet<string>>(() => Composed(mediator, symbols), LazyThreadSafetyMode.ExecutionAndPublication);
                startContext.RegisterOperationAction(operationContext => Analyze(operationContext, sender, mediator, composed, symbols), OperationKind.Invocation);
            }
        );
    }

    private static void Analyze(OperationAnalysisContext context, INamedTypeSymbol sender, INamedTypeSymbol mediator, Lazy<HashSet<string>> composed, KeryxSymbols symbols)
    {
        var invocation = (IInvocationOperation)context.Operation;
        var method = invocation.TargetMethod;
        if (method.Name != SendName
         || !( SymbolEqualityComparer.Default.Equals(method.ContainingType, sender) || SymbolEqualityComparer.Default.Equals(method.ContainingType, mediator) )
         || invocation.Arguments.FirstOrDefault(static a => a.Parameter?.Ordinal == 0) is not { } argument)
        {
            return;
        }

        var value = argument.Value;
        while (value is IConversionOperation { OperatorMethod: null } conversion)
        {
            value = conversion.Operand;
        }

        // A sender that is generic in the event or the response is not checked: only the code that closes it knows the request.
        if (value.Type is not { } type
         || !KeryxSymbols.Is(type, symbols.ReceivedOfResponse)
         || MessageType.Classify(type, symbols) is not { IsReceived: true, IsUnsupportedShape: false } request
         || HostComposer.FirstError(type) is not null
         || composed.Value.Contains(MessageType.Identity(type))
         || IsHandledWithAnError(request, symbols, context.CancellationToken))
        {
            return;
        }

        context.ReportDiagnostic(
            Diagnostic.Create(
                Descriptors.UnhandledRequestInHost,
                argument.Syntax.GetLocation(),
                type.ToDisplayString(SymbolDisplayFormat.CSharpShortErrorMessageFormat)
            )
        );
    }

    /// <summary>The mediator the host generator wrote into the compilation.</summary>
    private static INamedTypeSymbol? Mediator(KeryxSymbols symbols, INamedTypeSymbol sender, CancellationToken cancellationToken) =>
        symbols.Compilation.GetSymbolsWithName(HandlerExclusions.MediatorName, SymbolFilter.Type, cancellationToken)
               .OfType<INamedTypeSymbol>()
               .FirstOrDefault(t => t.AllInterfaces.Contains(sender, SymbolEqualityComparer.Default));

    /// <summary>The received events the mediator has a typed <c>Send</c> for: those the host composed.</summary>
    private static HashSet<string> Composed(INamedTypeSymbol mediator, KeryxSymbols symbols) =>
        new(
            mediator.GetMembers(SendName)
                    .OfType<IMethodSymbol>()
                    .Where(m => m.Parameters.Length > 0 && KeryxSymbols.Is(m.Parameters[0].Type, symbols.ReceivedOfResponse))
                    .Select(static m => MessageType.Identity(m.Parameters[0].Type)),
            StringComparer.Ordinal
        );

    /// <summary>
    ///     Whether a handler of the request exists that the host did not compose, so it has an error already and the request does not get a
    ///     second one: the host's own that breaks a rule (KRX002, for one), or one among several of the event (KRX005) or one whose types the
    ///     host cannot resolve (KRX034) in a referenced assembly. Read only for a request the host did not compose.
    /// </summary>
    private static bool IsHandledWithAnError(MessageType request, KeryxSymbols symbols, CancellationToken cancellationToken)
    {
        foreach (var symbol in symbols.Compilation.GetSymbolsWithName(static name => name is HandlerAnalysis.HandleName or HandlerAnalysis.HandleAsyncName, SymbolFilter.Member, cancellationToken))
        {
            if (symbol is IMethodSymbol method
             && HandlerAnalysis.IsCandidate(method, symbols)
             && HandlerAnalysis.HandledRequest(method, symbols) is { ReceivedEvent: { } receivedEvent } handled
             && MessageType.Identity(receivedEvent) == MessageType.Identity(request.ReceivedEvent!)
             && ( handled.ResponseType is null || MessageType.Identity(handled.Type) == MessageType.Identity(request.Type) ))
            {
                return true;
            }
        }

        // The handlers this host excludes, and those a referenced host does.
        var excluded = new HashSet<KeryxTypeReference>(HandlerExclusions.Of(symbols.Compilation, symbols).Select(static e => e.Class));
        foreach (var assembly in symbols.Compilation.SourceModule.ReferencedAssemblySymbols)
        {
            excluded.UnionWith(HandlerExclusions.OfReferencedHost(assembly, symbols));
        }

        foreach (var assembly in symbols.Compilation.SourceModule.ReferencedAssemblySymbols)
        {
            if (assembly.GetAttributes().Any(a => KeryxSymbols.IsAttribute(a, symbols.KeryxManifestAttribute)) && Handles(assembly.GlobalNamespace))
            {
                return true;
            }
        }

        return false;

        bool Handles(INamespaceOrTypeSymbol container)
        {
            cancellationToken.ThrowIfCancellationRequested();
            foreach (var member in container.GetMembers())
            {
                if (member is not INamespaceOrTypeSymbol nested)
                {
                    continue;
                }

                if (nested is INamedTypeSymbol type
                 && type.GetAttributes().FirstOrDefault(a => KeryxSymbols.IsAttribute(a, symbols.KeryxHandlerAttribute)) is { ConstructorArguments: [{ Value: ITypeSymbol target }, ..] }
                 && MessageType.Identity(target) == MessageType.Identity(request.Type)
                 && !excluded.Contains(ReferenceScan.Reference(type))
                 && !( HandlerAnalysis.IsStaticContainerInvoker(type) && excluded.Contains(ReferenceScan.Reference(type.ContainingType)) ))
                {
                    return true;
                }

                if (Handles(nested))
                {
                    return true;
                }
            }

            return false;
        }
    }
}
