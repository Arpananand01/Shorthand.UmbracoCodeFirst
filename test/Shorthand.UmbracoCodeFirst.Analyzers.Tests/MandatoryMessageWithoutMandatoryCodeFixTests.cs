using VerifyFixCS = Shorthand.UmbracoCodeFirst.Analyzers.Tests.RoslynUtils.CSharpCodeFixVerifier<Shorthand.UmbracoCodeFirst.Analyzers.MandatoryMessageWithoutMandatoryAnalyzer, Shorthand.UmbracoCodeFirst.Analyzers.MandatoryMessageWithoutMandatoryCodeFixProvider>;

namespace Shorthand.UmbracoCodeFirst.Analyzers.Tests;

public class MandatoryMessageWithoutMandatoryCodeFixTests : AnalyzerTestBase {
    [Fact]
    public async Task SetMandatory_MandatoryMissing_AddsMandatoryBeforeMessageAsync() {
        // Arrange
        var source = Source("""
            using Shorthand.UmbracoCodeFirst.Attributes;
            [UCFDocument("Article")]
            public partial class Article {
                [UCFProperty("Title", "text", [|MandatoryMessage = "Required"|])]
                public string? Title { get; }
            }
            """);
        var fixedSource = Source("""
            using Shorthand.UmbracoCodeFirst.Attributes;
            [UCFDocument("Article")]
            public partial class Article {
                [UCFProperty("Title", "text", Mandatory = true, MandatoryMessage = "Required")]
                public string? Title { get; }
            }
            """);

        // Act & Assert
        await VerifyFixCS.VerifyCodeFixAsync(
            source, fixedSource, MandatoryMessageWithoutMandatoryCodeFixProvider.SetMandatoryKey);
    }

    [Fact]
    public async Task SetMandatory_MandatoryFalse_ReplacesValueAsync() {
        // Arrange
        var source = Source("""
            using Shorthand.UmbracoCodeFirst.Attributes;
            [UCFDocument("Article")]
            public partial class Article {
                [UCFProperty("Title", "text", Mandatory = false, [|MandatoryMessage = "Required"|])]
                public string? Title { get; }
            }
            """);
        var fixedSource = Source("""
            using Shorthand.UmbracoCodeFirst.Attributes;
            [UCFDocument("Article")]
            public partial class Article {
                [UCFProperty("Title", "text", Mandatory = true, MandatoryMessage = "Required")]
                public string? Title { get; }
            }
            """);

        // Act & Assert
        await VerifyFixCS.VerifyCodeFixAsync(
            source, fixedSource, MandatoryMessageWithoutMandatoryCodeFixProvider.SetMandatoryKey);
    }

    [Fact]
    public async Task RemoveMessage_MessageWithoutMandatory_RemovesArgumentAsync() {
        // Arrange
        var source = Source("""
            using Shorthand.UmbracoCodeFirst.Attributes;
            [UCFDocument("Article")]
            public partial class Article {
                [UCFProperty("Title", "text", [|MandatoryMessage = "Required"|])]
                public string? Title { get; }
            }
            """);
        var fixedSource = Source("""
            using Shorthand.UmbracoCodeFirst.Attributes;
            [UCFDocument("Article")]
            public partial class Article {
                [UCFProperty("Title", "text")]
                public string? Title { get; }
            }
            """);

        // Act & Assert
        await VerifyFixCS.VerifyCodeFixAsync(
            source, fixedSource, MandatoryMessageWithoutMandatoryCodeFixProvider.RemoveMessageKey);
    }

    [Fact]
    public async Task SetMandatory_TwoProperties_FixAllUpdatesBothAsync() {
        // Arrange
        var source = Source("""
            using Shorthand.UmbracoCodeFirst.Attributes;
            [UCFDocument("Article")]
            public partial class Article {
                [UCFProperty("Title", "text", [|MandatoryMessage = "Required"|])]
                public string? Title { get; }
                [UCFMemberProperty("Summary", "text", [|MandatoryMessage = "Required"|])]
                public string? Summary { get; }
            }
            """);
        var fixedSource = Source("""
            using Shorthand.UmbracoCodeFirst.Attributes;
            [UCFDocument("Article")]
            public partial class Article {
                [UCFProperty("Title", "text", Mandatory = true, MandatoryMessage = "Required")]
                public string? Title { get; }
                [UCFMemberProperty("Summary", "text", Mandatory = true, MandatoryMessage = "Required")]
                public string? Summary { get; }
            }
            """);

        // Act & Assert
        await VerifyFixCS.VerifyCodeFixAsync(
            source, fixedSource, MandatoryMessageWithoutMandatoryCodeFixProvider.SetMandatoryKey, numberOfIterations: 1);
    }
}
