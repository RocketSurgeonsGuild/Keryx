namespace Keryx;

/// <summary>
///     Maps a failure type of a <c>Kesult</c> stream to the exception thrown when the stream is enumerated: put it on the failure type.
/// </summary>
/// <remarks>
///     <para>
///         The exception type has a constructor that takes the failure value (further parameters are optional), accessible to the request's
///         assembly (KRX045). <c>Stream</c> of a request whose <c>Kesult</c> holds this failure throws <c>new TException(value)</c>. A
///         failure without a mapping throws <see cref="KeryxStreamUnavailableException" />, which carries the value. <c>TryStream</c>
///         throws neither.
///     </para>
///     <para>
///         The attribute is read from the request's declared failure types only, not from their base types. A request overrides it, or maps
///         a type that cannot carry it, with <see cref="StreamExceptionAttribute{TException}" />.
///     </para>
/// </remarks>
/// <param name="exceptionType">The exception thrown for this failure.</param>
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Interface)]
public sealed class StreamExceptionAttribute(Type exceptionType) : Attribute
{
    /// <summary>
    ///     The exception thrown for this failure.
    /// </summary>
    public Type ExceptionType { get; } = exceptionType;
}

/// <summary>
///     On a request that responds with a <c>Kesult</c> stream, maps one of its failure types to the exception thrown when the stream is
///     enumerated, overriding any <see cref="StreamExceptionAttribute" /> on the failure type.
/// </summary>
/// <remarks>
///     <typeparamref name="TException" /> has a constructor that takes the failure value (further parameters are optional), accessible to
///     the request's assembly (KRX045). A mapping that names no failure type of the request, or sits on a type that is not a <c>Kesult</c>
///     stream request, is KRX046.
/// </remarks>
/// <param name="caseType">The failure type.</param>
/// <typeparam name="TException">The exception thrown for the failure.</typeparam>
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct, AllowMultiple = true)]
public sealed class StreamExceptionAttribute<TException>(Type caseType) : Attribute
    where TException : Exception
{
    /// <summary>
    ///     The failure type.
    /// </summary>
    public Type CaseType { get; } = caseType;
}
