using Shorthand.UmbracoCodeFirst.Attributes;

namespace Shorthand.UmbracoCodeFirst.Umbraco.Tests.Models;

[UCFDocument("Integration Composition Base", Alias = "integrationCompositionBase")]
public partial class IntegrationCompositionBase {
    [UCFProperty("Shared title", IntegrationTextDataType.Alias, Alias = "sharedTitle")]
    [UCFGroup("Shared", 0, Alias = "shared")]
    public string SharedTitle { get; } = string.Empty;
}
