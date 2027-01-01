<!-- Copyright (c) 2026 Stewart Rogers. -->
# Re-pinning: moving the book to a newer ScOWL

1. **Branch**: work on `verify-run/<name>`. A push to such a branch runs CI on Linux and Windows. Before a release, name it `verify-run/release-<name>`, and macOS runs too (ADR-0011).
2. **Pins**: put ScOWL's full commit in `Book/build/pins.yml`. When a package is on nuget.org, run `python3 Book/build/pin.py <package> <version>` for it too (ADR-0002). `install-scowl` names the version in its `recipe.yml` and its `recipe.adoc`, and the preface names it too: change them there by hand, with what they say about GitHub's latest release.
3. **Programs**: `python3 Book/build/fetch_pins.py --out .rel/pins`, then `source .rel/pins/env.sh`. It needs a ScOWL clone in `../ScOWL` that has the commit.
4. **Derived files**: once `ScOWLy.ScOWL.Api` is pinned, `python3 Book/build/api_extract.py`. Then `python3 Book/build/build.py`.
5. **Commands**: `python3 Book/build/coverage.py` lists commands with no triplet, and any that `Book/references/protocols.yml` lacks. Take out of `candidate-protocols.yml` every entry the program now has. Then try each entry of `Book/references/features-to-come.yml` whose `today:` line may have changed, and take out what ScOWL can do now (ADR-0005).
6. **Lint, commit, push the branch**, and let CI verify. Locally, diagnose with `verify.py --no-write <key>`.
7. **Read the results**: run a broken recipe alone, twice, before calling it a regression. Then fix the recipe or report the program (`Working-Rules.md`).
8. **Merge** when nothing is broken but faults already reported, and check the website.
