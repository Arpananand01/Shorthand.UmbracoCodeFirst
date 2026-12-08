using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Shorthand.UmbracoCodeFirst.Analyzers;

[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class MandatoryMessageWithoutMandatoryAnalyzer : DiagnosticAnalyzer {
    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics =>
        [CodeFirstDiagnosticDescriptors.MandatoryMessageWithoutMandatory];

    public override void Initialize(AnalysisContext context) {
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        context.EnableConcurrentExecution();
        context.RegisterSymbolAction(AnalyzeProperty, SymbolKind.Property);
    }

    private static void AnalyzeProperty(SymbolAnalysisContext context) {
        foreach(var attribute in context.Symbol.GetAttributes()) {
            if(!CodeFirstAnalyzerHelpers.IsPropertyAttribute(attribute.AttributeClass)) {
                continue;
            }

            var message = attribute.NamedArguments
                .FirstOrDefault(static argument => argument.Key == "MandatoryMessage").Value;
            if(message.Kind == TypedConstantKind.Error || message.Value is not string { Length: > 0 }) {
                continue;
            }

            // A missing named argument yields a default TypedConstant, whose Kind is Error, so check presence first.
            var mandatory = attribute.NamedArguments.Where(static argument => argument.Key == "Mandatory").ToArray();
            if(mandatory.Length > 0
                && (mandatory[0].Value.Kind == TypedConstantKind.Error || mandatory[0].Value.Value is true)) {
                continue;
            }

            var syntax = attribute.ApplicationSyntaxReference?.GetSyntax(context.CancellationToken) as AttributeSyntax;
            var location = syntax?.ArgumentList?.Arguments
                .FirstOrDefault(static argument => argument.NameEquals?.Name.Identifier.ValueText == "MandatoryMessage")
                ?.GetLocation()
                ?? syntax?.GetLocation()
                ?? context.Symbol.Locations.FirstOrDefault();
            context.ReportDiagnostic(Diagnostic.Create(
                CodeFirstDiagnosticDescriptors.MandatoryMessageWithoutMandatory,
                location,
                context.Symbol.Name));
        }
    }
}
