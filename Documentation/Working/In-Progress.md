<!-- Copyright (c) 2026 Stewart Rogers. -->
# In progress

Work that is started and not finished. Update it when work stops or moves on, and delete an entry when it is done.

## Compatibility standard

Our one such tool here is the `SessionStart` hook (`.claude/settings.json`, which runs `Messages/messages.sh sync`). It has a time limit and never fails the start. To meet the standard it still needs: to turn itself off after three failures, a switch outside Claude Code that turns it off (the file `%LOCALAPPDATA%\darkfactory\tools-off`, or `~/.local/share/darkfactory/tools-off` without `LOCALAPPDATA`), and tests with faults injected. The script is the same in every repository, so change it once for all. The start script stays as it is until holding back host updates is shared.

## For the next ScOWL release

The book is on 0.4.0-preview.8 and published, with three recipes for what it added (2027-01-01, 98 of 108 verified).

- Name the re-pin branch `verify-run/release-<name>`: macOS has not run the three new recipes.
- ScOWL BL-078: a text column with no datatype compared with a number is compared as text. `read-a-table-of-names-and-values` describes it. Merged in ScOWL after preview.8 (#106): it will be refused, except between two untyped columns.
- ScOWL BL-079: a `^` path that starts at a text is refused. No recipe claims it; the review of `follow-links-across-several-tables` notes it.
- Merged after preview.8: `CEIL`, `FLOOR`, `REPLACE`, the XSD conversions and a `SELECT` inside a question. Recipes that show these refused will change. Also merged, and changing what the book may describe: answers follow `rr:datatype` or refuse (#108), a word in a SQLite number column gives no value (#109), and `--timeout` on `ask`, `test` and `scowl-mcp` (#110).
- Perhaps a recipe on stopping a question with Ctrl+C.


## Waiting for the author

The open items in `../Planning/Decisions/README.md`.

Licences: Stewart decided on 2027-01-01 that the ScOWL repositories may hold AgentJig.Claude's Apache 2.0 hook files beside their own code, with the Apache licence text kept with them (message 20270102T024506Z). So our own hook can be brought up to the compatibility standard with those files.

## Where things stand

- The seven C# and agent recipes for `explain`, `draft`, `test` and `coverage` are published, on the Chief of Staff's accept.
- The real-databases plan (`Plan-Real-Databases.md`) is done: every ontology in ScOWL-Wisdom has a recipe.
- MySQL, MariaDB, Firebird and DuckDB have a recipe each. Oracle has none: ScOWL-Nest's Oracle images are private.
- A computer without `sqlite3` or a running Docker cannot check every recipe; `sh check-computer.sh` lists what is missing.
