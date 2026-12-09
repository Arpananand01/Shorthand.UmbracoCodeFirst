using Shorthand.UmbracoCodeFirst.Attributes;

namespace MyProject.Models;

// <snippet:languages>
// Adopts the en-US language the Umbraco installer creates and keeps it the default.
[UCFLanguage("en-US", IsDefault = true)]
public partial class English;

[UCFLanguage("sv-SE", Name = "Svenska", IsMandatory = true, FallbackLanguage = typeof(English))]
public partial class Swedish;
// </snippet:languages>

// <snippet:iso-code>
public static class CultureExample {
    // The generator adds an IsoCode constant to every language class.
    public static string? GetSwedishTitle(ArticlePage page) => page.GetTitle(Swedish.IsoCode);
}
// </snippet:iso-code>
