using Keryx.Analyzers.CodeFixes;
using Keryx.Analyzers.Diagnostics;

namespace Keryx.Tests.CodeFixes;

/// <summary>
///     KRX004 (add <c>partial</c>, make <c>public</c>): before/after snapshots. KRX014 and its <i>Remove 'static'</i> fix are retired (owner
///     decision 69).
/// </summary>
[Timeout(ModuleInitializer.TestTimeout)]
public class HandlerClassCodeFixTests : CodeFixTest
{
    [Test]
    public async Task Should_Add_Partial_To_The_Handler_Class_And_Its_Containing_Type(CancellationToken cancellationToken)
    {
        var result = await FixAsync<HandlerAnalyzer, HandlerClassCodeFixProvider>(
            """
            using Keryx;

            namespace Sample;

            public static class Orders
            {
                public class Create
                {
                    public sealed record Command : IRequest<int>;

                    private static int Handle(Command request) => 1;
                }
            }
            """,
            cancellationToken
        );

        await Verify(result);
    }

    [Test]
    public async Task Should_Make_The_Handler_Class_Public_Outside_A_Host(CancellationToken cancellationToken)
    {
        var result = await FixAsync<HandlerAnalyzer, HandlerClassCodeFixProvider>(
            """
            using Keryx;

            namespace Sample;

            public sealed record Command : IRequest<int>;

            partial class CommandHandler
            {
                private static int Handle(Command request) => 1;
            }

            internal static partial class Container
            {
                public static partial class Nested
                {
                    private static int Handle(Command request) => 1;
                }
            }
            """,
            cancellationToken
        );

        await Verify(result);
    }
}
