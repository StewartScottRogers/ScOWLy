<!-- Copyright (c) 2026 Stewart Rogers. -->
# In progress

Work that is started and not finished. Update it when work stops or moves on, and delete an entry when it is done.

## Approved by the Chief of Staff, 2027-01-01

- A separate reviewer reads the recipes the Quality Editor did not, a few at a time. Done: the 12 console recipes of chapter 01 that need no server, and the first 39 of chapter 02 (all its console recipes that need no server), chapter 03, chapter 04, and chapter 05 (all that need no server). A later batch publishes without a new accept once a separate reviewer has accepted it and the run of that commit passes on Linux and Windows (ADR-0011); tell the Chief of Staff afterwards (log, 2027-01-01).
- After the next ScOWL release: move the book to it, with recipes for what it adds.
- At that move, expect refusals: ScOWL PR #92 refuses a `SELECT` name in `HAVING`, and PR #93 refuses comparing, sorting or calculating with a text column linked as numbers (`check` lists them). `find-what-changed-between-two-tables` has such a case. Write no `+ 0` workaround.

## Waiting for the author

The open items in `../Planning/Decisions/README.md`.

## Where things stand

- The seven C# and agent recipes for `explain`, `draft`, `test` and `coverage` are published, on the Chief of Staff's accept.
- The real-databases plan (`Plan-Real-Databases.md`) is done: every ontology in ScOWL-Wisdom has a recipe.
- MySQL, MariaDB, Firebird and DuckDB have a recipe each. Oracle has none: ScOWL-Nest's Oracle images are private.
- A computer without `sqlite3` or a running Docker cannot check every recipe; `sh check-computer.sh` lists what is missing.
