<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: find-artists-without-an-album-in-firebird

Verdict: accept, with minor findings fixed by the reviewer.

By a separate agent, which did not write the recipe, 2026-12-30, against scowl 0.4.0-preview.2 on Windows with Docker Linux containers: after the fixes, `lint.py` has no findings and `verify.py --no-write` passes.

Not tried: Linux, macOS, `run.sh` and `run.ps1` as whole scripts.

## Findings (all fixed)

1. The advice to set `MSYS_NO_PATHCONV=1` was not true here: no argument of this recipe is rewritten by Git Bash. Removed.
2. Item 3: replacing only the count with `?name` does not give names; `ch:name` is needed. Fixed.
3. Item 4: no case showed that the quoted name works. Added `quoted-name`.
4. `LCASE` also needs the typed name in small letters. Added.
5. The encryption sentence now says only what the refusal shows, and what to do.
