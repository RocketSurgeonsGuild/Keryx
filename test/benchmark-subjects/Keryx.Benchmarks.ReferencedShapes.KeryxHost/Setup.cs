using Keryx.Benchmarks.ReferencedShapes.Handlers;
using Microsoft.Extensions.DependencyInjection;

namespace Keryx.Benchmarks.ReferencedShapes.KeryxHost;

/// <summary>Registers this host's generated mediator and the services the handler library's handlers and behaviors resolve.</summary>
public static class KeryxReferencedShapesSetup
{
    public static IServiceCollection AddKeryxReferencedShapesBenchmarks(this IServiceCollection services) =>
        services.AddReferencedShapesServices().AddKeryx();
}
