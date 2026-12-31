<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: compare-two-periods

## Second review

Verdict: accept, with two minor findings, a sentence each. The writer has since added both, in the words that the findings propose.

By the same separate agent, which did not write the recipe, 2026-12-29, on the changed files in the working tree after commit e2c92f3, not committed yet, against `scowl` 0.4.0-preview.1 on Windows, with SQLite 3.55.0: all cases pass, the new ones included, and lint has no findings. The run scripts were not run again, because they are still those of the first version: the files of `recipe.yml` were written to a new folder and used there. No paragraph has more than 60 words.

Outcome of the first review: all three findings are fixed. New:

1. Minor, item 5: with fractions, a difference of nothing can show as a very small number. Tried, with 0.1 and 0.2 in January and 0.3 in February: `0.30000000000000004,0.3,-0.0000000000000000277555756156`. SQLite keeps fractions as approximations, and `xsd:decimal` does not change that. The recipe now invites amounts with fractions, so a reader can meet this. To satisfy, add: "SQLite keeps fractions as approximations, so a difference of 0 can show as a very small number. That was tried by hand."
2. Minor, item 4: "A store that has only such orders is missing, unless you add that third part" has no case, and the recipe does not say how it was tried. It is right: tried, with one order in February without a total. To satisfy, add "That was tried by hand.", or a case.

The new sentences were followed to the letter. `UNION { ?store a ex:Store }` as a third part gives the missing stores 0 three times, and leaves the other lines as they were. With `xsd:decimal`, 10.75 and 20.5 give 9.75, and 19.99 and 30 give 10.01. With `xsd:integer`, the first two give 10.5, and there is no message.

Not tried: the new run scripts, Linux, macOS, PostgreSQL and SQL Server.

## First review

Verdict: send back, for findings 1 and 2; the rest is minor. The Solution is right for the data shown.

By a separate agent, which did not write the recipe, 2026-12-29, on the files in the working tree after commit e2c92f3, not committed yet, against `scowl` 0.4.0-preview.1 on Windows, with SQLite 3.55.0: all cases pass, and lint has no findings. `run.sh`, and `run.ps1` in Windows PowerShell 5.1 and in PowerShell 7, gave the expected answers in new folders, and again in the same folders. No paragraph has more than 60 words. The cited links open.

1. Fixed. Major, items 5, 6: with amounts that have fractions, the difference is wrong, and no message says so. `xsd:integer` in `tables.ttl` cuts off the fraction in `0 - ?january`, and the two sums keep it. Tried, with 10.75 in January and 20.5 in February added for Valley Bikes: `Valley Bikes,10.75,20.5,10.5`, with exit code 0. The difference is 9.75. Amounts of money mostly have fractions, so a reader meets this at once. With `xsd:decimal` the answer is 9.75, and the output of the Solution is the same as now. To satisfy, write `rr:datatype xsd:decimal` in the Solution's `tables.ttl`, and add to the paragraph on `rr:datatype`: "Use `xsd:decimal`, for whole numbers too. With `xsd:integer`, the fractions are cut off in `?change` and not in the two sums, and no message says so." Add a case for each of the two, with those amounts.
2. Fixed. Moderate, items 1, 8: "To see those too, see add-up-by-meaning" does not lead to the answer. That recipe puts the orders in `OPTIONAL`, and the next paragraph here warns against two of those. The Problem says "for each store", so this is a change that many will want. A third part does it. To satisfy: "A store with orders in neither is missing. To see those too, add a third part, `UNION { ?store a ex:Store }`, and they get 0 three times." Tried, in `two-months.rq`: Valley Bikes gets `0,0,0`, and the other lines stay the same. Add it as a case.
3. Fixed. Minor, items 4, 5: "It does not stop the question" says too little about an order without a total. A store whose only order in the two months has no total is missing, although it ordered. Tried, with one order in February without a total. Town Wheels hides this, because it has a second order. To satisfy, add: "A store that has only such orders is missing." With the third part of finding 2, it is in the list with 0. Add a case, or say that it was tried by hand.

Checked and right:

- The last days of both months are counted, also with a time: `2026-01-31 18:00:00` and `2026-02-28 23:59:59`.
- Two stores called Hill Bikes keep a line each.
- With two `OPTIONAL` parts, Hill Bikes has 200 for January, and there is no message.
- `SUM(?february) - SUM(?january)` is refused, with those names and with `GROUP BY` too.
- `FILTER NOT EXISTS` gives the store that stopped, and works by store and not by name.
- Without `rr:datatype`, the question is refused, and the message says what to add. So "the minus needs that" is right.
- `HAVING (?difference < 0)` and `ORDER BY DESC(?difference)` work.
- The other linked recipes have what is said of them.

Things to know, and no findings: with `rr:datatype xsd:date` on `PlacedOn`, the question finds nothing, with exit code 0. The recipe says that the days are texts. A date such as `2026-2-3` is in neither month, and the linked recipe on dates explains that.

Not tried: Linux, macOS, PostgreSQL and SQL Server.

2026-12-30, review of the move to 0.4.0-preview.2 (separate reviewer): the twelve-months paragraph still sent the reader to a view; it now points to grouping by month with `SUBSTR` (add-up-by-month).
