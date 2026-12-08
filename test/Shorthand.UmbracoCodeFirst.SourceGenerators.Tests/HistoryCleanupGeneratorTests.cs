using System.CodeDom.Compiler;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

namespace Shorthand.UmbracoCodeFirst.SourceGenerators.Tests;

public class HistoryCleanupGeneratorTests {
    private const string _settingsType = "new global::Shorthand.UmbracoCodeFirst.Metadata.CodeFirstHistoryCleanupSettings(";

    private const string _attributes = """
        namespace Shorthand.UmbracoCodeFirst.Attributes {
            public class UCFDocumentAttribute(string name) : global::System.Attribute;
            public sealed class UCFHistoryCleanupAttribute : global::System.Attribute {
                public bool PreventCleanup { get; set; }
                public int KeepAllVersionsNewerThanDays { get; set; }
                public int KeepLatestVersionPerDayForDays { get; set; }
            }
        }
        """;

    [Fact]
    public void GenerateRegistry_NoHistoryCleanup_OmitsSettings() {
        // Arrange
        var source = Source("");

        // Act
        var registry = Registry(Generate(source));

        // Assert
        registry.ShouldNotContain("HistoryCleanup");
    }

    [Fact]
    public void GenerateRegistry_EmptyHistoryCleanup_EmitsDefaultSettings() {
        // Arrange
        var source = Source("[UCFHistoryCleanup]");

        // Act
        var registry = Registry(Generate(source));

        // Assert
        registry.ShouldContain("HistoryCleanup: " + _settingsType + ")");
    }

    [Fact]
    public void GenerateRegistry_PreventCleanup_EmitsOnlyPrevent() {
        // Arrange
        var source = Source("[UCFHistoryCleanup(PreventCleanup = true)]");

        // Act
        var registry = Registry(Generate(source));

        // Assert
        registry.ShouldContain("HistoryCleanup: " + _settingsType);
        registry.ShouldContain("PreventCleanup: true");
        registry.ShouldNotContain("KeepAllVersionsNewerThanDays");
        registry.ShouldNotContain("KeepLatestVersionPerDayForDays");
    }

    [Theory]
    [InlineData("KeepAllVersionsNewerThanDays = 7", "KeepAllVersionsNewerThanDays: 7", "KeepLatestVersionPerDayForDays")]
    [InlineData("KeepLatestVersionPerDayForDays = 0", "KeepLatestVersionPerDayForDays: 0", "KeepAllVersionsNewerThanDays")]
    public void GenerateRegistry_OneDayValue_EmitsOnlyThatValue(string argument, string expected, string unexpected) {
        // Arrange
        var source = Source($"[UCFHistoryCleanup({argument})]");

        // Act
        var registry = Registry(Generate(source));

        // Assert
        registry.ShouldContain(expected);
        registry.ShouldNotContain(unexpected);
        registry.ShouldNotContain("PreventCleanup");
    }

    private static string Source(string historyCleanup) => _attributes + $$"""

        namespace Example {
            using Shorthand.UmbracoCodeFirst.Attributes;
            [UCFDocument("Page")]
            {{historyCleanup}}
            public partial class Page;
        }
        """;

    private static GeneratorRunResult Generate(string source) =>
        CSharpGeneratorDriver.Create(new CodeFirstRegistryGenerator().AsSourceGenerator())
            .RunGenerators(Compilation(source), TestContext.Current.CancellationToken).GetRunResult().Results.Single();

    private static CSharpCompilation Compilation(string source) =>
        CSharpCompilation.Create(
            "HistoryCleanupTests",
            [CSharpSyntaxTree.ParseText(source, cancellationToken: TestContext.Current.CancellationToken)],
            new[] { typeof(object).Assembly.Location, typeof(GeneratedCodeAttribute).Assembly.Location }
                .Distinct(StringComparer.Ordinal)
                .Select(path => MetadataReference.CreateFromFile(path)),
            new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));

    private static string Registry(GeneratorRunResult result) =>
        result.GeneratedSources.Single(item => item.HintName == "CodeFirstRegistry.g.cs").SourceText.ToString();
}
