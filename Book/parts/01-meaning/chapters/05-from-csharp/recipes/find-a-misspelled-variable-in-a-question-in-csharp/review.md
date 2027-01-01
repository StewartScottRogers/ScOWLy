<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: find-a-misspelled-variable-in-a-question-in-csharp

## Move to ScOWL 0.4.0-preview.7

Verdict: accept

By ScOWLy Reviewer, which did not write the change, 2027-01-01, on the working tree, against ScOWL 0.4.0-preview.7 on Windows with SQLite: all cases pass, and lint has no findings. Open finding 3 of the review below is fixed in ScOWL. The PublishAot line, its paragraph and the case without-the-line are removed. The case wrong-value asks a question with a text value without the line.

Not tried: Linux, macOS. The programs were read for platform differences and none was found.

## Earlier review

Verdict: accept, with minor findings, fixed unless marked open

By ScOWLy Reviewer, which did not write the recipe, 2026-12-31, against ScOWL 0.4.0-preview.6 on Windows (the working tree, not yet committed): all cases pass after the fixes, and lint has no findings.

1. Fixed. Item 4: "explain gives SQL and no answers" and "without the PublishAot line it ends in an exception" had no case. Added explain-only.cs and the cases sql-not-answers and without-the-line.
2. Fixed. Item 5: the PublishAot paragraph now says what is turned off, writing a text value as JSON.
3. Open, for the program: the exception is a fault of ScOWL, whose explain serializes with reflection. The default of a file-based app only exposes it.

Not tried: Linux, macOS. The programs and expected outputs were read for platform differences and none was found. build.py was not run, so the generated Solution block, run.sh and run.ps1 were not seen.
