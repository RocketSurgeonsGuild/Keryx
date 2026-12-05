using System.Reflection;
using Microsoft.Extensions.DependencyInjection;

namespace Keryx.Tests.Hosts;

/// <summary>
///     Compiles a host and sends through the generated mediator (ADR 0001, Generated host; the Phase 3 brief): typed and generic paths,
///     value-type and reference-type responses, <c>IRequest</c>, struct requests, the sealed cases of an abstract or closed request base, a
///     request type that is not sealed (KRX024 suppressed) left out of dispatch, <c>null</c> and unknown requests,
///     <c>AddKeryx()</c> registrations and injected parameters.
/// </summary>
[Timeout(ModuleInitializer.TestTimeout)]
public class HostRuntimeTests : HostTest
{
    internal const string Source = """
        namespace Sample;

        public interface IGreeter { string Greet(string name); }
        public sealed class Greeter(string greeting) : IGreeter { public string Greet(string name) => greeting + " " + name; }

        /// <summary>Counts the instances made, so tests can tell how often the container constructed it.</summary>
        public sealed class Identity
        {
            public static int Created;
            public int Id { get; } = Interlocked.Increment(ref Created);
        }

        public sealed record Ping : IRequest<string>;
        public static partial class PingHandler { private static string Handle(Ping request) => "pong"; }

        public sealed record Add(int Left, int Right) : IRequest<int>;
        public static partial class AddHandler { private static Task<int> Handle(Add request) => Task.FromResult(request.Left + request.Right); }

        public sealed record Greet(string Name) : IRequest<string>;
        public partial class GreetHandler
        {
            private static ValueTask<string> Handle(Greet request, [FromKeyedServices("polite")] IGreeter greeter, CancellationToken ct, string suffix = "!") =>
                new(greeter.Greet(request.Name) + suffix);
        }

        public readonly record struct Tick(int Value) : IRequest<int>;
        public static partial class TickHandler { private static int Handle(Tick request) => request.Value + 1; }

        public readonly record struct Label(int Value) : IRequest<string>;
        public partial class LabelHandler { private static string Handle(Label request, IGreeter greeter) => greeter.Greet(request.Value.ToString(System.Globalization.CultureInfo.InvariantCulture)); }

        public sealed record Touch : IRequest;
        public static partial class TouchHandler
        {
            public static int Touched;

            private static void Handle(Touch request) => Interlocked.Increment(ref Touched);
        }

        public sealed record Wait : IRequest;
        public static partial class WaitHandler { private static async Task Handle(Wait request, CancellationToken ct) => await Task.Yield(); }

        /// <summary>An abstract request base: never a request itself, so each sealed case has its own handler and it has none.</summary>
        public abstract record Animal(string Name) : IRequest<string>;

        public sealed record Dog(string Name) : Animal(Name);
        public static partial class DogHandler { private static string Handle(Dog request) => "dog " + request.Name; }

        public sealed record Cat(string Name) : Animal(Name);
        public static partial class CatHandler { private static string Handle(Cat request) => "cat " + request.Name; }

        public sealed record WhoAmI : IRequest<int>;
        public partial class WhoAmIHandler { private static int Handle(WhoAmI request, Identity identity) => identity.Id; }

        /// <summary>A stream pipeline with a context: its handler yields the <c>Identity</c> it was constructed with.</summary>
        public sealed record CountMe(int Times) : IRequest<IAsyncEnumerable<int>>;
        public partial class CountMeHandler
        {
            private static IAsyncEnumerable<int> Handle(CountMe request, Identity identity) => Repeat(identity.Id, request.Times);

            private static async IAsyncEnumerable<int> Repeat(int value, int times)
            {
                for (var i = 0; i < times; i++)
                {
                    await Task.Yield();
                    yield return value;
                }
            }
        }

        /// <summary>A publish pipeline with a context: its handler records the <c>Identity</c> it was constructed with.</summary>
        public sealed record SeenBy(System.Collections.Concurrent.ConcurrentQueue<int> Ids) : INotification;
        public partial class SeenByHandler
        {
            private static ValueTask Handle(SeenBy notification, Identity identity)
            {
                notification.Ids.Enqueue(identity.Id);
                return default;
            }
        }

        public sealed record Inspect : IRequest<string>;
        public partial class InspectHandler
        {
            private static string Handle(
                Inspect request,
                IServiceProvider services,
                IMediator mediator,
                ISender sender,
                IPublisher publisher,
                int retries = 3,
                int? limit = null,
                [FromKeyedServices("count")] int count = 7,
                [FromKeyedServices("fallback")] IGreeter? fallback = null) =>
                string.Join(
                    "|",
                    retries,
                    limit?.ToString(System.Globalization.CultureInfo.InvariantCulture) ?? "none",
                    count,
                    fallback?.Greet("x") ?? "none",
                    mediator is KeryxMediator && sender is KeryxMediator && publisher is KeryxMediator,
                    services.GetService(typeof(IMediator)) is KeryxMediator
                );
        }

        /// <summary>Generic requests are not requests (KRX012), so the host knows no handler for one.</summary>
        public sealed record Unknown<T> : IRequest<int>;

        /// <summary>The services the handlers need, registered by the tests before <c>AddKeryx()</c>.</summary>
        public static class Registrations
        {
            public static void Required(IServiceCollection services)
            {
                services.AddKeyedSingleton<IGreeter>("polite", new Greeter("hello"));
                services.AddSingleton<IGreeter>(new Greeter("hello"));
                services.AddTransient(static _ => new Identity());
            }

            public static void Optional(IServiceCollection services)
            {
                services.AddSingleton(typeof(int), 5);
                services.AddSingleton(typeof(int?), 9);
                services.AddKeyedSingleton(typeof(int), "count", 11);
                services.AddKeyedSingleton<IGreeter>("fallback", new Greeter("hi"));
            }
        }
        """;

    [Test]
    public async Task Typed_Overloads_Send_Every_Request_Shape(CancellationToken cancellationToken)
    {
        var host = await CompileHostAsync(Source, cancellationToken);
        await using var provider = BuildProvider(host, Registrations(host));
        await using var scope = provider.CreateAsyncScope();
        var mediator = scope.ServiceProvider.GetRequiredService(host.GetType("Sample.KeryxMediator", throwOnError: true)!);

        await Assert.That(await SendTyped<string>(mediator, Create(host, "Sample.Ping"), cancellationToken)).IsEqualTo("pong");
        await Assert.That(await SendTyped<int>(mediator, Create(host, "Sample.Add", 40, 2), cancellationToken)).IsEqualTo(42);
        await Assert.That(await SendTyped<string>(mediator, Create(host, "Sample.Greet", "keryx"), cancellationToken)).IsEqualTo("hello keryx!");
        await Assert.That(await SendTyped<int>(mediator, Create(host, "Sample.Tick", 41), cancellationToken)).IsEqualTo(42);
        await Assert.That(await SendTyped<string>(mediator, Create(host, "Sample.Label", 7), cancellationToken)).IsEqualTo("hello 7");
        await SendTyped(mediator, Create(host, "Sample.Touch"), cancellationToken);
        await SendTyped(mediator, Create(host, "Sample.Wait"), cancellationToken);
        await Assert.That(await SendTyped<string>(mediator, Create(host, "Sample.Dog", "rex"), cancellationToken)).IsEqualTo("dog rex");
        await Assert.That(await SendTyped<string>(mediator, Create(host, "Sample.Cat", "tom"), cancellationToken)).IsEqualTo("cat tom");
    }

    [Test]
    public async Task The_Generic_Entry_Point_Dispatches_On_The_Exact_Runtime_Type(CancellationToken cancellationToken)
    {
        var host = await CompileHostAsync(Source, cancellationToken);
        await using var provider = BuildProvider(host, Registrations(host));
        await using var scope = provider.CreateAsyncScope();
        var sender = scope.ServiceProvider.GetRequiredService<ISender>();

        await Assert.That(await sender.Send((IRequest<string>)Create(host, "Sample.Ping"), cancellationToken)).IsEqualTo("pong");
        await Assert.That(await sender.Send((IRequest<int>)Create(host, "Sample.Add", 40, 2), cancellationToken)).IsEqualTo(42);
        await Assert.That(await sender.Send((IRequest<string>)Create(host, "Sample.Greet", "keryx"), cancellationToken)).IsEqualTo("hello keryx!");
        await Assert.That(await sender.Send((IRequest<int>)Create(host, "Sample.Tick", 41), cancellationToken)).IsEqualTo(42);
        await Assert.That(await sender.Send((IRequest<string>)Create(host, "Sample.Label", 7), cancellationToken)).IsEqualTo("hello 7");
        await sender.Send((IRequest)Create(host, "Sample.Touch"), cancellationToken);
        await sender.Send((IRequest)Create(host, "Sample.Wait"), cancellationToken);

        // Each sealed case of an abstract request base goes to its own handler (ADR 0001, Requests and notifications).
        await Assert.That(await sender.Send((IRequest<string>)Create(host, "Sample.Dog", "rex"), cancellationToken)).IsEqualTo("dog rex");
        await Assert.That(await sender.Send((IRequest<string>)Create(host, "Sample.Cat", "tom"), cancellationToken)).IsEqualTo("cat tom");
    }

    [Test]
    public async Task A_Request_Type_That_Is_Not_Sealed_Is_Not_Dispatched(CancellationToken cancellationToken)
    {
        // KRX024 makes every request type sealed or abstract (or closed); a project can still turn it off. Such a type is never composed
        // (OQ-68): a referenced one is KRX038 in the host (turned off here too, so the host builds), the host's own one is its KRX024. It has
        // no typed overload and no dispatch section, so sending it throws not-found, while its sealed siblings still dispatch.
        var library = await CompileUnsealedLibraryAsync(cancellationToken);
        var result = await HostBuilder.WithLanguageVersion(Microsoft.CodeAnalysis.CSharp.LanguageVersion.Preview)
                                      .WithAnalyzer<Keryx.Analyzers.Diagnostics.MessageTypeAnalyzer>()
                                      .AddGlobalOption("dotnet_diagnostic.KRX024.severity", "none")
                                      .AddGlobalOption("dotnet_diagnostic.KRX038.severity", "none")
                                      .AddCompilationReferences(library)
                                      .AddSources(
                                           Usings
                                         + """
                                           namespace Sample;

                                           public record Mine(int Id) : IRequest<string>;
                                           public static partial class MineHandler { private static string Handle(Mine request) => "mine"; }

                                           public sealed record Ours(int Id) : IRequest<string>;
                                           public static partial class OursHandler { private static string Handle(Ours request) => "ours " + request.Id; }
                                           """
                                       )
                                      .Build()
                                      .GenerateAsync(cancellationToken);
        result.AssertCompilationWasSuccessful();
        var host = result.Assembly!;
        var open = library.Assembly!;
        await using var provider = BuildProvider(host);
        await using var scope = provider.CreateAsyncScope();
        var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();

        foreach (var type in (Type[])[open.GetType("Open.Get")!, open.GetType("Open.Items")!, host.GetType("Sample.Mine")!])
        {
            await Assert.That(mediator.GetType().GetMethods().Where(m => m.GetParameters() is [var first, ..] && first.ParameterType == type)).IsEmpty();
        }

        var get = Create(open, "Open.Get", 1);
        var notFound = ThrowsSynchronously<KeryxHandlerNotFoundException>(() => Ignore(mediator.Send((IRequest<string>)get, cancellationToken)));
        await Assert.That(notFound.RequestType).IsEqualTo(get.GetType());
        var items = Create(open, "Open.Items", 1);
        var streamNotFound = ThrowsSynchronously<KeryxHandlerNotFoundException>(() => _ = mediator.Stream((IRequest<IAsyncEnumerable<int>>)items, cancellationToken));
        await Assert.That(streamNotFound.RequestType).IsEqualTo(items.GetType());
        var mine = Create(host, "Sample.Mine", 1);
        var ownNotFound = ThrowsSynchronously<KeryxHandlerNotFoundException>(() => Ignore(mediator.Send((IRequest<string>)mine, cancellationToken)));
        await Assert.That(ownNotFound.RequestType).IsEqualTo(mine.GetType());

        await Assert.That(await mediator.Send((IRequest<string>)Create(open, "Open.Ping", 2), cancellationToken)).IsEqualTo("ping 2");
        await Assert.That(await mediator.Send((IRequest<string>)Create(open, "Open.Ship", 3), cancellationToken)).IsEqualTo("ship 3");
        await Assert.That(await mediator.Send((IRequest<string>)Create(open, "Open.Circle", 4), cancellationToken)).IsEqualTo("circle 4");
        await Assert.That(await mediator.Send((IRequest<string>)Create(host, "Sample.Ours", 5), cancellationToken)).IsEqualTo("ours 5");
    }

    /// <summary>A closed request base (C# 15, preview) with two sealed cases, each with its own handler.</summary>
    private static readonly string ClosedShapes = TestSources.ClosedTypeAttribute
                                                + """
                                                  namespace Shapes
                                                  {
                                                      public closed record Shape : IRequest<string>;
                                                      public sealed record Circle(int Radius) : Shape;
                                                      public sealed record Square(int Side) : Shape;
                                                      public static partial class CircleHandler { private static string Handle(Circle request) => "circle " + request.Radius; }
                                                      public static partial class SquareHandler { private static string Handle(Square request) => "square " + request.Side; }
                                                  }
                                                  """;

    [Test]
    [Arguments(false)]
    [Arguments(true)]
    public async Task The_Sealed_Cases_Of_A_Closed_Request_Base_Go_To_Their_Own_Handlers(bool referenced, CancellationToken cancellationToken)
    {
        // Declared in the host, or in a referenced library (where the closed base and its cases must live together): the base is never a
        // request, and each case is dispatched by its type pattern.
        var library = referenced
            ? await CompileLibraryAsync("Shapes", "using Keryx;\n" + ClosedShapes, cancellationToken, languageVersion: Microsoft.CodeAnalysis.CSharp.LanguageVersion.Preview)
            : null;
        var builder = HostBuilder.WithLanguageVersion(Microsoft.CodeAnalysis.CSharp.LanguageVersion.Preview);
        builder = library is null ? builder.AddSources(Usings + ClosedShapes) : builder.AddCompilationReferences(library).AddSources(Usings + "namespace Sample;\n");
        var result = await builder.Build().GenerateAsync(cancellationToken);
        result.AssertCompilationWasSuccessful();
        var shapes = library?.Assembly ?? result.Assembly!;
        await using var provider = BuildProvider(result.Assembly!);
        await using var scope = provider.CreateAsyncScope();
        var sender = scope.ServiceProvider.GetRequiredService<ISender>();

        await Assert.That(await sender.Send((IRequest<string>)Create(shapes, "Shapes.Circle", 2), cancellationToken)).IsEqualTo("circle 2");
        await Assert.That(await sender.Send((IRequest<string>)Create(shapes, "Shapes.Square", 3), cancellationToken)).IsEqualTo("square 3");
    }

    [Test]
    public async Task Null_And_Unknown_Requests_Throw_Synchronously(CancellationToken cancellationToken)
    {
        var host = await CompileHostAsync(Source, cancellationToken);
        await using var provider = BuildProvider(host, Registrations(host));
        await using var scope = provider.CreateAsyncScope();
        var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();

        _ = ThrowsSynchronously<ArgumentNullException>(() => Ignore(mediator.Send<int>(null!, cancellationToken)));
        _ = ThrowsSynchronously<ArgumentNullException>(() => Ignore(mediator.Stream<int>(null!, cancellationToken)));
        _ = ThrowsSynchronously<ArgumentNullException>(() => Ignore(mediator.Publish<INotification>(null!, cancellationToken)));

        var unknownType = host.GetType("Sample.Unknown`1", throwOnError: true)!.MakeGenericType(typeof(int));
        var unknown = (IRequest<int>)Activator.CreateInstance(unknownType)!;
        var exception = ThrowsSynchronously<KeryxHandlerNotFoundException>(() => Ignore(mediator.Send(unknown, cancellationToken)));
        await Assert.That(exception.RequestType).IsEqualTo(unknownType);

        // A request type from another assembly the host knows nothing about.
        var foreign = ThrowsSynchronously<KeryxHandlerNotFoundException>(() => Ignore(mediator.Send(new ForeignRequest(), cancellationToken)));
        await Assert.That(foreign.RequestType).IsEqualTo(typeof(ForeignRequest));
        await Assert.That(foreign.Message).Contains("KeryxHost MSBuild property");
    }

    [Test]
    public async Task Unknown_Stream_Requests_Throw_And_Publish_Knows_No_Types_Yet(CancellationToken cancellationToken)
    {
        var host = await CompileHostAsync(Source, cancellationToken);
        await using var provider = BuildProvider(host, Registrations(host));
        await using var scope = provider.CreateAsyncScope();
        var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();

        var exception = ThrowsSynchronously<KeryxHandlerNotFoundException>(() => Ignore(mediator.Stream(new ForeignStream(), cancellationToken)));
        await Assert.That(exception.RequestType).IsEqualTo(typeof(ForeignStream));

        var published = mediator.Publish(new ForeignNotification(), cancellationToken);
        await Assert.That(published.IsCompletedSuccessfully).IsTrue();
    }

    [Test]
    public async Task AddKeryx_Registers_Transient_Mediators_Over_One_Scope_State(CancellationToken cancellationToken)
    {
        var host = await CompileHostAsync(Source, cancellationToken);
        var services = new ServiceCollection();
        Registrations(host)(services);
        var registered = services.Count;
        AddKeryx(host, services);
        var count = services.Count;
        AddKeryx(host, services);

        // A second call adds nothing.
        await Assert.That(services.Count).IsEqualTo(count);
        var keryx = services.Skip(registered).ToArray();
        await Assert.That(keryx.All(static d => d.ImplementationFactory is not null)).IsTrue();

        // KeryxMediator, IMediator, ISender and IPublisher are transient factories that each create a mediator (owner decision 46); the
        // scope state that holds the pipeline contexts is scoped. Nothing else is registered: no handler class (owner decision 42).
        var mediatorType = host.GetType("Sample.KeryxMediator", throwOnError: true)!;
        var stateType = mediatorType.GetNestedType("__KeryxScopeState", BindingFlags.NonPublic)!;
        Type[] mediators = [mediatorType, typeof(IMediator), typeof(ISender), typeof(IPublisher)];
        await Assert.That(keryx.Select(static d => d.ServiceType)).IsEquivalentTo([.. mediators, stateType]);
        await Assert.That(keryx.Where(d => mediators.Contains(d.ServiceType)).Select(static d => d.Lifetime).ToArray())
                    .IsEquivalentTo([ServiceLifetime.Transient, ServiceLifetime.Transient, ServiceLifetime.Transient, ServiceLifetime.Transient]);
        await Assert.That(keryx.Single(d => d.ServiceType == stateType).Lifetime).IsEqualTo(ServiceLifetime.Scoped);
        await Assert.That(keryx.Where(d => !mediators.Contains(d.ServiceType)).All(static d => d.Lifetime == ServiceLifetime.Scoped)).IsTrue();

        await using var provider = services.BuildServiceProvider(new ServiceProviderOptions { ValidateScopes = true });
        var whoAmI = (IRequest<int>)Create(host, "Sample.WhoAmI");
        var state = mediatorType.GetField("__state", BindingFlags.NonPublic | BindingFlags.Instance)!;

        // Every resolve is a new mediator of the same class; the mediators of one scope share the scope's state and so its pipeline contexts
        // (each context construction resolves a new transient Identity for its handler), whichever mediator first uses a context.
        int first, firstStream, firstPublish;
        object firstState;
        await using (var scope = provider.CreateAsyncScope())
        {
            var resolved = mediators.Select(t => scope.ServiceProvider.GetRequiredService(t)).Append(scope.ServiceProvider.GetRequiredService(mediatorType)).ToArray();
            await Assert.That(resolved.All(m => m.GetType() == mediatorType)).IsTrue();
            await Assert.That(resolved.Distinct(ReferenceEqualityComparer.Instance).Count()).IsEqualTo(resolved.Length);
            await Assert.That(resolved.All(m => state.GetValue(m) is null)).IsTrue();

            var identities = new List<int>();
            foreach (var mediator in Enumerable.Reverse(resolved))
            {
                identities.Add(await ( (ISender)mediator ).Send(whoAmI, cancellationToken));
            }

            await Assert.That(identities.Distinct()).HasSingleItem();
            first = identities[0];
            firstState = scope.ServiceProvider.GetRequiredService(stateType);
            await Assert.That(resolved.All(m => ReferenceEquals(state.GetValue(m), firstState))).IsTrue();

            // A mediator resolved after the context exists uses it too.
            await Assert.That(await scope.ServiceProvider.GetRequiredService<ISender>().Send(whoAmI, cancellationToken)).IsEqualTo(first);

            // The stream and publish contexts are the scope's too (their accessors come from other emitters): each mediator, whichever
            // streams or publishes first, reaches the same one, and it is not the request pipeline's.
            var streamed = new List<int>();
            var published = new List<int>();
            foreach (var mediator in resolved)
            {
                streamed.Add(await StreamIdentityAsync(host, (ISender)mediator, cancellationToken));
                published.Add(await PublishIdentityAsync(host, (IPublisher)mediator, cancellationToken));
            }

            await Assert.That(streamed.Distinct()).HasSingleItem();
            await Assert.That(published.Distinct()).HasSingleItem();
            await Assert.That(new[] { first, streamed[0], published[0] }.Distinct().Count()).IsEqualTo(3);
            firstStream = streamed[0];
            firstPublish = published[0];
        }

        // Another scope has its own state and contexts.
        await using (var scope = provider.CreateAsyncScope())
        {
            var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
            await Assert.That(await mediator.Send(whoAmI, cancellationToken)).IsNotEqualTo(first);
            await Assert.That(state.GetValue(mediator)).IsNotNull().And.IsNotSameReferenceAs(firstState);
            var other = scope.ServiceProvider.GetRequiredService<IPublisher>();
            await Assert.That(await StreamIdentityAsync(host, mediator, cancellationToken)).IsNotEqualTo(firstStream);
            await Assert.That(await PublishIdentityAsync(host, other, cancellationToken)).IsNotEqualTo(firstPublish);
            await Assert.That(state.GetValue(other)).IsSameReferenceAs(state.GetValue(mediator));
        }

        // From the root provider a mediator resolves, as any transient does; under scope validation its first call that needs a pipeline
        // context throws, because the scope state is scoped, for a send, a stream and a publish alike. A pipeline without a context still
        // runs.
        var countMe = (IRequest<IAsyncEnumerable<int>>)Create(host, "Sample.CountMe", 1);
        var seenBy = (INotification)Create(host, "Sample.SeenBy", new System.Collections.Concurrent.ConcurrentQueue<int>());
        foreach (var serviceType in mediators)
        {
            var root = provider.GetRequiredService(serviceType);
            await Assert.That(await ( (ISender)root ).Send((IRequest<string>)Create(host, "Sample.Ping"), cancellationToken)).IsEqualTo("pong").Because(serviceType.Name);
            var exception = ThrowsSynchronously<InvalidOperationException>(() => Ignore(( (ISender)root ).Send(whoAmI, cancellationToken)));
            await Assert.That(exception.Message).Contains("__KeryxScopeState").Because(serviceType.Name);
            var streamException = ThrowsSynchronously<InvalidOperationException>(() => Ignore(( (ISender)root ).Stream(countMe, cancellationToken)));
            await Assert.That(streamException.Message).Contains("__KeryxScopeState").Because(serviceType.Name);
            var publishException = ThrowsSynchronously<InvalidOperationException>(() => Ignore(( (IPublisher)root ).Publish(seenBy, cancellationToken)));
            await Assert.That(publishException.Message).Contains("__KeryxScopeState").Because(serviceType.Name);
            await Assert.That(state.GetValue(root)).IsNull().Because(serviceType.Name);
        }
    }

    [Test]
    public async Task A_Singleton_Taking_A_Mediator_Fails_At_Its_First_Pipeline_Context(CancellationToken cancellationToken)
    {
        // The documented cost of transient mediators (owner decision 46, which supersedes decisions 35 and 38): a singleton that captures
        // KeryxMediator, IMediator, ISender or IPublisher passes ValidateOnBuild and resolves, with a mediator over the root provider; with
        // ValidateScopes its first call that needs a pipeline context throws, because the scope state is scoped. A call through a pipeline
        // without a context needs no state and runs.
        var host = await CompileHostAsync(Source, cancellationToken);
        var services = new ServiceCollection();
        Registrations(host)(services);
        AddKeryx(host, services);
        services.AddSingleton<CapturesMediator>();
        services.AddSingleton<CapturesSender>();
        services.AddSingleton<CapturesPublisher>();

        await using var provider = services.BuildServiceProvider(new ServiceProviderOptions { ValidateScopes = true, ValidateOnBuild = true });
        await using var scope = provider.CreateAsyncScope();
        var ping = (IRequest<string>)Create(host, "Sample.Ping");
        var greet = (IRequest<string>)Create(host, "Sample.Greet", "keryx");

        var senders = new (string Name, ISender Sender)[]
        {
            (nameof(CapturesMediator), scope.ServiceProvider.GetRequiredService<CapturesMediator>().Mediator),
            (nameof(CapturesSender), scope.ServiceProvider.GetRequiredService<CapturesSender>().Sender),
        };
        foreach (var (name, sender) in senders)
        {
            await Assert.That(await sender.Send(ping, cancellationToken)).IsEqualTo("pong").Because(name);
            var exception = ThrowsSynchronously<InvalidOperationException>(() => Ignore(sender.Send(greet, cancellationToken)));
            await Assert.That(exception.Message).Contains("__KeryxScopeState").Because(name);
        }

        // A stream with a context fails the same way, through either captured sender.
        var countMe = (IRequest<IAsyncEnumerable<int>>)Create(host, "Sample.CountMe", 1);
        foreach (var (name, sender) in senders)
        {
            var exception = ThrowsSynchronously<InvalidOperationException>(() => Ignore(sender.Stream(countMe, cancellationToken)));
            await Assert.That(exception.Message).Contains("__KeryxScopeState").Because(name);
        }

        // A captured publisher: a notification without a publish pipeline needs no state, one whose publish pipeline has a context throws.
        var publisher = scope.ServiceProvider.GetRequiredService<CapturesPublisher>().Publisher;
        await publisher.Publish(new ForeignNotification(), cancellationToken);
        var seenBy = (INotification)Create(host, "Sample.SeenBy", new System.Collections.Concurrent.ConcurrentQueue<int>());
        var publishException = ThrowsSynchronously<InvalidOperationException>(() => Ignore(publisher.Publish(seenBy, cancellationToken)));
        await Assert.That(publishException.Message).Contains("__KeryxScopeState").Because(nameof(CapturesPublisher));
    }

    [Test]
    public async Task Injected_Parameters_Resolve_Defaults_Keys_And_The_Mediator(CancellationToken cancellationToken)
    {
        var host = await CompileHostAsync(Source, cancellationToken);

        await using (var provider = BuildProvider(host, Registrations(host)))
        {
            await using var scope = provider.CreateAsyncScope();
            var sender = scope.ServiceProvider.GetRequiredService<ISender>();
            await Assert.That(await sender.Send((IRequest<string>)Create(host, "Sample.Inspect"), cancellationToken)).IsEqualTo("3|none|7|none|True|True");
        }

        await using (var provider = BuildProvider(
                         host,
                         services =>
                         {
                             Registrations(host)(services);
                             Call<object?>(host, "Sample.Registrations", "Optional", services);
                         }
                     ))
        {
            await using var scope = provider.CreateAsyncScope();
            var sender = scope.ServiceProvider.GetRequiredService<ISender>();
            await Assert.That(await sender.Send((IRequest<string>)Create(host, "Sample.Inspect"), cancellationToken)).IsEqualTo("5|9|11|hi x|True|True");
        }
    }

    [Test]
    public async Task Each_Scope_Creates_Its_Pipeline_Context_Once(CancellationToken cancellationToken)
    {
        var host = await CompileHostAsync(Source, cancellationToken);

        // Identity is transient, so every context construction (and every per-call resolution) gets a new one: equal identities in one
        // scope prove that the scope built its context once and reused it.
        await using var provider = BuildProvider(host, Registrations(host));
        var whoAmI = (IRequest<int>)Create(host, "Sample.WhoAmI");

        int first, again, other;
        await using (var scope = provider.CreateAsyncScope())
        {
            var sender = scope.ServiceProvider.GetRequiredService<ISender>();
            first = await sender.Send(whoAmI, cancellationToken);
            again = await sender.Send(whoAmI, cancellationToken);
        }

        await using (var scope = provider.CreateAsyncScope())
        {
            other = await scope.ServiceProvider.GetRequiredService<ISender>().Send(whoAmI, cancellationToken);
        }

        await Assert.That(again).IsEqualTo(first);
        await Assert.That(other).IsNotEqualTo(first);
    }

    /// <summary>
    ///     A library whose handlers inject a transient service and count their constructions, for the context construction tests:
    ///     <c>FetchHandler</c> and <c>FetchedHandler</c> handle one type each, <c>AnyEventHandler</c> handles both notifications of
    ///     <c>IEvent</c> (a polymorphic notification handler).
    /// </summary>
    private const string ConstructionLibrary = """
        namespace Lib;

        using System.Threading;
        using System.Threading.Tasks;
        using Keryx;

        /// <summary>A transient service: each resolution is a new identity.</summary>
        public sealed class Stamp
        {
            public static int Created;
            public int Id { get; } = Interlocked.Increment(ref Created);
        }

        public sealed record Fetch : IRequest<int>;
        public partial class FetchHandler
        {
            public static int Constructed;
            public readonly int Instance = Interlocked.Increment(ref Constructed);

            private static int Handle(Fetch request, Stamp stamp) => stamp.Id;
        }

        public interface IEvent : INotification
        {
            System.Collections.Concurrent.ConcurrentQueue<int> Ids { get; }
        }

        public sealed record Fetched(System.Collections.Concurrent.ConcurrentQueue<int> Ids) : IEvent;
        public sealed record Refetched(System.Collections.Concurrent.ConcurrentQueue<int> Ids) : IEvent;

        public partial class FetchedHandler
        {
            public static int Constructed;
            public readonly int Instance = Interlocked.Increment(ref Constructed);

            private static ValueTask Handle(Fetched notification, Stamp stamp)
            {
                notification.Ids.Enqueue(stamp.Id);
                return default;
            }
        }

        public partial class AnyEventHandler
        {
            public static int Constructed;
            public static int Handled;
            public readonly int Instance = Interlocked.Increment(ref Constructed);

            private static ValueTask Handle(IEvent notification, Stamp stamp)
            {
                Interlocked.Increment(ref Handled);
                return default;
            }
        }
        """;

    /// <summary>
    ///     A host with the same shapes as <see cref="ConstructionLibrary" />, whose handlers are its own, and an own handler of the library's
    ///     <c>Fetched</c>, whose publish context then holds an own handler's services next to two constructed referenced handlers.
    /// </summary>
    private const string ConstructionHost = """
        namespace Sample;

        public sealed record Own : IRequest<int>;
        public partial class OwnHandler
        {
            public static int Constructed;
            public readonly int Instance = Interlocked.Increment(ref Constructed);

            private static int Handle(Own request, Lib.Stamp stamp) => stamp.Id;
        }

        public sealed record Seen(System.Collections.Concurrent.ConcurrentQueue<int> Ids) : INotification;
        public partial class SeenHandler
        {
            public static int Constructed;
            public readonly int Instance = Interlocked.Increment(ref Constructed);

            private static ValueTask Handle(Seen notification, Lib.Stamp stamp)
            {
                notification.Ids.Enqueue(stamp.Id);
                return default;
            }
        }

        public partial class OnFetched
        {
            public static int Constructed;
            public readonly int Instance = Interlocked.Increment(ref Constructed);

            private static ValueTask Handle(Lib.Fetched notification, Lib.Stamp stamp)
            {
                notification.Ids.Enqueue(stamp.Id);
                return default;
            }
        }
        """;

    [Test]
    public async Task Contexts_Call_Own_Handlers_Without_Constructing_Them_And_Construct_Referenced_Handlers(CancellationToken cancellationToken)
    {
        // Owner decisions 42 and 44: AddKeryx() registers no handler class. A pipeline context resolves the services the host's own handler
        // injects and calls its static entry, so the class is never constructed; it constructs a referenced handler with new, once per scope.
        // Registrations of the handler classes that throw prove the mediator never resolves them. Fetched's context mixes both: the own
        // OnFetched's services next to the constructed FetchedHandler and AnyEventHandler. AnyEventHandler handles every IEvent, so it is
        // constructed once per publish context that holds it, Fetched's and Refetched's, in each scope (owner decision 42).
        var library = await CompileLibraryAsync("Lib", ConstructionLibrary, cancellationToken);
        var host = await CompileHostAsync(ConstructionHost, cancellationToken, library);
        var lib = library.Assembly!;
        Type[] handlerTypes =
        [
            host.GetType("Sample.OwnHandler", throwOnError: true)!,
            host.GetType("Sample.SeenHandler", throwOnError: true)!,
            lib.GetType("Lib.FetchHandler", throwOnError: true)!,
            lib.GetType("Lib.FetchedHandler", throwOnError: true)!,
            host.GetType("Sample.OnFetched", throwOnError: true)!,
            lib.GetType("Lib.AnyEventHandler", throwOnError: true)!,
        ];
        var stampType = lib.GetType("Lib.Stamp", throwOnError: true)!;
        await using var provider = BuildProvider(
            host,
            services =>
            {
                services.AddTransient(stampType, _ => Activator.CreateInstance(stampType)!);
                foreach (var handlerType in handlerTypes)
                {
                    services.AddScoped(handlerType, _ => throw new InvalidOperationException("The mediator resolved " + handlerType.Name));
                }
            }
        );

        var own = (IRequest<int>)Create(host, "Sample.Own");
        var fetch = (IRequest<int>)Create(lib, "Lib.Fetch");
        var scopes = new List<int[]>();
        for (var i = 0; i < 2; i++)
        {
            await using var scope = provider.CreateAsyncScope();
            var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
            var seen = new System.Collections.Concurrent.ConcurrentQueue<int>();
            var fetched = new System.Collections.Concurrent.ConcurrentQueue<int>();
            var refetched = new System.Collections.Concurrent.ConcurrentQueue<int>();
            int[] ids =
            [
                await mediator.Send(own, cancellationToken),
                await mediator.Send(own, cancellationToken),
                await mediator.Send(fetch, cancellationToken),
                await mediator.Send(fetch, cancellationToken),
            ];
            await mediator.Publish((INotification)Create(host, "Sample.Seen", seen), cancellationToken);
            await mediator.Publish((INotification)Create(host, "Sample.Seen", seen), cancellationToken);
            await mediator.Publish((INotification)Create(lib, "Lib.Fetched", fetched), cancellationToken);
            await mediator.Publish((INotification)Create(lib, "Lib.Fetched", fetched), cancellationToken);
            await mediator.Publish((INotification)Create(lib, "Lib.Refetched", refetched), cancellationToken);
            await mediator.Publish((INotification)Create(lib, "Lib.Refetched", refetched), cancellationToken);

            // Each pipeline's context resolves its handlers' Stamps once per scope: the same in both calls, its own per pipeline. Both of
            // Fetched's handlers that log ran in each publish, the second publish exactly as the first.
            await Assert.That(ids[1]).IsEqualTo(ids[0]);
            await Assert.That(ids[3]).IsEqualTo(ids[2]);
            await Assert.That(seen.Distinct()).HasSingleItem();
            await Assert.That(fetched.Count).IsEqualTo(4);
            await Assert.That(fetched.Skip(2)).IsEquivalentTo(fetched.Take(2), TUnit.Assertions.Enums.CollectionOrdering.Matching);
            await Assert.That(refetched).IsEmpty();
            scopes.Add([ids[0], ids[2], seen.First(), fetched.First()]);
        }

        await Assert.That(scopes.SelectMany(static ids => ids).Distinct().Count()).IsEqualTo(8);
        // AnyEventHandler ran in every publish of Fetched and Refetched: four per scope.
        await Assert.That((int)handlerTypes[5].GetField("Handled")!.GetValue(null)!).IsEqualTo(8);
        var constructed = handlerTypes.ToDictionary(static t => t.Name, static t => (int)t.GetField("Constructed")!.GetValue(null)!);
        await Assert.That(constructed["OwnHandler"]).IsEqualTo(0);
        await Assert.That(constructed["SeenHandler"]).IsEqualTo(0);
        await Assert.That(constructed["FetchHandler"]).IsEqualTo(2);
        await Assert.That(constructed["FetchedHandler"]).IsEqualTo(2);
        await Assert.That(constructed["OnFetched"]).IsEqualTo(0);
        await Assert.That(constructed["AnyEventHandler"]).IsEqualTo(4);

        // The host's own handlers keep their public constructor and InvokeAsync, for unit tests.
        var handler = New(handlerTypes[0], Activator.CreateInstance(stampType)!);
        var invoked = await (ValueTask<int>)handlerTypes[0].GetMethod("InvokeAsync", AnyMember)!.Invoke(handler, [own, cancellationToken])!;
        await Assert.That(invoked).IsGreaterThan(0);
        await Assert.That((int)handlerTypes[0].GetField("Constructed")!.GetValue(null)!).IsEqualTo(1);
    }

    /// <summary>
    ///     The injected parameter names of <see cref="Injected_Parameter_Names_Never_Collide_With_Generated_Members" />: the generated members'
    ///     own names (<c>InvokeAsync</c>, the static entry <c>__keryx_InvokeAsync</c>, a field <c>__keryx_p_InvokeAsync</c>), the invokers'
    ///     parameter names (<c>request</c>, <c>notification</c>, <c>cancellationToken</c>), the handler method's name and keywords (OQ-79).
    ///     Each parameter has its own service type, so a service that reached the wrong parameter shows in the result.
    /// </summary>
    private const string OddNames = """
        public sealed class S1 { public string Name => "1"; }
        public sealed class S2 { public string Name => "2"; }
        public sealed class S3 { public string Name => "3"; }
        public sealed class S4 { public string Name => "4"; }
        public sealed class S5 { public string Name => "5"; }
        public sealed class S6 { public string Name => "6"; }
        public sealed class S7 { public string Name => "7"; }

        public static class OddNames
        {
            public static string Of(S1 a, S2 b, S3 c, S4 d, S5 e, S6 f, S7 g) => a.Name + b.Name + c.Name + d.Name + e.Name + f.Name + g.Name;
        }
        """;

    /// <summary>The handlers of <see cref="Injected_Parameter_Names_Never_Collide_With_Generated_Members" />, in the namespace it is put in.</summary>
    private const string OddNameHandlers = """
        public sealed record OddSend(string Prefix) : IRequest<string>;
        public partial class OddSendHandler
        {
            private static string Handle(
                OddSend message,
                S1 InvokeAsync,
                S2 __keryx_InvokeAsync,
                S3 __keryx_p_InvokeAsync,
                S4 request,
                S5 cancellationToken,
                S6 Handle,
                S7 @class,
                CancellationToken ct) =>
                message.Prefix + OddNames.Of(InvokeAsync, __keryx_InvokeAsync, __keryx_p_InvokeAsync, request, cancellationToken, Handle, @class);
        }

        public sealed record OddPublish(System.Collections.Concurrent.ConcurrentQueue<string> Seen) : INotification;
        public partial class OddPublishHandler
        {
            private static ValueTask Handle(
                OddPublish message,
                S1 notification,
                S2 InvokeAsync,
                S3 __keryx_InvokeAsync,
                S4 @event,
                S5 cancellationToken,
                S6 __keryx_p_notification,
                S7 @this,
                CancellationToken ct)
            {
                message.Seen.Enqueue(OddNames.Of(notification, InvokeAsync, __keryx_InvokeAsync, @event, cancellationToken, __keryx_p_notification, @this));
                return default;
            }
        }

        public sealed record OddStream : IRequest<IAsyncEnumerable<string>>;
        public partial class OddStreamHandler
        {
            private static async IAsyncEnumerable<string> Handle(
                OddStream message,
                S1 request,
                S2 InvokeAsync,
                S3 __keryx_InvokeAsync,
                S4 @return,
                S5 @yield,
                S6 value,
                S7 @namespace,
                [System.Runtime.CompilerServices.EnumeratorCancellation] CancellationToken cancellationToken)
            {
                await Task.Yield();
                yield return OddNames.Of(request, InvokeAsync, __keryx_InvokeAsync, @return, @yield, value, @namespace);
            }
        }
        """;

    [Test]
    public async Task Injected_Parameter_Names_Never_Collide_With_Generated_Members(CancellationToken cancellationToken)
    {
        // Owner decision 50 (OQ-79): an injected parameter's field is __keryx_p_<parameterName>, a name no other generated member takes, so a
        // handler whose parameters are named like the invoker, the static entry, a field, the invokers' own parameters or keywords compiles
        // in a library (constructor and InvokeAsync) and in a host (static entry too), and each service reaches its own parameter. The
        // library's handlers run through the host's contexts, which construct them; the host's own through their static entries. A
        // parameter named __keryx_p_InvokeAsync takes the field name of the one named InvokeAsync, so the constructor assigns with this.
        const string usings = """
            #nullable enable
            using System.Collections.Generic;
            using System.Threading;
            using System.Threading.Tasks;
            using Keryx;

            """;
        var library = await CompileLibraryAsync("Lib", usings + "namespace Lib;\n\n" + OddNames + OddNameHandlers, cancellationToken);
        var hostResult = await HostBuilder.AddCompilationReferences(library)
                                          .AddSources(Usings + "namespace Sample\n{\n    using Lib;\n\n" + OddNameHandlers + "\n}\n")
                                          .Build()
                                          .GenerateAsync(cancellationToken);
        hostResult.AssertCompilationWasSuccessful();
        var host = hostResult.Assembly!;
        var lib = library.Assembly!;

        var libSend = library.Results[typeof(Analyzers.HandlerGenerator)].SyntaxTrees.Single(static t => t.FilePath.Contains("Lib.OddSendHandler.", StringComparison.Ordinal)).ToString();
        var ownSend = hostResult.Results[typeof(Analyzers.HandlerGenerator)].SyntaxTrees.Single(static t => t.FilePath.Contains("Sample.OddSendHandler.", StringComparison.Ordinal)).ToString();
        foreach (var partial in (string[])[libSend, ownSend])
        {
            await Assert.That(partial).Contains("private readonly global::Lib.S1 __keryx_p_InvokeAsync;");
            await Assert.That(partial).Contains("private readonly global::Lib.S2 __keryx_p___keryx_InvokeAsync;");
            await Assert.That(partial).Contains("private readonly global::Lib.S3 __keryx_p___keryx_p_InvokeAsync;");
            await Assert.That(partial).Contains("            this.__keryx_p_class = @class;\n");
            await Assert.That(partial).Contains("            this.__keryx_p_InvokeAsync = InvokeAsync;\n");
            await Assert.That(partial).Contains("            this.__keryx_p___keryx_p_InvokeAsync = __keryx_p_InvokeAsync;\n");
            await Assert.That(partial).Contains(" InvokeAsync(global::");
        }

        await Assert.That(libSend).DoesNotContain(" __keryx_InvokeAsync(");
        await Assert.That(ownSend).Contains("internal static global::System.Threading.Tasks.ValueTask<string> __keryx_InvokeAsync(global::Sample.OddSend request, global::Lib.S1 __keryx_p_InvokeAsync, ");

        await using var provider = BuildProvider(
            host,
            services =>
            {
                foreach (var name in (string[])["S1", "S2", "S3", "S4", "S5", "S6", "S7"])
                {
                    services.AddTransient(lib.GetType("Lib." + name, throwOnError: true)!);
                }
            }
        );
        await using var scope = provider.CreateAsyncScope();
        var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
        foreach (var (assembly, ns) in ((Assembly Assembly, string Namespace)[])[(lib, "Lib"), (host, "Sample")])
        {
            var sent = await mediator.Send((IRequest<string>)Create(assembly, ns + ".OddSend", ns + ":"), cancellationToken);
            await Assert.That(sent).IsEqualTo(ns + ":1234567");

            var seen = new System.Collections.Concurrent.ConcurrentQueue<string>();
            await mediator.Publish((INotification)Create(assembly, ns + ".OddPublish", seen), cancellationToken);
            await Assert.That(seen).IsEquivalentTo(["1234567"]);

            var streamed = new List<string>();
            await foreach (var item in mediator.Stream((IRequest<IAsyncEnumerable<string>>)Create(assembly, ns + ".OddStream"), cancellationToken))
            {
                streamed.Add(item);
            }

            await Assert.That(streamed).IsEquivalentTo(["1234567"]);
        }

        // The public constructor and InvokeAsync, which a unit test calls, take the services in the handler method's order.
        var services = Enumerable.Range(1, 7).Select(i => Activator.CreateInstance(lib.GetType("Lib.S" + i, throwOnError: true)!)!).ToArray();
        foreach (var assembly in (Assembly[])[lib, host])
        {
            var handlerType = assembly.GetTypes().Single(static t => t.Name == "OddSendHandler");
            var handler = New(handlerType, services);
            var request = Activator.CreateInstance(assembly.GetTypes().Single(static t => t.Name == "OddSend"), "unit:")!;
            var invoked = await (ValueTask<string>)handlerType.GetMethod("InvokeAsync", AnyMember)!.Invoke(handler, [request, cancellationToken])!;
            await Assert.That(invoked).IsEqualTo("unit:1234567");
        }
    }

    /// <summary>
    ///     Static containers whose handlers inject services (owner decisions 69 and 70), in a library: a request, a stream request and a
    ///     notification handler, each answering with the <c>Stamp</c> its pipeline context resolved.
    /// </summary>
    private const string StaticContainerLibrary = """
        #nullable enable
        using System.Collections.Generic;
        using System.Runtime.CompilerServices;
        using System.Threading;
        using System.Threading.Tasks;
        using Keryx;

        // The generated Invoker is internal: the host's UnitTests construct it directly, which takes InternalsVisibleTo.
        [assembly: InternalsVisibleTo("ContainerHost")]

        namespace Lib;

        public sealed class Stamp
        {
            private static int _next;
            public int Id { get; } = Interlocked.Increment(ref _next);
        }

        public static partial class Fetch
        {
            public sealed record Query : IRequest<int>;

            private static int Handle(Query request, Stamp stamp) => stamp.Id;
        }

        public static partial class Count
        {
            public sealed record Query : IRequest<IAsyncEnumerable<int>>;

            private static async IAsyncEnumerable<int> Handle(Query request, Stamp stamp, [EnumeratorCancellation] CancellationToken cancellationToken)
            {
                await Task.Yield();
                yield return stamp.Id;
            }
        }

        public sealed record Fetched(System.Collections.Concurrent.ConcurrentQueue<int> Ids) : INotification;

        public static partial class RecordFetched
        {
            private static ValueTask Handle(Fetched notification, Stamp stamp)
            {
                notification.Ids.Enqueue(stamp.Id);
                return default;
            }
        }
        """;

    /// <summary>
    ///     The host of <see cref="A_Hosts_Own_Static_Containers_Use_The_Static_Entry_And_Referenced_Ones_Their_Invoker" />: its own static
    ///     containers of the same shapes, an own handler of the library's notification, and the unit tests the ADR shows, which construct
    ///     an <c>Invoker</c> with a fake and call it (owner decision 70).
    /// </summary>
    private const string StaticContainerHost = """
        namespace Sample;

        public static partial class Own
        {
            public sealed record Query : IRequest<int>;

            private static int Handle(Query request, Lib.Stamp stamp) => stamp.Id;
        }

        public static partial class OwnCount
        {
            public sealed record Query : IRequest<IAsyncEnumerable<int>>;

            private static async IAsyncEnumerable<int> Handle(Query request, Lib.Stamp stamp, [System.Runtime.CompilerServices.EnumeratorCancellation] CancellationToken cancellationToken)
            {
                await Task.Yield();
                yield return stamp.Id;
            }
        }

        public static partial class OnFetched
        {
            private static ValueTask Handle(Lib.Fetched notification, Lib.Stamp stamp)
            {
                notification.Ids.Enqueue(-stamp.Id);
                return default;
            }
        }

        public static class UnitTests
        {
            // KRX050: a test may call the generated members directly; any other code goes through the mediator.
            #pragma warning disable KRX050
            public static int FetchWith(Lib.Stamp fake) => new Lib.Fetch.Invoker(fake).InvokeAsync(new Lib.Fetch.Query(), CancellationToken.None).Result;

            public static int OwnWith(Lib.Stamp fake) => new Own.Invoker(fake).InvokeAsync(new Own.Query(), CancellationToken.None).Result;
        }
        """;

    [Test]
    public async Task A_Hosts_Own_Static_Containers_Use_The_Static_Entry_And_Referenced_Ones_Their_Invoker(CancellationToken cancellationToken)
    {
        // Owner decision 70: a host's own static container's handler is called through its static entry with the services its pipeline
        // context resolved (decision 44), so its Invoker is never constructed; a referenced static container's Invoker is constructed by
        // the pipeline context, once per scope, exactly as a referenced handler class is (decision 42). Either way the context resolves the
        // handler's services once per scope, so both calls of a scope see the same Stamp and every scope and pipeline its own.
        var library = await CompileLibraryAsync("Lib", StaticContainerLibrary, cancellationToken);
        var hostResult = await HostBuilder.WithProjectName("ContainerHost").AddCompilationReferences(library).AddSources(Usings + StaticContainerHost).Build().GenerateAsync(cancellationToken);
        hostResult.AssertCompilationWasSuccessful();
        var host = hostResult.Assembly!;
        var lib = library.Assembly!;

        var mediatorSource = TestSources.HostSource(hostResult, Analyzers.Hosts.HostEmitter.MediatorHintName);
        await Assert.That(mediatorSource).Contains("new global::Lib.Fetch.Invoker(");
        await Assert.That(mediatorSource).Contains("new global::Lib.Count.Invoker(");
        await Assert.That(mediatorSource).Contains("new global::Lib.RecordFetched.Invoker(");
        await Assert.That(mediatorSource).Contains("global::Sample.Own.__keryx_InvokeAsync(");
        await Assert.That(mediatorSource).Contains("global::Sample.OwnCount.__keryx_InvokeAsync(");
        await Assert.That(mediatorSource).Contains("global::Sample.OnFetched.__keryx_InvokeAsync(");
        await Assert.That(mediatorSource).DoesNotContain("global::Sample.Own.Invoker");
        await Assert.That(mediatorSource).DoesNotContain("global::Sample.OwnCount.Invoker");
        await Assert.That(mediatorSource).DoesNotContain("global::Sample.OnFetched.Invoker");
        // The host's own Invoker stays public, with [KeryxHandler], for the hosts that reference this one; the container carries none.
        var ownInvoker = host.GetType("Sample.Own+Invoker", throwOnError: true)!;
        await Assert.That(ownInvoker.IsNestedAssembly).IsTrue();
        await Assert.That(ownInvoker.GetCustomAttribute<Keryx.Internal.KeryxHandlerAttribute>()).IsNotNull();
        await Assert.That(host.GetType("Sample.Own", throwOnError: true)!.GetCustomAttribute<Keryx.Internal.KeryxHandlerAttribute>()).IsNull();

        var stampType = lib.GetType("Lib.Stamp", throwOnError: true)!;
        await using var provider = BuildProvider(host, services => services.AddTransient(stampType));
        var scopes = new List<int[]>();
        for (var i = 0; i < 2; i++)
        {
            await using var scope = provider.CreateAsyncScope();
            var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
            var fetched = new System.Collections.Concurrent.ConcurrentQueue<int>();
            int[] ids =
            [
                await mediator.Send((IRequest<int>)Create(lib, "Lib.Fetch+Query"), cancellationToken),
                await mediator.Send((IRequest<int>)Create(lib, "Lib.Fetch+Query"), cancellationToken),
                await mediator.Send((IRequest<int>)Create(host, "Sample.Own+Query"), cancellationToken),
                await mediator.Send((IRequest<int>)Create(host, "Sample.Own+Query"), cancellationToken),
                await Single(mediator.Stream((IRequest<IAsyncEnumerable<int>>)Create(lib, "Lib.Count+Query"), cancellationToken)),
                await Single(mediator.Stream((IRequest<IAsyncEnumerable<int>>)Create(lib, "Lib.Count+Query"), cancellationToken)),
                await Single(mediator.Stream((IRequest<IAsyncEnumerable<int>>)Create(host, "Sample.OwnCount+Query"), cancellationToken)),
                await Single(mediator.Stream((IRequest<IAsyncEnumerable<int>>)Create(host, "Sample.OwnCount+Query"), cancellationToken)),
            ];
            await mediator.Publish((INotification)Create(lib, "Lib.Fetched", fetched), cancellationToken);
            await mediator.Publish((INotification)Create(lib, "Lib.Fetched", fetched), cancellationToken);

            for (var pair = 0; pair < ids.Length; pair += 2)
            {
                await Assert.That(ids[pair + 1]).IsEqualTo(ids[pair]).Because($"pipeline {pair / 2} resolves its Stamp once per scope");
            }

            // One publish context: the referenced Invoker and the own static entry share its one Stamp (owner decision 43).
            var published = fetched.ToArray();
            await Assert.That(published.Length).IsEqualTo(4);
            await Assert.That(published.Select(Math.Abs).Distinct()).HasSingleItem();
            await Assert.That(published.Count(static id => id > 0)).IsEqualTo(2);
            scopes.Add([ids[0], ids[2], ids[4], ids[6], Math.Abs(published[0])]);
        }

        await Assert.That(scopes.SelectMany(static ids => ids).Distinct().Count()).IsEqualTo(10);

        // Unit tests construct an Invoker with a fake and call it: new Lib.Fetch.Invoker(fake).InvokeAsync(query, ct).
        var fake = Activator.CreateInstance(stampType)!;
        var fakeId = (int)stampType.GetProperty("Id")!.GetValue(fake)!;
        await Assert.That(Call<int>(host, "Sample.UnitTests", "FetchWith", fake)).IsEqualTo(fakeId);
        await Assert.That(Call<int>(host, "Sample.UnitTests", "OwnWith", fake)).IsEqualTo(fakeId);

        static async Task<int> Single(IAsyncEnumerable<int> items)
        {
            var all = new List<int>();
            await foreach (var item in items)
            {
                all.Add(item);
            }

            return all.Single();
        }
    }

    [Test]
    public async Task Injected_Parameter_Names_Never_Collide_With_A_Static_Containers_Invoker(CancellationToken cancellationToken)
    {
        // The handlers of Injected_Parameter_Names_Never_Collide_With_Generated_Members as static containers (owner decision 70): the
        // fields, the constructor and InvokeAsync go on the generated Invoker, whose constructor parameters keep the handler method's
        // names (one of them named Invoker here) and assign through this., and the host's own containers get the static entry.
        const string usings = """
            #nullable enable
            using System.Collections.Generic;
            using System.Threading;
            using System.Threading.Tasks;
            using Keryx;

            """;
        var handlers = OddNameHandlers.Replace("public partial class Odd", "public static partial class Odd", StringComparison.Ordinal)
                                      .Replace("S7 @class,", "S7 Invoker,", StringComparison.Ordinal)
                                      .Replace("Handle, @class);", "Handle, Invoker);", StringComparison.Ordinal);
        await Assert.That(handlers).Contains("S7 Invoker,");
        var library = await CompileLibraryAsync("Lib", usings + "namespace Lib;\n\n" + OddNames + handlers, cancellationToken);
        var hostResult = await HostBuilder.AddCompilationReferences(library)
                                          .AddSources(Usings + "namespace Sample\n{\n    using Lib;\n\n" + handlers + "\n}\n")
                                          .Build()
                                          .GenerateAsync(cancellationToken);
        hostResult.AssertCompilationWasSuccessful();
        var host = hostResult.Assembly!;
        var lib = library.Assembly!;

        var libSend = library.Results[typeof(Analyzers.HandlerGenerator)].SyntaxTrees.Single(static t => t.FilePath.Contains("Lib.OddSendHandler.", StringComparison.Ordinal)).ToString();
        var ownSend = hostResult.Results[typeof(Analyzers.HandlerGenerator)].SyntaxTrees.Single(static t => t.FilePath.Contains("Sample.OddSendHandler.", StringComparison.Ordinal)).ToString();
        foreach (var partial in (string[])[libSend, ownSend])
        {
            await Assert.That(partial).Contains("internal sealed class Invoker");
            await Assert.That(partial).Contains("private readonly global::Lib.S7 __keryx_p_Invoker;");
            await Assert.That(partial).Contains("                this.__keryx_p_Invoker = Invoker;\n");
            await Assert.That(partial).Contains("                this.__keryx_p___keryx_p_InvokeAsync = __keryx_p_InvokeAsync;\n");
            await Assert.That(partial).Contains("this.__keryx_p_InvokeAsync, this.__keryx_p___keryx_InvokeAsync, ");
        }

        await Assert.That(libSend).DoesNotContain(" __keryx_InvokeAsync(");
        await Assert.That(ownSend).Contains("internal static global::System.Threading.Tasks.ValueTask<string> __keryx_InvokeAsync(global::Sample.OddSend request, global::Lib.S1 __keryx_p_InvokeAsync, ");

        await using var provider = BuildProvider(
            host,
            services =>
            {
                foreach (var name in (string[])["S1", "S2", "S3", "S4", "S5", "S6", "S7"])
                {
                    services.AddTransient(lib.GetType("Lib." + name, throwOnError: true)!);
                }
            }
        );
        await using var scope = provider.CreateAsyncScope();
        var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
        foreach (var (assembly, ns) in ((Assembly Assembly, string Namespace)[])[(lib, "Lib"), (host, "Sample")])
        {
            var sent = await mediator.Send((IRequest<string>)Create(assembly, ns + ".OddSend", ns + ":"), cancellationToken);
            await Assert.That(sent).IsEqualTo(ns + ":1234567");

            var seen = new System.Collections.Concurrent.ConcurrentQueue<string>();
            await mediator.Publish((INotification)Create(assembly, ns + ".OddPublish", seen), cancellationToken);
            await Assert.That(seen).IsEquivalentTo(["1234567"]);

            var streamed = new List<string>();
            await foreach (var item in mediator.Stream((IRequest<IAsyncEnumerable<string>>)Create(assembly, ns + ".OddStream"), cancellationToken))
            {
                streamed.Add(item);
            }

            await Assert.That(streamed).IsEquivalentTo(["1234567"]);
        }

        // The Invoker's public constructor and InvokeAsync, which a unit test calls, take the services in the handler method's order.
        var services = Enumerable.Range(1, 7).Select(i => Activator.CreateInstance(lib.GetType("Lib.S" + i, throwOnError: true)!)!).ToArray();
        foreach (var assembly in (Assembly[])[lib, host])
        {
            var invokerType = assembly.GetTypes().Single(static t => t is { Name: "Invoker", DeclaringType.Name: "OddSendHandler" });
            var invoker = New(invokerType, services);
            var request = Activator.CreateInstance(assembly.GetTypes().Single(static t => t.Name == "OddSend"), "unit:")!;
            var invoked = await (ValueTask<string>)invokerType.GetMethod("InvokeAsync", AnyMember)!.Invoke(invoker, [request, cancellationToken])!;
            await Assert.That(invoked).IsEqualTo("unit:1234567");
        }
    }

    [Test]
    public async Task FrozenDictionary_Dispatch_Sends_Each_Request_To_Its_Own_Handler(CancellationToken cancellationToken)
    {
        // Above the threshold the generic entry point looks the index up and switches on it; every arm reinterprets the request with
        // Unsafe.As, and all R{n} share one layout, so a mismatched index or arm would quietly answer with another handler's response.
        var count = Analyzers.Hosts.HostEmitter.DispatchThreshold + 1;
        var host = await CompileHostAsync(HostGeneratorTests.ManyRequests(count), cancellationToken);
        await using var provider = BuildProvider(host);
        await using var scope = provider.CreateAsyncScope();
        var mediator = scope.ServiceProvider.GetRequiredService(host.GetType("Sample.KeryxMediator", throwOnError: true)!);
        var sender = (ISender)mediator;

        await Assert.That(mediator.GetType().GetField("__requestTypes", BindingFlags.NonPublic | BindingFlags.Static)).IsNotNull();
        object one = 1;
        for (var i = 0; i < count; i++)
        {
            var request = (IRequest<int>)Create(host, $"Sample.R{i:00}", one);
            await Assert.That(await sender.Send(request, cancellationToken)).IsEqualTo(1 + i).Because($"R{i:00} through ISender");
        }

        var last = count - 1;
        await Assert.That(await SendTyped<int>(mediator, Create(host, $"Sample.R{last:00}", 1), cancellationToken)).IsEqualTo(1 + last);

        // An unknown type takes the default arm (index -1) and throws before a task is returned.
        var foreign = ThrowsSynchronously<KeryxHandlerNotFoundException>(() => Ignore(sender.Send(new ForeignRequest(), cancellationToken)));
        await Assert.That(foreign.RequestType).IsEqualTo(typeof(ForeignRequest));
    }

    /// <summary>
    ///     The host's own registrations of the services its handlers need (<c>Sample.Registrations.Required</c>). <c>Identity</c> is transient,
    ///     so each pipeline context of <c>WhoAmIHandler</c>, <c>CountMeHandler</c> and <c>SeenByHandler</c> gets a new one when it is built: tests
    ///     count pipeline context constructions (requests, streams and publishes) with it.
    /// </summary>
    internal static Action<IServiceCollection> Registrations(Assembly host) => services => Call<object?>(host, "Sample.Registrations", "Required", services);

    /// <summary>Streams <c>Sample.CountMe</c> once through <paramref name="sender" /> and answers the one identity it yields.</summary>
    internal static async Task<int> StreamIdentityAsync(Assembly host, ISender sender, CancellationToken cancellationToken)
    {
        var ids = new List<int>();
        await foreach (var id in sender.Stream((IRequest<IAsyncEnumerable<int>>)Create(host, "Sample.CountMe", 2), cancellationToken))
        {
            ids.Add(id);
        }

        return ids.Distinct().Single();
    }

    /// <summary>Publishes <c>Sample.SeenBy</c> once through <paramref name="publisher" /> and answers the identity its handler recorded.</summary>
    internal static async Task<int> PublishIdentityAsync(Assembly host, IPublisher publisher, CancellationToken cancellationToken)
    {
        var ids = new System.Collections.Concurrent.ConcurrentQueue<int>();
        await publisher.Publish((INotification)Create(host, "Sample.SeenBy", ids), cancellationToken);
        return ids.Single();
    }

    private static async Task SendTyped(object mediator, object request, CancellationToken cancellationToken)
    {
        var overload = mediator.GetType().GetMethod("Send", BindingFlags.Public | BindingFlags.Instance, [request.GetType(), typeof(CancellationToken)])!;
        await (ValueTask)overload.Invoke(mediator, [request, cancellationToken])!;
    }

    private static async Task<T> SendTyped<T>(object mediator, object request, CancellationToken cancellationToken)
    {
        var overload = mediator.GetType().GetMethod("Send", BindingFlags.Public | BindingFlags.Instance, [request.GetType(), typeof(CancellationToken)])!;
        return await (ValueTask<T>)overload.Invoke(mediator, [request, cancellationToken])!;
    }

    /// <summary>Calls the mediator and asserts that it throws before returning a task: behaviors never see these exceptions.</summary>
    private static TException ThrowsSynchronously<TException>(Action call)
        where TException : Exception
    {
        try
        {
            call();
        }
        catch (TException exception)
        {
            return exception;
        }

        throw new InvalidOperationException($"Expected {typeof(TException).Name} to be thrown synchronously.");
    }

    private static void Ignore<T>(ValueTask<T> task) => _ = task.AsTask();

    private static void Ignore(ValueTask task) => _ = task.AsTask();

    private static void Ignore<T>(IAsyncEnumerable<T> stream) => _ = stream;

    private sealed record ForeignRequest : IRequest<int>;

    private sealed record ForeignStream : IRequest<IAsyncEnumerable<int>>;

    private sealed record ForeignNotification : INotification;

    private sealed class CapturesMediator(IMediator mediator)
    {
        public IMediator Mediator { get; } = mediator;
    }

    private sealed class CapturesSender(ISender sender)
    {
        public ISender Sender { get; } = sender;
    }

    private sealed class CapturesPublisher(IPublisher publisher)
    {
        public IPublisher Publisher { get; } = publisher;
    }

    /// <summary>The generated members of a handler class are internal.</summary>
    private const BindingFlags AnyMember = BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;

    /// <summary>Constructs a handler class (or a static container's Invoker) through its internal generated constructor.</summary>
    private static object New(Type type, params object[] arguments) =>
        Activator.CreateInstance(type, AnyMember & ~BindingFlags.Static, null, arguments, null)!;
}
