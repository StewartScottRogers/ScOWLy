<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: add-up-by-meaning

## Second review

Verdict: accept

By the same separate agent, which did not write the recipe, 2026-12-27, against ScOWL f518cf9 on Windows, with SQLite: 23 of 23 cases pass, and lint has no findings. The two claims tried by hand were tried again: the text `1,200` adds 1, and with an order of 500 that has no store, all orders come to 1090 and the stores to 590. Cases with more than one line have a fixed order.

Not tried in this review: Linux, macOS, PostgreSQL, SQL Server, `run.sh` and `run.ps1`. The Solution did not change.

Two minor findings are open:

1. Minor, item 14: the last paragraph has 62 words, and the limit is 60. To satisfy: start a new paragraph at "The text `1,200`".
2. Minor, `facts/ask.md`: "`SUM` of text: 0 on SQLite" is true for names only. To satisfy: "`SUM` of text: on SQLite, the number at the start of each text, or 0 if there is none; an error on PostgreSQL and SQL Server."

Outcome of the first review: findings 1 to 8 are fixed, with the cases `filter-inside`, `filter-after`, `having-low`, `having-none`, `count-star`, `count-without-total` and `average-of-none`, and with 7 and 8 stated as tried by hand. Finding 9 is fixed. The probable fault in ScOWL behind finding 2 is not reported yet.

## First review

Sent back, with 17 of 17 cases passing.

By a separate agent, which did not write the recipe, 2026-12-27, against ScOWL f518cf9 on Windows, with SQLite: 17 of 17 cases pass, and lint has no findings. `run.sh`, twice in one folder, and `run.ps1` gave the printed answer. About thirty more questions were tried.

The questions of all 17 cases were also run on throwaway PostgreSQL and SQL Server databases with the same rows. Sums, counts and refusals were the same, the average had other digits, and adding up names was an error on both. The last paragraph is true.

The Solution's question is right: it keeps the store without orders and keeps the two stores called Hill Bikes apart. Every case with more than one line sorts by sums that differ or by the store, so its order is fixed. The plan row has no mistake.

Not tried: Linux and macOS.

1. Major, items 1, 5: `FILTER` in the Solution's question can lose stores. Put after the braces of `OPTIONAL`, `FILTER(?total > 100)` leaves out Town Wheels and the second Hill Bikes, with no message. Inside the braces, both stay, with 0. The case `filter` has no `OPTIONAL`, so it hides this. To satisfy: say where `FILTER` goes, with a case for each place.
2. Major, items 1, 5: `HAVING` leaves out a store whose printed sum is 0. The Solution's question with `HAVING (?sum < 100)` gives only the second Hill Bikes, and `HAVING (?sum = 0)` gives nothing, on all three databases. `HAVING (COUNT(?order) = 0)` does find Town Wheels. SPARQL makes the sum of nothing 0, so this looks like a fault in ScOWL, to be reported there. To satisfy: warn of it, with a case.
3. Major, items 1, 4, 5: counting in the Solution's question goes wrong in two ways that the page does not tell. `COUNT(*)` gives 1 for Town Wheels, which has no orders. `COUNT(?order)` gives 2 for Lake Cycles, which has three, because the order without a total does not match the `OPTIONAL` part. With `?total` in an `OPTIONAL` of its own, the count is 3. To satisfy: say both, with cases. One of them should show the count of 0, which has no case now.
4. Medium, item 5: "the sum is too high" is not always so. Orders without items are left out, so the page's own case gives 540 where all orders come to 590. To satisfy: say both effects.
5. Medium, items 1, 8: a reader with only this page is not told what to change for data of their own. To satisfy: say it in one paragraph, and say what SPARQL is.
6. Minor, item 5: the average for a store without orders is 0, which reads like a real average. The text gives only the count, the sum and the lowest amount. To satisfy: add it, with a case.
7. Minor, item 5: "SQLite gives 0" is true for names only. For text that starts with a number, SQLite adds that number: `120` and `1,200` as text came to 121. To satisfy: say so, with a case or as tried by hand.
8. Minor, item 5: an order that has no store is in the sum of everything and in no store's sum. To satisfy: one sentence, with a case or as tried by hand.
9. Minor, `facts/ask.md`: "`DISTINCT` does not repair it" is true for `SUM` only: `COUNT(DISTINCT ?order)` gave the right 2, where `COUNT(?order)` gave 3. "`AVG` of nothing is 0 too, over a whole question" is also true for each group. To satisfy: correct both, and add findings 1 to 3.

After the verdict, the writer made the two changes that the open findings ask for. Nothing else changed.
