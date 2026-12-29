<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: find-who-stopped-buying

## Second review

Verdict: accept

By the same separate agent, which did not write the recipe, 2026-12-29, on the changed files in the working tree after commit 3ab15dd, not committed yet, against `scowl` 0.4.0-preview.1 on Windows, with SQLite 3.55.0: all cases pass, the new ones included, and lint has no findings. `run.sh` in Git Bash and `run.ps1` in PowerShell 7, once each in new folders, gave the expected answers. No paragraph has more than 60 words.

Outcome of the first review: the finding is fixed, and nothing new was found.

- With `rr:datatype xsd:date` in the link, `stopped.rq` is refused with exit code 1. With the date and the `PREFIX` written as the new paragraph says, the answer is the same as in the Solution.

Not tried: Linux, macOS, PostgreSQL, SQL Server and Windows PowerShell 5.1.

## First review

Verdict: send back, for one minor finding. The question of the Solution is right.

By a separate agent, which did not write the recipe, 2026-12-29, on the uncommitted files in the working tree after commit e2c92f3, against `scowl` 0.4.0-preview.1 on Windows, with SQLite 3.55.0: all cases pass, and lint has no findings. There were no run scripts yet, so the setup and the solution were typed in a new folder, in Git Bash. No paragraph has more than 60 words. The cited links open.

1. Fixed. Minor, items 1, 7: a reader whose ontology calls the day a date is refused, and the recipe does not say what to do. Tried, with `rr:datatype xsd:date` on `PlacedOn` and `stopped.rq` unchanged: "HAVING compares a calculation with "2026-06-01", which is of another kind.", exit code 1. With `"2026-06-01"^^xsd:date` the answer is right. <<ask-about-dates>>, which the paragraph points to, does not mention it either. To satisfy, add after "The days here are texts with the year first": "If your link calls the day a date, with `rr:datatype xsd:date`, that text is refused, with exit code 1. Write `"2026-06-01"^^xsd:date`, and put `PREFIX xsd: <http://www.w3.org/2001/XMLSchema#>` at the top." Add a case for the refusal and one for the repair, and 1 to `exit-codes:`.

Checked and right:

- The plain `FILTER` finds Hill Bikes too, with exit code 0 and no message.
- `FILTER NOT EXISTS`, put inside the braces of `stopped.rq` in place of `HAVING`, gives the same stores with the same days and counts.
- A store with orders with and without a day is judged by those with a day. One with only an order without a day is missing.
- Two stores with one name get a line each, because the question groups by `?store` too.
- A last day equal to the chosen day is not "before" it, and the store is left out.
- `find-the-newest-of-each`, `compare-two-periods` and `find-what-is-missing` have what is said of them. The program of `ask-about-dates-in-csharp` works out a day and puts it in the question.

Things to know, and no findings: `orders` does not count orders without a day. A day that is an empty text counts as older than any other. A store without a name is missing.

Not tried: Linux, macOS, PostgreSQL, SQL Server, `cmd.exe` and PowerShell.
