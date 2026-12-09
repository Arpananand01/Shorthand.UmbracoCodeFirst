using Shorthand.UmbracoCodeFirst.Attributes;

namespace MyProject.Models;

// <snippet:description>
[UCFElementType("FAQ Item")]
[UCFDescription("A question and its answer, used in FAQ blocks.")]
public partial class FaqItem {
    [UCFProperty("Question", TextDataType.Alias)]
    [UCFDescription("Phrase it the way a visitor would ask it.")]
    public partial string? Question { get; }

    [UCFProperty("Answer", LongTextDataType.Alias)]
    public partial string? Answer { get; }
}
// </snippet:description>
