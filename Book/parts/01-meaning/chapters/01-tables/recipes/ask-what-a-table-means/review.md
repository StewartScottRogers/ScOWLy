<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: ask-what-a-table-means

**First verdict: send back**, by an agent that did not write the recipe, 2026-12-27, against ScOWL ebfcbc8 on Windows. It found every command and output right. The writer fixed its findings; the reviewer has not read the fixes.

1. Items 1, 11, 13: the recipe hid that somebody must write the ontology files. Fixed: the Problem and the first paragraph of the Discussion say so.
2. Items 4, 5: the page cited for AdventureWorks did not support the sentence. Fixed: the sentence is gone.
3. Item 9: R2RML was not spelled out. Fixed, with RDB and RDF.
4. Item 10: "not just" in the Problem. Fixed.
5. Item 4: no case for capitals in a class name, or for the missing database. Fixed: cases `class-capitals` and `no-database`.
6. The generated `run.ps1`, pasted into PowerShell 7, wrote its files to the home folder. Fixed in `build/build.py`, with the same guard in `run.sh`.

Left as they are: `describe` does not explain a property such as `buyer`, nor a class that only `tables.ttl` names. Both are notes for ScOWL.
