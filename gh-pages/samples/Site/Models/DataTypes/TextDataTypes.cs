using Shorthand.UmbracoCodeFirst.Attributes;
using Shorthand.UmbracoCodeFirst.PropertyEditors;

namespace MySite.Models.DataTypes;

// <snippet:text-data-type>
// No configuration: the editor's defaults are used. The explicit Alias replaces the derived "text".
[UCFDataType("Text", typeof(UmbracoEditors.TextBox), Alias = "plainText")]
[UCFFolderPath("My Site")]
public partial class TextDataType;
// </snippet:text-data-type>

// <snippet:summary-data-type>
// The configuration class can be the data type class itself.
[UCFDataType("Summary", typeof(UmbracoEditors.TextArea), typeof(SummaryDataType))]
[UCFFolderPath("My Site")]
public sealed partial class SummaryDataType : UmbracoEditors.TextArea.Configuration {
    public SummaryDataType() {
        Rows = 3;
        MaxChars = 300;
    }
}
// </snippet:summary-data-type>

// <snippet:email-data-type>
[UCFDataType("Email", typeof(UmbracoEditors.EmailAddress))]
[UCFFolderPath("My Site")]
public partial class EmailDataType;
// </snippet:email-data-type>

// <snippet:reading-time-data-type>
// Raw configuration JSON, for settings that have no typed property or for third-party editors.
[UCFDataType(
    "Reading time",
    typeof(UmbracoEditors.Integer),
    ConfigurationJson = """{ "step": 1, "validationRange": { "min": 1, "max": 120 } }""")]
[UCFFolderPath("My Site")]
public partial class ReadingTimeDataType;
// </snippet:reading-time-data-type>
