using System.Collections.Immutable;
using System.Composition;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeActions;
using Microsoft.CodeAnalysis.CodeFixes;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Simplification;

namespace Shorthand.UmbracoCodeFirst.Analyzers;

/// <summary>
/// Makes a collection configuration class inherit from <c>CodeFirstCollectionConfiguration</c>. Handles the analyzer
/// diagnostic UCF115 and the generator diagnostic UCF114 when the base class is what is missing.
/// </summary>
[ExportCodeFixProvider(LanguageNames.CSharp, Name = nameof(InvalidCollectionConfigurationTypeCodeFixProvider)), Shared]
public sealed class InvalidCollectionConfigurationTypeCodeFixProvider : CodeFixProvider {
    private const string _configurationBaseMetadataName = "Shorthand.UmbracoCodeFirst.Metadata.CodeFirstCollectionConfiguration";

    public override ImmutableArray<string> FixableDiagnosticIds =>
        [CodeFirstDiagnosticIds.InvalidCollectionConfigurationType, CodeFirstDiagnosticIds.InvalidCollection];

    public override FixAllProvider? GetFixAllProvider() => WellKnownFixAllProviders.BatchFixer;

    public override async Task RegisterCodeFixesAsync(CodeFixContext context) {
        var root = await context.Document.GetSyntaxRootAsync(context.CancellationToken).ConfigureAwait(false);
        var semanticModel = await context.Document.GetSemanticModelAsync(context.CancellationToken).ConfigureAwait(false);
        var configurationBase = semanticModel?.Compilation.GetTypeByMetadataName(_configurationBaseMetadataName);
        if(root is null || semanticModel is null || configurationBase is null) {
            return;
        }

        foreach(var diagnostic in context.Diagnostics) {
            var attribute = root.FindNode(diagnostic.Location.SourceSpan).FirstAncestorOrSelf<AttributeSyntax>();
            if(attribute?.ArgumentList?.Arguments.FirstOrDefault()?.Expression is not TypeOfExpressionSyntax typeOf
                || semanticModel.GetTypeInfo(typeOf.Type, context.CancellationToken).Type is not INamedTypeSymbol type
                || !CanAddBase(type, configurationBase)) {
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
                    "Inherit from CodeFirstCollectionConfiguration",
                    cancellationToken => AddBaseAsync(document, declaration, cancellationToken),
                    nameof(InvalidCollectionConfigurationTypeCodeFixProvider)),
                diagnostic);
        }
    }

    /// <summary>Only a class declared in source whose base class is <see cref="object"/> can be fixed.</summary>
    private static bool CanAddBase(INamedTypeSymbol type, INamedTypeSymbol configurationBase) {
        if(type.TypeKind != TypeKind.Class
            || type.BaseType is null
            || type.BaseType.SpecialType != SpecialType.System_Object
            || SymbolEqualityComparer.Default.Equals(type, configurationBase)) {
            return false;
        }

        return type.DeclaringSyntaxReferences.Length > 0;
    }

    private static async Task<Solution> AddBaseAsync(
            Document document,
            ClassDeclarationSyntax declaration,
            CancellationToken cancellationToken) {
        var root = await document.GetSyntaxRootAsync(cancellationToken).ConfigureAwait(false);
        if(root is null) {
            return document.Project.Solution;
        }

        var baseType = SyntaxFactory.SimpleBaseType(
            SyntaxFactory.ParseTypeName("global::" + _configurationBaseMetadataName)
                .WithAdditionalAnnotations(Simplifier.Annotation, Simplifier.AddImportsAnnotation));
        ClassDeclarationSyntax updated;
        if(declaration.BaseList is null) {
            // Move the trivia after the identifier (or type parameters) to after the new base list.
            var previous = declaration.TypeParameterList?.GetLastToken() ?? declaration.Identifier;
            var trailing = previous.TrailingTrivia;
            updated = declaration
                .ReplaceToken(previous, previous.WithTrailingTrivia())
                .WithBaseList(SyntaxFactory.BaseList(
                        SyntaxFactory.Token(SyntaxKind.ColonToken)
                            .WithLeadingTrivia(SyntaxFactory.Space)
                            .WithTrailingTrivia(SyntaxFactory.Space),
                        SyntaxFactory.SingletonSeparatedList<BaseTypeSyntax>(baseType.WithTrailingTrivia(trailing))));
        } else {
            // Existing entries are interfaces, since the class has no base class; the base class must come first.
            updated = declaration.WithBaseList(declaration.BaseList.WithTypes(
                declaration.BaseList.Types.Insert(0, baseType)));
        }

        var withImports = await CodeFixHelpers.AddImportsAsync(
            document.WithSyntaxRoot(root.ReplaceNode(declaration, updated)), cancellationToken).ConfigureAwait(false);
        return withImports.Project.Solution;
    }
}
