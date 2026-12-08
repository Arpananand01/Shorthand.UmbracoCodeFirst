# Documentation site

The user documentation for Shorthand.UmbracoCodeFirst, built with [Docusaurus](https://docusaurus.io/)
and published to https://karl-sjogren.github.io/Shorthand.UmbracoCodeFirst/ from `develop` by
`.github/workflows/docs.yml`. Repository and contributor documentation lives in `/docs` instead.

```powershell
npm install
npm start          # dev server with hot reload
npm run build      # production build; fails on broken links, broken anchors and missing snippets
npm run typecheck
```

## Layout

| Folder | Section | Purpose |
| ------ | ------- | ------- |
| `docs/getting-started` | Getting started | One tutorial that builds an example site and uses every feature, in the order a new user needs them. |
| `docs/how-it-works` | How it works | Concepts and behaviour: generator, aliases, synchronization, ownership, backoffice, limitations. |
| `docs/api` | API | Reference: one page per attribute, configuration, MSBuild properties, editors, generated constants, services. |
| `docs/analyzers` | Analyzers | One page per diagnostic id (`ucf100.md` for UCF100). The analyzers' help links point here. |
| `samples/Site` | | The compiled example site built in Getting started; most code blocks come from here. |
| `samples/Reference` | | Compiled examples for the API pages, kept apart so their aliases do not collide with the site. |

Each section has its own sidebar, generated from the folder. Order pages with `sidebar_position`.

## Code blocks come from the sample projects

C# and Razor shown in the docs must compile, so it is not written inline. Put the code in a sample
project between snippet markers and reference it from the page. The path is relative to
`gh-pages/samples`:

```csharp
// <snippet:blog-post>
[UCFDocument("Blog Post")]
public partial class BlogPost { ... }
// </snippet:blog-post>
```

````md
```csharp snippet="Site/Models/Documents/BlogPost.cs#blog-post" title="Models/Documents/BlogPost.cs"
```
````

- Razor uses `@* <snippet:name> *@` markers. JSON has no comments: include whole files by leaving out
  `#name`.
- Markers of other snippets inside an included region are removed, and the region is dedented.
- A missing file or region fails the build. Build the sample project
  (`dotnet build gh-pages/samples/Site` or `gh-pages/samples/Reference`) after changing it.
- Inline code is fine for things that are not source: generated output, shell commands, error
  messages, and the "code with diagnostic" examples on analyzer pages (they would not compile).

## Writing style

- Plain, direct and concise. Explain why as well as what. No marketing language.
- Use Umbraco's terms with their capitalization: Data Type, Document Type, Element Type, Media Type,
  Member Type, Template, Language, Webhook, backoffice.
- Link with relative `.md` paths (`../api/attributes/ucf-document.md`), so the build checks them.
- Use admonitions (`:::note`, `:::tip`, `:::warning`, `:::danger`) sparingly, for things that are
  easy to get wrong.
- Every claim about behaviour, defaults and aliases must match the source in `src/`. When the old
  `/docs` pages and the code disagree, the code wins.

### API attribute pages

Each page in `docs/api/attributes` has the same sections: a one-paragraph summary, **Usage** (targets,
`AllowMultiple`, inherited or not, whether it is sealed), **Constructor**, **Properties** (a table of
every settable property with type, default and description), **Behaviour** (alias derivation,
synchronization details, interaction with other attributes), **Diagnostics** (links to the analyzer
pages that check this attribute) and **Example**.

### Analyzer pages

Each page in `docs/analyzers` has a table with Id, Title, Category, Severity, Reported by (analyzer or
source generator) and Code fix, then **Cause**, **Rule description**, **How to fix violations**,
**Example** (code with and without the diagnostic) and, where it makes sense, **When to suppress**.
