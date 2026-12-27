#!/usr/bin/env python3
# Copyright (c) 2026 Stewart Rogers. Apache License 2.0. See ../LICENSE-CODE.txt.
"""Which scowl commands lack their triplet of recipes (Surly's ADR-0023, carried over).

  python3 build/coverage.py            the commands below the minimum; exit 1 if there are any
  python3 build/coverage.py --all      every command, covered or not

The commands are the ones the pinned program lists in `scowl --help`. A command meets the minimum when
editorial/plan.yml has a triplet for it: one triplet id whose console, csharp and mcp rows all name the
command in `protocols`. Planned rows count, so a gap is closed as soon as its rows are planned.
It also reports a command that references/protocols.yml lacks, or lists although the program has none.

The program is found as verify.py finds it: SCOWLY_SCOWL, else scowl on PATH.
"""
import re, subprocess, sys
from collections import defaultdict
import yaml
from plan import load
from recipes import BOOK
from verify import binary

SURFACES = ("console", "csharp", "mcp")


def commands_the_program_lists():
    text = subprocess.run([binary("scowl"), "--help"], capture_output=True, encoding="utf-8", errors="replace").stdout
    section = re.search(r"^Commands:\s*\n((?:[ \t]+\S.*\n?)+)", text, re.M)
    if not section:
        sys.exit("scowl --help lists no commands: check that SCOWLY_SCOWL runs, or that the help still has a Commands section")
    return re.findall(r"^[ \t]+([a-z][a-z0-9-]*)", section.group(1), re.M)


def coverage_from_the_plan(rows):
    """For each command: how many rows each surface has, and whether a whole triplet names it."""
    rows_per_surface = defaultdict(lambda: dict.fromkeys(SURFACES, 0))
    surfaces_per_triplet = defaultdict(lambda: defaultdict(set))
    for row in rows:
        for command in row.get("protocols", []):
            rows_per_surface[command][row["surface"]] += 1
            if row.get("triplet"):
                surfaces_per_triplet[command][row["triplet"]].add(row["surface"])
    has_triplet = {command for command, triplets in surfaces_per_triplet.items()
                   if any(set(SURFACES) <= surfaces for surfaces in triplets.values())}
    return rows_per_surface, has_triplet


def main():
    show_all = "--all" in sys.argv[1:]
    commands = commands_the_program_lists()
    rows_per_surface, has_triplet = coverage_from_the_plan(load())
    listed = {s for p in yaml.safe_load((BOOK / "references" / "protocols.yml").read_text(encoding="utf-8"))["protocols"]
              for s in p["schemes"]}
    below_minimum = [c for c in commands if c not in has_triplet]
    print(f"{'command':<20}{'console':>8}{'csharp':>8}{'mcp':>8}  triplet")
    for command in sorted(commands if show_all else below_minimum):
        counts = rows_per_surface[command]
        print(f"{command:<20}" + "".join(f"{counts[s]:>8}" for s in SURFACES)
              + f"  {'yes' if command in has_triplet else 'NO'}")
    unlisted, gone = sorted(set(commands) - listed), sorted(listed - set(commands))
    if unlisted:
        print(f"missing from references/protocols.yml: {', '.join(unlisted)}")
    if gone:
        print(f"in references/protocols.yml, but not in the program: {', '.join(gone)}")
    print(f"\n{len(commands)} commands; {len(commands) - len(below_minimum)} have a triplet; "
          f"{len(below_minimum)} are below the minimum")
    sys.exit(1 if below_minimum or unlisted or gone else 0)


if __name__ == "__main__":
    main()
