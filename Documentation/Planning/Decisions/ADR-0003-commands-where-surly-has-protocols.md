# ADR-0003: Commands where Surly has protocols, and parts by task

## Status

Accepted, 2026-12-27. Follows Snippy's ADR-0003.

## Decision

1. Each entry in `Book/references/protocols.yml` is one `scowl` command. The book calls the appendix **The Commands**. Only commands the program has are listed: `Book/build/coverage.py` compares the file with `scowl --help`.
2. Parts are by task, not difficulty. `01-meaning` is the first; `TIERS` in `Book/build/recipes.py` names each part's tier.
3. A recipe's key starts with a verb and names the task, as in `ask-what-a-table-means`, which was chosen before this scaffold.
4. A planned recipe is a row in `Book/editorial/plan.yml`. A recipe becomes part of the book when its folder has a `recipe.yml`.
