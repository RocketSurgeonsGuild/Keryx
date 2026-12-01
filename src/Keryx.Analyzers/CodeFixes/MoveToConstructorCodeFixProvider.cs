using System.Collections.Immutable;
using System.Composition;
using Keryx.Analyzers.Diagnostics;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeActions;
using Microsoft.CodeAnalysis.CodeFixes;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Editing;
using Microsoft.CodeAnalysis.FindSymbols;
using Microsoft.CodeAnalysis.Formatting;
using static Microsoft.CodeAnalysis.CSharp.SyntaxFactory;

namespace Keryx.Analyzers.CodeFixes;

/// <summary>
///     KRX026: <i>Move to the constructor</i> (owner decision 72; ADR 0001, Diagnostics and code fixes). Removes the injected parameter from
///     the instance handler method and adds it, with its attributes (<c>[FromKeyedServices]</c>) and default value, to the class's
///     constructor: the class's primary constructor, created when a non-record class declares no constructor; otherwise the ordinary
///     constructor the class declares (the one a host calls), or a new public one for a <c>record class</c> without a constructor, where a
///     primary constructor would make it a positional record (KRX007), with a <c>private readonly</c> field of the parameter's name that the
///     constructor assigns. Uses of the parameter in the handler then read the primary-constructor parameter or the field, under the same
///     name. Not offered when the name is already a constructor parameter or a member of the class (or an accessible member of a base
///     class), nor for a positional record class (KRX007), nor when code that calls the target constructor would miss the new argument
///     (another constructor's <c>this(...)</c>, a derived class) or its body already declares the name.
/// </summary>
[ExportCodeFixProvider(LanguageNames.CSharp, Name = nameof(MoveToConstructorCodeFixProvider))]
[Shared]
public sealed class MoveToConstructorCodeFixProvider : CodeFixProvider
{
    private const string EquivalenceKey = "Keryx.MoveToConstructor";

    /// <inheritdoc />
    public override ImmutableArray<string> FixableDiagnosticIds { get; } = [Descriptors.InstanceHandlerInjects.Id];

    /// <inheritdoc />
    /// <remarks>
    ///     No fix-all: two parameters moved at once would edit the same constructor and the same handler parameter list, which a batch of
    ///     independent fixes cannot merge.
    /// </remarks>
    public override FixAllProvider? GetFixAllProvider() => null;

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
            if (root.FindNode(diagnostic.Location.SourceSpan).FirstAncestorOrSelf<ParameterSyntax>() is not { Parent.Parent: MethodDeclarationSyntax method } parameter
             || method.Parent is not ( ClassDeclarationSyntax or RecordDeclarationSyntax )
             || semanticModel.GetDeclaredSymbol(method, context.CancellationToken) is not { ContainingType: { } type }
             || Plan(type, parameter.Identifier.ValueText, semanticModel.Compilation, context.CancellationToken) is not { } plan)
            {
                continue;
            }

            // A derived class calls the constructor (explicitly, or implicitly for a parameterless one) without the new parameter.
            if (!type.IsSealed && await HasDerivedClassesAsync(type, context.Document.Project.Solution, context.CancellationToken).ConfigureAwait(false))
            {
                continue;
            }

            var solution = context.Document.Project.Solution;
            var documentId = context.Document.Id;
            context.RegisterCodeFix(
                CodeAction.Create(
                    $"Move '{parameter.Identifier.ValueText}' to the constructor",
                    cancellationToken => MoveAsync(solution, documentId, method, parameter, plan, cancellationToken),
                    EquivalenceKey
                ),
                diagnostic
            );
        }
    }

    /// <summary>Whether a class in the solution derives directly from <paramref name="type" />.</summary>
    private static async Task<bool> HasDerivedClassesAsync(INamedTypeSymbol type, Solution solution, CancellationToken cancellationToken)
    {
        var projects = (System.Collections.Immutable.IImmutableSet<Project>?)null;
        foreach (var _ in await SymbolFinder.FindDerivedClassesAsync(type, solution, false, projects, cancellationToken).ConfigureAwait(false))
        {
            return true;
        }

        return false;
    }

    /// <summary>Where the parameter goes: the primary constructor (<see cref="Target" /> a type declaration) or an ordinary one.</summary>
    /// <param name="Target">
    ///     The primary constructor's type declaration, or the ordinary constructor, to add the parameter to; <see langword="null" /> when a
    ///     new one is created.
    /// </param>
    /// <param name="CreatePrimary">Whether to create a primary constructor on the method's class declaration (a non-record class without one).</param>
    private sealed record MovePlan(SyntaxReference? Target, bool CreatePrimary);

    /// <summary>
    ///     Where a parameter named <paramref name="name" /> goes in <paramref name="type" />, or <see langword="null" /> when the fix is not
    ///     offered: the name is taken (a constructor parameter, a member, or an accessible member of a base class), the class is a positional
    ///     record, another constructor of the class calls the target with <c>this(...)</c> (every other constructor does for a primary
    ///     one), or the target constructor declares a local, a lambda or local-function parameter or a local function of that name. Derived
    ///     classes that call the target are checked by the caller.
    /// </summary>
    private static MovePlan? Plan(INamedTypeSymbol type, string name, Compilation compilation, CancellationToken cancellationToken)
    {
        var constructors = type.InstanceConstructors.Where(static c => !c.IsImplicitlyDeclared).ToArray();
        if (constructors.Any(c => c.Parameters.Any(p => p.Name == name)) || !type.GetMembers(name).IsEmpty || Inherits(type, name))
        {
            return null;
        }

        if (constructors.FirstOrDefault(static c => c.DeclaringSyntaxReferences.Any(static r => r.GetSyntax() is TypeDeclarationSyntax)) is { } primary)
        {
            // A positional record's parameters are public properties (KRX007); adding one would make another. Every other constructor
            // of a class with a primary constructor calls it through this(...), which would miss the new argument.
            return type.IsRecord || constructors.Length > 1
                ? null
                : new(primary.DeclaringSyntaxReferences.First(static r => r.GetSyntax() is TypeDeclarationSyntax), false);
        }

        if (constructors.Length == 0)
        {
            return new(null, !type.IsRecord);
        }

        // The constructor a host calls: the first non-private one, else the first one (KRX007 reports the class either way).
        var target = constructors.Where(static c => c.DeclaredAccessibility != Accessibility.Private).Concat(constructors).First();
        if (target.DeclaringSyntaxReferences.FirstOrDefault() is not { } reference
         || reference.GetSyntax(cancellationToken) is not ConstructorDeclarationSyntax declaration
         || Declares(declaration, name)
         || constructors.Any(c => !SymbolEqualityComparer.Default.Equals(c, target) && CallsThis(c, target, compilation, cancellationToken)))
        {
            return null;
        }

        return new(reference, false);

        // Whether a constructor's this(...) initializer binds to the target.
        static bool CallsThis(IMethodSymbol constructor, IMethodSymbol target, Compilation compilation, CancellationToken cancellationToken)
        {
            foreach (var syntax in constructor.DeclaringSyntaxReferences)
            {
                if (syntax.GetSyntax(cancellationToken) is ConstructorDeclarationSyntax { Initializer: { } initializer } && initializer.IsKind(SyntaxKind.ThisConstructorInitializer)
                 && SymbolEqualityComparer.Default.Equals(compilation.GetSemanticModel(initializer.SyntaxTree).GetSymbolInfo(initializer, cancellationToken).Symbol, target))
                {
                    return true;
                }
            }

            return false;
        }

        // Whether the constructor (its body, expression body or initializer) declares something named like the moved parameter: the new
        // parameter would conflict with it (CS0136).
        static bool Declares(ConstructorDeclarationSyntax constructor, string name) =>
            constructor.DescendantTokens()
                       .Any(token => token.IsKind(SyntaxKind.IdentifierToken)
                         && token.ValueText == name
                         && token.Parent is VariableDeclaratorSyntax
                                         or SingleVariableDesignationSyntax
                                         or LocalFunctionStatementSyntax
                                         or ForEachStatementSyntax
                                         or CatchDeclarationSyntax
                                         or TypeParameterSyntax
                                         or QueryClauseSyntax
                                         or QueryContinuationSyntax
                                         or JoinIntoClauseSyntax
                                         or ParameterSyntax
                         && !constructor.ParameterList.Span.Contains(token.Span));

        static bool Inherits(INamedTypeSymbol type, string name)
        {
            for (var current = type.BaseType; current is { SpecialType: not SpecialType.System_Object }; current = current.BaseType)
            {
                if (current.GetMembers(name).Any(static m => m.DeclaredAccessibility != Accessibility.Private))
                {
                    return true;
                }
            }

            return false;
        }
    }

    private static async Task<Solution> MoveAsync(
        Solution solution,
        DocumentId documentId,
        MethodDeclarationSyntax method,
        ParameterSyntax parameter,
        MovePlan plan,
        CancellationToken cancellationToken
    )
    {
        var editor = new SolutionEditor(solution);
        var methodEditor = await editor.GetDocumentEditorAsync(documentId, cancellationToken).ConfigureAwait(false);
        var moved = parameter.WithoutTrivia();
        var classDeclaration = (TypeDeclarationSyntax)method.Parent!;

        // The handler method loses the parameter; its uses now read the constructor parameter or the field of the same name.
        methodEditor.ReplaceNode(
            method.ParameterList,
            (node, _) => ( (ParameterListSyntax)node ).WithParameters(( (ParameterListSyntax)node ).Parameters.Remove(( (ParameterListSyntax)node ).Parameters[method.ParameterList.Parameters.IndexOf(parameter)])).WithAdditionalAnnotations(Formatter.Annotation)
        );

        if (plan.CreatePrimary)
        {
            methodEditor.ReplaceNode(classDeclaration, (node, _) => WithPrimaryConstructor((TypeDeclarationSyntax)node, moved));
        }
        else if (plan.Target is null)
        {
            // A record class without a constructor: a new public constructor and the field it assigns.
            var constructor = ConstructorDeclaration(classDeclaration.Identifier.WithoutTrivia())
                             .WithModifiers(TokenList(Token(SyntaxKind.PublicKeyword)))
                             .WithParameterList(ParameterList(SingletonSeparatedList(moved)))
                             .WithBody(Block(Assignment(moved.Identifier)))
                             .WithAdditionalAnnotations(Formatter.Annotation);
            methodEditor.ReplaceNode(
                classDeclaration,
                (node, _) =>
                {
                    var declaration = (TypeDeclarationSyntax)node;
                    return declaration.WithMembers(declaration.Members.InsertRange(0, [Field(moved), constructor]));
                }
            );
        }
        else
        {
            var target = await plan.Target.GetSyntaxAsync(cancellationToken).ConfigureAwait(false);
            var targetDocument = solution.GetDocument(target.SyntaxTree);
            if (targetDocument is null)
            {
                return solution;
            }

            var targetEditor = await editor.GetDocumentEditorAsync(targetDocument.Id, cancellationToken).ConfigureAwait(false);
            if (target is TypeDeclarationSyntax { ParameterList: not null } primary)
            {
                targetEditor.ReplaceNode(
                    primary.ParameterList,
                    (node, _) => WithParameter((ParameterListSyntax)node, moved).WithAdditionalAnnotations(Formatter.Annotation)
                );
            }
            else if (target is ConstructorDeclarationSyntax constructor && constructor.Parent is TypeDeclarationSyntax owner)
            {
                targetEditor.ReplaceNode(constructor, (node, _) => WithAssignment((ConstructorDeclarationSyntax)node, moved));
                targetEditor.ReplaceNode(
                    owner,
                    (node, _) =>
                    {
                        var declaration = (TypeDeclarationSyntax)node;
                        return declaration.WithMembers(declaration.Members.Insert(0, Field(moved)));
                    }
                );
            }
        }

        return editor.GetChangedSolution();
    }

    /// <summary>A primary constructor with the one parameter, written after the class name (the name's trailing trivia moves after it).</summary>
    private static TypeDeclarationSyntax WithPrimaryConstructor(TypeDeclarationSyntax declaration, ParameterSyntax parameter)
    {
        var identifier = declaration.Identifier;
        var list = ParameterList(SingletonSeparatedList(parameter)).WithAdditionalAnnotations(Formatter.Annotation);
        if (declaration.TypeParameterList is { } typeParameters)
        {
            return declaration.WithTypeParameterList(typeParameters.WithoutTrailingTrivia())
                              .WithParameterList(list.WithTrailingTrivia(typeParameters.GetTrailingTrivia()));
        }

        return declaration.WithIdentifier(identifier.WithoutTrivia().WithLeadingTrivia(identifier.LeadingTrivia))
                          .WithParameterList(list.WithTrailingTrivia(identifier.TrailingTrivia));
    }

    /// <summary>
    ///     The parameter list with <paramref name="parameter" /> added: last, or, for a required parameter, before the first optional one (an
    ///     optional parameter must come after every required one, CS1737).
    /// </summary>
    private static ParameterListSyntax WithParameter(ParameterListSyntax list, ParameterSyntax parameter)
    {
        var index = list.Parameters.Count;
        if (parameter.Default is null)
        {
            for (var i = 0; i < list.Parameters.Count; i++)
            {
                if (list.Parameters[i].Default is not null)
                {
                    index = i;
                    break;
                }
            }
        }

        return list.WithParameters(list.Parameters.Insert(index, parameter));
    }

    /// <summary>
    ///     The ordinary constructor with the parameter added and the field assigned (a block body; an expression body becomes one, a throw
    ///     expression a throw statement). The assignment goes last, or first when the body has a <c>return</c> or <c>throw</c> statement,
    ///     so that it runs (and is not unreachable code).
    /// </summary>
    private static ConstructorDeclarationSyntax WithAssignment(ConstructorDeclarationSyntax constructor, ParameterSyntax parameter)
    {
        var body = constructor.Body
         ?? constructor.ExpressionBody switch
         {
             { Expression: ThrowExpressionSyntax @throw } => Block(ThrowStatement(@throw.Expression)),
             { } expression => Block(ExpressionStatement(expression.Expression)),
             null => Block(),
         };
        var assignment = Assignment(parameter.Identifier);
        var exits = body.DescendantNodes(static node => node is not ( AnonymousFunctionExpressionSyntax or LocalFunctionStatementSyntax ))
                        .Any(static node => node is ReturnStatementSyntax or ThrowStatementSyntax);
        return constructor.WithParameterList(WithParameter(constructor.ParameterList, parameter))
                          .WithExpressionBody(null)
                          .WithSemicolonToken(default)
                          .WithBody(exits ? body.WithStatements(body.Statements.Insert(0, assignment)) : body.AddStatements(assignment))
                          .WithAdditionalAnnotations(Formatter.Annotation);
    }

    /// <summary><c>this.name = name;</c></summary>
    private static StatementSyntax Assignment(SyntaxToken name) =>
        ExpressionStatement(
            AssignmentExpression(
                SyntaxKind.SimpleAssignmentExpression,
                MemberAccessExpression(SyntaxKind.SimpleMemberAccessExpression, ThisExpression(), IdentifierName(name.WithoutTrivia())),
                IdentifierName(name.WithoutTrivia())
            )
        );

    /// <summary><c>private readonly T name;</c>, the field the constructor assigns and the handler reads.</summary>
    private static FieldDeclarationSyntax Field(ParameterSyntax parameter) =>
        FieldDeclaration(VariableDeclaration(parameter.Type!.WithoutTrivia(), SingletonSeparatedList(VariableDeclarator(parameter.Identifier.WithoutTrivia()))))
           .WithModifiers(TokenList(Token(SyntaxKind.PrivateKeyword), Token(SyntaxKind.ReadOnlyKeyword)))
           .WithAdditionalAnnotations(Formatter.Annotation);
}
