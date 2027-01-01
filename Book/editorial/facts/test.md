<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# test facts
Checked against: scowl 0.4.0-preview.6 (ScOWL d625d29), 2026-12-31, Windows, SQLite.

## Options
`--ontology`, `--database`, `--connection`, `--questions <folder>`.

## Output and exit codes
`right  path` or `WRONG  path` with indented reasons, then `N of M questions have the expected answer.` 0: all right. 1: any wrong, or no questions. 2: command line.

## MCP
No tool.

## Gotchas
- With more than one differing row, only the count and the first are shown.
- Folders below are searched. Values and column names compare as texts.
- A folder that does not exist: `There is no file or folder called X.`, exit code 1.

## Recipes
test-saved-questions-after-a-change

## C# API
(0.4.0-preview.6) `test` runs through `RunAsync`, though there is no MCP tool. Wrong answers are on standard output only; a missing folder or no questions is on standard error, both with exit code 1.
Recipe: test-saved-questions-after-a-change-in-csharp
