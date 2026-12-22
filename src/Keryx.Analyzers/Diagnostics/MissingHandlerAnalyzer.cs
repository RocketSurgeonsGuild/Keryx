using System.Collections.Concurrent;
using System.Collections.Immutable;
using Keryx.Analyzers.Handlers;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Keryx.Analyzers.Diagnostics;

/// <summary>
///     The handler-count rules. KRX001 (a request without a handler in its assembly, in every assembly, hosts included) is reported live, from
///     a symbol action on the request: the handlers it checks against are every <c>Handle</c> and <c>HandleAsync</c> method of the compilation,
///     found by name once per compilation (<see cref="Compilation.GetSymbolsWithName(Func{string, bool}, SymbolFilter, CancellationToken)" />),
///     so the IDE shows it without full-solution analysis. The same-assembly KRX005 (a request with more than one handler) is a compilation-end
///     diagnostic: it is reported on every handler, so it needs them all.
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class MissingHandlerAnalyzer : DiagnosticAnalyzer
{
    /// <inheritdoc />
    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics { get; } = [Descriptors.MissingHandler, Descriptors.DuplicateHandler];

    /// <inheritdoc />
    public override void Initialize(AnalysisContext context)
    {
        context.EnableConcurrentExecution();
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        context.RegisterCompilationStartAction(
            static startContext =>
            {
                if (!KeryxSymbols.SupportsLanguageVersion(startContext.Compilation) || KeryxSymbols.Create(startContext.Compilation) is not { } symbols)
                {
                    return;
                }

                var compilation = startContext.Compilation;
                var cancellationToken = startContext.CancellationToken;
                var handledRequests = new Lazy<HashSet<ITypeSymbol>>(
                    () => HandledRequests(compilation, symbols, cancellationToken),
                    LazyThreadSafetyMode.ExecutionAndPublication
                );
                var handlers = new ConcurrentBag<(ITypeSymbol Request, IMethodSymbol Handler)>();
                startContext.RegisterSymbolAction(
                    symbolContext => Analyze(symbolContext, (INamedTypeSymbol)symbolContext.Symbol, symbols, handledRequests, handlers),
                    SymbolKind.NamedType
                );
                startContext.RegisterCompilationEndAction(endContext => ReportDuplicates(endContext, handlers));
            }
        );
    }

    private static void Analyze(
        SymbolAnalysisContext context,
        INamedTypeSymbol type,
        KeryxSymbols symbols,
        Lazy<HashSet<ITypeSymbol>> handledRequests,
        ConcurrentBag<(ITypeSymbol Request, IMethodSymbol Handler)> handlers
    )
    {
        var messageType = MessageType.Classify(type, symbols);
        if (( messageType.IsRequest || messageType.IsStream ) && messageType.IsConcrete && !messageType.IsUnsupportedShape && !handledRequests.Value.Contains(type))
        {
            context.ReportDiagnostic(
                Diagnostic.Create(Descriptors.MissingHandler, type.Locations.FirstOrDefault(), type.ToDisplayString(SymbolDisplayFormat.CSharpShortErrorMessageFormat))
            );
        }

        foreach (var candidate in HandlerAnalysis.GetCandidates(type, symbols))
        {
            if (HandlerAnalysis.HandledRequest(candidate, symbols) is { } request)
            {
                handlers.Add((request.HandledOnce(symbols), candidate));
            }
        }
    }

    /// <summary>
    ///     Every request type some handler candidate of the compilation takes, the same candidates KRX005 counts (a candidate with a KRX002
    ///     or KRX003 problem still counts, so a broken handler is not also KRX001), and the requests a malformed instance handler beside them
    ///     covers (<see cref="HandlerAnalysis.RequestsCoveredBeside" />). Handler methods are named <c>Handle</c> or
    ///     <c>HandleAsync</c>, so the declaration table finds them without binding anything else.
    /// </summary>
    private static HashSet<ITypeSymbol> HandledRequests(Compilation compilation, KeryxSymbols symbols, CancellationToken cancellationToken)
    {
        var handled = new HashSet<ITypeSymbol>(SymbolEqualityComparer.Default);
        foreach (var symbol in compilation.GetSymbolsWithName(IsHandlerName, SymbolFilter.Member, cancellationToken))
        {
            if (symbol is not IMethodSymbol method || !HandlerAnalysis.IsCandidate(method, symbols))
            {
                continue;
            }

            if (HandlerAnalysis.HandledRequestType(method, symbols) is { } requestType)
            {
                handled.Add(requestType);
            }

            // Owner decision 75, OQ-101: an instance Handle in a class beside the requests that omits or mistypes the request is KRX003,
            // targeted at the method, instead of KRX001 on the requests its container nests.
            foreach (var covered in HandlerAnalysis.RequestsCoveredBeside(method, symbols))
            {
                handled.Add(covered);
            }
        }

        return handled;
    }

    private static bool IsHandlerName(string name) => name is HandlerAnalysis.HandleName or HandlerAnalysis.HandleAsyncName;

    private static void ReportDuplicates(CompilationAnalysisContext context, ConcurrentBag<(ITypeSymbol Request, IMethodSymbol Handler)> handlers)
    {
        foreach (var group in handlers.GroupBy(static h => MessageType.Identity(h.Request), StringComparer.Ordinal).Select(static g => g.ToArray()).Where(static g => g.Length > 1))
        {
            // The handlers of one received event may spell it differently (tuple element names), so the name does not depend on their order.
            var requestName = group.Select(static h => h.Request.ToDisplayString(SymbolDisplayFormat.CSharpShortErrorMessageFormat)).OrderBy(static n => n, StringComparer.Ordinal).First();
            var names = HandlerNames(group);
            foreach (var (_, handler) in group)
            {
                context.ReportDiagnostic(Diagnostic.Create(Descriptors.DuplicateHandler, handler.Locations.FirstOrDefault(), requestName, names));
            }
        }
    }

    private static string HandlerNames((ITypeSymbol Request, IMethodSymbol Handler)[] group)
    {
        var names = new string[group.Length];
        for (var i = 0; i < group.Length; i++)
        {
            var handler = group[i].Handler;
            names[i] = $"'{handler.ContainingType.ToDisplayString(SymbolDisplayFormat.CSharpShortErrorMessageFormat)}.{handler.Name}'";
        }

        Array.Sort(names, StringComparer.Ordinal);
        return string.Join(", ", names);
    }
}
