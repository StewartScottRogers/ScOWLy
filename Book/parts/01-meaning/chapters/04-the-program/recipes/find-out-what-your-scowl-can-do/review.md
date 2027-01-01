<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: find-out-what-your-scowl-can-do

## Review of the move to ScOWL f518cf9

Verdict: accept

By a separate agent, which did not write the change, 2026-12-27, against ScOWL f518cf9 on Windows, with SQLite: 10 of 10 cases pass, and lint has no findings. `run.sh` gave the printed answer in a new folder. `--help` was compared with that of ebfcbc8: only the line for `describe` differs, and `--query-file` is still left out. The version is still 0.1.0.

Not tried: Linux, macOS, `run.ps1`, and a PostgreSQL server.

No findings.

## Review before the move

Verdict: accept

Second review, by the same separate agent, which did not write the recipe, 2026-12-27, against ScOWL ebfcbc8 on Windows: 10 of 10 cases pass, and lint has no findings. `run.sh` and `run.ps1` gave the printed answer in a new folder. The changed text was checked against the program and its source, with three more OWL/XML files and five more questions. All nine findings of the first review are fixed; the new text has the two minor findings below. Linux, macOS, SQL Server and a computer without its driver were not tried.

1. Minor, item 5, open: "This copy reads two databases" and "this copy refuses" mean the copy that the book was checked with, but beside "your copy" they read as the reader's own. For a reader with a newer ScOWL, which also reads PostgreSQL, the first is then false. To satisfy: "The copy that this recipe was checked with reads two databases, ..." and "which `scowl status` does not name and that copy refuses".
2. Minor, items 4, 5, open: "before it opens any file" is too wide. `BIND` is refused that way, but a question for the class of a thing, `?o a ?c`, is refused as not supported only after the ontology is read, and `--query-file` is itself a file that is opened. To satisfy: "`scowl ask` refuses a part that is missing with a message and exit code 1, so trying your question is a test too. For `BIND`, it does so before it opens an ontology or a database."

## First review

Sent back, with 8 of 8 cases passing.

1. Major, items 4, 5: `--help` was said to list each command with its options, but it leaves out `--query-file`. Fixed, in the text and in the claim of the case `help`.
2. Major, items 1, 5: the README was given as the list for the reader's copy, but it describes the newest ScOWL. Fixed, in the Discussion and in See Also.
3. Medium, item 4: no case showed that a missing part of SPARQL is refused. Fixed, with the case `missing-part`; the new wording has finding 2 above.
4. Medium, items 1, 13: the text did not say that `scowl status` does not look for the driver that SQL Server needs. Fixed. It rests on ScOWL's source.
5. Minor, item 4: the unchanged version number had no case or citation. Fixed: the text says that it rests on the source, and cites the README for there being no release. Every commit that has `--version` was read, and says 0.1.0.
6. Minor, item 5: "a script that loses its command by mistake does not fail" was too wide. Fixed.
7. Minor, item 4: the case `not-a-connection-test` checked only the first words. Fixed: it expects the whole sentence.
8. Minor, item 9: XML was not spelled out. Fixed.
9. Optional, item 1: OWL/XML files were not mentioned. Fixed, with the case `owl-xml`.

After the verdict, the writer made the changes that the two open findings of the second review ask for, and the same change in the claim of `missing-part`. Nothing else changed.

2026-12-30, review of the move to 0.4.0-preview.3 (separate reviewer): "It is not complete" contradicted the sentence after it; reworded.

## Move to ScOWL 0.4.0-preview.5

2026-12-31, by the writer, not reviewed separately. Only the version number changed, in the text and the case. All cases pass on Windows.

## Move to ScOWL 0.4.0-preview.6

2026-12-31, by the writer, not reviewed separately. Only the version numbers changed, in the text and the cases. Verified on Windows.

## Move to ScOWL 0.4.0-preview.8

Verdict: accept

By the ScOWLy Reviewer, which did not write the change, 2027-01-01, against ScOWL 0.4.0-preview.8 on Windows, with SQLite: all cases pass. Linux and macOS were not tried.

Only the version number. No findings.
