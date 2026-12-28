<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: ask-about-dates-in-csharp

## Second review

Verdict: accept

By the same separate agent, which did not write the recipe, 2026-12-28, at commit 9f1a959, against `ScOWLy.ScOWL.Api` 0.4.0-preview.1 on Windows, with SQLite: all cases pass, and lint has no findings. `run.sh` and `run.ps1`, with the program beside them, gave the printed answer in new folders. No paragraph has more than 60 words.

Outcome of the first review: all five findings are fixed, and nothing new was found. `9999-12` is refused with the message and exit code 2. So is every other month of the year 9999, which does no harm.

Not tried: Linux, macOS, PostgreSQL, SQL Server.

## First review

Verdict: send back. One claim is false (finding 1); the rest is minor.

By a separate agent, which did not write the recipe, 2026-12-28, at commit 6db6d71, against `ScOWLy.ScOWL.Api` 0.4.0-preview.1 on Windows, with SQLite: all cases pass, and lint has no findings. `run.sh` and `run.ps1`, with the program beside them, gave the printed answer in new folders. The expected outputs were worked out from the fixtures, and are right. No paragraph has more than 60 words. The cited links open.

1. Fixed. Moderate, items 4, 5: the claim of the case `one-digit` says that a month without its zero "would find nothing". It finds the wrong order. From `2026-1-01` to `2026-2-01`, and with `STRSTARTS(STR(?when), '2026-1')`, the question finds order 16, of 5 October. To satisfy, the claim: "So is a month without its zero. In a question, 2026-1 would find an order of October."
2. Fixed. Minor, item 5: "The question then finds nothing, or the wrong orders" was seen only as nothing. With the invariant culture taken out, `th-TH` asked from 2569-01-01, `ar-SA` from 1447-07-12 and `fa-IR` from 1404-10-11, and each found 0 orders. To satisfy: "The question then finds nothing, and no message says so."
3. Fixed. Minor, items 5, 8: "It has no time zone here, because the table has none" does not say what happens if there is one. The question compares the text, and `DateTime.Parse` changes the time to this computer's own. Here, seven hours behind Greenwich, `2026-07-31T23:30:00Z` is printed as 16:30; on a computer east of Greenwich it would be 1 August, in the list for July. To satisfy, add: "If your dates have a time zone, this program is not right for them. The question compares them as they are written, and `DateTime.Parse` changes them to this computer{apos}s time. That was tried by hand."
4. Fixed. Minor, item 5: the month `9999-12` is accepted, and `AddMonths` then throws an `ArgumentOutOfRangeException` that nothing catches. To satisfy: `if (!isMonth || firstDay.Year == DateOnly.MaxValue.Year)`. Tried: it gives the message and exit code 2, and January still works.
5. Fixed. Minor, items 5, 8: the recipe does not say how the dates in the table must be written. With the day first, they are missed or found in the wrong month, with no message. A text such as `2026-07-xx` is found, and stops the program with a `FormatException`. To satisfy: "The dates in the table must all be written with the year first and with their zeros, because SQLite compares them as text; see <<ask-about-dates>>."

Checked and right: a space before or after the month, a whole date, and Arabic digits are refused; a date without a time, and one with a `T`, are found; `TIMESTAMP` and `DATE` columns work; the program as it stands prints the same with `th-TH`, `ar-SA`, `fa-IR` and `de-DE`. The line for last month gives the first day of last month. A time only, such as `14:30`, is found in no month.

A point for ScOWL, not for this recipe: in a `TIMESTAMP` column, `2026-01-31 23:30:00+02:00` leaves `ask` as `2026-01-31T14:30:00` on this computer, with no zone, so the answer depends on the computer that asks.

Not tried: Linux, macOS, PostgreSQL, SQL Server.
