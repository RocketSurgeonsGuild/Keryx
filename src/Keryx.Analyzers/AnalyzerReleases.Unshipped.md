; Unshipped analyzer release
; https://github.com/dotnet/roslyn/blob/main/src/RoslynAnalyzers/Microsoft.CodeAnalysis.Analyzers/ReleaseTrackingAnalyzers.Help.md

### New Rules

Rule ID | Category | Severity | Notes
--------|----------|----------|------------------------------------------------------------------------------------------
KRX001  | Keryx    | Error    | MissingHandlerAnalyzer, request without a handler in its assembly (every assembly, hosts included)
KRX002  | Keryx    | Error    | HandlerAnalyzer, handler not private or with a wrong return type
KRX003  | Keryx    | Error    | HandlerAnalyzer, no single concrete request or notification parameter, including a request parameter typed as an interface or an abstract or closed request type
KRX004  | Keryx    | Error    | HandlerAnalyzer, handler class or containing type not partial, narrower than internal, file-local, or not a class
KRX005  | Keryx    | Error    | MissingHandlerAnalyzer, request with more than one handler in its assembly
KRX006  | Keryx    | Error    | HandlerAnalyzer, class with more than one handler
KRX007  | Keryx    | Error    | HandlerAnalyzer, static handler's class constructor or base class other than object, a constructed handler class that is abstract or has required members, or an instance handler class without exactly one callable constructor
KRX008  | Keryx    | Error    | BehaviorAnalyzer and HostGenerator, behavior ordering cycle or RunsAfter/RunsBefore contradicting phase or order
KRX009  | Keryx    | Error    | BehaviorAnalyzer and HostGenerator, attached behavior does not fit its target (in the host: behaviors a referenced handler's manifest attaches or a referenced notification type carries)
KRX011  | Keryx    | Error    | MessageTypeAnalyzer, conflicting request or notification interfaces
KRX012  | Keryx    | Error    | MessageTypeAnalyzer and HandlerAnalyzer, generic or ref struct request, generic handler class
KRX013  | Keryx    | Error    | HandlerAnalyzer and BehaviorAnalyzer, ref/in/out/params handler, behavior method or instance handler constructor parameter, ref struct or pointer service, second CancellationToken, or a CancellationToken constructor parameter
KRX015  | Keryx    | Error    | HandlerAnalyzer, reserved member name in a handler class, declared or (instance handler class) inherited (Invoker in a static container whose handler injects services), or a handler class named like a generated member
KRX016  | Keryx    | Error    | MessageTypeAnalyzer, HandlerAnalyzer and BehaviorAnalyzer, type, behavior class or behavior method a pipeline needs is not public outside a host, or narrower than internal in a host
KRX017  | Keryx    | Warning  | HandlerAnalyzer, response type differs only in nullability
KRX018  | Keryx    | Error    | HandlerAnalyzer and BehaviorAnalyzer, keyed service key is not a constant
KRX019  | Keryx    | Error    | BehaviorAnalyzer, unsupported static behavior class or behavior method shape, including an open behavior method without the message constraint
KRX021  | Keryx    | Info     | StructRequestAnalyzer, struct request boxed through ISender
KRX022  | Keryx    | Error    | LanguageVersionAnalyzer, C# language version below 14
KRX023  | Keryx    | Error    | HandlerAnalyzer, handler of a request or stream request declared in another assembly
KRX024  | Keryx    | Error    | MessageTypeAnalyzer, request or stream request type that is neither sealed nor abstract (or closed)
KRX025  | Keryx    | Error    | HandlerAnalyzer, static handler's class implements IDisposable or IAsyncDisposable
KRX026  | Keryx    | Error    | HandlerAnalyzer, instance handler method takes a parameter other than its message and a CancellationToken
KRX027  | Keryx    | Warning  | HandlerAnalyzer, instance handler class has mutable instance state
KRX028  | Keryx    | Warning  | BehaviorAnalyzer, open request behavior method that Keryx cannot copy for requests with no response (class not partial, or the body uses the response)
KRX030  | Keryx    | Error    | HostGenerator, referenced request without a handler in the host
KRX031  | Keryx    | Error    | HostGenerator, host targets a framework older than net10.0
KRX032  | Keryx    | Error    | HostGenerator, referenced assembly has a newer manifest format version
KRX033  | Keryx    | Warning  | HostGenerator, referenced assembly uses Keryx but has no manifest
KRX034  | Keryx    | Error    | HostGenerator, type named in a referenced manifest (or an injected parameter type of a referenced behavior method) cannot be resolved (per behavior method and kind), or a manifest entry does not fit the types the host resolves
KRX035  | Keryx    | Info     | HostGenerator, global behavior applied in the host, per kind
KRX036  | Keryx    | Warning  | HostGenerator, exclusion with no effect: ExcludeHandler names no referenced notification handler class the host would compose (nor a request handler, KRX039), or ExcludeBehavior names a type that is not part of any pipeline
KRX037  | Keryx    | Info     | HostGenerator, struct notification boxed for handlers typed as an interface
KRX038  | Keryx    | Error    | HostGenerator, referenced request or stream request type that is not sealed (not composed)
KRX039  | Keryx    | Error    | HostGenerator, ExcludeHandler names a request or stream request handler (referenced or the host's own), which is not excluded
KRX040  | Keryx    | Warning  | HandlerAnalyzer, [HandlerOrder] on a method that is not a notification handler
KRX041  | Keryx    | Warning  | MessageTypeAnalyzer, [PublishStrategy] on a type that is not a notification
KRX042  | Keryx    | Warning  | BehaviorAnalyzer, [Behavior] or [GlobalBehavior] where it has no effect, including [Behavior] on a notification handler method
KRX043  | Keryx    | Warning  | HostOnlyAttributeAnalyzer, [assembly: ExcludeHandler] or [assembly: ExcludeBehavior] outside a host
KRX044  | Keryx    | Error    | StreamSendAnalyzer, stream request (a response that is IAsyncEnumerable<> or a Kesult of one) sent with Send or SendFull
KRX045  | Keryx    | Error    | KesultExceptionAnalyzer, mapped Kesult exception that is not a concrete exception with an accessible constructor taking the case value, or a failure type mapped twice
KRX046  | Keryx    | Warning  | KesultExceptionAnalyzer, Kesult exception mapping with no effect
