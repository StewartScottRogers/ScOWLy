<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: say-that-two-words-mean-the-same

## Writer's review

Verdict: accept, by the writer, 2027-01-01.

All cases pass against ScOWL 0.4.0-preview.8 on Windows with SQLite, `run.sh` gives the printed answer, and lint has no findings. A separate review has not been made yet.

Not tried: Linux, macOS, `run.ps1`, and any database other than SQLite.

## Separate review

Reviewer: ScOWLy Reviewer, 2027-01-01. Verdict: accept, with minor findings, fixed.

1. "a warning and no answers" did not say that the word is refused with exit code 1, and "So does equivalence with a description" did not match its case, where the rest is answered. Rewritten as two paragraphs.
2. `add-your-own-words-to-a-shared-ontology` gave a second name with `rdfs:subClassOf`, which goes one way only, and did not point here. Its prose and See Also do now.

The cases pass against ScOWL 0.4.0-preview.8 on Windows with SQLite. Linux, macOS, `run.ps1` and other databases were not tried.
