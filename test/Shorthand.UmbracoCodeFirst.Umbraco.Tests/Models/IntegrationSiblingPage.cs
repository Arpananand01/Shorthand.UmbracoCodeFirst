using Shorthand.UmbracoCodeFirst.Attributes;

namespace Shorthand.UmbracoCodeFirst.Umbraco.Tests.Models;

[UCFDocument("Integration Sibling Page", Alias = "integrationSiblingPage")]
[UCFComposite(typeof(IntegrationCompositionBase))]
public partial class IntegrationSiblingPage {
    [UCFProperty("Sibling value", IntegrationTextDataType.Alias, Alias = "siblingValue")]
    [UCFTab("Page", 0, Alias = "page")]
    public string SiblingValue { get; } = string.Empty;
}
