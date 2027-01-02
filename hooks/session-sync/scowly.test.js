'use strict';
// node --test hooks/session-sync/scowly.test.js
//
// ScOWLy's own faults for its SessionStart hook: a missing, crashing and hanging messages.sh. It runs the command
// of .claude/settings.json's front door. The hanging one waits for the sync's own time limit, 45 seconds.

const test = require('node:test');
const assert = require('node:assert');
const fs = require('fs');
const os = require('os');
const path = require('path');
const { spawnSync } = require('child_process');

const repo = path.resolve(__dirname, '../..');
const temp = () => fs.mkdtempSync(path.join(os.tmpdir(), 'scowly-sync-'));

// A project with a stand-in for messages.sh, or none, so that nothing real is pulled.
function project(script) {
  const folder = temp();
  fs.mkdirSync(path.join(folder, 'Messages'));
  if (script !== null) fs.writeFileSync(path.join(folder, 'Messages', 'messages.sh'), script);
  return folder;
}

// Calls the hook as Claude Code does at the start of a session.
function start(folder, home = temp()) {
  const run = spawnSync(process.execPath, [path.join(repo, 'compat/door.js'), __dirname], {
    input: JSON.stringify({ hook_event_name: 'SessionStart', source: 'startup', cwd: folder }),
    env: { ...process.env, CLAUDE_PROJECT_DIR: folder, AI_AGENT: '', AGENTJIG_OFF: '', AGENTJIG_HOME: home, LOCALAPPDATA: home },
    encoding: 'utf8',
    timeout: 60000, // what .claude/settings.json allows
  });
  assert.strictEqual(run.status, 0, `Claude Code must be able to start: ${run.error || run.stderr}`);
  return run.stdout ? JSON.parse(run.stdout) : null;
}

const offLine = /session-sync is off line: .+\. Claude Code works as normal/;

test('a missing messages.sh is said, and why', () => {
  const { systemMessage } = start(project(null));
  assert.match(systemMessage, offLine);
  assert.match(systemMessage, /messages\.sh is missing/);
});

test('a crashing messages.sh is said', () => {
  assert.match(start(project('exit 3\n')).systemMessage, offLine);
});

test('a hanging messages.sh is stopped and said', () => {
  assert.match(start(project('while :; do sleep 1; done\n')).systemMessage, offLine);
});

test('after three failures it stays off', () => {
  const home = temp();
  const folder = project('exit 3\n');
  for (let i = 0; i < 3; i++) assert.match(start(folder, home).systemMessage, offLine);
  assert.strictEqual(start(folder, home), null);
});

test('the file outside Claude Code turns it off', () => {
  const home = temp();
  fs.mkdirSync(path.join(home, 'darkfactory'));
  fs.writeFileSync(path.join(home, 'darkfactory', 'tools-off'), '');
  assert.strictEqual(start(project(null), home), null);
});

test('Claude Code calls it through the front door', () => {
  const settings = fs.readFileSync(path.join(repo, '.claude/settings.json'), 'utf8');
  assert.match(settings, /compat\/door\.js.*hooks\/session-sync/);
});
