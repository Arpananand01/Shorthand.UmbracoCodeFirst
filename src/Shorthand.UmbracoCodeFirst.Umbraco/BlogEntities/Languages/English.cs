using Shorthand.UmbracoCodeFirst.Attributes;

namespace Shorthand.UmbracoCodeFirst.Umbraco.BlogEntities.Languages;

// Adopts the en-US language the Umbraco installer creates and keeps it as the default.
[UCFLanguage("en-US", IsDefault = true)]
public partial class English;
