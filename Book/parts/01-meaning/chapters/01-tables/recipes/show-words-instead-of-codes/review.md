<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: show-words-instead-of-codes

## Second review

Verdict: accept

By the same separate agent, which did not write the recipe, 2026-12-29, on the changed files in the working tree after commit e2c92f3, not committed yet, against `scowl` 0.4.0-preview.1 on Windows, with SQLite 3.55.0: all cases pass, the new ones included, and lint has no findings. The run scripts were not run again, because they are still those of the first version: the files of `recipe.yml` were written to a new folder and used there. No paragraph has more than 60 words.

Outcome of the first review: all three findings are fixed, and nothing new was found.

- One `OPTIONAL` in the other, written into `states.rq` as the text has it: Valley Bikes is in the list with an empty place, once. With `?state` in `SELECT`, the code 9 of Town Wheels still shows.
- Side by side, Valley Bikes gets both words, as the recipe says.
- `?state ex:label "closed"` outside `OPTIONAL` finds Lake Cycles only. Inside, all three stores with a code are listed.
- That codes in texts must be equal, capitals and spaces too, was tried in the first review, and the recipe says that it was tried by hand.

Not tried: the new run scripts, Linux, macOS, PostgreSQL and SQL Server.

## First review

Verdict: send back, for findings 1 and 2; the rest is minor. The Solution is right.

By a separate agent, which did not write the recipe, 2026-12-29, on the files in the working tree after commit e2c92f3, not committed yet, against `scowl` 0.4.0-preview.1 on Windows, with SQLite 3.55.0: all cases pass, and lint has no findings. `run.sh`, and `run.ps1` in Windows PowerShell 5.1 and in PowerShell 7, gave the expected answers in new folders, and again in the same folders. No paragraph has more than 60 words. The cited links open.

1. Fixed. Major, items 1, 5: "unless `ex:state` goes inside `OPTIONAL` too" can be followed in two ways, and one gives false answers. Tried, from `states.rq`, with an `OPTIONAL` for each: `OPTIONAL { ?store ex:state ?state } OPTIONAL { ?state ex:label ?word }`. Valley Bikes, which has no code, is listed as open and also as closed, with exit code 0 and no message. SPARQL works that way, because `?state` is still free in the second. To satisfy: "A store without any code has no `ex:state` at all, and is missing from this list. To keep it, put both in one: `OPTIONAL { ?store ex:state ?state OPTIONAL { ?state ex:label ?word } }`. With an `OPTIONAL` for each, side by side, that store gets every word there is, and no message says so." Tried: right, and Town Wheels keeps its address, which the question of the case `no-code` loses when you ask for `?state`. Change that case to this question, with `?state` in `SELECT`, and add one for the two side by side.
2. Fixed. Moderate, items 1, 4: "`ex:label "closed"` finds the closed stores" is false when it is written where `states.rq` has `ex:label`, inside `OPTIONAL`. Tried: Hill Bikes, Lake Cycles and Town Wheels are all listed, with exit code 0. The case has it outside, and the reader does not see that question. To satisfy: "The question can now choose by the word too. `?state ex:label "closed"`, outside `OPTIONAL`, finds the closed stores. Inside it, it leaves no store out." Add a case for the last sentence.
3. Fixed. Minor, item 13: codes that are texts must be equal to the letter. Tried: `cl` in the one table and `CL` in the other, or `CL` with a space after it, give an empty place, the same as a code that nobody explained. To satisfy, add: "Codes that are texts must be the same in both tables, capitals and spaces too. If not, the place is empty." Add a case, or say that it was tried by hand.

Checked and right:

- With `?state` in `SELECT` of `states.rq`, the address of the unexplained code is there, `state/9`.
- Without `OPTIONAL`, Town Wheels is missing.
- `scowl describe state` shows the sentence and `Store (StateCode)`, and no codes.
- Codes with a space or a slash in them are found.
- One table for several kinds: linked by `Code` only, 2 is both closed and red, and the view repairs it. The way around it, a template with `{Kind}` and `{Code}` against one with the kind written out, is refused: "ScOWL cannot compare things made by the templates". So the view is the right advice.
- The linked recipes have what is said of them. `count-by-size` has a part for each word.

Things to know, and no findings: a code that has two rows in the other table gives its store two lines. A row that has a code and no word looks the same as a code without a row.

Not tried: Linux, macOS, PostgreSQL and SQL Server.
