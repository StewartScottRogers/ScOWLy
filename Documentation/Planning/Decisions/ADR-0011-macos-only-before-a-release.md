<!-- Copyright (c) 2026 Stewart Rogers. -->
# ADR-0011: macOS runs only for the run before a release

Date: 2027-01-01. Status: accepted.

## Context

The macOS job takes 40 to 60 minutes, and Linux and Windows take under 10. On 2027-01-01 Stewart asked for the macOS job to run only for the run before a release. The Chief of Staff passed this on, in the Cookbook Author's own session.

## Decision

1. A push to `verify-run/release-<name>`, or a run by hand, runs Linux, macOS and Windows. Any other `verify-run/` push runs Linux and Windows.
2. A release here is a move to a new ScOWL release, or a new edition of the book. This is the Cookbook Author's reading.
3. `verified` still means passed on all three (Surly ADR-0030). A recipe unchanged since the newest run with macOS, with the same pins, keeps that run's macOS result.

## Consequences

A recipe added or changed between releases shows as `partial`, not run on macOS, until the next release run. GitHub keeps a run's results for a limited time; after that the macOS results are gone until a release run.
