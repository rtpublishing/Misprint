// Keep the tests isolated. Each loads the game into its own VM and process.
import { spawnSync } from 'node:child_process';
import { fileURLToPath } from 'node:url';

const root = fileURLToPath(new URL('../', import.meta.url));
const quick = process.argv.includes('--quick');
const suites = quick
  ? [['routes', 'geometry'], ['ecology']]
  : [
      ['routes'], ['delivery'], ['ecology'], ['arcades'], ['armory'],
      ['input'], ['render'], ['ground'], ['impact'], ['residents']
    ];

function run(...args) {
  console.log('\n> node', ...args);
  const child = spawnSync(process.execPath, args, { cwd: root, stdio: 'inherit' });
  if (child.error) throw child.error;
  if (child.signal) throw new Error(`${args[0]} stopped by ${child.signal}`);
  if (child.status !== 0) process.exit(child.status ?? 1);
}

// Always test a fresh bundle, even if an older HTML file is still on disk.
run('tools/unity.mjs');
run('build.mjs');
run('test/credits.mjs');
for (const [name, ...args] of suites) run(`test/${name}.cjs`, ...args);
console.log(`\nPassed ${suites.length} Misprint suites.`);
