<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: connect-to-sql-server

Verdict: revise

First review, by a separate agent, which did not write the recipe, 2026-12-27, against ScOWL ebfcbc8 on Windows, with a throwaway SQL Server 2022 of ScOWL-Nest: 8 of 8 cases pass, and lint has no findings. `run.sh` and `run.ps1`, with `localhost` replaced by the address of the test server, gave the printed answer in new folders, and `shop.sql` ran again on the same server without an error. Each paragraph of the Discussion was also tried beyond the cases, with ODBC drivers 17 and 18.

These hold: driver 18 is taken when both are installed; `shop_reader` is refused `INSERT`, `UPDATE`, `DELETE`, `CREATE TABLE` and `DROP TABLE`; `SCOWL_CONNECTION` works for `check` and `ask`; `sqlcmd` asks for the password; the same question with `hill bikes` finds nothing in SQLite.

Not tried: Linux, macOS, a server at `localhost`, a server with a trusted certificate, a Windows login that works, a computer without a driver, and typing a password at a real terminal prompt.

1. Major, items 4, 5, security: "leave it out and give the server a certificate that your computer trusts" is not enough with driver 17, which the recipe also allows. With driver 17 and no `TrustServerCertificate`, `scowl check` connects to the test server, whose certificate is not trusted, with exit code 0. `sqlcmd` on driver 17 shows that such a connection is not encrypted. With `Encrypt=yes` added, driver 17 refuses the server. To satisfy, say this and add a case for each half: "Driver 17 does not check the certificate unless you add `Encrypt=yes`. Without that, it connects, and the connection may not be encrypted. Add it for a server that matters."

2. Major, items 4, 5, security: "set the variable `SCOWL_CONNECTION` to the whole string" does not keep the password out of the shell's history, which is one of the two dangers the paragraph names. Typing the assignment puts the password in the history too. There is also no case for the variable. To satisfy, add a case (a small script as a fixture can set it) and write: "For a real one, put the whole string in the variable `SCOWL_CONNECTION` and leave out `--connection`. Do not type the string into the command that sets the variable, or it stays in the history too. In `sh`, `IFS= read -r SCOWL_CONNECTION` waits for you to paste it; then `export SCOWL_CONNECTION`." The `sh` lines were tried with the string from a file, not typed.

3. Major, items 1, 5: "With a database of your own, you need only the last command" is false for the Problem, which asks for a login that can only read. The last command needs that login to exist, and only `shop.sql` makes one. To satisfy: "With a database of your own, you need the last command, your own ontology files, and a login that can only read. The last lines of `shop.sql` show how an administrator makes one: `CREATE LOGIN`, `CREATE USER` in your database, and the role `db_datareader`. Choose your own password; the one here is printed in this book."

4. Minor, items 4, 5: "The other commands take the same options" is false. `scowl describe` answers `unknown option '--database'. It takes --ontology.`, exit code 2. To satisfy: "`scowl ask` takes the same options, and a question too, here with `--query`."

5. Minor, item 5: "Look for `Invalid connection string attribute` in the message" follows both `Password` and `True`, but fits only `Password`. `True` gives `Invalid value specified for connection string attribute 'TrustServerCertificate'`, and says nothing of a login. To satisfy: "For `Password`, the message says that the login failed, and also `Invalid connection string attribute`: look for that part. For `True`, it names `TrustServerCertificate`."

6. Minor, items 4, 5: "In most SQL Server databases" has no case and no source. The case proves one database, with the collation `SQL_Latin1_General_CP1_CI_AS`. To satisfy: "In this one `hill bikes` finds `Hill Bikes`, which SQLite would not."

7. Minor, item 5: "The login then opens its default database, and `scowl check` reports every column as missing" depends on that database. It is `master` here; a login whose default is the right database has no problem. To satisfy: "The login then opens its default database, here `master`, which has none of these tables, so `scowl check` reports every column as missing."

8. Minor, item 6: `-C` and `-b` of `sqlcmd` are not explained, and `-C` is the same trust that the text warns about. To satisfy: "`-C` trusts the server's certificate without checking it, and `-b` stops at an error."

9. Minor, item 8: a real password can contain a semicolon, which ends the part early. `PWD=Change;Me-1` gave `Invalid connection string attribute` and an error about the certificate, which misleads. Braces are accepted: `PWD={Change-Me-1}` connects. No password with a semicolon was tried in braces. To satisfy, with a case: "Put braces around a password that contains a semicolon: `PWD={...}`."
