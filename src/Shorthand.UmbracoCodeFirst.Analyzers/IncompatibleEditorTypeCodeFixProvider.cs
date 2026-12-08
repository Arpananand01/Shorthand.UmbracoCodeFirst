using System.Collections.Immutable;
using System.Composition;
using System.Text.RegularExpressions;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeActions;
using Microsoft.CodeAnalysis.CodeFixes;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Simplification;

namespace Shorthand.UmbracoCodeFirst.Analyzers;

/// <summary>Changes a property's CLR type to the type its Data Type's editor returns.</summary>
[ExportCodeFixProvider(LanguageNames.CSharp, Name = nameof(IncompatibleEditorTypeCodeFixProvider)), Shared]
public sealed class IncompatibleEditorTypeCodeFixProvider : CodeFixProvider {
    // Catalog types are written without global::; qualify their namespaces so they bind wherever the property is.
    private static readonly Regex _namespaceStart = new(@"(?<![\w.:])(System|Umbraco)\.", RegexOptions.CultureInvariant);

    public override ImmutableArray<string> FixableDiagnosticIds =>
        [CodeFirstDiagnosticIds.IncompatibleEditorType];

    public override FixAllProvider? GetFixAllProvider() => WellKnownFixAllProviders.BatchFixer;

    public override async Task RegisterCodeFixesAsync(CodeFixContext context) {
        var root = await context.Document.GetSyntaxRootAsync(context.CancellationToken).ConfigureAwait(false);
        var semanticModel = await context.Document.GetSemanticModelAsync(context.CancellationToken).ConfigureAwait(false);
        if(root is null || semanticModel is null) {
            return;
        }

        foreach(var diagnostic in context.Diagnostics) {
            if(!diagnostic.Properties.TryGetValue(IncompatibleEditorTypeAnalyzer.ExpectedTypeProperty, out var expectedType)
                || string.IsNullOrEmpty(expectedType)
                || root.FindNode(diagnostic.Location.SourceSpan).FirstAncestorOrSelf<PropertyDeclarationSyntax>()
                    is not { } property) {
                continue;
            }

            var newType = CreateType(expectedType!, property.Type);

            // Only offer the fix when the editor's type exists in this compilation.
            var bound = semanticModel.GetSpeculativeTypeInfo(
                property.Type.SpanStart, newType, SpeculativeBindingOption.BindAsTypeOrNamespace).Type;
            if(bound is null || ContainsError(bound)) {
                continue;
            }

            var displayName = bound.ToMinimalDisplayString(semanticModel, property.Type.SpanStart);
            context.RegisterCodeFix(
                CodeAction.Create(
                    $"Change type to '{displayName}'",
                    cancellationToken => CodeFixHelpers.AddImportsAsync(
                        context.Document.WithSyntaxRoot(root.ReplaceNode(
                            property.Type,
                            newType.WithTriviaFrom(property.Type)
                                .WithAdditionalAnnotations(Simplifier.Annotation, Simplifier.AddImportsAnnotation))),
                        cancellationToken),
                    nameof(IncompatibleEditorTypeCodeFixProvider)),
                diagnostic);
        }
    }

    // A generic type such as IEnumerable<Missing> binds, so check its type arguments as well.
    private static bool ContainsError(ITypeSymbol type) =>
        type.TypeKind == TypeKind.Error
        || type is IArrayTypeSymbol array && ContainsError(array.ElementType)
        || type is INamedTypeSymbol named && named.TypeArguments.Any(ContainsError);

    /// <summary>Parses the editor's type, keeping the original property's nullability annotation.</summary>
    private static TypeSyntax CreateType(string expectedType, TypeSyntax originalType) {
        var type = SyntaxFactory.ParseTypeName(_namespaceStart.Replace(expectedType, "global::$1."));
        return originalType is NullableTypeSyntax && type is not NullableTypeSyntax
            ? SyntaxFactory.NullableType(type)
            : type;
    }
}
