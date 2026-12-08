using Shorthand.UmbracoCodeFirst.Attributes;
using Shorthand.UmbracoCodeFirst.Metadata;

namespace Shorthand.UmbracoCodeFirst.Umbraco.BlogEntities.DataTypes;

[UCFDataType(
    "Accent color",
    typeof(UmbracoEditors.ColorPicker),
    typeof(UmbracoBlogAccentColorDataType))]
[UCFFolderPath("CodeFirst")]
public partial class UmbracoBlogAccentColorDataType;

public sealed partial class UmbracoBlogAccentColorDataType : UmbracoEditors.ColorPicker.Configuration {
    public UmbracoBlogAccentColorDataType() {
        UseLabel = true;
        Items = [
            new CodeFirstColorPickerItem("#3544b1", "Umbraco blue"),
            new CodeFirstColorPickerItem("#f5c1bc", "Blush"),
            new CodeFirstColorPickerItem("#1b264f", "Midnight"),
        ];
    }
}
