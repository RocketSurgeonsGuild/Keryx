using System.Collections.Immutable;
using Keryx.Analyzers.Behaviors;
using Keryx.Analyzers.Diagnostics;
using Keryx.Analyzers.Hosts;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Keryx.Analyzers.Handlers;

/// <summary>What a handler handles. Mirrors <c>Keryx.Internal.HandlerKind</c>, which the analyzers cannot reference.</summary>
internal enum HandlerKind
{
    Request,
    Stream,
    Notification,
}

/// <summary>How the handler's return value becomes the invoker's result (ADR 0001, Handlers, return adaptation).</summary>
internal enum ReturnShape
{
    /// <summary><c>ValueTask&lt;T&gt;</c>, returned as is.</summary>
    ValueTaskOfT,

    /// <summary><c>Task&lt;T&gt;</c>, wrapped in a <c>ValueTask&lt;T&gt;</c>.</summary>
    TaskOfT,

    /// <summary>Synchronous <c>T</c>, wrapped in a completed <c>ValueTask&lt;T&gt;</c>.</summary>
    Synchronous,

    /// <summary>Non-generic <c>ValueTask</c>, of an <c>IRequest</c> or notification handler: returned as is.</summary>
    ValueTask,

    /// <summary>Non-generic <c>Task</c>, of an <c>IRequest</c> or notification handler: wrapped in a <c>ValueTask</c>.</summary>
    Task,

    /// <summary>Synchronous <c>void</c> for an <c>IRequest</c>: called, then a completed <c>ValueTask</c>.</summary>
    Void,

    /// <summary><c>IAsyncEnumerable&lt;T&gt;</c>, returned as is.</summary>
    AsyncEnumerable,
}

/// <summary>What one parameter of a handler is.</summary>
internal enum ParameterRole
{
    Message,
    CancellationToken,
    Injected,

    /// <summary>
    ///     A parameter that can be neither passed nor injected (KRX013: <c>ref</c>/<c>in</c>/<c>out</c>/<c>params</c>, a ref struct or a
    ///     pointer). It does not count as an injected service, so it never also reports KRX007 or reserves the <c>Invoker</c> name (KRX015).
    /// </summary>
    Invalid,
}

/// <summary>
///     The analysed signature of one handler candidate. Holds symbols, so it never reaches an incremental model; <see cref="HandlerModelFactory" />
///     projects it.
/// </summary>
internal sealed class HandlerSignature(IMethodSymbol method)
{
    public IMethodSymbol Method { get; } = method;
    public IParameterSymbol? MessageParameter { get; set; }

    /// <summary>
    ///     The request, stream request or notification type the handler handles: the type of <see cref="MessageParameter" />, except that a
    ///     handler takes a received event as <c>Received&lt;TEvent&gt;</c> and handles <c>Received&lt;TEvent, TResponse&gt;</c>.
    /// </summary>
    public ITypeSymbol? MessageType { get; set; }

    public HandlerKind Kind { get; set; }

    /// <summary>
    ///     The request's <c>TResponse</c> or the stream request's <c>TItem</c>; <see langword="null" /> for a notification and for a request
    ///     with no response (<c>IRequest</c>).
    /// </summary>
    public ITypeSymbol? ResponseType { get; set; }

    public ReturnShape ReturnShape { get; set; }

    /// <summary>Whether the handler's result type differs from <see cref="ResponseType" /> in nullability only (KRX017).</summary>
    public bool NullabilityDiffers { get; set; }

    public List<(IParameterSymbol Parameter, ParameterRole Role)> Parameters { get; } = [];

    public IEnumerable<IParameterSymbol> InjectedParameters =>
        Parameters.Where(static p => p.Role == ParameterRole.Injected).Select(static p => p.Parameter);

    public bool HasInjectedParameters => Parameters.Any(static p => p.Role == ParameterRole.Injected);
}

/// <summary>
///     The per-assembly handler rules (ADR 0001, Handlers; Diagnostics and code fixes), shared by the analyzers, which report them, and the
///     handler generator, which skips anything they reject.
/// </summary>
internal static class HandlerAnalysis
{
    public const string HandleName = "Handle";
    public const string HandleAsyncName = "HandleAsync";
    public const string InvokerName = "InvokeAsync";

    /// <summary>
    ///     The diagnostic of <c>[Experimental]</c> on the members Keryx generates into a handler class: they are for a host's generated code
    ///     only, so any other use is this error.
    /// </summary>
    public const string GeneratedMemberDiagnosticId = "KRX050";

    /// <summary>
    ///     The nested class the handler generator adds to a static container whose handler injects services (owner decision 70): it holds
    ///     the fields, the constructor and the instance <see cref="InvokerName" />. KRX015 reserves the name in such a container (OQ-96).
    /// </summary>
    public const string InvokerClassName = "Invoker";

    /// <summary>
    ///     The prefix KRX015 reserves in handler classes: every name the handler generator adds to a handler class other than
    ///     <see cref="InvokerName" /> starts with it.
    /// </summary>
    public const string ReservedMemberPrefix = "__keryx_";

    /// <summary>
    ///     The prefix of the field the handler generator adds for each injected parameter (<c>__keryx_p_&lt;parameterName&gt;</c>, owner
    ///     decision 50). No other generated member starts with it: <see cref="InvokerName" /> has no prefix and the character after
    ///     <see cref="ReservedMemberPrefix" /> in <see cref="StaticEntryName" /> is <c>I</c>, so no parameter name can make a field that
    ///     collides with either (OQ-79).
    /// </summary>
    public const string InjectedFieldPrefix = ReservedMemberPrefix + "p_";

    /// <summary>
    ///     The static entry the handler generator adds to a host's own handler with injected parameters (owner decision 44): the invoker with
    ///     the injected services as parameters, which the host's pipelines call instead of constructing the class. Reserved by KRX015 through
    ///     <see cref="ReservedMemberPrefix" />.
    /// </summary>
    public const string StaticEntryName = ReservedMemberPrefix + InvokerName;

    /// <summary>
    ///     Whether a method is a handler candidate (ADR 0001, Which methods are handler candidates). Every other method is ignored.
    /// </summary>
    public static bool IsCandidate(IMethodSymbol method, KeryxSymbols symbols)
    {
        if (method is not { MethodKind: MethodKind.Ordinary, Name: HandleName or HandleAsyncName, IsOverride: false, IsAbstract: false, IsGenericMethod: false }
         || !method.ExplicitInterfaceImplementations.IsEmpty
         || method.ContainingType is not { } containingType
         || ImplementsInterfaceMember(method, containingType)
         // A Handle in a behavior class is a behavior method (or KRX019), never a handler.
         || BehaviorShapes.IsBehaviorClass(containingType, symbols))
        {
            return false;
        }

        var hasMessageParameter = false;
        foreach (var parameter in method.Parameters)
        {
            if (!MessageType.ClassifyParameter(parameter, symbols).IsMessage)
            {
                continue;
            }

            // A ref struct request or notification is KRX012, on the type, and never a handler parameter.
            if (parameter.Type.IsRefLikeType)
            {
                return false;
            }

            hasMessageParameter = true;
        }

        return hasMessageParameter
            || ( method.IsStatic && containingType.GetTypeMembers().Any(t => IsNestedRequest(t, symbols)) )
            || ( !method.IsStatic && IsBesideRequest(containingType, symbols) );
    }

    /// <summary>
    ///     Whether a class is nested directly in a type that directly nests a request or stream request type, beside it, and is not itself a
    ///     request, stream request or notification type (owner decision 75): an instance <c>Handle</c> there is a handler candidate whether or
    ///     not it takes the request, so a mistyped or missing request is a targeted KRX003 instead of KRX001 on the request (OQ-101).
    /// </summary>
    public static bool IsBesideRequest(INamedTypeSymbol type, KeryxSymbols symbols) =>
        type is { TypeKind: TypeKind.Class, ContainingType: { } container }
     && !MessageType.Classify(type, symbols).IsMessage
     && container.GetTypeMembers().Any(t => IsNestedRequest(t, symbols));

    /// <summary>
    ///     The requests a malformed instance handler beside them covers for KRX001 (owner decision 75, OQ-101): every request and stream
    ///     request type the containing type of its class directly nests, when the candidate is an instance method in a class beside them and
    ///     takes no single concrete request (it omits or mistypes it, so it gets KRX003, and KRX001 is not added). Empty otherwise, and for a
    ///     candidate whose one message parameter is a notification, which is a notification handler and covers no request.
    /// </summary>
    public static IEnumerable<ITypeSymbol> RequestsCoveredBeside(IMethodSymbol handler, KeryxSymbols symbols)
    {
        if (handler.IsStatic
         || handler.ContainingType is not { ContainingType: { } container } type
         || !IsBesideRequest(type, symbols)
         || HandledRequestType(handler, symbols) is not null)
        {
            return [];
        }

        var messages = handler.Parameters.Select(p => MessageType.ClassifyParameter(p, symbols)).Where(static m => m.IsMessage).ToArray();
        if (messages is [{ IsNotificationOnly: true }])
        {
            return [];
        }

        return container.GetTypeMembers().Where(t => IsNestedRequest(t, symbols));
    }

    /// <summary>
    ///     The concrete request or stream request type a handler candidate takes, whether or not the candidate breaks other rules, or
    ///     <see langword="null" /> when it takes a notification or has no single concrete request parameter. KRX001, KRX005 and KRX030 count
    ///     a malformed handler as handling its request, so the request does not get a second error on top of the handler's.
    /// </summary>
    public static ITypeSymbol? HandledRequestType(IMethodSymbol handler, KeryxSymbols symbols) => HandledRequest(handler, symbols)?.Type;

    /// <summary>
    ///     What <see cref="HandledRequestType" /> is to Keryx. A handler of a received event that names no response (KRX002) counts as a handler
    ///     of <c>Received&lt;TEvent&gt;</c>.
    /// </summary>
    public static MessageType? HandledRequest(IMethodSymbol handler, KeryxSymbols symbols)
    {
        MessageType? single = null;
        foreach (var parameter in handler.Parameters)
        {
            var messageType = MessageType.ClassifyParameter(parameter, symbols);
            if (!messageType.IsMessage)
            {
                continue;
            }

            if (single is not null)
            {
                return null;
            }

            single = messageType;
        }

        return single is { } request && ( request.IsConcrete || request.IsReceived ) && ( request.IsRequest || request.IsStream ) ? request : null;
    }

    /// <summary>
    ///     The response a handler method chooses with its return type (ADR 0001, Received events): <c>T</c> of <c>ValueTask&lt;T&gt;</c> or
    ///     <c>Task&lt;T&gt;</c>, else the return type itself. <see langword="null" /> when it returns nothing (<c>void</c>, <c>ValueTask</c>
    ///     or <c>Task</c>) or something no request can respond with (a ref struct or a pointer).
    /// </summary>
    public static ITypeSymbol? ChosenResponse(IMethodSymbol method, KeryxSymbols symbols)
    {
        var returnType = method.ReturnType;
        if (method.ReturnsVoid
         || method.RefKind != RefKind.None
         || SymbolEqualityComparer.Default.Equals(returnType, symbols.ValueTask)
         || SymbolEqualityComparer.Default.Equals(returnType, symbols.Task))
        {
            return null;
        }

        var response = KeryxSymbols.Is(returnType, symbols.ValueTaskOfT) || KeryxSymbols.Is(returnType, symbols.TaskOfT) ? TypeArgument(returnType) : returnType;
        return UnstorableKind(response) is null ? response : null;
    }

    /// <summary>
    ///     The handler candidates among a type's direct members, in declaration order.
    /// </summary>
    public static ImmutableArray<IMethodSymbol> GetCandidates(INamedTypeSymbol type, KeryxSymbols symbols)
    {
        var builder = ImmutableArray.CreateBuilder<IMethodSymbol>();
        foreach (var member in type.GetMembers(HandleName).Concat(type.GetMembers(HandleAsyncName)))
        {
            if (member is IMethodSymbol method && IsCandidate(method, symbols))
            {
                builder.Add(method);
            }
        }

        builder.Sort(static (left, right) => CompareLocations(left, right));
        return builder.ToImmutable();
    }

    /// <summary>
    ///     Whether the type is a handler class or contains one, at any depth: Keryx generates into it, so it must be partial (KRX004).
    /// </summary>
    public static bool IsOrContainsHandlerClass(INamedTypeSymbol type, KeryxSymbols symbols) =>
        !GetCandidates(type, symbols).IsEmpty || type.GetTypeMembers().Any(nested => IsOrContainsHandlerClass(nested, symbols));

    /// <summary>
    ///     The method-level rules: KRX002, KRX003, KRX013, KRX016 (injected and polymorphic notification parameters), KRX017, KRX018, KRX023,
    ///     KRX026 (an instance handler that injects services, owner decision 72).
    /// </summary>
    public static HandlerSignature AnalyzeMethod(IMethodSymbol method, KeryxSymbols symbols, IssueCollector issues)
    {
        var signature = new HandlerSignature(method);
        var methodName = method.ToDisplayString(SymbolDisplayFormat.CSharpShortErrorMessageFormat);
        var methodLocation = method.Locations.FirstOrDefault();

        // A handler is private, static or instance (ADR 0001, Handler rules): an instance handler takes its services through its class's
        // constructor (owner decision 72).
        if (method.DeclaredAccessibility != Accessibility.Private)
        {
            issues.Add(
                new(
                    Descriptors.InvalidHandlerSignature,
                    methodLocation,
                    false,
                    ImmutableDictionary<string, string?>.Empty.Add(Descriptors.ReasonProperty, Descriptors.ModifiersReason),
                    methodName,
                    "must be declared 'private'"
                )
            );
        }

        var messageParameters = method.Parameters.Where(p => MessageType.ClassifyParameter(p, symbols).IsMessage).ToArray();
        if (messageParameters.Length == 0)
        {
            issues.Add(Descriptors.InvalidHandlerParameter, methodLocation, methodName, "has no request or notification parameter");
        }
        else if (messageParameters.Length > 1)
        {
            issues.Add(
                Descriptors.InvalidHandlerParameter,
                messageParameters[1].Locations.FirstOrDefault() ?? methodLocation,
                methodName,
                "has more than one request or notification parameter"
            );
        }
        else
        {
            AnalyzeMessageParameter(signature, messageParameters[0], symbols, issues, methodName);
        }

        var seenCancellationToken = false;
        foreach (var parameter in method.Parameters)
        {
            var role = messageParameters.Contains(parameter, SymbolEqualityComparer.Default)
                ? ParameterRole.Message
                : symbols.IsCancellationToken(parameter.Type)
                    ? ParameterRole.CancellationToken
                    : ParameterRole.Injected;

            var location = parameter.Locations.FirstOrDefault() ?? methodLocation;
            var invalid = false;
            if (parameter.RefKind != RefKind.None)
            {
                issues.Add(Descriptors.InvalidHandlerParameterKind, location, parameter.Name, $"is '{RefKindText(parameter.RefKind)}'; handler parameters are passed by value");
                invalid = true;
            }

            if (parameter.IsParams)
            {
                issues.Add(Descriptors.InvalidHandlerParameterKind, location, parameter.Name, "is 'params'; handler parameters are passed one by one");
                invalid = true;
            }

            if (role == ParameterRole.Injected && method.IsStatic && UnstorableKind(parameter.Type) is { } unstorable)
            {
                // OQ-30: an injected service is stored in a field of the handler class, which a ref struct or a pointer cannot be.
                issues.Add(
                    Descriptors.InvalidHandlerParameterKind,
                    location,
                    parameter.Name,
                    $"is {unstorable}; an injected service is stored in a field of the handler class"
                );
                invalid = true;
            }

            if (invalid && role != ParameterRole.Message)
            {
                role = ParameterRole.Invalid;
            }

            // KRX026 (owner decision 72): an instance handler takes only its message and a token. Its services come through its class's
            // constructor, which the pipeline context calls once per scope; a service here would have no slot in InvokeAsync. A parameter
            // KRX013 already rejects is not reported again.
            if (role == ParameterRole.Injected && !method.IsStatic)
            {
                issues.Add(
                    new(
                        Descriptors.InstanceHandlerInjects,
                        location,
                        false,
                        ImmutableDictionary<string, string?>.Empty.Add(Descriptors.ParameterNameProperty, parameter.Name),
                        methodName,
                        parameter.Name
                    )
                );
                role = ParameterRole.Invalid;
            }

            signature.Parameters.Add((parameter, role));

            if (role == ParameterRole.CancellationToken)
            {
                if (seenCancellationToken)
                {
                    issues.Add(Descriptors.InvalidHandlerParameterKind, location, parameter.Name, "is a second CancellationToken; a handler takes at most one");
                }

                seenCancellationToken = true;
            }
            else if (role == ParameterRole.Injected)
            {
                AnalyzeInjectedParameter(parameter, location, issues);
            }
        }

        // A notification handler has no behaviors of its own ([Behavior] there is KRX042), so only request and stream handlers attach any.
        if (symbols.BehaviorAttribute is { } behaviorAttribute && signature is { MessageParameter: not null, Kind: not HandlerKind.Notification })
        {
            var kind = signature.Kind == HandlerKind.Stream ? BehaviorKind.Stream : BehaviorKind.Request;
            foreach (var attribute in method.GetAttributes())
            {
                if (KeryxSymbols.IsAttribute(attribute, behaviorAttribute)
                 && attribute.ConstructorArguments is [{ Value: INamedTypeSymbol behaviorType }]
                 && behaviorType.TypeKind != TypeKind.Error
                 && BehaviorShapes.IsBehaviorClass(behaviorType, symbols)
                 && BehaviorShapes.NarrowerThan(
                        behaviorType,
                        BehaviorShapes.CandidateOfKind(behaviorType, kind, symbols),
                        AccessLevel.Public
                    ) is { } narrow)
                {
                    issues.Add(
                        new(
                            Descriptors.NotEffectivelyPublic,
                            AttributeLocation(attribute) ?? methodLocation,
                            true,
                            null,
                            narrow,
                            Descriptors.Public,
                            $"the handler '{methodName}' attaches it and this assembly is not a host"
                        )
                    );
                }
            }
        }

        AnalyzeHostReach(signature, methodName, issues);
        return signature;
    }

    /// <summary>
    ///     OQ-24: in a host, the generated mediator and <c>AddKeryx()</c> live outside the handler class and name the request, its response
    ///     and every injected type, so each must be at least <c>internal</c>. A type narrower than that is KRX016 in a host (the handler is
    ///     skipped, and its request still counts as handled, so it does not also get KRX030). Outside a host the outside-host KRX016 rules
    ///     already report these types as not public.
    /// </summary>
    private static void AnalyzeHostReach(HandlerSignature signature, string methodName, IssueCollector issues)
    {
        const string Reason = "the host's generated mediator and AddKeryx(), outside the handler class, use it";
        if (signature.MessageParameter is { } message && TypeAccessibility.Of(message.Type) == AccessLevel.Restricted)
        {
            AddHostOnly(message.Locations.FirstOrDefault() ?? signature.Method.Locations.FirstOrDefault(), message.Type, $"the handler '{methodName}' takes it and {Reason}");
        }

        if (signature.ResponseType is { } response && TypeAccessibility.Of(response) == AccessLevel.Restricted)
        {
            AddHostOnly(ReturnTypeLocation(signature.Method) ?? signature.Method.Locations.FirstOrDefault(), response, $"the handler '{methodName}' responds with it and {Reason}");
        }

        foreach (var parameter in signature.InjectedParameters)
        {
            if (TypeAccessibility.Of(parameter.Type) == AccessLevel.Restricted)
            {
                AddHostOnly(
                    parameter.Locations.FirstOrDefault() ?? signature.Method.Locations.FirstOrDefault(),
                    parameter.Type,
                    $"the handler injects it through parameter '{parameter.Name}' and {Reason}"
                );
            }
        }

        void AddHostOnly(Location? location, ITypeSymbol type, string reason) =>
            issues.Add(
                new(
                    Descriptors.NotEffectivelyPublic,
                    location,
                    false,
                    null,
                    type.ToDisplayString(SymbolDisplayFormat.CSharpShortErrorMessageFormat),
                    Descriptors.AtLeastInternal,
                    reason
                )
                { HostOnly = true }
            );
    }

    /// <summary>
    ///     The class-level rules for a type with handler candidates: KRX004 (not a class), KRX006, KRX007, KRX012 (handler class), KRX015,
    ///     KRX025, and for an instance handler class (owner decisions 72 to 80) the constructor Keryx calls with KRX007, KRX013, KRX016 and
    ///     KRX018 on its parameters, and KRX015 on inherited members. A static class may hold a handler with injected parameters (a static
    ///     container, owner decision 69; KRX014 is retired).
    /// </summary>
    public static void AnalyzeClass(INamedTypeSymbol type, IReadOnlyList<HandlerSignature> handlers, KeryxSymbols symbols, IssueCollector issues)
    {
        var typeName = type.ToDisplayString(SymbolDisplayFormat.CSharpShortErrorMessageFormat);
        var typeLocation = type.Locations.FirstOrDefault();

        if (type.TypeKind != TypeKind.Class)
        {
            var kind = type switch
            {
                { TypeKind: TypeKind.Struct, IsRecord: true } => "a record struct",
                { TypeKind: TypeKind.Struct } => "a struct",
                { TypeKind: TypeKind.Interface } => "an interface",
                _ => "a " + type.TypeKind.ToString().ToLowerInvariant(),
            };
            issues.Add(Descriptors.InvalidHandlerClass, typeLocation, typeName, $"is a handler class, so it must be a class or record class, not {kind}");
        }

        if (handlers.Count > 1)
        {
            foreach (var handler in handlers)
            {
                issues.Add(Descriptors.MultipleHandlersInClass, handler.Method.Locations.FirstOrDefault(), typeName);
            }
        }

        if (MessageType.HasTypeParameters(type))
        {
            issues.Add(Descriptors.UnsupportedTypeShape, typeLocation, typeName, "is a handler class, so it cannot have type parameters or be nested in a generic type");
        }

        // An instance handler class (owner decisions 69 and 72 to 80): every handler method of the class is an instance method. A class that
        // mixes the two is KRX006 already, and is checked as a static handler's class.
        var instance = type.TypeKind == TypeKind.Class && handlers.Count > 0 && handlers.All(static h => !h.Method.IsStatic);
        if (instance)
        {
            AnalyzeInstanceClass(type, typeName, typeLocation, symbols, issues);
        }
        else
        {
            AnalyzeStaticHandlerClass(type, handlers, typeName, typeLocation, issues);
        }

        // KRX025: a static handler's class is stateless and Keryx never disposes its object (owner decision 45). Owner decision 79 lifts it
        // for instance handler classes: a host that composes a disposable one disposes every instance its contexts build with the scope
        // that built it.
        if (!instance && DisposableInterface(type) is { } disposable)
        {
            issues.Add(Descriptors.DisposableHandlerClass, typeLocation, typeName, disposable.ToDisplayString(SymbolDisplayFormat.CSharpErrorMessageFormat));
        }

        // OQ-83 (owner decision 55): a member cannot be named like its enclosing type (CS0542), so a handler class named like a generated
        // member cannot take that member.
        if (IsReservedName(type.Name))
        {
            issues.Add(Descriptors.ReservedHandlerMember, typeLocation, typeName, "is named like a member Keryx generates in handler classes; rename it");
        }

        foreach (var member in type.GetMembers())
        {
            if (member.IsImplicitlyDeclared || !IsReservedName(member.Name) || KeryxSymbols.IsKeryxGenerated(member))
            {
                continue;
            }

            issues.Add(Descriptors.ReservedHandlerMember, member.Locations.FirstOrDefault() ?? typeLocation, typeName, $"declares '{member.Name}', a name Keryx generates in handler classes");
        }

        if (instance)
        {
            // Owner decision 80: an instance handler class may derive from a base class, whose accessible members the generated
            // InvokeAsync would hide (CS0108). A base that is itself a handler class gets a generated InvokeAsync the generator of this
            // compilation does not see yet, so it counts as declaring one.
            foreach (var (name, declaringType) in InheritedReservedNames(type, symbols))
            {
                issues.Add(
                    Descriptors.ReservedHandlerMember,
                    typeLocation,
                    typeName,
                    $"inherits '{name}' from '{declaringType.ToDisplayString(SymbolDisplayFormat.CSharpShortErrorMessageFormat)}', a name Keryx generates in handler classes"
                );
            }
        }

        var injected = handlers.SelectMany(static h => h.InjectedParameters).ToArray();

        // OQ-96: a static container whose handler injects services gets a generated nested Invoker class (owner decision 70), so a member
        // named Invoker would collide with it (CS0102), and a container named Invoker could not hold it (CS0542). Elsewhere the name is free.
        if (type.IsStatic && injected.Length > 0)
        {
            if (type.Name == InvokerClassName)
            {
                issues.Add(Descriptors.ReservedHandlerMember, typeLocation, typeName, $"is named '{InvokerClassName}', the name of the class Keryx generates in a static container whose handler injects services; rename it");
            }

            foreach (var member in type.GetMembers(InvokerClassName))
            {
                // A generic nested type (Invoker<T>) has another arity, so it coexists with the generated non-generic class; methods of any
                // arity, fields, properties, events and non-generic nested types collide.
                if (member.IsImplicitlyDeclared || KeryxSymbols.IsKeryxGenerated(member) || member is INamedTypeSymbol { Arity: > 0 })
                {
                    continue;
                }

                issues.Add(
                    Descriptors.ReservedHandlerMember,
                    member.Locations.FirstOrDefault() ?? typeLocation,
                    typeName,
                    $"declares '{InvokerClassName}', the name of the class Keryx generates in a static container whose handler injects services; rename it"
                );
            }
        }
    }

    /// <summary>
    ///     Whether a type with handler candidates is an instance handler class (owner decisions 69 and 72): a class whose handler methods are
    ///     all instance methods. A class that mixes static and instance handlers is KRX006 and is checked as a static handler's class.
    /// </summary>
    public static bool IsInstanceHandlerClass(INamedTypeSymbol type, ImmutableArray<IMethodSymbol> candidates) =>
        type.TypeKind == TypeKind.Class && !candidates.IsEmpty && candidates.All(static m => !m.IsStatic);

    /// <summary>
    ///     KRX027 (owner decision 77; ADR 0001, Instance handler classes, First use and concurrency): the mutable instance state of an instance
    ///     handler class, which one instance shares among every call of its pipeline in a scope (every call in the process for a shared,
    ///     parameterless one), concurrent calls included. Reported: a non-readonly instance field, a field-like instance event (its backing
    ///     field), an instance property with a <c>set</c> accessor (an <c>init</c> accessor is not), and a primary-constructor parameter that
    ///     a member body writes (an assignment, a compound assignment, <c>??=</c>, <c>++</c> or <c>--</c>, or a <c>ref</c> or <c>out</c>
    ///     argument), declared in the class (on the member, or on the parameter) or in a base class declared in the same compilation (on the
    ///     class, naming the member). Static members are not reported (open-questions OQ-104). A warning: the generators build the handler as
    ///     usual. Only the analyzer runs this, on every analysis of an instance handler class, so it checks a member's kind before its
    ///     attributes, and builds the class's display name and the set of reported names only once it reports.
    /// </summary>
    public static void AnalyzeMutableState(INamedTypeSymbol type, IssueCollector issues)
    {
        string? typeName = null;
        var typeLocation = type.Locations.FirstOrDefault();
        HashSet<string>? reported = null;
        for (var current = type; current is { SpecialType: not SpecialType.System_Object, TypeKind: TypeKind.Class }; current = current.BaseType)
        {
            var inherited = !SymbolEqualityComparer.Default.Equals(current, type);
            if (inherited && !SymbolEqualityComparer.Default.Equals(current.ContainingAssembly, type.ContainingAssembly))
            {
                // Only a base declared in the same compilation: its author can change it here.
                break;
            }

            foreach (var member in current.GetMembers())
            {
                if (member.IsStatic || member.IsImplicitlyDeclared)
                {
                    continue;
                }

                var what = member switch
                {
                    IFieldSymbol { IsReadOnly: false, IsConst: false } => "non-readonly field",
                    IPropertySymbol { SetMethod: { IsInitOnly: false } } => "settable property",
                    IEventSymbol @event when IsFieldLikeEvent(@event) => "field-like event",
                    _ => null,
                };
                if (what is null || KeryxSymbols.IsKeryxGenerated(member) || !( reported ??= new(StringComparer.Ordinal) ).Add(member.Name))
                {
                    continue;
                }

                typeName ??= type.ToDisplayString(SymbolDisplayFormat.CSharpShortErrorMessageFormat);
                issues.Add(
                    Descriptors.MutableInstanceHandlerState,
                    inherited ? typeLocation : member.Locations.FirstOrDefault() ?? typeLocation,
                    typeName,
                    inherited
                        ? $"inherits the {what} '{member.Name}' from '{current.OriginalDefinition.ToDisplayString(SymbolDisplayFormat.CSharpShortErrorMessageFormat)}'"
                        : $"declares the {what} '{member.Name}'"
                );
            }

            foreach (var parameter in ReassignedPrimaryConstructorParameters(current))
            {
                if (!( reported ??= new(StringComparer.Ordinal) ).Add(parameter.Name))
                {
                    continue;
                }

                typeName ??= type.ToDisplayString(SymbolDisplayFormat.CSharpShortErrorMessageFormat);
                issues.Add(
                    Descriptors.MutableInstanceHandlerState,
                    inherited ? typeLocation : parameter.Locations.FirstOrDefault() ?? typeLocation,
                    typeName,
                    inherited
                        ? $"inherits the state of '{current.OriginalDefinition.ToDisplayString(SymbolDisplayFormat.CSharpShortErrorMessageFormat)}', whose members write its primary-constructor parameter '{parameter.Name}'"
                        : $"writes its primary-constructor parameter '{parameter.Name}' in a member, which makes it a field every call shares"
                );
            }
        }
    }

    /// <summary>
    ///     Whether an event is field-like (<c>public event EventHandler? Changed;</c>), so it has a non-readonly backing delegate field that the
    ///     compiler declares, which every call of a shared instance shares; an event with explicit <c>add</c> and <c>remove</c> accessors, or an
    ///     abstract or extern one, has none.
    /// </summary>
    private static bool IsFieldLikeEvent(IEventSymbol @event) =>
        @event is { IsAbstract: false, IsExtern: false } && @event.DeclaringSyntaxReferences.Any(static r => r.GetSyntax() is VariableDeclaratorSyntax);

    /// <summary>
    ///     The primary-constructor parameters of a class (not a record: a positional record class is KRX007) that a member body writes: an
    ///     identifier with the parameter's name that is the target of an assignment of any kind (a deconstruction included), of <c>++</c> or
    ///     <c>--</c>, or a <c>ref</c> or <c>out</c> argument, in the declaration that has the parameter list. Found by syntax, conservatively:
    ///     an identifier that a lambda, local function, method or accessor parameter, a local or pattern variable, or a member of the class
    ///     or of a base class (which the name binds to instead, CS9179) with the same name could also mean is not counted, nor one in a nested
    ///     type, an object or <c>with</c> initializer, or after a dot. A write in a field or property initializer runs once, while the
    ///     instance is constructed, and does not make the parameter captured state, so it is not counted either, unless it is inside a lambda
    ///     or local function there, which captures the parameter. The declaration's members are walked once, for every parameter.
    /// </summary>
    private static IEnumerable<IParameterSymbol> ReassignedPrimaryConstructorParameters(INamedTypeSymbol type)
    {
        if (type.IsRecord || type.InstanceConstructors.FirstOrDefault(IsPrimaryConstructor) is not { Parameters.IsEmpty: false } primary)
        {
            yield break;
        }

        HashSet<string>? written = null;
        foreach (var reference in type.DeclaringSyntaxReferences)
        {
            if (reference.GetSyntax() is ClassDeclarationSyntax { ParameterList: not null } declaration)
            {
                written = WrittenNames(declaration, primary.Parameters);
                break;
            }
        }

        if (written is null)
        {
            yield break;
        }

        foreach (var parameter in primary.Parameters)
        {
            if (written.Contains(parameter.Name) && !IsMemberName(type, parameter.Name))
            {
                yield return parameter;
            }
        }
    }

    /// <summary>
    ///     Whether <paramref name="name" /> is a member of the class, or a member of a base class the class can see, which an identifier in the
    ///     class's members binds to before a primary-constructor parameter of that name (CS9179 for a base's).
    /// </summary>
    private static bool IsMemberName(INamedTypeSymbol type, string name)
    {
        if (!type.GetMembers(name).IsEmpty)
        {
            return true;
        }

        for (var current = type.BaseType; current is { SpecialType: not SpecialType.System_Object }; current = current.BaseType)
        {
            foreach (var member in current.GetMembers(name))
            {
                if (member.DeclaredAccessibility is not Accessibility.Private
                 && ( member.DeclaredAccessibility is not ( Accessibility.Internal or Accessibility.ProtectedAndInternal )
                     || member.ContainingAssembly.GivesAccessTo(type.ContainingAssembly) ))
                {
                    return true;
                }
            }
        }

        return false;
    }

    /// <summary>
    ///     The names of <paramref name="parameters" /> that a member of <paramref name="declaration" /> writes (see
    ///     <see cref="ReassignedPrimaryConstructorParameters" />), in one walk over the members.
    /// </summary>
    private static HashSet<string> WrittenNames(ClassDeclarationSyntax declaration, ImmutableArray<IParameterSymbol> parameters)
    {
        var names = new HashSet<string>(StringComparer.Ordinal);
        foreach (var parameter in parameters)
        {
            names.Add(parameter.Name);
        }

        var written = new HashSet<string>(StringComparer.Ordinal);
        foreach (var member in declaration.Members)
        {
            if (member is BaseTypeDeclarationSyntax or DelegateDeclarationSyntax)
            {
                continue;
            }

            foreach (var identifier in member.DescendantNodes(static n => n is not BaseTypeDeclarationSyntax).OfType<IdentifierNameSyntax>())
            {
                var name = identifier.Identifier.ValueText;
                if (names.Contains(name)
                 && !written.Contains(name)
                 && IsWritten(identifier)
                 && !RunsOnlyAtConstruction(identifier, member)
                 && !IsShadowed(identifier, member, name))
                {
                    written.Add(name);
                }
            }
        }

        return written;
    }

    /// <summary>
    ///     Whether an identifier is in a field, field-like event or property initializer of <paramref name="member" />, outside any lambda,
    ///     anonymous method or local function there: code that runs once, while the instance is constructed.
    /// </summary>
    private static bool RunsOnlyAtConstruction(IdentifierNameSyntax identifier, MemberDeclarationSyntax member)
    {
        if (member is not ( BaseFieldDeclarationSyntax or PropertyDeclarationSyntax ))
        {
            return false;
        }

        foreach (var ancestor in identifier.Ancestors())
        {
            switch (ancestor)
            {
                case AnonymousFunctionExpressionSyntax or LocalFunctionStatementSyntax:
                    return false;
                case EqualsValueClauseSyntax { Parent: VariableDeclaratorSyntax { Parent.Parent: BaseFieldDeclarationSyntax } }:
                case EqualsValueClauseSyntax { Parent: PropertyDeclarationSyntax }:
                    return true;
            }

            if (ancestor == member)
            {
                break;
            }
        }

        return false;
    }

    /// <summary>Whether an identifier is written: the target of an assignment, <c>++</c>/<c>--</c>, or a <c>ref</c>/<c>out</c> argument.</summary>
    private static bool IsWritten(IdentifierNameSyntax identifier)
    {
        SyntaxNode node = identifier;
        while (node.Parent is ParenthesizedExpressionSyntax parenthesized)
        {
            node = parenthesized;
        }

        switch (node.Parent)
        {
            case AssignmentExpressionSyntax assignment when assignment.Left == node:
                return assignment.Parent is not InitializerExpressionSyntax;
            case PrefixUnaryExpressionSyntax prefix when prefix.IsKind(SyntaxKind.PreIncrementExpression) || prefix.IsKind(SyntaxKind.PreDecrementExpression):
                return true;
            case PostfixUnaryExpressionSyntax postfix when postfix.IsKind(SyntaxKind.PostIncrementExpression) || postfix.IsKind(SyntaxKind.PostDecrementExpression):
                return true;
            case ArgumentSyntax argument when argument.Parent is TupleExpressionSyntax:
                // A deconstruction: (name, other) = value, possibly nested.
                SyntaxNode tuple = argument.Parent;
                while (tuple.Parent is ArgumentSyntax { Parent: TupleExpressionSyntax outer })
                {
                    tuple = outer;
                }

                return tuple.Parent is AssignmentExpressionSyntax deconstruction && deconstruction.Left == tuple;
            case ArgumentSyntax argument:
                return argument.RefKindKeyword.IsKind(SyntaxKind.RefKeyword) || argument.RefKindKeyword.IsKind(SyntaxKind.OutKeyword);
            default:
                return false;
        }
    }

    /// <summary>
    ///     Whether the name could mean something other than the primary-constructor parameter where the identifier is: a parameter of an
    ///     enclosing method, accessor, local function or lambda, or a local, pattern or loop variable, a catch variable or an <c>out var</c>
    ///     declared anywhere in the member.
    /// </summary>
    private static bool IsShadowed(IdentifierNameSyntax identifier, MemberDeclarationSyntax member, string name)
    {
        foreach (var ancestor in identifier.Ancestors())
        {
            var parameters = ancestor switch
            {
                BaseMethodDeclarationSyntax method => method.ParameterList.Parameters,
                LocalFunctionStatementSyntax local => local.ParameterList.Parameters,
                ParenthesizedLambdaExpressionSyntax lambda => lambda.ParameterList.Parameters,
                AnonymousMethodExpressionSyntax { ParameterList: { } anonymous } => anonymous.Parameters,
                IndexerDeclarationSyntax indexer => indexer.ParameterList.Parameters,
                _ => default,
            };
            foreach (var parameter in parameters)
            {
                if (parameter.Identifier.ValueText == name)
                {
                    return true;
                }
            }

            if (ancestor is SimpleLambdaExpressionSyntax simple && simple.Parameter.Identifier.ValueText == name
             || ancestor is AccessorDeclarationSyntax { Keyword.ValueText: "set" or "init" } && name == "value")
            {
                return true;
            }

            if (ancestor == member)
            {
                break;
            }
        }

        foreach (var node in member.DescendantNodes())
        {
            var declared = node switch
            {
                VariableDeclaratorSyntax variable => variable.Identifier,
                SingleVariableDesignationSyntax designation => designation.Identifier,
                ForEachStatementSyntax loop => loop.Identifier,
                CatchDeclarationSyntax catchDeclaration => catchDeclaration.Identifier,
                FromClauseSyntax from => from.Identifier,
                LetClauseSyntax let => let.Identifier,
                JoinClauseSyntax join => join.Identifier,
                QueryContinuationSyntax continuation => continuation.Identifier,
                _ => default,
            };
            if (declared.ValueText == name)
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>
    ///     KRX007 for a static handler's class: no instance constructor (Keryx generates it), <c>object</c> as its base class (owner decision
    ///     57), and, when it is non-static and its handler injects services so it is constructed, not <c>abstract</c> and without
    ///     <c>required</c> members.
    /// </summary>
    private static void AnalyzeStaticHandlerClass(INamedTypeSymbol type, IReadOnlyList<HandlerSignature> handlers, string typeName, Location? typeLocation, IssueCollector issues)
    {
        var injected = handlers.SelectMany(static h => h.InjectedParameters).ToArray();

        foreach (var constructor in type.InstanceConstructors)
        {
            if (constructor.IsImplicitlyDeclared || KeryxSymbols.IsKeryxGenerated(constructor))
            {
                continue;
            }

            issues.Add(
                Descriptors.InvalidHandlerConstructor,
                constructor.Locations.FirstOrDefault() ?? typeLocation,
                typeName,
                IsPrimaryConstructor(constructor)
                    ? "declares a primary constructor; Keryx generates the constructor of a static handler's class from the handler's injected parameters (make 'Handle' an instance method to take services through a constructor)"
                    : "declares an instance constructor; Keryx generates the constructor of a static handler's class from the handler's injected parameters (make 'Handle' an instance method to take services through a constructor)"
            );
        }

        // OQ-84 (owner decision 57): a static handler's class derives from object directly, so no inherited member can collide with a
        // generated one (CS0108), no handler class derives from another, and the generated constructor needs no base constructor. Interfaces
        // are allowed. An instance handler class may derive from a base class (owner decision 80).
        if (type.TypeKind == TypeKind.Class && type.BaseType is { SpecialType: not SpecialType.System_Object } baseType)
        {
            if (baseType.TypeKind == TypeKind.Error)
            {
                // The compiler reports the unresolved base type; the generator skips the class.
                issues.Invalidate();
            }
            else
            {
                issues.Add(
                    Descriptors.InvalidHandlerConstructor,
                    typeLocation,
                    typeName,
                    $"derives from '{baseType.ToDisplayString(SymbolDisplayFormat.CSharpShortErrorMessageFormat)}', but a static handler's class derives from object directly (it may implement interfaces), because Keryx generates its members and constructor; an instance handler class may derive from a base class"
                );
            }
        }

        if (!type.IsStatic && type.TypeKind == TypeKind.Class && injected.Length > 0)
        {
            // OQ-34: a host's pipeline context constructs a referenced handler class with injected parameters with `new` (owner decision
            // 42), and unit tests construct any handler class; the host calls its own through the static entry instead (owner decision 44).
            if (type.IsAbstract)
            {
                issues.Add(
                    Descriptors.InvalidHandlerConstructor,
                    typeLocation,
                    typeName,
                    "has injected parameters, so a host constructs it, but it is abstract"
                );
            }

            if (RequiredMembers(type, inherited: false) is { Count: > 0 } required)
            {
                issues.Add(
                    Descriptors.InvalidHandlerConstructor,
                    typeLocation,
                    typeName,
                    $"has injected parameters, so a host constructs it, but it has required members ({string.Join(", ", required.Select(static m => $"'{m}'"))}) that the generated constructor does not set"
                );
            }
        }
    }

    /// <summary>
    ///     The rules of an instance handler class (ADR 0001, Instance handler classes; owner decisions 74 and 80): the one constructor Keryx
    ///     calls (KRX007: exactly one non-private constructor, public outside a host, not protected), a class that a host can construct with
    ///     <c>new</c> (KRX007: not abstract, no <c>required</c> members declared or inherited, OQ-102, not a positional record), and its
    ///     constructor's parameters (KRX013, KRX016, KRX018), which the pipeline context resolves like injected parameters. A base class is
    ///     allowed; one that does not resolve stops generation (the compiler reports it).
    /// </summary>
    private static void AnalyzeInstanceClass(INamedTypeSymbol type, string typeName, Location? typeLocation, KeryxSymbols symbols, IssueCollector issues)
    {
        for (var current = type.BaseType; current is not null; current = current.BaseType)
        {
            if (current.TypeKind == TypeKind.Error)
            {
                issues.Invalidate();
                break;
            }
        }

        if (type.IsAbstract)
        {
            // Its constructors are moot: a host cannot construct it at all.
            issues.Add(Descriptors.InvalidHandlerConstructor, typeLocation, typeName, "is an instance handler class, so a host constructs it, but it is abstract");
            return;
        }

        if (RequiredMembers(type, inherited: true) is { Count: > 0 } required)
        {
            // OQ-102: the host's new H(...) does not set them, and a [SetsRequiredMembers] constructor does not exempt the class.
            issues.Add(
                Descriptors.InvalidHandlerConstructor,
                typeLocation,
                typeName,
                $"is an instance handler class, so a host constructs it, but it has required members ({string.Join(", ", required.Select(static m => $"'{m}'"))}) that the host's 'new' does not set"
            );
        }

        var constructors = CallableConstructors(type);
        if (type.IsRecord && constructors.FirstOrDefault(IsPrimaryConstructor) is { } positional)
        {
            issues.Add(
                Descriptors.InvalidHandlerConstructor,
                positional.Locations.FirstOrDefault() ?? typeLocation,
                typeName,
                "is a positional record class; its parameters would become public properties and take part in equality, so take the services through an ordinary constructor, or make it a class with a primary constructor"
            );
            return;
        }

        switch (constructors.Count)
        {
            case 0:
                issues.Add(
                    Descriptors.InvalidHandlerConstructor,
                    typeLocation,
                    typeName,
                    "is an instance handler class, but it has no non-private constructor for a host to call; declare one (or none, for the implicit parameterless one)"
                );
                return;
            case > 1:
                var list = string.Join(", ", constructors.Select(static c => $"'{c.ToDisplayString(SymbolDisplayFormat.CSharpShortErrorMessageFormat)}'"));
                foreach (var extra in constructors)
                {
                    issues.Add(
                        Descriptors.InvalidHandlerConstructor,
                        extra.Locations.FirstOrDefault() ?? typeLocation,
                        typeName,
                        $"is an instance handler class with {constructors.Count} non-private constructors ({list}); a host calls exactly one, so keep one and make the others private"
                    );
                }

                return;
        }

        var constructor = constructors[0];
        var constructorLocation = constructor.IsImplicitlyDeclared ? typeLocation : constructor.Locations.FirstOrDefault() ?? typeLocation;
        switch (constructor.DeclaredAccessibility)
        {
            case Accessibility.Protected or Accessibility.ProtectedAndInternal:
                issues.Add(
                    Descriptors.InvalidHandlerConstructor,
                    constructorLocation,
                    typeName,
                    "is an instance handler class whose constructor is protected; a host calls it, so make it public (or internal, in a host)"
                );
                break;
            case not Accessibility.Public:
                issues.Add(
                    new(
                        Descriptors.InvalidHandlerConstructor,
                        constructorLocation,
                        true,
                        null,
                        typeName,
                        "is an instance handler class whose constructor is not public; a host that references this assembly calls it, and this assembly is not a host"
                    )
                );
                break;
        }

        var seenCancellationToken = false;
        foreach (var parameter in constructor.Parameters)
        {
            var location = parameter.Locations.FirstOrDefault() ?? constructorLocation;
            var invalid = false;
            if (parameter.RefKind != RefKind.None)
            {
                issues.Add(Descriptors.InvalidHandlerParameterKind, location, parameter.Name, $"is '{RefKindText(parameter.RefKind)}'; the host passes constructor parameters by value");
                invalid = true;
            }

            if (parameter.IsParams)
            {
                issues.Add(Descriptors.InvalidHandlerParameterKind, location, parameter.Name, "is 'params'; the host passes constructor parameters one by one");
                invalid = true;
            }

            if (symbols.IsCancellationToken(parameter.Type))
            {
                issues.Add(
                    Descriptors.InvalidHandlerParameterKind,
                    location,
                    parameter.Name,
                    seenCancellationToken
                        ? "is a second CancellationToken; the token is per call, so take it in Handle"
                        : "is a CancellationToken; the token is per call, so take it in Handle"
                );
                seenCancellationToken = true;
                continue;
            }

            if (UnstorableKind(parameter.Type) is { } unstorable)
            {
                issues.Add(
                    Descriptors.InvalidHandlerParameterKind,
                    location,
                    parameter.Name,
                    $"is {unstorable}; a constructor parameter is a service the pipeline context resolves and holds"
                );
                invalid = true;
            }

            if (!invalid)
            {
                AnalyzeConstructorParameter(parameter, location, issues);
            }
        }
    }

    /// <summary>
    ///     KRX016 and KRX018 on one parameter of the constructor Keryx calls: outside a host its type must be effectively public (a host that
    ///     references the assembly passes it); in a host at least <c>internal</c>, because the generated pipeline context outside the class
    ///     names it (OQ-24); a <c>[FromKeyedServices]</c> key is a compile-time constant.
    /// </summary>
    private static void AnalyzeConstructorParameter(IParameterSymbol parameter, Location? location, IssueCollector issues)
    {
        var access = TypeAccessibility.Of(parameter.Type);
        var typeText = parameter.Type.ToDisplayString(SymbolDisplayFormat.CSharpShortErrorMessageFormat);
        if (access != AccessLevel.Public)
        {
            issues.Add(
                new(
                    Descriptors.NotEffectivelyPublic,
                    location,
                    true,
                    null,
                    typeText,
                    Descriptors.Public,
                    $"the instance handler class's constructor takes it through parameter '{parameter.Name}', a host that references this assembly calls that constructor, and this assembly is not a host"
                )
            );
        }

        if (access == AccessLevel.Restricted)
        {
            issues.Add(
                new(
                    Descriptors.NotEffectivelyPublic,
                    location,
                    false,
                    null,
                    typeText,
                    Descriptors.AtLeastInternal,
                    $"the instance handler class's constructor takes it through parameter '{parameter.Name}' and the host's generated pipeline context, outside the class, passes it"
                )
                { HostOnly = true }
            );
        }

        AnalyzeServiceKey(parameter, location, issues);
    }

    /// <summary>
    ///     The constructors of an instance handler class a host could call (owner decision 74): every non-private instance constructor the
    ///     class declares, ordinary or primary; when it declares none, the implicit parameterless one. Compiler-synthesized constructors (a
    ///     record's copy constructor, the implicit parameterless one once another exists) are not among them. Exactly one is the constructor
    ///     Keryx calls (KRX007 otherwise).
    /// </summary>
    public static IReadOnlyList<IMethodSymbol> CallableConstructors(INamedTypeSymbol type)
    {
        var declared = type.InstanceConstructors.Where(static c => !c.IsImplicitlyDeclared).ToArray();
        if (declared.Length == 0)
        {
            return [.. type.InstanceConstructors.Where(static c => c.Parameters.IsEmpty && c.DeclaredAccessibility != Accessibility.Private)];
        }

        return [.. declared.Where(static c => c.DeclaredAccessibility != Accessibility.Private).OrderBy(static c => c, Comparer<IMethodSymbol>.Create(static (l, r) => CompareLocations(l, r)))];
    }

    /// <summary>The constructor Keryx calls for an instance handler class, or <see langword="null" /> when there is not exactly one (KRX007).</summary>
    public static IMethodSymbol? InstanceConstructor(INamedTypeSymbol type) => CallableConstructors(type) is [var constructor] ? constructor : null;

    /// <summary>
    ///     The names KRX015 reserves that an instance handler class inherits (owner decision 80): accessible members of its base classes named
    ///     <see cref="InvokerName" /> or starting with <see cref="ReservedMemberPrefix" />, and <see cref="InvokerName" /> for a base class
    ///     that is itself a handler class, whose generated <c>InvokeAsync</c> the generator of this compilation does not see. Each name once,
    ///     with the nearest base that declares it.
    /// </summary>
    private static List<(string Name, INamedTypeSymbol DeclaringType)> InheritedReservedNames(INamedTypeSymbol type, KeryxSymbols symbols)
    {
        var names = new List<(string, INamedTypeSymbol)>();
        var seen = new HashSet<string>(StringComparer.Ordinal);
        for (var current = type.BaseType; current is { SpecialType: not SpecialType.System_Object, TypeKind: not TypeKind.Error }; current = current.BaseType)
        {
            foreach (var member in current.GetMembers())
            {
                if (!member.IsImplicitlyDeclared && IsReservedName(member.Name) && IsAccessibleFromDerived(member, type) && seen.Add(member.Name))
                {
                    names.Add((member.Name, current));
                }
            }

            if (!GetCandidates(current, symbols).IsEmpty && seen.Add(InvokerName))
            {
                names.Add((InvokerName, current));
            }
        }

        return names;
    }

    /// <summary>Whether a member of a base class is accessible in a class that derives from it (not private; internal only within reach).</summary>
    private static bool IsAccessibleFromDerived(ISymbol member, INamedTypeSymbol derived) =>
        member.DeclaredAccessibility switch
        {
            Accessibility.Public or Accessibility.Protected or Accessibility.ProtectedOrInternal => true,
            Accessibility.Internal or Accessibility.ProtectedAndInternal => member.ContainingAssembly is { } assembly
                                                                            && ( SymbolEqualityComparer.Default.Equals(assembly, derived.ContainingAssembly)
                                                                              || assembly.GivesAccessTo(derived.ContainingAssembly) ),
            _ => false,
        };

    /// <summary>
    ///     Whether a type is the <c>Invoker</c> the handler generator adds to a static container (owner decision 70): a nested class named
    ///     <see cref="InvokerClassName" /> with Keryx's type-level <c>[GeneratedCode]</c>, inside a static class. A host names such a handler
    ///     by its container (OQ-100).
    /// </summary>
    public static bool IsStaticContainerInvoker(INamedTypeSymbol type) =>
        type is { Name: InvokerClassName, ContainingType.IsStatic: true } && KeryxSymbols.IsKeryxGenerated(type);

    /// <summary>
    ///     Whether a name is one KRX015 reserves in a handler class: <see cref="InvokerName" /> or one that starts with
    ///     <see cref="ReservedMemberPrefix" />. A static handler's class derives from object (KRX007), so only its own members are checked; an
    ///     instance handler class's inherited members are checked too (owner decision 80).
    /// </summary>
    private static bool IsReservedName(string name) => name == InvokerName || name.StartsWith(ReservedMemberPrefix, StringComparison.Ordinal);

    /// <summary>
    ///     The KRX004 rules for one type that is or contains a handler class: <c>partial</c> always, at least
    ///     <c>internal</c> (OQ-29; a host reaches a referenced internal handler class through unsafe accessors), never file-local.
    /// </summary>
    public static void AnalyzeContainingChainType(INamedTypeSymbol type, bool isHandlerClass, IssueCollector issues)
    {
        var typeName = type.ToDisplayString(SymbolDisplayFormat.CSharpShortErrorMessageFormat);
        var location = type.Locations.FirstOrDefault();
        var subject = isHandlerClass ? "Keryx generates the other half of this handler class" : "it contains a handler class Keryx generates into";

        if (!IsPartial(type))
        {
            issues.Add(
                new(
                    Descriptors.InvalidHandlerClass,
                    location,
                    false,
                    ImmutableDictionary<string, string?>.Empty.Add(Descriptors.AddPartialProperty, "true"),
                    typeName,
                    $"must be partial, because {subject}"
                )
            );
        }

        if (type.IsFileLocal)
        {
            issues.Add(Descriptors.InvalidHandlerClass, location, typeName, $"cannot be file-local, because {subject} from another file");
        }

        if (TypeAccessibility.OfDeclaredAccessibility(type.DeclaredAccessibility) == AccessLevel.Restricted)
        {
            // OQ-29: generated host code outside the class reaches a handler class, so even a host cannot keep it private or protected.
            issues.Add(
                new(
                    Descriptors.InvalidHandlerClass,
                    location,
                    false,
                    ImmutableDictionary<string, string?>.Empty.Add(Descriptors.MakeInternalProperty, "true"),
                    typeName,
                    isHandlerClass
                        ? "must be public or internal, not private or protected, because generated code outside the class uses its handler"
                        : "must be public or internal, not private or protected, because it contains a handler class that generated code outside it uses"
                )
            );
        }
    }

    /// <summary>
    ///     Analyses one handler candidate the way the generator needs it: every rule that decides whether Keryx can generate its partial
    ///     (chain, class and method rules; not KRX001/KRX005, which count handlers across the compilation).
    /// </summary>
    public static HandlerSignature AnalyzeForGeneration(IMethodSymbol method, KeryxSymbols symbols, IssueCollector issues)
    {
        var type = method.ContainingType;
        var candidates = GetCandidates(type, symbols);
        if (candidates.Length != 1)
        {
            // KRX006: two InvokeAsync methods cannot be generated into one class.
            issues.Invalidate();
        }

        for (var current = type; current is not null; current = current.ContainingType)
        {
            AnalyzeContainingChainType(current, SymbolEqualityComparer.Default.Equals(current, type), issues);
        }

        var signature = AnalyzeMethod(method, symbols, issues);
        AnalyzeClass(type, [signature], symbols, issues);
        return signature;
    }

    /// <summary>
    ///     <c>System.IDisposable</c> or <c>System.IAsyncDisposable</c> when the type implements it, directly or through a base type or another
    ///     interface (KRX025), else <see langword="null" />.
    /// </summary>
    public static INamedTypeSymbol? DisposableInterface(INamedTypeSymbol type) =>
        type.AllInterfaces.FirstOrDefault(
            static i => i.SpecialType == SpecialType.System_IDisposable
             || i is { Name: "IAsyncDisposable", Arity: 0, ContainingType: null, ContainingNamespace: { Name: "System", ContainingNamespace.IsGlobalNamespace: true } }
        );

    /// <summary>
    ///     Whether a handler class implements <c>System.IDisposable</c> and whether it implements <c>System.IAsyncDisposable</c>, directly or
    ///     through a base type or another interface: how a host disposes an instance handler class it built (owner decision 79).
    /// </summary>
    public static (bool Disposable, bool AsyncDisposable) Disposability(INamedTypeSymbol type) =>
        (type.AllInterfaces.Any(static i => i.SpecialType == SpecialType.System_IDisposable), type.AllInterfaces.Any(IsAsyncDisposable));

    private static bool IsAsyncDisposable(INamedTypeSymbol type) =>
        type is { Name: "IAsyncDisposable", Arity: 0, ContainingType: null, ContainingNamespace: { Name: "System", ContainingNamespace.IsGlobalNamespace: true } };

    /// <summary>
    ///     The required fields and properties of a handler class, by name, in declaration order: the ones it declares, and with
    ///     <paramref name="inherited" /> those of its base classes too (an instance handler class may have a base, owner decision 80; a static
    ///     handler's class derives from object, KRX007, so it inherits none). A member a derived class overrides is listed once.
    /// </summary>
    private static List<string> RequiredMembers(INamedTypeSymbol type, bool inherited)
    {
        var names = new List<string>();
        for (var current = type; current is not null; current = inherited ? current.BaseType : null)
        {
            foreach (var member in current.GetMembers())
            {
                if (member is IPropertySymbol { IsRequired: true } or IFieldSymbol { IsRequired: true } && !names.Contains(member.Name))
                {
                    names.Add(member.Name);
                }
            }
        }

        return names;
    }

    public static bool IsPartial(INamedTypeSymbol type)
    {
        foreach (var reference in type.DeclaringSyntaxReferences)
        {
            if (reference.GetSyntax() is TypeDeclarationSyntax declaration && declaration.Modifiers.Any(SyntaxKind.PartialKeyword))
            {
                return true;
            }
        }

        return false;
    }

    public static Location? AttributeLocation(AttributeData attribute) => attribute.ApplicationSyntaxReference?.GetSyntax().GetLocation();

    /// <summary>
    ///     Whether two types are equal and differ only in nullable annotations. Oblivious annotations (from <c>#nullable disable</c> code)
    ///     match anything.
    /// </summary>
    public static bool DiffersInNullabilityOnly(ITypeSymbol actual, ITypeSymbol expected) =>
        SymbolEqualityComparer.Default.Equals(actual, expected) && NullabilityDiffers(actual, expected);

    private static bool NullabilityDiffers(ITypeSymbol actual, ITypeSymbol expected)
    {
        return ( actual.NullableAnnotation != NullableAnnotation.None
                && expected.NullableAnnotation != NullableAnnotation.None
                && actual.NullableAnnotation != expected.NullableAnnotation
                && !actual.IsValueType )
            || (actual, expected) switch
            {
                (IArrayTypeSymbol left, IArrayTypeSymbol right) => NullabilityDiffers(left.ElementType, right.ElementType),
                (INamedTypeSymbol left, INamedTypeSymbol right) => left.TypeArguments.Zip(right.TypeArguments, NullabilityDiffers).Any(static d => d),
                _ => false,
            };
    }

    private static void AnalyzeMessageParameter(
        HandlerSignature signature,
        IParameterSymbol parameter,
        KeryxSymbols symbols,
        IssueCollector issues,
        string methodName
    )
    {
        signature.MessageParameter = parameter;
        var method = signature.Method;
        var messageType = MessageType.ClassifyParameter(parameter, symbols);
        signature.MessageType = messageType.Type;
        var parameterLocation = parameter.Locations.FirstOrDefault() ?? method.Locations.FirstOrDefault();
        var parameterTypeName = parameter.Type.ToDisplayString(SymbolDisplayFormat.CSharpShortErrorMessageFormat);

        if (messageType.IsConflicting || ( messageType.IsConcrete && messageType.IsUnsupportedShape ))
        {
            // KRX011/KRX012 are reported on the type itself.
            issues.Invalidate();
            return;
        }

        if (messageType.IsNotificationOnly)
        {
            signature.Kind = HandlerKind.Notification;
            if (parameter.Type.TypeKind == TypeKind.TypeParameter)
            {
                issues.Invalidate();
                return;
            }

            if (TypeAccessibility.Of(parameter.Type) != AccessLevel.Public && !messageType.IsConcrete)
            {
                issues.Add(
                    new(
                        Descriptors.NotEffectivelyPublic,
                        parameterLocation,
                        true,
                        null,
                        parameterTypeName,
                        Descriptors.Public,
                        $"the notification handler '{methodName}' takes it and this assembly is not a host"
                    )
                );
            }

            AnalyzeNotificationReturn(signature, symbols, issues, methodName);
            return;
        }

        signature.Kind = messageType.IsStream ? HandlerKind.Stream : HandlerKind.Request;
        signature.ResponseType = messageType.IsStream ? messageType.ItemType : messageType.ResponseType;
        if (messageType.IsReceived)
        {
            AnalyzeReceivedEvent(signature, messageType, parameterLocation, symbols, issues, methodName, parameterTypeName);
            return;
        }

        if (!messageType.IsConcrete)
        {
            // An abstract or closed request type is a base of sealed request types and is never dispatched: each sealed case has its own
            // handler (ADR 0001, Requests and notifications).
            var what = parameter.Type switch
            {
                INamedTypeSymbol { TypeKind: TypeKind.Interface } => "the interface",
                INamedTypeSymbol { TypeKind: TypeKind.Class } named when MessageType.IsClosed(named) => "the closed type",
                INamedTypeSymbol { TypeKind: TypeKind.Class, IsAbstract: true } => "the abstract type",
                _ => "the type",
            };
            issues.Add(
                Descriptors.InvalidHandlerParameter,
                parameterLocation,
                methodName,
                $"must take a sealed request type, not {what} '{parameterTypeName}'; each sealed request type has its own handler"
            );
            return;
        }

        // KRX023: a request's one handler lives in the request's own assembly, so that assembly checks it is handled (KRX001) and every host
        // composes the same handler. Notifications may be handled anywhere.
        if (parameter.Type.ContainingAssembly is { } requestAssembly && !SymbolEqualityComparer.Default.Equals(requestAssembly, method.ContainingAssembly))
        {
            issues.Add(Descriptors.ForeignRequestHandler, parameterLocation, methodName, parameterTypeName, requestAssembly.Identity.Name);
        }

        if (signature.Kind == HandlerKind.Stream)
        {
            AnalyzeStreamReturn(signature, symbols, issues, methodName, parameterTypeName);
        }
        else
        {
            AnalyzeRequestReturn(signature, symbols, issues, methodName, parameterTypeName);
        }
    }

    /// <summary>
    ///     The rules of a received event's handler (ADR 0001, Received events). The handler may be in any assembly, so KRX023 does not apply;
    ///     it chooses the response, so it must have one (KRX002); and since the event and the response are type arguments of the request, no
    ///     request declaration checks that a referencing host can name them, so the handler does (KRX016).
    /// </summary>
    private static void AnalyzeReceivedEvent(
        HandlerSignature signature,
        MessageType messageType,
        Location? parameterLocation,
        KeryxSymbols symbols,
        IssueCollector issues,
        string methodName,
        string parameterTypeName
    )
    {
        var method = signature.Method;
        if (signature.ResponseType is not { } response)
        {
            AddReturnTypeIssue(
                signature,
                issues,
                methodName,
                $"returns '{ReturnTypeText(method)}', but a handler of '{parameterTypeName}' chooses the response with its return type: ValueTask<T>, Task<T> or T"
            );
            return;
        }

        if (HostComposer.FirstError(messageType.Type) is not null)
        {
            // The compiler reports the unresolved event or response type; the generator skips the handler.
            issues.Invalidate();
            return;
        }

        if (TypeAccessibility.Of(messageType.ReceivedEvent) != AccessLevel.Public)
        {
            AddNotPublic(parameterLocation, messageType.ReceivedEvent!, $"the handler '{methodName}' receives it and this assembly is not a host");
        }

        if (TypeAccessibility.Of(response) != AccessLevel.Public)
        {
            AddNotPublic(ReturnTypeLocation(method) ?? method.Locations.FirstOrDefault(), response, $"the handler '{methodName}' responds with it and this assembly is not a host");
        }

        AnalyzeRequestReturn(signature, symbols, issues, methodName, parameterTypeName);

        void AddNotPublic(Location? location, ITypeSymbol type, string reason) =>
            issues.Add(
                new(
                    Descriptors.NotEffectivelyPublic,
                    location,
                    true,
                    null,
                    type.ToDisplayString(SymbolDisplayFormat.CSharpShortErrorMessageFormat),
                    Descriptors.Public,
                    reason
                )
            );
    }

    private static void AnalyzeRequestReturn(HandlerSignature signature, KeryxSymbols symbols, IssueCollector issues, string methodName, string requestName)
    {
        var method = signature.Method;
        var returnType = method.ReturnType;
        if (signature.ResponseType is not { } response)
        {
            // A request with no response (IRequest): the handler returns nothing, synchronously or as a task.
            if (method.ReturnsVoid && !method.IsAsync)
            {
                signature.ReturnShape = ReturnShape.Void;
            }
            else if (SymbolEqualityComparer.Default.Equals(returnType, symbols.ValueTask))
            {
                signature.ReturnShape = ReturnShape.ValueTask;
            }
            else if (SymbolEqualityComparer.Default.Equals(returnType, symbols.Task))
            {
                signature.ReturnShape = ReturnShape.Task;
            }
            else
            {
                AddReturnTypeIssue(
                    signature,
                    issues,
                    methodName,
                    $"returns '{ReturnTypeText(method)}', but a handler of request '{requestName}', which has no response, returns ValueTask, Task or void (not async void)"
                );
            }

            return;
        }

        ITypeSymbol? result = null;
        if (SymbolEqualityComparer.Default.Equals(returnType, response))
        {
            signature.ReturnShape = ReturnShape.Synchronous;
            result = returnType;
        }
        else if (KeryxSymbols.Is(returnType, symbols.ValueTaskOfT) && SymbolEqualityComparer.Default.Equals(TypeArgument(returnType), response))
        {
            signature.ReturnShape = ReturnShape.ValueTaskOfT;
            result = TypeArgument(returnType);
        }
        else if (KeryxSymbols.Is(returnType, symbols.TaskOfT) && SymbolEqualityComparer.Default.Equals(TypeArgument(returnType), response))
        {
            signature.ReturnShape = ReturnShape.TaskOfT;
            result = TypeArgument(returnType);
        }

        if (result is null)
        {
            var responseName = response.ToDisplayString(SymbolDisplayFormat.CSharpShortErrorMessageFormat);
            var allowed = $"ValueTask<{responseName}>, Task<{responseName}> or {responseName}";
            AddReturnTypeIssue(signature, issues, methodName, $"returns '{ReturnTypeText(method)}', but a handler of request '{requestName}' returns {allowed}");
            return;
        }

        CheckNullability(signature, result, issues, methodName, requestName);
    }

    private static void AnalyzeStreamReturn(HandlerSignature signature, KeryxSymbols symbols, IssueCollector issues, string methodName, string requestName)
    {
        var method = signature.Method;
        var item = signature.ResponseType!;
        if (KeryxSymbols.Is(method.ReturnType, symbols.AsyncEnumerableOfT) && SymbolEqualityComparer.Default.Equals(TypeArgument(method.ReturnType), item))
        {
            signature.ReturnShape = ReturnShape.AsyncEnumerable;
            CheckNullability(signature, TypeArgument(method.ReturnType), issues, methodName, requestName);
            return;
        }

        AddReturnTypeIssue(
            signature,
            issues,
            methodName,
            $"returns '{ReturnTypeText(method)}', but a handler of stream request '{requestName}' returns IAsyncEnumerable<{item.ToDisplayString(SymbolDisplayFormat.CSharpShortErrorMessageFormat)}>"
        );
    }

    private static void AnalyzeNotificationReturn(HandlerSignature signature, KeryxSymbols symbols, IssueCollector issues, string methodName)
    {
        var returnType = signature.Method.ReturnType;
        if (SymbolEqualityComparer.Default.Equals(returnType, symbols.ValueTask))
        {
            signature.ReturnShape = ReturnShape.ValueTask;
        }
        else if (SymbolEqualityComparer.Default.Equals(returnType, symbols.Task))
        {
            signature.ReturnShape = ReturnShape.Task;
        }
        else
        {
            AddReturnTypeIssue(signature, issues, methodName, $"returns '{ReturnTypeText(signature.Method)}', but a notification handler returns ValueTask or Task");
        }
    }

    private static void CheckNullability(HandlerSignature signature, ITypeSymbol result, IssueCollector issues, string methodName, string requestName)
    {
        if (!DiffersInNullabilityOnly(result, signature.ResponseType!))
        {
            return;
        }

        signature.NullabilityDiffers = true;
        issues.Add(
            Descriptors.ResponseNullabilityMismatch,
            ReturnTypeLocation(signature.Method) ?? signature.Method.Locations.FirstOrDefault(),
            methodName,
            result.ToDisplayString(SymbolDisplayFormat.CSharpShortErrorMessageFormat.AddMiscellaneousOptions(SymbolDisplayMiscellaneousOptions.IncludeNullableReferenceTypeModifier)),
            requestName,
            signature.ResponseType!.ToDisplayString(SymbolDisplayFormat.CSharpShortErrorMessageFormat.AddMiscellaneousOptions(SymbolDisplayMiscellaneousOptions.IncludeNullableReferenceTypeModifier))
        );
    }

    private static void AddReturnTypeIssue(HandlerSignature signature, IssueCollector issues, string methodName, string reason) =>
        issues.Add(
            new(
                Descriptors.InvalidHandlerSignature,
                ReturnTypeLocation(signature.Method) ?? signature.Method.Locations.FirstOrDefault(),
                false,
                ImmutableDictionary<string, string?>.Empty.Add(Descriptors.ReasonProperty, Descriptors.ReturnTypeReason),
                methodName,
                signature.Method.IsAsync && signature.Method.ReturnsVoid ? "cannot be 'async void'" : reason
            )
        );

    private static void AnalyzeInjectedParameter(IParameterSymbol parameter, Location? location, IssueCollector issues)
    {
        if (TypeAccessibility.Of(parameter.Type) != AccessLevel.Public)
        {
            issues.Add(
                new(
                    Descriptors.NotEffectivelyPublic,
                    location,
                    true,
                    null,
                    parameter.Type.ToDisplayString(SymbolDisplayFormat.CSharpShortErrorMessageFormat),
                    Descriptors.Public,
                    $"the handler injects it through parameter '{parameter.Name}', the generated public constructor takes it, and this assembly is not a host"
                )
            );
        }

        AnalyzeServiceKey(parameter, location, issues);
    }

    /// <summary>KRX018: a <c>[FromKeyedServices]</c> key on a handler's injected parameter or constructor parameter is a compile-time constant.</summary>
    private static void AnalyzeServiceKey(IParameterSymbol parameter, Location? location, IssueCollector issues)
    {
        foreach (var attribute in parameter.GetAttributes())
        {
            if (!IsFromKeyedServices(attribute))
            {
                continue;
            }

            var attributeLocation = AttributeLocation(attribute) ?? location;
            if (attribute.ConstructorArguments.IsEmpty)
            {
                issues.Add(Descriptors.InvalidServiceKey, attributeLocation, parameter.Name, "uses [FromKeyedServices] without a key; give the key as a compile-time constant");
            }
            else if (attribute.ConstructorArguments[0].Kind is TypedConstantKind.Array or TypedConstantKind.Error)
            {
                issues.Add(Descriptors.InvalidServiceKey, attributeLocation, parameter.Name, "uses a [FromKeyedServices] key that is not a compile-time constant");
            }
        }
    }

    public static bool IsFromKeyedServices(AttributeData attribute) =>
        attribute.AttributeClass?.ToDisplayString() == WellKnownTypeNames.FromKeyedServicesAttribute;

    private static bool IsNestedRequest(INamedTypeSymbol nested, KeryxSymbols symbols)
    {
        var messageType = MessageType.Classify(nested, symbols);
        return messageType.RequestClosings + messageType.StreamClosings > 0 && messageType.IsConcrete;
    }

    private static bool ImplementsInterfaceMember(IMethodSymbol method, INamedTypeSymbol containingType)
    {
        foreach (var @interface in containingType.AllInterfaces)
        {
            foreach (var member in @interface.GetMembers(method.Name))
            {
                if (SymbolEqualityComparer.Default.Equals(containingType.FindImplementationForInterfaceMember(member), method))
                {
                    return true;
                }
            }
        }

        return false;
    }

    private static bool IsPrimaryConstructor(IMethodSymbol constructor) =>
        constructor.DeclaringSyntaxReferences.Any(static r => r.GetSyntax() is TypeDeclarationSyntax);

    private static ITypeSymbol TypeArgument(ITypeSymbol type) => ( (INamedTypeSymbol)type ).TypeArguments[0];

    private static string ReturnTypeText(IMethodSymbol method) =>
        method.ReturnsVoid ? "void" : method.ReturnType.ToDisplayString(SymbolDisplayFormat.CSharpShortErrorMessageFormat);

    private static Location? ReturnTypeLocation(IMethodSymbol method) =>
        method.DeclaringSyntaxReferences.FirstOrDefault()?.GetSyntax() is MethodDeclarationSyntax declaration ? declaration.ReturnType.GetLocation() : null;

    /// <summary>What makes a type impossible to store in a field of a class, or <see langword="null" /> when it can be stored.</summary>
    private static string? UnstorableKind(ITypeSymbol type) =>
        type switch
        {
            { TypeKind: TypeKind.Pointer } => "a pointer",
            { TypeKind: TypeKind.FunctionPointer } => "a function pointer",
            { IsRefLikeType: true } => "a ref struct",
            _ => null,
        };

    private static string RefKindText(RefKind refKind) =>
        refKind switch
        {
            RefKind.Ref => "ref",
            RefKind.Out => "out",
            RefKind.In => "in",
            RefKind.RefReadOnlyParameter or RefKind.None => "ref readonly",
            _ => "ref readonly",
        };

    private static int CompareLocations(ISymbol left, ISymbol right)
    {
        var leftLocation = left.Locations.FirstOrDefault();
        var rightLocation = right.Locations.FirstOrDefault();
        var byFile = string.CompareOrdinal(leftLocation?.SourceTree?.FilePath, rightLocation?.SourceTree?.FilePath);
        return byFile != 0 ? byFile : ( leftLocation?.SourceSpan.Start ?? 0 ).CompareTo(rightLocation?.SourceSpan.Start ?? 0);
    }
}
