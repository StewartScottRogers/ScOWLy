<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: connect-to-postgresql-in-csharp

## Second review

Verdict: send back, for finding 1. Both new findings are small, and are changes of the prose only.

By the same separate agent, which did not write the recipe, 2026-12-28, at commit 0caff8a, against `ScOWLy.ScOWL.Api` 0.4.0-preview.1 on Windows, with PostgreSQL 18: all cases pass, and lint has no findings. `run.sh`, and `run.ps1` in Windows PowerShell 5.1, gave the printed answer in new folders, with only the server's address changed.

Outcome of the first review: all seven findings are fixed, those on ADR-0010 and the build included. Number 6 was checked by reading `build.py`: no recipe has both a variable and a seed.

New:

1. Moderate, items 1, 5: "Add such a name to the list if your string has it" fails for a reader who adds the name as the sentence writes it. The list is now compared in small letters and without spaces. With `"Timeout", "Include Error Detail"` added, both are still refused, with exit code 1; with `"timeout", "includeerrordetail"` both work. The sentence came from the first review, which did not say this. To satisfy: "Add such a name to the list if your string has it, in small letters and without spaces, such as `includeerrordetail`."
2. Minor, item 14: the paragraph that starts with "`WithoutPoolSettings` takes out" has 66 words. To satisfy, start a new paragraph at "`DbConnectionStringBuilder` is part of .NET."

Checked again and right: `MAXPOOLSIZE`, `Min Pool Size` and `Connection Pruning Interval` are taken out, and `Search Path` is still refused; an address gives the new message and exit code 2; the 15 awkward passwords all still work.

Not tried: Linux, macOS, an encrypted PostgreSQL server, and typing into `Read-Host` by hand.

## First review

Verdict: send back, for findings 1 and 2; the rest is minor.

By a separate agent, which did not write the recipe, 2026-12-28, at commit 42f3fd9, against `ScOWLy.ScOWL.Api` 0.4.0-preview.1 on Windows, with PostgreSQL 18: all cases pass, and lint has no findings. `run.sh`, and `run.ps1` in PowerShell 7, gave the printed answer in new folders, with only the server's address changed. No paragraph has more than 60 words. The cited links open.

1. Fixed. Moderate, items 1, 5: pool settings that Npgsql takes are left in, and the program then fails. Npgsql 9 also takes `MaxPoolSize`, `MinPoolSize`, `ConnectionIdleLifetime`, `ConnectionLifetime` and `ConnectionPruningInterval`, without spaces. With `MaxPoolSize=5` in the string: exit code 1, "ScOWL does not know the PostgreSQL setting 'maxpoolsize'". So "takes out those that only say how connections are kept and used again" is not true for them. To satisfy, compare names in small letters and without spaces, as the SQL Server recipe does:

   ```csharp
   string[] poolSettings =
   [
       "pooling", "minimumpoolsize", "minpoolsize", "maximumpoolsize", "maxpoolsize",
       "connectionidlelifetime", "connectionpruninginterval", "connectionlifetime",
   ];

   var settings = new DbConnectionStringBuilder { ConnectionString = connectionString };
   foreach (string name in settings.Keys.Cast<string>().ToArray())
   {
       if (poolSettings.Contains(name.ToLowerInvariant().Replace(" ", "")))
       {
           settings.Remove(name);
       }
   }
   ```

   Tried: both spellings work, and `Search Path` is still refused. Put `MaxPoolSize` in the string of one case. Also say what to do with common settings that are refused: `Timeout`, `Application Name` and `Include Error Detail` were tried. Suggested: "`scowl` also refuses `Timeout` and `Include Error Detail`, which cannot change an answer. Add such a name to the list if your string has it."
2. Fixed. Moderate, items 1, 8: the advice for a real password is for `sh` only. Many readers of a C# recipe use Windows, for which the book itself makes a `run.ps1`, and PowerShell has neither `export` nor this `read`. To satisfy, add: "In PowerShell, `$env:ConnectionStrings__Shop = Read-Host` waits in the same way. In both, the string is seen on the screen while you paste it." Tried in PowerShell 7 and Windows PowerShell 5.1, with a quoted password that has a semicolon, given through a pipe and not by hand: the right answer. The `sh` lines were tried the same way, and work.
3. Fixed. Minor, items 5, 12: a string that cannot be read ends in an unhandled `ArgumentException` and a stack trace, not in a message and exit code 2. An address, `postgresql://...`, does this, and the Discussion invites it: "The variable can have an address too" can be read as either variable. The exception does not contain the password. To satisfy, catch `ArgumentException` around `WithoutPoolSettings`, print "The variable ConnectionStrings__Shop is not a connection string.", return 2, add a case, and write "`SCOWL_CONNECTION` can have an address too". Tried: works.
4. Fixed. Minor, item 5: a password with a semicolon and no quotes puts a part of the password in the message. `Password=Change;Me-1;Port=15432` gives "does not know the PostgreSQL setting 'me-1;port'". Only the wrong-password message is claimed to be free of the password, so nothing written is false, but a reader who logs standard error should know. To satisfy, add after the sentence on quotes: "Without the quotes, the rest of the password is read as the name of a setting, and the message shows it."

ADR-0010 and the change to the build:

5. Fixed. Minor: the number is ambiguous. In `Book/build/build.py`, "ADR-0010" already means Surly's record on NuGet packages (lines 47 and 558), and the new line 185 means this one. `Book/AI.md` says that a number is Surly's unless it says otherwise. To satisfy, write "ADR-0010 here" in `env_lines_sh` and in `Book/build/README.md`.
6. Fixed. Minor: `run.sh` sets the variables after the `seed:` lines, and `run.ps1` before them. A seed command would then see them on Windows only. No recipe has a variable and a seed today. Found by reading, not by a run. To satisfy, in `build.py` move `ps += env_lines_ps(...)` to directly before the solution command, in both branches (with servers and without).
7. Fixed. Minor: the ADR has the date 2026-12-29, and the commit is from 2026-12-28. Decision 2 also speaks of "a real password" for every recipe with a variable, though a variable need not hold one. To satisfy, correct the date and write "When a variable holds a password, the recipe says that ...".

The rest of the ADR is right: only these two recipes have `env:` on their solution, and by reading, `$`, backticks and quotes are escaped for both shells.

Checked and right: 15 awkward passwords, among them quotes, braces, equals signs, spaces at both ends, letters outside ASCII and the word `True`, in strings written by Npgsql's own builder; Npgsql and the program's function both logged in with each. Odd capitals work. `Allow` and `VerifyCA` are refused, and `Require` and `VerifyFull` are accepted as settings; this server does not encrypt, and both then refuse it. Without `Database`, the login's name is used, as Npgsql does. Dropping the listed pool settings cannot change an answer. `ConnectionStrings__Shop` is what `GetConnectionString("Shop")` reads. The Universal Time claim and `AssumeUniversal` are right; without it, the time is read as local.

Not tried: Linux, macOS, an encrypted PostgreSQL server.
