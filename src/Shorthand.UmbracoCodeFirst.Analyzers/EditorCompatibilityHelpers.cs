using Microsoft.CodeAnalysis;

namespace Shorthand.UmbracoCodeFirst.Analyzers;

internal static class EditorCompatibilityHelpers {
    // Editors whose Umbraco value type depends on their configuration (for example a single or multiple
    // Multi Node Tree Picker), or that have no value converter, so any property type is accepted.
    private static readonly HashSet<string> _configurationDependentEditors = new(StringComparer.Ordinal) {
        "Umbraco.MultiNodeTreePicker",
        "Umbraco.UserPicker",
    };

    private static readonly SymbolDisplayFormat _typeNameFormat = SymbolDisplayFormat.FullyQualifiedFormat
        .WithGlobalNamespaceStyle(SymbolDisplayGlobalNamespaceStyle.Omitted);

    public static bool IsCompatible(Compilation compilation, ITypeSymbol type, string editorAlias, string returnType) {
        if(_configurationDependentEditors.Contains(editorAlias) && returnType.StartsWith("Umbraco.", StringComparison.Ordinal)) {
            return true;
        }

        var actual = type is INamedTypeSymbol { IsGenericType: true } named
            && named.OriginalDefinition.SpecialType == SpecialType.System_Nullable_T
                ? named.TypeArguments[0]
                : type;

        return returnType switch {
            "object" => true,
            "string" => actual.SpecialType == SpecialType.System_String,
            "bool" => actual.SpecialType == SpecialType.System_Boolean,
            "int" => actual.SpecialType == SpecialType.System_Int32,
            "decimal" => actual.SpecialType == SpecialType.System_Decimal,
            "System.DateTime" => actual.SpecialType == SpecialType.System_DateTime,
            "System.DateTimeOffset" => actual.ToDisplayString() == "System.DateTimeOffset",
            "System.DateOnly" => actual.ToDisplayString() == "System.DateOnly",
            "System.TimeOnly" => actual.ToDisplayString() == "System.TimeOnly",
            _ when returnType.StartsWith(
                "System.Collections.Generic.IEnumerable<string>",
                StringComparison.Ordinal)
                => IsEnumerableOf(actual, SpecialType.System_String),
            _ when returnType.StartsWith(
                "System.Collections.Generic.IEnumerable<Umbraco.",
                StringComparison.Ordinal)
                => IsEnumerable(actual),
            _ when returnType.StartsWith("Umbraco.", StringComparison.Ordinal)
                => IsOrDerivesFrom(actual, returnType) || IsAssignableFrom(compilation, actual, returnType),
            _ => false,
        };
    }

    // Compared by name so the check works whether or not the Umbraco assemblies are referenced: the property's
    // type must be the editor's type, or derive from or implement it (e.g. HtmlEncodedString for IHtmlEncodedString).
    private static bool IsOrDerivesFrom(ITypeSymbol type, string returnType) {
        for(var current = type; current is not null; current = current.BaseType) {
            if(current.ToDisplayString(_typeNameFormat) == returnType) {
                return true;
            }
        }

        return type.AllInterfaces.Any(interfaceType => interfaceType.ToDisplayString(_typeNameFormat) == returnType);
    }

    // A base type or interface of the editor's type, such as IEnumerable<BlockListItem> for BlockListModel, also
    // holds the value. This needs the editor's type, so it only applies when the compilation references it.
    private static bool IsAssignableFrom(Compilation compilation, ITypeSymbol type, string returnType) =>
        compilation.GetTypeByMetadataName(returnType) is { } editorType
        && compilation.ClassifyCommonConversion(editorType, type) is { IsIdentity: true } or { IsImplicit: true, IsReference: true };

    // Used for IEnumerable<Umbraco.*> return types: Umbraco element types are not always resolvable in the
    // consuming compilation, so only the enumerable shape is checked.
    private static bool IsEnumerable(ITypeSymbol type) =>
        type.SpecialType != SpecialType.System_String
        && (type is IArrayTypeSymbol
            || type is INamedTypeSymbol namedType
                && (namedType.OriginalDefinition.SpecialType == SpecialType.System_Collections_Generic_IEnumerable_T
                    || namedType.AllInterfaces.Any(static interfaceType =>
                        interfaceType.OriginalDefinition.SpecialType == SpecialType.System_Collections_Generic_IEnumerable_T)));

    private static bool IsEnumerableOf(ITypeSymbol type, SpecialType elementType) =>
        type is IArrayTypeSymbol array && array.ElementType.SpecialType == elementType
        || type is INamedTypeSymbol namedType
            && (IsMatchingEnumerable(namedType, elementType)
                || namedType.AllInterfaces.Any(interfaceType => IsMatchingEnumerable(interfaceType, elementType)));

    private static bool IsMatchingEnumerable(INamedTypeSymbol type, SpecialType elementType) =>
        type.OriginalDefinition.SpecialType == SpecialType.System_Collections_Generic_IEnumerable_T
        && type.TypeArguments[0].SpecialType == elementType;
}
