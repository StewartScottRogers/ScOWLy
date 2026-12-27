# ADR-0006: Recipes that need a database server, and schema 4

## Status

Proposed, 2026-12-27, with the first recipe that uses it, `connect-to-sql-server`. It is accepted when the author accepts that recipe.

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

- PostgreSQL can be added the same way when ScOWL supports it.
- The workflow accepts Microsoft's licence terms for SQL Server and its ODBC driver, for testing only.
