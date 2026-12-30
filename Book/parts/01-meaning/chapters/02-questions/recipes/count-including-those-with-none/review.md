# Review

Verdict: accept, with minor findings fixed by the reviewer.

Build checked against: scowl 0.4.0-preview.1 on Windows; lint.py clean, verify.py --no-write passes.

## Findings (all fixed)

- SPARQL sentence did not spell out its acronym in the way the accepted recipes do.
- "This year" would age (the filter is fixed at 2026-01-01) and the filter text was not shown.
- "Removes the lines without a day" was wrong for Lake Cycles, which has a day that is too early.
- HAVING (?orders = 0) used a SELECT alias, which standard SPARQL does not allow in HAVING; now HAVING (COUNT(?order) = 0).
- "No message says that a store is missing" had no check; the case now expects empty stderr.
