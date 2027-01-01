# ScOWLy - the cookbook

Copyright © 2026 Stewart Rogers. The prose is under Creative Commons Attribution-NoDerivatives 4.0; the example code is under Apache 2.0. See `LICENSE.txt`, `LICENSE-CODE.txt` and `RIGHTS.md`. The program the recipes run, ScOWL, is open source under the MIT licence at https://github.com/StewartScottRogers/ScOWL.

Published under the **Oh Really Media** imprint. The title, subtitle, author, imprint and stage are set in `book.yml` and nowhere else.

A cookbook in the Problem / Solution / Discussion form. It is published at https://scowly.ohreallymedia.com/, and more recipes are to come.

| Where | What |
|---|---|
| `AI.md` | Read first: how the book is written and maintained |
| `book.adoc` | The spine; includes the generated chapter order |
| `front-matter/` | Foreword (the author's own hand), preface and colophon |
| `parts/<part>/chapters/<chapter>/recipes/<key>/` | One folder per recipe: `recipe.yml` (the executable specification), `recipe.adoc` (the prose), generated `run.sh` and `run.ps1`, `verified.yml`, fixtures |
| `references/` | The bibliography by citation key, the commands (`protocols.yml`, ADR-0003), and the API reference data |
| `templates/` | Copy a template to start a recipe |
| `images/` | The owl (`owl.svg`), its head as the site icon (`mark.svg`), the cover (`cover.svg`), and the Gource film with its cuts (`scowly-history*`, made by `build/film.py`); all rights reserved |
| `site/` | The website's templates, style and script; `build/site.py` builds it into `out/site/` |
| `build/` | `lint.py`, `verify.py`, `build.py`, `site.py`, `coverage.py` and the setup steps |
| `REVIEW.md` | The rubric an AI reviewer applies to every recipe |
| `editorial/` | The author's decisions (`log.md`), the plan of recipes (`plan.yml`), the writer guide and fact sheets |
| `llms.txt` | Where a machine starts |
| `generated/`, `out/`, `dist/` | Build output, not committed |

Build the website: `python3 build/lint.py && python3 build/build.py && python3 build/site.py`, then open `out/site/index.html`.
