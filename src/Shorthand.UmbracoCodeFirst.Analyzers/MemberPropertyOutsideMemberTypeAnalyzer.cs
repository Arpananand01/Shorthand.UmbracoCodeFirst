using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Shorthand.UmbracoCodeFirst.Analyzers;

[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class MemberPropertyOutsideMemberTypeAnalyzer : DiagnosticAnalyzer {
    /// <summary>The diagnostic property that tells the code fix which case was reported.</summary>
    internal const string ReasonProperty = "Reason";
    internal const string NotMemberTypeReason = "NotMemberType";
    internal const string CombinedAttributeReason = "CombinedAttribute";

    public override System.Collections.Immutable.ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics =>
        [CodeFirstDiagnosticDescriptors.MemberPropertyOutsideMemberType];

    public override void Initialize(AnalysisContext context) {
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        context.EnableConcurrentExecution();
        context.RegisterSymbolAction(AnalyzeProperty, SymbolKind.Property);
    }

    private static void AnalyzeProperty(SymbolAnalysisContext context) {
        var property = (IPropertySymbol)context.Symbol;
        var attributes = property.GetAttributes();
        var memberAttribute = attributes.FirstOrDefault(static attribute =>
            attribute.AttributeClass?.Name == "UCFMemberPropertyAttribute");
        if(memberAttribute is null) {
            return;
        }

        var location = memberAttribute.ApplicationSyntaxReference?.GetSyntax(context.CancellationToken).GetLocation()
            ?? property.Locations.FirstOrDefault();

        // A UCFMemberProperty outside any content type is already reported by UCF105.
        var containingType = property.ContainingType;
        if(containingType is not null
            && CodeFirstAnalyzerHelpers.HasDocumentTypeAttribute(containingType)
            && !CodeFirstAnalyzerHelpers.HasMemberTypeAttribute(containingType)) {
            context.ReportDiagnostic(Diagnostic.Create(
                CodeFirstDiagnosticDescriptors.MemberPropertyOutsideMemberType,
                location,
                ImmutableDictionary<string, string?>.Empty.Add(ReasonProperty, NotMemberTypeReason),
                property.Name,
                "but its containing class is not a UCFMember"));
        }

        // AllowMultiple does not stop UCFProperty and UCFMemberProperty on the same property, as they are different types.
        if(attributes.Any(attribute => !ReferenceEquals(attribute, memberAttribute)
            && CodeFirstAnalyzerHelpers.IsPropertyAttribute(attribute.AttributeClass))) {
            context.ReportDiagnostic(Diagnostic.Create(
                CodeFirstDiagnosticDescriptors.MemberPropertyOutsideMemberType,
                location,
                ImmutableDictionary<string, string?>.Empty.Add(ReasonProperty, CombinedAttributeReason),
                property.Name,
                "together with another property attribute; use only UCFMemberProperty"));
        }
    }
}
