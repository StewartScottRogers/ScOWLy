<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: find-a-misspelled-variable-in-a-question-in-csharp

Verdict: accept, with minor findings, fixed unless marked open

By ScOWLy Reviewer, which did not write the recipe, 2026-12-31, against ScOWL 0.4.0-preview.6 on Windows (the working tree, not yet committed): all cases pass after the fixes, and lint has no findings.

1. Fixed. Item 4: "explain gives SQL and no answers" and "without the PublishAot line it ends in an exception" had no case. Added explain-only.cs and the cases sql-not-answers and without-the-line.
2. Fixed. Item 5: the PublishAot paragraph now says what is turned off, writing a text value as JSON.
3. Open, for the program: the exception is a fault of ScOWL, whose explain serializes with reflection. The default of a file-based app only exposes it.

Not tried: Linux, macOS. The programs and expected outputs were read for platform differences and none was found. build.py was not run, so the generated Solution block, run.sh and run.ps1 were not seen.
