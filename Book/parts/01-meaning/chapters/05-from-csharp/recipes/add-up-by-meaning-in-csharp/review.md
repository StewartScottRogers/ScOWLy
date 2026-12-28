<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: add-up-by-meaning-in-csharp

## Third review

Verdict: accept

By the same separate agent, which did not write the recipe, 2026-12-28, at commit 9056a84, on Windows, with SQLite: all cases pass, and lint has no findings. Only the changes since the second review were looked at. Finding 6 is fixed. The new sentences made their paragraph 62 words long in that commit. The working copy has it split in two, which is right and is what this verdict is for. Nothing else is open.

Not tried: Linux, macOS, PostgreSQL, SQL Server.

## Second review

Verdict: accept, with one minor finding open

By the same separate agent, which did not write the recipe, 2026-12-28, at commit 9f1a959, against `ScOWLy.ScOWL.Api` 0.4.0-preview.1 on Windows, with SQLite: all cases pass, and lint has no findings. `run.sh` and `run.ps1`, with the program beside them, gave the printed answer in new folders. No paragraph has more than 60 words.

The program is largely new, and was read as new code: no fault was found in it, apart from finding 6. The new outputs were worked out from the fixtures, and are right: 330, 200, 60, 0 and 70 come to 660, and the five shares to 100.

Outcome of the first review: all five findings are fixed. The orders of 100, 300, 200 and 400 now give "A: 100, 10.0 percent", "Other orders: 900, 90.0 percent" and "Everything: 1000". With `de-DE` all numbers have a point. Returns, a sum of 1E+30, a missing database file and a database without orders behave as the Discussion says.

6. Fixed. Minor, item 5: with fractions, the line for other orders can show an amount although there are no such orders. Seven orders in a `REAL` column, all of known stores, gave "Other orders: 0.000000000000002", because the database adds in another order for each question. "Round the sums for printing too" cures it, and does not say why it matters here. To satisfy, after that sentence: "If not, the line for other orders can show a very small amount when there are none. That was tried by hand." With `:0.00` after the three amounts, the line was `0.00`.

Not tried: Linux, macOS, PostgreSQL, SQL Server.

## First review

Verdict: send back, for finding 1; the rest is minor.

By a separate agent, which did not write the recipe, 2026-12-28, at commit 6db6d71, against `ScOWLy.ScOWL.Api` 0.4.0-preview.1 on Windows, with SQLite: all cases pass, and lint has no findings. `run.sh` and `run.ps1`, with the program beside them, gave the printed answer in new folders. The expected outputs were worked out from the fixtures, and are right. No paragraph has more than 60 words. The cited links open.

1. Fixed. Major, items 1, 5: "Everything" is not everything, and no message says so. An order without a store, one of a store that is not in the table, and the orders of a store without a name are in no line. They are not in `everything` either, so every share is too high. Tried with orders of 100, 300 (a store without a name), 200 (no store) and 400 (an unknown store): the program printed "A: 100, 100.0 percent" and "Everything: 100", and all orders come to 1000. The Problem asks what part each is "of everything". To satisfy, one of these, with a case that has such an order:
   - Ask for the sum of all orders in a second question, `SELECT (SUM(?total) AS ?sum) WHERE { ?order ex:total ?total }`, which gives 1000 there. Divide by it, and print what is left over in a line of its own.
   - Keep the program, print "These stores" in place of "Everything", say "of all of them together" in the Problem, and add: "An order without a known store, or of a store without a name, is in no line and not in the total. `SELECT (SUM(?total) AS ?sum) WHERE { ?order ex:total ?total }` gives the sum of all orders. If the two differ, see <<find-what-is-missing-in-csharp>>."
2. Fixed. Minor, items 4, 5: the comment "With no orders at all, everything is 0" names one way of several. With 60 for one store and -60, a return, for another, everything is 0 and both shares are printed as 0.0. With 100 and -50 the shares are 200.0 and -100.0. To satisfy, the comment: "If everything comes to 0, as it does with no orders at all, dividing by it would throw an exception." And in the Discussion: "If returns are kept as negative totals, a share can be under 0 or over 100, and means little. That was tried by hand."
3. Fixed. Minor, item 5: the amounts are printed in the computer's own culture, and the percentages in the invariant one. With `de-DE` a line reads "B: 330,5, 99.9 percent". The Discussion speaks of the percentages only. To satisfy, print `store.Sum` and `everything` with `CultureInfo.InvariantCulture` too, and write: "The program writes the numbers with a point on every computer."
4. Fixed. Minor, item 5: a sum of 1E+30 ends in an `OverflowException`, and an infinite one, `INF`, in a `FormatException`. That is better than a wrong number, and the Discussion does not say it. To satisfy, after "written as `5E-05` too.": "A sum too large for a `decimal` ends the program with an exception. That was tried by hand."
5. Fixed. Minor, item 5: amounts in a `REAL` column show the small error of such numbers: 0.1, 0.2 and 0.00005 came to 0.30005000000000004. To satisfy, add to the paragraph about rounding: "If your column has fractions, round the sums for printing too."

Checked and right: 330, 200, 60 and 0, together 590, and the four shares; with one `OPTIONAL` for both, the count of Lake Cycles is 2; a sum too large for SQLite's whole numbers gives "integer overflow" and exit code 1; a missing database file gives exit code 1.

Not tried: Linux, macOS, PostgreSQL, SQL Server.
