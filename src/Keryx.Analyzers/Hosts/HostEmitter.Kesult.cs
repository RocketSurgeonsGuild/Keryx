using System.Collections.Immutable;
using Keryx.Analyzers.Handlers;

namespace Keryx.Analyzers.Hosts;

/// <summary>
///     <c>Send</c> and <c>SendFull</c> of the requests that respond with a <c>Kesult</c> (ADR 0001, Streaming): per request, the pipeline's
///     result handed to the handler class's unwrap member; the <c>ISender</c> overload per number of failures, which dispatches as generic
///     <c>Send</c> does.
/// </summary>
internal static partial class HostEmitter
{
    /// <summary>The most failure types a <c>Kesult</c> has, and so the number of <c>Send</c> overloads <c>ISender</c> declares for them.</summary>
    private static int MaxKesultFailures => KnownTypeNames.Kesults.Length;

    private static void WriteTypedKesultSend(CodeWriter writer, HostHandlerModel request, int index)
    {
        writer.Member();
        writer.Documentation(
            "<summary>",
            $"    Sends a <c>{Display(request.MessageType)}</c> through its pipeline and returns the success of its result, without type dispatch{( request.MessageIsValueType ? " or boxing it" : "" )}.",
            "</summary>",
            "<param name=\"request\">The request.</param>",
            "<param name=\"cancellationToken\">The token passed to the handler.</param>",
            "<returns>The success; a failure throws.</returns>"
        );
        writer.Line($"public {ValueTask}<{request.SuccessType}> Send({request.MessageType} request, {OptionalTokenParameter})");
        WriteTypedKesultBody(writer, request, UnwrapCoreName(index));

        writer.Member();
        writer.Documentation(
            "<summary>",
            $"    Sends a <c>{Display(request.MessageType)}</c> through its pipeline and returns its whole result, without throwing for a failure.",
            "</summary>",
            "<param name=\"request\">The request.</param>",
            "<param name=\"cancellationToken\">The token passed to the handler.</param>",
            "<returns>The result.</returns>"
        );
        writer.Line($"public {ResponseTask(request)} SendFull({request.MessageType} request, {OptionalTokenParameter})");
        WriteTypedKesultBody(writer, request, CoreName(index));
    }

    private static void WriteTypedKesultBody(CodeWriter writer, HostHandlerModel request, string core)
    {
        writer.Open();
        if (!request.MessageIsValueType)
        {
            writer.Line($"{ThrowIfNull}(request);");
        }

        writer.Line($"return {core}(request, cancellationToken);");
        writer.Close();
    }

    /// <summary>The pipeline of one request that responds with a <c>Kesult</c>, followed by the unwrapping of its result.</summary>
    private static void WriteUnwrapCore(CodeWriter writer, HostHandlerModel request, int index)
    {
        var unwrap = request.AccessorType is null
            ? $"{request.HandlerClass}.{HandlerAnalysis.UnwrapName}(response)"
            : $"{HandlerAccessName(request.AccessorIndex)}.{HandlerAnalysis.UnwrapName}(null, response)";
        writer.Member();
        writer.Line($"private async {ValueTask}<{request.SuccessType}> {UnwrapCoreName(index)}({request.MessageType} request, {TokenParameter})");
        writer.Open();
        writer.Line($"var response = await {CoreName(index)}(request, cancellationToken).ConfigureAwait(false);");
        writer.Line($"return {unwrap};");
        writer.Close();
    }

    private static void WriteGenericKesultSend(CodeWriter writer, ImmutableArray<(HostHandlerModel Handler, int Index)> requests)
    {
        var types = new System.Text.StringBuilder(64);
        for (var failures = 1; failures <= MaxKesultFailures; failures++)
        {
            types.Append(failures == 1 ? "T" : ", T").Append(Digits(failures));
            var response = $"global::Keryx.Kesult<TResult, {types}>";
            writer.Member();
            writer.Documentation("<inheritdoc />");
            writer.Line($"public {ValueTask}<TResult> Send<TResult, {types}>(global::Keryx.IRequest<{response}> request, {OptionalTokenParameter}) =>");
            writer.Line($"    __SendUnwrapped<{response}, TResult>(request, cancellationToken);");
        }

        var handlers = requests.Select(static r => r.Handler).ToImmutableArray();
        writer.Member();
        writer.Line($"private {ValueTask}<TResult> __SendUnwrapped<TResponse, TResult>(global::Keryx.IRequest<TResponse> request, {TokenParameter})");
        writer.Open();
        WriteRequestNullCheck(writer);
        WriteRequestDispatch(writer, handlers, "__KesultRequestIndex", (_, i, request) => $"{UnwrapDispatchName(requests[i].Index)}<TResult>({request}, cancellationToken)");
        writer.Close();

        if (requests.Length > DispatchThreshold)
        {
            WriteTypeTable(writer, "Kesult request", "__kesultRequestTypes", "__KesultRequestIndex", handlers.Select(static h => h.MessageType).ToImmutableArray());
        }

        foreach (var (handler, index) in requests)
        {
            var parameter = handler.MessageIsValueType ? $"global::Keryx.IRequest<{handler.ResponseType}>" : handler.MessageType;
            var argument = handler.MessageIsValueType ? Exact(handler.MessageType, true, "request") : "request";
            writer.Member();
            writer.Line(CodeWriter.NoInliningAttribute);
            writer.Line(
                $"private {ValueTask}<TResult> {UnwrapDispatchName(index)}<TResult>({( handler.MessageIsValueType ? "object" : parameter )} request, {TokenParameter})"
            );
            writer.Open();
            writer.Line($"var response = {UnwrapCoreName(index)}({( handler.MessageIsValueType ? $"({handler.MessageType})request" : argument )}, cancellationToken);");
            writer.Line($"return {Unsafe}.As<{ValueTask}<{handler.SuccessType}>, {ValueTask}<TResult>>(ref response);");
            writer.Close();
        }
    }

    private static string UnwrapCoreName(int index) => "__Unwrap" + Digits(index);

    private static string UnwrapDispatchName(int index) => "__DispatchUnwrap" + Digits(index);
}
