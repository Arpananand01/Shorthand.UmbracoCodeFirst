using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Editing;
using Microsoft.CodeAnalysis.Formatting;
using Microsoft.CodeAnalysis.Simplification;

namespace Shorthand.UmbracoCodeFirst.Analyzers;

internal static class CodeFixHelpers {
    /// <summary>Gets the end-of-line trivia the document already uses, so inserted lines match it.</summary>
    public static SyntaxTrivia GetEndOfLine(SyntaxNode root) {
        var existing = root.DescendantTrivia().FirstOrDefault(static trivia => trivia.IsKind(SyntaxKind.EndOfLineTrivia));
        return existing.IsKind(SyntaxKind.EndOfLineTrivia)
            ? SyntaxFactory.ElasticEndOfLine(existing.ToString())
            : SyntaxFactory.ElasticCarriageReturnLineFeed;
    }

    /// <summary>
    /// Removes an attribute, and its whole attribute list when it is the only attribute in it, without leaving an
    /// empty line behind.
    /// </summary>
    public static SyntaxNode RemoveAttribute(SyntaxNode root, AttributeSyntax attribute) {
        if(attribute.Parent is not AttributeListSyntax list) {
            return root;
        }

        return list.Attributes.Count == 1
            ? root.RemoveNode(list, SyntaxRemoveOptions.KeepNoTrivia) ?? root
            : root.ReplaceNode(list, list.WithAttributes(list.Attributes.Remove(attribute)));
    }

    /// <summary>
    /// Adds usings for names marked with <see cref="Simplifier.AddImportsAnnotation"/>; code actions only simplify
    /// names afterwards, they do not add the imports themselves.
    /// </summary>
    public static Task<Document> AddImportsAsync(Document document, CancellationToken cancellationToken) =>
        ImportAdder.AddImportsAsync(document, Simplifier.AddImportsAnnotation, cancellationToken: cancellationToken);

    /// <summary>
    /// Formats the nodes marked with <paramref name="annotation"/> using the line ending the document already uses,
    /// rather than the workspace default.
    /// </summary>
    public static async Task<Document> FormatAsync(Document document, SyntaxAnnotation annotation, CancellationToken cancellationToken) {
        var root = await document.GetSyntaxRootAsync(cancellationToken).ConfigureAwait(false);
        if(root is null) {
            return document;
        }

        var documentOptions = await document.GetOptionsAsync(cancellationToken).ConfigureAwait(false);
        var options = documentOptions.WithChangedOption(FormattingOptions.NewLine, LanguageNames.CSharp, GetEndOfLine(root).ToString());
        return await Formatter.FormatAsync(document, annotation, options, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Finds a named attribute argument such as <c>Variations = "Culture"</c>.</summary>
    public static AttributeArgumentSyntax? FindNamedArgument(AttributeSyntax attribute, string name) =>
        attribute.ArgumentList?.Arguments.FirstOrDefault(argument => argument.NameEquals?.Name.Identifier.ValueText == name);

    /// <summary>Replaces the value of a named attribute argument, or appends the argument when it is missing.</summary>
    public static AttributeSyntax SetNamedArgument(AttributeSyntax attribute, string name, ExpressionSyntax value) {
        var existing = FindNamedArgument(attribute, name);
        if(existing is not null) {
            return attribute.ReplaceNode(existing.Expression, value.WithTriviaFrom(existing.Expression));
        }

        var argument = SyntaxFactory.AttributeArgument(SyntaxFactory.NameEquals(SyntaxFactory.IdentifierName(name)), null, value);
        var argumentList = attribute.ArgumentList ?? SyntaxFactory.AttributeArgumentList();
        return attribute.WithArgumentList(argumentList.WithArguments(argumentList.Arguments.Add(argument)));
    }

    /// <summary>Removes a named attribute argument when it is present.</summary>
    public static AttributeSyntax RemoveNamedArgument(AttributeSyntax attribute, string name) {
        var existing = FindNamedArgument(attribute, name);
        return existing is null || attribute.ArgumentList is null
            ? attribute
            : attribute.WithArgumentList(attribute.ArgumentList.WithArguments(attribute.ArgumentList.Arguments.Remove(existing)));
    }

    /// <summary>Creates a string literal expression.</summary>
    public static LiteralExpressionSyntax StringLiteral(string value) =>
        SyntaxFactory.LiteralExpression(SyntaxKind.StringLiteralExpression, SyntaxFactory.Literal(value));

    /// <summary>
    /// Converts a string to a valid PascalCase identifier by keeping only
    /// letters and digits, capitalizing after non-alphanumeric characters.
    /// </summary>
    public static string ToPascalIdentifier(string value, string fallback = "Generated") {
        var builder = new System.Text.StringBuilder();
        var capitalize = true;
        foreach(var character in value) {
            if(!char.IsLetterOrDigit(character)) {
                capitalize = true;
                continue;
            }

            if(capitalize) {
                builder.Append(char.ToUpperInvariant(character));
                capitalize = false;
            } else {
                builder.Append(character);
            }
        }

        return builder.Length == 0 ? fallback : builder.ToString();
    }

    /// <summary>
    /// Escapes special characters in a string for use in C# string literals.
    /// </summary>
    public static string EscapeStringLiteral(string value) {
        return value
            .Replace("\\", "\\\\")
            .Replace("\"", "\\\"")
            .Replace("\n", "\\n")
            .Replace("\r", "\\r")
            .Replace("\t", "\\t");
    }

    /// <summary>
    /// Applies an attribute refactoring by adding a new type declaration and
    /// replacing matching attributes with references to the new type.
    /// </summary>
    public static async Task<Document> ApplyAttributeRefactoringAsync(
            Document document,
            string generatedName,
            string generatedSource,
            TypeDeclarationSyntax containingType,
            ImmutableArray<AttributeSyntax> matchingAttributes,
            string requiredNamespace,
            CancellationToken cancellationToken) {
        var root = await document.GetSyntaxRootAsync(cancellationToken).ConfigureAwait(false);
        if(root is null) {
            return document;
        }

        var namespaceDeclaration = containingType
            .Ancestors()
            .OfType<BaseNamespaceDeclarationSyntax>()
            .FirstOrDefault();
        var classDeclaration = SyntaxFactory.ParseMemberDeclaration(
            generatedSource.Replace("\r\n", "\n"));
        if(classDeclaration is null) {
            return document;
        }

        var namespaceAnnotation = new SyntaxAnnotation();
        var attributeAnnotation = new SyntaxAnnotation();
        var annotatedRoot = root.ReplaceNodes(
            matchingAttributes,
            (node, _) => node.WithAdditionalAnnotations(attributeAnnotation));
        if(namespaceDeclaration is null) {
            annotatedRoot = annotatedRoot.WithAdditionalAnnotations(namespaceAnnotation);
        } else {
            var currentNamespace = annotatedRoot.FindNode(namespaceDeclaration.Span)
                .FirstAncestorOrSelf<BaseNamespaceDeclarationSyntax>();
            if(currentNamespace is null) {
                return document;
            }

            annotatedRoot = annotatedRoot.ReplaceNode(
                currentNamespace,
                currentNamespace.WithAdditionalAnnotations(namespaceAnnotation));
        }

        var annotatedNamespace = annotatedRoot.GetAnnotatedNodes(namespaceAnnotation).FirstOrDefault();
        if(annotatedNamespace is BaseNamespaceDeclarationSyntax namespaceNode) {
            annotatedRoot = annotatedRoot.ReplaceNode(
                namespaceNode,
                namespaceNode.AddMembers(classDeclaration));
        } else if(annotatedNamespace is CompilationUnitSyntax compilationUnit) {
            annotatedRoot = compilationUnit.AddMembers(classDeclaration);
        } else {
            return document;
        }

        if(annotatedRoot is CompilationUnitSyntax compilationUnitWithUsings
            && !compilationUnitWithUsings.Usings.Any(usingDirective =>
                usingDirective.Name?.ToString() == requiredNamespace)) {
            annotatedRoot = compilationUnitWithUsings.AddUsings(
                SyntaxFactory.UsingDirective(
                    SyntaxFactory.ParseName(requiredNamespace)));
        }

        var attributesToReplace = annotatedRoot
            .GetAnnotatedNodes(attributeAnnotation)
            .OfType<AttributeSyntax>()
            .ToArray();
        annotatedRoot = annotatedRoot.ReplaceNodes(
            attributesToReplace,
            (attribute, _) => SyntaxFactory.Attribute(SyntaxFactory.ParseName(generatedName))
                .WithTriviaFrom(attribute));

        return document.WithSyntaxRoot(annotatedRoot);
    }
}
