<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: find-what-is-missing

## Second review

Verdict: accept

By the same separate agent, which did not write the recipe, 2026-12-28, against ScOWL ae5851e on Windows, with SQLite: 13 of 13 cases pass, and lint has no findings. The changed outputs were worked out from the fixtures again, and are right. `run.sh` and `run.ps1` gave the printed answer. No paragraph has more than 60 words. All questions gave the same answers on a throwaway PostgreSQL database with the same rows.

One minor finding is open:

1. Minor, items 4 and 12: the case `store-without-a-name` does not show what its claim says. Every store has a name, so nothing shows that one without a name "would be in the answer too". It is true: it was tried by hand in the first review. To satisfy, claim: "With the name in OPTIONAL, the question gives each store without orders, with its identifier and its name." And end the new paragraph of the Discussion with: "That was tried by hand, with a store that has no name."

Not tried in this review: Linux, macOS and SQL Server.

Outcome of the first review: finding 1 is fixed in the text, and its case is the open finding above. Finding 2 is fixed.

## First review

Sent back.

By a separate agent, which did not write the recipe, 2026-12-28, against ScOWL ae5851e on Windows, with SQLite: 12 of 12 cases pass, and lint has no findings. Each expected output was also worked out from `shop.sql`, and is right. `run.sh` and `run.ps1` gave the printed answer. The questions of all cases were also run on a throwaway PostgreSQL database with the same rows, and gave the same answers.

1. Medium, items 1 and 5: the Solution loses a store that has no name. With a store 5 whose name is a missing value and that has no orders, `no-orders.rq` still gives only Town Wheels, with no message. "It asks for every store and its name" hides this, on a page about missing values. To satisfy, add this paragraph after the one on your own data, with a case or as tried by hand: "The question asks for the name too, so a store without a name is not in the answer. If yours can lack one, ask for `?store` as well, and put the name in `OPTIONAL`." That form was tried, and finds both stores.
2. Minor, item 5: for the same reason, "shows every store" is too much. To satisfy: "A list with `OPTIONAL` around the phone keeps the stores without one, but does not show which kind is which: a missing number and an empty one look the same."

Not tried: Linux, macOS and SQL Server.

After the verdict, the writer made the changes that the open findings ask for. Nothing else changed.
