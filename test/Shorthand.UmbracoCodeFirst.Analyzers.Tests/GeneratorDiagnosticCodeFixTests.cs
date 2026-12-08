using Shorthand.UmbracoCodeFirst.Analyzers.Tests.RoslynUtils;

namespace Shorthand.UmbracoCodeFirst.Analyzers.Tests;

public class GeneratorDiagnosticCodeFixTests {
    [Theory]
    [InlineData("", "Variations = \"Culture\"")]
    [InlineData(", Variations = \"Segment\"", "Variations = \"CultureAndSegment\"")]
    public async Task PropertyVariesMoreThanType_WidenType_SetsCoveringVariationsAsync(string typeArguments, string fixedArgument) {
        // Arrange
        var source = $$"""
            using Shorthand.UmbracoCodeFirst.Attributes;
            [UCFDocument("Page"{{typeArguments}})]
            public partial class Page {
                [{|UCF127:UCFProperty("Heading", "text", Variations = "Culture")|}]
                public partial string? Heading { get; }
            }
            """;
        var fixedSource = $$"""
            using Shorthand.UmbracoCodeFirst.Attributes;
            [UCFDocument("Page", {{fixedArgument}})]
            public partial class Page {
                [UCFProperty("Heading", "text", Variations = "Culture")]
                public partial string? Heading { get; }
            }
            """;

        // Act & Assert
        await GeneratorCodeFixVerifier<PropertyVariesMoreThanTypeCodeFixProvider>.VerifyCodeFixAsync(
            source, fixedSource, PropertyVariesMoreThanTypeCodeFixProvider.WidenTypeKey);
    }

    [Fact]
    public async Task PropertyVariesMoreThanType_RemovePropertyVariations_DropsArgumentAsync() {
        // Arrange
        var source = """
            using Shorthand.UmbracoCodeFirst.Attributes;
            [UCFDocument("Page")]
            public partial class Page {
                [{|UCF127:UCFProperty("Heading", "text", Variations = "Culture")|}]
                public partial string? Heading { get; }
            }
            """;
        var fixedSource = """
            using Shorthand.UmbracoCodeFirst.Attributes;
            [UCFDocument("Page")]
            public partial class Page {
                [UCFProperty("Heading", "text")]
                public partial string? Heading { get; }
            }
            """;

        // Act & Assert
        await GeneratorCodeFixVerifier<PropertyVariesMoreThanTypeCodeFixProvider>.VerifyCodeFixAsync(
            source, fixedSource, PropertyVariesMoreThanTypeCodeFixProvider.RemovePropertyVariationsKey);
    }

    [Fact]
    public async Task PropertyAliasesContainerNotPartial_MakePartial_UpdatesContainersAsync() {
        // Arrange
        var source = """
            using Shorthand.UmbracoCodeFirst.Attributes;
            public class Container {
                [UCFMedia("Image")]
                public partial class {|UCF118:Image|} {
                    [UCFProperty("Caption", "textstring")]
                    public string? Caption { get; set; }
                }
            }
            """;
        var fixedSource = """
            using Shorthand.UmbracoCodeFirst.Attributes;
            public partial class Container {
                [UCFMedia("Image")]
                public partial class Image {
                    [UCFProperty("Caption", "textstring")]
                    public string? Caption { get; set; }
                }
            }
            """;

        // Act & Assert
        await GeneratorCodeFixVerifier<PropertyAliasesContainerNotPartialCodeFixProvider>.VerifyCodeFixAsync(source, fixedSource);
    }

    [Fact]
    public async Task PropertyAliasesContainerNotPartial_NoModifiers_AddsPartialAtIndentationAsync() {
        // Arrange
        var source = """
            using Shorthand.UmbracoCodeFirst.Attributes;
            namespace Models {
                class Container {
                    [UCFMember("Profile")]
                    public partial class {|UCF118:Profile|} {
                        [UCFProperty("Name", "textstring")]
                        public string? Name { get; set; }
                    }
                }
            }
            """;
        var fixedSource = """
            using Shorthand.UmbracoCodeFirst.Attributes;
            namespace Models {
                partial class Container {
                    [UCFMember("Profile")]
                    public partial class Profile {
                        [UCFProperty("Name", "textstring")]
                        public string? Name { get; set; }
                    }
                }
            }
            """;

        // Act & Assert
        await GeneratorCodeFixVerifier<PropertyAliasesContainerNotPartialCodeFixProvider>.VerifyCodeFixAsync(source, fixedSource);
    }

    [Fact]
    public async Task GeneratedAliasInAttribute_UseAlias_InlinesGeneratedAliasAsync() {
        // Arrange
        var source = """
            using Shorthand.UmbracoCodeFirst.Attributes;
            [UCFMedia("Image")]
            public partial class Image {
                [UCFProperty("Caption", "textstring", Alias = "imageCaption")]
                public string? Caption { get; set; }
            }
            [UCFMedia({|UCF117:Image.PropertyAliases.Caption|})]
            public partial class Other;
            """;
        var fixedSource = """
            using Shorthand.UmbracoCodeFirst.Attributes;
            [UCFMedia("Image")]
            public partial class Image {
                [UCFProperty("Caption", "textstring", Alias = "imageCaption")]
                public string? Caption { get; set; }
            }
            [UCFMedia("imageCaption")]
            public partial class Other;
            """;

        // Act & Assert
        await GeneratorCodeFixVerifier<GeneratedAliasInAttributeCodeFixProvider>.VerifyCodeFixAsync(source, fixedSource);
    }

    [Fact]
    public async Task InvalidUntypedConfiguration_AddJson_AddsConstantToEmptyClassAsync() {
        // Arrange
        var source = """
            using Shorthand.UmbracoCodeFirst.Attributes;
            using Shorthand.UmbracoCodeFirst.PropertyEditors;
            public class Settings {
            }
            [{|UCF111:UCFDataType("Title", typeof(UmbracoEditors.TextBox), typeof(Settings))|}]
            public partial class TitleDataType;
            """;
        var fixedSource = """
            using Shorthand.UmbracoCodeFirst.Attributes;
            using Shorthand.UmbracoCodeFirst.PropertyEditors;
            public class Settings {
                public const string Json = "{}";
            }
            [UCFDataType("Title", typeof(UmbracoEditors.TextBox), typeof(Settings))]
            public partial class TitleDataType;
            """;

        // Act & Assert
        await GeneratorCodeFixVerifier<InvalidUntypedConfigurationCodeFixProvider>.VerifyCodeFixAsync(source, fixedSource);
    }

    [Fact]
    public async Task InvalidCollection_Inherit_AddsConfigurationBaseAsync() {
        // Arrange
        var source = """
            using Shorthand.UmbracoCodeFirst.Attributes;
            public class Settings { }
            [UCFDocument("Index"), {|UCF114:UCFCollection(typeof(Settings))|}]
            public partial class Index;
            """;
        var fixedSource = """
            using Shorthand.UmbracoCodeFirst.Attributes;
            using Shorthand.UmbracoCodeFirst.Metadata;
            public class Settings : CodeFirstCollectionConfiguration { }
            [UCFDocument("Index"), UCFCollection(typeof(Settings))]
            public partial class Index;
            """;

        // Act & Assert
        await GeneratorCodeFixVerifier<InvalidCollectionConfigurationTypeCodeFixProvider>.VerifyCodeFixAsync(source, fixedSource);
    }
}
