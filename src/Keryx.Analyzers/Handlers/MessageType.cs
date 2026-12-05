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
        ITypeSymbol? itemType
    )
    {
        Type = type;
        RequestClosings = requestClosings;
        StreamClosings = streamClosings;
        IsNotification = isNotification;
        HasNoResponse = hasNoResponse;
        ResponseType = responseType;
        ItemType = itemType;
    }

    public ITypeSymbol Type { get; }

    /// <summary>
    ///     The number of distinct request interfaces that are not streams: the <c>IRequest&lt;&gt;</c> closings, and the non-generic
    ///     <c>IRequest</c>.
    /// </summary>
    public int RequestClosings { get; }

    /// <summary>The number of distinct <c>IRequest&lt;&gt;</c> closings whose response is a stream (<see cref="StreamItem" />).</summary>
    public int StreamClosings { get; }

    /// <summary>Whether the type is or implements <c>INotification</c>.</summary>
    public bool IsNotification { get; }

    /// <summary>
    ///     Whether the type's only request interface is the non-generic <c>IRequest</c>: a request with no response, whose
    ///     <see cref="ResponseType" /> is <see langword="null" />.
    /// </summary>
    public bool HasNoResponse { get; }

    /// <summary>
    ///     The <c>TResponse</c> of the only <c>IRequest&lt;&gt;</c> closing, of a request or a stream request; <see langword="null" /> for a
    ///     request with no response.
    /// </summary>
    public ITypeSymbol? ResponseType { get; }

    /// <summary>The item type of a stream request's response.</summary>
    public ITypeSymbol? ItemType { get; }

    /// <summary>
    ///     Whether the type takes part in Keryx at all: it is or implements a request or notification interface.
    /// </summary>
    public bool IsMessage => RequestClosings + StreamClosings > 0 || IsNotification;

    /// <summary>
    ///     Whether the type implements more than one closing of <c>IRequest&lt;&gt;</c>, <c>IRequest</c> and a closing of
    ///     <c>IRequest&lt;&gt;</c>, or a request interface and <c>INotification</c> (KRX011).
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
    ///     <c>ref struct</c> (KRX012).
    /// </summary>
    public bool IsUnsupportedShape => Type.IsRefLikeType || HasTypeParameters(Type);

    public static MessageType Classify(ITypeSymbol type, KeryxSymbols symbols)
    {
        var requestClosings = new List<ITypeSymbol>();
        var streamClosings = new List<ITypeSymbol>();
        var items = new List<ITypeSymbol>(1);
        var isNotification = SymbolEqualityComparer.Default.Equals(type, symbols.Notification);
        var plainRequest = false;

        foreach (var @interface in type is INamedTypeSymbol { TypeKind: TypeKind.Interface } self ? type.AllInterfaces.Insert(0, self) : type.AllInterfaces)
        {
            if (SymbolEqualityComparer.Default.Equals(@interface.OriginalDefinition, symbols.RequestOfT))
            {
                var response = @interface.TypeArguments[0];
                if (StreamItem(response, symbols) is not { } item)
                {
                    AddDistinct(requestClosings, response);
                    continue;
                }

                AddDistinct(streamClosings, response);
                items.Add(item);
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

        var streamCount = streamClosings.Count;
        var onlyResponse = plainRequest || requestClosings.Count + streamClosings.Count != 1
            ? null
            : requestClosings.Count == 1 ? requestClosings[0] : streamClosings[0];
        return new(
            type,
            requestClosings.Count + ( plainRequest ? 1 : 0 ),
            streamCount,
            isNotification,
            plainRequest && requestClosings.Count == 0 && streamClosings.Count == 0,
            onlyResponse,
            streamCount == 1 ? items[0] : null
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
    ///     The item type a response streams: <c>T</c> when it is <c>IAsyncEnumerable&lt;T&gt;</c>, or a <c>Kesult</c> whose success type is.
    ///     <see langword="null" /> for a response that is not a stream.
    /// </summary>
    public static ITypeSymbol? StreamItem(ITypeSymbol response, KeryxSymbols symbols)
    {
        var success = symbols.AsKesult(response) is { } kesult ? kesult.TypeArguments[0] : response;
        return KeryxSymbols.Is(success, symbols.AsyncEnumerableOfT) ? ( (INamedTypeSymbol)success ).TypeArguments[0] : null;
    }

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
