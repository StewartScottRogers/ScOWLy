<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: test-an-ontology-in-csharp

## Second review

Verdict: accept

By the same separate agent, which did not write the recipe, 2026-12-28, at commit 9f75764, against `ScOWLy.ScOWL.Api` 0.4.0-preview.1 on Windows, with SQLite: all cases pass, the new ones included, and lint has no findings. No paragraph has more than 60 words.

Outcome of the first review: all four findings are fixed, and nothing new was found.

- `run.sh`, and `run.ps1` in Windows PowerShell 5.1, gave the expected output in new folders.
- The three wrong answers without a value that passed before are now `WRONG`. The files with other line ends, with a byte order mark or without a last line end are still `right`.
- Known answers without a question end with exit code 2, and all such files are named.
- One address for two orders, and the wrong class for the orders, are now `WRONG`. Without `?order` in the question, the first of them does pass, as the Discussion says.

Two things to know, and no findings. An extra empty line at the end of a known file is now `WRONG`, with "known, but not answered:" and nothing after it. The example still does not ask for the address of a store; the Discussion tells the reader to ask for every address that matters.

Not tried: Linux, macOS, PowerShell 7 for this version, PostgreSQL, SQL Server and a build server.

## First review

Verdict: send back, for findings 1 to 3; the rest is minor.

By a separate agent, which did not write the recipe, 2026-12-28, at commit 5af07f9, against `ScOWLy.ScOWL.Api` 0.4.0-preview.1 on Windows, with SQLite: all cases pass, and lint has no findings. `run.sh`, and `run.ps1` in Windows PowerShell 5.1 and in PowerShell 7, gave the expected output in new folders. No paragraph has more than 60 words. The cited links open. The title fits the key.

1. Fixed. Moderate, items 1, 5: wrong answers can pass as right. `ToLines` removes every empty line at the end, and in a question with one column an empty line is an answer without a value. Tried: the known file had no answers, `scowl` gave one answer with an empty text, and the program said `right`. The same with one answer from an `OPTIONAL` without a value, and with two empty answers after five others. To satisfy, remove only the last line end:

   ```csharp
   // Only the last line end goes, because an empty line can be an answer without a value.
   static string[] ToLines(string text)
   {
       string sameLineEnds = text.ReplaceLineEndings("\n");
       return (sameLineEnds.EndsWith('\n') ? sameLineEnds[..^1] : sameLineEnds).Split('\n');
   }
   ```

   Tried: all three are then `WRONG`, and the solution and the files with other line ends are still `right`. Add a case.
2. Fixed. Moderate, items 4, 5: "Otherwise, a mistake in a file name would look like success" says that the program finds such a mistake. It finds one only when the question is there and its answers are not, or when the folder has no questions at all. Beside one good test there were an `orphan.csv` without a question, a question saved as `typo.rp`, and a question in a folder inside. The program said `1 of 1 questions have the known answers`, with exit code 0. So a question that is renamed or deleted is a test that is gone, and nothing says so. To satisfy, after the check for no questions:

   ```csharp
   string[] answersWithoutQuestion = Directory
       .GetFiles(folder, "*.csv")
       .Where(knownFile => !File.Exists(Path.ChangeExtension(knownFile, ".rq")))
       .ToArray();
   if (answersWithoutQuestion.Length > 0)
   {
       Console.Error.WriteLine($"There is no question for {string.Join(", ", answersWithoutQuestion)}.");
       return 2;
   }
   ```

   Tried: exit code 2, and the name of the file. Add a case, and the sentence "Folders inside `known` are not read."
3. Fixed. Moderate, items 5, 13: the Discussion does not say what a passing test leaves open, and the example shows it. In `tables.ttl`, `order/{OrderID}` was changed to `order/{StoreID}`, so that two orders have one address. The program said `2 of 2 questions have the known answers`, with exit code 0. It said the same with `rr:class ex:Store` for the orders, and with another address for the stores. To satisfy, add: "The test sees only what the questions ask for. Ask at least once for every property, class and address that matters." Put `?order` in `big-orders.rq` and in its known answers too. Tried: the first mistake is then `WRONG`.
4. Fixed. Minor, item 5: the Discussion explains exit codes 0 and 1, and a folder without questions ends with 2. To satisfy, add: "and 2 when the folder has no questions".

Checked and right:

- Answers in another order, and a double answer that is missing from the known file, are `WRONG`, with the message for that.
- A `.csv` with Windows line ends, a byte order mark and no end to its last line is read rightly, and so is one in UTF-16 with its mark.
- Values with a comma, quotation marks, spaces at the ends and a line break are compared rightly. Only the kind of line break inside a value is not compared.
- An empty answer is `right` when the known file has only the line of names. A known file with nothing in it is `WRONG` when there is an answer.
- `scowl` gave 30000 answers whole, so nothing is cut off without `--most-answers`. That option gives a warning on standard error with exit code 0, but the program does not use it.
- A folder that does not exist ends in an exception and an exit code that is not 0, as the recipe says.
- With the wrong column, `scowl check` is content and the program is not.

Not tried: Linux, macOS, PostgreSQL, SQL Server and a build server.
