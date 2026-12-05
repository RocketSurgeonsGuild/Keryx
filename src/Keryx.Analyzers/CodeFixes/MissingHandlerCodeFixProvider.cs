using System.Collections.Immutable;
using System.Composition;
using Keryx.Analyzers.Diagnostics;
using Keryx.Analyzers.Handlers;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeActions;
using Microsoft.CodeAnalysis.CodeFixes;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Editing;
using Microsoft.CodeAnalysis.Formatting;
using Microsoft.CodeAnalysis.Simplification;
using static Microsoft.CodeAnalysis.CSharp.SyntaxFactory;

namespace Keryx.Analyzers.CodeFixes;

/// <summary>
///     KRX001 (ADR 0001, Code fixes): <i>Add handler stub</i>, next to a nested request, or in a new <c>{RequestName}Handler</c> static
///     container (a <c>static partial</c> class, which may inject services through its handler, owner decisions 69 to 71) and file for a
///     top-level one; and <i>Add handler class</i>, an instance handler class (owner decisions 72 and 75): a <c>public sealed partial class
///     Handler</c> with an instance stub, nested next to a nested request, or, for a top-level request, nested in a new
///     <c>{RequestName}Handler</c> static container in a new file (the documented shape).
/// </summary>
[ExportCodeFixProvider(LanguageNames.CSharp, Name = nameof(MissingHandlerCodeFixProvider))]
[Shared]
public sealed class MissingHandlerCodeFixProvider : CodeFixProvider
{
    private const string AddStubKey = "Keryx.AddHandlerStub";
    private const string AddClassKey = "Keryx.AddHandlerClass";

    /// <summary>The name of the instance handler class the second action writes (ADR 0001, Example).</summary>
    private const string HandlerClassName = "Handler";

    private static readonly SymbolDisplayFormat QualifiedFormat = SymbolDisplayFormat.FullyQualifiedFormat.AddMiscellaneousOptions(
        SymbolDisplayMiscellaneousOptions.IncludeNullableReferenceTypeModifier
    );

    /// <inheritdoc />
    public override ImmutableArray<string> FixableDiagnosticIds { get; } = [Descriptors.MissingHandler.Id];

    /// <summary>
    ///     No fix-all: the action may add a document per request.
    /// </summary>
    public override FixAllProvider? GetFixAllProvider() => null;

    /// <inheritdoc />
    public override async Task RegisterCodeFixesAsync(CodeFixContext context)
    {
        var root = await context.Document.GetSyntaxRootAsync(context.CancellationToken).ConfigureAwait(false);
        var semanticModel = await context.Document.GetSemanticModelAsync(context.CancellationToken).ConfigureAwait(false);
        if (root is null || semanticModel is null || KeryxSymbols.Create(semanticModel.Compilation) is not { } symbols)
        {
            return;
        }

        foreach (var diagnostic in context.Diagnostics)
        {
            if (root.FindNode(diagnostic.Location.SourceSpan).FirstAncestorOrSelf<BaseTypeDeclarationSyntax>() is not { } declaration
             || semanticModel.GetDeclaredSymbol(declaration, context.CancellationToken) is not { } request)
            {
                continue;
            }

            if (Stub(request, symbols, instance: false) is { } stub)
            {
                context.RegisterCodeFix(
                    CodeAction.Create(
                        $"Add a handler for '{request.Name}'",
                        cancellationToken => request.ContainingType is null
                            ? AddHandlerClassAsync(context.Document, declaration, request, stub, cancellationToken)
                            : AddNestedStubAsync(context.Document, root, declaration, stub, cancellationToken),
                        AddStubKey
                    ),
                    diagnostic
                );
            }

            if (Stub(request, symbols, instance: true) is { } instanceStub)
            {
                var handlerClass = InstanceHandlerClass(request, instanceStub);
                context.RegisterCodeFix(
                    CodeAction.Create(
                        $"Add a handler class for '{request.Name}'",
                        cancellationToken => request.ContainingType is null
                            ? AddHandlerClassAsync(context.Document, declaration, request, handlerClass, cancellationToken)
                            : AddNestedStubAsync(context.Document, root, declaration, handlerClass, cancellationToken),
                        AddClassKey
                    ),
                    diagnostic
                );
            }
        }
    }

    /// <summary>
    ///     The stub: <c>private static ... Handle(Request request, CancellationToken ct)</c>, or, for an instance handler class,
    ///     <c>private ... Handle(Request request, CancellationToken cancellationToken)</c>.
    /// </summary>
    private static MethodDeclarationSyntax? Stub(INamedTypeSymbol request, KeryxSymbols symbols, bool instance)
    {
        var messageType = MessageType.Classify(request, symbols);
        string returnType;
        if (messageType.IsStream && messageType.ItemType is { } item && KeryxSymbols.Is(messageType.ResponseType, symbols.AsyncEnumerableOfT))
        {
            returnType = $"global::System.Collections.Generic.IAsyncEnumerable<{item.ToDisplayString(QualifiedFormat)}>";
        }
        else if (messageType.IsRequest || messageType.IsStream)
        {
            returnType = messageType.ResponseType is { } response
                ? $"global::System.Threading.Tasks.ValueTask<{response.ToDisplayString(QualifiedFormat)}>"
                : "global::System.Threading.Tasks.ValueTask";
        }
        else
        {
            return null;
        }

        var method = (MethodDeclarationSyntax)ParseMemberDeclaration(
            instance
                ? $"private {returnType} Handle({request.ToDisplayString(QualifiedFormat)} request, global::System.Threading.CancellationToken cancellationToken) => throw new global::System.NotImplementedException();"
                : $"private static {returnType} Handle({request.ToDisplayString(QualifiedFormat)} request, global::System.Threading.CancellationToken ct) => throw new global::System.NotImplementedException();"
        )!;
        return method.WithAdditionalAnnotations(Formatter.Annotation, Simplifier.Annotation, Simplifier.AddImportsAnnotation);
    }

    /// <summary>
    ///     <c>public sealed partial class Handler</c> holding the instance stub, with no constructor (the implicit parameterless one until its
    ///     author adds services); a numeric suffix when a nested request's containing type already has a member named <c>Handler</c>.
    /// </summary>
    private static ClassDeclarationSyntax InstanceHandlerClass(INamedTypeSymbol request, MethodDeclarationSyntax stub)
    {
        var name = HandlerClassName;
        if (request.ContainingType is { } container)
        {
            for (var suffix = 2; !container.GetMembers(name).IsEmpty || container.Name == name; suffix++)
            {
                name = HandlerClassName + suffix.ToString(System.Globalization.CultureInfo.InvariantCulture);
            }
        }

        return ClassDeclaration(name)
              .WithModifiers(TokenList(Token(SyntaxKind.PublicKeyword), Token(SyntaxKind.SealedKeyword), Token(SyntaxKind.PartialKeyword)))
              .WithMembers(List<MemberDeclarationSyntax>([stub]))
              .WithAdditionalAnnotations(Formatter.Annotation);
    }

    private static async Task<Solution> AddNestedStubAsync(
        Document document,
        SyntaxNode root,
        BaseTypeDeclarationSyntax request,
        MemberDeclarationSyntax stub,
        CancellationToken cancellationToken
    )
    {
        var updated = document.WithSyntaxRoot(root.InsertNodesAfter(request, [stub.WithLeadingTrivia(ElasticCarriageReturnLineFeed)]));
        return ( await AddImportsAsync(updated, cancellationToken).ConfigureAwait(false) ).Project.Solution;
    }

    /// <summary>
    ///     Adds <c>using</c> directives for the fully qualified names in the stub, so they simplify to plain type names.
    /// </summary>
    private static async Task<Document> AddImportsAsync(Document document, CancellationToken cancellationToken)
    {
        document = await ImportAdder.AddImportsAsync(document, Simplifier.AddImportsAnnotation, cancellationToken: cancellationToken).ConfigureAwait(false);
        document = await Simplifier.ReduceAsync(document, Simplifier.Annotation, cancellationToken: cancellationToken).ConfigureAwait(false);
        return await Formatter.FormatAsync(document, Formatter.Annotation, cancellationToken: cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    ///     A new file <c>{RequestName}Handler.cs</c> beside a top-level request, in its namespace, with a <c>public static partial class
    ///     {RequestName}Handler</c> (a numeric suffix when the name is taken) that holds <paramref name="stub" />: the static stub, or the
    ///     nested instance handler class.
    /// </summary>
    private static async Task<Solution> AddHandlerClassAsync(
        Document document,
        BaseTypeDeclarationSyntax requestDeclaration,
        INamedTypeSymbol request,
        MemberDeclarationSyntax stub,
        CancellationToken cancellationToken
    )
    {
        var compilation = await document.Project.GetCompilationAsync(cancellationToken).ConfigureAwait(false);
        var ns = request.ContainingNamespace is { IsGlobalNamespace: false } containing ? containing.ToDisplayString() : null;
        var name = UniqueName(request.Name + "Handler", ns, compilation, document.Project);

        var handlerClass = ClassDeclaration(name)
                          .WithModifiers(TokenList(Token(SyntaxKind.PublicKeyword), Token(SyntaxKind.StaticKeyword), Token(SyntaxKind.PartialKeyword)))
                          .WithMembers(List<MemberDeclarationSyntax>([stub]));

        MemberDeclarationSyntax member = handlerClass;
        if (ns is not null)
        {
            member = requestDeclaration.Ancestors().OfType<FileScopedNamespaceDeclarationSyntax>().Any()
                ? FileScopedNamespaceDeclaration(ParseName(ns)).AddMembers(handlerClass)
                : NamespaceDeclaration(ParseName(ns)).AddMembers(handlerClass);
        }

        var unit = CompilationUnit()
                  .AddMembers(member)
                  .NormalizeWhitespace(eol: "\n")
                  .WithAdditionalAnnotations(Formatter.Annotation, Simplifier.Annotation, Simplifier.AddImportsAnnotation);
        var added = document.Project.AddDocument(name + ".cs", unit, document.Folders);
        return ( await AddImportsAsync(added, cancellationToken).ConfigureAwait(false) ).Project.Solution;
    }

    private static string UniqueName(string baseName, string? ns, Compilation? compilation, Project project)
    {
        var documentNames = new HashSet<string>(project.Documents.Select(static d => d.Name), StringComparer.Ordinal);
        for (var suffix = 1; ; suffix++)
        {
            var name = suffix == 1 ? baseName : baseName + suffix.ToString(System.Globalization.CultureInfo.InvariantCulture);
            var metadataName = ns is null ? name : ns + "." + name;
            if (compilation?.GetTypeByMetadataName(metadataName) is null && !documentNames.Contains(name + ".cs"))
            {
                return name;
            }
        }
    }
}
