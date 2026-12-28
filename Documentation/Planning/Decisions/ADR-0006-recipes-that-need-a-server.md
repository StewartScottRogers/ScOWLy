# ADR-0006: Recipes that need a database server, and schema 4

## Status

Accepted, 2026-12-27, with the first recipe that uses it, `connect-to-sql-server`: "accept".

## Context

Every recipe before this one made its own SQLite file. A recipe about SQL Server needs a server. verify cannot start one by itself: it takes minutes, and each platform does it in its own way.

## Decision

1. **`needs: [sqlserver]`** in `recipe.yml` says that a recipe needs a server. verify takes its address from `SCOWLY_SQLSERVER`, and `sqlcmd` takes the administrator's password from `SQLCMDPASSWORD`. Only a throwaway server is used.
2. **No server means not run, not broken.** verify says why and writes no result. The website then names the platform that is missing, and does not count the recipe as verified. The rule that a recipe is verified on all three platforms does not change.
3. **The verify workflow starts a server on each platform that can run one**, only for this. If that fails, the other recipes still run.
4. **`env:` on a case** sets variables for its command only, because no one command line sets a variable in both cmd.exe and sh.
5. **`mcp-args:`** gives the options that an MCP recipe's programs start `scowl-mcp` with; `mcp.json` is made from it.
6. These three fields are schema 4. A recipe that uses none of them keeps its number.

## Consequences

- On 2026-12-27 the first run with a server on all three platforms passed. macOS runs it in a virtual machine, and its job took 25 minutes, against 5 on Windows and 2 on Linux.
- The macOS step downloads three programs at fixed versions, with their checksums, in `.github/workflows/verify.yml`. They are updated by hand.
- PostgreSQL was added the same way on 2026-12-27: `needs: [postgresql]`, with `SCOWLY_POSTGRESQL` and `PGPASSWORD`. `Book/build/start_postgresql.sh` starts it on every platform from PostgreSQL's own programs, without a container.
- The workflow accepts Microsoft's licence terms for SQL Server and its ODBC driver, for testing only.
