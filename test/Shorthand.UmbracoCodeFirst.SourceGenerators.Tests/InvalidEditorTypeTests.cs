using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Shorthand.UmbracoCodeFirst.Attributes;

namespace Shorthand.UmbracoCodeFirst.SourceGenerators.Tests;

public class InvalidEditorTypeTests {
    [Theory]
    [InlineData("typeof(EditorWithoutConstants)")]
    [InlineData("typeof(Missing.Editor)")]
    [InlineData("typeof(UmbracoEditors.DoesNotExist)")]
    public void Generator_InvalidOrUnresolvedEditorType_DoesNotThrow(string editorType) {
        // Arrange
        var source = $$"""
            using Shorthand.UmbracoCodeFirst.Attributes;
            using Shorthand.UmbracoCodeFirst.PropertyEditors;
            public static class EditorWithoutConstants { }
            [UCFDataType("Broken", {{editorType}})]
            public partial class BrokenDataType;
            """;
        var references = ((string)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")!)
            .Split(Path.PathSeparator)
            .Append(typeof(UCFDataTypeAttribute).Assembly.Location)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .Select(path => MetadataReference.CreateFromFile(path));
        var compilation = CSharpCompilation.Create(
            "InvalidEditorTypeTests",
            [CSharpSyntaxTree.ParseText(source, cancellationToken: TestContext.Current.CancellationToken)],
            references,
            new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));
        GeneratorDriver driver = CSharpGeneratorDriver.Create(new CodeFirstRegistryGenerator().AsSourceGenerator());

        // Act
        driver = driver.RunGeneratorsAndUpdateCompilation(
            compilation, out _, out var diagnostics, TestContext.Current.CancellationToken);

        // Assert
        var result = driver.GetRunResult().Results.Single();
        result.Exception.ShouldBeNull();
        diagnostics.ShouldNotContain(item => item.Id == "CS8785");
        result.GeneratedSources.ShouldContain(item => item.HintName == "CodeFirstRegistry.g.cs");
    }
}
