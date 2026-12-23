// Run from the game source directory: node test/arcades.cjs.
// Optional MISPRINT_STILLS=/tmp captures controller and pointer states.
const fs=require('node:fs'),vm=require('node:vm'),assert=require('node:assert/strict');
const {createCanvas,loadImage,GlobalFonts,Path2D}=require('@napi-rs/canvas');
const board=createCanvas(1280,720),stored={},stills=process.env.MISPRINT_STILLS;
board.style={};board.getBoundingClientRect=()=>({left:0,top:0,width:1280,height:720});
const pad={connected:true,buttons:Array.from({length:17},()=>({pressed:false,value:0})),axes:[0,0,0,0]};
const math=Object.create(Math);let seed=15;
math.random=()=>((seed=Math.imul(seed,1664525)+1013904223>>>0)/4294967296);
const ctx=vm.createContext({assert,console,Math:math,Path2D,testPad:pad,images:{},window:{},navigator:{getGamepads:()=>[pad]},
 document:{querySelector:()=>board,addEventListener(){},createElement:()=>createCanvas(1,1)},
 localStorage:{getItem:k=>stored[k],setItem:(k,v)=>stored[k]=v},
 capture(name){if(stills)fs.writeFileSync(stills+'/'+name+'.jpg',board.toBuffer('image/jpeg',92))}
});
function js(t){return vm.runInContext(t,ctx)}
async function main(){
 if(stills)fs.mkdirSync(stills,{recursive:true});
 for(let n of ['Sans','Display','Condensed'])GlobalFonts.registerFromPath('art/'+n+'.ttf','Sea'+n);
 for(let name of ['paper.jpg','cast/vendor.png','plates/depth.jpg','plates/min.jpg','plates/pip.jpg'])ctx.images[name.split('/').pop().split('.')[0]]=await loadImage('art/'+name);
 let source=require('./source.cjs')();
 // Only instrument our test copy. Capture the live positions and plate angles,
 // send real keyboard, controller, and pointer events to play the two games.
 source=source.replace('return {counterReset:reset','window.testDesk={resetCrew:()=>active.clear(),state:()=>booth,stock:()=>stores[room],gate,inWindow};return {counterReset:reset');
 js('const anchors='+fs.readFileSync('scenery/anchors.txt','utf8')+';\n'+source);
 js(`
 Object.assign(img,images);mast();time=2;begin();
 const {state,stock,gate,inWindow}=window.testDesk;
 const draw=name=>{paint();if(name)capture(name)};
 const keyPress=code=>{kb({code,preventDefault(){}});keys.delete(code)};
 const press=i=>{testPad.buttons[i].pressed=true;readPad(.02);testPad.buttons[i].pressed=false;readPad(.02)};
 function tap(x,y,pointerType='touch'){down({clientX:x,clientY:y,button:0,pointerType,pointerId:1,preventDefault(){}})}
 function stepFor(seconds,hz=60){
   while(seconds>1e-8){
     let dt=min(seconds,1/hz);time+=dt;clickLock-=dt;selectLock-=dt;
     if(mode==='booth')boothTick(dt);seconds-=dt
   }
 }
 function visit(id){
   if(mode!=='play')counterClose();
   travel(id,-1);assert(counterInteract());stepFor(.25);draw()
 }
 function toSignal(i,offset=0){
   const b=state(),wait=(b.car-gate(i)-offset)/b.speed;
   assert(wait>=0);stepFor(wait);assert.equal(inWindow(i),b.blocked!==i&&abs(offset)<=b.radius)
 }
 function settled(phase,limit=3){
   for(let tick=0;tick<limit*60&&state().phase!==phase;tick++)stepFor(1/60);
   assert.equal(state().phase,phase)
 }
 visit(10);const firstShelf=stock().slice();assert.equal(counterBuy(3),false);
 visit(11);draw('arc-route');keyPress('Space');draw();
 toSignal(1);draw('arc-first');tap(820,647);stepFor(.48,25);draw('arc-flight');
 settled('hit');stepFor(.22);draw('arc-delivered');settled('aim');
 assert.equal(state().blocked,0);
 toSignal(1);draw('arc-second');keyPress('ArrowRight');keyPress('Space');settled('hit');settled('aim');
 assert.equal(state().blocked,1);
 toSignal(0);draw('arc-third');press(0);settled('win');stepFor(.4);draw('arc-won');
 assert.equal(p.pack.length,1);assert.equal(p.stock,5);assert(flags.has('bridge2'));assert(crewReady('pigeon'));
 press(0);assert.equal(mode,'play');
 visit(10);draw('arc-perch');assert.equal(stock()[3],22);assert(firstShelf.every((v,i)=>stock()[i]===v));
 assert(counterBuy(3));assert.equal(p.stock,3);assert.equal(heldGun().id,22);
 visit(10);assert(!counterBuy(3));assert.equal(p.stock,3);

 // Three misses end the run as soon as the remaining bag cannot serve three trams.
 visit(11);keyPress('Space');
 for(let i=0;i<3;i++){
   let delta=i===0?-77:76;
   toSignal(0,delta);keyPress('Space');stepFor(.62,16);
   assert.equal(state().msg,i===0?'TOO LATE':'TOO EARLY');stepFor(.72)
 }
 assert.equal(state().phase,'lost');stepFor(.38);draw('arc-lost');press(0);stepFor(.25);
 assert.equal(state().phase,'ready');assert.equal(state().bag,5);press(0);
 // Check both window edges at low refresh. A blocked lane cannot score even
 // with perfect timing. Skipping an entire pass does not consume a paper.
 toSignal(0,73.9);press(0);stepFor(1.6,16);
 assert.equal(state().round,1);toSignal(0);press(0);stepFor(.44,19);
 assert.equal(state().msg,'BLOCKED');settled('aim');
 let oldBag=state().bag;stepFor(3.8);assert.equal(state().bag,oldBag);
 assert.equal(state().blocked,0);toSignal(1,-67.9);draw();press(15);press(0);stepFor(2.1,16);
 assert.equal(state().round,2);toSignal(0);press(0);stepFor(1.6,16);
 assert.equal(state().phase,'win');assert.equal(p.stock,3);assert.equal(p.pack.length,2);

 // Solve independently with breadth-first search over the visible rotations.
 const turns=[[[1,0,0],[0,1,0],[0,0,1]],[[1,0,0],[-1,1,0],[0,0,1]],[[1,-1,0],[-1,1,-1],[0,-1,1]]];
 function solve(b){
   const queue=[[b.plate,[]]],seen=new Set();
   while(queue.length){
     const [angles,path]=queue.shift(),k=angles.join('');
     if(k==='000')return path;
     if(seen.has(k))continue;seen.add(k);
     for(let i=0;i<3;i++)queue.push([angles.map((v,j)=>(v+turns[b.round][i][j]+4)%4),path.concat(i)])
   }
   assert.fail('Unsolvable press')
 }
 visit(15);draw('arc-press');tap(1040,660,'mouse');draw();
 const initial=state().plate.slice();tap(288,350);tap(600,351);
 stepFor(.12);draw('arc-spin');stepFor(.2);
 assert.equal(state().moves.length,1);tap(1060,651);stepFor(.33);assert.deepEqual(state().plate,initial);
 function printRun(render){
   for(let j=0;j<3;j++){
     const b=state();assert.equal(b.round,j);assert.equal(b.phase,'press');
     let moves=solve(b);assert(moves.length>=2&&moves.length<=6);
     for(let i of moves){
       if(render){
         if(j===0){draw('arc-proof'+j);tap([301,640,979][i],346)}
         else {
           draw();for(let n=0;cursor!==i&&n<4;n++)j===1?keyPress('ArrowRight'):press(15);
           assert.equal(cursor,i);draw('arc-proof'+j);j===1?keyPress('Enter'):press(0)
         }
       }else{cursor=i;boothInput()}
       stepFor(.31)
     }
     assert.equal(b.phase,'dry');stepFor(.17);if(render)draw('arc-register');stepFor(.91)
   }
   assert.equal(state().phase,'win')
 }
 printRun(true);stepFor(.42);draw('arc-min');
 assert(flags.has('bridge14'));assert(crewReady('cat'));assert.equal(p.stock,4);assert.equal(p.pack.length,2);
 visit(13);draw('arc-nine');assert(counterBuy(3));assert.equal(heldGun().id,23);assert.equal(p.stock,2);
 visit(15);for(let r=0;r<50;r++){
   if(state().phase==='win'){cursor=1;boothInput();stepFor(.25)}
   assert.equal(state().phase,'ready');boothInput();printRun(false);stepFor(.45);
   assert.equal(p.stock,2);assert.equal(p.pack.length,3)
 }
 counterClose();begin();assert(crewReady('cat')&&crewReady('pigeon'));assert(!flags.has('bridge2')&&!flags.has('bridge14'));
 visit(10);assert(!counterBuy(3));visit(13);assert(!counterBuy(3));
 // A full ink tank still earns the bridge and shop option, without spilling over capacity.
 visit(15);p.stock=6;keyPress('Space');printRun(false);assert.equal(p.stock,6);
 assert(!state().topUp);assert(flags.has('bridge14'));visit(13);assert.equal(stock()[3],23);
 `);
 // Fresh player: only Pip's premium purchase and Min's completed trade recruit.
 for(let key of Object.keys(stored))delete stored[key];
 js(`
 window.testDesk.resetCrew();begin();visit(10);assert(counterBuy(0));assert(!crewReady('pigeon'));assert(counterBuy(1));assert(crewReady('pigeon'));
 visit(13);p.stock=4;assert(counterBuy(0));assert(!crewReady('cat'));draw();tap(703,625);assert(!crewReady('cat'));draw();tap(703,625);assert(crewReady('cat'));assert.equal(p.stock,5)
 `);
 console.log('Arcades: tram physics, timing, press generations, inputs, replays, storefront unlocks and resets passed.');
}
main().catch(e=>{console.error(e.stack);process.exitCode=1});
