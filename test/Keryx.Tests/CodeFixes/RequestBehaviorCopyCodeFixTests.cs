using Keryx.Analyzers.CodeFixes;
using Keryx.Analyzers.Diagnostics;

namespace Keryx.Tests.CodeFixes;

/// <summary>
///     KRX028 (make the behavior class <c>partial</c>, or write the request behavior method for requests with no response into it):
///     before/after snapshots.
/// </summary>
[Timeout(ModuleInitializer.TestTimeout)]
public class RequestBehaviorCopyCodeFixTests : CodeFixTest
{
    [Test]
    public async Task Should_Make_The_Behavior_Class_And_Its_Containing_Type_Partial_Or_Write_The_Method(CancellationToken cancellationToken)
    {
        var result = await FixAsync<BehaviorAnalyzer, RequestBehaviorCopyCodeFixProvider>(
            """
            using System.Threading;
            using System.Threading.Tasks;
            using Keryx;

            namespace Sample;

            public static class Behaviors
            {
                [RequestBehavior]
                public static class Audit
                {
                    public static async ValueTask<TResponse> Handle<TRequest, TResponse, TNext>(TRequest request, TNext next, CancellationToken cancellationToken)
                        where TRequest : IRequest<TResponse>
                        where TNext : struct, INext<TResponse>
                    {
                        var response = await next.InvokeAsync(cancellationToken);
                        return response;
                    }
                }
            }
            """,
            cancellationToken
        );

        await Verify(result);
    }

    [Test]
    public async Task Should_Write_The_Method_As_Far_As_It_Can_Be_Rewritten_For_A_Body_That_Uses_The_Response(CancellationToken cancellationToken)
    {
        // The written method does not compile where the original uses the response: the user finishes it there.
        var result = await FixAsync<BehaviorAnalyzer, RequestBehaviorCopyCodeFixProvider>(
            """
            using System.Threading;
            using System.Threading.Tasks;
            using Keryx;

            namespace Sample;

            public interface ILog { void Write(object? value); }

            [RequestBehavior]
            public static partial class Logs
            {
                /// <summary>Logs the response.</summary>
                public static async ValueTask<TResponse> Handle<TRequest, TResponse, TNext>(TRequest request, TNext next, ILog log, CancellationToken cancellationToken)
                    where TRequest : IRequest<TResponse>
                    where TNext : struct, INext<TResponse>
                {
                    log.Write("before");
                    var response = await next.InvokeAsync(cancellationToken);
                    log.Write(response);
                    return response;
                }
            }
            """,
            cancellationToken,
            host: false,
            leavesCodeToFinish: true
        );

        await Verify(result);
    }
}
