import fs from 'node:fs';
import { readCredits } from './tools/credits.mjs';

const read = path => fs.readFileSync(path, 'utf8');
const types = { png: 'image/png', jpg: 'image/jpeg', ttf: 'font/ttf' };
function data(path) {
  const mime = types[path.split('.').pop()];
  return 'data:' + mime + ';base64,' + fs.readFileSync(path).toString('base64');
}

const images = { paper: data('art/paper.jpg'), title: data('art/title.jpg') };
for (const dir of ['cast', 'prop', 'hero', 'plates']) {
  for (const file of fs.readdirSync('art/' + dir).sort()) {
    if (!/\.(png|jpg)$/.test(file)) continue;
    const key = file.slice(0, -4);
    if (Object.hasOwn(images, key)) throw new Error('Duplicate image name: ' + key);
    images[key] = data('art/' + dir + '/' + file);
  }
}

const modules = JSON.parse(read('src/modules.json'));
const slots = {
  FONT: data('art/Sans.ttf'),
  TITLE: data('art/Display.ttf'),
  COND: data('art/Condensed.ttf'),
  TERMS: read('LICENSE.md').replaceAll('<', '&lt;'),
  LICENSE: read('art/OFL.txt'),
  PIVOTS: read('scenery/anchors.txt'),
  DATA: JSON.stringify(images),
  CREDITS: JSON.stringify(readCredits()).replaceAll('<', '\\u003c'),
  JS: modules.map(name => read('src/' + name + '.js')).join('\n;\n')
};

const game = read('src/shell.html').replace(/@@([A-Z]+)@@/g, (_, key) => {
  if (!Object.hasOwn(slots, key)) throw new Error('Unknown template slot: ' + key);
  return slots[key];
});
fs.writeFileSync('Misprint-Midnight.html', game);
console.log('Built Misprint-Midnight.html (' + Object.keys(images).length +
  ' images, ' + Math.round(Buffer.byteLength(game) / 1024) + ' KiB)');
