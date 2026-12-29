<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: check-the-data-in-csharp

## Second review

Verdict: accept

By the same separate agent, which did not write the recipe, 2026-12-29, on the changed files in the working tree after commit e2c92f3, not committed yet, against ScOWLy.ScOWL.Api 0.4.0-preview.1 on Windows, with SQLite: all cases pass, the new ones included, and lint has no findings. `run.sh` gave the expected answers in a new folder. `run.ps1` was not run again. No paragraph has more than 60 words.

Outcome of the first review: all four findings are fixed, and nothing new was found.

- A folder that does not exist, and a start from another folder, now give "There are no checks in ..." and exit code 2.
- With one check that finds something and one that cannot be asked, the exit code is 2, and both are printed, as the recipe says.
- The sentences on a renamed table and on the folder of a schedule are true. `ToLine` reads well.

Not tried: Linux, macOS, PostgreSQL, SQL Server, and a real schedule.

## First review

Verdict: send back, for finding 1; the rest is minor. The two checks are right, and so is the count.

By a separate agent, which did not write the recipe, 2026-12-29, on the files in the working tree after commit e2c92f3, not committed yet, against ScOWLy.ScOWL.Api 0.4.0-preview.1 on Windows, with SQLite: all cases pass, and lint has no findings. `run.sh`, and `run.ps1` in Windows PowerShell 5.1 and in PowerShell 7, gave the expected answers in new folders, and again in the same folders. No paragraph has more than 60 words. The cited links were opened, except <<sparql11>> and <<sqlite-cli>>, which opened earlier the same day.

1. Fixed. Moderate, items 1, 5: when the folder `checks` is not there, the program ends with an unhandled `DirectoryNotFoundException`, a page of text and an exit code of .NET's own (-532462766 in PowerShell), and not 2. This is what a nightly run is likely to meet first. All paths in the program are relative, and a program that is run on a schedule often starts in another folder. The recipe does not say so. Tried from another folder, and with the name `cheks`. To satisfy:
   - In the program, look first: `string[] checkFiles = Directory.Exists(folder) ? Directory.GetFiles(folder, "*.rq").Order(StringComparer.Ordinal).ToArray() : [];`. The message and exit code 2 that are there already then serve both.
   - Add a case with a folder that does not exist.
   - Add to the Discussion: "The program looks for `checks`, `ontology` and `shop.db` in the folder where it is started. Set that folder in the schedule."
2. Fixed. Minor, item 5: "A renamed table does that to every check at once" is not true of every check. Tried, with `Store` renamed: `order-without-store` is `NOT ASKED`, and `total-below-zero` is still `good`. To satisfy: "A renamed table does that to every check that needs it."
3. Fixed. Minor, item 5: "1 when a check found something" leaves out what happens when one check finds something and another cannot be asked. Tried: the exit code is 2, and the mistakes are printed too. To satisfy, add after "Keep 1 and 2 apart": "With both, the exit code is 2, so read what was printed." Add a case, or say that it was tried by hand.
4. Fixed. Minor, C# that reads like clear prose: in `ToLine`, `value => value.Value.GetProperty("value").GetString()` has three things called value. To satisfy, name it for what it is: `binding.EnumerateObject().Select(variable => variable.Value.GetProperty("value").GetString())`.

Checked and right:

- Orders without a store, and with a store that is not in the table, are both found.
- 3,000 mistakes are counted as 3,000, and three are shown: `scowl ask` does not shorten the list by itself.
- A database file that is not there gives `NOT ASKED` and exit code 2, and no empty file is made. An empty `.rq` file does the same.
- A total of -5 in a text column was found too.
- `scowl ask` ends with exit code 0 when there are no answers, and a check with `COUNT` is always wrong.
- An argument names another folder with checks.
- The recipes in See Also have what is said of them.

Things to know, and no findings: `run.sh` and `run.ps1` end with exit code 0 also when a check is wrong, so a schedule must start the program itself. An order without a total is good for `total-below-zero`. A missing value leaves no gap in a line, so "order, total" can look like "order, store".

Not tried: Linux, macOS, PostgreSQL, SQL Server, and a real schedule.
