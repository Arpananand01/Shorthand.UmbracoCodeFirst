using Shorthand.UmbracoCodeFirst.Attributes;

namespace Shorthand.UmbracoCodeFirst.Umbraco.Tests.Models;

[UCFDocument("Integration Composed Page", Alias = "integrationComposedPage")]
[UCFComposite(typeof(IntegrationNestedComposition))]
[UCFComposite(typeof(IntegrationMetadataComposition))]
public partial class IntegrationComposedPage {
    [UCFProperty("Page title", IntegrationTextDataType.Alias, Alias = "pageTitle")]
    [UCFTab("Page", 0, Alias = "page")]
    public string PageTitle { get; } = string.Empty;
}
