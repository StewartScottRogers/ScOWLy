<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: check-that-an-ontology-fits-a-database-in-csharp

## Second review

Verdict: accept, with one minor finding open

By the same separate agent, which did not write the recipe, 2026-12-28, at commit 1184cde, against `ScOWLy.ScOWL.Api` 0.4.0-preview.1 on Windows, with SQLite: all cases pass, and lint has no findings. `run.sh` and `run.ps1` gave the printed answer in new folders. No paragraph has more than 60 words.

Outcome of the first review: all three findings are fixed. The changed `start.cs` is the text that was tried then with a good database, a missing one, a renamed column, no links, a broken file and no folder. The two new cases are right, and <<connect-to-postgresql>> says what this recipe now says of it.

4. Open. Minor, items 5, 8, new with the changes: "This program ends with exit code 1 for the first and 2 for the second" now comes after four other subjects, so a reader cannot tell what the first and the second are. It also leaves out the files without links, which end with 2 as well. To satisfy: "This program ends with exit code 1 if a column is missing, and with 2 if the check could not be made or the files link no table. That is its own choice, and not one of ScOWL{apos}s."

Not tried: Linux, macOS, a PostgreSQL or SQL Server that answers, a database that is locked.

## First review

Verdict: send back

By a separate agent, which did not write the recipe, 2026-12-28, at commit 6adb1d3, against `ScOWLy.ScOWL.Api` 0.4.0-preview.1 on Windows, with SQLite: all cases pass, and lint has no findings. `run.sh` and `run.ps1` gave the printed answer in new folders. The expected outputs were worked out from the fixtures, and are right: five columns are linked. No paragraph has more than 60 words. The two cited links open.

What `check` really gives, called from C#:

| Tried | Exit code | Standard output | Standard error |
|---|---|---|---|
| every column there, or empty tables | 0 | `5 of 5 ...` | empty |
| a renamed column | 1 | `Missing: ...`, `4 of 5 ...` | empty |
| no database file, a folder, a text file | 1 | empty | a message |
| a broken ontology file, also with a renamed column | 1 | empty | a message |
| no ontology folder | 1 | empty | a message |
| a PostgreSQL server that is not there | 1 | empty | a message, after 2 seconds |
| an unknown option, or no `--connection` | 2 | empty | a message |
| ontology files without links | 0 | `0 of 0 ...` | empty |

No run gave text in both outputs, so the way the program tells the two meanings apart holds.

1. Fixed. Major, items 1, 5: the program says that the database fits when nothing was checked. If the folder has `meaning.ttl` and not `tables.ttl`, for example because it was not copied with the program, `check` finds `0 of 0` with exit code 0, and `start.cs` prints `The database fits the ontology. Starting.` The console recipe warns of this, and this one does not. To satisfy, take the folder as a second argument, and add a test before the one for exit code 1:

   ```csharp
   string ontologyFolder = args.Length > 1 ? args[1] : "ontology";
   ```

   ```csharp
   // Files that link no table pass the check, because there was nothing to look for.
   bool nothingWasChecked = check.StandardOutput.StartsWith("0 of 0 ", StringComparison.Ordinal);
   if (nothingWasChecked)
   {
       Console.WriteLine("Not started. The ontology files link no table.");
       return 2;
   }
   ```

   Use `ontologyFolder` after `--ontology`, and change the comment at the top: "A first argument is another database file, and a second one another ontology folder." Add a case with the fixture `no-links/meaning.ttl` (any class without a link) and `args: ["shop.db", "no-links"]`: exit code 2, `Not started. The ontology files link no table.` Say in the Discussion: "Files that link no table have nothing missing, and `check` ends with exit code 0. The program looks for `0 of 0`, and does not start." Tried with a good database, a missing one, a renamed column, no links, a broken file and no folder: each was right.
2. Fixed. Minor, item 5: "If the check could not be made, because the database is not there" gives one cause of several, and the advice to try again is wrong for the others. A broken or missing ontology file and a wrong option end in the same place, and will not be back in a minute. To satisfy: "If the check could not be made, the message is in `StandardError`. The database cannot be opened, or an ontology file is missing or broken." And: "A database that cannot be reached may be back in a minute, so there it can be right to try again. A broken file needs somebody to mend it. The message says which it is." With finding 1, add a case: `args: ["shop.db", "nowhere"]`, exit code 2, standard output `Not started. The check could not be made: scowl check: nowhere: no reader for '' files. Supported formats: Turtle (.ttl), RDF/XML (.rdf .owl).`
3. Fixed. Minor, item 5: "The database has changed" is not the only reason for a missing column on a server. `Book/editorial/facts/check.md` has it that PostgreSQL reports a table as missing when the login may not read it. To satisfy, after "A missing column needs somebody to change the files": "On PostgreSQL, a table that the login may not read is reported as missing too; see <<connect-to-postgresql>>."

Checked and right: an empty table passes; a link with a wrong template is what the linked recipe is about, and it says that `check` does not find it; `SCOWL_CONNECTION` works, also when the program sets it itself, and `--connection` wins over it.

Not tried: Linux, macOS, a PostgreSQL or SQL Server that answers, a database that is locked.

## Move to ScOWL 0.4.0-preview.5

2026-12-31, by the writer, not reviewed separately. An ontology folder that is not there now gives "There is no file or folder called nowhere." The case `no-files` expects it; the prose did not quote the old message. All cases pass on Windows with SQLite.

## Move to ScOWL 0.4.0-preview.8

Verdict: accept, with minor findings, fixed by the reviewer

By the ScOWLy Reviewer, which did not write the change, 2027-01-01, against ScOWL 0.4.0-preview.8 on Windows, with SQLite: all cases pass. Linux and macOS were not tried.

1. Moderate, item 5: "Exit code 1 has two meanings" and "its name is in `StandardOutput` if a column is missing" left out the columns of texts that `check` now reports. Fixed in the text, in the message of `start.cs` ("The database does not fit:") and with the case `texts`.
