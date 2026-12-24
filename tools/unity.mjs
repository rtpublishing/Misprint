// GitHub runners can check the project without a Unity installation or license.
import assert from 'node:assert/strict';
import {readFileSync, readdirSync, existsSync, statSync} from 'node:fs';
import {execFileSync} from 'node:child_process';
import {fileURLToPath} from 'node:url';

process.chdir(fileURLToPath(new URL('../MISPRINT/', import.meta.url)));
const read = path => readFileSync(path, 'utf8');
const guid = path => read(path).match(/^guid: ([0-9a-f]{32})$/m)?.[1];
const tracked = new Set(execFileSync('git',['ls-files','-z'],{encoding:'utf8'}).split('\0'));
const guids = new Set();
for (const path of tracked) {
  if (!path) continue;
  assert(!/^(Library|Temp|Logs|UserSettings|obj|Builds?)\//i.test(path), 'Remove generated file '+path);
  if (!path.startsWith('Assets/')) continue;
  if (path.endsWith('.meta')) {
    const id = guid(path);
    assert(id && !guids.has(id), 'Missing or repeated GUID in '+path);
    guids.add(id);
    assert(existsSync(path.slice(0,-5)), 'Orphaned metadata '+path);
  } else {
    assert(tracked.has(path+'.meta'), 'Commit metadata for '+path);
    assert(statSync(path).size > 0, 'Empty asset '+path);
    const pieces = path.split('/');
    while (pieces.pop() && pieces.length>1) {
      assert(tracked.has(pieces.join('/')+'.meta'), 'Missing folder metadata for '+path);
    }
  }
}
assert.match(read('ProjectSettings/ProjectVersion.txt'),/^m_EditorVersion: 7000\.0\.0b2$/m);
assert(read('ProjectSettings/EditorBuildSettings.asset').includes(guid('Assets/Midnight.unity.meta')));
assert(read('Assets/Midnight.unity').includes(guid('Assets/Scripts/Misprint.cs.meta')));
const deps = JSON.parse(read('Packages/manifest.json')).dependencies;
const locked = JSON.parse(read('Packages/packages-lock.json')).dependencies;
for (const [key,version] of Object.entries(deps)) assert.equal(locked[key]?.version,version,key);
const {rooms,floors} = JSON.parse(read('Assets/Resources/Campaign.json'));
assert.equal(floors.length,6);
assert.equal(new Set(floors.flatMap(f=>[f.a,f.b]).filter(Boolean)).size,12);
for (const [i,f] of floors.entries()) {
  assert(f.nodes.length>=18 && new Set(f.nodes).size===f.nodes.length);
  for (const id of f.nodes) {
    const r=rooms[id];
    if (r.art) assert(existsSync('Assets/Resources/Streets/Block'+r.art+'.jpg'));
    if (id===f.boss) continue;
    for (const d of r.doors) assert(rooms[d.to].doors.some(back=>back.to===id),r.name+' has no return link');
  }
  for (const branch of [f.west,f.east]) {
    const path = [...branch,floors[i+1]?.first].filter(Boolean);
    for (const [n,to] of path.entries()) {
      if (n) assert(rooms[path[n-1]].doors.some(d=>d.to===to),f.name+' lacks exit to '+to);
    }
  }
}
for (const texture of ['Ink.png','Cast.png',...readdirSync('Assets/Resources/Streets').filter(x=>x.endsWith('.jpg')).map(x=>'Streets/'+x)]) {
  assert(statSync('Assets/Resources/'+texture).size>1024,'Missing artwork '+texture);
}
console.log('Unity project verified. '+guids.size+' asset IDs, six connected floors and twelve bosses.');
