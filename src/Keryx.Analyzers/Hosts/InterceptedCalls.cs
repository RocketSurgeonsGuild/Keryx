using System.Collections.Immutable;
using System.Runtime.CompilerServices;
using Keryx.Analyzers.Handlers;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;
using Specular.Scanning;

namespace Keryx.Analyzers.Hosts;

/// <summary>The <c>ISender</c> or <c>IPublisher</c> method a host intercepts (ADR 0001, Typed overloads; owner decision 61).</summary>
internal enum InterceptedMethod : byte
{
    /// <summary><c>ISender.Send&lt;TResponse&gt;</c>, and <c>ISender.Send(IRequest)</c> for a request with no response.</summary>
    Send,

    /// <summary><c>ISender.Stream&lt;TItem&gt;</c>.</summary>
    Stream,

    /// <summary><c>IPublisher.Publish&lt;TNotification&gt;</c>.</summary>
    Publish,
}

/// <summary>
///     One call in the host's own source of <c>ISender.Send</c>, <c>ISender.Stream</c> or <c>IPublisher.Publish</c> through an
///     <c>ISender</c>, <c>IPublisher</c> or <c>IMediator</c> receiver, before the host knows whether its argument's type has a typed overload.
/// </summary>
/// <param name="Method">The method called.</param>
/// <param name="TypeArgument">
///     The method's type argument (<c>TResponse</c>, <c>TItem</c> or <c>TNotification</c>), fully qualified, with nullable annotations;
///     empty for <c>Send(IRequest)</c>, which has none.
/// </param>
/// <param name="ArgumentType">
///     The static type of the message argument before its conversion to the parameter type, fully qualified, as the composition names message
///     types.
/// </param>
/// <param name="Location">Where the call is, as the interceptor's <c>[InterceptsLocation]</c> names it.</param>
internal sealed record InterceptedCallModel(InterceptedMethod Method, string TypeArgument, string ArgumentType, InterceptedLocationModel Location);

/// <summary>
///     The interceptable location of one call (<c>SemanticModel.GetInterceptableLocation</c>, the versioned form), and where it is for the
///     generated comment and for ordering.
/// </summary>
/// <param name="Version">The encoding version (<c>InterceptableLocation.Version</c>).</param>
/// <param name="Data">The encoded location (<c>InterceptableLocation.Data</c>).</param>
/// <param name="FilePath">The source file.</param>
/// <param name="Line">The one-based line of the method name.</param>
/// <param name="Column">The one-based column of the method name.</param>
internal sealed record InterceptedLocationModel(int Version, string Data, string FilePath, int Line, int Column);

/// <summary>
///     One generated interceptor: a non-generic method with the constructed signature of the intercepted method, for every call of that
///     method with that type argument and that argument type.
/// </summary>
/// <param name="Method">The method intercepted.</param>
/// <param name="TypeArgument">The type argument, fully qualified, with nullable annotations; empty for <c>Send(IRequest)</c>.</param>
/// <param name="ArgumentType">The argument's static type: a type with a typed overload on <c>KeryxMediator</c>.</param>
/// <param name="ArgumentIsValueType">Whether the argument is a struct, which arrives boxed and is unboxed.</param>
/// <param name="Locations">The calls, ordered by file, line and column.</param>
internal sealed record InterceptorModel(
    InterceptedMethod Method,
    string TypeArgument,
    string ArgumentType,
    bool ArgumentIsValueType,
    EquatableArray<InterceptedLocationModel> Locations
);

/// <summary>One typed overload of the host's <c>KeryxMediator</c> an interceptor can route to: the method and the message type it takes.</summary>
/// <param name="Method">The method the overload stands in for.</param>
/// <param name="Type">The message type, fully qualified, as the composition names message types.</param>
/// <param name="IsValueType">Whether the message type is a struct, which arrives boxed and is unboxed.</param>
internal readonly record struct TypedOverloadModel(InterceptedMethod Method, string Type, bool IsValueType);

/// <summary>
///     The typed overloads of the host's <c>KeryxMediator</c>, projected from the composed host so the interceptors depend only on them: an
///     edit that only moves a handler, a behavior or a diagnostic's location changes the host model but not this projection, so the
///     interceptors stay cached.
/// </summary>
/// <param name="MediatorNamespace">The namespace of the generated host types.</param>
/// <param name="Overloads">The typed overloads, by method, then message type.</param>
internal sealed record TypedOverloadsModel(string MediatorNamespace, EquatableArray<TypedOverloadModel> Overloads)
{
    /// <summary>No typed overloads: the host emits no mediator (not a host, below C# 14 or a framework older than <c>net10.0</c>).</summary>
    public static TypedOverloadsModel None { get; } = new("", ImmutableArray<TypedOverloadModel>.Empty);

    /// <summary>The typed overloads of the composed host, or <see cref="None" /> when it emits no mediator.</summary>
    public static TypedOverloadsModel Create(HostModel model)
    {
        var settings = model.Settings;
        if (!settings.Enabled || settings.UnsupportedTargetFramework is not null)
        {
            return None;
        }

        var composition = HostComposition.Create(model.Handlers, model.Notifications);
        var overloads = new List<TypedOverloadModel>();
        overloads.AddRange(composition.Requests.Select(static request => new TypedOverloadModel(InterceptedMethod.Send, request.Handler.MessageType, request.Handler.MessageIsValueType)));
        overloads.AddRange(composition.Streams.Select(static stream => new TypedOverloadModel(InterceptedMethod.Stream, stream.Handler.MessageType, stream.Handler.MessageIsValueType)));
        overloads.AddRange(
            composition.Notifications.Select(static notification => new TypedOverloadModel(InterceptedMethod.Publish, notification.Notification.Type, notification.Notification.IsValueType))
        );
        return new(
            settings.Namespace,
            overloads.OrderBy(static overload => overload.Method).ThenBy(static overload => overload.Type, StringComparer.Ordinal).ToImmutableArray()
        );
    }
}

/// <summary>The host's interceptors: the namespace of its <c>KeryxMediator</c>, and one interceptor per (method, type argument, argument type).</summary>
/// <param name="MediatorNamespace">The namespace of the generated host types.</param>
/// <param name="Interceptors">The interceptors, by method, then argument type, then type argument.</param>
internal sealed record HostInterceptorsModel(string MediatorNamespace, EquatableArray<InterceptorModel> Interceptors)
{
    public static HostInterceptorsModel Empty { get; } = new("", ImmutableArray<InterceptorModel>.Empty);
}

/// <summary>
///     Finds the host's own calls that its interceptors route to the typed overloads (owner decision 61; ADR 0001, Typed overloads): calls of
///     <c>ISender.Send&lt;TResponse&gt;</c>, <c>ISender.Stream&lt;TItem&gt;</c> and <c>IPublisher.Publish&lt;TNotification&gt;</c> through an
///     <c>ISender</c>, <c>IPublisher</c> or <c>IMediator</c> receiver whose argument's static type has a typed overload on <c>KeryxMediator</c>.
///     A receiver typed as <c>KeryxMediator</c> already binds the typed overload, and any other receiver type is left alone.
/// </summary>
internal static class InterceptedCalls
{
    /// <summary>The namespace of the generated interceptors, which a host's build files add to <c>InterceptorsNamespaces</c>.</summary>
    public const string Namespace = "Keryx.Generated";

    /// <summary>
    ///     The parse option feature that lists the namespaces interceptors may be declared in. Only this one: the compiler reports CS9137 for an
    ///     interceptor in a namespace that only the older <c>InterceptorsPreviewNamespaces</c> feature lists.
    /// </summary>
    private const string NamespacesFeature = "InterceptorsNamespaces";

    /// <summary>
    ///     Whether the compilation lets interceptors be declared in <see cref="Namespace" />: one of its <c>InterceptorsNamespaces</c> (the
    ///     parse option feature the <c>InterceptorsNamespaces</c> MSBuild property becomes) is that namespace or a parent of it. Without it an
    ///     interceptor there is CS9137, so a project that replaced the property the build files set gets no interceptors instead of that error.
    /// </summary>
    public static bool NamespaceEnabled(Microsoft.CodeAnalysis.ParseOptions options) =>
        NamespaceEnabledByOptions.GetValue(options, static options => ReadNamespaceEnabled(options) ? Yes : No) == Yes;

    /// <summary>
    ///     <see cref="NamespaceEnabled" /> per parse options instance: the syntax predicate asks it for every candidate call, and every tree of
    ///     a compilation shares its parse options, so the feature string is split once per options instance rather than once per call.
    /// </summary>
    private static readonly ConditionalWeakTable<Microsoft.CodeAnalysis.ParseOptions, object> NamespaceEnabledByOptions = new();

    private static readonly object Yes = new();
    private static readonly object No = new();

    private static bool ReadNamespaceEnabled(Microsoft.CodeAnalysis.ParseOptions options)
    {
        if (!options.Features.TryGetValue(NamespacesFeature, out var value))
        {
            return false;
        }

        foreach (var entry in value.Split(';'))
        {
            var name = entry.Trim();
            if (name.Length > 0 && ( name == Namespace || Namespace.StartsWith(name + ".", StringComparison.Ordinal) ))
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>
    ///     A member access or member binding invocation of a method named <c>Send</c>, <c>Stream</c> or <c>Publish</c>, in a tree whose parse
    ///     options allow interceptors in <see cref="Namespace" /> (<see cref="NamespaceEnabled" />). <c>build/Keryx.targets</c> adds the
    ///     namespace only in a host whose <c>KeryxInterceptCalls</c> is not <c>false</c>, so a project that is not a host, or that opted out,
    ///     does no semantic work per call; a change of the parse options reparses every tree, so the predicate sees the new value.
    /// </summary>
    public static bool IsCandidateSyntax(SyntaxNode node) =>
        ( node is InvocationExpressionSyntax
        {
            Expression: MemberAccessExpressionSyntax { Name: GenericNameSyntax or IdentifierNameSyntax } access,
        } && IsInterceptedName(access.Name.Identifier.ValueText)
       || node is InvocationExpressionSyntax { Expression: MemberBindingExpressionSyntax binding } && IsInterceptedName(binding.Name.Identifier.ValueText) )
     && NamespaceEnabled(node.SyntaxTree.Options);

    /// <summary>
    ///     The call, when it is one of the three methods through an <c>ISender</c>, <c>IPublisher</c> or <c>IMediator</c> receiver, with a
    ///     named argument type and a type argument the generated file can name; otherwise <see langword="null" />.
    /// </summary>
    public static InterceptedCallModel? Create(GeneratorSyntaxContext context, CancellationToken cancellationToken)
    {
        var invocation = (InvocationExpressionSyntax)context.Node;
        var semanticModel = context.SemanticModel;
        if (semanticModel.GetOperation(invocation, cancellationToken) is not IInvocationOperation { TargetMethod: { } method } operation)
        {
            return null;
        }

        var compilation = semanticModel.Compilation;
        if (Kind(method, compilation) is not { } kind)
        {
            return null;
        }

        // The receiver's own static type: ISender, IPublisher or IMediator (an inherited member's receiver may be converted to its interface).
        var receiver = operation.Instance is IConversionOperation { IsImplicit: true } receiverConversion ? receiverConversion.Operand : operation.Instance;
        if (receiver?.Type is not INamedTypeSymbol receiverType || !IsReceiverType(receiverType, compilation))
        {
            return null;
        }

        // The argument's static type before its conversion to the parameter type: a cast to IRequest<T> or a base is the argument's type.
        // Only a conversion that keeps the object (identity, implicit reference or boxing) is looked through: after a user-defined one,
        // which Publish<TNotification> allows, the object passed is the conversion's result, not the operand, so the operand's type proves
        // nothing about it.
        IOperation? argument = null;
        foreach (var candidate in operation.Arguments)
        {
            if (candidate.Parameter?.Ordinal == 0)
            {
                if (candidate.Value is IConversionOperation { IsImplicit: true } conversion)
                {
                    if (!KeepsTheObject(conversion))
                    {
                        return null;
                    }

                    argument = conversion.Operand;
                }
                else
                {
                    argument = candidate.Value;
                }

                break;
            }
        }

        // A received event is the one generic message, so the generated file names its event and response too.
        if (argument?.Type is not INamedTypeSymbol { TypeKind: TypeKind.Class or TypeKind.Struct } argumentType
         || ( argumentType.IsGenericType
             && !( Is(argumentType.OriginalDefinition, compilation, KnownTypeNames.ReceivedOfResponse)
                 && IsNameable(argumentType)
                 && compilation.IsSymbolAccessibleWithin(argumentType, compilation.Assembly) ) ))
        {
            return null;
        }

        // Send(IRequest), for a request with no response, has no type argument.
        var typeArgument = method.TypeArguments is [var only] ? only : null;
        if (typeArgument is null
                ? kind != InterceptedMethod.Send || method.IsGenericMethod
                : !IsNameable(typeArgument) || !compilation.IsSymbolAccessibleWithin(typeArgument, compilation.Assembly))
        {
            return null;
        }

        if (IsInExpressionTree(operation)
         || semanticModel.GetInterceptableLocation(invocation, cancellationToken) is not { } location)
        {
            return null;
        }

        var name = invocation.Expression switch
        {
            MemberAccessExpressionSyntax access => access.Name,
            MemberBindingExpressionSyntax binding => binding.Name,
            _ => (SyntaxNode)invocation,
        };
        var position = name.GetLocation().GetLineSpan().StartLinePosition;
        return new(
            kind,
            typeArgument is null ? "" : CSharpText.Type(typeArgument),
            CSharpText.Type(argumentType.WithNullableAnnotation(NullableAnnotation.NotAnnotated)),
            new(location.Version, location.Data, invocation.SyntaxTree.FilePath, position.Line + 1, position.Character + 1)
        );
    }

    /// <summary>
    ///     The interceptors for the calls whose argument type has a typed overload on the host's <c>KeryxMediator</c> (a composed request or
    ///     stream request type, all sealed, or a notification type the host knows), or <see cref="HostInterceptorsModel.Empty" /> when the host
    ///     emits no mediator or interception is off.
    /// </summary>
    /// <param name="overloads">The typed overloads of the host's <c>KeryxMediator</c> (<see cref="TypedOverloadsModel.Create" />).</param>
    /// <param name="calls">The calls in the host's own source.</param>
    /// <param name="enabled">
    ///     <c>KeryxInterceptCalls</c> is not <c>false</c> and the compilation's interceptors namespaces allow <see cref="Namespace" />.
    /// </param>
    public static HostInterceptorsModel Create(TypedOverloadsModel overloads, ImmutableArray<InterceptedCallModel> calls, bool enabled)
    {
        if (!enabled || calls.IsEmpty || overloads.Overloads.Count == 0)
        {
            return HostInterceptorsModel.Empty;
        }

        var typed = new Dictionary<(InterceptedMethod, string), bool>();
        foreach (var overload in overloads.Overloads)
        {
            typed[(overload.Method, overload.Type)] = overload.IsValueType;
        }

        var interceptors = calls
                          .Where(call => typed.ContainsKey((call.Method, call.ArgumentType)))
                          .GroupBy(static call => (call.Method, call.ArgumentType, call.TypeArgument))
                          .OrderBy(static group => group.Key.Method)
                          .ThenBy(static group => group.Key.ArgumentType, StringComparer.Ordinal)
                          .ThenBy(static group => group.Key.TypeArgument, StringComparer.Ordinal)
                          .Select(group => new InterceptorModel(
                                      group.Key.Method,
                                      group.Key.TypeArgument,
                                      group.Key.ArgumentType,
                                      typed[(group.Key.Method, group.Key.ArgumentType)],
                                      group
                                         .Select(static call => call.Location)
                                         .OrderBy(static location => location.FilePath, StringComparer.Ordinal)
                                         .ThenBy(static location => location.Line)
                                         .ThenBy(static location => location.Column)
                                         .ToImmutableArray()
                                  )
                           )
                          .ToImmutableArray();
        return interceptors.IsEmpty ? HostInterceptorsModel.Empty : new(overloads.MediatorNamespace, interceptors);
    }

    /// <summary>
    ///     Whether the call is in a lambda converted to an expression tree: the compiler would intercept it there too, which would change the
    ///     tree's shape (the method it calls), so it is left alone. Read from the operation tree rather than the syntax, so the lambdas a query
    ///     expression over <c>IQueryable</c> creates without lambda syntax count too: an anonymous function whose parent is a conversion to an
    ///     expression type (a delegate's parent is a delegate creation instead).
    /// </summary>
    private static bool IsInExpressionTree(IOperation operation)
    {
        for (var parent = operation.Parent; parent is not null; parent = parent.Parent)
        {
            if (parent is IAnonymousFunctionOperation { Parent: { Type: { } converted } })
            {
                for (var type = converted; type is not null; type = type.BaseType)
                {
                    if (type is
                        {
                            Name: "LambdaExpression",
                            ContainingNamespace:
                            {
                                Name: "Expressions",
                                ContainingNamespace: { Name: "Linq", ContainingNamespace: { Name: "System", ContainingNamespace.IsGlobalNamespace: true } },
                            },
                        })
                    {
                        return true;
                    }
                }
            }
        }

        return false;
    }

    /// <summary>
    ///     Whether the conversion passes the same object on: an identity, implicit reference or boxing conversion, after which the operand's
    ///     static type is a type of the object passed. A user-defined conversion makes another object.
    /// </summary>
    private static bool KeepsTheObject(IConversionOperation conversion)
    {
        var info = conversion.GetConversion();
        return info.IsIdentity || info is { IsImplicit: true, IsReference: true } || info.IsBoxing;
    }

    private static bool IsInterceptedName(string name) => name is "Send" or "Stream" or "Publish";

    private static InterceptedMethod? Kind(IMethodSymbol method, Compilation compilation)
    {
        var definition = method.OriginalDefinition;
        var containing = definition.ContainingType;
        if (definition.Name == "Send" && Is(containing, compilation, KnownTypeNames.ISender))
        {
            return InterceptedMethod.Send;
        }

        if (definition.Name == "Stream" && Is(containing, compilation, KnownTypeNames.ISender))
        {
            return InterceptedMethod.Stream;
        }

        if (definition.Name == "Publish" && Is(containing, compilation, KnownTypeNames.IPublisher))
        {
            return InterceptedMethod.Publish;
        }

        return null;
    }

    private static bool IsReceiverType(INamedTypeSymbol type, Compilation compilation) =>
        Is(type, compilation, KnownTypeNames.ISender) || Is(type, compilation, KnownTypeNames.IPublisher) || Is(type, compilation, KnownTypeNames.IMediator);

    private static bool Is(INamedTypeSymbol? type, Compilation compilation, string metadataName) =>
        type is not null && SymbolEqualityComparer.Default.Equals(type, compilation.GetTypeByMetadataName(metadataName));

    /// <summary>
    ///     Whether the generated file can write the type: no type parameter, no file-local, anonymous, pointer or error type in it.
    /// </summary>
    private static bool IsNameable(ITypeSymbol type) =>
        type switch
        {
            ITypeParameterSymbol or IErrorTypeSymbol or IPointerTypeSymbol or IFunctionPointerTypeSymbol => false,
            IArrayTypeSymbol array => IsNameable(array.ElementType),
            INamedTypeSymbol { IsAnonymousType: true } or INamedTypeSymbol { IsFileLocal: true } => false,
            INamedTypeSymbol named => named.TypeArguments.All(IsNameable) && ( named.ContainingType is null || IsNameable(named.ContainingType) ),
            _ => true,
        };
}
