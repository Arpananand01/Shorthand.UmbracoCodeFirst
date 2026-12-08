using Shorthand.UmbracoCodeFirst.Backoffice.Synchronization;
using Umbraco.Cms.Core.Models;

namespace Shorthand.UmbracoCodeFirst.Backoffice.Tests;

public class VariationParsingTests {
    [Theory]
    [InlineData("Invariant", ContentVariation.Nothing)]
    [InlineData("nothing", ContentVariation.Nothing)]
    [InlineData("Culture", ContentVariation.Culture)]
    [InlineData(" segment ", ContentVariation.Segment)]
    [InlineData("CultureAndSegment", ContentVariation.CultureAndSegment)]
    [InlineData("Culture, Segment", ContentVariation.CultureAndSegment)]
    [InlineData("Invariant,Culture", ContentVariation.Culture)]
    public void ParseVariations_ValidValue_ReturnsVariation(string value, ContentVariation expected) {
        // Act
        var result = UmbracoCodeFirstDefinitionStore.ParseVariations(value, "property 'heading'");

        // Assert
        result.ShouldBe(expected);
    }

    [Theory]
    [InlineData("")]
    [InlineData("Language")]
    [InlineData("Culture,")]
    [InlineData("1")]
    public void ParseVariations_InvalidValue_Throws(string value) {
        // Act & Assert
        Should.Throw<InvalidOperationException>(() => UmbracoCodeFirstDefinitionStore.ParseVariations(value, "property 'heading'"))
            .Message.ShouldContain($"'{value}' is invalid");
    }
}
