using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Operations;

namespace Shorthand.UmbracoCodeFirst.Analyzers;

/// <summary>
/// Reports a <c>CodeFirstColorPickerItem</c> whose constant value Umbraco rejects: one that is not a 3, 6 or 8 digit
/// hex color, or one that repeats an earlier color in the same list.
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class InvalidColorPickerItemAnalyzer : DiagnosticAnalyzer {
    /// <summary>The diagnostic property that tells the code fix which case was reported.</summary>
    internal const string ReasonProperty = "Reason";
    internal const string InvalidHexReason = "InvalidHex";
    internal const string DuplicateReason = "Duplicate";

    private const string _itemMetadataName = "Shorthand.UmbracoCodeFirst.Metadata.CodeFirstColorPickerItem";
    private const string _valueName = "Value";

    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics =>
        [CodeFirstDiagnosticDescriptors.InvalidColorPickerItem];

    public override void Initialize(AnalysisContext context) {
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        context.EnableConcurrentExecution();
        context.RegisterCompilationStartAction(static start => {
            if(start.Compilation.GetTypeByMetadataName(_itemMetadataName) is not { } itemType) {
                return;
            }

            start.RegisterOperationAction(
                operationContext => AnalyzeCreation(operationContext, itemType),
                OperationKind.ObjectCreation);
            start.RegisterOperationAction(
                operationContext => AnalyzeAssignment(operationContext, itemType),
                OperationKind.SimpleAssignment);
            start.RegisterOperationAction(
                operationContext => AnalyzeList(operationContext, itemType),
                OperationKind.CollectionExpression,
                OperationKind.ArrayInitializer,
                OperationKind.ObjectOrCollectionInitializer);
        });
    }

    // new CodeFirstColorPickerItem("#ff0000", "Red") and target-typed new("#ff0000").
    private static void AnalyzeCreation(OperationAnalysisContext context, INamedTypeSymbol itemType) {
        var creation = (IObjectCreationOperation)context.Operation;
        if(!SymbolEqualityComparer.Default.Equals(creation.Type, itemType)) {
            return;
        }

        var argument = creation.Arguments.FirstOrDefault(static candidate => candidate.Parameter?.Name == _valueName);
        if(argument is { ArgumentKind: ArgumentKind.Explicit }) {
            ReportInvalidHex(context, argument.Value);
        }
    }

    // Value = "#ff0000" in an object initializer or a with expression.
    private static void AnalyzeAssignment(OperationAnalysisContext context, INamedTypeSymbol itemType) {
        var assignment = (ISimpleAssignmentOperation)context.Operation;
        if(assignment.Target is IPropertyReferenceOperation { Property: { Name: _valueName } property }
            && SymbolEqualityComparer.Default.Equals(property.ContainingType, itemType)) {
            ReportInvalidHex(context, assignment.Value);
        }
    }

    // Umbraco rejects a list that repeats a color, comparing the normalized values.
    private static void AnalyzeList(OperationAnalysisContext context, INamedTypeSymbol itemType) {
        var elements = context.Operation switch {
            ICollectionExpressionOperation collection => collection.Elements,
            IArrayInitializerOperation array => array.ElementValues,
            IObjectOrCollectionInitializerOperation initializer => [
                .. initializer.Initializers
                    .OfType<IInvocationOperation>()
                    .Where(static add => add.Arguments.Length == 1)
                    .Select(static add => add.Arguments[0].Value),
            ],
            _ => [],
        };

        var seen = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach(var element in elements) {
            if(Unwrap(element) is not IObjectCreationOperation creation
                || !SymbolEqualityComparer.Default.Equals(creation.Type, itemType)
                || creation.Arguments.FirstOrDefault(static candidate => candidate.Parameter?.Name == _valueName)
                    is not { ArgumentKind: ArgumentKind.Explicit } argument
                || GetConstantColor(argument.Value) is not { } value
                || Normalize(value) is not { } normalized) {
                continue;
            }

            if(seen.TryGetValue(normalized, out var first)) {
                context.ReportDiagnostic(Diagnostic.Create(
                    CodeFirstDiagnosticDescriptors.InvalidColorPickerItem,
                    creation.Syntax.GetLocation(),
                    ImmutableDictionary<string, string?>.Empty.Add(ReasonProperty, DuplicateReason),
                    value,
                    $"repeats '{first}' in the same list, and Umbraco rejects duplicate colors"));
            } else {
                seen.Add(normalized, value);
            }
        }
    }

    private static void ReportInvalidHex(OperationAnalysisContext context, IOperation valueOperation) {
        if(GetConstantColor(valueOperation) is not { } value || Normalize(value) is not null) {
            return;
        }

        context.ReportDiagnostic(Diagnostic.Create(
            CodeFirstDiagnosticDescriptors.InvalidColorPickerItem,
            Unwrap(valueOperation).Syntax.GetLocation(),
            ImmutableDictionary<string, string?>.Empty.Add(ReasonProperty, InvalidHexReason),
            value,
            "is not a 3, 6 or 8 digit hex color, and Umbraco rejects the Data Type"));
    }

    private static string? GetConstantColor(IOperation operation) =>
        Unwrap(operation).ConstantValue is { HasValue: true, Value: string value } ? value : null;

    private static IOperation Unwrap(IOperation operation) {
        while(operation is IConversionOperation conversion) {
            operation = conversion.Operand;
        }

        return operation;
    }

    /// <summary>
    /// Returns the color the way Umbraco compares it (lower case, 3 digits expanded to 6), or null when Umbraco rejects
    /// it. A leading <c>#</c> is allowed because <c>CodeFirstColorPickerItem</c> removes it.
    /// </summary>
    internal static string? Normalize(string value) {
        var hex = value.TrimStart('#');
        if(hex.Length is not (3 or 6 or 8) || !hex.All(IsHexDigit)) {
            return null;
        }

        hex = hex.ToLowerInvariant();
        return hex.Length == 3
            ? new string([hex[0], hex[0], hex[1], hex[1], hex[2], hex[2]])
            : hex;
    }

    private static bool IsHexDigit(char character) =>
        character is (>= '0' and <= '9') or (>= 'a' and <= 'f') or (>= 'A' and <= 'F');
}
