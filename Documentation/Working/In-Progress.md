<!-- Copyright (c) 2026 Stewart Rogers. -->
# In progress

Work that is started and not finished. Update it when work stops or moves on, and delete an entry when it is done.

## Approved by the Chief of Staff, 2027-01-01

- Done: a separate reviewer has read the recipes the Quality Editor did not, in eight batches (log, 2027-01-01). macOS has not run the changed recipes; the next release run will (ADR-0011).
- After the next ScOWL release: move the book to it, with recipes for what it adds.
- At that move, expect refusals: ScOWL PR #92 refuses a `SELECT` name in `HAVING`, and PR #93 refuses comparing, sorting or calculating with a text column linked as numbers (`check` lists them). `find-what-changed-between-two-tables` has such a case. Write no `+ 0` workaround.

## Compatibility standard

Our one such tool here is the `SessionStart` hook (`.claude/settings.json`, which runs `Messages/messages.sh sync`). It has a time limit and never fails the start. To meet the standard it still needs: to turn itself off after three failures, a switch outside Claude Code that turns it off (the file `%LOCALAPPDATA%\darkfactory\tools-off`, or `~/.local/share/darkfactory/tools-off` without `LOCALAPPDATA`), and tests with faults injected. The script is the same in every repository, so change it once for all. The start script stays as it is until holding back host updates is shared.

## ScOWL 0.4.0-preview.8

Stewart approved the release on 2027-01-01. It is not published yet. After the factory restarted, ScOWL was asked to finish (message 20270101T183707Z).

- When it is published, reply to the release message from ohreallymedia (20270101T161354Z, claimed here).
- Then move the book to it by `Re-pinning.md`, on a `verify-run/release-<name>` branch so that macOS runs too.
- The site shows 62 of 105 verified. None is broken; the release run should restore most of the count.

## Waiting for the author

The open items in `../Planning/Decisions/README.md`.

## Where things stand

- The seven C# and agent recipes for `explain`, `draft`, `test` and `coverage` are published, on the Chief of Staff's accept.
- The real-databases plan (`Plan-Real-Databases.md`) is done: every ontology in ScOWL-Wisdom has a recipe.
- MySQL, MariaDB, Firebird and DuckDB have a recipe each. Oracle has none: ScOWL-Nest's Oracle images are private.
- A computer without `sqlite3` or a running Docker cannot check every recipe; `sh check-computer.sh` lists what is missing.
