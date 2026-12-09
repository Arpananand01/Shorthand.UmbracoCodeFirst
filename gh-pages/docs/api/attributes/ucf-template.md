---
sidebar_position: 17
title: "UCFTemplate"
---

# UCFTemplate

`UCFTemplateAttribute` declares a Template. Unlike the other attributes it is not placed on a C# class
but on a Razor view, with the `@attribute` directive. The view file becomes the Template's content, and
the generator adds a constant to [`UmbracoTemplates`](../generated-constants.md#umbracotemplates) so
Document Types can reference it.

## Usage

```csharp
[AttributeUsage(AttributeTargets.Class, Inherited = false, AllowMultiple = false)]
public sealed class UCFTemplateAttribute(string name) : Attribute
```

- Targets: Razor views (`.cshtml`) in the views directory, through `@attribute [UCFTemplate("Name")]`.
  Razor compiles the directive onto the generated view class.
- `AllowMultiple`: `false`, one per view. Inherited: no. Sealed: yes.

## Constructor

```csharp
public UCFTemplateAttribute(string name)
```

| Parameter | Description |
| --------- | ----------- |
| `name` | The Template name shown in the backoffice. |

## Properties

| Property | Type | Default | Description |
| -------- | ---- | ------- | ----------- |
| `Name` | `string` | – | The Template name, from the constructor. |

## Behaviour

- **Discovery.** The generator reads the `.cshtml` files under the views directory (see
  [MSBuild properties](../msbuild.md)) as additional files. It looks for the directive on a single line,
  written as `UCFTemplate`, `UCFTemplateAttribute`, with the `Shorthand.UmbracoCodeFirst.Attributes.`
  namespace or with `global::`. The name must be a non-empty string literal. Directives inside Razor or
  HTML comments are ignored. Views without the directive are not Templates.
- **Alias.** The alias comes from the file path, not the name: the path relative to the views directory
  without the extension, with folders joined by `_`. `Views/Article.cshtml` is `Article` and
  `Views/Shared/Layout.cshtml` is `Shared_Layout`. Each path segment must start with a letter and contain
  only letters, digits and underscores, and the alias can be at most 100 characters.
- **Constants.** `UmbracoTemplates` (namespace `Shorthand.UmbracoCodeFirst`) gets a constant per view,
  with nested static classes for folders: `UmbracoTemplates.Article`, `UmbracoTemplates.Shared.Layout`.
- **Synchronization.** Templates synchronize after Languages and before Data Types. The Template's content
  is the view file; it is updated when the file's hash changes. The master Template is taken from the
  view's `Layout` assignment. An existing Template with the same alias that code first did not create is
  skipped.
- **Turning it off.** Set the MSBuild property `UmbracoCodeFirstGenerateTemplates` to `false` in projects
  that should not declare Templates.

## Diagnostics

- [UCF120](../../analyzers/ucf120.md) Invalid template declaration
- [UCF121](../../analyzers/ucf121.md) Duplicate template alias
- [UCF122](../../analyzers/ucf122.md) Duplicate template constant
- [UCF124](../../analyzers/ucf124.md) Multiple code-first registries

## Example

```cshtml snippet="Reference/Views/Article.cshtml#template" title="Views/Article.cshtml"
```

```cshtml snippet="Reference/Views/Shared/Layout.cshtml#nested-template" title="Views/Shared/Layout.cshtml"
```

The generated constants:

```csharp title="UmbracoTemplates.g.cs"
namespace Shorthand.UmbracoCodeFirst;

public static class UmbracoTemplates {
    public const string Article = "Article";

    public static class Shared {
        public const string Layout = "Shared_Layout";
    }
}
```
