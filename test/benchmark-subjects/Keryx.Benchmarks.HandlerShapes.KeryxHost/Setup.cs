using Keryx.Benchmarks.Common;
using Microsoft.Extensions.DependencyInjection;

namespace Keryx.Benchmarks.HandlerShapes.KeryxHost;

/// <summary>
///     Registers this host's generated mediator, the real-world services and each shape's scoped validator (as Keryx.Benchmarks.KeryxHost
///     registers TypicalPing's). Behaviors are static and need no registration; Keryx registers no handler (owner decisions 42 and 73).
/// </summary>
public static class KeryxHandlerShapesSetup
{
    public static IServiceCollection AddKeryxHandlerShapesBenchmarks(this IServiceCollection services)
    {
        services.AddRealWorldServices();
        services.AddScoped<IValidator<StaticShape.TypicalPing>, StaticShape.TypicalPingValidator>();
        services.AddScoped<IValidator<ContainerShape.TypicalPing>, ContainerShape.TypicalPingValidator>();
        services.AddScoped<IValidator<InstanceShape.TypicalPing>, InstanceShape.TypicalPingValidator>();
        services.AddScoped<IValidator<AsyncStaticShape.TypicalPing>, AsyncStaticShape.TypicalPingValidator>();
        services.AddScoped<IValidator<AsyncContainerShape.TypicalPing>, AsyncContainerShape.TypicalPingValidator>();
        services.AddScoped<IValidator<AsyncInstanceShape.TypicalPing>, AsyncInstanceShape.TypicalPingValidator>();
        return services.AddKeryx();
    }
}
