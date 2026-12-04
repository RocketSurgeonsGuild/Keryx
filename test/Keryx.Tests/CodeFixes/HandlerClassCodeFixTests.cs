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
    public async Task Should_Make_A_Private_Handler_Class_Internal(CancellationToken cancellationToken)
    {
        var result = await FixAsync<HandlerAnalyzer, HandlerClassCodeFixProvider>(
            """
            using Keryx;

            namespace Sample;

            public sealed record Command : IRequest<int>;

            public sealed record Other : IRequest<int>;

            public static partial class Container
            {
                private static partial class Nested
                {
                    private static int Handle(Command request) => 1;
                }

                private partial class Middle
                {
                    public static partial class Inner
                    {
                        private static int Handle(Other request) => 1;
                    }
                }
            }
            """,
            cancellationToken
        );

        await Verify(result);
    }
}
