using VerifyCS = Shorthand.UmbracoCodeFirst.Analyzers.Tests.RoslynUtils.CSharpAnalyzerVerifier<Shorthand.UmbracoCodeFirst.Analyzers.InvalidHistoryCleanupAnalyzer>;
using VerifyFixCS = Shorthand.UmbracoCodeFirst.Analyzers.Tests.RoslynUtils.CSharpCodeFixVerifier<Shorthand.UmbracoCodeFirst.Analyzers.InvalidHistoryCleanupAnalyzer, Shorthand.UmbracoCodeFirst.Analyzers.InvalidHistoryCleanupCodeFixProvider>;

namespace Shorthand.UmbracoCodeFirst.Analyzers.Tests;

public class InvalidHistoryCleanupAnalyzerTests : AnalyzerTestBase {
    [Theory]
    [InlineData("UCFDocument(\"Page\")")]
    [InlineData("UCFElementType(\"Block\")")]
    public async Task Analyze_ValidSettingsOnDocumentOrElement_ReportsNothingAsync(string typeAttribute) {
        // Arrange
        var source = Source($$"""
            using Shorthand.UmbracoCodeFirst.Attributes;
            [{{typeAttribute}}]
            [UCFHistoryCleanup(KeepAllVersionsNewerThanDays = 7, KeepLatestVersionPerDayForDays = 90)]
            public partial class Page;
            [UCFDocument("Archive")]
            [UCFHistoryCleanup(PreventCleanup = true)]
            public partial class Archive;
            """);

        // Act & Assert
        await VerifyCS.VerifyAnalyzerAsync(source);
    }

    [Theory]
    [InlineData("[UCFMedia(\"Image\")]")]
    [InlineData("[UCFMember(\"Profile\")]")]
    [InlineData("")]
    public async Task Analyze_NotDocumentOrElement_ReportsAttributeAsync(string typeAttribute) {
        // Arrange
        var source = Source($$"""
            using Shorthand.UmbracoCodeFirst.Attributes;
            {{typeAttribute}}
            [{|#0:UCFHistoryCleanup(PreventCleanup = true)|}]
            public partial class Item;
            """);

        // Act & Assert
        await VerifyCS.VerifyAnalyzerAsync(
            source,
            VerifyCS.Diagnostic(CodeFirstDiagnosticIds.InvalidHistoryCleanup)
                .WithLocation(0)
                .WithArguments("Item", "is only supported on a UCFDocument or UCFElementType"));
    }

    [Fact]
    public async Task Analyze_PreventCleanupWithDays_ReportsEachDayArgumentAsync() {
        // Arrange
        var source = Source("""
            using Shorthand.UmbracoCodeFirst.Attributes;
            [UCFDocument("Page")]
            [UCFHistoryCleanup(PreventCleanup = true, {|#0:KeepAllVersionsNewerThanDays = 7|}, {|#1:KeepLatestVersionPerDayForDays = 90|})]
            public partial class Page;
            """);

        // Act & Assert
        await VerifyCS.VerifyAnalyzerAsync(
            source,
            VerifyCS.Diagnostic(CodeFirstDiagnosticIds.InvalidHistoryCleanup).WithLocation(0)
                .WithArguments("Page", "sets KeepAllVersionsNewerThanDays together with PreventCleanup, so the value is ignored"),
            VerifyCS.Diagnostic(CodeFirstDiagnosticIds.InvalidHistoryCleanup).WithLocation(1)
                .WithArguments("Page", "sets KeepLatestVersionPerDayForDays together with PreventCleanup, so the value is ignored"));
    }

    [Fact]
    public async Task Analyze_NegativeDays_ReportsArgumentAsync() {
        // Arrange
        var source = Source("""
            using Shorthand.UmbracoCodeFirst.Attributes;
            [UCFDocument("Page")]
            [UCFHistoryCleanup({|#0:KeepAllVersionsNewerThanDays = -1|}, KeepLatestVersionPerDayForDays = 0)]
            public partial class Page;
            """);

        // Act & Assert
        await VerifyCS.VerifyAnalyzerAsync(
            source,
            VerifyCS.Diagnostic(CodeFirstDiagnosticIds.InvalidHistoryCleanup).WithLocation(0)
                .WithArguments("Page", "sets a negative KeepAllVersionsNewerThanDays"));
    }

    [Fact]
    public async Task CodeFix_WrongKind_RemovesAttributeAsync() {
        // Arrange
        var source = Source("""
            using Shorthand.UmbracoCodeFirst.Attributes;
            [UCFMedia("Image")]
            [[|UCFHistoryCleanup(PreventCleanup = true)|]]
            public partial class Image;
            """);
        var fixedSource = Source("""
            using Shorthand.UmbracoCodeFirst.Attributes;
            [UCFMedia("Image")]
            public partial class Image;
            """);

        // Act & Assert
        await VerifyFixCS.VerifyCodeFixAsync(source, fixedSource, InvalidHistoryCleanupCodeFixProvider.RemoveAttributeKey);
    }

    [Fact]
    public async Task CodeFix_IgnoredDays_RemovesDayArgumentsAsync() {
        // Arrange
        var source = Source("""
            using Shorthand.UmbracoCodeFirst.Attributes;
            [UCFDocument("Page")]
            [UCFHistoryCleanup(PreventCleanup = true, [|KeepAllVersionsNewerThanDays = 7|], [|KeepLatestVersionPerDayForDays = 90|])]
            public partial class Page;
            """);
        var fixedSource = Source("""
            using Shorthand.UmbracoCodeFirst.Attributes;
            [UCFDocument("Page")]
            [UCFHistoryCleanup(PreventCleanup = true)]
            public partial class Page;
            """);

        // Act & Assert
        await VerifyFixCS.VerifyCodeFixAsync(
            source, fixedSource, InvalidHistoryCleanupCodeFixProvider.RemoveIgnoredDaysKey, numberOfIterations: 1);
    }

    [Fact]
    public async Task CodeFix_NegativeDays_RemovesArgumentAsync() {
        // Arrange
        var source = Source("""
            using Shorthand.UmbracoCodeFirst.Attributes;
            [UCFDocument("Page")]
            [UCFHistoryCleanup([|KeepAllVersionsNewerThanDays = -1|], KeepLatestVersionPerDayForDays = 30)]
            public partial class Page;
            """);
        var fixedSource = Source("""
            using Shorthand.UmbracoCodeFirst.Attributes;
            [UCFDocument("Page")]
            [UCFHistoryCleanup(KeepLatestVersionPerDayForDays = 30)]
            public partial class Page;
            """);

        // Act & Assert
        await VerifyFixCS.VerifyCodeFixAsync(source, fixedSource, InvalidHistoryCleanupCodeFixProvider.RemoveNegativeDaysKey);
    }

    [Fact]
    public async Task CodeFix_IgnoredDays_RemovesPreventCleanupAsync() {
        // Arrange
        var source = Source("""
            using Shorthand.UmbracoCodeFirst.Attributes;
            [UCFDocument("Page")]
            [UCFHistoryCleanup(PreventCleanup = true, [|KeepAllVersionsNewerThanDays = 7|])]
            public partial class Page;
            """);
        var fixedSource = Source("""
            using Shorthand.UmbracoCodeFirst.Attributes;
            [UCFDocument("Page")]
            [UCFHistoryCleanup(KeepAllVersionsNewerThanDays = 7)]
            public partial class Page;
            """);

        // Act & Assert
        await VerifyFixCS.VerifyCodeFixAsync(source, fixedSource, InvalidHistoryCleanupCodeFixProvider.RemovePreventCleanupKey);
    }
}
