using Keryx.Benchmarks.Common;
using Microsoft.Extensions.Logging;

namespace Keryx.Benchmarks.ReferencedShapes.Handlers;

/// <summary>
///     <see cref="PublicInstanceShape" /> with internal handler classes: the referencing host constructs and calls each through
///     <c>[UnsafeAccessor]</c> methods and holds it as <c>object</c>.
/// </summary>
public static partial class InternalInstanceShape
{
    public sealed record TypicalPing(int Id) : IRequest<Pong>;

    public sealed record TypicalPinged1(int Id) : INotification;

    public sealed record TypicalPinged5(int Id) : INotification;

    internal sealed partial class TypicalPingHandler(IPongRepository repository)
    {
        [Behavior(typeof(LoggingBehavior))]
        [Behavior(typeof(ValidationBehavior))]
        private ValueTask<Pong> Handle(TypicalPing request)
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

    internal sealed partial class TypicalPinged1Handler(IPongRepository repository, ILogger<TypicalPinged1> logger)
    {
        private ValueTask Handle(TypicalPinged1 notification) =>
            PingedWork.Lookup(notification.Id, repository, logger);
    }

    internal sealed partial class TypicalPinged5HandlerA(IPongRepository repository, ILogger<TypicalPinged5> logger)
    {
        private ValueTask Handle(TypicalPinged5 notification) =>
            PingedWork.Lookup(notification.Id, repository, logger);
    }

    internal sealed partial class TypicalPinged5HandlerB(IPongRepository repository, ILogger<TypicalPinged5> logger)
    {
        private ValueTask Handle(TypicalPinged5 notification) =>
            PingedWork.Lookup(notification.Id, repository, logger);
    }

    internal sealed partial class TypicalPinged5HandlerC(IPongRepository repository, ILogger<TypicalPinged5> logger)
    {
        private ValueTask Handle(TypicalPinged5 notification) =>
            PingedWork.Lookup(notification.Id, repository, logger);
    }

    internal sealed partial class TypicalPinged5HandlerD(IPongRepository repository, ILogger<TypicalPinged5> logger)
    {
        private ValueTask Handle(TypicalPinged5 notification) =>
            PingedWork.Lookup(notification.Id, repository, logger);
    }

    internal sealed partial class TypicalPinged5HandlerE(IPongRepository repository, ILogger<TypicalPinged5> logger)
    {
        private ValueTask Handle(TypicalPinged5 notification) =>
            PingedWork.Lookup(notification.Id, repository, logger);
    }
}
