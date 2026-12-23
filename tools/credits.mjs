import { readFileSync } from 'node:fs';

export function parseCredits(markdown, author = '') {
  const lines = markdown.split(/\r?\n/).filter(line => line.trimStart().startsWith('|'));
  if (lines.length < 3) throw new Error('Missing contributor table in CREDITS.md');
  const handles = new Set();
  const rows = lines.slice(2).map(line => {
    const fields = line.trim().split('|').map(s => s.trim());
    const [before, handle, name, work, after] = fields;
    if (fields.length !== 5 || before || after || !name || !work ||
        !/^(@[a-z\d][a-z\d-]{0,38}|-)$/i.test(handle)) {
      throw new Error('Each credit needs a GitHub handle or dash, a name and a contribution.');
    }
    if (/[\x00-\x1f<>]/u.test(name + work) || [...name].length > 48 || [...work].length > 76) {
      throw new Error('Use plain text in CREDITS.md. Limit names to 48 characters and roles to 76.');
    }
    const key = handle.toLowerCase();
    if (key !== '-' && handles.has(key)) throw new Error('Update your existing credit instead of adding a duplicate.');
    handles.add(key);
    return [name, work];
  });
  if (author && !author.endsWith('[bot]') && !handles.has('@' + author.toLowerCase())) {
    throw new Error('Add your GitHub handle, public name and contribution to CREDITS.md before merging.');
  }
  return rows;
}

export function readCredits() {
  return parseCredits(readFileSync('CREDITS.md', 'utf8'), process.env.MISPRINT_PR_AUTHOR);
}
