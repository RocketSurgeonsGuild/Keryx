using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Keryx.Analyzers.Handlers;

/// <summary>
///     What a type is to Keryx, from the Keryx interfaces it implements (ADR 0001, Requests and notifications).
/// </summary>
internal readonly struct MessageType
{
    private const string ClosedModifier = "closed";
    private const string IsClosedTypeAttributeName = "IsClosedTypeAttribute";

    private MessageType(
        ITypeSymbol type,
        int requestClosings,
        int streamClosings,
        bool isNotification,
        bool hasNoResponse,
        ITypeSymbol? responseType,
        ITypeSymbol? itemType,
        ITypeSymbol? receivedEvent
    )
    {
        Type = type;
        RequestClosings = requestClosings;
        StreamClosings = streamClosings;
        IsNotification = isNotification;
        HasNoResponse = hasNoResponse;
        ResponseType = responseType;
        ItemType = itemType;
        ReceivedEvent = receivedEvent;
    }

    public ITypeSymbol Type { get; }

    /// <summary>The number of distinct request interfaces: the <c>IRequest&lt;&gt;</c> closings, and the non-generic <c>IRequest</c>.</summary>
    public int RequestClosings { get; }

    /// <summary>The number of distinct <c>IStreamRequest&lt;&gt;</c> closings.</summary>
    public int StreamClosings { get; }

    /// <summary>Whether the type is or implements <c>INotification</c>.</summary>
    public bool IsNotification { get; }

    /// <summary>
    ///     Whether the type's only request interface is the non-generic <c>IRequest</c>: a request with no response, whose
    ///     <see cref="ResponseType" /> is <see langword="null" />.
    /// </summary>
    public bool HasNoResponse { get; }

    /// <summary>The <c>TResponse</c> of the only <c>IRequest&lt;&gt;</c> closing; <see langword="null" /> for a request with no response.</summary>
    public ITypeSymbol? ResponseType { get; }

    /// <summary>The <c>TItem</c> of the only <c>IStreamRequest&lt;&gt;</c> closing.</summary>
    public ITypeSymbol? ItemType { get; }

    /// <summary>The event of a received event, <c>Received&lt;TEvent&gt;</c> or <c>Received&lt;TEvent, TResponse&gt;</c>.</summary>
    public ITypeSymbol? ReceivedEvent { get; }

    /// <summary>
    ///     Whether the type is a received event: Keryx's own generic request, the one request whose handler may live outside the assembly that
    ///     declares it (ADR 0001, Received events).
    /// </summary>
    public bool IsReceived => ReceivedEvent is not null;

    /// <summary>
    ///     Whether the type takes part in Keryx at all: it is or implements a request, stream request or notification interface.
    /// </summary>
    public bool IsMessage => RequestClosings + StreamClosings > 0 || IsNotification;

    /// <summary>
    ///     Whether the type implements more than one closing of <c>IRequest&lt;&gt;</c>/<c>IStreamRequest&lt;&gt;</c>, <c>IRequest</c> and a
    ///     closing of <c>IRequest&lt;&gt;</c>, both kinds, or a request interface and <c>INotification</c> (KRX011).
    /// </summary>
    public bool IsConflicting => RequestClosings + StreamClosings > 1 || ( RequestClosings + StreamClosings > 0 && IsNotification );

    public bool IsRequest => RequestClosings == 1 && StreamClosings == 0 && !IsNotification;

    public bool IsStream => StreamClosings == 1 && RequestClosings == 0 && !IsNotification;

    public bool IsNotificationOnly => IsNotification && RequestClosings + StreamClosings == 0;

    /// <summary>
    ///     A concrete request or stream request type of a supported shape: the types KRX001 and KRX030 cover. An interface, an abstract request
    ///     base or an open generic request type is not one.
    /// </summary>
    public bool IsCoveredRequest => ( IsRequest || IsStream ) && IsConcrete && !IsUnsupportedShape;

    /// <summary>
    ///     A concrete type: a non-abstract class or struct (a record is either). A closed class (C# 15 <c>closed</c>) is not concrete: the
    ///     compiler makes it abstract, in source and in metadata.
    /// </summary>
    public bool IsConcrete => Type is INamedTypeSymbol { IsAbstract: false, IsStatic: false, TypeKind: TypeKind.Class or TypeKind.Struct };

    /// <summary>
    ///     Whether the type is a closed class (C# 15 <c>closed</c>): a base whose derived types are all declared in its own assembly, and
    ///     which is implicitly abstract. The analyzers build against Roslyn 5.0, which has no API for it, so it is read from the declaring
    ///     syntax (the <c>closed</c> modifier, by its text) for a type in source, and from the <c>IsClosedTypeAttribute</c> the compiler
    ///     writes into metadata for a referenced type. Roslyn 5.12 does not return that attribute from <c>GetAttributes</c> (as with its other
    ///     compiler-written attributes), so a referenced closed type is seen as what it also is, abstract (OQ-69); a closed type is abstract
    ///     in source and metadata alike, so nothing but a message depends on telling the two apart.
    /// </summary>
    public static bool IsClosed(INamedTypeSymbol type)
    {
        if (type.TypeKind != TypeKind.Class)
        {
            return false;
        }

        foreach (var reference in type.DeclaringSyntaxReferences)
        {
            if (reference.GetSyntax() is not TypeDeclarationSyntax declaration)
            {
                continue;
            }

            foreach (var modifier in declaration.Modifiers)
            {
                if (modifier.Text == ClosedModifier)
                {
                    return true;
                }
            }
        }

        if (!type.DeclaringSyntaxReferences.IsEmpty)
        {
            return false;
        }

        foreach (var attribute in type.GetAttributes())
        {
            if (attribute.AttributeClass is { Name: IsClosedTypeAttributeName, ContainingNamespace: { Name: "CompilerServices", ContainingNamespace: { Name: "Runtime", ContainingNamespace: { Name: "System", ContainingNamespace.IsGlobalNamespace: true } } } })
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>
    ///     A type that cannot be a request, stream request or notification: it has type parameters, is nested in a generic type, or is a
    ///     <c>ref struct</c> (KRX012). A received event is Keryx's one generic request, supported once its type arguments are known.
    /// </summary>
    public bool IsUnsupportedShape => Type.IsRefLikeType || ( IsReceived ? NamesTypeParameter(Type) : HasTypeParameters(Type) );

    public static MessageType Classify(ITypeSymbol type, KeryxSymbols symbols)
    {
        var requestClosings = new List<ITypeSymbol>();
        var streamClosings = new List<ITypeSymbol>();
        var isNotification = SymbolEqualityComparer.Default.Equals(type, symbols.Notification);
        var plainRequest = false;

        foreach (var @interface in type is INamedTypeSymbol { TypeKind: TypeKind.Interface } self ? type.AllInterfaces.Insert(0, self) : type.AllInterfaces)
        {
            if (SymbolEqualityComparer.Default.Equals(@interface.OriginalDefinition, symbols.RequestOfT))
            {
                AddDistinct(requestClosings, @interface.TypeArguments[0]);
            }
            else if (SymbolEqualityComparer.Default.Equals(@interface.OriginalDefinition, symbols.StreamRequest))
            {
                AddDistinct(streamClosings, @interface.TypeArguments[0]);
            }
            else if (SymbolEqualityComparer.Default.Equals(@interface, symbols.Request))
            {
                plainRequest = true;
            }
            else if (SymbolEqualityComparer.Default.Equals(@interface, symbols.Notification))
            {
                isNotification = true;
            }
        }

        return new(
            type,
            requestClosings.Count + ( plainRequest ? 1 : 0 ),
            streamClosings.Count,
            isNotification,
            plainRequest && requestClosings.Count == 0,
            requestClosings.Count == 1 && !plainRequest ? requestClosings[0] : null,
            streamClosings.Count == 1 ? streamClosings[0] : null,
            requestClosings.Count > 0 && KeryxSymbols.Is(type, symbols.ReceivedOfResponse) ? ( (INamedTypeSymbol)type ).TypeArguments[0] : null
        );

        static void AddDistinct(List<ITypeSymbol> list, ITypeSymbol type)
        {
            if (!list.Contains(type, SymbolEqualityComparer.Default))
            {
                list.Add(type);
            }
        }
    }

    /// <summary>
    ///     What a parameter of a handler method is. A handler takes a received event as <c>Received&lt;TEvent&gt;</c> and chooses the response
    ///     with its return type, so that parameter stands for the request <c>Received&lt;TEvent, TResponse&gt;</c> of that response, which is
    ///     the type classified. Without a response (a <c>void</c>, <c>Task</c> or <c>ValueTask</c> handler, KRX002) it is a request whose
    ///     <see cref="ResponseType" /> is <see langword="null" />. Any other parameter is classified by its type.
    /// </summary>
    public static MessageType ClassifyParameter(IParameterSymbol parameter, KeryxSymbols symbols)
    {
        if (!KeryxSymbols.Is(parameter.Type, symbols.Received)
         || symbols.ReceivedOfResponse is not { } definition
         || parameter.ContainingSymbol is not IMethodSymbol method)
        {
            return Classify(parameter.Type, symbols);
        }

        var receivedEvent = ( (INamedTypeSymbol)parameter.Type ).TypeArguments[0];
        return HandlerAnalysis.ChosenResponse(method, symbols) is not { } response
            ? new(parameter.Type, 1, 0, false, false, null, null, receivedEvent)
            : Classify(
                // The manifest names the request in a typeof, which carries no nullable annotations, so the request has none: a handler that
                // responds with a nullable type is KRX017, like a handler of any request whose nullability differs from the request's.
                definition.Construct(
                    [WithoutAnnotations(receivedEvent, symbols.Compilation), WithoutAnnotations(response, symbols.Compilation)],
                    [NullableAnnotation.NotAnnotated, NullableAnnotation.NotAnnotated]
                ),
                symbols
            );
    }

    /// <summary>
    ///     The type KRX005 counts handlers of: the request itself, and for a received event <c>Received&lt;TEvent&gt;</c>, since an event has one
    ///     handler whatever it responds with. Two are the same when their <see cref="Identity" /> is: an event may be a tuple, whose element
    ///     names a symbol comparison tells apart.
    /// </summary>
    public ITypeSymbol HandledOnce(KeryxSymbols symbols) => ReceivedEvent is { } receivedEvent && symbols.Received is { } received ? received.Construct(receivedEvent) : Type;

    /// <summary>
    ///     The text that identifies a type between the parts of a host that hold no symbols in common (its own source, the manifests, its
    ///     generated code): fully qualified, without what does not make another type at run time: nullable annotations, tuple element names,
    ///     and <c>dynamic</c>, which is <c>object</c>.
    /// </summary>
    public static string Identity(ITypeSymbol type) =>
        string.Concat(
            type.WithNullableAnnotation(NullableAnnotation.NotAnnotated)
                .ToDisplayParts(IdentityFormat)
                .Select(static part => part.Symbol is IDynamicTypeSymbol ? "object" : part.ToString())
        );

    private static SymbolDisplayFormat IdentityFormat { get; } =
        SymbolDisplayFormat.FullyQualifiedFormat.AddMiscellaneousOptions(SymbolDisplayMiscellaneousOptions.ExpandValueTuple);

    /// <summary>A type without its nullable reference annotations, at every level.</summary>
    private static ITypeSymbol WithoutAnnotations(ITypeSymbol type, Compilation compilation)
    {
        switch (type)
        {
            case IArrayTypeSymbol array:
                return compilation.CreateArrayTypeSymbol(WithoutAnnotations(array.ElementType, compilation), array.Rank, NullableAnnotation.NotAnnotated)
                                  .WithNullableAnnotation(NullableAnnotation.NotAnnotated);
            case INamedTypeSymbol { IsTupleType: true } tuple:
                // The element names stay: a handler's return type is compared with the response, names included (KRX002).
                return compilation.CreateTupleTypeSymbol(
                    [.. tuple.TupleElements.Select(e => WithoutAnnotations(e.Type, compilation))],
                    [.. tuple.TupleElements.Select(static e => e.IsExplicitlyNamedTupleElement ? e.Name : null)],
                    elementNullableAnnotations: [.. tuple.TupleElements.Select(static _ => NullableAnnotation.NotAnnotated)]
                );
            case INamedTypeSymbol { IsGenericType: true } named:
                var definition = named.OriginalDefinition;
                var rebuilt = named.ContainingType is { IsGenericType: true } containing
                    ? ( (INamedTypeSymbol)WithoutAnnotations(containing, compilation) ).GetTypeMembers(named.Name, named.Arity)
                                                                                       .First(m => SymbolEqualityComparer.Default.Equals(m.OriginalDefinition, definition))
                    : definition;
                if (named.Arity > 0)
                {
                    rebuilt = rebuilt.Construct(
                        [.. named.TypeArguments.Select(a => WithoutAnnotations(a, compilation))],
                        [.. named.TypeArguments.Select(static _ => NullableAnnotation.NotAnnotated)]
                    );
                }

                return rebuilt.WithNullableAnnotation(NullableAnnotation.NotAnnotated);
            default:
                return type.WithNullableAnnotation(NullableAnnotation.NotAnnotated);
        }
    }

    /// <summary>Whether a type is, or names in its type arguments, a type parameter.</summary>
    private static bool NamesTypeParameter(ITypeSymbol type) =>
        type switch
        {
            ITypeParameterSymbol => true,
            IArrayTypeSymbol array => NamesTypeParameter(array.ElementType),
            INamedTypeSymbol named => named.TypeArguments.Any(NamesTypeParameter) || ( named.ContainingType is { } containing && NamesTypeParameter(containing) ),
            _ => false,
        };

    /// <summary>
    ///     Whether the type has type parameters of its own or through a containing type.
    /// </summary>
    public static bool HasTypeParameters(ITypeSymbol type)
    {
        for (var current = type as INamedTypeSymbol; current is not null; current = current.ContainingType)
        {
            if (current.TypeParameters.Length > 0)
            {
                return true;
            }
        }

        return false;
    }
}
