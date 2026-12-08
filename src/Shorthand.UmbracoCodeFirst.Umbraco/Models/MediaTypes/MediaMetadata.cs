using Shorthand.UmbracoCodeFirst.Attributes;
using Shorthand.UmbracoCodeFirst.Umbraco.Models.DataTypes;

namespace Shorthand.UmbracoCodeFirst.Umbraco.Models.MediaTypes;

[UCFMedia("Media Metadata", Icon = UmbracoIcons.Info)]
[UCFFolderPath("Assets/Compositions")]
[UCFDescription("Credit and copyright fields shared by code-first Media Types through UCFComposite.")]
public partial class MediaMetadata {
    [UCFProperty("Credit", CodeFirstTextDataType.Alias)]
    [MediaMetadataGroup]
    public string? Credit { get; set; }

    [UCFProperty("Copyright", CodeFirstTextDataType.Alias, SortOrder = 1)]
    [MediaMetadataGroup]
    public string? Copyright { get; set; }
}

internal sealed class MediaMetadataGroupAttribute : UCFGroupAttribute {
    public MediaMetadataGroupAttribute()
        : base("Metadata", 10) {
        Alias = "metadata";
    }
}
