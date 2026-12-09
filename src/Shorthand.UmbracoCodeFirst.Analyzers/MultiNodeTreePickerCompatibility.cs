using System.Text.Json;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Shorthand.UmbracoCodeFirst.Analyzers;

// Umbraco's MultiNodeTreePickerValueConverter returns IPublishedContent when the Data Type allows at most one item
// (validationLimit.max is 1) and IEnumerable<IPublishedContent> otherwise, so the property type depends on the
// Data Type's configuration. It is read from the typed configuration class or the raw ConfigurationJson.
internal static class MultiNodeTreePickerCompatibility {
    public const string EditorAlias = "Umbraco.MultiNodeTreePicker";

    /// <summary>The CLR type a Multi Node Tree Picker with a maximum of one item returns.</summary>
    public const string SingleType = "Umbraco.Cms.Core.Models.PublishedContent.IPublishedContent";

    /// <summary>The CLR type every other Multi Node Tree Picker returns.</summary>
    public const string MultipleType = "System.Collections.Generic.IEnumerable<Umbraco.Cms.Core.Models.PublishedContent.IPublishedContent>";

    private const string _configurationBaseType = "Shorthand.UmbracoCodeFirst.PropertyEditors.UmbracoEditors.ContentPicker.Configuration";
    private const string _maxNumber = "MaxNumber";

    /// <summary>
    /// Gets the types a property of this Data Type may have. The first is the one the code fix offers; both are
    /// accepted when the configured maximum cannot be determined at compile time.
    /// </summary>
    public static IReadOnlyList<string> GetReturnTypes(AttributeData? dataTypeAttribute) =>
        dataTypeAttribute is not null && TryGetMaxNumber(dataTypeAttribute, out var maxNumber)
            ? [maxNumber == 1 ? SingleType : MultipleType]
            : [MultipleType, SingleType];

    // A null maximum means none is configured, which Umbraco treats as a multiple picker.
    private static bool TryGetMaxNumber(AttributeData attribute, out int? maxNumber) {
        var configuration = attribute.NamedArguments
            .FirstOrDefault(static argument => argument.Key == "ConfigurationType").Value.Value as INamedTypeSymbol
            ?? (attribute.ConstructorArguments.Length >= 3
                ? attribute.ConstructorArguments[2].Value as INamedTypeSymbol
                : null);
        if(configuration is not null) {
            return TryReadConfigurationType(configuration, out maxNumber);
        }

        var json = attribute.NamedArguments.FirstOrDefault(static argument => argument.Key == "ConfigurationJson").Value.Value as string;
        if(json is null) {
            maxNumber = null;
            return true;
        }

        return TryReadJson(json, out maxNumber);
    }

    private static bool TryReadJson(string json, out int? maxNumber) {
        maxNumber = null;
        try {
            using var document = JsonDocument.Parse(json);
            if(document.RootElement.ValueKind != JsonValueKind.Object) {
                return false;
            }

            if(!document.RootElement.TryGetProperty("validationLimit", out var limit) || limit.ValueKind == JsonValueKind.Null) {
                return true;
            }

            if(limit.ValueKind != JsonValueKind.Object) {
                return false;
            }

            if(!limit.TryGetProperty("max", out var max) || max.ValueKind == JsonValueKind.Null) {
                return true;
            }

            if(max.ValueKind == JsonValueKind.Number && max.TryGetInt32(out var value)) {
                maxNumber = value;
                return true;
            }

            return false;
        } catch(JsonException) {
            return false;
        }
    }

    // The synchronizer creates the configuration with its parameterless constructor, so MaxNumber is known when every
    // class between the configuration and the editor's Configuration only assigns it a literal in that constructor.
    private static bool TryReadConfigurationType(INamedTypeSymbol configuration, out int? maxNumber) {
        maxNumber = null;
        var chain = new List<INamedTypeSymbol>();
        for(var current = configuration; current?.ToDisplayString() != _configurationBaseType; current = current.BaseType) {
            if(current is null) {
                return false;
            }

            chain.Add(current);
        }

        // Base class constructors run before derived ones, so the most derived assignment wins.
        for(var index = chain.Count - 1; index >= 0; index--) {
            var type = chain[index];
            if(type.GetMembers(_maxNumber).Length != 0 || type.DeclaringSyntaxReferences.Length == 0) {
                return false;
            }

            foreach(var reference in type.DeclaringSyntaxReferences) {
                if(reference.GetSyntax() is not TypeDeclarationSyntax declaration
                    || !TryReadDeclaration(declaration, ref maxNumber)) {
                    return false;
                }
            }
        }

        return true;
    }

    private static bool TryReadDeclaration(TypeDeclarationSyntax declaration, ref int? maxNumber) {
        if(declaration.ParameterList is { Parameters.Count: > 0 }) {
            return false;
        }

        var readAssignments = new HashSet<AssignmentExpressionSyntax>();
        foreach(var constructor in declaration.Members.OfType<ConstructorDeclarationSyntax>()) {
            if(constructor.Modifiers.Any(SyntaxKind.StaticKeyword) || constructor.ParameterList.Parameters.Count != 0) {
                continue;
            }

            if(constructor.Initializer is { } initializer
                && (initializer.IsKind(SyntaxKind.ThisConstructorInitializer) || initializer.ArgumentList.Arguments.Count != 0)) {
                return false;
            }

            IEnumerable<ExpressionSyntax> expressions = constructor.ExpressionBody is { } expressionBody
                ? [expressionBody.Expression]
                : constructor.Body?.Statements.OfType<ExpressionStatementSyntax>().Select(static statement => statement.Expression)
                    ?? [];
            foreach(var expression in expressions) {
                if(expression is not AssignmentExpressionSyntax assignment || !IsMaxNumber(assignment.Left)) {
                    continue;
                }

                if(!assignment.IsKind(SyntaxKind.SimpleAssignmentExpression) || !TryGetLiteral(assignment.Right, out var value)) {
                    return false;
                }

                maxNumber = value;
                readAssignments.Add(assignment);
            }
        }

        // Any other assignment (in a method, a lambda or a nested statement) makes the value unknown.
        return !declaration.DescendantNodes()
            .OfType<AssignmentExpressionSyntax>()
            .Any(assignment => IsMaxNumber(assignment.Left) && !readAssignments.Contains(assignment));
    }

    private static bool IsMaxNumber(ExpressionSyntax target) =>
        target is IdentifierNameSyntax { Identifier.ValueText: _maxNumber }
        || target is MemberAccessExpressionSyntax {
            Expression: ThisExpressionSyntax or BaseExpressionSyntax,
            Name.Identifier.ValueText: _maxNumber,
        };

    private static bool TryGetLiteral(ExpressionSyntax expression, out int? value) {
        value = null;
        switch(expression) {
            case LiteralExpressionSyntax literal when literal.IsKind(SyntaxKind.NullLiteralExpression):
                return true;
            case LiteralExpressionSyntax { Token.Value: int number }:
                value = number;
                return true;
            default:
                return false;
        }
    }
}
