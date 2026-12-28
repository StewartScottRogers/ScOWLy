# Copyright (c) 2026 Stewart Rogers. Apache License 2.0. See ../../Book/LICENSE-CODE.txt.
"""A scratch copy of this repository's Book and Factory, with sample recipes, for the tests beside this file.

The factory's gates read real recipes and write into the book's folders. The tests therefore run against a
copy in a temporary folder: they work while the book has no recipe, and never change this checkout."""
import shutil, subprocess, sys, tempfile
from pathlib import Path

REAL = Path(__file__).resolve().parents[2]
KEYS = ("sample-ask-how-far-along-it-is", "sample-ask-again")
CHAPTER = "Book/parts/01-meaning/chapters/01-tables/recipes"

SPEC = """# Copyright (c) 2026 Stewart Rogers. Apache License 2.0. See Book/LICENSE-CODE.txt.
schema: 3
key: {key}
title: Asking How Far Along ScOWL Is
protocols: [status]
tier: meaning
scowl-options: ["--help"]
exit-codes: [0, 2]
references: [scowl-readme]
fixtures: {{}}
cases:
  - id: solution
    role: solution
    claim: scowl status says how far along ScOWL is.
    run: scowl status
    expect:
      exit: 0
      stdout: "ScOWL is an early version. It reads Turtle and RDF/XML files and answers a small part of SPARQL from SQL Server, PostgreSQL and SQLite, read-only.\\n"
  - id: help
    claim: scowl --help lists the status command.
    run: scowl --help
    expect:
      exit: 0
      stdout-matches: "status"
  - id: unknown-command
    claim: An unknown command ends with exit code 2.
    run: scowl nonsense
    expect:
      exit: 2
"""

PROSE = """// Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0; example code Apache 2.0.
// Metadata lives in recipe.yml. The blocks included from .generated/ are written by the build.
include::.generated/attributes.adoc[]

[[{key}]]
=== Asking How Far Along ScOWL Is

==== Problem

You want to know how far along ScOWL is.

==== Solution

Ask it:

include::.generated/solution.adoc[]

==== Discussion

The `status` command prints one line and ends with exit code 0. The `--help` option lists the commands. An unknown command ends with exit code 2.

include::.generated/claims.adoc[]

==== See Also

* <<scowl-readme>> has the full list of commands.
"""


def add_recipe(root, key):
    folder = root / CHAPTER / key
    folder.mkdir(parents=True)
    (folder / "recipe.yml").write_text(SPEC.format(key=key), encoding="utf-8")
    (folder / "recipe.adoc").write_text(PROSE.format(key=key), encoding="utf-8")
    (folder / "review.md").write_text(
        "<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->\n"
        f"# Review: {key}\nVerdict: accept\nA sample, for the factory's tests.\n", encoding="utf-8")
    return folder


def make():
    """The copy's root, a git repository of its own, with its Factory and Book/build first on sys.path."""
    root = Path(tempfile.mkdtemp(prefix="scowly-factory-test-")) / "ScOWLy"
    leave_out = shutil.ignore_patterns("__pycache__", "out", "generated", "dist", "images", "Lanes", "verified.yml")
    for name in ("Book", "Factory", ".claude"):
        shutil.copytree(REAL / name, root / name, ignore=leave_out)
    for key in KEYS:
        add_recipe(root, key)
    git = ["git", "-C", str(root), "-c", "user.name=test", "-c", "user.email=test@example.com", "-c", "commit.gpgsign=false",
           "-c", "core.autocrlf=false", "-c", "core.safecrlf=false"]
    for command in (["init", "-q"], ["add", "-A"], ["commit", "-q", "-m", "scratch"]):
        subprocess.run(git + command, check=True, capture_output=True)
    sys.path[:0] = [str(root / "Factory"), str(root / "Book" / "build")]
    return root


def remove(root):
    shutil.rmtree(root.parent, ignore_errors=True)
