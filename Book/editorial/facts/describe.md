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
- A class lists a property, with its comment, only if the files give the property an `rdfs:domain`. A link alone is not enough.
- One label and one comment are shown. If the files have several, the order of the files does not decide which: it seems to be the first by the alphabet. So a second file with a note of your own may not show.

## Recipes
ask-what-a-table-means, ask-a-database-by-meaning-from-an-agent

Since 0.4.0-preview.2 (2026-12-30): eight databases, OWL/XML, `MINUS`, `VALUES`, `IF`, `COALESCE`, date parts and every XSD number type. Lines above that say otherwise are about an older version; try them again before claiming them.
