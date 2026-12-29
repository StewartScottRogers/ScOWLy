<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: find-bookings-that-overlap

## Second review

Verdict: accept

By the same separate agent, which did not write the recipe, 2026-12-29, at commit e2c92f3, against `scowl` 0.4.0-preview.1 on Windows, with SQLite: all cases pass, the new ones included, and lint has no findings. The solution did not change; `run.sh`, and `run.ps1` in PowerShell 7, gave the expected answers in a new folder. Windows PowerShell 5.1 was not run again. No paragraph has more than 60 words.

Outcome of the first review: all four findings are fixed, and nothing new was found.

- `<=` is now said to find only bookings with no time between them, and the recipe says that a break that is too short is not found.
- With the end in `OPTIONAL` and `!BOUND(?end)`, the booking without an end is in the way of a new one, and its room is not free. There is a case for each question, before the change and after it.
- `!BOUND` is named for both ends, and a case has the booking without an end as the first of a pair.
- With the status on `?a` alone, the cancelled booking is still given as the second. With it on both, the pair is gone.

Not tried: Linux, macOS, PostgreSQL and SQL Server.

## First review

Verdict: send back, for findings 1 and 2. The question of the Solution is right.

By a separate agent, which did not write the recipe, 2026-12-29, at commit ad401a6, against `scowl` 0.4.0-preview.1 on Windows, with SQLite: all cases pass, and lint has no findings. `run.sh`, and `run.ps1` in Windows PowerShell 5.1 and in PowerShell 7, gave the expected answers in new folders, and again in the same folders. No paragraph has more than 60 words. The cited links open.

1. Fixed. Serious, items 4, 5: "If you need time between two bookings, to clean the room for example, write `<=`" is false. It finds only bookings with no time at all between them. Tried: with one booking until 10:00 and the next from 10:05, `<=` gives no answer, so a reader who needs 15 minutes is told that all is well. To satisfy, replace it with: "To find bookings with no time at all between them, write `<=` in place of `<` for the times. It does not find a break that is too short: `scowl` does not calculate with times."
2. Fixed. Serious, items 1, 5: the questions for a new booking and for free rooms are wrong when a booking has no end, with exit code 0 and no message. Tried with a booking of the Red room from 11:30 without an end, and a new one from 13:00 to 14:00: nothing is in the way, and Red is given as free. The paragraph on missing ends speaks of pairs only, and a booking that is "left out" here makes a room look free. To satisfy, add to that paragraph, or after it: "The same booking makes a room look free. In that question, put the end in `OPTIONAL` too, and write `(!BOUND(?end) || ?end > ...)`." Tried inside `FILTER NOT EXISTS`: the answer is then Blue only. Add a case for each of the two.
3. Fixed. Moderate, items 1, 13: nothing warns about the change that a reader is likely to make first, leaving out cancelled bookings. The condition must be on both. Tried, with booking 2 cancelled and `ex:status "ok"` on `?a` only: the pair 1 and 2 is still given, with no message. With it on `?b` too, there is no pair. To satisfy, add: "To leave out cancelled bookings, put the condition on `?a` and on `?b`. With it on one alone, a cancelled booking is still found as the other." Add a case for each of the two.
4. Fixed. Minor, item 1: "put each end in `OPTIONAL`, and let `!BOUND(?endB)` count" names one end only. Followed to the letter, with `!BOUND` for `?endB` alone, a pair is missed when the booking without an end has the lower number. Tried: `open.rq` finds that pair and the shortened one does not. The case has the booking without an end as the second only. To satisfy: "and let `!BOUND(?endA)` and `!BOUND(?endB)` count as ends that never come", and add a booking to the case whose end is missing and whose number is the lower.

Checked and right:

- The pairs are right: partly, inside, and the same times. Bookings that touch are left out, and `<=` gives them.
- `!=` gives each pair twice, and without a condition on the numbers each booking overlaps itself.
- Starting from a table of rooms, a room that was never booked is given as free too.
- Dates without times work: a booking until the 4th and one from the 4th do not overlap.
- A `DATETIME` column in SQLite works like the texts.
- Times written in different ways lose pairs with no message, as the recipe warns.
- It is fast enough: 5,000 bookings in ten rooms took 0.8 seconds, and 10,000 took 2.8.
- The recipes that are linked have what is said of them.

Things to know, and no findings: a booking without a room is in no pair, and `Red` and `red` are two rooms.

Not tried: Linux, macOS, PostgreSQL and SQL Server.
