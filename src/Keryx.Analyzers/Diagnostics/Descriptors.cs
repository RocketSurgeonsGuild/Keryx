using Microsoft.CodeAnalysis;

namespace Keryx.Analyzers.Diagnostics;

/// <summary>
///     Every Keryx diagnostic (ADR 0001, Diagnostics and code fixes). IDs are grouped: KRX001-KRX029 per-assembly rules, KRX030-KRX039
///     host-only rules, KRX040-KRX049 attribute placement rules.
/// </summary>
internal static class Descriptors
{
    public const string Category = "Keryx";

    /// <summary>The README section every help link points into.</summary>
    public const string HelpLinkBase = "https://github.com/RocketSurgeonsGuild/Keryx/blob/main/Readme.md#";

    /// <summary>Diagnostic property: the KRX002 problem, <see cref="ModifiersReason" /> or <see cref="ReturnTypeReason" />.</summary>
    public const string ReasonProperty = "Reason";

    public const string ModifiersReason = "Modifiers";
    public const string ReturnTypeReason = "ReturnType";

    /// <summary>Diagnostic property on KRX026: the name of the parameter the instance handler injects.</summary>
    public const string ParameterNameProperty = "Parameter";

    /// <summary>Diagnostic property on KRX004 and KRX028: <c>"true"</c> when the type lacks <c>partial</c>.</summary>
    public const string AddPartialProperty = "AddPartial";

    /// <summary>Diagnostic property on KRX004: <c>"true"</c> when the type must become <c>internal</c>.</summary>
    public const string MakeInternalProperty = "MakeInternal";

    public static readonly DiagnosticDescriptor MissingHandler = new(
        "KRX001",
        "Request has no handler",
        "Request type '{0}' has no handler in this assembly",
        Category,
        DiagnosticSeverity.Error,
        isEnabledByDefault: true,
        description: "Every request and stream request needs exactly one handler, in the assembly that declares it (hosts included). A request whose handler lives elsewhere is not supported: move the request next to its handler.",
        helpLinkUri: HelpLinkBase + "krx001"
    );

    public static readonly DiagnosticDescriptor InvalidHandlerSignature = new(
        "KRX002",
        "Handler is not private, or returns a type its request kind does not allow",
        "Handler '{0}' {1}",
        Category,
        DiagnosticSeverity.Error,
        isEnabledByDefault: true,
        description: "A handler is a private method, static (its services are its injected parameters) or instance (its services are its class's constructor parameters). A request handler returns ValueTask<T>, Task<T> or T; an IRequest handler may also return ValueTask, Task or void (not async void); a stream request handler returns IAsyncEnumerable<T>; a notification handler returns ValueTask or Task.",
        helpLinkUri: HelpLinkBase + "krx002"
    );

    public static readonly DiagnosticDescriptor InvalidHandlerParameter = new(
        "KRX003",
        "Handler has no single concrete request or notification parameter",
        "Handler '{0}' {1}",
        Category,
        DiagnosticSeverity.Error,
        isEnabledByDefault: true,
        description: "A handler takes exactly one request or notification parameter. A request parameter is the concrete request type; a notification parameter may also be a base type or interface deriving from INotification.",
        helpLinkUri: HelpLinkBase + "krx003"
    );

    public static readonly DiagnosticDescriptor InvalidHandlerClass = new(
        "KRX004",
        "Handler class or a containing type is not partial, narrower than internal, or not a class",
        "'{0}' {1}",
        Category,
        DiagnosticSeverity.Error,
        isEnabledByDefault: true,
        description: "Keryx generates the other half of every handler class, so the class and every type containing it are partial and not file-local. They are public or internal, not private or protected, because generated code outside the class uses the handler: a host reaches a referenced internal handler class through unsafe accessors. The handler class is a class or record class.",
        helpLinkUri: HelpLinkBase + "krx004"
    );

    public static readonly DiagnosticDescriptor DuplicateHandler = new(
        "KRX005",
        "Request has more than one handler",
        "Request type '{0}' has more than one handler in this assembly: {1}",
        Category,
        DiagnosticSeverity.Error,
        isEnabledByDefault: true,
        description: "A request or stream request has exactly one handler in the application.",
        helpLinkUri: HelpLinkBase + "krx005",
        customTags: WellKnownDiagnosticTags.CompilationEnd
    );

    public static readonly DiagnosticDescriptor MultipleHandlersInClass = new(
        "KRX006",
        "Class contains more than one handler",
        "'{0}' contains more than one handler method; give each handler its own class",
        Category,
        DiagnosticSeverity.Error,
        isEnabledByDefault: true,
        description: "A handler class contains exactly one handler method, counting direct members only. Group handlers with nested classes.",
        helpLinkUri: HelpLinkBase + "krx006"
    );

    public static readonly DiagnosticDescriptor InvalidHandlerConstructor = new(
        "KRX007",
        "Handler class declares a constructor, derives from a base class, or cannot be constructed",
        "'{0}' {1}",
        Category,
        DiagnosticSeverity.Error,
        isEnabledByDefault: true,
        description: "Keryx generates the constructor of a static handler's class from the handler's injected parameters. Such a class declares no instance constructor (a record primary constructor counts as one) and derives from object directly (it may implement interfaces). With injected parameters the class is constructed (by a host that references it, and by unit tests), so it is not abstract and declares no required members. An instance handler class declares the constructor a host calls: exactly one non-private constructor (or none, for the implicit parameterless one), public outside a host, not protected; it is not abstract, has no required members, declared or inherited, and is not a positional record class.",
        helpLinkUri: HelpLinkBase + "krx007"
    );

    public static readonly DiagnosticDescriptor InvalidBehaviorOrdering = new(
        "KRX008",
        "Behavior ordering has a cycle, or RunsAfter/RunsBefore contradicts phase or order",
        "'{0}' {1}",
        Category,
        DiagnosticSeverity.Error,
        isEnabledByDefault: true,
        description: "Behaviors are ordered by phase, then order, then RunsAfter/RunsBefore inside one (phase, order). An edge between behaviors whose phase or order already puts them the other way round contradicts them, and edges that form a cycle cannot be satisfied. Each behavior pair is checked once: by the analyzer when both behaviors are in source, by the host when one is referenced.",
        helpLinkUri: HelpLinkBase + "krx008",
        customTags: WellKnownDiagnosticTags.CompilationEnd
    );

    public static readonly DiagnosticDescriptor BehaviorDoesNotFit = new(
        "KRX009",
        "Attached behavior does not fit its target",
        "Behavior '{0}' does not fit '{1}': {2}",
        Category,
        DiagnosticSeverity.Error,
        isEnabledByDefault: true,
        description: "A behavior attached with [Behavior] to a request or stream handler method or a notification type must be a behavior class with a behavior method of the target's kind; an open method's constraints must hold for the target's types, and a closed method must be closed over exactly the target's types. Assembly and global behaviors that do not fit are skipped silently.",
        helpLinkUri: HelpLinkBase + "krx009"
    );

    public static readonly DiagnosticDescriptor ConflictingMessageInterfaces = new(
        "KRX011",
        "Type implements conflicting request or notification interfaces",
        "'{0}' implements {1}; a type is exactly one request, stream request or notification",
        Category,
        DiagnosticSeverity.Error,
        isEnabledByDefault: true,
        description: "A request implements exactly one closing of IRequest<>, or IRequest, never together with INotification. Dispatch reinterprets the response type, which is only safe with one closing.",
        helpLinkUri: HelpLinkBase + "krx011"
    );

    public static readonly DiagnosticDescriptor UnsupportedTypeShape = new(
        "KRX012",
        "Request, notification or handler class has an unsupported shape",
        "'{0}' {1}",
        Category,
        DiagnosticSeverity.Error,
        isEnabledByDefault: true,
        description: "Requests, stream requests, notifications and handler classes have no type parameters and are not nested in generic types. A ref struct cannot be a request or notification. Use a generic abstract base with closed subtypes instead.",
        helpLinkUri: HelpLinkBase + "krx012"
    );

    public static readonly DiagnosticDescriptor InvalidHandlerParameterKind = new(
        "KRX013",
        "Handler parameter is ref, in, out or params, or there is more than one CancellationToken",
        "Handler parameter '{0}' {1}",
        Category,
        DiagnosticSeverity.Error,
        isEnabledByDefault: true,
        description: "Handler and behavior method parameters, and the constructor parameters of an instance handler class, are passed by value. A handler or behavior method takes at most one CancellationToken, and an instance handler class's constructor takes none (the token is per call). An injected service is stored in a field (of the handler class, or of the pipeline context for a behavior method or a constructor), so it cannot be a ref struct or a pointer.",
        helpLinkUri: HelpLinkBase + "krx013"
    );

    /// <summary>KRX013 on a behavior method parameter.</summary>
    public static readonly DiagnosticDescriptor InvalidBehaviorParameterKind = new(
        "KRX013",
        "Behavior method parameter is ref, in, out or params, or there is more than one CancellationToken",
        "Parameter '{0}' of behavior method '{1}' {2}",
        Category,
        DiagnosticSeverity.Error,
        isEnabledByDefault: true,
        description: "Handler and behavior method parameters are passed by value. A handler or behavior method takes at most one CancellationToken. An injected service is stored in a field (of the handler class, or of the pipeline context for a behavior method), so it cannot be a ref struct or a pointer.",
        helpLinkUri: HelpLinkBase + "krx013"
    );

    // KRX014 ("static handler class has injected parameters") is retired: a static container may hold a handler that injects services,
    // and the handler generator gives it a nested Invoker (owner decision 69).

    public static readonly DiagnosticDescriptor ReservedHandlerMember = new(
        "KRX015",
        "Handler class declares a member name Keryx generates, or is named like one",
        "'{0}' {1}",
        Category,
        DiagnosticSeverity.Error,
        isEnabledByDefault: true,
        description: "Keryx generates InvokeAsync in every handler class, and members whose names start with __keryx_: a field __keryx_p_<parameter> for each injected parameter and, in a host, the static entry __keryx_InvokeAsync. A handler class declares no member with such a name, and is not named InvokeAsync or __keryx_<anything> itself, since a member cannot be named like its enclosing type; an instance handler class does not inherit one from a base class either, since the generated InvokeAsync would hide it. In a static container whose handler injects services, Keryx generates a nested class named Invoker, so such a container declares no member named Invoker and is not named Invoker itself.",
        helpLinkUri: HelpLinkBase + "krx015"
    );

    /// <summary>The KRX016 <c>{1}</c> argument outside a host.</summary>
    public const string Public = "public";

    /// <summary>The KRX016 <c>{1}</c> argument in a host (OQ-24).</summary>
    public const string AtLeastInternal = "at least internal";

    public static readonly DiagnosticDescriptor NotEffectivelyPublic = new(
        "KRX016",
        "Type a pipeline needs is not public",
        "'{0}' must be {1}, because {2}",
        Category,
        DiagnosticSeverity.Error,
        isEnabledByDefault: true,
        description: "Outside a host, every request, response, notification, behavior class and behavior method that a host's pipeline uses, and every type a handler class's public constructor and invoker mention, must be public, as must the types containing them. In a host, every type a handler's signature mentions, and every behavior class and method its pipelines use, must be at least internal and not file-local, because the generated mediator uses them from outside their containing types.",
        helpLinkUri: HelpLinkBase + "krx016"
    );

    public static readonly DiagnosticDescriptor ResponseNullabilityMismatch = new(
        "KRX017",
        "Handler response differs from the request's response only in nullability",
        "Handler '{0}' returns '{1}', but request '{2}' responds with '{3}'",
        Category,
        DiagnosticSeverity.Warning,
        isEnabledByDefault: true,
        description: "The response type of a handler matches the request's TResponse exactly, including nullability.",
        helpLinkUri: HelpLinkBase + "krx017"
    );

    public static readonly DiagnosticDescriptor InvalidServiceKey = new(
        "KRX018",
        "Keyed service key is not a compile-time constant",
        "Parameter '{0}' {1}",
        Category,
        DiagnosticSeverity.Error,
        isEnabledByDefault: true,
        description: "[FromKeyedServices(key)] on a handler or behavior method parameter needs a compile-time constant key. The parameterless (InheritKey) form is not supported.",
        helpLinkUri: HelpLinkBase + "krx018"
    );

    public static readonly DiagnosticDescriptor InvalidBehaviorShape = new(
        "KRX019",
        "Behavior class has an unsupported shape",
        "Behavior '{0}' {1}",
        Category,
        DiagnosticSeverity.Error,
        isEnabledByDefault: true,
        description: "A behavior is a non-generic static class with one or more kind attributes ([RequestBehavior], [StreamBehavior], [NotificationBehavior]) that declares exactly one static Handle or HandleAsync behavior method per kind it carries. The method takes the message, a 'next' method type parameter constrained 'struct' and the kind's next interface, an optional CancellationToken and injected services, returns the kind's type, and is fully open (with the message type parameter constrained to the kind's message interface) or fully closed (generic only in 'next', with 'next' carrying exactly the message's response or item type).",
        helpLinkUri: HelpLinkBase + "krx019"
    );

    public static readonly DiagnosticDescriptor BoxedStructRequest = new(
        "KRX021",
        "Struct request is boxed when sent through ISender",
        "Struct request '{0}' is boxed when it is sent through {1}; only the host's typed overload avoids the box",
        Category,
        DiagnosticSeverity.Info,
        isEnabledByDefault: true,
        description: "ISender.Send and ISender.Stream take the request as an interface, which boxes a struct. The host's generated KeryxMediator has a typed overload per request that does not.",
        helpLinkUri: HelpLinkBase + "krx021"
    );

    public static readonly DiagnosticDescriptor StreamRequestSent = new(
        "KRX044",
        "Stream request is sent with Send",
        "'{0}' is a stream request, whose response '{1}' is a stream; send it with Stream",
        Category,
        DiagnosticSeverity.Error,
        isEnabledByDefault: true,
        description: "A request whose response is IAsyncEnumerable<T>, or a Kesult of one, is a stream request. A host dispatches it only from Stream, so Send and SendFull throw KeryxHandlerNotFoundException.",
        helpLinkUri: HelpLinkBase + "krx044"
    );

    public static readonly DiagnosticDescriptor InvalidKesultException = new(
        "KRX045",
        "Kesult exception mapping cannot be thrown",
        "'{0}' cannot be thrown for the Kesult case '{1}': {2}",
        Category,
        DiagnosticSeverity.Error,
        isEnabledByDefault: true,
        description: "Send and Stream of a Kesult request throw a mapped exception with the failure value, so the exception type is a concrete exception with an accessible constructor that takes that value.",
        helpLinkUri: HelpLinkBase + "krx045"
    );

    public static readonly DiagnosticDescriptor UnusedKesultException = new(
        "KRX046",
        "Kesult exception mapping has no effect",
        "The Kesult exception mapping on '{0}' has no effect: {1}",
        Category,
        DiagnosticSeverity.Warning,
        isEnabledByDefault: true,
        description: "A [KesultException<TException>] mapping applies to a failure type of a request that responds with a Kesult.",
        helpLinkUri: HelpLinkBase + "krx046"
    );

    public static readonly DiagnosticDescriptor LanguageVersionTooLow = new(
        "KRX022",
        "Keryx needs C# 14 or later",
        "This project compiles with C# {0}, but Keryx needs C# 14 or later; remove the LangVersion setting (the Keryx package then defaults it to 'latest') or set it to 14 or later",
        Category,
        DiagnosticSeverity.Error,
        isEnabledByDefault: true,
        description: "Every project that references Keryx compiles with C# 14 or later, the default language of the .NET 10 SDK that Keryx requires; generated code may use any C# 14 feature. The Keryx generators emit nothing in a project below that.",
        helpLinkUri: HelpLinkBase + "krx022",
        customTags: WellKnownDiagnosticTags.CompilationEnd
    );

    public static readonly DiagnosticDescriptor ForeignRequestHandler = new(
        "KRX023",
        "Handler of a request declared in another assembly",
        "Handler '{0}' handles '{1}', which is declared in assembly '{2}'; a request or stream request is handled in the assembly that declares it",
        Category,
        DiagnosticSeverity.Error,
        isEnabledByDefault: true,
        description: "A request's or stream request's one handler lives in the request's own assembly, so the assembly that declares a request can check it is handled (KRX001) and every host that references it composes the same handler. Move the request into this assembly, or the handler into the request's. Notifications are not affected: they may be handled in any assembly.",
        helpLinkUri: HelpLinkBase + "krx023"
    );

    public static readonly DiagnosticDescriptor UnsealedRequest = new(
        "KRX024",
        "Request type is not sealed",
        "{0} '{1}' is not sealed; make it sealed, or abstract (or closed) if it is the base of other request types",
        Category,
        DiagnosticSeverity.Error,
        isEnabledByDefault: true,
        description: "Every non-abstract request and stream request type is sealed (a struct always is). An abstract or closed (C# 15) type may implement a request interface as the base of sealed request types; it is never a request itself, needs no handler and cannot have one (KRX003). Generic Send and Stream test each sealed request type with a type pattern, which the JIT compiles to one method-table compare. Notifications are not affected.",
        helpLinkUri: HelpLinkBase + "krx024"
    );

    public static readonly DiagnosticDescriptor DisposableHandlerClass = new(
        "KRX025",
        "Static handler's class is disposable",
        "Handler class '{0}' implements '{1}'; a static handler's class is stateless and is never disposed, so inject the disposable service instead, or make 'Handle' an instance method (an instance handler class may be disposable)",
        Category,
        DiagnosticSeverity.Error,
        isEnabledByDefault: true,
        description: "Keryx never disposes the object of a static handler's class: a host calls its own static handlers through a static entry without constructing them, and constructs a referenced one with new in a pipeline context that does not dispose it. Such a class that implements IDisposable or IAsyncDisposable, directly or through a base type or interface, would leak what it holds. Inject the disposable service into the handler method instead; the container that created it disposes it. An instance handler class (an instance Handle with constructor injection) may be disposable: the host disposes each instance it builds with the scope.",
        helpLinkUri: HelpLinkBase + "krx025"
    );

    public static readonly DiagnosticDescriptor InstanceHandlerInjects = new(
        "KRX026",
        "Instance handler method injects a service",
        "Handler '{0}' is an instance method and injects '{1}'; an instance handler takes its services through its class's constructor",
        Category,
        DiagnosticSeverity.Error,
        isEnabledByDefault: true,
        description: "An instance handler method takes only its request or notification and an optional CancellationToken. Its services are its class's constructor parameters: the pipeline context resolves them once per scope and constructs the class, and the generated InvokeAsync(request, cancellationToken), which referencing hosts and unit tests call, has no slot for method services. Move the parameter to the constructor, or make the handler static to inject it into the method.",
        helpLinkUri: HelpLinkBase + "krx026"
    );

    public static readonly DiagnosticDescriptor MutableInstanceHandlerState = new(
        "KRX027",
        "Instance handler class has mutable state",
        "Instance handler class '{0}' {1}; one instance serves every call of its pipeline in a scope (every call in the process when its constructor has no parameters), concurrent calls included, so it should hold only what its constructor assigns",
        Category,
        DiagnosticSeverity.Warning,
        isEnabledByDefault: true,
        description: "A host's pipeline context builds an instance handler class once per scope and pipeline and uses that instance for every call of the pipeline in the scope, concurrent calls included; one without constructor parameters is one instance for the whole process. Under concurrent first use its constructor can run twice. A non-readonly instance field, a field-like instance event, an instance property with a set accessor (init is fine) or a primary-constructor parameter that a member body writes (outside a field or property initializer) is state those calls share. Keep per-call state in locals of Handle, and make the class hold only what its constructor assigns. Static members are not reported.",
        helpLinkUri: HelpLinkBase + "krx027"
    );

    public static readonly DiagnosticDescriptor RequestBehaviorNotCopied = new(
        "KRX028",
        "Request behavior does not apply to requests with no response",
        "Request behavior '{0}' does not apply to requests with no response (IRequest): {1}",
        Category,
        DiagnosticSeverity.Warning,
        isEnabledByDefault: true,
        description: "A request with no response (IRequest) runs the request behavior methods whose 'next' is the non-generic INext and that return ValueTask. From an open request behavior method with a response (Handle<TRequest, TResponse, TNext>) Keryx generates that method into the behavior class, so one method covers both kinds of request. It cannot when the class or a type that contains it is not partial, or when the method's body uses the response (its value, or its type other than in ValueTask<TResponse> and Task<TResponse>): the behavior then applies only to requests with a response. Make the class partial, or declare the method for requests with no response yourself (Handle<TRequest, TNext> with 'where TRequest : IRequest' and 'where TNext : struct, INext', returning ValueTask); the code fix writes it from the existing method for you to finish. A method whose constraints already limit it to requests with a response is not reported.",
        helpLinkUri: HelpLinkBase + "krx028"
    );

    public static readonly DiagnosticDescriptor UnhandledRequestInHost = new(
        "KRX030",
        "Request has no handler in the host",
        "Request type '{0}' has no handler in this host",
        Category,
        DiagnosticSeverity.Error,
        isEnabledByDefault: true,
        description: "Every request and stream request type a host references, including those declared in a referenced host, needs exactly one handler in the host's composed set. Each assembly checks its own requests (KRX001), so this is a safety net: it catches a referenced request whose handler the host cannot see (an internal handler of a referenced host), or whose assembly was built with KRX001 suppressed. It has no source location, so its severity is set for the whole host: a global AnalyzerConfig file (.globalconfig), NoWarn or WarningsAsErrors.",
        helpLinkUri: HelpLinkBase + "krx030"
    );

    public static readonly DiagnosticDescriptor HostTargetFrameworkTooOld = new(
        "KRX031",
        "Host targets a framework older than net10.0",
        "'{0}' is a Keryx host (its KeryxHost MSBuild property is true), so it must target net10.0 or newer, but it targets {1}; target net10.0 or newer, or stop setting KeryxHost to true",
        Category,
        DiagnosticSeverity.Error,
        isEnabledByDefault: true,
        description: "A host's generated mediator uses Unsafe.As and FrozenDictionary, so a host targets net10.0 or newer. Libraries with requests and handlers may target netstandard2.0. The host generator emits nothing in a host on an older framework. A project is a host when its KeryxHost MSBuild property is true. Keryx defaults it to true only for executables (OutputType Exe or WinExe), test projects and Android apps that target net10.0 or newer, so this is reported only when the project (or a file it imports) sets KeryxHost to true below net10.0.",
        helpLinkUri: HelpLinkBase + "krx031"
    );

    public static readonly DiagnosticDescriptor NewerManifestFormat = new(
        "KRX032",
        "Referenced assembly has a newer Keryx manifest",
        "Assembly '{0}' carries a Keryx manifest of format version {1}, but the Keryx in this project reads format versions up to {2}; upgrade Keryx in this project",
        Category,
        DiagnosticSeverity.Error,
        isEnabledByDefault: true,
        description: "The referenced assembly was built with a newer Keryx, whose manifest this host cannot read. Its handlers, behaviors and requests are left out until Keryx is upgraded in the host.",
        helpLinkUri: HelpLinkBase + "krx032"
    );

    public static readonly DiagnosticDescriptor MissingManifest = new(
        "KRX033",
        "Referenced assembly uses Keryx but has no manifest",
        "Assembly '{0}' references Keryx but has no Keryx manifest, so the Keryx generator did not run there and its handlers are not part of this host; reference the Keryx package directly from that project",
        Category,
        DiagnosticSeverity.Warning,
        isEnabledByDefault: true,
        description: "Analyzers do not flow through a ProjectReference, so every project that declares requests or handlers references the Keryx package itself. Without it the generator does not run there and the host cannot see its handlers.",
        helpLinkUri: HelpLinkBase + "krx033"
    );

    public static readonly DiagnosticDescriptor UnresolvedManifestType = new(
        "KRX034",
        "Type in a Keryx manifest cannot be resolved",
        "Type '{0}', which the Keryx manifest of '{1}' needs, cannot be resolved or is not accessible from this host; reference assembly '{2}'",
        Category,
        DiagnosticSeverity.Error,
        isEnabledByDefault: true,
        description: "A referenced handler or behavior names a type from an assembly the host does not reference (for example a contracts assembly hidden with PrivateAssets), such as a handler's response or constructor parameter type or the injected parameter type of a behavior method. The handler or behavior is left out of the host until the assembly is referenced.",
        helpLinkUri: HelpLinkBase + "krx034"
    );

    /// <summary>
    ///     KRX034 for the behavior method of one kind of a referenced behavior class that injects a type the host cannot resolve (OQ-57): the
    ///     class is left out of the pipelines of that kind only, and stays in those of its other kinds.
    /// </summary>
    public static readonly DiagnosticDescriptor UnresolvedBehaviorService = new(
        "KRX034",
        "Type in a Keryx manifest cannot be resolved",
        "Type '{0}', which the {1} behavior method '{2}' from assembly '{3}' injects, cannot be resolved or is not accessible from this host; reference assembly '{4}'",
        Category,
        DiagnosticSeverity.Error,
        isEnabledByDefault: true,
        description: "The generated pipeline context names the injected parameter types of every behavior method it calls. A referenced behavior method that injects a type from an assembly the host does not reference is left out of the pipelines of its kind until the assembly is referenced; the class's behavior methods of other kinds still apply.",
        helpLinkUri: HelpLinkBase + "krx034"
    );

    /// <summary>
    ///     KRX034 for a referenced handler whose manifest entry resolves but no longer describes a handler the host can compose with the types it
    ///     resolves (typically a library built against another version of a contracts assembly than the host references; OQ-47).
    /// </summary>
    public static readonly DiagnosticDescriptor ManifestEntryDoesNotFit = new(
        "KRX034",
        "Type in a Keryx manifest cannot be resolved",
        "Handler '{0}' in the Keryx manifest of '{1}' does not fit the types this host resolves: {2}; build '{1}' against the assemblies this host references",
        Category,
        DiagnosticSeverity.Error,
        isEnabledByDefault: true,
        description: "A referenced handler's manifest entry names types that resolve in the host, but not to the shapes the handler was built against (for example a notification type that is no longer a notification in a newer contracts assembly). The handler is left out of the host until its assembly is rebuilt against the same references.",
        helpLinkUri: HelpLinkBase + "krx034"
    );

    public static readonly DiagnosticDescriptor GlobalBehaviorApplied = new(
        "KRX035",
        "Global behavior applies in this host",
        "Global {0} behavior '{1}' from assembly '{2}' applies in this host",
        Category,
        DiagnosticSeverity.Info,
        isEnabledByDefault: true,
        description: "Every [GlobalBehavior] the host sees applies to every matching target of its kind. It is listed once per behavior class and kind it makes global. Remove one with [assembly: ExcludeBehavior(typeof(...))].",
        helpLinkUri: HelpLinkBase + "krx035"
    );

    public static readonly DiagnosticDescriptor UnusedExclusion = new(
        "KRX036",
        "An exclusion has no effect",
        "[assembly: {0}(typeof({1}))] has no effect, because {2}",
        Category,
        DiagnosticSeverity.Warning,
        isEnabledByDefault: true,
        description: "An exclusion removes a handler or behavior the host would otherwise use. One that names nothing the host uses is probably a mistake.",
        helpLinkUri: HelpLinkBase + "krx036"
    );

    public static readonly DiagnosticDescriptor BoxedStructNotification = new(
        "KRX037",
        "Struct notification is boxed for interface-typed handlers",
        "Struct notification '{0}' is boxed once per Publish, because handlers typed as an interface or INotification receive it: {1}",
        Category,
        DiagnosticSeverity.Info,
        isEnabledByDefault: true,
        description: "A handler whose parameter is an interface or INotification cannot receive a struct without boxing it. The host boxes the notification once per Publish and reuses that box for every such handler. Type the handler with the struct itself to avoid it.",
        helpLinkUri: HelpLinkBase + "krx037"
    );

    public static readonly DiagnosticDescriptor UnsealedRequestInHost = new(
        "KRX038",
        "Referenced request type is not sealed",
        "{0} '{1}' from assembly '{2}' is not sealed, so this host does not dispatch it; make it sealed in '{2}' (KRX024)",
        Category,
        DiagnosticSeverity.Error,
        isEnabledByDefault: true,
        description: "Generic Send and Stream test each request type with a type pattern, which matches derived types too, so a host composes only sealed request and stream request types. A referenced one that is not sealed (its assembly suppressed KRX024) is left out of the host: it gets no dispatch section and no typed overload, and sending it throws KeryxHandlerNotFoundException. The host's own types are KRX024 in the host and are not reported again. It has no source location, so its severity is set for the whole host: a global AnalyzerConfig file (.globalconfig), NoWarn or WarningsAsErrors.",
        helpLinkUri: HelpLinkBase + "krx038"
    );

    public static readonly DiagnosticDescriptor ExcludedRequestHandler = new(
        "KRX039",
        "ExcludeHandler names a request handler",
        "[assembly: ExcludeHandler(typeof({0}))] names a {1} handler, which a host cannot exclude; ExcludeHandler names only notification handlers",
        Category,
        DiagnosticSeverity.Error,
        isEnabledByDefault: true,
        description: "A request or stream request has exactly one handler, in the assembly that declares the request (KRX023), and every host composes that handler, so ExcludeHandler names only notification handlers. The named handler is not excluded. To change what a request handler does in a host or a test, register other implementations of the services it injects.",
        helpLinkUri: HelpLinkBase + "krx039"
    );

    public static readonly DiagnosticDescriptor MisplacedHandlerOrder = new(
        "KRX040",
        "[HandlerOrder] on a method that is not a notification handler",
        "[HandlerOrder] on '{0}' has no effect, because it is not a notification handler",
        Category,
        DiagnosticSeverity.Warning,
        isEnabledByDefault: true,
        description: "[HandlerOrder] orders the handlers of one notification. On any other method it does nothing.",
        helpLinkUri: HelpLinkBase + "krx040"
    );

    public static readonly DiagnosticDescriptor MisplacedPublishStrategy = new(
        "KRX041",
        "[PublishStrategy] on a type that is not a notification",
        "[PublishStrategy] on '{0}' has no effect, because it is not a notification",
        Category,
        DiagnosticSeverity.Warning,
        isEnabledByDefault: true,
        description: "[PublishStrategy] chooses how a notification's handlers run. On any other type it does nothing.",
        helpLinkUri: HelpLinkBase + "krx041"
    );

    public static readonly DiagnosticDescriptor MisplacedBehaviorAttribute = new(
        "KRX042",
        "[Behavior] or [GlobalBehavior] where it has no effect",
        "{0}",
        Category,
        DiagnosticSeverity.Warning,
        isEnabledByDefault: true,
        description: "[Behavior] attaches a behavior to a request or stream handler method, a notification type or the assembly; on any other class, struct or method, including a notification handler method (notification behaviors wrap the whole publish), it does nothing. [GlobalBehavior] marks a behavior class (a class with a behavior kind attribute) or one of its behavior methods.",
        helpLinkUri: HelpLinkBase + "krx042"
    );

    public static readonly DiagnosticDescriptor HostOnlyAttributeOutsideHost = new(
        "KRX043",
        "Host-only attribute outside a host",
        "[assembly: {0}] has no effect, because this assembly is not a host (its KeryxHost MSBuild property is not true)",
        Category,
        DiagnosticSeverity.Warning,
        isEnabledByDefault: true,
        description: "[assembly: ExcludeHandler] and [assembly: ExcludeBehavior] are read only by a host. In a project whose KeryxHost MSBuild property is not true (Keryx defaults it to true only for executables and test projects) they do nothing.",
        helpLinkUri: HelpLinkBase + "krx043"
    );

    /// <summary>The KRX036 reason for an exclusion that removes nothing.</summary>
    public static string NotPartOfAnyPipeline(string display) => $"'{display}' is not part of any pipeline in this host";
}
