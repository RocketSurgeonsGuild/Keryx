// Context padding, compiled only when the build property KeryxContextPadding is true (set it as an environment variable so BenchmarkDotNet's
// own build sees it too): 40 more pipelines with a context (14 request, 13 stream request and 13 notification types, each with a handler that
// injects ContextPadService), so this host has 50 pipelines with a context, more than HostEmitter.DispatchThreshold, while each kind keeps
// fewer than 32 types (27, 15 and 23), so the dispatch stays the linear compares. Owner decision 49 (open-questions-v1 OQ-78) measured the
// bounded scope state layouts against one field per pipeline at this size; the per-field layout stayed, so a scope that uses a context here
// resolves a 416 B state instead of the default build's 96 B. For example:
//   KeryxContextPadding=true dotnet run -c Release -f net10.0 -- --filter '*RealWorldBehaviors*'
#if KERYX_CONTEXT_PADDING
namespace Keryx.Benchmarks.KeryxHost;

/// <summary>The service every context padding handler injects, so each of their pipelines has a context.</summary>
public sealed class ContextPadService
{
    public int Offset => 0;
}

public sealed record CtxRequest00(int Value) : IRequest<int>;
public sealed record CtxRequest01(int Value) : IRequest<int>;
public sealed record CtxRequest02(int Value) : IRequest<int>;
public sealed record CtxRequest03(int Value) : IRequest<int>;
public sealed record CtxRequest04(int Value) : IRequest<int>;
public sealed record CtxRequest05(int Value) : IRequest<int>;
public sealed record CtxRequest06(int Value) : IRequest<int>;
public sealed record CtxRequest07(int Value) : IRequest<int>;
public sealed record CtxRequest08(int Value) : IRequest<int>;
public sealed record CtxRequest09(int Value) : IRequest<int>;
public sealed record CtxRequest10(int Value) : IRequest<int>;
public sealed record CtxRequest11(int Value) : IRequest<int>;
public sealed record CtxRequest12(int Value) : IRequest<int>;
public sealed record CtxRequest13(int Value) : IRequest<int>;

public sealed record CtxStream00(int Count) : IRequest<IAsyncEnumerable<int>>;
public sealed record CtxStream01(int Count) : IRequest<IAsyncEnumerable<int>>;
public sealed record CtxStream02(int Count) : IRequest<IAsyncEnumerable<int>>;
public sealed record CtxStream03(int Count) : IRequest<IAsyncEnumerable<int>>;
public sealed record CtxStream04(int Count) : IRequest<IAsyncEnumerable<int>>;
public sealed record CtxStream05(int Count) : IRequest<IAsyncEnumerable<int>>;
public sealed record CtxStream06(int Count) : IRequest<IAsyncEnumerable<int>>;
public sealed record CtxStream07(int Count) : IRequest<IAsyncEnumerable<int>>;
public sealed record CtxStream08(int Count) : IRequest<IAsyncEnumerable<int>>;
public sealed record CtxStream09(int Count) : IRequest<IAsyncEnumerable<int>>;
public sealed record CtxStream10(int Count) : IRequest<IAsyncEnumerable<int>>;
public sealed record CtxStream11(int Count) : IRequest<IAsyncEnumerable<int>>;
public sealed record CtxStream12(int Count) : IRequest<IAsyncEnumerable<int>>;

public sealed record CtxNotification00(int Value) : INotification;
public sealed record CtxNotification01(int Value) : INotification;
public sealed record CtxNotification02(int Value) : INotification;
public sealed record CtxNotification03(int Value) : INotification;
public sealed record CtxNotification04(int Value) : INotification;
public sealed record CtxNotification05(int Value) : INotification;
public sealed record CtxNotification06(int Value) : INotification;
public sealed record CtxNotification07(int Value) : INotification;
public sealed record CtxNotification08(int Value) : INotification;
public sealed record CtxNotification09(int Value) : INotification;
public sealed record CtxNotification10(int Value) : INotification;
public sealed record CtxNotification11(int Value) : INotification;
public sealed record CtxNotification12(int Value) : INotification;

internal partial class CtxRequest00Handler
{
    private static ValueTask<int> Handle(CtxRequest00 request, ContextPadService service) => new(request.Value + service.Offset);
}

internal partial class CtxRequest01Handler
{
    private static ValueTask<int> Handle(CtxRequest01 request, ContextPadService service) => new(request.Value + service.Offset);
}

internal partial class CtxRequest02Handler
{
    private static ValueTask<int> Handle(CtxRequest02 request, ContextPadService service) => new(request.Value + service.Offset);
}

internal partial class CtxRequest03Handler
{
    private static ValueTask<int> Handle(CtxRequest03 request, ContextPadService service) => new(request.Value + service.Offset);
}

internal partial class CtxRequest04Handler
{
    private static ValueTask<int> Handle(CtxRequest04 request, ContextPadService service) => new(request.Value + service.Offset);
}

internal partial class CtxRequest05Handler
{
    private static ValueTask<int> Handle(CtxRequest05 request, ContextPadService service) => new(request.Value + service.Offset);
}

internal partial class CtxRequest06Handler
{
    private static ValueTask<int> Handle(CtxRequest06 request, ContextPadService service) => new(request.Value + service.Offset);
}

internal partial class CtxRequest07Handler
{
    private static ValueTask<int> Handle(CtxRequest07 request, ContextPadService service) => new(request.Value + service.Offset);
}

internal partial class CtxRequest08Handler
{
    private static ValueTask<int> Handle(CtxRequest08 request, ContextPadService service) => new(request.Value + service.Offset);
}

internal partial class CtxRequest09Handler
{
    private static ValueTask<int> Handle(CtxRequest09 request, ContextPadService service) => new(request.Value + service.Offset);
}

internal partial class CtxRequest10Handler
{
    private static ValueTask<int> Handle(CtxRequest10 request, ContextPadService service) => new(request.Value + service.Offset);
}

internal partial class CtxRequest11Handler
{
    private static ValueTask<int> Handle(CtxRequest11 request, ContextPadService service) => new(request.Value + service.Offset);
}

internal partial class CtxRequest12Handler
{
    private static ValueTask<int> Handle(CtxRequest12 request, ContextPadService service) => new(request.Value + service.Offset);
}

internal partial class CtxRequest13Handler
{
    private static ValueTask<int> Handle(CtxRequest13 request, ContextPadService service) => new(request.Value + service.Offset);
}

internal partial class CtxStream00Handler
{
    private static IAsyncEnumerable<int> Handle(CtxStream00 request, ContextPadService service) => Common.Numbers.Range(request.Count + service.Offset);
}

internal partial class CtxStream01Handler
{
    private static IAsyncEnumerable<int> Handle(CtxStream01 request, ContextPadService service) => Common.Numbers.Range(request.Count + service.Offset);
}

internal partial class CtxStream02Handler
{
    private static IAsyncEnumerable<int> Handle(CtxStream02 request, ContextPadService service) => Common.Numbers.Range(request.Count + service.Offset);
}

internal partial class CtxStream03Handler
{
    private static IAsyncEnumerable<int> Handle(CtxStream03 request, ContextPadService service) => Common.Numbers.Range(request.Count + service.Offset);
}

internal partial class CtxStream04Handler
{
    private static IAsyncEnumerable<int> Handle(CtxStream04 request, ContextPadService service) => Common.Numbers.Range(request.Count + service.Offset);
}

internal partial class CtxStream05Handler
{
    private static IAsyncEnumerable<int> Handle(CtxStream05 request, ContextPadService service) => Common.Numbers.Range(request.Count + service.Offset);
}

internal partial class CtxStream06Handler
{
    private static IAsyncEnumerable<int> Handle(CtxStream06 request, ContextPadService service) => Common.Numbers.Range(request.Count + service.Offset);
}

internal partial class CtxStream07Handler
{
    private static IAsyncEnumerable<int> Handle(CtxStream07 request, ContextPadService service) => Common.Numbers.Range(request.Count + service.Offset);
}

internal partial class CtxStream08Handler
{
    private static IAsyncEnumerable<int> Handle(CtxStream08 request, ContextPadService service) => Common.Numbers.Range(request.Count + service.Offset);
}

internal partial class CtxStream09Handler
{
    private static IAsyncEnumerable<int> Handle(CtxStream09 request, ContextPadService service) => Common.Numbers.Range(request.Count + service.Offset);
}

internal partial class CtxStream10Handler
{
    private static IAsyncEnumerable<int> Handle(CtxStream10 request, ContextPadService service) => Common.Numbers.Range(request.Count + service.Offset);
}

internal partial class CtxStream11Handler
{
    private static IAsyncEnumerable<int> Handle(CtxStream11 request, ContextPadService service) => Common.Numbers.Range(request.Count + service.Offset);
}

internal partial class CtxStream12Handler
{
    private static IAsyncEnumerable<int> Handle(CtxStream12 request, ContextPadService service) => Common.Numbers.Range(request.Count + service.Offset);
}

internal partial class CtxNotification00Handler
{
    private static ValueTask Handle(CtxNotification00 notification, ContextPadService service)
    {
        GC.KeepAlive(service);
        return default;
    }
}

internal partial class CtxNotification01Handler
{
    private static ValueTask Handle(CtxNotification01 notification, ContextPadService service)
    {
        GC.KeepAlive(service);
        return default;
    }
}

internal partial class CtxNotification02Handler
{
    private static ValueTask Handle(CtxNotification02 notification, ContextPadService service)
    {
        GC.KeepAlive(service);
        return default;
    }
}

internal partial class CtxNotification03Handler
{
    private static ValueTask Handle(CtxNotification03 notification, ContextPadService service)
    {
        GC.KeepAlive(service);
        return default;
    }
}

internal partial class CtxNotification04Handler
{
    private static ValueTask Handle(CtxNotification04 notification, ContextPadService service)
    {
        GC.KeepAlive(service);
        return default;
    }
}

internal partial class CtxNotification05Handler
{
    private static ValueTask Handle(CtxNotification05 notification, ContextPadService service)
    {
        GC.KeepAlive(service);
        return default;
    }
}

internal partial class CtxNotification06Handler
{
    private static ValueTask Handle(CtxNotification06 notification, ContextPadService service)
    {
        GC.KeepAlive(service);
        return default;
    }
}

internal partial class CtxNotification07Handler
{
    private static ValueTask Handle(CtxNotification07 notification, ContextPadService service)
    {
        GC.KeepAlive(service);
        return default;
    }
}

internal partial class CtxNotification08Handler
{
    private static ValueTask Handle(CtxNotification08 notification, ContextPadService service)
    {
        GC.KeepAlive(service);
        return default;
    }
}

internal partial class CtxNotification09Handler
{
    private static ValueTask Handle(CtxNotification09 notification, ContextPadService service)
    {
        GC.KeepAlive(service);
        return default;
    }
}

internal partial class CtxNotification10Handler
{
    private static ValueTask Handle(CtxNotification10 notification, ContextPadService service)
    {
        GC.KeepAlive(service);
        return default;
    }
}

internal partial class CtxNotification11Handler
{
    private static ValueTask Handle(CtxNotification11 notification, ContextPadService service)
    {
        GC.KeepAlive(service);
        return default;
    }
}

internal partial class CtxNotification12Handler
{
    private static ValueTask Handle(CtxNotification12 notification, ContextPadService service)
    {
        GC.KeepAlive(service);
        return default;
    }
}

#endif
