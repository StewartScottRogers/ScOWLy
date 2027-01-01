<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: ask-about-dates-from-an-agent

## Move to ScOWL 0.4.0-preview.7

Verdict: accept

By ScOWLy Reviewer, which did not write the change, 2027-01-01, on the working tree, against ScOWL 0.4.0-preview.7 on Windows with SQLite: all cases pass, and lint has no findings. The program now reads every text block of a result, since warnings come in a second one.

Not tried: Linux, macOS. The programs were read for platform differences and none was found.

## Second review

Verdict: accept

By the same separate agent, which did not write the recipe, 2026-12-29, on the uncommitted changes after commit c2556ac, against `scowl-mcp` 0.4.0-preview.1 on Windows, with SQLite 3.55.0: all cases pass, the new ones included, and lint has no findings. `run.sh`, and `run.ps1` in Windows PowerShell 5.1 and in PowerShell 7, gave the expected answers in new folders, and again in the same folders. No paragraph has more than 60 words.

Outcome of the first review: all three findings are fixed, and nothing new was found.

- Day first: the case finds one sale of January out of three, `MAX` gives a day of 2025, and `CONTAINS` finds all three. `CONTAINS` also works when a time follows the date; tried by hand.
- The type: the case with `rr:datatype xsd:dateTime` finds nothing, without an error.
- 250 orders in the month: `ask` gives 200 and the message, and `COUNT` gives 250. Tried by hand; there is no case for it here.

Not tried: Linux, macOS, PostgreSQL, SQL Server, and an AI model.

## First review

Verdict: send back, for findings 1 and 2; the rest is minor.

By a separate agent, which did not write the recipe, 2026-12-29, at commit c2556ac, against `scowl-mcp` 0.4.0-preview.1 on Windows, with SQLite 3.55.0: all cases pass, and lint has no findings. `run.sh`, and `run.ps1` in Windows PowerShell 5.1 and in PowerShell 7, gave the expected answers in new folders, and again in the same folders. No paragraph has more than 60 words. The cited links open. The title fits the key.

1. Fixed. Moderate, items 1, 5, 13: the Solution says "Say in the ontology how the dates are written", as if any way of writing will do. It works only when the year comes first. Tried with six orders written like `31/01/2026 14:30:00`, three of them of January 2026, and the question an agent would then write, `?when >= '01/01/2026' && ?when < '01/02/2026'`: one order comes back, not three, and it is no error. `MIN` and `MAX` mislead as well: they gave `01/01/2025` and `31/12/2025`, and the newest order is of 1 February 2026. The paragraph on `01/01/2026` covers only a wrong question to a good column.

   To satisfy, add a paragraph: "All this needs dates with the year first, and with the zeros. If yours start with the day or the month, a period gives wrong answers, `MIN` and `MAX` do too, and nothing is an error. For one month, `CONTAINS(?when, '/01/2026')` works when the month stands before the year." Add a case for the wrong period. Tried: that `CONTAINS` finds all three.
2. Fixed. Moderate, items 1, 5: a reader whose links already give the column a type gets nothing. With `rr:datatype xsd:dateTime` on `PlacedAt` and nothing else changed, the program prints only the line `order,when`, for a month with two orders. The exit code is 0. With bounds that have the type too, `'2026-01-01T00:00:00'^^xsd:dateTime`, the answer is still wrong: order 11 is missing and order 13 is there.

   To satisfy, add: "Leave `rr:datatype` out of the link. With `xsd:dateTime`, the same question finds no orders, and that is no error." Add a case, with its own `ontology/tables.ttl`. An `rdfs:range` of `xsd:dateTime` in `meaning.ttl` does no harm; tried.
3. Fixed. Minor, items 5, 8: `ask` gives at most 200 answers, and this recipe does not say so. Tried with 250 orders in the month: the program prints 200 and the message that there are more, and ends with exit code 0. The recipe warns about "one order too few", so this belongs here. To satisfy, add: "`ask` gives at most 200 orders, and then a message that there are more. The result is not marked as an error. For the number of orders, let the agent ask for `COUNT`." Add a case, or say that it was tried by hand.

Checked and right:

- Counted from 31 March 2026, last month is February, and order 13 is found. Counted from today, 29 December 2026, it is November, with no orders.
- `describe Order` shows the comment on `placedAt` too, so an agent that starts from the class sees how the dates are written.
- `NOW` and `MONTH` are errors that name the word. `<=` with the last day loses the order of 14:30.
- The tools take `name` and `query` only. The three options are not among their arguments.

Not tried: Linux, macOS, PostgreSQL, SQL Server, and an AI model.
