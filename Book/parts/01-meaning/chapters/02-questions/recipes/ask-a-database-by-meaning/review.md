<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: ask-a-database-by-meaning

## Review of the move to ScOWL f518cf9

Verdict: accept

By a separate agent, which did not write the change, 2026-12-27, against ScOWL f518cf9 on Windows, with SQLite: 14 of 14 cases pass, and lint has no findings. The part of ScOWL that writes SQL changed; the reader of questions did not. Sixteen questions with unsupported or unlinked parts were tried, and each was refused with a message.

Not tried: Linux, macOS, `run.sh`, `run.ps1`, and a PostgreSQL server.

No findings.

## Review before the move

Verdict: accept

Second review, by the same separate agent, which did not write the recipe, 2026-12-27, against ScOWL ebfcbc8 on Windows: 14 of 14 cases pass, and lint has no findings. The changed text was checked against the program, and `run.sh` gave the printed answer in a new folder. The new `run.ps1`, Linux, macOS and SQL Server were not tried.

1. Minor, item 5, open: "Other spelling mistakes are not caught" is too wide. A variable misspelled only in the `SELECT` line or in a `FILTER` is caught: `No statement in the question mentions ?tt`, exit code 1. A reader who believes the sentence is only more careful than needed. To satisfy: "Some other spelling mistakes are not caught."

## First review

Sent back, with 10 of 10 cases passing.

1. Items 4, 5: the text said that a spelling mistake does not look like an empty result, which is false for values and variables. Fixed, with the cases `misspelled-value` and `misspelled-variable`; the new wording has the finding above.
2. Items 6, 8: `--ontology`, `--database` and `--connection` were explained only by pointing to `scowl check`. Fixed: each is explained here.
3. Minor, items 4, 5: JSON was said to give the type of each value. Fixed: the text now speaks only of the totals.
4. Minor, item 1: one line for each order, while the Problem asked which stores. Fixed in the Problem and the Discussion, with the case `one-for-each-order`.
5. Minor, item 5: `Company` gives identifiers, not names. Fixed.
6. Minor, item 4: no case for both `--query` and `--query-file`. Fixed, with the case `two-questions`.

After the verdict, the writer changed "Other spelling mistakes" to "Some other spelling mistakes", as the minor finding asks. Nothing else changed.

## Move to ScOWL 0.4.0-preview.8

Verdict: accept

By the ScOWLy Reviewer, which did not write the change, 2027-01-01, against ScOWL 0.4.0-preview.8 on Windows, with SQLite: all cases pass. Linux and macOS were not tried.

`REPLACE` takes the place of `FILTER EXISTS` as the refused form. No claim is weaker. No findings.
