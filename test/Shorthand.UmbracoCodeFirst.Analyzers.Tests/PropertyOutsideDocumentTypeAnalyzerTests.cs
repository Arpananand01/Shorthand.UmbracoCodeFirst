using VerifyCS = Shorthand.UmbracoCodeFirst.Analyzers.Tests.RoslynUtils.CSharpAnalyzerVerifier<Shorthand.UmbracoCodeFirst.Analyzers.PropertyOutsideDocumentTypeAnalyzer>;

namespace Shorthand.UmbracoCodeFirst.Analyzers.Tests;

public class PropertyOutsideDocumentTypeAnalyzerTests : AnalyzerTestBase {
    [Fact]
    public async Task PropertyOutsideDocumentType_ReportsDiagnosticAsync() {
        // Arrange
        var source = Source("""
                using Shorthand.UmbracoCodeFirst.Attributes;
                public partial class Product {
                    [UCFProperty("Name", "text", Alias = "name")]
                    public string? [|Name|] { get; }
                }
                """);

        // Act & Assert
        await VerifyCS.VerifyAnalyzerAsync(
            source);
    }

    [Fact]
    public async Task MemberPropertyOutsideDocumentType_ReportsDiagnosticAsync() {
        // Arrange
        var source = Source("""
                using Shorthand.UmbracoCodeFirst.Attributes;
                public partial class Product {
                    [UCFMemberProperty("Name", "text", IsSensitive = true)]
                    public string? [|Name|] { get; }
                }
                """);

        // Act & Assert
        await VerifyCS.VerifyAnalyzerAsync(
            source);
    }
}
