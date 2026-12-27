<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# describe facts
Checked against: scowl 0.1.0 (ScOWL ebfcbc8), 2026-12-27, Windows.

## Options
- `[name]`: a class's label, the last part of its address or its full address, or a table's name with or without its schema. Capitals do not matter, except in a full address. Without a name: every class.
- `--ontology <file or folder>`: required, once for each. The order does not matter.

## Output and exit codes
The answer goes to standard output, errors to standard error as `scowl describe: ...`. 0: answered. 1: the name is not explained, or a file cannot be read. 2: the command line is wrong.

## MCP
The tool `describe`, with `name`, optional: a class or a table. Without it: every class. The text is the command's own; `isError` is true when the exit code would not be 0.

## Gotchas
- It never opens a database, so it cannot tell whether the tables exist. `check` does that.
- It explains classes only. The name of a property, such as `buyer`, ends with exit code 1.
- A class must be declared (`a owl:Class`). With only the file that maps the tables, the class it names is not explained: exit code 1.
- A missing file's message holds an absolute path: do not match all of it.

## Recipes
ask-what-a-table-means, ask-a-database-by-meaning-from-an-agent
