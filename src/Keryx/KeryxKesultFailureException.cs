namespace Keryx;

/// <summary>
///     Thrown by <c>Send</c>, or on enumerating a <c>Stream</c>, when the <c>Kesult</c> of the request holds no success and no failure that
///     maps to an exception of its own (<see cref="KesultExceptionAttribute" />).
/// </summary>
/// <remarks>Compare <see cref="Value" /> to tell failures apart.</remarks>
/// <param name="responseType">The type of the response.</param>
/// <param name="value">What the response holds instead of a success.</param>
[SuppressMessage("Design", "CA1032:Implement standard exception constructors", Justification = "The exception always carries the response (ADR 0001, Streaming).")]
[SuppressMessage("Roslynator", "RCS1194:Implement exception constructors", Justification = "The exception always carries the response (ADR 0001, Streaming).")]
public sealed class KeryxKesultFailureException(Type responseType, object? value) : InvalidOperationException(CreateMessage(responseType, value))
{
    private static string CreateMessage(Type responseType, object? value)
    {
        ArgumentNullException.ThrowIfNull(responseType);
        return "'" + ( responseType.FullName ?? responseType.Name ) + "' holds "
         + ( value is null ? "no value" : "'" + ( value.GetType().FullName ?? value.GetType().Name ) + "'" )
         + ", not a success.";
    }

    /// <summary>
    ///     The type of the response.
    /// </summary>
    public Type ResponseType { get; } = responseType;

    /// <summary>
    ///     What the response holds instead of a success, such as a failure case; <see langword="null" /> when it holds nothing.
    /// </summary>
    public object? Value { get; } = value;
}
