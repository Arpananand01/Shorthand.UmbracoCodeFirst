// <snippet:languages>
using Shorthand.UmbracoCodeFirst.Attributes;

namespace MySite.Models.Languages;

// Adopts the en-US language the Umbraco installer creates and keeps it as the default.
[UCFLanguage("en-US", IsDefault = true)]
public partial class English;

[UCFLanguage("sv-SE", Name = "Svenska", FallbackLanguage = typeof(English))]
public partial class Swedish;
// </snippet:languages>
