<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: list-those-with-at-least-one

## Writer's review

Verdict: accept, by the writer, 2027-01-01.

All cases pass against ScOWL 0.4.0-preview.8 on Windows with SQLite, `run.sh` gives the printed answer, and lint has no findings. A separate review has not been made yet.

Not tried: Linux, macOS, `run.ps1`, and any database other than SQLite.

Fixed while reviewing: the Discussion said that `EXISTS` works with `!` and `&&`, and no case showed it; the case `and-not` was added.
