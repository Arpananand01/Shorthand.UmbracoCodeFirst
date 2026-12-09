---
sidebar_position: 3
title: "UCFComposite"
---

# UCFComposite

`UCFCompositeAttribute` adds a composition: the composing type gets all properties, groups and tabs of
the composed type. Use it instead of C# inheritance, which the generator does not follow.

## Usage

```csharp
[AttributeUsage(AttributeTargets.Class, AllowMultiple = true, Inherited = false)]
public sealed class UCFCompositeAttribute(Type documentType) : Attribute
```

- Targets: classes with a type attribute.
- `AllowMultiple`: `true`, one attribute per composition. Inherited: no. Sealed: yes.

## Constructor

```csharp
public UCFCompositeAttribute(Type documentType)
```

| Parameter | Description |
| --------- | ----------- |
| `documentType` | The composed type: a class in the same project with `UCFDocument`, `UCFElementType`, `UCFMedia` or `UCFMember`. Despite the name it can be any of these kinds, as long as both sides are the same kind. |

## Properties

| Property | Type | Default | Description |
| -------- | ---- | ------- | ----------- |
| `DocumentType` | `Type` | – | The composed type, from the constructor. |

## Behaviour

- **Registry.** The generator stores the composed aliases, distinct and sorted, in
  `CodeFirstDefinition.CompositionAliases`. Synchronization orders content types so compositions are
  created before the types that use them.
- **Adding and removing.** Missing compositions are added on every run. A composition is never removed by
  synchronization: when you remove the attribute, the composition stays until you run the backoffice
  cleanup action, because removing it deletes the stored values of its properties.
- **Validation.** The composed type must be a code-first content type ([UCF106](../../analyzers/ucf106.md)),
  of the same kind ([UCF110](../../analyzers/ucf110.md)), without duplicates or cycles
  ([UCF107](../../analyzers/ucf107.md)). At runtime an unknown composition fails the item.
- **Published models.** For Document and Element Types, the composed type gets a generated interface
  `I<Name>` (for example `ISearchMetadata`) with its properties, plus a static `Get<Property>(I<Name> that,
  IPublishedValueFallback ...)` method per property. Every composing model implements the interface and
  gets the composed properties. A generated member that would clash with an existing one is
  [UCF125](../../analyzers/ucf125.md).

## Diagnostics

- [UCF106](../../analyzers/ucf106.md) Invalid composition target
- [UCF107](../../analyzers/ucf107.md) Invalid composition graph
- [UCF110](../../analyzers/ucf110.md) Incompatible composition type
- [UCF125](../../analyzers/ucf125.md) Conflicting generated composite member

## Example

```csharp snippet="Reference/Models/CampaignPage.cs#composite" title="Models/CampaignPage.cs"
```

Code can target the composition through the generated interface:

```csharp snippet="Reference/Models/CampaignPage.cs#composite-usage" title="Models/CampaignPage.cs"
```
