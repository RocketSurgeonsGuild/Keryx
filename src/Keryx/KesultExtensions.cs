namespace Keryx;

/// <summary>
///     The senders of requests that respond with a <c>Kesult</c> which need no member of <see cref="ISender" /> of their own.
/// </summary>
public static class KesultExtensions
{
    /// <summary>
    ///     Sends a request through its pipeline and returns its whole result, without throwing for a failure.
    /// </summary>
    /// <param name="sender">The sender.</param>
    /// <param name="request">The request. A stream request is not accepted (KRX044).</param>
    /// <param name="cancellationToken">The token passed to every behavior and to the handler.</param>
    /// <returns>The result, after every behavior has run.</returns>
    public static ValueTask<Kesult<TResult, T1>> SendFull<TResult, T1>(this ISender sender, IRequest<Kesult<TResult, T1>> request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(sender);
        return sender.Send<Kesult<TResult, T1>>(request, cancellationToken);
    }

    /// <summary>
    ///     Sends a stream request through its pipeline and returns the items of a success. Enumerating a failure throws the exception it
    ///     maps to, else <see cref="KeryxKesultFailureException" />.
    /// </summary>
    /// <param name="sender">The sender.</param>
    /// <param name="request">The stream request.</param>
    /// <param name="cancellationToken">The token passed to every stream behavior and to the handler.</param>
    /// <returns>The items of a success.</returns>
    public static IAsyncEnumerable<TItem> Stream<TItem, T1>(this ISender sender, IRequest<Kesult<IAsyncEnumerable<TItem>, T1>> request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(sender);
        return sender.Stream<Kesult<IAsyncEnumerable<TItem>, T1>, TItem>(request, cancellationToken);
    }

    /// <summary>
    ///     Sends a request through its pipeline and returns its whole result, without throwing for a failure.
    /// </summary>
    /// <param name="sender">The sender.</param>
    /// <param name="request">The request. A stream request is not accepted (KRX044).</param>
    /// <param name="cancellationToken">The token passed to every behavior and to the handler.</param>
    /// <returns>The result, after every behavior has run.</returns>
    public static ValueTask<Kesult<TResult, T1, T2>> SendFull<TResult, T1, T2>(this ISender sender, IRequest<Kesult<TResult, T1, T2>> request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(sender);
        return sender.Send<Kesult<TResult, T1, T2>>(request, cancellationToken);
    }

    /// <summary>
    ///     Sends a stream request through its pipeline and returns the items of a success. Enumerating a failure throws the exception it
    ///     maps to, else <see cref="KeryxKesultFailureException" />.
    /// </summary>
    /// <param name="sender">The sender.</param>
    /// <param name="request">The stream request.</param>
    /// <param name="cancellationToken">The token passed to every stream behavior and to the handler.</param>
    /// <returns>The items of a success.</returns>
    public static IAsyncEnumerable<TItem> Stream<TItem, T1, T2>(this ISender sender, IRequest<Kesult<IAsyncEnumerable<TItem>, T1, T2>> request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(sender);
        return sender.Stream<Kesult<IAsyncEnumerable<TItem>, T1, T2>, TItem>(request, cancellationToken);
    }

    /// <summary>
    ///     Sends a request through its pipeline and returns its whole result, without throwing for a failure.
    /// </summary>
    /// <param name="sender">The sender.</param>
    /// <param name="request">The request. A stream request is not accepted (KRX044).</param>
    /// <param name="cancellationToken">The token passed to every behavior and to the handler.</param>
    /// <returns>The result, after every behavior has run.</returns>
    public static ValueTask<Kesult<TResult, T1, T2, T3>> SendFull<TResult, T1, T2, T3>(this ISender sender, IRequest<Kesult<TResult, T1, T2, T3>> request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(sender);
        return sender.Send<Kesult<TResult, T1, T2, T3>>(request, cancellationToken);
    }

    /// <summary>
    ///     Sends a stream request through its pipeline and returns the items of a success. Enumerating a failure throws the exception it
    ///     maps to, else <see cref="KeryxKesultFailureException" />.
    /// </summary>
    /// <param name="sender">The sender.</param>
    /// <param name="request">The stream request.</param>
    /// <param name="cancellationToken">The token passed to every stream behavior and to the handler.</param>
    /// <returns>The items of a success.</returns>
    public static IAsyncEnumerable<TItem> Stream<TItem, T1, T2, T3>(this ISender sender, IRequest<Kesult<IAsyncEnumerable<TItem>, T1, T2, T3>> request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(sender);
        return sender.Stream<Kesult<IAsyncEnumerable<TItem>, T1, T2, T3>, TItem>(request, cancellationToken);
    }

    /// <summary>
    ///     Sends a request through its pipeline and returns its whole result, without throwing for a failure.
    /// </summary>
    /// <param name="sender">The sender.</param>
    /// <param name="request">The request. A stream request is not accepted (KRX044).</param>
    /// <param name="cancellationToken">The token passed to every behavior and to the handler.</param>
    /// <returns>The result, after every behavior has run.</returns>
    public static ValueTask<Kesult<TResult, T1, T2, T3, T4>> SendFull<TResult, T1, T2, T3, T4>(this ISender sender, IRequest<Kesult<TResult, T1, T2, T3, T4>> request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(sender);
        return sender.Send<Kesult<TResult, T1, T2, T3, T4>>(request, cancellationToken);
    }

    /// <summary>
    ///     Sends a stream request through its pipeline and returns the items of a success. Enumerating a failure throws the exception it
    ///     maps to, else <see cref="KeryxKesultFailureException" />.
    /// </summary>
    /// <param name="sender">The sender.</param>
    /// <param name="request">The stream request.</param>
    /// <param name="cancellationToken">The token passed to every stream behavior and to the handler.</param>
    /// <returns>The items of a success.</returns>
    public static IAsyncEnumerable<TItem> Stream<TItem, T1, T2, T3, T4>(this ISender sender, IRequest<Kesult<IAsyncEnumerable<TItem>, T1, T2, T3, T4>> request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(sender);
        return sender.Stream<Kesult<IAsyncEnumerable<TItem>, T1, T2, T3, T4>, TItem>(request, cancellationToken);
    }

    /// <summary>
    ///     Sends a request through its pipeline and returns its whole result, without throwing for a failure.
    /// </summary>
    /// <param name="sender">The sender.</param>
    /// <param name="request">The request. A stream request is not accepted (KRX044).</param>
    /// <param name="cancellationToken">The token passed to every behavior and to the handler.</param>
    /// <returns>The result, after every behavior has run.</returns>
    public static ValueTask<Kesult<TResult, T1, T2, T3, T4, T5>> SendFull<TResult, T1, T2, T3, T4, T5>(this ISender sender, IRequest<Kesult<TResult, T1, T2, T3, T4, T5>> request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(sender);
        return sender.Send<Kesult<TResult, T1, T2, T3, T4, T5>>(request, cancellationToken);
    }

    /// <summary>
    ///     Sends a stream request through its pipeline and returns the items of a success. Enumerating a failure throws the exception it
    ///     maps to, else <see cref="KeryxKesultFailureException" />.
    /// </summary>
    /// <param name="sender">The sender.</param>
    /// <param name="request">The stream request.</param>
    /// <param name="cancellationToken">The token passed to every stream behavior and to the handler.</param>
    /// <returns>The items of a success.</returns>
    public static IAsyncEnumerable<TItem> Stream<TItem, T1, T2, T3, T4, T5>(this ISender sender, IRequest<Kesult<IAsyncEnumerable<TItem>, T1, T2, T3, T4, T5>> request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(sender);
        return sender.Stream<Kesult<IAsyncEnumerable<TItem>, T1, T2, T3, T4, T5>, TItem>(request, cancellationToken);
    }

    /// <summary>
    ///     Sends a request through its pipeline and returns its whole result, without throwing for a failure.
    /// </summary>
    /// <param name="sender">The sender.</param>
    /// <param name="request">The request. A stream request is not accepted (KRX044).</param>
    /// <param name="cancellationToken">The token passed to every behavior and to the handler.</param>
    /// <returns>The result, after every behavior has run.</returns>
    public static ValueTask<Kesult<TResult, T1, T2, T3, T4, T5, T6>> SendFull<TResult, T1, T2, T3, T4, T5, T6>(this ISender sender, IRequest<Kesult<TResult, T1, T2, T3, T4, T5, T6>> request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(sender);
        return sender.Send<Kesult<TResult, T1, T2, T3, T4, T5, T6>>(request, cancellationToken);
    }

    /// <summary>
    ///     Sends a stream request through its pipeline and returns the items of a success. Enumerating a failure throws the exception it
    ///     maps to, else <see cref="KeryxKesultFailureException" />.
    /// </summary>
    /// <param name="sender">The sender.</param>
    /// <param name="request">The stream request.</param>
    /// <param name="cancellationToken">The token passed to every stream behavior and to the handler.</param>
    /// <returns>The items of a success.</returns>
    public static IAsyncEnumerable<TItem> Stream<TItem, T1, T2, T3, T4, T5, T6>(this ISender sender, IRequest<Kesult<IAsyncEnumerable<TItem>, T1, T2, T3, T4, T5, T6>> request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(sender);
        return sender.Stream<Kesult<IAsyncEnumerable<TItem>, T1, T2, T3, T4, T5, T6>, TItem>(request, cancellationToken);
    }

    /// <summary>
    ///     Sends a request through its pipeline and returns its whole result, without throwing for a failure.
    /// </summary>
    /// <param name="sender">The sender.</param>
    /// <param name="request">The request. A stream request is not accepted (KRX044).</param>
    /// <param name="cancellationToken">The token passed to every behavior and to the handler.</param>
    /// <returns>The result, after every behavior has run.</returns>
    public static ValueTask<Kesult<TResult, T1, T2, T3, T4, T5, T6, T7>> SendFull<TResult, T1, T2, T3, T4, T5, T6, T7>(this ISender sender, IRequest<Kesult<TResult, T1, T2, T3, T4, T5, T6, T7>> request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(sender);
        return sender.Send<Kesult<TResult, T1, T2, T3, T4, T5, T6, T7>>(request, cancellationToken);
    }

    /// <summary>
    ///     Sends a stream request through its pipeline and returns the items of a success. Enumerating a failure throws the exception it
    ///     maps to, else <see cref="KeryxKesultFailureException" />.
    /// </summary>
    /// <param name="sender">The sender.</param>
    /// <param name="request">The stream request.</param>
    /// <param name="cancellationToken">The token passed to every stream behavior and to the handler.</param>
    /// <returns>The items of a success.</returns>
    public static IAsyncEnumerable<TItem> Stream<TItem, T1, T2, T3, T4, T5, T6, T7>(this ISender sender, IRequest<Kesult<IAsyncEnumerable<TItem>, T1, T2, T3, T4, T5, T6, T7>> request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(sender);
        return sender.Stream<Kesult<IAsyncEnumerable<TItem>, T1, T2, T3, T4, T5, T6, T7>, TItem>(request, cancellationToken);
    }

    /// <summary>
    ///     Sends a request through its pipeline and returns its whole result, without throwing for a failure.
    /// </summary>
    /// <param name="sender">The sender.</param>
    /// <param name="request">The request. A stream request is not accepted (KRX044).</param>
    /// <param name="cancellationToken">The token passed to every behavior and to the handler.</param>
    /// <returns>The result, after every behavior has run.</returns>
    public static ValueTask<Kesult<TResult, T1, T2, T3, T4, T5, T6, T7, T8>> SendFull<TResult, T1, T2, T3, T4, T5, T6, T7, T8>(this ISender sender, IRequest<Kesult<TResult, T1, T2, T3, T4, T5, T6, T7, T8>> request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(sender);
        return sender.Send<Kesult<TResult, T1, T2, T3, T4, T5, T6, T7, T8>>(request, cancellationToken);
    }

    /// <summary>
    ///     Sends a stream request through its pipeline and returns the items of a success. Enumerating a failure throws the exception it
    ///     maps to, else <see cref="KeryxKesultFailureException" />.
    /// </summary>
    /// <param name="sender">The sender.</param>
    /// <param name="request">The stream request.</param>
    /// <param name="cancellationToken">The token passed to every stream behavior and to the handler.</param>
    /// <returns>The items of a success.</returns>
    public static IAsyncEnumerable<TItem> Stream<TItem, T1, T2, T3, T4, T5, T6, T7, T8>(this ISender sender, IRequest<Kesult<IAsyncEnumerable<TItem>, T1, T2, T3, T4, T5, T6, T7, T8>> request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(sender);
        return sender.Stream<Kesult<IAsyncEnumerable<TItem>, T1, T2, T3, T4, T5, T6, T7, T8>, TItem>(request, cancellationToken);
    }
}
