#!/usr/bin/env python3
# Copyright (c) 2026 Stewart Rogers. Apache License 2.0. See ../LICENSE-CODE.txt.
"""Build the book from every recipe's recipe.yml and recipe.adoc.

For each recipe it writes, into the recipe's .generated/ folder: attributes.adoc
(metadata and verification status as AsciiDoc attributes), solution.adoc (the
solution commands and their expected output, as the book shows them),
claims.adoc (every other case as a checked claim), and beside the recipe run.sh
and run.ps1 (the solution, runnable by a reader on either platform). A recipe
whose solution is a C# program (schema 2, ADR-0008) shows the program's source
before the commands, and its run scripts call `dotnet run`. A recipe whose
solution is MCP calls shows each call, what it saves and what it must answer,
and gets mcp.json (a client configuration for scowl-mcp) in place of the run
scripts. Then it
writes generated/ at the book root (identity, spine, index.json, by-protocol)
and renders out/scowly.html and out/recipes/<key>.html with Asciidoctor.

Usage:  python3 build/build.py [--only KEY ...]
        --only renders just those recipes' pages and not the whole book (the factory's per-task
        check, which a full build at the end of the shift completes); every generated file is
        still written.
Needs:  python3 with PyYAML; asciidoctor on PATH (npm install -g asciidoctor)
"""
import json, re, shlex, shutil, subprocess, sys
from pathlib import Path
import yaml
from recipes import (BOOK, without_asciidoc_marks, PS_DIR, recipes, book_values, server_commands, solution_servers, setup_commands, seed_commands, solution_case, case_command,
                     programs, case_env, versions_text, mcp_hosts, fixture_times, protocols_and_features)

GEN, OUT = BOOK / "generated", BOOK / "out"


def shell_block(lines, lang="shell"):
    return f"[source,{lang}]\n----\n" + "\n".join(lines) + "\n----\n"


def partial_words(reason):
    """A reason from verify_results.py as it reads after "it": "not run on macos" -> "was not run on macOS"."""
    for plain, name in {"windows": "Windows", "linux": "Linux", "macos": "macOS"}.items():
        reason = re.sub(rf"\b{plain}\b", name, reason)
    return "was " + reason if reason.startswith("not run") else reason


def mcp_config(spec):
    """mcp.json: scowl-mcp as an MCP client starts it."""
    # A host build/packages.yml pins at a version is started from nuget.org, as a reader would
    # (ADR-0010): dnx <package>@<version> --yes. One not published there yet is a command on PATH.
    pins = yaml.safe_load((Path(__file__).resolve().parent / "packages.yml").read_text(encoding="utf-8")) or {}

    def host(command, package):
        version = pins.get(package)
        options = spec["mcp-args"]
        return ({"command": "dnx", "args": [f"{package}@{version}", "--yes", "--", *options]} if version not in (None, "*")
                else {"command": command, "args": options})

    servers = {}
    if "scowl-mcp" in mcp_hosts(spec):
        servers["scowl"] = host("scowl-mcp", "ScOWLy.ScOWL.Mcp")
    return json.dumps({"mcpServers": servers}, indent=2) + "\n"


def expected_lines(case, observed=None):
    """What a case prints: its exact output, or for a pattern what the last verify run saw (observed,
    from verified.yml, ADR-0030), or the pattern itself when no run has been recorded."""
    exp = case["expect"]
    if "stdout-matches" in exp and observed is not None:
        return printable(observed).rstrip("\n").split("\n")
    out = []
    if "stdout" in exp:
        out += exp["stdout"].rstrip("\n").split("\n")
    elif "stdout-matches" in exp:
        out.append(f"(output matching /{exp['stdout-matches']}/)")
    return out


def printable(text):
    """Output fit for a page: a tab as it is, any other control character as its \\x code."""
    return "".join(ch if ch in "\n\t" or ord(ch) >= 32 and ord(ch) != 127 else f"\\x{ord(ch):02x}"
                   for ch in text.replace("\r\n", "\n"))


def source_block(recipe, program):
    """A C# program's source, as the book shows it."""
    return (f".{program}\n[source,csharp]\n----\n"
            + (recipe / program).read_text(encoding="utf-8").rstrip("\n") + "\n----\n")


def mono(text):
    """Literal monospace for a table cell: no replacements (=> stays =>), no attribute
    references, and an escaped | does not end the cell. `+...+` cannot hold a +, nor begin or end
    with a space, so such text goes through pass:c[...], where only ] needs escaping."""
    text = text.replace("|", r"\|")
    if "+" not in text and text == text.strip():
        return "`+" + text + "+`"
    return "`pass:c[" + text.replace("]", r"\]") + "]`"


CELL_LINES = 12      # lines of one observed output the claims table shows


def observed_cell(text):
    """Observed output in a table cell, one line of monospace per line printed."""
    lines = printable(text).strip("\n").split("\n")
    cut = len(lines) > CELL_LINES
    shown = [mono(line) if line.strip() else "{empty}" for line in lines[:CELL_LINES]]
    return " +\n".join(shown + (["(and more)"] if cut else []))


def speaker(case):
    """Who prints the solution's output, in the sentence before it."""
    if "program" in case:
        return "the program"
    return f"`{case['run'].split()[0]}`"


def fixture_files(spec):
    """Every file a recipe's run needs, in order: the recipe's fixtures, then the solution case's own."""
    files = dict(spec.get("fixtures") or {})
    files.update(solution_case(spec).get("fixtures") or {})
    return files


def sh_quote(text):
    return "'" + text.replace("'", "'\\''") + "'"


def fixture_lines_sh(files, shown=()):
    """Shell lines that make the recipe's files, so nothing a command uses appears unannounced:
    mkdir for the folders (a .keep placeholder is only its folder), printf for a one-line file, a
    quoted heredoc for a longer one. A file in `shown` (the prose includes it in full) is named,
    not repeated."""
    folders, lines = [], []
    for path in files:
        parent = path.rsplit("/", 1)[0] if "/" in path else ""
        if parent and parent not in folders:
            folders.append(parent)
    if folders:
        lines.append("mkdir -p " + " ".join(shlex.quote(f) for f in folders))
    for path, content in files.items():
        if path.endswith("/.keep") or path == ".keep":
            continue
        target = shlex.quote(path)
        if path in shown:
            lines.append(f"# save {path}, shown in this recipe, here")
        elif content == "":
            lines.append(f": > {target}")
        elif content.endswith("\r\n") and not set("\r\n") & set(content.replace("\r\n", "")):
            # Every line ends CRLF (mail): the lines as they read, and awk adds each CR as it writes.
            body = content[:-2].split("\r\n")
            end = "EOF"
            while end in body:
                end += "_"
            lines += [f"awk '{{printf \"%s\\r\\n\", $0}}' > {target} <<'{end}'"] + body + [end]
        elif any(ch == "\r" or (ord(ch) < 32 and ch not in "\n\t") for ch in content):
            # Another mix of line ends, or bytes a shell string cannot hold (STOMP's NUL): printf's
            # own escapes say each one, in octal.
            fmt = "".join("\\\\" if ch == "\\" else "%%" if ch == "%" else "\\n" if ch == "\n"
                          else f"\\{ord(ch):03o}" if ord(ch) < 32 and ch != "\t" else ch for ch in content)
            lines.append(f"printf {sh_quote(fmt)} > {target}")
        elif not content.endswith("\n"):
            lines.append(f"printf '%s' {sh_quote(content)} > {target}")
        elif content.count("\n") == 1:
            lines.append(f"printf '%s\\n' {sh_quote(content[:-1])} > {target}")
        else:
            body = content[:-1].split("\n")
            end = "EOF"
            while end in body:
                end += "_"
            lines += [f"cat > {target} <<'{end}'"] + body + [end]
    return lines


def time_lines_sh(times):
    """Shell lines that give a fixture the modification time fixture-times names (touch -t is POSIX)."""
    return [f"touch -t {when:%Y%m%d%H%M} {shlex.quote(path)}" for path, when in times.items()]


def time_lines_ps(times):
    """The same for run.ps1. -Force finds a file whose name starts with a dot on Linux and macOS."""
    return [f"(Get-Item -Force -LiteralPath '{path.replace(chr(39), chr(39) * 2)}').LastWriteTime = [datetime]'{when:%Y-%m-%dT%H:%M:00}'"
            for path, when in times.items()]


def env_lines_sh(env):
    """The lines that set the solution's environment variables, for sh (ADR-0010 here)."""
    return [f"export {name}={sh_quote(text)}" for name, text in env.items()]


def env_lines_ps(env):
    return [f"$env:{name} = {ps_string(text)}" for name, text in env.items()]


def ps_string(text):
    """A PowerShell double-quoted string holding text exactly, line ends included, whatever the
    line endings of the .ps1 file that holds it."""
    for a, b in (("`", "``"), ("$", "`$"), ('"', '`"'), ("\r", "`r"), ("\n", "`n"), ("\t", "`t"), ("\0", "`0")):
        text = text.replace(a, b)
    text = "".join(f"$([char]{ord(ch)})" if ord(ch) < 32 else ch for ch in text)
    return f'"{text}"'


def fixture_lines_ps(files):
    """The same files for run.ps1, written byte for byte (no BOM, no CRLF) with WriteAllText."""
    lines = []
    folders = []
    for path in files:
        parent = path.rsplit("/", 1)[0] if "/" in path else ""
        if parent and parent not in folders:
            folders.append(parent)
    if folders:
        lines.append("New-Item -ItemType Directory -Force -Path " + ", ".join("'" + f.replace("'", "''") + "'" for f in folders) + " | Out-Null")
    for path, content in files.items():
        if path.endswith("/.keep") or path == ".keep":
            continue
        lines.append(f"[IO.File]::WriteAllText((Join-Path $PWD '{path.replace(chr(39), chr(39) * 2)}'), {ps_string(content)})")
    return lines


def write_recipe_files(recipe, spec):
    gen = recipe / ".generated"
    gen.mkdir(exist_ok=True)
    # The fixtures, on disk, so a reader can run run.sh from the folder as checked out.
    for rel_path, content in (spec.get("fixtures") or {}).items():
        f = recipe / rel_path
        f.parent.mkdir(parents=True, exist_ok=True)
        f.write_text(content, encoding="utf-8", newline="")   # exactly as written: no CRLF on Windows
    values = book_values(spec)
    sol = solution_case(spec)
    servers = solution_servers(spec, values)   # only those the solution talks to
    v = spec["verified"]

    # attributes.adoc: everything the prose or the renderer might want to show.
    attrs = [f":recipe-key: {spec['key']}", f":recipe-status: {v.get('status', 'draft')}",
             f":recipe-tier: {spec['tier']}", f":recipe-protocols: {', '.join(spec['protocols'])}"]
    attrs.append(f":recipe-surface: {spec['surface']}")
    if v.get("status") == "verified":
        attrs.append(f":recipe-verified: {versions_text(v)}, {v['date']}, {', '.join(v['platforms'])}")
    (gen / "attributes.adoc").write_text("// Generated by build.py from recipe.yml. Do not edit.\n"
                                         + "\n".join(attrs) + "\n", encoding="utf-8")

    # solution.adoc: the commands as the book shows them, then what they print.
    observed = v.get("observed") or {}
    sol_cmd = case_command(sol, values)
    setup = setup_commands(spec, values)
    seed = seed_commands(spec, values)
    # Every file the commands use is made in front of the reader (no file appears unannounced):
    # a file the prose already shows in full is named instead of repeated.
    files = fixture_files(spec)
    adoc = (recipe / "recipe.adoc").read_text(encoding="utf-8")
    shown = {n for n in files if f"include::{n}[" in adoc}
    times = fixture_times(spec)
    cmds = fixture_lines_sh(files, shown) + time_lines_sh(times) + setup + [s + " &" for s in servers] + seed + env_lines_sh(case_env(sol, values)) + [sol_cmd]
    printed = expected_lines(sol, observed.get(sol["id"]))
    status_note = ""
    if v.get("status") == "verified":
        status_note = (f"\n[.verified]\n_Verified against {versions_text(v)} on "
                       f"{', '.join(v['platforms'])}, {v['date']}._\n")
    elif v.get("status") == "partial":
        status_note = (f"\nNOTE: Every claim passed against {versions_text(v)}, {v['date']}, but this recipe is not "
                       f"counted as verified: it {' and '.join(partial_words(r) for r in v['partial'])}.\n")
    elif v.get("status") == "broken":
        status_note = (f"\nWARNING: This recipe failed verification against {versions_text(v)} on "
                       f"{', '.join(v['platforms'])}, {v['date']}; do not rely on it until it is fixed.\n")
    else:
        status_note = ("\nNOTE: Draft: this build has no verify result for the recipe as it stands. "
                       "It is new, or changed since the last verify run against the pinned releases.\n")
    program = source_block(recipe, sol["program"]) + "\n" if "program" in sol else ""
    who = speaker(sol)
    quiet = not any(expected_lines(sol))
    said = (f"{who[0].upper()}{who[1:]} prints nothing and exits {sol['expect'].get('exit', 0)}." if quiet
            else f"{who[0].upper()}{who[1:]} prints:")
    (gen / "solution.adoc").write_text(
        "// Generated by build.py from recipe.yml. Do not edit.\n" + program + shell_block(cmds)
        + f"\n{said}\n\n" + ("" if quiet else shell_block(printed, "text")) + status_note, encoding="utf-8")

    # claims.adoc: every non-solution case, as a checked claim with its command and result.
    rows = []
    for c in spec["cases"]:
        if c is sol:
            continue
        mark = {"pass": "✔", "fail": "✘", "skipped": "–"}.get((v.get("cases") or {}).get(c["id"]), "·")
        result = f"exit {c['expect'].get('exit', 0)}"
        if c["id"] in observed:
            result += ", printed:" + (" +\n" + observed_cell(observed[c["id"]]) if observed[c["id"]].strip() else " nothing")
        elif "stdout-matches" in c["expect"]:
            result += ", prints text matching the pattern " + mono(c["expect"]["stdout-matches"])
        elif any(expected_lines(c)):
            result += ", prints " + mono(" ".join(expected_lines(c)))
        elif c["expect"].get("stdout") == "":
            result += ", prints nothing"
        command = mono(case_command(c, values))
        if c.get("platforms"):
            names = {"windows": "Windows", "linux": "Linux", "macos": "macOS"}
            command = command + " (" + " and ".join(names[p] for p in c["platforms"]) + " only)"
        if c.get("env"):
            command += ", with " + " and ".join(f"`{k}` set to {mono(v)}" for k, v in case_env(c, values).items())
        if c.get("restart"):
            command = "after restarting " + ", ".join(f"`{n}`" for n in c["restart"]) + ": " + command
        rows.append(f"| {mark} | {str(c['claim']).replace('|', chr(92) + '|')} | {command} | {result}")
    claims = ("// Generated by build.py from recipe.yml. Do not edit.\n"
              ".Checked claims\n[cols=\"1,6,6,3\",options=\"header\"]\n|===\n| | Claim | Command | Result\n"
              + "\n".join(rows) + "\n|===\n") if rows else "// No checked claims beyond the solution.\n"
    if any(c["id"] in observed for c in spec["cases"] if c is not sol):
        claims += ("\n\"Printed\" is the output seen in the last verify run, with its ports and folder written as this "
                   "book writes them. Dates, identifiers and timings differ from run to run; the test checks the part "
                   "that does not, with the pattern in the recipe{apos}s `recipe.yml`.\n")
    # The servers the claims use that the Solution has not shown (a default server beside a
    # loosened one, for instance), so a reader can run every claim as printed.
    others = [s for s in server_commands(spec, values) if s not in servers]
    if others and rows:
        claims += "\nThe claims also use these servers, started the same way:\n\n" + shell_block([s + " &" for s in others])
    # The source of every program a claim runs that the Solution has not already shown.
    for prog in programs(spec):
        if prog != sol.get("program"):
            claims += "\n" + source_block(recipe, prog)
    (gen / "claims.adoc").write_text(claims, encoding="utf-8")

    # run.sh and run.ps1: the solution, for a reader to run. Run as a file, each works in its own folder.
    # Pasted into a shell, it has no folder: then it stays where the reader is. Without the test,
    # PowerShell 7 went to the home folder and wrote the fixtures there.
    head = f"# Copyright (c) 2026 Stewart Rogers. Apache License 2.0. See Book/LICENSE-CODE.txt.\n# Generated by build.py from recipe.yml for recipe {spec['key']}. Do not edit.\n"
    sh = ["#!/usr/bin/env sh", head.rstrip(), "set -e", 'case "$0" in *run.sh) cd "$(dirname "$0")" ;; esac'] + fixture_lines_sh(files) + time_lines_sh(times) + setup
    for s in servers:
        sh.append(s + " &")
    # A solution that is meant to fail must not end the script before the server is stopped.
    fails = "expect" in sol and sol["expect"].get("exit", 0) != 0
    sh += (["sleep 1"] if servers else []) + seed + env_lines_sh(case_env(sol, values)) + [sol_cmd + (" || true" if fails else "")] + (["kill $(jobs -p)"] if servers else [])
    (recipe / "run.sh").write_text("\n".join(sh) + "\n", encoding="utf-8", newline="\n")
    (recipe / "run.sh").chmod(0o755)
    # Setup lines run through cmd, so a redirect writes bytes, not Windows PowerShell 5.1's UTF-16.
    ps_values = {**values, "null": "NUL", "dir": PS_DIR}
    # {{dir}} (ADR-0025): the script's folder as a file:// URL path, computed where the script runs.
    uses_dir = "{{dir}}" in (recipe / "recipe.yml").read_text(encoding="utf-8")
    ps_dir = ["$scowlyDir = '/' + ((Get-Location).Path.Replace([char]92, [char]47).Replace(' ', '%20'))"] if uses_dir else []
    ps = [head.rstrip(), "if ($PSScriptRoot) { Set-Location $PSScriptRoot }"] + ps_dir + fixture_lines_ps(files) + time_lines_ps(times) + [
        "cmd /c '" + c.replace("'", "''") + "'" for c in setup_commands(spec, ps_values)]
    for i, s in enumerate(servers):
        exe, *args = s.replace("{{null}}", "NUL").split()
        ps.append(f"$server{i} = Start-Process {exe} -ArgumentList {', '.join(repr(a) for a in args)} -PassThru -NoNewWindow")
    ps_cmd = case_command(sol, ps_values)
    ps += seed_commands(spec, ps_values) if not servers else []
    if servers:
        ps.append("Start-Sleep 1")
        ps += seed_commands(spec, ps_values) + env_lines_ps(case_env(sol, ps_values))
        ps.append("try { " + ps_cmd + " } finally { "
                  + "; ".join(f"Stop-Process $server{i}" for i in range(len(servers))) + " }")
    else:
        ps += env_lines_ps(case_env(sol, ps_values)) + [ps_cmd]
    ps_text = "\n".join(ps) + "\n"
    # Windows PowerShell 5.1 reads letters outside ASCII wrongly unless the script starts with a byte order mark.
    (recipe / "run.ps1").write_text(ps_text, encoding="utf-8" if ps_text.isascii() else "utf-8-sig", newline="\n")
    if spec["surface"] == "mcp":
        # mcp.json: the host, for a reader's own MCP client; run.sh runs the C# agent.
        (recipe / "mcp.json").write_text(mcp_config(spec), encoding="utf-8", newline="\n")


def problem_sentence(recipe):
    text = (recipe / "recipe.adoc").read_text(encoding="utf-8")
    m = re.search(r"==== Problem\s+(.+?)\n\n", text, re.S)
    return without_asciidoc_marks(" ".join(m.group(1).split())) if m else ""


def run(cmd):
    # Resolve the program through PATH and PATHEXT: npm installs asciidoctor as a .cmd on
    # Windows, which a bare name does not reach.
    exe = shutil.which(cmd[0])
    if not exe:
        sys.exit(f"{cmd[0]} not found on PATH (npm install -g asciidoctor)")
    r = subprocess.run([exe] + cmd[1:], capture_output=True, text=True)
    if r.returncode:
        sys.exit(r.stderr or r.stdout)
    if r.stderr.strip():
        print(r.stderr.strip(), file=sys.stderr)


def feature_options(protocol):
    """The options of a feature with no command of its own (ADR-0023), as protocols.yml lists them."""
    options = protocol.get("options") or []
    if not options:
        return "no options of its own"
    return ("option " if len(options) == 1 else "options ") + ", ".join(f"`{o}`" for o in options)


def protocols_appendix(by_proto):
    """The Protocols: every protocol the recipes use, numbered, with its URL schemes, the standard
    that defines it, a summary, its sources and how many recipes use it (references/protocols.yml)."""
    data = protocol_rows(by_proto)
    wire, features = protocols_and_features(data)
    cell = lambda t: str(t).replace("|", "\\|")
    rows = [f"| {p['number']} | <<{p['id']},{cell(p['name'])}>> +\n{', '.join(f'`{s}`' for s in p['schemes'])} | "
            f"{cell(p['standard'])} | {cell(p['summary'])} | {', '.join(f'<<{c}>>' for c in p['cites'])} | {len(p['recipes'])}"
            for p in data]
    sections = []
    for p in data:
        sections.append(
            f"\n[[{p['id']}]]\n=== {p['number']}. {p['name']}\n\n"
            f"{p['summary']}\n\n"
            + f"Command:: {', '.join(f'`scowl {s}`' for s in p['schemes'])}\n"
            + f"Kind:: {p['standard']}\n"
            f"Sources:: {', '.join(f'<<{c}>>' for c in p['cites'])}\n\n"
            + (f".Recipes that use it: {len(p['recipes'])}\n" + "".join(f"* <<{k}>>\n" for k in p["recipes"])
               if p["recipes"] else "No recipe uses it yet.\n"))
    return ("[appendix]\n[[_the_protocols]]\n== The Commands\n\n"
            f"The {len(wire)} `scowl` commands, each with what it does and its "
            "sources in the bibliography. Each has a section of its own below, with the recipes that use it. "
            "A command with no recipe yet is planned.\n\n"
            "[cols=\"1,4,4,6,3,1\",options=\"header\"]\n|===\n| No. | Command | Kind | Summary | Sources | Recipes\n"
            + "\n".join(rows) + "\n|===\n"
            # Each section carries the protocol's own number, as the table does, so AsciiDoc's
            # appendix numbering (A.1, A.2) is off for them and back on after.
            + "\n:sectnums!:\n" + "".join(sections) + "\n:sectnums:\n")


SCORE_WEIGHTS = {"use": 0.4, "need": 0.3, "open": 0.15, "ease": 0.15}


# The lists of what might come: commands (ADR-0004), features of the commands there are (ADR-0005), and
# database engines for ScOWL-Nest, the test databases (ADR-0007).
TO_COME = {
    "command": {
        "file": "candidate-protocols.yml", "title": "Commands to Come", "anchor": "_commands_to_come", "prefix": "candidate-",
        "column": "Command", "count": "candidates",
        "intro": "Commands that ScOWL and this book do not have yet: a list to pick from when adding new ones. "
                 "Every name is a proposal, and none is promised. An entry leaves the list when ScOWL adopts it, "
                 "for The Commands appendix and recipes of its own.",
        "order": "in the order that a reader needs them: get an ontology, trust it, look around in it, ask, keep it true, "
                 "share it, and go beyond one database",
    },
    "feature": {
        "file": "features-to-come.yml", "title": "Features to Come", "anchor": "_features_to_come", "prefix": "feature-",
        "column": "Feature", "count": "candidates",
        "intro": "What the commands that ScOWL has could learn: more databases, more file formats, and more kinds of question. "
                 "A new command belongs in <<_commands_to_come>>. Nothing here is promised. Each entry says what ScOWL does today, "
                 "and leaves the list when ScOWL can do it.",
        "order": "in the order that ScOWL does its work: install it, connect to a database, read the ontology, link the tables, "
                 "understand the words, ask, and read the answers. Working safely and working with agents come after, because they "
                 "add to all of the rest",
    },
    "engine": {
        "file": "engines-to-come.yml", "title": "Database Engines to Come", "anchor": "_database_engines_to_come", "prefix": "engine-",
        "column": "Engine", "count": "candidates",
        "intro": "Database engines that ScOWL-Nest may add. https://github.com/StewartScottRogers/ScOWL-Nest[ScOWL-Nest] starts loaded, "
                 "throwaway databases to test with. Today it has SQL Server, PostgreSQL, MariaDB, MySQL, Firebird, Oracle Database Free, SQLite and DuckDB. "
                 "These are candidates: none is built, chosen or scheduled, and none was run for this list.\n\n"
                 "This list is not about what ScOWL can read. By its own account ScOWL reads all eight engines that ScOWL-Nest has "
                 "(no recipe in this book runs it on Oracle), "
                 "and the databases that it might read later are in <<_features_to_come>>.",
        "order": "those that can wait",
        "standard": "License", "rank": "The rank says what to build first.",
        "open": "how open its license is (open, 15%)", "need": "how much testing needs it (need, 30%)",
    },
}


def to_come_data(kind):
    return yaml.safe_load((BOOK / "references" / TO_COME[kind]["file"]).read_text(encoding="utf-8"))


def to_come_rows(kind):
    """The entries of one list (Surly's ADR-0024), each with its score and anchor id: candidates
    ranked by score, highest first, then the rejected ones, also by score. Ties go by name."""
    data, where = to_come_data(kind), TO_COME[kind]["file"]
    groups = {g["id"] for g in data.get("groups") or []}
    rows = []
    for c in data["candidates"]:
        if set(c["scores"]) != set(SCORE_WEIGHTS) or c["status"] not in ("candidate", "rejected"):
            sys.exit(f"{where}: {c['name']} needs scores {sorted(SCORE_WEIGHTS)} and status candidate or rejected")
        if c["status"] == "candidate" and c.get("group") not in groups:
            sys.exit(f"{where}: {c['name']} needs a group that is listed under groups")
        score = round(sum(c["scores"][k] * w for k, w in SCORE_WEIGHTS.items()), 2)
        rows.append({**c, "score": score, "id": TO_COME[kind]["prefix"] + c["schemes"][0]})
    ids = [c["id"] for c in rows]
    if len(ids) != len(set(ids)):
        sys.exit(f"{where}: two entries have the same schemes")
    rows.sort(key=lambda c: (c["status"] != "candidate", -c["score"], c["name"].lower()))
    rank = 0
    for c in rows:
        if c["status"] == "candidate":
            rank += 1
            c["rank"] = rank
    return rows


def to_come_groups(kind):
    """The groups in the file's order, each with its candidates by rank. A group with none left is not shown."""
    chosen = [c for c in to_come_rows(kind) if c["status"] == "candidate"]
    groups = [{**g, "candidates": [c for c in chosen if c["group"] == g["id"]]} for g in to_come_data(kind).get("groups") or []]
    return [g for g in groups if g["candidates"]]


def to_come_appendix(kind):
    """One of the appendices of what might come: the groups, each ranked, then the rejected."""
    about = TO_COME[kind]
    rows = to_come_rows(kind)
    chosen = [c for c in rows if c["status"] == "candidate"]
    rejected = [c for c in rows if c["status"] == "rejected"]
    head = f"[appendix]\n[[{about['anchor']}]]\n== {about['title']}\n\n"
    if not rows:
        return head + "None are listed yet: the first round of research fills this list.\n"
    groups = to_come_groups(kind)
    # The text is plain: no character of it is AsciiDoc's.
    cell = lambda text: str(text).replace("|", "{vbar}")
    serves = {"scowl": "The scowl command line", "mcp": "AI agents (scowl-mcp)", "both": "The scowl command line and AI agents (scowl-mcp)"}

    def section(c):
        s = c["scores"]
        is_rejected = c["status"] == "rejected"
        place = "" if is_rejected else f"Rank:: {c['rank']} of {len(chosen)}\n"
        today = f"Today:: {cell(c['today'])}\n" if "today" in c else ""
        needs = f"What it needs:: {cell(c['needs'])}\n" if "needs" in c else ""
        source = f" ({c['url']}[source])" if "url" in c else ""
        return (f"\n[[{c['id']}]]\n==== {c['name']}\n\n"
                f"What it is:: {cell(c['what'])}\n"
                f"{today}"
                f"{'Why it was rejected' if is_rejected else 'Why it was chosen'}:: {cell(c['why'])}\n"
                f"{place}"
                f"Score:: {c['score']:.2f} (use {s['use']}, need {s['need']}, open {s['open']}, ease {s['ease']})\n"
                f"{needs}"
                f"{about.get('standard', 'Standard')}:: {c['standard']}{source}\n"
                f"{'' if 'for' not in c else 'For:: ' + serves[c['for']] + chr(10)}"
                f"Researched:: {c['researched']}\n")

    def group_section(g):
        table = "\n".join(f"| <<{c['id']},{cell(c['name'])}>> | {cell(c['what'])} | {c['rank']}" for c in g["candidates"])
        return (f"\n=== {g['title']}\n\n{g['about']}\n\n"
                f"[cols=\"4,8,1\",options=\"header\"]\n|===\n| {about['column']} | What it is | Rank\n{table}\n|===\n"
                + "".join(section(c) for c in g["candidates"]))

    first = "".join(f". <<{c['id']},{c['name']}>>\n" for c in chosen[:5])
    return (head + f"{about['intro']}\n\n"
            + (f"The {len(chosen)} candidates are in {len(groups)} groups, {about['order']}." if len(groups) > 1 else f"There are {len(chosen)} candidates.")
            + (f" The {len(rejected)} rejected ideas come last, with the reasons, so that nobody has to think of them again." if rejected else "")
            + "\n\n"
            f"{about.get('rank', 'The rank is another order: what to build first.')} Each entry is scored from 1 to 10 on four questions, and ranked by the weighted sum: "
            f"how many people would use it (use, 40%); {about.get('need', 'how much a reader needs it (need, 30%)')}; "
            f"{about.get('open', 'how open and stable its standard is (open, 15%, and 5 where there is none)')}; and how little work it is to build (ease, 15%). "
            "The scores are judgments, not measurements.\n\n"
            + (f"The first five to build are:\n\n{first}" if len(chosen) > 5 else "")
            + "\n:sectnums!:\n"
            + "".join(group_section(g) for g in groups)
            + ("\n=== Rejected\n" if rejected else "")
            + "".join(section(c) for c in rejected)
            + "\n:sectnums:\n")


# What can be downloaded: references/downloads.yml. build.py's appendix and site.py's contents both read it from here.
DOWNLOADS_TITLE = "Docker Images and NuGet Packages"
DOWNLOADS_ENGINES = [("postgres", "PostgreSQL", True), ("sqlserver", "SQL Server", True), ("mariadb", "MariaDB", True),
                     ("mysql", "MySQL", True), ("firebird", "Firebird", True), ("oracle", "Oracle Database Free", True)]
NEST = "https://github.com/StewartScottRogers/ScOWL-Nest"
SIGN_IN = "gh auth token | docker login ghcr.io -u StewartScottRogers --password-stdin"


def downloads():
    """The packages, each with its version and command, and the images grouped by engine."""
    data = yaml.safe_load((BOOK / "references" / "downloads.yml").read_text(encoding="utf-8"))
    pinned = yaml.safe_load((BOOK / "build" / "packages.yml").read_text(encoding="utf-8"))
    packages = []
    for p in data["packages"]:
        version = p.get("version") or pinned[p["name"]]
        packages.append({**p, "version": version, "get": p["get"].format(version=version),
                         "url": f"https://www.nuget.org/packages/{p['name']}/{version}"})
    engines = [(name, reads, [i for i in data["images"] if i["engine"] == key]) for key, name, reads in DOWNLOADS_ENGINES]
    return packages, engines


# No recipe runs Oracle: its image in ScOWL-Nest is private (CLAUDE.md: never write that something works until a recipe shows it).
ORACLE_NOTE = "ScOWL's own documentation says that it reads this engine. No recipe in this book runs it."

def downloads_appendix():
    packages, engines = downloads()
    text = ("[appendix]\n[[_downloads]]\n== " + DOWNLOADS_TITLE + "\n\n"
            f"Test databases come from {NEST}[ScOWL-Nest], and each image holds one dataset, loaded. "
            "The heading of each engine says whether ScOWL can read it.\n\n"
            "[IMPORTANT]\n====\nThe SQL Server and Oracle images are private: only the owner of ScOWL-Nest can pull them. "
            f"Everybody else builds their own, with {NEST}/blob/master/Docs/BuildYourOwn.md[ScOWL-Nest's instructions].\n====\n\n"
            ":sectnums!:\n\n=== NuGet Packages\n\n")
    for p in packages:
        text += f"{p['url']}[{p['name']}] {p['version']}:: {p['holds']}\n+\n----\n{p['get']}\n----\n\n"
    text += ("=== Docker Images\n\nGet an image with `docker pull` and its address. "
             f"The owner signs in first for a private one:\n\n----\n{SIGN_IN}\n----\n")
    for name, reads, images in engines:
        private = all(i["private"] for i in images)
        note = "ScOWL reads this engine." if reads else "ScOWL cannot read this engine yet."
        if reads and images[0]["engine"] == "oracle":
            note = ORACLE_NOTE
        text += (f"\n==== {name}\n\n{note}"
                 f"{' These images are private.' if private else ''}\n\n")
        for i in images:
            text += f"{i['holds']} ({i['dataset']}): {i['server']}, {i['tables']} tables, {i['rows']} rows::\n+\n----\n{i['address']}\n----\n\n"
    return text + ":sectnums:\n"


def protocol_rows(by_proto):
    """references/protocols.yml, numbered, each with its anchor id and the recipes of all its schemes,
    in book order. build.py's appendix and site.py's contents both read it from here."""
    data = yaml.safe_load((BOOK / "references" / "protocols.yml").read_text(encoding="utf-8"))["protocols"]
    rows = []
    for n, p in enumerate(data, 1):
        keys = []
        for s in p["schemes"]:
            keys += [k for k in by_proto.get(s, []) if k not in keys]
        rows.append({**p, "number": n, "id": "protocol-" + p["schemes"][0].replace("+", "-"), "recipes": keys})
    return rows


def version_attributes():
    """AsciiDoc attributes for the versions a reader installs (ADR-0010), so the preface's install
    commands follow every re-pin: {scowly-scowl-version} and the like from packages.yml, one per
    package pinned at a version, and {scowl-release} (the GitHub release tag) from pins.yml."""
    here = Path(__file__).resolve().parent
    pins = yaml.safe_load((here / "packages.yml").read_text(encoding="utf-8")) or {}
    lines = [f":{name.lower().replace('.', '-')}-version: {v}" for name, v in pins.items() if v not in (None, "*")]
    release = re.search(r"^scowl:\s*[0-9a-f]{40}\s*#\s*ScOWL\s+(v[0-9][^\s,]*)", (here / "pins.yml").read_text(encoding="utf-8"), re.M)
    if release:
        lines.append(f":scowl-release: {release.group(1)}")
    return "".join(line + "\n" for line in lines)


def foreword_attribute():
    """:has-foreword: once the author has written one, so that book.adoc shows no empty heading."""
    text = (BOOK / "front-matter" / "foreword.adoc").read_text(encoding="utf-8")
    written = [l for l in text.splitlines() if l.strip() and not l.startswith(("//", "[", "="))]
    return ":has-foreword:\n" if written else ""


def main():
    import argparse
    ap = argparse.ArgumentParser(description="Build the book.")
    ap.add_argument("--only", action="append", metavar="KEY",
                    help="render only this recipe's page, and not the whole book (repeat for several)")
    only = set(ap.parse_args().only or [])
    if only - {spec["key"] for _, _, _, spec in recipes(only)}:
        sys.exit(f"--only: no recipe named {', '.join(sorted(only - {s['key'] for _, _, _, s in recipes(only)}))}")
    GEN.mkdir(exist_ok=True)
    (OUT / "recipes").mkdir(parents=True, exist_ok=True)
    ident = yaml.safe_load((BOOK / "book.yml").read_text(encoding="utf-8"))
    (GEN / "identity.adoc").write_text(
        f"= {ident['title']}: {ident['subtitle']}\n{ident['author']}\n"
        f":publisher: {ident['publisher']}\n:edition: {ident['edition']}\n"
        f":copyright: {ident['copyright']}\n:revnumber: {ident['edition']}\n:revdate: {ident['year']}\n"
        + version_attributes() + foreword_attribute(), encoding="utf-8")

    spine, index, by_proto = [], [], {}
    seen_part = seen_chapter = None
    # --only reads only those recipes, so a half-written recipe elsewhere cannot stop it.
    for part, chapter, recipe, spec in recipes(only or None):
        if part != seen_part:
            spine.append(f"include::../{part.relative_to(BOOK).as_posix()}/part.adoc[]\n\n")
            seen_part = part
        if chapter != seen_chapter:
            spine.append(f"include::../{chapter.relative_to(BOOK).as_posix()}/chapter.adoc[]\n\n")
            seen_chapter = chapter
        write_recipe_files(recipe, spec)
        rel = (recipe / "recipe.adoc").relative_to(BOOK).as_posix()
        spine.append(f"include::../{rel}[]\n\n")
        v = spec["verified"]
        index.append({
            "key": spec["key"], "title": spec["title"], "problem": problem_sentence(recipe),
            "protocols": spec["protocols"], "tier": spec["tier"], "surface": spec["surface"],
            "scowl-options": spec.get("scowl-options", []),
            "api-types": spec.get("api-types", []),
            "programs": [f"{recipe.relative_to(BOOK).as_posix()}/{p}" for p in programs(spec)],
            "exit-codes": spec.get("exit-codes", []), "references": spec.get("references", []),
            "claims": [without_asciidoc_marks(c["claim"]) for c in spec["cases"]],
            "status": v.get("status", "draft"), "verified": {k: v[k] for k in ("versions", "date", "platforms", "partial", "evidence") if k in v},
            "part": part.name, "chapter": chapter.name,
            "source": rel, "spec": f"{recipe.relative_to(BOOK).as_posix()}/recipe.yml",
            "run": f"{recipe.relative_to(BOOK).as_posix()}/{'mcp.json' if 'mcp' in solution_case(spec) else 'run.sh'}",
            "mcp-tools": spec.get("mcp-tools", []),
            "rendered": f"out/recipes/{spec['key']}.html"})
        for p in spec["protocols"]:
            by_proto.setdefault(p, []).append(spec["key"])
        single = GEN / f"recipe-{spec['key']}.adoc"
        single.write_text("include::identity.adoc[]\n:doctype: article\n:xrefstyle: short\n:icons: font\n"
                          ":source-highlighter: highlight.js\n:experimental:\n\n"
                          f"include::../{rel}[leveloffset=-1]\n\ninclude::../references/bibliography.adoc[]\n",
                          encoding="utf-8")
        if not only or spec["key"] in only:
            run(["asciidoctor", "-o", str(OUT / "recipes" / f"{spec['key']}.html"), str(single)])

    if only:
        # The spine, index and appendix cover the whole book; only a whole build writes them.
        print(f"rendered {', '.join(sorted(only))}; the whole book was not rendered")
        return
    (GEN / "spine.adoc").write_text("".join(spine), encoding="utf-8")
    (GEN / "index.json").write_text(json.dumps({"book": ident, "recipes": index}, indent=2), encoding="utf-8")
    (GEN / "by-protocol.adoc").write_text("// Generated. Do not edit.\n" + protocols_appendix(by_proto), encoding="utf-8")
    (GEN / "candidate-protocols.adoc").write_text("// Generated. Do not edit.\n" + to_come_appendix("command"), encoding="utf-8")
    (GEN / "features-to-come.adoc").write_text("// Generated. Do not edit.\n" + to_come_appendix("feature"), encoding="utf-8")
    (GEN / "engines-to-come.adoc").write_text("// Generated. Do not edit.\n" + to_come_appendix("engine"), encoding="utf-8")
    (GEN / "downloads.adoc").write_text("// Generated. Do not edit.\n" + downloads_appendix(), encoding="utf-8")
    run(["asciidoctor", "-o", str(OUT / "scowly.html"), str(BOOK / "book.adoc")])
    print(f"{len(index)} recipe(s); book at {OUT / 'scowly.html'}; index at {GEN / 'index.json'}")


if __name__ == "__main__":
    main()
