<!-- Copyright (c) 2026 Stewart Rogers. -->
# In progress

Work that is started and not finished. Update it when work stops or moves on, and delete an entry when it is done.

## Moving to ScOWL 0.4.0-preview.7, then the Quality Editor's findings

As of 2027-01-01 08:20Z.

1. `verify-run/preview-7` (09d8531): run 53106003967 passed on all three platforms. The Chief of Staff's accept was asked for by message. On the accept: merge to `master`, set the log row, watch the Book run, check the site, and mark ScOWL's release message handled (`20270101T065041Z-...`).
2. `quality-findings`, also pushed as `verify-run/quality-findings`: the nine findings and the `llms.txt` line, reviewed. Run 53111315631 was running. After step 1 and a passing run, merge and publish (publishing these fixes is approved, message `20270101T074745Z-...`), then answer that message and `20270101T080318Z-...`.
3. Then: give the console and C# `describe` rows in `plan.yml` the triplet `ask-what-a-table-means`; correct the notes that say ScOWL has no task board (`Working-Rules.md`, `Decisions/README.md`).

The factory computer is short of disk (`C:`) and memory; the Chief of Staff was told.

## Waiting for the author

The open items in `../Planning/Decisions/README.md`.

## Where things stand

- The seven C# and agent recipes for `explain`, `draft`, `test` and `coverage` are published, on the Chief of Staff's accept.
- The real-databases plan (`Plan-Real-Databases.md`) is done: every ontology in ScOWL-Wisdom has a recipe.
- MySQL, MariaDB, Firebird and DuckDB have a recipe each. Oracle has none: ScOWL-Nest's Oracle images are private.
- A computer without `sqlite3` or a running Docker cannot check every recipe; `sh check-computer.sh` lists what is missing.
