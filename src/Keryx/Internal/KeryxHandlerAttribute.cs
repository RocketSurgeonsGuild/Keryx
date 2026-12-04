using System.ComponentModel;

namespace Keryx.Internal;

/// <summary>
///     Manifest entry the generator puts on every generated public or internal handler partial, so a host can find the handler in compiled metadata.
///     Used by generated code only.
/// </summary>
/// <param name="targetType">The request, stream request or notification parameter type of the handler.</param>
/// <param name="kind">What the handler handles.</param>
[AttributeUsage(AttributeTargets.Class), EditorBrowsable(EditorBrowsableState.Never)]
public sealed class KeryxHandlerAttribute(Type targetType, HandlerKind kind) : Attribute
{
    /// <summary>
    ///     The request, stream request or notification parameter type of the handler. For a polymorphic notification handler, a base type or
    ///     interface.
    /// </summary>
    public Type TargetType { get; } = targetType;

    /// <summary>
    ///     What the handler handles.
    /// </summary>
    public HandlerKind Kind { get; } = kind;

    /// <summary>
    ///     The behavior classes attached to a request or stream request handler method, in declared order. Empty for a notification handler,
    ///     which has no behaviors of its own.
    /// </summary>
    [SuppressMessage("Performance", "CA1819:Properties should not return arrays", Justification = "Attribute arguments are arrays.")]
    public Type[] Behaviors { get; init; } = [];

    /// <summary>
    ///     The <see cref="HandlerOrderAttribute.Order" /> of a notification handler.
    /// </summary>
    public int Order { get; init; }

    /// <summary>
    ///     <see langword="true" /> when the handler has no injected parameters, so the generated <c>InvokeAsync</c> is static.
    /// </summary>
    public bool StaticInvoker { get; init; }

    /// <summary>
    ///     The parameter types of the constructor a host calls, in order: the generated constructor of a static handler's class (or of a
    ///     static container's <c>Invoker</c>), or the constructor an instance handler class's author wrote. The generated members are
    ///     internal, and a reference assembly drops internal members, so a host reads the constructor here. Empty for a static invoker.
    /// </summary>
    [SuppressMessage("Performance", "CA1819:Properties should not return arrays", Justification = "Attribute arguments are arrays.")]
    public Type[] Services { get; init; } = [];

    /// <summary>
    ///     The <c>[FromKeyedServices]</c> key of each of <see cref="Services" /> as a C# expression, or <see langword="null" /> for a service
    ///     without a key. Empty when none has one.
    /// </summary>
    [SuppressMessage("Performance", "CA1819:Properties should not return arrays", Justification = "Attribute arguments are arrays.")]
    public string?[] ServiceKeys { get; init; } = [];

    /// <summary>
    ///     The default value of each of <see cref="Services" /> as a C# expression, or <see langword="null" /> for a required service. Empty
    ///     when none has one.
    /// </summary>
    [SuppressMessage("Performance", "CA1819:Properties should not return arrays", Justification = "Attribute arguments are arrays.")]
    public string?[] ServiceDefaults { get; init; } = [];

    /// <summary>
    ///     <see langword="true" /> for an instance handler class, whose author wrote the constructor and which a scope may dispose.
    /// </summary>
    public bool Instance { get; init; }
}

/// <summary>
///     Marks an assembly whose handler partials the Keryx generator produced, and the manifest format it used. Used by generated code only.
/// </summary>
[AttributeUsage(AttributeTargets.Assembly), EditorBrowsable(EditorBrowsableState.Never)]
public sealed class KeryxManifestAttribute : Attribute
{
    /// <summary>
    ///     The manifest format version. A host reports KRX032 for a version newer than it understands.
    /// </summary>
    public int FormatVersion { get; init; }
}
