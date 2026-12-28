# ADR-0009: The book follows ScOWL's NuGet packages, and how a recipe that installs is checked

## Status

Accepted, 2026-12-28, with `install-scowl`: "accept".

## Context

ScOWL is on nuget.org from 0.4.0-preview.1. ADR-0002 said that the book then follows the packages. A recipe for installing `scowl` cannot be checked as the others are: `dotnet tool install --global` changes the computer that it runs on.

## Decision

1. The book is verified against `ScOWLy.ScOWL`, `ScOWLy.ScOWL.Mcp` and `ScOWLy.ScOWL.Api` from nuget.org, at the versions in `Book/build/packages.yml`. `Book/build/pins.yml` keeps the commit that they were built from.
2. A preview is good enough, because there is nothing else yet. Every recipe names the version it was checked with.
3. A recipe that has a `dotnet tool` command runs with a home folder of its own, inside its temporary folder. Nothing is installed on the computer, and its `scowl` is the one it installed.
4. If nuget.org cannot be reached in `setup:`, the recipe is not run, and not broken, as in ADR-0008.
5. C# recipes have a chapter of their own, `05-from-csharp`, and keys that end in `-in-csharp`, as in Surly.

## Consequences

- `install-scowl` names the version in `recipe.yml`. `pin.py` does not change it there, so `Documentation/Working/Re-pinning.md` says to do it by hand, and lint compares the two.
- The recipe says that `--prerelease` is needed. When ScOWL has a version that is not a preview, that case breaks, and the recipe is due for a change.
