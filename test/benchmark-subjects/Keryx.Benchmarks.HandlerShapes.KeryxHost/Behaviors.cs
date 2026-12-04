using System.ComponentModel.DataAnnotations;
using Keryx.Benchmarks.Common;
using Microsoft.Extensions.Logging;

namespace Keryx.Benchmarks.HandlerShapes.KeryxHost;

// The handler-shape scenarios (owner decisions 81 and 83; ADR 0001, Benchmarks): the real-world scenarios RealWorldBehaviors,
// RealWorldBehaviorsScopePerRequest and RealWorldPublish1/5ScopePerRequest with the handlers written in each shape Keryx accepts, one class
// per shape (StaticShape.cs, ContainerShape.cs, InstanceShape.cs and their Async variants) with the same type names in each, so the
// logging behavior's messages (which carry Type.Name, MessageName<T>) cost the same in every shape. The work and the behaviors are the
// real-world scenarios' (Keryx.Benchmarks.KeryxHost's RealWorld.cs and RealWorldPublish.cs), so the rows compare only the shapes.

/// <summary>
///     Keryx.Benchmarks.KeryxHost's request logging behavior (RealWorld.cs), unchanged: logs before and after the rest of the pipeline through
///     the request's <see cref="ILogger{TCategoryName}" />.
/// </summary>
[RequestBehavior]
[BehaviorOrder(Phase.Observability)]
public static partial class LoggingBehavior
{
    // It logs the response, so Keryx cannot write its method for requests with no response (KRX028), and no benchmark sends one through it.
#pragma warning disable KRX028
    public static async ValueTask<TResponse> Handle<TRequest, TResponse, TNext>(
#pragma warning restore KRX028
        TRequest request,
        TNext next,
        ILogger<TRequest> logger,
        CancellationToken cancellationToken
    )
        where TRequest : IRequest<TResponse>
        where TNext : struct, INext<TResponse>
    {
        Probe.Hit();
        RequestLog.Handling(logger, MessageName<TRequest>.Value);
        var response = await next.InvokeAsync(cancellationToken).ConfigureAwait(false);
        RequestLog.Handled(logger, MessageName<TRequest>.Value, response);
        return response;
    }
}

/// <summary>
///     Keryx.Benchmarks.KeryxHost's validation behavior (RealWorld.cs), unchanged: runs the request's <see cref="IValidator{T}" /> and throws
///     when it reports an error.
/// </summary>
[RequestBehavior]
[BehaviorOrder(Phase.Validation)]
public static partial class ValidationBehavior
{
    public static ValueTask<TResponse> Handle<TRequest, TResponse, TNext>(
        TRequest request,
        TNext next,
        IValidator<TRequest> validator,
        CancellationToken cancellationToken
    )
        where TRequest : IRequest<TResponse>
        where TNext : struct, INext<TResponse>
    {
        Probe.Hit();
        if (validator.Validate(request) is { } error)
        {
            throw new ValidationException(error);
        }

        return next.InvokeAsync(cancellationToken);
    }
}
