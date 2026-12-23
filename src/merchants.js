// The news depot, neighboring stalls, and two street games.
// Unlocks survive a new edition. Stock, shortcuts and the first-aid box do not.
const {counterReset,counterStep,counterPaint,counterOverlay,counterInteract,counterClose,
 counterBuy,counterSwitch,counterScreen,boothTick,boothInput,merchantSprite,crewReady}=(()=>{
 const names={rabbit:'THE COURIER',pigeon:'PIP',cat:'MIN'}, crew=['rabbit','pigeon','cat'];
 const active=new Set(['rabbit']);
 const service={
   pigeon:{name:'PAPER ROUTE',arcade:11,shop:10,bridge:2,gun:22},
   cat:{name:'OVERPRINT',arcade:15,shop:13,bridge:14,gun:23}
 };
 let stores,aid,restock,flashNote,flashAt,tradeID,booth,tickets,previousKit;
 function vendor(){return island.vendor==='cat'?'cat':'pigeon'}
 function pip(){return vendor()==='pigeon'}
 function mark(id){return 'crew.'+id}
 function crewReady(id){return active.has(id)||readStat(mark(id))===1}
 function enlist(id){
   if(crewReady(id))return false;
   active.add(id);writeStat(mark(id),1);fx('upgrade');return true
 }
 function reset(){
   stores={};aid=true;restock=true;booth=null;flashNote='';flashAt=0;tradeID=-1;tickets=new Set();
   previousKit={};previousKit[runner]=true;
   if(runner==='pigeon'&&!boosts.includes('angle'))boosts.push('angle');
   if(runner==='cat'&&!boosts.includes('quick'))boosts.push('quick')
 }
 function onDuty(){return island&&(island.kind==='shop'||island.kind==='hub'||island.kind==='arcade')}
 function deskX(){return island.kind==='hub'?-151:0}
 function closeBy(){return onDuty()&&hyp(p.x-deskX(),p.y+18)<(island.kind==='hub'?222:190)&&mode==='play'&&!mobs.length}
 function say(text,noise='select',duration=1.9){flashNote=text;flashAt=time+duration;fx(noise)}
 function locked(){return time<flashAt?flashNote:''}
 function close(){
   if(!['shop','booth','roster'].includes(mode))return false;
   flashNote='';tradeID=-1;booth=null;keys.clear();change('play');return true
 }
 function open(){
   if(!closeBy())return false;
   keys.clear();flashNote='';tradeID=-1;fx('zip');
   if(island.kind==='hub'){change('roster');cursor=max(0,crew.indexOf(runner))}
   else if(island.kind==='arcade'){change('booth');newBooth()}
   else{
     if(!stores[room]){
       let low=pip()?3:12,top=pip()?11:22;
       const ids=Array.from({length:top-low},(_,j)=>j+low);
       const a=[];
       for(let i=0;i<2;i++){
         let unseen=ids.filter(x=>!p.pack.some(v=>v.id===x));
         let id=pick(unseen.length?unseen:ids);a.push(id);ids.splice(ids.indexOf(id),1)
       }
       stores[room]=a
     }
     // Arcade stock is a separate line. Visiting before a win never rerolls the shelf.
     const game=service[vendor()];
     if(tickets.has(game.arcade)&&stores[room][3]===undefined)stores[room][3]=game.gun;
     change('shop')
   }
   p.gun=max(p.gun,.18);return true
 }
 function totalAmmo(){return p.pack.reduce((n,w)=>n+max(0,guns[w.id].max-w.ammo),0)}
 function refill(){for(let w of p.pack)w.ammo=guns[w.id].max}
 function care(){
   if(mode!=='roster')return;
   if(aid&&p.hp<p.max){p.hp=p.max;aid=false;return say('PATCHED UP','heal')}
   if(restock&&totalAmmo()){refill();restock=false;return say('ALL GUNS LOADED','heal')}
   say(aid||restock?'ALREADY FULL':'CABINET EMPTY')
 }
 const prices=[1,3,1,2];
 function buy(i){
   if(mode!=='shop'||!Number.isInteger(i)||i<0||i>=prices.length)return false;
   tradeID=-1;
   let cost=prices[i],stock=stores[room],id=stock[i];
   if(i!==2&&id===undefined)return false;
   if(i!==2&&id<0){say('SOLD');return false}
   if(p.stock<cost){say('NEED '+cost+' INK');return false}
   if(i!==2){
     if(p.pack.some(w=>w.id===id&&w.ammo>=guns[id].max)){say('LOADED ALREADY');return false}
     giveGun(id);stock[i]=-1
   }else if(pip()){
     if(p.hp>=p.max){say('ALREADY FULL');return false}
     p.hp=min(p.max,p.hp+2)
   }else{
     if(!totalAmmo()){say('ALREADY LOADED');return false}
     refill()
   }
   p.stock-=cost;let unique=i===1&&pip()&&enlist('pigeon');
   say(unique?names[vendor()]+' JOINS THE CREW':i!==2?'SOLD':pip()?'PATCHED UP':'ALL GUNS LOADED',unique?'heal':'coin',2.5);
   return true
 }
 function trade(){
   if(mode!=='shop')return;
   if(p.pack.length<2)return say('KEEP YOUR LAST GUN');
   if(p.stock>4)return say('INK TANK TOO FULL');
   let w=p.pack[p.slot];
   if(tradeID!==w.id){tradeID=w.id;return say('TRADE '+guns[w.id].name.toUpperCase()+'?', 'select',4)}
   p.pack.splice(p.slot,1);p.slot=min(p.slot,p.pack.length-1);p.stock+=2;tradeID=-1;
   if(!pip()&&enlist('cat'))say('MIN JOINS THE CREW','heal',2.5);
   else say('TWO INK','coin')
 }
 function swap(id){
   if(mode!=='roster'||!crew.includes(id))return false;
   if(!crewReady(id)){say(id==='pigeon'?'BUY THE 3 INK GUN OR WIN PAPER ROUTE':'SELL TO MIN OR WIN OVERPRINT');return false}
   if(id===runner){close();return true}
   let saved=p.pack.slice(),old=runner;
   runner=id;initGuns(id);
   const starter=p.pack[0];
   // Keep acquired guns, but switching back cannot refill an exhausted magazine.
   if(!previousKit[id]&&!saved.some(w=>w.id===starter.id))saved.push(starter);
   previousKit[id]=true;p.pack=saved;
   p.slot=max(0,saved.findIndex(w=>w.id===starter.id));
   const traits={pigeon:'angle',cat:'quick'};
   if(traits[old])boosts=boosts.filter(k=>k!==traits[old]);
   if(traits[id]&&!boosts.includes(traits[id]))boosts.push(traits[id]);
   fx('upgrade');close();ring(p,cyan,106);return true
 }
 function step(dt){
   if(!onDuty())return;
   // A low curb keeps the player on the walkable side of the counter.
   let x=p.x-deskX(),w=island.kind==='arcade'?68:island.kind==='hub'?135:108;
   if(abs(x)<w&&p.y>-116&&p.y<-8){
     let dx=w-abs(x),dy=54-abs(p.y+62);
     if(dx<dy)p.x=deskX()+(x<0?-w:w);else p.y=p.y<-62?-116:-8
   }
 }
 function minSprite(walk){
   const u=time*17,sw=sin(u)*walk,jump=abs(sw)*3.5,a='#18122d',b='#292646',oil='#101022',coat='#ff6517',hem='#bf331b',light='#ffe5a3';
   tf(0,-jump);
   // A working tail with a white tip.
   let x=-10,y=-16;
   for(let j=1;j<=12;j++){
     let h=j/12,nx=-10-22*sin(h*2.1)-9*h+sin(time*4-h*2)*8*h,ny=-16-11*h-11*h*h+7*sin(h*5);
     ln(x,y,nx,ny,oil,9);ln(x,y,nx,ny,j>9?paper:b,5);x=nx;y=ny
   }
   for(let i of [-1,1]){
     tf(i*(10+sw*6),-6-5*max(0,sw*i),sw*i*.22);
     rect(-5,-12,12,16,a,4,oil,2);oval(2,1,8,5,paper,oil,2);ln(-3,3,7,3,'#f29562',2);
     ln(-2,-2,0,.5,'#9a849a',1);ln(2,-2,4,.5,'#9a849a',1);end()
   }
   tf(0,-26,sw*.07);
   rect(-18,-16,37,31,hem,8,oil,3);
   rect(-18,-16,36,23,grad(-17,-8,16,0,'#a42526','#ff5a13','#ff9d16','#f65514'),8);
   ln(-15,-9,-9,-12,light,1.5);ln(-14,3,-7,5,coat,1.3);
   rect(-17,7,34,5,a,2);rect(-2,6,8,6,gold,1,oil,1.5);
   poly([-10,-13,10,-12,2,3],paper,oil,1.8);ln(2,2,2,7,oil,1.8);ln(-11,1,-7,3,hem,2);
   for(let i of [-1,1]){
     tf(i*18,-4,-.31*i+sw*.43);
     rect(-7,-8,14,21,grad(-6,0,7,0,'#ffe18b','#ff8823',coat,hem),7,oil,2.7);
     ln(-4,-3,-3,4,light,1.6);rect(-6,6,12,5,hem,1,oil,1.8);
     if(i===-1){dot(0,-1,5.1,oil);spark(0,-1,4.4,yellow,0,5,.45)}
     oval(0,13,6.4,5.4,paper,oil,2);end()
   }
   end();
   tf(2,-58,sw*.095+sin(time*3)*.025);
   let fur=grad(-22,-26,17,17,'#5e6090','#20203b','#151328');
   // Heather ears, enamel lenses, whiskers and the asymmetric white blaze.
   for(let i of [-1,1]){
     poly([i*24,-4,i*24,-30,i*6,-16],fur,oil,3);
     poly([i*21,-9,i*21,-24,i*11,-14],'#ff7982',oil,1.4)
   }
   oval(0,0,25,21,fur,oil,3);
   for(let j=0;j<3;j++)ln(-24+j,-5+j*3,-17+j,-3+j*3,'#645c92',1.1);
   poly([-26,6,-30,4,-24,12,-18,14],a,oil,1.5);poly([22,4,30,0,26,9,20,12],a,oil,1.5);
   poly([-16,10,-5,2,4,-12,9,1,22,10,13,18,2,21,-9,18],paper);
   oval(-3,11,11,7.5,paper);oval(11,10,9.5,7,paper);
   let blink=sin(time*2.2)>.988;
   for(let i of [-1,1]){
     let x=4+i*12;
     oval(x,2.5,6,blink?1:7.5,'#fff9c0',oil,2);
     if(!blink){oval(x+1,3,2.9,6,oil);dot(x-1,.5,1.5,'white')}
     ln(x-5,0-i,x+5,-2+i,oil,3);
     for(let j of [-1,1])ln(5+12*i,10,5+24*i,9+j*3,oil,1.5);
     tf(i*12,-12,i*.08);
     dot(0,0,11,grad(0,-9,0,9,'#ffffa7',gold,'#cd5215'),oil,2.8);dot(0,0,8,grad(4,-8,-4,9,'#68dbff','#123d82','#10163c','#00cfdd'),oil,1.8);
     arc(0,0,10,.25,1.58,'#fff3a1',1.35);
     ln(-4,-1,0,-5,'white',2.6);ln(0,4,4,0,cyan,2.1);end()
   }
   let ray=clamp((sin(time*2.4)-.88)*10);
   if(ray)spark(-16,-19,ray*8,paper,.48,4,.25);
   poly([1,8,9,8,5,11],'#ec7386',oil,1.6);
   ln(5,11,3,14,oil,1.3);ln(5,11,8,13,oil,1.3);end();
   end()
 }
 function merchantSprite(id,x,y,h,flip=1,walking=0){
   tf(x,y,0,h/92*flip,h/92);
   if(id==='rabbit')sprite('hero1x0',0,0,119,.5,.815);
   else if(id==='cat')minSprite(walking);
   else{
     let n=sin(time*18)*walking;
     for(let k of [-1,1]){
       tf(k*9+k*n*4,-7-max(0,k*n*8),k*n*.25);oval(2,1,9,4,'#ff9733',ink,2);ln(2,1,7,3,gold,1.4);end()
     }
     tf(0,-44-abs(n)*4,n*.123+.025*sin(time*4));
     sprite('vendor',0,0,87,.5,.52);
     if(walking>.25){
       tf(-20,-12,-.5+.65*n);oval(-6,0,14,7,'#6788c4',black,2);oval(-11,-2,7,3,'#94f3ff');end()
     }
     end()
   }
   end()
 }
 function caption(s,x,y,h,c,width,align='left',scale=1.1){
   g.font='700 '+h+'px SeaDisplay,sans-serif';
   block(s,x,y,h,c,align,min(scale,width/max(1,g.measureText(s).width)))
 }
 function kiosk(){
   let col=pip()?cyan:'#ff7b12', id=vendor();
   // The pull-down shutter folds out into a counter. A shop run by the
   // active character has its own honor box in place of a duplicate NPC.
   shadow(6,-10,160,46,.64);
   for(let side of [-1,1]){
     rect(99*side-6,-144,12,141,grad(0,0,6,0,'#997584',paper),1,black,3);
     rect(99*side-9,-139,18,11,yellow,1,black,2)
   }
   rect(-102,-122,204,83,'#191834',6,black,5);
   for(let i=0;i<9;i++)ln(-97,-115+i*9,97,-115+i*9,'#403750',2);
   if(runner!==id)merchantSprite(id,0,-29+sin(time*3)*2,117,p.x<0?-1:1);
   else{
     rect(-35,-92,70,54,col,5,ink,4);rect(-28,-84,56,7,ink,3);
     dot(0,-60,9,gold,ink,2);icon('bolt',0,-60,6,ink)
   }
   for(let k of [-1,1]){
     tf(68*k,-46,.08*k);rect(-17,-21,35,30,paper,2,black,3);
     if(pip()){rect(-13,-17,26,6,red);for(let i=0;i<3;i++)ln(-12,-8+i*5,10,-8+i*5,ink,2)}
     else{dot(0,-9,11,orange,ink,3);icon('bolt',0,-9,8,ink)}
     end()
   }
   poly([-101,-44,99,-44,122,-27,-122,-27],paper,black,4);
   rect(-116,-28,232,32,'#41203b',3,ink,5);
   for(let j=0;j<8;j++)poly([-111+j*28,-24,-95+j*28,-24,-104+j*28,0,-114+j*28,0],col);
   slash(0,-12,110,29,black,-.03);block(runner===id?'SELF SERVICE':names[id],0,-11,21,paper,'center',1.35);
   poly([-103,-174,102,-174,122,-146,-121,-146],col,black,4);
   for(let j=0;j<10;j++){
     let x=-119+j*24;
     rect(x,-151,24,14,j%2?paper:col,5,black,1.9)
   }
   tf(0,-168,-.055);slash(0,0,182,38,black);caption(pip()?'THE PERCH':'NINE LIVES',0,1,29,paper,146,'center',1.3);end()
 }
 function arcadeCabinet(){
   let c=pip()?cyan:yellow,k=pip()?red:'#9965fc';
   shadow(5,-3,115,32,.64);
   poly([-59,-11,-61,-52,-76,-68,-74,-82,-58,-81,-69,-167,66,-167,60,-80,77,-79,76,-69,60,-52,57,-9],k,black,5);
   poly([57,-8,72,-24,73,-53,87,-70,87,-90,75,-99,86,-176,67,-167,60,-79,77,-79,76,-69,60,-52],black);
   poly([-68,-166,-48,-182,86,-178,66,-165],paper,ink,4);
   rect(-70,-168,140,34,c,4,ink,4);
   caption(service[vendor()].name,0,-150,24,black,123,'center',1.2);
   rect(-56,-133,112,52,'#101125',7,ink,2);
   rect(-47,-128,94,43,'#22356e',9,c,2);
   for(let y=-124;y<-85;y+=6)ln(-39,y,39,y,'#03052580',1.2);
   if(pip()){
     tf(sin(time*3)*24,-107,.3*sin(time*4));rect(-14,-8,28,16,paper,1);poly([-13,-8,0,2,13,-8],null,ink,2,false);end()
   }else for(let i=-1;i<=1;i++){
     tf(i*26,-107,(i?1:-1)*time*2);
     dot(0,0,11,c,ink,2);ln(-8,-5,8,-5,ink,3);dot(0,1,3,ink);end()
   }
   poly([-62,-82,61,-82,77,-69,-76,-69],c,ink,3);
   ln(-29,-76,-31,-91,paper,4);dot(-31,-91,7,red,ink,2);
   for(let i=0;i<3;i++)oval(9+i*14,-75,6,4,i?red:paper,ink,1.8);
   rect(-45,-58,90,44,ink,4);rect(-37,-53,22,32,'#64445c',3,c,1.4);rect(-30,-49,5,12,ink);
   for(let i=0;i<5;i++)ln(-4,-21-i*6,36,-21-i*6,'#625478',2);
   dot(-26,-27,4,sin(time*6)>0?red:yellow)
 }
 function depot(){
   // Empty spots in the band of lights are filled as the two keepers join.
   shadow(4,-21,173,45,.61);
   for(let j=0;j<3;j++){
     let id=crew[j],x=100*(j-1),c=[yellow,cyan,'#ff6929'][j];
     tf(x,-29+abs(j-1)*7);
     oval(0,3,49,16,black,ink,4);oval(0,-3,46,12,'#251f3c',crewReady(id)?c:'#836985',3);
     if(crewReady(id)){
       if(id!==runner)merchantSprite(id,0,-4+sin(time*2+j)*1.8,92,j===2?-1:1);
       else{spark(0,-20+4*sin(time*4),19,c,time*.4,5,.47,black,3);dot(0,-20+4*sin(time*4),4,black)}
     }else{
       tf(0,-48,-.08);rect(-25,-31,50,64,'#a89c90',1,black,3);rect(-19,-25,38,34,'#574353');
       merchantSprite(id,0,11,35);rect(-25,9,50,19,black);
       block(names[id],0,19,15,paper);end()
     }
     end()
   }
   badge('CREW DESK',0,-152,yellow,22)
 }
 function paint(){
   if(!onDuty())return;
   tf(deskX(),0);
   if(p.y<-16&&p.y>-315&&abs(p.x-deskX())<147)g.globalAlpha*=.42;
   if(island.kind==='hub')depot();else if(island.kind==='arcade')arcadeCabinet();else kiosk();
   end()
 }
 function prompt(){
   if(!closeBy())return;
   let text=island.kind==='hub'?'CREW & SUPPLIES':island.kind==='arcade'?service[vendor()].name:pip()?'THE PERCH':'NINE LIVES';
   let key=padUI()?'X':mobile()?'TAP':'F', y=546+sin(time*4)*2;
   let on=hitButton('counter',640,y,266,56,open,false);
   tf(640,y,-.045);slash(0,0,244,46,black,0);slash(-91,0,45,32,on?cyan:yellow,0,5);block(key,-91,1,21,black,'center',1.23);
   caption(text,22,0,27,on?yellow:paper,172,'center',1.18);end()
 }
 function faceBackdrop(){
   let c=pip()?cyan:'#ff7531',name=pip()?'pip':'min';
   rect(0,0,W,H,c);
   if(img[name])vista(name);
   else{dots(0,0,566,H,'#170a3f42',14,3);merchantSprite(vendor(),279,548,495)}
   poly([557,0,1280,0,1280,720,409,720,469,492,447,499,522,249,500,254],c);
   poly([581,0,1280,0,1280,720,434,720,497,471,473,479,549,230,527,235],ink);
   dots(800,0,476,200,'#332639',12,2);
   if(img.paper){g.globalAlpha=.07;g.drawImage(img.paper,0,0,W,H);g.globalAlpha=1}
   tf(217,584,-.093);slash(0,6,555,91,black);comic(pip()?'THE PERCH':'NINE LIVES',0,-2,78,paper,0,1.27);end();
   let s=locked()||(crewReady(vendor())?names[vendor()]+'   /   ON THE CREW':pip()?'BUY THE 3 INK GUN TO RECRUIT PIP':'SELL A GUN TO RECRUIT MIN');
   tf(214,652,-.042);slash(0,0,417,48,locked()?yellow:c);caption(s,0,0,27,ink,371,'center',1.21);end()
 }
 function price(x,y,cost,on){
   let col=p.stock<cost?'#ef2f3a':on?cyan:yellow;
   slash(x,y,89,41,col,0,7);block(cost+' INK',x,y,25,black,'center',1.15)
 }
 function showroom(){
   faceBackdrop();
   const s=stores[room],c=pip()?cyan:'#ff752c';
   if(!s){close();return}
   tf(870,65,-.044);block(names[vendor()],-206,1,64,paper,'left',1.45);
   for(let j=0;j<6;j++)rect(29+30*j,-11,24,24,p.stock>j?cyan:'#302739',1,paper,1.4);
   block('INK',221,0,29,cyan,'left',1.2);end();
   const special=s[3]!==undefined;
   for(let j=0;j<(special?4:3);j++){
     let id=s[j],gone=id===-1,cost=prices[j];
     let x=895-j*24,y=special?149+j*119:183+j*145;
     let on=hitButton('buy'+j,x,y,636,special?103:125,()=>buy(j));
     tf(x+(on?11:0),y,-.036,1,special ? .81 : 1);slash(-3,2,657,123,c,0,19);slash(0,0,648,115,gone?'#4b4259':on?yellow:paper,0,18);
     if(!gone){
       let nm=j===2?pip()?'First aid':'Rearm':guns[id].name;
       let note=j===2?pip()?'Heal two hits':'Refill every gun':guns[id].note||'';
       if(j!==2)drawGunArt(id,-184,0,190);
       else if(pip()){
         rect(-212,-25,61,50,'#e7303d',7,ink,4);rect(-203,-35,42,11,null,3,ink,5);
         icon('heart',-181,0,22,paper)
       }else{
         for(let q=0;q<3;q++){
           tf(-211+q*27,0,.24);oval(0,-10,9,17,'#ff7637',ink,3);rect(-10,-11,20,33,gold,2,ink,3);rect(-11,15,22,7,'#f19d13',1,ink,2);end()
         }
       }
       caption(nm.toUpperCase(),-58,-17,38,black,237);
       caption(note.toUpperCase(),-58,22,24,'#422840',235);
       price(244,-4,cost,on)
     }else block('SOLD',-16,0,48,paper,'center',1.45);
     if(on)poly([-346,-12,-304,2,-350,18],red,black,2);end()
   }
   if(time>=flashAt)tradeID=-1;
   if(p.pack.length>1)tabButton('trade',tradeID===p.pack[p.slot].id?'CONFIRM TRADE':'SELL HELD GUN  +2 INK',728,620,361,53,trade,false,-.046);
   tabButton('leave','LEAVE',1086,616,228,58,close,true,-.043)
 }
 function roster(){
   g.drawImage(newsprint,0,0);
   poly([0,0,W,0,W,56,0,148],red);dots(0,0,570,84,'#81072248',10,2);
   comic('NIGHT SHIFT',309,88,96,paper,-.069,1.28);
   let stamp=locked()||'FIRST EDITION';
   tf(948,82,-.058);slash(0,0,512,60,black);
   caption(stamp,0,1,32,locked()?yellow:paper,468,'center',1.18);end();
   for(let j=0;j<3;j++){
     let id=crew[j],ok=crewReady(id),col=[yellow,cyan,'#ff721f'][j],x=[247,639,1027][j],y=347-j*13;
     let hot=hitButton('runner'+j,x,y,351,375,()=>swap(id));
     tf(x,y-(hot?7:0),-.04);
     if(hot)slash(0,0,398,409,red,0,50);
     slash(0,0,385,396,black,0,50);slash(0,0,374,384,ok?col:'#564d6d',0,50);
     for(let i=0;i<12;i++){
       let h=-123+i*17;ln(-137,h,-107+(i%4)*23,h+5,'#24193645',6)
     }
     shadow(-8,84,133,19,.47);
     merchantSprite(id,0,83+sin(time*4+j*1.2)*2,hot?266:249,j===2?-1:1,hot&&ok?.55:0);
     if(!ok){slash(0,-44,327,58,black,-.14);tf(0,-44,-.14);block('OFF DUTY',0,2,42,paper,'center',1.4);end()}
     slash(0,126,332,65,black,-.018);
     caption(names[id],0,119,51,hot?yellow:paper,266,'center',1.38);
     caption(ok?['STANDARD ISSUE','WIDER CATCH','RAPID DASH'][j]:j===1?'THE PERCH  /  PAPER ROUTE':'NINE LIVES  /  OVERPRINT',-15,171,21,ok?ink:paper,271,'center',1.14);
     if(id===runner){tf(-96,-130,-.13);slash(0,0,131,35,red);block('ON SHIFT',0,1,23,paper,'center',1.12);end()}
     end()
   }
   let h=aid&&p.hp<p.max?'FIRST AID':restock&&totalAmmo()?'REARM ALL':aid||restock?'SUPPLIES':'EMPTY';
   tabButton('care',h,250,628,329,62,care,h==='FIRST AID'||h==='REARM ALL',-.058);
   small([aid?'ONE HEAL':'',restock?'ONE REFILL':''].filter(Boolean).join('    /    '),646,621,22,paper);
   tabButton('leave','BACK',1038,618,253,64,close,true,-.06)
 }
 // Games share the same three-stop ticket. A clear changes the current sheet
 // and recruits the keeper permanently. Encores never pay a second time.
 function newBooth(){
   cursor=0;clickLock=.18;
   booth={phase:'ready',age:0,round:0,bag:5,pass:0,game:service[vendor()]};
   if(pip())newTram();else newProof()
 }
 function next(phase){booth.phase=phase;booth.age=0;cursor=0}
 function finish(ok){
   const b=booth;
   next(ok?'win':'lost');clickLock=.32;
   if(!ok){fx('hurt');return}
   b.prize=!tickets.has(room);
   if(b.prize){
     b.topUp=p.stock<6;if(b.topUp)p.stock++;
     flags.add('bridge'+b.game.bridge);
     b.recruit=enlist(vendor());tickets.add(room)
   }
   fx('heal')
 }
 function startBooth(){
   if(booth?.phase!=='ready')return;
   next(pip()?'aim':'press');if(pip())newTram();fx('start')
 }
 function tick(dt){
   const b=booth;if(!b||mode!=='booth')return;
   b.age+=dt;
   if(b.trailCar!=null)b.trailCar-=b.speed*dt;
   if(b.phase==='aim')tickTram(dt);
   if(b.phase==='press')tickProof(dt);
   if((b.phase==='dry'&&b.age>1.03)||(b.phase==='hit'&&b.age>.83)){
     if(b.round===2){finish(true);return}
     b.round++;
     if(pip()){next('aim');b.pass=0;newTram()}
     else{next('press');newProof()}
   }
   if(b.phase==='miss'&&b.age>.69){
     if(b.bag<3-b.round)finish(false);
     else{next('aim');b.pass++;newTram()}
   }
 }
 function inputAction(){
   if(!booth||mode!=='booth'||clickLock>0)return;
   if(booth.phase==='ready')startBooth();
   else if(booth.phase==='aim')toss(cursor);
   else if(booth.phase==='press'){if(cursor===3)undo();else turnPlate(cursor)}
   else if(booth.phase==='win'||booth.phase==='lost'){
     if((cursor===0)===(booth.phase==='win'))close();else newBooth()
   }
 }

 // PAPER ROUTE. The signal is exactly one flight time ahead of the chute.
 // Two windows on the first run, then the semaphore closes one line per pass.
 const targetX=710,slotY=427,windup=.09,flight=[.49,1.06];
 const sky=[
   ['#553752','#df5057','#ffbc57','#eb3437','#7b2645'],
   ['#32215d','#9a4381','#ff9b62','#0cc7bb','#06657b'],
   ['#161935','#393370','#e9596c','#ffa523','#93352c']
 ];
 function newTram(){
   const b=booth;
   b.speed=[235,305,368][b.round];
   b.radius=[74,68,62][b.round];
   b.car=b.phase==='ready'?targetX+b.speed*(flight[1]+windup):1435;
   b.blocked=b.round?(b.round-1+b.pass)%2:-1;
   b.shot=null;
   b.trailCar=null
 }
 function gate(i){return targetX+booth.speed*(windup+flight[i])}
 function inWindow(i){return i!==booth.blocked&&abs(booth.car-gate(i))<=booth.radius}
 function arcPos(u,i){
   return [lerp(187,targetX,u),lerp(455,slotY,u)-4*u*(1-u)*(i?281:115)]
 }
 function toss(i){
   const b=booth;
   if(b?.phase!=='aim'||b.shot||i<0||i>1)return;
   b.shot={i,age:0,start:b.car,stopped:i===b.blocked};
   b.bag--;fx('roll')
 }
 function tickTram(dt){
   const b=booth,q=b.shot;
   b.car-=b.speed*dt;
   if(!q){
     // Cue the leading edge, leaving the entire flash as reaction time.
     for(let i=0;i<2;i++){
       const edge=gate(i)+b.radius;
       if(i!==b.blocked&&b.car<=edge&&b.car+b.speed*dt>edge)fx(i?'coin':'glance')
     }
     if(b.car<345){
       const last=b.car;b.pass++;newTram();b.trailCar=last
     }
     return
   }
   q.age+=dt;
   const limit=windup+flight[q.i]*(q.stopped ? .5 : 1);
   if(q.age<limit)return;
   // Resolve at the instant of impact, including on low refresh-rate screens.
   b.car=q.start-b.speed*limit;
   const hit=!q.stopped&&abs(b.car-targetX)<=b.radius;
   b.burst=arcPos(q.stopped ? .5 : 1,q.i);
   b.msg=hit?'DELIVERED':q.stopped?'BLOCKED':b.car>targetX?'TOO EARLY':'TOO LATE';
   next(hit?'hit':'miss');fx(hit?'coin':'break')
 }

 // OVERPRINT. Rotate map plates by whole quarter turns. Each input is a
 // column of the current gear train. All three layouts are invertible mod 4.
 const gears=[
   [[1,0,0],[0,1,0],[0,0,1]],
   [[1,0,0],[-1,1,0],[0,0,1]],
   [[1,-1,0],[-1,1,-1],[0,-1,1]]
 ];
 const districts=[[-1,1,-1],[1,-1,-1],[1,1,-1]],plateX=[301,640,979],plateY=346;
 const turnTime=.26;
 function newProof(){
   const b=booth;
   b.plate=[0,0,0];b.moves=[];b.spin=null;
   // Reverse a short solution with a known turn count. A press never starts
   // solved, even on repeated visits. Left and right can be interchanged.
   const order=rand()<.5?[0,1,2]:[2,1,0];
   const pattern=pick([[[0,2],[1,2]],[[1,1,0,2],[1,1,2,2]],[[0,0,1,2,2],[0,0,1,1,1,2]]][b.round]);
   for(const i of pattern){
     const j=b.round===1?i:order[i];
     gears[b.round][j].forEach((v,k)=>b.plate[k]=(b.plate[k]-v+4)%4)
   }
 }
 function turnPlate(i,backwards=false){
   const b=booth;
   if(b?.phase!=='press'||b.spin||i<0||i>2)return;
   if(!backwards)b.moves.push(i);else b.moves.pop();
   b.spin={age:0,step:gears[b.round][i].map(n=>backwards?-n:n)};
   fx('zip')
 }
 function undo(){
   const b=booth;
   if(b?.moves?.length)turnPlate(b.moves[b.moves.length-1],true)
 }
 function tickProof(dt){
   const b=booth,s=b.spin;
   if(!s)return;
   s.age+=dt;if(s.age<turnTime)return;
   s.step.forEach((v,j)=>b.plate[j]=(b.plate[j]+v+4)%4);
   b.spin=null;
   if(b.plate.every(n=>!n)){next('dry');fx('stamp')}
   else fx(b.plate.some((angle,i)=>!angle&&s.step[i])?'coin':'click')
 }

 function newspaper(x,y,r=0,k=1){
   tf(x,y,r,k);
   rect(-31,-13,63,31,'#d5a27c',4,ink,4);rect(-32,-18,63,30,paper,3,ink,3);
   rect(-25,-12,49,5,ink);rect(-24,-4,16,11,'#484458');
   for(let i=0;i<3;i++)ln(-2,-4+5*i,23,-4+5*i,ink,1.7);
   rect(-11,-19,10,35,red,1,ink,1.6);end()
 }
 function proofPaper(){
   if(!img.paper)return;
   g.save();g.globalAlpha=.058;g.drawImage(img.paper,0,0,W,H);g.restore()
 }
 function sparks(x,y,a,c){
   const random=seeded(73);
   tf(x,y);g.globalAlpha*=clamp(1-a*a);
   for(let i=0;i<18;i++){
     let u=PI+random()*PI,d=(65+random()*145)*ease(a);
     tf(d*cos(u),d*sin(u)-a*110+125*a*a,u+4*a);
     if(i%3)spark(0,0,6+random()*10,i%2?paper:c,a);
     else rect(-8,-3,16,6,c);
     end()
   }
   end()
 }
 function skyline(){
   const b=booth,[top,mid,low]=sky[b.round],random=seeded(66+b.round);
   rect(0,0,W,H,grad(0,0,0,450,top,mid,low));
   const sunX=953-b.round*55,sunY=185+b.round*31;
   dot(sunX,sunY,260,sun(sunX,sunY,260,'#fff49fa5','#ffc74e00'));
   dot(sunX,sunY,116,b.round===2?'#ffeae3':'#ffe49b');
   for(let i=0;i<6;i++)rect(sunX-117,sunY+34+i*14,234,2+i,'#de5a5b88');
   for(let j=0;j<17;j++){
     let x=((random()*1620-time*17%1620+1620)%1620)-230,y=58+random()*240;
     tf(x,y,-.028,random()+.55);g.globalAlpha=.12;
     poly([0,0,40,-4,100,-4,122,-13,169,-17,191,-7,236,-4,167,0],paper);
     ln(-9,5,113,5,paper,2);end()
   }
   for(let j=0;j<5;j++){
     let x=1280-((time*56+j*35)%1540),y=93+sin(j*2)*18+11*j,a=sin(time*6+j)*6;
     tf(x,y,-.04);poly([-12,-a,-6,-a-3,0,1,6,-a-3,12,-a],null,'#261734',2.4,false);end()
   }
   for(let d=0;d<2;d++){
     let c=d?'#482541':'#8c3954';
     for(let j=-1;j<20;j++){
       let x=j*68+random()*10,y=218+random()*149+d*81,w=47+random()*46;
       rect(x,y,w,294,c);rect(x+w*.72,y,w*.28,271,'#15132e59');
       if(j%3===0){rect(x+w*.2,y-19,w*.51,20,c);ln(x+w*.47,y,x+w*.47,y-46,c,4);dot(x+w*.47,y-46,2.4,paper)}
       if(j%4===1){
         tf(x+w*.5,y);ln(-11,0,-11,-15,c,3);ln(11,0,11,-15,c,3);
         rect(-18,-43,36,32,c,3);poly([-22,-42,0,-54,22,-42],c);end()
       }
       for(let k=0;k<7;k++)for(let i=0;i<4;i++)if(random()>.49)
         rect(x+5+i*w*.16,y+9+k*17,w*.1,8,random()>.6?'#ffdba9ae':'#ff8c7180')
     }
   }
   // Tram wires frame the upper edge of the station.
   for(let xo of [25,1215]){
     tf(xo,226,.026);rect(-6,-109,12,356,ink);rect(-43,-90,86,9,ink);
     for(let i of [-1,1]){ln(i*39,-82,0,-55,ink,5);rect(29*i-6,-103,12,14,ink,2)}
     end()
   }
   for(let j of [0,1]){
     g.beginPath();g.moveTo(1203,123+j*11);g.quadraticCurveTo(1450,210+j*11,1677,183);g.strokeStyle=ink;g.lineWidth=3;g.stroke();
     g.beginPath();g.moveTo(54,126+j*8);g.quadraticCurveTo(-150,229,-251,143);g.stroke()
   }
   // Structural cross bracing and rail cap.
   rect(0,555,W,170,'#21172e');
   for(let x=-10;x<1380;x+=115){
     poly([x,558,x+53,605,x+112,558],null,black,13,false);rect(x,546,16,12,ink,3);
     dot(x+7,561,3.7,'#865069')
   }
   rect(0,543,W,7,'#fd9960',0,ink,3);rect(0,551,W,6,black)
 }
 function tram(x,hit,old=false){
   const b=booth,r=b.radius,[,,,c,d]=sky[b.round];
   tf(x,slotY);
   if(hit){let u=sin(booth.age*23)*Math.exp(-booth.age*7);g.translate(0,u*9);g.rotate(u*.045)}
   let glow=hit||!old&&!b.shot&&(inWindow(0)||inWindow(1));
   // Paired bogies. The axle centres follow distance, not frame time.
   rect(-114,88,228,21,black,7);
   for(let k of [-1,1])for(let j of [-1,1]){
     tf(k*78+j*18,102,x/14);dot(0,0,14,'#5e5365',black,5);dot(0,0,4,ink);
     ln(-8,0,8,0,ink,3);end()
   }
   rect(-132,19,264,77,d,14,black,6);
   rect(-132,9,264,75,c,12,ink,5);rect(-125,11,250,6,paper,2);
   for(let k of [-1,1]){
     rect(84*k-37,25,73,34,ink,6);
     for(let q of [-1,1]){
       let a=84*k+17*q;
       rect(a-14,28,28,27,grad(0,28,0,55,'#fff4b8','#ff9227'),3);
       poly([a-12,29,a+5,29,a-12,46],'#fffbc56b');
       if(q===k){dot(a,45,6,ink);oval(a,53,11,3,ink)}
     }
     for(let l=0;l<5;l++)ln(84*k-20+l*10,66,84*k-21+l*10,75,d,5);
     rect(130*k-8,76,16,14,'#7d626a',3,black,3)
   }
   rect(-34,25,68,49,paper,6,ink,4);
   poly([-32,29,0,51,32,29],null,ink,5,false);
   for(let k of [-1,1])ln(k*32,70,k*10,46,ink,3);
   dot(0,50,7,red,black,2);
   poly([-136,62,-273,76,-273,30,-136,47],'#fff3b140');dot(-134,55,10,'#fff4aa',black,4);dot(133,56,7,red,ink,4);
   rect(-144,5,288,13,d,6,ink,4);
   if(glow)dot(0,0,97,sun(0,0,97,'#fcf593d0','#ffe45a00'));
   rect(-r-6,-7,r*2+12,22,ink,6,glow?paper:'#ffbe40',4);
   if(hit){
     // Slide the delivery below the lip of the roof hatch.
     const u=clamp(b.age/.27);
     g.save();g.beginPath();g.rect(-r,-60,2*r,64);g.clip();
     newspaper((targetX-b.car)*(1-ease(u)),u*48-15,-.22+u*.2);
     g.restore()
   }
   for(let k of [-1,1]){
     rect(k*r-7,-21,14,34,glow?cyan:yellow,3,ink,3);
     poly([k*r,-31,k*(r-16),-51,k*(r+16),-51],glow?paper:yellow,ink,3)
   }
   end()
 }

 function guide(i){
   const b=booth,blocked=b.blocked===i,lit=inWindow(i)&&!b.shot;
   const c=i?cyan:yellow, x=gate(i), y=i?245:322;
   for(let j=0;j<26;j++){
     const u=(j+(time*3)%1)/26;
     if(!blocked||u<.49){
       const [a,d]=arcPos(u,i);
       dot(a,d,lit?5:3,blocked?'#baa1a0':c,ink,1.5)
     }
   }
   if(blocked){
     const [a,d]=arcPos(.5,i);
     // Put the arm above the high lane, below the low lane. The free
     // trajectory is always uninterrupted.
     tf(a,d,i?PI:0);
     rect(-8,14,16,239,ink);rect(-5,14,5,239,'#a96d55');
     for(let k=0;k<7;k++)rect(-7,52+k*29,14,9,'#ffbc42');
     dot(0,0,33,red,ink,6);dot(0,0,26,null,paper,3);
     icon('close',0,0,22,paper);
     end();return
   }
   if(b.shot)return;
   for(let h=y+41;h<slotY-7;h+=14)ln(x,h,x,h+6,lit?paper:c,lit?6:3);
   tf(x,y,0,lit?1.12:1);
   poly([-20,18,0,42,20,18],c,ink,4);
   slash(0,0,118,47,ink);slash(0,0,108,39,lit?paper:c);
   block(i?'HIGH':'LOW',0,1,29,ink,'center',1.26);
   if(lit)for(let j of [-1,1])spark(68*j,0,13,paper,time*5);
   end()
 }
 function platform(){
   const b=booth,q=b.shot;
   rect(0,505,284,93,'#7f3544',0,black,5);
   for(let j=0;j<3;j++)for(let k=0;k<5;k++)rect(74*k-35*(j%2),534+j*23,69,18,'#362035',2);
   rect(-5,500,298,23,'#dda16b',5,ink,6);rect(0,502,288,7,paper);
   for(let i=0;i<b.bag;i++)newspaper(48+sin(i*14)*3,488-i*20,.04*cos(i*3),.93);
   let kick=0,lean=0;
   if(q&&b.phase==='aim'){
     const u=q.age-windup;
     kick=u<0?-sin(PI*q.age/windup)*9:sin(PI*clamp(u/.28))*25;
     lean=u<0?-.13:sin(PI*clamp(u/.37))*.22
   }
   shadow(169,500,88,10,.66);
   tf(159,500-kick,lean);
   merchantSprite('pigeon',0,0,159+sin(time*4)*2,1,kick>0?.9:0);
   end()
 }
 function throwButton(i,x){
   const b=booth,hot=hitButton('throw'+i,x,642,264,83,()=>toss(i))&&!mobile();
   const lit=inWindow(i)&&!b.shot,c=i?cyan:yellow,blocked=b.blocked===i;
   tf(x,642-(hot?5:0),-.03);
   slash(0,5,276,87,black);slash(0,1,270,83,hot?paper:ink);
   slash(0,1,260,73,blocked?'#493747':lit?paper:c);
   const color=blocked?'#cc9b9e':black;
   if(blocked)icon('close',-83,0,22,red);
   else{
     g.beginPath();g.moveTo(-103,11);g.quadraticCurveTo(-78,i?-49:-17,-53,11);
     g.lineWidth=4;g.strokeStyle=color;g.stroke();
     poly([-65,7,-51,16,-52,0],color)
   }
   block(i?'HIGH':'LOW',25,1,46,color,'center',1.3);
   if(hot)poly([-150,-16,-120,1,-150,17],red,black,3);
   end()
 }
 function route(){
   const b=booth,q=b.shot,hit=b.phase==='hit',miss=b.phase==='miss';
   skyline();
   for(let j of [0,1])guide(j);
   if(b.trailCar!==null&&b.trailCar>-174)tram(b.trailCar,false,true);
   // Hold just long enough to see the catch, then clear the stage.
   const depart=hit||miss?clamp((b.age-.19)/(hit ? .62 : .48)):0;
   tram(lerp(b.car,-196,depart*depart),hit);
   platform();
   if(b.phase==='aim'&&q){
     let u=clamp((q.age-windup)/flight[q.i]);
     for(let j=6;j>0;j--)if(u>j*.027){
       let [x,y]=arcPos(u-j*.027,q.i);
       dot(x,y,14-2*j,q.i?cyan:yellow)
     }
     const [x,y]=arcPos(u,q.i);newspaper(x,y,-.22+u*TAU*(q.i?2:1),.62+.38*ease(q.age/.16))
   }
   if(hit||miss){
     const [x,y]=b.burst;
     sparks(x,y,b.age/.85,hit?cyan:red);
     if(miss)newspaper(x-94*b.age,y-225*b.age+700*b.age*b.age,b.age*10);
     tf(673,254-sin(PI*clamp(b.age/.62))*16,-.08);
     slash(0,0,364,84,ink);caption(b.msg,0,0,59,hit?yellow:paper,318,'center',1.31);end()
   }
   proofPaper();
   if(b.phase==='aim'){
     rect(0,588,W,132,'#0e0c1e');
     caption(b.blocked===-1?'USE EITHER ARC':'DODGE THE SIGNAL',45,623,33,paper,310);
     caption('THROW ON THE FLASH',45,663,28,yellow,310);
     throwButton(0,529);throwButton(1,832);
     const hint=padUI()?'D-PAD  /  A':mobile()?'TAP TO THROW':'ARROWS  /  SPACE';
     caption(hint,1111,637,27,paper,214,'center')
   }
 }

 const brass='#f9bc65',teal='#164855',litInk='#21cbc3';
 function bolt(x,y,r=7){
   dot(x,y+2,r+1,black);
   dot(x,y,r,grad(x,y-r,x,y+r,paper,brass,'#a5634e'),ink,1.5);
   ln(x-r*.43,y+r*.43,x+r*.43,y-r*.43,'#522635',2)
 }
 function pressBed(){
   const b=booth,f=b.phase==='dry'?clamp(b.age):0;
   rect(0,0,W,H,'#241829');
   // Enamel, feed rollers, and a paper edge with pin-feed perforations.
   for(let j=0;j<18;j++)ln(0,8+j*43,1280,8+j*43,'#422338',3);
   rect(34,111,1212,478,teal,32,black,8);
   rect(44,122,1192,456,null,26,'#428584',4);
   rect(54,128,1172,443,null,24,black,4);
   for(const x of [72,1208])for(const y of [146,546])bolt(x,y,9);
   rect(99,158,1082,377,black,14,ink,4);
   rect(109,165,1062,364,grad(0,165,0,519,'#cf926c','#ffedc3','#f6d699','#bd7856'),10);
   for(let i=0;i<17;i++){
     const y=165+(i*22+f*163)%363;
     for(let x of [125,1155])dot(x,y,5,'#854a3a')
   }
   for(const y of [154,538]){
     rect(79,y-13,1122,26,'#864625',7,black,5);
     for(const x of [99,1181]){rect(x-18,y-17,36,34,brass,8,black,4);bolt(x,y,8)}
     rect(137,y-17,1006,34,grad(0,y-17,0,y+17,'#321b2b','#aa3434','#f8714c','#783042','#170e1e'),10,ink,4);
     for(let i=0;i<2;i++){
       let x=149+i*956;
       rect(x,y-19,25,38,brass,4,ink,4);rect(x+6,y-13,5,11,paper,2)
     }
   }
   for(const k of [-1,1]){
     let x=640+k*(553+27),y=plateY;
     rect(x-36,y-46,72,92,black,16);rect(x-33,y-47,66,79,'#663946',14,black,4);
     rect(x-22,y-37,44,61,k===-1||f>0?litInk:'#4c2330',10,black,3);
     if(k===-1)poly([x-12,y-4,x,y-28,x+12,y-4],ink);
     if(k===-1)dot(x,y-3,12,ink);
     else{rect(x-15,y-20,30,26,paper,1,black,3);ln(x-11,y-14,x+11,y-14,ink,4);for(let j=0;j<3;j++)ln(x-10,y-8+j*5,x+11,y-8+j*5,ink,1.8)}
   }
 }
 function plateRoad(ps,on,offset=0){
   poly(ps,null,'#f9d489',30,false);
   poly(ps,null,black,24,false);
   poly(ps,null,on?litInk:'#755161',15,false);
   g.save();g.setLineDash([9,14]);g.lineDashOffset=-time*39+offset;
   poly(ps,null,on?paper:'#d8ad7e',3,false);
   g.restore()
 }
 function platePort(x,y,on){
   dot(x,y,14,ink);dot(x,y,9,on?litInk:brass);dot(x,y,4,ink)
 }
 function pressRoads(){
   const b=booth,signs=districts[b.round];
   let x=95,y=plateY;
   const flow=i=>b.plate.slice(0,i).every((v,k)=>!v&&!b.spin?.step[k]);
   for(let i=0;i<4;i++){
     const X=i===3?1185:plateX[i]-83,Y=i===3?plateY:plateY+signs[i]*83,h=(x+X)/2;
     const way=[x,y,h,y,h,Y,X,Y];
     plateRoad(way,flow(i));
     if(i>0)platePort(x,y,flow(i));if(i<3)platePort(X,Y,flow(i));
     x=X+166;y=Y
   }
 }
 // Each plate carries a hand-engraved landmark on the unprinted bank.
 function landmark(i,glow){
   let stone=glow?teal:'#765048',c=glow?'#fffcc0':'#d9a56a';
   for(let j=-3;j<=3;j++){
     let h=13+floor((sin(j*4+i*11)+1)*12);
     rect(19*j-8,-h,17,h,stone,0);
     for(let k=0;k<3;k++)if(8*k+8<h)rect(19*j-4,-h+5+k*8,5,3,c)
   }
   if(i===0){
     rect(-21,-49,42,49,'#d98b51',1,ink,3);
     rect(-24,-55,48,10,stone,1,ink,3);
     poly([-22,-56,0,-82,22,-56],stone,ink,3);ln(0,-81,0,-88,ink,2);
     dot(0,-34,13,c,ink,3);ln(0,-34,0,-43,ink,2);ln(0,-34,7,-34,ink,2);
     for(let x of [-11,0,11])rect(x-2,-14,5,13,ink,1)
   }
   if(i===1){
     for(let x of [-26,5,33]){
       let h=x===5?76:57;
       rect(x-7,-h,14,h,'#e05e3b',1,ink,3);rect(x-11,-h-4,22,8,stone,2,ink,2);
       rect(x-5,-h+11,10,8,c);rect(x-5,-h+25,10,8,c)
     }
     for(let x of [-32,0,32]){
       poly([x-16,0,x-16,-34,x+16,-24,x+16,0],stone,ink,3);
       rect(x-9,-19,17,8,c,1);ln(x,-19,x,-11,ink,2)
     }
   }
   if(i===2){
     for(let x of [-34,34]){
       rect(x-7,-54,14,56,'#eb7043',1,ink,3);
       poly([x-11,-55,x,-71,x+11,-55],ink)
     }
     for(let j=-5;j<=5;j++){
       const x=j*12,y=-29-24*(1-cos(x*.088))*.5;
       ln(x,y,x,-12,ink,2);
       if(j<5)ln(x,y,x+12,-29-24*(1-cos((x+12)*.088))*.5,ink,3)
     }
     rect(-69,-15,138,7,stone,2,ink,2)
   }
   ln(-69,0,69,0,ink,3);ln(-55,6,55,6,stone,2)
 }
 function plateArt(i,hot){
   const b=booth,s=b.spin,sign=districts[b.round][i];
   let u=s?clamp(s.age/turnTime):0,step=s?.step[i]||0;
   let t=u*u*(3-2*u)+sin(PI*u*3)*.055;
   let rotation=(b.plate[i]+step*t)*PI/2;
   let on=b.plate[i]===0&&!step;
   tf(plateX[i],plateY);
   if(hot){dot(0,4,155,ink);dot(0,-1,153,yellow)}
   dot(0,6,143,'#472537',ink,4);
   dot(0,0,142,grad(0,-141,0,135,paper,brass,'#ab5534'),ink,5);
   dot(0,0,131,black);dot(0,0,126,on?litInk:'#c24439');
   for(let j=0;j<8;j++){
     const r=(j+.5)*PI/4;bolt(cos(r)*136,sin(r)*136,4.4)
   }
   tf(0,0,rotation);
   dot(0,0,117,on?'#fff2c9':'#f9d5a3',black,5);
   const city=seeded(825+i*210+b.round);
   for(let row=-5;row<=5;row++)for(let col=-5;col<=5;col++){
     const x=col*18,y=row*18;
     if(x*x+y*y<9200)rect(x-6,y-7,11,9+city()*5,city()>.5?'#86462d30':'#9a432018',1)
   }
   tf(0,sign<0?59:-13);
   landmark((i+b.round)%3,on);
   end();
   plateRoad([-83,sign*83,-50,sign*83,-30,sign*59,31,sign*59,51,sign*83,83,sign*83],on);
   for(const x of [-83,83])platePort(x,sign*83,on);
   end();
   // Registration marks stay on the press bed as the dial moves.
   for(const k of [-1,1]){
     tf(0,0,Math.atan2(sign,k));
     poly([112,-15,131,-14,145,0,131,14,112,15],black);
     dot(122,0,9,on?litInk:brass);
     end()
   }
   end()
 }
 function turnArrow(i,d){
   if(!d)return;
   tf(plateX[i],plateY,0,d,1);
   arc(0,0,159,-1.93,-1.23,ink,14);
   arc(0,0,159,-1.93,-1.23,d<0?red:yellow,8);
   poly([46,-164,76,-143,41,-138],d<0?red:yellow,ink,3);
   end()
 }
 function overprint(){
   const b=booth;
   pressBed();pressRoads();
   let focus=-1;
   for(let j=0;j<3;j++){
     let hot=b.phase==='press'&&hitButton('plate'+j,plateX[j],plateY,305,313,()=>turnPlate(j));
     if(hot)focus=j;plateArt(j,hot)
   }
   let directions=b.spin?.step||gears[b.round][focus];
   if(directions)directions.forEach((v,i)=>turnArrow(i,v));
   if(b.phase==='dry'){
     let a=clamp(b.age/.7);
     sparks(652,336,a,cyan);
     tf(640,341,-.085,1+.42*(1-ease(b.age/.13)));
     slam('IN REGISTER',0,0,red);end()
   }
   proofPaper();
   if(b.phase==='press'){
     const clue=['JOIN THE INK LINE','CENTRE TURNS THE LEFT PLATE TOO','NEIGHBOURS TURN BACKWARDS'][b.round];
     tf(489,650,-.02);
     slash(0,0,811,106,ink);caption(clue,0,-16,42,paper,751,'center',1.25);
     caption(padUI()?'D-PAD TO PICK     A TO TURN':mobile()?'TAP A PLATE TO TURN IT':'CLICK A PLATE    /    ARROWS + SPACE',0,25,24,brass,699,'center',1.21);
     end();
     tabButton('undo','UNDO',1061,647,209,61,undo)
   }
 }

 function slam(s,x,y,c){
   tf(x,y);rect(-216,-50,432,100,paper,4,ink,7);
   rect(-206,-40,412,80,null,3,c,5);caption(s,0,0,62,c,387,'center',1.28);end()
 }
 function header(){
   const b=booth;
   tf(177,60,-.069);
   slash(0,3,385,90,ink);caption(b.game.name,4,0,65,paper,316,'center',1.25);
   end();
   tf(1001,60,-.044);slash(0,0,261,68,black);
   const count=b.round+(['win','hit','dry'].includes(b.phase)?1:0);
   for(let j=0;j<3;j++){
     let active=count>j,here=j===b.round;
     tf((j-1)*72,0);
     rect(-29,-19,58,38,active?yellow:here?paper:'#3c3046',2);
     if(pip())poly([-28,-18,0,3,28,-18],null,black,3,false);
     else{rect(-22,-14,44,8,ink);for(let k=0;k<3;k++)ln(-20,k*6,20,k*6,ink,2)}
     if(active){tf(3,0,-.21);dot(0,0,21,red,ink,2);poly([-11,0,-3,8,13,-8],null,paper,5,false);end()}
     end()
   }
   end()
 }
 function ready(){
   const b=booth;
   rect(0,583,W,137,ink);
   let cue=pip()?'HIT THE MAIL TRAM':'PRINT A WAY THROUGH';
   let hint=pip()?'Throw when HIGH or LOW flashes. Three trams, five papers.':'Turn the plates to join the ink line from left to right.';
   caption(cue,67,627,49,yellow,715,'left',1.18);
   label(hint,67,678,21,paper,'left');
   tabButton('first',pip()?'DELIVER':'PRINT',1053,651,289,67,startBooth,true);
   if(!tickets.has(room)){
     tf(620,59,-.025);
     slash(0,0,435,43,ink);caption(rooms[b.game.bridge].name.toUpperCase()+'   /   BRIDGE',0,0,25,cyan,388,'center',1.21);end()
   }
 }
 function result(){
   const b=booth,win=b.phase==='win';
   rect(0,0,W,H,'#0c0a20a8');
   tf(639,332,-.049,.92+.08*ease(b.age/.22));
   slash(7,11,916,335,red);slash(0,0,907,332,black);
   merchantSprite(vendor(),-287,99,222);
   const head=win?b.recruit?names[vendor()]+' JOINS THE CREW':pip()?'ROUTE COMPLETE':'MAP IN PRINT':'OUT OF PAPERS';
   caption(head,126,-91,69,win?yellow:paper,555,'center',1.24);
   ln(-146,-38,394,-38,'#635160',2.5);
   if(win){
     const place=rooms[b.game.bridge].name.toUpperCase(), sold=stores[b.game.shop]?.[3]===-1;
     caption(place+' BRIDGE OPEN'+(b.topUp?'   +1 INK':''),122,1,34,cyan,532,'center',1.15);
     caption(guns[b.game.gun].name.toUpperCase()+(sold?'   /   SOLD':'   /   '+prices[3]+' INK AT '+rooms[b.game.shop].name.toUpperCase()),122,63,29,paper,525,'center',1.15)
   }else{
     caption('MISSED THE FLASH?',122,4,36,paper,511,'center');
     caption('WAIT FOR THE NEXT TRAM.',122,58,33,cyan,511,'center')
   }
   end();
   tabButton('first',win?'BACK':'RETRY',475,589,283,72,win?close:newBooth,true);
   tabButton('second',win?'AGAIN':'LEAVE',815,588,261,62,win?newBooth:close)
 }
 function boothScreen(){
   const b=booth;
   if(!b)return;
   if(pip())route();else overprint();
   header();
   if(b.phase==='ready')ready();
   else if(['lost','win'].includes(b.phase))result();
   roundButton('close',1220,52,close)
 }
 function screen(){
   if(mode==='shop')showroom();
   else if(mode==='roster')roster();
   else if(mode==='booth')boothScreen()
 }
 return {counterReset:reset,counterStep:step,counterPaint:paint,counterOverlay:prompt,
  counterInteract:open,counterClose:close,counterBuy:buy,counterSwitch:swap,counterScreen:screen,
  boothTick:tick,boothInput:inputAction,merchantSprite,crewReady};
})();
