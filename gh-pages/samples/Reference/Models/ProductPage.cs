using Shorthand.UmbracoCodeFirst.Attributes;
using Umbraco.Cms.Core.Models;

namespace MyProject.Models;

// <snippet:property>
[UCFDocument("Product Page", Variations = "Culture")]
public partial class ProductPage {
    [UCFProperty(
        "Product Name",
        TextDataType.Alias,
        Alias = "productName",
        SortOrder = 1,
        Mandatory = true,
        MandatoryMessage = "Every product needs a name.",
        LabelOnTop = true,
        Variations = "Culture")]
    [UCFDescription("Shown as the page heading and in listings.")]
    public partial string? ProductName { get; }

    // An existing Data Type, here Umbraco's built-in single image picker, referenced by key. A Media Picker
    // returns a list in Umbraco 19, even when it only allows one item.
    [UCFProperty("Image", DataTypeKey = global::Umbraco.Cms.Core.Constants.DataTypes.Guids.MediaPicker3SingleImage, SortOrder = 2)]
    public partial IEnumerable<MediaWithCrops>? Image { get; }
}
// </snippet:property>
