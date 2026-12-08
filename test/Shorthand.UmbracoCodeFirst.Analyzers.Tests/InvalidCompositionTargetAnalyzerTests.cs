using VerifyCS = Shorthand.UmbracoCodeFirst.Analyzers.Tests.RoslynUtils.CSharpAnalyzerVerifier<Shorthand.UmbracoCodeFirst.Analyzers.InvalidCompositionTargetAnalyzer>;
using VerifyFixCS = Shorthand.UmbracoCodeFirst.Analyzers.Tests.RoslynUtils.CSharpCodeFixVerifier<Shorthand.UmbracoCodeFirst.Analyzers.InvalidCompositionTargetAnalyzer, Shorthand.UmbracoCodeFirst.Analyzers.InvalidCompositionTargetCodeFixProvider>;

namespace Shorthand.UmbracoCodeFirst.Analyzers.Tests;

public class InvalidCompositionTargetAnalyzerTests : AnalyzerTestBase {
    [Fact]
    public async Task CompositionTargetWithoutDocumentType_ReportsDiagnosticAsync() {
        // Arrange
        var source = Source("""
                using Shorthand.UmbracoCodeFirst.Attributes;
                [UCFDocument("Product", Alias = "product")]
                [[|UCFComposite(typeof(NotADocumentType))|]]
                public partial class Product;
                public partial class NotADocumentType;
                """);

        // Act & Assert
        await VerifyCS.VerifyAnalyzerAsync(
            source);
    }

    [Theory]
    [InlineData("UCFDocument")]
    [InlineData("UCFElementType")]
    [InlineData("UCFMedia")]
    [InlineData("UCFMember")]
    public async Task CompositionTargetWithoutContentType_CodeFixAddsAttributeOfSourceKindAsync(string attribute) {
        // Arrange
        var source = Source($$"""
                using Shorthand.UmbracoCodeFirst.Attributes;
                [{{attribute}}("Product")]
                [[|UCFComposite(typeof(Shared))|]]
                public partial class Product;
                public partial class Shared;
                """);
        var fixedSource = Source($$"""
                using Shorthand.UmbracoCodeFirst.Attributes;
                [{{attribute}}("Product")]
                [UCFComposite(typeof(Shared))]
                public partial class Product;
                [{{attribute}}("Shared")]
                public partial class Shared;
                """);

        // Act & Assert
        await VerifyFixCS.VerifyCodeFixAsync(source, fixedSource);
    }
}
