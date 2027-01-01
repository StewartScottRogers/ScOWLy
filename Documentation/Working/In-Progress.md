<!-- Copyright (c) 2026 Stewart Rogers. -->
# In progress

Work that is started and not finished. Update it when work stops or moves on, and delete an entry when it is done.

## Moving to ScOWL 0.4.0-preview.7

On branch `verify-run/preview-7`, by `Re-pinning.md`. It needs a separate review, the platform tests and the accept. ScOWL's release message is claimed, and is marked handled when this is published.

## Waiting for the author

The open items in `../Planning/Decisions/README.md`.

## Where things stand

- The seven C# and agent recipes for `explain`, `draft`, `test` and `coverage` are published, on the Chief of Staff's accept.
- The real-databases plan (`Plan-Real-Databases.md`) is done: every ontology in ScOWL-Wisdom has a recipe.
- MySQL, MariaDB, Firebird and DuckDB have a recipe each. Oracle has none: ScOWL-Nest's Oracle images are private.
- A computer without `sqlite3` or a running Docker cannot check every recipe; `sh check-computer.sh` lists what is missing.
