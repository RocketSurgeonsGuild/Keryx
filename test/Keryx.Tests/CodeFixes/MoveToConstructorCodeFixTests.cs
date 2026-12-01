using Keryx.Analyzers.CodeFixes;
using Keryx.Analyzers.Diagnostics;
using Microsoft.CodeAnalysis.CSharp;

namespace Keryx.Tests.CodeFixes;

/// <summary>
///     KRX026: before/after snapshots of "Move to the constructor" (owner decision 72): into a new primary constructor, an existing primary
///     constructor (before its optional parameters), an ordinary constructor with a field (an expression-bodied one too), and a new ordinary
///     constructor with a field for a <c>record class</c>; attributes and defaults move with the parameter; a throw-expression body becomes a
///     throw statement after the assignment. Not offered when the name is taken (declared, inherited, or declared in the target constructor),
///     for a positional record, or when another constructor or a derived class calls the target.
/// </summary>
[Timeout(ModuleInitializer.TestTimeout)]
public class MoveToConstructorCodeFixTests : CodeFixTest
{
    private const string Header = """
        using System;
        using System.Threading;
        using System.Threading.Tasks;
        using Keryx;
        using Microsoft.Extensions.DependencyInjection;

        namespace Sample;

        public interface IClock { DateTimeOffset Now { get; } }
        public interface IOrders { }

        """;

    [Test]
    public async Task Should_Create_A_Primary_Constructor(CancellationToken cancellationToken)
    {
        var result = await FixAsync<HandlerAnalyzer, MoveToConstructorCodeFixProvider>(
            Header
          + """
            public static partial class Ship
            {
                public sealed record Command : IRequest<DateTimeOffset>;

                public sealed partial class Handler
                {
                    private ValueTask<DateTimeOffset> Handle(Command request, [FromKeyedServices("utc")] IClock clock, CancellationToken cancellationToken) =>
                        new(clock.Now);
                }
            }
            """,
            cancellationToken
        );

        await Verify(result);
    }

    [Test]
    public async Task Should_Add_To_An_Existing_Primary_Constructor_Before_Its_Optional_Parameters(CancellationToken cancellationToken)
    {
        var result = await FixAsync<HandlerAnalyzer, MoveToConstructorCodeFixProvider>(
            Header
          + """
            public static partial class Ship
            {
                public sealed record Command : IRequest<int>;

                public sealed partial class Handler(IOrders orders, int retries = 3)
                {
                    private int Handle(Command request, IClock clock) => orders is null || clock is null ? 0 : retries;
                }
            }
            """,
            cancellationToken
        );

        await Verify(result);
    }

    [Test]
    public async Task Should_Add_To_An_Ordinary_Constructor_With_A_Field(CancellationToken cancellationToken)
    {
        var result = await FixAsync<HandlerAnalyzer, MoveToConstructorCodeFixProvider>(
            Header
          + """
            public static partial class Ship
            {
                public sealed record Command : IRequest<int>;

                public sealed partial class Handler
                {
                    private readonly IOrders _orders;

                    public Handler(IOrders orders) => _orders = orders;

                    private int Handle(Command request, IClock clock, int retries = 2) => _orders is null || clock is null ? 0 : retries;
                }
            }
            """,
            cancellationToken
        );

        await Verify(result);
    }

    [Test]
    public async Task Should_Create_An_Ordinary_Constructor_For_A_Record_Class(CancellationToken cancellationToken)
    {
        var result = await FixAsync<HandlerAnalyzer, MoveToConstructorCodeFixProvider>(
            Header
          + """
            public static partial class Ship
            {
                public sealed record Command : IRequest<int>;

                public sealed partial record Handler
                {
                    private int Handle(Command request, IClock clock) => clock is null ? 0 : 1;
                }
            }
            """,
            cancellationToken
        );

        await Verify(result);
    }

    [Test]
    [Arguments("private readonly IClock clock = null!;")]
    [Arguments("public Handler(IClock clock) { }")]
    public async Task Should_Not_Offer_The_Fix_When_The_Name_Is_Taken(string member, CancellationToken cancellationToken)
    {
        var result = await FixAsync<HandlerAnalyzer, MoveToConstructorCodeFixProvider>(
            Header
          + $$"""
              public static partial class Ship
              {
                  public sealed record Command : IRequest<int>;

                  public sealed partial class Handler
                  {
                      {{member}}

                      private int Handle(Command request, IClock clock) => 1;
                  }
              }
              """,
            cancellationToken
        );

        await Assert.That(result.Actions).IsEmpty();
    }

    [Test]
    [Arguments("public abstract class Base { protected IClock clock = null!; } public sealed partial class Handler : Base { private int Handle(Command request, IClock clock) => 1; }")]
    [Arguments("public sealed partial record Handler(IOrders Orders) { private int Handle(Command request, IClock clock) => 1; }")]
    [Arguments("public sealed partial class Handler(IOrders orders) { private Handler() : this(null!) { } private int Handle(Command request, IClock clock) => orders is null ? 0 : 1; }")]
    [Arguments(
        "public sealed partial class Handler { private readonly IOrders _orders; public Handler(IOrders orders) => _orders = orders; private Handler() : this(null!) { } private int Handle(Command request, IClock clock) => _orders is null ? 0 : 1; }"
    )]
    [Arguments("public partial class Handler(IOrders orders) { private int Handle(Command request, IClock clock) => orders is null ? 0 : 1; } public sealed class Sub(IOrders o) : Handler(o) { }")]
    [Arguments("public partial class Handler { private int Handle(Command request, IClock clock) => 1; } public sealed class Sub : Handler { }")]
    [Arguments(
        "public sealed partial class Handler { private readonly IOrders _orders; public Handler(IOrders orders) { var clock = orders; _orders = clock; } private int Handle(Command request, IClock clock) => _orders is null ? 0 : 1; }"
    )]
    [Arguments(
        "public sealed partial class Handler { private readonly Func<int, int> _f; public Handler(IOrders orders) => _f = clock => clock; private int Handle(Command request, IClock clock) => _f(1); }"
    )]
    public async Task Should_Not_Offer_The_Fix_Where_It_Would_Hide_A_Member_Or_Break_A_Caller(string declarations, CancellationToken cancellationToken)
    {
        // An inherited member (CS0108), a positional record (KRX007), a constructor that chains to the target or a derived class that calls
        // it (CS7036), and a name the target constructor already declares (CS0136).
        var source = Header
                   + $$"""
                       public static partial class Ship
                       {
                           public sealed record Command : IRequest<int>;

                           {{declarations}}
                       }
                       """;
        var analyzed = await Builder.WithProjectName("Analyzed").WithLanguageVersion(LanguageVersion.Latest).WithAnalyzer<HandlerAnalyzer>().AddSources(source).Build().GenerateAsync(cancellationToken);
        var result = await FixAsync<HandlerAnalyzer, MoveToConstructorCodeFixProvider>(source, cancellationToken);

        await Assert.That(analyzed.AnalyzerResults[typeof(HandlerAnalyzer)].Diagnostics.Select(static d => d.Id)).Contains("KRX026");
        await Assert.That(result.Actions).IsEmpty();
    }

    [Test]
    public async Task Should_Turn_A_Throw_Expression_Body_Into_A_Throw_Statement_After_The_Assignment(CancellationToken cancellationToken)
    {
        var result = await FixAsync<HandlerAnalyzer, MoveToConstructorCodeFixProvider>(
            Header
          + """
            public static partial class Ship
            {
                public sealed record Command : IRequest<int>;

                public sealed partial class Handler
                {
                    public Handler(IOrders orders) => throw new InvalidOperationException();

                    private int Handle(Command request, IClock clock) => clock is null ? 0 : 1;
                }
            }
            """,
            cancellationToken
        );

        await Verify(result);
    }
}
