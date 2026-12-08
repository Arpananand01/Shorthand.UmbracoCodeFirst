using System.Collections.Immutable;
using System.Composition;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeActions;
using Microsoft.CodeAnalysis.CodeFixes;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Shorthand.UmbracoCodeFirst.Analyzers;

/// <summary>Replaces an unknown editor alias literal with one of the closest aliases in the editor catalog.</summary>
[ExportCodeFixProvider(LanguageNames.CSharp, Name = nameof(EditorAliasCodeFixProvider)), Shared]
public sealed class EditorAliasCodeFixProvider : CodeFixProvider {
    public override ImmutableArray<string> FixableDiagnosticIds =>
        [CodeFirstDiagnosticIds.UnknownEditorAlias];

    // Each suggestion is specific to its own Data Type, so Fix All would not mean anything.
    public override FixAllProvider? GetFixAllProvider() => null;

    public override Task RegisterCodeFixesAsync(CodeFixContext context) {
        foreach(var diagnostic in context.Diagnostics) {
            if(diagnostic.AdditionalLocations.Count == 0
                || !diagnostic.Properties.TryGetValue(EditorAliasAnalyzer.SuggestionsProperty, out var suggestions)
                || string.IsNullOrEmpty(suggestions)) {
                continue;
            }

            var literalLocation = diagnostic.AdditionalLocations[0];
            var document = literalLocation.SourceTree is null
                ? null
                : context.Document.Project.Solution.GetDocument(literalLocation.SourceTree);
            if(document is null) {
                continue;
            }

            foreach(var suggestion in suggestions!.Split([EditorAliasAnalyzer.SuggestionSeparator], StringSplitOptions.RemoveEmptyEntries)) {
                context.RegisterCodeFix(
                    CodeAction.Create(
                        $"Change editor alias to '{suggestion}'",
                        cancellationToken => ReplaceAliasAsync(document, literalLocation, suggestion, cancellationToken),
                        $"{nameof(EditorAliasCodeFixProvider)}.{suggestion}"),
                    diagnostic);
            }
        }

        return Task.CompletedTask;
    }

    private static async Task<Solution> ReplaceAliasAsync(
            Document document,
            Location literalLocation,
            string alias,
            CancellationToken cancellationToken) {
        var root = await document.GetSyntaxRootAsync(cancellationToken).ConfigureAwait(false);
        if(root?.FindNode(literalLocation.SourceSpan, getInnermostNodeForTie: true) is not LiteralExpressionSyntax literal) {
            return document.Project.Solution;
        }

        var replacement = SyntaxFactory.LiteralExpression(SyntaxKind.StringLiteralExpression, SyntaxFactory.Literal(alias))
            .WithTriviaFrom(literal);
        return document.WithSyntaxRoot(root.ReplaceNode(literal, replacement)).Project.Solution;
    }
}
