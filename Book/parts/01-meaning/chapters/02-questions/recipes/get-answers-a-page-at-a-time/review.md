<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: get-answers-a-page-at-a-time

## Second review

Verdict: accept

By the same separate agent, which did not write the recipe, 2026-12-28, against ScOWL 0.2.0 (ae5851e) on Windows, with SQLite: 10 of 10 cases pass, and lint has no findings. The changed text and the new expected outputs are right, and no paragraph is over 60 words.

No findings are open. `run.sh`, twice in one folder, gave the printed answer.

Not tried in this review: Linux, macOS, PostgreSQL, SQL Server.

Outcome of the first review: finding 1 is fixed, with the pages' braces in `how-many`, a ninth product without a price, and the case `count-too-many`, which gives 9 where the pages hold 8. Findings 2 and 3 are fixed in the text.

## First review

Sent back.

By a separate agent, which did not write the recipe, 2026-12-28, against ScOWL 0.2.0 (ae5851e) on Windows, with SQLite: 9 of 9 cases pass, and lint has no findings. `run.sh`, twice in one folder, and `run.ps1` gave the printed answer. Each expected output was worked out from `shop.sql` and is right. No paragraph is over 60 words.

1. Medium, items 1, 5: `COUNT(?product)` gives the wrong number of pages when the braces are not the same. The case `how-many` counts everything of class `ex:Product`, but the pages also need a name and a price. With one more product that has no price, that count was 10 and the pages held 9 answers. To satisfy, in the Discussion: "To know the number of pages first, ask for `COUNT(?product)` with the same braces as the pages. A product without a price is on no page, so it must not be counted." Give the case `how-many` the pages' own pattern, `ex:name ?name ; ex:price ?price`.
2. Minor, items 1, 5: `?product` is different for each answer only because this question has one answer for each product. A question with a line for each product and supplier has the same product twice. To satisfy, after "`?product`, which is different for each, does.": "If your question can give one product twice, sort by the other thing too, such as the supplier."
3. Minor, item 5: the page does not say what a change between two pages does to the promise in the Problem. To satisfy: "If the table changes between two pages, an answer can be missed or come twice. Each page is a question of its own."

Tried by hand: two-digit keys, a price that is missing, `DISTINCT` with pages (sorting by a variable that is not in the answers is refused, with exit code 1), `LIMIT` together with `--most-answers`, and `LIMIT 11000` on about 12,000 rows, which gave no message.

Not tried: Linux, macOS, PostgreSQL, SQL Server.
