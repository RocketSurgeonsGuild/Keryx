using Keryx.Analyzers.CodeFixes;
using Keryx.Analyzers.Diagnostics;

namespace Keryx.Tests.CodeFixes;

/// <summary>
///     KRX001: add a handler stub, and add an instance handler class (owner decisions 72 and 75; nested and top-level requests, every request
///     kind, in a library and in a host). Before/after snapshots of both actions.
/// </summary>
[Timeout(ModuleInitializer.TestTimeout)]
public class MissingHandlerCodeFixTests : CodeFixTest
{
    [Test]
    public async Task Should_Add_A_Stub_Next_To_A_Nested_Request(CancellationToken cancellationToken)
    {
        var result = await FixAsync<MissingHandlerAnalyzer, MissingHandlerCodeFixProvider>(
            """
            using System;
            using Keryx;

            namespace Sample;

            public partial class CreateOrder
            {
                public sealed record Command(string Sku) : IRequest<Guid>;
            }
            """,
            cancellationToken
        );

        await Verify(result);
    }

    [Test]
    public async Task Should_Add_A_Handler_Class_For_A_Top_Level_Request(CancellationToken cancellationToken)
    {
        var result = await FixAsync<MissingHandlerAnalyzer, MissingHandlerCodeFixProvider>(
            """
            using Keryx;

            namespace Sample.Orders;

            public sealed record DeleteOrder(int Id) : IRequest;
            """,
            cancellationToken
        );

        await Verify(result);
    }

    [Test]
    public async Task Should_Add_A_Stream_Handler_With_A_Numeric_Suffix_When_The_Name_Is_Taken(CancellationToken cancellationToken)
    {
        var result = await FixAsync<MissingHandlerAnalyzer, MissingHandlerCodeFixProvider>(
            """
            using System.Collections.Generic;
            using Keryx;

            namespace Sample
            {
                public sealed record ListNames : IRequest<IAsyncEnumerable<string>>;

                public sealed class ListNamesHandler { }
            }
            """,
            cancellationToken
        );

        await Verify(result);
    }

    [Test]
    public async Task Should_Add_A_Handler_Class_In_A_Host(CancellationToken cancellationToken)
    {
        // KRX001 applies in a host too (decision 2026-11-26): its own requests are handled in the host.
        var result = await FixAsync<MissingHandlerAnalyzer, MissingHandlerCodeFixProvider>(
            """
            using Keryx;

            namespace Sample;

            public sealed record GetName(int Id) : IRequest<string>;
            """,
            cancellationToken,
            host: true
        );

        await Verify(result);
    }

    [Test]
    public async Task Should_Add_A_Handler_Class_With_A_Suffix_When_Handler_Is_Taken(CancellationToken cancellationToken)
    {
        // A nested request's container that already has a member named Handler gets Handler2 (the stub action is unaffected).
        var result = await FixAsync<MissingHandlerAnalyzer, MissingHandlerCodeFixProvider>(
            """
            using Keryx;

            namespace Sample;

            public static partial class Ship
            {
                public sealed record Command(int Id) : IRequest<int>;

                public static string Handler => "taken";
            }
            """,
            cancellationToken
        );

        await Verify(result);
    }
}
