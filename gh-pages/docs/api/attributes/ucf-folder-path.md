---
sidebar_position: 8
title: "UCFFolderPath"
---

# UCFFolderPath

`UCFFolderPathAttribute` places a Data Type, Document Type, Element Type, Media Type or Member Type in a
folder of its backoffice tree. Folders that do not exist yet are created.

## Usage

```csharp
[AttributeUsage(AttributeTargets.Class, Inherited = false, AllowMultiple = false)]
public sealed class UCFFolderPathAttribute(string path) : Attribute
```

- Targets: classes with a type attribute or [`UCFDataType`](ucf-data-type.md). It is ignored on
  Languages, Webhooks and Templates, which have no folders.
- `AllowMultiple`: `false`. Inherited: no. Sealed: yes.

## Constructor

```csharp
public UCFFolderPathAttribute(string path)
```

| Parameter | Description |
| --------- | ----------- |
| `path` | Folder names separated by `/`, such as `"Blocks/Text"`. |

## Properties

| Property | Type | Default | Description |
| -------- | ---- | ------- | ----------- |
| `Path` | `string` | – | The folder path, from the constructor. |

## Behaviour

- The path is split on `/`. Segments are trimmed, and empty segments as well as `.` and `..` are
  ignored, so `"/Blocks//Text/"` is the same as `"Blocks/Text"`. Folders are matched by exact
  (case-sensitive) name.
- Each tree has its own folders: Data Types, Document Types (shared by Document and Element Types),
  Media Types and Member Types.
- Missing folders are created. The folder is enforced on every synchronization: when the path changes,
  or someone moves the definition in the backoffice, it is moved back to the declared folder. Old folders
  are left in place, even when empty.
- Without the attribute the definition belongs at the root of its tree, and an owned definition that was
  moved into a folder in the backoffice is moved back to the root.

## Diagnostics

None specific to this attribute.

## Example

```csharp snippet="Reference/Models/Quote.cs#folder-path" title="Models/Quote.cs"
```
