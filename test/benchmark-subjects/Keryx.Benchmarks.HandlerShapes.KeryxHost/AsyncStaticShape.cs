using Keryx.Benchmarks.Common;
using Microsoft.Extensions.Logging;

namespace Keryx.Benchmarks.HandlerShapes.KeryxHost;

/// <summary>
///     <see cref="StaticShape" /> with an async <c>Handle</c> that awaits the repository lookup (<see cref="ShapeWork.FindNameAsync" />,
///     which completes synchronously), so the rows show the shape's path for an async handler without a thread-pool hop.
/// </summary>
public static partial class AsyncStaticShape
{
    public sealed record TypicalPing(int Id) : IRequest<Pong>;

    public sealed record TypicalPinged1(int Id) : INotification;

    public sealed record TypicalPinged5(int Id) : INotification;

    public partial class TypicalPingHandler
    {
        [Behavior(typeof(LoggingBehavior))]
        [Behavior(typeof(ValidationBehavior))]
        private static async ValueTask<Pong> Handle(TypicalPing request, IPongRepository repository)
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

    public partial class TypicalPinged1Handler
    {
        private static async ValueTask Handle(TypicalPinged1 notification, IPongRepository repository, ILogger<TypicalPinged1> logger) =>
            ShapeWork.Logged(notification.Id, await repository.FindNameAsync(notification.Id).ConfigureAwait(false), logger);
    }

    public partial class TypicalPinged5HandlerA
    {
        private static async ValueTask Handle(TypicalPinged5 notification, IPongRepository repository, ILogger<TypicalPinged5> logger) =>
            ShapeWork.Logged(notification.Id, await repository.FindNameAsync(notification.Id).ConfigureAwait(false), logger);
    }

    public partial class TypicalPinged5HandlerB
    {
        private static async ValueTask Handle(TypicalPinged5 notification, IPongRepository repository, ILogger<TypicalPinged5> logger) =>
            ShapeWork.Logged(notification.Id, await repository.FindNameAsync(notification.Id).ConfigureAwait(false), logger);
    }

    public partial class TypicalPinged5HandlerC
    {
        private static async ValueTask Handle(TypicalPinged5 notification, IPongRepository repository, ILogger<TypicalPinged5> logger) =>
            ShapeWork.Logged(notification.Id, await repository.FindNameAsync(notification.Id).ConfigureAwait(false), logger);
    }

    public partial class TypicalPinged5HandlerD
    {
        private static async ValueTask Handle(TypicalPinged5 notification, IPongRepository repository, ILogger<TypicalPinged5> logger) =>
            ShapeWork.Logged(notification.Id, await repository.FindNameAsync(notification.Id).ConfigureAwait(false), logger);
    }

    public partial class TypicalPinged5HandlerE
    {
        private static async ValueTask Handle(TypicalPinged5 notification, IPongRepository repository, ILogger<TypicalPinged5> logger) =>
            ShapeWork.Logged(notification.Id, await repository.FindNameAsync(notification.Id).ConfigureAwait(false), logger);
    }
}
