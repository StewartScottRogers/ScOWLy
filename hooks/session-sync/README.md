# Session sync

A Claude Code `SessionStart` hook that brings the checkout up to date when a session starts, by running `sh Messages/messages.sh sync` behind the compatibility front door. It does what the direct hook did, and can go off line without harm. It needs Node.js and the `sh` that comes with Git.

## Put it in a project

From AgentJig.Claude:

```
node compat/install.js session-sync <project folder>
```

It takes the place of the direct call to `messages.sh sync` and changes nothing else.

## Turn it off

| To turn off | Do |
|---|---|
| This tool | Create the file `.agentjig/off-session-sync` in your home folder |
| Every AgentJig tool | Create the file `%LOCALAPPDATA%\darkfactory\tools-off`, or set `AGENTJIG_OFF=1` before starting Claude Code |

With it off, nothing pulls when a session starts. The start script's own pull still runs.

## Remove it

```
node compat/install.js session-sync <project folder> --remove
```

The direct call comes back, as it was.

## When it breaks

The session starts all the same, and says that session sync is off line. After three failures in a row it stays off until it or Claude Code changes, or you delete `.agentjig/session-sync.failures` in your home folder. Not reaching GitHub is not a failure: it says so and tries again next time.
