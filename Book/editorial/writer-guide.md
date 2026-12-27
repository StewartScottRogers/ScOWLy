<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Writer guide

## For a console recipe on `scowl`: read this section, and it wins over the rest

For a console recipe these rules are enough, with `../AI.md` "Rules that do not bend" and `../REVIEW.md`. `ask-what-a-table-means` is
the first accepted one. Take Snippy's as a second model of length and voice (https://snippy.ohreallymedia.com/contents.html).

**What you write.** For each key in your batch, `parts/<part>/chapters/<chapter>/recipes/<key>/` is already
scaffolded: write its `recipe.yml` and `recipe.adoc`. The reviewer writes `review.md`. Key, title and task come from `plan.yml` unchanged; the task is the Problem.
Touch nothing else but your command's fact sheet, `facts/<command>.md`. Do not edit `plan.yml`, and do not run git: the lead does both.

**Finding out.** `scowl --help` lists what the pinned version has; anything else does not exist. Try every command before you claim
anything, in a folder of your own under the temporary folder, never in the repository.

**Cases.** Six to eleven, one per claim: the solution, each option the Discussion explains, what happens when nothing matches, and the
failures a reader will meet, with exit codes. Every sentence in the Discussion that says what `scowl` does is backed by a case. Each case runs
in the recipe's own folder, so a case that writes a file is followed by nothing that depends on it.

**The same everywhere.** Recipes run on Windows (cmd.exe), Linux and macOS (sh), and readers paste them into PowerShell too:
- Put an argument that needs quoting in double quotes. Keep `$`, `%NAME%`, backticks, `\` and nested double quotes out of a command. A filter or
  program that needs them goes in a fixture file, read with the command's own option for that (`-f`).
- The commands around a pipe are `scowl` only. `sort`, `cat`, `echo`, `xargs`, `ls` and the like differ or are missing on Windows.
- A path may be printed with the platform's own separator: match `[\\/]`.
- Do not depend on the order in which files come from the file system unless the command documents its order.
- Never claim a size on disk, an absolute path, a user, permissions or a time zone: they belong to the machine. Use apparent sizes, or a pattern.
- A date that ages is a trap. A fixture is as new as the run unless `fixture-times:` gives it a local time, `"YYYY-MM-DD HH:MM"`; keep such
  a time at least a day from any boundary a case tests.
- `platforms:` on a case only where the behaviour belongs to the platform, with the reason in the claim.
- A folder named `backup`, `bin`, `obj`, `out`, `log`, `logs`, `build`-like names from `.gitignore`, or a `*.log` or `*.tmp` file, may be ignored by this
  repository and so never committed. Check each fixture path with `git check-ignore -v --no-index <path>` (the one git command you may run) and rename what it reports.
- Fixtures are text. No binary files.

**Prose.** Problem, one Solution sentence, Discussion of short paragraphs (60 words at most, one idea each), See Also with one to three links.
Say when the recipe is the wrong choice and link the better one, which may be any key in `plan.yml`. Spell out RDF, OWL, SQL and any other acronym at first use. Plain, direct, dry: no "simply", "just" or exclamation marks.

**Deleting.** Never `rm` with a wildcard, a variable or a whole folder. List the items, then remove exactly those, each by its full literal path. In a
probe, use a new folder each time and leave the old one.

**Check** from the repository root, with the pinned `scowl` first on PATH (the lead gives the line):
`python Book/build/lint.py <key> ...` and `python Book/build/verify.py -q --no-write <key> ...`. Both must be clean. Do not run `build.py` or `site.py`:
they write files every lane shares.

**A planned recipe that cannot be written** because `scowl` lacks something or gets it wrong is not bent to fit. Leave it out and report the command,
what happened and what was expected.

## For a batch, and for C# and MCP recipes

**Your batch.** The lead names the keys from `plan.yml`. Others write other keys at the same time: touch only your recipes' folders and the fact sheets you add to.

**Read, in this order, and nothing else unless you need it:** `facts/<command>.md` for each command in your batch (if a sheet is missing or wrong, probe, then fix or add to it); one finished recipe of your surface; `../AI.md` "Rules that do not bend" and `../REVIEW.md`.

**Tools** (run from `Book/`, after the environment line the lead gives you):
- `python3 build/plan.py scaffold <key> ...` makes each folder from its template.
- `python3 build/probe.py "<command>" ...` tries a claim in a fresh folder.
- `python3 build/tools.py scowl-mcp [tool]` prints the MCP tools and their argument names.
- `python3 build/verify.py -q --no-write <key> ...` runs your cases; prints only what broke.
- `python3 build/lint.py <key> ...` checks shape for your recipes only.

**C# and MCP programs.** One short file, `#:package` lines exactly as scaffolded (the versions in `build/packages.yml`). An MCP program starts `scowl-mcp` by name with `StdioClientTransport`.

**Rules that catch most mistakes:**
- Every claim in the Discussion is a case that passes. A claim no case can show is left out or cited.
- A measured time is claimed only in ways a slow machine cannot break: a floor with no ceiling, or a comparison inside one program.
- Every file a command uses is a `fixtures:` entry. Seed stores with `seed:`. Ports are `{{port}}` to `{{port9}}`; null is `{{null}}`.
- Prose: `` `name`{apos}s `` not `` `name`'s ``; wrap `=>` and `<=` in `` `+...+` ``.
- A case's `run:` goes through cmd.exe on Windows and a POSIX shell elsewhere: keep `$` out of `sh -c "..."`.
- Never change the machine's settings, and never stop a process you did not start.

## Done means

`verify.py -q --no-write` passes, `lint.py` is clean for your keys, each recipe has a short `review.md` (verdict, the build checked against, findings in one line each), and the plan row's status is `drafted`. Then report in under 150 words: per key, cases passing; program findings (command, observed, expected); fact sheets you added or changed.
