function toggleSound(){mute=!mute;sound.init();sound.mute(mute);writeStat('mute',+mute);if(!mute)fx('click')}
function full(){try{const r=document.fullscreenElement?document.exitFullscreen():document.documentElement.requestFullscreen();r?.catch(()=>{})}catch{}}
function titleScreen(){change('title');sound.pause(false);sound.mode('title');updateBest();keys.clear()}
function help(){previous=mode;change('help')}
function atlas(){if(mode==='atlas'){titleScreen()}else if(mode==='map'){change('play');sound.pause(false)}else if(mode==='play'){change('map');sound.pause(true);keys.clear()}}
function back(){
 if(mode==='duel'){skipDuel();return}
 if(counterClose())return;
 if(mode==='map')atlas();else if(mode==='intro'||mode==='atlas'||mode==='credits')titleScreen();else if(mode==='help')change(previous);else if(mode==='pause')resume();
 else if(mode==='play')pause();else if(mode==='lose'||mode==='win')titleScreen()
}
function pause(){if(mode!=='play')return;change('pause');sound.pause(true);keys.clear()}
function resume(){change('play');sound.pause(false)}
function selectItem(){if(clickLock>0)return;const b=buttons.filter(u=>u.focus)[cursor];if(b){fx('click');b.action()}}
function cycle(i){let n=buttons.filter(b=>b.focus).length;if(n){cursor=(cursor+i+n)%n;fx('select')}}
function activate(){sound.init();sound.mute(mute)}
function kb(e){
 if(e.ctrlKey||e.altKey||e.metaKey)return;
 let c=e.code;
 if(!['Tab','KeyW','KeyA','KeyS','KeyD','ArrowUp','ArrowDown','ArrowLeft','ArrowRight','KeyQ','KeyE','KeyM','KeyV','KeyH','KeyP','KeyF','Escape','Space','Enter','Digit1','Digit2','Digit3','ShiftLeft','KeyR'].includes(c))return;
 e.preventDefault();if(e.repeat)return;activate();keys.add(c);input='mouse';
 if(c==='KeyM'){toggleSound();return}
 if(c==='KeyV'){toggleImpact();fx('click');return}
 if(c==='KeyF'){if(mode==='play'){if(courierUse())input='keyboard'}else full();return}
 if(mode==='duel'){if(['Enter','Space'].includes(c)&&duelAt>.24)skipDuel();return}
 if(mode==='booth'&&(c==='Enter'||c==='Space')){input='keyboard';boothInput();return}
 if(mode==='play'&&c==='KeyR'){switchGun(1);return}
 if(c==='Escape'||c==='KeyP'){back();return}
 if(c==='KeyH'){if(mode==='play')pause();if(mode==='title'||mode==='pause')help();else if(mode==='help')back();return}
 if(c==='Tab'){atlas();return}
 if(mode==='shop'&&clickLock<=0&&(c==='Digit1'||c==='Digit2')){counterBuy(c==='Digit1'?0:1);return}
 if(mode==='play'){if(c==='Space'||c==='ShiftLeft')rollRequest=.15;return}

 if(c==='Enter'||c==='Space'||(c==='KeyR'&&mode==='lose'))selectItem();
 if(c==='ArrowRight'||c==='ArrowDown'||c==='KeyD'||c==='KeyS'){cycle(1);input='keyboard'}
 if(c==='ArrowLeft'||c==='ArrowUp'||c==='KeyA'||c==='KeyW'){cycle(-1);input='keyboard'}
}
function coords(e){let r=canvas.getBoundingClientRect();return {x:(e.clientX-r.left)*W/r.width,y:(e.clientY-r.top)*H/r.height}}
function down(e){
 e.preventDefault();activate();input=e.pointerType==='touch'?'touch':'mouse';let a=coords(e);Object.assign(mouse,a);
 try{canvas.setPointerCapture(e.pointerId)}catch{}
 let btn=buttons.find(u=>abs(a.x-u.x)<u.w/2&&abs(a.y-u.y)<u.h/2);
 if(btn){if(clickLock<=0){fx('click');btn.action()}return}
 if(mode!=='play')return;
 if(input==='mouse'){
  if(e.button===0)mouse.held=true;if(e.button===2)mouse.left=true;if(e.button===1)mouse.right=true
 }else{
  let k=a.x<W*.5?'move':'shoot';
  for(let [n,x,y] of pads)if(hyp(a.x-x,a.y-y)<48)k=n;
  if(k==='roll')rollRequest=.14;
  fingers.set(e.pointerId,{...a,ox:a.x,oy:a.y,k})
 }
}
function up(e){
 fingers.delete(e.pointerId);if(e.button===0)mouse.held=false;if(e.button===2)mouse.left=false;if(e.button===1)mouse.right=false
}
function pointer(e){
 let u=fingers.get(e.pointerId);
 if(u){Object.assign(u,coords(e));return}
 if(e.pointerType!=='touch'){Object.assign(mouse,coords(e));if(abs(e.movementX)+abs(e.movementY)>0)input='mouse'}
}
const pads=[['ice',95,414],['blast',202,414],['roll',1174,395],['storm',1060,395]];
function touchPads(){
 for(let k of ['move','shoot']){
  let d=[...fingers.values()].find(a=>a.k===k);
  let x=d?.ox??(k==='move'?147:1133),y=d?.oy??562;
  dot(x,y,70,'#0834625e','#fffd',3);
  if(d){let r=max(1,hyp(d.x-x,d.y-y)/56);dot(x+(d.x-x)/r,y+(d.y-y)/r,27,'#fff9','white',2)}
  else heavy(k==='move'?'MOVE':'FIRE',x,y,18)
 }
 for(let [k,x,y] of pads){let c=k==='ice'?blue:k==='blast'?orange:k==='roll'?mint:yellow;
  g.globalAlpha=k==='storm'&&p.charge<100?.5:.94;dot(x,y,40,navy,c,3);heavy(({ice:'LIFT',blast:'INK',roll:'DASH',storm:'WIPE'})[k],x,y,16,c,null,0);g.globalAlpha=1}
}
function readPad(dt){
 try{pad=Array.from(navigator.getGamepads?.()||[]).find(g=>g&&g.connected)}catch{pad=null}
 if(!pad){if(input==='pad'){input='mouse';if(mode==='play')pause()}padKeys.length=0;return}
 let edge=i=>pad.buttons[i]?.pressed&&!padKeys[i],held=i=>pad.buttons[i]?.pressed;
 let x=pad.axes[0]||0,y=pad.axes[1]||0,A=pad.axes[2]||0,B=pad.axes[3]||0;
 let moved=hyp(x,y)>.21||hyp(A,B)>.21||pad.buttons.some(b=>b.pressed);
 if(moved&&input!=='pad'){input='pad';activate()}
 if(edge(9)){if(mode==='title'||mode==='intro'||mode==='shop'||mode==='roster')selectItem();else back()}
 else if(edge(1)&&mode!=='play')back();
 else if(edge(3)||edge(8))atlas();
 else if(mode==='duel'){if(edge(0)&&duelAt>.24)skipDuel()}
 else if(mode==='play'){
  if(edge(2))courierUse();
  if(edge(5))switchGun(1);
  if(edge(0)||edge(4)||edge(1))rollRequest=.15
 }else if(edge(0)){if(mode==='booth')boothInput();else selectItem()}
 else if(input==='pad'){
  let d=(x>.5||y>.5||held(13)||held(15))?1:(x<-.5||y<-.5||held(12)||held(14))?-1:0;
  if(d&&selectLock<=0){cycle(d);selectLock=.25}else if(!d)selectLock=0
 }
 pad.buttons.forEach((b,i)=>padKeys[i]=b.pressed);
 if(input!=='pad'||mode!=='play')return;
 let l=hyp(x,y),f=clamp((l-.16)/.76);
 if(f>0){let norm=hyp(x,y/SY);mx=x/norm*f;my=y/SY/norm*f}
 aimX=A;aimY=B/SY;lt=(pad.buttons[6]?.value||0)>.2;rt=(pad.buttons[7]?.value||0)>.2;firing=hyp(A,B)>.24
}
function getInput(dt){
 mx=my=aimX=aimY=0;lt=rt=firing=false;readPad(dt);
 if(mode!=='play')return;
 if(input==='mouse'||input==='keyboard'){
  input='mouse';
  let key=c=>keys.has(c);
  mx=+(key('KeyD')||key('ArrowRight'))- +(key('KeyA')||key('ArrowLeft'));my=+(key('KeyS')||key('ArrowDown'))- +(key('KeyW')||key('ArrowUp'));
  lt=key('KeyQ')||mouse.left;rt=key('KeyE')||mouse.right;firing=mouse.held||lt||rt
 }
 if(input==='touch'){
  for(let d of fingers.values()){
   let dx=d.x-d.ox,dy=(d.y-d.oy)/SY,f=max(36,hyp(dx,dy));
   if(d.k==='move'){mx=dx/f;my=dy/f}
   if(d.k==='shoot'){aimX=dx/f;aimY=dy/f;firing=true}
   if(d.k==='ice')lt=true;if(d.k==='blast')rt=true;if(d.k==='storm'&&p.charge>=100)lt=rt=true
  }
  if((lt||rt)&&!firing&&mobs.length){
   let o=mobs.slice().sort((a,b)=>dist(p,a)-dist(p,b))[0];aimX=o.x-p.x;aimY=o.y-p.y;firing=true
  }
 }
}
function paint(){
 buttons=[];hover='';g.setTransform(dpi,0,0,dpi,0,0);g.lineJoin='round';g.lineCap='round';g.imageSmoothingEnabled=true;
 if(mode==='title')title();else if(mode==='credits')drawCredits();else if(mode==='intro')intro();else if(mode==='map')mapView();else if(mode==='atlas')atlasMenu();else if(mode==='duel')duelPanel();else if(['shop','roster','booth'].includes(mode))counterScreen();else if(mode==='play'){world();hud()}else if(mode==='help')guide();else overlay();
 canvas.style.cursor=hover?'pointer':mode==='play'?'none':'default'
}
let prev=0,acc=0;
function frame(ms){
 let dt=prev?max(0,min(.066,(ms-prev)*.001)):0;prev=ms;
 if(mode!=='play')time+=dt;
 mt+=dt;clickLock-=dt;selectLock-=dt;
 getInput(dt);
 if(mode==='booth')boothTick(dt);
 if(mode==='duel')duelTick(dt);
 if(mode==='play'){
  acc+=dt;
  // Hold both world clocks, advance neither cooldowns nor buffered movement,
  // and still sample controls while the frame is held. No catch-up on release.
  while(acc>=1/120&&mode==='play'){
    if(freeze<=0)time+=1/120;
    sim(1/120);acc-=1/120
  }
 }else acc=0;
 paint();requestAnimationFrame(frame)
}
function resize(){dpi=clamp(Math.round(canvas.getBoundingClientRect().width*(window.devicePixelRatio||1)/W*4)/4,1,2);canvas.width=W*dpi;canvas.height=H*dpi}
async function start(){
 await Promise.all(Object.entries(packed).map(async ([k,v])=>{let i=new Image();i.src=v;await i.decode();img[k]=i}));await Promise.all(['Sans','Condensed','Display'].map(name=>document.fonts.load('700 24px Sea'+name)));
 mast();resize();
 if(matchMedia('(pointer:coarse)').matches)input='touch';
 sound.mute(mute);
 canvas.addEventListener('wheel',e=>{if(mode==='play'){e.preventDefault();switchGun(e.deltaY>0?1:-1)}},{passive:false});
 canvas.addEventListener('pointerdown',down);canvas.addEventListener('pointermove',pointer);
 window.addEventListener('pointerup',up);window.addEventListener('pointercancel',up);canvas.addEventListener('contextmenu',e=>e.preventDefault());
 window.addEventListener('keydown',kb);window.addEventListener('keyup',e=>keys.delete(e.code));window.addEventListener('resize',resize);
 window.addEventListener('blur',()=>{keys.clear();mouse.held=mouse.left=mouse.right=false;fingers.clear();if(mode==='duel')skipDuel();if(mode==='booth')counterClose();if(mode==='play')pause()});
 document.querySelector('#wait').remove();requestAnimationFrame(frame)
}
start().catch(e=>{document.querySelector('#wait').textContent='Unable to start: '+e.message;console.error(e)});
