using VerifyFixCS = Shorthand.UmbracoCodeFirst.Analyzers.Tests.RoslynUtils.CSharpCodeFixVerifier<Shorthand.UmbracoCodeFirst.Analyzers.IncompatibleEditorTypeAnalyzer, Shorthand.UmbracoCodeFirst.Analyzers.IncompatibleEditorTypeCodeFixProvider>;

namespace Shorthand.UmbracoCodeFirst.Analyzers.Tests;

public class IncompatibleEditorTypeCodeFixTests : AnalyzerTestBase {
    private const string _integerMetadata = """
        {"editors":[{"alias":"Umbraco.Integer","returnType":"int"}]}
        """;

    private const string _linksMetadata = """
        {"editors":[{"alias":"Umbraco.Links","returnType":"System.Collections.Generic.IEnumerable<Umbraco.Cms.Core.Models.Link>"}]}
        """;

    [Theory]
    [InlineData("string?", "int?")]
    [InlineData("string", "int")]
    public async Task ChangeType_KeywordReturnType_KeepsNullabilityAsync(string originalType, string fixedType) {
        // Arrange
        var source = Source($$"""
            using Shorthand.UmbracoCodeFirst.Attributes;
            [UCFDataType("count", "Umbraco.Integer")]
            public partial class CountEditor;
            [UCFDocument("Article")]
            public partial class Article {
                [UCFProperty("Count", "count")]
                public {{originalType}} [|Count|] { get; }
            }
            """);
        var fixedSource = Source($$"""
            using Shorthand.UmbracoCodeFirst.Attributes;
            [UCFDataType("count", "Umbraco.Integer")]
            public partial class CountEditor;
            [UCFDocument("Article")]
            public partial class Article {
                [UCFProperty("Count", "count")]
                public {{fixedType}} Count { get; }
            }
            """);

        // Act & Assert
        await VerifyFixCS.VerifyCodeFixAsync(
            source,
            fixedSource,
            nameof(IncompatibleEditorTypeCodeFixProvider),
            [("umbraco-property-editors.json", _integerMetadata)]);
    }

    [Fact]
    public async Task ChangeType_UmbracoEnumerableReturnType_UsesSimplifiedNameAsync() {
        // Arrange
        var source = SourceWithAppended("""
            #nullable enable
            using System.Collections.Generic;
            using Shorthand.UmbracoCodeFirst.Attributes;
            using Umbraco.Cms.Core.Models;
            [UCFDataType("links", "Umbraco.Links")]
            public partial class LinksEditor;
            [UCFDocument("Article")]
            public partial class Article {
                [UCFProperty("Links", "links")]
                public string? [|Links|] { get; }
            }
            """, """

            namespace Umbraco.Cms.Core.Models { public class Link; }
            """);
        var fixedSource = SourceWithAppended("""
            #nullable enable
            using System.Collections.Generic;
            using Shorthand.UmbracoCodeFirst.Attributes;
            using Umbraco.Cms.Core.Models;
            [UCFDataType("links", "Umbraco.Links")]
            public partial class LinksEditor;
            [UCFDocument("Article")]
            public partial class Article {
                [UCFProperty("Links", "links")]
                public IEnumerable<Link>? Links { get; }
            }
            """, """

            namespace Umbraco.Cms.Core.Models { public class Link; }
            """);

        // Act & Assert
        await VerifyFixCS.VerifyCodeFixAsync(
            source,
            fixedSource,
            nameof(IncompatibleEditorTypeCodeFixProvider),
            [("umbraco-property-editors.json", _linksMetadata)]);
    }

    [Fact]
    public async Task ChangeType_ReturnTypeNotInCompilation_OffersNoFixAsync() {
        // Arrange
        var source = Source("""
            using Shorthand.UmbracoCodeFirst.Attributes;
            [UCFDataType("links", "Umbraco.Links")]
            public partial class LinksEditor;
            [UCFDocument("Article")]
            public partial class Article {
                [UCFProperty("Links", "links")]
                public string? [|Links|] { get; }
            }
            """);

        // Act & Assert
        await VerifyFixCS.VerifyNoCodeFixAsync(source, additionalFiles: [("umbraco-property-editors.json", _linksMetadata)]);
    }

    private const string _pickerStubs = """

        namespace Umbraco.Cms.Core.Models {
            public class MediaWithCrops { }
        }
        namespace Umbraco.Cms.Core.Models.PublishedContent {
            public interface IPublishedContent { }
        }
        namespace Umbraco.Cms.Core.PropertyEditors.ValueConverters {
            public class ColorPickerValueConverter { public class PickedColor { } }
        }
        namespace Shorthand.UmbracoCodeFirst.Attributes {
            public sealed class UCFDataTypeAttribute : System.Attribute {
                public UCFDataTypeAttribute(string name, System.Type editor) { }
                public UCFDataTypeAttribute(string name, System.Type editor, System.Type configurationType) { }
                public string Alias { get; set; }
                public string ConfigurationJson { get; set; }
            }
            public sealed class UCFPropertyAttribute(string name, string dataTypeAlias) : System.Attribute;
        }
        namespace Shorthand.UmbracoCodeFirst.PropertyEditors {
            public static class UmbracoEditors {
                public static class ColorPicker { public const string Alias = "Umbraco.ColorPicker"; }
                public static class MediaPicker { public const string Alias = "Umbraco.MediaPicker3"; }
                public static class ContentPicker {
                    public const string Alias = "Umbraco.MultiNodeTreePicker";
                    public class Configuration { public int? MaxNumber { get; set; } }
                }
            }
        }
        """;

    // The fixes below use the embedded editor catalog.
    [Theory]
    [InlineData("MediaPicker", "", "MediaWithCrops", "IEnumerable<MediaWithCrops>")]
    [InlineData("MediaPicker", ", ConfigurationJson = \"{\\\"multiple\\\":false}\"", "MediaWithCrops", "IEnumerable<MediaWithCrops>")]
    [InlineData("ColorPicker", "", "string", "ColorPickerValueConverter.PickedColor")]
    [InlineData("ContentPicker", "", "IPublishedContent", "IEnumerable<IPublishedContent>")]
    [InlineData("ContentPicker", ", typeof(SingleTreeConfiguration)", "IEnumerable<IPublishedContent>", "IPublishedContent")]
    [InlineData("ContentPicker", ", typeof(UnknownTreeConfiguration)", "string", "IEnumerable<IPublishedContent>")]
    public async Task ChangeType_PickerEditor_UsesTypeImpliedByConfigurationAsync(
        string editor, string configuration, string originalType, string fixedType) {
        // Arrange
        const string template = """
            using System.Collections.Generic;
            using Shorthand.UmbracoCodeFirst.Attributes;
            using Shorthand.UmbracoCodeFirst.PropertyEditors;
            using Umbraco.Cms.Core.Models;
            using Umbraco.Cms.Core.Models.PublishedContent;
            using Umbraco.Cms.Core.PropertyEditors.ValueConverters;
            public class SingleTreeConfiguration : UmbracoEditors.ContentPicker.Configuration {
                public SingleTreeConfiguration() { MaxNumber = 1; }
            }
            public class UnknownTreeConfiguration : UmbracoEditors.ContentPicker.Configuration {
                public UnknownTreeConfiguration() { MaxNumber = System.Environment.ProcessorCount; }
            }
            [UCFDataType("Picker", typeof(UmbracoEditors.EDITOR)CONFIGURATION)]
            public class Picker { }
            public class Page {
                [UCFProperty("Value", "picker")]
                public TYPE NAME { get; } = default!;
            }

            """;
        string Create(string type, string name) => template
            .Replace("EDITOR", editor, StringComparison.Ordinal)
            .Replace("CONFIGURATION", configuration, StringComparison.Ordinal)
            .Replace("TYPE", type, StringComparison.Ordinal)
            .Replace("NAME", name, StringComparison.Ordinal) + _pickerStubs;
        var source = Create(originalType, "[|Value|]");
        var fixedSource = Create(fixedType, "Value");

        // Act & Assert
        await VerifyFixCS.VerifyCodeFixAsync(source, fixedSource, nameof(IncompatibleEditorTypeCodeFixProvider));
    }

    [Fact]
    public async Task ChangeType_RichTextStringProperty_UsesHtmlEncodedStringAsync() {
        // Arrange
        const string metadata = """
            {"editors":[{"alias":"Umbraco.RichText","returnType":"Umbraco.Cms.Core.Strings.IHtmlEncodedString"}]}
            """;
        const string stubs = """

            namespace Umbraco.Cms.Core.Strings { public interface IHtmlEncodedString; }
            """;
        var source = SourceWithAppended("""
            #nullable enable
            using Shorthand.UmbracoCodeFirst.Attributes;
            using Umbraco.Cms.Core.Strings;
            [UCFDataType("richText", "Umbraco.RichText")]
            public partial class RichTextEditor;
            [UCFDocument("Article")]
            public partial class Article {
                [UCFProperty("Body", "richText")]
                public string? [|Body|] { get; }
            }
            """, stubs);
        var fixedSource = SourceWithAppended("""
            #nullable enable
            using Shorthand.UmbracoCodeFirst.Attributes;
            using Umbraco.Cms.Core.Strings;
            [UCFDataType("richText", "Umbraco.RichText")]
            public partial class RichTextEditor;
            [UCFDocument("Article")]
            public partial class Article {
                [UCFProperty("Body", "richText")]
                public IHtmlEncodedString? Body { get; }
            }
            """, stubs);

        // Act & Assert
        await VerifyFixCS.VerifyCodeFixAsync(
            source,
            fixedSource,
            nameof(IncompatibleEditorTypeCodeFixProvider),
            [("umbraco-property-editors.json", metadata)]);
    }
}
