using Keryx.Benchmarks.Common;
using Microsoft.Extensions.DependencyInjection;

namespace Keryx.Benchmarks.ReferencedShapes.Handlers;

/// <summary>
///     Registers what this library's handlers and behaviors resolve: the real-world services and each shape's scoped validator (as
///     Keryx.Benchmarks.KeryxHost registers TypicalPing's). Keryx registers no handler (owner decisions 42 and 73).
/// </summary>
public static class ReferencedShapesServices
{
    public static IServiceCollection AddReferencedShapesServices(this IServiceCollection services)
    {
        services.AddRealWorldServices();
        services.AddScoped<IValidator<PublicStaticShape.TypicalPing>, PublicStaticShape.TypicalPingValidator>();
        services.AddScoped<IValidator<InternalStaticShape.TypicalPing>, InternalStaticShape.TypicalPingValidator>();
        services.AddScoped<IValidator<PublicInstanceShape.TypicalPing>, PublicInstanceShape.TypicalPingValidator>();
        services.AddScoped<IValidator<InternalInstanceShape.TypicalPing>, InternalInstanceShape.TypicalPingValidator>();
        return services;
    }
}
