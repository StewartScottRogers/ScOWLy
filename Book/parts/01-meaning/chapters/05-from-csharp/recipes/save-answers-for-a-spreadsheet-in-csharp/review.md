<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: save-answers-for-a-spreadsheet-in-csharp

## Second review

Verdict: accept

By the same separate agent, which did not write the recipe, 2026-12-28, at commit 2308913, against `ScOWLy.ScOWL.Api` 0.4.0-preview.1 on Windows, with SQLite, and Excel 16 for Windows with American settings: all cases pass, the two new ones included, and lint has no findings. No paragraph has more than 60 words.

Outcome of the first review: all six findings are fixed, and nothing new was found.

- `run.sh`, and `run.ps1` in Windows PowerShell 5.1 and in PowerShell 7, gave the same `stores.csv` in new folders, byte for byte, with the right ë. In `build.py`, only a script with a letter outside ASCII gets the mark, and this recipe has the only one.
- 45 awkward texts were read from a column that the ontology file calls a whole number. No formula among them ran. The 33 rows of the first review give the same file as before.
- 1234567890123456789 became 1234567890123450000 in Excel, and with `STR` it kept every digit.
- With `stores.csv` open in Excel, the program says so, ends with exit code 1, and leaves the older file as it was.

Two things to know, and no findings. The text `-Infinity` in a column that is called a number gets no tab, because .NET reads it as a number; Excel then shows `#NAME?`, and nothing runs. A `stores.csv` that is marked read-only still ends in an unhandled exception, which names the file.

Not tried: Linux, macOS, PostgreSQL, SQL Server, Excel with other settings or on a Mac, and other spreadsheet programs.

## First review

Verdict: send back, for findings 1 to 4; the rest is minor.

By a separate agent, which did not write the recipe, 2026-12-28, at commit 886b674, against `ScOWLy.ScOWL.Api` 0.4.0-preview.1 on Windows, with SQLite, and Excel 16 for Windows with American settings: all cases pass, and lint has no findings. `run.sh`, and `run.ps1` in PowerShell 7, gave the expected file in new folders. No paragraph has more than 60 words. The cited links open. The title fits the key.

1. Fixed. Moderate, items 4, 5: a formula can still run. The program trusts the datatype, and the datatype comes from the ontology file, not from the value. With `rr:datatype xsd:integer` on a text column, `scowl` hands out `=1+1` as an integer, it gets no tab, and Excel shows 2, as a formula. The same with `@SUM(1)`. So "does not run `=1+1`" depends on somebody else's file. To satisfy, look at the value too:

   ```csharp
   bool hasDatatype = cell.TryGetProperty("datatype", out _);
   bool isNumberOrDate = hasDatatype && value.Length > 0
       && (char.IsAsciiDigit(value[0]) || double.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out _));
   bool couldBeChanged = value.Length > 0 && !char.IsLetter(value[0]) && !isNumberOrDate;
   ```

   with `using System.Globalization;`. Tried: `=1+1` as an integer then stays a text in Excel. The solution and 33 awkward texts, numbers and dates give the same file as before. Add a case with such a datatype. In the Discussion: "A value that has a datatype and does not look like a number or a date gets the tab too, because the datatype is only what the ontology file says."
2. Fixed. Moderate, item 1: `run.ps1` gives a wrong file in Windows PowerShell 5.1, the one that comes with Windows. That version reads a script without a byte order mark in the old Windows letters, so `shop.sql` gets `ZoÃ«`, and so do the database and `stores.csv`. The recipe is about this very fault. It is the first recipe with such a letter in `run.ps1`; the fault is in `Book/build/build.py`, line 349. To satisfy: write `run.ps1` with `encoding="utf-8-sig"`, at least when it has a letter outside ASCII. Tried with the mark added: the right file in 5.1, and PowerShell 7 runs it too.
3. Fixed. Moderate, item 5: long whole numbers are changed, and nothing says so. Excel keeps 15 digits: 1234567890123456789 in a number column became 1234567890123450000 in the cell. The numbers of cards, parcels and accounts can be that long. To satisfy, add: "Excel keeps 15 digits of a number. For longer ones, write `(STR(?number) AS ?code)` in the question: the answer is then a text, and gets the tab." `STR` on a number was tried: the answer has no datatype. Say that the loss was tried by hand, or leave out the way around it.
4. Fixed. Moderate, item 1: when `stores.csv` is open in Excel, the program ends in an unhandled `IOException` with a stack trace. That is the usual state on the second run, because the reader has just looked at the first file. The older file is not harmed. To satisfy:

   ```csharp
   try
   {
       await File.WriteAllTextAsync(SpreadsheetFile, contents, utf8WithMark);
   }
   catch (IOException problem)
   {
       Console.Error.WriteLine($"{SpreadsheetFile} was not written. Is it open in Excel? {problem.Message}");
       return 1;
   }
   ```

   Tried with the file open in Excel: the message, exit code 1, and the older file as it was. In the Discussion: "Excel locks a file that it has open. The program then says so and ends with exit code 1. That was tried by hand."
5. Fixed. Minor, item 5: the paragraph on other countries leaves out that the protection is weaker there. A comma needs quotation marks and a semicolon gets none, so in a file read with semicolons, a text such as `A;=1+1` at the end of a line becomes two cells, and the second is a formula. Tried in Excel with the semicolon chosen by hand: it shows 2. To satisfy, add: "There, the tab protects less: a text such as `A;=1+1` is split at the semicolon, and its second half can run." The last sentence, "That was not tried", then belongs to the settings of such a computer.
6. Fixed. Minor, item 5: "A date has a datatype too, so it gets no tab, and Excel can read it as a date" holds for a day only. A day with a time, `2026-12-28T10:00:00`, stays a text in Excel, with a datatype and without. In SQLite, a date in a text column has no datatype either, and gets the tab. To satisfy: "A day in a date column has a datatype too, so it gets no tab, and Excel reads it as a date. A day with a time stays a text."

Checked and right, in Excel, by opening the files:

- The three problems are real: from the plain output, `0042` becomes 42, `=1+1` runs and shows 2, and the ë becomes two other letters. In `stores.csv`, all three are right, and -40.5 is a number.
- These texts keep every letter: `1-2`, `1E5`, `12345678901234567890`, `+49 30 123`, `@SUM(1)`, `-`, `#N/A`, a tab and a formula, a space and a 7, an equals sign of double width, an emoji, quotation marks, and `A,=1+1`.
- A line break inside a text stays in its cell, also with `=1+1` after it.
- `TRUE` and `MAR1` are changed, as the recipe says, and so are `May 2026` and `Jan-5`. `MATCH` does not find `0042` with a tab in front.
- A column that holds nothing keeps its name and its empty cells. A first column named `ID` does no harm. A name of a column cannot hold a comma or an equals sign, because SPARQL does not permit it.
- Addresses are written as they are. A text in a number column has no datatype, and gets the tab.
- The older file stays when the question is refused. The page on CSV injection says what the recipe says it does. Here, the tab was still there after Excel had saved the file once and opened it again.

Not tried: Linux, macOS, PostgreSQL, SQL Server, Excel with other settings or on a Mac, and other spreadsheet programs. Every Excel started for this review was ended with `Quit`.
