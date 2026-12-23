const {boot,run}=require('./routes.cjs'),vm=require('node:vm');
const ctx=boot(21)
vm.runInContext(`
begin();travel(2,-1);p.x=0;p.y=-128;rt=firing=true;
for(let i=0;i<120;i++)playerStep(1/120);
assert(flags.has("bridge2"));assert.equal(p.stock,3);assert.equal(firedBack,0);
rt=firing=false;playerStep(1/120);rt=firing=true;playerStep(1/120);assert.equal(firedBack,3);
for(const id of [1,5,6]){
 begin();travel(id,-1);let a=postHere();
 assert(walkable(a.x,a.y,20));
 p.x=a.x;p.y=a.y;assert(!courierUse());cleared.add(id);mobs=[];spawns=[];
 p.stock=1;assert(courierUse());assert(!delivered(id));assert(courierNote.s.includes('BARREL'));
 p.stock=6;assert(courierUse());assert(!courierUse());
 assert(delivered(id));assert.equal(p.stock,6-a.cost);
 if(id===1)assert(p.guard);
 if(id===6)assert(courierPace(p)<1);
 travel(4,-1);travel(id,-1);assert(delivered(id));
 begin();assert(!delivered(id))
}
`,ctx)
console.log('PASS one held press prints one bridge, 3 postboxes, stock, no double awards and reset')
for(let route of ['fast','east','both','showcase','tour'])for(let mouse of [true,false]){
 const a=run({route,mouse,seed:21,mail:true});
 console.log(route,a.control,a.mode,a.elapsed,a.damage,a.guns,a.flags.filter(f=>f.startsWith('post')))
 if(a.mode!=='win')process.exitCode=1
}
