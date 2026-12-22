using System.Collections.Immutable;
using Keryx.Analyzers.Handlers;
using Microsoft.CodeAnalysis;

namespace Keryx.Analyzers.Hosts;

/// <summary>
///     Reads <c>[assembly: ExcludeHandler]</c> (ADR 0001, Host control), which names a handler class by its type or, when it is internal to
///     its library, by its metadata name and assembly.
/// </summary>
internal static class HandlerExclusions
{
    /// <summary>The name of the generated mediator, which tells a referenced host from a library.</summary>
    public const string MediatorName = "KeryxMediator";

    /// <summary>
    ///     The host's own entries, each with the class as a manifest names it and, to find the host's own handlers (KRX039), the class
    ///     itself: <see langword="null" /> for a name that is not a class of the host.
    /// </summary>
    public static ImmutableArray<(ExclusionModel Model, KeryxTypeReference Class, ITypeSymbol? Type)> Of(Compilation compilation, KeryxSymbols symbols)
    {
        var exclusions = ImmutableArray.CreateBuilder<(ExclusionModel, KeryxTypeReference, ITypeSymbol?)>();
        foreach (var attribute in compilation.Assembly.GetAttributes())
        {
            if (!KeryxSymbols.IsAttribute(attribute, symbols.ExcludeHandlerAttribute) || Read(attribute) is not { } reference)
            {
                continue;
            }

            var location = LocationInfo.From(HandlerAnalysis.AttributeLocation(attribute));
            if (attribute.ConstructorArguments[0].Value is ITypeSymbol type)
            {
                exclusions.Add((new(CSharpText.TypeOf(type), type.ToDisplayString(SymbolDisplayFormat.CSharpShortErrorMessageFormat), location), reference, type));
                continue;
            }

            var own = string.Equals(reference.Assembly, compilation.Assembly.Identity.Name, StringComparison.Ordinal)
                ? compilation.Assembly.GetTypeByMetadataName(reference.MetadataName)
                : null;
            exclusions.Add(
                (
                    new($"{reference.MetadataName}, {reference.Assembly}", reference.MetadataName, location, $"\"{reference.MetadataName}\", \"{reference.Assembly}\""),
                    reference,
                    own
                )
            );
        }

        return exclusions.ToImmutable();
    }

    /// <summary>
    ///     The entries of a referenced host. An assembly does not say that it is a host, but its generated mediator does; in any other
    ///     assembly the attribute has no effect (KRX043).
    /// </summary>
    public static IEnumerable<KeryxTypeReference> OfReferencedHost(IAssemblySymbol assembly, KeryxSymbols symbols) =>
        assembly.TypeNames.Contains(MediatorName)
            ? assembly.GetAttributes().Where(a => KeryxSymbols.IsAttribute(a, symbols.ExcludeHandlerAttribute)).Select(Read).OfType<KeryxTypeReference>()
            : [];

    private static KeryxTypeReference? Read(AttributeData attribute) =>
        attribute.ConstructorArguments switch
        {
            [{ Kind: TypedConstantKind.Type, Value: ITypeSymbol type }] => ReferenceScan.Reference(type),
            [{ Value: string name }, { Value: string assembly }] => new(assembly, name, false, ImmutableArray<KeryxTypeReference>.Empty, ImmutableArray<int>.Empty),
            _ => null,
        };
}
