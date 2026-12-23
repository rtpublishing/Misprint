const vm=require('vm'),assert=require('node:assert/strict'),fs=require('fs'),{GlobalFonts,createCanvas,Path2D,loadImage}=require('@napi-rs/canvas');
for(let n of ['Sans','Display','Condensed'])GlobalFonts.registerFromPath('art/'+n+'.ttf','Sea'+n);
async function run(){
 const board=createCanvas(1280,720);board.style={};
 const src=require('./source.cjs')();
 const imgs={};
 for(const d of ['','cast/','prop/','hero/','plates/'])for(const k of fs.readdirSync('art/'+d))if(/\.(jpg|png)$/.test(k))imgs[k.slice(0,-4)]=await loadImage(fs.readFileSync('art/'+d+k))
 const math=Object.create(Math);let seed=46;math.random=()=>((seed=Math.imul(seed,1664525)+1013904223>>>0)/4294967296);
 const c={Math:math,console,assert,imgs,anchors:JSON.parse(fs.readFileSync('scenery/anchors.txt','utf8')),window:{},navigator:{getGamepads:()=>[]},Path2D,requestAnimationFrame:()=>{},document:{querySelector:()=>board,createElement:()=>createCanvas(1,1),addEventListener(){}},localStorage:{getItem:()=>0,setItem(){}},snap:x=>fs.writeFileSync('test/impact-'+x+'.jpg',board.toBuffer('image/jpeg',92))};
 vm.createContext(c);
 vm.runInContext(src,c);
 vm.runInContext(`
 Object.assign(img,imgs);mast();begin();travel(1,-1);mode='play';
 p.x=-150;p.y=0;cam=follow();p.inv=3;
 spawns=[];mobs=[];props=[];wave=1;roomTime=t=time=3;opening=0;
 let enemy=spawn('j',150,0);enemy.age=1.2;enemy.stun=4;parts=[];
 let ticks=n=>{for(let i=0;i<n;i++)sim(1/120)};
 let draw=x=>{paint();snap(x)};
 let screenTap=a=>{let b=point(projectX(a.x),projectY(a.y*SY-26));assert(dist(a,b)<1e-7,'lens inverse')};
 mouse.x=projectX(enemy.x);mouse.y=projectY(-26);firing=true;lt=true;
 ticks(5);draw("muzzle");firing=lt=false;ticks(24);draw("break");screenTap(enemy);
 let s=freeze,at=t,clock=runTime;
 assert(s>0);pause();frame(90);frame(400);assert.equal(freeze,s);assert.equal(t,at);assert.equal(runTime,clock);
 resume();ticks(1);assert(t===at&&freeze<s);assert.equal(runTime,clock);ticks(28);
 hurt(enemy,80,'blast',0);ticks(1);draw('kill');ticks(13);draw('killAfter');ticks(16);
 p.inv=0;hitHero({x:p.x+15,y:p.y,vx:-600,vy:0});draw('ouch');assert(freeze>0);
 let x0=lens.x,y0=lens.y,z0=lens.z;at=t;tick0=runTime;
 ticks(10);assert.equal(runTime,tick0);assert.equal(t,at);assert.equal(lens.z,z0);assert.equal(lens.x,x0);screenTap(p);ticks(2);assert(t>at);ticks(85);
 mx=1;rollRequest=.14;ticks(20);draw("dash");mx=0;
 travel(7,-1);skipDuel();p.x=-270;p.y=220;cam=follow();boss.age=2;boss.hp=1200;sim(1/120);draw('bossBreak');ticks(110);hurt(boss,30000,'boom',0);sim(1/120);draw('bossEnd');
 assert(freeze>.125);screenTap(p);screenTap(boss);
 toggleImpact();assert(reducedMotion);assert(!freeze&&!lens.z&&!lens.x&&!lens.y);p.inv=0;hitHero(p);assert(!freeze&&!lens.z&&!lens.x&&!lens.y);ticks(20);draw('low');assert(!freeze&&!lens.z&&!lens.x&&!lens.y);
 toggleImpact();travel(0,-1);assert(!freeze&&!lens.z&&!lens.x&&!lens.y);punch(p,0,red,6,11,.04);assert(freeze>0);rollRequest=.15;sim(1/120);assert.equal(rollRequest,.15);ticks(13);assert(p.dash>0);assert.equal(rollRequest,0);
 console.log('OK camera projection, held ticks, pause, resume, dash buffering, room resets, reduced motion, generated battle frames');
 `,c)
}
run().catch(e=>{console.error(e.stack.slice(-690));process.exit(1)});
