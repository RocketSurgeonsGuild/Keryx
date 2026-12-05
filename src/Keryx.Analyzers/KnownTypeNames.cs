namespace Keryx.Analyzers;

/// <summary>
///     Metadata names of the Keryx types the analyzers and generators look for. The analyzers never reference <c>Keryx.dll</c>; they find
///     these types with <c>Compilation.GetTypeByMetadataName</c>. A test checks that every entry resolves against the real assembly.
/// </summary>
internal static class KnownTypeNames
{
    public const string IRequestOfT = "Keryx.IRequest`1";
    public const string IRequest = "Keryx.IRequest";
    public const string INotification = "Keryx.INotification";
    public const string ISender = "Keryx.ISender";
    public const string IPublisher = "Keryx.IPublisher";
    public const string IMediator = "Keryx.IMediator";
    public const string KeryxHandlerNotFoundException = "Keryx.KeryxHandlerNotFoundException";
    public const string KeryxStreamUnavailableException = "Keryx.KeryxStreamUnavailableException";

    public const string KesultStreamExtensions = "Keryx.KesultStreamExtensions";
    public const string Kesult1 = "Keryx.Kesult`2";
    public const string Kesult2 = "Keryx.Kesult`3";
    public const string Kesult3 = "Keryx.Kesult`4";
    public const string Kesult4 = "Keryx.Kesult`5";
    public const string Kesult5 = "Keryx.Kesult`6";
    public const string Kesult6 = "Keryx.Kesult`7";
    public const string Kesult7 = "Keryx.Kesult`8";
    public const string Kesult8 = "Keryx.Kesult`9";

    /// <summary>The <c>Kesult</c> types, one per number of failure cases.</summary>
    public static readonly string[] Kesults = [Kesult1, Kesult2, Kesult3, Kesult4, Kesult5, Kesult6, Kesult7, Kesult8];

    public const string INextOfT = "Keryx.INext`1";
    public const string INext = "Keryx.INext";
    public const string IStreamNext = "Keryx.IStreamNext`1";

    public const string Phase = "Keryx.Phase";
    public const string PublishStrategy = "Keryx.PublishStrategy";

    public const string RequestBehaviorAttribute = "Keryx.RequestBehaviorAttribute";
    public const string StreamBehaviorAttribute = "Keryx.StreamBehaviorAttribute";
    public const string NotificationBehaviorAttribute = "Keryx.NotificationBehaviorAttribute";
    public const string BehaviorAttribute = "Keryx.BehaviorAttribute";
    public const string GlobalBehaviorAttribute = "Keryx.GlobalBehaviorAttribute";
    public const string BehaviorOrderAttribute = "Keryx.BehaviorOrderAttribute";
    public const string RunsAfterAttribute = "Keryx.RunsAfterAttribute";
    public const string RunsBeforeAttribute = "Keryx.RunsBeforeAttribute";
    public const string ExcludeBehaviorAttribute = "Keryx.ExcludeBehaviorAttribute";
    public const string ExcludeHandlerAttribute = "Keryx.ExcludeHandlerAttribute";
    public const string PublishStrategyAttribute = "Keryx.PublishStrategyAttribute";
    public const string HandlerOrderAttribute = "Keryx.HandlerOrderAttribute";
    public const string StreamExceptionAttribute = "Keryx.StreamExceptionAttribute";
    public const string StreamExceptionAttributeOfT = "Keryx.StreamExceptionAttribute`1";

    public const string KeryxHandlerAttribute = "Keryx.Internal.KeryxHandlerAttribute";
    public const string KeryxManifestAttribute = "Keryx.Internal.KeryxManifestAttribute";
    public const string HandlerKind = "Keryx.Internal.HandlerKind";
}
