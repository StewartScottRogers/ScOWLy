# ADR-0010: Recipes that need Docker

## Status

Accepted, 2026-12-30, with the first recipe that uses it, `start-a-loaded-postgresql-database`: "accept".

## Context

ScOWL-Nest publishes PostgreSQL images with a dataset loaded. A recipe that shows one has to start it. On GitHub, Linux runs Linux containers, macOS runs them in the virtual machine that the workflow starts for SQL Server, and Windows does not.

## Decision

1. **`needs: [docker]`** says so. Without Docker that runs Linux containers, verify says `not run` and writes no result, as in ADR-0006.
2. **The recipe starts and removes its own container**, under a name of its own, on the loopback address only.
3. **The rule of three platforms does not change**, so such a recipe is shown as partial: it is not run on Windows.

## Consequences

- The image is named by its full tag. When ScOWL-Nest rebuilds it, `build/check_downloads.py` fails, and the recipe, the workflow and `references/downloads.yml` change together.

## Added 2026-12-31: large images

`needs: [docker-large]` is the same for an image that is too large for the macOS job: the verify workflow runs such a recipe on Linux only, and sets `SCOWLY_NO_LARGE_IMAGES` on macOS. With the airline image, about 3.8 GB, the macOS job passed its 45 minutes.
