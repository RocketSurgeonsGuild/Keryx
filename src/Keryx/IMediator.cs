namespace Keryx;

/// <summary>
///     Sends requests and stream requests to their handlers.
/// </summary>
public interface ISender
{
    /// <summary>
    ///     Sends a request through its pipeline to its handler and returns the response.
    /// </summary>
    /// <param name="request">The request. Dispatch is by its exact runtime type.</param>
    /// <param name="cancellationToken">The token passed to every behavior and to the handler.</param>
    /// <typeparam name="TResponse">The response type declared by the request.</typeparam>
    /// <returns>The handler's response, after every behavior has run.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="request" /> is <see langword="null" />.</exception>
    /// <exception cref="KeryxHandlerNotFoundException">The host knows no handler for the request's runtime type.</exception>
    ValueTask<TResponse> Send<TResponse>(IRequest<TResponse> request, CancellationToken cancellationToken = default);

    /// <summary>
    ///     Sends a request with no response through its pipeline to its handler.
    /// </summary>
    /// <param name="request">The request. Dispatch is by its exact runtime type.</param>
    /// <param name="cancellationToken">The token passed to every behavior and to the handler.</param>
    /// <returns>A task that completes when the handler and every behavior have run.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="request" /> is <see langword="null" />.</exception>
    /// <exception cref="KeryxHandlerNotFoundException">The host knows no handler for the request's runtime type.</exception>
    ValueTask Send(IRequest request, CancellationToken cancellationToken = default);

    /// <summary>
    ///     Sends a stream request through its pipeline to its handler and returns the stream of items.
    /// </summary>
    /// <param name="request">The stream request. Dispatch is by its exact runtime type.</param>
    /// <param name="cancellationToken">The token passed to every stream behavior and to the handler.</param>
    /// <typeparam name="TItem">The item type of the stream the request responds with.</typeparam>
    /// <returns>The items produced by the handler, after every stream behavior has seen them.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="request" /> is <see langword="null" />.</exception>
    /// <exception cref="KeryxHandlerNotFoundException">The host knows no handler for the stream request's runtime type.</exception>
    IAsyncEnumerable<TItem> Stream<TItem>(IRequest<IAsyncEnumerable<TItem>> request, CancellationToken cancellationToken = default);

    /// <summary>
    ///     Sends a stream request that responds with a <c>Kesult</c> of a stream. Call the <c>Stream(request)</c> extension method
    ///     (<see cref="KesultStreamExtensions" />), which infers the type arguments.
    /// </summary>
    /// <param name="request">The stream request. Dispatch is by its exact runtime type.</param>
    /// <param name="cancellationToken">The token passed to every stream behavior and to the handler.</param>
    /// <typeparam name="TResponse">The response type declared by the request.</typeparam>
    /// <typeparam name="TItem">The item type of the stream.</typeparam>
    /// <returns>The items of the stream, after every stream behavior has seen them.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="request" /> is <see langword="null" />.</exception>
    /// <exception cref="InvalidCastException"><typeparamref name="TItem" /> is not the item type of the request's stream.</exception>
    /// <exception cref="KeryxHandlerNotFoundException">The host knows no handler for the stream request's runtime type.</exception>
    IAsyncEnumerable<TItem> Stream<TResponse, TItem>(IRequest<TResponse> request, CancellationToken cancellationToken = default);

    /// <summary>
    ///     Sends a stream request that responds with a <c>Kesult</c> and returns that result without throwing for a failure. Call the
    ///     <c>TryStream(request)</c> extension method (<see cref="KesultStreamExtensions" />), which only accepts a stream request.
    /// </summary>
    /// <param name="request">The stream request. Dispatch is by its exact runtime type.</param>
    /// <param name="cancellationToken">The token passed to the handler and every stream behavior.</param>
    /// <typeparam name="TResponse">The response type declared by the request.</typeparam>
    /// <returns>The handler's result; the stream of a success is wrapped in the stream behaviors.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="request" /> is <see langword="null" />.</exception>
    /// <exception cref="KeryxHandlerNotFoundException">The host knows no <c>Kesult</c> stream handler for the request's runtime type.</exception>
    ValueTask<TResponse> TryStreamResult<TResponse>(IRequest<TResponse> request, CancellationToken cancellationToken = default);
}

/// <summary>
///     Publishes notifications to their handlers.
/// </summary>
public interface IPublisher
{
    /// <summary>
    ///     Publishes a notification to every handler that accepts its runtime type, including polymorphic handlers.
    /// </summary>
    /// <remarks>
    ///     Every handler runs, whatever the others do. When any handler fails, the returned task faults with one
    ///     <see cref="AggregateException" /> containing every failure in handler order.
    /// </remarks>
    /// <param name="notification">The notification. Dispatch is by its runtime type.</param>
    /// <param name="cancellationToken">The token passed to every behavior and handler. Cancelling it does not skip handlers.</param>
    /// <typeparam name="TNotification">
    ///     The static type of the notification. With a value type, dispatch never boxes the notification.
    /// </typeparam>
    /// <returns>A task that completes when every handler has run.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="notification" /> is <see langword="null" />.</exception>
    ValueTask Publish<TNotification>(TNotification notification, CancellationToken cancellationToken = default)
        where TNotification : INotification;
}

/// <summary>
///     Sends requests and stream requests (<see cref="ISender" />) and publishes notifications (<see cref="IPublisher" />).
/// </summary>
/// <remarks>
///     A host (a project whose <c>KeryxHost</c> MSBuild property is <c>true</c>) gets a generated, transient implementation and registers it with its generated <c>AddKeryx()</c>.
/// </remarks>
[SuppressMessage("Design", "CA1040:Avoid empty interfaces", Justification = "Combines ISender and IPublisher.")]
public interface IMediator : ISender, IPublisher;
