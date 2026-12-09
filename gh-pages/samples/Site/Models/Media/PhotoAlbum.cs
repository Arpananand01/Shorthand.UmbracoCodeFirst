// <snippet:photo-album>
using Shorthand.UmbracoCodeFirst;
using Shorthand.UmbracoCodeFirst.Attributes;
using Shorthand.UmbracoCodeFirst.Metadata;

namespace MySite.Models.Media;

[UCFMedia("Photo album", Icon = UmbracoIcons.PhotoAlbum, AllowAsRoot = true, AllowedChildAliases = ["photo"])]
[UCFCollection(typeof(PhotoAlbumCollection))]
public partial class PhotoAlbum;

public sealed class PhotoAlbumCollection : CodeFirstCollectionConfiguration<Photo> {
    public PhotoAlbumCollection() {
        List = false;
        OrderBy = CodeFirstCollectionSystemFields.Name;
        OrderDirection = "asc";
        PageSize = 50;
        Columns = [
            new CodeFirstCollectionColumn(CodeFirstCollectionSystemFields.Name, "Name"),
            new CodeFirstCollectionColumn(Alias(photo => photo.AltText), "Alternative text"),
        ];
    }
}
// </snippet:photo-album>
