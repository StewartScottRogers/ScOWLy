# ADR-0010: A solution that sets environment variables

## Status

Accepted, 2026-12-28, with the first recipes that use it, `connect-to-postgresql-in-csharp` and `connect-to-sql-server-in-csharp`.

## Context

ADR-0006 lets a case set environment variables with `env:`, and the book prints them beside the command in the table of checked claims. The Solution did not show them, so a recipe whose Solution needs one could not be run as printed. A C# program should read its connection string from outside the program, because the string has a password in it, and a variable is the usual place.

## Decision

1. When the solution case has `env:`, the Solution and `run.sh` have a line `export NAME='text'` for each variable, before the command. `run.ps1` has `$env:NAME = "text"`.
2. When a variable holds a password, the recipe says that a real one must not be typed that way, because the shell keeps a history.

## Consequences

- `schema: 4` is still the schema for `env:`. `verify.py` is not changed: it sets the variables itself, as before.
- No recipe before these two had `env:` on its solution, so no page changes.
