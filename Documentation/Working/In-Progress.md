<!-- Copyright (c) 2026 Stewart Rogers. -->
# In progress

Work that is started and not finished. Update it when work stops or moves on, and delete an entry when it is done.

## Compatibility standard

Our one such tool here is the `SessionStart` hook (`.claude/settings.json`, which runs `Messages/messages.sh sync`). It has a time limit and never fails the start. To meet the standard it still needs: to turn itself off after three failures, a switch outside Claude Code that turns it off (the file `%LOCALAPPDATA%\darkfactory\tools-off`, or `~/.local/share/darkfactory/tools-off` without `LOCALAPPDATA`), and tests with faults injected. The script is the same in every repository, so change it once for all. The start script stays as it is until holding back host updates is shared.

## Recipes for what ScOWL 0.4.0-preview.8 adds

The book moved to preview.8 and is published (2027-01-01, 98 of 105 verified). Approved by the Chief of Staff: recipes for what the release adds.

- In hand, on branch `verify-run/preview-8-recipes`: `FILTER EXISTS`; paths with `/`, `^` and `|`; inverse and equivalent words. A separate review, then the platform tests and the Chief of Staff's accept.
- Perhaps later: stopping a question with Ctrl+C.
- ScOWL BL-078: a text column with no datatype compared with a number is compared as text. `read-a-table-of-names-and-values` describes it; change it when a release fixes it.


## Waiting for the author

The open items in `../Planning/Decisions/README.md`.

## Where things stand

- The seven C# and agent recipes for `explain`, `draft`, `test` and `coverage` are published, on the Chief of Staff's accept.
- The real-databases plan (`Plan-Real-Databases.md`) is done: every ontology in ScOWL-Wisdom has a recipe.
- MySQL, MariaDB, Firebird and DuckDB have a recipe each. Oracle has none: ScOWL-Nest's Oracle images are private.
- A computer without `sqlite3` or a running Docker cannot check every recipe; `sh check-computer.sh` lists what is missing.
