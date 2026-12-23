let runner='rabbit',unlatched=-100,runCount=0;
const kinds={c:['snap',54,24,132,77],j:['stamp',76,30,113,84],b:['glider',32,23,207,64],r:['roller',108,36,158,88],q:['hound',1190,62,135,157],k:['press',2670,85,98,202]};
let blanks=[],streetMap=null,cleanRun=true,recoveredInk=false;
let stolen=0,firedBack=0,sceneShift=0,stain=[],dock=null,stampFlash=0;
const shells=['#ffbc30','#42ecfa','#ff7dbe','#bd93ff','#9dff59','#ff6d45'];
function bloom(o,col,r=87,n=24){
 parts.push({x:o.x,y:o.y,z:38,type:'bloom',age:0,life:.69,r,col,n,ang:t*13})
}
const got=k=>boosts.includes(k);
function begin(){
 sound.init();sound.pause(false);sound.mute(mute);
 score=kills=combo=chain=room=runTime=stolen=firedBack=plates=t=0;boosts=[];won=false;
 dock=null;seen.clear();cleared.clear();flags.clear();saved={};trail=[];
 p={hp:7,max:7,stock:4,catchFlash:0,salvo:0,r:18,charge:0,dir:0,dx:1,dy:0,steps:0,walk:0,bank:0,gun:0,last:'shot',kick:0,alt:0,guard:false};
 runCount++;initGuns(runner);counterReset();
 if(typeof courierReset==='function')courierReset();
 fx('start');travel(0,-1)
}
function follow(){
 if(boss){
   let dx=abs(p.x-boss.x)+580,dy=abs(p.y-boss.y)*SY+427;
   return {x:lerp(p.x,boss.x,.48),y:(p.y+boss.y)*.5*SY-91,z:clamp(min(1240/dx,672/dy),.37,.80)}
 }
 let home=({hub:.623,shop:.692,arcade:.685,secret:.76})[island.kind];
 if(home){
   let w=clamp((max(abs(p.x)/island.w,abs(p.y)/island.h)-.55)/.65);
   return {x:p.x*lerp(.56,.99,w),y:p.y*SY*lerp(.59,.98,w)-lerp(85,21,w),z:lerp(home,.83,w)}
 }
 return {x:p.x*.902,y:p.y*SY*.915-26,z:cleared.has(room)?.784:.806}
}
function cacheGun(pos,id){
 let q={x:pos.x,y:pos.y,id};keep(q,32);
 for(let b of props)if(b.hp>0&&dist(q,b)<b.r+57){q.y+=b.r+64;keep(q,29)}
 drops.push(q);ring(q,yellow,126,.49)
}
function nearbyGun(){
 if(mode!=='play'||!cleared.has(room))return null;
 return drops.filter(q=>dist(p,q)<105).sort((a,b)=>dist(p,a)-dist(p,b))[0]||null
}
function takeGun(){
 const q=nearbyGun();
 if(!q||!giveGun(q.id))return false;
 if(q.pair)drops=drops.filter(d=>!d.pair);else drops.splice(drops.indexOf(q),1);
 fx('gun');dock={kind:'gun',id:q.id,at:t};return true
}
function refillActive(share){
 const weapon=heldGun(),capacity=guns[weapon.id].max;
 weapon.ammo=min(capacity,weapon.ammo+Math.ceil(share*capacity))
}
// One bottle for every clear. The three delivery streets pay an extra one
// for an intact coat and one for reclaiming a shot or a glider's payload.
// The clear is the only payout. Neither backtracking nor healing resets it.
function clearInk(){
 const address=typeof postHere==='function'&&postHere();
 const bonus=address?Number(cleanRun)+Number(recoveredInk):0;
 const previous=p.stock;
 p.stock=min(6,previous+1+bonus);
 if(bonus&&p.stock>previous){
   p.catchFlash=.22;
   for(let i=previous;i<p.stock;i++){
     const a=(i-previous+1)*TAU/(p.stock-previous+1)-PI*.5;
     parts.push({x:p.x+cos(a)*83,y:p.y+sin(a)*94,z:24,col:shells[i],age:0,life:.27,type:'pull'})
   }
 }
}
function travel(to,from=room){
 const old=rooms[from],prior=old&&old.doors.find(a=>a.to===to);
 const absX=p.x+(old?.X||0),absY=p.y+(old?.Y||0);
 if(from!==-1)saved[from]={props,mobs,spawns,stain,drops,clock:roomTime};
 room=to;island=rooms[to];let visited=seen.has(to);seen.add(to);trail.push(to);
 if(mode!=='play')change('play');
 resetImpact();p.flare=null;
 roomTime=0;wave=0;timer=0;danger=0;freeze=0;shake=0;flash=0;opening=visited?.42:1.3;tipTime=0;sceneShift=0;stampFlash=0;backDelay=.18;dock=null;unlatched=-100;
 let d=island.doors.find(a=>a.to===from),a=d?({N:PI/2,E:PI,S:-PI/2,W:0})[d.dir]:-PI/4;
 if(prior&&abs(absX-island.X-d.bx)<147&&abs(absY-island.Y-d.by)<147){
    p.x=absX-island.X;p.y=absY-island.Y;
    cam.x-=prior.dx;cam.y-=prior.dy*SY
 }else{
   Object.assign(p,{x:d?d.bx+cos(a)*83:0,y:d?d.by+sin(a)*83:65,dir:a,face:a,dash:0,cool:0,vx:0,vy:0});
 }
 p.inv=1.48;p.wakeAt=0;p.prevX=p.x;p.prevY=p.y;
 wake=[];traces=[];rollFlash=0;boss=null;shots=[];parts=[];bullets=[];drops=[];warnings=[];mobs=[];spawns=[];stain=[];
 streetMap=null;blanks=[];cleanRun=true;recoveredInk=false;
 if(saved[to]){
    ({props,mobs,spawns,stain,drops}=saved[to]);roomTime=saved[to].clock
 }else{
    props=island.cover.map(([x,y,type])=>({x,y,type,r:type==='barrel'?34:41,hp:type==='barrel'?19:39,hit:0}));
    if(island.lock){spawn(island.waves[0],0,-310)}
    else if(island.waves.length)nextWave();else cleared.add(room);
    if(island.secret){
      const fresh=island.cache.filter(id=>!p.pack.some(g=>g.id===id));
      cacheGun({x:0,y:-26},pick(fresh.length?fresh:island.cache));p.stock=6;p.hp=min(p.max,p.hp+2);fx('upgrade')
    }
 }
 keep(p);if(typeof courierArrive==='function')courierArrive(to,from);if(!prior)cam=follow();
 buildIsland();sound.mode(boss?'boss':'play');
 if(boss){p.gun=.26;p.cool=0;p.dash=0;p.inv=1.7;startDuel()}
 else if(from!==-1)fx('door')
}
function getSpawn(i,kind){
 // Prefer the authored workstation. If the player enters beside it, move the
 // worker up its lane instead of allowing a spawn on top of the courier.
 const [x,y]=island.sites[wave][i],spot={x,y},r=kinds[kind][2];
 let bestSpot=spot,bestValue=-Infinity;
 for(let ring=0;ring<=6;ring++)for(let j=0;j<(ring?16:1);j++){
   const a=TAU*j/16,site={x:x+ring*80*cos(a),y:y+ring*80*sin(a)};
   if(!walkable(site.x,site.y,r+7)||props.some(b=>b.hp>0&&dist(site,b)<r+b.r+9))continue;
   const gap=min(143,...spawns.map(b=>dist(b,site)),...mobs.map(b=>dist(b,site)));
   const value=min(330,dist(p,site))*2+gap*3-ring*5;
   if(value>bestValue){bestValue=value;bestSpot=site}
   if(gap>=143&&dist(p,site)>=330)return {kind,...site}
 }
 return {kind,...bestSpot}
}
function nextWave(){
 let row=island.waves[wave]||'';
 for(let i=0;i<row.length;i++)spawns.push({...getSpawn(i,row[i]),wait:(wave?.58:.34)+i*.145,slot:i});
}
function spawn(k,x,y,slot=0){
 let [image,hp,r,spd,height]=kinds[k],value=0,sign=rand()<.5?1:-1;
 const shift=room===8?2:plates?1:0;
 if(k!=='k'&&k!=='q'){hp=Math.round(hp*(1+.13*shift));spd*=1+.055*shift}
 let e={facing:Math.atan2(p.y-y,p.x-x),k,x,y,image,hp,max:hp,r,spd,height,value,sign,age:0,seed:between(0,6.28),a:0,clock:k==='k'?.72:between(.68,1.87),hit:0,ice:0,guard:k==='r'?2:k==='j'?1:0,stun:0,wind:0,rush:0,act:0,vx:0,vy:0,phase:0,warning:0};
 mobs.push(e);if(k==='k'||k==='q'){
  boss=e;giantInit(e);
 }else{
  e.clock=(room===1?.63:.35)+slot*.165+between(0,.11);
  e.sign=slot%2?1:-1;e.streetTell=true;e.lane=null
 }
 burst(e,blue,9,130);move(e,0,0);return e
}
function burst(o,col,n=10,power=180,z=28,type='bead'){
 for(let i=0;i<n;i++){
  let a=rand()*TAU,v=power*(.12+rand()),life=between(.19,.48);
  parts.push({x:o.x,y:o.y,z,vx:cos(a)*v,vy:sin(a)*v,vz:between(30,200),type:i%5===0&&type==='bead'?'spark':type,col,r:between(2.2,7.5),age:0,life,ang:a})
 }
}
function ring(o,col,r,d=.34,z=18,w=6){parts.push({x:o.x,y:o.y,z,type:'ring',age:0,life:d,r,col,w})}
function float(o,text,col=cream,z=55){parts.push({type:'text',text,col,x:o.x,y:o.y,z,life:.74,age:0})}
function zap(a,b,col=blue){parts.push({x:a.x,y:a.y,X:b.x,Y:b.y,z:26,type:'zap',col,age:0,life:.155})}
function rumble(power=2){try{if(input==='pad'&&pad?.vibrationActuator)pad.vibrationActuator.playEffect('dual-rumble',{duration:power*24,strongMagnitude:power*.08,weakMagnitude:power*.1}).catch(()=>{})}catch{}}
function hitHero(o){
 if(p.inv>0||p.dash>0||p.hp<=0)return;
 p.inv=1.26;
 const dir=elliptic(o&&Number.isFinite(o.vx)&&hyp(o.vx,o.vy)>0?Math.atan2(o.vy,o.vx):o?angle(o,p):p.dir+PI);
 if(p.guard){p.guard=false;ring(p,blue,120);pressMark(p,dir,blue,62,'burst');punch(p,dir,blue,3,5,.024);fx('shield');return}
 cleanRun=false;p.hp--;chain=combo=0;
 punch(p,dir,red,6,11,.043,true);pressMark(p,dir,red,53,'burst');
 flash=.085;danger=.48;rumble(7);fx('hurt');burst(p,red,14);ring(p,'#fff6af',126);
 bullets=bullets.filter(b=>dist(b,p)>114);
 if(p.hp<=0){change('lose');sound.mode('lose');updateBest()}
}
function updateBest(){}
function reward(e){
 kills++;burst(e,blue,9,160);ring(e,cream,e.r*2.15,.26);
 splat(e.x,e.y,e.k==='j'?'#ff197c':e.k==='r'?'#ffcc0a':'#00e0f4',1.3);
 fx('kill');charge(6);
 if(e===boss){
   giantFall(e);for(let i=0;i<6;i++)bloom({x:e.x+cos(i*1.05)*119,y:e.y+sin(i*1.05)*98},shells[i],138,28);
 }
}
function splat(x,y,c,r=.6){stain.push({x,y,c,r,ang:t*13});if(stain.length>42)stain.shift()}
function charge(n){const a=p.charge;p.charge=min(100,a+n);if(a<100&&p.charge===100)fx('combo')}
function bomb(o,r,power,col,chainable=true){
 ring(o,col,r,.32,12,13);burst(o,col,22,320);kickLens(elliptic(angle(o,p)),4);pressMark(o,angle(p,o),col,r*.42,'burst');fx('boom');
 for(let e of mobs)if(e.hp>0&&dist(e,o)<r+e.r)hurt(e,power,'boom',0,false);
 if(chainable)for(let b of props)if(b.hp>0&&dist(b,o)<r+b.r)breakProp(b,45);
 bullets=bullets.filter(b=>dist(b,o)>r)
}
function breakProp(b,n){b.hp-=n;b.hit=.1;if(b.hp<=0){burst(b,'#ffae4a',16,225,26,'chip');if(b.type==='barrel'){p.stock=min(6,p.stock+1);bomb(b,174,100,orange);splat(b.x,b.y,'#e33055',1.25)}else fx('break')}}
function hurt(e,n,kind,a,chainable=true,tint=null){
 if(e.hp<=0)return;
 let cold=kind==='ice',hot=kind==='blast',boom=kind==='boom',correct=cold&&e.k==='j'||hot&&e.k==='r',crush=0;
 const wasGuard=e.guard;
 if(e.guard>0){
  if(correct||boom){e.guard--;n*=1.17;charge(5);
    if(!e.guard){e.stun=.8;ring(e,cold?blue:'#ff9152',96);burst(e,cold?blue:orange,12);fx('break');splat(e.x,e.y,cold?blue:orange);e.wind=e.rush=0}
  }else {n*=.17;if(e.hit<=0){ring(e,'white',e.r*1.35,.15,26,3);fx('glance')}}
 }
 if(e===boss){
   if(e.k==='q'&&mobs.some(m=>m.escort&&m.hp>0)){
     if(!cold&&!boom)n*=.16;else if(cold)n*=.69
   }
   if(e.phase===1){if(cold){n*=1.93;charge(1.65)}else if(!boom)n*=.32}
   if(e.phase===2){if(hot){n*=1.5;charge(1.5)}else if(!boom)n*=.38}
 }
 if(cold&&!e.guard&&e!==boss){e.ice=1.65;if(e.k==='b'){e.stun=.54;e.wind=e.rush=0}}
 if(hot&&!e.guard&&e!==boss){
   if(e.ice>0){e.ice=0;crush=1;n+=27;bloom(e,blue,84);charge(7);fx('combo')}
   e.vx+=cos(a)*104;e.vy+=sin(a)*104;
   if(e.rush>0&&e.k==='r'){e.stun=.45;e.rush=0}
 }
 e.hit=.095;e.hp-=n;
 const broken=wasGuard&&!e.guard,weak=e.guard&&!correct&&!boom||e===boss&&(e.phase===1&&!cold||e.phase===2&&!hot)&&!boom;
 const impactColor=weak?'#91a0b5':cold?blue:hot?orange:tint||yellow;
 hitPress(e,a,impactColor,broken||crush?2:weak?.46:n>=43?1.4:1);
 if(e.hp<=0){reward(e);if(e===boss){p.inv=max(p.inv,1.5);for(let other of mobs)if(other.hp>0){other.hp=0;reward(other)}spawns.length=0;warnings.length=0;bullets.length=0;flash=.115;fx('boom')}}
 if(crush)bomb(e,got('shatter')?240:152,got('shatter')?58:26,blue,false)
}
function storm(){
 p.charge=0;p.inv=max(p.inv,1.18);flash=.08;punch(p,-PI*.5,yellow,5,8,.049,true);pressMark(p,p.dir,yellow,96,'burst');fx('boom');rumble(6);
 for(let b of bullets)burst(b,yellow,2,70);bullets=[];warnings=[];blanks=[];
 for(let e of mobs)if(e.hp>0){
   zap(p,e,yellow);hurt(e,e===boss?140:43,'boom',0);e.stun=e===boss?.18:.65;
   if(e!==boss){e.wind=e.rush=0;e.clock=.55;keep(e)}
 }
 for(let i=0;i<3;i++)ring(p,[yellow,cream,blue][i],460+i*128,.46+i*.17,24,16);
 for(let i=0;i<6;i++)bloom({x:p.x+210*cos(i*PI/3),y:p.y+210*sin(i*PI/3)},shells[i],145,25);tipTime=0;
}
function playerStep(dt){
 for(let k of ['inv','dash','cool','gun'])p[k]=max(0,p[k]-dt);p.kick=max(0,p.kick-8*dt);
 const nearDoor=cleared.has(room)&&island.doors.some(d=>unlocked(d)&&covers(p.x,p.y,d.strip));
 let len=hyp(mx,my),ux=mx/max(1,len),uy=my/max(1,len);
 if(input==='mouse'){
   let o=point(mouse.x,mouse.y);
   // Match the visible silhouette above the ground contact point.
   let target=null,md=Infinity;
   for(let e of mobs){let dx=o.x-e.x,dy=(o.y-e.y)*SY;
      let d=e===boss?hyp(dx/(e.k==='k'?214:194),(dy+(e.k==='k'?94:73))/(e.k==='k'?190:155)):hyp(dx/(e.r+4),(dy+10)/(e.r+8));
      if(d<1&&d<md){target=e;md=d}
   }
   p.dir=angle(p,target||o)
 }
 else if(hyp(aimX,aimY)>.18)p.dir=Math.atan2(aimY,aimX);
 else if(!firing&&len>.18)p.dir=Math.atan2(my,mx);
 if(input!=='mouse'&&firing){
   let rank=1,target=null;for(let e of mobs){let d=dist(e,p),diff=abs(turn(p.dir,angle(p,e)));let w=diff/(.23+e.r/(d+12))+.00024*d;if(w<rank){target=e;rank=w}}
   if(target)p.dir=angle(p,target)
 }
 if(!rt)p.printLatch=false;
 if(rt&&!p.printLatch&&!lt&&p.stock>0&&canPrint()){
   p.printLatch=true;
   flags.add('bridge'+room);p.stock--;stampFlash=.42;p.gun=.28;fx('stamp');rumble(3)
 }
 if(lt&&rt&&p.charge>=100&&(bullets.length||warnings.length||mobs.some(e=>e.age>.12)))storm();
 if(rollRequest>0&&!p.cool){
  let a=len>.1?Math.atan2(my,mx):p.dir;
  p.dx=cos(a);p.dy=sin(a);kickLens(elliptic(a)+PI,3.5);ring(p,cream,50,.18,2,4);p.cool=got('quick')?.43:.82;p.dash=.265;p.inv=max(.34,p.inv);fx('roll');rumble(2);
  if(got('mine'))for(let j=0;j<2;j++)warnings.push({x:p.x+p.dx*j*88,y:p.y+p.dy*j*88,r:107,left:.5+j*.14,full:.5+j*.14,mine:true});
  rollRequest=0;
 }
 rollRequest=max(0,rollRequest-dt);
 if(p.dash>0){
   p.vx=p.dx*220;p.vy=p.dy*220;move(p,p.dx*dt*825,p.dy*dt*825);if(rand()<dt*43)burst(p,cream,2,95,7);
 }else{
   p.vx=lerp(p.vx,ux*(nearDoor?601:395),1-Math.exp(-dt*23));p.vy=lerp(p.vy,uy*(nearDoor?601:395),1-Math.exp(-dt*23));move(p,p.vx*dt,p.vy*dt);if(firing&&!p.gun&&!p.printLatch)gunShoot()
 }
 p.catchFlash=max(0,p.catchFlash-dt);p.salvo=max(0,p.salvo-dt);
 let desired=(firing||input==='mouse'||len<.14)?p.dir:Math.atan2(my,mx);
 let offset=turn(p.face,desired);
 p.bank=lerp(p.bank,clamp(offset,-1,1),1-Math.exp(-dt*10));
 p.face+=offset*(1-Math.exp(-dt*(firing?41:20)));
 p.wakeAt-=dt;
 if(p.wakeAt<0){
   let moved=hyp(p.prevX-p.x,p.prevY-p.y);
   if(moved>1){
    let d=Math.atan2(p.y-p.prevY,p.x-p.prevX);
    wake.push({x:p.x,y:p.y,dir:d,age:0,roll:p.dash>0});
   }
   p.prevX=p.x;p.prevY=p.y;p.wakeAt=.022;
 }
 p.walk=lerp(p.walk,min(len,1),1-Math.exp(-16*dt));p.steps+=dt*(5+12*p.walk);
 for(let v of wake)v.age+=dt;wake=wake.filter(v=>v.age<.71);
 if(lt&&!p.dash&&p.stock<6){
  for(let b of bullets){
    if(b.dead||p.stock>=6||dist(p,b)>163||abs(turn(p.dir,angle(p,b)))>(got('angle')?1.55:1.05))continue;
    b.dead=true;p.catchFlash=.18;stolen++;recoveredInk=true;charge(3);refillActive(.017);
    parts.push({x:b.x,y:b.y,z:26,col:shells[p.stock],age:0,life:.16,type:'pull'});
    if(t-lens.ink>.17){
      lens.ink=t;pressMark(b,angle(b,p),blue,25);
      if(p.stock===5)punch(p,elliptic(angle(b,p)),blue,2,3,.014)
    }
    p.stock++;burst(b,blue,4,65);fx('shield');
  }
  bullets=bullets.filter(b=>!b.dead)
 }
 if(p.dash>0&&bullets.some(b=>dist(b,p)<34&&!b.grazed)){
   for(let b of bullets)if(dist(b,p)<34&&!b.grazed){
     b.grazed=true;charge(4);rollFlash=.29;
     if(t-lens.graze>.29){
       lens.graze=t;pressMark(b,Math.atan2(p.dy,p.dx),blue,42,'burst');
       punch(p,Math.atan2(p.dy*SY,p.dx),blue,3,4,.023);fx('glance')
     }
   }
 }
 rollFlash=max(0,rollFlash-dt);
}
function pellet(e,a,s,r=10,tint=0,x=e.x,y=e.y){
 bullets.push({x,y,vx:s*cos(a),vy:s*sin(a),r,tint,age:0})
}
function volley(e,a,s,n,delta,r=10,tint=0){for(let i=0;i<n;i++)pellet(e,a+delta*(i-(n-1)/2),s,r,tint);fx('enemy')}
function windup(e,d){e.wind=d;e.wait=d;e.a=angle(e,p);fx('telegraph')}
// Below the market the street ceases to be convex. A single distance field
// guides all ground workers around courtyards. Rebuild only when a crate
// opens a lane or the courier prints a missing bridge.
function streetLine(from,to,r,cover=true){
 const dx=to.x-from.x,dy=to.y-from.y,d2=max(1,dx*dx+dy*dy);
 if(cover)for(let b of props)if(b.hp>0){
   const u=clamp(((b.x-from.x)*dx+(b.y-from.y)*dy)/d2);
   if((b.x-from.x-u*dx)**2+(b.y-from.y-u*dy)**2<(b.r+r-.05)**2)return false
 }
 for(let i=1,n=Math.ceil(sqrt(d2)/21);i<n;i++)if(!walkable(from.x+dx*i/n,from.y+dy*i/n,r))return false;
 return true
}
function streetGrid(key){
 const grid=[],at=new Map(),step=60,r=37;
 for(let y=-floor(island.h/step)*step;y<island.h;y+=step)
 for(let x=-floor(island.w/step)*step;x<island.w;x+=step){
   if(!walkable(x,y,r)||props.some(b=>b.hp>0&&hyp(b.x-x,b.y-y)<b.r+r))continue;
   const v={x,y,links:[]},index=x+y*10000;grid.push(v);at.set(index,v);
   for(let off of [-step,-step*10000,-step*10001,-step*9999]){
     const u=at.get(index+off);
     if(u&&streetLine(v,u,r)){v.links.push(u);u.links.push(v)}
   }
 }
 return {key,grid,next:-1}
}
function streetNode(o){
 let best=Infinity,found;
 for(let c of streetMap.grid){
   const d=(c.x-o.x)**2+(c.y-o.y)**2;
   if(d<best){best=d;found=c}
 }
 return found
}
function streetCorner(e){
 const key=room+':'+props.length+':'+flags.has('bridge'+room);
 if(!streetMap||streetMap.key!==key)streetMap=streetGrid(key);
 if(streetMap.next<=roomTime){
   const root=streetNode(p);if(!root)return p;
   for(let n of streetMap.grid)n.next=null;
   const q=[root];root.next=root;
   for(let n of q)for(let u of n.links)if(!u.next){u.next=n;q.push(u)}
   streetMap.next=roomTime+.18
 }
 const start=streetNode(e);
 if(!start?.next)return p;
 let result=start;
 for(let n=start;n.next!==n;n=n.next){
   if(!streetLine(e,n.next,e.r))break;
   result=n.next
 }
 return result===start&&dist(e,start)<16?start.next:result
}
function streetPace(e,dt,d,speed){
 if((e.rethink=(e.rethink||0)-dt)<=0){
   e.rethink=.13;
   const k=e.k,radius=k==='c'?338:k==='j'?433:k==='r'?206:265;
   const clear=streetLine(e,p,e.r);
   if(!clear)e.turnTo=angle(e,streetCorner(e));
   else{
     let bearing=angle(e,p),arc=clamp((radius+125-d)/121,0,1.69)*1.53;
     e.turnTo=bearing+e.sign*arc;
     // Can the shutter step sideways without going into the gutter?
     let free=a=>streetLine(e,{x:e.x+cos(a)*84,y:e.y+sin(a)*84},e.r)&&walkable(e.x+cos(a)*84,e.y+sin(a)*84,e.r);
     if(arc&&!free(e.turnTo)){
       if(free(bearing-e.sign*arc)){e.sign*=-1;e.turnTo=bearing+e.sign*arc}
       else e.turnTo=bearing
     }
   }
 }
 move(e,cos(e.turnTo)*dt*speed,sin(e.turnTo)*dt*speed)
}
// Gliders commit to a landing on paper and can cut across a missing piece.
// Rollers run on the surface and stop at the first unprinted edge.
function chargeLane(e,d){
 const air=e.k==='b',a=angle(e,p),dx=cos(a),dy=sin(a);
 const length=min(d+(air?186:129),air?790:566);
 let l=0;
 for(let i=7;i<=length;i+=7){
   const x=e.x+dx*i,y=e.y+dy*i;
   if(!walkable(x,y,e.r+1)){if(air)continue;break}
   if(air&&props.some(b=>b.hp>0&&hyp(x-b.x,y-b.y)<b.r+e.r))continue;
   l=i
 }
 if(l<max(53,d-41))return null;
 return {x:e.x,y:e.y,a,dx,dy,l,speed:air?785:672,span:e.r,run:0}
}
function streetCue(e,d){
 const k=e.k;
 if(k==='c'){
   if(d>637||!streetLine(e,p,4,false))return false;
   windup(e,room===1?.55:.42);
   e.count=room===1||!plates?3:5;
   e.scatter=e.count===5?.184:.241;
   e.lane={x:e.x,y:e.y,l:min(d+104,566),a:e.a};
 }else if(k==='j'){
   if(d>759)return false;
   // Delivery address locks now. A stamp can land beyond an unprinted alley.
   windup(e,.95);
   const q={x:p.x+clamp(p.vx*.19,-83,83),y:p.y+clamp(p.vy*.19,-83,83),r:114};
   if(!floorHere(q.x,q.y)){q.x=p.x;q.y=p.y}
   q.a=angle(q,e)+PI/8;e.lane=q
 }else{
   if(d>(k==='b'?610:476))return false;
   const lane=chargeLane(e,d);if(!lane)return false;
   e.lane=lane;windup(e,k==='b'?.54:.77)
 }
 return true
}
function fireStamp(e){
 const q=e.lane;
 ring(q,'#ff4054',q.r,.23,0,15);burst(q,red,13,177,10,'chip');splat(q.x,q.y,'#9d123e',.91);
 const mark=stain[stain.length-1];
 mark.seal=roomTime;mark.tilt=-.18+e.sign*.09;
 fx('stamp');shake=max(shake,4.2);
 if(dist(p,q)<q.r+8)hitHero(q);
 for(let b of props)if(b.hp>0&&dist(b,q)<q.r+b.r)breakProp(b,47);
 for(let m of mobs)if(m!==e&&m.hp>0&&dist(m,q)<q.r+m.r)hurt(m,42,'boom',0);
 // A torn corner in the seal shows the safe sector between its outgoing dots.
 for(let i=1;i<8;i++){
   const a=q.a+i*PI/4;
   pellet(e,a,221,10,1,q.x+cos(a)*50,q.y+sin(a)*50)
 }
}
function streetRush(e,dt){
 const q=e.lane,air=e.k==='b',last=q.run;
 q.run=min(q.l,q.run+q.speed*dt);
 e.x=q.x+q.dx*q.run;e.y=q.y+q.dy*q.run;e.rush=(q.l-q.run)/q.speed;
 if(air){
   // Tear off two loose sheets at the start of the dive. Lift can intercept
   // them even if the glider itself clears a gap.
   if(last<42&&q.run>=42){
     for(let side of [-1,1])pellet(e,q.a+side*.29,327,10,1)
   }
 }else{
   q.trail.l=q.run;
   for(let b of props)if(b.hp>0&&dist(e,b)<b.r+e.r)breakProp(b,56);
   if(e.hp<=0||e.stun>0)return;
   for(let m of mobs)if(m!==e&&m.hp>0&&!q.struck.has(m)&&dist(m,e)<m.r+e.r){
     q.struck.add(m);hurt(m,57,'boom',q.a);m.vx+=q.dx*420;m.vy+=q.dy*420
   }
 }
 if(rand()<dt*19)burst(e,air?cream:orange,1,60,8,'chip');
 if(e.rush<=0){
   if(!air){fx('break');ring(e,orange,62,.26,8);shake=max(shake,2.6)}
   keep(e);e.stun=air?.29:.57;
 }
}
function ordinary(e,dt){
 const d=dist(p,e),k=e.k;
 if(e.rush>0){streetRush(e,dt);return}
 if(e.wind>0){
   e.wind=max(0,e.wind-dt);
   if(e.wind>0)return;
   if(k==='r'||k==='b'){
     let q=e.lane;e.rush=q.l/q.speed;fx('roll');
     if(k==='r'){
       q.struck=new Set();
       q.trail={x:q.x,y:q.y,dx:q.dx,dy:q.dy,a:q.a,l:0,age:0,speed:q.speed};
       blanks.push(q.trail)
     }
   }else if(k==='j')fireStamp(e);
   else volley(e,e.a,room===1?248:312,e.count,e.scatter);
   e.act++;e.clock=({j:2.56,c:1.53,b:1.27,r:1.5})[k]+between(-.13,.17);
   e.sign*=-1;e.rethink=0;return
 }
 e.clock-=dt;
 if(e.clock<=0){
   if(streetCue(e,d))return;
   e.clock=.096
 }
 streetPace(e,dt,d,e.spd*(e.ice>0?.43:1))
}
// A roller leaves a temporary strip of correction fluid. Each point gets its
// own .19 s grace period. One hot round crossing the strip reprints it.
const blankDelay=.19,blankWidth=29,blankLife=1.77;
function blankHit(q,obj,extra=0){
 const cut=clamp((obj.x-q.x)*q.dx+(obj.y-q.y)*q.dy,0,q.l);
 if(hyp(obj.x-q.x-q.dx*cut,obj.y-q.y-q.dy*cut)>blankWidth+extra)return false;
 return q.age-cut/q.speed<blankLife&&q.age>=cut/q.speed
}
function blankStep(dt){
 if(!blanks.length)return;
 for(let q of blanks){
   q.age+=dt;
   if(q.age>blankLife+q.l/q.speed)continue;
   const paint=shots.find(s=>s.life>0&&(s.kind==='blast'||s.kind==='comet')&&blankHit(q,s,s.r));
   if(paint){
     q.fixed=true;
     for(let u=0;u<q.l;u+=49)splat(q.x+q.dx*u,q.y+q.dy*u,'#f98522',.94);
     ring(paint,orange,71,.25,4);fx('zip');continue
   }
   if(blankHit(q,p,7)&&q.age-clamp((p.x-q.x)*q.dx+(p.y-q.y)*q.dy,0,q.l)/q.speed>=blankDelay)hitHero(q)
 }
 blanks=blanks.filter(q=>!q.fixed&&q.age<blankLife+q.l/q.speed)
}
function sim(dt){
 if(freeze>1e-6){freeze=freeze-dt<1e-6?0:freeze-dt;return}
 freeze=0;impactStep(dt);
 t+=dt;sceneShift=max(0,sceneShift-dt);stampFlash=max(0,stampFlash-dt);backDelay=max(0,backDelay-dt);roomTime+=dt;runTime+=dt;opening=max(0,opening-dt);tipTime-=dt;chain=max(0,chain-dt);if(!chain)combo=0;
 playerStep(dt);stepGuns(dt);
 for(let b of props)b.hit=max(0,b.hit-dt);
 for(let s of spawns)if((s.wait-=dt)<=0)spawn(s.kind,s.x,s.y,s.slot);
 spawns=spawns.filter(s=>s.wait>0);
 for(let e of mobs){
  if(e.hp<=0)continue;
  e.age+=dt;e.hit=max(0,e.hit-dt);e.ice=max(0,e.ice-dt);
  if(e!==boss&&!e.escort&&e.wind<=0&&e.rush<=0){
    for(let f of mobs)if(e!==f&&f.hp>0)separate(e,f,.32);
    move(e,e.vx*dt,e.vy*dt);e.vx*=Math.exp(-8*dt);e.vy*=Math.exp(-8*dt)
  }
  if(e.age<.38)continue;
  if(e.k==='b'&&p.dash>0&&dist(p,e)<e.r+p.r+14){e.hp=0;hitPress(e,Math.atan2(p.dy,p.dx),blue,1.6);reward(e);p.stock=min(6,p.stock+1);recoveredInk=true;refillActive(.028);continue}
  let heading=e.wind>0||e.rush>0?e.a:angle(e,p);e.facing+=turn(e.facing,heading)*min(1,dt*9);
  if(e.stun>0)e.stun-=dt;
  else if(e===boss)giantStep(e,dt);else ordinary(e,dt);
  if(e.stun<=0&&dist(p,e)<p.r+e.r-5)hitHero(e)
 }
 blankStep(dt);
 for(let s of shots){
  if(stepRound(s,dt))continue;
  let firework=s.kind==='comet';
  if(firework){
    s.trail.unshift({x:s.x,y:s.y});if(s.trail.length>17)s.trail.pop();
    if(s.life<1.54){
      let target=null,near=Infinity;
      for(let m of mobs)if(m.hp>0){
        let cost=dist(m,s)+120*abs(turn(s.a,angle(s,m)));
        if(cost<near){near=cost;target=m}
      }
      if(target)s.a+=clamp(turn(s.a,angle(s,target)),-12*dt,12*dt);
      s.vx=cos(s.a)*900;s.vy=sin(s.a)*900
    }
  }
  s.x+=s.vx*dt;s.y+=s.vy*dt;s.life-=dt;
  if(s.life<=0||!firework&&outside(s,32)){s.life=0;continue}
  let wall=props.find(b=>b.hp>0&&dist(s,b)<b.r+s.r-3);
  if(wall&&!firework){if(!wall.hit)pressMark(s,s.a,s.col||cream,16);breakProp(wall,s.n);s.life=0;burst(s,cream,3,90);continue}
  let e=mobs.find(m=>!s.memory?.has(m)&&m.age>.14&&m.hp>0&&(dist(s,m)<m.r+s.r+(m===boss?13:0)||m.k==='k'&&hyp((s.x-m.x)/103,((s.y-m.y)*SY+12)/53)<1||m.k==='q'&&hyp((s.x-m.x)/91,((s.y-m.y)*SY+25)/50)<1));
  if(e){
    if(firework){
      hurt(e,s.n,'blast',s.a);s.life=0;
      let radius=got('shatter')?158:109;
      bloom(e,s.col,radius,28);burst(e,s.col,12,220);fx('boom');kickLens(elliptic(s.a),1.5);
      for(let m of mobs)if(m!==e&&m.hp>0&&dist(m,e)<radius+m.r)hurt(m,s.n*.56,'boom',0);
      continue
    }
    hitRound(s,e);
  }
 }
 shots=shots.filter(s=>s.life>0);
 for(let b of bullets){
  const delta=typeof courierPace==='function'?dt*courierPace(b):dt;
  b.x+=b.vx*delta;b.y+=b.vy*delta;b.age+=dt;
  if(outside(b,0)||b.age>7){b.dead=true;continue}
  let wall=props.find(q=>q.hp>0&&dist(b,q)<q.r+b.r-6);
  if(wall){b.dead=true;breakProp(wall,6);burst(b,red,2,60);continue}
  if(dist(p,b)<b.r+11&&p.dash<=0){hitHero(b);b.dead=true}
 }
 bullets=bullets.filter(b=>!b.dead);
 for(let w of warnings)if((w.left-=dt)<=0){
  if(w.mine)bomb(w,w.r,42,yellow);else{ring(w,red,w.r,.25,4,14);burst(w,orange,15,200,7);shake=max(shake,3.4);fx('boom');if(dist(w,p)<w.r+7)hitHero(w)}
 }
 warnings=warnings.filter(w=>w.left>0);
 for(let q of parts){q.age+=dt;if(q.vx!=null){q.x+=q.vx*dt;q.y+=q.vy*dt;q.z+=q.vz*dt;q.vz-=780*dt}}
 parts=parts.filter(q=>q.age<q.life);
 if(parts.length>480)parts=parts.slice(-480);
 props=props.filter(b=>b.hp>0);mobs=mobs.filter(e=>e.hp>0);
 if(mode!=='play')return;
 if(!cleared.has(room)&&!boss&&!spawns.length&&wave+1<island.waves?.length){
   // A pause in Ink Market teaches the opening pair before adding gliders.
   // In later districts overlap the last worker with the next shift.
   if(!mobs.length||room!==1&&mobs.length===1&&mobs[0].age>1.25){
     wave++;nextWave()
   }
 }
 if(!cleared.has(room)&&!mobs.length&&!spawns.length){
   if(!timer){bullets=[];warnings=[];blanks=[];fx('wave')}
   timer+=dt;
   if(timer>(boss?1.96:.39)){
    cleared.add(room);unlatched=t;fx('open');rumble(4);
    if(typeof courierCleared==='function')courierCleared(room);
    if(island.kind==='press'){won=true;change('win');sound.mode('win');return}
    if(boss){
      flags.add('hound');p.guard=true;boosts.push('double');p.hp=min(p.max,p.hp+2);sound.mode('play');boss=null;
      // A single claim check. One side is the Hound’s gun, the other a
      // weapon imported from a district the player actually brought back.
      const local=plates===1?[4,5,6,7,8]:plates===2?[12,13,15,16,17]:[10,18,19,20,21];
      const eligible=local.filter(id=>!p.pack.some(w=>w.id===id));
      const alt=pick(eligible.length?eligible:local);
      let x=clamp(p.x,-1050,1050),y=clamp(p.y,-925,925);
      if(abs(p.x)>1050)x=p.x-Math.sign(p.x)*188;
      const sign=x>0?-1:1;
      const first=plates===2||plates===3&&delivered(6)?alt:11;
      for(let [k,id] of [first,first===11?alt:11].entries()){
        const h=x+sign*(abs(p.x)>1050?(-120+k*240):(-84+k*267));
        cacheGun({x:h,y},id);drops[drops.length-1].pair=true
      }
    }
    refillActive(.075);clearInk();
    if(room===8){p.hp=min(p.max,p.hp+2);p.stock=6}
   }
 }
 localRules(dt);
 let a=follow(),k=1-Math.exp(-dt*(boss?6.5:10.5));
 cam.x=lerp(cam.x,a.x,k);cam.y=lerp(cam.y,a.y,k);
 cam.z=lerp(cam.z,a.z,1-Math.exp(-dt*(boss?7:4)))
}
function near(pos,r){return pos&&hyp(p.x-pos[0],p.y-pos[1])<r}
function localRules(dt){
 if(typeof courierStep==='function')courierStep(dt);
 if(island.plate&&!(plates&island.bit)&&near(island.plate,62)){
   plates|=island.bit;fx(island.bit===1?'cyan':'red');ring(p,island.bit===1?blue:red,183,.64);
   p.hp=min(p.max,p.hp+2);p.inv=1.19;dock={kind:'plate',at:t};
 }
 if(cleared.has(room))counterStep(dt);
 if(mode!=='play')return;
 if(island.train){
   let x=trainPos();
   const pass=floor((roomTime+1.45)/5.75);
   if(x>-1710&&x<-1660&&!flags.has('train'+pass)){fx('telegraph');flags.add('train'+pass)}
   if(abs(p.x-x)<235&&abs(p.y)<63&&!p.dash&&!flags.has('post5'))hitHero(p);
   for(let e of mobs)if(abs(e.x-x)<235&&abs(e.y)<66&&e.age>.36&&e.train!==pass){
     e.train=pass;hurt(e,105,'boom',0);e.vx=569
   }
 }
 // Once a warning starts the worker braces. Otherwise the sorting belts and
 // tide displace both sides, including the targets of friendly fire.
 if(island.belts||island.flood)for(let actor of [p,...mobs]){
   if(actor.dash>0||actor.rush>0||actor.wind>0||actor.k==='b')continue;
   if(island.belts)for(let [x,y,X,Y,f] of island.belts){
     if(actor.x>x&&actor.x<X&&actor.y>y&&actor.y<Y)move(actor,dt*165*f,0)
   }
   if(island.flood&&abs(actor.y)<158)move(actor,sin(t*1.76)*dt*154,dt*90)
 }
 for(let d of island.doors)if(cleared.has(room)&&sealed(d)&&lt&&near([d.bx,d.by],172)){
    flags.add('peel'+d.to);fx('zip');ring({x:d.bx,y:d.by},yellow,215);unlatched=t
 }
 if(backDelay>0)return;
 for(let d of island.doors)if(unlocked(d)&&covers(p.x,p.y,d.strip)&&(d.x-p.x)*d.sx+(d.y-p.y)*d.sy<36){travel(d.to);return}
}
