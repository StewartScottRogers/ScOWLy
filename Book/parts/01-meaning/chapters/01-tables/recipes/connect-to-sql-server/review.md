<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: connect-to-sql-server

Verdict: accept

Second review, by the same separate agent, which did not write the recipe, 2026-12-27, against ScOWL ebfcbc8 on Windows, with a throwaway SQL Server 2022 of ScOWL-Nest: 12 of 12 cases pass, and lint has no findings. All nine findings of the first review are fixed.

The changed text was tried beyond the cases. A login made as the text describes, with a password that contains semicolons, connects with braces and fails without them, and is refused an `INSERT`. Driver 17 connects with it, and refuses the server once `Encrypt=yes` is added. In an interactive `bash`, fed from a file, `IFS= read -r SCOWL_CONNECTION` and `export` work, and the history holds neither the string nor the password. `sqlcmd -b` stops at an error, with exit code 1.

Not tried: Linux, macOS, a server at `localhost`, a server with a trusted certificate, a Windows login that works, a computer without a driver, and setting the variable in PowerShell. The scripts were run in the first review and not again; their commands are the same.

1. Minor, item 14, open: two paragraphs of the Discussion have about 72 words, and the limit is 60. To satisfy, start a new paragraph at "`scowl` never writes, but" and another at "Do not type the string into the command".

2. Minor, item 4, open: "Put braces around a password that contains a semicolon" is true, but the case `braces` uses a password without one. To satisfy, make the case use a login whose password has a semicolon, or keep the sentence and record in the editorial log that it was tried by hand.

## First review

Sent back, with 8 of 8 cases passing. `run.sh` and `run.ps1`, with `localhost` replaced by the address of the test server, gave the printed answer in new folders.

1. Major, items 4, 5, security: the advice to leave out `TrustServerCertificate` did not protect a reader with driver 17, which connects without checking the certificate, and without encryption. Fixed, with the cases `driver-17-does-not-check` and `driver-17-with-encrypt`.
2. Major, items 4, 5, security: typing the assignment of `SCOWL_CONNECTION` leaves the password in the history too, and the variable had no case. Fixed, with the case `variable`.
3. Major, items 1, 5: "you need only the last command" left out the login that can only read. Fixed: the text says what is needed, and where `shop.sql` shows it.
4. Minor, items 4, 5: "The other commands take the same options" was false for `describe`. Fixed: the text speaks only of `scowl ask`.
5. Minor, item 5: `Invalid connection string attribute` fits `Password` and not `True`. Fixed: each has its own message.
6. Minor, items 4, 5: "In most SQL Server databases" had no case. Fixed: "In this one".
7. Minor, item 5: the result of leaving out `Database` depends on the default database. Fixed: the text names `master`.
8. Minor, item 6: `-C` and `-b` of `sqlcmd` were not explained. Fixed.
9. Minor, item 8: nothing was said of a semicolon in a password. Fixed, with the case `braces`; see finding 2 above.

After the verdict, the writer split the two long paragraphs, as finding 1 of the second review asks, and recorded the hand test of a semicolon in `editorial/facts/check.md`, for finding 2. `schema: 3` became `schema: 4` (ADR-0006). Nothing else changed.
