using System.Collections.Concurrent;
using Keryx.Analyzers;
using Microsoft.CodeAnalysis;
using Microsoft.Extensions.DependencyInjection;

namespace Keryx.Tests.Hosts;

/// <summary>
///     Internal handler classes of a referenced library: the library's manifest lists them, and a host that cannot name them holds them as
///     <c>object</c> and constructs and calls them through <c>[UnsafeAccessor]</c> methods (<c>[UnsafeAccessorType]</c>), in every handler
///     shape, reading each constructor from the manifest (the generated members are internal, and a reference assembly drops them). A host
///     the library names in <c>InternalsVisibleTo</c> names them directly. Also KRX050, the <c>[Experimental]</c> diagnostic
///     of the members Keryx generates into handler classes.
/// </summary>
[Timeout(ModuleInitializer.TestTimeout)]
public class InternalHandlerTests : HostTest
{
    /// <summary>
    ///     A library whose handler classes are all internal, one per shape: a static handler with an injected parameter in a non-static
    ///     class, one without in a static class (a static invoker), a static container with an injected parameter (an <c>Invoker</c>), an
    ///     instance handler class with a constructor parameter, a shared one without, a disposable one, a stream handler and a polymorphic
    ///     notification handler. The messages and the services are public.
    /// </summary>
    private const string Library = """
        using System;
        using System.Collections.Concurrent;
        using System.Collections.Generic;
        using System.Runtime.CompilerServices;
        using System.Threading;
        using System.Threading.Tasks;
        using Keryx;

        namespace Lib;

        public sealed class Stamp
        {
            private static int _next;
            public int Id { get; } = Interlocked.Increment(ref _next);
        }

        public sealed class Journal
        {
            public ConcurrentQueue<string> Entries { get; } = new();
        }

        public sealed record Injected : IRequest<int>;
        public sealed record Plain(int Value) : IRequest<int>;
        public sealed record Contained : IRequest<int>;
        public sealed record Constructed : IRequest<int>;
        public sealed record Shared : IRequest<int>;
        public sealed record Disposed : IRequest<int>;
        public sealed record Count(int To) : IRequest<IAsyncEnumerable<int>>;
        public interface IEvent : INotification { string Name { get; } }
        public sealed record Happened(string Name) : IEvent;

        [RequestBehavior]
        public static class Doubling
        {
            public static async ValueTask<int> Handle<TNext>(Plain request, TNext next, CancellationToken cancellationToken) where TNext : struct, INext<int> =>
                2 * await next.InvokeAsync(cancellationToken);
        }

        internal partial class InjectedHandler
        {
            private static int Handle(Injected request, Stamp stamp) => stamp.Id;
        }

        internal static partial class PlainHandler
        {
            [Behavior(typeof(Doubling))]
            private static int Handle(Plain request) => request.Value + 1;
        }

        internal static partial class ContainedHandler
        {
            private static ValueTask<int> Handle(Contained request, Stamp stamp, CancellationToken cancellationToken) => new(stamp.Id);
        }

        internal sealed partial class ConstructedHandler(Stamp stamp)
        {
            private int Handle(Constructed request) => stamp.Id;
        }

        internal sealed partial class SharedHandler
        {
            private int _calls;

            private int Handle(Shared request) => Interlocked.Increment(ref _calls);
        }

        internal sealed partial class DisposedHandler(Journal journal) : IDisposable
        {
            private int Handle(Disposed request) => 7;

            public void Dispose() => journal.Entries.Enqueue("disposed");
        }

        internal static partial class CountHandler
        {
            private static async IAsyncEnumerable<int> Handle(Count request, Stamp stamp, [EnumeratorCancellation] CancellationToken cancellationToken)
            {
                for (var i = 1; i <= request.To; i++)
                {
                    await Task.Yield();
                    yield return i;
                }
            }
        }

        internal sealed partial class EventHandler(Journal journal)
        {
            private ValueTask Handle(IEvent notification)
            {
                journal.Entries.Enqueue("event " + notification.Name);
                return default;
            }
        }

        internal static partial class StaticEventHandler
        {
            [HandlerOrder(1)]
            private static ValueTask Handle(Happened notification, Journal journal)
            {
                journal.Entries.Enqueue("static " + notification.Name);
                return default;
            }
        }
        """;

    [Test]
    public async Task Should_List_Internal_Handler_Classes_In_A_Librarys_Manifest(CancellationToken cancellationToken)
    {
        var library = await CompileLibraryAsync("Lib", Library, cancellationToken);

        await Verify(library);
    }

    [Test]
    public async Task Should_Reach_Referenced_Internal_Handlers_Through_Unsafe_Accessors(CancellationToken cancellationToken)
    {
        var library = await CompileLibraryAsync("Lib", Library, cancellationToken);
        var result = await HostBuilder.AddCompilationReferences(library).AddSources(Usings + "namespace Sample;").Build().GenerateAsync(cancellationToken);

        await Assert.That(result.Results[typeof(HostGenerator)].Diagnostics).IsEmpty();
        result.AssertCompilationWasSuccessful();
        await VerifyHost(result);
    }

    [Test]
    public async Task Referenced_Internal_Handlers_Run_In_Every_Shape(CancellationToken cancellationToken)
    {
        var library = await CompileLibraryAsync("Lib", Library, cancellationToken);
        var host = await CompileHostAsync("namespace Sample;", cancellationToken, library);
        var lib = library.Assembly!;
        var journalType = lib.GetType("Lib.Journal", throwOnError: true)!;
        var journal = Activator.CreateInstance(journalType)!;
        var entries = (ConcurrentQueue<string>)journalType.GetProperty("Entries")!.GetValue(journal)!;

        await using var provider = BuildProvider(host, services => services.AddScoped(lib.GetType("Lib.Stamp", throwOnError: true)!).AddSingleton(journalType, journal));
        var shared = new List<int>();
        var stamps = new List<int>();
        var plain = (IRequest<int>)Create(lib, "Lib.Plain", 20);
        var count = (IRequest<IAsyncEnumerable<int>>)Create(lib, "Lib.Count", 3);
        for (var i = 0; i < 2; i++)
        {
            await using var scope = provider.CreateAsyncScope();
            var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();

            // One scoped Stamp per scope: the injected static handler, the static container's Invoker and the instance handler class all get it.
            var injected = await mediator.Send((IRequest<int>)Create(lib, "Lib.Injected"), cancellationToken);
            await Assert.That(await mediator.Send((IRequest<int>)Create(lib, "Lib.Injected"), cancellationToken)).IsEqualTo(injected);
            await Assert.That(await mediator.Send((IRequest<int>)Create(lib, "Lib.Contained"), cancellationToken)).IsEqualTo(injected);
            await Assert.That(await mediator.Send((IRequest<int>)Create(lib, "Lib.Constructed"), cancellationToken)).IsEqualTo(injected);
            stamps.Add(injected);

            // The static invoker, behind its attached behavior.
            await Assert.That(await mediator.Send(plain, cancellationToken)).IsEqualTo(42);

            shared.Add(await mediator.Send((IRequest<int>)Create(lib, "Lib.Shared"), cancellationToken));
            await Assert.That(await mediator.Send((IRequest<int>)Create(lib, "Lib.Disposed"), cancellationToken)).IsEqualTo(7);

            var counted = new List<int>();
            await foreach (var item in mediator.Stream(count, cancellationToken))
            {
                counted.Add(item);
            }

            await Assert.That(counted).IsEquivalentTo([1, 2, 3]);

            await mediator.Publish((INotification)Create(lib, "Lib.Happened", "scope" + i), cancellationToken);
        }

        await Assert.That(stamps.Distinct().Count()).IsEqualTo(2);
        // One shared instance for the process: its counter runs on across scopes.
        await Assert.That(shared).IsEquivalentTo([1, 2]);
        await Assert.That(string.Join(", ", entries)).IsEqualTo("event scope0, static scope0, disposed, event scope1, static scope1, disposed");
    }

    [Test]
    public async Task A_Host_With_InternalsVisibleTo_Names_Internal_Handlers_Directly(CancellationToken cancellationToken)
    {
        var library = await CompileLibraryAsync(
            "Lib",
            Library.Replace("namespace Lib;", "[assembly: InternalsVisibleTo(\"FriendHost\")]\n\nnamespace Lib;", StringComparison.Ordinal),
            cancellationToken
        );
        var result = await HostBuilder.WithProjectName("FriendHost").AddCompilationReferences(library).AddSources(Usings + "namespace Sample;").Build().GenerateAsync(cancellationToken);

        await Assert.That(result.Results[typeof(HostGenerator)].Diagnostics).IsEmpty();
        result.AssertCompilationWasSuccessful();
        await VerifyMediator(result);
    }

    [Test]
    public async Task A_Host_Composes_From_A_Reference_Assembly_Which_Has_No_Internal_Members(CancellationToken cancellationToken)
    {
        // A project reference hands the compiler the library's reference assembly, which drops internal members (the library names no
        // friend): the generated constructors and InvokeAsync are not there, so the host reads each constructor from the manifest
        // (KeryxHandler.Services) and generates the same code as against the full assembly.
        var library = await CompileLibraryAsync("Lib", Library, cancellationToken);
        using var image = new MemoryStream();
        var emitted = library.FinalCompilation.Emit(image, options: new(metadataOnly: true, includePrivateMembers: false), cancellationToken: cancellationToken);
        await Assert.That(emitted.Success).IsTrue();

        var full = await HostBuilder.AddCompilationReferences(library).AddSources(Usings + "namespace Sample;").Build().GenerateAsync(cancellationToken);
        var result = await HostBuilder.WithAssemblyLoadContext(NewLoadContext())
                                      .AddReferences(MetadataReference.CreateFromImage(image.ToArray()))
                                      .AddSources(Usings + "namespace Sample;")
                                      .Build()
                                      .GenerateAsync(cancellationToken);

        var handler = result.FinalCompilation.GetTypeByMetadataName("Lib.InjectedHandler")!;
        await Assert.That(handler.GetMembers("InvokeAsync")).IsEmpty();
        await Assert.That(handler.InstanceConstructors.Where(static c => !c.IsImplicitlyDeclared)).IsEmpty();
        await Assert.That(result.Results[typeof(HostGenerator)].Diagnostics).IsEmpty();
        await Assert.That(result.FinalCompilation.GetDiagnostics(cancellationToken).Where(static d => d.Severity == DiagnosticSeverity.Error)).IsEmpty();
        await Assert.That(TestSources.HostSource(result, Analyzers.Hosts.HostEmitter.MediatorHintName))
                    .IsEqualTo(TestSources.HostSource(full, Analyzers.Hosts.HostEmitter.MediatorHintName));
    }

    /// <summary>The lines of <see cref="HostTest.Usings" />, which every host source starts with.</summary>
    private static readonly int UsingsLines = Usings.Count(static c => c == '\n');

    [Test]
    public async Task KRX050_For_Code_That_Uses_The_Generated_Members(CancellationToken cancellationToken)
    {
        var result = await HostBuilder
                          .AddSources(
                               Usings
                             + """
                               namespace Sample;

                               public sealed record Ping : IRequest<int>;
                               public sealed record Pong : IRequest<int>;
                               public sealed record Tick : IRequest<int>;

                               public partial class PingHandler
                               {
                                   private static int Handle(Ping request, IServiceProvider services) => 1;
                               }

                               public static partial class PongHandler
                               {
                                   private static int Handle(Pong request, IServiceProvider services) => 2;
                               }

                               public sealed partial class TickHandler
                               {
                                   private int Handle(Tick request) => 3;
                               }

                               internal static class Uses
                               {
                                   public static object Constructor(IServiceProvider services) => new PingHandler(services);
                                   public static ValueTask<int> Invoker(PingHandler handler) => handler.InvokeAsync(new Ping(), default);
                                   public static object ContainerConstructor(IServiceProvider services) => new PongHandler.Invoker(services);
                                   public static ValueTask<int> ContainerInvoker(PongHandler.Invoker invoker) => invoker.InvokeAsync(new Pong(), default);
                                   public static ValueTask<int> StaticEntry(IServiceProvider services) => PingHandler.__keryx_InvokeAsync(new Ping(), services, default);
                                   public static ValueTask<int> InstanceInvoker(TickHandler handler) => handler.InvokeAsync(new Tick(), default);

                                   // Naming the classes, a handler class's own constructor and sending through the mediator are not KRX050.
                                   public static Type Named() => typeof(PongHandler.Invoker);
                                   public static object Instance() => new TickHandler();
                                   public static ValueTask<int> Sent(KeryxMediator mediator) => mediator.Send(new Ping());
                               }
                               """
                           )
                          .Build()
                          .GenerateAsync(cancellationToken);

        var errors = result.FinalDiagnostics.Where(static d => d.Severity == DiagnosticSeverity.Error).OrderBy(static d => d.Location.SourceSpan.Start).ToArray();
        // new PingHandler(services), handler.InvokeAsync, new PongHandler.Invoker(services), invoker.InvokeAsync,
        // PingHandler.__keryx_InvokeAsync and the instance handler's InvokeAsync, on the six lines of Uses that use them.
        await Assert.That(string.Join(", ", errors.Select(static d => d.Id == "KRX050" ? $"KRX050 line {d.Location.GetLineSpan().StartLinePosition.Line - UsingsLines}" : d.ToString())))
                    .IsEqualTo("KRX050 line 23, KRX050 line 24, KRX050 line 25, KRX050 line 26, KRX050 line 27, KRX050 line 28");
    }
}
