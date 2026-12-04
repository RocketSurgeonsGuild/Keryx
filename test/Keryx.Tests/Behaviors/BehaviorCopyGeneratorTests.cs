namespace Keryx.Tests.Behaviors;

/// <summary>
///     Snapshots of the request behavior method the handler generator writes for requests with no response (<c>IRequest</c>), from each
///     partial behavior class's open method with a response (ADR 0001, Requests with no response).
/// </summary>
[Timeout(ModuleInitializer.TestTimeout)]
public class BehaviorCopyGeneratorTests : GeneratorTest
{
    [Test]
    public async Task Should_Rewrite_Every_Body_That_Only_Passes_The_Response_On(CancellationToken cancellationToken)
    {
        var result = await Builder
                          .AddSources(
                               """
                               #nullable enable
                               using System;
                               using System.Runtime.CompilerServices;
                               using System.Threading;
                               using System.Threading.Tasks;
                               using Keryx;

                               namespace Sample;

                               public interface ILog { void Write(string text); }

                               [RequestBehavior]
                               public static partial class PassesOn
                               {
                                   public static ValueTask<TResponse> Handle<TRequest, TResponse, TNext>(TRequest request, TNext next, CancellationToken cancellationToken)
                                       where TRequest : IRequest<TResponse>
                                       where TNext : struct, INext<TResponse> => next.InvokeAsync(cancellationToken);
                               }

                               [RequestBehavior]
                               public static partial class ReturnsTheAwait
                               {
                                   public static async ValueTask<TResponse> HandleAsync<TRequest, TResponse, TNext>(TRequest request, TNext next, ILog log, CancellationToken cancellationToken)
                                       where TRequest : IRequest<TResponse>, IDisposable
                                       where TNext : struct, INext<TResponse>
                                   {
                                       log.Write("before " + typeof(TRequest).Name);
                                       try
                                       {
                                           return (await next.InvokeAsync(cancellationToken).ConfigureAwait(false))!;
                                       }
                                       finally
                                       {
                                           log.Write("after");
                                       }
                                   }
                               }

                               [RequestBehavior]
                               [GlobalBehavior]
                               public static partial class ReturnsALocal
                               {
                                   [BehaviorOrder(Phase.Observability)]
                                   [AsyncMethodBuilder(typeof(PoolingAsyncValueTaskMethodBuilder<>))]
                                   public static async ValueTask<TResponse> Handle<TRequest, TResponse, TNext>(TRequest request, TNext next, ILog log, CancellationToken cancellationToken)
                                       where TRequest : IRequest<TResponse>
                                       where TNext : struct, INext<TResponse>
                                   {
                                       if (cancellationToken.IsCancellationRequested)
                                       {
                                           return default!;
                                       }

                                       TResponse response = await next.InvokeAsync(cancellationToken);
                                       log.Write("done");
                                       return response;
                                   }
                               }

                               [RequestBehavior]
                               public static partial class Retries
                               {
                                   public static async ValueTask<TResponse?> Handle<TRequest, TResponse, TNext>(TRequest request, TNext next, CancellationToken cancellationToken)
                                       where TRequest : IRequest<TResponse?>
                                       where TNext : struct, INext<TResponse?>
                                   {
                                       _ = await next.InvokeAsync(cancellationToken);
                                       ValueTask<TResponse?> again = next.InvokeAsync(cancellationToken);
                                       return await Inner(again);

                                       static async ValueTask<TResponse?> Inner(ValueTask<TResponse?> task) => await task;
                                   }
                               }
                               """
                           )
                          .Build()
                          .GenerateAsync(cancellationToken);

        await Verify(result);
    }

    [Test]
    public async Task Should_Repeat_Namespaces_Usings_And_Containing_Types_And_Rename_A_Method_Whose_Name_Is_Taken(CancellationToken cancellationToken)
    {
        var result = await Builder
                          .AddSources(
                               """
                               using Keryx;

                               namespace Sample
                               {
                                   using System.Threading;
                                   using Tasks = System.Threading.Tasks;

                                   namespace Inner
                                   {
                                       using static System.Math;

                                       public static partial class Outer
                                       {
                                           [RequestBehavior]
                                           [NotificationBehavior]
                                           internal static partial class Both
                                           {
                                               internal static Tasks.ValueTask<TResponse> Handle<TRequest, TResponse, TNext>(TRequest request, TNext next, CancellationToken cancellationToken)
                                                   where TRequest : IRequest<TResponse>
                                                   where TNext : struct, INext<TResponse>
                                               {
                                                   _ = Abs(Scale);
                                                   return next.InvokeAsync(cancellationToken);
                                               }

                                               internal static Tasks.ValueTask Handle<TNotification, TNext>(TNotification notification, TNext next, CancellationToken cancellationToken)
                                                   where TNotification : INotification
                                                   where TNext : struct, INext => next.InvokeAsync(cancellationToken);

                                               private const int Scale = -2;
                                           }
                                       }
                                   }
                               }
                               """
                           )
                          .Build()
                          .GenerateAsync(cancellationToken);

        await Verify(result);
    }

    [Test]
    public async Task Should_Generate_Nothing_For_A_Method_It_Cannot_Rewrite_Or_That_Needs_None(CancellationToken cancellationToken)
    {
        var result = await Builder
                          .AddSources(
                               """
                               using System.Threading;
                               using System.Threading.Tasks;
                               using Keryx;

                               namespace Sample;

                               public interface ICommand<T> : IRequest<T> { }
                               public sealed record Delete : IRequest;

                               // Not partial (KRX028).
                               [RequestBehavior]
                               public static class NotPartial
                               {
                                   public static ValueTask<TResponse> Handle<TRequest, TResponse, TNext>(TRequest request, TNext next, CancellationToken cancellationToken)
                                       where TRequest : IRequest<TResponse>
                                       where TNext : struct, INext<TResponse> => next.InvokeAsync(cancellationToken);
                               }

                               // Uses the response (KRX028).
                               [RequestBehavior]
                               public static partial class UsesTheResponse
                               {
                                   public static async ValueTask<TResponse> Handle<TRequest, TResponse, TNext>(TRequest request, TNext next, CancellationToken cancellationToken)
                                       where TRequest : IRequest<TResponse>
                                       where TNext : struct, INext<TResponse>
                                   {
                                       var response = await next.InvokeAsync(cancellationToken);
                                       System.GC.KeepAlive(response);
                                       return response;
                                   }
                               }

                               // Its constraints limit it to requests with a response.
                               [RequestBehavior]
                               public static partial class ForCommands
                               {
                                   public static ValueTask<TResponse> Handle<TRequest, TResponse, TNext>(TRequest request, TNext next, CancellationToken cancellationToken)
                                       where TRequest : ICommand<TResponse>
                                       where TNext : struct, INext<TResponse> => next.InvokeAsync(cancellationToken);
                               }

                               [RequestBehavior]
                               public static partial class ForClasses
                               {
                                   public static ValueTask<TResponse> Handle<TRequest, TResponse, TNext>(TRequest request, TNext next, CancellationToken cancellationToken)
                                       where TRequest : IRequest<TResponse>
                                       where TResponse : class
                                       where TNext : struct, INext<TResponse> => next.InvokeAsync(cancellationToken);
                               }

                               // Declares the method for requests with no response itself.
                               [RequestBehavior]
                               public static partial class HandWritten
                               {
                                   public static ValueTask<TResponse> Handle<TRequest, TResponse, TNext>(TRequest request, TNext next, CancellationToken cancellationToken)
                                       where TRequest : IRequest<TResponse>
                                       where TNext : struct, INext<TResponse> => next.InvokeAsync(cancellationToken);

                                   public static ValueTask Handle<TRequest, TNext>(TRequest request, TNext next, CancellationToken cancellationToken)
                                       where TRequest : IRequest
                                       where TNext : struct, INext => next.InvokeAsync(cancellationToken);
                               }

                               // Closed methods are never copied.
                               [RequestBehavior]
                               public static partial class Closed
                               {
                                   public static ValueTask Handle<TNext>(Delete request, TNext next, CancellationToken cancellationToken)
                                       where TNext : struct, INext => next.InvokeAsync(cancellationToken);
                               }
                               """
                           )
                          .Build()
                          .GenerateAsync(cancellationToken);

        await Verify(result);
    }
}
