namespace Keryx;

/// <summary>
///     Maps a failure type of a <c>Kesult</c> to the exception <c>Send</c> and <c>Stream</c> throw for it: put it on the failure type.
/// </summary>
/// <remarks>
///     <para>
///         The exception type has a constructor that takes the failure value (further parameters are optional), accessible to the request's
///         assembly (KRX045). <c>Send</c> of a request whose <c>Kesult</c> holds this failure throws <c>new TException(value)</c>, and so
///         does enumerating its <c>Stream</c>. A failure without a mapping throws <see cref="KeryxKesultFailureException" />, which
///         carries the value. <c>SendFull</c> throws neither.
///     </para>
///     <para>
///         The attribute is read from the request's declared failure types only, not from their base types. A request overrides it, or maps
///         a type that cannot carry it, with <see cref="KesultExceptionAttribute{TException}" />.
///     </para>
/// </remarks>
/// <param name="exceptionType">The exception thrown for this failure.</param>
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Interface)]
public sealed class KesultExceptionAttribute(Type exceptionType) : Attribute
{
    /// <summary>
    ///     The exception thrown for this failure.
    /// </summary>
    public Type ExceptionType { get; } = exceptionType;
}

/// <summary>
///     On a request that responds with a <c>Kesult</c>, maps one of its failure types to the exception thrown for it, overriding any
///     <see cref="KesultExceptionAttribute" /> on the failure type.
/// </summary>
/// <remarks>
///     <typeparamref name="TException" /> has a constructor that takes the failure value (further parameters are optional), accessible to
///     the request's assembly (KRX045). A mapping that names no failure type of the request, or sits on a type that is not a
///     request that responds with a <c>Kesult</c>, is KRX046.
/// </remarks>
/// <param name="caseType">The failure type.</param>
/// <typeparam name="TException">The exception thrown for the failure.</typeparam>
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct, AllowMultiple = true)]
public sealed class KesultExceptionAttribute<TException>(Type caseType) : Attribute
    where TException : Exception
{
    /// <summary>
    ///     The failure type.
    /// </summary>
    public Type CaseType { get; } = caseType;
}
