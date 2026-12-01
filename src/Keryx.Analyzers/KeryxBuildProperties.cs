using Microsoft.CodeAnalysis.Diagnostics;

namespace Keryx.Analyzers;

/// <summary>
///     The MSBuild properties Keryx reads as <c>build_property.*</c> analyzer config options. The package's <c>build/Keryx.props</c> makes
///     them compiler visible; <c>build/Keryx.targets</c> sets <c>KeryxHost</c> (ADR 0001, Opting in) and <c>KeryxInterceptCalls</c> (ADR 0001,
///     Typed overloads).
/// </summary>
internal static class KeryxBuildProperties
{
    /// <summary>The MSBuild property that makes a project a host.</summary>
    public const string KeryxHost = "KeryxHost";

    /// <summary>The MSBuild property that turns a host's interceptors off when it is <c>false</c> (owner decision 61).</summary>
    public const string KeryxInterceptCalls = "KeryxInterceptCalls";

    /// <summary>
    ///     Whether the project is a host: its <c>KeryxHost</c> property is <c>true</c> (case-insensitive). Unset, empty or anything else is not
    ///     a host, so a compilation without the Keryx build files (a hand-wired analyzer) never is one.
    /// </summary>
    public static bool IsHost(AnalyzerConfigOptions globalOptions) =>
        Get(globalOptions, KeryxHost) is { } value && bool.TryParse(value, out var isHost) && isHost;

    /// <summary>
    ///     Whether a host intercepts its own <c>ISender</c>/<c>IPublisher</c>/<c>IMediator</c> calls: unless its <c>KeryxInterceptCalls</c>
    ///     property is <c>false</c> (case-insensitive), as <c>build/Keryx.targets</c> adds the interceptors namespace unless it is <c>false</c>.
    /// </summary>
    public static bool InterceptCalls(AnalyzerConfigOptions globalOptions) =>
        Get(globalOptions, KeryxInterceptCalls) is not { } value || !bool.TryParse(value, out var intercept) || intercept;

    /// <summary>The trimmed value of <c>build_property.<paramref name="name" /></c>, or <see langword="null" /> when it is absent or empty.</summary>
    public static string? Get(AnalyzerConfigOptions globalOptions, string name) =>
        globalOptions.TryGetValue("build_property." + name, out var value) && !string.IsNullOrWhiteSpace(value) ? value.Trim() : null;
}
