<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# describe facts
Checked against: scowl 0.2.0 (ScOWL ae5851e), 2026-12-28, Windows.
Every recipe was run again with 0.4.0-preview.1, from nuget.org, 2026-12-28, Windows.

## Options
- `[name]`: the label of a class or a property, the last part of its address or its full address, or a table's name with or without its schema. Capitals do not matter, except in a full address. Without a name: every class.
- `--ontology <file or folder>`: required, once for each. The order does not matter.

## Output and exit codes
The answer goes to standard output, errors to standard error as `scowl describe: ...`. 0: answered. 1: the name is not explained, or a file cannot be read. 2: the command line is wrong.

## MCP
The tool `describe`, with `name`, optional: a class, a table or a property. Without it: every class. The text is the command's own; `isError` is true when the exit code would not be 0.

## Gotchas
- It never opens a database, so it cannot tell whether the tables exist. `check` does that.
- It explains properties too, with the column that holds each. The list without a name has classes only.
- A class need not be declared. With only the file that maps the tables, the class it names is listed, with no description.
- A property that is declared and not linked is explained as "not linked to a column".
- A missing file's message holds an absolute path: do not match all of it.

## Recipes
ask-what-a-table-means, ask-a-database-by-meaning-from-an-agent
