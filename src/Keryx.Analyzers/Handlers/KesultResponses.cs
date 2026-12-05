using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

namespace Keryx.Analyzers.Handlers;

/// <summary>
///     One exception mapping: the failure type and the exception thrown for it, with the attribute that declares it.
/// </summary>
internal sealed record KesultExceptionMapping(ITypeSymbol? Case, ITypeSymbol? Exception, AttributeData Attribute);

/// <summary>
///     What the handler generator and <c>KesultExceptionAnalyzer</c> share (ADR 0001, Streaming): the failure types of a request that responds with
///     a <c>Kesult</c> and the exceptions they map to.
/// </summary>
internal static class KesultResponses
{
    /// <summary>The <c>Kesult</c> a request or stream request responds with, else <see langword="null" />.</summary>
    public static INamedTypeSymbol? Response(ITypeSymbol request, KeryxSymbols symbols) =>
        symbols.AsKesult(MessageType.Classify(request, symbols).ResponseType);

    /// <summary>The failure types, each once, without nullable annotations and with <c>Nullable&lt;T&gt;</c> as <c>T</c>.</summary>
    public static ImmutableArray<ITypeSymbol> Failures(INamedTypeSymbol kesult) =>
        [.. kesult.TypeArguments.Skip(1).Select(Normalize).Distinct<ITypeSymbol>(SymbolEqualityComparer.Default)];

    public static ITypeSymbol Normalize(ITypeSymbol type) =>
        type is INamedTypeSymbol { OriginalDefinition.SpecialType: SpecialType.System_Nullable_T } nullable
            ? nullable.TypeArguments[0]
            : type.WithNullableAnnotation(NullableAnnotation.None);

    /// <summary>The <c>[KesultException&lt;TException&gt;(typeof(Case))]</c> mappings on a request, in declared order.</summary>
    public static IEnumerable<KesultExceptionMapping> RequestMappings(ITypeSymbol request, KeryxSymbols symbols) =>
        request.GetAttributes()
               .Where(a => a.AttributeClass is { } type && KeryxSymbols.Is(type, symbols.KesultExceptionAttributeOfT))
               .Select(static a => new KesultExceptionMapping(
                           a.ConstructorArguments is [{ Value: ITypeSymbol caseType }] ? Normalize(caseType) : null,
                           a.AttributeClass!.TypeArguments[0],
                           a
                       )
                );

    /// <summary>The <c>[KesultException(typeof(TException))]</c> mapping on a failure type, or <see langword="null" />.</summary>
    public static KesultExceptionMapping? TypeMapping(ITypeSymbol failure, KeryxSymbols symbols) =>
        failure.OriginalDefinition.GetAttributes().FirstOrDefault(a => KeryxSymbols.IsAttribute(a, symbols.KesultExceptionAttribute)) is { } attribute
            ? new(failure, attribute.ConstructorArguments is [{ Value: ITypeSymbol exception }] ? exception : null, attribute)
            : null;

    /// <summary>The mapping in effect for a request's failure type: the request's own, else the failure type's.</summary>
    public static KesultExceptionMapping? Mapping(ITypeSymbol request, ITypeSymbol failure, KeryxSymbols symbols) =>
        RequestMappings(request, symbols).FirstOrDefault(m => SymbolEqualityComparer.Default.Equals(m.Case, failure)) ?? TypeMapping(failure, symbols);

    /// <summary>
    ///     The switch arms over a request's <c>Kesult.Value</c>: one yields the success, the others throw for the failures, a more specific
    ///     type before one it converts to (the compiler rejects the other order). A failure throws its mapped exception, or
    ///     <c>KeryxKesultFailureException</c> when it needs an arm of its own to stay out of a mapped or successful base type's. A mapping
    ///     that cannot be thrown (KRX045) is left out. The discard arm is the caller's.
    /// </summary>
    /// <param name="request">The request type.</param>
    /// <param name="kesult">Its response.</param>
    /// <param name="success">The success type, as the success arm matches and yields it.</param>
    /// <param name="unavailable">The expression that throws <c>KeryxKesultFailureException</c>.</param>
    /// <param name="symbols">The compilation's Keryx symbols.</param>
    public static ImmutableArray<string> Arms(ITypeSymbol request, INamedTypeSymbol kesult, ITypeSymbol success, string unavailable, KeryxSymbols symbols)
    {
        var compilation = symbols.Compilation;
        var successCase = Normalize(success);
        // The success first, so it wins over an unrelated failure type.
        var remaining = new List<ITypeSymbol> { successCase };
        remaining.AddRange(Failures(kesult).Where(f => !SymbolEqualityComparer.Default.Equals(f, successCase)));
        var arms = new List<(ITypeSymbol Case, ITypeSymbol? Exception, bool Success)>(remaining.Count);
        while (remaining.Count > 0)
        {
            var at = MostSpecific(remaining, compilation);
            var next = remaining[at];
            remaining.RemoveAt(at);
            var isSuccess = SymbolEqualityComparer.Default.Equals(next, successCase);
            var exception = !isSuccess
                         && Mapping(request, next, symbols) is { } mapping
                         && Problem(mapping.Exception, next, request, compilation) is null
                    ? mapping.Exception
                    : null;
            arms.Add((next, exception, isSuccess));
        }

        // Unmapped failures after the last arm that says something say nothing the discard arm does not.
        while (arms.Count > 0 && arms[arms.Count - 1] is { Exception: null, Success: false })
        {
            arms.RemoveAt(arms.Count - 1);
        }

        return
        [
            .. arms.Select((arm, i) =>
                    {
                        var pattern = CSharpText.TypeOf(arm.Case);
                        if (arm.Success)
                        {
                            return $"{pattern} __value => __value";
                        }

                        if (arm.Exception is not { } exception)
                        {
                            return $"{pattern} => {unavailable}";
                        }

                        var variable = "__case" + i.ToString(System.Globalization.CultureInfo.InvariantCulture);
                        return $"{pattern} {variable} => throw new {CSharpText.TypeOf(exception)}({variable})";
                    }
                ),
        ];
    }

    /// <summary>
    ///     Why the exception cannot be thrown for the failure from code in <paramref name="within" />, or <see langword="null" /> when it
    ///     can: it must be a concrete exception type with an accessible constructor that takes the failure value, any further parameter
    ///     optional.
    /// </summary>
    public static string? Problem(ITypeSymbol? exception, ITypeSymbol failure, ISymbol within, Compilation compilation)
    {
        if (exception is not INamedTypeSymbol { IsUnboundGenericType: false } type || !IsException(type, compilation))
        {
            return "it is not an exception type";
        }

        if (type.IsAbstract)
        {
            return "it is abstract";
        }

        var takesFailure = type.InstanceConstructors.Any(c => c.Parameters.Length > 0
                                                           && c.Parameters[0].RefKind == RefKind.None
                                                           && c.Parameters.Skip(1).All(static p => p.IsOptional)
                                                           && compilation.IsSymbolAccessibleWithin(c, within)
                                                           && Accepts(c.Parameters[0].Type, failure, compilation)
        );
        return takesFailure
            ? null
            : $"it has no accessible constructor that takes '{failure.ToDisplayString(SymbolDisplayFormat.CSharpShortErrorMessageFormat)}' (any further parameter optional)";
    }

    /// <summary>Whether a value of <paramref name="from" /> converts to <paramref name="to" /> without a cast or a user-defined conversion.</summary>
    private static bool Accepts(ITypeSymbol to, ITypeSymbol from, Compilation compilation)
    {
        if (compilation is not CSharpCompilation csharp)
        {
            return SymbolEqualityComparer.Default.Equals(to, from);
        }

        var conversion = csharp.ClassifyConversion(from, to);
        return conversion is { IsImplicit: true, IsUserDefined: false }
            && ( conversion.IsIdentity || conversion.IsReference || conversion.IsBoxing || conversion.IsNullable );
    }

    /// <summary>The index of the first type that no other of the types is more specific than.</summary>
    private static int MostSpecific(List<ITypeSymbol> types, Compilation compilation)
    {
        for (var candidate = 0; candidate < types.Count; candidate++)
        {
            var specific = true;
            for (var other = 0; specific && other < types.Count; other++)
            {
                specific = other == candidate || !Accepts(types[candidate], types[other], compilation);
            }

            if (specific)
            {
                return candidate;
            }
        }

        return 0;
    }

    private static bool IsException(INamedTypeSymbol type, Compilation compilation)
    {
        var exception = compilation.GetTypeByMetadataName(WellKnownTypeNames.Exception);
        for (var current = type; current is not null; current = current.BaseType)
        {
            if (SymbolEqualityComparer.Default.Equals(current, exception))
            {
                return true;
            }
        }

        return false;
    }
}
