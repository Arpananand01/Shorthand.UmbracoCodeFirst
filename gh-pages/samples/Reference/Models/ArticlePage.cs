using Shorthand.UmbracoCodeFirst;
using Shorthand.UmbracoCodeFirst.Attributes;

namespace MyProject.Models;

// <snippet:document>
[UCFDocument(
    "Article Page",
    Icon = UmbracoIcons.Article,
    AllowAsRoot = true,
    AllowedTemplateAliases = [UmbracoTemplates.Article],
    DefaultTemplateAlias = UmbracoTemplates.Article,
    AllowedChildAliases = new[] { ArticleComment.ModelTypeAlias },
    Variations = "Culture")]
[UCFDescription("A news article with comments below it.")]
[UCFFolderPath("Pages/News")]
public partial class ArticlePage {
    [UCFProperty("Title", TextDataType.Alias, Mandatory = true, Variations = "Culture")]
    public partial string? Title { get; }

    [UCFProperty("Published On", DateDataType.Alias, Alias = "publishedOn")]
    public partial DateTime? PublishDate { get; }
}

[UCFDocument("Article Comment", Icon = UmbracoIcons.Message)]
public partial class ArticleComment {
    [UCFProperty("Comment", LongTextDataType.Alias)]
    public partial string? Comment { get; }
}
// </snippet:document>

// <snippet:explicit-alias>
[UCFDocument("Home Page", Alias = "home", Icon = UmbracoIcons.Home, AllowAsRoot = true)]
public partial class HomePage;
// </snippet:explicit-alias>
