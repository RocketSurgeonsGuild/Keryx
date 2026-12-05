namespace Keryx;

/// <summary>
///     Sends stream requests that respond with a <c>Kesult</c> of a stream.
/// </summary>
public static class KesultStreamExtensions
{
    /// <summary>
    ///     Sends a stream request through its pipeline and returns the items of a success. Enumerating a failure throws the exception it
    ///     maps to, else <see cref="KeryxStreamUnavailableException" />.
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
    ///     Sends a stream request to its handler and returns its result without throwing for a failure. A success holds the stream,
    ///     wrapped in the stream behaviors; a failure is returned as the handler produced it, and no stream behavior runs.
    /// </summary>
    /// <param name="sender">The sender.</param>
    /// <param name="request">The stream request.</param>
    /// <param name="cancellationToken">The token passed to the handler and every stream behavior.</param>
    /// <returns>The result.</returns>
    public static ValueTask<Kesult<IAsyncEnumerable<TItem>, T1>> TryStream<TItem, T1>(this ISender sender, IRequest<Kesult<IAsyncEnumerable<TItem>, T1>> request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(sender);
        return sender.TryStreamResult(request, cancellationToken);
    }

    /// <summary>
    ///     Sends a stream request through its pipeline and returns the items of a success. Enumerating a failure throws the exception it
    ///     maps to, else <see cref="KeryxStreamUnavailableException" />.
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
    ///     Sends a stream request to its handler and returns its result without throwing for a failure. A success holds the stream,
    ///     wrapped in the stream behaviors; a failure is returned as the handler produced it, and no stream behavior runs.
    /// </summary>
    /// <param name="sender">The sender.</param>
    /// <param name="request">The stream request.</param>
    /// <param name="cancellationToken">The token passed to the handler and every stream behavior.</param>
    /// <returns>The result.</returns>
    public static ValueTask<Kesult<IAsyncEnumerable<TItem>, T1, T2>> TryStream<TItem, T1, T2>(this ISender sender, IRequest<Kesult<IAsyncEnumerable<TItem>, T1, T2>> request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(sender);
        return sender.TryStreamResult(request, cancellationToken);
    }

    /// <summary>
    ///     Sends a stream request through its pipeline and returns the items of a success. Enumerating a failure throws the exception it
    ///     maps to, else <see cref="KeryxStreamUnavailableException" />.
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
    ///     Sends a stream request to its handler and returns its result without throwing for a failure. A success holds the stream,
    ///     wrapped in the stream behaviors; a failure is returned as the handler produced it, and no stream behavior runs.
    /// </summary>
    /// <param name="sender">The sender.</param>
    /// <param name="request">The stream request.</param>
    /// <param name="cancellationToken">The token passed to the handler and every stream behavior.</param>
    /// <returns>The result.</returns>
    public static ValueTask<Kesult<IAsyncEnumerable<TItem>, T1, T2, T3>> TryStream<TItem, T1, T2, T3>(this ISender sender, IRequest<Kesult<IAsyncEnumerable<TItem>, T1, T2, T3>> request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(sender);
        return sender.TryStreamResult(request, cancellationToken);
    }

    /// <summary>
    ///     Sends a stream request through its pipeline and returns the items of a success. Enumerating a failure throws the exception it
    ///     maps to, else <see cref="KeryxStreamUnavailableException" />.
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
    ///     Sends a stream request to its handler and returns its result without throwing for a failure. A success holds the stream,
    ///     wrapped in the stream behaviors; a failure is returned as the handler produced it, and no stream behavior runs.
    /// </summary>
    /// <param name="sender">The sender.</param>
    /// <param name="request">The stream request.</param>
    /// <param name="cancellationToken">The token passed to the handler and every stream behavior.</param>
    /// <returns>The result.</returns>
    public static ValueTask<Kesult<IAsyncEnumerable<TItem>, T1, T2, T3, T4>> TryStream<TItem, T1, T2, T3, T4>(this ISender sender, IRequest<Kesult<IAsyncEnumerable<TItem>, T1, T2, T3, T4>> request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(sender);
        return sender.TryStreamResult(request, cancellationToken);
    }

    /// <summary>
    ///     Sends a stream request through its pipeline and returns the items of a success. Enumerating a failure throws the exception it
    ///     maps to, else <see cref="KeryxStreamUnavailableException" />.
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
    ///     Sends a stream request to its handler and returns its result without throwing for a failure. A success holds the stream,
    ///     wrapped in the stream behaviors; a failure is returned as the handler produced it, and no stream behavior runs.
    /// </summary>
    /// <param name="sender">The sender.</param>
    /// <param name="request">The stream request.</param>
    /// <param name="cancellationToken">The token passed to the handler and every stream behavior.</param>
    /// <returns>The result.</returns>
    public static ValueTask<Kesult<IAsyncEnumerable<TItem>, T1, T2, T3, T4, T5>> TryStream<TItem, T1, T2, T3, T4, T5>(this ISender sender, IRequest<Kesult<IAsyncEnumerable<TItem>, T1, T2, T3, T4, T5>> request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(sender);
        return sender.TryStreamResult(request, cancellationToken);
    }

    /// <summary>
    ///     Sends a stream request through its pipeline and returns the items of a success. Enumerating a failure throws the exception it
    ///     maps to, else <see cref="KeryxStreamUnavailableException" />.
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
    ///     Sends a stream request to its handler and returns its result without throwing for a failure. A success holds the stream,
    ///     wrapped in the stream behaviors; a failure is returned as the handler produced it, and no stream behavior runs.
    /// </summary>
    /// <param name="sender">The sender.</param>
    /// <param name="request">The stream request.</param>
    /// <param name="cancellationToken">The token passed to the handler and every stream behavior.</param>
    /// <returns>The result.</returns>
    public static ValueTask<Kesult<IAsyncEnumerable<TItem>, T1, T2, T3, T4, T5, T6>> TryStream<TItem, T1, T2, T3, T4, T5, T6>(this ISender sender, IRequest<Kesult<IAsyncEnumerable<TItem>, T1, T2, T3, T4, T5, T6>> request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(sender);
        return sender.TryStreamResult(request, cancellationToken);
    }

    /// <summary>
    ///     Sends a stream request through its pipeline and returns the items of a success. Enumerating a failure throws the exception it
    ///     maps to, else <see cref="KeryxStreamUnavailableException" />.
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
    ///     Sends a stream request to its handler and returns its result without throwing for a failure. A success holds the stream,
    ///     wrapped in the stream behaviors; a failure is returned as the handler produced it, and no stream behavior runs.
    /// </summary>
    /// <param name="sender">The sender.</param>
    /// <param name="request">The stream request.</param>
    /// <param name="cancellationToken">The token passed to the handler and every stream behavior.</param>
    /// <returns>The result.</returns>
    public static ValueTask<Kesult<IAsyncEnumerable<TItem>, T1, T2, T3, T4, T5, T6, T7>> TryStream<TItem, T1, T2, T3, T4, T5, T6, T7>(this ISender sender, IRequest<Kesult<IAsyncEnumerable<TItem>, T1, T2, T3, T4, T5, T6, T7>> request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(sender);
        return sender.TryStreamResult(request, cancellationToken);
    }

    /// <summary>
    ///     Sends a stream request through its pipeline and returns the items of a success. Enumerating a failure throws the exception it
    ///     maps to, else <see cref="KeryxStreamUnavailableException" />.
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

    /// <summary>
    ///     Sends a stream request to its handler and returns its result without throwing for a failure. A success holds the stream,
    ///     wrapped in the stream behaviors; a failure is returned as the handler produced it, and no stream behavior runs.
    /// </summary>
    /// <param name="sender">The sender.</param>
    /// <param name="request">The stream request.</param>
    /// <param name="cancellationToken">The token passed to the handler and every stream behavior.</param>
    /// <returns>The result.</returns>
    public static ValueTask<Kesult<IAsyncEnumerable<TItem>, T1, T2, T3, T4, T5, T6, T7, T8>> TryStream<TItem, T1, T2, T3, T4, T5, T6, T7, T8>(this ISender sender, IRequest<Kesult<IAsyncEnumerable<TItem>, T1, T2, T3, T4, T5, T6, T7, T8>> request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(sender);
        return sender.TryStreamResult(request, cancellationToken);
    }
}
