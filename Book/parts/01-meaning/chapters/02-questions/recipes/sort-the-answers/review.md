<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: sort-the-answers

## Second review

Verdict: send back, for finding 1, which is one sentence. The new Solution is right, and solves the whole Problem. The writer has since changed that sentence, and the one of finding 2, in the words that the findings propose. With that, accept.

By the same separate agent, which did not write the recipe, 2026-12-29, on the changed files in the working tree after commit e2c92f3, not committed yet, against `scowl` 0.4.0-preview.1 on Windows, with SQLite 3.55.0: all cases pass, the new ones included, and lint has no findings. The run scripts were not run again, because they are still those of the first version: the files of `recipe.yml` were written to a new folder and used there. No paragraph has more than 60 words.

Outcome of the first review: all six findings are fixed. New:

1. Minor to repair, but false beside the printed answer, items 1, 5: "so `Éclair` is the last" was about the old Solution. In the answer that the reader now sees, Éclair is second, and Town Wheels is the last. To satisfy: "Letters with an accent are after Z here, so `Éclair` comes after `corner Cycles`, and in a list of names alone it is the last." The cases `solution` and `by-name` show both.
2. Minor, item 4: "Write `xsd:decimal` there if the numbers have fractions" and "A code that starts with a letter counts as 0" have no case, and the recipe does not say how they were tried. Both are right. To satisfy, add "Both were tried by hand.", or a case with 9, 9.5 and A12.

The new sentences were followed to the letter, from `by-city.rq`:

- `DESC(?key)` turns the names round in each city, and `DESC(?place)` the cities. The store without a city stays last in both.
- With `?store` at the end of `ORDER BY`, the question with two parts works too.
- Without `FILTER NOT EXISTS`, the stores with a city are listed again. With the two filters, an empty text is among the last.
- `zwolle` and `Zwolle` are sorted as one city.

Things to know, and no findings: a store without a name is not in the list, because both parts ask for the name.

Not tried: the new run scripts, Linux, macOS, PostgreSQL and SQL Server.

## First review

Verdict: send back, for findings 1 to 3; the rest is minor. The order that the Solution gives is right.

By a separate agent, which did not write the recipe, 2026-12-29, on the files in the working tree after commit e2c92f3, not committed yet, against `scowl` 0.4.0-preview.1 on Windows, with SQLite 3.55.0: all cases pass, and lint has no findings. `run.sh`, and `run.ps1` in Windows PowerShell 5.1 and in PowerShell 7, gave the expected answers in new folders, and again in the same folders. No paragraph has more than 60 words. The cited links open.

1. Fixed. Major, items 1, 11: the Problem asks for "the ones without a value at the end", and the Solution does not do that. `by-name.rq` sorts names, and every store has one. A reader who puts the city in its place gets the store without a city first or not at all. The answer to half of the Problem is one paragraph in the Discussion, and its question is not shown: the table of claims has only the name `missing-last.rq`. To satisfy, make the question of the case `missing-last` the Solution, with a sentence such as: "Make a key to sort by with `BIND`, put the ones without a value in a part of their own, and name both in `ORDER BY`." Keep `by-name.rq` as a case. The case `missing-last` passes now, so no new one is needed.
2. Fixed. Moderate, items 1, 4: the instruction for that question is not complete. "Those with a city, with `BIND(1 AS ?part)`, and those without, with 2" does not say how to ask for those without. Tried, with a second part that has the name and `BIND(2 AS ?part)` only: every store with a city is listed twice, the second time without its city, with exit code 0 and no message. To satisfy, add: "The second part needs `FILTER NOT EXISTS { ?store ex:city ?none }`. Without it, every store with a city is listed again, with an empty place." Add a case for the second sentence.
3. Fixed. Moderate, items 4, 5: "Dates sort in the right order when they start with the year" is false, and has no case. Tried: `2026-9-1` comes after `2026-10-01`. The linked recipe has it right: "with the year first and with its zeros". To satisfy: "Dates held as text sort in the right order when each has the year first, and two digits for the month and for the day: `2026-9-1` comes after `2026-10-01`." Add a case with those two dates.
4. Fixed. Minor, items 5, 6: `BIND(?code + 0 AS ?key)` with `xsd:integer` cuts off fractions. Tried: the code 9.5 gets the key 9, so 9 and 9.5 have no order between them. With `xsd:decimal` the key is 9.5. `A12` and an empty text get the key 0 and come before 1, without a message. To satisfy: "Use `xsd:decimal` if there are fractions, because `xsd:integer` cuts them off. A code that starts with a letter counts as 0." Add a case with 9, 9.5 and A12, or say that it was tried by hand.
5. Fixed. Minor, item 5: `ORDER BY ?city DESC(?key)` gives "the cities from A to Z" only if all are written with a capital. Tried: `almelo` comes after `Zwolle`. This is the fault that the recipe is about. To satisfy, add: "The city needs a key of its own if its capitals differ: `BIND(LCASE(?city) AS ?place)`." Tried: right.
6. Fixed. Minor, item 13: an empty text is not a missing value. A store with `''` as its city still comes first, in the question with two parts too. To satisfy, add: "An empty text is a value, and comes first. To put it last as well, add `FILTER(?city != "")` to the first part, and `FILTER(?none != "")` inside `NOT EXISTS`." Tried: right. Add a case, or say that it was tried by hand.

Checked and right:

- `ORDER BY ?name` alone puts the capitals first, and `Éclair` is last in both.
- `LCASE` makes small letters of `É` too: Éclair, éclat, Élan.
- `ORDER BY LCASE(?name)` is refused, and the message says that a variable is expected.
- `DESC` works for its own variable only.
- A store without a city comes first with `OPTIONAL`.
- Codes in a text column are sorted as texts, and with `+ 0` as numbers. Without `rr:datatype` the calculation is refused, with a message that says what to add.
- There is no shorter way to put a missing value last: `BIND(BOUND(?city) AS ?has)` is refused, and so are `IF` and `COALESCE`, according to the fact sheet.
- The recipes in See Also have what is said of them.

Things to know, and no findings: with `SELECT DISTINCT ?name`, sorting by `?key` is refused, and the message says why. With `?key` in `SELECT` too, it works.

Not tried: Linux, macOS, PostgreSQL and SQL Server.

## Move to ScOWL 0.4.0-preview.8

Verdict: accept, with minor findings, fixed by the reviewer

By the ScOWLy Reviewer, which did not write the change, 2027-01-01, against ScOWL 0.4.0-preview.8 on Windows, with SQLite: all cases pass. Linux and macOS were not tried.

1. Moderate, item 5, fixed: the advice for numbers with fractions (`xsd:decimal`) was lost with `+ 0`. The Discussion now says `CAST(Code AS REAL)` and `xsd:decimal`, tried by hand.
