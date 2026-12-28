<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: find-what-is-missing-in-csharp

## Third review

Verdict: accept

By the same separate agent, which did not write the recipe, 2026-12-28, at commit 9056a84, on Windows, with SQLite: all cases pass, and lint has no findings. Only the changes since the second review were looked at. Finding 7 is fixed. Nothing is open.

Not tried: Linux, macOS, PostgreSQL, SQL Server.

## Second review

Verdict: accept, with one minor finding open

By the same separate agent, which did not write the recipe, 2026-12-28, at commit 9f1a959, against `ScOWLy.ScOWL.Api` 0.4.0-preview.1 on Windows, with SQLite: all cases pass, and lint has no findings. `run.sh` and `run.ps1`, with the program beside them, gave the printed answer in new folders. No paragraph has more than 60 words.

Outcome of the first review: all six findings are fixed. The eight stores with odd identifiers are now counted as 8. The new cases `drop-a-column` and `half-way` are true.

7. Fixed. Minor, item 4: "because `dotnet run` ends with 1 when it cannot build the program" has no case, and the recipe does not say how it is known. It is true: a program that does not compile gave 1. To satisfy, add after it: "That was tried by hand."

Not tried: Linux, macOS, PostgreSQL, SQL Server.

## First review

Verdict: send back, for finding 1; the rest is minor.

By a separate agent, which did not write the recipe, 2026-12-28, at commit 6db6d71, against `ScOWLy.ScOWL.Api` 0.4.0-preview.1 on Windows, with SQLite: all cases pass, and lint has no findings. `run.sh` and `run.ps1`, with the program beside them, gave the printed answer in new folders. The expected outputs were worked out from the fixtures, and are right. No paragraph has more than 60 words. The cited links open.

1. Fixed. Moderate, items 1, 5: exit code 1 stands for "something is missing", but `dotnet run` also ends with 1 when it cannot build the program. Tried with a program that does not compile: exit code 1. A nightly run that cannot be built would so be taken for missing things, and the Discussion says that the exit code tells what happened. To satisfy, give "something is missing" a code of its own, 3: in the last line of the program, its second comment line, the case `solution`, `exit-codes` and the Discussion, with the sentence: "It is 3 and not 1, because `dotnet run` ends with 1 when it cannot build the program."
2. Fixed. Minor, items 5, 8: a wrong name inside the braces gives a false 0. With `{ ?order ex:placedBy ?shop }` in the first check, the program prints "Stores without an order: 0", and no message. "Call what you look for `?thing`" does not cover it. To satisfy, add as a paragraph: "Use `?thing` inside the braces too. With another name there, the condition is about any order of any store, the number is 0, and no message says why. That was tried by hand." If `?thing` is nowhere in the condition, ScOWL refuses it, and the exit code is 2.
3. Fixed. Minor, item 5: `ReadThings` splits at more than the ends of lines. ScOWL keeps every character from U+0080 in an identifier, and `ReplaceLineEndings` also breaks at U+0085, U+2028 and U+2029. Eight stores, two of them with such a character, were counted as 10. `scowl` ends these lines with a carriage return and a line feed on every computer. To satisfy, leave out `ReplaceLineEndings`, and split at `"\r\n"`. Tried: 8, and the solution prints the same.
4. Fixed. Minor, item 5: "Reading lines is enough for identifiers" has an exception. A comma in a column's value arrives as `%2C`, but a comma in the template of the ontology files, such as `store,{StoreID}`, puts the identifier in quotation marks, and the program prints them. To satisfy, add: "A comma in the template of your identifiers puts them in quotation marks, so use JSON then too."
5. Fixed. Minor, item 4: the case `no-database` fails at the first check. No case has a check that fails after others were printed, and the Discussion does not say that the later ones are not made. The program is right there: with a database without the column `Phone`, it printed the first check, then "Stores without a phone number: not checked. scowl ask: no such column: e.Phone", exit code 2. To satisfy, make that a case, or say after "and stops.": "The checks after it are not made. That was tried by hand, with a column missing."
6. Fixed. Minor, item 12: `exit-codes: [0, 1]` leaves out the 2 that the case `no-database` expects. To satisfy: `[0, 2, 3]` with finding 1.

Checked and right: identifiers with a space, a comma, a quotation mark, a line break and É; an empty identifier; the missing and the empty phone number; both kinds of order without a store.

Not tried: Linux, macOS, PostgreSQL, SQL Server.
