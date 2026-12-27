# Copyright (c) 2026 Stewart Rogers. Apache License 2.0. See ../../Book/LICENSE-CODE.txt.
"""Program-task pointers in a committed file, on a stand-in for ScOWL's task board (ScOWL has none yet)."""
import shutil, sys, tempfile
from pathlib import Path
import scratch_book

ROOT = scratch_book.make()          # a copy: this checkout is never changed
import program_tasks as pt
from recipes import recipes

# What the boards of Surl, Curl and Snip share: `task-board.ps1 new` makes a task and prints its ID and path.
BOARD_SCRIPT = r"""
param([string]$Command, [string]$Title, [string]$Pipeline, [string]$Touches)
$board = Join-Path $env:CLAUDE_PROJECT_DIR 'Tasks/Backlog'
$number = @(Get-ChildItem $board -Filter 'BL-*.md').Count + 1
$name = "BL-$number-task.md"
Set-Content (Join-Path $board $name) "# $Title`n`n## Goal`n`nTemplate.`n`n## Log`n`n- created`n"
Write-Output "BL-$number  Tasks/Backlog/$name"
"""
tmp = Path(tempfile.mkdtemp(prefix="scowly-pointers-"))
board = tmp / "ScOWL"
(board / "Tasks" / "Backlog").mkdir(parents=True)
(board / "Tasks" / "Done").mkdir()
script = board / ".claude" / "skills" / "task-board" / "task-board.ps1"
script.parent.mkdir(parents=True)
script.write_text(BOARD_SCRIPT, encoding="utf-8")
repos = {"scowl": str(board)}
pointers = tmp / "Program-Tasks.yml"

results = []
def check(name, cond):
    results.append(bool(cond)); print(("PASS " if cond else "FAIL ") + name)

key = scratch_book.KEYS[0]
recipe, spec = next((r, s) for _, _, r, s in recipes({key}))
broken = dict(spec, verified={"status": "broken", "date": "2026-12-27", "platforms": ["windows"],
                              "versions": {"scowl": "0.1.0"}, "cases": {"solution": "fail"},
                              "failures": ["solution: expected exit 0, got 7"]})
faults = {key: {"program": "scowl", "reason": "Test only: a stand-in board."}}

lines = pt.file_tasks([(recipe, broken)], repos, "2026-12-27", faults, pointers)
print("  " + "\n  ".join(lines))
saved = pt.load_pointers(pointers)
check("one task filed", len(lines) == 1 and "filed" in lines[0])
check("the pointer is in the committed file", [p["board"] for p in saved.get(key, [])] == ["ScOWL"])
task = board / saved[key][0]["file"]
text = task.read_text(encoding="utf-8")
check("the task holds the failure and the recipe", "expected exit 0, got 7" in text and "scowl status" in text)
check("the task keeps the board's log and adds a line", "- created" in text and "Filed by the ScOWLy book factory" in text)

again = pt.file_tasks([(recipe, broken)], repos, "2026-12-27", faults, pointers)
check("a second run files nothing", len(again) == 1 and "already on" in again[0])
book = pt.file_tasks([(recipe, broken)], repos, "2026-12-27", {key: {"program": "book", "reason": "x"}}, tmp / "none.yml")
check("a fault of the book files nothing", book == [])

# The runner's gate reads the file.
import factory as f
f.load_pointers = lambda: pt.load_pointers(pointers)
ctx = {"text": f"key: x\nrecipe: {key}\n", "cfg": {"boards": {"ScOWL": str(board)}}}
check("program-task gate passes", f.program_tasks_exist(ctx) == "")
done = board / "Tasks" / "Done" / task.name
shutil.move(task, done)
check("gate still passes after the board moves its task", f.program_tasks_exist(ctx) == "")
done.unlink()
check("gate fails when the task is gone", "no such task" in f.program_tasks_exist(ctx))

# Passing again closes the loop.
closed = pt.drop_closed([key, "some-other-recipe"], pointers)
check("a verified recipe's pointer is removed", pt.load_pointers(pointers) == {} and len(closed) == 1)
check("nothing to drop is a no-op", pt.drop_closed([key], pointers) == [])
check("the file keeps its header", pointers.read_text(encoding="utf-8").startswith("# Copyright"))
check("filing writes no verified.yml", not (recipe / "verified.yml").exists())

shutil.rmtree(tmp, ignore_errors=True)
scratch_book.remove(ROOT)
print(f"{sum(results)} of {len(results)} passed")
sys.exit(0 if all(results) else 1)
