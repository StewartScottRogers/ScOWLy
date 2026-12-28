<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: find-duplicates

## Second review

Verdict: accept

By the same separate agent, which did not write the recipe, 2026-12-28, at commit d746929, against ScOWL ae5851e (scowl 0.2.0) on Windows, with SQLite: every case passes, and lint has no findings. The expected outputs of the new cases were worked out from the fixtures, and are right. `run.sh` and `run.ps1` gave the printed answer in a temporary folder. No paragraph has more than 60 words.

All three findings of the first review are fixed. There are no new ones.

Not tried in this review: Linux, macOS, PostgreSQL and SQL Server.

## First review

Sent back.

By a separate agent, which did not write the recipe, 2026-12-28, against ScOWL ae5851e (scowl 0.2.0) on Windows, with SQLite: every case passes, and lint has no findings. Each expected output was also worked out from `shop.sql`, and is right. `run.sh` and `run.ps1` gave the printed answer in a temporary folder. The bibliography links answer. No paragraph has more than 60 words.

1. Medium, items 1 and 5: "The solution gives the name, and not the stores. To see them, ask for two stores that share a value" does not show them. The solution counts stores 1, 3 and 5; the question by phone gives 1 and 3. A reader who puts `ex:name ?name` in place of the phone gets 1 and 5 only: `hill bikes` is lost, with no message. To satisfy, add a case `which-names`, claim "To see the stores behind the solution, compare the two names in small letters.": `SELECT ?a ?b WHERE { ?a <http://example.com/shop/name> ?name ; <http://example.com/shop/number> ?x . ?b <http://example.com/shop/name> ?other ; <http://example.com/shop/number> ?y FILTER(LCASE(?name) = LCASE(?other) && ?x < ?y) } ORDER BY ?a ?b`. It prints `a,b` and the pairs of stores 1 and 3, 1 and 5, 3 and 5. In the Discussion: "The solution gives the name, and not the stores. To see them, ask for two stores and compare their names, `FILTER(LCASE(?name) = LCASE(?other) && ?x < ?y)`. For a value without capitals, such as a phone number, use one variable for both." Change the claim of `which` to say that it finds the stores with one phone number.
2. Minor, item 5: an empty text is a value. Two stores with the phone `''` are in the answer as a group with an empty place, without `OPTIONAL` too. To satisfy, add after the paragraph on missing values: "An empty text is not missing. Stores that have one are a group, which looks the same." Add a case, or say that it was tried by hand.
3. Minor, items 4 and 5: "Some databases ignore capitals when they compare, with or without `LCASE`" has no case and no citation, and nothing in this recipe ran on such a database. To satisfy, leave the sentence out, or cite a source.

Not tried: Linux, macOS, PostgreSQL and SQL Server.
