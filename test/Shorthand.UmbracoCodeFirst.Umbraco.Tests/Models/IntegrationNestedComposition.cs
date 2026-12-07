using Shorthand.UmbracoCodeFirst.Attributes;

namespace Shorthand.UmbracoCodeFirst.Umbraco.Tests.Models;

[UCFDocument("Integration Nested Composition", Alias = "integrationNestedComposition")]
[UCFComposite(typeof(IntegrationCompositionBase))]
public partial class IntegrationNestedComposition {
    [UCFProperty("Nested value", IntegrationTextDataType.Alias, Alias = "nestedValue")]
    [UCFGroup("Nested", 1, Alias = "nested")]
    public string NestedValue { get; } = string.Empty;
}
