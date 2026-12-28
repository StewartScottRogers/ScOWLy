# ADR-0002: Verify against a pinned source build until ScOWL publishes packages

## Status

Accepted, 2026-12-27. Changes Surly ADR-0010 (the book follows the nuget.org packages) for as long as there are none.

## Context

ScOWL has no release and no package. Its projects build, and `scowl status` runs. Surly met the same gap, and built unreleased programs from their pinned commit.

## Decision

1. `Book/build/pins.yml` pins a ScOWL commit. `Book/build/fetch_pins.py` exports it with `git archive` and builds it, leaving the clone's own files alone.
2. `Book/build/packages.yml` lists the planned packages as `null`. When one gets a version there, `fetch_pins.py` installs it from nuget.org instead, with no other change.
3. No C# recipe is written until `ScOWLy.ScOWL.Api` is published: a reader could not run its `#:package` line. No MCP recipe is written until `scowl-mcp` answers a client; today it ends with exit code 1.

## Consequences

- Since ScOWL commit `ebfcbc8`, `scowl-mcp` has the tools `describe` and `ask`, so its exit code 1 in item 3 is history. On 2026-12-27 it answered the official MCP SDK (`ModelContextProtocol.Core` 2.4.0), and the first MCP recipe was written: `ask-a-database-by-meaning-from-an-agent`.
- Console recipes can be verified on all three platforms today.
- A re-pin before the first release is a new commit in `pins.yml`.
- On 2026-12-28 the packages were published, and the book moved to them (ADR-0009).
