// <snippet:heading-data-type>
using Shorthand.UmbracoCodeFirst.Attributes;
using Shorthand.UmbracoCodeFirst.PropertyEditors;

namespace Docs.Samples.Models.DataTypes;

[UCFDataType("Heading", typeof(UmbracoEditors.TextBox), typeof(HeadingConfiguration))]
public partial class HeadingDataType;

public sealed class HeadingConfiguration : UmbracoEditors.TextBox.Configuration {
    public HeadingConfiguration() {
        MaxChars = 80;
    }
}
// </snippet:heading-data-type>
