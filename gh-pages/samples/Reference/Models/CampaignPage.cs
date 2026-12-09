using Shorthand.UmbracoCodeFirst.Attributes;

namespace MyProject.Models;

// <snippet:composite>
[UCFDocument("Search Metadata")]
[UCFFolderPath("Compositions")]
public partial class SearchMetadata {
    [UCFProperty("Meta Description", LongTextDataType.Alias)]
    public partial string? MetaDescription { get; }
}

[UCFDocument("Campaign Page")]
[UCFComposite(typeof(SearchMetadata))]
public partial class CampaignPage {
    [UCFProperty("Campaign Name", TextDataType.Alias)]
    public partial string? CampaignName { get; }
}
// </snippet:composite>

// <snippet:composite-usage>
public static class SearchMetadataExtensions {
    // CampaignPage implements the generated ISearchMetadata interface, so code can target the composition.
    public static string? GetMetaDescription(ISearchMetadata page) => page.MetaDescription;
}
// </snippet:composite-usage>
