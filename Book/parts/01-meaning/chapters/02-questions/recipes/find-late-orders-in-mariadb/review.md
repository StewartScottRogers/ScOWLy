<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: find-late-orders-in-mariadb

Verdict: accept, with minor findings fixed by the reviewer.

By a separate agent, which did not write the recipe, 2026-12-30, against scowl 0.4.0-preview.2 on Windows with Docker Linux containers: after the fixes, `lint.py` has no findings and `verify.py --no-write` passes.

Not tried: Linux, macOS, `run.sh` and `run.ps1` as whole scripts.

## Findings (all fixed)

1. Item 5: "compares text without regard to capitals" is true of `=`, not of `CONTAINS`. Limited to `=`.
2. Item 4: nothing showed that the date-time columns hold no times of day, on which `>` meaning "after the day" depends. Added the case `midnight` and a paragraph.
3. Item 1: the answer is counts, not shares. Said so.
