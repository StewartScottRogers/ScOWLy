<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: count-by-size

## Second review

Verdict: accept

Both findings below were fixed after the second review, and checked on the changed files in the working tree, 2026-12-29: both sentences are true, all cases pass, and lint has no findings. The first finding was this reviewer's own mistake.

By the same separate agent, which did not write the recipe, 2026-12-29, on commit e2c92f3, against `scowl` 0.4.0-preview.1 on Windows, with SQLite: all cases pass, the new ones included, and lint has no findings. `run.sh` gave the expected answers in a new folder. `run.ps1` was not run again. No paragraph has more than 60 words.

Outcome of the first review: findings 1 and 2 are fixed. The repair that finding 3 asked for was wrong.

1. Fixed. Moderate, item 5, in <<use-a-database-view-where-an-ontology-file-stops>>: "A word for a group can be there as well, with one part for each group" is not true for what that recipe does. There, the word belongs to a store, and comes from the sum of its orders. A part of a question cannot test a sum: `FILTER(SUM(?total) > 200)` is refused with exit code 1. With one part for each size, as here, each order gets a word, and one store is given twice: large with 250 and small with 80. The first review asked for this sentence without trying it on that recipe's own example. To satisfy: "A word for each order can be there as well; see <<count-by-size>>. A word that depends on a sum, as here, needs the view."
2. Fixed. Minor, item 1: the new paragraph on text stands between the order without a total and "If you want such orders in the answer". "Such orders" now reads as the orders with a total as text. To satisfy, move the paragraph on text below that one, or write "If you want the orders without a total in the answer".

Checked and right: the question that counts all orders gives 7, in a file with the `PREFIX` line.

Not tried: Linux, macOS, PostgreSQL and SQL Server.

## First review

Verdict: send back, with three findings, all minor. The question of the Solution is right, and nothing in the Discussion was found to be false.

By a separate agent, which did not write the recipe, 2026-12-29, at commit ad401a6, against `scowl` 0.4.0-preview.1 on Windows, with SQLite 3.55.0: all cases pass, and lint has no findings. `run.sh`, and `run.ps1` in Windows PowerShell 5.1 and in PowerShell 7, gave the expected answers in new folders, and again in the same folders. No paragraph has more than 60 words. The cited links open.

1. Fixed. Minor, item 13: totals in a text column are put in the wrong size, without a message, and `rr:datatype xsd:integer` does not repair it. Tried, with `Total TEXT` and the totals 20, 45, 100, 250 and 1000: all five are in "2 from 100". An empty text is counted under 100. To satisfy, add: "The totals must be numbers in the database. As text, 20 and 1000 both end up in the second size, and no message says so." Add a case, or say that it was tried by hand.
2. Fixed. Minor, items 1, 8: "So check the count" does not say how. The question that does it, `count.rq`, is only in the checked claims, by its name, and a reader cannot see what is in it. To satisfy: "So check the count: `SELECT (COUNT(?order) AS ?orders) WHERE { ?order a ex:Order }` gives all the orders. Here the sizes add up to six, and there are seven." Tried, in a file with the `PREFIX` line: 7.
3. Repaired as asked, and the request was wrong; see the second review. Minor, item 5, and the repair is in the other recipe: the Discussion sends the reader to <<use-a-database-view-where-an-ontology-file-stops>>, which says "A word for a group needs the view, because `scowl` does not support `IF`." This recipe shows that it does not. To satisfy, change that sentence there: "A word for a group can be there too, with one part for each group; see <<count-by-size>>."

Checked and right, each change made to the letter in `sizes.rq`:

- With `<=` in the first part, the order of 100 is in both sizes: 3 and 3 orders.
- With the names small, middle and large, the lines come in the order of the alphabet.
- The part for the orders without a total gives a fourth line, "unknown", with 1 order.
- Without the calculations and `GROUP BY`, with `?order`, `?total` and `?size`, each order has its size.
- `IF` is refused with exit code 1, and the message names it.
- Fractions are safe: 99.50 is under 100 and 499.99 is under 500, and the sums are right, with `xsd:integer`, with `xsd:decimal` and without a datatype. A total of 0 and one below 0 are in the first size.
- The view in the recipe that is linked does name a group with `CASE`, and the three recipes in See Also have what is said of them.

Things to know, and no findings: the line "unknown" says 0 in `sold`, although nothing was added. With ten sizes or more, a name that begins with 10 comes before 2.

Not tried: Linux, macOS, PostgreSQL and SQL Server.

## Move to ScOWL 0.4.0-preview.8

Verdict: accept, with minor findings, fixed by the reviewer

By the ScOWLy Reviewer, which did not write the change, 2027-01-01, against ScOWL 0.4.0-preview.8 on Windows, with SQLite: all cases pass. Linux and macOS were not tried.

1. Minor, item 4, fixed: "`CAST` makes 0 of a text that has no number at its start" had no case. The case `cast-of-words` is added.
