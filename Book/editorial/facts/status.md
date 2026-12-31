<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# status facts
Checked against: scowl 0.2.0 (ScOWL ae5851e), 2026-12-28, Windows.
Every recipe was run again with 0.4.0-preview.1, from nuget.org, 2026-12-28, Windows.

## Options
None. Any argument, `--help` too, ends with exit code 2.

## Output and exit codes
One sentence on standard output, exit code 0. It is a fixed text in the program, so it changes with a re-pin: the recipe's solution holds it word for word.

## MCP
No tool.

## Gotchas
- `scowl --help` leaves out `--query-file`.
- It opens no file and no database.
- `scowl` with no command prints the help with exit code 0. `scowl help` is an unknown command.
- The version is 0.4.0-preview.1 from nuget.org, built from `11c9454`. It was 0.2.0 at `ae5851e`, which is ScOWL's tag `v0.2.0`. It was 0.1.0 at `f518cf9`.

## Recipes
find-out-what-your-scowl-can-do, install-scowl

Since 0.4.0-preview.2 (2026-12-30): eight databases, OWL/XML, `MINUS`, `VALUES`, `IF`, `COALESCE`, date parts and every XSD number type. Lines above that say otherwise are about an older version; try them again before claiming them.
