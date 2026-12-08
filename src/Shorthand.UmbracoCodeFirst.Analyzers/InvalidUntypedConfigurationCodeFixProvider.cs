using System.Collections.Immutable;
using System.Composition;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeActions;
using Microsoft.CodeAnalysis.CodeFixes;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Shorthand.UmbracoCodeFirst.Analyzers;

/// <summary>
/// Fixes the generator diagnostic UCF111, an untyped Data Type configuration with nothing to serialize, by adding an
/// empty <c>Json</c> constant to the configuration class.
/// </summary>
[ExportCodeFixProvider(LanguageNames.CSharp, Name = nameof(InvalidUntypedConfigurationCodeFixProvider)), Shared]
public sealed class InvalidUntypedConfigurationCodeFixProvider : CodeFixProvider {
    public override ImmutableArray<string> FixableDiagnosticIds =>
        [CodeFirstDiagnosticIds.InvalidUntypedConfiguration];

    public override FixAllProvider? GetFixAllProvider() => WellKnownFixAllProviders.BatchFixer;

    public override async Task RegisterCodeFixesAsync(CodeFixContext context) {
        var root = await context.Document.GetSyntaxRootAsync(context.CancellationToken).ConfigureAwait(false);
        var semanticModel = await context.Document.GetSemanticModelAsync(context.CancellationToken).ConfigureAwait(false);
        if(root is null || semanticModel is null) {
            return;
        }

        foreach(var diagnostic in context.Diagnostics) {
            var attribute = root.FindNode(diagnostic.Location.SourceSpan).FirstAncestorOrSelf<AttributeSyntax>();
            if(attribute is null
                || GetConfigurationTypeSyntax(attribute) is not { } typeOf
                || semanticModel.GetTypeInfo(typeOf.Type, context.CancellationToken).Type is not INamedTypeSymbol type
                || type.GetMembers("Json").Length != 0) {
                continue;
            }

            var declaration = type.DeclaringSyntaxReferences
                .Select(reference => reference.GetSyntax(context.CancellationToken))
                .OfType<ClassDeclarationSyntax>()
                .FirstOrDefault();
            var document = declaration is null ? null : context.Document.Project.Solution.GetDocument(declaration.SyntaxTree);
            if(declaration is null || document is null) {
                continue;
            }

            context.RegisterCodeFix(
                CodeAction.Create(
                    "Add an empty Json configuration constant",
                    cancellationToken => AddJsonConstantAsync(document, declaration, cancellationToken),
                    nameof(InvalidUntypedConfigurationCodeFixProvider)),
                diagnostic);
        }
    }

    // UCFDataType(name, editor, configurationType) or ConfigurationType = typeof(...).
    private static TypeOfExpressionSyntax? GetConfigurationTypeSyntax(AttributeSyntax attribute) {
        var arguments = attribute.ArgumentList?.Arguments;
        if(arguments is null) {
            return null;
        }

        var named = arguments.Value.FirstOrDefault(static argument =>
            argument.NameEquals?.Name.Identifier.ValueText == "ConfigurationType");
        if(named is not null) {
            return named.Expression as TypeOfExpressionSyntax;
        }

        var positional = arguments.Value.Where(static argument => argument.NameEquals is null).ToArray();
        return positional.Length >= 3 ? positional[2].Expression as TypeOfExpressionSyntax : null;
    }

    private static async Task<Solution> AddJsonConstantAsync(
            Document document,
            ClassDeclarationSyntax declaration,
            CancellationToken cancellationToken) {
        var root = await document.GetSyntaxRootAsync(cancellationToken).ConfigureAwait(false);
        if(root is null) {
            return document.Project.Solution;
        }

        var formatAnnotation = new SyntaxAnnotation();
        var constant = SyntaxFactory.ParseMemberDeclaration("public const string Json = \"{}\";")!
            .WithAdditionalAnnotations(formatAnnotation);
        var updated = declaration;
        if(declaration.OpenBraceToken.IsKind(SyntaxKind.None)) {
            // `public class Settings;` has no body yet: replace the semicolon with braces.
            updated = declaration
                .WithSemicolonToken(default)
                .WithOpenBraceToken(SyntaxFactory.Token(SyntaxKind.OpenBraceToken))
                .WithCloseBraceToken(SyntaxFactory.Token(SyntaxKind.CloseBraceToken)
                    .WithTrailingTrivia(declaration.SemicolonToken.TrailingTrivia));
        }

        updated = updated.AddMembers(constant);
        var formatted = await CodeFixHelpers.FormatAsync(
            document.WithSyntaxRoot(root.ReplaceNode(declaration, updated)), formatAnnotation, cancellationToken)
            .ConfigureAwait(false);
        return formatted.Project.Solution;
    }
}
