<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: ask-about-dates

## Second review

Verdict: accept

By the same separate agent, which did not write the recipe, 2026-12-28, against ScOWL ae5851e on Windows, with SQLite: 10 of 10 cases pass, and lint has no findings. The changed outputs were worked out from the fixtures again, and are right. `run.sh` and `run.ps1` gave the printed answer. No paragraph has more than 60 words. On a throwaway PostgreSQL database with the dates as text, all questions but `one-digit` gave the same answers. That one found nothing, because PostgreSQL sorted the text by other rules. The page says that it was run on SQLite only, so this is not a finding.

One minor finding is open:

1. Minor, item 8: the remark on numbers stands far from the paragraph on text, after the one on `--query`, so "this question" points to nothing near it. To satisfy, move it to follow the paragraph that starts "SQLite has no type for dates", as: "If your column holds numbers, such as the seconds since 1970, the solution finds nothing. That was tried by hand."

Not tried in this review: Linux, macOS and SQL Server.

Outcome of the first review: findings 1 and 2 are fixed, with an order of October in the data and in the case `one-digit`. Finding 3 is fixed, but for its place, which is the open finding above.

## First review

Sent back.

By a separate agent, which did not write the recipe, 2026-12-28, against ScOWL ae5851e on Windows, with SQLite: 10 of 10 cases pass, and lint has no findings. Each expected output was also worked out from `shop.sql`, and is right. `run.sh` and `run.ps1` gave the printed answer. The questions of all cases were also run on a throwaway PostgreSQL database. With the dates as text, all gave the same answers. With a timestamp column, the Solution finds the same two orders, printed with a T between date and time, and the two badly written dates give other answers than on SQLite. The last paragraph is true.

1. Major, items 4 and 5: "`2026-1-1` finds nothing" is true for these rows only. As text, `2026-10` and `2026-12` come after `2026-1-1` and before `2026-2-1`. With orders of 5 October and 24 December added, the question of the case `one-digit` finds those two and no order of January. A reader with a whole year of orders gets wrong answers, not an empty list. To satisfy: "Write yours the same way. From `2026-1-1` to `2026-2-1` finds no order of January, and would find those of October to December. In both cases below, the exit code is 0." Add an October order to `shop.sql`, or a case, and correct the claim of `one-digit`.
2. Medium, item 5: "`01-02-2026` finds every order" is true only after `>=` with no end. From `01-01-2026` to `01-02-2026` finds nothing. The order without a date is not found either. To satisfy: "With the day first it is wrong too: `?when >= '01-02-2026'` finds every order that has a date, one of 2025 too."
3. Minor, item 5: SQLite databases often keep a date as a number of seconds. With such a column, the Solution finds nothing, with exit code 0. To satisfy, add after "The dates here are text": "If your column holds numbers, such as seconds since 1970, this question finds nothing."

Not tried: Linux, macOS and SQL Server.

After the verdict, the writer made the changes that the open findings ask for. Nothing else changed.

2026-12-30, review of the move to 0.4.0-preview.2 (separate reviewer): added a warning that a typed `xsd:dateTime` literal compares wrongly on the SQLite text column; added cases for it, for `DAY`, and for the `DATETIME` column sentence.

2026-12-30, review of the move to 0.4.0-preview.3 (separate reviewer): the case `typed-moment` gave the same answer for a comparison of texts as for one of moments; changed its bounds so that only moments give it.
