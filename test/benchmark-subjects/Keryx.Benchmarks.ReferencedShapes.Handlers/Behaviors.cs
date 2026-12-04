using System.ComponentModel.DataAnnotations;
using Keryx.Benchmarks.Common;
using Microsoft.Extensions.Logging;

namespace Keryx.Benchmarks.ReferencedShapes.Handlers;

// The referenced-handler-shape scenarios (Comparison/ReferencedShapeBenchmarks.cs): the real-world scenarios RealWorldBehaviors,
// RealWorldBehaviorsScopePerRequest and RealWorldPublish1/5ScopePerRequest with the handlers in a library a host references, one class per
// shape (PublicStaticShape.cs, InternalStaticShape.cs, PublicInstanceShape.cs, InternalInstanceShape.cs) with the same type names in each.
// The work and the behaviors are the real-world scenarios' (Keryx.Benchmarks.KeryxHost's RealWorld.cs and RealWorldPublish.cs), so the rows
// compare only how the host reaches the handler class: by name, or through unsafe accessors.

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
