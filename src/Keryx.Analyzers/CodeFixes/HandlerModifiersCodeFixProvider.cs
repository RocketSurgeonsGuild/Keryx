using System.Collections.Immutable;
using System.Composition;
using Keryx.Analyzers.Diagnostics;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeActions;
using Microsoft.CodeAnalysis.CodeFixes;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Keryx.Analyzers.CodeFixes;

/// <summary>
///     KRX002: makes a handler method <c>private</c>, keeping it static or instance (a static handler injects services into the method, an
///     instance handler takes them through its class's constructor; owner decision 72). Offered for the modifier half of KRX002 only; a wrong
///     return type needs a person.
/// </summary>
[ExportCodeFixProvider(LanguageNames.CSharp, Name = nameof(HandlerModifiersCodeFixProvider))]
[Shared]
public sealed class HandlerModifiersCodeFixProvider : CodeFixProvider
{
    private const string EquivalenceKey = "Keryx.MakeHandlerPrivate";

    private static readonly SyntaxKind[] RemovedKinds =
    [
        SyntaxKind.VirtualKeyword,
        SyntaxKind.SealedKeyword,
        SyntaxKind.AbstractKeyword,
        SyntaxKind.NewKeyword,
    ];

    /// <inheritdoc />
    public override ImmutableArray<string> FixableDiagnosticIds { get; } = [Descriptors.InvalidHandlerSignature.Id];

    /// <inheritdoc />
    public override FixAllProvider GetFixAllProvider() => WellKnownFixAllProviders.BatchFixer;

    /// <inheritdoc />
    public override async Task RegisterCodeFixesAsync(CodeFixContext context)
    {
        var root = await context.Document.GetSyntaxRootAsync(context.CancellationToken).ConfigureAwait(false);
        foreach (var diagnostic in context.Diagnostics)
        {
            if (!diagnostic.Properties.TryGetValue(Descriptors.ReasonProperty, out var reason)
             || reason != Descriptors.ModifiersReason
             || root?.FindNode(diagnostic.Location.SourceSpan).FirstAncestorOrSelf<MethodDeclarationSyntax>() is not { } method)
            {
                continue;
            }

            context.RegisterCodeFix(
                CodeAction.Create(
                    "Make the handler private",
                    _ => Task.FromResult(context.Document.WithSyntaxRoot(root.ReplaceNode(method, MakePrivate(method)))),
                    EquivalenceKey
                ),
                diagnostic
            );
        }
    }

    /// <summary><c>private</c> first, then the method's other modifiers (<c>static</c>, <c>async</c>, ...) minus the ones a private method cannot have.</summary>
    private static MethodDeclarationSyntax MakePrivate(MethodDeclarationSyntax method)
    {
        var kept = method.Modifiers.Where(static m => !SyntaxEditing.IsAccessibility(m) && Array.IndexOf(RemovedKinds, m.Kind()) < 0);
        var modifiers = new[] { SyntaxFactory.Token(SyntaxKind.PrivateKeyword) }.Concat(kept);
        return SyntaxEditing.WithNewModifiers(method, modifiers);
    }
}
