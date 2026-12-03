using Keryx.Benchmarks.Common;
using Microsoft.Extensions.Logging;

namespace Keryx.Benchmarks.HandlerShapes.KeryxHost;

/// <summary>
///     Today's shape, the one the real-world scenarios use (Keryx.Benchmarks.KeryxHost's RealWorld.cs and RealWorldPublish.cs): a static
///     <c>Handle</c> with injected parameters in a non-static handler class, called through the class's static entry (owner decision 44).
///     The baseline of every handler-shape scenario.
/// </summary>
public static partial class StaticShape
{
    public sealed record TypicalPing(int Id) : IRequest<Pong>;

    public sealed record TypicalPinged1(int Id) : INotification;

    public sealed record TypicalPinged5(int Id) : INotification;

    public partial class TypicalPingHandler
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

    public partial class TypicalPinged1Handler
    {
        private static ValueTask Handle(TypicalPinged1 notification, IPongRepository repository, ILogger<TypicalPinged1> logger) =>
            PingedWork.Lookup(notification.Id, repository, logger);
    }

    public partial class TypicalPinged5HandlerA
    {
        private static ValueTask Handle(TypicalPinged5 notification, IPongRepository repository, ILogger<TypicalPinged5> logger) =>
            PingedWork.Lookup(notification.Id, repository, logger);
    }

    public partial class TypicalPinged5HandlerB
    {
        private static ValueTask Handle(TypicalPinged5 notification, IPongRepository repository, ILogger<TypicalPinged5> logger) =>
            PingedWork.Lookup(notification.Id, repository, logger);
    }

    public partial class TypicalPinged5HandlerC
    {
        private static ValueTask Handle(TypicalPinged5 notification, IPongRepository repository, ILogger<TypicalPinged5> logger) =>
            PingedWork.Lookup(notification.Id, repository, logger);
    }

    public partial class TypicalPinged5HandlerD
    {
        private static ValueTask Handle(TypicalPinged5 notification, IPongRepository repository, ILogger<TypicalPinged5> logger) =>
            PingedWork.Lookup(notification.Id, repository, logger);
    }

    public partial class TypicalPinged5HandlerE
    {
        private static ValueTask Handle(TypicalPinged5 notification, IPongRepository repository, ILogger<TypicalPinged5> logger) =>
            PingedWork.Lookup(notification.Id, repository, logger);
    }
}
