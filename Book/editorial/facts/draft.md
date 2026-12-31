<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# draft facts
Checked against: scowl 0.4.0-preview.4 (ScOWL ab1a06a), 2026-12-31, Windows, SQLite.

## Options
`--database`, `--connection`, `--base` (ends in `/` or `#`; default `http://example.com/`). No `--ontology`.

## Output and exit codes
Turtle on standard output; a warning for each table left out (no primary key) and each link to one. 1: no table to describe, or the database cannot be opened. 2: command line.

## MCP
`draft`, argument `base`.

## Gotchas
- Names are `Table` and `Table.Column`; a foreign key is `Table.ref-Column`, labelled `Parent by Column`.
- Dates get no datatype. Only declared keys become links. Views without a key are left out.

## Recipes
draft-an-ontology-from-a-database
