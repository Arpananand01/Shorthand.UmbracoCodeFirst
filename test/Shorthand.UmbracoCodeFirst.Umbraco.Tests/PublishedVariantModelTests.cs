using Shorthand.UmbracoCodeFirst.Umbraco.BlogEntities.Documents;
using Shorthand.UmbracoCodeFirst.Umbraco.BlogEntities.Languages;
using Umbraco.Cms.Core.Models.PublishedContent;

namespace Shorthand.UmbracoCodeFirst.Umbraco.Tests;

public class PublishedVariantModelTests {
    [Fact]
    public void GetMainHeading_SpecificCulture_ReadsThatCultureWhileThePropertyReadsTheCurrentOne() {
        // Arrange
        var content = A.Fake<IPublishedContent>();
        var property = A.Fake<IPublishedProperty>();
        var fallback = A.Fake<IPublishedValueFallback>();
        A.CallTo(() => content.GetProperty("mainHeading")).Returns(property);
        A.CallTo(() => property.HasValue(A<string?>._, A<string?>._)).Returns(true);
        A.CallTo(() => property.GetValue(null, null)).Returns("Hello");
        A.CallTo(() => property.GetValue(Swedish.IsoCode, null)).Returns("Hej");

        // Act
        var model = new BlogPost(content, fallback);
        var current = model.MainHeading;
        var swedish = model.GetMainHeading(Swedish.IsoCode);

        // Assert
        current.ShouldBe("Hello");
        swedish.ShouldBe("Hej");
    }
}
