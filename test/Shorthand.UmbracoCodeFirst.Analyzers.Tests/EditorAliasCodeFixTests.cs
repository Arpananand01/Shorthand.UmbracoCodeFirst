using VerifyFixCS = Shorthand.UmbracoCodeFirst.Analyzers.Tests.RoslynUtils.CSharpCodeFixVerifier<Shorthand.UmbracoCodeFirst.Analyzers.EditorAliasAnalyzer, Shorthand.UmbracoCodeFirst.Analyzers.EditorAliasCodeFixProvider>;

namespace Shorthand.UmbracoCodeFirst.Analyzers.Tests;

public class EditorAliasCodeFixTests : AnalyzerTestBase {
    [Theory]
    [InlineData("Umbraco.TextBok")]
    [InlineData("umbraco.textbox")]
    public async Task ChangeAlias_CloseMisspelling_ReplacesWithCatalogAliasAsync(string misspelled) {
        // Arrange
        var source = Source($$"""
            using Shorthand.UmbracoCodeFirst.Attributes;
            [UCFDataType("Title", "{{misspelled}}", "Umb.PropertyEditorUi.TextBox")]
            public partial class [|TitleDataType|];
            """);
        var fixedSource = Source("""
            using Shorthand.UmbracoCodeFirst.Attributes;
            [UCFDataType("Title", "Umbraco.TextBox", "Umb.PropertyEditorUi.TextBox")]
            public partial class TitleDataType;
            """);

        // Act & Assert
        await VerifyFixCS.VerifyCodeFixAsync(
            source,
            fixedSource,
            $"{nameof(EditorAliasCodeFixProvider)}.Umbraco.TextBox",
            [("umbraco-property-editors.json", EditorMetadata)]);
    }

    [Fact]
    public async Task ChangeAlias_NothingClose_OffersNoFixAsync() {
        // Arrange
        var source = Source("""
            using Shorthand.UmbracoCodeFirst.Attributes;
            [UCFDataType("Title", "Acme.Something", "Umb.PropertyEditorUi.TextBox")]
            public partial class [|TitleDataType|];
            """);

        // Act & Assert
        await VerifyFixCS.VerifyNoCodeFixAsync(source, additionalFiles: [("umbraco-property-editors.json", EditorMetadata)]);
    }
}
