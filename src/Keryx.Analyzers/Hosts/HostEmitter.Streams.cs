using System.Collections.Immutable;

namespace Keryx.Analyzers.Hosts;

/// <summary>
///     Stream dispatch and stream pipelines (ADR 0001, Streaming): typed <c>Stream</c> overloads, generic <c>Stream&lt;TItem&gt;</c> with
///     type-pattern dispatch on the sealed stream request types, and per stream request a pipeline context holding the handler and the injected services of its stream behaviors
///     (none when it would hold nothing), and one flat <c>IStreamNext&lt;TItem&gt;</c> link struct per stream behavior.
/// </summary>
internal static partial class HostEmitter
{
    private const string AsyncEnumerable = "global::System.Collections.Generic.IAsyncEnumerable";

    private static void WriteTypedStream(CodeWriter writer, HostHandlerModel request, int index)
    {
        writer.Member();
        writer.Documentation(
            "<summary>",
            $"    Streams a <c>{Display(request.MessageType)}</c> through its pipeline from its handler, without type dispatch{( request.MessageIsValueType ? " and without boxing it" : "" )}.",
            "</summary>",
            "<param name=\"request\">The stream request.</param>",
            "<param name=\"cancellationToken\">The token passed to the outermost stream behavior, or to the handler when there is none.</param>",
            "<returns>The items the handler produces, after every stream behavior has seen them.</returns>"
        );
        writer.Line($"public {AsyncEnumerable}<{request.ResponseType}> Stream({request.MessageType} request, {OptionalTokenParameter})");
        writer.Open();
        if (!request.MessageIsValueType)
        {
            writer.Line($"{ThrowIfNull}(request);");
        }

        writer.Line($"return {StreamCall(request, index, "request")};");
        writer.Close();
        if (request.ResultType is null)
        {
            return;
        }

        writer.Member();
        writer.Documentation(
            "<summary>",
            $"    Streams a <c>{Display(request.MessageType)}</c> to its result, without throwing for a failure and without type dispatch{( request.MessageIsValueType ? " or boxing it" : "" )}.",
            "</summary>",
            "<param name=\"request\">The stream request.</param>",
            "<param name=\"cancellationToken\">The token passed to the handler and every stream behavior.</param>",
            "<returns>The handler's result; the stream of a success is wrapped in the stream behaviors.</returns>"
        );
        writer.Line($"public {ValueTask}<{request.ResultType}> TryStream({request.MessageType} request, {OptionalTokenParameter})");
        writer.Open();
        if (!request.MessageIsValueType)
        {
            writer.Line($"{ThrowIfNull}(request);");
        }

        writer.Line($"return {TryStreamCoreName(index)}(request, cancellationToken);");
        writer.Close();
    }

    /// <summary>The call of a stream pipeline from <c>Stream</c>: a <c>Kesult</c> pipeline with behaviors has no stream of its own yet.</summary>
    private static string StreamCall(HostHandlerModel stream, int index, string request) =>
        $"{StreamCoreName(index)}({request}, {( stream.ResultType is not null && stream.Behaviors.Count > 0 ? "null, " : "" )}cancellationToken)";

    /// <summary>
    ///     The result pipeline of one <c>Kesult</c> stream request: without behaviors, the handler's result; with behaviors, the handler is
    ///     awaited first, and only a success goes through the stream pipeline, whose end returns the stream the handler produced.
    /// </summary>
    private static void WriteTryStreamCore(CodeWriter writer, HostPipeline pipeline, int index)
    {
        var request = pipeline.Handler;
        var invocation = HandlerInvocation(request, request.ServiceSlots, request.ContextServices, ContextRead(GetStreamContextName(index)) + ".", HandlerFieldName, "request", result: true);
        var declaration = $"{ValueTask}<{request.ResultType}> {TryStreamCoreName(index)}({request.MessageType} request, {TokenParameter})";
        writer.Member();
        if (pipeline.Behaviors.IsEmpty)
        {
            writer.Arrow("private " + declaration, invocation);
            return;
        }

        writer.Line("private async " + declaration);
        writer.Open();
        writer.Line($"var result = await {invocation}.ConfigureAwait(false);");
        writer.Line($"return result.Value is {AsyncEnumerable}<{request.ResponseType}> {SourceName}");
        writer.Line($"    ? new {request.ResultType}({StreamCoreName(index)}(request, {SourceName}, cancellationToken))");
        writer.Line("    : result;");
        writer.Close();
    }

    /// <summary>Generic <c>TryStreamResult</c>: dispatches the <c>Kesult</c> stream requests as generic <c>Stream</c> does.</summary>
    private static void WriteGenericTryStream(CodeWriter writer, ImmutableArray<(HostHandlerModel Handler, int Index)> streams)
    {
        writer.Member();
        writer.Documentation("<inheritdoc />");
        writer.Line($"public {ValueTask}<TResponse> TryStreamResult<TResponse>(global::Keryx.IRequest<TResponse> request, {OptionalTokenParameter})");
        writer.Open();
        WriteRequestNullCheck(writer);
        WriteRequestDispatch(
            writer,
            streams.Select(static s => s.Handler).ToImmutableArray(),
            "__ResultRequestIndex",
            (stream, i, request) =>
                $"({ValueTask}<TResponse>)(object){TryStreamCoreName(streams[i].Index)}({( stream.MessageIsValueType ? Exact(stream.MessageType, true, request) : request )}, cancellationToken)"
        );
        writer.Close();

        if (streams.Length > DispatchThreshold)
        {
            WriteTypeTable(writer, "result stream request", "__resultRequestTypes", "__ResultRequestIndex", streams.Select(static s => s.Handler.MessageType).ToImmutableArray());
        }
    }

    /// <summary>
    ///     Generic <c>Stream</c>: validates the request and dispatches on its runtime type synchronously, before any behavior runs (ADR 0001,
    ///     Streaming), with a type pattern per sealed stream request type (a jump table above <see cref="DispatchThreshold" />), then calls the
    ///     outermost element of the pipeline directly. The one-type-parameter <c>Stream</c> forwards to the two-type-parameter one, which
    ///     dispatches every stream request and casts the pipeline's stream to <c>IAsyncEnumerable&lt;TItem&gt;</c>, checked, since nothing
    ///     constrains <c>TItem</c> to the response.
    /// </summary>
    private static void WriteGenericStream(CodeWriter writer, ImmutableArray<HostHandlerModel> streams)
    {
        writer.Member();
        writer.Documentation("<inheritdoc />");
        writer.Line($"public {AsyncEnumerable}<TItem> Stream<TItem>(global::Keryx.IRequest<{AsyncEnumerable}<TItem>> request, {OptionalTokenParameter}) =>");
        writer.Line($"    Stream<{AsyncEnumerable}<TItem>, TItem>(request, cancellationToken);");
        writer.Member();
        writer.Documentation("<inheritdoc />");
        writer.Line($"public {AsyncEnumerable}<TItem> Stream<TResponse, TItem>(global::Keryx.IRequest<TResponse> request, {OptionalTokenParameter})");
        writer.Open();
        WriteRequestNullCheck(writer);
        WriteRequestDispatch(writer, streams, "__StreamRequestIndex", static (stream, i, request) => StreamArm(stream, i, request));
        writer.Close();

        if (streams.Length > DispatchThreshold)
        {
            WriteTypeTable(writer, "stream request", "__streamRequestTypes", "__StreamRequestIndex", streams.Select(static h => h.MessageType).ToImmutableArray());
        }
    }

    /// <summary>
    ///     The result of one section of generic <c>Stream</c>, given the request as its exact type (a class) or as the interface-typed
    ///     <c>request</c> (a struct, unboxed here as the argument, never into a local of the dispatching method; <see cref="WriteRequestDispatch" />).
    /// </summary>
    private static string StreamArm(HostHandlerModel stream, int index, string request) =>
        $"({AsyncEnumerable}<TItem>)(object){StreamCall(stream, index, stream.MessageIsValueType ? Exact(stream.MessageType, true, request) : request)}";

    /// <summary>
    ///     The pipeline of one stream request, without checks: the typed overload and generic dispatch both call it. Without behaviors it
    ///     returns the handler's enumerable as is; with behaviors it calls the outermost stream behavior method directly, so one that is not an
    ///     iterator runs at the <c>Stream</c> call.
    /// </summary>
    private static void WriteStreamCore(CodeWriter writer, HostPipeline pipeline, int index) =>
        WritePipelineCore(
            writer,
            pipeline,
            $"private {AsyncEnumerable}<{pipeline.Handler.ResponseType}> {StreamCoreName(index)}({pipeline.Handler.MessageType} request, {( pipeline.Handler.ResultType is not null && !pipeline.Behaviors.IsEmpty ? $"{AsyncEnumerable}<{pipeline.Handler.ResponseType}>? {SourceName}, " : "" )}{TokenParameter})",
            StreamContextName(index),
            StreamContextField(index),
            GetStreamContextName(index),
            CreateStreamContextName(index),
            StreamLinkName(0)
        );

    /// <summary>
    ///     The pipeline context of one stream request: its handler's services or its handler (unless the invoker is static) and the injected
    ///     services of its stream behaviors, resolved once per scope, and one flat link struct per stream behavior (<c>StreamLink{k}</c>, the <c>next</c> of behavior
    ///     <c>k</c>). A stream pipeline with nothing to resolve has no context: its links are nested in a static class and take only the
    ///     request.
    /// </summary>
    private static void WriteStreamContext(CodeWriter writer, HostPipeline pipeline, int index) =>
        WritePipelineContext(
            writer,
            pipeline,
            StreamContextName(index),
            "stream pipeline",
            StreamLinkName,
            $"global::Keryx.IStreamNext<{pipeline.Handler.ResponseType}>",
            $"{AsyncEnumerable}<{pipeline.Handler.ResponseType}>"
        );

    private static string StreamLinkName(int position) => "StreamLink" + Digits(position + 1);

    private static string StreamContextName(int index) => "__StreamPipeline" + Digits(index);

    private static string StreamContextField(int index) => "__streamPipeline" + Digits(index);

    private static string GetStreamContextName(int index) => "__GetStreamPipeline" + Digits(index);

    private static string CreateStreamContextName(int index) => "__CreateStreamPipeline" + Digits(index);

    private static string StreamCoreName(int index) => "__Stream" + Digits(index);

    private static string TryStreamCoreName(int index) => "__TryStream" + Digits(index);
}
