<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: find-the-newest-of-each

## Third review

Verdict: accept

By the same separate agent, which did not write the recipe, 2026-12-28, on the changes made after commit d746929, against ScOWL ae5851e (scowl 0.2.0) on Windows, with SQLite: every case passes, and lint has no findings. The outputs of `largest-optional` and `max-total` were worked out from `shop.sql`, and are right. The solution did not change.

Both findings of the second review are fixed. `largest-optional` has the comparison of equal totals too, so it shows what a reader gets who changes `newest.rq` as the Discussion says. There are no new findings.

Not tried in this review: Linux, macOS, PostgreSQL and SQL Server.

## Second review

Sent back.

By the same separate agent, which did not write the recipe, 2026-12-28, at commit d746929, against ScOWL ae5851e (scowl 0.2.0) on Windows, with SQLite: every case passes, and lint has no findings. The outputs that changed with Valley Cycles were worked out again from `shop.sql`, and are what the questions give. `run.sh` and `run.ps1` gave the printed answer in a temporary folder. No paragraph has more than 60 words.

The three findings of the first review are fixed. Two are new, and both come from the total that may be missing.

1. Medium, items 1 and 5: "With the totals, it is the largest order of each store" is no longer true of the solution's question. With the totals compared in `newest.rq`, and the part after `||` changed too, Valley Cycles has two lines: `2026-01-05,10` and `2026-01-20,` with an empty total. An order without a total is compared with nothing, so nothing rules it out. The case `largest` does not show it, because it asks for the total outside `OPTIONAL`. With the total there, `newest.rq` gives one line for each store (tried). To satisfy, write after "With the totals, it is the largest order of each store.": "Take the total out of `OPTIONAL` for that, or an order without a total is listed too." Then make a paragraph of its own from "With `<`, it is the oldest day." on. Add a case `largest-optional`, claim "With the total in OPTIONAL, an order without a total is listed as well.": `SELECT ?name ?total WHERE { ?store <http://example.com/shop/name> ?name . ?order <http://example.com/shop/placedBy> ?store ; <http://example.com/shop/number> ?number OPTIONAL { ?order <http://example.com/shop/total> ?total } FILTER NOT EXISTS { ?other <http://example.com/shop/placedBy> ?store ; <http://example.com/shop/total> ?more FILTER(?more > ?total) } } ORDER BY ?name ?number`. It prints `name,total`, `Hill Bikes,250`, `Lake Cycles,120`, `Valley Cycles,10`, `Valley Cycles,`.
2. Minor, item 12: the case `max-total` prints `Valley Cycles,2026-01-05,10` under the name `newest`, but the newest order of that store is of 2026-01-20. The total outside `OPTIONAL` leaves that order out, and the claim does not say so. To satisfy, put `OPTIONAL { ?order <http://example.com/shop/total> ?total }` at the end of the question, in place of `; <http://example.com/shop/total> ?total`. The line is then `Valley Cycles,2026-01-20,10` (tried), and the other two stay the same.

Also tried: with `<` in both places, as "the same change" says, the oldest order of each store is found: 250, 80 and 10.

Not tried in this review: Linux, macOS, PostgreSQL and SQL Server.

## First review

Sent back.

By a separate agent, which did not write the recipe, 2026-12-28, against ScOWL ae5851e (scowl 0.2.0) on Windows, with SQLite: every case passes, and lint has no findings. Each expected output was also worked out from `shop.sql`, and is right. `run.sh` and `run.ps1` gave the printed answer in a temporary folder. The bibliography links answer. No paragraph has more than 60 words.

1. Medium, items 1 and 5: if the newest order of a store has no total, the whole store is missing from the answer, with no message. Tried with a store that has order 22 (2026-01-01, total 10) and order 23 (2026-02-01, no total): order 23 rules out order 22, and is itself left out. To satisfy, in `newest.rq` take `; ex:total ?total` out of the first statement, and add `OPTIONAL { ?order ex:total ?total }` before `FILTER NOT EXISTS`. That form was tried: the printed answer stays the same, and the store is listed with an empty total. Add such a store and its two orders to `shop.sql` so that the solution shows it, work out the other cases again, and add: "The total is in `OPTIONAL`. Without that, a store whose newest order has no total would not be in the answer at all."
2. Minor, item 4: "`ORDER BY DESC(?day) LIMIT 1` is enough" has no case. To satisfy, add one with `SELECT ?name ?day ?number WHERE { ?order ex:placedBy ?store ; ex:number ?number ; ex:placedOn ?day . ?store ex:name ?name } ORDER BY DESC(?day) LIMIT 1`, with full addresses. It prints `name,day,number` and `Hill Bikes,2026-02-02,11` with the rows as they are now.
3. Minor, item 5: with the totals compared, two orders with the same largest total are both in the answer, as in the case `ties`. To satisfy, end that paragraph with: "Keep the part after `||`, with the same change, or equal ones are all listed." This follows from the case `ties`; it was not tried for the totals.

Not tried: Linux, macOS, PostgreSQL and SQL Server.
