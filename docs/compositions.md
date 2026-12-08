# Compositions

Umbraco content types can be composed of other content types of the same kind: Document Types of
Document Types, Element Types of Element Types, Media Types of Media Types and Member Types of
Member Types. C# inheritance cannot express a type composed of several others, so composition is
declared explicitly:

```csharp
[UCFDocument("SEO composition")]
public partial class SeoComposition { /* properties */ }

[UCFDocument("Product Page")]
[UCFComposite(typeof(SeoComposition))]
[UCFComposite(typeof(Article))]
public partial class ProductPage { /* properties */ }
```

`UCFComposite` is repeatable, class-targeted and not inherited. The target must have the same kind
as the consumer: `UCFDocument` for documents, `UCFElementType` for elements, `UCFMedia` for media
and `UCFMember` for members.

```csharp
[UCFMedia("Media Metadata")]
public partial class MediaMetadata { /* properties */ }

[UCFMedia("Image Asset")]
[UCFComposite(typeof(MediaMetadata))]
public partial class ImageAsset { /* properties */ }
```

## Generated published models

Published models, and therefore the generated composite interfaces below, are only generated for
Document and Element Types. Media and Member Types get a `PropertyAliases` class with their own
declared properties; composed properties are not added to it.


For a composition target in the same compilation, the generator emits an interface named after the
target with an `I` prefix, such as `ISeoComposition`. Document interfaces extend `IPublishedContent`;
element interfaces extend `IPublishedElement`. Both the composite model and its consuming models
implement the interface. Nested compositions inherit their ancestor interfaces, and consumers expose
all composed properties, including their `PropertyAliases` constants.

The declaring composite also provides static getters, such as
`SeoComposition.GetTitle(ISeoComposition model, IPublishedValueFallback fallback)`. The consumer
properties delegate to these getters. Shared properties reached through multiple composition paths
are emitted once.

Generated contracts and properties are supported only when the composing and composed models are
in the same compilation. A referenced project's composite still contributes its alias to registry
metadata, but its generated interface and properties are not added to the consuming model.

## Compile-time validation

| Rule | Reports |
| ---- | ------- |
| [UCF106](https://karl-sjogren.github.io/Shorthand.UmbracoCodeFirst/docs/analyzers/ucf106) | Target is not a code-first content type. |
| [UCF107](https://karl-sjogren.github.io/Shorthand.UmbracoCodeFirst/docs/analyzers/ucf107) | Duplicate composition, a type composing itself, or a composition cycle. |
| [UCF110](https://karl-sjogren.github.io/Shorthand.UmbracoCodeFirst/docs/analyzers/ucf110) | The composing and composed types have different kinds. |
| [UCF125](https://karl-sjogren.github.io/Shorthand.UmbracoCodeFirst/docs/analyzers/ucf125) | A generated composite member or interface conflicts with another member or type. |

## Metadata

The generator resolves each `typeof(...)` to the target's alias and stores the sorted,
de-duplicated list in `CodeFirstDefinition.CompositionAliases`.

## Synchronization behaviour

- **Ordering** – composed types are synchronized before the types that compose them.
- **Adding** – missing compositions are added with Umbraco's `AddContentType`. A composition alias
  that does not exist in Umbraco fails the composing type with a descriptive message.
- **Ownership** – each composition added by code-first is recorded in Umbraco's persisted
  key/value store rather than the composing type's editor-facing description.
- **Removing** – synchronization never removes a composition. Removing a composition deletes the
  content stored in its properties (Umbraco 19 deletes the property data), so a composition that is
  no longer declared stays on the type, keeps its ownership record and is listed as a `Composition`
  candidate in [explicit cleanup](cleanup.md). Compositions added manually in the backoffice are
  never candidates.
- Compositions of non-owned types are never changed.

The sample `Article` and `ProductPage` compose `SeoComposite` and `HappySparkles`; `CoolElement`
composes `CompositeElement`; the `ImageAsset` Media Type composes `MediaMetadata`.
