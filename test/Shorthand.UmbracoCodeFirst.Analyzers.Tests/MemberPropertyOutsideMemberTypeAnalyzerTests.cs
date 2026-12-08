using VerifyCS = Shorthand.UmbracoCodeFirst.Analyzers.Tests.RoslynUtils.CSharpAnalyzerVerifier<Shorthand.UmbracoCodeFirst.Analyzers.MemberPropertyOutsideMemberTypeAnalyzer>;

namespace Shorthand.UmbracoCodeFirst.Analyzers.Tests;

public class MemberPropertyOutsideMemberTypeAnalyzerTests : AnalyzerTestBase {
    [Fact]
    public async Task MemberPropertyOutsideMemberType_OnDocumentType_ReportsDiagnosticAsync() {
        // Arrange
        var source = Source("""
                using Shorthand.UmbracoCodeFirst.Attributes;
                [UCFDocument("Article")]
                public partial class Article {
                    [[|UCFMemberProperty("Notes", "text", IsSensitive = true)|]]
                    public string? Notes { get; }
                }
                """);

        // Act & Assert
        await VerifyCS.VerifyAnalyzerAsync(source);
    }

    [Fact]
    public async Task MemberPropertyOutsideMemberType_OnMemberType_ReportsNothingAsync() {
        // Arrange
        var source = Source("""
                using Shorthand.UmbracoCodeFirst.Attributes;
                [UCFMember("Profile")]
                public partial class Profile {
                    [UCFMemberProperty("Notes", "text", IsSensitive = true, MemberCanEdit = true, MemberCanView = true)]
                    public string? Notes { get; }
                    [UCFProperty("Biography", "text")]
                    public string? Biography { get; }
                }
                """);

        // Act & Assert
        await VerifyCS.VerifyAnalyzerAsync(source);
    }

    [Fact]
    public async Task MemberPropertyOutsideMemberType_OutsideContentType_LeavesItToUCF105Async() {
        // Arrange
        var source = Source("""
                using Shorthand.UmbracoCodeFirst.Attributes;
                public partial class Product {
                    [UCFMemberProperty("Notes", "text")]
                    public string? Notes { get; }
                }
                """);

        // Act & Assert
        await VerifyCS.VerifyAnalyzerAsync(source);
    }

    [Fact]
    public async Task MemberPropertyOutsideMemberType_CombinedWithUCFProperty_ReportsDiagnosticAsync() {
        // Arrange
        var source = Source("""
                using Shorthand.UmbracoCodeFirst.Attributes;
                [UCFMember("Profile")]
                public partial class Profile {
                    [UCFProperty("Notes", "text")]
                    [[|UCFMemberProperty("Notes", "text", IsSensitive = true)|]]
                    public string? Notes { get; }
                }
                """);

        // Act & Assert
        await VerifyCS.VerifyAnalyzerAsync(source);
    }
}
