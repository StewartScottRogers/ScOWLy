<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: find-the-newest-of-each

Verdict: send back

By a separate agent, which did not write the recipe, 2026-12-28, against ScOWL ae5851e (scowl 0.2.0) on Windows, with SQLite: every case passes, and lint has no findings. Each expected output was also worked out from `shop.sql`, and is right. `run.sh` and `run.ps1` gave the printed answer in a temporary folder. The bibliography links answer. No paragraph has more than 60 words.

1. Medium, items 1 and 5: if the newest order of a store has no total, the whole store is missing from the answer, with no message. Tried with a store that has order 22 (2026-01-01, total 10) and order 23 (2026-02-01, no total): order 23 rules out order 22, and is itself left out. To satisfy, in `newest.rq` take `; ex:total ?total` out of the first statement, and add `OPTIONAL { ?order ex:total ?total }` before `FILTER NOT EXISTS`. That form was tried: the printed answer stays the same, and the store is listed with an empty total. Add such a store and its two orders to `shop.sql` so that the solution shows it, work out the other cases again, and add: "The total is in `OPTIONAL`. Without that, a store whose newest order has no total would not be in the answer at all."
2. Minor, item 4: "`ORDER BY DESC(?day) LIMIT 1` is enough" has no case. To satisfy, add one with `SELECT ?name ?day ?number WHERE { ?order ex:placedBy ?store ; ex:number ?number ; ex:placedOn ?day . ?store ex:name ?name } ORDER BY DESC(?day) LIMIT 1`, with full addresses. It prints `name,day,number` and `Hill Bikes,2026-02-02,11` with the rows as they are now.
3. Minor, item 5: with the totals compared, two orders with the same largest total are both in the answer, as in the case `ties`. To satisfy, end that paragraph with: "Keep the part after `||`, with the same change, or equal ones are all listed." This follows from the case `ties`; it was not tried for the totals.

Not tried: Linux, macOS, PostgreSQL and SQL Server.
