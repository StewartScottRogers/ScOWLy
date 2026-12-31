<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# explain facts
Checked against: scowl 0.4.0-preview.5 (ScOWL 59150ab), 2026-12-31, Windows, SQLite.

## Options
`--ontology`, `--database`, `--connection`, and `--query` or `--query-file`. No `--format`.

## Output and exit codes
SQL on standard output, then the values sent beside it as `-- N: value`. Warnings on standard error, with exit code 0. 1: the question, a file or the database cannot be read. 2: command line.

## MCP
`explain`, argument `query`.

## Gotchas
- A variable mentioned once and not in SELECT is warned about only when another name looks like it (one letter in a name of four to six, two from seven; not names that differ only in digits). Two swapped letters in a short name are not caught.
- A variable that no pattern mentions is warned about, then is an error.
- Only MINUS gets the warning about a whole block.
- A question that can match nothing gives a comment in place of SQL.
- It connects to the database, to read names and types.

## Recipes
find-a-misspelled-variable-in-a-question
