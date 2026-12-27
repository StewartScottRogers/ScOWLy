<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# ask facts
Checked against: scowl 0.1.0 (ScOWL ebfcbc8), 2026-12-27, Windows, SQLite only.

## Options
- `--ontology`, `--database`, `--connection`: as for `check`.
- `--query <SPARQL>` or `--query-file <file>`: exactly one.
- `--format csv|json`: csv unless given.
- `--most-answers <number>`: 0 is allowed.

## Output and exit codes
Answers go to standard output, the names first. CSV lines end with a carriage return and a line feed. Messages go to standard error. 0: answered, also with no answers or a shortened list. 1: the question, the files or the database cannot be used. 2: the command line is wrong, such as an unknown format.

## MCP
The tool `ask`, at most 200 answers at a time. Its argument names have not been probed for a recipe.

## Gotchas
- A class finds its narrower classes only when the file with `rdfs:subClassOf` is given.
- `BIND`, `ASK` and `||` are refused. `COUNT` and `SUM` work.
- A question that reads a missing file prints an absolute path: do not match all of it.
- Without `ORDER BY`, do not depend on the order of the answers.
- `--query` with full addresses in `<...>` needs no prefix, and works inside double quotes in cmd.exe and sh.

## Recipes
ask-a-database-by-meaning
