<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: find-what-an-ontology-leaves-out-from-an-agent

Verdict: accept, with minor findings, fixed unless marked open

By ScOWLy Reviewer, which did not write the recipe, 2026-12-31, against ScOWL 0.4.0-preview.6 on Windows (the working tree, not yet committed): all cases pass after the fixes, and lint has no findings.

1. Fixed. Item 4: "No tool checks the files" and "no tool takes the options" had no case here. Reworded.
2. Checked: a missing column is an error from ask, "no such column: t0.Fax", as the recipe says.

Not tried: Linux, macOS. The programs and expected outputs were read for platform differences and none was found. build.py was not run, so the generated Solution block, run.sh and run.ps1 were not seen.
