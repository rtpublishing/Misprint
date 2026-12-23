import assert from 'node:assert/strict';
import { readFileSync } from 'node:fs';
import { parseCredits } from '../tools/credits.mjs';

const table = '| GitHub | Name in game | Contribution |\n| --- | --- | --- |\n';
const row = '| @first-fork | Jules | Extra controller bindings |\n';
const friend = '| - | Screen Name | Testing |\n';
assert.deepEqual(parseCredits(table + row + friend, 'First-Fork'), [
  ['Jules', 'Extra controller bindings'], ['Screen Name', 'Testing']
]);
assert.throws(() => parseCredits(table + row, 'other'), /GitHub handle/);
assert.throws(() => parseCredits(table + row + row), /duplicate/);
assert.throws(() => parseCredits(table + row.replace('Jules', '</script>')), /plain text/);
assert.throws(() => parseCredits(table + row.replace('Jules', '')), /Each credit/);
console.log('PASS: public handles, contributor roles, credit validation');

const html = readFileSync('Misprint-Midnight.html', 'utf8');
const terms = readFileSync('LICENSE.md', 'utf8').replaceAll('<', '&lt;');
assert.ok(html.includes('<template id="misprint-terms"><pre>' + terms + '</pre></template>'),
  'Include the complete collaboration terms in the standalone build.');
assert.ok(html.includes(readFileSync('art/OFL.txt', 'utf8')), 'Missing font notices');
console.log('PASS: collaboration terms and font notices in the standalone build');
