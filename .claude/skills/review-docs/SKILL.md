---
name: review-docs
description: Review the documentation site under gh-pages/ against the source code to find wrong, outdated, misleading or missing documentation. Fans out docs-reviewer agents per docs area, runs docs-finding-verifier agents to weed out false positives, reports the verified findings and offers to create GitHub issues. Use when asked to review, audit or check the docs.
argument-hint: "[area or page paths, default: everything]"
---

# Review the docs against the source

Three phases: review, verify, report. Nothing is edited. The review reads docs and source; it does not build or run anything, so say that in the report.

Arguments: `$ARGUMENTS`

If arguments name an area (`analyzers`, `api`, `attributes`, `getting-started`, `how-it-works`, `site`) or specific pages, review only those. Otherwise review everything.

## Phase 1: review

List the pages first (`gh-pages/docs/**/*.md`) so new pages and sections are not missed. Put any page that fits no scope below into the nearest one, and split a scope that has grown past roughly 35 pages.

Launch one `docs-reviewer` agent per scope, all in a single message so they run in parallel. Each prompt names the pages and what to compare them with. The agent definition already holds the method, rules and report format, so do not repeat them.

| Scope | Pages | Compare with |
| --- | --- | --- |
| Analyzers | `gh-pages/docs/analyzers/*` | Descriptors, analyzers and code fixes in `Analyzers`, `AnalyzerReleases.*.md`, generator-reported diagnostics, `CodeFirstDiagnosticConstants`. Per diagnostic: id, title, message, severity, exact trigger conditions, the stated consequence at runtime, whether the example would trigger it. Also the index table, missing or orphaned pages. |
| Attributes A | `api/attributes/`: `index`, `ucf-type`, `ucf-document`, `ucf-element-type`, `ucf-media`, `ucf-member`, `ucf-member-property`, `ucf-property`, `ucf-data-type`, `ucf-composite` | Attribute classes in `Core`, how the generator reads them, the analyzers that constrain them, how the definition store applies them. Constructor signatures, every property with type and default, `AttributeUsage`, documented behaviour, listed diagnostics. |
| Attributes B | The remaining pages in `api/attributes/` | Same as Attributes A, plus language, template and webhook stores. |
| API reference | `gh-pages/docs/api/*.md` (not `attributes/`) | Options classes and appsettings keys, MSBuild props and targets, what the generator emits (names, namespaces, members), public services and DI registration, the editor catalog and configuration classes, block editor configuration. |
| Getting started | `gh-pages/docs/getting-started/*` | The sample projects in `gh-pages/samples`, the implementation in `src/`, package and version facts in `Directory.Build.props`, `Directory.Packages.props` and `.github/workflows/build.yml`, dashboard labels in the client. Also: does each step build in page order, and is a type introduced on one page used the same way later. |
| How it works and site shell | `gh-pages/docs/how-it-works/*`, `gh-pages/docusaurus.config.ts`, `gh-pages/sidebars.ts`, `gh-pages/src/pages`, facts in `gh-pages/README.md` | Package structure, generator output, synchronization order and steps, alias derivation, ownership records and cleanup, dashboard and Management API, every stated limitation and unlisted ones, supported versions, sidebar entries and internal links, landing page claims. |

Wait for all reviewers. While waiting, give the user a one-line status when a report arrives; do not start verifying until all are in.

## Phase 2: verify

Every finding goes through verification, including the high-confidence ones.

1. Give each finding a short id. Merge findings that several reviewers reported about the same fact into one claim listing every doc location.
2. Group the claims by the code they depend on, not by docs area, so each verifier reads one part of the source:
   - generator and analyzer behaviour
   - synchronization, stores, cleanup, services
   - site, installation, samples, backoffice client
3. Launch one `docs-finding-verifier` agent per group in a single message. For each claim pass the doc location, what the doc says, what the reviewer says the code does, and the cited evidence as a pointer to check, not as fact. Keep each batch under roughly 25 claims; split a group if needed.

Do not verify the claims yourself in parallel with the verifiers.

## Phase 3: report

Write the report in the conversation. Lead with the totals: candidates raised, confirmed, downgraded, dropped. Then:

1. **Wrong statements** — confirmed, the doc says something false
2. **Misleading or missing** — confirmed, worth fixing
3. **Loose wording, correct elsewhere** — partial verdicts where another page has the precise rule
4. **Dropped** — refuted and not-worth-documenting claims, one line each with the reason
5. **Code issues found along the way** — bugs and analyzer gaps the verifiers flagged
6. **Not checkable locally** — what depends on external state and what would settle it

Each item: doc file and line, what it says, what is true, in one or two sentences. Use the verifier's corrected version of a claim, not the reviewer's original. State anything that rests on reasoning rather than a test.

## Phase 4: offer GitHub issues

After the report, ask the user with AskUserQuestion whether to create GitHub issues for the verified findings. Offer: all verified findings, only wrong statements and code issues, or none. Do not create issues before the user answers.

If the user wants issues:

1. Run `gh issue list --state open --limit 200` and skip or reference findings that an open issue already covers. Mention what was skipped.
2. Group findings by topic, not one issue per finding:
   - one issue per wrong statement or per cluster of pages making the same wrong statement
   - small unrelated fixes for one section as a single checklist issue
   - one catch-all checklist issue for minor gaps and loose wording
   - each code issue on its own
3. Labels: `documentation` for docs fixes, `bug` for code issues, both when the fix could go either way.
4. Titles: `Docs: <what is wrong>` for docs issues, a plain description for code issues.
5. Body: the doc location and quote, the actual behaviour with `path:line` evidence, the pages that already describe it correctly, and a suggested fix where it is obvious. End with a line saying the finding comes from a docs-versus-source review read against the source, not compiled or run, and the commit the line numbers refer to.
6. Write the bodies to files in the scratchpad directory and create the issues with `gh issue create --body-file`. Do not include dropped findings.
7. Finish with the list of created issues, grouped the same way as the report.
