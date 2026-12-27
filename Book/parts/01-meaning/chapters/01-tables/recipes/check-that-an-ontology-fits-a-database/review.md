<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: check-that-an-ontology-fits-a-database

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
