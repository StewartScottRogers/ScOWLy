<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: count-by-size

Verdict: send back, with three findings, all minor. The question of the Solution is right, and nothing in the Discussion was found to be false.

By a separate agent, which did not write the recipe, 2026-12-29, at commit ad401a6, against `scowl` 0.4.0-preview.1 on Windows, with SQLite 3.55.0: all cases pass, and lint has no findings. `run.sh`, and `run.ps1` in Windows PowerShell 5.1 and in PowerShell 7, gave the expected answers in new folders, and again in the same folders. No paragraph has more than 60 words. The cited links open.

1. Minor, item 13: totals in a text column are put in the wrong size, without a message, and `rr:datatype xsd:integer` does not repair it. Tried, with `Total TEXT` and the totals 20, 45, 100, 250 and 1000: all five are in "2 from 100". An empty text is counted under 100. To satisfy, add: "The totals must be numbers in the database. As text, 20 and 1000 both end up in the second size, and no message says so." Add a case, or say that it was tried by hand.
2. Minor, items 1, 8: "So check the count" does not say how. The question that does it, `count.rq`, is only in the checked claims, by its name, and a reader cannot see what is in it. To satisfy: "So check the count: `SELECT (COUNT(?order) AS ?orders) WHERE { ?order a ex:Order }` gives all the orders. Here the sizes add up to six, and there are seven." Tried, in a file with the `PREFIX` line: 7.
3. Minor, item 5, and the repair is in the other recipe: the Discussion sends the reader to <<use-a-database-view-where-an-ontology-file-stops>>, which says "A word for a group needs the view, because `scowl` does not support `IF`." This recipe shows that it does not. To satisfy, change that sentence there: "A word for a group can be there too, with one part for each group; see <<count-by-size>>."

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
