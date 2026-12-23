// Run with node test/ecology.cjs. Isolated simulation fixtures. Use
// routes.cjs separately for full runs driven entirely by controller inputs.
const vm=require('node:vm');
const {boot}=require('./routes.cjs');
function scenarios(){
 const dt=1/120;
 let shifts=0,sites=0,starts=0;
 function stage(id=1){
   mx=my=aimX=aimY=0;lt=rt=firing=false;input='pad';
   begin();travel(id,-1);
   p.x=p.y=p.vx=p.vy=p.dir=p.inv=0;
   if(!boss){spawns=[];mobs=[];props=[];wave=island.waves.length-1}
 }
 function run(seconds){
   for(let i=0;i<Math.ceil(seconds/dt);i++)sim(dt)
 }
 assert.equal(rooms.length,19);assert.equal(rooms[15].name,'Overprint');
 for(const a of rooms.filter(row=>row.sites)){
   begin();travel(a.id,-1);
   assert.equal(a.sites.length,a.waves.length);
   for(let k=0;k<=Number(!!a.bridge);k++){
     if(k)flags.add('bridge'+room);
     const {grid}=streetGrid('audit');
     const reached=new Set([grid[0]]);
     for(const n of reached)for(const neighbor of n.links)reached.add(neighbor);
     assert.equal(reached.size,grid.length,a.name+' has an isolated path at roller clearance');
   }
   for(wave=0;wave<a.waves.length;wave++){
     shifts++;
     assert.equal(a.sites[wave].length,a.waves[wave].length);
     a.sites[wave].forEach(([x,y],slot)=>{
       sites++;
       const r=kinds[a.waves[wave][slot]][2];
       assert(walkable(x,y,r+7),a.name+' spawn on missing ground');
       assert(!props.some(b=>hyp(b.x-x,b.y-y)<b.r+r+9),a.name+' spawn in cover')
     });
     for(let d of a.doors){
       // Every approach and every scheduled wave, including reverse entry.
       p.x=d.bx-d.sx*75;p.y=d.by-d.sy*75;spawns=[];nextWave();
       for(let s of spawns){
         starts++;
         assert(s.wait>=.33&&s.wait<1.1);
         assert(dist(s,p)>285,a.name+' unsafe entry');
         assert(!spawns.some(v=>v!==s&&dist(s,v)<130),a.name+' overlapping shift');
         assert(walkable(s.x,s.y,kinds[s.kind][2]))
       }
     }
   }
   // Prove ordinary streets never mint a gun and their doors stay shut
   // between shifts even when an entire formation dies in the same tick.
   begin();travel(a.id,-1);
   const roster=[];
   for(let frame=0;frame<700&&!cleared.has(room);frame++){
     assert(exits().every(d=>!d.open));
     sim(dt);
     for(let m of mobs)if(m.hp>0){
       roster.push(m.k);hurt(m,10000,'boom',0)
     }
   }
   assert(cleared.has(room));assert.equal(roster.join(''),a.waves.join(''));
   assert.equal(drops.length,0,a.name+' gave a free weapon');
 }
 assert.equal(shifts,19);
 for(const id of [16,17,18]){
   begin();travel(id,-1);
   assert.equal(drops.length,1);const drop=drops[0];
   assert(island.cache.includes(drop.id));
   p.x=drop.x;p.y=drop.y;run(.1);
   assert.equal(nearbyGun(),drop);
   assert.equal(p.pack.length,1,'walking over a gun equipped it');
   const prev=island.doors[0].to;
   travel(prev,id);travel(id,prev);
   assert.equal(drops[0],drop,'pickup changed when returning');
   assert.equal(takeGun(),false,'pickup out of reach');
   p.x=drop.x;p.y=drop.y;
   assert(takeGun());assert.equal(takeGun(),false);assert.equal(heldGun().id,drop.id);
   travel(prev,id);travel(id,prev);assert.equal(drops.length,0,'duplicated secret cache')
 }
 begin();travel(7,-1);skipDuel();hurt(boss,100000,'boom',0);run(2.3);
 assert.equal(drops.length,2);assert.equal(drops[0].id,11);assert(drops[1].id!==11);
 assert.equal(heldGun().id,0);
 p.x=drops[0].x;p.y=drops[0].y;assert(takeGun());assert(!takeGun());assert.equal(drops.length,0);
 // A real catch can reload an empty gun. A full ink reservoir cannot be
 // farmed as an automatic reload. Back-facing shots are not intercepted.
 stage();heldGun().ammo=0;p.stock=5;lt=true;
 pellet(p,0,0,10,0,100,0);pellet(p,0,0,10,0,100,0);pellet(p,0,0,10,0,-100,0);
 playerStep(dt);assert.equal(stolen,1);assert.equal(p.stock,6);
 assert(heldGun().ammo>0&&heldGun().ammo<10);assert.equal(bullets.length,2);
 let ammunition=heldGun().ammo;
 playerStep(dt);assert.equal(heldGun().ammo,ammunition);
 p.stock=4;playerStep(dt);assert.equal(bullets.length,1);assert.equal(bullets[0].x,-100);
 // A clean delivery street and a salvage each pay exactly once, at clear.
 // The first address is affordable without perfect trigger discipline.
 stage(1);p.stock=0;run(.6);assert.equal(p.stock,2);run(1);assert.equal(p.stock,2);
 Object.assign(p,{x:postHere().x,y:postHere().y});assert(courierUse());
 assert(delivered(1)&&p.guard);assert.equal(p.stock,0);
 travel(0,1);travel(1,0);run(.6);assert.equal(p.stock,0,'duplicate delivery bonus');
 stage(5);p.stock=0;hitHero(p);p.hp=p.max;run(.6);
 assert.equal(p.stock,1,'healing cannot restore the clean bonus');
 stage(6);p.stock=0;lt=true;
 for(let i=0;i<3;i++)pellet(p,0,0,10,0,101+i,0);
 playerStep(dt);assert.equal(p.stock,3);assert.equal(stolen,3);
 // Spend every reclaimed shot before clearing the district.
 lt=false;rt=true;gunShoot();rt=false;assert.equal(p.stock,0);
 run(.6);assert.equal(p.stock,3,'multiple catches should pay one extra bottle');
 Object.assign(p,{x:postHere().x,y:postHere().y});assert(courierUse());
 assert(delivered(6));assert.equal(p.stock,0);
 pellet(p,0,120,10,0,p.x+88,p.y);
 const bullet=bullets[0],origin=bullet.x;sim(dt);
 assert(abs(bullet.x-origin-.64)<1e-5);assert.equal(bullet.age,dt);
 stage(3);p.stock=0;lt=true;pellet(p,0,0,10,0,106,0);run(.6);
 assert.equal(p.stock,2,'non-delivery street paid a bonus');
 stage(1);p.stock=5;run(.6);assert.equal(p.stock,6);
 // The stamp locks to an address. Moving to a new one can make it hit
 // a second worker instead. Its ice guard breaks before impact.
 stage();let stamp=spawn('j',-318,0);
 assert(streetCue(stamp,318));p.y=240;
 const worker=spawn('c',0,0);
 ordinary(stamp,.96);
 assert.equal(p.hp,p.max);assert(worker.hp<worker.max);assert.equal(bullets.length,7);
 assert.equal(stamp.lane.y,0);assert.equal(stamp.lane.x,0);
 stage();stamp=spawn('j',-303,0);streetCue(stamp,303);
 hurt(stamp,5,'ice',0);assert.equal(stamp.guard,0);assert.equal(stamp.wind,0);
 run(.7);assert.equal(bullets.length,0);assert.equal(p.hp,p.max);
 stage();stamp=spawn('j',-308,0);streetCue(stamp,308);
 ordinary(stamp,1);assert.equal(p.hp,p.max-1);
 // An unprinted bridge separates the same two positions. Only the glider
 // can reach that address, until the player changes the actual floor.
 stage(2);p.y=-587;
 const air=spawn('b',0,-84),drum=spawn('r',0,-84);
 assert(chargeLane(air,dist(air,p)));
 assert.equal(chargeLane(drum,dist(drum,p)),null);
 flags.add('bridge2');assert(chargeLane(drum,dist(drum,p)));
 stage();p.x=130;
 let glider=spawn('b',-241,0);assert(streetCue(glider,371));
 ordinary(glider,.55);ordinary(glider,.1);assert.equal(bullets.length,2);
 assert(glider.rush>0);hurt(glider,1,'ice',0);assert.equal(glider.rush,0);
 stage();glider=spawn('b',10,0);glider.age=1;
 p.dash=.2;p.stock=0;heldGun().ammo=0;sim(dt);
 assert.equal(glider.hp,0);assert.equal(p.stock,1);assert(heldGun().ammo>0);
 run(.6);assert.equal(p.stock,4,'glider recovery should qualify as a salvage');
 // A roller cannot change course after its windup. It goes through crates
 // and its own coworkers. The white strip can hurt, be rolled, or reprinted.
 stage();p.x=135;
 const roller=spawn('r',-280,0),shutter=spawn('c',-37,0);
 props=[{type:'crate',x:-135,y:0,r:41,hp:39}];
 assert(streetCue(roller,415));p.y=252;
 ordinary(roller,.8);
 for(let i=0;i<105&&roller.rush>0;i++){ordinary(roller,dt);blankStep(dt)}
 assert.equal(roller.y,0);assert(roller.x>200);assert(roller.stun>0);
 assert(props[0].hp<=0);assert(shutter.hp<=0);assert.equal(blanks.length,1);
 p.x=-121;p.y=0;p.dash=.2;blankStep(dt);assert.equal(p.hp,p.max);
 p.dash=0;blankStep(dt);assert.equal(p.hp,p.max-1);
 gunRound(0,'blast',0,1,900);blankStep(dt);assert.equal(blanks.length,0);
 stage();const anchored=spawn('r',-300,5);streetCue(anchored,dist(p,anchored));
 hurt(anchored,1,'blast',0);assert.equal(anchored.guard,1);
 hurt(anchored,1,'blast',0);assert.equal(anchored.wind,0);assert.equal(anchored.guard,0);
 // Belts and tides carry workers, but never move a locked telegraph.
 stage(3);let mover=spawn('c',0,-475);p.y=-475;
 localRules(.1);assert(mover.x>10&&p.x>10);
 mover.wind=.2;let anchoredX=mover.x;
 localRules(.1);assert.equal(mover.x,anchoredX);
 stage(5);mover=spawn('c',0,0);localRules(.1);assert(mover.y>0&&p.y>0);
 stage(4);roomTime=1.84;p.y=280;
 const hit=spawn('c',0,0);hit.age=1;localRules(.1);assert(hit.hp<=0);
 p.y=0;flags.add('post5');localRules(.1);assert.equal(p.hp,p.max);
 flags.delete('post5');localRules(.1);assert.equal(p.hp,p.max-1);
 return {shifts,sites,starts,workers:['shutter','stamp','glider','roller'],weapons:'3 caches + Hound, manual pickup'}
}
console.log('District checks',vm.runInContext('('+scenarios.toString()+')()',boot()));
