using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

namespace Keryx.Analyzers;

/// <summary>
///     The Keryx and framework symbols one compilation resolves, looked up by metadata name (<see cref="KnownTypeNames" />,
///     <see cref="WellKnownTypeNames" />). Never cached in an incremental model: it holds symbols.
/// </summary>
internal sealed class KeryxSymbols
{
    /// <summary>
    ///     The language version Keryx needs (KRX022).
    /// </summary>
    public const LanguageVersion MinimumLanguageVersion = LanguageVersion.CSharp14;

    private readonly ImmutableArray<INamedTypeSymbol> _kesults;

    private KeryxSymbols(Compilation compilation, INamedTypeSymbol requestOfT, INamedTypeSymbol notification)
    {
        Compilation = compilation;
        RequestOfT = requestOfT;
        Notification = notification;
        Request = compilation.GetTypeByMetadataName(KnownTypeNames.IRequest);
        Sender = compilation.GetTypeByMetadataName(KnownTypeNames.ISender);
        BehaviorAttribute = compilation.GetTypeByMetadataName(KnownTypeNames.BehaviorAttribute);
        GlobalBehaviorAttribute = compilation.GetTypeByMetadataName(KnownTypeNames.GlobalBehaviorAttribute);
        HandlerOrderAttribute = compilation.GetTypeByMetadataName(KnownTypeNames.HandlerOrderAttribute);
        PublishStrategyAttribute = compilation.GetTypeByMetadataName(KnownTypeNames.PublishStrategyAttribute);
        KeryxManifestAttribute = compilation.GetTypeByMetadataName(KnownTypeNames.KeryxManifestAttribute);
        BehaviorOrderAttribute = compilation.GetTypeByMetadataName(KnownTypeNames.BehaviorOrderAttribute);
        RunsAfterAttribute = compilation.GetTypeByMetadataName(KnownTypeNames.RunsAfterAttribute);
        RunsBeforeAttribute = compilation.GetTypeByMetadataName(KnownTypeNames.RunsBeforeAttribute);
        ExcludeBehaviorAttribute = compilation.GetTypeByMetadataName(KnownTypeNames.ExcludeBehaviorAttribute);
        ExcludeHandlerAttribute = compilation.GetTypeByMetadataName(KnownTypeNames.ExcludeHandlerAttribute);
        KeryxHandlerAttribute = compilation.GetTypeByMetadataName(KnownTypeNames.KeryxHandlerAttribute);
        RequestBehaviorAttribute = compilation.GetTypeByMetadataName(KnownTypeNames.RequestBehaviorAttribute);
        StreamBehaviorAttribute = compilation.GetTypeByMetadataName(KnownTypeNames.StreamBehaviorAttribute);
        NotificationBehaviorAttribute = compilation.GetTypeByMetadataName(KnownTypeNames.NotificationBehaviorAttribute);
        NextOfT = compilation.GetTypeByMetadataName(KnownTypeNames.INextOfT);
        Next = compilation.GetTypeByMetadataName(KnownTypeNames.INext);
        StreamNext = compilation.GetTypeByMetadataName(KnownTypeNames.IStreamNext);
        CancellationToken = compilation.GetTypeByMetadataName(WellKnownTypeNames.CancellationToken);
        Task = compilation.GetTypeByMetadataName(WellKnownTypeNames.Task);
        TaskOfT = compilation.GetTypeByMetadataName(WellKnownTypeNames.TaskOfT);
        ValueTask = compilation.GetTypeByMetadataName(WellKnownTypeNames.ValueTask);
        ValueTaskOfT = compilation.GetTypeByMetadataName(WellKnownTypeNames.ValueTaskOfT);
        AsyncEnumerableOfT = compilation.GetTypeByMetadataName(WellKnownTypeNames.IAsyncEnumerableOfT);
        KesultExceptionAttribute = compilation.GetTypeByMetadataName(KnownTypeNames.KesultExceptionAttribute);
        KesultExceptionAttributeOfT = compilation.GetTypeByMetadataName(KnownTypeNames.KesultExceptionAttributeOfT);
        _kesults = [.. KnownTypeNames.Kesults.Select(compilation.GetTypeByMetadataName).OfType<INamedTypeSymbol>()];
    }

    public Compilation Compilation { get; }
    public INamedTypeSymbol RequestOfT { get; }
    public INamedTypeSymbol Notification { get; }

    /// <summary>The non-generic <c>IRequest</c>: a request with no response.</summary>
    public INamedTypeSymbol? Request { get; }

    public INamedTypeSymbol? Sender { get; }
    public INamedTypeSymbol? BehaviorAttribute { get; }
    public INamedTypeSymbol? GlobalBehaviorAttribute { get; }
    public INamedTypeSymbol? HandlerOrderAttribute { get; }
    public INamedTypeSymbol? PublishStrategyAttribute { get; }
    public INamedTypeSymbol? KeryxManifestAttribute { get; }
    public INamedTypeSymbol? BehaviorOrderAttribute { get; }
    public INamedTypeSymbol? RunsAfterAttribute { get; }
    public INamedTypeSymbol? RunsBeforeAttribute { get; }
    public INamedTypeSymbol? ExcludeBehaviorAttribute { get; }
    public INamedTypeSymbol? ExcludeHandlerAttribute { get; }
    public INamedTypeSymbol? KeryxHandlerAttribute { get; }
    public INamedTypeSymbol? RequestBehaviorAttribute { get; }
    public INamedTypeSymbol? StreamBehaviorAttribute { get; }
    public INamedTypeSymbol? NotificationBehaviorAttribute { get; }
    public INamedTypeSymbol? NextOfT { get; }
    public INamedTypeSymbol? Next { get; }
    public INamedTypeSymbol? StreamNext { get; }
    public INamedTypeSymbol? CancellationToken { get; }
    public INamedTypeSymbol? Task { get; }
    public INamedTypeSymbol? TaskOfT { get; }
    public INamedTypeSymbol? ValueTask { get; }
    public INamedTypeSymbol? ValueTaskOfT { get; }
    public INamedTypeSymbol? AsyncEnumerableOfT { get; }
    public INamedTypeSymbol? KesultExtensions => Compilation.GetTypeByMetadataName(KnownTypeNames.KesultExtensions);
    public INamedTypeSymbol? KesultExceptionAttribute { get; }
    public INamedTypeSymbol? KesultExceptionAttributeOfT { get; }

    /// <summary>The <c>Kesult</c> type when <paramref name="type" /> closes one of them, else <see langword="null" />.</summary>
    public INamedTypeSymbol? AsKesult(ITypeSymbol? type) =>
        type is INamedTypeSymbol { Name: "Kesult" } named && _kesults.Contains(named.OriginalDefinition, SymbolEqualityComparer.Default) ? named : null;

    /// <summary>
    ///     Resolves the symbols, or returns <see langword="null" /> when the compilation does not reference Keryx.
    /// </summary>
    public static KeryxSymbols? Create(Compilation compilation) =>
        compilation.GetTypeByMetadataName(KnownTypeNames.IRequestOfT) is { } requestOfT
     && compilation.GetTypeByMetadataName(KnownTypeNames.INotification) is { } notification
            ? new(compilation, requestOfT, notification)
            : null;

    /// <summary>
    ///     Whether the compilation's language version is at least <see cref="MinimumLanguageVersion" />.
    /// </summary>
    public static bool SupportsLanguageVersion(Compilation compilation) =>
        compilation is not CSharpCompilation csharp || csharp.LanguageVersion >= MinimumLanguageVersion;

    public bool IsCancellationToken(ITypeSymbol type) => SymbolEqualityComparer.Default.Equals(type, CancellationToken);

    public static bool Is(ITypeSymbol? type, INamedTypeSymbol? definition) =>
        type is INamedTypeSymbol named && definition is not null && SymbolEqualityComparer.Default.Equals(named.OriginalDefinition, definition);

    /// <summary>
    ///     Whether the attribute is one of the given Keryx attribute.
    /// </summary>
    public static bool IsAttribute(AttributeData attribute, INamedTypeSymbol? attributeType) =>
        attributeType is not null && SymbolEqualityComparer.Default.Equals(attribute.AttributeClass, attributeType);

    /// <summary>
    ///     Whether a member was emitted by a Keryx generator (<c>[GeneratedCode("Keryx", ...)]</c>), so the rules on user members skip it.
    /// </summary>
    public static bool IsKeryxGenerated(ISymbol member) =>
        member.GetAttributes()
              .Any(static a => a.AttributeClass?.ToDisplayString() == WellKnownTypeNames.GeneratedCodeAttribute
                            && a.ConstructorArguments is [{ Value: "Keryx" }, ..]);
}
