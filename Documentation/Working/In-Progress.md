<!-- Copyright (c) 2026 Stewart Rogers. -->
# In progress

Work that is started and not finished. Update it when work stops or moves on, and delete an entry when it is done.

## Before Sunday 2027-01-03, 17:00 Arizona time: the weekly Nest run

The Chief of Staff asked what covers the three new airline image tags that `nest-weekly.yml` would publish on Monday 03:17 UTC (message 20270102T175039Z; answered in 20270102T175322Z). Unless they or Stewart say it is covered by then, run `gh workflow disable nest-weekly.yml -R StewartScottRogers/ScOWL`, tell them and ScOWL, and enable it again when either says.

## Merge leftovers

Asked by the Chief of Staff (message 20270102T155916Z), to start after the parked work. ScOWL was sent its share.

- Here: sort every mention of ScOWL-Nest and ScOWL-Wisdom. Folder, product, command and image names (`scowl-nest`, `ghcr.io/.../scowl-nest`) stay; whatever points at an archived repository is fixed (`README.md` is done, with the common layout): `Book/AI.md`, `Book/build/build.py`, `Book/build/site.py` and the recipes, then the rest. Changes under `Book/` publish the site, so they need an accept.
- From ScOWL: a plan to move the `data-1` and `data-2` downloads to its own releases. Send it to the Chief of Staff; publish nothing, as a release needs Stewart's word. The book's recipes use neither.

## Compatibility standard

Our one such tool here is the `SessionStart` hook. Since 2027-01-01 it is AgentJig.Claude's `session-sync` (`compat/`, `hooks/session-sync/`, installed with its `compat/install.js`), with our faults injected by `node --test hooks/session-sync/scowly.test.js`. The `Session hook` workflow runs it (approved by the Chief of Staff, 2027-01-01). The start script stays as it is until holding back host updates is shared. `LICENSE.md` has a row for the two Apache folders (Stewart, 2027-01-01). Its sentence on what is not licensed now excepts those files (Stewart, 2027-01-01).

## First on return

Resumed on 2027-01-02: the Chief of Staff put the factory back on (message 20270102T152744Z). C: has since been extended and the usual limits apply (20270102T160245Z). ScOWL was sent items 2 and 3 below.

Wound down on 2027-01-02 on Stewart's order, to add disk space (message 20270102T102749Z). Nothing of this repository was left running or unpushed.

1. Start-up as in `CLAUDE.md`. ScOWL is the only child now.
2. ScOWL closed at master 89b57e4 (message 20270102T111746Z). Its first job: look at the `nest-weekly.yml` run of 2027-01-04, 03:17 UTC; if green, its BL-083 is done.
3. Parked in ScOWL: the airline views (branch `BL-123-airline-views`, task BL-123; two engine jobs to verify), and two timing tests that failed once on Windows (BL-131, BL-132).
4. Here: at the next ScOWL release, re-pin and take the changes under "For the next ScOWL release"; then move the book's links to `Wisdom/` and `Nest/`.

## Merging ScOWL-Wisdom and ScOWL-Nest into ScOWL

Ordered by Stewart, 2027-01-01 (message 20270102T051217Z, which lists the seven steps); it comes before other work. Wisdom goes first, as `Wisdom/`, then Nest, as `Nest/`. ScOWL does the merging when we say; Wisdom and Nest park and report first. Reply done to the Chief of Staff with the ScOWL commit and check runs, and do not archive the old repositories. Afterwards, update `CLAUDE.md`, `Messages/Links.md` and the book's links to the two repositories as the Chief of Staff directs; their existing releases stay where they are. ScOWL-Nest's list of its releases, images, licences and what a ScOWL release would need (nuget.org publishing and `ghcr.io` access are Stewart's) is message 20270102T051606Z. ScOWL has access to the two `ghcr.io` packages (20270102T052821Z). Before either step is called green, confirm that Wisdom's SQL Server tests and Nest's image publish really ran. Tell the Chief of Staff before the first Nest release from ScOWL: it needs a nuget.org policy. Wisdom is merged and green (ScOWL 36f74dc, 2027-01-02); its board is now https://stewartscottrogers.github.io/ScOWL/board/, and ScOWL-Wisdom is archived. Nest is merged too (ScOWL 1b6b212, all checks green) and reported done; Both old repositories are archived and off `Messages/Links.md`. Its releases stay and are still downloaded from. When both are in, move the links of `README.md`, `Book/AI.md` and the recipes from the old repositories to `Wisdom/` and `Nest/` (a book change, so it needs an accept); the archived addresses still serve the files. The new board addresses also go to the Chief of Staff.

## For the next ScOWL release

The book is on ScOWL 0.4.0-preview.8 and ScOWL-Nest 0.1.0-preview.2, and published (2027-01-01, 101 of 108 verified).

- Name the re-pin branch `verify-run/release-<name>`, so that macOS runs too.
- ScOWL BL-078: a text column with no datatype compared with a number is compared as text. `read-a-table-of-names-and-values` describes it. Merged in ScOWL after preview.8 (#106): it will be refused, except between two untyped columns.
- ScOWL BL-079: a `^` path that starts at a text or a number is answered since #123, after preview.8; it was refused. No recipe claims it; the review of `follow-links-across-several-tables` notes it.
- Merged after preview.8: `CEIL`, `FLOOR`, `REPLACE`, the XSD conversions and a `SELECT` inside a question. Recipes that show these refused will change. Also merged, and changing what the book may describe: answers follow `rr:datatype` or refuse (#108), a word in a SQLite number column gives no value (#109), and `--timeout` on `ask`, `test` and `scowl-mcp` (#110).
- Merged after preview.8: a cancelled call, or one over `--timeout`, now ends when a PostgreSQL, MySQL, MariaDB or Firebird server stops answering (#112). SQL Server and Oracle are still unbounded there.
- Merged after preview.8: the AdventureWorks sample gains `aw:store`, `aw:person` and `aw:firstName` (#113). `describe Customer` prints two more lines and `check` finds 12 linked columns, not 11: check the AdventureWorks recipes at the re-pin.
- Merged after preview.8: every `scowl-mcp` tool call has a time limit (120 seconds, or `--timeout`); the file `darkfactory/tools-off`, or three tools that crash or do not stop, turn the tools off until a restart; a database that cannot be opened is reported as "The <kind> database cannot be opened: ...", also by `scowl` (#114). Check the agent recipes and any that show that error.
- Merged after preview.8: a question with more than 2,000 statements, `FILTER`s, `BIND`s and other parts is refused while it is read (#116). The values after `VALUES` do not count.
- Perhaps a recipe on stopping a question with Ctrl+C.


## Waiting for the author

The open items in `../Planning/Decisions/README.md`.

Licences: Stewart decided on 2027-01-01 that the ScOWL repositories may hold AgentJig.Claude's Apache 2.0 hook files beside their own code, with the Apache licence text kept with them (message 20270102T024506Z).

## Where things stand

- The seven C# and agent recipes for `explain`, `draft`, `test` and `coverage` are published, on the Chief of Staff's accept.
- The real-databases plan (`Plan-Real-Databases.md`) is done: every ontology in ScOWL-Wisdom has a recipe.
- MySQL, MariaDB, Firebird and DuckDB have a recipe each. Oracle has none: ScOWL-Nest's Oracle images are private.
- A computer without `sqlite3` or a running Docker cannot check every recipe; `sh check-computer.sh` lists what is missing.
