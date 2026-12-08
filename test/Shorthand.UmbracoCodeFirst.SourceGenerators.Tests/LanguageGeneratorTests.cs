using System.Collections.Immutable;
using System.Reflection;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Shorthand.UmbracoCodeFirst.Attributes;

namespace Shorthand.UmbracoCodeFirst.SourceGenerators.Tests;

public class LanguageGeneratorTests {
    // Minimal Umbraco surface: values are read per culture, so the probe can tell which culture a
    // generated accessor asked for.
    private const string _umbracoStubs = """
        namespace Umbraco.Cms.Core {
            public enum PublishedItemType { Content, Element }
        }
        namespace Umbraco.Cms.Core.Models.PublishedContent {
            public interface IPublishedElement { object? Read(string alias, string? culture); }
            public interface IPublishedContent : IPublishedElement { }
            public interface IPublishedValueFallback { }
            public interface IPublishedContentType { }
            public interface IPublishedPropertyType { }
            public struct Fallback { }
            public class PublishedElementModel(IPublishedElement content, IPublishedValueFallback fallback) : IPublishedElement {
                public object? Read(string alias, string? culture) => content.Read(alias, culture);
                public T? Value<T>(IPublishedValueFallback fallback, string alias,
                    string? culture = null, string? segment = null, Fallback fallbackPolicy = default)
                    => (T?)Read(alias, culture);
            }
            public class PublishedContentModel(IPublishedContent content, IPublishedValueFallback fallback)
                : PublishedElementModel(content, fallback), IPublishedContent { }
        }
        namespace Umbraco.Extensions {
            using Umbraco.Cms.Core.Models.PublishedContent;
            public static class PublishedExtensions {
                public static T? Value<T>(this IPublishedElement content, IPublishedValueFallback fallback, string alias,
                    string? culture = null, string? segment = null, Fallback fallbackPolicy = default)
                    => (T?)content.Read(alias, culture);
            }
        }
        namespace Umbraco.Cms.Core.PublishedCache {
            public interface IPublishedContentTypeCache { }
        }
        namespace Umbraco.Cms.Infrastructure.ModelsBuilder {
            using System;
            using System.Linq.Expressions;
            using Umbraco.Cms.Core;
            using Umbraco.Cms.Core.Models.PublishedContent;
            using Umbraco.Cms.Core.PublishedCache;
            public class PublishedModelAttribute(string alias) : Attribute;
            public class ImplementPropertyTypeAttribute(string alias) : Attribute;
            public static class PublishedModelUtility {
                public static IPublishedContentType GetModelContentType(
                    IPublishedContentTypeCache cache, PublishedItemType type, string alias) => null!;
                public static IPublishedPropertyType GetModelPropertyType<T, TValue>(
                    IPublishedContentType type, Expression<Func<T, TValue>> selector) => null!;
            }
        }
        """;

    [Fact]
    public void Generate_LanguageClasses_EmitsRegistryEntriesAndIsoCodeConstants() {
        // Arrange
        const string source = """
            using Shorthand.UmbracoCodeFirst.Attributes;
            namespace Site.Languages {
                [UCFLanguage("en-US", IsDefault = true)]
                public partial class English;

                [UCFLanguage("sv-SE", Name = "Svenska", IsMandatory = true, FallbackLanguage = typeof(English))]
                public partial class Swedish;

                public static class Probe {
                    public static string Run() => English.IsoCode + "|" + Swedish.IsoCode;
                }
            }
            """;

        // Act
        var (driver, output, diagnostics) = Generate(Compilation(source));
        var registry = GetSource(driver, "CodeFirstRegistry.g.cs");

        // Assert
        diagnostics.ShouldBeEmpty();
        registry.ShouldContain("Contents: 2 Languages");
        registry.ShouldContainCode("""
                    Kind: global::Shorthand.UmbracoCodeFirst.Metadata.CodeFirstDefinitionKind.Language,
                    Alias: "en-US",
                    Name: "en-US",
                    EditorAlias: null,
                    Properties: [],
                    Language: new global::Shorthand.UmbracoCodeFirst.Metadata.CodeFirstLanguageSettings(
                        IsDefault: true)),
            """);
        registry.ShouldContainCode("""
                    Alias: "sv-SE",
                    Name: "Svenska",
                    EditorAlias: null,
                    Properties: [],
                    Language: new global::Shorthand.UmbracoCodeFirst.Metadata.CodeFirstLanguageSettings(
                        IsMandatory: true,
                        FallbackIsoCode: "en-US")),
            """);
        Run(output, "Site.Languages.Probe").ShouldBe("en-US|sv-SE");
    }

    [Theory]
    [InlineData("""
        [UCFLanguage("sv-SE")] public partial class Swedish;
        [UCFLanguage("SV-se")] public partial class AlsoSwedish;
        """, "is declared by more than one class")]
    [InlineData("""
        [UCFLanguage("en-US", IsDefault = true)] public partial class English;
        [UCFLanguage("sv-SE", IsDefault = true)] public partial class Swedish;
        """, "only one language can be the default")]
    [InlineData("""
        public class NotALanguage;
        [UCFLanguage("sv-SE", FallbackLanguage = typeof(NotALanguage))] public partial class Swedish;
        """, "FallbackLanguage must be a partial class with [UCFLanguage] in this project")]
    [InlineData("""
        [UCFLanguage("en-GB")] public class English;
        [UCFLanguage("sv-SE", FallbackLanguage = typeof(English))] public partial class Swedish;
        """, "FallbackLanguage must be a partial class with [UCFLanguage] in this project")]
    [InlineData("""
        [UCFLanguage("sv-SE", Name = " ")] public partial class Swedish;
        """, "Name must not be empty")]
    [InlineData("""
        [UCFLanguage("sv-SE")][UCFDocument("Swedish Home")] public partial class SwedishHome;
        """, "a language class cannot also declare a content type or data type")]
    [InlineData("""
        [UCFLanguage("sv-SE")][UCFDataType("Swedish Text", "Umbraco.TextBox")] public partial class SwedishText;
        """, "a language class cannot also declare a content type or data type")]
    [InlineData("""
        [UCFLanguage("en-US", FallbackLanguage = typeof(Swedish))] public partial class English;
        [UCFLanguage("sv-SE", FallbackLanguage = typeof(English))] public partial class Swedish;
        """, "the fallback languages form a cycle")]
    [InlineData("""
        [UCFLanguage("english")] public partial class English;
        """, "is not a known culture ISO code")]
    [InlineData("""
        [UCFLanguage(" ")] public partial class Blank;
        """, "the ISO code must not be empty")]
    public void Generate_InvalidLanguages_ReportsUCF128(string declarations, string expectedMessage) {
        // Arrange
        var source = "using Shorthand.UmbracoCodeFirst.Attributes;\n" + declarations;

        // Act
        var (_, _, diagnostics) = Generate(Compilation(source));

        // Assert
        diagnostics.ShouldContain(diagnostic => diagnostic.Id == "UCF128"
            && diagnostic.GetMessage().Contains(expectedMessage, StringComparison.Ordinal));
    }

    [Fact]
    public void Generate_NonCanonicalIsoCodeCasing_NormalizesIsoCodeEverywhere() {
        // Arrange
        const string source = """
            using Shorthand.UmbracoCodeFirst.Attributes;
            namespace Site.Languages {
                [UCFLanguage("EN-us")] public partial class English;
                [UCFLanguage("sr-latn-rs", FallbackLanguage = typeof(English))] public partial class Serbian;

                public static class Probe {
                    public static string Run() => English.IsoCode + "|" + Serbian.IsoCode;
                }
            }
            """;

        // Act
        var (driver, output, diagnostics) = Generate(Compilation(source));
        var registry = GetSource(driver, "CodeFirstRegistry.g.cs");

        // Assert
        diagnostics.ShouldBeEmpty();
        Run(output, "Site.Languages.Probe").ShouldBe("en-US|sr-Latn-RS");
        registry.ShouldContain("Alias: \"sr-Latn-RS\"");
        registry.ShouldContain("FallbackIsoCode: \"en-US\"");
        registry.ShouldNotContain("EN-us", Case.Sensitive);
    }

    [Fact]
    public void Generate_CombinedVariationFlags_AcceptsCommaSeparatedValues() {
        // Arrange
        const string source = """
            using Shorthand.UmbracoCodeFirst.Attributes;
            [UCFDocument("Page", Variations = "Culture, Segment")]
            public partial class Page {
                [UCFProperty("Heading", "text", Variations = "segment,culture")] public partial string? Heading { get; }
            }
            """ + _umbracoStubs;

        // Act
        var (driver, _, diagnostics) = Generate(Compilation(source));
        var model = GetSource(driver, "global__Page.PublishedModel.g.cs");

        // Assert
        diagnostics.ShouldBeEmpty();
        model.ShouldContain("GetHeading(string? culture = null");
    }

    [Fact]
    public void Generate_ConstantVariationsWithGeneratedDataTypeAlias_ReadsVariations() {
        // Arrange
        const string source = """
            using Shorthand.UmbracoCodeFirst.Attributes;
            public static class VariationNames {
                public const string Culture = "Culture";
            }

            [UCFDataType("Text", "Umbraco.TextBox", "Umb.PropertyEditorUi.TextBox")]
            public partial class TextDataType;

            [UCFDocument("Page", Variations = VariationNames.Culture)]
            public partial class Page {
                [UCFProperty("Heading", TextDataType.Alias, Variations = VariationNames.Culture)] public partial string? Heading { get; }
            }

            [UCFDocument("Invariant Page")]
            public partial class InvariantPage {
                [UCFProperty("Title", TextDataType.Alias, Variations = VariationNames.Culture)] public partial string? Title { get; }
            }
            """ + _umbracoStubs;

        // Act
        var (driver, _, diagnostics) = Generate(Compilation(source));
        var page = GetSource(driver, "global__Page.PublishedModel.g.cs");

        // Assert
        diagnostics.Where(diagnostic => diagnostic.Severity == DiagnosticSeverity.Error)
            .Select(diagnostic => diagnostic.Id + ": " + diagnostic.GetMessage())
            .ShouldBe(["UCF127: Property 'Title' varies by 'Culture', but its type 'InvariantPage' does not; set Variations on the type to allow it"]);
        page.ShouldContain("GetHeading(string? culture = null");
    }

    [Fact]
    public void Generate_VariantPropertyOnCultureType_EmitsVariationsWithoutDiagnostics() {
        // Arrange
        const string source = """
            using Shorthand.UmbracoCodeFirst.Attributes;
            [UCFDocument("Page", Variations = "Culture")]
            public partial class Page {
                [UCFProperty("Heading", "text", Variations = "Culture")] public partial string? Heading { get; }
                [UCFProperty("Code", "text", Variations = "Invariant")] public partial string? Code { get; }
            }
            """ + _umbracoStubs;

        // Act
        var (driver, _, diagnostics) = Generate(Compilation(source));
        var registry = GetSource(driver, "CodeFirstRegistry.g.cs");

        // Assert
        diagnostics.ShouldBeEmpty();
        registry.ShouldContainCode("""
                            Alias: "heading",
                            Name: "Heading",
                            DataTypeAlias: "text",
                            Variations: "Culture"),
            """);
        registry.ShouldContainCode("""
                            DataTypeAlias: "text",
                            Variations: "Invariant"),
            """);
    }

    [Theory]
    [InlineData("""[UCFDocument("Page", Variations = "Language")]""", """[UCFProperty("Heading", "text")]""", "UCF126", "'Language' on 'Page'")]
    [InlineData("""[UCFDocument("Page", Variations = "Culture")]""", """[UCFProperty("Heading", "text", Variations = "Cultures")]""", "UCF126", "'Cultures' on 'Page.Heading'")]
    [InlineData("""[UCFDocument("Page")]""", """[UCFProperty("Heading", "text", Variations = "Culture")]""", "UCF127", "varies by 'Culture'")]
    [InlineData("""[UCFDocument("Page", Variations = "Culture")]""", """[UCFProperty("Heading", "text", Variations = "CultureAndSegment")]""", "UCF127", "varies by 'Segment'")]
    [InlineData("""[UCFDocument("Page", Variations = "Culture")]""", """[UCFProperty("Heading", "text", Variations = "")]""", "UCF126", "'' on 'Page.Heading'")]
    [InlineData("""[UCFDocument("Page", Variations = "Culture, Language")]""", """[UCFProperty("Heading", "text")]""", "UCF126", "'Culture, Language' on 'Page'")]
    public void Generate_InvalidVariations_ReportsDiagnostic(
            string typeAttribute,
            string propertyAttribute,
            string expectedId,
            string expectedMessage) {
        // Arrange
        var source = $$"""
            using Shorthand.UmbracoCodeFirst.Attributes;
            {{typeAttribute}}
            public partial class Page {
                {{propertyAttribute}} public partial string? Heading { get; }
            }
            """ + _umbracoStubs;

        // Act
        var (_, _, diagnostics) = Generate(Compilation(source));

        // Assert
        diagnostics.ShouldContain(diagnostic => diagnostic.Id == expectedId
            && diagnostic.GetMessage().Contains(expectedMessage, StringComparison.Ordinal));
    }

    [Fact]
    public void Generate_VariantProperties_EmitCultureAccessorsOnDeclaringAndComposingModels() {
        // Arrange
        const string source = """
            #nullable enable
            using Shorthand.UmbracoCodeFirst.Attributes;
            using Umbraco.Cms.Core.Models.PublishedContent;
            namespace Site {
                [UCFLanguage("sv-SE")] public partial class Swedish;

                [UCFDocument("Seo", Variations = "Culture")]
                public partial class Seo {
                    [UCFProperty("SEO title", "text", Variations = "Culture")] public partial string? SeoTitle { get; }
                }

                [UCFDocument("Page", Variations = "Culture")]
                [UCFComposite(typeof(Seo))]
                public partial class Page {
                    [UCFProperty("Heading", "text", Variations = "Culture")] public partial string? Heading { get; }
                    [UCFProperty("Code", "text")] public partial string? Code { get; }
                }

                public sealed class Input : IPublishedContent {
                    public object? Read(string alias, string? culture) => $"{alias}:{culture ?? "current"}";
                }

                public sealed class ValueFallback : IPublishedValueFallback;

                public static class Probe {
                    public static string Run() {
                        var fallback = new ValueFallback();
                        var page = new Page(new Input(), fallback);
                        return string.Join("|",
                            page.Heading, page.GetHeading(Swedish.IsoCode),
                            page.SeoTitle, page.GetSeoTitle("sv-SE"),
                            Seo.GetSeoTitle(page, fallback, culture: "en-US"));
                    }
                }
            }
            """ + _umbracoStubs;

        // Act
        var (driver, output, diagnostics) = Generate(Compilation(source));
        var page = GetSource(driver, "global__Site_Page.PublishedModel.g.cs");

        // Assert
        diagnostics.ShouldBeEmpty();
        Run(output, "Site.Probe").ShouldBe(
            "heading:current|heading:sv-SE|seoTitle:current|seoTitle:sv-SE|seoTitle:en-US");
        page.ShouldNotContain("GetCode(");
    }

    private static string GetSource(GeneratorDriver driver, string hintName) =>
        driver.GetRunResult().Results.Single().GeneratedSources
            .Single(generated => generated.HintName == hintName)
            .SourceText.ToString();

    private static object? Run(Compilation output, string typeName) {
        using var stream = new MemoryStream();
        var emitted = output.Emit(stream, cancellationToken: TestContext.Current.CancellationToken);
        emitted.Diagnostics.Where(item => item.Severity == DiagnosticSeverity.Error).ShouldBeEmpty();
        return Assembly.Load(stream.ToArray()).GetType(typeName)!.GetMethod("Run")!.Invoke(null, null);
    }

    private static CSharpCompilation Compilation(string source) =>
        CSharpCompilation.Create(
            "LanguageTests",
            [CSharpSyntaxTree.ParseText(source, cancellationToken: TestContext.Current.CancellationToken)],
            ((string)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")!)
                .Split(Path.PathSeparator)
                .Append(typeof(UCFLanguageAttribute).Assembly.Location)
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .Select(path => MetadataReference.CreateFromFile(path)),
            new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary, nullableContextOptions: NullableContextOptions.Enable));

    private static (GeneratorDriver Driver, Compilation Output, ImmutableArray<Diagnostic> Diagnostics) Generate(
            Compilation compilation) {
        GeneratorDriver driver = CSharpGeneratorDriver.Create(new CodeFirstRegistryGenerator().AsSourceGenerator());
        driver = driver.RunGeneratorsAndUpdateCompilation(
            compilation, out var output, out var diagnostics, TestContext.Current.CancellationToken);
        return (driver, output, diagnostics);
    }
}
