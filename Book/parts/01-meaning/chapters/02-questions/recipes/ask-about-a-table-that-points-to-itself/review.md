<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: ask-about-a-table-that-points-to-itself

## Second review

Verdict: accept

By the same separate agent, which did not write the recipe, 2026-12-28, at commit d746929, against ScOWL ae5851e (scowl 0.2.0) on Windows, with SQLite: every case passes, and lint has no findings. The expected outputs of the new cases were worked out from the fixtures, and are right. `run.sh` and `run.ps1` gave the printed answer in a temporary folder. No paragraph has more than 60 words.

All six findings of the first review are fixed. There are no new ones.

Not tried in this review: Linux, macOS, PostgreSQL and SQL Server.

## First review

Sent back.

By a separate agent, which did not write the recipe, 2026-12-28, against ScOWL ae5851e (scowl 0.2.0) on Windows, with SQLite: every case passes, and lint has no findings. Each expected output was also worked out from `shop.sql`, and is right. `run.sh` and `run.ps1` gave the printed answer in a temporary folder. The bibliography links answer. No paragraph has more than 60 words.

1. Medium, items 1 and 5: a mistake in the one link this recipe is about gives a wrong answer without a message. With `rr:template "http://example.com/shop/boss/{ManagerID}"`, or with `rr:column "ManagerID"`, `managers.rq` lists all four employees with an empty manager, exit code 0. With the first, `scowl check` still says `4 of 4 linked columns are in the database.` To satisfy, add after the paragraph on the link: "The two templates must be the same but for the column. If they differ, every manager is empty, with no message, and `scowl check` does not find it." Add a case with a second folder, `wrong/`, whose `tables.ttl` has the `boss` template. It prints `name,manager`, `Ann,`, `Bo,`, `Cy,`, `Di,`. Add a second case that runs `scowl check` on that folder.
2. Minor, item 5: an empty place does not always mean that there is no manager. A `ManagerID` of 77, which is no employee's number, and a manager without a first name give the same empty place; `FILTER NOT EXISTS` rightly does not list those two people. To satisfy, add to the paragraph on `FILTER NOT EXISTS`: "Use it, and not the empty place, which can also mean a manager who has no name or is not in the table." Add a case, or say that it was tried by hand.
3. Minor, items 4 and 5: the question with two steps leaves out Ann, Bo and Cy, and the Discussion does not say so. To satisfy, add: "Only Di has both. To keep the others, put the second step in an `OPTIONAL` inside the first." Add a case with `SELECT ?name ?manager ?top WHERE { ?employee ex:firstName ?name OPTIONAL { ?employee ex:reportsTo ?boss . ?boss ex:firstName ?manager OPTIONAL { ?boss ex:reportsTo ?higher . ?higher ex:firstName ?top } } } ORDER BY ?name`, with full addresses. It prints `name,manager,top`, `Ann,,`, `Bo,Ann,`, `Cy,Ann,`, `Di,Bo,Ann`.
4. Minor, item 5: in SPARQL, `+` means one or more times. Any number of times, none included, is `*`. To satisfy, write "one or more times" in the Discussion and in the claim of `any-number`.
5. Minor, item 12: `any-number` expects only "The question, line 1", which any mistake on that line gives. To satisfy, expect "expected a value, but found '+'".
6. Minor, item 6: "group by the manager" can be read as the name. With two managers called Ann, `GROUP BY ?manager` adds their people together. To satisfy: "group by `?boss` and `?manager`: two managers can have one name".

Not tried: Linux, macOS, PostgreSQL and SQL Server.

## Move to ScOWL 0.4.0-preview.8

Verdict: accept, with minor findings, fixed by the reviewer

By the ScOWLy Reviewer, which did not write the change, 2027-01-01, against ScOWL 0.4.0-preview.8 on Windows, with SQLite: all cases pass. Linux and macOS were not tried.

1. Minor, fixed: "does not support that yet" speaks of what ScOWL will do. "yet" is taken out. The new path with `/` has the case `path`.
