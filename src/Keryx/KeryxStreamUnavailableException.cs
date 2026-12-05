namespace Keryx;

/// <summary>
///     Thrown when a stream is enumerated and the <c>Kesult</c> of its request holds a failure that maps to no exception of its own
///     (<see cref="StreamExceptionAttribute" />).
/// </summary>
/// <remarks>Compare <see cref="Value" /> to tell failures apart.</remarks>
/// <param name="responseType">The type of the response.</param>
/// <param name="value">What the response holds instead of a stream.</param>
[SuppressMessage("Design", "CA1032:Implement standard exception constructors", Justification = "The exception always carries the response (ADR 0001, Streaming).")]
[SuppressMessage("Roslynator", "RCS1194:Implement exception constructors", Justification = "The exception always carries the response (ADR 0001, Streaming).")]
public sealed class KeryxStreamUnavailableException(Type responseType, object? value) : InvalidOperationException(CreateMessage(responseType, value))
{
    private static string CreateMessage(Type responseType, object? value)
    {
        ArgumentNullException.ThrowIfNull(responseType);
        return "'" + ( responseType.FullName ?? responseType.Name ) + "' holds "
         + ( value is null ? "no value" : "'" + ( value.GetType().FullName ?? value.GetType().Name ) + "'" )
         + ", not a stream.";
    }

    /// <summary>
    ///     The type of the response.
    /// </summary>
    public Type ResponseType { get; } = responseType;

    /// <summary>
    ///     What the response holds instead of a stream, such as the union's failure case; <see langword="null" /> when it holds nothing.
    /// </summary>
    public object? Value { get; } = value;
}
