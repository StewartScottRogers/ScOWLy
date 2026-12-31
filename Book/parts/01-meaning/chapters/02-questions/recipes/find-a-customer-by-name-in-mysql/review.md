<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: find-a-customer-by-name-in-mysql

Verdict: accept, with minor findings fixed by the reviewer.

By a separate agent, which did not write the recipe, 2026-12-30, against scowl 0.4.0-preview.2 on Windows with Docker Linux containers: after the fixes, `lint.py` has no findings and `verify.py --no-write` passes.

Not tried: Linux, macOS, `run.sh` and `run.ps1` as whole scripts.

## Findings (all fixed)

1. Item 2: "however the name is typed" promised too much (a trailing space counts). Now "whatever capitals".
2. Item 4: the pointer about other databases led to a recipe that does not show it. It now names Firebird, whose recipe has the case.
3. Item 7: the refusal of `SslMode=verify-full` did not say what to do. Added.
