const vm=require('vm'),assert=require('assert'),fs=require('fs');
const {GlobalFonts,createCanvas,Path2D,loadImage,Image}=require('@napi-rs/canvas');
for(let n of ['Sans','Display','Condensed']) GlobalFonts.registerFromPath('art/'+n+'.ttf','Sea'+n);
const cvs=createCanvas(1280,720),evs={};
function on(n,f){evs[n]=f}
cvs.getBoundingClientRect=()=>({left:0,top:0,width:1280,height:720});cvs.addEventListener=on;cvs.style={};cvs.setPointerCapture=()=>{};
const persistent={};let raf,clock=10,pads=[],removed=false;
const dom={querySelector:s=>s==='#wait'?{remove:()=>removed=true}:cvs,addEventListener:on,createElement:()=>createCanvas(2,2),fonts:{load:async()=>true}};
const runtime={localStorage:{getItem(k){return persistent[k]},setItem(k,v){persistent[k]=v}},window:{addEventListener:on},Image,Path2D,document:dom,navigator:{getGamepads:()=>pads},matchMedia:()=>({matches:false}),console,requestAnimationFrame(v){raf=v}};
const game=fs.readFileSync('Misprint-Midnight.html','utf8').split('<script>')[1].split('</script>')[0];
vm.createContext(runtime);function js(s){return vm.runInContext(s,runtime)}
function tick(n=1){for(let i=0;i<n;i++)raf(clock+=42)}
function press(code){evs.keydown({code,preventDefault(){}});evs.keyup({code})}
function pointer(x,y,id=1,type='mouse'){evs.pointerdown({clientX:x,clientY:y,pointerId:id,pointerType:type,button:0,preventDefault(){}})}
async function testing(){
 await js(game);assert(removed);tick(5);assert.equal(js('mode'),'title');pointer(228,577);tick(5);assert.equal(js('mode'),'help');press('Escape');tick(5);
 pointer(1105,641);tick(6);assert.equal(js('mode'),'credits');assert(js('gameCredits.length>0'));press('Escape');tick(6);assert.equal(js('mode'),'title');
 pointer(206,645);tick(6);assert.equal(js('mode'),'atlas');
 press('Escape');tick(6);
 let pad={connected:true,buttons:Array.from({length:17},()=>({pressed:false,value:0})),axes:[0,0,0,0]};
 pads=[pad];function b(i,v){pad.buttons[i].pressed=!!v;pad.buttons[i].value=v}
 b(0,1);tick();b(0,0);tick(10);
 assert.equal(js('mode'),'intro');b(0,1);tick();b(0,0);tick(6);

 assert.equal(js('mode'),'play');
 pad.axes=[1,0,1,0];b(6,.8);
 js("p.stock=1;for(let j=-1;j<=1;j++)pellet(p,PI,195,9,1,p.x+99,p.y+14*j)");
 tick(3);assert(js("p.x>0&&p.last==='ice'&&shots.length&&p.stock===4&&stolen===3"));
 b(6,0);b(7,1);tick(7);assert(js("p.last==='blast'&&p.stock===0&&stolen===3&&firedBack===4"));
 js("charge(100);pellet(p,PI,200,9,0,p.x-118,p.y)");
 b(6,1);tick();assert(js("!bullets.length&&p.charge<100"));b(6,0);
 b(4,1);tick();assert(js('p.dash>0'));b(4,0);b(7,0);pad.axes.fill(0);
 b(9,1);tick();b(9,0);tick(6);assert.equal(js('mode'),'pause');
 b(9,1);tick();b(9,0);tick(6);assert.equal(js('mode'),'play');
 pads=[];tick(6);assert.equal(js('mode'),'pause');press('Escape');tick(6);assert.equal(js('mode'),'play');
 pointer(1012,281);tick(16);assert(js("shots.length>0&&p.last==='shot'"));evs.pointerup({button:0});evs.blur();tick(6);assert.equal(js('mode'),'pause');pointer(237,300);tick(6);assert.equal(js('mode'),'play');
 pointer(1128,512,11,'touch');evs.pointermove({clientX:1210,clientY:551,pointerId:11,pointerType:'touch'});pointer(90,412,12,'touch');tick(11);assert(js("input==='touch'&&p.last==='ice'"));evs.pointerup({pointerId:11});evs.pointerup({pointerId:12});tick();assert(js('!firing'));
 press('Tab');tick(6);assert.equal(js('mode'),'map');press('Escape');tick(6);assert.equal(js('mode'),'play');
 js("travel(10,-1);p.stock=4;p.x=0;p.y=30");tick(5);press('KeyF');tick(5);assert.equal(js('mode'),'shop');press('Digit2');tick(3);
 assert(js("mode==='shop'&&p.stock===1&&p.pack.length===2&&crewReady('pigeon')"));assert.equal(persistent['misprint:crew.pigeon'],1);
 press('Escape');tick(5);assert.equal(js('mode'),'play');press('KeyR');tick(2);assert.equal(js('p.slot'),0);evs.wheel({deltaY:5,preventDefault(){}});tick();assert.equal(js('p.slot'),1);
 js("travel(0,-1)");tick(6);press('KeyF');tick(6);assert.equal(js('mode'),'roster');pointer(639,335,5,'touch');tick(5);assert(js("mode==='play'&&runner==='pigeon'&&got('angle')&&heldGun().id===1"));
 js("travel(13,-1);p.stock=4");tick(6);pads=[pad];b(2,1);tick();b(2,0);tick(5);assert.equal(js('mode'),'shop');
 pointer(728,620);tick(5);pointer(728,620);tick(5);assert(js("crewReady('cat')"));b(1,1);tick();b(1,0);tick(5);assert.equal(js('mode'),'play');
 js("giveGun(4)");b(5,1);let old=js('p.slot');tick();b(5,0);tick(5);assert.notEqual(old,js('p.slot'));
 for(let id of [11,15]){js('travel('+id+',-1)');tick(6);press('KeyF');tick(6);assert.equal(js('mode'),'booth');press('Space');tick(6);press('Escape');tick(6);assert.equal(js('mode'),'play')}
 js("travel(7,-1)");tick(8);assert.equal(js('mode'),'duel');press('Space');tick();assert(js("mode==='play'&&boss.k==='q'"));
 js("plates=3;change('win')");tick(6);pointer(209,621);tick(6);assert.equal(js('mode'),'title');
 press('Enter');tick(6);press('Enter');tick(6);
 assert.equal(js('mode'),'play');js("change('lose')");tick(6);pointer(254,517);tick(6);
 assert(js("mode==='play'&&room===0&&plates===0&&flags.size===0&&stolen===0&&p.stock===4&&seen.size===1&&p.pack.length===1&&crewReady('cat')&&crewReady('pigeon')"));
 console.log('PASS: HTML boot, decoded assets, map, keyboard, gamepad axes, LT catch / RT salvo, combined triggers, dash, gun wheel, shoulder switch, pause/resume, mouse, touch, both shops, hub selection, persistent unlocks, both arcades, boss intro skip, unplug, win, lose, replay');
}
testing().catch(e=>{console.error(e.stack.slice(-700));process.exitCode=1})
