using System.Collections.Immutable;
using System.Composition;
using Keryx.Analyzers.Behaviors;
using Keryx.Analyzers.Diagnostics;
using Keryx.Analyzers.Handlers;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeActions;
using Microsoft.CodeAnalysis.CodeFixes;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;

namespace Keryx.Analyzers.CodeFixes;

/// <summary>
///     KRX028: makes the behavior class and the types that contain it <c>partial</c>, so Keryx generates the request behavior method for
///     requests with no response; or writes that method into the class, rewritten from the open method as far as Keryx can
///     (<see cref="BehaviorCopyPlan.MethodText" />), for a body that uses the response and has to be finished by hand.
/// </summary>
[ExportCodeFixProvider(LanguageNames.CSharp, Name = nameof(RequestBehaviorCopyCodeFixProvider))]
[Shared]
public sealed class RequestBehaviorCopyCodeFixProvider : CodeFixProvider
{
    private const string AddPartialKey = "Keryx.AddBehaviorPartial";
    private const string WriteMethodKey = "Keryx.WriteNoResponseBehavior";

    /// <inheritdoc />
    public override ImmutableArray<string> FixableDiagnosticIds { get; } = [Descriptors.RequestBehaviorNotCopied.Id];

    /// <inheritdoc />
    public override FixAllProvider GetFixAllProvider() => WellKnownFixAllProviders.BatchFixer;

    /// <inheritdoc />
    public override async Task RegisterCodeFixesAsync(CodeFixContext context)
    {
        var root = await context.Document.GetSyntaxRootAsync(context.CancellationToken).ConfigureAwait(false);
        var semanticModel = await context.Document.GetSemanticModelAsync(context.CancellationToken).ConfigureAwait(false);
        if (root is null || semanticModel is null)
        {
            return;
        }

        foreach (var diagnostic in context.Diagnostics)
        {
            if (root.FindNode(diagnostic.Location.SourceSpan).FirstAncestorOrSelf<MethodDeclarationSyntax>() is not { } declaration
             || semanticModel.GetDeclaredSymbol(declaration, context.CancellationToken) is not { ContainingType: { } type } method)
            {
                continue;
            }

            var document = context.Document;
            if (diagnostic.Properties.ContainsKey(Descriptors.AddPartialProperty))
            {
                context.RegisterCodeFix(
                    CodeAction.Create(
                        $"Make '{type.Name}' partial, so Keryx generates the method for requests with no response",
                        cancellationToken => AddPartialAsync(document.Project.Solution, type, cancellationToken),
                        AddPartialKey
                    ),
                    diagnostic
                );
            }

            context.RegisterCodeFix(
                CodeAction.Create(
                    $"Write '{method.Name}' for requests with no response",
                    cancellationToken => WriteMethodAsync(document, declaration, cancellationToken),
                    WriteMethodKey
                ),
                diagnostic
            );
        }
    }

    /// <summary>Adds <c>partial</c> to every declaration of the class and of the types that contain it.</summary>
    private static async Task<Solution> AddPartialAsync(Solution solution, INamedTypeSymbol type, CancellationToken cancellationToken)
    {
        var references = new List<SyntaxReference>();
        for (var current = type; current is not null; current = current.ContainingType)
        {
            foreach (var reference in current.DeclaringSyntaxReferences)
            {
                references.Add(reference);
            }
        }

        foreach (var group in references.GroupBy(static r => r.SyntaxTree))
        {
            if (solution.GetDocument(group.Key) is not { } document
             || await document.GetSyntaxRootAsync(cancellationToken).ConfigureAwait(false) is not { } root)
            {
                continue;
            }

            var declarations = new List<TypeDeclarationSyntax>();
            foreach (var reference in group)
            {
                if (await reference.GetSyntaxAsync(cancellationToken).ConfigureAwait(false) is TypeDeclarationSyntax declaration
                 && !declaration.Modifiers.Any(SyntaxKind.PartialKeyword))
                {
                    declarations.Add(declaration);
                }
            }

            solution = solution.WithDocumentSyntaxRoot(
                document.Id,
                // A class and the type that contains it are both replaced: the rewritten node carries the inner replacement.
                root.ReplaceNodes(declarations, static (_, rewritten) => SyntaxEditing.WithNewModifiers(rewritten, SyntaxEditing.AddPartial(rewritten.Modifiers)))
            );
        }

        return solution;
    }

    /// <summary>
    ///     Writes the method for requests with no response right after the method it is rewritten from, with that method's indentation. What
    ///     Keryx could not rewrite stays as it is in the original and does not compile, which is where the user finishes it.
    /// </summary>
    private static async Task<Document> WriteMethodAsync(Document document, MethodDeclarationSyntax declaration, CancellationToken cancellationToken)
    {
        if (await document.GetSemanticModelAsync(cancellationToken).ConfigureAwait(false) is not { } semanticModel
         || semanticModel.GetDeclaredSymbol(declaration, cancellationToken) is not { ContainingType: { } type } method
         || KeryxSymbols.Create(semanticModel.Compilation) is not { } symbols
         || BehaviorShapes.Analyze(type, symbols, new IssueCollector()) is not { } shape
         || shape.Methods.FirstOrDefault(m => !m.NoResponse && SymbolEqualityComparer.Default.Equals(m.Method, method)) is not { } source
         || BehaviorCopies.Plan(source, symbols, cancellationToken) is not { } plan)
        {
            return document;
        }

        var text = await document.GetTextAsync(cancellationToken).ConfigureAwait(false);
        var line = text.Lines.GetLineFromPosition(declaration.SpanStart);
        var lead = text.ToString(TextSpan.FromBounds(line.Start, declaration.SpanStart));
        var indentation = string.IsNullOrWhiteSpace(lead) ? lead : "";
        var newLine = line.EndIncludingLineBreak > line.End ? text.ToString(TextSpan.FromBounds(line.End, line.EndIncludingLineBreak)) : "\n";
        var copy = newLine + newLine + indentation + plan.MethodText(cancellationToken);
        return document.WithText(text.WithChanges(new TextChange(new(declaration.Span.End, 0), copy)));
    }
}
