using VerifyCS = Shorthand.UmbracoCodeFirst.Analyzers.Tests.RoslynUtils.CSharpAnalyzerVerifier<Shorthand.UmbracoCodeFirst.Analyzers.IncompatibleCompositionTypeAnalyzer>;

namespace Shorthand.UmbracoCodeFirst.Analyzers.Tests;

public class IncompatibleCompositionTypeAnalyzerTests : AnalyzerTestBase {
    [Fact]
    public async Task ElementComposingDocumentType_ReportsDiagnosticAsync() {
        // Arrange
        var source = Source("""
                using Shorthand.UmbracoCodeFirst.Attributes;
                [UCFElementType("shared")]
                [UCFComposite(typeof(Document))]
                public partial class Element;
                [UCFDocument("document")]
                public partial class Document;
                """);

        // Act & Assert
        await VerifyCS.VerifyAnalyzerAsync(
            source,
            VerifyCS.Diagnostic(CodeFirstDiagnosticIds.IncompatibleCompositionType)
                .WithSpan(3, 2, 3, 32)
                .WithArguments("Element", "Element", "Document", "Document"));
    }

    [Fact]
    public async Task DocumentComposingElementType_ReportsDiagnosticAsync() {
        // Arrange
        var source = Source("""
                using Shorthand.UmbracoCodeFirst.Attributes;
                [UCFDocument("document")]
                [UCFComposite(typeof(Element))]
                public partial class Document;
                [UCFElementType("shared")]
                public partial class Element;
                """);

        // Act & Assert
        await VerifyCS.VerifyAnalyzerAsync(
            source,
            VerifyCS.Diagnostic(CodeFirstDiagnosticIds.IncompatibleCompositionType)
                .WithSpan(3, 2, 3, 31)
                .WithArguments("Document", "Document", "Element", "Element"));
    }

    [Fact]
    public async Task MatchingCompositionKinds_DoesNotReportDiagnosticAsync() {
        // Arrange
        var source = Source("""
                using Shorthand.UmbracoCodeFirst.Attributes;
                [UCFElementType("base")]
                public partial class Base;
                [UCFElementType("derived")]
                [UCFComposite(typeof(Base))]
                public partial class Derived;
                """);

        // Act & Assert
        await VerifyCS.VerifyAnalyzerAsync(
            source);
    }

    [Theory]
    [InlineData("UCFMedia", "UCFDocument", "Media", "Document")]
    [InlineData("UCFDocument", "UCFMedia", "Document", "Media")]
    [InlineData("UCFMember", "UCFMedia", "Member", "Media")]
    [InlineData("UCFDocument", "UCFMember", "Document", "Member")]
    [InlineData("UCFElementType", "UCFMember", "Element", "Member")]
    public async Task MismatchedMediaOrMemberComposition_ReportsDiagnosticAsync(
            string sourceAttribute,
            string targetAttribute,
            string sourceKind,
            string targetKind) {
        // Arrange
        var source = Source($$"""
                using Shorthand.UmbracoCodeFirst.Attributes;
                [{{sourceAttribute}}("source")]
                [UCFComposite(typeof(Target))]
                public partial class Source;
                [{{targetAttribute}}("target")]
                public partial class Target;
                """);

        // Act & Assert
        await VerifyCS.VerifyAnalyzerAsync(
            source,
            VerifyCS.Diagnostic(CodeFirstDiagnosticIds.IncompatibleCompositionType)
                .WithSpan(3, 2, 3, 30)
                .WithArguments("Source", sourceKind, "Target", targetKind));
    }

    [Theory]
    [InlineData("UCFMedia")]
    [InlineData("UCFMember")]
    public async Task MatchingMediaOrMemberComposition_DoesNotReportDiagnosticAsync(string attribute) {
        // Arrange
        var source = Source($$"""
                using Shorthand.UmbracoCodeFirst.Attributes;
                [{{attribute}}("base")]
                public partial class Base;
                [{{attribute}}("derived")]
                [UCFComposite(typeof(Base))]
                public partial class Derived;
                """);

        // Act & Assert
        await VerifyCS.VerifyAnalyzerAsync(
            source);
    }
}
