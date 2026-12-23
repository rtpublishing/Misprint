// Use the same module order as the browser build. VM tests set up the game
// themselves, so omit the call that would start the browser animation loop.
const fs = require('node:fs');
const path = require('node:path');
const modules = require('../src/modules.json');

module.exports = function readGameSource({ music = true } = {}) {
  const source = modules
    .filter(name => music || name !== 'music')
    .map(name => fs.readFileSync(path.join(__dirname, '..', 'src', name + '.js'), 'utf8'))
    .join('\n;\n');
  const start = source.lastIndexOf('start().catch');
  if (start < 0) throw new Error('Cannot find browser startup in the game source.');
  return source.slice(0, start);
};
