// <snippet:blog-index>
using MySite.Models.DataTypes;
using Shorthand.UmbracoCodeFirst;
using Shorthand.UmbracoCodeFirst.Attributes;
using Shorthand.UmbracoCodeFirst.Metadata;

namespace MySite.Models.Documents;

// <snippet:blog-index-class>
[UCFDocument(
    "Blog",
    Alias = "blogIndex",
    Icon = UmbracoIcons.Newspaper,
    Variations = "Culture",
    AllowedChildAliases = new[] { BlogPost.ModelTypeAlias },
    DefaultTemplateAlias = UmbracoTemplates.BlogIndex,
    AllowedTemplateAliases = [UmbracoTemplates.BlogIndex, UmbracoTemplates.Blog.Rss])]
[UCFComposite(typeof(SeoComposition))]
[UCFCollection(typeof(BlogPostCollection))]
[UCFDescription("Lists the blog posts below it.")]
[UCFFolderPath("Pages")]
public partial class BlogIndex {
    [UCFProperty("Title", HeadingDataType.Alias, Mandatory = true, Variations = "Culture")]
    [ContentTab]
    public partial string? Title { get; }

    [UCFProperty("Introduction", SummaryDataType.Alias, SortOrder = 1, Variations = "Culture")]
    [ContentTab]
    public partial string? Introduction { get; }
}
// </snippet:blog-index-class>

// <snippet:blog-post-collection>
public sealed class BlogPostCollection : CodeFirstCollectionConfiguration<BlogPost> {
    public BlogPostCollection() {
        Grid = false;
        PageSize = 25;
        OrderBy = Alias(post => post.PublishDate);
        OrderDirection = "desc";
        Columns = [
            new CodeFirstCollectionColumn(Alias(post => post.PublishDate), "Publish date"),
            new CodeFirstCollectionColumn(BlogPost.PropertyAliases.ReadingTime, "Reading time"),
            new CodeFirstCollectionColumn(CodeFirstCollectionSystemFields.UpdateDate, "Last edited"),
            new CodeFirstCollectionColumn(CodeFirstCollectionSystemFields.Published, "Published"),
        ];
    }
}
// </snippet:blog-post-collection>
// </snippet:blog-index>
