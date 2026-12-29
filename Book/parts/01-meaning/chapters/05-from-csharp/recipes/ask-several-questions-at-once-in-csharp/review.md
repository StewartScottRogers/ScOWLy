<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: ask-several-questions-at-once-in-csharp

## Second review

Verdict: accept

By the same separate agent, which did not write the recipe, 2026-12-29, on the changed files in the working tree after commit e2c92f3, not committed yet, against ScOWLy.ScOWL.Api 0.4.0-preview.1 on Windows, with SQLite: all cases pass, the new ones included, and lint has no findings. `run.sh` gave the expected answers in a new folder. `run.ps1` was not run again. No paragraph has more than 60 words.

Outcome of the first review: all three findings are fixed, and nothing new was found.

- `compare-times.cs` gave three times `True` in every run: six with `DOTNET_PROCESSOR_COUNT=2`, four held to two processors by Windows, one with 8 processors, and three with `DOTNET_PROCESSOR_COUNT=1`. The claim is now for two or more processors only.
- The new line about `IsCompleted` shows without a clock that the work is done when `RunAsync` returns.
- That ScOWL does not promise one client for several threads is said. The author's 400 questions were not repeated; the 1,000 runs of the first review agree with them.

Not tried: Linux, macOS, PostgreSQL and SQL Server.

## First review

Verdict: send back, for finding 1; the rest is minor. The program of the Solution is right, and one client is safe for several threads in what was tried.

By a separate agent, which did not write the recipe, 2026-12-29, on the files in the working tree after commit e2c92f3, not committed yet, against ScOWLy.ScOWL.Api 0.4.0-preview.1 on Windows, with SQLite and 8 processors: all cases pass, and lint has no findings. `run.sh`, and `run.ps1` in Windows PowerShell 5.1 and in PowerShell 7, gave the expected answers in new folders, and again in the same folders. No paragraph has more than 60 words. The cited links open.

1. Fixed. Moderate, items 4, 5: the case `less-time`, and "Together they took less time than one after another", do not hold on one processor. Tried with `compare-times.cs`, changed only to print the times, three runs each:
   - 8 processors: about 900 ms one by one, and 300 together.
   - `DOTNET_PROCESSOR_COUNT=2`: less each time; the closest was 982 and 670.
   - The program held to two processors by Windows: less each time; the closest was 759 and 643.
   - `DOTNET_PROCESSOR_COUNT=1`: once 734 and 853, so `False`.
   - Held to one processor: once 1,161 and 1,463, so `False`.

   With two processors, one measurement of each is a thin margin on a busy computer, and the case can then fail with nothing wrong. To satisfy, both of these:
   - Measure each way three times in turn, and compare the shortest times.
   - Say: "On a computer with one processor, there may be nothing to win." Give the case that condition in its claim: "On a computer with two processors or more".
2. Fixed. Minor, item 4: "`RunAsync` does its work before it returns" has no case, and the times only suggest it. It can be shown without a clock. Tried: `scowl.RunAsync(...).IsCompleted` is `True` as soon as the call returns, and `Task.Run(() => scowl.RunAsync(...)).IsCompleted` is `False`. To satisfy, print the first of these in `compare-times.cs`, as "The task is done when RunAsync returns: True". That line is the same on every computer.
3. Fixed. Minor, items 4, 5: "One client serves all the questions" is right here, but the library does not promise that one client may be used by several threads. Its documentation says only that a run is on the calling thread. To satisfy: "One client serves all the questions. That was tried by hand with 1,000 runs at once, and every answer was right."

Checked and right:

- One client for several threads: 1,000 runs through `Task.Run`, three questions and `describe` mixed, up to 32 threads, twice. No exit code, answer or message differed from the same runs made one by one. In the source of this version, the client keeps only its list of commands, and each run has its own outputs and its own connection.
- The comparison is not decided by the order: with the side-by-side part first, it was still the shorter, 566 ms and 1,167.
- `Parallel.ForEachAsync` with `MaxDegreeOfParallelism = 3` ran exactly three at once. The recipe can say that it was tried by hand.
- A wrong question gives a message and exit code 1, and the others are answered in the order of the files.
- The C# reads well: short, no nesting, and comments only for why.
- The recipes in See Also have what is said of them.

Things to know, and no findings: a message does not name the file of the question, so it cannot be matched when the two outputs are kept apart. On a web page, each visitor starts all the questions, so three questions and ten visitors are thirty at once.

Not tried: Linux, macOS, PostgreSQL and SQL Server.
