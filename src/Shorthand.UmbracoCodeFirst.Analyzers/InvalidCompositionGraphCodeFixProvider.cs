using System.Collections.Immutable;
using System.Composition;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeActions;
using Microsoft.CodeAnalysis.CodeFixes;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Shorthand.UmbracoCodeFirst.Analyzers;

[ExportCodeFixProvider(LanguageNames.CSharp, Name = nameof(InvalidCompositionGraphCodeFixProvider)), Shared]
public sealed class InvalidCompositionGraphCodeFixProvider : CodeFixProvider {
    public override ImmutableArray<string> FixableDiagnosticIds =>
        [CodeFirstDiagnosticIds.InvalidCompositionGraph];

    public override FixAllProvider? GetFixAllProvider() => WellKnownFixAllProviders.BatchFixer;

    public override async Task RegisterCodeFixesAsync(CodeFixContext context) {
        var root = await context.Document.GetSyntaxRootAsync(context.CancellationToken).ConfigureAwait(false);
        if(root is null) {
            return;
        }

        foreach(var diagnostic in context.Diagnostics) {
            // The diagnostic is reported on the UCFComposite attribute that closes the duplicate, self or cyclic edge.
            var attribute = root.FindNode(diagnostic.Location.SourceSpan).FirstAncestorOrSelf<AttributeSyntax>();
            if(attribute is null) {
                continue;
            }

            context.RegisterCodeFix(
                CodeAction.Create(
                    "Remove composition",
                    _ => Task.FromResult(context.Document.WithSyntaxRoot(
                        CodeFixHelpers.RemoveAttribute(root, attribute))),
                    nameof(InvalidCompositionGraphCodeFixProvider)),
                diagnostic);
        }
    }
}
