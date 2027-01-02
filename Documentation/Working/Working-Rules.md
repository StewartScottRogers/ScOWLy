<!-- Copyright (c) 2026 Stewart Rogers. -->
# Working rules

Standing rules for anyone, person or AI session, working here, carried over from Surly. `Book/AI.md` has the rules for writing the book, and `Factory/Policy/` those for the factory.

## Limits

- At most 64 GB of memory for everything a session runs, builds and subagents included (Surly ADR-0013). Check free memory before heavy work.
- At most 9 subagents in one session, those a workflow starts included.
- Stop only processes you started, by their process ID (`Factory/Policy/Lanes.md`).
- Never delete with a wildcard: no `rm *`, `rm -rf dir/*` or `Remove-Item *`. List what is there first, then name each file or folder to remove. Subagents and factory lanes too. One exception: ohreallymedia's `tools/Clear-BuildOutput.ps1`, run only on a finished lane or an idle checkout (Stewart, 2027-01-02: "approve the cleanup script exception and deleting Curl's merged branches"; message 20270102T170838Z). It removes only git-ignored, untracked `bin`, `obj` and `TestResults` folders.
- Do not build, unpack, copy or scan on this computer a file that Microsoft Defender detects, or a variant of one, unless Stewart has been told which alerts will appear and has said yes. Use a container or a GitHub runner. Nobody allows or restores a quarantined item or changes Defender's settings (Stewart, 2027-01-01).

## Commits and pushes

- Commit with the paths named: `git commit -F <message> -- <paths>`. Other sessions may share the index. Check with `git show --stat HEAD`.
- Never commit a `verified.yml`: CI keeps them (Surly ADR-0012, ADR-0016).
- Before a push that touches `Book/`, run `lint.py`, `build.py` and `site.py`: the site's link check fails on a dead anchor that lint only notes.
- A push to `master` that touches `Book/` runs `.github/workflows/book.yml`, which publishes the website. Watch the run, then check the site. No other workflow may publish it.
- The push that publishes or finishes something also brings `In-Progress.md` up to date.

## Faults in ScOWL

- The book never edits the program. Record a fault with the exact commands, what was expected, what happened, the build and the platform. Run each repro again before writing it down.
- File a fault with ScOWL by message (`Messages/README.md`, type `bug`); it puts it on its own task board.

## Writing

- C# reads like clear prose (Surly ADR-0022): `var` only when the type is visible on the right, guard clauses first, nesting no deeper than two levels, booleans named as questions, no nested ternaries, comments only for why. Unit tests are MSTest (Surly ADR-0019).
- Every command needs its triplet of recipes, console, C# and MCP (Surly ADR-0023), once a reader can run all three (ADR-0002). `Book/build/coverage.py` lists what is missing.
- Candidate commands go in `Book/references/candidate-protocols.yml`, and other features in `Book/references/features-to-come.yml` (ADR-0005). Engines for ScOWL-Nest go in `Book/references/engines-to-come.yml` (ADR-0007). Never start another list.

## Pitfalls

- Text with backslashes sent through a shell heredoc can arrive changed. Write it to a file with an editor tool and run the file.
- If every git command says "not a git repository", look for a stray `GIT_DIR` in the environment and unset it.
