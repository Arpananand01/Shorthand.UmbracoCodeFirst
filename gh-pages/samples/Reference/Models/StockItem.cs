using Shorthand.UmbracoCodeFirst.Attributes;

namespace MyProject.Models;

// <snippet:validation>
[UCFElementType("Stock Item")]
public partial class StockItem {
    [UCFProperty("SKU", TextDataType.Alias, Alias = "sku")]
    [SkuValidation]
    public partial string? Sku { get; }

    [UCFProperty("Replacement SKU", TextDataType.Alias)]
    [SkuValidation]
    public partial string? ReplacementSku { get; }

    [UCFProperty("Year", TextDataType.Alias)]
    [UCFValidation(@"^\d{4}$", "Enter a four-digit year.")]
    public partial string? Year { get; }
}

public sealed class SkuValidationAttribute()
    : UCFValidationAttribute(@"^[A-Z0-9-]{4,32}$", "Use 4-32 uppercase letters, digits or hyphens.");
// </snippet:validation>
