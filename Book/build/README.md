# Build, verify, lint

## Once, on any machine

```
npm install -g asciidoctor          # the reference renderer (Node)
pip install pyyaml pygments segno   # the scripts' dependencies
```

Portable Document Format and EPUB need the Ruby renderers (`gem install asciidoctor-pdf asciidoctor-epub3`); the build adds them once they are decided.

## Every time

```
python3 build/lint.py     # shape: sections, anchors, copyright, options explained, references resolve
python3 build/verify.py   # truth: runs every case against the pinned scowl, writes verified.yml per recipe
python3 build/build.py    # the book
python3 build/film.py     # the Gource film of ScOWL and ScOWLy growing, and its cuts, into images/ (Gource and ffmpeg; xvfb-run without a display); the book workflow renders it on every publish
python3 build/site.py     # the website into out/site/: cover, a searchable folded contents, one page per recipe (claims and references folded), the whole book folded by part, chapter and recipe, all in site/scowly.css and scowly.js; the path for AI agents (machine.py: llms.txt, a Markdown list per chapter and per protocol, every recipe as Markdown, index.json, sitemap.xml; ADR-0014); the pitch into dist/ (cover PNG and PDF need Node with playwright, skipped without it)
```

`python3 build/fetch_pins.py --out DIR` puts the pinned `scowl` into `DIR`: from nuget.org once `packages.yml` pins a version, and until then built from the commit in `pins.yml` (ADR-0002); then `. DIR/env.sh`. `verify.py` finds `scowl`, `dotnet` and `scowl-mcp` on PATH, or takes `SCOWLY_SCOWL`, `SCOWLY_DOTNET` and `SCOWLY_SCOWL_MCP`; it needs only the ones the selected recipes use, and records only their versions. It accepts recipe keys to run a subset. For a case whose output is checked with `stdout-matches`, it keeps what was printed under `observed` in `verified.yml`, and the book shows that as the result (ADR-0030). A recipe stays `draft` until it has been verified against released binaries and packages; the book says so under each Solution.

`verify_results.py` brings CI's results into a build (ADR-0016): it finds the latest verify run made from the same `pins.yml` and `packages.yml`, downloads its artifacts, merges the three platforms, and writes `verified.yml` (with `--into-tree`) only into recipes whose inputs are unchanged since that run. `book.yml` runs it before `build.py`, so the website shows what was verified and marks the rest as drafts. Without `--into-tree` it reports and writes nothing. A recipe that passed only on a retry, or that a platform has not run, gets the status `partial`, not `verified` (ADR-0030). It needs `gh` with a token that can read Actions. Artifacts are kept 90 days, so a pin set with no verify run for 90 days falls back to drafts: run `gh workflow run verify.yml` to renew them.

`coverage.py` lists the `scowl` commands that lack their triplet of recipes (Surly's ADR-0023). It reads the commands from `scowl --help`, then checks `editorial/plan.yml` for one triplet id whose console, csharp and mcp rows all name the command. Planned rows count. It also reports a command that `references/protocols.yml` lacks, or lists although the program has none. It exits 1 while anything is missing; `--all` lists every command. Source `DIR/env.sh` first.

The website's small index for agents, `index-small.json` (ADR-0032), is written by `agent.py` beside the full `index.json` and `index.jsonl`.

`build/recipes.py` is the shared definition of a recipe (folders, `recipe.yml`, placeholders, how a case's command is spelled) that all three scripts import.

`setup:` (schema 2) is a list of command lines run in the recipe's working directory after the fixtures are written and before any server starts: certificates with `openssl`, SSH keys with `ssh-keygen`. Each must exit 0 and none is a claim; the book prints them first in the Solution, and `run.sh`/`run.ps1` run them too. Keys and certificates are made this way, never committed as fixtures: they would expire and they would be private keys in a public repository. `Book/.gitignore` keeps the ones a reader's `run.sh` makes out of git.

`seed:` (schema 2) is a list of command lines run after every server is ready and before the first case: it puts mail, files or messages into the running servers, so even the Solution starts from a known store. Like `setup:`, each must exit 0, none is a claim, and the book prints them in the Solution between the server and the solution's own command.

`fixture-times:` (schema 3, Snippy's ADR-0005) gives a file under `fixtures:` a modification time, local time, `"YYYY-MM-DD HH:MM"`; any other fixture is as new as the run. The book and `run.sh` show it as `touch -t`.

`platforms:` on a case (`[windows]`, `[linux, macos]`) says where its claim holds; elsewhere verify reports the case as skipped, not failed, and the claims table says "(Windows only)". Use it only for behaviour that belongs to the platform (such as a Windows login), with the reason in the claim.

`restart:` on a case (schema 2) names one or more servers under `servers:`; verify stops each and starts it again, same command and same ports, before that case runs, so what a server keeps across a restart is a claim with a case. The claims table says "after restarting `main`".

Placeholders: `{{port}}` and `{{port2}}` to `{{port9}}` are each a free port at run time, shown in the book as 8080 to 8088, so one recipe can run several listeners, or two servers side by side (a default one and a loosened one). A server with `ready: port` is waited for on every port its command names; `ready: none` for a UDP listener such as TFTP. `{{null}}` is `/dev/null`, or `NUL` on Windows. `{{dir}}` is the absolute path of the folder the case runs in, in the form a `file://` URL takes after `file://`, so `curl "file://{{dir}}/data/hello.txt"` reads a fixture (ADR-0025): `verify.py` gives the real folder, percent-encoded, with a leading slash before a Windows drive; the book and `run.sh` show `$PWD`; `run.ps1` computes `$scowlyDir`. Quote the URL. It is for case and seed commands; `setup:` lines in `run.ps1` run through `cmd`, where `$scowlyDir` is not expanded.

## C# programs (schema 2, ADR-0008)

A `program:` case is a C# file-based app beside `recipe.yml`. verify builds it once with `dotnet build <file>.cs`, then runs each case with `dotnet run --no-build <file>.cs -- <args>` in the recipe's temporary directory, so stdout is the program's alone. It needs the .NET 10 SDK or later.

```
python3 build/pin.py ScOWLy.ScOWL.Api 1.0.0     # pin a package for the whole book: packages.yml and every #:package line
python3 build/api_extract.py            # after re-pinning a C# library: its public API into references/api.json, for the site's API reference (ADR-0029); lint fails until it is run
SCOWLY_NUGET_SOURCE=/path/to/feed python3 build/verify.py <key>   # add a local folder or feed, for packages not yet published
```

`build/packages.yml` is the one place package versions are pinned. Every `#:package` line must name its package at that version (lint checks it), so a reader can copy a program and run it as printed. `#:project` is refused: the book tests what a reader can install. NuGet caches a package by version, so after repacking the same version into a local feed, delete it from `~/.nuget/packages/` before verifying again.

## Cases that set a variable

`env:` on a case is a map of environment variables, name to text, set for that case's command only. The book prints them beside the command. In the Solution, `run.sh` and `run.ps1` they are lines that set them before the command (ADR-0010 here).

## Recipes that need a server

`needs: [sqlserver]` in `recipe.yml` says that a recipe runs against a SQL Server that verify does not start. Give it a throwaway one, never a real one, because `setup:` makes databases and logins: set `SCOWLY_SQLSERVER` to its address, such as `127.0.0.1,1433`, and `SQLCMDPASSWORD` to the password of `sa`. `sqlcmd` reads the second by itself. In the recipe the address is `{{sqlserver}}`, which the book prints as `localhost`. Setup must be able to run twice on one server. Without the variables, verify says `not run` and writes no result, and the website then names the platform that is missing.

`needs: [postgresql]` is the same for PostgreSQL: `SCOWLY_POSTGRESQL` is its address, such as `127.0.0.1:15432`, and `PGPASSWORD` the password of `postgres`, which `psql` reads by itself. The placeholder is `{{postgresql}}`, or `{{postgresql-host}}` and `{{postgresql-port}}`. The server must encrypt, with a certificate that it made itself. `sh build/start_postgresql.sh <new folder> <port>` starts one like that from PostgreSQL's own programs, here and in the verify workflow. ScOWL-Nest's PostgreSQL does not encrypt, so two cases fail on it.

`needs: [docker-large]` is the same for an image that is too large for the macOS job: the verify workflow runs such a recipe on Linux only, and sets `SCOWLY_NO_LARGE_IMAGES` on macOS.

`needs: [docker]` says that a recipe starts a container itself. verify runs it only where Docker runs Linux containers; in the verify workflow that is Linux and macOS. The recipe removes its container in its last case (ADR-0010).

On a developer's computer, ScOWL-Nest starts a SQL Server: `scowl-nest up sqlserver/chinook`, then use the address and the password in `adminConnection`.

## MCP recipes (schema 2, ADR-0008 as amended)

An `mcp` recipe is written like a `csharp` one: each case is a `program:`, a C# file-based app on the official MCP SDK (`ModelContextProtocol.Core`, pinned in `packages.yml`). The program starts `scowl-mcp` by name with `StdioClientTransport`, calls its tools, and prints what the claims check. verify finds the host on PATH or through `SCOWLY_SCOWL_MCP`, and puts a small `scowl-mcp` shim first on PATH for these programs only. It records the host's version from the MCP handshake. lint reads the tools a program calls from its `CallToolAsync("...")` calls and checks each is in `mcp-tools` and explained. `scowl-mcp` does not start without `--ontology` and `--database`: `mcp-args` in `recipe.yml` repeats the options that the programs give it, and `mcp.json` is made from them.

Not committed: `generated/`, `out/`, and each recipe's `.generated/` and `verified.yml` (ADR-0012). Committed: each recipe's `run.sh`, `run.ps1` and fixtures.

## Commit signing (once, the author)

Run these two commands once on the machine you commit from; they create a key tied to your GitHub email and tell git to sign every commit with it.

```
ssh-keygen -t ed25519 -C "<your GitHub email>" -f ~/.ssh/scowly-signing -N ""
git config --global gpg.format ssh && git config --global user.signingkey ~/.ssh/scowly-signing.pub && git config --global commit.gpgsign true
```

Then add `~/.ssh/scowly-signing.pub` to GitHub as a **signing key** (Settings > SSH and GPG keys > New SSH key > Key type: Signing Key) so GitHub shows commits as Verified. Tick the box in `../RIGHTS.md`.
