namespace Keryx;

public partial interface ISender
{
    /// <summary>
    ///     Sends a request that responds with a <c>Kesult</c> through its pipeline and returns the success. A failure throws the exception
    ///     it maps to (<see cref="KesultExceptionAttribute" />), else <see cref="KeryxKesultFailureException" />.
    /// </summary>
    /// <param name="request">The request. Dispatch is by its exact runtime type.</param>
    /// <param name="cancellationToken">The token passed to every behavior and to the handler.</param>
    /// <returns>The success, after every behavior has run.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="request" /> is <see langword="null" />.</exception>
    /// <exception cref="KeryxKesultFailureException">The result holds no success and no mapped failure.</exception>
    /// <exception cref="KeryxHandlerNotFoundException">The host knows no handler for the request's runtime type.</exception>
    ValueTask<TResult> Send<TResult, T1>(IRequest<Kesult<TResult, T1>> request, CancellationToken cancellationToken = default);

    /// <summary>
    ///     Sends a request that responds with a <c>Kesult</c> through its pipeline and returns the success. A failure throws the exception
    ///     it maps to (<see cref="KesultExceptionAttribute" />), else <see cref="KeryxKesultFailureException" />.
    /// </summary>
    /// <param name="request">The request. Dispatch is by its exact runtime type.</param>
    /// <param name="cancellationToken">The token passed to every behavior and to the handler.</param>
    /// <returns>The success, after every behavior has run.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="request" /> is <see langword="null" />.</exception>
    /// <exception cref="KeryxKesultFailureException">The result holds no success and no mapped failure.</exception>
    /// <exception cref="KeryxHandlerNotFoundException">The host knows no handler for the request's runtime type.</exception>
    ValueTask<TResult> Send<TResult, T1, T2>(IRequest<Kesult<TResult, T1, T2>> request, CancellationToken cancellationToken = default);

    /// <summary>
    ///     Sends a request that responds with a <c>Kesult</c> through its pipeline and returns the success. A failure throws the exception
    ///     it maps to (<see cref="KesultExceptionAttribute" />), else <see cref="KeryxKesultFailureException" />.
    /// </summary>
    /// <param name="request">The request. Dispatch is by its exact runtime type.</param>
    /// <param name="cancellationToken">The token passed to every behavior and to the handler.</param>
    /// <returns>The success, after every behavior has run.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="request" /> is <see langword="null" />.</exception>
    /// <exception cref="KeryxKesultFailureException">The result holds no success and no mapped failure.</exception>
    /// <exception cref="KeryxHandlerNotFoundException">The host knows no handler for the request's runtime type.</exception>
    ValueTask<TResult> Send<TResult, T1, T2, T3>(IRequest<Kesult<TResult, T1, T2, T3>> request, CancellationToken cancellationToken = default);

    /// <summary>
    ///     Sends a request that responds with a <c>Kesult</c> through its pipeline and returns the success. A failure throws the exception
    ///     it maps to (<see cref="KesultExceptionAttribute" />), else <see cref="KeryxKesultFailureException" />.
    /// </summary>
    /// <param name="request">The request. Dispatch is by its exact runtime type.</param>
    /// <param name="cancellationToken">The token passed to every behavior and to the handler.</param>
    /// <returns>The success, after every behavior has run.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="request" /> is <see langword="null" />.</exception>
    /// <exception cref="KeryxKesultFailureException">The result holds no success and no mapped failure.</exception>
    /// <exception cref="KeryxHandlerNotFoundException">The host knows no handler for the request's runtime type.</exception>
    ValueTask<TResult> Send<TResult, T1, T2, T3, T4>(IRequest<Kesult<TResult, T1, T2, T3, T4>> request, CancellationToken cancellationToken = default);

    /// <summary>
    ///     Sends a request that responds with a <c>Kesult</c> through its pipeline and returns the success. A failure throws the exception
    ///     it maps to (<see cref="KesultExceptionAttribute" />), else <see cref="KeryxKesultFailureException" />.
    /// </summary>
    /// <param name="request">The request. Dispatch is by its exact runtime type.</param>
    /// <param name="cancellationToken">The token passed to every behavior and to the handler.</param>
    /// <returns>The success, after every behavior has run.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="request" /> is <see langword="null" />.</exception>
    /// <exception cref="KeryxKesultFailureException">The result holds no success and no mapped failure.</exception>
    /// <exception cref="KeryxHandlerNotFoundException">The host knows no handler for the request's runtime type.</exception>
    ValueTask<TResult> Send<TResult, T1, T2, T3, T4, T5>(IRequest<Kesult<TResult, T1, T2, T3, T4, T5>> request, CancellationToken cancellationToken = default);

    /// <summary>
    ///     Sends a request that responds with a <c>Kesult</c> through its pipeline and returns the success. A failure throws the exception
    ///     it maps to (<see cref="KesultExceptionAttribute" />), else <see cref="KeryxKesultFailureException" />.
    /// </summary>
    /// <param name="request">The request. Dispatch is by its exact runtime type.</param>
    /// <param name="cancellationToken">The token passed to every behavior and to the handler.</param>
    /// <returns>The success, after every behavior has run.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="request" /> is <see langword="null" />.</exception>
    /// <exception cref="KeryxKesultFailureException">The result holds no success and no mapped failure.</exception>
    /// <exception cref="KeryxHandlerNotFoundException">The host knows no handler for the request's runtime type.</exception>
    ValueTask<TResult> Send<TResult, T1, T2, T3, T4, T5, T6>(IRequest<Kesult<TResult, T1, T2, T3, T4, T5, T6>> request, CancellationToken cancellationToken = default);

    /// <summary>
    ///     Sends a request that responds with a <c>Kesult</c> through its pipeline and returns the success. A failure throws the exception
    ///     it maps to (<see cref="KesultExceptionAttribute" />), else <see cref="KeryxKesultFailureException" />.
    /// </summary>
    /// <param name="request">The request. Dispatch is by its exact runtime type.</param>
    /// <param name="cancellationToken">The token passed to every behavior and to the handler.</param>
    /// <returns>The success, after every behavior has run.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="request" /> is <see langword="null" />.</exception>
    /// <exception cref="KeryxKesultFailureException">The result holds no success and no mapped failure.</exception>
    /// <exception cref="KeryxHandlerNotFoundException">The host knows no handler for the request's runtime type.</exception>
    ValueTask<TResult> Send<TResult, T1, T2, T3, T4, T5, T6, T7>(IRequest<Kesult<TResult, T1, T2, T3, T4, T5, T6, T7>> request, CancellationToken cancellationToken = default);

    /// <summary>
    ///     Sends a request that responds with a <c>Kesult</c> through its pipeline and returns the success. A failure throws the exception
    ///     it maps to (<see cref="KesultExceptionAttribute" />), else <see cref="KeryxKesultFailureException" />.
    /// </summary>
    /// <param name="request">The request. Dispatch is by its exact runtime type.</param>
    /// <param name="cancellationToken">The token passed to every behavior and to the handler.</param>
    /// <returns>The success, after every behavior has run.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="request" /> is <see langword="null" />.</exception>
    /// <exception cref="KeryxKesultFailureException">The result holds no success and no mapped failure.</exception>
    /// <exception cref="KeryxHandlerNotFoundException">The host knows no handler for the request's runtime type.</exception>
    ValueTask<TResult> Send<TResult, T1, T2, T3, T4, T5, T6, T7, T8>(IRequest<Kesult<TResult, T1, T2, T3, T4, T5, T6, T7, T8>> request, CancellationToken cancellationToken = default);
}
