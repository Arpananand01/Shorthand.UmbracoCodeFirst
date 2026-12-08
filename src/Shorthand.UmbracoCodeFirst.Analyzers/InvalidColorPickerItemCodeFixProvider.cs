using System.Collections.Immutable;
using System.Composition;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeActions;
using Microsoft.CodeAnalysis.CodeFixes;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Shorthand.UmbracoCodeFirst.Analyzers;

/// <summary>
/// Fixes UCF132 for a duplicate color by removing the repeated item from its list. An invalid hex value has no fix,
/// because the intended color is unknown.
/// </summary>
[ExportCodeFixProvider(LanguageNames.CSharp, Name = nameof(InvalidColorPickerItemCodeFixProvider)), Shared]
public sealed class InvalidColorPickerItemCodeFixProvider : CodeFixProvider {
    internal const string RemoveDuplicateKey = nameof(InvalidColorPickerItemCodeFixProvider) + ".RemoveDuplicate";

    public override ImmutableArray<string> FixableDiagnosticIds =>
        [CodeFirstDiagnosticIds.InvalidColorPickerItem];

    public override FixAllProvider? GetFixAllProvider() => WellKnownFixAllProviders.BatchFixer;

    public override async Task RegisterCodeFixesAsync(CodeFixContext context) {
        var root = await context.Document.GetSyntaxRootAsync(context.CancellationToken).ConfigureAwait(false);
        if(root is null) {
            return;
        }

        foreach(var diagnostic in context.Diagnostics) {
            if(!diagnostic.Properties.TryGetValue(InvalidColorPickerItemAnalyzer.ReasonProperty, out var reason)
                || reason != InvalidColorPickerItemAnalyzer.DuplicateReason
                || GetListElement(root.FindNode(diagnostic.Location.SourceSpan, getInnermostNodeForTie: true)) is not { } element) {
                continue;
            }

            context.RegisterCodeFix(
                CodeAction.Create(
                    "Remove the duplicate color",
                    _ => Task.FromResult(context.Document.WithSyntaxRoot(root.RemoveNode(element, GetRemoveOptions(element))!)),
                    RemoveDuplicateKey),
                diagnostic);
        }
    }

    // A last element without a trailing comma owns the whitespace before the closing brace or bracket; keep it.
    private static SyntaxRemoveOptions GetRemoveOptions(SyntaxNode element) =>
        element.GetLastToken().GetNextToken().IsKind(SyntaxKind.CloseBraceToken)
            || element.GetLastToken().GetNextToken().IsKind(SyntaxKind.CloseBracketToken)
            ? SyntaxRemoveOptions.KeepTrailingTrivia
            : SyntaxRemoveOptions.KeepNoTrivia;

    // The node to remove: the collection expression element, or the item itself inside an array or list initializer.
    private static SyntaxNode? GetListElement(SyntaxNode node) {
        var creation = node.FirstAncestorOrSelf<BaseObjectCreationExpressionSyntax>();
        return creation?.Parent switch {
            ExpressionElementSyntax element => element,
            InitializerExpressionSyntax => creation,
            _ => null,
        };
    }
}
