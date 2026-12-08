using System.Collections.Immutable;
using System.Composition;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeActions;
using Microsoft.CodeAnalysis.CodeFixes;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Shorthand.UmbracoCodeFirst.Analyzers;

/// <summary>
/// Fixes the generator diagnostic UCF117 by replacing a generated <c>PropertyAliases</c> constant in a UCF attribute
/// with the alias it stands for.
/// </summary>
[ExportCodeFixProvider(LanguageNames.CSharp, Name = nameof(GeneratedAliasInAttributeCodeFixProvider)), Shared]
public sealed class GeneratedAliasInAttributeCodeFixProvider : CodeFixProvider {
    // Written by the generator: the alias the generated constant has.
    private const string _aliasProperty = "Alias";

    public override ImmutableArray<string> FixableDiagnosticIds =>
        [CodeFirstDiagnosticIds.GeneratedAliasInAttribute];

    public override FixAllProvider? GetFixAllProvider() => WellKnownFixAllProviders.BatchFixer;

    public override async Task RegisterCodeFixesAsync(CodeFixContext context) {
        var root = await context.Document.GetSyntaxRootAsync(context.CancellationToken).ConfigureAwait(false);
        if(root is null) {
            return;
        }

        foreach(var diagnostic in context.Diagnostics) {
            if(!diagnostic.Properties.TryGetValue(_aliasProperty, out var alias)
                || alias is null
                || root.FindNode(diagnostic.Location.SourceSpan, getInnermostNodeForTie: true)
                    .FirstAncestorOrSelf<MemberAccessExpressionSyntax>() is not { } access) {
                continue;
            }

            context.RegisterCodeFix(
                CodeAction.Create(
                    $"Use the alias \"{alias}\"",
                    _ => Task.FromResult(context.Document.WithSyntaxRoot(root.ReplaceNode(
                        access, CodeFixHelpers.StringLiteral(alias).WithTriviaFrom(access)))),
                    nameof(GeneratedAliasInAttributeCodeFixProvider)),
                diagnostic);
        }
    }
}
