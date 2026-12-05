using System.Globalization;
using Microsoft.CodeAnalysis.Text;

namespace Keryx.Analyzers.Hosts;

/// <summary>
///     The host's interceptors (owner decision 61; ADR 0001, Typed overloads): a <c>file static class</c> in <c>Keryx.Generated</c> with one
///     non-generic interceptor per (method, type argument, argument type), each carrying the <c>[InterceptsLocation]</c> of every call it
///     replaces, and the <c>file</c>-local <c>InterceptsLocationAttribute</c> the compiler recognizes by name.
/// </summary>
internal static partial class HostEmitter
{
    public const string InterceptorsHintName = "KeryxInterceptors.Keryx.g.cs";

    private const string InterceptsLocationAttribute = "global::System.Runtime.CompilerServices.InterceptsLocation";

    /// <summary>
    ///     The interceptors file. Each interceptor has the constructed signature of the method it intercepts, with the receiver as its
    ///     <c>this</c> parameter (<c>ISender</c> for <c>Send</c> and <c>Stream</c>, <c>IPublisher</c> for <c>Publish</c>, whatever the call's
    ///     receiver type). When the receiver is this host's <c>KeryxMediator</c> it calls the typed overload with the argument as its own type:
    ///     <c>Unsafe.As</c> for a class (the argument's static type proves it is one, and a request's is sealed, so it is its exact type), an
    ///     unbox for a struct (boxed by the call's conversion to the parameter type). Any other receiver (a test double, a decorator) gets the
    ///     original interface call, with the same arguments and type argument, from a non-inlined helper (<c>__Send0Fallback</c> for
    ///     <c>Send0</c>). The interceptor is <c>AggressiveInlining</c>: without the generic virtual call in its body, its fast path inlined
    ///     into the caller saves no callee-saved registers, and ILC inlines it in a plain publish too, where it tail-called it before (owner
    ///     decision 65, OQ-91). The typed overload checks for <see langword="null" /> as generic dispatch does, so the exceptions are the
    ///     same. Nullable warnings are off: a call in an oblivious context has an oblivious type argument, which the typed overload's annotated
    ///     return type does not convert to without a warning.
    /// </summary>
    public static SourceText Interceptors(HostInterceptorsModel model)
    {
        var writer = new CodeWriter(CodeWriter.HostPragma, capacity: 2048 + 1024 * model.Interceptors.Count);
        writer.Directive("#nullable disable warnings");
        writer.Line();
        writer.Namespace("System.Runtime.CompilerServices");
        writer.Member();
        writer.Documentation(
            "<summary>",
            "    Marks an interceptor: the call it replaces, as the location data <c>SemanticModel.GetInterceptableLocation</c> encodes it. Local",
            "    to this file, so it never conflicts with another generator's.",
            "</summary>"
        );
        writer.Line("[global::System.AttributeUsage(global::System.AttributeTargets.Method, AllowMultiple = true)]");
        writer.Line("file sealed class InterceptsLocationAttribute : global::System.Attribute");
        writer.Open();
        writer.Member();
        writer.Line("public InterceptsLocationAttribute(int version, string data)");
        writer.Open();
        writer.Close();
        writer.Close();
        writer.Close();
        writer.Line();

        var mediator = $"global::{model.MediatorNamespace}.KeryxMediator";
        writer.Namespace(InterceptedCalls.Namespace);
        writer.Member();
        writer.Documentation(
            "<summary>",
            $"    Routes this host's calls of <c>ISender.Send</c>, <c>ISender.Stream</c> and <c>IPublisher.Publish</c> to the typed overloads of",
            $"    <see cref=\"{mediator}\" /> when the receiver is one, without type dispatch.",
            "</summary>"
        );
        writer.Line(CodeWriter.GeneratedCodeAttribute);
        writer.Line("file static class KeryxInterceptors");
        writer.Open();
        var counts = new int[3];
        foreach (var interceptor in model.Interceptors)
        {
            WriteInterceptor(writer, interceptor, mediator, counts[(int)interceptor.Method]++);
        }

        writer.Close();
        writer.Close();
        return writer.ToSourceText();
    }

    private static void WriteInterceptor(CodeWriter writer, InterceptorModel interceptor, string mediator, int index)
    {
        var (verb, receiverType, receiver, parameterType, parameter, returnType) = interceptor.Method switch
        {
            InterceptedMethod.Send when interceptor.TypeArgument.Length == 0 => (
                "Sends", "global::Keryx.ISender", "sender", "global::Keryx.IRequest", "request", ValueTask),
            InterceptedMethod.Send => (
                "Sends", "global::Keryx.ISender", "sender", $"global::Keryx.IRequest<{interceptor.TypeArgument}>", "request",
                $"{ValueTask}<{interceptor.TypeArgument}>"),
            InterceptedMethod.Stream => (
                "Streams", "global::Keryx.ISender", "sender", $"global::Keryx.IRequest<global::System.Collections.Generic.IAsyncEnumerable<{interceptor.TypeArgument}>>", "request",
                $"{AsyncEnumerable}<{interceptor.TypeArgument}>"),
            _ => ("Publishes", "global::Keryx.IPublisher", "publisher", interceptor.TypeArgument, "notification", ValueTask),
        };

        // A Publish whose type argument is the argument's own type passes it as it is; otherwise the argument is converted back.
        var argument = interceptor.Method == InterceptedMethod.Publish && interceptor.TypeArgument == interceptor.ArgumentType
            ? parameter
            : interceptor.ArgumentIsValueType
                ? $"({interceptor.ArgumentType}){parameter}"
                : $"{Unsafe}.As<{interceptor.ArgumentType}>({parameter})";
        var calls = interceptor.Locations.Count == 1 ? "the call" : $"the {interceptor.Locations.Count} calls";
        writer.Member();
        writer.Documentation(
            "<summary>",
            $"    {verb} a <c>{Display(interceptor.ArgumentType)}</c> through the typed overload when the receiver is this host's mediator, for",
            $"    {calls} below; otherwise makes the interface call.",
            "</summary>"
        );
        foreach (var location in interceptor.Locations)
        {
            writer.Line($"// {CommentText(Path.GetFileName(location.FilePath))}({location.Line},{location.Column})");
            writer.Line($"[{InterceptsLocationAttribute}({location.Version}, {CodeWriter.Literal(location.Data)})]");
        }

        var name = $"{interceptor.Method}{index}";
        var fallback = $"__{name}Fallback";
        writer.Line(CodeWriter.AggressiveInliningAttribute);
        writer.Line($"public static {returnType} {name}(this {receiverType} {receiver}, {parameterType} {parameter}, {TokenParameter})");
        writer.Open();
        writer.Line($"if ({receiver} is {mediator} mediator)");
        writer.Open();
        writer.Line($"return mediator.{interceptor.Method}({argument}, cancellationToken);");
        writer.CloseStatement();
        writer.Line($"return {fallback}({receiver}, {parameter}, cancellationToken);");
        writer.Close();

        writer.Member();
        writer.Documentation(
            $"<summary>The interface call of <see cref=\"{name}\" /> for any other receiver, not inlined so the interceptor saves no registers.</summary>"
        );
        writer.Line(CodeWriter.NoInliningAttribute);
        writer.Arrow(
            $"private static {returnType} {fallback}({receiverType} {receiver}, {parameterType} {parameter}, {TokenParameter})",
            $"{receiver}.{interceptor.Method}({parameter}, cancellationToken)"
        );
    }

    /// <summary>
    ///     The text with every character that would end a <c>//</c> comment (a control character, which covers <c>\r</c>, <c>\n</c> and
    ///     U+0085, or the line and paragraph separators U+2028 and U+2029) replaced with <c>?</c>: a file name may contain them, and the rest
    ///     of the name would otherwise be read as code.
    /// </summary>
    private static string CommentText(string text)
    {
        if (!text.Any(EndsComment))
        {
            return text;
        }

        var characters = text.ToCharArray();
        for (var i = 0; i < characters.Length; i++)
        {
            if (EndsComment(characters[i]))
            {
                characters[i] = '?';
            }
        }

        return new(characters);
    }

    private static bool EndsComment(char character) =>
        char.IsControl(character) || char.GetUnicodeCategory(character) is UnicodeCategory.LineSeparator or UnicodeCategory.ParagraphSeparator;
}
