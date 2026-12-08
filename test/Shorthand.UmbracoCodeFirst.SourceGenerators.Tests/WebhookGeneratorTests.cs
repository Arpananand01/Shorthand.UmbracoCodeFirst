using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Shorthand.UmbracoCodeFirst.Attributes;

namespace Shorthand.UmbracoCodeFirst.SourceGenerators.Tests;

public class WebhookGeneratorTests {
    [Fact]
    public void Generate_WebhookClasses_EmitsRegistryEntriesWithResolvedContentTypes() {
        // Arrange
        const string source = """
            using Shorthand.UmbracoCodeFirst.Attributes;
            using Shorthand.UmbracoCodeFirst.Metadata;
            namespace Site {
                [UCFDocument("Blog Post", Alias = "article")]
                public partial class BlogPost;

                [UCFMedia("Photo")]
                public partial class Photo;

                [UCFWebhook(
                    "Search index",
                    Description = "Reindexes posts",
                    Events = [UmbracoWebhookEvents.ContentPublish, UmbracoWebhookEvents.ContentUnpublish],
                    ContentTypes = [typeof(BlogPost)])]
                public partial class SearchIndexWebhook;

                [UCFWebhook("Media saved", Alias = "mediaHook", Events = [UmbracoWebhookEvents.MediaSave], ContentTypes = [typeof(Photo)], Enabled = false)]
                public partial class MediaWebhook;
            }
            """;

        // Act
        var (driver, diagnostics) = Generate(Compilation(source));
        var registry = GetSource(driver, "CodeFirstRegistry.g.cs");

        // Assert
        diagnostics.ShouldBeEmpty();
        registry.ShouldContain("2 Webhooks");
        registry.ShouldContainCode("""
                    Kind: global::Shorthand.UmbracoCodeFirst.Metadata.CodeFirstDefinitionKind.Webhook,
                    Alias: "searchIndex",
                    Name: "Search index",
                    EditorAlias: null,
                    Properties: [],
                    Webhook: new global::Shorthand.UmbracoCodeFirst.Metadata.CodeFirstWebhookSettings(
                        Description: "Reindexes posts",
                        Events: ["Umbraco.ContentPublish", "Umbraco.ContentUnpublish"],
                        ContentTypeAliases: ["article"])),
            """);
        registry.ShouldContainCode("""
                    Alias: "mediaHook",
                    Name: "Media saved",
                    EditorAlias: null,
                    Properties: [],
                    Webhook: new global::Shorthand.UmbracoCodeFirst.Metadata.CodeFirstWebhookSettings(
                        Description: null,
                        Events: ["Umbraco.MediaSave"],
                        ContentTypeAliases: ["photo"],
                        Enabled: false)),
            """);
    }

    [Fact]
    public void Generate_CustomEventAlias_IsAcceptedWithoutDiagnostics() {
        // Arrange
        const string source = """
            using Shorthand.UmbracoCodeFirst.Attributes;
            [UCFWebhook("Orders", Events = ["MyCompany.OrderPlaced"])]
            public partial class OrdersWebhook;
            """;

        // Act
        var (driver, diagnostics) = Generate(Compilation(source));

        // Assert
        diagnostics.ShouldBeEmpty();
        GetSource(driver, "CodeFirstRegistry.g.cs").ShouldContain("""Events: ["MyCompany.OrderPlaced"],""");
    }

    [Theory]
    [InlineData("""
        [UCFWebhook("Search")] public partial class Search;
        """, "set Events to at least one event")]
    [InlineData("""
        [UCFWebhook("Search", Events = [])] public partial class Search;
        """, "set Events to at least one event")]
    [InlineData("""
        [UCFWebhook("Search", Alias = "search:index", Events = [UmbracoWebhookEvents.ContentPublish])] public partial class Search;
        """, "alias 'search:index' must start with a letter or digit")]
    [InlineData("""
        [UCFWebhook("Search", Events = [UmbracoWebhookEvents.ContentPublish])] public partial class Search;
        [UCFWebhook("Other", Alias = "SEARCH", Events = [UmbracoWebhookEvents.ContentPublish])] public partial class Other;
        """, "is declared by more than one webhook")]
    [InlineData("""
        [UCFWebhook("Search", Events = [UmbracoWebhookEvents.ContentPublish])]
        [UCFLanguage("sv-SE")]
        public partial class Search;
        """, "a webhook class cannot also declare")]
    [InlineData("""
        [UCFWebhook("Search", Events = [UmbracoWebhookEvents.ContentPublish, UmbracoWebhookEvents.MediaSave])] public partial class Search;
        """, "its events mix the event types Content, Media")]
    [InlineData("""
        public class NotAType;
        [UCFWebhook("Search", Events = [UmbracoWebhookEvents.ContentPublish], ContentTypes = [typeof(NotAType)])] public partial class Search;
        """, "ContentTypes entry 'NotAType' must be a partial class")]
    [InlineData("""
        [UCFDocument("Page")] public partial class Page;
        [UCFWebhook("Search", Events = [UmbracoWebhookEvents.ContentMoved], ContentTypes = [typeof(Page)])] public partial class Search;
        """, "ContentTypes cannot be combined with Umbraco.ContentMoved")]
    [InlineData("""
        [UCFMedia("Photo")] public partial class Photo;
        [UCFWebhook("Search", Events = [UmbracoWebhookEvents.ContentPublish], ContentTypes = [typeof(Photo)])] public partial class Search;
        """, "'Photo' is a media type; content events can only be limited to")]
    [InlineData("""
        [UCFDocument("Page")] public partial class Page;
        [UCFWebhook("Search", Events = [UmbracoWebhookEvents.MediaSave], ContentTypes = [typeof(Page)])] public partial class Search;
        """, "'Page' is not a media type")]
    public void Generate_InvalidWebhooks_ReportsUCF133(string declarations, string expectedMessage) {
        // Arrange
        var source = "using Shorthand.UmbracoCodeFirst.Attributes;\nusing Shorthand.UmbracoCodeFirst.Metadata;\n" + declarations;

        // Act
        var (_, diagnostics) = Generate(Compilation(source));

        // Assert
        diagnostics.ShouldContain(diagnostic => diagnostic.Id == "UCF133"
            && diagnostic.GetMessage().Contains(expectedMessage, StringComparison.Ordinal));
    }

    private static string GetSource(GeneratorDriver driver, string hintName) =>
        driver.GetRunResult().Results
            .SelectMany(result => result.GeneratedSources)
            .Single(source => source.HintName == hintName)
            .SourceText.ToString();

    private static CSharpCompilation Compilation(string source) =>
        CSharpCompilation.Create(
            "WebhookTests",
            [CSharpSyntaxTree.ParseText(source, cancellationToken: TestContext.Current.CancellationToken)],
            ((string)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")!)
                .Split(Path.PathSeparator)
                .Append(typeof(UCFWebhookAttribute).Assembly.Location)
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .Select(path => MetadataReference.CreateFromFile(path)),
            new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary, nullableContextOptions: NullableContextOptions.Enable));

    private static (GeneratorDriver Driver, ImmutableArray<Diagnostic> Diagnostics) Generate(Compilation compilation) {
        GeneratorDriver driver = CSharpGeneratorDriver.Create(new CodeFirstRegistryGenerator().AsSourceGenerator());
        driver = driver.RunGeneratorsAndUpdateCompilation(
            compilation, out _, out var diagnostics, TestContext.Current.CancellationToken);
        return (driver, diagnostics);
    }
}
