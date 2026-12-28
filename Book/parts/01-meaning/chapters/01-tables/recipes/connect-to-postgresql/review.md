<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: connect-to-postgresql

Verdict: accept

Second review, by the same separate agent, which did not write the recipe, 2026-12-27, against ScOWL f518cf9 on Windows, with a throwaway PostgreSQL 18.6 whose certificate it made itself: 18 of 18 cases pass, and lint has no findings. Six of the seven findings of the first review are fixed, and one is fixed but for its proof. No paragraph of the Discussion has more than 60 words.

`run.sh` and `run.ps1`, with `localhost` replaced by the address of the test server, gave the printed answer in new folders. The server already had the database, so setup can run twice. The case `no-schema-right` proves its claim: the server says that `shop_reader` may read `sales.invoice` and may not use the schema. `Disable`, `Prefer` and `Require` connect as settings, and `VerifyFull` is known and refuses the test server.

On GitHub, the jobs for Linux and Windows succeeded with the first draft, and the one for macOS had not finished. The text and cases reviewed here have run on Windows only.

Not tried: a server with a trusted certificate, PostgreSQL 17 or earlier, a server without encryption (so also not the two failures on ScOWL-Nest that `Book/build/README.md` reports), an administrator without a password, `psql` asking for the password (`PGPASSWORD` was set), an interactive shell's history, and setting the variable in PowerShell.

1. Minor, item 4, open: the text gives the codes of five signs, and the case `percent` uses only a hyphen. The codes are right: the first review connected with a password that has all five. To satisfy, add to `Book/editorial/facts/check.md`: "PostgreSQL: a password with `@`, `/`, `#`, `?` and `%` connected in an address when they were written `%40`, `%2F`, `%23`, `%3F` and `%25`. With a bare `@`, `/`, `#` or `?`, the address is refused. Tried by hand, not in a case."

## First review

Sent back, with 16 of 16 cases passing. Tried beyond the cases, with a login and a database made for it: a password with `@`, `/`, `#`, `%`, `?`, `:` and `;`, encoded and bare; `Server` and `User Id`; `SslMode=VerifyCA`, which is refused; a table in a schema with and without `USAGE`; `sslmode=verify-full` at `localhost`, the name in the certificate, which is refused too; and `IFS= read -r SCOWL_CONNECTION` from a file, then `export`, which connects.

The changed phrase in the two other recipes is right, and so is taking `scowl-readme` out of the first one's references: its text no longer cites it.

1. Major, items 1, 5: `GRANT SELECT` is not enough for tables outside the schema `public`, and the page did not say so. Fixed, with the case `no-schema-right` and a note in `editorial/facts/check.md`.
2. Minor, item 5, security: before PostgreSQL 15, every login can make tables in `public`, so the login could do more than read. Fixed: the text says so, cites the release notes, and says that it was not tested.
3. Minor, item 5: "Take out any others, except `SslMode`" told a reader to remove `Server` and `User Id`, which work. Fixed, with the case `dotnet-other-names`.
4. Minor, items 4, 5: the signs to encode left out `?` and `%`. Fixed in the text; see finding 1 above for the proof.
5. Minor, items 4, 5: `psql` does not check certificates as `scowl` does, and "this test server" was unclear. Fixed.
6. Minor, items 4, 5: "SQL Server often finds both" had no case or source. Fixed: the text speaks only of the database in the other recipe.
7. Minor, support: the comment in `Book/build/start_postgresql.sh` left out `psql`. Fixed.

After the verdict, the writer added the note to `Book/editorial/facts/check.md` that the open finding asks for. Nothing else changed.
