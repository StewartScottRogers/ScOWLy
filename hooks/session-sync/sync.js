'use strict';
// Brings the checkout up to date when a session starts: runs `Messages/messages.sh sync`. Called by compat/door.js.

const fs = require('fs');
const path = require('path');
const { spawnSync } = require('child_process');

const input = JSON.parse(fs.readFileSync(0, 'utf8'));
if (input.hook_event_name !== 'SessionStart') throw new Error('the host sent no SessionStart event');
if (typeof input.cwd !== 'string') throw new Error('the host sent no folder');

const project = path.resolve(process.env.CLAUDE_PROJECT_DIR || input.cwd);
const script = path.join(project, 'Messages', 'messages.sh');
// A folder with no messages has nothing to sync. The test kit's sample is such a folder: it must not pull anything.
if (!fs.existsSync(path.join(project, 'Messages'))) process.exit(0);
if (!fs.existsSync(script)) throw new Error('Messages/messages.sh is missing');

const run = spawnSync('sh', [script.replace(/\\/g, '/'), 'sync'], { encoding: 'utf8', timeout: 45000, windowsHide: true });
if (run.error) throw new Error(`the sync did not run: ${run.error.message}`);
// The script ends with 1 when GitHub cannot be reached, and says so. That is not a fault of this tool.
const said = (run.stdout || '').trim();
if (run.status !== 0 && !(run.status === 1 && said)) {
  throw new Error(`the sync ended with code ${run.status}: ${(run.stderr || '').trim().split('\n')[0]}`);
}
if (said) {
  process.stdout.write(JSON.stringify({ hookSpecificOutput: { hookEventName: 'SessionStart', additionalContext: said } }));
}
