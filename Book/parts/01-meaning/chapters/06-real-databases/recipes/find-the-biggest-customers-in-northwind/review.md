<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: find-the-biggest-customers-in-northwind

Verdict: accept, with minor findings fixed

By a separate agent, which did not write the recipe, 2026-12-30, on 71e4233 plus the fixes below, against `ScOWLy.ScOWL.Api` 0.4.0-preview.1 and `ScOWLy.Nest.Sqlite` 0.1.0-preview.1 on Windows: all 4 cases pass, and lint has no findings. SQL on the same database gives the same three customers and amounts, with and without the discount.

1. Fixed. Item 10: "The first line of each package names it" was not a true sentence about the program.
2. Fixed. Item 9: R2RML was not spelled out; `r2rml` added to the references.
3. Fixed. Item 4: the advice on `nw:listPrice` had no case; `list-price` added.
4. Fixed. The Discussion did not say what exit code 1 means.

Not tried: Linux, macOS, `run.sh`, `run.ps1`, `build.py`.
