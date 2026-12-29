<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: add-up-by-month

## Second review

Verdict: accept

By the same separate agent, which did not write the recipe, 2026-12-29, on the changed files in the working tree after commit 6c69af7, not committed yet, against `scowl` 0.4.0-preview.1 on Windows, with SQLite 3.55.0: all cases pass, the new ones included, and lint has no findings. `run.sh`, and `run.ps1` in Windows PowerShell 5.1 and then in PowerShell 7, gave the expected answers in new folders, and again in the same folders. No paragraph has more than 60 words.

Outcome of the first review: all four findings are fixed, and nothing new was found.

- The new cases show the order without a store in the months and in no store, the empty day on a line with an empty month, and the refusal of `MONTH`.
- `?day`, with `?total` in `OPTIONAL`, was tried in the first review: the order without a total is there.

Not tried: Linux, macOS, PostgreSQL and SQL Server.

## First review

Verdict: send back, for finding 1; the rest is minor. The question of the Solution is right.

By a separate agent, which did not write the recipe, 2026-12-29, on the files in the working tree after commit 6c69af7, not committed yet, against `scowl` 0.4.0-preview.1 on Windows, with SQLite 3.55.0: all cases pass, and lint has no findings. `run.sh`, and `run.ps1` in Windows PowerShell 5.1 and then in PowerShell 7, gave the expected answers in new folders, and again in the same folders. No paragraph has more than 60 words. The cited links open.

1. Fixed. Moderate, items 1, 5: "Add `ex:placedBy` and the name of the store, and you have the months of each store" loses orders. An order without a store, or with one that is not in the table, is in the month and in no store, and no message says so. Tried: with one more order of 500 in January and no store, `months.rq` gives 850 for January, and `by-store.rq` gives 100 and 250.

   To satisfy, add: "An order without a store is then in none of the lines, and no message says so. Compare the sums with those of `months.rq`." Add a case: insert `(17, NULL, '2026-01-05', 500)`, then ask `months.rq` (850 for January) and `by-store.rq` (100 and 250). Put it after the present cases, or change the expected answer of `month-apart`.
2. Fixed. Minor, items 4, 5: "An order without a day has no month, and is in none of the lines" is true for a missing value only. An order whose day is an empty text gets a line with an empty month. Tried: `,1,7`. `FILTER NOT EXISTS` does not find that order.

   To satisfy, add after it: "If the day is an empty text, the order is on a line with an empty month." Add a case with `''` as the day.
3. Fixed. Minor, items 1, 5: "ask for `?day` and `?total` and add up in a program" loses the order without a total, which the Solution takes care to count. Tried: with `?total` in `OPTIONAL`, order 13 is there; without it, not.

   To satisfy: "If you may not make one, ask for `?day`, and for `?total` in `OPTIONAL`, and add up in a program."
4. Fixed. Minor, item 4: no case shows that `MONTH` is refused. It is: "ScOWL does not support MONTH yet", exit code 1. To satisfy, add a case with `BIND(MONTH(?day) AS ?month)`, or leave `MONTH` out of the sentence.

Checked and right:

- A time after the day, `2026-01-31 23:59:59`, counts for January.
- A credit note, a total under 0, is taken off its month. Fractions are added: 10.5, 0.1 and 0.2 give 10.8, with `xsd:integer` in the link too.
- With `substr(PlacedOn, 1, 4)` in the view, `months.rq` gives one line for each year. The column is still called `month`.
- `2026-4-5` gives `2026-4-`. `31/01/2026` gives `31/01/2`, also on a line of its own, as the paragraph on the way of writing leads one to expect.
- Without the view, the message is "no such table: OrderMonth", with exit code 1.
- `by-store.rq` groups by `?store` as well as `?name`, so two stores with one name stay apart.
- What is said of the linked recipes is true.

Things to know, and no findings: a total stored as the text `1,200` adds 1 on SQLite, without a message, as in every recipe with a sum. <<compare-two-periods>> sends the reader who wants twelve months to another recipe, and could now name this one.

Not tried: Linux, macOS, PostgreSQL and SQL Server.
