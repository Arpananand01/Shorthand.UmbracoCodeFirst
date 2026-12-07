using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Shorthand.UmbracoCodeFirst.Attributes;

namespace Shorthand.UmbracoCodeFirst.SourceGenerators.Tests;

public class NameFirstAttributeTests {
    [Fact]
    public void GenerateRegistry_NameFirstAttributes_DeriveOrOverrideAliasesAndSortOrders() {
        // Arrange
        const string source = """
            using Shorthand.UmbracoCodeFirst.Attributes;

            [UCFDataType("Text", "Umbraco.TextBox", "Umb.PropertyEditorUi.TextBox")]
            public partial class TextDataType;

            [UCFDocument("Product Page", Alias = "product")]
            public partial class ProductPage {
                [UCFProperty("Title", TextDataType.Alias)]
                [UCFTab("Content")]
                [UCFGroup("Details", 2)]
                public partial string Title { get; }

                [UCFProperty("Price", TextDataType.Alias, Alias = "cost")]
                [UCFTab("Commerce", 3, Alias = "shop")]
                [UCFGroup("Pricing", 1, Alias = "prices", SortOrder = 5)]
                public partial string Price { get; }
            }
            """;

        // Act
        var registry = GenerateRegistry(source, out var diagnostics);

        // Assert
        diagnostics.ShouldBeEmpty();
        registry.ShouldContainCode("""
                    Alias: "product",
                    Name: "Product Page",
            """);
        registry.ShouldContainCode("""
                    Alias: "title",
                    Name: "Title",
                    DataTypeAlias: "text",
                    GroupAlias: "details",
                    GroupName: "Details",
                    GroupSortOrder: 2,
                    TabAlias: "content",
                    TabName: "Content"
            """);
        registry.ShouldContainCode("""
                    Alias: "cost",
                    Name: "Price",
                    DataTypeAlias: "text",
                    GroupAlias: "prices",
                    GroupName: "Pricing",
                    GroupSortOrder: 5,
                    TabAlias: "shop",
                    TabName: "Commerce",
                    TabSortOrder: 3
            """);
    }

    private static string GenerateRegistry(string source, out IReadOnlyList<Diagnostic> diagnostics) {
        var references = ((string)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")!)
            .Split(Path.PathSeparator)
            .Append(typeof(UCFDocumentAttribute).Assembly.Location)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .Select(path => MetadataReference.CreateFromFile(path));
        var compilation = CSharpCompilation.Create(
            "NameFirstAttributeTests",
            [CSharpSyntaxTree.ParseText(source, cancellationToken: TestContext.Current.CancellationToken)],
            references,
            new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));
        GeneratorDriver driver = CSharpGeneratorDriver.Create(new CodeFirstRegistryGenerator().AsSourceGenerator());
        // Only the generator's own diagnostics matter here; the published models it also emits need
        // Umbraco references this compilation doesn't have.
        driver = driver.RunGenerators(compilation, TestContext.Current.CancellationToken);
        diagnostics = driver.GetRunResult().Diagnostics;
        return driver.GetRunResult().Results.Single().GeneratedSources
            .Single(generated => generated.HintName == "CodeFirstRegistry.g.cs")
            .SourceText.ToString()
            .Replace("\r\n", "\n", StringComparison.Ordinal);
    }
}
