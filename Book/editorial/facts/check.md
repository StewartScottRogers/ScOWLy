<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# check facts
Checked against: scowl 0.1.0 (ScOWL f518cf9), 2026-12-27, Windows, SQLite and SQL Server 2022.

## Options
- `--ontology <file or folder>`: required, once for each.
- `--database <kind>`: required, `sqlserver`, `postgresql` or `sqlite`. PostgreSQL has not been probed for a recipe.
- `--connection <information>`: for SQLite, the file's path. For SQL Server, an ODBC connection string. The variable `SCOWL_CONNECTION` does the same.

## Output and exit codes
Standard output: a `Missing: <table>, column <column>` line for each missing column, then `N of M linked columns are in the database.` Errors go to standard error as `scowl check: ...`. 0: none missing. 1: some missing, or a file or database cannot be opened. 2: the command line is wrong.

## MCP
No tool: `scowl-mcp` has `describe` and `ask` only.

## Gotchas
- It reads the links only. Files with none give `0 of 0` and exit code 0.
- A misspelled class or property passes. So does a column of another type, and a view in place of a table.
- SQLite has no schemas: `rr:tableName "Sales.Customer"` is missing from a SQLite table `Customer`.
- A SQLite file that does not exist is not created: exit code 1.

- SQL Server: ODBC's names only (`UID`, `PWD`, `yes`), not .NET's (`User Id`, `Password`, `True`). `localhost:1433` fails; the port follows a comma.
- SQL Server: a password with a semicolon needs braces. `PWD={Kx;9-Qzt;Vw}` connected, and the same without braces did not. Tried by hand, not in a case.
- SQL Server: driver 17 does not check the certificate unless `Encrypt=yes` is there. Driver 18 always does, unless `TrustServerCertificate=yes` is there.

## Recipes
check-that-an-ontology-fits-a-database, connect-to-sql-server
