// Exercise the armory in a deterministic open room. Run node test/armory.cjs.
// Pass --sheet for the armory print and HUD proof.
const vm=require('node:vm'),fs=require('node:fs'),assert=require('node:assert/strict');
const {GlobalFonts,createCanvas,Path2D}=require('@napi-rs/canvas');
for(let n of ['Sans','Display','Condensed'])GlobalFonts.registerFromPath('art/'+n+'.ttf','Sea'+n);
const cv=createCanvas(1440,1400),write=process.argv.includes('--sheet');
const env={window:{Jukebox:{fx(){},mode(){}}},document:{querySelector:()=>cv,createElement:()=>createCanvas(1,1)},Path2D,assert,console,snap:n=>{if(write)fs.writeFileSync('test/'+n+'.jpg',cv.toBuffer('image/jpeg',92))}};
const source=['base','city','engine','island','action','arsenal'].map(f=>fs.readFileSync('src/'+f+'.js','utf8')).join('\n;\n');
function checks(){
 function actor(x,y,r=34,k='c'){
   return {x,y,k,r,hp:99999,max:99999,vx:0,vy:0,age:1,hit:0,ice:0,guard:0,stun:0}
 }
 function reset(id,range=280,r=36,kind='shot'){
   island={runs:[[-1120,-700,1120,700]],doors:[]};room=1;
   p={x:0,y:0,r:18,dir:0,last:'shot',alt:0,stock:0,charge:0,gun:0,kick:0};
   initGuns();giveGun(id);mobs=[actor(range,0,r),actor(range+155,54),actor(range+148,-61)];props=[];
   shots=[];bullets=[];parts=[];stain=[];firing=true;lt=kind==='ice';rt=kind==='blast';boss=null;cam={x:0,y:0,z:1};
 }
 function step(){
   const dt=1/120;t+=dt;stepGuns(dt);
   for(let s of shots){
    if(stepRound(s,dt))continue;
    s.x+=s.vx*dt;s.y+=s.vy*dt;s.life-=dt;
    if(s.life<=0||outside(s,32)){s.life=0;continue}
    let wall=props.find(b=>b.hp>0&&dist(s,b)<b.r+s.r-3);
    if(wall){breakProp(wall,s.n);s.life=0;continue}
    let e=mobs.find(m=>m.hp>0&&!s.memory?.has(m)&&dist(s,m)<m.r+s.r);
    if(e)hitRound(s,e);
    assert(Number.isFinite(s.x+s.y+s.vx+s.vy+s.life+s.n),'invalid shot #'+s.id);
   }
   shots=shots.filter(s=>s.life>0);
 }
 let records=[];
 for(let id=0;id<24;id++){
   for(let kind of ['shot','ice','blast']){
     reset(id,242,34,kind);
     const b=heldGun(),cap=b.ammo;
     gunShoot();assert.equal(b.ammo,cap-1);assert.equal(p.last,kind);
     for(let i=0;i<540;i++){
       step();
       if([1,18,32,65,95].includes(i))for(let sh of shots)assert.equal(paintRound(sh),true);
     }
     const damage=mobs.map(m=>99999-m.hp);
     assert(damage[0]>0&&Number.isFinite(damage[0]),guns[id].name+' failed on a target 242 units ahead');
     assert.equal(shots.length,0);
     if(kind==='shot')records.push(guns[id].name+' '+Math.round(damage[0])+' / '+Math.round(damage[1]+damage[2]));
   }
   reset(id);
   props=[{x:122,y:0,r:42,hp:40,type:'crate'}];gunShoot();
   for(let j=0;j<560;j++)step();
   assert.equal(shots.length,0,'expired shots still alive for '+id);
   assert.equal(heldGun().id,id);
   giveGun(id);assert.equal(heldGun().ammo,guns[id].max);
 }
 // Feed the same inputs through the game's full combat loop against a
 // stationary shielded block, including a switch while a round is in flight.
 for(let id=0;id<24;id++){
   reset(id,220,36,'ice');input='pad';aimX=1;aimY=0;mode='play';
   Object.assign(p,{inv:10,dash:0,cool:0,walk:0,face:0,bank:0,steps:0,hp:7,max:7,vx:0,vy:0,wakeAt:0,prevX:0,prevY:0,catchFlash:0,salvo:0});
   mobs.length=1;
   let target=mobs[0];Object.assign(target,{facing:0,stun:100,guard:1,k:'j'});
   for(let j=0;j<168;j++){firing=j<1;if(j===8)switchGun(1);sim(1/120)}
   assert(target.guard===0&&target.hp<99999,guns[id].name+' unable to break guard');
   assert(p.pack.every(w=>w.ammo>=0&&Number.isInteger(w.ammo)));
 }
 console.log('Integrated guard break after one Lift and switch on all 24 guns');
 console.log('Single trigger damage, first and secondary targets\n'+records.join('\n'));
 for(let [index,hero] of ['rabbit','pigeon','cat'].entries()){
   initGuns(hero);assert.equal(heldGun().id,index);assert.equal(heldGun().ammo,guns[index].max);
 }
 reset(4,88);heldGun().ammo=1;gunShoot();assert.equal(heldGun().ammo,0);
 gunShoot();assert.equal(heldGun().id,0);assert.equal(heldGun().ammo,guns[0].max-1);
 heldGun().ammo=0;gunShoot();assert.equal(p.last,'swipe');assert(mobs[0].hp<99999);
 giveGun(13);assert.equal(heldGun().id,13);giveGun(13);assert.equal(p.pack.length,3);
 reset(0,232);rt=true;p.stock=6;gunShoot();
 assert.equal(firedBack,6);assert.equal(p.stock,0);
 assert.equal(shots.filter(s=>s.kind==='comet').length,6);
 reset(4,450);mobs=[];gunShoot();for(let i=0;i<163;i++)step();
 assert(shots.length&&shots[0].n>guns[4].damage&&shots[0].vx<0);
 console.log('24 guns × 3 trigger states, expiry, crate collision, starters, refill, auto-switch, last resort, volley, bank OK');
 g.lineJoin='round';g.lineCap='round';
 rect(0,0,1440,1400,paper);
 for(let i=0;i<24;i++){
   let x=180+(i%4)*360,y=102+floor(i/4)*229;
   tf(x,y,-.085);drawGunArt(i,0,0,278);end();
   block(guns[i].name.toUpperCase(),x,y+95,30,black);
 }
 snap('Arsenal');
 rect(0,0,1440,1400,'#334465');
 for(let i=0;i<24;i++){
   reset(i);let x=180+(i%4)*360,y=61+floor(i/4)*156;
   tf(x-1129,y-665);gunHUD();end()
 }
 snap('GunHUD')
}
vm.runInNewContext(source+'\n;('+checks.toString()+')()',env);
