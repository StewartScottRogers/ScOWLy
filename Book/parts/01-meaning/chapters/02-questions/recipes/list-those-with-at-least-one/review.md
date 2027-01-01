<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: list-those-with-at-least-one

## Writer's review

Verdict: accept, by the writer, 2027-01-01.

All cases pass against ScOWL 0.4.0-preview.8 on Windows with SQLite, `run.sh` gives the printed answer, and lint has no findings. A separate review has not been made yet.

Not tried: Linux, macOS, `run.ps1`, and any database other than SQLite.

Fixed while reviewing: the Discussion said that `EXISTS` works with `!` and `&&`, and no case showed it; the case `and-not` was added.

## Separate review

Reviewer: ScOWLy Reviewer, 2027-01-01. Verdict: accept, with minor findings, fixed.

1. The Discussion showed only that `DISTINCT ?name` loses a store, and not that `DISTINCT ?store ?name` keeps both, which a reader could take to mean that `DISTINCT` cannot do the task (items 3 and 13). Said so, with the case `distinct-store`.
2. "Without it, it is the number of orders" left out `COUNT(DISTINCT ?store)`, which `count-each-thing-once` teaches. Said so, with the case `count-distinct`, and linked.
3. `find-what-is-missing` did not point here. It does now.

The cases pass against ScOWL 0.4.0-preview.8 on Windows with SQLite. Linux, macOS, `run.ps1` and other databases were not tried.
