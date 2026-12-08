using System.CodeDom.Compiler;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

namespace Shorthand.UmbracoCodeFirst.SourceGenerators.Tests;

public class MemberPropertyGeneratorTests {
    private const string _attributes = """
        namespace Shorthand.UmbracoCodeFirst.Attributes {
            public class UCFMemberAttribute(string name) : global::System.Attribute;
            public class UCFPropertyAttribute : global::System.Attribute {
                public UCFPropertyAttribute(string name, string dataType) { }
                public string? Alias { get; set; }
                public bool Mandatory { get; set; }
                public string? MandatoryMessage { get; set; }
            }
            public sealed class UCFMemberPropertyAttribute : UCFPropertyAttribute {
                public UCFMemberPropertyAttribute(string name, string dataType) : base(name, dataType) { }
                public bool IsSensitive { get; set; }
                public bool MemberCanEdit { get; set; }
                public bool MemberCanView { get; set; }
            }
        }
        """;

    [Fact]
    public void GenerateRegistry_MemberPropertyWithFlags_EmitsMemberFlags() {
        // Arrange
        var source = _attributes + """
            namespace Example {
                using Shorthand.UmbracoCodeFirst.Attributes;
                [UCFMember("Profile")]
                public partial class Profile {
                    [UCFMemberProperty("Date of birth", "date", IsSensitive = true)] public string DateOfBirth { get; set; }
                    [UCFMemberProperty("Nickname", "text", Mandatory = true, MemberCanEdit = true, MemberCanView = true)] public string Nickname { get; set; }
                }
            }
            """;

        // Act
        var registry = Registry(Generate(source));

        // Assert
        registry.ShouldContainCode("""
                // Declared by Example.Profile.DateOfBirth
                new global::Shorthand.UmbracoCodeFirst.Metadata.CodeFirstPropertyDefinition(
                    Alias: "dateOfBirth",
                    Name: "Date of birth",
                    DataTypeAlias: "date",
                    IsSensitive: true),
            """);
        registry.ShouldContainCode("""
                // Declared by Example.Profile.Nickname
                new global::Shorthand.UmbracoCodeFirst.Metadata.CodeFirstPropertyDefinition(
                    Alias: "nickname",
                    Name: "Nickname",
                    DataTypeAlias: "text",
                    Mandatory: true,
                    MemberCanEdit: true,
                    MemberCanView: true),
            """);
    }

    [Fact]
    public void GenerateRegistry_MemberProperty_EmitsPropertyAliasConstant() {
        // Arrange
        var source = _attributes + """
            namespace Example {
                using Shorthand.UmbracoCodeFirst.Attributes;
                [UCFMember("Profile")]
                public partial class Profile {
                    [UCFMemberProperty("Date of birth", "date", Alias = "born", IsSensitive = true)] public string DateOfBirth { get; set; }
                }
            }
            """;

        // Act
        var result = Generate(source);
        var aliases = SourceFor(result, "Example_Profile", "PropertyAliases.g.cs");

        // Assert
        result.Diagnostics.ShouldBeEmpty();
        aliases.ShouldContain("const string DateOfBirth = \"born\";");
        Registry(result).ShouldContain("Alias: \"born\"");
    }

    [Fact]
    public void GenerateRegistry_MandatoryMessage_EmitsMessageOnlyWhenSet() {
        // Arrange
        var source = _attributes + """
            namespace Example {
                using Shorthand.UmbracoCodeFirst.Attributes;
                [UCFMember("Profile")]
                public partial class Profile {
                    [UCFProperty("Nickname", "text", Mandatory = true, MandatoryMessage = "Pick a nickname")] public string Nickname { get; set; }
                    [UCFMemberProperty("Email", "text", Mandatory = true)] public string Email { get; set; }
                }
            }
            """;

        // Act
        var registry = Registry(Generate(source));

        // Assert
        registry.ShouldContainCode("""
                // Declared by Example.Profile.Nickname
                new global::Shorthand.UmbracoCodeFirst.Metadata.CodeFirstPropertyDefinition(
                    Alias: "nickname",
                    Name: "Nickname",
                    DataTypeAlias: "text",
                    Mandatory: true,
                    MandatoryMessage: "Pick a nickname"),
            """);
        registry.ShouldContainCode("""
                // Declared by Example.Profile.Email
                new global::Shorthand.UmbracoCodeFirst.Metadata.CodeFirstPropertyDefinition(
                    Alias: "email",
                    Name: "Email",
                    DataTypeAlias: "text",
                    Mandatory: true),
            """);
    }

    [Fact]
    public void GenerateRegistry_PlainPropertyOnMemberType_OmitsMemberFlags() {
        // Arrange
        var source = _attributes + """
            namespace Example {
                using Shorthand.UmbracoCodeFirst.Attributes;
                [UCFMember("Profile")]
                public partial class Profile {
                    [UCFProperty("Biography", "text")] public string Biography { get; set; }
                    [UCFMemberProperty("Notes", "text")] public string Notes { get; set; }
                }
            }
            """;

        // Act
        var registry = Registry(Generate(source));

        // Assert
        registry.ShouldContain("Alias: \"biography\"");
        registry.ShouldContain("Alias: \"notes\"");
        registry.ShouldNotContain("IsSensitive");
        registry.ShouldNotContain("MemberCanEdit");
        registry.ShouldNotContain("MemberCanView");
    }

    private static GeneratorRunResult Generate(string source) =>
        CSharpGeneratorDriver.Create(new CodeFirstRegistryGenerator().AsSourceGenerator())
            .RunGenerators(Compilation(source), TestContext.Current.CancellationToken).GetRunResult().Results.Single();

    private static CSharpCompilation Compilation(string source) =>
        CSharpCompilation.Create(
            "MemberPropertyTests",
            [CSharpSyntaxTree.ParseText(source, cancellationToken: TestContext.Current.CancellationToken)],
            new[] { typeof(object).Assembly.Location, typeof(GeneratedCodeAttribute).Assembly.Location }
                .Distinct(StringComparer.Ordinal)
                .Select(path => MetadataReference.CreateFromFile(path)),
            new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));

    private static string Registry(GeneratorRunResult result) =>
        result.GeneratedSources.Single(item => item.HintName == "CodeFirstRegistry.g.cs").SourceText.ToString();

    private static string SourceFor(GeneratorRunResult result, string name, string suffix) =>
        result.GeneratedSources.Single(item => item.HintName.Contains(name, StringComparison.Ordinal)
            && item.HintName.EndsWith(suffix, StringComparison.Ordinal)).SourceText.ToString();
}
