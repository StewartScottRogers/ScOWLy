<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: ask-for-one-thing-or-another

## Second review

Verdict: accept

By the same separate agent, which did not write the recipe, 2026-12-28, against ScOWL ae5851e on Windows, with SQLite: 11 of 11 cases pass, and lint has no findings. The changed outputs were worked out from the fixtures again, and are right. `run.sh` and `run.ps1` gave the printed answer. No paragraph has more than 60 words. All questions gave the same answers on a throwaway PostgreSQL database with the same rows.

No findings. The Solution now has the price in `OPTIONAL` too, and finds the ribbon, which is red and has no price. In the case `parentheses` the ribbon is rightly left out: without a price, it is not known to cost less than 100.

Not tried in this review: Linux, macOS and SQL Server.

Outcome of the first review: finding 1 is fixed, in the Solution itself, with the ribbon in the data and in the case `without-optional`.

## First review

Sent back.

By a separate agent, which did not write the recipe, 2026-12-28, against ScOWL ae5851e on Windows, with SQLite: 11 of 11 cases pass, and lint has no findings. Each expected output was also worked out from `shop.sql`, and is right. `run.sh` and `run.ps1` gave the printed answer. The questions of all cases were also run on a throwaway PostgreSQL database with the same rows, and gave the same answers.

1. Major, items 1 and 5: the Solution can lose a product that meets a condition. The price has no `OPTIONAL`, so a red product without a price is left out, with no message. The page warns of this for the colour only. A red product with no price was added, and `red-or-cheap.rq` did not find it. With `OPTIONAL` around the price as well, it was found. To satisfy, add this after the paragraph on `OPTIONAL`, with a case: "The price has no `OPTIONAL`, because every product here has one. If yours can lack a price, put that in an `OPTIONAL` of its own too, or a red product without a price is left out." Or put it in `OPTIONAL` in the Solution.

That `DISTINCT` makes two products with one name into one has no case. It was tried by hand, and is true.

Not tried: Linux, macOS and SQL Server.
