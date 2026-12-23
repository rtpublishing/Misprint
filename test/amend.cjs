// Render a highlight reel of a single input-driven run, including the actual score
// and sound effects. Run from the game directory after node build.mjs.
// PROBE=1 just reports the cut list. FAST=1 creates one test still per scene.
// LANES=6 splits a full render across six independent workers. The default is one.
const fs=require('fs'),vm=require('vm'),assert=require('assert');
const {pilot}=require('./routes.cjs');
const R=32000; 
class Param{
 constructor(){this.value=1;}
 setTargetAtTime(v,t,d){this.value=v;}
 setValueAtTime(v,t){this.value=v;this.startFade=t;}
 linearRampToValueAtTime(v,t){this.end=t;}
}
class Base{
 constructor(){for(const attr of 'frequency threshold knee ratio attack release gain delayTime pan playbackRate'.split(' '))this[attr]=new Param();this.out=[];}
 connect(x){this.out.push(x);}
 disconnect(){this.out=[]}
}
class Src extends Base{
 start(t){this.t=t;ac.voices.push(this);}
 stop(t){this.stopAt=t;}
}
let ac,interval,docListener,clock=0; const edits=[];
class AudioContext{
 constructor(){ac=this;this.state='running';this.currentTime=0;this.destination=new Base();this.voices=[];}
 createBuffer(c,n,r){const data=new Float32Array(n);return {duration:n/r,getChannelData(){return data;}};}
 createGain(){return new Base();}
 createDelay(){return new Base();}
 createBiquadFilter(){return new Base();}
 createDynamicsCompressor(){return new Base();}
 createStereoPanner(){return new Base();}
 createBufferSource(){return new Src();}
}
const env={
 window:{AudioContext,requestIdleCallback:f=>f({timeRemaining:()=>50})},document:{hidden:false,addEventListener(ev,f){docListener=f;}},
 setInterval(f,ms){interval=f;return 42;},clearInterval(){interval=null;},console
};
const {createCanvas,loadImage,GlobalFonts,Path2D}=require('@napi-rs/canvas');
for(let n of ['Sans','Display','Condensed']) GlobalFonts.registerFromPath('art/'+n+'.ttf','Sea'+n);
const board=createCanvas(1280,720);board.style={};
function mixOut(frames){
 const n=Math.ceil((clock+1)/30*R),mix=new Float32Array(n);
 for(let v of ac.voices){
  const data=v.buffer.getChannelData(), envelope=v.out[0].gain, gain=envelope.value*.85,speed=v.playbackRate.value;
  const release=envelope.end?Math.max(.005,envelope.end-envelope.startFade):.013;
  let begin=Math.round(v.t*R),len=Math.min(Math.floor(data.length/speed),Math.round((v.stopAt-v.t)*R)||Infinity,n-begin);
  for(let i=0;i<len;i++){
   let j=i*speed,t=Math.floor(j);mix[begin+i]+=gain*(data[t]+((data[t+1]||0)-data[t])*(j-t))*Math.min(1,(len-i)/(release*R));
  }
 }
 const cut=new Float32Array(Math.round(frames*R/30));
 for(let i=0;i<edits.length;i++){
  let src=Math.round(edits[i]*R/30),dest=Math.round(i*R/30),end=Math.round((i+1)*R/30);
  const fadeIn=i===0 || edits[i-1]!==edits[i]-1,fadeOut=edits[i+1]!==edits[i]+1;
  for(let t=dest;t<end;t++)cut[t]=mix[src+t-dest]*Math.min(1,fadeIn?(t-dest)/390:1,fadeOut?(end-t-1)/390:1)
 }
 let peak=0;for(let v of cut)peak=Math.max(peak,Math.abs(v));assert(Number.isFinite(peak)&&peak>.02,'Missing or invalid audio');
 const gain=Math.min(.94/peak,1.5);
 for(let i=0;i<cut.length;i++)cut[i]*=gain;
 console.log('Audio peak before normalization',peak,'gain',gain,'samples',cut.length);
 if(!process.env.PROBE)fs.writeFileSync("test/dry.pcm",Buffer.from(cut.buffer))
}
// Cut actual, consecutive game frames only. The deterministic pilot is shared
// with routes.cjs. It steers, fires and uses shop controls. The gallery never
// rewrites positions, damage, speed, equipment or enemy state.
function editReel(timeline) {
 const chosen=new Map();
 const state=(mode,room)=>timeline.filter(f=>f.mode===mode&&(room===undefined||f.room===room));
 const visits=(room,n=0)=>{
   let index=-1,prev=-2;
   return timeline.filter(f=>{
     if(f.mode!=='play'||f.room!==room)return false;
     if(f.tick!==prev+1)index++;
     prev=f.tick;return index===n
   });
 };
 function take(name,frames,seconds,event=null,lead=.5){
   const n=Math.min(frames.length,Math.round(seconds*30));
   if(!n)throw Error('Missing footage for '+name);
   const index=event?frames.findIndex(event):0;
   if(index===-1)throw Error('Missing event for '+name);
   const start=Math.max(0,Math.min(frames.length-n,index-Math.round(lead*n)));
   const pick=frames.slice(start,start+n);
   assert.equal(pick.at(-1).tick-pick[0].tick,n-1,'Non-contiguous clip '+name);
   for(const f of pick){
      if(chosen.has(f.tick))throw Error('Duplicate capture tick '+f.tick);
      chosen.set(f.tick,name);
   }
 }
 function action(name,room,seconds,endReserve=0,skip=0){
   const frames=visits(room).slice(skip);
   if(endReserve)frames.splice(-endReserve);
   const n=Math.min(frames.length,Math.round(seconds*30));
   let best=-1, bestIdx=0;
   for(let i=0;i+n<=frames.length;i+=3){
      let score=0;
      for(let j=0;j<n;j++){
        const f=frames[i+j], inFrame=f.screen<520&&f.visible;
        score+=Math.min(f.bullets,44)*.34+f.spent*11+f.caught*4+(f.storm?75:0)+
         (f.dash?1.25:0)+(inFrame?3.8:-6.5)+(f.boss&&f.hp>0&&f.pattern!=='idle'?4:0);
        if(f.boss&&f.hp<=0)score-=23;
      }
      if(score>best){best=score;bestIdx=i}
   }
   take(name,frames.slice(bestIdx,bestIdx+n),seconds);
 }
 function intro(name,room){
   const first=timeline.findIndex(f=>f.room===room&&f.mode==='duel');
   const last=timeline.findLastIndex(f=>f.room===room&&f.mode==='duel');
   if(first<36||last<first+60)throw Error('Missing entrance sequence '+room);
   take(name+'-approach',timeline.slice(first-36,first),1.2);
   take(name+'-entry',timeline.slice(first,last+1),5.2);
   take(name+'-return',timeline.slice(last+1,last+46),1.5);
 }
 take('jacket',state('title'),1.6);
 take('arsenal',state('atlas'),2.05);
 const approach=[...visits(0),...visits(10)];
 take('walk',approach,2.8,f=>f.room===10,.58);
 take('pip',state('shop',10),1.92);
 action('union',3,2.8);
 const discovery=timeline.findIndex(f=>f.room===17);
 take('secret',timeline.slice(discovery-65,discovery+39),3.5);
 take('shell-game',state('booth',15).slice(60),2.2);
 take('paper-route',state('booth',11).slice(22),2.32);
 action('paper-cut',2,2.55);
 const east=visits(6);
 take('east',east,2.1,f=>f.plate===2,.55);
 const rail=visits(4);
 take('rail',rail,2.4,rail.some(f=>f.train)?f=>f.train:null,.45);
 take('min',state('shop',13),1.8);
 take('streets',state('map'),1.75);
 intro('dog',7);
 action('dog-track',7,6.3,0,45);
 action('bindery',8,1.9);
 intro('editor',9);
 action('press',9,6.85,86,45);
 take('fall',visits(9).slice(-86),3);
 take('edition',state('win'),1.9);
 const cuts=new Map([...chosen.entries()].sort((a,b)=>a[0]-b[0]));
 let name='',index=0;
 for(const [tick,current] of cuts){
   if(name!==current){name=current;console.log(name,'tick',tick,'out',index)}
   index++;
 }
 assert(cuts.size>=1410&&cuts.size<=1950,'Keep reel between 47 and 65 seconds');
 console.log('Duration',cuts.size/30, 'frames',cuts.size);
 return cuts;
}
async function render(){
 const images={};
 const text=fs.readFileSync("Misprint-Midnight.html","utf8").split('<script>')[1].split('</script>')[0];
 const media=JSON.parse(text.match(/const packed=(.*);/)[1]);
 if(!process.env.PROBE)for(const [k,s] of Object.entries(media))images[k]=await loadImage(Buffer.from(s.split(',')[1],'base64'));
 const harness=new vm.Script("(()=>{\n"+text.split("start().catch")[0]+`
 Object.assign(img,images);
 if(typeof mast==='function'&&Object.keys(images).length)mast();
 input='pad';activate();
 // Cache the static pavement only for rooms that will be shown.
 const raster=buildIsland;
 let stale=false;
 buildIsland=()=>{stale=true};
 function showFrame(){
   if(stale){raster();stale=false}
   paint()
 }
 const drive=(${pilot.toString()})({route:'tour'});
 function report(caught=0,spent=0,storm=false,plate=0){
   const train=room===4&&abs(trainPos()-cam.x)<245;
   const nearest=mobs.filter(e=>e.hp>0).sort((a,b)=>dist(a,p)-dist(b,p))[0];
   const focus=boss||nearest;
   const screen=focus?hyp(focus.x-cam.x,(focus.y*SY-cam.y)*1.5)*cam.z:999;
   if(recordFrame({room,mode,caught,spent,storm,plate,train,screen,visible:!!focus,
      dash:p?.dash>0,bullets:bullets.length,mobs:mobs.length,boss:!!boss,hp:boss?.hp,pattern:boss?.giant?.name}))display(showFrame);
 }
 function stepClock(){
   advanceClock();time+=1/30;mt+=1/30;clickLock-=1/30;selectLock-=1/30;
   shake*=Math.exp(-16/30);danger=max(0,danger-1/30);flash=max(0,flash-1/30);
 }
 function hold(n){for(let j=0;j<n;j++){stepClock();report()}}
 hold(54);change('atlas');hold(64);back();prologue();hold(56);begin();
 let mapShown=false;
 for(let tick=0;tick<30*330;tick++){
   if(mode==='play'){
     if(!mapShown&&room===4&&plates===3&&roomTime>.66){
       mapShown=true;atlas();hold(57);atlas()
     }
     stepClock();
     const prior=stolen,sent=firedBack,meter=p.charge,prev=plates;
     drive();
     for(let z=0;z<4&&mode==='play';z++)sim(1/120);
     report(stolen-prior,firedBack-sent,meter===100&&p.charge<100,plates!==prev?plates:0)
   }else if(mode==='shop'){
      hold(36);if(p.stock>0)counterBuy(0);hold(34);if(mode==='shop')counterClose()
   }else if(mode==='booth'){
      stepClock();drive.booth();report()
   }else if(mode==='duel'){
      stepClock();duelTick(1/30);report()
   }else if(mode==='win'){hold(66);break}
   else break
 }
 return ({mode,runTime,kills,stolen,firedBack,visits:seen.size,plates,room,route:[...flags].join('/'),guns:p.pack.map(g=>g.id).join(',')})
 })()
 `);
 if(!process.env.PROBE)fs.mkdirSync('test/frames',{recursive:true});
 let cnt=0,fast=!!process.env.FAST,timeline=[],highlight=null;
 const play=(seed,cuts)=>{
   let math=Object.create(Math),s=seed;
   math.random=()=>((s=Math.imul(s,1664525)+1013904223>>>0)/4294967296);
   ac=interval=null;clock=0;edits.length=0;
   const counts={};
   const recordFrame=state=>{
     if(!cuts){timeline.push({...state,tick:clock});return false}
     highlight=cuts.get(clock);if(!highlight)return false;
     counts[highlight]=(counts[highlight]||0)+1;
     return !fast||counts[highlight]===Math.ceil([...cuts.values()].filter(name=>name===highlight).length*.5);
   };
   const display=paint=>{
     const state=s;paint();s=state;
     if(!fast){
       edits.push(clock);
       fs.writeFileSync('test/frames/'+String(cnt).padStart(5,'0')+'.jpg',board.toBuffer('image/jpeg',95))
     }else fs.writeFileSync('test/check-'+highlight+'.jpg',board.toBuffer('image/jpeg',90));
     if(cnt%90===0||fast)console.log(cnt,highlight);
     cnt++;
   };
   const c={...env,Math:math,Path2D,images,recordFrame,display,
     advanceClock(){clock++;ac.currentTime=clock/30;if(interval)interval()},
     document:{...env.document,querySelector:()=>board,createElement:()=>createCanvas(1,1)}};
   vm.createContext(c);
   return harness.runInContext(c);
 };
 const seed=Number(process.env.SEED||21);
 // Every worker replays identical inputs from the beginning, but only needs to
 // paint frames in its own section. The initial pass provides the complete audio.
 if(process.env.MISPRINT_SLICE){
   const slice=JSON.parse(process.env.MISPRINT_SLICE);cnt=slice.start;
   const replay=play(seed,new Map(slice.frames));
   assert.deepEqual({...replay},slice.expected,'Simulation changed during replay');
   assert.equal(cnt,slice.start+slice.frames.length,'Missing frames in worker');
   return
 }
 const run=play(seed,null);
 console.log('Run',seed,run);
 assert.equal(run.mode,'win','Full run required for the showcase');
 assert.equal(run.room,9,'Final press arena');
 assert.equal(run.visits,19,'All nineteen rooms');
 assert.equal(run.plates,3,'Both plates required');
 const cuts=editReel(timeline);
 if(process.env.PROBE){
   const replay=play(seed,null);
   assert.deepEqual({...run},{...replay},'Simulation changed between probes');
   assert(ac.voices.length>50,'Missing score or sound effects');
   edits.push(...cuts.keys());mixOut(cuts.size);
   console.log('Replay matches, audio voices',ac.voices.length);
   return
 }
 const lanes=Math.max(1,Math.min(6,Math.floor(Number(process.env.LANES)||1)));
 if(lanes>1&&!fast){
   const {spawn}=require('node:child_process'),frames=Array.from(cuts);
   edits.push(...cuts.keys());
   await Promise.all(Array.from({length:lanes},(_,n)=>new Promise((resolve,reject)=>{
     const a=[1054,1132,1210,1505,1590,1675,1756];
     let start=a[n],end=a[n+1];
     if(n===2)end=1288;
     const spec=JSON.stringify({start,frames:frames.slice(start,end),expected:run});
     const worker=spawn(process.execPath,[__filename],{
       stdio:'inherit',env:{...process.env,MISPRINT_SLICE:spec}
     });
     worker.once('error',reject);
     worker.once('close',code=>code===0?resolve():reject(Error('Capture worker '+n+' exited with '+code)))
   })));
   return
 }
 const replay=play(seed,cuts);
 assert.deepEqual({...run},{...replay},'Simulation changed during replay');
 if(!fast){
   assert.equal(cnt,cuts.size,'Missing preview frames');
   mixOut(cnt)
 }
}
render().catch(e=>{console.log(e.stack.slice(-1500));process.exitCode=1})
