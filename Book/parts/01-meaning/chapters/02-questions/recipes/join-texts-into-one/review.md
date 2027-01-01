<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: join-texts-into-one

## Second review

Verdict: accept

By the same separate agent, which did not write the recipe, 2026-12-28, at commit d746929, against ScOWL ae5851e (scowl 0.2.0) on Windows, with SQLite: every case passes, and lint has no findings. The expected outputs of the new cases were worked out from the fixtures, and are right. `run.sh` and `run.ps1` gave the printed answer in a temporary folder. No paragraph has more than 60 words.

All four findings of the first review are fixed. There are no new ones.

Not tried in this review: Linux, macOS, PostgreSQL and SQL Server.

## First review

Verdict: accept, with minor findings open

By a separate agent, which did not write the recipe, 2026-12-28, against ScOWL ae5851e (scowl 0.2.0) on Windows, with SQLite: every case passes, and lint has no findings. Each expected output was also worked out from `shop.sql`, and is right. `run.sh` and `run.ps1` gave the printed answer in a temporary folder. The bibliography links answer. No paragraph has more than 60 words.

1. Minor, items 1 and 4: the Solution leaves out an employee who lacks a first or a last name, with no message (tried with a row for each). The Discussion says this only for the town, and "or Cy is not in the answer at all" has no case. To satisfy, add to that paragraph's end, as a paragraph of its own: "The solution leaves out an employee without a first or a last name, too." Add a case `left-out`, claim "Without OPTIONAL, Cy, who has no town, is not in the answer.": `SELECT ?place WHERE { ?employee <http://example.com/shop/firstName> ?first ; <http://example.com/shop/town> ?town BIND(CONCAT(?first, ' in ', ?town) AS ?place) } ORDER BY ?place`. It prints `place`, `Ann in Dayton`, `Bo in Akron`, `Di in Akron`.
2. Minor, item 4: "`LCASE` in small letters, inside `CONCAT` too" has no case; `capitals` tests `UCASE` only. It is true. To satisfy, add a case with the question of finding 1 and `LCASE(?town)`. It prints `place`, `Ann in dayton`, `Bo in akron`, `Di in akron`.
3. Minor, item 4: that `BIND` goes "after the statements that find the parts" has no case. It is true. To satisfy, add a case with `SELECT ?name WHERE { BIND(CONCAT(?first, ' ', ?last) AS ?name) ?employee <http://example.com/shop/firstName> ?first ; <http://example.com/shop/lastName> ?last }`: exit code 1, nothing on standard output, and standard error contains "Move the BIND below one that does".
4. Minor, item 5: an empty text is not a missing one. A first name `''` gives " Zed", with the space in front, and an empty town gives "Eve in ". To satisfy, add: "An empty text is not missing: the result is there, with nothing in that place." Add a case, or say that it was tried by hand.

Not tried: Linux, macOS, PostgreSQL and SQL Server.

## Move to ScOWL 0.4.0-preview.8

Verdict: accept

By the ScOWLy Reviewer, which did not write the change, 2027-01-01, against ScOWL 0.4.0-preview.8 on Windows, with SQLite: all cases pass. Linux and macOS were not tried.

The refusal of a `FILTER` on a name from `SELECT` has the case `filter-after-select`. No findings.
