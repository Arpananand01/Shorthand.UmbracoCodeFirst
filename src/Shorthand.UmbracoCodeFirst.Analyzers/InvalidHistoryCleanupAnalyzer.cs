using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Shorthand.UmbracoCodeFirst.Analyzers;

/// <summary>
/// Reports a <c>UCFHistoryCleanup</c> on a type that is not a document or element type, day values that are ignored
/// because <c>PreventCleanup</c> is set, and negative day values.
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class InvalidHistoryCleanupAnalyzer : DiagnosticAnalyzer {
    /// <summary>The diagnostic property that tells the code fix which case was reported.</summary>
    internal const string ReasonProperty = "Reason";
    internal const string WrongKindReason = "WrongKind";
    internal const string IgnoredDaysReason = "IgnoredDays";
    internal const string NegativeDaysReason = "NegativeDays";

    internal const string PreventCleanup = "PreventCleanup";
    internal static readonly string[] DayArguments = ["KeepAllVersionsNewerThanDays", "KeepLatestVersionPerDayForDays"];

    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics =>
        [CodeFirstDiagnosticDescriptors.InvalidHistoryCleanup];

    public override void Initialize(AnalysisContext context) {
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        context.EnableConcurrentExecution();
        context.RegisterSymbolAction(AnalyzeType, SymbolKind.NamedType);
    }

    private static void AnalyzeType(SymbolAnalysisContext context) {
        var type = (INamedTypeSymbol)context.Symbol;
        var attribute = type.GetAttributes()
            .FirstOrDefault(static candidate => candidate.AttributeClass?.Name == "UCFHistoryCleanupAttribute");
        if(attribute?.ApplicationSyntaxReference?.GetSyntax(context.CancellationToken) is not AttributeSyntax syntax) {
            return;
        }

        // History cleanup is a setting of IContentType, which covers document and element types only.
        if(CodeFirstAnalyzerHelpers.GetContentKind(type) is not ("Document" or "Element")) {
            Report(context, syntax.GetLocation(), WrongKindReason, type.Name,
                "is only supported on a UCFDocument or UCFElementType");
            return;
        }

        var preventCleanup = attribute.NamedArguments
            .Any(static argument => argument.Key == PreventCleanup && argument.Value.Value is true);
        foreach(var argument in attribute.NamedArguments) {
            if(!DayArguments.Contains(argument.Key)) {
                continue;
            }

            var location = syntax.ArgumentList?.Arguments
                .FirstOrDefault(candidate => candidate.NameEquals?.Name.Identifier.ValueText == argument.Key)
                ?.GetLocation() ?? syntax.GetLocation();
            if(preventCleanup) {
                Report(context, location, IgnoredDaysReason, type.Name,
                    $"sets {argument.Key} together with PreventCleanup, so the value is ignored");
            } else if(argument.Value.Value is int days && days < 0) {
                Report(context, location, NegativeDaysReason, type.Name, $"sets a negative {argument.Key}");
            }
        }
    }

    private static void Report(SymbolAnalysisContext context, Location location, string reason, string typeName, string problem) {
        context.ReportDiagnostic(Diagnostic.Create(
            CodeFirstDiagnosticDescriptors.InvalidHistoryCleanup,
            location,
            ImmutableDictionary<string, string?>.Empty.Add(ReasonProperty, reason),
            typeName,
            problem));
    }
}
