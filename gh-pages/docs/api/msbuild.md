---
sidebar_position: 4
title: "MSBuild properties"
---

# MSBuild properties

The `Shorthand.UmbracoCodeFirst` package adds `buildTransitive` targets that pass Razor views to the source
generator, so [`UCFTemplate`](attributes/ucf-template.md) views become Templates, and that check the
project's Razor settings. Set the properties below in the project file.

| Property | Default | Effect |
| -------- | ------- | ------ |
| `UmbracoCodeFirstViewsDirectory` | empty, which means `$(MSBuildProjectDirectory)\Views` | The directory scanned for Template views. |
| `UmbracoCodeFirstViewsTargetDirectory` | `Views` | Where the views are placed in the build and publish output. |
| `UmbracoCodeFirstGenerateTemplates` | (enabled) | Set to `false` to stop scanning views and generating Templates. |

## UmbracoCodeFirstViewsDirectory

Every `.cshtml` file below this directory is passed to the generator, which turns views with a
`@attribute [UCFTemplate(...)]` directive into Templates. Template aliases are the file paths relative to
this directory. The property is empty by default, and the build then falls back to
`$(MSBuildProjectDirectory)\Views`. A value may be relative to the project directory or absolute.

```xml title="MyProject.csproj"
<PropertyGroup>
  <UmbracoCodeFirstViewsDirectory>..\MyProject.Views\Views</UmbracoCodeFirstViewsDirectory>
</PropertyGroup>
```

- When you set it and the directory does not exist, the build fails with "UmbracoCodeFirstViewsDirectory
  '...' does not exist". The default `Views` directory may be missing.
- Views inside the project are added as `Content` (copied to the output) and as additional files for the
  generator.
- Views outside the project directory are copied to `.cshtml.ucftemplate` files under `obj` for the
  generator and included as `None` items, not `Content`, so the project does not compile them as Razor
  views. They are still copied to the output.

## UmbracoCodeFirstViewsTargetDirectory

The folder, relative to the output and publish directory, that the views are copied to. The default is
`Views`, where Umbraco looks for Templates. If you change it, set the runtime setting
[`Shorthand:UmbracoCodeFirst:TemplateViewsDirectory`](configuration.md#templateviewsdirectory) to the
same folder.

## UmbracoCodeFirstGenerateTemplates

Set to `false` in a project that should not declare Templates. A common case is a site project that
references a separate models project: the models project declares the Templates, and the site sets
`UmbracoCodeFirstGenerateTemplates` to `false` so its views do not make it generate a second registry
([UCF124](../analyzers/ucf124.md)).

```xml title="MySite.csproj"
<PropertyGroup>
  <UmbracoCodeFirstGenerateTemplates>false</UmbracoCodeFirstGenerateTemplates>
</PropertyGroup>
```

## Values visible to the generator

The targets make these properties available to the source generator through `CompilerVisibleProperty`:
`MSBuildProjectDirectory`, `UmbracoCodeFirstViewsDirectory`, `UmbracoCodeFirstViewsTargetDirectory`,
`UmbracoCodeFirstGenerateTemplates`, `UmbracoCodeFirstTemplateInputs` (the list of view files, set by the
targets; do not set it yourself) and `Configuration`. In the `Debug` configuration the generator also emits
`GeneratedCodeFirstSourceCatalog`, which the backoffice uses to show generated sources.

## Build warnings

The target `ShorthandUmbracoCodeFirstValidateRazorSettings` runs in projects that use the Web SDK
(`Microsoft.NET.Sdk.Web`), outside design-time builds:

| Code | Condition | Message |
| ---- | --------- | ------- |
| `UCFB001` | `RazorCompileOnBuild` is `false` | RazorCompileOnBuild is false. Set it to true to enable Razor source generation and IntelliSense. |
| `UCFB002` | `RazorCompileOnPublish` is `false` | RazorCompileOnPublish is false. Set it to true to compile Razor views when publishing. |

Umbraco's project template turns Razor compilation off so views can be edited at runtime. Code First
needs it on: the `@attribute [UCFTemplate]` directive and the typed `@inherits UmbracoViewPage<T>` models
are only checked when Razor views are compiled.

```xml title="MyProject.csproj"
<PropertyGroup>
  <RazorCompileOnBuild>true</RazorCompileOnBuild>
  <RazorCompileOnPublish>true</RazorCompileOnPublish>
</PropertyGroup>
```

## Seeing the generated code

To inspect what the generator produces, write the generated files to disk:

```xml title="MyProject.csproj"
<PropertyGroup>
  <EmitCompilerGeneratedFiles>true</EmitCompilerGeneratedFiles>
  <CompilerGeneratedFilesOutputPath>GeneratedSources</CompilerGeneratedFilesOutputPath>
</PropertyGroup>
<ItemGroup>
  <!-- The files are already part of the compilation; do not compile them twice. -->
  <Compile Remove="GeneratedSources/**/*" />
</ItemGroup>
```

The files appear under `GeneratedSources/Shorthand.UmbracoCodeFirst.SourceGenerators/...`: the registry
(`CodeFirstRegistry.g.cs`), one `*.PublishedModel.g.cs` per Document and Element Type, `*.DataType.g.cs`,
`*.Language.g.cs`, `*.PropertyAliases.g.cs` and `UmbracoTemplates.g.cs`. Debug builds also get
`CodeFirstSourceCatalog.g.cs`, the catalog of generated sources the backoffice dashboard shows; it is not
generated in other configurations. In the IDE you can also expand
**Dependencies > Analyzers > Shorthand.UmbracoCodeFirst.SourceGenerators**. In development the backoffice
dashboard shows the sources of each definition too.
