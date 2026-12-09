using VerifyFixCS = Shorthand.UmbracoCodeFirst.Analyzers.Tests.RoslynUtils.CSharpCodeFixVerifier<Shorthand.UmbracoCodeFirst.Analyzers.InvalidAliasAnalyzer, Shorthand.UmbracoCodeFirst.Analyzers.InvalidAliasCodeFixProvider>;

namespace Shorthand.UmbracoCodeFirst.Analyzers.Tests;

public class InvalidAliasCodeFixTests : AnalyzerTestBase {
    [Fact]
    public async Task ChangeAlias_InvalidTypeAlias_ReplacesAliasLiteralAsync() {
        // Arrange
        var source = Source("""
            using Shorthand.UmbracoCodeFirst.Attributes;
            [[|UCFDocument("Product", Alias = "product_page!")|]]
            public partial class Product;
            """);
        var fixedSource = Source("""
            using Shorthand.UmbracoCodeFirst.Attributes;
            [UCFDocument("Product", Alias = "productPage")]
            public partial class Product;
            """);

        // Act & Assert
        await VerifyFixCS.VerifyCodeFixAsync(source, fixedSource);
    }

    [Fact]
    public async Task ChangeAlias_InvalidPropertyAlias_ReplacesAliasLiteralAsync() {
        // Arrange
        var source = Source("""
            using Shorthand.UmbracoCodeFirst.Attributes;
            [UCFDocument("Article")]
            public partial class Article {
                [[|UCFProperty("Title", "text", Alias = "page_title")|]]
                public string? Title { get; }
            }
            """);
        var fixedSource = Source("""
            using Shorthand.UmbracoCodeFirst.Attributes;
            [UCFDocument("Article")]
            public partial class Article {
                [UCFProperty("Title", "text", Alias = "pageTitle")]
                public string? Title { get; }
            }
            """);

        // Act & Assert
        await VerifyFixCS.VerifyCodeFixAsync(source, fixedSource);
    }

    [Fact]
    public async Task ChangeAlias_InvalidTabAndGroupAliases_ReplacesAliasLiteralsAsync() {
        // Arrange
        var source = Source("""
            using Shorthand.UmbracoCodeFirst.Attributes;
            [UCFDocument("Article")]
            public partial class Article {
                [[|UCFTab("Content", Alias = "main_content")|]]
                [[|UCFGroup("Details", 10, Alias = "page_details")|]]
                [UCFProperty("Title", "text")]
                public string? Title { get; }
            }
            """);
        var fixedSource = Source("""
            using Shorthand.UmbracoCodeFirst.Attributes;
            [UCFDocument("Article")]
            public partial class Article {
                [UCFTab("Content", Alias = "mainContent")]
                [UCFGroup("Details", 10, Alias = "pageDetails")]
                [UCFProperty("Title", "text")]
                public string? Title { get; }
            }
            """);

        // Act & Assert
        await VerifyFixCS.VerifyCodeFixAsync(source, fixedSource);
    }

    [Fact]
    public async Task ChangeAlias_AliasFromConstant_DoesNotOfferFixAsync() {
        // Arrange
        var source = Source("""
            using Shorthand.UmbracoCodeFirst.Attributes;
            public static class Aliases { public const string Product = "product_page!"; }
            [[|UCFDocument("Product", Alias = Aliases.Product)|]]
            public partial class Product;
            """);

        // Act & Assert
        await VerifyFixCS.VerifyCodeFixAsync(source, source);
    }
}
