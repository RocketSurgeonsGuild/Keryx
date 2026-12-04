using Keryx.Benchmarks.Common;
using Microsoft.Extensions.Logging;

namespace Keryx.Benchmarks.ReferencedShapes.Handlers;

/// <summary>
///     <see cref="PublicStaticShape" /> with internal handler classes: the referencing host cannot name them, so its pipeline context
///     constructs each through an <c>[UnsafeAccessor]</c> constructor accessor, holds it as <c>object</c> and calls its <c>InvokeAsync</c>
///     through a method accessor.
/// </summary>
public static partial class InternalStaticShape
{
    public sealed record TypicalPing(int Id) : IRequest<Pong>;

    public sealed record TypicalPinged1(int Id) : INotification;

    public sealed record TypicalPinged5(int Id) : INotification;

    internal partial class TypicalPingHandler
    {
        [Behavior(typeof(LoggingBehavior))]
        [Behavior(typeof(ValidationBehavior))]
        private static ValueTask<Pong> Handle(TypicalPing request, IPongRepository repository)
        {
            Probe.Hit();
            var name = repository.FindName(request.Id) ?? throw new KeyNotFoundException($"No pong with id {request.Id}.");
            return new(new Pong(request.Id, name));
        }
    }

    /// <summary>The real-world validator's rule (<see cref="PongCatalog.CheckId" />), for this shape's <see cref="TypicalPing" />.</summary>
    public sealed class TypicalPingValidator : IValidator<TypicalPing>
    {
        public string? Validate(TypicalPing instance)
        {
            Probe.Hit();
            return PongCatalog.CheckId(instance.Id);
        }
    }

    internal partial class TypicalPinged1Handler
    {
        private static ValueTask Handle(TypicalPinged1 notification, IPongRepository repository, ILogger<TypicalPinged1> logger) =>
            PingedWork.Lookup(notification.Id, repository, logger);
    }

    internal partial class TypicalPinged5HandlerA
    {
        private static ValueTask Handle(TypicalPinged5 notification, IPongRepository repository, ILogger<TypicalPinged5> logger) =>
            PingedWork.Lookup(notification.Id, repository, logger);
    }

    internal partial class TypicalPinged5HandlerB
    {
        private static ValueTask Handle(TypicalPinged5 notification, IPongRepository repository, ILogger<TypicalPinged5> logger) =>
            PingedWork.Lookup(notification.Id, repository, logger);
    }

    internal partial class TypicalPinged5HandlerC
    {
        private static ValueTask Handle(TypicalPinged5 notification, IPongRepository repository, ILogger<TypicalPinged5> logger) =>
            PingedWork.Lookup(notification.Id, repository, logger);
    }

    internal partial class TypicalPinged5HandlerD
    {
        private static ValueTask Handle(TypicalPinged5 notification, IPongRepository repository, ILogger<TypicalPinged5> logger) =>
            PingedWork.Lookup(notification.Id, repository, logger);
    }

    internal partial class TypicalPinged5HandlerE
    {
        private static ValueTask Handle(TypicalPinged5 notification, IPongRepository repository, ILogger<TypicalPinged5> logger) =>
            PingedWork.Lookup(notification.Id, repository, logger);
    }
}
