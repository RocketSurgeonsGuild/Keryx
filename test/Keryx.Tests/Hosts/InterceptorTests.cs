using System.Collections.Concurrent;
using System.Reflection;
using System.Text.RegularExpressions;
using Keryx.Analyzers;
using Keryx.Analyzers.Diagnostics;
using Keryx.Analyzers.Hosts;
using Microsoft.CodeAnalysis;
using Microsoft.Extensions.DependencyInjection;
using Rocket.Surgery.Extensions.Testing.SourceGenerators;

namespace Keryx.Tests.Hosts;

/// <summary>
///     The host's interceptors (owner decision 61; ADR 0001, Typed overloads): the host's own calls of <c>ISender.Send</c>,
///     <c>ISender.Stream</c> and <c>IPublisher.Publish</c> through <c>ISender</c>, <c>IPublisher</c> or <c>IMediator</c>, whose argument's
///     static type has a typed overload on <c>KeryxMediator</c>, go to that overload when the receiver is the host's mediator, and make the
///     interface call otherwise; nothing else is intercepted, and a host without the <c>Keryx.Generated</c> interceptors namespace or with
///     <c>KeryxInterceptCalls</c> false gets no interceptors. The interceptors change nothing observable: results, exceptions and diagnostics
///     are those of the generic path.
/// </summary>
[Timeout(ModuleInitializer.TestTimeout)]
public class InterceptorTests : HostTest
{
    /// <summary>The message types and handlers every test here composes, and a test double of <c>IMediator</c>.</summary>
    private const string Messages = """
        namespace Sample;

        public sealed record Ping(int Id) : IRequest<string>;
        public static partial class PingHandler
        {
            /// <summary>The stack the last <c>Ping</c> was handled on, to tell the typed overload's path from generic dispatch's.</summary>
            public static string? Stack;

            private static string Handle(Ping request)
            {
                Stack = new System.Diagnostics.StackTrace().ToString();
                return "ping " + request.Id;
            }
        }

        public sealed record Find(int Id) : IRequest<string?>;
        public static partial class FindHandler { private static string? Handle(Find request) => request.Id > 0 ? "found " + request.Id : null; }

        public readonly record struct Tick(int Value) : IRequest<int>;
        public static partial class TickHandler { private static int Handle(Tick request) => request.Value + 1; }

        public sealed record Count(int Times) : IRequest<IAsyncEnumerable<int>>;
        public static partial class CountHandler
        {
            private static IAsyncEnumerable<int> Handle(Count request) => Repeat(request.Times);

            private static async IAsyncEnumerable<int> Repeat(int times)
            {
                for (var i = 0; i < times; i++)
                {
                    await Task.Yield();
                    yield return i;
                }
            }
        }

        public static class Log
        {
            public static readonly System.Collections.Concurrent.ConcurrentQueue<string> Entries = new();
        }

        /// <summary>A sealed notification.</summary>
        public sealed record Placed(int Id) : INotification;
        public static partial class PlacedHandler
        {
            private static ValueTask Handle(Placed notification)
            {
                Log.Entries.Enqueue("placed " + notification.Id);
                return default;
            }
        }

        /// <summary>A notification that is not sealed, with a derived one: a handler of <c>Moved</c> receives both.</summary>
        public record Moved(int Id) : INotification;
        public sealed record MovedFar(int Id) : Moved(Id);
        public static partial class MovedHandler
        {
            private static ValueTask Handle(Moved notification)
            {
                Log.Entries.Enqueue("moved " + notification.Id + " " + notification.GetType().Name);
                return default;
            }
        }

        public static partial class MovedFarHandler
        {
            private static ValueTask Handle(MovedFar notification)
            {
                Log.Entries.Enqueue("far " + notification.Id);
                return default;
            }
        }

        /// <summary>A struct notification: a typed overload takes it as it is, and <c>Publish&lt;INotification&gt;</c> boxes it.</summary>
        public readonly record struct Beeped(int Id) : INotification;
        public static partial class BeepedHandler
        {
            private static ValueTask Handle(Beeped notification)
            {
                Log.Entries.Enqueue("beeped " + notification.Id);
                return default;
            }
        }

        /// <summary>
        ///     Two notifications with a user-defined conversion between them: <c>Publish&lt;NoteB&gt;(noteA)</c> publishes the <c>NoteB</c>
        ///     the conversion makes, so the argument's type before the conversion says nothing about the object passed.
        /// </summary>
        public sealed record NoteA(int Id) : INotification;
        public sealed record NoteB(int Id, string Text) : INotification
        {
            public static implicit operator NoteB(NoteA note) => new(note.Id * 100, "converted");
        }

        public static partial class NoteAHandler
        {
            private static ValueTask Handle(NoteA notification)
            {
                Log.Entries.Enqueue("noteA " + notification.Id);
                return default;
            }
        }

        public static partial class NoteBHandler
        {
            private static ValueTask Handle(NoteB notification)
            {
                Log.Entries.Enqueue("noteB " + notification.Id + " " + notification.Text);
                return default;
            }
        }

        /// <summary>An <c>IMediator</c> that records each call it receives, by method, runtime argument type and type argument.</summary>
        public sealed class Recorder : IMediator
        {
            public readonly List<string> Calls = new();

            public ValueTask<TResponse> Send<TResponse>(IRequest<TResponse> request, CancellationToken cancellationToken = default)
            {
                Calls.Add("Send " + request.GetType().Name + " " + typeof(TResponse).Name);
                return new(default(TResponse)!);
            }

            public ValueTask Send(IRequest request, CancellationToken cancellationToken = default)
            {
                Calls.Add("Send " + request.GetType().Name);
                return default;
            }

            public IAsyncEnumerable<TItem> Stream<TItem>(IRequest<IAsyncEnumerable<TItem>> request, CancellationToken cancellationToken = default)
            {
                Calls.Add("Stream " + request.GetType().Name + " " + typeof(TItem).Name);
                return Empty<TItem>();
            }

            public IAsyncEnumerable<TItem> Stream<TResponse, TItem>(IRequest<TResponse> request, CancellationToken cancellationToken = default) =>
                throw new NotSupportedException();

            public ValueTask<TResult> Send<TResult, T1>(IRequest<Kesult<TResult, T1>> request, CancellationToken cancellationToken = default) =>
                throw new NotSupportedException();

            public ValueTask<TResult> Send<TResult, T1, T2>(IRequest<Kesult<TResult, T1, T2>> request, CancellationToken cancellationToken = default) =>
                throw new NotSupportedException();

            public ValueTask<TResult> Send<TResult, T1, T2, T3>(IRequest<Kesult<TResult, T1, T2, T3>> request, CancellationToken cancellationToken = default) =>
                throw new NotSupportedException();

            public ValueTask<TResult> Send<TResult, T1, T2, T3, T4>(IRequest<Kesult<TResult, T1, T2, T3, T4>> request, CancellationToken cancellationToken = default) =>
                throw new NotSupportedException();

            public ValueTask<TResult> Send<TResult, T1, T2, T3, T4, T5>(IRequest<Kesult<TResult, T1, T2, T3, T4, T5>> request, CancellationToken cancellationToken = default) =>
                throw new NotSupportedException();

            public ValueTask<TResult> Send<TResult, T1, T2, T3, T4, T5, T6>(IRequest<Kesult<TResult, T1, T2, T3, T4, T5, T6>> request, CancellationToken cancellationToken = default) =>
                throw new NotSupportedException();

            public ValueTask<TResult> Send<TResult, T1, T2, T3, T4, T5, T6, T7>(IRequest<Kesult<TResult, T1, T2, T3, T4, T5, T6, T7>> request, CancellationToken cancellationToken = default) =>
                throw new NotSupportedException();

            public ValueTask<TResult> Send<TResult, T1, T2, T3, T4, T5, T6, T7, T8>(IRequest<Kesult<TResult, T1, T2, T3, T4, T5, T6, T7, T8>> request, CancellationToken cancellationToken = default) =>
                throw new NotSupportedException();

            public ValueTask Publish<TNotification>(TNotification notification, CancellationToken cancellationToken = default)
                where TNotification : INotification
            {
                Calls.Add("Publish " + notification.GetType().Name + " " + typeof(TNotification).Name);
                return default;
            }

            private static async IAsyncEnumerable<TItem> Empty<TItem>()
            {
                await Task.CompletedTask;
                yield break;
            }
        }

        """;

    /// <summary>
    ///     The calls the run tests make: each one through a receiver of an interface type, so each one is intercepted, except
    ///     <c>PublishConverted</c>, whose user-defined conversion passes another object than its argument.
    /// </summary>
    private const string Calls = """
        public static class Calls
        {
            public static ValueTask<string> SendThroughSender(ISender sender, Ping request) => sender.Send(request);

            public static ValueTask<string> SendThroughMediator(IMediator mediator, Ping request, CancellationToken cancellationToken) =>
                mediator.Send(request, cancellationToken);

            public static ValueTask<string?> SendNullable(ISender sender, Find request) => sender.Send(request);

        #nullable disable
            public static ValueTask<string> SendOblivious(ISender sender, Find request) => sender.Send(request);
        #nullable restore

            public static ValueTask<int> SendStruct(ISender sender, Tick request) => sender.Send(request);

            public static IAsyncEnumerable<int> Stream(IMediator mediator, Count request) => mediator.Stream(request);

            public static ValueTask PublishSealed(IPublisher publisher, Placed notification) => publisher.Publish(notification);

            public static ValueTask PublishThroughMediator(IMediator mediator, Placed notification) => mediator.Publish(notification);

            public static ValueTask PublishUnsealed(IPublisher publisher, Moved notification) => publisher.Publish(notification);

            public static ValueTask PublishAsInterface(IPublisher publisher, Placed notification) => publisher.Publish<INotification>(notification);

            public static ValueTask PublishStruct(IPublisher publisher, Beeped notification) => publisher.Publish(notification);

            public static ValueTask PublishStructAsInterface(IPublisher publisher, Beeped notification) => publisher.Publish<INotification>(notification);

            public static ValueTask PublishConverted(IPublisher publisher, NoteA notification) => publisher.Publish<NoteB>(notification);
        }
        """;

    /// <summary>
    ///     Two more test doubles of <c>IMediator</c> for the run tests, kept out of <see cref="Messages" /> so the interceptor snapshot's
    ///     sources stay the same.
    /// </summary>
    private const string Receivers = """

        /// <summary>An <c>IMediator</c> that keeps the call stack of each call it receives.</summary>
        public sealed class StackRecorder : IMediator
        {
            public readonly List<string> Stacks = new();

            public ValueTask<TResponse> Send<TResponse>(IRequest<TResponse> request, CancellationToken cancellationToken = default)
            {
                Stacks.Add(new System.Diagnostics.StackTrace().ToString());
                return new(default(TResponse)!);
            }

            public ValueTask Send(IRequest request, CancellationToken cancellationToken = default)
            {
                Stacks.Add(new System.Diagnostics.StackTrace().ToString());
                return default;
            }

            public IAsyncEnumerable<TItem> Stream<TItem>(IRequest<IAsyncEnumerable<TItem>> request, CancellationToken cancellationToken = default)
            {
                Stacks.Add(new System.Diagnostics.StackTrace().ToString());
                return Empty<TItem>();
            }

            public IAsyncEnumerable<TItem> Stream<TResponse, TItem>(IRequest<TResponse> request, CancellationToken cancellationToken = default) =>
                throw new NotSupportedException();

            public ValueTask<TResult> Send<TResult, T1>(IRequest<Kesult<TResult, T1>> request, CancellationToken cancellationToken = default) =>
                throw new NotSupportedException();

            public ValueTask<TResult> Send<TResult, T1, T2>(IRequest<Kesult<TResult, T1, T2>> request, CancellationToken cancellationToken = default) =>
                throw new NotSupportedException();

            public ValueTask<TResult> Send<TResult, T1, T2, T3>(IRequest<Kesult<TResult, T1, T2, T3>> request, CancellationToken cancellationToken = default) =>
                throw new NotSupportedException();

            public ValueTask<TResult> Send<TResult, T1, T2, T3, T4>(IRequest<Kesult<TResult, T1, T2, T3, T4>> request, CancellationToken cancellationToken = default) =>
                throw new NotSupportedException();

            public ValueTask<TResult> Send<TResult, T1, T2, T3, T4, T5>(IRequest<Kesult<TResult, T1, T2, T3, T4, T5>> request, CancellationToken cancellationToken = default) =>
                throw new NotSupportedException();

            public ValueTask<TResult> Send<TResult, T1, T2, T3, T4, T5, T6>(IRequest<Kesult<TResult, T1, T2, T3, T4, T5, T6>> request, CancellationToken cancellationToken = default) =>
                throw new NotSupportedException();

            public ValueTask<TResult> Send<TResult, T1, T2, T3, T4, T5, T6, T7>(IRequest<Kesult<TResult, T1, T2, T3, T4, T5, T6, T7>> request, CancellationToken cancellationToken = default) =>
                throw new NotSupportedException();

            public ValueTask<TResult> Send<TResult, T1, T2, T3, T4, T5, T6, T7, T8>(IRequest<Kesult<TResult, T1, T2, T3, T4, T5, T6, T7, T8>> request, CancellationToken cancellationToken = default) =>
                throw new NotSupportedException();

            public ValueTask Publish<TNotification>(TNotification notification, CancellationToken cancellationToken = default)
                where TNotification : INotification
            {
                Stacks.Add(new System.Diagnostics.StackTrace().ToString());
                return default;
            }

            private static async IAsyncEnumerable<TItem> Empty<TItem>()
            {
                await Task.CompletedTask;
                yield break;
            }
        }

        /// <summary>An <c>IMediator</c> whose every method throws <see cref="Error" /> synchronously, as a failing decorator would.</summary>
        public sealed class Thrower : IMediator
        {
            public static readonly InvalidOperationException Error = new("thrown by the receiver");

            public ValueTask<TResponse> Send<TResponse>(IRequest<TResponse> request, CancellationToken cancellationToken = default) => throw Error;

            public ValueTask Send(IRequest request, CancellationToken cancellationToken = default) => throw Error;

            public IAsyncEnumerable<TItem> Stream<TItem>(IRequest<IAsyncEnumerable<TItem>> request, CancellationToken cancellationToken = default) => throw Error;

            public IAsyncEnumerable<TItem> Stream<TResponse, TItem>(IRequest<TResponse> request, CancellationToken cancellationToken = default) =>
                throw Error;

            public ValueTask<TResult> Send<TResult, T1>(IRequest<Kesult<TResult, T1>> request, CancellationToken cancellationToken = default) =>
                throw Error;

            public ValueTask<TResult> Send<TResult, T1, T2>(IRequest<Kesult<TResult, T1, T2>> request, CancellationToken cancellationToken = default) =>
                throw Error;

            public ValueTask<TResult> Send<TResult, T1, T2, T3>(IRequest<Kesult<TResult, T1, T2, T3>> request, CancellationToken cancellationToken = default) =>
                throw Error;

            public ValueTask<TResult> Send<TResult, T1, T2, T3, T4>(IRequest<Kesult<TResult, T1, T2, T3, T4>> request, CancellationToken cancellationToken = default) =>
                throw Error;

            public ValueTask<TResult> Send<TResult, T1, T2, T3, T4, T5>(IRequest<Kesult<TResult, T1, T2, T3, T4, T5>> request, CancellationToken cancellationToken = default) =>
                throw Error;

            public ValueTask<TResult> Send<TResult, T1, T2, T3, T4, T5, T6>(IRequest<Kesult<TResult, T1, T2, T3, T4, T5, T6>> request, CancellationToken cancellationToken = default) =>
                throw Error;

            public ValueTask<TResult> Send<TResult, T1, T2, T3, T4, T5, T6, T7>(IRequest<Kesult<TResult, T1, T2, T3, T4, T5, T6, T7>> request, CancellationToken cancellationToken = default) =>
                throw Error;

            public ValueTask<TResult> Send<TResult, T1, T2, T3, T4, T5, T6, T7, T8>(IRequest<Kesult<TResult, T1, T2, T3, T4, T5, T6, T7, T8>> request, CancellationToken cancellationToken = default) =>
                throw Error;

            public ValueTask Publish<TNotification>(TNotification notification, CancellationToken cancellationToken = default)
                where TNotification : INotification =>
                throw Error;
        }

        """;

    /// <summary>A host with the interceptors namespace in its parse options, as <c>build/Keryx.targets</c> gives a host.</summary>
    private GeneratorTestContextBuilder InterceptingHost => HostBuilder.WithFeature("InterceptorsNamespaces", InterceptedCalls.Namespace);

    [Test]
    public async Task Should_Generate_Interceptors(CancellationToken cancellationToken)
    {
        // A request, a struct request, a stream request, a sealed, a non-sealed and a struct notification, through each receiver type.
        var result = await InterceptingHost
                          .AddSources(
                               Usings
                             + Messages
                             + """
                               public static class Snapshot
                               {
                                   public static async Task Run(ISender sender, IPublisher publisher, IMediator mediator)
                                   {
                                       _ = await sender.Send(new Ping(1));
                                       _ = await mediator.Send(new Ping(2));
                                       _ = await sender.Send(new Tick(3));
                                       _ = await mediator.Send(new Tick(4));
                                       await foreach (var item in sender.Stream(new Count(1))) { }
                                       await foreach (var item in mediator.Stream(new Count(2))) { }
                                       await publisher.Publish(new Placed(5));
                                       await mediator.Publish(new Placed(6));
                                       await publisher.Publish(new Moved(7));
                                       await mediator.Publish(new Moved(8));
                                       await publisher.Publish<INotification>(new Placed(9));
                                       await publisher.Publish(new Beeped(10));
                                       await mediator.Publish<INotification>(new Beeped(11));
                                   }
                               }
                               """
                           )
                          .Build()
                          .GenerateAsync(cancellationToken);

        result.AssertCompilationWasSuccessful();
        await VerifyInterceptors(result);
    }

    /// <summary>
    ///     Each line ending with <c>// yes</c> holds a call that is intercepted (in a lambda converted to a delegate and in a query over an array
    ///     too), each ending with <c>// no</c> one that is not: a receiver typed
    ///     as <c>KeryxMediator</c> (which binds the typed overload, or its own generic method), an argument typed as <c>IRequest&lt;T&gt;</c>,
    ///     a cast to it, an abstract request base or <c>INotification</c>, a request type that is not composed (not sealed, or without a
    ///     handler), a receiver of another type (a class, an interface derived from <c>ISender</c>, a type parameter), a call in a generic
    ///     method, an argument after a user-defined conversion (class to class, struct to class, class to struct: the object passed is the
    ///     conversion's result), a type argument the generated file cannot name (a private nested interface), and a call in an expression
    ///     tree, written as a lambda or made by a query over <c>IQueryable</c> (whose shape would change).
    /// </summary>
    [Test]
    public async Task Intercepts_Only_Calls_Whose_Argument_Type_Has_A_Typed_Overload(CancellationToken cancellationToken)
    {
        var source = Usings
                   + "using System.Linq;\n"
                   + Messages
                   + """
                     public abstract record Animal(string Name) : IRequest<string>;
                     public sealed record Dog(string Name) : Animal(Name);
                     public static partial class DogHandler { private static string Handle(Dog request) => "dog"; }

                     /// <summary>Not sealed (KRX024, which this test does not run): never composed, so it has no typed overload.</summary>
                     public record Open(int Id) : IRequest<string>;
                     public static partial class OpenHandler { private static string Handle(Open request) => "open"; }

                     /// <summary>No handler: not composed.</summary>
                     public sealed record Orphan : IRequest<int>;

                     public interface IMySender : ISender { }

                     /// <summary>User-defined conversions between a struct and a class notification, both ways.</summary>
                     public readonly record struct SNote(int Id) : INotification
                     {
                         public static implicit operator SNote(CNote note) => new(note.Id);
                     }

                     public sealed record CNote(int Id) : INotification
                     {
                         public static implicit operator CNote(SNote note) => new(note.Id);
                     }

                     public static partial class SNoteHandler { private static ValueTask Handle(SNote notification) => default; }
                     public static partial class CNoteHandler { private static ValueTask Handle(CNote notification) => default; }

                     public static class Outer
                     {
                         private interface IPrivateEvent : INotification { }
                         public sealed record Evt(int Id) : IPrivateEvent;

                         public static ValueTask Raise(IPublisher publisher) => publisher.Publish<IPrivateEvent>(new Evt(1)); // no
                     }

                     public static partial class EvtHandler { private static ValueTask Handle(Outer.Evt notification) => default; }

                     internal static class Cases
                     {
                         public static async Task Run(ISender sender, IPublisher publisher, IMediator mediator, KeryxMediator typed, Recorder recorder, IMySender mine, CancellationToken ct)
                         {
                             _ = await sender.Send(new Ping(1)); // yes
                             _ = await mediator.Send(new Ping(1)); // yes
                             _ = await sender.Send(cancellationToken: ct, request: new Ping(1)); // yes
                             ISender? maybe = sender;
                             _ = await (maybe?.Send(new Ping(1)) ?? default); // yes
                             await publisher.Publish(new Placed(1)); // yes
                             await foreach (var item in mediator.Stream(new Count(1))) { } // yes
                             Func<ValueTask<string>> later = () => sender.Send(new Ping(1)); // yes
                             var listed = from p in new[] { new Ping(1) } select sender.Send(p, default); // yes
                             _ = await typed.Send(new Ping(1)); // no
                             _ = await typed.Send<string>(new Ping(1)); // no
                             await typed.Publish(new Placed(1)); // no
                             IRequest<string> request = new Ping(1);
                             _ = await sender.Send(request); // no
                             _ = await sender.Send((IRequest<string>)new Ping(1)); // no
                             Animal animal = new Dog("rex");
                             _ = await sender.Send(animal); // no
                             INotification notification = new Placed(1);
                             await publisher.Publish(notification); // no
                             _ = await sender.Send(new Open(1)); // no
                             _ = await sender.Send(new Orphan()); // no
                             _ = await recorder.Send(new Ping(1)); // no
                             _ = await Generic(sender, new Ping(1)); // no
                             System.Linq.Expressions.Expression<Func<ValueTask<string>>> tree = () => sender.Send(new Ping(1), default); // no
                             var query = from p in System.Linq.Queryable.AsQueryable(new[] { new Ping(1) }) select sender.Send(p, default); // no
                             _ = await mine.Send(new Ping(1)); // no
                             _ = await Constrained(sender); // no
                             await publisher.Publish<NoteB>(new NoteA(1)); // no
                             await publisher.Publish<CNote>(new SNote(1)); // no
                             await publisher.Publish<SNote>(new CNote(1)); // no
                         }

                         private static ValueTask<T> Generic<T>(ISender sender, IRequest<T> request) => sender.Send(request); // no

                         private static ValueTask<string> Constrained<T>(T sender) where T : ISender => sender.Send(new Ping(1)); // no
                     }
                     """;
        var result = await InterceptingHost.AddReferences(typeof(System.Linq.Expressions.Expression).Assembly, typeof(Queryable).Assembly, typeof(Enumerable).Assembly)
                                           .AddSource("Host.cs", source)
                                           .Build()
                                           .GenerateAsync(cancellationToken);

        result.AssertCompilationWasSuccessful();
        var lines = source.Split('\n');
        var expected = Enumerable.Range(1, lines.Length).Where(line => lines[line - 1].TrimEnd().EndsWith("// yes", StringComparison.Ordinal)).ToArray();
        await Assert.That(lines.Count(static line => line.TrimEnd().EndsWith("// no", StringComparison.Ordinal))).IsEqualTo(21);
        await Assert.That(InterceptedLines(result)).IsEquivalentTo(expected);
    }

    /// <summary>
    ///     No interceptors unless the host is one, its <c>KeryxInterceptCalls</c> is not <c>false</c> and its parse options let interceptors
    ///     be declared in <c>Keryx.Generated</c> (its <c>InterceptorsNamespaces</c> feature lists the namespace itself or a parent): a project
    ///     whose <c>InterceptorsNamespaces</c> lost the namespace compiles without them instead of failing with CS9137. The older
    ///     <c>InterceptorsPreviewNamespaces</c> feature alone does not count, since the compiler reports CS9137 with only that one.
    /// </summary>
    [Test]
    [Arguments(true, "InterceptorsNamespaces", "Keryx.Generated", null, true)]
    [Arguments(true, "InterceptorsNamespaces", "My.Interceptors;Keryx.Generated", null, true)]
    [Arguments(true, "InterceptorsNamespaces", "Keryx", null, true)]
    [Arguments(true, "InterceptorsPreviewNamespaces", "Keryx.Generated", null, false)]
    [Arguments(true, "InterceptorsNamespaces", "Keryx.Generated", "true", true)]
    [Arguments(true, "InterceptorsNamespaces", "Keryx.Generated", "false", false)]
    [Arguments(true, "InterceptorsNamespaces", "Keryx.Generated", "False", false)]
    [Arguments(true, "InterceptorsNamespaces", "My.Interceptors", null, false)]
    [Arguments(true, "InterceptorsNamespaces", "Keryx.Generated.Other", null, false)]
    [Arguments(true, null, null, null, false)]
    [Arguments(false, "InterceptorsNamespaces", "Keryx.Generated", null, false)]
    public async Task Interceptors_Need_A_Host_The_Property_And_The_Namespace(
        bool isHost,
        string? feature,
        string? namespaces,
        string? interceptCalls,
        bool expected,
        CancellationToken cancellationToken
    )
    {
        var builder = HostGenerators.WithKeryxHost(isHost);
        if (feature is not null)
        {
            builder = builder.WithFeature(feature, namespaces!);
        }

        if (interceptCalls is not null)
        {
            builder = builder.AddGlobalOption(BuildProperties.KeryxInterceptCalls, interceptCalls);
        }

        var result = await builder.AddSources(Usings + Messages + Calls).Build().GenerateAsync(cancellationToken);

        result.AssertCompilationWasSuccessful();
        var interceptors = result.Results[typeof(HostGenerator)].SyntaxTrees.Any(static t => t.FilePath.EndsWith(HostEmitter.InterceptorsHintName, StringComparison.Ordinal));
        await Assert.That(interceptors).IsEqualTo(expected);
    }

    /// <summary>
    ///     The call candidates do no semantic work unless the tree's parse options allow the interceptors namespace, which the build files give
    ///     only a host whose <c>KeryxInterceptCalls</c> is not <c>false</c>: a project that is not a host, and a host that opted out, have
    ///     calls but no call candidate outputs.
    /// </summary>
    [Test]
    [Arguments(false, null, false)]
    [Arguments(true, "false", false)]
    [Arguments(true, null, true)]
    public async Task Calls_Are_Only_Examined_Where_The_Interceptors_Namespace_Is_Allowed(
        bool isHost,
        string? interceptCalls,
        bool expected,
        CancellationToken cancellationToken
    )
    {
        var builder = HostGenerators.WithKeryxHost(isHost).WithIncrementalTracking();
        if (expected)
        {
            builder = builder.WithFeature("InterceptorsNamespaces", InterceptedCalls.Namespace);
        }

        if (interceptCalls is not null)
        {
            builder = builder.AddGlobalOption(BuildProperties.KeryxInterceptCalls, interceptCalls);
        }

        var result = ( await builder.AddSources(Usings + Messages + Calls).Build().GenerateAsync(cancellationToken) ).RunResult<HostGenerator>();

        var candidates = result.TrackedSteps.TryGetValue(TrackingNames.HostCallCandidates, out var steps) ? steps.SelectMany(static s => s.Outputs).Count() : 0;
        await Assert.That(candidates > 0).IsEqualTo(expected).Because($"{candidates} call candidate outputs");
    }

    /// <summary>
    ///     A host below C# 14 gets no host sources, interceptors included, even with the interceptors namespace and a call to intercept, and
    ///     KRX022 stays the only error (an interceptor would name a <c>KeryxMediator</c> that was never generated).
    /// </summary>
    [Test]
    public async Task A_Host_Below_CSharp_14_Gets_No_Interceptors(CancellationToken cancellationToken)
    {
        var result = await InterceptingHost.WithLanguageVersion(Microsoft.CodeAnalysis.CSharp.LanguageVersion.CSharp13)
                                           .WithAnalyzer<LanguageVersionAnalyzer>()
                                           .AddSources(Usings + Messages + Calls)
                                           .Build()
                                           .GenerateAsync(cancellationToken);

        await Assert.That(result.Results[typeof(HostGenerator)].SyntaxTrees).IsEmpty();
        var errors = result.FinalDiagnostics.Concat(result.AnalyzerResults.Values.SelectMany(static r => r.Diagnostics))
                           .Where(static d => d.Severity == DiagnosticSeverity.Error)
                           .Select(static d => d.Id)
                           .Distinct();
        await Assert.That(errors).IsEquivalentTo(["KRX022"]);
    }

    /// <summary>
    ///     A host that targets a framework older than <c>net10.0</c> gets no host sources, interceptors included, even with the interceptors
    ///     namespace and a call to intercept: KRX031 is its only diagnostic.
    /// </summary>
    [Test]
    public async Task A_Host_Below_Net10_Gets_No_Interceptors(CancellationToken cancellationToken)
    {
        var result = await InterceptingHost.WithTargetFramework(".NETStandard", "v2.0")
                                           .AddSources(Usings + Messages + Calls)
                                           .Build()
                                           .GenerateAsync(cancellationToken);

        var host = result.Results[typeof(HostGenerator)];
        await Assert.That(host.SyntaxTrees).IsEmpty();
        await Assert.That(host.Diagnostics.Select(static d => d.Id)).IsEquivalentTo(["KRX031"]);
    }

    /// <summary>
    ///     A file name may hold characters that end a <c>//</c> comment (<c>\n</c>, U+2028): the location comment shows them as <c>?</c>, so
    ///     the rest of the name is not read as code.
    /// </summary>
    [Test]
    public async Task A_File_Name_That_Would_End_The_Location_Comment_Is_Escaped(CancellationToken cancellationToken)
    {
        var result = await InterceptingHost.AddSources(Usings + Messages)
                                           .AddSource(
                                                "Odd\nName\u2028 x.cs",
                                                Usings + "namespace Sample; public static class OddCalls { public static ValueTask<string> Send(ISender sender) => sender.Send(new Ping(1)); }"
                                            )
                                           .Build()
                                           .GenerateAsync(cancellationToken);

        result.AssertCompilationWasSuccessful();
        var interceptors = TestSources.HostSource(result, HostEmitter.InterceptorsHintName);
        await Assert.That(interceptors).Contains("        // Odd?Name? x.cs(");
    }

    /// <summary>
    ///     The host's mediator returns through the interceptors what generic dispatch returns, and the typed overload ran: the handler's stack,
    ///     under a call written against <c>ISender</c>, has the typed <c>Send</c> and not generic <c>Send&lt;TResponse&gt;</c>. The interceptor
    ///     is <c>AggressiveInlining</c> (owner decision 65), and a stack trace's text leaves out a method with that flag even where it was not
    ///     inlined, so its own frame is not checked. The not-sealed notification is still dispatched by its runtime type, and
    ///     <c>Publish&lt;INotification&gt;</c> reaches the same handlers.
    /// </summary>
    [Test]
    public async Task The_Host_Mediator_Gives_The_Results_Of_The_Generic_Path(CancellationToken cancellationToken)
    {
        var host = await CompileInterceptingHostAsync(cancellationToken);
        await using var provider = BuildProvider(host);
        await using var scope = provider.CreateAsyncScope();
        var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
        var ping = Create(host, "Sample.Ping", 7);

        var generic = await mediator.Send((IRequest<string>)ping, cancellationToken);
        var genericStack = Stack(host);
        await Assert.That(await Invoke<ValueTask<string>>(host, "SendThroughSender", mediator, ping)).IsEqualTo(generic);
        var interceptedStack = Stack(host);
        await Assert.That(generic).IsEqualTo("ping 7");
        await Assert.That(interceptedStack).Contains("Calls.SendThroughSender(ISender sender, Ping request)");
        await Assert.That(interceptedStack).Contains("KeryxMediator.Send(Ping request");
        await Assert.That(interceptedStack).DoesNotContain("Send[TResponse]");
        await Assert.That(genericStack).DoesNotContain("KeryxInterceptors");
        await Assert.That(genericStack).Contains("Send[TResponse]");

        await Assert.That(await Invoke<ValueTask<string>>(host, "SendThroughMediator", mediator, ping, cancellationToken)).IsEqualTo("ping 7");
        var found = Create(host, "Sample.Find", 3);
        var missing = Create(host, "Sample.Find", 0);
        foreach (var method in (string[])["SendNullable", "SendOblivious"])
        {
            await Assert.That(await Invoke<ValueTask<string?>>(host, method, mediator, found)).IsEqualTo("found 3");
            await Assert.That(await Invoke<ValueTask<string?>>(host, method, mediator, missing)).IsNull();
        }

        var tick = Create(host, "Sample.Tick", 41);
        await Assert.That(await Invoke<ValueTask<int>>(host, "SendStruct", mediator, tick)).IsEqualTo(await mediator.Send((IRequest<int>)tick, cancellationToken));
        await Assert.That(await Invoke<ValueTask<int>>(host, "SendStruct", mediator, tick)).IsEqualTo(42);

        var items = new List<int>();
        await foreach (var item in Invoke<IAsyncEnumerable<int>>(host, "Stream", mediator, Create(host, "Sample.Count", 3)))
        {
            items.Add(item);
        }

        await Assert.That(items).IsEquivalentTo([0, 1, 2]);

        var log = Log(host);
        await Invoke<ValueTask>(host, "PublishSealed", mediator, Create(host, "Sample.Placed", 1));
        await Invoke<ValueTask>(host, "PublishThroughMediator", mediator, Create(host, "Sample.Placed", 2));
        await Invoke<ValueTask>(host, "PublishAsInterface", mediator, Create(host, "Sample.Placed", 3));
        await Invoke<ValueTask>(host, "PublishUnsealed", mediator, Create(host, "Sample.Moved", 4));
        await Invoke<ValueTask>(host, "PublishUnsealed", mediator, Create(host, "Sample.MovedFar", 5));
        await Invoke<ValueTask>(host, "PublishStruct", mediator, Create(host, "Sample.Beeped", 6));
        await Invoke<ValueTask>(host, "PublishStructAsInterface", mediator, Create(host, "Sample.Beeped", 7));
        await Invoke<ValueTask>(host, "PublishConverted", mediator, Create(host, "Sample.NoteA", 8));
        var intercepting = log.ToArray();
        log.Clear();
        await PublishGeneric(host, mediator, "Sample.Placed", Create(host, "Sample.Placed", 1));
        await PublishGeneric(host, mediator, "Sample.Placed", Create(host, "Sample.Placed", 2));
        await mediator.Publish((INotification)Create(host, "Sample.Placed", 3), cancellationToken);
        await PublishGeneric(host, mediator, "Sample.Moved", Create(host, "Sample.Moved", 4));
        await PublishGeneric(host, mediator, "Sample.Moved", Create(host, "Sample.MovedFar", 5));
        await PublishGeneric(host, mediator, "Sample.Beeped", Create(host, "Sample.Beeped", 6));
        await mediator.Publish((INotification)Create(host, "Sample.Beeped", 7), cancellationToken);
        await PublishGeneric(host, mediator, "Sample.NoteB", Create(host, "Sample.NoteB", 800, "converted"));

        await Assert.That(string.Join(" | ", intercepting)).IsEqualTo(string.Join(" | ", log));
        await Assert.That(intercepting)
                    .IsEquivalentTo(["placed 1", "placed 2", "placed 3", "moved 4 Moved", "far 5", "moved 5 MovedFar", "beeped 6", "beeped 7", "noteB 800 converted"]);
    }

    /// <summary>
    ///     A <see langword="null" /> argument throws what generic dispatch throws, synchronously: an <c>ArgumentNullException</c> for the same
    ///     parameter, with the same message; a <see langword="null" /> receiver is the <c>NullReferenceException</c> of the interface call.
    /// </summary>
    [Test]
    public async Task Null_Arguments_And_Receivers_Throw_What_The_Generic_Path_Throws(CancellationToken cancellationToken)
    {
        var host = await CompileInterceptingHostAsync(cancellationToken);
        await using var provider = BuildProvider(host);
        await using var scope = provider.CreateAsyncScope();
        var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();

        var send = Throws<ArgumentNullException>(() => Ignore(Invoke<ValueTask<string>>(host, "SendThroughSender", mediator, null)));
        var genericSend = Throws<ArgumentNullException>(() => Ignore(mediator.Send<string>(null!, cancellationToken)));
        await Assert.That((send.ParamName, send.Message)).IsEqualTo((genericSend.ParamName, genericSend.Message));
        await Assert.That(send.ParamName).IsEqualTo("request");

        var stream = Throws<ArgumentNullException>(() => _ = Invoke<IAsyncEnumerable<int>>(host, "Stream", mediator, null));
        var genericStream = Throws<ArgumentNullException>(() => _ = mediator.Stream<int>(null!, cancellationToken));
        await Assert.That((stream.ParamName, stream.Message)).IsEqualTo((genericStream.ParamName, genericStream.Message));

        // Each against generic Publish with the type argument the call has without interception.
        foreach (var (method, typeArgument) in ((string, string)[])[("PublishSealed", "Sample.Placed"), ("PublishUnsealed", "Sample.Moved"), ("PublishAsInterface", "Keryx.INotification")])
        {
            var publish = Throws<ArgumentNullException>(() => Ignore(Invoke<ValueTask>(host, method, mediator, null)));
            var genericPublish = Throws<ArgumentNullException>(() => Ignore(PublishGeneric(host, mediator, typeArgument, null)));
            await Assert.That((publish.ParamName, publish.Message)).IsEqualTo((genericPublish.ParamName, genericPublish.Message)).Because(method);
        }

        _ = Throws<NullReferenceException>(() => Ignore(Invoke<ValueTask<string>>(host, "SendThroughSender", null, Create(host, "Sample.Ping", 1))));
        _ = Throws<NullReferenceException>(() => Ignore(Invoke<ValueTask>(host, "PublishSealed", null, Create(host, "Sample.Placed", 1))));
    }

    /// <summary>
    ///     Any other receiver (a test double, a decorator) gets the original interface call, with the same type argument: the recorder sees
    ///     every intercepted call as the generic method, <c>Publish&lt;INotification&gt;</c> included, and receives each one from the
    ///     interceptors' non-inlined fallback helper (owner decision 65), whose frame a call that is not intercepted does not have.
    /// </summary>
    [Test]
    public async Task Another_Receiver_Gets_The_Interface_Call(CancellationToken cancellationToken)
    {
        var host = await CompileInterceptingHostAsync(cancellationToken);
        var recorder = Create(host, "Sample.Recorder");
        await CallEachInterceptorAsync(host, recorder, cancellationToken);

        var calls = (List<string>)recorder.GetType().GetField("Calls")!.GetValue(recorder)!;
        await Assert.That(string.Join(" | ", calls))
                    .IsEqualTo(
                         "Send Ping String | Send Ping String | Send Find String | Send Tick Int32 | Stream Count Int32 | Publish Placed Placed"
                       + " | Publish MovedFar Moved | Publish Placed INotification | Publish Beeped Beeped | Publish Beeped INotification"
                     );

        var stackRecorder = Create(host, "Sample.StackRecorder");
        var stacks = (List<string>)stackRecorder.GetType().GetField("Stacks")!.GetValue(stackRecorder)!;
        await CallEachInterceptorAsync(host, stackRecorder, cancellationToken);
        await Assert.That(stacks.Count).IsEqualTo(calls.Count);
        foreach (var (call, stack) in calls.Zip(stacks))
        {
            await Assert.That(stack).Contains("KeryxInterceptors.__").Because(call);
            await Assert.That(stack).Contains("Fallback(").Because(call);
        }

        // The generic path's control: the same receiver called without interception has no frame of the interceptors' class.
        stacks.Clear();
        _ = await ( (ISender)stackRecorder ).Send((IRequest<string>)Create(host, "Sample.Ping", 10), cancellationToken);
        await PublishGeneric(host, (IPublisher)stackRecorder, "Sample.Placed", Create(host, "Sample.Placed", 11));
        await Assert.That(stacks.Count).IsEqualTo(2);
        foreach (var stack in stacks)
        {
            await Assert.That(stack).DoesNotContain("KeryxInterceptors");
        }
    }

    /// <summary>
    ///     Any other receiver's exceptions come out of the interceptors unchanged and synchronously, as from the interface call: the receiver's
    ///     own exception instance, and a <see langword="null" /> argument reaches the receiver as it is (the recorder's own
    ///     <c>NullReferenceException</c>, not the typed overload's <c>ArgumentNullException</c>).
    /// </summary>
    [Test]
    public async Task Another_Receiver_Throws_Through_The_Interceptors_What_It_Throws(CancellationToken cancellationToken)
    {
        var host = await CompileInterceptingHostAsync(cancellationToken);
        var thrower = Create(host, "Sample.Thrower");
        var error = (Exception)host.GetType("Sample.Thrower", throwOnError: true)!.GetField("Error")!.GetValue(null)!;

        var thrown = new Exception[]
        {
            Throws<InvalidOperationException>(() => Ignore(Invoke<ValueTask<string>>(host, "SendThroughSender", thrower, Create(host, "Sample.Ping", 1)))),
            Throws<InvalidOperationException>(() => Ignore(Invoke<ValueTask<int>>(host, "SendStruct", thrower, Create(host, "Sample.Tick", 2)))),
            Throws<InvalidOperationException>(() => _ = Invoke<IAsyncEnumerable<int>>(host, "Stream", thrower, Create(host, "Sample.Count", 1))),
            Throws<InvalidOperationException>(() => Ignore(Invoke<ValueTask>(host, "PublishSealed", thrower, Create(host, "Sample.Placed", 3)))),
            Throws<InvalidOperationException>(() => Ignore(Invoke<ValueTask>(host, "PublishStruct", thrower, Create(host, "Sample.Beeped", 4)))),
        };
        foreach (var exception in thrown)
        {
            await Assert.That(exception).IsSameReferenceAs(error);
        }

        var recorder = Create(host, "Sample.Recorder");
        var nulls = new Exception[]
        {
            Throws<NullReferenceException>(() => Ignore(Invoke<ValueTask<string>>(host, "SendThroughSender", recorder, null))),
            Throws<NullReferenceException>(() => _ = Invoke<IAsyncEnumerable<int>>(host, "Stream", recorder, null)),
            Throws<NullReferenceException>(() => Ignore(Invoke<ValueTask>(host, "PublishSealed", recorder, null))),
        };
        foreach (var exception in nulls)
        {
            await Assert.That(exception.StackTrace).Contains("Recorder.");
        }
    }

    /// <summary>KRX021 still reports the boxing of a struct request at an intercepted call: the analyzer sees the call as written.</summary>
    [Test]
    public async Task KRX021_Still_Reports_A_Boxed_Struct_Request_At_An_Intercepted_Call(CancellationToken cancellationToken)
    {
        var result = await InterceptingHost.WithAnalyzer<StructRequestAnalyzer>().AddSources(Usings + Messages + Calls).Build().GenerateAsync(cancellationToken);

        result.AssertCompilationWasSuccessful(DiagnosticSeverity.Error);
        await Assert.That(InterceptedLines(result)).IsNotEmpty();
        var boxed = result.AnalyzerResults[typeof(StructRequestAnalyzer)].Diagnostics.Where(static d => d.Id == "KRX021").ToArray();
        await Assert.That(boxed.Length).IsEqualTo(1);
        await Assert.That(boxed[0].Location.SourceTree!.GetText(cancellationToken).ToString(boxed[0].Location.SourceSpan)).IsEqualTo("request");
    }

    /// <summary>Each intercepted call of <c>Calls</c> through <paramref name="receiver" />, the struct ones and the stream included.</summary>
    private static async Task CallEachInterceptorAsync(Assembly host, object receiver, CancellationToken cancellationToken)
    {
        _ = await Invoke<ValueTask<string>>(host, "SendThroughSender", receiver, Create(host, "Sample.Ping", 1));
        _ = await Invoke<ValueTask<string>>(host, "SendThroughMediator", receiver, Create(host, "Sample.Ping", 2), cancellationToken);
        _ = await Invoke<ValueTask<string?>>(host, "SendNullable", receiver, Create(host, "Sample.Find", 3));
        _ = await Invoke<ValueTask<int>>(host, "SendStruct", receiver, Create(host, "Sample.Tick", 4));
        await foreach (var _ in Invoke<IAsyncEnumerable<int>>(host, "Stream", receiver, Create(host, "Sample.Count", 1))) { }
        await Invoke<ValueTask>(host, "PublishSealed", receiver, Create(host, "Sample.Placed", 5));
        await Invoke<ValueTask>(host, "PublishUnsealed", receiver, Create(host, "Sample.MovedFar", 6));
        await Invoke<ValueTask>(host, "PublishAsInterface", receiver, Create(host, "Sample.Placed", 7));
        await Invoke<ValueTask>(host, "PublishStruct", receiver, Create(host, "Sample.Beeped", 8));
        await Invoke<ValueTask>(host, "PublishStructAsInterface", receiver, Create(host, "Sample.Beeped", 9));
    }

    private async Task<Assembly> CompileInterceptingHostAsync(CancellationToken cancellationToken)
    {
        var result = await InterceptingHost.AddSources(Usings + Messages + Calls + Receivers).Build().GenerateAsync(cancellationToken);
        result.AssertCompilationWasSuccessful();
        await Assert.That(InterceptedLines(result).Length).IsEqualTo(12);
        return result.Assembly!;
    }

    /// <summary>The source lines of the calls the generated interceptors name in their location comments.</summary>
    private static int[] InterceptedLines(GeneratorTestResults result) =>
        result.Results[typeof(HostGenerator)].SyntaxTrees.SingleOrDefault(static t => t.FilePath.EndsWith(HostEmitter.InterceptorsHintName, StringComparison.Ordinal)) is { } tree
            ? [.. Regex.Matches(tree.ToString(), @"// [^\s(]+\((\d+),\d+\)\n").Select(static m => int.Parse(m.Groups[1].Value, System.Globalization.CultureInfo.InvariantCulture))]
            : [];

    private static T Invoke<T>(Assembly host, string method, params object?[] arguments) =>
        (T)host.GetType("Sample.Calls", throwOnError: true)!
               .GetMethod(method, BindingFlags.Public | BindingFlags.Static)!
               .Invoke(null, BindingFlags.DoNotWrapExceptions, binder: null, arguments, culture: null)!;

    /// <summary>
    ///     Generic <c>IPublisher.Publish&lt;TNotification&gt;</c> with the type argument named, called through reflection so nothing
    ///     intercepts it: the path a call has without interception.
    /// </summary>
    private static ValueTask PublishGeneric(Assembly host, IPublisher publisher, string typeArgument, object? notification) =>
        (ValueTask)typeof(IPublisher).GetMethod(nameof(IPublisher.Publish))!
                                     .MakeGenericMethod(typeArgument == "Keryx.INotification" ? typeof(INotification) : host.GetType(typeArgument, throwOnError: true)!)
                                     .Invoke(publisher, BindingFlags.DoNotWrapExceptions, binder: null, [notification, CancellationToken.None], culture: null)!;

    private static string Stack(Assembly host) => (string)host.GetType("Sample.PingHandler", throwOnError: true)!.GetField("Stack")!.GetValue(null)!;

    private static ConcurrentQueue<string> Log(Assembly host) =>
        (ConcurrentQueue<string>)host.GetType("Sample.Log", throwOnError: true)!.GetField("Entries")!.GetValue(null)!;

    private static void Ignore<T>(ValueTask<T> task) => _ = task.AsTask();

    private static void Ignore(ValueTask task) => _ = task.AsTask();

    private static TException Throws<TException>(Action call)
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
}
