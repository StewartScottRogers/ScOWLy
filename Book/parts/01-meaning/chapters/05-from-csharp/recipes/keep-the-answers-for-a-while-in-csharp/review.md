<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: keep-the-answers-for-a-while-in-csharp

## Second review

Verdict: send back, for one sentence, finding 6. The program and the rest are right. The writer has since put in both sentences, in the words that the finding proposes. With that, accept.

By the same separate agent, which did not write the recipe, 2026-12-29, on the changed files in the working tree after commit 6c69af7, not committed yet, against ScOWLy.ScOWL.Api 0.4.0-preview.1 and `scowl` 0.4.0-preview.1 on Windows, with SQLite 3.55.0: all cases pass, the new ones included, and lint has no findings. `run.sh`, and `run.ps1` in Windows PowerShell 5.1 and then in PowerShell 7, gave the expected answers in new folders, and again in the same folders. No paragraph has more than 60 words.

Outcome of the first review: findings 1, 2, 4 and 5 are fixed. Finding 3 is fixed for the most part, and what is left is finding 6.

6. Minor, item 5: "so two copies can run at once" is not always true. Tried on the changed program, 16 times two copies with 0 minutes and 60,000 answers: 31 of the 32 gave all the answers, and one ended with an `UnauthorizedAccessException`, with no answers. The exception is probably from putting both files in place at the same moment. Its new file stays behind. The first review had 16 of 16 with the same change, which was too few to see it.

   To satisfy, replace "so two copies can run at once. They can both ask. That was tried by hand, on Windows." with: "so two copies do not write in the same file. They can both ask. On Windows, one can still end with an exception, if both put their file in place at the same moment: 1 of 32 did, tried by hand." After the paragraph on `answers.csv` held open, add: "Its new file then stays behind, and you can delete it."

Tried again on the changed program, and right:

- With `answers.csv` a week ahead of the clock, the database is asked, with 0 minutes and without an argument. The next run uses the file.
- After the whole Solution, the last command alone says "From the file".
- An ontology file that was added is noticed. One that was taken away is not, as the recipe says.
- With `answers.csv` held open by another program, the program ends with an exception.

Not tried: Linux, macOS, PostgreSQL and SQL Server.

## First review

Verdict: send back, for findings 1 to 3.

By a separate agent, which did not write the recipe, 2026-12-29, on the files in the working tree after commit 6c69af7, not committed yet, against ScOWLy.ScOWL.Api 0.4.0-preview.1 and `scowl` 0.4.0-preview.1 on Windows, with SQLite 3.55.0: all cases pass, and lint has no findings. `run.sh`, and `run.ps1` in Windows PowerShell 5.1 and then in PowerShell 7, ran without errors in new folders beside a copy of `ask-sometimes.cs`, and again in the same folders; see finding 5. No paragraph has more than 60 words. The cited links open.

1. Fixed. Moderate, items 4, 5: "0 asks each time" is false when the time of `answers.csv` is ahead of the clock, and "Within ten minutes" is then false too. That happens when the clock is set back, or when the file comes from another computer. Tried, with the file a week ahead and a new order in the database: the old answers, "From the file", exit code 0, also with 0 minutes. It stays so until the clock has caught up.

   To satisfy, in `AreAnswersUsable`: `TimeSpan age = DateTime.UtcNow - answeredAt;` and `bool areYoung = age >= TimeSpan.Zero && age < longestAge;`. Tried: the database is asked, and the next run uses the file. Add: "If the time of the file is in the future, because a clock was changed, the program asks again." `fixture-times:` can give an `answers.csv` a time far ahead for a case.
2. Fixed. Moderate, items 4, 5: "The program also asks again when the question or an ontology file is newer than the answers" is false for a file in a folder below `ontology`. `scowl` reads those, and the program does not look at them. Tried, with `ontology/more/tables.ttl` changed after the answers: "From the file".

   To satisfy: `Directory.GetFiles(ontologyFolder, "*", SearchOption.AllDirectories)`. Tried: the database is asked. Add a case with a file in a subfolder. Add too: "It does not notice a file that was taken away, or one put there with an older date. Delete `answers.csv` then." An added file with an older date was tried, and it is not noticed; a file taken away was not tried, and follows from the program.
3. Fixed for the most part; see finding 6. Moderate, items 4, 5: two copies at once fail often, with an exception and no answers, and the recipe says only that this was not tried. Tried, 8 times two copies with 0 minutes and 60,000 answers: 7 of the 16 ended with an `IOException`, because both write `answers.new`. As both use that one name, "neither reads half a file" is not shown either: one can put in place what the other is still writing, where the system allows it.

   To satisfy, give each copy its own file: `string newAnswersFile = $"answers.{Environment.ProcessId}.new";`. Tried: 16 of 16 gave all the answers. Replace the last two sentences of that paragraph with: "Each copy writes a new file of its own, with the number of its process in the name, so two copies can run at once. They can both ask. That was tried by hand, on Windows."
4. Fixed. Minor, item 5: on Windows, the program fails while another program holds `answers.csv` open. Tried, with a small Python program that holds it: `UnauthorizedAccessException`, no answers, although the database had given them, and `answers.new` stays behind. To satisfy, add: "On Windows, the program ends with an exception if another program holds `answers.csv` open when the new answers are ready. That was tried by hand."
5. Fixed. Minor, item 1: a reader who runs the whole Solution again never sees the file used. The commands write `sums.rq` anew, so it is newer than the answers, and the program says "From the database" each time. Tried with `run.sh` and `run.ps1`. To satisfy, add: "To see the file used, run only the last command again. The others write the question anew, and the program then asks again."

Checked and right:

- Within ten minutes, the answers come from the file, and a new order is not in them.
- If the question fails, the exit code is 1, nothing is on standard output, and the old answers stay in their file.
- Without `answers.csv`, the database is asked.
- The C# reads clearly.
- What is said of the linked recipes is true.

Things to know, and no findings: an `answers.csv` that somebody emptied or damaged is printed as it is, with exit code 0, until it is too old. An argument that is not a number ends the program with an exception.

Not tried: Linux, macOS, PostgreSQL and SQL Server.
