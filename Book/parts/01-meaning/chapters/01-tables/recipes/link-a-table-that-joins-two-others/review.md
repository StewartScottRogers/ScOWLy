<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: link-a-table-that-joins-two-others

## Second review

Verdict: accept

By the same separate agent, which did not write the recipe, 2026-12-28, against ScOWL 0.2.0 (ae5851e) on Windows, with SQLite: 9 of 9 cases pass, and lint has no findings. The changed text and the new expected outputs are right, and no paragraph is over 60 words.

No findings are open.

Not tried in this review: Linux, macOS, PostgreSQL, SQL Server.

Outcome of the first review: finding 1 is fixed, with the case `describe-property`.

## First review

Accepted, with findings.

By a separate agent, which did not write the recipe, 2026-12-28, against ScOWL 0.2.0 (ae5851e) on Windows, with SQLite: 8 of 8 cases pass, and lint has no findings. `run.sh`, twice in one folder, and `run.ps1` gave the printed answer. Each expected output was worked out from `shop.sql` and is right. No paragraph is over 60 words.

One minor finding is open:

1. Minor, item 1: the page says two ways that do not show the table in the middle, and not the one that does. To satisfy, at the end of the paragraph on `scowl describe`: "`scowl describe suppliedBy` does name the table." Add a case for it, which prints `In the database: ProductSupplier (SupplierID)`.

Tried by hand: the class `ex:Product` in the question as well, both suppliers of one product, a count for each product (Bicycle 1, Helmet 2, Lamp 0), a pair without a supplier and a pair whose supplier does not exist (neither adds a line to the Solution's answer), and a products' template that differs (no answers, exit code 0, as the page says for the suppliers').

Not tried: Linux, macOS, PostgreSQL, SQL Server.

## Move to ScOWL 0.4.0-preview.8

Verdict: accept

By the ScOWLy Reviewer, which did not write the change, 2027-01-01, against ScOWL 0.4.0-preview.8 on Windows, with SQLite: all cases pass. Linux and macOS were not tried.

The new paragraphs on `rdfs:domain` have the cases `describe`, `the-table`, `the-table-without-domain` and `counted-once`. No findings.
