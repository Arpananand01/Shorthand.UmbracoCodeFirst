using VerifyCS = Shorthand.UmbracoCodeFirst.Analyzers.Tests.RoslynUtils.CSharpAnalyzerVerifier<Shorthand.UmbracoCodeFirst.Analyzers.IncompatibleEditorTypeAnalyzer>;

namespace Shorthand.UmbracoCodeFirst.Analyzers.Tests;

public class IncompatibleEditorTypeAnalyzerTests : AnalyzerTestBase {
    [Fact]
    public async Task StringEnumerableInterface_IsCompatibleWithStringCollectionEditorAsync() {
        // Arrange
        const string metadata = """
            {"editors":[{"alias":"Umbraco.Tags","returnType":"System.Collections.Generic.IEnumerable<string>"}]}
            """;
        var source = Source("""
            using Shorthand.UmbracoCodeFirst.Attributes;
            [UCFDataType("tags", "Umbraco.Tags")]
            public partial class TagsEditor;
            [UCFDocument("Article", Alias = "article")]
            public partial class Article {
                [UCFProperty("tags", "tags")]
                public System.Collections.Generic.IEnumerable<string> Tags { get; } = null!;
            }
            """);

        // Act & Assert
        await VerifyCS.VerifyAnalyzerAsync(source, [("umbraco-property-editors.json", metadata)]);
    }

    [Theory]
    [InlineData("System.Collections.Generic.IEnumerable<object>", false)]
    [InlineData("System.Collections.Generic.IReadOnlyList<object>", false)]
    [InlineData("object[]", false)]
    [InlineData("int", true)]
    [InlineData("string", true)]
    public async Task UmbracoEnumerableReturnType_RequiresEnumerablePropertyAsync(string propertyType, bool reports) {
        // Arrange
        const string metadata = """
            {"editors":[{"alias":"Umbraco.DocumentPicker.Multiple","returnType":"System.Collections.Generic.IEnumerable<Umbraco.Cms.Core.Models.PublishedContent.IPublishedContent>"}]}
            """;
        var propertyName = reports ? "[|Related|]" : "Related";
        var source = Source($$"""
            using Shorthand.UmbracoCodeFirst.Attributes;
            [UCFDataType("related", "Umbraco.DocumentPicker.Multiple")]
            public partial class RelatedPicker;
            [UCFDocument("Article", Alias = "article")]
            public partial class Article {
                [UCFProperty("related", "related")]
                public {{propertyType}} {{propertyName}} { get; } = default!;
            }
            """);

        // Act & Assert
        await VerifyCS.VerifyAnalyzerAsync(source, [("umbraco-property-editors.json", metadata)]);
    }

    [Fact]
    public async Task KnownEditorAndCompatiblePropertyType_DoesNotReportDiagnosticAsync() {
        // Arrange
        var source = Source("""
                using Shorthand.UmbracoCodeFirst.Attributes;
                [UCFDataType("textEditor", "Umbraco.TextBox")]
                public partial class TextEditor;
                [UCFDocument("Article", Alias = "article")]
                public partial class Article {
                    [UCFProperty("title", "textEditor")]
                    public string Title { get; } = null!;
                }
                """);

        // Act & Assert
        await VerifyCS.VerifyAnalyzerAsync(
            source,
            [("umbraco-property-editors.json", EditorMetadata)]);
    }

    [Fact]
    public async Task IncompatibleEditorPropertyType_ReportsDiagnosticAsync() {
        // Arrange
        var source = Source("""
                using Shorthand.UmbracoCodeFirst.Attributes;
                [UCFDataType("textEditor", "Umbraco.TextBox")]
                public partial class TextEditor;
                [UCFDocument("Article", Alias = "article")]
                public partial class Article {
                    [UCFProperty("title", "textEditor")]
                    public int [|Title|] { get; }
                }
                """);

        // Act & Assert
        await VerifyCS.VerifyAnalyzerAsync(
            source,
            [("umbraco-property-editors.json", EditorMetadata)]);
    }

    private const string _htmlEncodedStringMetadata = """
        {"editors":[
            {"alias":"Umbraco.RichText","returnType":"Umbraco.Cms.Core.Strings.IHtmlEncodedString"},
            {"alias":"Umbraco.MarkdownEditor","returnType":"Umbraco.Cms.Core.Strings.IHtmlEncodedString"}
        ]}
        """;

    private const string _htmlEncodedStringStubs = """

        namespace Umbraco.Cms.Core.Strings {
            public interface IHtmlEncodedString { }
            public class HtmlEncodedString : IHtmlEncodedString { }
        }
        """;

    [Theory]
    [InlineData("Umbraco.RichText", "Umbraco.Cms.Core.Strings.IHtmlEncodedString?", false)]
    [InlineData("Umbraco.MarkdownEditor", "Umbraco.Cms.Core.Strings.IHtmlEncodedString?", false)]
    [InlineData("Umbraco.RichText", "Umbraco.Cms.Core.Strings.HtmlEncodedString?", false)]
    [InlineData("Umbraco.RichText", "object?", false)]
    [InlineData("Umbraco.RichText", "string?", true)]
    [InlineData("Umbraco.MarkdownEditor", "string?", true)]
    [InlineData("Umbraco.RichText", "int", true)]
    public async Task UmbracoReturnType_RequiresMatchingPropertyTypeAsync(string editorAlias, string propertyType, bool reports) {
        // Arrange
        var propertyName = reports ? "[|Text|]" : "Text";
        var source = SourceWithAppended($$"""
            #nullable enable
            using Shorthand.UmbracoCodeFirst.Attributes;
            [UCFDataType("text", "{{editorAlias}}")]
            public partial class TextEditor;
            [UCFDocument("Article", Alias = "article")]
            public partial class Article {
                [UCFProperty("text", "text")]
                public {{propertyType}} {{propertyName}} { get; }
            }
            """, _htmlEncodedStringStubs);

        // Act & Assert
        await VerifyCS.VerifyAnalyzerAsync(source, [("umbraco-property-editors.json", _htmlEncodedStringMetadata)]);
    }

    // Uses the embedded catalog, so these check the catalog's Umbraco 19 value converter types.
    [Theory]
    [InlineData("Umbraco.DropDown.Flexible", "System.Collections.Generic.IEnumerable<string>", false)]
    [InlineData("Umbraco.DropDown.Flexible", "string", true)]
    [InlineData("Umbraco.ColorPicker", "Umbraco.Cms.Core.PropertyEditors.ValueConverters.ColorPickerValueConverter.PickedColor", false)]
    [InlineData("Umbraco.ColorPicker", "object", false)]
    [InlineData("Umbraco.ColorPicker", "string", true)]
    [InlineData("Umbraco.EntityDataPicker", "Umbraco.Cms.Core.Models.EntityDataPickerValue", false)]
    [InlineData("Umbraco.EntityDataPicker", "string", true)]
    [InlineData("Umbraco.UserPicker", "Umbraco.Cms.Core.Models.PublishedContent.IPublishedContent", false)]
    [InlineData("Umbraco.UserPicker", "string", false)]
    [InlineData("Umbraco.ListView", "System.Collections.Generic.IEnumerable<Umbraco.Cms.Core.Models.PublishedContent.IPublishedContent>", false)]
    [InlineData("Umbraco.ListView", "int", false)]
    public async Task CatalogReturnType_Umbraco19Editor_MatchesValueConverterTypeAsync(string editorAlias, string propertyType, bool reports) {
        // Arrange
        var propertyName = reports ? "[|Value|]" : "Value";
        var source = SourceWithAppended($$"""
            using Shorthand.UmbracoCodeFirst.Attributes;
            [UCFDataType("value", "{{editorAlias}}")]
            public partial class ValueEditor;
            [UCFDocument("Article", Alias = "article")]
            public partial class Article {
                [UCFProperty("value", "value")]
                public {{propertyType}} {{propertyName}} { get; } = default!;
            }
            """, """

            namespace Umbraco.Cms.Core.Models { public class EntityDataPickerValue { } }
            namespace Umbraco.Cms.Core.Models.PublishedContent { public interface IPublishedContent { } }
            namespace Umbraco.Cms.Core.PropertyEditors.ValueConverters {
                public class ColorPickerValueConverter { public class PickedColor { } }
            }
            """);

        // Act & Assert
        await VerifyCS.VerifyAnalyzerAsync(source);
    }

    [Theory]
    [InlineData("Umbraco.Cms.Core.Models.Blocks.BlockListModel", false)]
    [InlineData("System.Collections.Generic.IEnumerable<Umbraco.Cms.Core.Models.Blocks.BlockListItem>", false)]
    [InlineData("Umbraco.Cms.Core.Models.Blocks.BlockListItem", true)]
    public async Task UmbracoReturnType_AcceptsBaseTypesOfEditorTypeAsync(string propertyType, bool reports) {
        // Arrange
        const string metadata = """
            {"editors":[{"alias":"Umbraco.BlockList","returnType":"Umbraco.Cms.Core.Models.Blocks.BlockListModel"}]}
            """;
        var propertyName = reports ? "[|Blocks|]" : "Blocks";
        var source = SourceWithAppended($$"""
            using Shorthand.UmbracoCodeFirst.Attributes;
            [UCFDataType("blocks", "Umbraco.BlockList")]
            public partial class BlocksEditor;
            [UCFDocument("Article", Alias = "article")]
            public partial class Article {
                [UCFProperty("blocks", "blocks")]
                public {{propertyType}} {{propertyName}} { get; } = default!;
            }
            """, """

            namespace Umbraco.Cms.Core.Models.Blocks {
                public class BlockListItem { }
                public class BlockListModel : System.Collections.Generic.List<BlockListItem> { }
            }
            """);

        // Act & Assert
        await VerifyCS.VerifyAnalyzerAsync(source, [("umbraco-property-editors.json", metadata)]);
    }
}
