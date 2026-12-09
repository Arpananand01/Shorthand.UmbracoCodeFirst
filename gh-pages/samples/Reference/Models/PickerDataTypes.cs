using Shorthand.UmbracoCodeFirst.Attributes;
using Shorthand.UmbracoCodeFirst.Metadata;
using Shorthand.UmbracoCodeFirst.PropertyEditors;
using Umbraco.Cms.Core.Models;
using Umbraco.Cms.Core.PropertyEditors.ValueConverters;

namespace MyProject.Models;

// <snippet:media-picker>
[UCFDataType("Gallery Images", typeof(UmbracoEditors.MediaPicker), typeof(GalleryImagesConfiguration))]
public partial class GalleryImagesDataType;

public sealed class GalleryImagesConfiguration : UmbracoEditors.MediaPicker.Configuration {
    public GalleryImagesConfiguration() {
        AcceptedMediaTypeKeys = [global::Umbraco.Cms.Core.Constants.MediaTypes.Guids.ImageGuid];
        Multiple = true;
        ValidationLimit = new(Min: 1, Max: 12);
        EnableLocalFocalPoint = true;
        Crops = [new("thumbnail", 400, 300)];
    }
}
// </snippet:media-picker>

// <snippet:media-picker-single>
[UCFDataType("Teaser Image", typeof(UmbracoEditors.MediaPickerSingle), typeof(TeaserImageConfiguration))]
public partial class TeaserImageDataType;

public sealed class TeaserImageConfiguration : UmbracoEditors.MediaPickerSingle.Configuration {
    public TeaserImageConfiguration() {
        AcceptedMediaTypeKeys = [global::Umbraco.Cms.Core.Constants.MediaTypes.Guids.ImageGuid];
        Crops = [new("wide", 1600, 900)];
    }
}
// </snippet:media-picker-single>

// <snippet:color-picker>
[UCFDataType("Brand Color", typeof(UmbracoEditors.ColorPicker), typeof(BrandColorConfiguration))]
public partial class BrandColorDataType;

public sealed class BrandColorConfiguration : UmbracoEditors.ColorPicker.Configuration {
    public BrandColorConfiguration() {
        UseLabel = true;
        Items = [new("#d62828", "Red"), new("1d3557", "Navy")];
    }
}
// </snippet:color-picker>

// <snippet:check-box-list>
[UCFDataType("Topics", typeof(UmbracoEditors.CheckBoxList), typeof(TopicsConfiguration))]
public partial class TopicsDataType;

public sealed class TopicsConfiguration : UmbracoEditors.CheckBoxList.Configuration {
    public TopicsConfiguration() {
        Items = ["Umbraco", ".NET", "Frontend"];
    }
}
// </snippet:check-box-list>

// <snippet:document-picker>
[UCFDataType("Related Article", typeof(UmbracoEditors.DocumentPicker), typeof(RelatedArticleConfiguration))]
public partial class RelatedArticleDataType;

public sealed class RelatedArticleConfiguration : UmbracoEditors.DocumentPicker.Configuration {
    public RelatedArticleConfiguration() {
        // Open the picker at the site root: the nearest ancestor of the edited page that has a domain.
        DynamicRoot = new(CodeFirstDynamicRootOrigin.Site);
    }
}
// </snippet:document-picker>

// <snippet:image-cropper>
[UCFDataType("Hero Crop", typeof(UmbracoEditors.ImageCropper), typeof(HeroCropConfiguration))]
public partial class HeroCropDataType;

public sealed class HeroCropConfiguration : UmbracoEditors.ImageCropper.Configuration {
    public HeroCropConfiguration() {
        Crops = [new("wide", 1600, 900), new("square", 800, 800)];
    }
}
// </snippet:image-cropper>

// <snippet:picker-usage>
[UCFDocument("Gallery Page")]
public partial class GalleryPage {
    [UCFProperty("Images", GalleryImagesDataType.Alias)]
    public partial IEnumerable<MediaWithCrops>? Images { get; }

    [UCFProperty("Teaser", TeaserImageDataType.Alias)]
    public partial MediaWithCrops? Teaser { get; }

    [UCFProperty("Accent", BrandColorDataType.Alias)]
    public partial ColorPickerValueConverter.PickedColor? Accent { get; }

    [UCFProperty("Topics", TopicsDataType.Alias)]
    public partial IEnumerable<string>? Topics { get; }
}
// </snippet:picker-usage>
