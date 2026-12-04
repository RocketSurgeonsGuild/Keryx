using Keryx.Benchmarks.Common;
using Microsoft.Extensions.Logging;

namespace Keryx.Benchmarks.ReferencedShapes.Handlers;

/// <summary>
///     A static <c>Handle</c> with injected parameters in a public non-static handler class, the baseline of every referenced-handler-shape
///     scenario: the referencing host's pipeline context constructs the class with <c>new</c> and calls its <c>InvokeAsync</c> (owner
///     decision 42).
/// </summary>
public static partial class PublicStaticShape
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
