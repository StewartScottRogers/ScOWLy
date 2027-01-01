<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# coverage facts
Checked against: scowl 0.4.0-preview.4 (ScOWL ab1a06a), 2026-12-31, Windows, SQLite.

## Options
An optional table name, `--ontology`, `--database`, `--connection`.

## Output and exit codes
`Table not linked: T (N columns)`, `Not linked in T: A, B`, then `N of M columns linked, in X of Y tables.` 0 also when something is left out. 1: no such table. 2: command line.

## MCP
`coverage`, argument `table`. Gaps are not an error. The MCP server has no `check` tool.

## Gotchas
- A column used only in an identifier template counts as linked.
- A link to a missing column is not reported; `check` does that.
- Views are listed. SQLite has no schemas, so `main.Store` is not found.

## Recipes
find-what-an-ontology-leaves-out

## C# API
(0.4.0-preview.6) Same text in `StandardOutput`; exit code 0 when something is left out.
Recipe: find-what-an-ontology-leaves-out-in-csharp
