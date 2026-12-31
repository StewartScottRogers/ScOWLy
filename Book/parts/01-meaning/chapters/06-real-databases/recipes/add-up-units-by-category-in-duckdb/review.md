<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: add-up-units-by-category-in-duckdb

Verdict: accept, with minor findings fixed by the reviewer.

By a separate agent, which did not write the recipe, 2026-12-30, against scowl 0.4.0-preview.2 on Windows with Docker Linux containers: after the fixes, `lint.py` has no findings and `verify.py --no-write` passes.

Not tried: Linux, macOS, `run.sh` and `run.ps1` as whole scripts.

## Findings (all fixed)

1. Item 4: the places ScOWL looks for DuckDB's library were wrong for macOS and Linux (checked in `NativeDuckDb.cs`). The sentence no longer lists them.
2. Item 6: the options of `ask` were not explained. Added.

Also checked by hand: without `UseCurrentRuntimeIdentifier`, the solution program does not find the library.
