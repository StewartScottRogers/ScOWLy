# ADR-0001: ScOWLy follows Surly's method, and Surly's decisions carry over

## Status

Accepted, 2026-12-27, at the author's direction: "use the same patterns that it uses. I need all the same features".

## Context

ScOWLy is a sibling of Surly and Snippy: a cookbook in the same form, from the same imprint, for a different program. Snippy had already adapted Surly's scaffold to a book about one program with commands instead of protocols.

## Decision

1. The scaffold is Snippy's adaptation of Surly's, with no recipes. Features of Surly that Snippy left out are taken from Surly itself: the stage ribbon and banner, `coverage.py`, the film loop for the README, and `Documentation/Working/`.
2. Surly's decision records are kept, unchanged, in `Surly/` beside this file. Each one about the method applies here, reading `surl` and `curl` as `scowl` and "protocol" as "command". Snippy's `fixture-times:` (schema 3, its ADR-0005) carries over too.
3. These do not apply, because they are about Surl, Curl or network protocols: the Curl review and its folders (0015, 0017, 0026), the Gila monster cover (0007), which curl runs a record (0031), and one spec for a protocol two programs share (0034). So `DockerServerTests/`, `curl_needed.py`, `sigstore_log.py`, `curl-additions.yml` and `diagnose.yml` have no counterpart here.
4. A decision of ScOWLy's own is numbered from ADR-0001 in this folder. Where one changes a Surly decision, it says so.

## Consequences

- One method across three books. The scripts keep their internal names (`protocols`, `schemes`), so a fix in one can be carried to the others.
