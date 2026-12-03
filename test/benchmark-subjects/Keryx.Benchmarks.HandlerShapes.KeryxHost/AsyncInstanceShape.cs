using Keryx.Benchmarks.Common;
using Microsoft.Extensions.Logging;

namespace Keryx.Benchmarks.HandlerShapes.KeryxHost;

/// <summary>
///     <see cref="InstanceShape" /> with an async <c>Handle</c> that awaits the repository lookup (<see cref="ShapeWork.FindNameAsync" />,
///     which completes synchronously).
/// </summary>
public static partial class AsyncInstanceShape
{
    public sealed record TypicalPing(int Id) : IRequest<Pong>;

    public sealed record TypicalPinged1(int Id) : INotification;

    public sealed record TypicalPinged5(int Id) : INotification;

    public sealed partial class TypicalPingHandler(IPongRepository repository)
    {
        [Behavior(typeof(LoggingBehavior))]
        [Behavior(typeof(ValidationBehavior))]
        private async ValueTask<Pong> Handle(TypicalPing request)
        {
            Probe.Hit();
            var name = await repository.FindNameAsync(request.Id).ConfigureAwait(false)
             ?? throw new KeyNotFoundException($"No pong with id {request.Id}.");
            return new Pong(request.Id, name);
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

    public sealed partial class TypicalPinged1Handler(IPongRepository repository, ILogger<TypicalPinged1> logger)
    {
        private async ValueTask Handle(TypicalPinged1 notification) =>
            ShapeWork.Logged(notification.Id, await repository.FindNameAsync(notification.Id).ConfigureAwait(false), logger);
    }

    public sealed partial class TypicalPinged5HandlerA(IPongRepository repository, ILogger<TypicalPinged5> logger)
    {
        private async ValueTask Handle(TypicalPinged5 notification) =>
            ShapeWork.Logged(notification.Id, await repository.FindNameAsync(notification.Id).ConfigureAwait(false), logger);
    }

    public sealed partial class TypicalPinged5HandlerB(IPongRepository repository, ILogger<TypicalPinged5> logger)
    {
        private async ValueTask Handle(TypicalPinged5 notification) =>
            ShapeWork.Logged(notification.Id, await repository.FindNameAsync(notification.Id).ConfigureAwait(false), logger);
    }

    public sealed partial class TypicalPinged5HandlerC(IPongRepository repository, ILogger<TypicalPinged5> logger)
    {
        private async ValueTask Handle(TypicalPinged5 notification) =>
            ShapeWork.Logged(notification.Id, await repository.FindNameAsync(notification.Id).ConfigureAwait(false), logger);
    }

    public sealed partial class TypicalPinged5HandlerD(IPongRepository repository, ILogger<TypicalPinged5> logger)
    {
        private async ValueTask Handle(TypicalPinged5 notification) =>
            ShapeWork.Logged(notification.Id, await repository.FindNameAsync(notification.Id).ConfigureAwait(false), logger);
    }

    public sealed partial class TypicalPinged5HandlerE(IPongRepository repository, ILogger<TypicalPinged5> logger)
    {
        private async ValueTask Handle(TypicalPinged5 notification) =>
            ShapeWork.Logged(notification.Id, await repository.FindNameAsync(notification.Id).ConfigureAwait(false), logger);
    }
}
