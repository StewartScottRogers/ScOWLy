#!/usr/bin/env python3
# Copyright (c) 2026 Stewart Rogers. Apache License 2.0. See ../LICENSE-CODE.txt.
"""Get the pinned ScOWL programs ready for verify, on this machine or in CI.

A program whose package build/packages.yml pins at a version is installed from nuget.org as a .NET tool,
which is what a reader installs. One with no package yet (null) is built from the ScOWL commit in
build/pins.yml. Everything goes into folders under --out, and nothing global changes. Writes <out>/env.sh
for a shell; --github-env exports the same values to a GitHub Actions job.

Usage:  python3 build/fetch_pins.py --out DIR [--scowl-src PATH] [--mcp] [--github-env]
        --scowl-src is any ScOWL clone that has the pinned commit (default: ScOWL beside this repository).
        Its working files are neither used nor changed: the commit is exported with git archive.
Then:   . DIR/env.sh && python3 build/verify.py ...
Needs:  the .NET 10 SDK, and git and a ScOWL clone while a program is built from source.
"""
import argparse, io, os, re, shlex, subprocess, sys, tarfile
from pathlib import Path
from recipes import BOOK, pinned_packages

EXE = ".exe" if os.name == "nt" else ""
# package, command, verify.py's variable, and the project to build while the package is not published
SCOWL = ("ScOWLy.ScOWL", "scowl", "SCOWLY_SCOWL", "Hosts/ScOWL/ScOWL.Console")
MCP = ("ScOWLy.ScOWL.Mcp", "scowl-mcp", "SCOWLY_SCOWL_MCP", "Hosts/Mcp/ScOWL.Mcp")


def run(command, what):
    r = subprocess.run(command, capture_output=True, text=True, encoding="utf-8", errors="replace")
    if r.returncode:
        sys.exit(f"{what} failed: {(r.stderr or r.stdout).strip()}")


def pinned_commit():
    found = re.search(r"^scowl:\s*([0-9a-f]{40})\b", (BOOK / "build" / "pins.yml").read_text(encoding="utf-8"), re.M)
    return found.group(1) if found else sys.exit("pins.yml must name a 40-character scowl commit")


def install(package, command, version, folder):
    """Install one .NET tool at exactly this version, unless the folder already holds it."""
    program = folder / (command + EXE)
    if not program.exists():
        run(["dotnet", "tool", "install", package, "--version", version, "--tool-path", str(folder)], f"{package} {version}")
    return program


def export_source(clone, commit, folder):
    """The pinned commit's files, without touching the clone's own working files."""
    if folder.exists():
        return folder
    r = subprocess.run(["git", "-C", str(clone), "archive", "--format=tar", commit], capture_output=True)
    if r.returncode:
        sys.exit(f"{clone} does not have ScOWL commit {commit}: clone https://github.com/StewartScottRogers/ScOWL "
                 "beside this repository, or fetch in it, or name a clone with --scowl-src")
    unfinished = folder.with_name(folder.name + ".unfinished")
    with tarfile.open(fileobj=io.BytesIO(r.stdout)) as tar:
        tar.extractall(unfinished, filter="data")
    unfinished.rename(folder)
    return folder


def build(project, command, folder):
    program = folder / (command + EXE)
    if not program.exists():
        run(["dotnet", "build", str(project), "-c", "Release", "-o", str(folder), "-v", "q", "--nologo"], f"building {command}")
    return program


def main():
    ap = argparse.ArgumentParser(description="Get the pinned ScOWL programs for verify.")
    ap.add_argument("--out", required=True, help="a folder for the programs and env.sh")
    ap.add_argument("--scowl-src", default=str(BOOK.parent.parent / "ScOWL"), help="a ScOWL clone that has the pinned commit")
    ap.add_argument("--mcp", action="store_true", help="also get scowl-mcp, for mcp recipes")
    ap.add_argument("--github-env", action="store_true", help="export the paths to a GitHub Actions job")
    args = ap.parse_args()
    out, pins, env = Path(args.out).resolve(), pinned_packages(), {}
    out.mkdir(parents=True, exist_ok=True)
    for package, command, variable, project in [SCOWL] + ([MCP] if args.mcp else []):
        version = pins.get(package)
        # Each version and commit has a folder of its own, so a new pin never finds an old program.
        if version:
            program, how = install(package, command, str(version), out / "tools" / f"{command}-{version}"), f"{package} {version}"
        else:
            commit = pinned_commit()
            source = export_source(args.scowl_src, commit, out / "src" / commit[:12])
            program, how = build(source / project, command, out / "bin" / f"{command}-{commit[:12]}"), f"source {commit[:12]}"
        if not program.exists():
            sys.exit(f"{command}: {program} is missing")
        env[variable] = program.as_posix()
        print(f"{command}: {how}: {program}")
    (out / "env.sh").write_text("".join(f"export {k}={shlex.quote(v)}\n" for k, v in env.items()),
                                encoding="utf-8", newline="\n")
    if args.github_env:
        with open(os.environ["GITHUB_ENV"], "a", encoding="utf-8") as f:
            f.writelines(f"{k}={v}\n" for k, v in env.items())


if __name__ == "__main__":
    main()
