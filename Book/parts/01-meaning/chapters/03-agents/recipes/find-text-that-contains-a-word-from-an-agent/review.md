<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: find-text-that-contains-a-word-from-an-agent

## Move to ScOWL 0.4.0-preview.7

Verdict: accept

By ScOWLy Reviewer, which did not write the change, 2027-01-01, on the working tree, against ScOWL 0.4.0-preview.7 on Windows with SQLite: all cases pass, and lint has no findings. The program now reads every text block of a result, since warnings come in a second one.

Not tried: Linux, macOS. The programs were read for platform differences and none was found.

## Second review

Verdict: accept

By the same separate agent, which did not write the recipe, 2026-12-28, at commit d746929, against ScOWL ae5851e on Windows, with SQLite: 11 of 11 cases pass, and lint has no findings. `run.sh` and `run.ps1` gave the printed answer in new folders. The new expected outputs were worked out from the fixtures, and are right. No paragraph has more than 60 words.

`find.cs` was also run with a product named `Two`, line break, `lines`: that word was found exactly, and `two`, line break, `LINES` was found inside the name. With no database it printed the error and ended with exit code 1.

Two minor findings are open:

1. Minor, item 5: the page shows the case `line-break` wrongly. In the built page the line break in the command appears as a space, so the reader sees `dotnet run find.cs -- "Bicycle Lamp"` with the result `Exactly: nothing name`. That command, typed as shown, prints `Exactly: found`. To satisfy, claim: "A line break in the word gives no error. The word here is Bicycle, a line break, and Lamp; this table shows the line break as a space."
2. Minor, item 8: since the paragraph was split, "The program puts a backslash before each one" begins a paragraph without saying what "one" is. To satisfy: "The program puts a backslash before each quotation mark, and one before each backslash." In `find.cs`, the comment "A backslash before its own keeps them from ending it there" has the same fault. To satisfy: "A backslash before each quotation mark in the word keeps it from ending the text."

Not tried in this review: Linux, macOS, PostgreSQL, SQL Server, a real AI program.

Outcome of the first review: all five findings are fixed.

After the verdict, the writer made the changes that the open findings ask for. Nothing else changed.

## First review

Verdict: send back

By a separate agent, which did not write the recipe, 2026-12-28, against ScOWL ae5851e (0.2.0) on Windows, with SQLite: 8 of 8 cases pass, and lint has no findings. `run.sh` and `run.ps1` gave the printed answer in new folders. The expected outputs were worked out from the fixtures and agree.

`find.cs` was also given a backslash, a backslash before a quotation mark, a backslash at the end, `\u0022` in place of a quotation mark, and `École`, `éclair`, `İstanbul` and `ΔΟΣ`. All were right: none could change the question, and names with capitals outside English were found.

Not tried: Linux, macOS, PostgreSQL, SQL Server, a real AI program.

1. Major, items 1, 5: an error is reported as "nothing found". `RowsOf` drops the first line, and an error has only one. With `shop.db` missing, `find.cs` prints `Exactly: 0 found`, says nothing of the error, and ends with exit code 0. To satisfy, with finding 3: after the first question,

   ```csharp
   if (exact.IsError == true)
   {
       Console.Write(TextOf(exact));
       return 1;
   }
   ```

   End the second part with `return inside.IsError == true ? 1 : 0;` and the program with `return 0;`. Say in the Discussion: "The program looks at the mark on the result first. An error is not the same as no answers."
2. Major, items 1, 4: the Problem says "whatever a person types", but a line break in the word makes the question an error, which finding 1 then hides. A product named `Two`, line break, `lines` was reported as `Exactly: 0 found`. To satisfy: add `.Replace("\n", "\\n").Replace("\r", "\\r")` to the line that makes `word`, say so in its comment and in the Discussion, and add a case: `args: ["Bicycle\nLamp"]`, which with this change prints `Exactly: nothing` and then `name` (in the wording of finding 3), exit code 0. Look at the built page: the line break is then in the table of claims.
3. Major, item 5: the count is a count of lines. With 250 names that match, the program prints `Inside a name: 201 found`, because it counts the message that there are more. A name with a line break counts twice. To satisfy: do not count. Print `Exactly: found` or `Exactly: nothing`, then the text of the second answer, which holds the message. In place of `RowsOf`:

   ```csharp
   // The first line has the names of the columns, and each answer comes below it.
   static bool HasAnswers(CallToolResult result) =>
       TextOf(result).Split('\n', StringSplitOptions.RemoveEmptyEntries).Length > 1;
   ```

   The expected outputs change with it. Add to the Discussion: "The tool gives at most 200 answers, and then a message that there are more; see <<get-answers-a-page-at-a-time-from-an-agent>>." The changes in findings 1 to 3 were tried together, with `Bicycle`, `Helmet`, `Tandem`, `26"`, the name with a line break, and no database: each was right, the last with exit code 1.
4. Minor, item 4: "`scowl-mcp` only reads, so such a question cannot change anything" has no case here. It is true: `DELETE WHERE` gave an error, "ScOWL only reads. It cannot change data." To satisfy: a case with that question, or a pointer to <<ask-a-database-by-meaning-from-an-agent>>, which has one.
5. Minor, item 5: an empty word is inside every name, so all products are listed. To satisfy: "An empty word is in every name, so do not ask with one."
