<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: give-up-on-a-long-question-in-csharp

## The Book Quality Editor's findings

Verdict: accept

By ScOWLy Reviewer, which did not write the change, 2027-01-01, at commit d82d046, against ScOWL 0.4.0-preview.7 on Windows with SQLite: all cases pass, and lint has no findings. `after-giving-up.cs` now asks a question before its clock starts, so the caveat of the review below, that the token could be cancelled before the database was asked, no longer rests on a slow first question. `every-list.rq` is now a fixture of the recipe, is made by `run.sh` and `run.ps1`, and the new sentence on it is the case `long-list`.

Not tried: Linux, macOS.

## Move to ScOWL 0.4.0-preview.7

Verdict: accept

By ScOWLy Reviewer, which did not write the change, 2027-01-01, on the working tree, against ScOWL 0.4.0-preview.7 on Windows with SQLite: all cases pass, and lint has no findings. Reviewed afresh, because the recipe was redesigned; the reviews below are of the old design. Items 1 to 14: the token alone now does what Task.Run with WaitAsync did. The cases prove a count, a long list, an answer in time, no limit given, and that the processor is free afterwards. Tried: RunAsync does its work on the calling thread, and throws OperationCanceledException (inner message "interrupted") when a count is cancelled. The case work-stops would also pass if the token were cancelled before the database was asked, which a very slow first question could cause. A database server was not run, and the recipe says so.

Not tried: Linux, macOS. The programs were read for platform differences and none was found.

## Second review

Verdict: accept

By the same separate agent, which did not write the recipe, 2026-12-28, at commit 9f1a959, against `ScOWLy.ScOWL.Api` 0.4.0-preview.1 on Windows, with SQLite: all cases pass, and lint has no findings. `run.sh` and `run.ps1`, with the program beside them, gave the printed answer in new folders. No paragraph has more than 60 words.

Outcome of the first review: all five findings are fixed, and nothing new was found.

The endless list was tried again, 15 questions one after another in one program, five times. With one token for both, as the recipe now has it, no list was still at work in any of the five. With a limit of its own for `WaitAsync`, as before, 0, 0, 0, 13 and 14 were. So the old fault came and went with the timing. The new form does not depend on it: `WaitAsync` gives up only when the token is cancelled, and the list looks at that same token.

`token-only.cs` prints `True` with the smaller question too, alone and with eight at once, and the whole run takes 7 s, building included. 86400 seconds are accepted, and 86401 are refused.

Not tried: Linux, macOS, PostgreSQL, SQL Server.

## First review

Verdict: send back, for findings 1 and 2; the rest is minor.

By a separate agent, which did not write the recipe, 2026-12-28, at commit 6db6d71, against `ScOWLy.ScOWL.Api` 0.4.0-preview.1 on Windows, with SQLite: all cases pass, and lint has no findings. `run.sh` and `run.ps1`, with the program beside them, gave the printed answer in new folders. The expected outputs were worked out from the fixtures, and are right. No paragraph has more than 60 words. The cited links open.

1. Fixed. Major, items 1, 5: the token often does not end the long list. The program has two clocks with the same limit. If the clock of `WaitAsync(limit)` is first, the exception leaves the block, `using` disposes the `CancellationTokenSource` before its own clock has rung, and the token is never cancelled. Here the process ends, so nothing is seen. In a program that goes on, the list goes on too, takes a processor, and fills the memory with its text. Tried with an endless list, a limit of 100 ms, and 15 questions one after another in one program: 6 were still at work 100 ms after they were given up. So "The token ends a long list, and with it the work" is not true there. To satisfy, use one clock for both: `.WaitAsync(stop.Token)` in place of `.WaitAsync(limit)`, and `catch (OperationCanceledException)`. Tried: 0 of 15 still at work, and `every-triple.rq`, the endless list, `every-order.rq` and a missing file give the same output and exit codes as before. In the Discussion: "`WaitAsync(stop.Token)` then waits for the task, and throws an `OperationCanceledException` when the time is up." And add: "Give both the same token. With a limit of its own, `WaitAsync` can be first, and the token is thrown away before it has stopped anything." The comment in the program can stay.
2. Fixed. Moderate, items 4, 12: the case `token-only` can fail on a slow build machine. The count takes about 13 s here, on a fast computer with 32 processors, and 16 s with eight at once. A case may take 60 s, building included, so a computer four times slower runs out of time. At the other end there is more room than it needs: 13 s against a line at 0.5 s. To satisfy, `FILTER(?total <= 5)` in `some-triples.rq`. Tried three times: `True`, after 2.1 s. That leaves room for a computer four times faster, and for one more than ten times slower. A question of the same form reached the database and came back within 11 ms of the 100, so the token is not looked at too early.
3. Fixed. Minor, item 5: a limit of 5000000 seconds ends in an unhandled `ArgumentOutOfRangeException`, because the clock takes at most about 49 days. To satisfy: `seconds is < 1 or > 86_400`, and the message "Give a question file and a number of seconds, at most a day." in the program and the case `no-limit`. The condition was tried: 5000000 and 0 are refused, and 20 works.
4. Fixed. Minor, items 5, 8: the advice to end the process is right, but `Process.Kill()` ends only the process that was started. If `scowl` is started through another program, such as a shell, the work goes on. To satisfy: "and end that process at the limit, with `Kill(entireProcessTree: true)`; see `Process` in <<dotnet-api>>." Tried: a `scowl` at work on `every-triple.rq` was gone within 0.2 s of its limit.
5. Fixed. Minor, item 5: "`scowl` looks at it between two answers" leaves out that it is looked at before the database is asked as well. To satisfy: "`scowl` looks at it before it asks the database, and then between two answers."

Checked and right: 27 thousand million; after giving up, the count goes on, 1.9 s of processor time in the next 2 s; the whole program ends 0.7 s after its limit, starting included, and leaves no process behind; an error of ScOWL inside the task comes back as a result, with its message and exit code 1; `x`, `0` and a missing number are refused with exit code 2.

Not tried: Linux, macOS, PostgreSQL, SQL Server, a real web server, and a database server whose client is gone.
