<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: test-saved-questions-after-a-change

Verdict: accept

By a separate agent, which did not write the recipe, 2026-12-31, on commit fa2d3dd, against `scowl` 0.4.0-preview.4 on Windows, with SQLite: all cases pass, and lint has no findings. No Discussion paragraph has more than 60 words. Linux, macOS and database servers were not tried.

No findings that need a change.

Left open: a folder that is not there is reported as a wrong question. That is the program's; the recipe says what happens.

## Move to ScOWL 0.4.0-preview.5

2026-12-31, by the writer, not reviewed separately. A `--questions` folder that is not there is now an error that names it. The case `no-folder` and the paragraph follow, and the point left open below about that folder is closed. All cases pass on Windows with SQLite.
