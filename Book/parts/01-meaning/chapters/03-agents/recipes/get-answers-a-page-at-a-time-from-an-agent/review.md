<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: get-answers-a-page-at-a-time-from-an-agent

## Move to ScOWL 0.4.0-preview.7

Verdict: accept

By ScOWLy Reviewer, which did not write the change, 2027-01-01, on the working tree, against ScOWL 0.4.0-preview.7 on Windows with SQLite: all cases pass, and lint has no findings. The program now reads every text block of a result, since warnings come in a second one.

Not tried: Linux, macOS. The programs were read for platform differences and none was found.

## Second review

Verdict: accept

By the same separate agent, which did not write the recipe, 2026-12-28, at commit d746929, against ScOWL ae5851e on Windows, with SQLite: 10 of 10 cases pass, and lint has no findings. `run.sh` and `run.ps1` gave the printed answer in new folders. The new expected outputs were worked out from the fixtures, and are right. No paragraph has more than 60 words.

There are no open findings. With no database, `pages.cs` printed the error and ended with exit code 1.

The claims about 400 products and about a line break are shown by two `run:` cases that change `shop.db`, each before a run of `pages.cs`. The order matters, and the claims say so. The Solution needs no other database.

Not tried in this review: Linux, macOS, PostgreSQL, SQL Server, a real AI program, and a table that changes between two pages.

Outcome of the first review: all four findings are fixed.

## First review

Verdict: send back

By a separate agent, which did not write the recipe, 2026-12-28, against ScOWL ae5851e (0.2.0) on Windows, with SQLite: 6 of 6 cases pass, and lint has no findings. `run.sh` and `run.ps1` gave the printed answer in new folders. The expected outputs were worked out from the fixtures and agree.

`pages.cs` was also run with 400 products, which gave 200, 200 and 0 answers and then stopped, and with an empty name, which was counted. With `LIMIT 200` the message is never on the page. An error is printed, with exit code 1 (read in the program, not run).

Not tried: Linux, macOS, PostgreSQL, SQL Server, a real AI program, and a table that changes between two pages.

1. Major, items 1, 5: one line break in one name loses most of the list, with no error. With `Part 5`, line break, `big` as the name of product 5, the program prints `201 answers`, then `201 in all, 201 different`, and ends with exit code 0. The other 250 products are never asked for: 201 is not 200, so the loop stops. `OFFSET` comes from the same count of lines, so on another page it would skip products. The Discussion says only that such a value "takes more than one" line. To satisfy, in `pages.cs`: `int pagesRead = 0;` before the loop, `OFFSET {{pagesRead * PageSize}}`, `pagesRead++;` after `names.AddRange(rows);`, and `while (rowsOnPage >= PageSize);`. Tried: all three pages are then read, and the results for 450 and 400 products do not change.
2. Major, item 5, goes with finding 1: the count is still wrong with a line break, 451 for 450 products. To satisfy, in place of "The program counts lines...": "The program counts lines, and a value with a line break in it takes more than one. No page is lost, because `OFFSET` counts pages, but the number at the end is too high. Read such answers with a program for comma-separated values." In the paragraph on `OFFSET`, write "the number of answers on the pages before" in place of "the number of answers that the agent already has". Add a case for the line break, with its own database made in `setup:` and the file's name as an argument of `pages.cs`: 201, 200 and 50 answers, `451 in all, 451 different`.
3. Minor, item 4: "and the program stops there" has no case. `past-the-end` asks one question with `call.cs`; it does not run the loop. It is true (tried by hand with 400 products). To satisfy: a case of `pages.cs` with a database of 400 products, which prints 200, 200 and 0 answers and `400 in all, 400 different`.
4. Minor, item 5: "so the order is always the same" holds only while the table does not change. The console recipe says this and this one does not. To satisfy: "If the table changes between two pages, an answer can be missed or come twice."
