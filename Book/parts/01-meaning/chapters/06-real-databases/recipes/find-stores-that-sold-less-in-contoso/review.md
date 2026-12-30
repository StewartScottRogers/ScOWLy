<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: find-stores-that-sold-less-in-contoso

Verdict: accept, with minor findings fixed

By a separate agent, which did not write the recipe, 2026-12-30, on 71e4233 plus the fixes below, against `ScOWLy.ScOWL.Api` 0.4.0-preview.1 and `ScOWLy.Nest.Sqlite` 0.1.0-preview.1 on Windows: all 3 cases pass, and lint has no findings. SQL on the same database gives the same 57 stores and the same three.

1. Fixed. Item 10: "The first line of each package names it" was not a true sentence about the program.
2. Fixed. Item 9: R2RML was not spelled out; `r2rml` added to the references.
3. Fixed. Item 5: "the question returns every store" was false: it returns the 58 of 74 that sold in 2022 or 2023.
4. Fixed. Item 5: "cannot compare two totals yet" promised a change; "yet" removed.
5. Fixed. Item 4: added what a store with no sales in a year gets (0), with the case `no-sales-in-a-year`.

Not tried: Linux, macOS, `run.sh`, `run.ps1`, `build.py`.
