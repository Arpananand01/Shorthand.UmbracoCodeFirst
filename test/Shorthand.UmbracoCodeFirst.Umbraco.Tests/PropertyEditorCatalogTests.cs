using System.Reflection;
using System.Text.Json;

namespace Shorthand.UmbracoCodeFirst.Umbraco.Tests;

// A plain unit test: it only needs the Umbraco assemblies this project references, not the database.
public class PropertyEditorCatalogTests {
    private static readonly Dictionary<string, Type> _keywords = new(StringComparer.Ordinal) {
        ["bool"] = typeof(bool),
        ["decimal"] = typeof(decimal),
        ["int"] = typeof(int),
        ["object"] = typeof(object),
        ["string"] = typeof(string),
    };

    [Fact]
    public void Catalog_EveryReturnType_ResolvesAgainstReferencedAssemblies() {
        // Arrange
        var assemblies = LoadReferencedAssemblies();
        using var catalog = JsonDocument.Parse(File.ReadAllText(Path.Combine(
            FindRepositoryRoot(), "src", "Shorthand.UmbracoCodeFirst.Core", "PropertyEditors", "umbraco-property-editors.json")));
        var returnTypes = catalog.RootElement.GetProperty("editors").EnumerateArray()
            .Select(editor => (
                Alias: editor.GetProperty("alias").GetString()!,
                ReturnType: editor.GetProperty("returnType").GetString()!))
            .ToList();

        // Act
        var unresolved = returnTypes
            .Where(editor => Resolve(editor.ReturnType, assemblies) is null)
            .Select(editor => $"{editor.Alias}: {editor.ReturnType}")
            .ToList();

        // Assert
        returnTypes.ShouldNotBeEmpty();
        unresolved.ShouldBeEmpty();
    }

    [Theory]
    [InlineData("string", typeof(string))]
    [InlineData("System.Collections.Generic.IEnumerable<string>", typeof(IEnumerable<string>))]
    [InlineData("System.Collections.Generic.Dictionary<string, System.Collections.Generic.List<int>>", typeof(Dictionary<string, List<int>>))]
    [InlineData("System.Environment.SpecialFolder", typeof(Environment.SpecialFolder))]
    public void Resolve_KnownTypeName_ReturnsType(string name, Type expected) {
        // Arrange
        var assemblies = LoadReferencedAssemblies();

        // Act
        var type = Resolve(name, assemblies);

        // Assert
        type.ShouldBe(expected);
    }

    [Theory]
    [InlineData("Umbraco.Cms.Core.Models.IPublishedContent")]
    [InlineData("System.Collections.Generic.IEnumerable<Umbraco.Cms.Core.Models.IPublishedContent>")]
    [InlineData("System.Collections.Generic.IEnumerable<string")]
    public void Resolve_UnknownOrMalformedTypeName_ReturnsNull(string name) {
        // Arrange
        var assemblies = LoadReferencedAssemblies();

        // Act
        var type = Resolve(name, assemblies);

        // Assert
        type.ShouldBeNull();
    }

    private static Type? Resolve(string name, IReadOnlyList<Assembly> assemblies) {
        name = name.Trim();
        if(_keywords.TryGetValue(name, out var keyword)) {
            return keyword;
        }

        var open = name.IndexOf('<', StringComparison.Ordinal);
        if(open < 0) {
            return FindType(name, assemblies);
        }

        if(!name.EndsWith(">", StringComparison.Ordinal)) {
            return null;
        }

        var arguments = SplitArguments(name[(open + 1)..^1]);
        var definition = FindType($"{name[..open]}`{arguments.Count}", assemblies);
        var resolvedArguments = arguments.Select(argument => Resolve(argument, assemblies)).ToList();
        if(definition is null || resolvedArguments.Any(argument => argument is null)) {
            return null;
        }

        return definition.MakeGenericType([.. resolvedArguments.Cast<Type>()]);
    }

    // Splits the top-level generic arguments, leaving commas inside nested arguments alone.
    private static List<string> SplitArguments(string arguments) {
        var result = new List<string>();
        var depth = 0;
        var start = 0;
        for(var index = 0; index < arguments.Length; index++) {
            switch(arguments[index]) {
                case '<':
                    depth++;
                    break;
                case '>':
                    depth--;
                    break;
                case ',' when depth == 0:
                    result.Add(arguments[start..index]);
                    start = index + 1;
                    break;
            }
        }

        result.Add(arguments[start..]);
        return result;
    }

    // Catalog names are C# names, so a nested type is written Outer.Inner where its runtime name is Outer+Inner.
    private static Type? FindType(string fullName, IReadOnlyList<Assembly> assemblies) {
        var name = fullName;
        while(true) {
            var type = Type.GetType(name)
                ?? assemblies.Select(assembly => assembly.GetType(name)).FirstOrDefault(type => type is not null);
            var separator = name.LastIndexOf(".", StringComparison.Ordinal);
            if(type is not null || separator < 0) {
                return type;
            }

            name = $"{name[..separator]}+{name[(separator + 1)..]}";
        }
    }

    // The Umbraco assemblies are copied next to the tests; loading them by name keeps the check independent of
    // which ones a test happened to touch first.
    private static List<Assembly> LoadReferencedAssemblies() =>
        Directory.GetFiles(AppContext.BaseDirectory, "Umbraco.*.dll")
            .Select(path => Assembly.Load(AssemblyName.GetAssemblyName(path)))
            .Prepend(typeof(object).Assembly)
            .ToList();

    private static string FindRepositoryRoot() {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);
        while(directory is not null && !File.Exists(Path.Combine(directory.FullName, "Shorthand.UmbracoCodeFirst.slnx"))) {
            directory = directory.Parent;
        }

        return directory?.FullName ?? throw new InvalidOperationException("Could not find the repository root.");
    }
}
