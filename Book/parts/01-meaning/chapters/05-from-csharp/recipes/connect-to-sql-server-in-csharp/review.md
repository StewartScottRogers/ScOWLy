<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: connect-to-sql-server-in-csharp

## Second review

Verdict: send back, for one sentence; nothing else is open.

By the same separate agent, which did not write the recipe, 2026-12-28, at commit 0caff8a, against `ScOWLy.ScOWL.Api` 0.4.0-preview.1 on Windows, with SQL Server 2022 and ODBC driver 18: all cases pass, and lint has no findings. `run.sh`, and `run.ps1` in PowerShell 7, gave the printed answer in new folders, with only the server's address changed. No paragraph has more than 60 words.

Outcome of the first review: all eight findings are fixed.

New:

1. Minor, items 3, 5: `shop.sql` now also makes a second login, `bikes_braces`, and a view, `Caller`. Both are in the printed Solution, and only the checked claims use them. The Discussion still says that the script makes "a small database and a login", so a reader gets a login with a password printed in this book, and is not told. To satisfy, add to that paragraph: "It also makes a login `bikes_braces` and a view `Caller`, which only the checked claims below use."

Checked again and right: the 15 awkward passwords all work now, `{ab}` included. `Application Name` with a semicolon and a brace, in braces of its own, or empty does no harm to the connection. `Encrypt=Strict` still does not fall back to less. An empty password is a failed login, with exit code 1. A string that cannot be read gives the new message and exit code 2, without the password.

Not tried: Linux, macOS, a computer with only driver 17, a server with a trusted certificate, a server that supports `Encrypt=Strict`, and typing into `Read-Host` by hand.

## First review

Verdict: send back, for findings 1, 2 and 3; the rest is minor.

By a separate agent, which did not write the recipe, 2026-12-28, at commit 42f3fd9, against `ScOWLy.ScOWL.Api` 0.4.0-preview.1 on Windows, with SQL Server 2022 and ODBC driver 18: all cases pass, and lint has no findings. Driver 17 was tried by naming it in the string of `own-variable.cs`. `run.sh`, and `run.ps1` in Windows PowerShell 5.1, gave the printed answer in new folders, with only the server's address changed. No paragraph has more than 60 words. The cited links open.

1. Fixed. Moderate, items 1, 5: a password that starts and ends with a brace does not work. `DbConnectionStringBuilder` takes `{ab}` as already written for ODBC and leaves it so, and the login fails. SqlClient logs in with the same string. So "it writes one with braces where ODBC needs them" is not always true. To satisfy, always write the braces:

   ```csharp
   case "password" or "pwd":
       // Always in braces: the builder would take a password such as {ab} for one that has them already.
       odbcSettings["PWD"] = "{" + value.Replace("}", "}}") + "}";
       break;
   ```

   Tried with 15 awkward passwords in strings written by SqlClient's own builder: with the recipe's line, 14 work; with this one, all 15. Add to the Discussion: "For the password, the program always writes them, because one that has braces of its own would be misread."
2. Fixed. Moderate, items 4, 5: "settings that never change an answer" is false for `Application Name`, and so is the comment in the program. A view or a security rule in the database can use `APP_NAME()`. Tried with a view that returns it and `Application Name=Billing`: the answer was `big-orders`, the name of the program, and not `Billing`. To satisfy, do not drop it, since ODBC has the same setting: take `"applicationname"` out of the last list and add

   ```csharp
   case "applicationname":
       odbcSettings["APP"] = value;
       break;
   ```

   Tried: the answer is then `Billing`. The other names in the list only concern the pool, several results at once, the time to connect, and what the connection object shows afterwards.
3. Fixed. Moderate, items 1, 8: the advice for a real password is for `sh` only. Many readers of this recipe use Windows, for which the book itself makes a `run.ps1`, and PowerShell has neither `export` nor this `read`. To satisfy, add: "In PowerShell, `$env:ConnectionStrings__Shop = Read-Host` waits in the same way. In both, the string is seen on the screen while you paste it." Tried with the PostgreSQL recipe in PowerShell 7 and Windows PowerShell 5.1, with a quoted password that has a semicolon, given through a pipe and not by hand; the `sh` lines work too.
4. Fixed. Minor, item 5: "Leave it out for a server that matters. You then know that you reached the right one" is not true if the string has `Encrypt=False`. Without `TrustServerCertificate` and with `Encrypt=False`, the program connected to this server, whose certificate this computer does not trust, with exit code 0; `Encrypt=no` did the same with driver 17. To satisfy: "Leave it out for a server that matters, and do not have `Encrypt=False` in the string. You then know that you reached the right one."
5. Fixed. Minor, item 5: "Since version 4.0, SqlClient encrypts the connection" does not say which SqlClient. It is true of `Microsoft.Data.SqlClient`. The older `System.Data.SqlClient` has versions above 4.0 too, and does not: 4.9.0 opened a connection to this server without `TrustServerCertificate`, and with `Encrypt=True` it refused. A reader with that library has a string that works there and is refused here. To satisfy: "Since version 4.0, `Microsoft.Data.SqlClient` encrypts the connection unless the string says otherwise, and so does driver 18. The older `System.Data.SqlClient` and driver 17 do not."
6. Fixed. Minor, item 5: "about 15 seconds" is not what a plain server name gives. For an address that does not answer, the program took 37 s, and the message was about named pipes; with `tcp:` before the address, 16 s. To satisfy: "from about 15 to 40 seconds when this was tried by hand".
7. Fixed. Minor, items 5, 12: a string that cannot be read, such as one with a quote that is not closed, ends in an unhandled `ArgumentException` and a stack trace. The exception does not contain the password. To satisfy, also catch `ArgumentException` around `ToOdbc`, print "The variable ConnectionStrings__Shop is not a connection string.", return 2, and add a case. The same change was tried in the PostgreSQL program, and works.
8. Fixed. Minor, items 4, 5: "The message has its name, and not its value" is true, but the name can be a part of the password. `Password=Sec;ret77=5` without quotes gives "does not know the setting 'ret77'". To satisfy, add to the paragraph on quotes: "Without the quotes, the rest of the password is read as the name of a setting, and the message shows it."

The findings on ADR-0010 and `Book/build/` are in the review of `connect-to-postgresql-in-csharp`, numbers 5 to 7.

Checked and right: the names `User`, `UID`, `Data Source` and `Initial Catalog`, odd capitals, spaces around a name, and `tcp:` before a server. `Encrypt=Strict` reaches the driver as it is: driver 17 refuses the value, and driver 18 tries it and fails against this server; neither falls back to less. Driver 17 without `Encrypt` connects without refusing the certificate, and with `Encrypt=yes` refuses it. Without `Database`, the message is "Invalid object name 'Orders'", with exit code 1; the console recipe explains why. `Integrated Security`, `Authentication`, `Application Intent` and `Command Timeout` are refused by name. `ConnectionStrings__Shop` is what `GetConnectionString("Shop")` reads. The time keeps its zone, its JSON has no datatype, and `DateTimeOffset.Parse` reads it rightly.

Not tried: Linux, macOS, a computer with only driver 17, a server with a trusted certificate, a server that supports `Encrypt=Strict`.
