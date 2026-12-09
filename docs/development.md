# Development

## Build and test

```powershell
dotnet restore
dotnet build --configuration Release --no-restore
dotnet test test/Shorthand.UmbracoCodeFirst.Tests/Shorthand.UmbracoCodeFirst.Tests.csproj --configuration Release
dotnet format --verify-no-changes
```

Warnings are errors and code style is enforced in builds (`Directory.Build.props`). Packages are
managed centrally in `Directory.Packages.props`; the solution file is `.slnx`. CI
(`.github/workflows/build.yml`) restores, builds and tests with coverage.

## Umbraco version lines

Each build targets one Umbraco major through the `UmbracoMajor` MSBuild property in
`Directory.Build.props` (default `19`). It selects the target framework, the Umbraco and Microsoft
package versions in `Directory.Packages.props`, the `UMBRACO_NN` / `UMBRACO_NN_OR_GREATER`
compilation symbols and the package version, so the packages ship as `19.x` for Umbraco 19.
Override it with `-p:UmbracoMajor=NN` or an `UmbracoMajor` environment variable (the package
scripts pick that up too). Only the default line is built in CI; the `18` line (`net10.0`) is kept
as a template for adding a line. To add a line, add a `PropertyGroup` in `Directory.Build.props`,
matching `ItemGroup`s in `Directory.Packages.props`, consumer cases in
`scripts/test-package-dependencies.ps1`, and a CI matrix entry.

The packaged dependency contract can be checked with `pwsh -File scripts/test-package-dependencies.ps1`
after a solution restore. It packs all published packages, checks that they do not put upper bounds
on Microsoft and System dependencies (except `Microsoft.AspNetCore.OpenApi`, whose registration
internals Umbraco depends on per ASP.NET Core major) and that the analyzer package carries no
dependencies, then builds and runs an isolated consumer for each case of the active version line.
The analyzer compiles against System.Text.Json 10.0.15 on every line so it loads in older compiler
hosts. The package ranges permit later versions where possible but do not imply that future major
versions have been runtime-tested.

## Analyzer release tracking

The analyzer, source generator, and internal source generator projects each have
`AnalyzerReleases.Shipped.md` and `AnalyzerReleases.Unshipped.md` files. Add new diagnostics, or
changes to a diagnostic's category, default severity, or enabled status, to the owning project's
unshipped file; record removals there too. When publishing an analyzer package, move its unshipped
entries into a new release section in its shipped file. The
`Microsoft.CodeAnalysis.Analyzers` build targets automatically include both files as analyzer
additional inputs.

Roslyn's release file format accepts numeric versions only. The existing `0.0.2.79` section is a
baseline snapshot of the rules published by `0.0.2-alpha-79`, not a claim that the rules were
introduced in that specific prerelease. For subsequent prereleases, use the numeric form
`major.minor.patch.runNumber` (for example, `0.0.2.80` for `0.0.2-alpha-80`). If a final release
needs a section after prereleases, use a revision greater than their run numbers (for example,
`0.0.2.2147483647` for `0.0.2`). The internal generator is not published as an analyzer package,
so its rules remain unshipped.

## Test projects

Every production project has a `ProjectName.Tests` project under `test/`.

| Project | Covers |
| ------- | ------ |
| `Shorthand.UmbracoCodeFirst.Tests` | Synchronizer ordering (data types first, compositions first) using a fake store |
| `…SourceGenerators.Tests` | Generated registry/models, derived group/tab attributes, Data Type aliases, compositions, UCF001 |
| `…Analyzers.Tests` | Each analyzer rule and the help links of all diagnostics |
| `…Backoffice.Tests` | Status DTO mapping: split tables, URLs, property details, editor aliases |
| `…Umbraco.Tests` | Generated registry content, and an integration test that boots the site against a throw-away SQL Server container (Testcontainers.MsSql) and asserts persisted Data Types, `productPage`, groups and the `article` composition |
| `…AppHost.Tests`, `…ServiceDefaults.Tests` | Small host/defaults contract tests |
| `…TestHelpers` | Shared helpers, including the reusable Umbraco integration fixture |

Conventions: test names are `MethodUnderTest_ScenarioBeingTested_ExpectedResult`, and each test has
`// Arrange`, `// Act` and `// Assert` sections. Integration tests are marked
`[Trait("Category", "Integration")]` and skip themselves when the required container runtime is not
available.

## Running the sample site

The Aspire AppHost starts the site with SQL Server, an Azure storage emulator, Redis and the
backoffice client watcher, with unattended Umbraco installation values:

```powershell
dotnet run --project src/Shorthand.UmbracoCodeFirst.AppHost
```

The integration tests deliberately do **not** use the AppHost; they use only a SQL Server
container.

## Adding a feature

1. Extend the attribute and/or metadata record (`Shorthand.UmbracoCodeFirst`).
2. Emit it from the generator and add generator tests.
3. Apply it in `UmbracoCodeFirstDefinitionStore` and extend the integration test.
4. Add an analyzer rule + `gh-pages/docs/analyzers/ucfxxx.md` page if the new input can be invalid.
5. Surface it in the status DTOs / client if it is useful for diagnostics.
