<!-- Copyright (c) 2026 Stewart Rogers. -->
# In progress

Work that is started and not finished. Update it when work stops or moves on, and delete an entry when it is done.

## Moving to ScOWL 0.4.0-preview.7

Stopped on 2027-01-01, when Stewart closed the factory. This note is on branch `handoff/close-factory`; the work is on `verify-run/preview-7`, committed and pushed.

- Done: pins, recipes, fact sheets, and a separate review (accept, with minor fixes). Checked on Windows without Docker, PostgreSQL or SQL Server.
- Running when stopped: test run 53106003967 on GitHub (`gh run view 53106003967`). Nobody is watching it.
- Next: if all three platforms pass, ask the Chief of Staff's accept. On the accept, merge to `master`, set the log row, watch the Book run and check the site. Then mark ScOWL's release message handled (claimed, `20270101T065041Z-...`).
- A macOS failure on an image pull or download is a network fault: rerun the failed job. Loosen no check.

## Waiting for the author

The open items in `../Planning/Decisions/README.md`.

## Where things stand

- The seven C# and agent recipes for `explain`, `draft`, `test` and `coverage` are published, on the Chief of Staff's accept.
- The real-databases plan (`Plan-Real-Databases.md`) is done: every ontology in ScOWL-Wisdom has a recipe.
- MySQL, MariaDB, Firebird and DuckDB have a recipe each. Oracle has none: ScOWL-Nest's Oracle images are private.
- A computer without `sqlite3` or a running Docker cannot check every recipe; `sh check-computer.sh` lists what is missing.
