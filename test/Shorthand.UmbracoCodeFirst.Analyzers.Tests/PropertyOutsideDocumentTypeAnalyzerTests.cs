using VerifyCS = Shorthand.UmbracoCodeFirst.Analyzers.Tests.RoslynUtils.CSharpAnalyzerVerifier<Shorthand.UmbracoCodeFirst.Analyzers.PropertyOutsideDocumentTypeAnalyzer>;
using VerifyFixCS = Shorthand.UmbracoCodeFirst.Analyzers.Tests.RoslynUtils.CSharpCodeFixVerifier<Shorthand.UmbracoCodeFirst.Analyzers.PropertyOutsideDocumentTypeAnalyzer, Shorthand.UmbracoCodeFirst.Analyzers.PropertyOutsideDocumentTypeCodeFixProvider>;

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
    public async Task PropertyOutsideDocumentType_CodeFixAddsCompilingDocumentAttributeAsync() {
        // Arrange
        var source = Source("""
                using Shorthand.UmbracoCodeFirst.Attributes;
                public partial class Product {
                    [UCFProperty("Name", "text", Alias = "name")]
                    public string? [|Name|] { get; }
                }
                """);
        var fixedSource = Source("""
                using Shorthand.UmbracoCodeFirst.Attributes;
                [UCFDocument("Product")]
                public partial class Product {
                    [UCFProperty("Name", "text", Alias = "name")]
                    public string? Name { get; }
                }
                """);

        // Act & Assert
        await VerifyFixCS.VerifyCodeFixAsync(source, fixedSource);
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
