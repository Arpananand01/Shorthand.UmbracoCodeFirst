using System.Collections.Immutable;
using System.Composition;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeActions;
using Microsoft.CodeAnalysis.CodeFixes;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Shorthand.UmbracoCodeFirst.Analyzers;

/// <summary>
/// Fixes the generator diagnostic UCF118 by making a model and its containing types partial and not file-local, so
/// the generator can add <c>PropertyAliases</c>.
/// </summary>
[ExportCodeFixProvider(LanguageNames.CSharp, Name = nameof(PropertyAliasesContainerNotPartialCodeFixProvider)), Shared]
public sealed class PropertyAliasesContainerNotPartialCodeFixProvider : CodeFixProvider {
    public override ImmutableArray<string> FixableDiagnosticIds =>
        [CodeFirstDiagnosticIds.PropertyAliasesContainerNotPartial];

    public override FixAllProvider? GetFixAllProvider() => WellKnownFixAllProviders.BatchFixer;

    public override async Task RegisterCodeFixesAsync(CodeFixContext context) {
        var root = await context.Document.GetSyntaxRootAsync(context.CancellationToken).ConfigureAwait(false);
        if(root is null) {
            return;
        }

        foreach(var diagnostic in context.Diagnostics) {
            var declaration = root.FindNode(diagnostic.Location.SourceSpan).FirstAncestorOrSelf<TypeDeclarationSyntax>();
            if(declaration is null) {
                continue;
            }

            var declarations = declaration.AncestorsAndSelf().OfType<TypeDeclarationSyntax>().ToArray();
            if(declarations.All(static type => IsPartial(type) && !IsFileLocal(type))) {
                continue;
            }

            context.RegisterCodeFix(
                CodeAction.Create(
                    "Make the type and its containing types partial",
                    _ => Task.FromResult(context.Document.WithSyntaxRoot(
                        root.ReplaceNodes(declarations, static (_, rewritten) => MakePartial(rewritten)))),
                    nameof(PropertyAliasesContainerNotPartialCodeFixProvider)),
                diagnostic);
        }
    }

    private static bool IsPartial(TypeDeclarationSyntax type) => type.Modifiers.Any(SyntaxKind.PartialKeyword);

    private static bool IsFileLocal(TypeDeclarationSyntax type) => type.Modifiers.Any(SyntaxKind.FileKeyword);

    private static TypeDeclarationSyntax MakePartial(TypeDeclarationSyntax type) {
        var modifiers = type.Modifiers;
        var fileModifier = modifiers.FirstOrDefault(static modifier => modifier.IsKind(SyntaxKind.FileKeyword));
        if(fileModifier != default) {
            // Keep the indentation that was in front of the removed modifier.
            var index = modifiers.IndexOf(fileModifier);
            modifiers = modifiers.RemoveAt(index);
            if(index < modifiers.Count) {
                modifiers = modifiers.Replace(modifiers[index], modifiers[index].WithLeadingTrivia(fileModifier.LeadingTrivia));
            } else if(modifiers.Count == 0) {
                type = type.WithKeyword(type.Keyword.WithLeadingTrivia(fileModifier.LeadingTrivia));
            }
        }

        if(!modifiers.Any(SyntaxKind.PartialKeyword)) {
            if(modifiers.Count == 0) {
                // The keyword carries the declaration's indentation; move it to the new first modifier.
                modifiers = modifiers.Add(SyntaxFactory.Token(type.Keyword.LeadingTrivia, SyntaxKind.PartialKeyword, SyntaxFactory.TriviaList(SyntaxFactory.Space)));
                type = type.WithKeyword(type.Keyword.WithLeadingTrivia());
            } else {
                modifiers = modifiers.Add(SyntaxFactory.Token(SyntaxKind.PartialKeyword).WithTrailingTrivia(SyntaxFactory.Space));
            }
        }

        return type.WithModifiers(modifiers);
    }
}
