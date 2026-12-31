<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# check facts
Checked against: scowl 0.2.0 (ScOWL ae5851e), 2026-12-28, Windows, SQLite, SQL Server 2022 and PostgreSQL 18.
Every recipe was run again with 0.4.0-preview.1, from nuget.org, 2026-12-28, Windows.

## Options
- `--ontology <file or folder>`: required, once for each.
- `--database <kind>`: required, `sqlserver`, `postgresql` or `sqlite`.
- `--connection <information>`: for SQLite, the file's path. For SQL Server, an ODBC connection string. For PostgreSQL, a `postgresql://` address or `Host=...;Database=...;Username=...;Password=...`. The variable `SCOWL_CONNECTION` does the same.

## Output and exit codes
Standard output: a `Missing: <table>, column <column>` line for each missing column, then `N of M linked columns are in the database.` Errors go to standard error as `scowl check: ...`. 0: none missing. 1: some missing, or a file or database cannot be opened. 2: the command line is wrong.

## MCP
No tool: `scowl-mcp` has `describe`, `ask`, `explain`, `draft` and `coverage`.

## Gotchas
- It reads the links only. Files with none give `0 of 0` and exit code 0.
- A misspelled class or property passes. So does a column of another type, and a view in place of a table.
- SQLite has no schemas: `rr:tableName "Sales.Customer"` is missing from a SQLite table `Customer`.
- A SQLite file that does not exist is not created: exit code 1.

- SQL Server: ODBC's names only (`UID`, `PWD`, `yes`), not .NET's (`User Id`, `Password`, `True`). `localhost:1433` fails; the port follows a comma.
- SQL Server: a password with a semicolon needs braces. `PWD={Kx;9-Qzt;Vw}` connected, and the same without braces did not. Tried by hand, not in a case.
- SQL Server: driver 17 does not check the certificate unless `Encrypt=yes` is there. Driver 18 always does, unless `TrustServerCertificate=yes` is there.
- PostgreSQL: a table that the login may not read is reported as missing. `ask` says `relation "Payment" does not exist`.
- PostgreSQL: a table in another schema is missing too, unless the login has `USAGE` on that schema. With it, the columns are found (tried by hand).
- PostgreSQL: a password with `@`, `/`, `#`, `?` and `%` connected in an address when they were written `%40`, `%2F`, `%23`, `%3F` and `%25`. With a bare `@`, `/`, `#` or `?`, the address is refused. Tried by hand, not in a case.
- PostgreSQL: `Host=server:port` fails; the port is its own setting there. psql's form with spaces is refused, and the message shows the right one.
- PostgreSQL: without a database, it opens the one named after the login. Names of tables and columns are found whatever their capitals; a database's name is not.
- PostgreSQL: `sslmode` is `disable`, `prefer` (the default), `require` or `verify-full`. `verify-ca` is refused. Only `verify-full` checks the certificate.

## Recipes
check-that-an-ontology-fits-a-database, connect-to-sql-server, connect-to-postgresql

Since 0.4.0-preview.2 (2026-12-30): eight databases, OWL/XML, `MINUS`, `VALUES`, `IF`, `COALESCE`, date parts and every XSD number type. Lines above that say otherwise are about an older version; try them again before claiming them.
