<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: draft-an-ontology-from-a-database-from-an-agent

Verdict: accept, with minor findings, fixed unless marked open

By ScOWLy Reviewer, which did not write the recipe, 2026-12-31, against ScOWL 0.4.0-preview.6 on Windows (the working tree, not yet committed): all cases pass after the fixes, and lint has no findings.

1. Fixed. Item 4: "draft writes no file" had no case. Added writes-nothing.
2. Fixed. Item 4: removed "without --ontology the server does not start", tried by hand only.
3. Open, for the program: the draft tool puts its warnings in the same text block as the Turtle, so the text saved whole does not parse (case saved-whole). The recipe says so and works round it.

Not tried: Linux, macOS. The programs and expected outputs were read for platform differences and none was found. build.py was not run, so the generated Solution block, run.sh and run.ps1 were not seen.
