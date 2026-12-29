<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: find-gaps-in-a-series-of-numbers

Verdict: send back, for finding 1. The question of the Solution is right for a column of whole numbers.

By a separate agent, which did not write the recipe, 2026-12-29, at commit ad401a6, against `scowl` 0.4.0-preview.1 on Windows, with SQLite: all cases pass, and lint has no findings. `run.sh`, and `run.ps1` in Windows PowerShell 5.1 and in PowerShell 7, gave the expected answers in new folders, and again in the same folders. No paragraph has more than 60 words. The cited links open.

1. Serious, items 1, 5, 13: numbers in a text column give a wrong answer, with exit code 0 and no message, although the link has `rr:datatype xsd:integer`. The Discussion says that the datatype tells ScOWL that the column is a number, so a reader will trust it. Invoice numbers are often stored as text. Tried with `Number TEXT`:
   - 998, 999, 1000 and 1003 give `1000,1003` and also `1003,998`, which is no gap.
   - `INV-1001`, `INV-1002` and `INV-1004` give `INV-1001,INV-1002`, which is no gap either, and `INV-1002,INV-1004`.
   - `0008`, `0009` and `0012` give a gap between `0008` and `0009`.
   - `scowl check` reports nothing wrong with the first of these.

   To satisfy, add: "The column must hold numbers in the database too. If it holds texts, such as `INV-1001`, the answer is wrong, and no message says so. Make a view with the number alone, and link to that." Tried: a view with `CAST(Number AS INTEGER)`, or `CAST(substr(Number, 5) AS INTEGER)` for `INV-`, named in `rr:tableName`, gives the right answer for the first two. Add a case for the wrong answer and one for the view.
2. Moderate, item 1: if another table has `ex:number` too, such as orders, its numbers count as used invoices, with exit code 0 and no message. Tried with invoices 1001 and 1003, and orders 1002 and 1009: the answer is `1003,1009`, and the real gap is not shown. To satisfy, write `a ex:Invoice ;` before `ex:number` for `?invoice`, `?other` and `?follower` in `gaps.rq`; the ontology has the class already. Tried: the answer is then `1001,1003`. Or say so in the Discussion, with a case.
3. Minor, items 4, 5: the shorter question does change when a number is used twice. With 1004 twice, it gives 1005 twice. "A number that is used twice is not reported" and the case `twice-not-shown` are about `gaps.rq` only. To satisfy, use `SELECT DISTINCT (?number + 1 AS ?missing)` with `ORDER BY ?missing` in the case and name `DISTINCT` in the Discussion. Tried: each number comes once. With `DISTINCT`, `ORDER BY ?number` is refused, so both changes are needed.

Checked and right:

- 1003, 1005 and 1006 are missing, and the two lines say so. The last invoice is not in the answer, and the shorter question gives 1009.
- An invoice without a number does not change the answer. A list without gaps gives the names only, with exit code 0.
- With the series on all three invoices the answer is that of the series. With `?s` in place of `"shop"`, in `SELECT` and in `GROUP BY`, each series is answered at once. An invoice without a series is then left out.
- With the series on the first invoice only, the gap after 1002 ends at 1004 and not at 1007.
- It is fast enough: 5,000 invoices with 50 gaps took 0.8 seconds, and 3,000 with a gap after each took 2.0.
- The recipes that are linked have what is said of them.

Not tried: Linux, macOS, PostgreSQL and SQL Server.
