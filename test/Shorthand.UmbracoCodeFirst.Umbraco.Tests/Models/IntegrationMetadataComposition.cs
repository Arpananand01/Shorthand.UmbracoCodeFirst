using Shorthand.UmbracoCodeFirst.Attributes;

namespace Shorthand.UmbracoCodeFirst.Umbraco.Tests.Models;

[UCFDocument("Integration Metadata Composition", Alias = "integrationMetadataComposition")]
public partial class IntegrationMetadataComposition {
    [UCFProperty("Metadata value", IntegrationTextDataType.Alias, Alias = "metadataValue")]
    [UCFGroup("Metadata", 0, Alias = "metadata")]
    public string MetadataValue { get; } = string.Empty;
}
