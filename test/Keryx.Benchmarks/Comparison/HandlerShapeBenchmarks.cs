// The handler-shape scenarios (ADR 0001, Benchmarks; owner decisions 81 and 83): RealWorldBehaviors, RealWorldBehaviorsScopePerRequest and
// RealWorldPublish1/5ScopePerRequest with Keryx's handlers written in each shape Keryx accepts, from a Keryx host of their own
// (test/benchmark-subjects/Keryx.Benchmarks.HandlerShapes.KeryxHost), so they change nothing in Keryx.Benchmarks.KeryxHost, whose scope state
// and dispatch the real-world classes measure. "Static" is today's shape, the one the real-world classes measure (a static Handle with
// injected parameters in a non-static class), "Container" the same Handle in a static container class (owner decisions 69 and 70),
// "Instance" an instance handler class with constructor injection (decisions 69, 72 and 73), and each "Async" row the same shape with an
// async Handle that awaits a lookup that completes synchronously. Each shape's types are nested in a class of their own and have the same
// names (StaticShape.TypicalPing, ContainerShape.TypicalPing, ...), so the logging behavior's messages cost the same in every shape; the work
// and the behaviors are the real-world scenarios', so the rows compare only the shapes. Keryx only: the other libraries have one handler shape
// each, measured with the direct call in the real-world classes.
//
// Each class has two categories, each with its Static row as the baseline: Typed (the host's typed overloads, the primary comparison: every
// shape is one direct call) and Generic (IMediator). The host's generic dispatch tests the types in the order of their full names, so the
// shapes sit at different positions there (HandlerShapeBenchmark's remarks): Static is tested last, so a Generic row's ratio also carries the
// type tests between its shape's position and Static's. Read the shapes' cost from the Typed rows.
using BenchmarkDotNet.Attributes;
using Keryx.Benchmarks.Common;
using Microsoft.Extensions.DependencyInjection;
using KS = Keryx.Benchmarks.HandlerShapes.KeryxHost;

namespace Keryx.Benchmarks.Comparison;

/// <summary>
///     The base of the handler-shape scenarios: <see cref="Subjects" /> builds the handler-shape host's container
///     (<see cref="Subjects.HandlerShapes" />) only for these scenarios, and this class copies its mediators and scope factory into fields, as
///     <see cref="ComparisonBenchmark" /> does for the other subjects.
/// </summary>
/// <remarks>
///     The host's generic dispatch (a type-pattern switch for <c>Send</c>, type compares for <c>Publish</c>: 6 request and 12 notification
///     types, under <c>DispatchThreshold</c>) tests the types in the ordinal order of their full names, so each shape's
///     <see cref="IMediator" /> rows run a different number of tests before the match: <c>Send</c> (TypicalPing) matches AsyncContainer at
///     the 1st test, AsyncInstance 2nd, AsyncStatic 3rd, Container 4th, Instance 5th and Static 6th; <c>Publish</c> matches TypicalPinged1 at
///     AsyncContainer 1st, AsyncInstance 3rd, AsyncStatic 5th, Container 7th, Instance 9th and Static 11th, and TypicalPinged5 one test later.
/// </remarks>
public abstract class HandlerShapeBenchmark : ComparisonBenchmark
{
    /// <summary>The category of the rows that call the host's typed overloads, the primary comparison.</summary>
    internal const string Typed = "Typed";

    /// <summary>The category of the rows that call <see cref="IMediator" />, whose dispatch position differs by shape (see the remarks).</summary>
    internal const string Generic = "Generic";

    private protected KS.KeryxMediator ShapesTyped = null!;
    private protected IMediator ShapesGeneric = null!;
    private protected IServiceScopeFactory ShapesScopes = null!;

    private protected sealed override void Resolve(Subjects subjects)
    {
        var shapes = subjects.HandlerShapes(KS.KeryxHandlerShapesSetup.AddKeryxHandlerShapesBenchmarks(new ServiceCollection()));
        ShapesTyped = shapes.GetRequiredService<KS.KeryxMediator>();
        ShapesGeneric = shapes.GetRequiredService<IMediator>();
        ShapesScopes = subjects.Scopes(Library.KeryxHandlerShapes);
    }
}

/// <summary>
///     <see cref="RealWorldBehaviors" /> (a logging and a validation behavior around a handler that injects the scoped repository, from the
///     long-lived scope) with Keryx's handler in each shape.
/// </summary>
[Expect(Result = PongCatalog.BenchmarkId, Name = PongCatalog.BenchmarkName, Hits = 7)]
public class HandlerShapesBehaviors : HandlerShapeBenchmark
{
    private readonly KS.StaticShape.TypicalPing _static = new(PongCatalog.BenchmarkId);
    private readonly KS.ContainerShape.TypicalPing _container = new(PongCatalog.BenchmarkId);
    private readonly KS.InstanceShape.TypicalPing _instance = new(PongCatalog.BenchmarkId);
    private readonly KS.AsyncStaticShape.TypicalPing _asyncStatic = new(PongCatalog.BenchmarkId);
    private readonly KS.AsyncContainerShape.TypicalPing _asyncContainer = new(PongCatalog.BenchmarkId);
    private readonly KS.AsyncInstanceShape.TypicalPing _asyncInstance = new(PongCatalog.BenchmarkId);

    [Benchmark(Baseline = true)]
    [BenchmarkCategory(Typed)]
    public ValueTask<Pong> Keryx_Typed_Static() => ShapesTyped.Send(_static);

    [Benchmark]
    [BenchmarkCategory(Typed)]
    public ValueTask<Pong> Keryx_Typed_Container() => ShapesTyped.Send(_container);

    [Benchmark]
    [BenchmarkCategory(Typed)]
    public ValueTask<Pong> Keryx_Typed_Instance() => ShapesTyped.Send(_instance);

    [Benchmark]
    [BenchmarkCategory(Typed)]
    public ValueTask<Pong> Keryx_Typed_AsyncStatic() => ShapesTyped.Send(_asyncStatic);

    [Benchmark]
    [BenchmarkCategory(Typed)]
    public ValueTask<Pong> Keryx_Typed_AsyncContainer() => ShapesTyped.Send(_asyncContainer);

    [Benchmark]
    [BenchmarkCategory(Typed)]
    public ValueTask<Pong> Keryx_Typed_AsyncInstance() => ShapesTyped.Send(_asyncInstance);

    [Benchmark(Baseline = true)]
    [BenchmarkCategory(Generic)]
    public ValueTask<Pong> Keryx_Generic_Static() => ShapesGeneric.Send(_static);

    [Benchmark]
    [BenchmarkCategory(Generic)]
    public ValueTask<Pong> Keryx_Generic_Container() => ShapesGeneric.Send(_container);

    [Benchmark]
    [BenchmarkCategory(Generic)]
    public ValueTask<Pong> Keryx_Generic_Instance() => ShapesGeneric.Send(_instance);

    [Benchmark]
    [BenchmarkCategory(Generic)]
    public ValueTask<Pong> Keryx_Generic_AsyncStatic() => ShapesGeneric.Send(_asyncStatic);

    [Benchmark]
    [BenchmarkCategory(Generic)]
    public ValueTask<Pong> Keryx_Generic_AsyncContainer() => ShapesGeneric.Send(_asyncContainer);

    [Benchmark]
    [BenchmarkCategory(Generic)]
    public ValueTask<Pong> Keryx_Generic_AsyncInstance() => ShapesGeneric.Send(_asyncInstance);
}

/// <summary>
///     <see cref="RealWorldBehaviorsScopePerRequest" /> (create a scope, resolve the entry point, send, dispose) with Keryx's handler in each
///     shape: the first call in each scope also creates the pipeline context, and for an instance handler class the handler.
/// </summary>
[Expect(Result = PongCatalog.BenchmarkId, Name = PongCatalog.BenchmarkName, Hits = 7)]
public class HandlerShapesBehaviorsScopePerRequest : HandlerShapeBenchmark
{
    private readonly KS.StaticShape.TypicalPing _static = new(PongCatalog.BenchmarkId);
    private readonly KS.ContainerShape.TypicalPing _container = new(PongCatalog.BenchmarkId);
    private readonly KS.InstanceShape.TypicalPing _instance = new(PongCatalog.BenchmarkId);
    private readonly KS.AsyncStaticShape.TypicalPing _asyncStatic = new(PongCatalog.BenchmarkId);
    private readonly KS.AsyncContainerShape.TypicalPing _asyncContainer = new(PongCatalog.BenchmarkId);
    private readonly KS.AsyncInstanceShape.TypicalPing _asyncInstance = new(PongCatalog.BenchmarkId);

    [Benchmark(Baseline = true)]
    [BenchmarkCategory(Typed)]
    public async ValueTask<Pong> Keryx_Typed_Static()
    {
        using var scope = ShapesScopes.CreateScope();
        return await scope.ServiceProvider.GetRequiredService<KS.KeryxMediator>().Send(_static);
    }

    [Benchmark]
    [BenchmarkCategory(Typed)]
    public async ValueTask<Pong> Keryx_Typed_Container()
    {
        using var scope = ShapesScopes.CreateScope();
        return await scope.ServiceProvider.GetRequiredService<KS.KeryxMediator>().Send(_container);
    }

    [Benchmark]
    [BenchmarkCategory(Typed)]
    public async ValueTask<Pong> Keryx_Typed_Instance()
    {
        using var scope = ShapesScopes.CreateScope();
        return await scope.ServiceProvider.GetRequiredService<KS.KeryxMediator>().Send(_instance);
    }

    [Benchmark]
    [BenchmarkCategory(Typed)]
    public async ValueTask<Pong> Keryx_Typed_AsyncStatic()
    {
        using var scope = ShapesScopes.CreateScope();
        return await scope.ServiceProvider.GetRequiredService<KS.KeryxMediator>().Send(_asyncStatic);
    }

    [Benchmark]
    [BenchmarkCategory(Typed)]
    public async ValueTask<Pong> Keryx_Typed_AsyncContainer()
    {
        using var scope = ShapesScopes.CreateScope();
        return await scope.ServiceProvider.GetRequiredService<KS.KeryxMediator>().Send(_asyncContainer);
    }

    [Benchmark]
    [BenchmarkCategory(Typed)]
    public async ValueTask<Pong> Keryx_Typed_AsyncInstance()
    {
        using var scope = ShapesScopes.CreateScope();
        return await scope.ServiceProvider.GetRequiredService<KS.KeryxMediator>().Send(_asyncInstance);
    }

    [Benchmark(Baseline = true)]
    [BenchmarkCategory(Generic)]
    public async ValueTask<Pong> Keryx_Generic_Static()
    {
        using var scope = ShapesScopes.CreateScope();
        return await scope.ServiceProvider.GetRequiredService<IMediator>().Send(_static);
    }

    [Benchmark]
    [BenchmarkCategory(Generic)]
    public async ValueTask<Pong> Keryx_Generic_Container()
    {
        using var scope = ShapesScopes.CreateScope();
        return await scope.ServiceProvider.GetRequiredService<IMediator>().Send(_container);
    }

    [Benchmark]
    [BenchmarkCategory(Generic)]
    public async ValueTask<Pong> Keryx_Generic_Instance()
    {
        using var scope = ShapesScopes.CreateScope();
        return await scope.ServiceProvider.GetRequiredService<IMediator>().Send(_instance);
    }

    [Benchmark]
    [BenchmarkCategory(Generic)]
    public async ValueTask<Pong> Keryx_Generic_AsyncStatic()
    {
        using var scope = ShapesScopes.CreateScope();
        return await scope.ServiceProvider.GetRequiredService<IMediator>().Send(_asyncStatic);
    }

    [Benchmark]
    [BenchmarkCategory(Generic)]
    public async ValueTask<Pong> Keryx_Generic_AsyncContainer()
    {
        using var scope = ShapesScopes.CreateScope();
        return await scope.ServiceProvider.GetRequiredService<IMediator>().Send(_asyncContainer);
    }

    [Benchmark]
    [BenchmarkCategory(Generic)]
    public async ValueTask<Pong> Keryx_Generic_AsyncInstance()
    {
        using var scope = ShapesScopes.CreateScope();
        return await scope.ServiceProvider.GetRequiredService<IMediator>().Send(_asyncInstance);
    }
}

/// <summary>
///     <see cref="RealWorldPublish1ScopePerRequest" /> (create a scope, resolve the entry point, publish to 1 handler that looks the pong up in the
///     scoped repository and logs it, dispose) with Keryx's handler in each shape: the publish context builds an instance handler on first
///     use.
/// </summary>
[Expect(Hits = 3)]
public class HandlerShapesPublish1ScopePerRequest : HandlerShapeBenchmark
{
    private readonly KS.StaticShape.TypicalPinged1 _static = new(PongCatalog.BenchmarkId);
    private readonly KS.ContainerShape.TypicalPinged1 _container = new(PongCatalog.BenchmarkId);
    private readonly KS.InstanceShape.TypicalPinged1 _instance = new(PongCatalog.BenchmarkId);
    private readonly KS.AsyncStaticShape.TypicalPinged1 _asyncStatic = new(PongCatalog.BenchmarkId);
    private readonly KS.AsyncContainerShape.TypicalPinged1 _asyncContainer = new(PongCatalog.BenchmarkId);
    private readonly KS.AsyncInstanceShape.TypicalPinged1 _asyncInstance = new(PongCatalog.BenchmarkId);

    [Benchmark(Baseline = true)]
    [BenchmarkCategory(Typed)]
    public async ValueTask Keryx_Typed_Static()
    {
        using var scope = ShapesScopes.CreateScope();
        await scope.ServiceProvider.GetRequiredService<KS.KeryxMediator>().Publish(_static);
    }

    [Benchmark]
    [BenchmarkCategory(Typed)]
    public async ValueTask Keryx_Typed_Container()
    {
        using var scope = ShapesScopes.CreateScope();
        await scope.ServiceProvider.GetRequiredService<KS.KeryxMediator>().Publish(_container);
    }

    [Benchmark]
    [BenchmarkCategory(Typed)]
    public async ValueTask Keryx_Typed_Instance()
    {
        using var scope = ShapesScopes.CreateScope();
        await scope.ServiceProvider.GetRequiredService<KS.KeryxMediator>().Publish(_instance);
    }

    [Benchmark]
    [BenchmarkCategory(Typed)]
    public async ValueTask Keryx_Typed_AsyncStatic()
    {
        using var scope = ShapesScopes.CreateScope();
        await scope.ServiceProvider.GetRequiredService<KS.KeryxMediator>().Publish(_asyncStatic);
    }

    [Benchmark]
    [BenchmarkCategory(Typed)]
    public async ValueTask Keryx_Typed_AsyncContainer()
    {
        using var scope = ShapesScopes.CreateScope();
        await scope.ServiceProvider.GetRequiredService<KS.KeryxMediator>().Publish(_asyncContainer);
    }

    [Benchmark]
    [BenchmarkCategory(Typed)]
    public async ValueTask Keryx_Typed_AsyncInstance()
    {
        using var scope = ShapesScopes.CreateScope();
        await scope.ServiceProvider.GetRequiredService<KS.KeryxMediator>().Publish(_asyncInstance);
    }

    [Benchmark(Baseline = true)]
    [BenchmarkCategory(Generic)]
    public async ValueTask Keryx_Generic_Static()
    {
        using var scope = ShapesScopes.CreateScope();
        await scope.ServiceProvider.GetRequiredService<IMediator>().Publish(_static);
    }

    [Benchmark]
    [BenchmarkCategory(Generic)]
    public async ValueTask Keryx_Generic_Container()
    {
        using var scope = ShapesScopes.CreateScope();
        await scope.ServiceProvider.GetRequiredService<IMediator>().Publish(_container);
    }

    [Benchmark]
    [BenchmarkCategory(Generic)]
    public async ValueTask Keryx_Generic_Instance()
    {
        using var scope = ShapesScopes.CreateScope();
        await scope.ServiceProvider.GetRequiredService<IMediator>().Publish(_instance);
    }

    [Benchmark]
    [BenchmarkCategory(Generic)]
    public async ValueTask Keryx_Generic_AsyncStatic()
    {
        using var scope = ShapesScopes.CreateScope();
        await scope.ServiceProvider.GetRequiredService<IMediator>().Publish(_asyncStatic);
    }

    [Benchmark]
    [BenchmarkCategory(Generic)]
    public async ValueTask Keryx_Generic_AsyncContainer()
    {
        using var scope = ShapesScopes.CreateScope();
        await scope.ServiceProvider.GetRequiredService<IMediator>().Publish(_asyncContainer);
    }

    [Benchmark]
    [BenchmarkCategory(Generic)]
    public async ValueTask Keryx_Generic_AsyncInstance()
    {
        using var scope = ShapesScopes.CreateScope();
        await scope.ServiceProvider.GetRequiredService<IMediator>().Publish(_asyncInstance);
    }
}

/// <summary>
///     <see cref="RealWorldPublish5ScopePerRequest" /> (create a scope, resolve the entry point, publish to 5 handlers that look the pong up in the
///     scoped repository and log it, dispose) with Keryx's handlers in each shape: the publish context builds each instance handler on first
///     use.
/// </summary>
[Expect(Hits = 15)]
public class HandlerShapesPublish5ScopePerRequest : HandlerShapeBenchmark
{
    private readonly KS.StaticShape.TypicalPinged5 _static = new(PongCatalog.BenchmarkId);
    private readonly KS.ContainerShape.TypicalPinged5 _container = new(PongCatalog.BenchmarkId);
    private readonly KS.InstanceShape.TypicalPinged5 _instance = new(PongCatalog.BenchmarkId);
    private readonly KS.AsyncStaticShape.TypicalPinged5 _asyncStatic = new(PongCatalog.BenchmarkId);
    private readonly KS.AsyncContainerShape.TypicalPinged5 _asyncContainer = new(PongCatalog.BenchmarkId);
    private readonly KS.AsyncInstanceShape.TypicalPinged5 _asyncInstance = new(PongCatalog.BenchmarkId);

    [Benchmark(Baseline = true)]
    [BenchmarkCategory(Typed)]
    public async ValueTask Keryx_Typed_Static()
    {
        using var scope = ShapesScopes.CreateScope();
        await scope.ServiceProvider.GetRequiredService<KS.KeryxMediator>().Publish(_static);
    }

    [Benchmark]
    [BenchmarkCategory(Typed)]
    public async ValueTask Keryx_Typed_Container()
    {
        using var scope = ShapesScopes.CreateScope();
        await scope.ServiceProvider.GetRequiredService<KS.KeryxMediator>().Publish(_container);
    }

    [Benchmark]
    [BenchmarkCategory(Typed)]
    public async ValueTask Keryx_Typed_Instance()
    {
        using var scope = ShapesScopes.CreateScope();
        await scope.ServiceProvider.GetRequiredService<KS.KeryxMediator>().Publish(_instance);
    }

    [Benchmark]
    [BenchmarkCategory(Typed)]
    public async ValueTask Keryx_Typed_AsyncStatic()
    {
        using var scope = ShapesScopes.CreateScope();
        await scope.ServiceProvider.GetRequiredService<KS.KeryxMediator>().Publish(_asyncStatic);
    }

    [Benchmark]
    [BenchmarkCategory(Typed)]
    public async ValueTask Keryx_Typed_AsyncContainer()
    {
        using var scope = ShapesScopes.CreateScope();
        await scope.ServiceProvider.GetRequiredService<KS.KeryxMediator>().Publish(_asyncContainer);
    }

    [Benchmark]
    [BenchmarkCategory(Typed)]
    public async ValueTask Keryx_Typed_AsyncInstance()
    {
        using var scope = ShapesScopes.CreateScope();
        await scope.ServiceProvider.GetRequiredService<KS.KeryxMediator>().Publish(_asyncInstance);
    }

    [Benchmark(Baseline = true)]
    [BenchmarkCategory(Generic)]
    public async ValueTask Keryx_Generic_Static()
    {
        using var scope = ShapesScopes.CreateScope();
        await scope.ServiceProvider.GetRequiredService<IMediator>().Publish(_static);
    }

    [Benchmark]
    [BenchmarkCategory(Generic)]
    public async ValueTask Keryx_Generic_Container()
    {
        using var scope = ShapesScopes.CreateScope();
        await scope.ServiceProvider.GetRequiredService<IMediator>().Publish(_container);
    }

    [Benchmark]
    [BenchmarkCategory(Generic)]
    public async ValueTask Keryx_Generic_Instance()
    {
        using var scope = ShapesScopes.CreateScope();
        await scope.ServiceProvider.GetRequiredService<IMediator>().Publish(_instance);
    }

    [Benchmark]
    [BenchmarkCategory(Generic)]
    public async ValueTask Keryx_Generic_AsyncStatic()
    {
        using var scope = ShapesScopes.CreateScope();
        await scope.ServiceProvider.GetRequiredService<IMediator>().Publish(_asyncStatic);
    }

    [Benchmark]
    [BenchmarkCategory(Generic)]
    public async ValueTask Keryx_Generic_AsyncContainer()
    {
        using var scope = ShapesScopes.CreateScope();
        await scope.ServiceProvider.GetRequiredService<IMediator>().Publish(_asyncContainer);
    }

    [Benchmark]
    [BenchmarkCategory(Generic)]
    public async ValueTask Keryx_Generic_AsyncInstance()
    {
        using var scope = ShapesScopes.CreateScope();
        await scope.ServiceProvider.GetRequiredService<IMediator>().Publish(_asyncInstance);
    }
}
