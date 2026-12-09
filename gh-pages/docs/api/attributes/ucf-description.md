---
sidebar_position: 5
title: "UCFDescription"
---

# UCFDescription

`UCFDescriptionAttribute` sets the description of a content type or a property. Editors see property
descriptions below the property label, and type descriptions when they create content.

## Usage

```csharp
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Property, Inherited = false, AllowMultiple = false)]
public sealed class UCFDescriptionAttribute(string description) : Attribute
```

- Targets: classes with [`UCFDocument`](ucf-document.md), [`UCFElementType`](ucf-element-type.md),
  [`UCFMedia`](ucf-media.md) or [`UCFMember`](ucf-member.md), and properties with
  [`UCFProperty`](ucf-property.md).
- `AllowMultiple`: `false`. Inherited: no. Sealed: yes.

## Constructor

```csharp
public UCFDescriptionAttribute(string description)
```

| Parameter | Description |
| --------- | ----------- |
| `description` | The description text. Umbraco renders Markdown in property descriptions. |

## Properties

| Property | Type | Default | Description |
| -------- | ---- | ------- | ----------- |
| `Description` | `string` | – | The description, from the constructor. |

## Behaviour

- The description is set on every synchronization. Removing the attribute clears the description.
- On a type it is stored in `CodeFirstTypeSettings.Description`; on a property in
  `CodeFirstPropertyDefinition.Description`.
- On a Document or Element Type property, the generated published model property gets the XML
  documentation summary `Name: description`, so it shows in IntelliSense.

## Diagnostics

None specific to this attribute.

## Example

```csharp snippet="Reference/Models/FaqItem.cs#description" title="Models/FaqItem.cs"
```
