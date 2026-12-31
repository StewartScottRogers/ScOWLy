<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: find-a-misspelled-variable-in-a-question

Verdict: accept, with a minor finding fixed by the reviewer

By a separate agent, which did not write the recipe, 2026-12-31, on commit fa2d3dd, against `scowl` 0.4.0-preview.4 on Windows, with SQLite: all cases pass, and lint has no findings. No Discussion paragraph has more than 60 words. Linux, macOS and database servers were not tried.

1. Fixed. Item 10: "none about the whole block, as `MINUS` does" could be read as saying that `MINUS` gets none. Reworded.

Left open: the case `solution` matches the SQL of this build in full, so a later ScOWL may change it.

## Move to ScOWL 0.4.0-preview.5

2026-12-31, by the writer, not reviewed separately. The warnings of `explain` changed. `no-orders.rq` now has `?stor`, because `?stroe`, with two letters swapped, gets no warning of its own any more. The Discussion and the cases follow; new cases `swapped`, `not-exists-swapped` and `only-in-filter`. All cases pass on Windows with SQLite.
