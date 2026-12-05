using System.ComponentModel;

namespace Keryx.Internal;

/// <summary>
///     What a generated handler class handles. Used by generated code only.
/// </summary>
[EditorBrowsable(EditorBrowsableState.Never)]
public enum HandlerKind
{
    /// <summary>
    ///     A request (<see cref="IRequest{TResponse}" /> or <see cref="IRequest" />).
    /// </summary>
    Request,

    /// <summary>
    ///     A stream request: a request whose response is <see cref="IAsyncEnumerable{T}" />, or a <c>Kesult</c> of one.
    /// </summary>
    Stream,

    /// <summary>
    ///     A notification (<see cref="INotification" />).
    /// </summary>
    Notification,
}
