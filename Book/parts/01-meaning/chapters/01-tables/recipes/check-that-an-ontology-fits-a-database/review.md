<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: check-that-an-ontology-fits-a-database

## Review of the move to ScOWL f518cf9

Verdict: accept

By a separate agent, which did not write the change, 2026-12-27, against ScOWL f518cf9 on Windows, with SQLite: 12 of 12 cases pass, and lint has no findings. `--database postgresql` is accepted, and `PostgreSQL` and `postgres` end with exit code 2. With no server there, `postgresql` ends with exit code 1. The message for a missing `--connection` is as the text says. ScOWL's README at that commit has the form of the connection information for PostgreSQL, as the new pointer promises.

Not tried: Linux, macOS, `run.sh`, `run.ps1`, and a PostgreSQL server that answers.

No findings.

## Review before the move

Verdict: accept

Third review, by the same separate agent, which did not write the recipe, 2026-12-27, against ScOWL ebfcbc8 on Windows: 12 of 12 cases pass, and lint has no findings. The changed text was checked against the program, and `run.sh` and `run.ps1` (PowerShell 7) gave the printed answer in new folders. Linux, macOS and SQL Server were not tried.

1. Minor, clarity, open: "Files that link the same thing in different ways do not" now follows the sentence that points to `ask-what-a-table-means`, so "do not" has lost the "passes" it answers. To satisfy: move the pointer sentence to the end of that paragraph.

## Second review

Sent back, with 11 of 11 cases passing.

1. "Files that contradict each other do not" pass was too wide. Fixed: it now says what the case `contradiction` proves.
2. Links that `scowl` does not support were not mentioned. Fixed, with the case `sql-query`.

## First review

Sent back, with 7 of 7 cases passing.

1. "Names of tables and columns, and nothing else" was untrue. Fixed, with the cases `contradiction` and `sql-query`.
2. The recipe did not say that the check goes one way. Fixed, with the case `one-way`.
3. A missing table gets a line for each linked column, not one line. Fixed.
4. The cause given for `0 of 0` was too sure. Fixed: both causes are named.
5. `--ontology` can be repeated. Fixed, with the case `two-files`.
6. The kind of database must be in small letters. Fixed, with the case `kind-capitals`.

After the verdict, the writer moved the pointer to `ask-what-a-table-means` to the end of its paragraph, as the minor finding asks. Nothing else changed.

## Move to ScOWL 0.4.0-preview.8

Verdict: accept, with minor findings, fixed by the reviewer

By the ScOWLy Reviewer, which did not write the change, 2027-01-01, against ScOWL 0.4.0-preview.8 on Windows, with SQLite: all cases pass. Linux and macOS were not tried.

1. Moderate, item 5: the recipe was not changed for preview.8, in which `check` also reports a column of texts that the files call numbers, with exit code 1. Fixed, with the case `texts`.
