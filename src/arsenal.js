// Every trigger pull buys a complete pattern. Child rounds inherit the ink
// that was loaded when their parent left the muzzle.
const guns=[
 ['Carbon .32',288,.109,19,'#ffbf26','#ef384f','Automatic sidearm'],
 ['Air Mail',160,.194,32,'#63f1de','#8c61d8','Homing paper planes'],
 ['Cat O’ Nine',88,.36,12,'#f477b8','#ffe936','Nine claw marks'],
 ['Triplicate',110,.304,20,'#9c8eff','#85f0ff','Three-shot burst'],
 ['Bank Shot',108,.282,44,'#4dffa4','#ffe147','Harder off a wall'],
 ['Stapler',132,.207,22,'#fa6055','#e9e4cc','Twin pins stop a rush'],
 ['Volcano',45,.578,108,'#ff8134','#bd3444','Rockets clear a blast zone'],
 ['Fine Print',51,.475,102,'#99e9ff','#f55667','Pierces a whole line'],
 ['Half Moon',94,.373,45,'#cb86fa','#fff8a6','Cuts again on return'],
 ['Bellows',90,.311,64,'#fabd45','#f85b74','Widening shock wave'],
 ['Needlework',499,.056,13,'#60dfca','#ff96b9','Builds speed as you fire'],
 ['Duet',138,.216,26,'#fb78ce','#55e3fe','Crossing streams'],
 ['Black Cat',40,.492,125,'#97e394','#ffb92e','Proximity mines'],
 ['High Tension',76,.346,55,'#ffc836','#84faff','Arcs between enemies'],
 ['Flypaper',73,.292,71,'#bbf751','#6cd5aa','Sticky time bombs'],
 ['Lodestone',86,.354,19,'#f04b58','#72bbfa','Converging iron filings'],
 ['Firecracker',66,.403,54,'#ff694e','#ffe87e','Splits into a fan'],
 ['Pinball',116,.255,44,'#f667cc','#53dbf4','Ricochets between targets'],
 ['Hot Type',300,.081,20,'#ffac18','#eb333e','Close-range fire'],
 ['Streetlight',70,.429,60,'#f2e346','#70edc0','Plants an electric fence'],
 ['Saturn',82,.366,43,'#bf80eb','#ffc17a','Orbits, then flies'],
 ['Confetti',51,.451,82,'#38dafa','#fe578d','Fires in every direction'],
 ['Paper Cut',72,.396,45,'#b8fcff','#f8b655','Three passing blades'],
 ['Nova',24,.794,122,'#ffe733','#ed51af','A constellation on impact']
].map(([name,max,delay,damage,color,trim,note],id)=>({id,name,max,delay,damage,color,trim,note}));
function initGuns(runnerId='rabbit'){
 const id=runnerId==='pigeon'?1:runnerId==='cat'?2:0;
 p.pack=[{id,ammo:guns[id].max}];p.slot=0;p.spinUp=0;p.swapped=0;p.peek=0;p.strike=0;p.echoes=[];
}
function heldGun(){return p.pack[p.slot]}
function switchGun(delta=1){
 if(!p?.pack?.length)return;
 let n=p.pack.length;
 for(let j=1;j<=n;j++){
   let k=(p.slot+j*(delta<0?-1:1)+n)%n;
   if(p.pack[k].ammo>0){
     if(k!==p.slot){p.slot=k;p.swapped=.25;p.peek=.9;p.spinUp=0;fx('select')}
     return true
   }
 }
 return false
}
function giveGun(id){
 const gun=guns[id];if(!gun)return false;
 let slot=p.pack.findIndex(b=>b.id===id);
 if(slot<0){slot=p.pack.length;p.pack.push({id,ammo:gun.max})}
 else p.pack[slot].ammo=gun.max;
 p.slot=slot;p.swapped=.4;p.spinUp=0;fx('upgrade');return true
}
function drySwipe(){
 p.gun=.27;p.kick=1;p.strike=.19;p.last='swipe';fx('roll');
 const reaches=(o,r)=>dist(p,o)<r+142&&abs(turn(p.dir,angle(p,o)))<1.28;
 for(let e of mobs)if(e.hp>0&&reaches(e,e.r)){
   hurt(e,44,lt?'ice':rt?'blast':'boom',p.dir);
   if(e!==boss){e.stun=max(e.stun,.18);e.vx+=cos(p.dir)*280;e.vy+=sin(p.dir)*280}
   burst(e,cream,4,120)
 }
 for(let b of props)if(b.hp>0&&reaches(b,b.r))breakProp(b,45);
 for(let b of bullets)if(!b.dead&&reaches(b,b.r)){b.dead=true;burst(b,mint,2,100)}
 bullets=bullets.filter(b=>!b.dead)
}
function gunRound(id,kind,a,n,v=960,r=8,life=1.5,offset=0,source=p,origin=31){
 const sh={id,kind,a,n,v,r,life,x:source.x+cos(a)*origin-sin(a)*offset,y:source.y+sin(a)*origin+cos(a)*offset,
    vx:cos(a)*v,vy:sin(a)*v,age:0,start:a,memory:null,col:kind==='ice'?blue:kind==='blast'?orange:guns[id].color};
 shots.push(sh);return sh
}
function gunShoot(){
 let a=p.dir,kind=lt?'ice':rt?'blast':'shot',volleySize=rt&&!lt?p.stock:0;
 if(kind==='blast'&&p.stock){
   const stock=p.stock;p.stock=0;firedBack+=stock;p.salvo=.4;
   if(stock>=3){pressMark(p,a,orange,46,'burst');punch(p,a+PI,orange,2,3,.02)}
   for(let i=0;i<stock;i++){
     let h=a+(i-(stock-1)*.5)*.36;
     shots.push({x:p.x,y:p.y,vx:cos(h)*460,vy:sin(h)*460,a:h,r:11,life:1.65,kind:'comet',n:(got('shatter')?53:41)*(got('strong')?1.3:1),col:shells[i],trail:[]})
   }
   fx('salvo');rumble(3)
 }
 if(!heldGun().ammo&&!switchGun(1)){drySwipe();return}
 const item=heldGun(),id=item.id,f=guns[id];
 item.ammo--;
 let d=f.damage*(got('strong')?1.27:1)*(lt?.87:rt?1.16:1);
 let delay=f.delay*(lt?1.17:rt?1.21:1)/(got('speed')?1.25:1);
 p.last=kind;p.gun=delay;p.kick=1;
 const fire=(dir=a,n=d,v=995,r=8,l=1.5,u=0)=>gunRound(id,kind,dir,n,v,r,l,u);
 switch(id){
 case 0:fire(a,d,1090,8,1.28,p.alt++%2?4:-4);break;
 case 1:fire(a+(p.alt++%2?.27:-.27),d,720,13,1.68);break;
 case 2:
   for(let j=-4;j<=4;j++)fire(a+j*.108,d,760+22*(4-abs(j)),8,.55);
   break;
 case 3:
   fire(a,d,1310);for(let j=1;j<=2;j++)p.echoes.push({room,delay:j*.068,n:d,kind,id});break;
 case 4:fire(a,d,892,13,2.28).banks=3;break;
 case 5:for(let side of [-1,1])fire(a,d,1240,6,1.21,13*side);break;
 case 6:fire(a,d,615,16,1.5);break;
 case 7:fire(a,d,2320,9,1.15).pierce=10;break;
 case 8:fire(a,d,927,24,1.65).pierce=18;break;
 case 9:fire(a,d,790,23,.78).pierce=12;break;
 case 10:
   p.spinUp=min(1,p.spinUp+.093);p.gun*=1.41-p.spinUp*.65;
   fire(a+sin(p.alt++*17)*p.spinUp*.079,d,1380,6);break;
 case 11:for(let s of [-1,1])fire(a,d,960,9,1.42,s*13).side=s;break;
 case 12:fire(a,d,840,13,4.1);break;
 case 13:fire(a,d,1730,10,1.02);break;
 case 14:fire(a,d,941,11,1.48);break;
 case 15:for(let j=-2;j<=2;j++)fire(a+j*.177,d,790,8,1.76).side=j;break;
 case 16:fire(a,d,894,12,1.25);break;
 case 17:fire(a,d,997,13,1.63).pierce=5;break;
 case 18:fire(a+sin(p.alt++*18)*.13,d,715,19,.49).pierce=6;break;
 case 19:fire(a,d,1270,10,.42);break;
 case 20:for(let j=0;j<2;j++)fire(a+j*PI,d,770,14,1.85).pierce=12;break;
 case 21:
   for(let j=0;j<12;j++)fire(a+j*PI/6,j?d*.52:d,810,10,1.14);
   break;
 case 22:for(let j=-1;j<=1;j++)fire(a+j*.26,d,950,21,1.3,j*21).pierce=8;break;
 case 23:fire(a,d,744,22,1.6);break;
 }
 if(got('spread'))for(let s of [-1,1])gunRound(0,kind,a+s*.19,d*.24,862,6,.79);
 if(got('double'))gunRound(0,kind,a+.04,d*.37,1010,7,1.12);
 fx(kind==='shot'?'shot'+id:kind);
 fireAccent(id,kind,a,delay,volleySize);
 if(delay>.36)rumble(delay*6);
}
function stepGuns(dt){
 if(!p.pack)return;
 if(!p.gun&&!heldGun().ammo)switchGun(1);
 p.swapped=max(0,p.swapped-dt);p.peek=max(0,p.peek-dt);p.strike=max(0,p.strike-dt);
 if(!firing||p.dash)p.spinUp=max(0,p.spinUp-dt*3);
 for(let s of p.echoes)if(s.room===room&&(s.delay-=dt)<=0){
   gunRound(s.id,s.kind,p.dir,s.n,1390);p.kick=1;fireAccent(s.id,s.kind,p.dir,.073);fx('shot')
 }
 if(p.echoes.length)p.echoes=p.echoes.filter(s=>s.room===room&&s.delay>0)
}
function roundTarget(s,range,cone=PI){
 let hit=null,best=Infinity;
 for(let e of mobs)if(e.hp>0&&e.age>.1&&!s.memory?.has(e)){
    let d=dist(s,e),offset=abs(turn(s.a,angle(s,e)));
    if(d<range+e.r&&offset<=cone&&d+offset*43<best){best=d+offset*43;hit=e}
 }
 return hit
}
function steerRound(s,a,v=s.v){s.a=a;s.vx=cos(a)*v;s.vy=sin(a)*v}
function subVolley(s,count,spread,power,v,seek=false){
 for(let i=0;i<count;i++){
   const u=gunRound(s.id,s.kind,s.a+(i-(count-1)/2)*spread,s.n*power,v,7,1.21,0,s,0);
   u.child=true;u.seek=seek;u.col=shells[i%6]
 }
}
function gunBlast(s){
 if(!s.life)return;
 s.life=0;
 let r=s.id===23?198:s.id===12?171:s.id===14?112:146;
 burst(s,s.col,17,270);ring(s,s.col,r,.25,16,11);kickLens(elliptic(angle(p,s)),4);pressMark(s,s.a,s.col,r*.51,'burst');fx(s.id===14?'break':'boom');
 if(s.id===23){
   bloom(s,s.col,206,28);subVolley(s,8,PI*.25,.139,522,true)
 }
 for(let e of mobs)if(e.hp>0&&dist(s,e)<r+e.r){
   hurt(e,s.n,s.kind==='shot'?'boom':s.kind,angle(s,e))
 }
 for(let b of props)if(b.hp>0&&dist(b,s)<r+b.r)breakProp(b,44);
 if(s.id===12||s.id===23)bullets=bullets.filter(b=>dist(b,s)>r)
}
function stepRound(s,dt){
 if(s.life<=0)return true;
 if(s.id==null)return false;
 let id=s.id;s.age+=dt;
 if(s.child&&!s.seek)return false;
 if(s.stuck){
   s.life-=dt;
   if(s.stuck.hp>0){s.x=s.stuck.x;s.y=s.stuck.y}
   if(s.life<=dt||s.stuck.hp<=0){s.life=dt;gunBlast(s)}
   return true
 }
 if(s.link){
   s.life-=dt;s.next-=dt;
   if(s.next<=0){
    let dx=s.x-s.link.x,dy=s.y-s.link.y;
    for(let e of mobs)if(e.hp>0){
      let u=clamp(((e.x-s.link.x)*dx+(e.y-s.link.y)*dy)/max(1,dx*dx+dy*dy));
      if(hyp(e.x-s.link.x-u*dx,e.y-s.link.y-u*dy)<e.r+10)hurt(e,s.n*.39,s.kind,s.a)
    }
    s.next=.177
   }
   return true
 }
 if(id===1||id===15||s.seek){
   const goal=roundTarget(s,id===15?560:760,id===15?1.42:2.24);
   let aim=goal?angle(s,goal):s.start-(id===15?s.side*.177:0);
   let v=(s.seek?10:id===15?4.25:6.5)*dt;
   steerRound(s,s.a+clamp(turn(s.a,aim),-v,v),s.seek?848:s.v)
 }else if(id===8&&s.age>.417){
   if(!s.returning){s.memory=null;s.returning=true}
   if(dist(p,s)<37){s.life=0;return true}
   steerRound(s,angle(s,p),1140)
 }else if(id===9){s.r=min(92,22+s.age*103)}
 else if(id===11){steerRound(s,s.start+cos(s.age*24)*.58*s.side)}
 else if(id===12){
   const u=clamp(1-s.age*1.74);
   steerRound(s,s.a,s.v*u*u);
   if(u===0&&roundTarget(s,106)){gunBlast(s);return true}
 }else if(id===16&&s.age>.248){subVolley(s,7,.122,.41,965);ring(s,s.col,46,.16);s.life=0;return true}
 else if(id===18){s.r=15+s.age*57}
 else if(id===20){
   if(s.age<.63){
     s.a=s.start+s.age*9.97;let r=clamp(s.age*9)*134;
     s.vx=(p.x+cos(s.a)*r-s.x)/dt;s.vy=(p.y+sin(s.a)*r-s.y)/dt;
   }else{
     if(!s.released){s.memory=null;s.released=true;s.a=p.dir+(cos(s.start-p.dir)>0?-.04:.04)}
     steerRound(s,s.a,1124)
   }
 }
 if(![4,6,8,12,14,19,23].includes(id)||s.child)return false;
 const X=s.x+s.vx*dt,Y=s.y+s.vy*dt;
 let onEdge=!floorHere(X,Y)||s.life<=dt;
 const barrier=props.find(b=>b.hp>0&&hyp(X-b.x,Y-b.y)<b.r+s.r-3);
 if(!onEdge&&!barrier)return false;
 if(id===19){makeFence(s);return true}
 if(id===8&&!s.returning&&!barrier){s.age=.42;return true}
 if(id===4&&s.banks>0&&s.life>dt){
   s.banks--;s.n*=1.55;
   if(barrier){
     breakProp(barrier,32);
     let away=angle(barrier,s);steerRound(s,2*away-s.a+PI);
   }else{
     let x=!floorHere(X,s.y),y=!floorHere(s.x,Y);
     if(x===y)steerRound(s,s.a+PI);else steerRound(s,x?PI-s.a:-s.a)
   }
   let goal=roundTarget(s,475,1.15);if(goal)steerRound(s,angle(s,goal));
   fx('glance');ring(s,s.col,34,.14);pressMark(s,s.a,s.col,22);return true
 }
 if(id===6||id===12||id===14||id===23){gunBlast(s);return true}
 return false
}
function makeFence(s){
 s.link={x:p.x,y:p.y};s.life=1.34;s.next=.024;fx('ice')
}
function hitRound(s,e){
 if(s.life<=0||s.memory?.has(e))return;
 const id=s.id,c=s.col||cream;
 if(!s.child){
   if(id===6||id===12||id===23){gunBlast(s);return}
   if(id===14){s.life=.47;s.stuck=e;fx('pop');return}
   if(id===19){hurt(e,s.n*.69,s.kind,s.a);makeFence(s);return}
 }
 hurt(e,s.n,s.kind,s.a,true,c);splat(e.x,e.y,c,.67);burst(s,c,3,137);fx('hit');
 if(id===5&&e!==boss){e.stun=max(e.stun,.315);e.rush=0}
 if(id===13||s.kind==='ice'){
   const radius=id===13?412:got('links')?352:245;
   let others=mobs.filter(m=>m!==e&&m.hp>0&&dist(e,m)<radius).sort((u,v)=>dist(u,e)-dist(v,e));
   let prev=e;
   for(let m of others.slice(0,id===13?5:got('links')?4:2)){
     zap(prev,m,id===13?yellow:blue);hurt(m,s.n*(id===13?.88:.67),s.kind,angle(prev,m));prev=m
   }
 }
 if(s.pierce>0){
   s.pierce--;if(!s.memory)s.memory=new Set();s.memory.add(e);
   if(id===17){
     let target=roundTarget(s,540);
     if(target){steerRound(s,angle(s,target),1175);fx('glance')}
     else s.life=0
   }else if(id===7)zap(s,e,c);
 }else s.life=0
}

// Little screen-printed illustrations. The grip is always at x=64 so the
// silhouettes share a wrist joint, even the accordion and the signal cannon.
const gunSprites=new Map();
function gunPlate(id){
 if(gunSprites.has(id))return gunSprites.get(id);
 const sprite=stamp(224,150,()=>{
   tf(12,75);
   const c=guns[id]?.color||yellow,z=guns[id]?.trim||red,K='#090b1e',L='#fff8df',G='#555374',J='#262337',M='#b4c6da',B='#425688';
   const plate=(p,h=c,r=4)=>poly(p,h,K,r);
   const bar=(x,y,w,h,C=c,r=4,s=4)=>rect(x,y,w,h,C,r,K,s);
   const bolt=(x,y,h=4)=>{dot(x,y,h,M,K,2);ln(x-h*.53,y+h*.53,x+h*.53,y-h*.53,K,1.4)};
   const disc=(x,y,r,h=c,b=4)=>{dot(x,y,r,h,K,b);arc(x,y,r*.78,3.45,4.8,L,2.3);arc(x,y,r*.83,.4,1.62,'#160f3257',r*.23)};
   const slit=(x,y,l,C=L)=>ln(x,y,x+l,y,C,2.9);
   const shine=(x,y,w,h,r)=>{g.save();g.beginPath();g.roundRect(x+2,y+2,max(w-4,1),h-4,r);g.clip();rect(x+1,y+h*.56,w-2,h*.4,'#1511334f',1);slit(x+4,y+4,w-10,'#ffffffad');g.restore()};
   const stripe=(x,y,n,a=6,b=8,C=K)=>{for(let i=0;i<n;i++)ln(x+i*a,y,x+i*a-3,y+b,C,3)};
   const pipe=(x,y,w,h,C=M,r=3)=>{bar(x,y,w,h,C,r);shine(x,y,w,h,r)};
   const grip=(x=57,y=6,w=27)=>{tf(x,y);plate([0,-16,w,-11,w-9,22,w-7,40,-18,40,-16,34,-12,31,-2,-1],J);plate([3,2,w-6,1,w-14,22,w-12,33,-10,33],z,2.7);for(let j=0;j<4;j++)ln(5-j*2,11+j*5,w-11-j*2,11+j*5,'#21162893',3);bolt(-4,29,2.5);end()};
   const trigger=()=>{bar(74,-4,35,29,J,9);rect(80,2,23,17,K,5);arc(96,7,7,1.64,4.03,M,2.7)};
   const stock=(C=z)=>{plate([2,-20,27,-17,58,-5,58,11,25,11,11,23,2,23],C);slit(9,-12,16);plate([2,-20,10,-20,10,23,2,23],G,3);bolt(20,-1,3)};
   const scope=(x=82,y=-45,w=57,C=z)=>{bar(x+16,y+7,15,24,G,2);pipe(x,y,w,15,C);pipe(x-4,y-2,12,20,J);pipe(x+w-10,y-4,16,24,C);bar(x+w+4,y,5,16,blue,2,2)};
   const tube=(x,y,n,C=M)=>{pipe(x,y-7,n,14,C);bar(x+n-9,y-11,12,22,J,2);slit(x+n-7,y-8,7,C)};
   const mag=(x,y,w=22,h=33)=>{tf(x,y,-.19);pipe(0,0,w,h,G);bar(0,h-8,w+2,9,c,1,3);bolt(w/2,11,3);end()};
   const body=(x=44,y=-25,w=94,h=40,C=c)=>{plate([x+6,y,x+w-3,y,x+w,y+5,x+w,y+h-8,x+w-11,y+h,x,y+h,x-4,y+8],C);poly([x-1,y+h*.58,x+w-2,y+h*.58,x+w-2,y+h-8,x+w-11,y+h-2,x+1,y+h-2],'#1015365c');slit(x+11,y+5,w-24);bolt(x+8,y+h-8,3)};
   const stack=(x,y,n,step=10,C=z,h=31)=>{for(let i=0;i<n;i++)bar(x+i*step,y,step-2,h,C,2,3)};
   const wing=(x,y,C=L)=>{tf(x,y);plate([0,0,-45,-28,-36,-13,-48,-17,-33,-2,-43,-5,-27,8,-6,11],C,3);ln(-7,5,-30,-13,B,2.2);ln(-9,5,-32,-3,B,2.2);end()};
   const star=(x,y,r,C=L)=>spark(x,y,r,C,-1.57,5,.49,K,2.6);
   const coil=(x,y,r)=>{disc(x,y,r,z);for(let j=0;j<7;j++){tf(x,y,j*TAU/7);bar(-3,-r+6,6,r*.4,M,1,1);end()}disc(x,y,r*.41,J,2.5);dot(x,y,r*.2,c)};
   function base(){trigger();grip()}
   switch(id){
    case 0: // Short vented rotary pistol.
     base();bar(33,-36,15,31,J,3);bar(138,-34,14,10,z,2);
     tube(112,-10,76);pipe(169,-27,24,35,J,6);pipe(90,-30,77,41,c,7);
     body(24,-26,89,41,'#f1f0e3');stripe(128,-17,4,8,12,K);
     disc(78,-6,26,z);disc(78,-6,18,J,3);
     for(let j=0;j<6;j++)dot(78+12*cos(j*PI/3),-6+12*sin(j*PI/3),3.5,c);
     bolt(78,-6);slit(32,-15,18,z);break;
    case 1: // Envelope with airmail piping and tail feathers.
     base();pipe(96,-16,83,20,G);plate([136,-18,177,-24,198,-7,177,9,136,4],c);wing(60,-4,L);wing(66,-17,z);
     bar(47,-30,96,45,L,5);for(let i=0;i<6;i++)ln(55+i*15,10,60+i*15,5,i%2?z:c,5);
     plate([49,-28,94,1,141,-28],c,3);disc(96,-5,10,z,2);star(96,-5,6);slit(155,-8,22);break;
    case 2: // Sawed-off with a lacquered lucky cat receiver.
     stock();base();for(let i=0;i<3;i++){pipe(92,-32+i*19,99,17,[G,L,J][i]);bar(179,-34+i*19,17,20,z,2,3)}
     pipe(118,-33,24,56,c);stripe(127,-19,2,7,22,L);
     plate([43,-10,43,-40,61,-29,84,-27,105,-42,103,-8,113,1,90,20,56,20,35,1],c);
     for(let i of [57,91]){dot(i,-8,6,K);dot(i,-10,2.5,z)}
     ln(45,5,25,1,K,3);ln(44,9,27,14,K,3);ln(98,6,116,0,K,3);ln(99,9,115,14,K,3);plate([69,-2,79,-2,74,4],K,1);disc(75,21,7,z,3);break;
    case 3:
     stock();base();mag(114,10,18,37);body(43,-24,103,46);
     for(let i=0;i<3;i++){tube(139,-23+i*16,53,[M,z,c][i]);bar(71+i*19,-15,15,24,L,1,2.5);ln(77+i*19,-8,80+i*19,2,J,3)}
     pipe(48,-36,77,13,G);slit(132,8,8);break;
    case 4: 
     base();bar(0,-13,60,18,'#c78b47');pipe(85,-17,97,23,'#ebc597');tube(155,-6,39,'#e1a759');
     body(39,-24,91,42,c);disc(77,-7,31,J);dot(77,-7,17,L);dot(77,-13,5,L,K,3);dot(77,-2,6,L,K,3);
     bar(110,-26,31,41,z,3);stripe(120,-18,3,8,21);break;
    case 5:
     base();pipe(28,-1,164,15,M);bar(22,-22,29,40,J);pipe(34,-21,151,14,G);
     plate([22,-24,37,-40,161,-32,197,-23,196,-12,174,-7,51,-16],c);
     ln(44,-34,149,-27,L,3);bar(172,-21,16,23,K);bolt(37,-13,7);
     for(let j=0;j<9;j++)ln(77+j*8,-9,77+j*8,-1,z,3);
     slit(99,6,67,K);break;
    case 6:
     base();grip(133,8,20);pipe(22,-30,158,51,G,11);
     plate([0,-37,34,-30,34,22,0,29],z);stack(44,-28,3,11,c,47);
     pipe(98,-34,66,57,z,9);stripe(110,-24,6,9,28,yellow);pipe(161,-38,30,66,c,6);bar(184,-35,11,59,K);
     star(79,-5,18,L);break;
    case 7:
     stock('#efe3d5');base();mag(99,7,16,27);tube(85,-10,111);bar(124,-19,17,18,K,2);
     body(45,-23,75,35,c);scope(53,-44,58,z);ln(139,1,156,30,K,5);bar(149,26,16,5,G);
     plate([66,-15,111,-15,92,-8,103,-8,72,4,85,-6,66,-7],K,1);break;
    case 8:
     base();body(27,-20,104,35);wing(71,-6,z);disc(129,-7,27,G);bolt(129,-7,8);
     plate([120,-59,153,-50,180,-37,195,-11,178,16,155,33,115,44,145,19,151,-9,148,-36],z);
     ln(169,-35,186,-11,L,3);ln(186,-11,170,12,L,3);star(82,-8,14);break;
    case 9:
     base();pipe(22,-31,43,57,z);
     for(let j=0;j<8;j++){let x=63+j*11;plate([x,-24,x+7,-36,x+14,-24,x+14,17,x+7,28,x,17],j%2?c:'#da8352',2.7);ln(x+8,-25,x+8,19,J,2)}
     plate([150,-23,188,-42,188,31,150,17],c);pipe(182,-44,14,77,L);
     for(let j=0;j<4;j++)dot(35,-20+j*11,3,L);stripe(50,-20,2,6,29);break;
    case 10:
     base();stock(J);pipe(56,-31,47,44,c);stack(110,-26,6,11,G,38);for(let j=0;j<4;j++)pipe(94,-27+j*12,98,9,j%2?M:J,2);
     pipe(164,-33,14,58,z);disc(76,12,29,G);disc(76,12,19,z,3);stack(63,0,5,6,L,25);pipe(59,6,34,12,c);bolt(76,12);break;
    case 11:
     base();stock();body(52,-19,70,35,L);for(let j of [-1,1]){
      tube(165,-7+j*18,28,j===1?c:z);
      for(let w of [17,10,2]){g.beginPath();for(let x=0;x<84;x++)g.lineTo(93+x,-7+cos(x*.077)*18*j);g.strokeStyle=w===17?K:w===2?L:j===1?c:z;g.lineWidth=w;g.stroke()}
     }
     disc(80,-6,21,J);for(let j of [-1,1])dot(80+j*8,-6,6,j===1?c:z);break;
    case 12:
     stock();base();pipe(71,-23,122,38,G);bar(137,-25,23,43,c,2);bar(176,-28,21,49,z,3);
     for(let j=0;j<8;j++){tf(82,-7,j*PI/4);pipe(-4,-43,8,17,z);end()}
     disc(82,-7,34,J);for(let j of [-1,1]){tf(82+j*11,-7,-j*.36);oval(0,0,8,5,c);ln(0,-4,0,5,K,3);end()}
     slit(145,-12,7,K);break;
    case 13:
     base();body(23,-24,101,45,G);tube(107,-7,85,z);stack(105,-32,6,11,c,49);disc(182,-8,15,z);
     plate([42,-54,87,-51,72,-23,102,-22,43,36,60,-6,27,-7],c);slit(48,-45,23);bolt(97,8);break;
    case 14:
     base();pipe(45,-19,126,33,J);pipe(136,-29,28,52,z);plate([161,-18,196,-11,196,-4,162,6],c);
     pipe(18,-44,102,57,c,21);stack(66,-13,3,11,G,27);bar(43,-54,35,15,M);stripe(41,-30,6,10,14);
     for(let j=0;j<4;j++)dot(113+j*7,-21+sin(j*3)*16,3+j%3,c,K,2);break;
    case 15:
     base();pipe(18,-17,68,25,G);disc(85,-6,26,J);coil(76,-6,18);
     for(let j of [-1,1]){tf(93,-7,0,1,j);plate([-9,4,12,-18,29,-35,96,-35,96,-10,40,-10,20,9],j===1?c:z);pipe(78,-36,19,27,L);slit(35,-30,38);end()}break;
    case 16:
     base();pipe(22,-20,125,35,c);pipe(129,-25,36,42,z);star(87,-4,17);stack(32,-17,2,10,J,31);
     for(let j=0;j<3;j++){tf(122,-34+j*25);pipe(0,-8,48,18,j===1?L:c);plate([48,-11,70,1,48,12],z,3);bar(0,-10,11,22,J);end()}break;
    case 17:
     base();pipe(25,-24,150,37,c);bar(65,-40,57,38,z,19);disc(82,-24,12,M);disc(103,-23,10,L);
     for(let j of [-1,1]){tf(145,-6,j*.35);pipe(-21,-7,70,14,j===1?z:c);end()}
     pipe(38,-31,19,51,J);star(97,7,14);break;
    case 18:
     stock();base();tube(60,-5,127,J);pipe(158,-14,29,22,c);
     for(let j=0;j<2;j++){pipe(33+j*37,-40,34,48,j?z:c,12);pipe(41+j*37,-48,18,12,G);bar(31+j*37,-18,39,11,J)}
     pipe(116,-21,38,32,z);stripe(129,-16,3,8,17,K);plate([183,-15,177,-36,191,-23,198,-32,196,-8],c,2.5);break;
    case 19:
     base();body(7,-22,122,40,M);tube(124,-5,63,G);bar(143,-23,30,40,J);
     for(let j=0;j<3;j++){disc(80+j*22,-5,10,[red,c,z][j],2);pipe(147,-19+j*12,22,8,[red,c,z][j])}
     pipe(178,-30,16,49,c);stripe(23,-12,5,8,15);break;
    case 20:
     base();tube(93,-5,99,z);stack(138,-17,3,12,G,24);disc(76,-6,40,c);
     tf(76,-6,-.34);oval(0,0,63,12,null,K,12);oval(0,0,63,12,null,z,6);end();
     disc(126,-33,9,L);star(67,-18,9);break;
    case 21:
     base();pipe(16,-21,118,39,z);
     for(let i=0;i<4;i++)star(29+i*23,-1,9,i%2?c:yellow);
     plate([112,-21,185,-49,185,36,112,17],c);stack(99,-23,2,11,J,42);pipe(177,-49,16,87,z);
     for(let i=0;i<5;i++)ln(119,-15+6*i,164,-31+13*i,i%2?L:yellow,3);break;
    case 22:
     base();body(9,-24,126,40,M);stack(28,-14,6,9,c,18);
     for(let i of [-1,1,0]){tf(97,-6,i*.39);plate([0,-4,44,-18,98,-7,45,8,17,14],L,3);plate([0,-4,88,-7,45,8,17,14],c,2.4);ln(51,-13,69,-10,M,2);end()}
     disc(98,-6,18,J);disc(98,-6,9,z,2);break;
    case 23:
     base();pipe(36,-26,139,41,G);
     for(let j of [-1,1]){tf(82,-7,0,1,j);plate([-60,-8,-80,-41,-38,-27,28,-31,113,-49,95,-17,24,-4],z);ln(30,-25,100,-40,c,6);end()}
     disc(78,-5,39,J);disc(78,-5,30,z);star(77,-6,28,c);pipe(166,-25,17,38,c);disc(192,-6,10,L);break;
    default:
     bar(3,-14,80,22,z);stripe(20,-10,9,7,14);plate([76,-26,196,-26,164,16,76,16],L);ln(89,11,159,11,M,6);pipe(72,-33,14,54,G)
   }
   end()
 },2);
 gunSprites.set(id,sprite);return sprite
}
function drawGunArt(id,x,y,width){
 g.drawImage(gunPlate(id),x-width*.56,y-width*.375,width*1.12,width*.75)
}
function drawGun(x,y,a=0,flip=1,scale=1){
 const u=heldGun(),dry=!u.ammo&&!p.pack.some(b=>b.ammo>0);
 tf(x,y,a,scale,flip*scale);
 if(dry&&p.strike>0){
   const f=clamp(1-p.strike/.19);g.globalAlpha=1-f*.82;arc(-18,0,132,-1.34,-1.33+2.67*ease(f),paper,11);arc(-18,0,120,-1.34,-1.33+2.67*ease(f),yellow,3);g.rotate(2.4*ease(f)-1.2)
 }
 drawGunArt(dry?-1:u.id,10,1.5,58);end()
}
function gunHUD(){
 if(!p?.pack?.length)return;
 const item=heldGun(),id=item.id,gun=guns[id],empty=!item.ammo&&!p.pack.some(v=>v.ammo>0),low=item.ammo<=gun.max*.15;
 let X=640+(p.x-cam.x)*cam.z,Y=370+(p.y*SY-cam.y-26)*cam.z;
 tf(1129+p.swapped*21,665,-.045);
 if(X>930&&Y>583)g.globalAlpha=.45;
 if(p.peek>0&&p.pack.length>1){
   // A brief strip of loaded alternatives only while scrolling.
   let options=[];
   for(let j=1;j<p.pack.length&&options.length<3;j++){
      const next=p.pack[(p.slot+j)%p.pack.length];if(next.ammo>0)options.push(next)
   }
   const mix=clamp(p.peek*5);
   for(let j=0;j<options.length;j++){
     let alt=options[j];tf(81-j*89,-60+(1-mix)*18,-.025);
     g.globalAlpha*=mix*(1-.14*j);
     poly([-38,-17,45,-20,36,21,-44,20],black,paper,1.5);
     drawGunArt(alt.id,-9,0,52);
     block(alt.ammo+'',36,0,17,yellow,'right');end()
   }
 }
 poly([-149,-20,-53,-36,141,-31,128,11,143,33,-109,34,-102,17,-150,21],black,paper,2.8);
 const col=empty?red:gun.color;
 poly([-141,-16,-54,-29,-45,14,-136,18],col);
 if(p.pack.length>1){
   slash(-73,24,62,21,yellow,.035,4);
   block(input==='touch'?'TAP':input==='pad'?'RB':'R',-89,24,16,black);
   block((p.slot+1)+'/'+p.pack.length,-62,24,16,black)
 }
 tf(-96,-6,-.13-p.swapped*.28);drawGunArt(empty?-1:id,0,0,94);end();
 const name=empty?'BOX CUTTER':gun.name.toUpperCase();
 g.font='700 26px SeaDisplay,sans-serif';
 const stretch=min(1.05,(item.ammo>=100?96:108)/max(1,g.measureText(name).width));
 block(name,-39,-5,26,paper,'left',stretch);
 if(!empty){
   block(item.ammo+'',121,-6,43,low?red:yellow,'right',1.07);
   poly([-32,15,116,15,113,23,-35,23],'#4b445f');
   let w=147*clamp(item.ammo/gun.max);
   if(w>.2)poly([-32,15,-32+w,15,-35+w,23,-35,23],low?red:col);
 }else block('SLASH',116,9,23,yellow,'right',1.05);
 end()
}

function paintRound(s){
 if(s.id==null)return false;
 let x=s.x,y=s.y*SY-26,id=s.id,c=s.col,z=guns[id].trim,r=s.r;
 if(s.link){
   let X=s.link.x,Y=s.link.y*SY-26,pts=[X,Y];
   for(let j=1;j<10;j++)pts.push(lerp(X,x,j/10)+sin(j*3+t*35)*7,lerp(Y,y,j/10)+sin(j*17+t*46)*6);
   pts.push(x,y);
   poly(pts,null,c+'80',11,false);poly(pts,null,paper,2.5,false);
   for(let [a,b] of [[x,y],[X,Y]]){spark(a,b,17,c,t*10,6,.48,ink,2);dot(a,b,6,paper)}
   return true
 }
 if(id===12||s.stuck){
   const armed=id===12&&s.age>=.58;
   tf(x,s.stuck?y:y+17,0,1,SY);
   const v=s.stuck?clamp(1-s.life/.47):clamp(s.age/.58);
   if(armed)dot(0,0,104,c+'21',c+'86',2);
   dot(2,2,25,ink);dot(0,0,22,'#231e33',c,2);
   arc(0,0,18,0,TAU*v,paper,3);
   for(let i=0;i<4;i++){g.rotate(PI/2);rect(-3,21,6,7,c,1,black,1)}
   end();dot(x,s.stuck?y:y+16,6+sin(t*20)*2,armed||s.stuck?yellow:c,black,2);
   return true
 }
 tf(x,y,elliptic(s.a));
 if(id===9){
   g.scale(1,SY+.12);
   for(let i=0;i<3;i++){
     arc(-r-i*13,0,r*1.32,-1,1,i?z:c,i?3:7);
     arc(-r-i*13,0,r*1.32,-1,1,paper,1.6)
   }
   end();return true
 }
 if(id===18){
   let a=clamp(s.life/.29);
   g.globalAlpha=a;dot(0,0,r*1.32,sun(0,0,r*1.32,paper,c+'d6',z+'00'));
   spark(0,0,r*.91,c+'8f',s.age*12,8,.67);dot(0,0,r*.38,cream);
   end();return true
 }
 let len=id===7?168:id===13?96:id===6?67:id===10?40:31;
 let w=id===7?14:id===10?4:id===6?17:8;
 if(id===13){
   let line=[-len,0,-len*.55,-6,-len*.675,7,-len*.35,-4,-len*.43,6,0,0];
   poly(line,null,c,7,false);poly(line,null,paper,3,false)
 }else{
   poly([-len,0,1,-w*.55,6,0,1,w*.55],c+'b8');
   ln(-len*.58,0,1,0,paper,w*.3)
 }
 if(s.child)spark(0,0,10,c,t*8,5,.42,paper,1.4);
 else switch(id){
   case 1:
    poly([-19,-14,23,0,-16,11,-8,0],paper,black,2);
    poly([-8,0,20,0,-4,6,-12,13],c,black,1.4);break;
   case 2:case 10:
    poly([-17,-3,6,-4,11,0,5,4,-17,3],c,ink,1.2);ln(-14,0,6,0,paper,2.2);break;
   case 4:case 17:
    dot(0,0,r,c,black,2);dot(0,0,r*.68,paper);spark(0,0,r*.6,z,t*9,5,.46,ink,1);break;
   case 5:
    rect(-18,-3,24,6,paper,.5,black,1);ln(-19,-4,-19,4,c,5);break;
   case 6:case 16:
    poly([-14,-8,7,-8,21,0,7,8,-14,8,-20,15,-20,-14],c,ink,2);
    poly([6,-8,20,0,6,8],z,black,1);ln(-12,-3,1,-3,paper,3);break;
   case 8:
    g.rotate(t*13);arc(0,0,19,-2,2,black,12);arc(0,0,19,-2,2,c,9);
    arc(0,0,20,-2,2,paper,3);break;
   case 11:case 15:
    dot(0,0,8,s.side<0?c:z,ink,1.6);dot(0,0,5,cream);break;
   case 20:
    dot(0,0,13,c,black,2);oval(0,0,21,5,null,black,6,s.age*6);oval(0,0,21,5,null,z,3,s.age*6);break;
   case 21:
    g.rotate(t*14);rect(-8,-6,17,12,shells[Math.round(s.a*6/PI+120)%6],1,black,1.2);ln(-5,3,4,-3,paper,2);break;
   case 22:
    poly([-19,-25,12,-6,16,0,12,6,-19,25,-4,0],paper,black,2);
    ln(-14,-18,10,0,c,3);ln(-14,18,10,0,c,3);break;
   case 23:
    dot(0,0,39,sun(0,0,39,cream,c+'55',c+'00'));
    spark(0,0,28,z,s.age*8,6,.55,ink,2);spark(0,0,19,c,s.age*8,6,.45,paper,2);break;
   default:
    oval(1,0,8,5,c,ink,1.5);oval(3,0,5,2.6,paper)
 }
 end();return true
}
