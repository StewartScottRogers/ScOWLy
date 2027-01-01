<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: follow-links-across-several-tables

## Writer's review

Verdict: accept, by the writer, 2027-01-01.

All cases pass against ScOWL 0.4.0-preview.8 on Windows with SQLite, `run.sh` gives the printed answer, and lint has no findings. A separate review has not been made yet.

Not tried: Linux, macOS, `run.ps1`, and any database other than SQLite.

Fixed while reviewing: a sentence about leaving out `DISTINCT` when adding up had no case and was not right, and was removed.

Open, for ScOWL and not for the text: `"Bell" ^ex:name ?x` is refused with "a statement cannot be about a text or a number", although SPARQL 1.1 reads it as `?x ex:name "Bell"`, which is answered. The recipe makes no claim about it.
