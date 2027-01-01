<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: ask-what-a-table-means

## Review of the move to ScOWL f518cf9

Verdict: accept

By a separate agent, which did not write the change, 2026-12-27, against ScOWL f518cf9 on Windows, with SQLite: 13 of 13 cases pass, and lint has no findings. `run.sh` and `run.ps1` (PowerShell 7) gave the printed answer in new folders. `buyer`, `Customer` and `sales.customer` were tried with both files and with each file alone, and the unchanged text was read against the changes in ScOWL's source.

Not tried: Linux, macOS, and a PostgreSQL server.

1. Minor, item 5, fixed, and confirmed by the same reviewer: "says who the buyer is" promises more than the answer gives, which is "Who the customer is." It names nobody. To satisfy: "`scowl describe buyer` says what `buyer` means, and that the column `StoreID` of the table holds it."
2. Minor, item 14, fixed, and confirmed by the same reviewer; the last sentence now names the option, which is right: with the new sentence, the paragraph that starts "`--ontology` takes a folder or a file" has more than 60 words. To satisfy: start a new paragraph at "Without the file that links the tables".

## Review before the move

Verdict: accept

Second review, by a session that wrote neither the recipe nor the fixes, 2026-12-27, against ScOWL ebfcbc8 on Windows: 11 of 11 cases pass. The six findings below are fixed. `run.sh`, `run.ps1` and `run.ps1` pasted into PowerShell 7 were each run in an empty folder: same answer, and the files stay in that folder. No new finding for the recipe.

- For ScOWL: with only `meaning.ttl`, the table's name `Sales.Customer` is not found, and the message does not say that no file links a table.

## First review

**First verdict: send back**, by an agent that did not write the recipe, 2026-12-27, against ScOWL ebfcbc8 on Windows. It found every command and output right. The writer fixed its findings.

1. Items 1, 11, 13: the recipe hid that somebody must write the ontology files. Fixed: the Problem and the first paragraph of the Discussion say so.
2. Items 4, 5: the page cited for AdventureWorks did not support the sentence. Fixed: the sentence is gone.
3. Item 9: R2RML was not spelled out. Fixed, with RDB and RDF.
4. Item 10: "not just" in the Problem. Fixed.
5. Item 4: no case for capitals in a class name, or for the missing database. Fixed: cases `class-capitals` and `no-database`.
6. The generated `run.ps1`, pasted into PowerShell 7, wrote its files to the home folder. Fixed in `build/build.py`, with the same guard in `run.sh`.

Left as they are: `describe` does not explain a property such as `buyer`, nor a class that only `tables.ttl` names. Both are notes for ScOWL.

## Move to ScOWL 0.4.0-preview.8

Verdict: accept

By the ScOWLy Reviewer, which did not write the change, 2027-01-01, against ScOWL 0.4.0-preview.8 on Windows, with SQLite: all cases pass. Linux and macOS were not tried.

The tables that now come from `rdfs:range` are said in the Discussion, and have the cases `list`, `kinds` and `not-linked`. No findings.
