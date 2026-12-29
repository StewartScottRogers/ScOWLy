<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: link-several-columns-with-one-meaning

## Second review

Verdict: accept

By the same separate agent, which did not write the recipe, 2026-12-29, on the changed files in the working tree after commit e2c92f3, not committed yet, against `scowl` 0.4.0-preview.1 on Windows, with SQLite 3.55.0: all cases pass, the new ones included, and lint has no findings. The run scripts were not run again, because they are still those of the first version: the files of `recipe.yml` were written to a new folder and used there. No paragraph has more than 60 words.

Outcome of the first review: all three findings are fixed, and nothing new was found.

- With an empty text as its number, Valley Bikes gets a line with an empty place, and is counted. `FILTER(?phone != "")`, put into `phones.rq`, leaves it out.
- A number with a space after it is counted as another number.
- `scowl describe phone --ontology ontology` shows both columns, and `mobilePhone` and `shopPhone`.

Not tried: the new run scripts, Linux, macOS, PostgreSQL and SQL Server.

## First review

Verdict: send back, for finding 1; the rest is minor. The Solution is right.

By a separate agent, which did not write the recipe, 2026-12-29, on the files in the working tree after commit e2c92f3, not committed yet, against `scowl` 0.4.0-preview.1 on Windows, with SQLite 3.55.0: all cases pass, and lint has no findings. `run.sh`, and `run.ps1` in Windows PowerShell 5.1 and in PowerShell 7, gave the expected answers in new folders, and again in the same folders. No paragraph has more than 60 words. The cited links open.

1. Fixed. Moderate, items 4, 5: "An empty column makes no line" is false for an empty text, which many tables have where a phone number was not given. Tried, with `''` in `Phone1`: the store gets a line with nothing after the comma. `COUNT(?phone)` counts it, and `COUNT(DISTINCT ?store)` counts a store that has nothing else. There is no message. The case has only NULL. To satisfy: "A column without a value makes no line. An empty text is a value: it makes a line with an empty place, and is counted. `FILTER(?phone != "")` leaves it out." Tried: right. Add a case with an empty text, with and without the filter.
2. Fixed. Minor, items 1, 4: "If the same number is in both columns, it is given once" holds only when it is written the same way. Tried: `555-0104` and `555-0104` with a space after it make two lines, and count as two. So does one number in a column of numbers and in a column of texts. To satisfy, add: "That holds when both are written the same way, spaces too." Add a case, or say that it was tried by hand.
3. Fixed. Minor, item 4: the case `describe` has no sentence in the Discussion, although `describe` is among the commands of this recipe. To satisfy, add: "`scowl describe phone --ontology ontology` shows both columns, and the two narrower properties." Tried: it shows `Store (Phone1), Store (Phone2)` and `mobilePhone, shopPhone`. Let the case match those too.

Checked and right:

- A third column was added with a link and a line of `rdfs:subPropertyOf`, and `phones.rq` found its number unchanged.
- Another table with `ex:phone` linked directly works beside this, and its numbers are in the list too.
- `ex:mobilePhone` finds its own column only, and `UNION` with `BIND` gives each number its kind.
- `ex:phone` linked to both columns is refused, in one link and in two, and the message names both columns.
- `ex:phone "555-0103"` finds the store. If two stores have the number, both are found.
- Two stores with one name and one number keep a line each.
- With `OPTIONAL`, the store without a number is in the list, and `COUNT(?phone)` for each store is right: 2, 1, 1 and 0.
- Without `meaning.ttl`, the question is refused, and the message says that nothing is linked to `phone`.
- The recipes linked in the text and in See Also have what is said of them.

Not tried: Linux, macOS, PostgreSQL and SQL Server.
