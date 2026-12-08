using Microsoft.CodeAnalysis.Testing;
using VerifyFixCS = Shorthand.UmbracoCodeFirst.Analyzers.Tests.RoslynUtils.CSharpCodeFixVerifier<Shorthand.UmbracoCodeFirst.Analyzers.InvalidCompositionGraphAnalyzer, Shorthand.UmbracoCodeFirst.Analyzers.InvalidCompositionGraphCodeFixProvider>;

namespace Shorthand.UmbracoCodeFirst.Analyzers.Tests;

public class InvalidCompositionGraphCodeFixTests : AnalyzerTestBase {
    // A self-composition is reported both as a self edge and as a cycle, on the same attribute.
    private static DiagnosticResult[] SelfCompositionDiagnostics =>
    [
        VerifyFixCS.Diagnostic(CodeFirstDiagnosticIds.InvalidCompositionGraph).WithLocation(0).WithArguments("Product", "Product"),
        VerifyFixCS.Diagnostic(CodeFirstDiagnosticIds.InvalidCompositionGraph).WithLocation(0).WithArguments("Product", "Product"),
    ];

    [Fact]
    public async Task RemoveComposition_SelfComposition_RemovesAttributeListAsync() {
        // Arrange
        var source = Source("""
            using Shorthand.UmbracoCodeFirst.Attributes;
            [UCFDocument("Product")]
            [{|#0:UCFComposite(typeof(Product))|}]
            public partial class Product;
            """);
        var fixedSource = Source("""
            using Shorthand.UmbracoCodeFirst.Attributes;
            [UCFDocument("Product")]
            public partial class Product;
            """);

        // Act & Assert
        await VerifyFixCS.VerifyCodeFixAsync(source, SelfCompositionDiagnostics, fixedSource);
    }

    [Fact]
    public async Task RemoveComposition_SharedAttributeList_RemovesOnlyCompositionAsync() {
        // Arrange
        var source = Source("""
            using Shorthand.UmbracoCodeFirst.Attributes;
            [UCFDocument("Product"), {|#0:UCFComposite(typeof(Product))|}]
            public partial class Product;
            """);
        var fixedSource = Source("""
            using Shorthand.UmbracoCodeFirst.Attributes;
            [UCFDocument("Product")]
            public partial class Product;
            """);

        // Act & Assert
        await VerifyFixCS.VerifyCodeFixAsync(source, SelfCompositionDiagnostics, fixedSource);
    }
}
