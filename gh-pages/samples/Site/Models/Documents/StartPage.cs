// <snippet:start-page>
using MySite.Models.DataTypes;
using Shorthand.UmbracoCodeFirst;
using Shorthand.UmbracoCodeFirst.Attributes;
using Umbraco.Cms.Core.Models.Blocks;
using Umbraco.Cms.Core.Models.PublishedContent;

namespace MySite.Models.Documents;

[UCFDocument(
    "Start Page",
    Icon = UmbracoIcons.Home,
    AllowAsRoot = true,
    Variations = "Culture",
    AllowedChildAliases = new[] { BlogIndex.ModelTypeAlias },
    DefaultTemplateAlias = UmbracoTemplates.StartPage,
    AllowedTemplateAliases = [UmbracoTemplates.StartPage])]
[UCFComposite(typeof(SeoComposition))]
[UCFDescription("The home page. Create one at the root of the content tree.")]
[UCFFolderPath("Pages")]
public partial class StartPage {
    // <snippet:start-page-blocks>
    [UCFProperty("Hero", HeroDataType.Alias, Variations = "Culture")]
    [ContentTab]
    public partial BlockListItem? Hero { get; }

    [UCFProperty("Page content", PageGridDataType.Alias, SortOrder = 1, Variations = "Culture")]
    [ContentTab]
    public partial BlockGridModel? PageContent { get; }

    [UCFProperty(
        "Site settings",
        SiteSettingsPickerDataType.Alias,
        Mandatory = true,
        MandatoryMessage = "Pick the Site settings element from the library.")]
    [SettingsTab]
    public partial IEnumerable<IPublishedElement>? SiteSettings { get; }
    // </snippet:start-page-blocks>
}
// </snippet:start-page>
