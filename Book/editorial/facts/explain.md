<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# explain facts
Checked against: scowl 0.4.0-preview.6 (ScOWL d625d29), 2026-12-31, Windows, SQLite.

## Options
`--ontology`, `--database`, `--connection`, and `--query` or `--query-file`. No `--format`.

## Output and exit codes
SQL on standard output, then the values sent beside it as `-- N: value`. Warnings on standard error, with exit code 0. 1: the question, a file or the database cannot be read. 2: command line.

## MCP
`explain`, argument `query`. The SQL and then the warnings are one text block, not marked as an error. A database file that is not there: warnings, then the error.

## Gotchas
- A variable mentioned once and not in SELECT is warned about only when another name looks like it (by the shorter name: none up to three letters, one difference for four to six, two from seven; a swap of neighbours counts as one; not names that differ only in digits).
- A variable that no pattern mentions is warned about, then is an error.
- MINUS and NOT EXISTS get a warning about a whole block when they share no variable with the rest.
- A question that can match nothing gives a comment in place of SQL.
- It connects to the database, to read names and types.

## Recipes
find-a-misspelled-variable-in-a-question

## C# API
`ScOWLClient.RunAsync` with the same arguments; warnings are in `StandardError` with `ExitCode` 0. In a file-based app (0.4.0-preview.6), a question with a value (`FILTER(?name = "x")`) throws `InvalidOperationException: Reflection-based serialization has been disabled`; `#:property PublishAot=false` avoids it.
Recipe: find-a-misspelled-variable-in-a-question-in-csharp
