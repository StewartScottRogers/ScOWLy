<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: ask-several-tables-as-one

## Second review

Verdict: accept

By the same separate agent, which did not write the recipe, 2026-12-28, against ScOWL ae5851e on Windows, with SQLite: 10 of 10 cases pass, and lint has no findings. The changed outputs were worked out from the fixtures again, and are right. `run.sh` and `run.ps1` gave the printed answer. No paragraph has more than 60 words. All questions gave the same answers on a throwaway PostgreSQL database with the same rows; `describe` reads no database.

No findings. That a customer without a name is left out has no case. It was tried by hand in the first review, and is true.

Not tried in this review: Linux, macOS and SQL Server.

Outcome of the first review: findings 1 to 3 are fixed, the first with the case `one-template`.

## First review

Accepted, with minor findings.

By a separate agent, which did not write the recipe, 2026-12-28, against ScOWL ae5851e on Windows, with SQLite: 9 of 9 cases pass, and lint has no findings. Each expected output was also worked out from `shop.sql`, and is right. `run.sh` and `run.ps1` gave the printed answer. The questions of all cases but `describe`, which reads no database, were also run on a throwaway PostgreSQL database with the same rows, and gave the same answers. A third table was added with a class, a link and the two lines: `customers.rq` found its row without a change.

Three minor findings are open:

1. Minor, item 5: the page does not say what goes wrong when two tables share a template. With `customer/{StoreID}` and `customer/{PersonID}` in the same form, store 1 and person 1 get one identifier, and `COUNT(?customer)` gives 2, not 4, with no message. To satisfy, add to the paragraph on identifiers, with a case or as tried by hand: "With one template for both, they would be one customer, and the count would be 2."
2. Minor, item 5: a customer without a name is in the count and not in the list. With such a person added, the count without the name is one more than the count with it. To satisfy, add to the paragraph on `phone`: "A customer without a name is left out of the solution for the same reason."
3. Minor, item 5: "`UNION`, which needs no ontology of its own" can be read as needing no ontology files. It works without `meaning.ttl`, and still needs `tables.ttl`. To satisfy: "for `UNION`, which does the same without `meaning.ttl`."

Not tried: Linux, macOS and SQL Server.
