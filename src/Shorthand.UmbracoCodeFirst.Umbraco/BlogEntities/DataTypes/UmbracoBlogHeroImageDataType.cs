using Shorthand.UmbracoCodeFirst.Attributes;
using Shorthand.UmbracoCodeFirst.Metadata;

namespace Shorthand.UmbracoCodeFirst.Umbraco.BlogEntities.DataTypes;

[UCFDataType(
    "Hero image",
    typeof(UmbracoEditors.ImageCropper),
    typeof(UmbracoBlogHeroImageDataType))]
[UCFFolderPath("CodeFirst")]
public partial class UmbracoBlogHeroImageDataType;

public sealed partial class UmbracoBlogHeroImageDataType : UmbracoEditors.ImageCropper.Configuration {
    public UmbracoBlogHeroImageDataType() {
        Crops = [
            new CodeFirstMediaPickerCrop("wide", 1600, 900),
            new CodeFirstMediaPickerCrop("square", 800, 800),
        ];
    }
}
