namespace Keryx;

/// <summary>
///     Marks a received event: <see cref="Received{TEvent, TResponse}" />, whatever its event and response. A behavior limits itself to
///     received events with it: <c>where TRequest : IRequest&lt;TResponse&gt;, IReceived</c>.
/// </summary>
[SuppressMessage("Design", "CA1040:Avoid empty interfaces", Justification = "Marker interface: behaviors are constrained to it.")]
public interface IReceived;

/// <summary>
///     An event that arrived from outside the process (a queue, a subscription, a webhook), as its one handler takes it:
///     <c>private static ValueTask&lt;TOutcome&gt; Handle(Received&lt;OrderPlaced&gt; received)</c>.
/// </summary>
/// <remarks>
///     <para>
///         <typeparamref name="TEvent" /> is any type: the assembly that declares it does not reference Keryx, and neither does the event
///         implement a Keryx interface. This is what sets it apart from every other request: its handler lives in whichever assembly wants
///         the event, the host or a library the host references, not in the assembly that declares it. A host has exactly one.
///     </para>
///     <para>
///         The handler chooses the response with its return type (<c>ValueTask&lt;T&gt;</c>, <c>Task&lt;T&gt;</c> or <c>T</c>), and the
///         request that reaches it is <see cref="Received{TEvent, TResponse}" /> with that response. Nothing else derives from this class.
///     </para>
/// </remarks>
/// <typeparam name="TEvent">The type of the event. Dispatch is by this exact type, not by the event's runtime type.</typeparam>
public abstract class Received<TEvent> : IReceived
    where TEvent : notnull
{
    private protected Received(TEvent @event) => Event = @event ?? throw new ArgumentNullException(nameof(@event));

    /// <summary>
    ///     The event that arrived.
    /// </summary>
    public TEvent Event { get; }
}

/// <summary>
///     The request that asks a host to handle an event it received: sent with <see cref="ISender.Send{TResponse}" />, it runs through the
///     request pipeline to the handler that takes <see cref="Received{TEvent}" /> of the event and responds with
///     <typeparamref name="TResponse" />.
/// </summary>
/// <remarks>
///     The response is part of the request's type, so <c>Send</c> infers it, and a handler that responds with another type does not handle
///     this request.
/// </remarks>
/// <param name="event">The event that arrived.</param>
/// <typeparam name="TEvent">The type of the event.</typeparam>
/// <typeparam name="TResponse">The type of the handler's response.</typeparam>
public sealed class Received<TEvent, TResponse>(TEvent @event) : Received<TEvent>(@event), IRequest<TResponse>
    where TEvent : notnull;
