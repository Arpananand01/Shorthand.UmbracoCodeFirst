using System.Reflection;
using System.Text.Json;
using System.Text.RegularExpressions;
using Shorthand.UmbracoCodeFirst.Attributes;
using Shorthand.UmbracoCodeFirst.PropertyEditors;

namespace Shorthand.UmbracoCodeFirst.Tests;

/// <summary>
/// Keeps the documentation site (gh-pages/docs) in step with the public surface: every attribute, public type,
/// configuration key, MSBuild property and diagnostic must be documented.
/// </summary>
[Trait("Category", "Documentation")]
public partial class DocumentationCoverageTests {
    private const string _stubMarker = "This page is being written.";

    private static readonly string _repositoryRoot = FindRepositoryRoot();
    private static readonly string _docsRoot = Path.Combine(_repositoryRoot, "gh-pages", "docs");
    private static readonly Assembly _coreAssembly = typeof(UCFTypeAttribute).Assembly;

    [Fact]
    public void DocumentationPages_AllPages_HaveNoStubContent() {
        // Arrange
        var pages = Directory.GetFiles(_docsRoot, "*.md*", SearchOption.AllDirectories);

        // Act
        var stubs = pages
            .Where(page => File.ReadAllText(page).Contains(_stubMarker, StringComparison.Ordinal))
            .Select(page => Path.GetRelativePath(_docsRoot, page))
            .ToList();

        // Assert
        pages.ShouldNotBeEmpty();
        stubs.ShouldBeEmpty();
    }

    [Fact]
    public void AttributePages_PublicAttributes_DocumentEveryProperty() {
        // Arrange
        var attributes = _coreAssembly.GetExportedTypes()
            .Where(type => type.Namespace == typeof(UCFTypeAttribute).Namespace
                && typeof(Attribute).IsAssignableFrom(type)
                && type.Name.StartsWith("UCF", StringComparison.Ordinal))
            .ToList();

        // Act
        var missing = new List<string>();
        foreach(var attribute in attributes) {
            var name = attribute.Name[..^"Attribute".Length];
            var page = Path.Combine(_docsRoot, "api", "attributes", $"ucf-{ToKebabCase(name[3..])}.md");
            if(!File.Exists(page)) {
                missing.Add($"{name}: no page at {Path.GetRelativePath(_repositoryRoot, page)}");
                continue;
            }

            var content = File.ReadAllText(page);
            missing.AddRange(attribute
                .GetProperties(BindingFlags.Public | BindingFlags.Instance)
                .Where(property => property.Name != nameof(Attribute.TypeId))
                .Where(property => !content.Contains($"`{property.Name}`", StringComparison.Ordinal))
                .Select(property => $"{name}.{property.Name}"));
        }

        // Assert
        attributes.ShouldNotBeEmpty();
        missing.ShouldBeEmpty();
    }

    [Fact]
    public void ApiPages_PublicTypes_AreMentioned() {
        // Arrange
        var api = ReadAll(Path.Combine(_docsRoot, "api"));
        var types = _coreAssembly.GetExportedTypes()
            .Where(type => !type.IsNested && type.Namespace != typeof(UCFTypeAttribute).Namespace)
            .Select(type => type.IsGenericType ? type.Name[..type.Name.IndexOf('`', StringComparison.Ordinal)] : type.Name)
            .Distinct()
            .ToList();

        // Act
        var missing = types
            .Where(name => !api.Contains($"`{name}", StringComparison.Ordinal))
            .Order(StringComparer.Ordinal)
            .ToList();

        // Assert
        types.ShouldNotBeEmpty();
        missing.ShouldBeEmpty();
    }

    [Fact]
    public void PropertyEditorPage_GeneratedEditors_AreListed() {
        // Arrange
        var page = File.ReadAllText(Path.Combine(_docsRoot, "api", "property-editors.md"));
        var editors = typeof(UmbracoEditors).GetNestedTypes(BindingFlags.Public)
            .Select(type => type.Name)
            .ToList();

        // Act
        var missing = editors
            .Where(name => !page.Contains($"`{name}`", StringComparison.Ordinal)
                && !page.Contains($"`UmbracoEditors.{name}`", StringComparison.Ordinal))
            .ToList();

        // Assert
        editors.ShouldNotBeEmpty();
        missing.ShouldBeEmpty();
    }

    [Fact]
    public void ConfigurationPage_SchemaSettings_AreDocumented() {
        // Arrange
        var page = File.ReadAllText(Path.Combine(_docsRoot, "api", "configuration.md"));
        var schemaPath = Path.Combine(
            _repositoryRoot, "src", "Shorthand.UmbracoCodeFirst", "buildTransitive", "appsettings-schema.Shorthand.UmbracoCodeFirst.json");
        using var schema = JsonDocument.Parse(File.ReadAllText(schemaPath));
        var settings = new List<string>();
        CollectSettings(schema.RootElement, settings);

        // Act
        var missing = settings
            .Where(setting => !page.Contains($"`{setting}`", StringComparison.Ordinal))
            .ToList();

        // Assert
        settings.ShouldContain("DisableStartupSynchronization");
        missing.ShouldBeEmpty();
    }

    [Fact]
    public void MSBuildPage_CompilerVisibleProperties_AreDocumented() {
        // Arrange
        var page = File.ReadAllText(Path.Combine(_docsRoot, "api", "msbuild.md"));
        var targets = File.ReadAllText(Path.Combine(
            _repositoryRoot, "src", "Shorthand.UmbracoCodeFirst", "buildTransitive", "Shorthand.UmbracoCodeFirst.targets"));
        var properties = CompilerVisiblePropertyRegex().Matches(targets)
            .Select(match => match.Groups[1].Value)
            .Where(property => property.StartsWith("UmbracoCodeFirst", StringComparison.Ordinal)
                && property != "UmbracoCodeFirstTemplateInputs")
            .ToList();

        // Act
        var missing = properties
            .Where(property => !page.Contains($"`{property}`", StringComparison.Ordinal))
            .ToList();

        // Assert
        properties.ShouldNotBeEmpty();
        missing.ShouldBeEmpty();
    }

    [Fact]
    public void AnalyzerPages_ReleasedDiagnostics_HavePages() {
        // Arrange
        var releaseFiles = new[] { "Shorthand.UmbracoCodeFirst.Analyzers", "Shorthand.UmbracoCodeFirst.SourceGenerators" }
            .SelectMany(project => Directory.GetFiles(Path.Combine(_repositoryRoot, "src", project), "AnalyzerReleases.*.md"));
        var ids = releaseFiles
            .SelectMany(file => DiagnosticIdRegex().Matches(File.ReadAllText(file)))
            .Select(match => match.Groups[1].Value)
            .Distinct()
            .ToList();

        // Act
        var missing = ids
            .Where(id => !File.Exists(Path.Combine(_docsRoot, "analyzers", $"{id.ToLowerInvariant()}.md")))
            .ToList();

        // Assert
        ids.ShouldContain("UCF100");
        missing.ShouldBeEmpty();
    }

    private static void CollectSettings(JsonElement element, List<string> settings) {
        if(!element.TryGetProperty("properties", out var properties)) {
            if(element.TryGetProperty("additionalProperties", out var additional) && additional.ValueKind == JsonValueKind.Object) {
                CollectSettings(additional, settings);
            }

            return;
        }

        foreach(var property in properties.EnumerateObject()) {
            if(property.Name is not "Shorthand" and not "UmbracoCodeFirst") {
                settings.Add(property.Name);
            }

            CollectSettings(property.Value, settings);
        }
    }

    private static string ReadAll(string directory) =>
        string.Join('\n', Directory.GetFiles(directory, "*.md*", SearchOption.AllDirectories).Select(File.ReadAllText));

    private static string ToKebabCase(string value) => KebabBoundaryRegex().Replace(value, "-").ToLowerInvariant();

    private static string FindRepositoryRoot() {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);
        while(directory is not null && !File.Exists(Path.Combine(directory.FullName, "Shorthand.UmbracoCodeFirst.slnx"))) {
            directory = directory.Parent;
        }

        return directory?.FullName ?? throw new InvalidOperationException("Could not find the repository root.");
    }

    [GeneratedRegex("(?<!^)(?=[A-Z][a-z])")]
    private static partial Regex KebabBoundaryRegex();

    [GeneratedRegex("CompilerVisibleProperty Include=\"([^\"]+)\"")]
    private static partial Regex CompilerVisiblePropertyRegex();

    [GeneratedRegex(@"^(UCF\d+)\s*\|", RegexOptions.Multiline)]
    private static partial Regex DiagnosticIdRegex();
}
