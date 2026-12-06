// Runs one Playwright config, shows its output live and keeps it in test-results/<name>.log.
// Usage: node scripts/run-e2e-group.mjs <name> <config-file>
// Exit code is Playwright's, so a failed group fails the npm script.
import { spawn } from 'node:child_process';
import { createWriteStream, mkdirSync } from 'node:fs';

const [name, config] = process.argv.slice(2);
if (!name || !config) {
  console.error('Usage: node scripts/run-e2e-group.mjs <name> <config-file>');
  process.exit(2);
}

mkdirSync('test-results', { recursive: true });
const log = createWriteStream(`test-results/${name}.log`);
const child = spawn('npx', ['playwright', 'test', '-c', config, ...process.argv.slice(4)], { shell: true });

for (const stream of [child.stdout, child.stderr]) {
  stream.on('data', (chunk) => {
    process.stdout.write(chunk);
    log.write(chunk);
  });
}
child.on('close', (code) => {
  log.end(`\n[${name}] exit code ${code}\n`);
  process.exit(code ?? 1);
});
