using Specular.Scanning;

namespace Keryx.Analyzers.Handlers;

/// <summary>
///     One type declaration in the chain the generated partial repeats, outermost first; the last one is the handler class.
/// </summary>
/// <param name="Modifiers">The modifiers to repeat on the partial declaration (accessibility, <c>static</c>, <c>readonly</c>, <c>ref</c>).</param>
/// <param name="Keyword"><c>class</c>, <c>record</c>, <c>struct</c>, <c>record struct</c> or <c>interface</c>.</param>
/// <param name="Name">The type name, escaped when it is a keyword.</param>
/// <param name="IsStatic">Whether the type is declared <c>static</c>.</param>
internal sealed record TypeDeclarationModel(string Modifiers, string Keyword, string Name, bool IsStatic);

/// <summary>
///     One parameter of the handler method.
/// </summary>
/// <param name="Name">The parameter name, unescaped.</param>
/// <param name="Type">The fully qualified type, with nullable annotations.</param>
/// <param name="Role">Message, cancellation token or injected service.</param>
/// <param name="ServiceKey">The <c>[FromKeyedServices]</c> key as a C# expression, or <see langword="null" />.</param>
/// <param name="DefaultValue">The default value as a C# expression, or <see langword="null" /> when the parameter has none.</param>
/// <param name="TypeOf">For a parameter the manifest lists (<c>KeryxHandler.Services</c>), its type as a <c>typeof</c> operand.</param>
internal sealed record ParameterModel(string Name, string Type, ParameterRole Role, string? ServiceKey, string? DefaultValue, string? TypeOf = null);

/// <summary>
///     Everything the generators need about one handler, value-equatable for incremental caching (no symbols, syntax or locations). The
///     handler generator emits the handler class's other half from it; the host generator composes pipelines from the same model.
/// </summary>
/// <param name="HintName">The generated file's hint name (ADR 0001, Incremental generation rules).</param>
/// <param name="Namespace">The handler class's namespace, or <see langword="null" /> for the global namespace.</param>
/// <param name="Types">The type declarations from the outermost containing type to the handler class.</param>
/// <param name="HandlerClass">The handler class, fully qualified.</param>
/// <param name="Kind">What the handler handles.</param>
/// <param name="MessageType">The request, stream request or notification parameter type, fully qualified.</param>
/// <param name="ResponseType">
///     The request's <c>TResponse</c> or the stream request's <c>TItem</c>; <see langword="null" /> for a notification and for a request
///     with no response (<c>IRequest</c>).
/// </param>
/// <param name="ReturnShape">How the handler's result is adapted.</param>
/// <param name="NullabilityDiffers">Whether the handler's result differs from <paramref name="ResponseType" /> in nullability only (KRX017).</param>
/// <param name="MethodName"><c>Handle</c> or <c>HandleAsync</c>.</param>
/// <param name="Parameters">The handler method's parameters, in order.</param>
/// <param name="Behaviors">The behaviors attached to the handler method, as <c>typeof</c> operands, in declared order.</param>
/// <param name="Order">The <c>[HandlerOrder]</c> of a notification handler.</param>
/// <param name="ValidOutsideHost">Whether the rules that apply only outside a host (a public or internal chain, KRX016) hold.</param>
/// <param name="ClassAccess">How widely the handler class can be used.</param>
/// <param name="SignatureAccess">How widely the message, response and injected types can be used, at the narrowest.</param>
/// <param name="Instance">
///     Whether the handler method is an instance method (owner decisions 69 and 72): the class is an instance handler class, constructed by
///     its pipeline context through the one constructor its author wrote, and gets only an instance <c>InvokeAsync</c> (no fields, no
///     generated constructor, no static entry).
/// </param>
/// <param name="ConstructorAccess">
///     For an instance handler, how widely the constructor Keryx calls can be used: its declared accessibility and its parameter types, at
///     the narrowest (OQ-103: <c>[KeryxHandler]</c> only when it is public). <see cref="AccessLevel.Public" /> for a static handler.
/// </param>
/// <param name="ConstructorParameters">
///     For an instance handler, the parameters of the constructor Keryx calls, which the manifest lists (<c>KeryxHandler.Services</c>).
/// </param>
/// <param name="StreamResponseType">
///     For a stream request that responds with a <c>Kesult</c>, that type, fully qualified; <paramref name="ResponseType" /> is then the
///     item type. Otherwise <see langword="null" />.
/// </param>
/// <param name="SuccessType">
///     For a request that is not a stream and responds with a <c>Kesult</c>, its success type, fully qualified; otherwise
///     <see langword="null" />.
/// </param>
/// <param name="KesultArms">
///     With <paramref name="StreamResponseType" /> or <paramref name="SuccessType" />, the switch arms over the <c>Kesult</c>'s value.
/// </param>
internal sealed record HandlerModel(
    string HintName,
    string? Namespace,
    EquatableArray<TypeDeclarationModel> Types,
    string HandlerClass,
    HandlerKind Kind,
    string MessageType,
    string? ResponseType,
    ReturnShape ReturnShape,
    bool NullabilityDiffers,
    string MethodName,
    EquatableArray<ParameterModel> Parameters,
    EquatableArray<string> Behaviors,
    int Order,
    bool ValidOutsideHost,
    AccessLevel ClassAccess,
    AccessLevel SignatureAccess,
    bool Instance = false,
    AccessLevel ConstructorAccess = AccessLevel.Public,
    EquatableArray<ParameterModel> ConstructorParameters = default,
    string? StreamResponseType = null,
    string? SuccessType = null,
    EquatableArray<string> KesultArms = default
)
{
    /// <summary>
    ///     Whether the handler is static and has no injected parameters, so its invoker is static and it has no generated constructor. An
    ///     instance handler's invoker is never static.
    /// </summary>
    public bool StaticInvoker => !Instance && Parameters.All(static p => p.Role != ParameterRole.Injected);

    /// <summary>
    ///     Whether the handler class is a static container (a <c>static partial</c> class) whose handler injects services, so the fields,
    ///     constructor and instance <c>InvokeAsync</c> go on a generated nested <c>Invoker</c> class, which carries <c>[KeryxHandler]</c>
    ///     (owner decisions 69 and 70).
    /// </summary>
    public bool HasInvokerClass => !StaticInvoker && !Instance && Types[^1].IsStatic;

    /// <summary>
    ///     Whether a host's generated code, outside the class, can reach everything it needs: the class, every type the signature mentions and
    ///     an instance handler's constructor and its parameter types are at least <c>internal</c> (OQ-24, OQ-29; KRX004 and KRX016 report the
    ///     rest).
    /// </summary>
    public bool HostReachable =>
        ClassAccess != AccessLevel.Restricted && SignatureAccess != AccessLevel.Restricted && ConstructorAccess != AccessLevel.Restricted;

    /// <summary>
    ///     Whether the handler class's partial carries <c>[KeryxHandler]</c> (or its <c>Invoker</c> does): the signature is effectively
    ///     public, and an instance handler's constructor and its parameter types are too, so a host that references the assembly can
    ///     construct it (OQ-103). The class is effectively public, or, outside a host, internal: the generated members are internal either
    ///     way, and a referencing host reaches them through unsafe accessors (<c>[UnsafeAccessor]</c>). A host's own internal handlers stay
    ///     out of its manifest.
    /// </summary>
    public bool InManifest(bool isHost) =>
        ( ClassAccess == AccessLevel.Public || ( ClassAccess == AccessLevel.Internal && !isHost ) )
     && SignatureAccess == AccessLevel.Public
     && ( !Instance || ConstructorAccess == AccessLevel.Public );
}

/// <summary>
///     The compilation-wide inputs of the handler generator.
/// </summary>
/// <param name="Enabled">Keryx is referenced and the language version is C# 14 or later (KRX022).</param>
/// <param name="IsHost">The project is a host (<c>build_property.KeryxHost</c> is <c>true</c>).</param>
/// <param name="Experimental">
///     The <c>[Experimental]</c> attribute the generated members carry (<see cref="HandlerEmitter.ExperimentalMarker" />), or
///     <see langword="null" /> when the compilation has no <c>ExperimentalAttribute</c> (before .NET 8).
/// </param>
internal sealed record HandlerGeneratorSettings(bool Enabled, bool IsHost, string? Experimental = null);
