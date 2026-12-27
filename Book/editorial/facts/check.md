<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# check facts
Checked against: scowl 0.1.0 (ScOWL ebfcbc8), 2026-12-27, Windows, SQLite only.

## Options
- `--ontology <file or folder>`: required, once for each.
- `--database <kind>`: required, `sqlserver` or `sqlite`.
- `--connection <information>`: for SQLite, the file's path. The variable `SCOWL_CONNECTION` does the same.

## Output and exit codes
Standard output: a `Missing: <table>, column <column>` line for each missing column, then `N of M linked columns are in the database.` Errors go to standard error as `scowl check: ...`. 0: none missing. 1: some missing, or a file or database cannot be opened. 2: the command line is wrong.

## MCP
No tool: `scowl-mcp` has `describe` and `ask` only.

## Gotchas
- It reads the links only. Files with none give `0 of 0` and exit code 0.
- A misspelled class or property passes. So does a column of another type, and a view in place of a table.
- SQLite has no schemas: `rr:tableName "Sales.Customer"` is missing from a SQLite table `Customer`.
- A SQLite file that does not exist is not created: exit code 1.

## Recipes
check-that-an-ontology-fits-a-database
