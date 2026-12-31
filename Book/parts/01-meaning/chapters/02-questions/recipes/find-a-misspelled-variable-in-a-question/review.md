<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: find-a-misspelled-variable-in-a-question

Verdict: accept, with a minor finding fixed by the reviewer

By a separate agent, which did not write the recipe, 2026-12-31, on commit fa2d3dd, against `scowl` 0.4.0-preview.4 on Windows, with SQLite: all cases pass, and lint has no findings. No Discussion paragraph has more than 60 words. Linux, macOS and database servers were not tried.

1. Fixed. Item 10: "none about the whole block, as `MINUS` does" could be read as saying that `MINUS` gets none. Reworded.

Left open: the case `solution` matches the SQL of this build in full, so a later ScOWL may change it.
