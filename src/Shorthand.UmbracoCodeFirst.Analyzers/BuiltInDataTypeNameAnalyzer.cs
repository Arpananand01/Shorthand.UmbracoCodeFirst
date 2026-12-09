using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Shorthand.UmbracoCodeFirst.Analyzers;

/// <summary>
/// Reports a <c>UCFDataType</c> whose constant name is used by one of the Data Types the Umbraco installer creates.
/// Synchronization then creates a second Data Type next to it, which Umbraco names with a <c>(1)</c> suffix.
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class BuiltInDataTypeNameAnalyzer : DiagnosticAnalyzer {
    private const string _nameParameter = "name";

    // Umbraco compares Data Type names case-insensitively.
    private static readonly HashSet<string> _builtInNames =
        new(UmbracoBuiltInDataTypeNames.Names, StringComparer.OrdinalIgnoreCase);

    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics =>
        [CodeFirstDiagnosticDescriptors.BuiltInDataTypeName];

    public override void Initialize(AnalysisContext context) {
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        context.EnableConcurrentExecution();
        context.RegisterSymbolAction(AnalyzeType, SymbolKind.NamedType);
    }

    internal static bool IsBuiltInName(string name) => _builtInNames.Contains(name);

    private static void AnalyzeType(SymbolAnalysisContext context) {
        foreach(var attribute in context.Symbol.GetAttributes()) {
            if(attribute.AttributeClass?.Name != "UCFDataTypeAttribute"
                || attribute.ConstructorArguments.Length == 0
                || attribute.ConstructorArguments[0].Value is not string name
                || !IsBuiltInName(name)) {
                continue;
            }

            context.ReportDiagnostic(Diagnostic.Create(
                CodeFirstDiagnosticDescriptors.BuiltInDataTypeName,
                GetNameLocation(attribute) ?? context.Symbol.Locations.FirstOrDefault(),
                name));
        }
    }

    // The name is the first positional argument, or the one passed as name: when arguments are named.
    private static Location? GetNameLocation(AttributeData attribute) {
        if(attribute.ApplicationSyntaxReference?.GetSyntax() is not AttributeSyntax { ArgumentList: { } argumentList } syntax) {
            return null;
        }

        var argument = argumentList.Arguments.FirstOrDefault(static argument =>
                argument.NameColon?.Name.Identifier.ValueText == _nameParameter)
            ?? argumentList.Arguments.FirstOrDefault(static argument =>
                argument.NameColon is null && argument.NameEquals is null);
        return argument?.Expression.GetLocation() ?? syntax.GetLocation();
    }
}
