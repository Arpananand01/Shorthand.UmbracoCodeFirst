using System.Collections.Concurrent;
using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Shorthand.UmbracoCodeFirst.Analyzers;

[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class EditorAliasAnalyzer : DiagnosticAnalyzer {
    /// <summary>The diagnostic property holding the closest known editor aliases.</summary>
    internal const string SuggestionsProperty = "Suggestions";
    internal const string SuggestionSeparator = "\n";

    public override System.Collections.Immutable.ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics =>
        [CodeFirstDiagnosticDescriptors.UnknownEditorAlias];

    public override void Initialize(AnalysisContext context) {
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        context.EnableConcurrentExecution();
        context.RegisterCompilationStartAction(static compilationContext => {
            var catalog = EditorCatalog.Load(compilationContext.Options.AdditionalFiles);
            var dataTypes = new ConcurrentBag<DataTypeOccurrence>();
            compilationContext.RegisterSymbolAction(
                symbolContext => Collect(symbolContext.Symbol, dataTypes),
                SymbolKind.NamedType);
            compilationContext.RegisterCompilationEndAction(endContext => {
                if(catalog.IsEmpty) {
                    return;
                }

                foreach(var dataType in dataTypes
                            .GroupBy(static dataType => dataType.Alias, StringComparer.Ordinal)
                            .Select(static group => group.First())) {
                    if(!catalog.TryGet(dataType.EditorAlias, out _)) {
                        // The code fix replaces the editor alias literal with one of the closest known aliases.
                        var literal = GetEditorAliasLiteral(dataType, endContext.CancellationToken);
                        var suggestions = literal is null ? [] : catalog.FindClosest(dataType.EditorAlias);
                        endContext.ReportDiagnostic(Diagnostic.Create(
                            CodeFirstDiagnosticDescriptors.UnknownEditorAlias,
                            dataType.Symbol.Locations.FirstOrDefault(),
                            literal is null || suggestions.Count == 0 ? null : [literal.GetLocation()],
                            suggestions.Count == 0
                                ? null
                                : ImmutableDictionary<string, string?>.Empty.Add(
                                    SuggestionsProperty, string.Join(SuggestionSeparator, suggestions)),
                            dataType.Alias,
                            dataType.EditorAlias));
                    }
                }
            });
        });
    }

    private static void Collect(
            ISymbol symbol,
            ConcurrentBag<DataTypeOccurrence> dataTypes) {
        foreach(var attribute in symbol.GetAttributes()) {
            if(CodeFirstAttributeParser.TryGetDataType(attribute, symbol, out var dataType)) {
                dataTypes.Add(dataType);
            }
        }
    }

    /// <summary>Gets the editor alias argument when it is written as a string literal, the only form the fix rewrites.</summary>
    private static LiteralExpressionSyntax? GetEditorAliasLiteral(
            DataTypeOccurrence dataType,
            CancellationToken cancellationToken) {
        var syntax = dataType.Attribute.ApplicationSyntaxReference?.GetSyntax(cancellationToken) as AttributeSyntax;
        var positional = syntax?.ArgumentList?.Arguments
            .Where(static argument => argument.NameEquals is null && argument.NameColon is null)
            .ToArray();
        return positional is { Length: > 1 }
            && positional[1].Expression is LiteralExpressionSyntax literal
            && literal.IsKind(SyntaxKind.StringLiteralExpression)
            ? literal
            : null;
    }
}
