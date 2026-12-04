// The referenced-handler-shape scenarios: RealWorldBehaviors, RealWorldBehaviorsScopePerRequest and RealWorldPublish1/5ScopePerRequest with
// Keryx's handlers in a library the host references (test/benchmark-subjects/Keryx.Benchmarks.ReferencedShapes.Handlers), from a Keryx host
// of their own that has no handlers itself (Keryx.Benchmarks.ReferencedShapes.KeryxHost). They measure what it costs a host to reach an
// internal handler class of another assembly through [UnsafeAccessor] methods instead of naming it: "PublicStatic" is a static Handle with
// injected parameters in a public handler class, which the host's pipeline context constructs with new and calls directly (owner decision
// 42), the baseline; "InternalStatic" is the same handler in an internal class, constructed and called through unsafe accessors and held as
// object; "PublicInstance" and "InternalInstance" are the same pair for an instance handler class with constructor injection (decisions 72
// and 73). Each shape's types are nested in a class of their own and have the same names, so the logging behavior's messages cost the same
// in every shape; the work and the behaviors are the real-world scenarios'. Keryx only.
//
// Each class has two categories, each with its PublicStatic row as the baseline: Typed (the host's typed overloads, the primary comparison)
// and Generic (IMediator). The host's generic dispatch tests the types in the order of their full names, so the shapes sit at different
// positions there: Send (TypicalPing) matches InternalInstance at the 1st test, InternalStatic 2nd, PublicInstance 3rd and PublicStatic 4th;
// Publish matches TypicalPinged1 at InternalInstance 1st, InternalStatic 3rd, PublicInstance 5th and PublicStatic 7th, and TypicalPinged5 one
// test later. Read the accessors' cost from the Typed rows.
using BenchmarkDotNet.Attributes;
using Keryx.Benchmarks.Common;
using Microsoft.Extensions.DependencyInjection;
using RS = Keryx.Benchmarks.ReferencedShapes.Handlers;
using RS_Host = Keryx.Benchmarks.ReferencedShapes.KeryxHost;

namespace Keryx.Benchmarks.Comparison;

/// <summary>
///     The base of the referenced-handler-shape scenarios: <see cref="Subjects" /> builds the referenced-shape host's container
///     (<see cref="Subjects.ReferencedShapes" />) only for these scenarios, and this class copies its mediators and scope factory into
///     fields, as <see cref="HandlerShapeBenchmark" /> does for the handler-shape host.
/// </summary>
public abstract class ReferencedShapeBenchmark : ComparisonBenchmark
{
    /// <summary>The category of the rows that call the host's typed overloads, the primary comparison.</summary>
    internal const string Typed = "Typed";

    /// <summary>The category of the rows that call <see cref="IMediator" />, whose dispatch position differs by shape.</summary>
    internal const string Generic = "Generic";

    private protected RS_Host.KeryxMediator ReferencedTyped = null!;
    private protected IMediator ReferencedGeneric = null!;
    private protected IServiceScopeFactory ReferencedScopes = null!;

    private protected sealed override void Resolve(Subjects subjects)
    {
        var shapes = subjects.ReferencedShapes(RS_Host.KeryxReferencedShapesSetup.AddKeryxReferencedShapesBenchmarks(new ServiceCollection()));
        ReferencedTyped = shapes.GetRequiredService<RS_Host.KeryxMediator>();
        ReferencedGeneric = shapes.GetRequiredService<IMediator>();
        ReferencedScopes = subjects.Scopes(Library.KeryxReferencedShapes);
    }
}

/// <summary>
///     <see cref="RealWorldBehaviors" /> (a logging and a validation behavior around a handler that injects the scoped repository, from the
///     long-lived scope) with Keryx's handler in a referenced library, in public and in internal handler classes: the steady-state cost of
///     calling <c>InvokeAsync</c> through an unsafe accessor.
/// </summary>
[Expect(Result = PongCatalog.BenchmarkId, Name = PongCatalog.BenchmarkName, Hits = 7)]
public class ReferencedShapesBehaviors : ReferencedShapeBenchmark
{
    private readonly RS.PublicStaticShape.TypicalPing _publicStatic = new(PongCatalog.BenchmarkId);
    private readonly RS.InternalStaticShape.TypicalPing _internalStatic = new(PongCatalog.BenchmarkId);
    private readonly RS.PublicInstanceShape.TypicalPing _publicInstance = new(PongCatalog.BenchmarkId);
    private readonly RS.InternalInstanceShape.TypicalPing _internalInstance = new(PongCatalog.BenchmarkId);

    [Benchmark(Baseline = true)]
    [BenchmarkCategory(Typed)]
    public ValueTask<Pong> Keryx_Typed_PublicStatic() => ReferencedTyped.Send(_publicStatic);

    [Benchmark]
    [BenchmarkCategory(Typed)]
    public ValueTask<Pong> Keryx_Typed_InternalStatic() => ReferencedTyped.Send(_internalStatic);

    [Benchmark]
    [BenchmarkCategory(Typed)]
    public ValueTask<Pong> Keryx_Typed_PublicInstance() => ReferencedTyped.Send(_publicInstance);

    [Benchmark]
    [BenchmarkCategory(Typed)]
    public ValueTask<Pong> Keryx_Typed_InternalInstance() => ReferencedTyped.Send(_internalInstance);

    [Benchmark(Baseline = true)]
    [BenchmarkCategory(Generic)]
    public ValueTask<Pong> Keryx_Generic_PublicStatic() => ReferencedGeneric.Send(_publicStatic);

    [Benchmark]
    [BenchmarkCategory(Generic)]
    public ValueTask<Pong> Keryx_Generic_InternalStatic() => ReferencedGeneric.Send(_internalStatic);

    [Benchmark]
    [BenchmarkCategory(Generic)]
    public ValueTask<Pong> Keryx_Generic_PublicInstance() => ReferencedGeneric.Send(_publicInstance);

    [Benchmark]
    [BenchmarkCategory(Generic)]
    public ValueTask<Pong> Keryx_Generic_InternalInstance() => ReferencedGeneric.Send(_internalInstance);
}

/// <summary>
///     <see cref="RealWorldBehaviorsScopePerRequest" /> (create a scope, resolve the entry point, send, dispose) with Keryx's handler in a
///     referenced library: the first call in each scope also creates the pipeline context, which constructs the handler, with <c>new</c> or
///     through its constructor accessor.
/// </summary>
[Expect(Result = PongCatalog.BenchmarkId, Name = PongCatalog.BenchmarkName, Hits = 7)]
public class ReferencedShapesBehaviorsScopePerRequest : ReferencedShapeBenchmark
{
    private readonly RS.PublicStaticShape.TypicalPing _publicStatic = new(PongCatalog.BenchmarkId);
    private readonly RS.InternalStaticShape.TypicalPing _internalStatic = new(PongCatalog.BenchmarkId);
    private readonly RS.PublicInstanceShape.TypicalPing _publicInstance = new(PongCatalog.BenchmarkId);
    private readonly RS.InternalInstanceShape.TypicalPing _internalInstance = new(PongCatalog.BenchmarkId);

    [Benchmark(Baseline = true)]
    [BenchmarkCategory(Typed)]
    public async ValueTask<Pong> Keryx_Typed_PublicStatic()
    {
        using var scope = ReferencedScopes.CreateScope();
        return await scope.ServiceProvider.GetRequiredService<RS_Host.KeryxMediator>().Send(_publicStatic);
    }

    [Benchmark]
    [BenchmarkCategory(Typed)]
    public async ValueTask<Pong> Keryx_Typed_InternalStatic()
    {
        using var scope = ReferencedScopes.CreateScope();
        return await scope.ServiceProvider.GetRequiredService<RS_Host.KeryxMediator>().Send(_internalStatic);
    }

    [Benchmark]
    [BenchmarkCategory(Typed)]
    public async ValueTask<Pong> Keryx_Typed_PublicInstance()
    {
        using var scope = ReferencedScopes.CreateScope();
        return await scope.ServiceProvider.GetRequiredService<RS_Host.KeryxMediator>().Send(_publicInstance);
    }

    [Benchmark]
    [BenchmarkCategory(Typed)]
    public async ValueTask<Pong> Keryx_Typed_InternalInstance()
    {
        using var scope = ReferencedScopes.CreateScope();
        return await scope.ServiceProvider.GetRequiredService<RS_Host.KeryxMediator>().Send(_internalInstance);
    }

    [Benchmark(Baseline = true)]
    [BenchmarkCategory(Generic)]
    public async ValueTask<Pong> Keryx_Generic_PublicStatic()
    {
        using var scope = ReferencedScopes.CreateScope();
        return await scope.ServiceProvider.GetRequiredService<IMediator>().Send(_publicStatic);
    }

    [Benchmark]
    [BenchmarkCategory(Generic)]
    public async ValueTask<Pong> Keryx_Generic_InternalStatic()
    {
        using var scope = ReferencedScopes.CreateScope();
        return await scope.ServiceProvider.GetRequiredService<IMediator>().Send(_internalStatic);
    }

    [Benchmark]
    [BenchmarkCategory(Generic)]
    public async ValueTask<Pong> Keryx_Generic_PublicInstance()
    {
        using var scope = ReferencedScopes.CreateScope();
        return await scope.ServiceProvider.GetRequiredService<IMediator>().Send(_publicInstance);
    }

    [Benchmark]
    [BenchmarkCategory(Generic)]
    public async ValueTask<Pong> Keryx_Generic_InternalInstance()
    {
        using var scope = ReferencedScopes.CreateScope();
        return await scope.ServiceProvider.GetRequiredService<IMediator>().Send(_internalInstance);
    }
}

/// <summary>
///     <see cref="RealWorldPublish1ScopePerRequest" /> (create a scope, resolve the entry point, publish to 1 handler that looks the pong up
///     in the scoped repository and logs it, dispose) with Keryx's handler in a referenced library.
/// </summary>
[Expect(Hits = 3)]
public class ReferencedShapesPublish1ScopePerRequest : ReferencedShapeBenchmark
{
    private readonly RS.PublicStaticShape.TypicalPinged1 _publicStatic = new(PongCatalog.BenchmarkId);
    private readonly RS.InternalStaticShape.TypicalPinged1 _internalStatic = new(PongCatalog.BenchmarkId);
    private readonly RS.PublicInstanceShape.TypicalPinged1 _publicInstance = new(PongCatalog.BenchmarkId);
    private readonly RS.InternalInstanceShape.TypicalPinged1 _internalInstance = new(PongCatalog.BenchmarkId);

    [Benchmark(Baseline = true)]
    [BenchmarkCategory(Typed)]
    public async ValueTask Keryx_Typed_PublicStatic()
    {
        using var scope = ReferencedScopes.CreateScope();
        await scope.ServiceProvider.GetRequiredService<RS_Host.KeryxMediator>().Publish(_publicStatic);
    }

    [Benchmark]
    [BenchmarkCategory(Typed)]
    public async ValueTask Keryx_Typed_InternalStatic()
    {
        using var scope = ReferencedScopes.CreateScope();
        await scope.ServiceProvider.GetRequiredService<RS_Host.KeryxMediator>().Publish(_internalStatic);
    }

    [Benchmark]
    [BenchmarkCategory(Typed)]
    public async ValueTask Keryx_Typed_PublicInstance()
    {
        using var scope = ReferencedScopes.CreateScope();
        await scope.ServiceProvider.GetRequiredService<RS_Host.KeryxMediator>().Publish(_publicInstance);
    }

    [Benchmark]
    [BenchmarkCategory(Typed)]
    public async ValueTask Keryx_Typed_InternalInstance()
    {
        using var scope = ReferencedScopes.CreateScope();
        await scope.ServiceProvider.GetRequiredService<RS_Host.KeryxMediator>().Publish(_internalInstance);
    }

    [Benchmark(Baseline = true)]
    [BenchmarkCategory(Generic)]
    public async ValueTask Keryx_Generic_PublicStatic()
    {
        using var scope = ReferencedScopes.CreateScope();
        await scope.ServiceProvider.GetRequiredService<IMediator>().Publish(_publicStatic);
    }

    [Benchmark]
    [BenchmarkCategory(Generic)]
    public async ValueTask Keryx_Generic_InternalStatic()
    {
        using var scope = ReferencedScopes.CreateScope();
        await scope.ServiceProvider.GetRequiredService<IMediator>().Publish(_internalStatic);
    }

    [Benchmark]
    [BenchmarkCategory(Generic)]
    public async ValueTask Keryx_Generic_PublicInstance()
    {
        using var scope = ReferencedScopes.CreateScope();
        await scope.ServiceProvider.GetRequiredService<IMediator>().Publish(_publicInstance);
    }

    [Benchmark]
    [BenchmarkCategory(Generic)]
    public async ValueTask Keryx_Generic_InternalInstance()
    {
        using var scope = ReferencedScopes.CreateScope();
        await scope.ServiceProvider.GetRequiredService<IMediator>().Publish(_internalInstance);
    }
}

/// <summary>
///     <see cref="RealWorldPublish5ScopePerRequest" /> (create a scope, resolve the entry point, publish to 5 handlers that look the pong up
///     in the scoped repository and log it, dispose) with Keryx's handlers in a referenced library: five constructions and five calls
///     through accessors per scope in the internal rows.
/// </summary>
[Expect(Hits = 15)]
public class ReferencedShapesPublish5ScopePerRequest : ReferencedShapeBenchmark
{
    private readonly RS.PublicStaticShape.TypicalPinged5 _publicStatic = new(PongCatalog.BenchmarkId);
    private readonly RS.InternalStaticShape.TypicalPinged5 _internalStatic = new(PongCatalog.BenchmarkId);
    private readonly RS.PublicInstanceShape.TypicalPinged5 _publicInstance = new(PongCatalog.BenchmarkId);
    private readonly RS.InternalInstanceShape.TypicalPinged5 _internalInstance = new(PongCatalog.BenchmarkId);

    [Benchmark(Baseline = true)]
    [BenchmarkCategory(Typed)]
    public async ValueTask Keryx_Typed_PublicStatic()
    {
        using var scope = ReferencedScopes.CreateScope();
        await scope.ServiceProvider.GetRequiredService<RS_Host.KeryxMediator>().Publish(_publicStatic);
    }

    [Benchmark]
    [BenchmarkCategory(Typed)]
    public async ValueTask Keryx_Typed_InternalStatic()
    {
        using var scope = ReferencedScopes.CreateScope();
        await scope.ServiceProvider.GetRequiredService<RS_Host.KeryxMediator>().Publish(_internalStatic);
    }

    [Benchmark]
    [BenchmarkCategory(Typed)]
    public async ValueTask Keryx_Typed_PublicInstance()
    {
        using var scope = ReferencedScopes.CreateScope();
        await scope.ServiceProvider.GetRequiredService<RS_Host.KeryxMediator>().Publish(_publicInstance);
    }

    [Benchmark]
    [BenchmarkCategory(Typed)]
    public async ValueTask Keryx_Typed_InternalInstance()
    {
        using var scope = ReferencedScopes.CreateScope();
        await scope.ServiceProvider.GetRequiredService<RS_Host.KeryxMediator>().Publish(_internalInstance);
    }

    [Benchmark(Baseline = true)]
    [BenchmarkCategory(Generic)]
    public async ValueTask Keryx_Generic_PublicStatic()
    {
        using var scope = ReferencedScopes.CreateScope();
        await scope.ServiceProvider.GetRequiredService<IMediator>().Publish(_publicStatic);
    }

    [Benchmark]
    [BenchmarkCategory(Generic)]
    public async ValueTask Keryx_Generic_InternalStatic()
    {
        using var scope = ReferencedScopes.CreateScope();
        await scope.ServiceProvider.GetRequiredService<IMediator>().Publish(_internalStatic);
    }

    [Benchmark]
    [BenchmarkCategory(Generic)]
    public async ValueTask Keryx_Generic_PublicInstance()
    {
        using var scope = ReferencedScopes.CreateScope();
        await scope.ServiceProvider.GetRequiredService<IMediator>().Publish(_publicInstance);
    }

    [Benchmark]
    [BenchmarkCategory(Generic)]
    public async ValueTask Keryx_Generic_InternalInstance()
    {
        using var scope = ReferencedScopes.CreateScope();
        await scope.ServiceProvider.GetRequiredService<IMediator>().Publish(_internalInstance);
    }
}
