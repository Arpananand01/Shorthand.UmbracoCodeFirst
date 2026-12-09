using Shorthand.UmbracoCodeFirst.Attributes;

namespace MyProject.Models;

// <snippet:folder-path>
// Created in Settings > Document Types > Blocks > Text, creating both folders when they are missing.
[UCFElementType("Quote")]
[UCFFolderPath("Blocks/Text")]
public partial class Quote {
    [UCFProperty("Quote Text", LongTextDataType.Alias)]
    public partial string? QuoteText { get; }
}
// </snippet:folder-path>
