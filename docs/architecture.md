# Architecture

## Overview

```text
 partial classes + attributes          (your code)
            │
            ▼
 Roslyn source generator               (compile time)
   ├─ GeneratedCodeFirstDefinitionRegistry   -> metadata for every definition
   ├─ <Type>.PublishedModel.g.cs             -> typed Umbraco published model per Document Type
   └─ <Type>.DataType.g.cs                   -> `Alias` constant per Data Type
            │
            ▼
 Analyzers                              (compile time, editor feedback)
            │
            ▼
 CodeFirstSynchronizer                  (site startup, after Umbraco boots)
   └─ UmbracoCodeFirstDefinitionStore   -> IDataTypeService / IContentTypeService
            │
            ▼
 Backoffice page (Settings > Advanced > Code First)  <- Management API endpoint
```

## Projects

| Project | Purpose |
| ------- | ------- |
| `Shorthand.UmbracoCodeFirst` | The package to install. It has no code of its own: it depends on Core, Backoffice, the generator and the analyzers, and ships the `buildTransitive` targets and the appsettings schema. |
| `Shorthand.UmbracoCodeFirst.Core` | The Umbraco-independent contract: attributes, the immutable metadata records (`CodeFirstDefinition` and friends), the Umbraco editor and icon catalogs (`UmbracoEditors`, `UmbracoIcons`), and the synchronizer (`CodeFirstSynchronizer`, report types). |
| `Shorthand.UmbracoCodeFirst.SourceGenerators` | Incremental generator (`CodeFirstRegistryGenerator`) producing the registry, published models, Data Type alias constants and property alias classes. It reports UCF001 and the generator-side UCF1xx diagnostics. |
| `Shorthand.UmbracoCodeFirst.Analyzers` | Analyzers for the remaining UCF1xx diagnostics, with code fixes for most of them. |
| `Shorthand.UmbracoCodeFirst.InternalSourceGenerators` | Build-time generator for Core only: turns the embedded editor, icon and Tiptap catalogs into C# constants. Not shipped. |
| `Shorthand.UmbracoCodeFirst.Backoffice` | Razor class library: the Umbraco persistence adapters (`UmbracoCodeFirstDefinitionStore` and the template, language and webhook stores), cleanup, the DI composer, the Management API controllers and the TypeScript client for the Code First page. |
| `Shorthand.UmbracoCodeFirst.Umbraco` | Development sample site. Its folders contain the sample definitions, and it runs the synchronizer at startup. |
| `Shorthand.UmbracoCodeFirst.Umbraco.Backoffice` | Backoffice extensions for the development sample site only. Not packed. |
| `Shorthand.UmbracoCodeFirst.AppHost` | .NET Aspire host for local development (SQL Server, Azure storage emulator, Redis, backoffice client watcher). |
| `Shorthand.UmbracoCodeFirst.ServiceDefaults` | Shared Aspire service defaults. |

The full list of diagnostics is on the
[documentation site](https://karl-sjogren.github.io/Shorthand.UmbracoCodeFirst/docs/analyzers).

Test projects live under `test/` and follow `ProjectName.Tests`; see [Development](development.md).

## Design principles

- **The metadata contract is Umbraco-independent.** `CodeFirstDefinition` is a plain record keyed by
  aliases (strings), so the generator never needs Umbraco types and the synchronizer can be tested
  with a fake store.
- **Persistence is isolated.** Everything that touches Umbraco lives in
  `UmbracoCodeFirstDefinitionStore`, behind the `ICodeFirstDefinitionStore` interface.
- **Non-destructive.** The synchronizer never deletes Data Types, Document Types or properties and
  only modifies definitions it owns. See [Synchronization](synchronization.md).
- **Explicit, not inferred.** Editors, Data Types and property settings are declared with
  attributes; nothing is inferred from CLR types.
- **Failures are visible.** A failing definition does not abort startup; it is recorded as `Failed`
  with its message and shown in the backoffice.

## Runtime lifecycle

1. `ShorthandUmbracoCodeFirstComposer` registers (as singletons) the registry, the report store,
   the store implementation and `CodeFirstSynchronizer`.
2. The registry is found by `CodeFirstDefinitionRegistryDiscovery.Discover()`, which scans loaded
   assemblies for the first parameterless `ICodeFirstDefinitionRegistry` implementation – in
   practice the generated `Shorthand.UmbracoCodeFirst.Generated.GeneratedCodeFirstDefinitionRegistry`.
   If none is found an empty registry is used. Registries are not merged; a split site/models
   configuration must place all definitions in the models project. See
   [UCFTemplate](attributes.md#ucftemplate--razor-view).
3. The package's Umbraco startup notification handler awaits synchronization once the runtime
   reaches `Run`. Optional database-backed coordination serializes participating instances; see
   [Synchronization](synchronization.md#clustered-deployments-and-recovery).
4. The resulting `SynchronizationReport` is kept in memory (`ISynchronizationReportStore`) and is
   what the backoffice endpoint returns. It is not persisted, so it reflects the latest run on
   the running process.

## Ordering

`CodeFirstSynchronizer` applies definitions in this order:

1. Languages, each after its fallback language.
2. Templates, each after its master (layout) template.
3. Data Types, ordered by alias.
4. Document, Element, Media and Member Types, ordered depth-first so that every composition and
   every allowed child type is applied before the type that references it (ties broken by alias).
5. Webhooks, which reference content types by alias.

Data Types come before content types so property Data Type references resolve, including Data Types created
during the same run.
