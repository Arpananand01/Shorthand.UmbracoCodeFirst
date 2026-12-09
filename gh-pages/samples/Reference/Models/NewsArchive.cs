using Shorthand.UmbracoCodeFirst.Attributes;
using Shorthand.UmbracoCodeFirst.Metadata;

namespace MyProject.Models;

// <snippet:collection>
[UCFDocument("News Archive", AllowAsRoot = true, AllowedChildAliases = new[] { NewsItem.ModelTypeAlias })]
[UCFCollection(typeof(NewsCollection))]
public partial class NewsArchive;

[UCFDocument("News Item")]
public partial class NewsItem {
    [UCFProperty("Teaser", TextDataType.Alias, Alias = "newsTeaser")]
    public partial string? Teaser { get; }
}

public sealed class NewsCollection : CodeFirstCollectionConfiguration<NewsItem> {
    public NewsCollection() {
        Grid = false;
        PageSize = 25;
        OrderBy = CodeFirstCollectionSystemFields.UpdateDate;
        OrderDirection = "desc";
        Columns = [
            new(CodeFirstCollectionSystemFields.UpdateDate, "Last edited"),
            new(Alias(item => item.Teaser), "Teaser"),
            new(CodeFirstCollectionSystemFields.Published, "Published"),
        ];
    }
}
// </snippet:collection>
