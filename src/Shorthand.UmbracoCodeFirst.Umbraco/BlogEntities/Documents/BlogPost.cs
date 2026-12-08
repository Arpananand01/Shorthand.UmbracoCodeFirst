using Shorthand.UmbracoCodeFirst.Attributes;
using Shorthand.UmbracoCodeFirst.Umbraco.BlogEntities.DataTypes;
using Umbraco.Cms.Core.Models.Blocks;

namespace Shorthand.UmbracoCodeFirst.Umbraco.BlogEntities.Documents;

[UCFDocument(
    "Blog Post",
    Icon = UmbracoIcons.Star,
    AllowAsRoot = false,
    Variations = "Culture",
    DefaultTemplateAlias = UmbracoTemplates.BlogPost,
    AllowedTemplateAliases = new[] { UmbracoTemplates.BlogPost })]
[UCFComposite(typeof(SeoComposite2))]
[UCFHistoryCleanup(KeepAllVersionsNewerThanDays = 7, KeepLatestVersionPerDayForDays = 90)]
public partial class BlogPost {
    [UCFProperty(
        "Main heading",
        UmbracoBlogTextDataType.Alias,
        SortOrder = 0,
        Mandatory = true,
        Variations = "Culture")]
    [UCFDescription("The main heading for the blog post.")]
    [ContentTab]
    public partial string MainHeading { get; }

    [UCFProperty(
        "Publish date",
        UmbracoBlogPublishDateDataType.Alias,
        SortOrder = 1,
        Mandatory = true)]
    [UCFDescription("The editorial publish date for the blog post.")]
    [ContentTab]
    public partial DateTime PublishDate { get; }

    [UCFProperty(
        "Main content",
        UmbracoBlogPostContentDataType.Alias,
        SortOrder = 2,
        Variations = "Culture")]
    [UCFDescription("The main content for the blog post.")]
    [ContentTab]
    public partial IEnumerable<BlockListItem> MainContent { get; }

    [UCFProperty(
        "Tags",
        UmbracoBlogTagsDataType.Alias,
        SortOrder = 3)]
    [UCFDescription("The tags for the blog post.")]
    [ContentTab]
    public partial IEnumerable<string> Tags { get; }
}
