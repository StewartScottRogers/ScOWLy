<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: keep-a-running-total

## Second review

Verdict: accept

By the same separate agent, which did not write the recipe, 2026-12-28, at commit 19292aa, against `scowl` 0.4.0-preview.1 on Windows, with SQLite: all cases pass, the new ones included, and lint has no findings. `run.sh`, and `run.ps1` in Windows PowerShell 5.1 and in PowerShell 7, gave the expected answers in new folders, and again in the same folders. No paragraph has more than 60 words.

Outcome of the first review: all five findings are fixed, and nothing new was found.

- The new cases are right: the condition on both days (40, 290, 370) and on one (160, 410, 490), a sum for each store, and an order without a total, left out and kept.
- The new sentences on stores were followed to the letter, from the question of the Solution. Each store has its own sum.
- "The sum up to the end of that day" agrees with the 490 of the case.

Not tried: Linux, macOS, PostgreSQL and SQL Server.

## First review

Verdict: send back, for findings 1 and 2; the rest is minor.

By a separate agent, which did not write the recipe, 2026-12-28, at commit b4ddcc9, against `scowl` 0.4.0-preview.1 on Windows, with SQLite 3.53.2: all cases pass, and lint has no findings. `run.sh`, and `run.ps1` in Windows PowerShell 5.1 and in PowerShell 7, gave the expected answers in new folders, and again in the same folders. No paragraph has more than 60 words. The cited links open. The title fits the key.

1. Fixed. Moderate, items 1, 4, 5: "so ask for a month or one store at a time. The sum then starts at the first order that you ask for" has no case, and is false for the change that a reader is likely to make first. The condition must be on `?earlier` as well as on `?order`. Tried, each with exit code 0 and no message:
   - With `FILTER(?day >= "2026-03-04")` added, order 13 has 160, and not 40. The sum still starts at order 10.
   - With a link from orders to stores, and `?order ex:placedBy` store 1 only, order 13 of that store has 160, and not 40. The orders of other stores are in the sum.

   To satisfy, say it, in a paragraph of its own: "Put the condition on both: `?day >= "2026-03-04" && ?earlierDay >= "2026-03-04"`. The sum then starts at the first order that you ask for. With only `?day`, it starts at the first order of all. For a sum within each store, give both orders the same `?store`." Add a case for the days and one for the stores. Tried: the days give 40, 290 and 370. `?order ex:placedBy ?store` and `?earlier ex:placedBy ?store`, with `?store` in `SELECT` and `GROUP BY`, give each store its own sum.
2. Fixed. Moderate, item 5: "Without it, both get the sum of the whole day" is false. The orders 11 and 12 of 2026-03-05 are 330 together, and both get 490, as the case shows. That is the sum of everything up to the end of that day. To satisfy: "Without it, both get the sum up to the end of that day."
3. Fixed. Minor, items 1, 5: the Problem wants the sum "beside each order", but an order without a total is not in the answers, and there is no message. Tried: order 14 with an empty `Total`. To satisfy, add: "An order without a total is left out. To keep it, ask for its total in `OPTIONAL { ?order ex:total ?total }`." Tried: order 14 is then there, with an empty total and 120 so far. Add a case, or say that it was tried by hand. An order without a day is left out too.
4. Fixed. Minor, item 10: "one of a day before" can be read as "of the day before". To satisfy: "one of an earlier day".
5. Fixed. Minor, item 12: `exit-codes: [0, 1]`, but no case ends with 1. The list goes to agents. In all recipes but the three new ones on questions, it is the same as the exit codes of the cases. To satisfy, write `[0]`, or add a case that ends with 1.

Checked and right:

- Days with a time work: orders of 08:00 and 09:00 come in that order, each with its own sum. An order of that day without a time comes before them.
- A total below zero is taken off.
- "A million pairs" for 1,000 orders is right. On a busy computer, 1,000 orders took 8 seconds, 3,000 took 9, and 10,000 took 67. The last sum for 1,000 orders is the same as `SUM(Total)` in SQLite.
- One month out of 10,000 orders, with the condition on both, took 18 seconds.
- `<` between two addresses finds nothing either, and `STR` of an address is refused, so the number is needed.
- `COUNT(*)` in place of `SUM(?earlierTotal)` in the question of the Solution gives 1, 2, 3 and 4.

One thing to know, and no finding: when the number of the order is a text in the database, `10` comes before `9` among the orders of one day. The sums follow that order, and are right for it.

Not tried: Linux, macOS, PostgreSQL and SQL Server.
