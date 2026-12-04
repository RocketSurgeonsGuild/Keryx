namespace Keryx.Analyzers;

/// <summary>
///     The tracking names of the generators' incremental steps (ADR 0001, Incremental generation rules: every step has one). The incremental
///     tests read the steps by these names.
/// </summary>
internal static class TrackingNames
{
    /// <summary>Whether the parse options are C# 14 or later (KRX022).</summary>
    public const string LanguageVersion = "Keryx.LanguageVersion";

    /// <summary>What the handler generator reads from the compilation itself. Fed directly by the compilation, so it always runs.</summary>
    public const string CompilationSettings = "Keryx.CompilationSettings";

    /// <summary>Whether the project is a host: the <c>KeryxHost</c> MSBuild property (<c>build_property.KeryxHost</c>) is <c>true</c>.</summary>
    public const string HostProperty = "Keryx.HostProperty";

    /// <summary><see cref="CompilationSettings" /> paired with <see cref="HostProperty" />.</summary>
    public const string HandlerCompilationAndHost = "Keryx.HandlerCompilationAndHost";

    /// <summary>
    ///     <see cref="HandlerCompilationAndHost" /> paired with <see cref="LanguageVersion" />, before they are merged.
    /// </summary>
    public const string HandlerSettingsInputs = "Keryx.HandlerSettingsInputs";

    /// <summary>
    ///     The handler generator's settings: <see cref="CompilationSettings" /> combined with <see cref="HostProperty" /> and
    ///     <see cref="LanguageVersion" />.
    /// </summary>
    public const string HandlerSettings = "Keryx.HandlerSettings";

    /// <summary>Every <c>Handle</c>/<c>HandleAsync</c> method projected to a handler model, or nothing.</summary>
    public const string HandlerCandidates = "Keryx.HandlerCandidates";

    /// <summary>The <see cref="HandlerCandidates" /> that produced a model (still typed as nullable).</summary>
    public const string HandlerModels = "Keryx.HandlerModels";

    /// <summary>The handler models.</summary>
    public const string Handlers = "Keryx.Handlers";

    /// <summary>The handler models combined with the settings, one per generated handler source.</summary>
    public const string HandlerSources = "Keryx.HandlerSources";

    /// <summary>The generated request behavior methods for requests with no response, one per behavior class that gets one.</summary>
    public const string BehaviorCopies = "Keryx.BehaviorCopies";

    /// <summary>The generated request behavior methods with the generator settings.</summary>
    public const string BehaviorCopySources = "Keryx.BehaviorCopySources";

    /// <summary>The host generator: whether the parse options are C# 14 or later (KRX022).</summary>
    public const string HostLanguageVersion = "Keryx.Host.LanguageVersion";

    /// <summary>What the host generator reads from the compilation itself. Fed directly by the compilation, so it always runs.</summary>
    public const string HostCompilation = "Keryx.Host.Compilation";

    /// <summary>The MSBuild properties the host generator reads (KeryxHost, RootNamespace, TargetFrameworkIdentifier, TargetFrameworkVersion).</summary>
    public const string HostBuildProperties = "Keryx.Host.BuildProperties";

    /// <summary><see cref="HostCompilation" />, <see cref="HostBuildProperties" /> and <see cref="HostLanguageVersion" />, before they are merged.</summary>
    public const string HostSettingsInputs = "Keryx.Host.SettingsInputs";

    /// <summary>The host generator's settings.</summary>
    public const string HostSettings = "Keryx.Host.Settings";

    /// <summary>Every <c>Handle</c>/<c>HandleAsync</c> method projected to what the host needs from it, or nothing.</summary>
    public const string HostHandlerCandidates = "Keryx.Host.HandlerCandidates";

    /// <summary>The <see cref="HostHandlerCandidates" /> that are handler candidates (still typed as nullable).</summary>
    public const string HostHandlerEntries = "Keryx.Host.HandlerEntries";

    /// <summary>What the host needs from each handler candidate.</summary>
    public const string HostHandlers = "Keryx.Host.Handlers";

    /// <summary><see cref="HostHandlers" />, collected.</summary>
    public const string HostHandlerList = "Keryx.Host.HandlerList";

    /// <summary>Every type declaration with a base list projected to the metadata name of a concrete notification type, or nothing.</summary>
    public const string HostNotificationCandidates = "Keryx.Host.NotificationCandidates";

    /// <summary>The <see cref="HostNotificationCandidates" /> that are concrete notifications (still typed as nullable).</summary>
    public const string HostNotificationModels = "Keryx.Host.NotificationModels";

    /// <summary>The metadata names of the concrete notification types declared in the host.</summary>
    public const string HostNotifications = "Keryx.Host.Notifications";

    /// <summary><see cref="HostNotifications" />, collected.</summary>
    public const string HostNotificationList = "Keryx.Host.NotificationList";

    /// <summary>The compilation paired with <see cref="HostBuildProperties" /> (whether the project is a host), before the scan requests.</summary>
    public const string HostScanInputs = "Keryx.Host.ScanInputs";

    /// <summary>
    ///     The three scan requests of the host's one <c>Scan</c> call over its references, built from the compilation (fed directly by the
    ///     compilation, so it always runs).
    /// </summary>
    public const string HostScanRequests = "Keryx.Host.ScanRequests";

    /// <summary>The scan requests, one per item.</summary>
    public const string HostScanRequest = "Keryx.Host.ScanRequest";

    /// <summary>The settings combined with <see cref="HostHandlerList" />.</summary>
    public const string HostSettingsAndHandlers = "Keryx.Host.SettingsAndHandlers";

    /// <summary><see cref="HostSettingsAndHandlers" /> combined with <see cref="HostNotificationList" />.</summary>
    public const string HostSettingsHandlersAndNotifications = "Keryx.Host.SettingsHandlersAndNotifications";

    /// <summary><see cref="HostSettingsHandlersAndNotifications" /> combined with the scan's projection of the references.</summary>
    public const string HostCompositionInputs = "Keryx.Host.CompositionInputs";

    /// <summary><see cref="HostCompositionInputs" /> combined with the compilation, to resolve the references (fed by the compilation).</summary>
    public const string HostCompositionAndCompilation = "Keryx.Host.CompositionAndCompilation";

    /// <summary>The composed host (own and referenced handlers, notifications, behaviors): the input of the host's source output.</summary>
    public const string HostSources = "Keryx.Host.Sources";

    /// <summary>The host diagnostics (KRX008, KRX009, KRX030 to KRX039), computed from <see cref="HostSources" />.</summary>
    public const string HostDiagnostics = "Keryx.Host.Diagnostics";

    /// <summary><see cref="HostDiagnostics" /> combined with the compilation, to report them on their syntax trees (fed by the compilation).</summary>
    public const string HostDiagnosticsAndCompilation = "Keryx.Host.DiagnosticsAndCompilation";

    /// <summary>Whether the parse options' interceptors namespaces allow <c>Keryx.Generated</c> (owner decision 61).</summary>
    public const string HostInterceptorsNamespace = "Keryx.Host.InterceptorsNamespace";

    /// <summary>Whether <c>KeryxInterceptCalls</c> is not <c>false</c>.</summary>
    public const string HostInterceptCallsProperty = "Keryx.Host.InterceptCallsProperty";

    /// <summary><see cref="HostInterceptorsNamespace" /> paired with <see cref="HostInterceptCallsProperty" />, before they are merged.</summary>
    public const string HostInterceptionInputs = "Keryx.Host.InterceptionInputs";

    /// <summary>Whether the host emits interceptors: both <see cref="HostInterceptionInputs" /> are true.</summary>
    public const string HostInterception = "Keryx.Host.Interception";

    /// <summary>
    ///     Every <c>Send</c>, <c>Stream</c> or <c>Publish</c> invocation, in a tree whose parse options allow the interceptors namespace, projected
    ///     to an interceptable call, or nothing.
    /// </summary>
    public const string HostCallCandidates = "Keryx.Host.CallCandidates";

    /// <summary>The <see cref="HostCallCandidates" /> that are interceptable calls (still typed as nullable).</summary>
    public const string HostCallModels = "Keryx.Host.CallModels";

    /// <summary>The interceptable calls in the host's own source.</summary>
    public const string HostCalls = "Keryx.Host.Calls";

    /// <summary><see cref="HostCalls" />, collected.</summary>
    public const string HostCallList = "Keryx.Host.CallList";

    /// <summary>The typed overloads of the host's mediator, projected from <see cref="HostSources" /> for the interceptors.</summary>
    public const string HostTypedOverloads = "Keryx.Host.TypedOverloads";

    /// <summary><see cref="HostTypedOverloads" /> combined with <see cref="HostCallList" />.</summary>
    public const string HostTypedOverloadsAndCalls = "Keryx.Host.TypedOverloadsAndCalls";

    /// <summary><see cref="HostTypedOverloadsAndCalls" /> combined with <see cref="HostInterception" />.</summary>
    public const string HostInterceptorInputs = "Keryx.Host.InterceptorInputs";

    /// <summary>The host's interceptors: the input of the interceptors source output.</summary>
    public const string HostInterceptors = "Keryx.Host.Interceptors";
}
