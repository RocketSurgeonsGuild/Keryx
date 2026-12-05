using System.Globalization;
using System.Text;
using Microsoft.CodeAnalysis.Text;

namespace Keryx.Analyzers.Handlers;

/// <summary>
///     Writes the generated half of a handler class (ADR 0001, Handlers, Example) and the assembly manifest, as text through a
///     <see cref="CodeWriter" />.
/// </summary>
internal static class HandlerEmitter
{
    /// <summary>The manifest format this Keryx writes and reads (ADR 0001, Versioning).</summary>
    public const int ManifestFormatVersion = 2;

    /// <summary>The hint name of the assembly manifest. It does not end in <c>.Keryx.g.cs</c>, so no handler class can take it.</summary>
    public const string ManifestHintName = "KeryxManifest.g.cs";

    private const string ValueTask = "global::System.Threading.Tasks.ValueTask";
    private const string CancellationToken = "global::System.Threading.CancellationToken";

    /// <summary>The version in <c>[GeneratedCode("Keryx", version)]</c>.</summary>
    public static string Version => CodeWriter.Version;

    /// <summary><c>[assembly: KeryxManifest(FormatVersion = n)]</c>, which marks an assembly whose handlers the host reads.</summary>
    public static SourceText Manifest()
    {
        var writer = new CodeWriter(pragma: null, capacity: 128);
        writer.Line("[assembly: global::Keryx.Internal.KeryxManifest(FormatVersion = " + ManifestFormatVersion.ToString(CultureInfo.InvariantCulture) + ")]");
        return writer.ToSourceText();
    }

    /// <summary>
    ///     The source of the handler class's generated half, or <see langword="null" /> when nothing may be generated for it in this
    ///     compilation.
    /// </summary>
    public static SourceText? Emit(HandlerModel model, bool isHost, string? marker = null)
    {
        // In a host, generated code outside the class must reach the class and every type its members mention (OQ-24, OQ-29), and the
        // constructor of an instance handler class, which its pipeline context calls.
        if (isHost ? !model.HostReachable : !model.ValidOutsideHost)
        {
            return null;
        }

        // The generated members are internal whatever the class is: they are for a host's generated code, which is in the same assembly or
        // reaches them through unsafe accessors, and internal members compile in a class of any accessibility with a signature of any. A
        // handler whose signature mentions internal types stays out of the manifest with the host's other internal handlers, as does an
        // instance handler class whose constructor a referencing host could not call (OQ-103).
        const string memberAccess = "internal";
        var inManifest = model.InManifest(isHost);

        var writer = new CodeWriter(capacity: 2048);
        if (model.Namespace is { } ns)
        {
            writer.Namespace(ns);
        }

        // The chain of partial declarations, outermost first; the last one is the handler class. A static container's manifest entry is on
        // its generated Invoker instead (owner decision 70).
        for (var i = 0; i < model.Types.Count; i++)
        {
            writer.Member();
            if (i == model.Types.Count - 1 && inManifest && !model.HasInvokerClass)
            {
                WriteHandlerAttribute(writer, model);
            }

            writer.Line(Declaration(model.Types[i]));
            writer.Open();
        }

        if (model.HasInvokerClass)
        {
            WriteInvokerClass(writer, model, memberAccess, inManifest, marker);
        }
        else
        {
            WriteMembers(writer, model, memberAccess, marker);
        }

        if (isHost)
        {
            WriteStaticEntry(writer, model, marker);
        }

        for (var i = 0; i < model.Types.Count; i++)
        {
            writer.Close();
        }

        if (model.Namespace is not null)
        {
            writer.Close();
        }

        return writer.ToSourceText();
    }

    /// <summary>The partial declaration of one type of the chain, with the modifiers and keyword the user declared it with.</summary>
    private static string Declaration(TypeDeclarationModel type) =>
        type.Modifiers.Length > 0 ? $"{type.Modifiers} partial {type.Keyword} {type.Name}" : $"partial {type.Keyword} {type.Name}";

    /// <summary>
    ///     The handler class's <c>[KeryxHandler]</c> manifest entry. A <c>typeof</c> operand cannot carry a top-level nullable annotation, and
    ///     dropping a nested one (<c>Tag&lt;Ping, string&gt;</c> for a request that responds with <c>string?</c>) breaks a nullable constraint
    ///     (CS8631), so with behaviors or services the attribute is written with the nullable context disabled (<c>#nullable disable</c>
    ///     before it and <c>#nullable enable</c>, not <c>restore</c>, which returns to the project default, disabled for generated code, after it).
    ///     Attribute metadata keeps no annotations anyway.
    /// </summary>
    private static void WriteHandlerAttribute(CodeWriter writer, HandlerModel model)
    {
        var attribute = new StringBuilder(256)
                       .Append("[global::Keryx.Internal.KeryxHandler(typeof(")
                       .Append(TypeOfOperand(model.MessageType))
                       .Append("), global::Keryx.Internal.HandlerKind.")
                       .Append(model.Kind.ToString());
        if (model.Behaviors.Count > 0)
        {
            attribute.Append(", Behaviors = new global::System.Type[] { ");
            for (var i = 0; i < model.Behaviors.Count; i++)
            {
                attribute.Append(i == 0 ? "typeof(" : ", typeof(").Append(model.Behaviors[i]).Append(')');
            }

            attribute.Append(" }");
        }

        if (model.Order != 0)
        {
            attribute.Append(", Order = ").Append(model.Order.ToString(CultureInfo.InvariantCulture));
        }

        if (model.StaticInvoker)
        {
            attribute.Append(", StaticInvoker = true");
        }

        // The constructor a host calls: reference assemblies drop the internal generated members, so the manifest carries its parameters.
        var services = model.Instance ? [.. model.ConstructorParameters] : Injected(model);
        if (model.Instance)
        {
            attribute.Append(", Instance = true");
        }

        if (services.Length > 0)
        {
            attribute.Append(", Services = new global::System.Type[] { ");
            for (var i = 0; i < services.Length; i++)
            {
                attribute.Append(i == 0 ? "typeof(" : ", typeof(").Append(services[i].TypeOf ?? TypeOfOperand(services[i].Type)).Append(')');
            }

            attribute.Append(" }");
        }

        AppendExpressions(attribute, "ServiceKeys", services, static p => p.ServiceKey);
        AppendExpressions(attribute, "ServiceDefaults", services, static p => p.DefaultValue);

        attribute.Append(")]");
        if (model.Behaviors.Count == 0 && services.Length == 0)
        {
            writer.Line(attribute.ToString());
            return;
        }

        writer.Directive("#nullable disable");
        writer.Line(attribute.ToString());
        writer.Directive("#nullable enable");
    }

    /// <summary>
    ///     A <c>string[]</c> manifest argument with one C# expression, or <see langword="null" />, per service; nothing when every one is
    ///     <see langword="null" />. The nulls need the nullable context disabled, like the <c>typeof</c> operands of behaviors.
    /// </summary>
    private static void AppendExpressions(StringBuilder attribute, string name, ParameterModel[] services, Func<ParameterModel, string?> expression)
    {
        if (!services.Any(p => expression(p) is not null))
        {
            return;
        }

        attribute.Append(", ").Append(name).Append(" = new string[] { ");
        for (var i = 0; i < services.Length; i++)
        {
            attribute.Append(i == 0 ? "" : ", ").Append(expression(services[i]) is { } text ? Microsoft.CodeAnalysis.CSharp.SymbolDisplay.FormatLiteral(text, quote: true) : "null");
        }

        attribute.Append(" }");
    }

    /// <summary>
    ///     The members of a non-static handler class's (or a static invoker's) generated half: the fields and constructor of an injecting
    ///     handler, then the invoker. A non-static class keeps them on itself (owner decision 71). An instance handler class gets the instance
    ///     invoker only: its services are its own constructor's (owner decision 72), so it has no injected parameters.
    /// </summary>
    private static void WriteMembers(CodeWriter writer, HandlerModel model, string memberAccess, string? marker)
    {
        var injected = Injected(model);
        foreach (var parameter in injected)
        {
            writer.Member();
            writer.Line(CodeWriter.GeneratedCodeAttribute);
            writer.Line($"private readonly {parameter.Type} {FieldName(parameter)};");
        }

        if (injected.Length > 0)
        {
            writer.Member();
            writer.Documentation("<summary>Creates the handler with the services its handler method injects.</summary>");
            writer.Line(CodeWriter.GeneratedCodeAttribute);
            Marker(writer, marker);
            WriteConstructor(writer, memberAccess + " " + model.Types[^1].Name, injected);
        }

        writer.Member();
        writer.Documentation("<summary>Runs the handler only. No behaviors run.</summary>");
        writer.Line(CodeWriter.GeneratedCodeAttribute);
        Marker(writer, marker);
        WriteInvoker(
            writer,
            model,
            $"{memberAccess}{( model.StaticInvoker ? " static" : "" )} {InvokerReturnType(model)} {HandlerAnalysis.InvokerName}({model.MessageType} {MessageName(model)}, {CancellationToken} cancellationToken)",
            Invocation(model, ""),
            marker
        );
        WriteUnwrap(writer, model, memberAccess, marker);
    }

    /// <summary>
    ///     A static container's constructible part (owner decision 70): a nested <c>Invoker</c> class, which Keryx owns outright and so marks
    ///     with <c>[GeneratedCode]</c> at type level, holding the fields, the constructor and the instance <c>InvokeAsync</c>, and carrying
    ///     the manifest entry. <c>InvokeAsync</c> calls the container's private handler method, which a nested class can reach.
    /// </summary>
    private static void WriteInvokerClass(CodeWriter writer, HandlerModel model, string memberAccess, bool inManifest, string? marker)
    {
        var injected = Injected(model);
        writer.Member();
        writer.Documentation($"<summary>Runs <c>{model.Types[^1].Name}</c>'s handler with the services its handler method injects. No behaviors run.</summary>");
        if (inManifest)
        {
            WriteHandlerAttribute(writer, model);
        }

        writer.Line(CodeWriter.GeneratedCodeAttribute);
        writer.Line($"{memberAccess} sealed class {HandlerAnalysis.InvokerClassName}");
        writer.Open();
        foreach (var parameter in injected)
        {
            writer.Member(plainField: true);
            writer.Line($"private readonly {parameter.Type} {FieldName(parameter)};");
        }

        writer.Member();
        writer.Documentation("<summary>Creates the invoker with the services the handler method injects.</summary>");
        Marker(writer, marker);
        WriteConstructor(writer, memberAccess + " " + HandlerAnalysis.InvokerClassName, injected);

        writer.Member();
        writer.Documentation("<summary>Runs the handler only. No behaviors run.</summary>");
        Marker(writer, marker);
        WriteInvoker(
            writer,
            model,
            $"{memberAccess} {InvokerReturnType(model)} {HandlerAnalysis.InvokerName}({model.MessageType} {MessageName(model)}, {CancellationToken} cancellationToken)",
            Invocation(model, "this."),
            marker
        );
        WriteUnwrap(writer, model, memberAccess, marker);
        writer.Close();
    }

    /// <summary>
    ///     A generated constructor: the injected parameters, with their keys and defaults, assigned to their fields. The parameters keep the
    ///     handler method's names, so one may be another's field name (a parameter named __keryx_p_clock next to one named clock): this.
    ///     reaches the field past it (OQ-79).
    /// </summary>
    private static void WriteConstructor(CodeWriter writer, string head, ParameterModel[] injected)
    {
        writer.Parameters(head, [.. injected.Select(ConstructorParameter)]);
        writer.Open();
        foreach (var parameter in injected)
        {
            writer.Line($"this.{FieldName(parameter)} = {CSharpText.Identifier(parameter.Name)};");
        }

        writer.Close();
    }

    /// <summary>
    ///     In a host, the static entry of a handler with injected parameters, on the handler class itself (a static container's too): its
    ///     pipelines hold the services and call it, so they never construct the handler class or the <c>Invoker</c> (owner decision 44). It
    ///     is internal, like every generated member: only the host's own generated code calls it.
    /// </summary>
    private static void WriteStaticEntry(CodeWriter writer, HandlerModel model, string? marker)
    {
        var injected = Injected(model);
        if (injected.Length == 0)
        {
            return;
        }

        var parameters = new StringBuilder(64 * injected.Length);
        foreach (var parameter in injected)
        {
            parameters.Append(", ").Append(parameter.Type).Append(' ').Append(FieldName(parameter));
        }

        writer.Member();
        writer.Documentation(
            "<summary>",
            "    Runs the handler only, with the services its handler method injects. The host's pipelines call it with the services their",
            "    context resolved, so they never construct this class. No behaviors run.",
            "</summary>"
        );
        writer.Line(CodeWriter.GeneratedCodeAttribute);
        Marker(writer, marker);
        WriteInvoker(
            writer,
            model,
            $"internal static {InvokerReturnType(model)} {HandlerAnalysis.StaticEntryName}({model.MessageType} {MessageName(model)}{parameters}, {CancellationToken} cancellationToken)",
            Invocation(model, ""),
            marker
        );

        // The host's own pipelines name the container, not its Invoker.
        if (model.HasInvokerClass)
        {
            WriteUnwrap(writer, model, "internal", marker);
        }
    }

    /// <summary>
    ///     <c>[Experimental("KRX050")]</c>, on every member Keryx generates into a handler class (the constructor, <c>InvokeAsync</c>, the
    ///     constructor and <c>InvokeAsync</c> of a static container's <c>Invoker</c>, and a host's static entry): they are for a host's
    ///     generated code, which suppresses the diagnostic, so any other use of them is the error KRX050. The <c>Invoker</c> class itself is
    ///     not marked: <c>ExcludeHandler(typeof(C.Invoker))</c> names it (OQ-100). <see langword="null" /> when the compilation has no
    ///     <c>System.Diagnostics.CodeAnalysis.ExperimentalAttribute</c> it can use (before .NET 8); the attribute's <c>Message</c> is .NET 10's.
    /// </summary>
    public static string? ExperimentalMarker(Microsoft.CodeAnalysis.Compilation compilation)
    {
        if (compilation.GetTypeByMetadataName("System.Diagnostics.CodeAnalysis.ExperimentalAttribute") is not { } attribute
         || !compilation.IsSymbolAccessibleWithin(attribute, compilation.Assembly))
        {
            return null;
        }

        var message = attribute.GetMembers("Message").Length > 0 ? ", Message = \"" + ExperimentalMessage + "\"" : "";
        return "[global::System.Diagnostics.CodeAnalysis.Experimental(\"" + HandlerAnalysis.GeneratedMemberDiagnosticId + "\"" + message + ")]";
    }

    /// <summary>The message of KRX050 where <c>[Experimental]</c> takes one.</summary>
    public const string ExperimentalMessage =
        "This member is generated by Keryx for a host's generated code. Send the request, or publish the notification, through the mediator instead.";

    private static void Marker(CodeWriter writer, string? marker)
    {
        if (marker is not null)
        {
            writer.Line(marker);
        }
    }

    private static ParameterModel[] Injected(HandlerModel model) => [.. model.Parameters.Where(static p => p.Role == ParameterRole.Injected)];

    private static string MessageName(HandlerModel model) => model.Kind == HandlerKind.Notification ? "notification" : "request";

    /// <summary>
    ///     The call of the handler method. The invoker passes the fields (through <paramref name="fieldReceiver" />, <c>this.</c> in an
    ///     <c>Invoker</c>); the static entry takes parameters with the fields' names, so the call reads the same in both.
    /// </summary>
    private static string Invocation(HandlerModel model, string fieldReceiver)
    {
        var call = new StringBuilder(64).Append(model.MethodName).Append('(');
        for (var i = 0; i < model.Parameters.Count; i++)
        {
            var parameter = model.Parameters[i];
            call.Append(i == 0 ? "" : ", ")
                .Append(
                     parameter.Role switch
                     {
                         ParameterRole.Message => MessageName(model),
                         ParameterRole.CancellationToken => "cancellationToken",
                         ParameterRole.Injected or ParameterRole.Invalid => fieldReceiver + FieldName(parameter),
                         _ => fieldReceiver + FieldName(parameter),
                     }
                 );
        }

        return call.Append(')').ToString();
    }

    /// <summary>
    ///     An invoker (<c>InvokeAsync</c> or the static entry): the call of the handler method with the return adaptation of its shape (ADR
    ///     0001, Handlers, return adaptation).
    /// </summary>
    private static void WriteInvoker(CodeWriter writer, HandlerModel model, string declaration, string invocation, string? marker)
    {
        var result = model.NullabilityDiffers ? invocation + "!" : invocation;
        switch (model.ReturnShape)
        {
            case ReturnShape.StreamResponse or ReturnShape.AwaitedStreamResponse:
                WriteKesultStreamInvoker(writer, model, declaration, invocation);
                break;
            case ReturnShape.Void:
                writer.Line(declaration);
                writer.Open();
                writer.Line(invocation + ";");
                writer.Line("return default;");
                writer.Close();
                break;
            case ReturnShape.ValueTaskOfT or ReturnShape.AsyncEnumerable:
                writer.Arrow(declaration, result);
                break;
            case ReturnShape.TaskOfT or ReturnShape.Synchronous:
                writer.Arrow(declaration, $"new {ValueTask}<{model.ResponseType}>({result})");
                break;
            case ReturnShape.ValueTask:
                writer.Arrow(declaration, invocation);
                break;
            default:
                writer.Arrow(declaration, $"new {ValueTask}({invocation})");
                break;
        }
    }

    /// <summary>The expression that throws for a response that holds no success, from the local or parameter <c>__response</c>.</summary>
    public static string Failure(string responseType) => $"throw new global::Keryx.KeryxKesultFailureException(typeof({responseType}), __response.Value)";

    /// <summary>
    ///     The invoker of a stream request that responds with a <c>Kesult</c>: an <c>async</c> iterator that calls the handler when the stream
    ///     is enumerated, yields the items of a success and throws for a failure.
    /// </summary>
    private static void WriteKesultStreamInvoker(CodeWriter writer, HandlerModel model, string declaration, string invocation)
    {
        const string tokenParameter = CancellationToken + " cancellationToken)";
        var itemsType = InvokerReturnType(model);
        var at = declaration.IndexOf(itemsType, StringComparison.Ordinal);
        var forgiving = model.NullabilityDiffers ? "!" : "";
        var response = model.ReturnShape == ReturnShape.AwaitedStreamResponse ? $"await {invocation}.ConfigureAwait(false)" : invocation;

        writer.Line(
            declaration.Insert(at, "async ")
                       .Replace(", " + tokenParameter, ", [global::System.Runtime.CompilerServices.EnumeratorCancellationAttribute] " + tokenParameter)
        );
        writer.Open();
        writer.Line($"var __response = {response}{forgiving};");
        WriteKesultSwitch(writer, model, "var __stream =", model.StreamResponseType!);
        writer.Line("await foreach (var __item in global::System.Threading.Tasks.TaskAsyncEnumerableExtensions.ConfigureAwait(__stream, false).WithCancellation(cancellationToken))");
        writer.Open();
        writer.Line("yield return __item;");
        writer.Close();
        writer.Close();
    }

    /// <summary>
    ///     For a request that responds with a <c>Kesult</c>, the static member that returns its success or throws for a failure. The host's
    ///     <c>Send</c> calls it with the result of the pipeline.
    /// </summary>
    private static void WriteUnwrap(CodeWriter writer, HandlerModel model, string access, string? marker)
    {
        if (model.SuccessType is not { } success)
        {
            return;
        }

        writer.Member();
        writer.Documentation("<summary>Returns the success of a result, or throws for a failure.</summary>");
        writer.Line(CodeWriter.GeneratedCodeAttribute);
        Marker(writer, marker);
        writer.Line($"{access} static {success} {HandlerAnalysis.UnwrapName}({model.ResponseType} __response)");
        writer.Open();
        WriteKesultSwitch(writer, model, "return", model.ResponseType!);
        writer.Close();
    }

    private static void WriteKesultSwitch(CodeWriter writer, HandlerModel model, string head, string responseType)
    {
        writer.Line($"{head} __response.Value switch");
        writer.Line("{");
        if (model.SuccessType is { } success && success.EndsWith("?", StringComparison.Ordinal))
        {
            // A nullable success holds nothing when it is null.
            writer.Line("    null => default,");
        }

        foreach (var arm in model.KesultArms)
        {
            writer.Line($"    {arm},");
        }

        writer.Line($"    _ => {Failure(TypeOfOperand(responseType))},");
        writer.Line("};");
    }

    private static string InvokerReturnType(HandlerModel model) =>
        model.Kind switch
        {
            HandlerKind.Notification => ValueTask,
            HandlerKind.Stream => $"global::System.Collections.Generic.IAsyncEnumerable<{model.ResponseType}>",
            _ when model.ResponseType is null => ValueTask,
            _ => $"{ValueTask}<{model.ResponseType}>",
        };

    /// <summary>
    ///     A parameter of the generated constructor: the handler method's parameter with its <c>[FromKeyedServices]</c> key and default value.
    /// </summary>
    private static string ConstructorParameter(ParameterModel parameter)
    {
        var text = $"{parameter.Type} {CSharpText.Identifier(parameter.Name)}";
        if (parameter.DefaultValue is { } defaultValue)
        {
            text += " = " + defaultValue;
        }

        return parameter.ServiceKey is { } key ? $"[global::Microsoft.Extensions.DependencyInjection.FromKeyedServicesAttribute({key})] {text}" : text;
    }

    /// <summary>
    ///     The field of an injected parameter, and the static entry's parameter for it: <see cref="HandlerAnalysis.InjectedFieldPrefix" /> and
    ///     the parameter's name, which no other generated member can take (owner decision 50, OQ-79). The name is never a keyword, so it needs
    ///     no <c>@</c>.
    /// </summary>
    private static string FieldName(ParameterModel parameter) => HandlerAnalysis.InjectedFieldPrefix + parameter.Name;

    /// <summary>A <c>typeof</c> operand cannot carry a nullable reference annotation.</summary>
    private static string TypeOfOperand(string type) => type.EndsWith("?", StringComparison.Ordinal) ? type[..^1] : type;
}
