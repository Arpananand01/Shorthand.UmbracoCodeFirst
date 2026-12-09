# Languages and variations

Umbraco stores culture-specific content in **languages**, and a Document Type, Element Type or
property must *vary by culture* before it can hold a different value per language. Code First can
declare both.

## Declaring languages

Declare one partial class per language with `UCFLanguage` and the culture's ISO code:

```csharp
using Shorthand.UmbracoCodeFirst.Attributes;

[UCFLanguage("en-US", IsDefault = true)]
public partial class English;

[UCFLanguage("sv-SE", Name = "Svenska", FallbackLanguage = typeof(English))]
public partial class Swedish;
```

| Argument | Kind | Description |
| -------- | ---- | ----------- |
| `isoCode` | ctor | The culture's ISO code, such as `sv-SE`. Casing is normalized, so `sv-se` becomes `sv-SE`. |
| `Name` | named (optional) | Display name. When omitted, the culture's English name is used when the language is created and is not changed afterwards. |
| `IsDefault` | named | Makes this the site's default language. |
| `IsMandatory` | named | Content must be filled in for this language before it can be published. |
| `FallbackLanguage` | named | Another `UCFLanguage` class whose values are used when a value is missing. |

The generator adds a constant with the ISO code, so code can refer to `Swedish.IsoCode` instead of
repeating the string.

How languages are synchronized:

- Languages are applied first, before templates, Data Types and Document Types. A fallback
  language is applied before the languages that fall back to it.
- A language created by code-first is owned by it and kept in step with the code: an explicit
  `Name`, `IsMandatory` and `FallbackLanguage`.
- A language that already exists with the same ISO code is **adopted** only when its settings
  already match the declaration: the same `IsMandatory` and fallback, and the same name when `Name`
  is set. This is how you take over the `en-US` language the Umbraco installer creates: declare it
  as above. There is no implicit `en-US` class. A language that was set up differently by hand is
  left unchanged and reported as skipped; change the declaration to match it, or change the
  language in the backoffice, to adopt it.
- `IsDefault = true` moves the default to that language. Synchronization never takes the default
  away from a language, so `IsDefault = false` (or leaving it out) keeps whatever the backoffice
  has.
- Languages are never deleted, and languages that are not declared in code are not touched.
  Explicit cleanup does not remove languages either.

The generator reports [UCF128](https://karl-sjogren.github.io/Shorthand.UmbracoCodeFirst/docs/analyzers/ucf128) for a duplicate ISO code
(case-insensitive), more than one default language, a `FallbackLanguage` that is not a partial
`UCFLanguage` class in the same project, a fallback cycle, an ISO code that is not a known culture,
an empty `Name`, or a language class that also declares a content type or Data Type.

## Varying by culture

Set `Variations` on the type and on each property that should have a value per language:

```csharp
[UCFDocument("Blog Post", Variations = "Culture")]
public partial class BlogPost {
    [UCFProperty("Main heading", TextDataType.Alias, Variations = "Culture")]
    public partial string MainHeading { get; }

    [UCFProperty("Publish date", DateDataType.Alias)]
    public partial DateTime PublishDate { get; }
}
```

The values are `Invariant`, `Culture`, `Segment` and `CultureAndSegment`, or a comma-separated
combination such as `"Culture, Segment"`. Leaving `Variations` out
leaves the setting in Umbraco unchanged. A property can only vary in ways its type also varies;
otherwise the generator reports [UCF127](https://karl-sjogren.github.io/Shorthand.UmbracoCodeFirst/docs/analyzers/ucf127). An unknown
value is [UCF126](https://karl-sjogren.github.io/Shorthand.UmbracoCodeFirst/docs/analyzers/ucf126). Data Types never vary.

## Reading culture values

A generated property such as `MainHeading` reads the current request's culture. A property that
varies also gets a `Get` method that reads a specific culture and segment:

```cshtml
@inherits UmbracoViewPage<BlogPost>
<h1>@Model.MainHeading</h1>
<p lang="@Swedish.IsoCode">@Model.GetMainHeading(Swedish.IsoCode, fallback: Fallback.ToLanguage)</p>
```

The method takes `culture`, `segment` and `fallback`, all optional. It is also generated on types
that compose the declaring type.

## Backoffice

The Code First dashboard lists declared languages with their ISO code, default and mandatory flags,
fallback and synchronization outcome, and shows each property's variation.
