using Shorthand.UmbracoCodeFirst.Attributes;

namespace Shorthand.UmbracoCodeFirst.Umbraco.Tests.Models;

[UCFElementType("Integration Element", Alias = "integrationElement", AllowInLibrary = true, Icon = "icon-element")]
[UCFDescription("An integration element.")]
[UCFFolderPath("Integration/Elements")]
public partial class IntegrationElement {
    [UCFProperty("Element text", IntegrationTextDataType.Alias, Alias = "elementText")]
    [UCFGroup("Content", 0, Alias = "content")]
    public string ElementText { get; } = string.Empty;
}
