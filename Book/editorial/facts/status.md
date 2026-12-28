<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# status facts
Checked against: scowl 0.1.0 (ScOWL ebfcbc8), 2026-12-27, Windows.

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
- The version is 0.1.0 at `ebfcbc8` and at ScOWL's `master` of 2026-12-27.

## Recipes
find-out-what-your-scowl-can-do
