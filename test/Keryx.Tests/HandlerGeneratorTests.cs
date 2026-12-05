using Keryx.Analyzers;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Keryx.Tests;

/// <summary>
///     Snapshots of the handler generator's output for every handler shape (ADR 0001, Handlers; the Phase 2 brief).
/// </summary>
[Timeout(ModuleInitializer.TestTimeout)]
public class HandlerGeneratorTests : GeneratorTest
{
    private const string Usings = """
        #nullable enable
        using System;
        using System.Collections.Generic;
        using System.Runtime.CompilerServices;
        using System.Threading;
        using System.Threading.Tasks;
        using Keryx;
        using Microsoft.Extensions.DependencyInjection;

        """;

    [Test]
    public async Task Should_Run_Without_Diagnostics_On_A_Compilation_Without_Handlers(CancellationToken cancellationToken)
    {
        var result = await Builder
                          .AddSources(
                               """
                               namespace Sample;

                               public sealed class NotAHandler
                               {
                                   public int Value { get; set; }
                               }
                               """
                           )
                          .Build()
                          .GenerateAsync(cancellationToken);

        await Verify(result);
    }

    [Test]
    public async Task Should_Generate_Instance_Handler_With_Injected_Parameters(CancellationToken cancellationToken)
    {
        var result = await Generate(
            """
            namespace Sample;

            public interface IOrderRepository { }

            public partial class CreateOrder
            {
                public sealed record Command(string Sku, int Quantity) : IRequest<Guid>;

                private static ValueTask<Guid> Handle(Command request, IOrderRepository orders, CancellationToken ct) => new(Guid.Empty);
            }
            """,
            cancellationToken
        );

        await Verify(result);
    }

    /// <summary>
    ///     A static container whose handler injects services (owner decisions 69 and 70): the fields, the constructor and the instance
    ///     <c>InvokeAsync</c> go on a nested generated <c>Invoker</c>, which carries <c>[KeryxHandler]</c> (with the attached behaviors,
    ///     keys, defaults and <c>[HandlerOrder]</c> the other shapes copy) and <c>[GeneratedCode]</c> at type level; the container's own
    ///     partial gets nothing outside a host. Request, stream request and notification handlers alike; a parameter named <c>Invoker</c>
    ///     takes the constructor parameter's name and the field <c>__keryx_p_Invoker</c>.
    /// </summary>
    [Test]
    public async Task Should_Generate_An_Invoker_For_A_Static_Container_With_Injected_Parameters(CancellationToken cancellationToken)
    {
        var result = await Generate(StaticContainers, cancellationToken);

        await Verify(result);
    }

    /// <summary>
    ///     The same static containers in a host: the <c>Invoker</c> is generated as in a library (a host referencing this one constructs it)
    ///     and the container also gets the static entry <c>__keryx_InvokeAsync</c>, which the host's own pipelines call (owner decision 70).
    ///     A host's internal container gets no <c>[KeryxHandler]</c>; a container whose signature mentions an internal type gets an
    ///     <c>internal</c> <c>Invoker</c> with internal members, and no <c>[KeryxHandler]</c>.
    /// </summary>
    [Test]
    public async Task Should_Generate_An_Invoker_And_The_Static_Entry_For_A_Static_Container_In_A_Host(CancellationToken cancellationToken)
    {
        var result = await Generate(
            StaticContainers
          + """

            internal interface IInternalClock { }

            public static partial class Stamp
            {
                public sealed record Command : IRequest<int>;

                private static int Handle(Command request, IInternalClock clock) => 1;
            }

            internal static partial class Hidden
            {
                public sealed record Command : IRequest<int>;

                private static int Handle(Command request, IOrderRepository orders) => 1;
            }
            """,
            cancellationToken,
            host: true
        );

        await Verify(result);
    }

    /// <summary>
    ///     Instance handler classes (owner decisions 69 and 72 to 80): the generated half has the manifest attribute (with the attached
    ///     behaviors and <c>[HandlerOrder]</c> the other shapes copy, and no <c>StaticInvoker</c>) and an instance <c>InvokeAsync</c> with the
    ///     usual return adaptation, and nothing else: no fields, no constructor and no static entry. Request (primary constructor, ordinary
    ///     constructor, none), <c>IRequest</c>, stream request, notification, a base class, a top-level class and a non-static container
    ///     that nests its own request.
    /// </summary>
    [Test]
    public async Task Should_Generate_An_Instance_InvokeAsync_For_Instance_Handler_Classes(CancellationToken cancellationToken)
    {
        var result = await Generate(InstanceHandlers, cancellationToken);

        await Verify(result);
    }

    /// <summary>
    ///     The same instance handler classes in a host: the same text (no static entry), and, for a public class whose constructor is
    ///     <c>internal</c> or takes an <c>internal</c> service, no <c>[KeryxHandler]</c> (OQ-103: a host that referenced this one could not
    ///     construct it), while its <c>InvokeAsync</c> keeps the accessibility its signature gives it.
    /// </summary>
    [Test]
    public async Task Should_Generate_The_Same_Instance_InvokeAsync_In_A_Host_And_Leave_Non_Public_Constructors_Out_Of_The_Manifest(CancellationToken cancellationToken)
    {
        var result = await Generate(
            InstanceHandlers
          + """

            internal interface IInternalClock { }

            public static partial class Stamp
            {
                public sealed record Command : IRequest<int>;

                public sealed partial class Handler
                {
                    internal Handler(IOrderRepository orders) { }

                    private int Handle(Command request) => 1;
                }
            }

            public static partial class Tick
            {
                public sealed record Command : IRequest<int>;

                public sealed partial class Handler
                {
                    // A public constructor cannot take an internal service (CS0051), so a constructor that takes one is internal too.
                    internal Handler(IInternalClock clock) { }

                    private int Handle(Command request) => 1;
                }
            }
            """,
            cancellationToken,
            host: true
        );

        await Verify(result);
    }

    /// <summary>The instance handler classes of the two tests above.</summary>
    private const string InstanceHandlers = """
        namespace Sample;

        public interface IOrderRepository { }
        public interface IClock { }

        [RequestBehavior]
        public static partial class Audit
        {
            public static ValueTask<TResponse> Handle<TRequest, TResponse, TNext>(TRequest request, TNext next, CancellationToken cancellationToken)
                where TRequest : IRequest<TResponse>
                where TNext : struct, INext<TResponse> => next.InvokeAsync(cancellationToken);
        }

        public static partial class CreateOrder
        {
            public sealed record Command(string Sku, int Quantity) : IRequest<Guid>;

            public sealed partial class Handler(IOrderRepository orders, [FromKeyedServices("utc")] IClock clock, int retries = 3)
            {
                [Behavior(typeof(Audit))]
                private async Task<Guid> Handle(Command request, CancellationToken ct)
                {
                    await Task.Yield();
                    return orders is null || clock is null || retries < 0 ? Guid.Empty : Guid.NewGuid();
                }
            }
        }

        public static partial class ShipOrder
        {
            public sealed record Command(Guid Id) : IRequest;

            public sealed partial class Handler
            {
                private readonly IOrderRepository _orders;

                public Handler(IOrderRepository orders) => _orders = orders;

                private ValueTask Handle(Command request) => _orders is null ? default : default;
            }
        }

        public static partial class Orders
        {
            public static partial class List
            {
                public sealed record Query(int Count) : IRequest<IAsyncEnumerable<int>>;

                public sealed partial class Handler(IOrderRepository orders)
                {
                    private async IAsyncEnumerable<int> Handle(Query request, [EnumeratorCancellation] CancellationToken cancellationToken)
                    {
                        await Task.Yield();
                        yield return orders is null ? 0 : request.Count;
                    }
                }
            }
        }

        public sealed record OrderPlaced(Guid Id) : INotification;

        public abstract class AuditBase(IClock clock)
        {
            protected IClock Clock { get; } = clock;
        }

        public sealed partial class AuditOrders(IOrderRepository orders, IClock clock) : AuditBase(clock)
        {
            [HandlerOrder(2)]
            private Task Handle(OrderPlaced notification) => orders is null || Clock is null ? Task.CompletedTask : Task.CompletedTask;
        }

        public partial class Ping
        {
            public sealed record Query : IRequest<string>;

            private string Handle(Query request) => "pong";
        }
        """;

    /// <summary>The static containers of the two tests above.</summary>
    private const string StaticContainers = """
        namespace Sample;

        public interface IOrderRepository { }
        public interface IClock { }

        [RequestBehavior]
        public static partial class Audit
        {
            public static ValueTask<TResponse> Handle<TRequest, TResponse, TNext>(TRequest request, TNext next, CancellationToken cancellationToken)
                where TRequest : IRequest<TResponse>
                where TNext : struct, INext<TResponse> => next.InvokeAsync(cancellationToken);
        }

        public static partial class CreateOrder
        {
            public sealed record Command(string Sku, int Quantity) : IRequest<Guid>;

            [Behavior(typeof(Audit))]
            private static async ValueTask<Guid> Handle(Command request, IOrderRepository orders, [FromKeyedServices("utc")] IClock Invoker, CancellationToken ct, int retries = 3)
            {
                await Task.Yield();
                return Guid.Empty;
            }
        }

        public static partial class Orders
        {
            public static partial class List
            {
                public sealed record Query(int Count) : IRequest<IAsyncEnumerable<int>>;

                private static async IAsyncEnumerable<int> Handle(Query request, IOrderRepository orders, [EnumeratorCancellation] CancellationToken cancellationToken)
                {
                    await Task.Yield();
                    yield return request.Count;
                }
            }
        }

        public sealed record OrderPlaced(Guid Id) : INotification;

        public static partial class AuditOrders
        {
            [HandlerOrder(2)]
            private static Task Handle(OrderPlaced notification, IOrderRepository orders) => Task.CompletedTask;
        }
        """;

    [Test]
    public async Task Should_Generate_Static_Invoker_For_Static_Handler_Class(CancellationToken cancellationToken)
    {
        var result = await Generate(
            """
            namespace Sample;

            public static partial class Ping
            {
                public sealed record Query : IRequest<string>;

                private static string Handle(Query request) => "pong";
            }
            """,
            cancellationToken
        );

        await Verify(result);
    }

    [Test]
    public async Task Should_Generate_Static_Invoker_For_Top_Level_Request_Without_Dependencies(CancellationToken cancellationToken)
    {
        var result = await Generate(
            """
            namespace Sample;

            public sealed class GetTotal : IRequest<decimal>
            {
                public int OrderId { get; init; }
            }

            public partial class GetTotalHandler
            {
                private static Task<decimal> HandleAsync(CancellationToken cancellationToken, GetTotal request) => Task.FromResult(1m);
            }
            """,
            cancellationToken
        );

        await Verify(result);
    }

    [Test]
    public async Task Should_Adapt_Every_Request_Return_Type(CancellationToken cancellationToken)
    {
        var result = await Generate(
            """
            namespace Sample;

            public sealed record Number : IRequest<int>;
            public sealed record Delete : IRequest;
            public readonly record struct Touch(int Id) : IRequest;

            public static partial class ReturnsValueTaskOfT { private static ValueTask<int> Handle(Number request) => new(1); }
            public static partial class ReturnsTaskOfT { private static Task<int> Handle(Number request) => Task.FromResult(1); }
            public static partial class ReturnsT { private static int Handle(Number request) => 1; }
            public static partial class ReturnsValueTask { private static ValueTask Handle(Delete request) => default; }
            public static partial class ReturnsTask { private static Task Handle(Delete request) => Task.CompletedTask; }
            public static partial class ReturnsVoid { private static void Handle(Delete request) { } }
            public static partial class ReturnsValueTaskForStruct { private static ValueTask Handle(Touch request) => default; }
            public static partial class ReturnsAsyncTask { private static async Task Handle(Delete request, CancellationToken ct) { await Task.Yield(); } }
            """,
            cancellationToken
        );

        await Verify(result);
    }

    [Test]
    public async Task Should_Generate_Stream_Handlers(CancellationToken cancellationToken)
    {
        var result = await Generate(
            """
            namespace Sample;

            public sealed record Countdown(int From) : IRequest<IAsyncEnumerable<int>>;
            public sealed record Names : IRequest<IAsyncEnumerable<string>>;

            public static partial class CountdownHandler
            {
                private static async IAsyncEnumerable<int> Handle(Countdown request, [EnumeratorCancellation] CancellationToken ct)
                {
                    for (var i = request.From; i > 0; i--)
                    {
                        await Task.Yield();
                        yield return i;
                    }
                }
            }

            public interface INameSource
            {
                IAsyncEnumerable<string> All();
            }

            public partial class NamesHandler
            {
                private static IAsyncEnumerable<string> Handle(Names request, INameSource source) => source.All();
            }
            """,
            cancellationToken
        );

        await Verify(result);
    }

    [Test]
    public async Task Should_Generate_Notification_Handlers_Including_Polymorphic_Ones(CancellationToken cancellationToken)
    {
        var result = await Generate(
            """
            namespace Sample;

            public interface IDomainEvent : INotification { }
            public sealed record OrderPlaced(Guid Id) : IDomainEvent;
            public readonly record struct Tick : INotification;

            public interface IAuditLog { }

            public static partial class OnOrderPlaced
            {
                [HandlerOrder(2)]
                private static ValueTask Handle(OrderPlaced notification, CancellationToken ct) => default;
            }

            public partial class AuditDomainEvents
            {
                [HandlerOrder(-1)]
                private static Task Handle(IDomainEvent notification, IAuditLog log) => Task.CompletedTask;
            }

            public static partial class CatchAll
            {
                private static ValueTask Handle(INotification notification) => default;
            }

            public static partial class OnTick
            {
                private static Task HandleAsync(Tick notification) => Task.CompletedTask;
            }
            """,
            cancellationToken
        );

        await Verify(result);
    }

    [Test]
    public async Task Should_Copy_Keyed_And_Default_Parameters(CancellationToken cancellationToken)
    {
        var result = await Generate(
            """
            namespace Sample;

            public enum Region { North = 1, South = -2 }
            public interface IClock { }
            public interface ICache { }
            public interface IStore { }

            public sealed record Lookup : IRequest<string>;

            public partial class LookupHandler
            {
                private static string Handle(
                    Lookup request,
                    [FromKeyedServices("primary")] IStore store,
                    [FromKeyedServices(Region.South)] IStore regional,
                    [FromKeyedServices(42)] IClock clock,
                    IServiceProvider services,
                    CancellationToken ct,
                    [FromKeyedServices("cache")] ICache? cache = null,
                    IClock? fallbackClock = null,
                    int retries = 3,
                    long limit = -1,
                    double ratio = 0.5,
                    float scale = 1.25f,
                    decimal price = 9.99m,
                    bool enabled = true,
                    char separator = ',',
                    string name = "a \"quoted\" name",
                    Region region = Region.South,
                    Region? maybeRegion = Region.North,
                    int? maybeCount = null,
                    Guid id = default,
                    TimeSpan delay = default
                ) => "";
            }
            """,
            cancellationToken
        );

        await Verify(result);
    }

    [Test]
    public async Task Should_Repeat_Containing_Types_Namespaces_And_Records(CancellationToken cancellationToken)
    {
        var result = await Builder
                          .AddSources(
                               $$"""
                               {{Usings}}
                               namespace Sample.Orders
                               {
                                   public static partial class Orders
                                   {
                                       public partial class Create
                                       {
                                           public sealed record Command(string Sku) : IRequest<Guid>;

                                           private static ValueTask<Guid> Handle(Command request) => new(Guid.Empty);
                                       }

                                       public partial record Cancel
                                       {
                                           public sealed record Command(Guid Id) : IRequest;

                                           private static void Handle(Command request, IServiceProvider services) { }
                                       }
                                   }
                               }

                               public sealed record GlobalRequest : IRequest<int>;

                               public partial class GlobalHandler
                               {
                                   private static int Handle(GlobalRequest request, IMediator mediator) => 0;
                               }

                               public partial class @event
                               {
                                   public sealed record Fire : IRequest<int>;

                                   private static int Handle(Fire request, IServiceProvider @class) => 0;
                               }
                               """
                           )
                          .Build()
                          .GenerateAsync(cancellationToken);

        await Verify(result);
    }

    [Test]
    public async Task Should_List_Attached_Behaviors_In_The_Manifest(CancellationToken cancellationToken)
    {
        // A request handler's attached behavior classes go into KeryxHandler.Behaviors; a notification handler has no behaviors of its own,
        // so its [Behavior] (KRX042) is not listed.
        var result = await Generate(
            """
            namespace Sample;

            public sealed record Ping : IRequest<string>;
            public sealed record Placed : INotification;

            [RequestBehavior]
            [NotificationBehavior]
            public static partial class Audit
            {
                public static ValueTask<TResponse> Handle<TRequest, TResponse, TNext>(TRequest request, TNext next, CancellationToken cancellationToken)
                    where TRequest : IRequest<TResponse>
                    where TNext : struct, INext<TResponse> => next.InvokeAsync(cancellationToken);

                public static ValueTask Handle<TNotification, TNext>(TNotification notification, TNext next, CancellationToken cancellationToken)
                    where TNotification : INotification
                    where TNext : struct, INext => next.InvokeAsync(cancellationToken);
            }

            [RequestBehavior]
            public static partial class PingBehavior
            {
                public static ValueTask<string> Handle<TNext>(Ping request, TNext next, CancellationToken cancellationToken)
                    where TNext : struct, INext<string> => next.InvokeAsync(cancellationToken);
            }

            public static partial class PingHandler
            {
                [Behavior(typeof(Audit))]
                [Behavior(typeof(PingBehavior))]
                private static string Handle(Ping request) => "pong";
            }

            public static partial class PlacedHandler
            {
                [Behavior(typeof(Audit))]
                private static ValueTask Handle(Placed notification) => default;
            }
            """,
            cancellationToken
        );

        await Verify(result);
    }

    [Test]
    public async Task Should_Suppress_A_Nullability_Only_Response_Difference(CancellationToken cancellationToken)
    {
        var result = await Generate(
            """
            namespace Sample;

            public sealed record Find : IRequest<string>;

            public static partial class FindHandler
            {
                private static ValueTask<string?> Handle(Find request) => new((string?)null);
            }
            """,
            cancellationToken
        );

        await Verify(result);
    }

    [Test]
    public async Task Should_Leave_Internal_Handlers_Out_Of_A_Host_Manifest(CancellationToken cancellationToken)
    {
        var result = await Generate(
            """
            namespace Sample;

            public sealed record PublicRequest : IRequest<int>;
            internal sealed record InternalRequest : IRequest<int>;

            internal static partial class InternalHandler
            {
                private static int Handle(PublicRequest request) => 1;
            }

            internal interface IInternalService { }

            public partial class PublicHandlerWithInternalTypes
            {
                private static int Handle(InternalRequest request, IInternalService service) => 1;
            }

            internal sealed record OtherRequest : IRequest<int>;
            internal sealed record ProtectedRequest : IRequest<int>;

            public partial class Outer
            {
                // Its generated members are internal: public members could not take InternalRequest (CS0051).
                protected internal partial class ProtectedInternalHandler
                {
                    private static int Handle(OtherRequest request, IInternalService service) => 1;
                }

                // Narrower than internal: skipped (KRX004 in a host, OQ-29).
                protected partial class ProtectedHandler
                {
                    private static int Handle(ProtectedRequest request) => 1;
                }
            }
            """,
            cancellationToken,
            host: true
        );

        await Verify(result);
    }

    [Test]
    public async Task Should_Skip_A_Host_Handler_Whose_Signature_Uses_A_Private_Type(CancellationToken cancellationToken)
    {
        var result = await Generate(
            """
            namespace Sample;

            public sealed record Ping : IRequest<int>;

            public partial class Outer
            {
                private interface IPrivateService { }

                internal partial class PingHandler
                {
                    private static int Handle(Ping request, IPrivateService service) => 1;
                }
            }
            """,
            cancellationToken,
            host: true
        );

        await Assert.That(result.Results.Values.Single().SyntaxTrees.Select(static t => Path.GetFileName(t.FilePath))).IsEquivalentTo(["KeryxManifest.g.cs"]);
        await Assert.That(result.FinalDiagnostics.Where(static d => d.Severity >= DiagnosticSeverity.Warning)).IsEmpty();
    }

    [Test]
    public async Task Should_Give_Distinct_Hint_Names_To_Names_The_Sanitised_Form_Or_Case_Would_Merge(CancellationToken cancellationToken)
    {
        var result = await Generate(
            """
            namespace Sample;

            public static partial class Orders
            {
                public static partial class Cancel
                {
                    public sealed record Command : IRequest<int>;

                    private static int Handle(Command request) => 1;
                }
            }

            public static partial class Orders_Cancel
            {
                public sealed record Command : IRequest<int>;

                private static int Handle(Command request) => 2;
            }

            public static partial class Ping
            {
                public sealed record Query : IRequest<int>;

                private static int Handle(Query request) => 3;
            }

            public static partial class ping
            {
                public sealed record Query : IRequest<int>;

                private static int Handle(Query request) => 4;
            }
            """,
            cancellationToken
        );

        var hintNames = result.Results.Values.Single().SyntaxTrees.Select(static t => Path.GetFileName(t.FilePath)).ToArray();
        await Assert.That(hintNames)
                    .IsEquivalentTo(
                         [
                             "KeryxManifest.g.cs",
                             Analyzers.Handlers.CSharpText.HintName("Sample.Orders+Cancel"),
                             Analyzers.Handlers.CSharpText.HintName("Sample.Orders_Cancel"),
                             Analyzers.Handlers.CSharpText.HintName("Sample.Ping"),
                             Analyzers.Handlers.CSharpText.HintName("Sample.ping"),
                         ]
                     );
        await Assert.That(hintNames.Distinct(StringComparer.OrdinalIgnoreCase).Count()).IsEqualTo(5);
        await Assert.That(
                         hintNames.Where(static n => n != "KeryxManifest.g.cs")
                                  .All(static n => System.Text.RegularExpressions.Regex.IsMatch(n, @"^Sample\.(Orders_Cancel|Ping|ping)\.[0-9a-f]{8}\.Keryx\.g\.cs$"))
                     )
                    .IsTrue();
        await Assert.That(result.Results.Values.Single().Diagnostics).IsEmpty();
        await Assert.That(result.FinalDiagnostics.Where(static d => d.Severity >= DiagnosticSeverity.Warning)).IsEmpty();
    }

    [Test]
    public async Task Should_Compile_Null_Defaults_From_A_Nullable_Oblivious_Handler(CancellationToken cancellationToken)
    {
        // Nullable disabled for the whole project (the testing library's default), as a project without <Nullable> compiles.
        var result = await Builder.WithNullableContext(NullableContextOptions.Disable)
                                  .AddSources(
                                       """
                                       using Keryx;

                                       namespace Sample;

                                       public interface IFoo { }

                                       public sealed record Q1 : IRequest<string>;

                                       public partial class Ping
                                       {
                                           private static string Handle(Q1 request, IFoo foo = null, string s = null, int? count = null) => s;
                                       }
                                       """
                                   )
                                  .Build()
                                  .GenerateAsync(cancellationToken);

        await Assert.That(result.Results[typeof(HandlerGenerator)].Diagnostics).IsEmpty();
        result.AssertCompilationWasSuccessful();
        await Verify(result);
    }

    [Test]
    public async Task Should_Generate_Internal_Handlers_And_Skip_Internal_Signatures_Outside_A_Host(CancellationToken cancellationToken)
    {
        var result = await Generate(
            """
            namespace Sample;

            public sealed record Ping : IRequest<int>;
            internal sealed record Hidden : IRequest<int>;

            internal static partial class InternalHandler
            {
                private static int Handle(Ping request) => 1;
            }

            public static partial class HandlerOfInternalRequest
            {
                private static int Handle(Hidden request) => 1;
            }
            """,
            cancellationToken
        );

        await Verify(result);
    }

    [Test]
    public async Task Should_Skip_Malformed_Handlers_Without_Reporting_Diagnostics(CancellationToken cancellationToken)
    {
        var result = await Generate(
            """
            namespace Sample;

            public sealed record Ping : IRequest<int>;
            public sealed record Pong : IRequest<int>;
            public interface IService { }

            public class NotPartial { private static int Handle(Ping request) => 1; }
            public static partial class NotPrivateStatic { public static int Handle(Ping request) => 1; }
            public static partial class WrongReturn { private static string Handle(Ping request) => ""; }
            public static partial class TwoHandlers
            {
                private static int Handle(Ping request) => 1;
                private static int HandleAsync(Pong request) => 1;
            }
            public partial class WithConstructor { public WithConstructor() { } private static int Handle(Ping request) => 1; }
            public static partial class InvokerTaken { public static int Invoker; private static int Handle(Ping request, IService service) => 1; }
            public static partial class RefParameter { private static int Handle(Ping request, ref int value) => 1; }
            public static partial class ReservedMember { public static void InvokeAsync() { } private static int Handle(Ping request) => 1; }
            public partial struct StructHandler { private static int Handle(Ping request) => 1; }
            public partial class Generic<T> { private static int Handle(Ping request) => 1; }
            public static partial class KeyWithoutValue { private static int Handle(Ping request, [FromKeyedServices] IService service) => 1; }
            """,
            cancellationToken
        );

        await Verify(result);
    }

    [Test]
    public async Task Should_Emit_Nothing_Below_CSharp_14(CancellationToken cancellationToken)
    {
        var result = await Builder
                          .WithLanguageVersion(LanguageVersion.CSharp13)
                          .AddSources(
                               """
                               namespace Sample;

                               public sealed record Ping : Keryx.IRequest<int>;

                               public static partial class PingHandler
                               {
                                   private static int Handle(Ping request) => 1;
                               }
                               """
                           )
                          .Build()
                          .GenerateAsync(cancellationToken);

        await Assert.That(result.Results.Values.Single().SyntaxTrees).IsEmpty();
        await Assert.That(result.Results.Values.Single().Diagnostics).IsEmpty();
    }

    [Test]
    [Arguments(LanguageVersion.CSharp14)]
    [Arguments(LanguageVersion.Latest)]
    public async Task Should_Emit_From_CSharp_14(LanguageVersion languageVersion, CancellationToken cancellationToken)
    {
        var result = await Builder
                          .WithLanguageVersion(languageVersion)
                          .AddSources(
                               """
                               namespace Sample;

                               public sealed record Ping : Keryx.IRequest<int>;

                               public static partial class PingHandler
                               {
                                   private static int Handle(Ping request) => 1;
                               }
                               """
                           )
                          .Build()
                          .GenerateAsync(cancellationToken);

        await Assert.That(result.Results.Values.Single().SyntaxTrees.Select(static t => Path.GetFileName(t.FilePath)))
                    .IsEquivalentTo(["KeryxManifest.g.cs", Analyzers.Handlers.CSharpText.HintName("Sample.PingHandler")]);
        await Assert.That(result.FinalDiagnostics.Where(static d => d.Severity >= DiagnosticSeverity.Warning)).IsEmpty();
    }

    [Test]
    public async Task Should_Never_Put_GeneratedCode_On_A_Partial_Declaration(CancellationToken cancellationToken)
    {
        var result = await Generate(
            """
            namespace Sample;

            public interface IService { }

            public static partial class Outer
            {
                public partial class Create
                {
                    public sealed record Command : IRequest<int>;

                    private static int Handle(Command request, IService service) => 1;
                }

                public static partial class Cancel
                {
                    public sealed record Command : IRequest<int>;

                    private static int Handle(Command request, IService service) => 1;
                }
            }
            """,
            cancellationToken
        );

        var trees = result.Results.Values.Single().SyntaxTrees.Where(static t => t.FilePath.EndsWith(".Keryx.g.cs", StringComparison.Ordinal)).ToArray();
        await Assert.That(trees).IsNotEmpty();
        foreach (var tree in trees)
        {
            var root = await tree.GetRootAsync(cancellationToken);
            // A static container's Invoker is a type Keryx owns outright, not a partial declaration of a user type, so it carries
            // [GeneratedCode] at type level, and its members are generated code through it (owner decision 70).
            var types = root.DescendantNodes().OfType<TypeDeclarationSyntax>().ToArray();
            var typeAttributes = types.Where(static t => t.Modifiers.Any(SyntaxKind.PartialKeyword))
                                      .SelectMany(static t => t.AttributeLists.SelectMany(static l => l.Attributes))
                                      .Select(static a => a.Name.ToString());
            await Assert.That(typeAttributes).DoesNotContain(static name => name.Contains("GeneratedCode", StringComparison.Ordinal));
            foreach (var owned in types.Where(static t => !t.Modifiers.Any(SyntaxKind.PartialKeyword)))
            {
                await Assert.That(owned.Identifier.ValueText).IsEqualTo("Invoker");
                await Assert.That(owned.AttributeLists.SelectMany(static l => l.Attributes).Select(static a => a.Name.ToString()))
                            .Contains(static name => name.Contains("GeneratedCode", StringComparison.Ordinal));
            }

            var members = root.DescendantNodes()
                              .OfType<MemberDeclarationSyntax>()
                              .Where(static m => m is FieldDeclarationSyntax or ConstructorDeclarationSyntax or MethodDeclarationSyntax
                                              && m.Parent is TypeDeclarationSyntax { Identifier.ValueText: not "Invoker" });
            foreach (var member in members)
            {
                await Assert.That(member.AttributeLists.SelectMany(static l => l.Attributes).Select(static a => a.Name.ToString()))
                            .Contains(static name => name.Contains("GeneratedCode", StringComparison.Ordinal));
            }
        }

        await Assert.That(result.FinalDiagnostics.Where(static d => d.Severity >= DiagnosticSeverity.Warning)).IsEmpty();
    }

    /// <summary>Runs the handler generator over the source, in a host (<c>build_property.KeryxHost</c> = <c>true</c>) with <paramref name="host" />.</summary>
    private Task<Rocket.Surgery.Extensions.Testing.SourceGenerators.GeneratorTestResults> Generate(string source, CancellationToken cancellationToken, bool host = false) =>
        ( host ? Builder.WithKeryxHost() : Builder ).AddSources(Usings + source).Build().GenerateAsync(cancellationToken);
}
