using VerifyCS = Shorthand.UmbracoCodeFirst.Analyzers.Tests.RoslynUtils.CSharpAnalyzerVerifier<Shorthand.UmbracoCodeFirst.Analyzers.BuiltInDataTypeNameAnalyzer>;

namespace Shorthand.UmbracoCodeFirst.Analyzers.Tests;

public class BuiltInDataTypeNameAnalyzerTests : AnalyzerTestBase {
    [Theory]
    [InlineData("Textarea")]
    [InlineData("textarea")]
    [InlineData("LABEL (STRING)")]
    public async Task UCFDataType_BuiltInName_ReportsDiagnosticAsync(string name) {
        // Arrange
        var source = Source("""
                using Shorthand.UmbracoCodeFirst.Attributes;
                [UCFDataType({|#0:"NAME"|}, "Umbraco.TextArea", "Umb.PropertyEditorUi.TextArea")]
                public partial class Notes;
                """.Replace("NAME", name, StringComparison.Ordinal));

        // Act & Assert
        await VerifyCS.VerifyAnalyzerAsync(
            source,
            VerifyCS.Diagnostic(CodeFirstDiagnosticDescriptors.BuiltInDataTypeName).WithLocation(0).WithArguments(name));
    }

    [Fact]
    public async Task UCFDataType_BuiltInNameAsNamedArgument_ReportsDiagnosticOnNameAsync() {
        // Arrange
        var source = Source("""
                using Shorthand.UmbracoCodeFirst.Attributes;
                [UCFDataType(editorAlias: "Umbraco.TextArea", name: {|#0:"Textarea"|})]
                public partial class Notes;
                """);

        // Act & Assert
        await VerifyCS.VerifyAnalyzerAsync(
            source,
            VerifyCS.Diagnostic(CodeFirstDiagnosticDescriptors.BuiltInDataTypeName).WithLocation(0).WithArguments("Textarea"));
    }

    [Fact]
    public async Task UCFDataType_ConstantBuiltInName_ReportsDiagnosticAsync() {
        // Arrange
        var source = Source("""
                using Shorthand.UmbracoCodeFirst.Attributes;
                [UCFDataType({|#0:Names.Notes|}, "Umbraco.TextArea", "Umb.PropertyEditorUi.TextArea")]
                public partial class Notes;
                public static class Names {
                    public const string Notes = "Textarea";
                }
                """);

        // Act & Assert
        await VerifyCS.VerifyAnalyzerAsync(
            source,
            VerifyCS.Diagnostic(CodeFirstDiagnosticDescriptors.BuiltInDataTypeName).WithLocation(0).WithArguments("Textarea"));
    }

    [Fact]
    public async Task UCFDataType_DistinctName_DoesNotReportDiagnosticAsync() {
        // Arrange
        var source = Source("""
                using Shorthand.UmbracoCodeFirst.Attributes;
                [UCFDataType("My Textarea", "Umbraco.TextArea", "Umb.PropertyEditorUi.TextArea")]
                public partial class Notes;
                """);

        // Act & Assert
        await VerifyCS.VerifyAnalyzerAsync(
            source);
    }

    [Fact]
    public async Task UCFDocument_BuiltInDataTypeName_DoesNotReportDiagnosticAsync() {
        // Arrange
        var source = Source("""
                using Shorthand.UmbracoCodeFirst.Attributes;
                [UCFDocument("Textarea")]
                public partial class Textarea;
                """);

        // Act & Assert
        await VerifyCS.VerifyAnalyzerAsync(
            source);
    }

    [Fact]
    public void IsBuiltInName_EveryBuiltInName_ReturnsTrue() {
        // Arrange
        var names = UmbracoBuiltInDataTypeNames.Names;

        // Act
        var results = names.Select(BuiltInDataTypeNameAnalyzer.IsBuiltInName).ToArray();

        // Assert
        names.Length.ShouldBe(37);
        names.Distinct(StringComparer.OrdinalIgnoreCase).Count().ShouldBe(names.Length);
        results.ShouldAllBe(result => result);
    }
}
