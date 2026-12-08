using VerifyCS = Shorthand.UmbracoCodeFirst.Analyzers.Tests.RoslynUtils.CSharpAnalyzerVerifier<Shorthand.UmbracoCodeFirst.Analyzers.MandatoryMessageWithoutMandatoryAnalyzer>;

namespace Shorthand.UmbracoCodeFirst.Analyzers.Tests;

public class MandatoryMessageWithoutMandatoryAnalyzerTests : AnalyzerTestBase {
    [Fact]
    public async Task MandatoryMessageWithoutMandatory_ReportsDiagnosticAsync() {
        // Arrange
        var source = Source("""
                using Shorthand.UmbracoCodeFirst.Attributes;
                [UCFDocument("Article")]
                public partial class Article {
                    [UCFProperty("Title", "text", [|MandatoryMessage = "Enter a title"|])]
                    public string? Title { get; }
                }
                """);

        // Act & Assert
        await VerifyCS.VerifyAnalyzerAsync(source);
    }

    [Fact]
    public async Task MandatoryMessageWithMandatoryFalse_ReportsDiagnosticAsync() {
        // Arrange
        var source = Source("""
                using Shorthand.UmbracoCodeFirst.Attributes;
                [UCFDocument("Article")]
                public partial class Article {
                    [UCFProperty("Title", "text", Mandatory = false, [|MandatoryMessage = "Enter a title"|])]
                    public string? Title { get; }
                }
                """);

        // Act & Assert
        await VerifyCS.VerifyAnalyzerAsync(source);
    }

    [Fact]
    public async Task MandatoryMessageWithMandatory_DoesNotReportDiagnosticAsync() {
        // Arrange
        var source = Source("""
                using Shorthand.UmbracoCodeFirst.Attributes;
                [UCFDocument("Article")]
                public partial class Article {
                    [UCFProperty("Title", "text", Mandatory = true, MandatoryMessage = "Enter a title")]
                    public string? Title { get; }
                }
                """);

        // Act & Assert
        await VerifyCS.VerifyAnalyzerAsync(source);
    }

    [Fact]
    public async Task MemberPropertyMandatoryMessageWithoutMandatory_ReportsDiagnosticAsync() {
        // Arrange
        var source = Source("""
                using Shorthand.UmbracoCodeFirst.Attributes;
                [UCFMember("Profile")]
                public partial class Profile {
                    [UCFMemberProperty("Nickname", "text", [|MandatoryMessage = "Enter a nickname"|])]
                    public string? Nickname { get; }
                    [UCFMemberProperty("Display name", "text", Mandatory = true, MandatoryMessage = "Enter a display name")]
                    public string? DisplayName { get; }
                }
                """);

        // Act & Assert
        await VerifyCS.VerifyAnalyzerAsync(source);
    }
}
