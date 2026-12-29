# Decisions

Architecture decision records for the ScOWLy repository. One file per decision, numbered `ADR-0001-...md` onward, in the same form as Surly and Snippy.

## Recorded

- [ADR-0001](ADR-0001-scowly-follows-surlys-method.md) - ScOWLy follows Surly's method; Surly's decisions are kept in `Surly/` and carry over where they are about the method.
- [ADR-0002](ADR-0002-verify-against-a-pinned-source-build.md) - Until ScOWL publishes packages, the book verifies against `scowl` built from a pinned commit.
- [ADR-0003](ADR-0003-commands-where-surly-has-protocols.md) - `protocols.yml` lists the `scowl` commands; parts are by task.
- [ADR-0004](ADR-0004-commands-to-come-in-groups.md) - Commands to Come is in groups by a reader's need; the rank says what to build first.
- [ADR-0005](ADR-0005-features-to-come.md) - Features to Come is a second list, for what the commands that exist could learn.
- [ADR-0006](ADR-0006-recipes-that-need-a-server.md) - A recipe can need a database server; without one it is not run, and not counted as verified. Schema 4.
- [ADR-0007](ADR-0007-database-engines-to-come.md) - Database Engines to Come is a third list, for what ScOWL-Nest may add.
- [ADR-0008](ADR-0008-recipes-that-download.md) - A recipe may download a public database or a shared ontology, at a fixed version.
- [ADR-0009](ADR-0009-recipes-that-install.md) - The book follows ScOWL's NuGet packages, and a recipe that installs gets a home folder of its own.
- [ADR-0010](ADR-0010-variables-in-a-solution.md) - A solution that needs environment variables shows the lines that set them.

## Inherited

[`Surly/`](Surly/README.md): Surly's 34 decisions, unchanged, as ADR-0001 here explains.

## Open, for the author

- **Package names.** `ScOWLy.ScOWL`, `ScOWLy.ScOWL.Api` and `ScOWLy.ScOWL.Mcp` follow Surly's and Snippy's pattern, and ScOWL chose the same names. Nothing is open here.
- **Publishing.** A push to `master` that touches `Book/` publishes the website. It needs GitHub Pages and a DNS record for `scowly.ohreallymedia.com` first.
- **The cover.** The owl is a placeholder.
- **Messages.** ScOWL's message files wait in https://github.com/StewartScottRogers/ScOWL/pull/15. Until that is merged, a message to ScOWL is not read.
- **ScOWL's task board.** ScOWL has no `Tasks/` folder, so the factory cannot file program tasks there yet.
- **More parts.** Only `01-meaning` exists.
