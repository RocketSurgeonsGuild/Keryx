using Keryx.Tests.Hosts;
using Microsoft.Extensions.DependencyInjection;

namespace Keryx.Tests.Behaviors;

/// <summary>
///     Requests with no response (<c>IRequest</c>) through their pipelines at run time (ADR 0001, Requests with no response): the behaviors
///     of a referenced library, whose methods for such requests Keryx generated into the library or its author wrote, wrap the handlers of a
///     host, sent through the typed overload, <c>ISender.Send(IRequest)</c> and an intercepted call.
/// </summary>
[Timeout(ModuleInitializer.TestTimeout)]
public class NoResponsePipelineRuntimeTests : HostTest
{
    private const string Library = """
        using System.Collections.Generic;
        using System.Threading;
        using System.Threading.Tasks;
        using Keryx;

        namespace Lib;

        public static class Log
        {
            public static readonly List<string> Entries = new();
        }

        /// <summary>Generated: the body only passes the response on.</summary>
        [RequestBehavior]
        [GlobalBehavior]
        [BehaviorOrder(Phase.Observability)]
        public static partial class Generated
        {
            public static async ValueTask<TResponse> Handle<TRequest, TResponse, TNext>(TRequest request, TNext next, CancellationToken cancellationToken)
                where TRequest : IRequest<TResponse>
                where TNext : struct, INext<TResponse>
            {
                Log.Entries.Add("generated>");
                await Task.Yield();
                var response = await next.InvokeAsync(cancellationToken);
                Log.Entries.Add("<generated");
                return response;
            }
        }

        /// <summary>Hand-written: the method with a response logs it, so its author wrote the other one.</summary>
        [RequestBehavior]
        [GlobalBehavior]
        [BehaviorOrder(Phase.Validation)]
        public static class HandWritten
        {
            public static async ValueTask<TResponse> Handle<TRequest, TResponse, TNext>(TRequest request, TNext next, CancellationToken cancellationToken)
                where TRequest : IRequest<TResponse>
                where TNext : struct, INext<TResponse>
            {
                var response = await next.InvokeAsync(cancellationToken);
                Log.Entries.Add("response " + response);
                return response;
            }

            public static async ValueTask Handle<TRequest, TNext>(TRequest request, TNext next, CancellationToken cancellationToken)
                where TRequest : IRequest
                where TNext : struct, INext
            {
                await next.InvokeAsync(cancellationToken);
                Log.Entries.Add("no response");
            }
        }

        /// <summary>Only for requests with a response: a request with none does not run it.</summary>
        [RequestBehavior]
        [GlobalBehavior]
        public static partial class ForValues
        {
            public static ValueTask<TResponse> Handle<TRequest, TResponse, TNext>(TRequest request, TNext next, CancellationToken cancellationToken)
                where TRequest : IRequest<TResponse>
                where TResponse : struct
                where TNext : struct, INext<TResponse>
            {
                Log.Entries.Add("value");
                return next.InvokeAsync(cancellationToken);
            }
        }
        """;

    private const string Host = """
        namespace Sample;

        public sealed record Count(int Value) : IRequest<int>;
        public static partial class CountHandler { private static int Handle(Count request) { Lib.Log.Entries.Add("count"); return request.Value + 1; } }

        public sealed record Delete(int Id) : IRequest;
        public static partial class DeleteHandler
        {
            [Behavior(typeof(ClosedOverDelete))]
            private static async Task Handle(Delete request) { await Task.Yield(); Lib.Log.Entries.Add("delete " + request.Id); }
        }

        public readonly record struct Touch(int Id) : IRequest;
        public static partial class TouchHandler { private static void Handle(Touch request) => Lib.Log.Entries.Add("touch " + request.Id); }

        [RequestBehavior]
        public static partial class ClosedOverDelete
        {
            public static ValueTask Handle<TNext>(Delete request, TNext next, CancellationToken cancellationToken)
                where TNext : struct, INext
            {
                Lib.Log.Entries.Add("closed");
                return next.InvokeAsync(cancellationToken);
            }
        }

        public static class Calls
        {
            public static ValueTask Intercepted(ISender sender) => sender.Send(new Touch(3));
        }
        """;

    [Test]
    public async Task Behaviors_Of_A_Library_Wrap_The_Requests_With_No_Response_Of_A_Host(CancellationToken cancellationToken)
    {
        var library = await CompileLibraryAsync("Lib", Library, cancellationToken);
        var host = await CompileHostAsync(Host, cancellationToken, library);
        var entries = (List<string>)library.Assembly!.GetType("Lib.Log", throwOnError: true)!.GetField("Entries")!.GetValue(null)!;
        await using var provider = BuildProvider(host);
        await using var scope = provider.CreateAsyncScope();
        var sender = scope.ServiceProvider.GetRequiredService<ISender>();
        var mediator = scope.ServiceProvider.GetRequiredService(host.GetType("Sample.KeryxMediator", throwOnError: true)!);

        await Assert.That(await sender.Send((IRequest<int>)Create(host, "Sample.Count", 41), cancellationToken)).IsEqualTo(42);
        await Assert.That(Take()).IsEquivalentTo(["generated>", "value", "count", "response 42", "<generated"], TUnit.Assertions.Enums.CollectionOrdering.Matching);

        // The generic entry point for a request with no response: the generated method of Generated, the hand-written one of HandWritten
        // and the host's own behavior closed over Delete.
        await sender.Send((IRequest)Create(host, "Sample.Delete", 7), cancellationToken);
        await Assert.That(Take()).IsEquivalentTo(["generated>", "closed", "delete 7", "no response", "<generated"], TUnit.Assertions.Enums.CollectionOrdering.Matching);

        // A struct request with no response: boxed through ISender, not through the typed overload or the interceptor.
        await sender.Send((IRequest)Create(host, "Sample.Touch", 1), cancellationToken);
        await Assert.That(Take()).IsEquivalentTo(["generated>", "touch 1", "no response", "<generated"], TUnit.Assertions.Enums.CollectionOrdering.Matching);

        await PipelineRuntimeTests.SendTyped(mediator, Create(host, "Sample.Touch", 2), cancellationToken);
        await Assert.That(Take()).IsEquivalentTo(["generated>", "touch 2", "no response", "<generated"], TUnit.Assertions.Enums.CollectionOrdering.Matching);

        await (ValueTask)host.GetType("Sample.Calls", throwOnError: true)!.GetMethod("Intercepted")!.Invoke(null, [sender])!;
        await Assert.That(Take()).IsEquivalentTo(["generated>", "touch 3", "no response", "<generated"], TUnit.Assertions.Enums.CollectionOrdering.Matching);

        await Assert.That(() => sender.Send(new Unknown(), cancellationToken).AsTask()).Throws<KeryxHandlerNotFoundException>();
        await Assert.That(() => sender.Send((IRequest)null!, cancellationToken).AsTask()).Throws<ArgumentNullException>();

        string[] Take()
        {
            var taken = entries.ToArray();
            entries.Clear();
            return taken;
        }
    }

    [Test]
    [Arguments(Keryx.Analyzers.Hosts.HostEmitter.DispatchThreshold)]
    [Arguments(Keryx.Analyzers.Hosts.HostEmitter.DispatchThreshold + 1)]
    public async Task Send_Of_An_IRequest_Dispatches_On_The_Exact_Runtime_Type_At_And_Above_The_Threshold(int count, CancellationToken cancellationToken)
    {
        // At the threshold a type pattern per request type; above it the FrozenDictionary and a jump table. Every third type is a struct,
        // which arrives boxed and is unboxed in its arm.
        var source = new System.Text.StringBuilder("namespace Sample;\n\npublic static class Seen { public static readonly List<string> Entries = new(); }\n");
        for (var i = 0; i < count; i++)
        {
            var name = string.Create(System.Globalization.CultureInfo.InvariantCulture, $"C{i:00}");
            source.Append(i % 3 == 0 ? "public readonly record struct " : "public sealed record ").Append(name).Append("(int Value) : IRequest;\n")
                  .Append("public static partial class ").Append(name).Append("Handler { private static void Handle(").Append(name)
                  .Append(" request) => Seen.Entries.Add(\"").Append(name).Append(" \" + request.Value); }\n");
        }

        var host = await CompileHostAsync(source.ToString(), cancellationToken);
        var entries = (List<string>)host.GetType("Sample.Seen", throwOnError: true)!.GetField("Entries")!.GetValue(null)!;
        await using var provider = BuildProvider(host);
        await using var scope = provider.CreateAsyncScope();
        var sender = scope.ServiceProvider.GetRequiredService<ISender>();

        var expected = new List<string>();
        for (var i = 0; i < count; i++)
        {
            var name = string.Create(System.Globalization.CultureInfo.InvariantCulture, $"C{i:00}");
            await sender.Send(Request(name, i), cancellationToken);
            expected.Add(string.Create(System.Globalization.CultureInfo.InvariantCulture, $"{name} {i}"));
        }

        await Assert.That(entries).IsEquivalentTo(expected, TUnit.Assertions.Enums.CollectionOrdering.Matching);
        await Assert.That(() => sender.Send(new Unknown(), cancellationToken).AsTask()).Throws<KeryxHandlerNotFoundException>();

        IRequest Request(string name, int value) => (IRequest)Create(host, "Sample." + name, value);
    }

    private sealed record Unknown : IRequest;
}
