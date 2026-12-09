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

    [Fact]
    public async Task ChangeType_MultipleMediaPicker_UsesEnumerableShapeAsync() {
        // Arrange
        const string metadata = """
            {"editors":[{"alias":"Umbraco.MediaPicker3","returnType":"Umbraco.Cms.Core.Models.MediaWithCrops"}]}
            """;
        const string stubs = """
            namespace Umbraco.Cms.Core.Models {
                public class MediaWithCrops { }
            }
            namespace Shorthand.UmbracoCodeFirst.Attributes {
                public sealed class UCFDataTypeAttribute(string name, System.Type editor) : System.Attribute {
                    public string Alias { get; set; }
                    public string ConfigurationJson { get; set; }
                }
                public sealed class UCFPropertyAttribute(string name, string dataTypeAlias) : System.Attribute;
            }
            public static class MediaPicker { public const string Alias = "Umbraco.MediaPicker3"; }
            """;
        var source = """
            using System.Collections.Generic;
            using Shorthand.UmbracoCodeFirst.Attributes;
            using Umbraco.Cms.Core.Models;
            [UCFDataType("Media Picker", typeof(MediaPicker), ConfigurationJson = "{\"multiple\":true}")]
            public class Picker { public const string Alias = "mediaPicker"; }
            public class Page {
                [UCFProperty("Images", Picker.Alias)]
                public MediaWithCrops [|Images|] { get; } = default!;
            }

            """ + stubs;
        var fixedSource = """
            using System.Collections.Generic;
            using Shorthand.UmbracoCodeFirst.Attributes;
            using Umbraco.Cms.Core.Models;
            [UCFDataType("Media Picker", typeof(MediaPicker), ConfigurationJson = "{\"multiple\":true}")]
            public class Picker { public const string Alias = "mediaPicker"; }
            public class Page {
                [UCFProperty("Images", Picker.Alias)]
                public IEnumerable<MediaWithCrops> Images { get; } = default!;
            }

            """ + stubs;

        // Act & Assert
        await VerifyFixCS.VerifyCodeFixAsync(
            source,
            fixedSource,
            nameof(IncompatibleEditorTypeCodeFixProvider),
            [("umbraco-property-editors.json", metadata)]);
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
