<!-- Copyright (c) 2026 Stewart Rogers. -->
# Running factory shifts

`Factory/README.md` says what the factory is. This is how to run it without losing work, as Surly's shifts taught.

- Source the pinned programs first (`Re-pinning.md`, step 3), or every verify gate records "not found".
- Check free memory first.
- Start the runner detached from the session: one started as a session's background command dies with it.
- `factory.py` runs one task at a time in each lane. Run tasks of kind `factory` alone: their scope gate fails on any file changed elsewhere meanwhile.
- To stop a review loop, stop the loop's shells first and `factory.py` second.
- If a runner dies during a task: stop its agent, remove the half-written recipe, set its row in `Book/editorial/plan.yml` back to planned, and move the task to `Backlog/` with a Log line.
- Commit a shift with `git add -A Factory/Tasks` and `git add -u Book Factory`, and new recipe files by name.
