using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

#pragma warning disable IDE0055

namespace Shorthand.UmbracoCodeFirst.SourceGenerators;

public sealed partial class CodeFirstRegistryGenerator {
    private const string _languageAttributeMetadataName = "Shorthand.UmbracoCodeFirst.Attributes.UCFLanguageAttribute";

    private const string _languageSettingsTypeName = _metadataNamespace + "CodeFirstLanguageSettings";

    private static readonly DiagnosticDescriptor _invalidVariations = new(
        "UCF126",
        "Invalid variations value",
        "Variations value '{0}' on '{1}' is invalid; use Invariant, Culture, Segment or CultureAndSegment",
        "CodeFirst",
            DiagnosticSeverity.Error,
            isEnabledByDefault: true);

    private static readonly DiagnosticDescriptor _unsupportedPropertyVariations = new(
        "UCF127",
        "Property varies in a way its type does not",
        "Property '{0}' varies by '{1}', but its type '{2}' does not; set Variations on the type to allow it",
        "CodeFirst",
            DiagnosticSeverity.Error,
            isEnabledByDefault: true);

    private static readonly DiagnosticDescriptor _invalidLanguage = new(
        "UCF128",
        "Invalid language declaration",
        "Language '{0}' is invalid: {1}",
        "CodeFirst",
            DiagnosticSeverity.Error,
            isEnabledByDefault: true);

    [Flags]
    private enum VariationFlags {
        None = 0,
        Culture = 1,
        Segment = 2,
    }

    // Mirrors Umbraco's ContentVariation names; "Invariant" is accepted as an alias for "Nothing".
    private static VariationFlags? ParseVariations(string? value) {
        if (value is null) {
            return null;
        }

        return value.Trim().ToUpperInvariant() switch {
            "INVARIANT" or "NOTHING" => VariationFlags.None,
            "CULTURE" => VariationFlags.Culture,
            "SEGMENT" => VariationFlags.Segment,
            "CULTUREANDSEGMENT" => VariationFlags.Culture | VariationFlags.Segment,
            _ => null,
        };
    }

    private static string FormatVariations(VariationFlags flags) => flags switch {
        VariationFlags.Culture => "Culture",
        VariationFlags.Segment => "Segment",
        VariationFlags.Culture | VariationFlags.Segment => "CultureAndSegment",
        _ => "Invariant",
    };

    private static string? GetNamedStringOrNull(AttributeData? attribute, string name) {
        var argument = attribute?.NamedArguments.FirstOrDefault(candidate => candidate.Key == name) ?? default;
        return argument.Key is null || argument.Value.IsNull ? null : argument.Value.Value?.ToString();
    }

    // The attribute's constructor is unresolved while it references a data type Alias constant this
    // generator has not emitted yet; its named arguments are then empty, so read the syntax instead.
    private static string? GetPropertyVariationsValue(IPropertySymbol property, AttributeData? attribute) {
        if (GetNamedStringOrNull(attribute, "Variations") is { } value) {
            return value;
        }

        var syntaxValue = GetSyntaxNamedStringArgument(FindAttributeSyntax(property, _propertyAttributeMetadataName), "Variations");
        return syntaxValue.Length > 0 ? syntaxValue : null;
    }

    /// <summary>Gets how a code-first property varies, or <see langword="null"/> when it is unset or invalid.</summary>
    private static VariationFlags? GetPropertyVariations(IPropertySymbol property) =>
        ParseVariations(GetPropertyVariationsValue(property, FindAttribute(property, _propertyAttributeMetadataName)));

    private static bool IsVariantProperty(IPropertySymbol property) =>
        GetPropertyVariations(property) is { } flags && flags != VariationFlags.None;

    private static void ReportVariationProblems(
            SourceProductionContext context,
            ImmutableArray<INamedTypeSymbol> definitions) {
        foreach (var definition in definitions) {
            var typeAttribute = FindContentTypeAttribute(definition);
            if (typeAttribute is null) {
                continue;
            }

            var typeValue = GetNamedStringOrNull(typeAttribute, "Variations");
            var typeVariations = ParseVariations(typeValue);
            if (typeValue is not null && typeVariations is null) {
                context.ReportDiagnostic(Diagnostic.Create(
                    _invalidVariations,
                    typeAttribute.ApplicationSyntaxReference?.GetSyntax(context.CancellationToken).GetLocation(),
                    typeValue,
                    definition.Name));
            }

            foreach (var property in definition.GetMembers().OfType<IPropertySymbol>()) {
                var propertyAttribute = FindAttribute(property, _propertyAttributeMetadataName);
                if (propertyAttribute is null) {
                    continue;
                }

                var propertyValue = GetPropertyVariationsValue(property, propertyAttribute);
                if (propertyValue is null) {
                    continue;
                }

                var location = propertyAttribute.ApplicationSyntaxReference?.GetSyntax(context.CancellationToken).GetLocation()
                    ?? property.Locations.FirstOrDefault();
                if (ParseVariations(propertyValue) is not { } propertyVariations) {
                    context.ReportDiagnostic(Diagnostic.Create(
                        _invalidVariations, location, propertyValue, $"{definition.Name}.{property.Name}"));
                    continue;
                }

                if (typeValue is not null && typeVariations is null) {
                    continue;
                }

                var allowed = typeVariations ?? VariationFlags.None;
                if ((propertyVariations & ~allowed) != VariationFlags.None) {
                    context.ReportDiagnostic(Diagnostic.Create(
                        _unsupportedPropertyVariations,
                        location,
                        property.Name,
                        FormatVariations(propertyVariations & ~allowed),
                        definition.Name));
                }
            }
        }
    }

    private static AttributeData? FindLanguageAttribute(ISymbol symbol) =>
        FindAttribute(symbol, _languageAttributeMetadataName);

    private static string GetLanguageIsoCode(AttributeData attribute) =>
        GetStringArgument(attribute, 0).Trim();

    private static INamedTypeSymbol? GetFallbackLanguageType(AttributeData attribute) =>
        attribute.NamedArguments.FirstOrDefault(static argument => argument.Key == "FallbackLanguage").Value.Value as INamedTypeSymbol;

    private static RegistryEntry BuildLanguageEntry(INamedTypeSymbol definition, AttributeData attribute) {
        var isoCode = GetLanguageIsoCode(attribute);
        var fallbackIsoCode = GetFallbackLanguageType(attribute) is { } fallbackType
            && FindLanguageAttribute(fallbackType) is { } fallbackAttribute
                ? GetLanguageIsoCode(fallbackAttribute)
                : null;
        var settings = new ConstructorCall(_languageSettingsTypeName)
            .OptionalArgument("IsDefault", FormatLiteral(GetNamedBoolArgument(attribute, "IsDefault")), "false")
            .OptionalArgument("IsMandatory", FormatLiteral(GetNamedBoolArgument(attribute, "IsMandatory")), "false")
            .OptionalArgument("FallbackIsoCode", FormatNullableLiteral(fallbackIsoCode));
        var call = new ConstructorCall(_definitionTypeName)
            .Argument("Kind", _definitionKindTypeName + ".Language")
            .Argument("Alias", SymbolDisplay.FormatLiteral(isoCode, true))
            .Argument("Name", FormatNullableLiteral(GetNamedStringOrNull(attribute, "Name") ?? isoCode))
            .Argument("EditorAlias", "null")
            .Argument("Properties", "[]")
            .OptionalArgument("Language", settings);
        return new RegistryEntry("Language", isoCode, $"Declared by {definition.ToDisplayString()}", call);
    }

    private static void ReportLanguageProblems(
            SourceProductionContext context,
            ImmutableArray<INamedTypeSymbol> definitions) {
        var languages = definitions
            .Select(static definition => (Definition: definition, Attribute: FindLanguageAttribute(definition)))
            .Where(static language => language.Attribute is not null)
            .Select(static language => (language.Definition, Attribute: language.Attribute!))
            .ToArray();
        if (languages.Length == 0) {
            return;
        }

        void Report(INamedTypeSymbol definition, AttributeData attribute, string message) =>
            context.ReportDiagnostic(Diagnostic.Create(
                _invalidLanguage,
                attribute.ApplicationSyntaxReference?.GetSyntax(context.CancellationToken).GetLocation()
                    ?? definition.Locations.FirstOrDefault(),
                definition.Name,
                message));

        foreach (var (definition, attribute) in languages) {
            var isoCode = GetLanguageIsoCode(attribute);
            if (isoCode.Length == 0) {
                Report(definition, attribute, "the ISO code must not be empty");
            } else if (!IsKnownCulture(isoCode)) {
                Report(definition, attribute, $"'{isoCode}' is not a known culture ISO code, such as 'en-US' or 'sv-SE'");
            }
        }

        foreach (var group in languages
            .Where(static language => GetLanguageIsoCode(language.Attribute).Length > 0)
            .GroupBy(static language => GetLanguageIsoCode(language.Attribute), StringComparer.OrdinalIgnoreCase)
            .Where(static group => group.Count() > 1)) {
            foreach (var (definition, attribute) in group) {
                Report(definition, attribute, $"ISO code '{group.Key}' is declared by more than one class");
            }
        }

        var defaults = languages.Where(static language => GetNamedBoolArgument(language.Attribute, "IsDefault")).ToArray();
        if (defaults.Length > 1) {
            foreach (var (definition, attribute) in defaults) {
                Report(definition, attribute, "only one language can be the default");
            }
        }

        foreach (var (definition, attribute) in languages) {
            var fallbackArgument = attribute.NamedArguments
                .FirstOrDefault(static argument => argument.Key == "FallbackLanguage");
            if (fallbackArgument.Key is null || fallbackArgument.Value.IsNull) {
                continue;
            }

            if (fallbackArgument.Value.Value is not INamedTypeSymbol fallbackType
                || FindLanguageAttribute(fallbackType) is null) {
                Report(definition, attribute, "FallbackLanguage must be a class with [UCFLanguage]");
                continue;
            }

            // Follow the fallback chain; returning to this language is a cycle.
            var visited = new HashSet<INamedTypeSymbol>(SymbolEqualityComparer.Default) { definition };
            for (INamedTypeSymbol? current = fallbackType; current is not null;) {
                if (!visited.Add(current)) {
                    if (SymbolEqualityComparer.Default.Equals(current, definition)) {
                        Report(definition, attribute, "the fallback languages form a cycle");
                    }

                    break;
                }

                current = FindLanguageAttribute(current) is { } currentAttribute
                    ? GetFallbackLanguageType(currentAttribute)
                    : null;
            }
        }
    }

    private static readonly System.Text.RegularExpressions.Regex _isoCodePattern = new(
        "^[A-Za-z]{2,3}(-[A-Za-z0-9]{2,8})*$",
        System.Text.RegularExpressions.RegexOptions.CultureInvariant);

    // The shape is always checked. The culture itself is only checked when the compiler runs with full
    // globalization data; in invariant mode every lookup fails, so a failure there proves nothing.
    private static bool IsKnownCulture(string isoCode) {
        if (!_isoCodePattern.IsMatch(isoCode)) {
            return false;
        }

        if (!TryGetCulture("en-US", out _)) {
            return true;
        }

        return TryGetCulture(isoCode, out var culture)
            && (culture!.CultureTypes & System.Globalization.CultureTypes.UserCustomCulture) == 0;
    }

    private static bool TryGetCulture(string isoCode, out System.Globalization.CultureInfo? culture) {
        try {
            culture = System.Globalization.CultureInfo.GetCultureInfo(isoCode);
            return culture.Name.Length > 0;
        } catch (System.Globalization.CultureNotFoundException) {
            culture = null;
            return false;
        }
    }

    private static void EmitLanguageConstants(
            SourceProductionContext context,
            ImmutableArray<INamedTypeSymbol> definitions,
            List<CapturedSource>? capturedSources) {
        foreach (var definition in definitions) {
            if (FindLanguageAttribute(definition) is not AttributeData attribute) {
                continue;
            }

            var builder = new IndentedStringBuilder();
            builder.AppendLine("// <auto-generated />");
            builder.AppendLine("#nullable enable");
            builder.AppendLine();
            if (!definition.ContainingNamespace.IsGlobalNamespace) {
                builder.Append("namespace ");
                builder.Append(definition.ContainingNamespace.ToDisplayString());
                builder.AppendLine(";");
                builder.AppendLine();
            }

            builder.Append("public partial class ");
            builder.Append(EscapeIdentifier(definition.Name));
            builder.AppendLine(" {");
            builder.Indent++;
            builder.AppendLine("/// <summary>The ISO culture code of this language.</summary>");
            AppendGeneratedCodeAttribute(builder, fullyQualified: true);
            builder.Append("public const string IsoCode = ");
            builder.Append(SymbolDisplay.FormatLiteral(GetLanguageIsoCode(attribute), true));
            builder.AppendLine(";");
            builder.Indent--;
            builder.AppendLine("}");

            var hintName = $"{SanitizeHintName(definition.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat))}.Language.g.cs";
            AddGeneratedSource(context, hintName, builder.ToString(), capturedSources, definition);
        }
    }
}
