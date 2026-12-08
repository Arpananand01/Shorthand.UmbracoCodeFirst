using System.Collections.Immutable;
using System.Composition;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeActions;
using Microsoft.CodeAnalysis.CodeFixes;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Shorthand.UmbracoCodeFirst.Analyzers;

/// <summary>
/// Fixes the generator diagnostic UCF127, a property that varies in ways its type does not, by widening the type's
/// <c>Variations</c> or by removing the property's.
/// </summary>
[ExportCodeFixProvider(LanguageNames.CSharp, Name = nameof(PropertyVariesMoreThanTypeCodeFixProvider)), Shared]
public sealed class PropertyVariesMoreThanTypeCodeFixProvider : CodeFixProvider {
    internal const string WidenTypeKey = nameof(PropertyVariesMoreThanTypeCodeFixProvider) + ".WidenType";
    internal const string RemovePropertyVariationsKey = nameof(PropertyVariesMoreThanTypeCodeFixProvider) + ".RemoveProperty";

    // Written by the generator: the Variations value that covers both the type and the property.
    private const string _typeVariationsProperty = "TypeVariations";
    private const string _variations = "Variations";

    public override ImmutableArray<string> FixableDiagnosticIds =>
        [CodeFirstDiagnosticIds.PropertyVariesMoreThanType];

    public override FixAllProvider? GetFixAllProvider() => WellKnownFixAllProviders.BatchFixer;

    public override async Task RegisterCodeFixesAsync(CodeFixContext context) {
        var root = await context.Document.GetSyntaxRootAsync(context.CancellationToken).ConfigureAwait(false);
        if(root is null) {
            return;
        }

        foreach(var diagnostic in context.Diagnostics) {
            var propertyAttribute = root.FindNode(diagnostic.Location.SourceSpan).FirstAncestorOrSelf<AttributeSyntax>();
            if(propertyAttribute is null) {
                continue;
            }

            if(diagnostic.AdditionalLocations.Count > 0
                && diagnostic.Properties.TryGetValue(_typeVariationsProperty, out var typeVariations)
                && !string.IsNullOrEmpty(typeVariations)
                && diagnostic.AdditionalLocations[0].SourceTree is { } typeTree
                && context.Document.Project.Solution.GetDocument(typeTree) is { } typeDocument) {
                var typeLocation = diagnostic.AdditionalLocations[0];
                context.RegisterCodeFix(
                    CodeAction.Create(
                        $"Set Variations = \"{typeVariations}\" on the type",
                        cancellationToken => WidenTypeAsync(typeDocument, typeLocation, typeVariations!, cancellationToken),
                        WidenTypeKey),
                    diagnostic);
            }

            if(CodeFixHelpers.FindNamedArgument(propertyAttribute, _variations) is not null) {
                context.RegisterCodeFix(
                    CodeAction.Create(
                        "Remove Variations from the property",
                        _ => Task.FromResult(context.Document.WithSyntaxRoot(root.ReplaceNode(
                            propertyAttribute, CodeFixHelpers.RemoveNamedArgument(propertyAttribute, _variations)))),
                        RemovePropertyVariationsKey),
                    diagnostic);
            }
        }
    }

    private static async Task<Solution> WidenTypeAsync(
            Document document,
            Location typeAttributeLocation,
            string variations,
            CancellationToken cancellationToken) {
        var root = await document.GetSyntaxRootAsync(cancellationToken).ConfigureAwait(false);
        var attribute = root?.FindNode(typeAttributeLocation.SourceSpan).FirstAncestorOrSelf<AttributeSyntax>();
        if(root is null || attribute is null) {
            return document.Project.Solution;
        }

        var updated = CodeFixHelpers.SetNamedArgument(attribute, _variations, CodeFixHelpers.StringLiteral(variations));
        return document.WithSyntaxRoot(root.ReplaceNode(attribute, updated)).Project.Solution;
    }
}
