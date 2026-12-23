function elliptic(a){return Math.atan2(sin(a)*SY,cos(a))}
function heading(a,n){return (Math.round(a*n/TAU)%n+n)%n}
function shield(x,y,w,h,c){
 tf(x,y,0,w/50,h/50);
 dot(0,0,50,sun(0,0,52,c+'04',c+'09',c+'58'),c,1.55);
 for(let i=0;i<3;i++){let a=t*1.3+i*TAU/3;arc(0,0,47,a,a+.53,cream,1.7)}
 end()
}
function playerPaint(){
 let x=p.x,y=p.y*SY,up=sin(p.dir)<-.36,ang=elliptic(p.dir),side=cos(p.dir)<0?-1:1;
 const stride=p.walk>.18,idx=heading(p.face,8),backing=p.vx*cos(p.face)+p.vy*sin(p.face)<0,pose=stride?1+(backing?7-floor(p.steps)%8:floor(p.steps)%8):0;
 let n='hero'+idx+'x'+pose;if(!img[n])n='hero'+idx+'x0';
 let bob=stride?0:sin(t*5)*1.5,spin=p.dash>0?1-p.dash/.265:0;
 shadow(x,y,51,16,.6);oval(x,y+1,24,7,'#160c2475');oval(x,y,29,10,null,'#fff7c38a',1.3);
 if(p.guard)shield(x,y-33,52,54,blue);
 // Ink can only be lifted through the front aperture.
 if(lt&&!spin){
   tf(x,y-26,0,1,SY);g.rotate(p.dir);let field=got('angle')?1.55:1.05,c=p.stock===6?yellow:blue;
   g.beginPath();g.moveTo(0,0);g.arc(0,0,163,-field,field);g.closePath();
   fill(sun(0,0,163,c+'00',c+'14',c+'65'),c+'99',1.3);arc(0,0,163,-field,field,c,p.catchFlash>0?6:2.5);
   for(let j=0;j<6;j++){let r=163-(t*236+j*20)%108;g.globalAlpha=.4;arc(0,0,r,-field+.05,field-.05,c,.85)}
   end()
 }
 if(spin&&rollFlash>.1)oval(x,y-33,49,47,null,blue,3);
 tf(x,y-26-24*sin(spin*PI),reducedMotion?0:spin*TAU*side);
 if(p.inv>0&&roomTime>1.36&&sin(t*40)<-.22&&!spin)g.globalAlpha=.51;
 // Scarf following the actual path of the runner.
 let sx=0,sy=-11;let sxv=p.walk>.25?-p.vx/338:-side*.68,syv=p.walk>.25?-p.vy/338:0;
 for(let i=0;i<12;i++){
   let u=(i+1)/12,dx=sxv*74*u+u*7*sin(8*t+i*.45),dy=syv*58*u-11-8*sin(u*4-t*7)*u+6*sin(t*6+i*.83)*u;
   ln(sx,sy,dx,dy,'#951934',15-5*u);ln(sx,sy-2,dx,dy-2,'#ff3721',11-4*u);if(i===10)dot(dx,dy-3,3,yellow);sx=dx;sy=dy
 }
 const arm=()=>{
   tf(2*side,0,ang);let hop=p.kick**2*(p.flare?.power||1)*8,adj=(up?20:5)*side;
   {
     tf(19-hop,adj,-side*hop*.013,1,side);
     drawGun(0,-4,0,1,1);
     dot(-1,-1,5,'#32264b',ink,1.2);
     muzzlePaint();
     end()
   }end()
 };
 if(up&&!spin)arm();
 if(runner==='rabbit')sprite(n,0,26+bob,123+abs(bob),.5,.815);else merchantSprite(runner,0,26+bob,87,side,p.walk);
 if(!up&&!spin)arm();
 dot(0,0,4,'#fffcde','#231737',1.4);end();
 for(let i=0;i<p.stock;i++){
    let u=i*TAU/6+t*2.54,xx=x+cos(u)*47,yy=y-29+sin(u)*25,c=shells[i];
    dot(xx,yy,15,sun(xx,yy,15,c+'ba',c+'00'));dot(xx,yy,6,c,cream,1.3);dot(xx-1,yy-1,2,'white')
 }
}
function foePaint(e,dim=false){
 const x=e.x,y=e.y*SY,k=e.k,dir=cos(e.facing)>0?1:-1,car=k==='k',large=e===boss;
 let s=ease(e.age/.29),h=e.height*(e.escort?.79:1),air=k==='b',drum=k==='r';
 let wob=t*(car?6:k==='c'?5:7)+e.seed,hop=abs(sin(wob)),elev=car?1.5*hop:drum?8*hop:k==='j'?hop*18:air?13+7*hop:0;
 let wide=h*img[e.image].width/img[e.image].height;
 let Y=y-elev-h*(car?.39:k==='b'?.44:k==='q'?.43:.36),flick=e.wind>0?.084*sin(wob*4):0,tilt=car?.038:drum?.1:k==='b'?.13:k==='q'?.08:.19;
 shadow(x,y+1,wide*.73,h*.155,.49);
 if(k==='c')dot(x,Y,60,sun(x,Y,60,'#ff6d4b73','#ff340000'));
 
 const force=e.printWeight||1,f=clamp(e.hit/.095),deflect=reducedMotion?0:force*f*f;
 let squash=(e.wind>0?.11:0)+deflect*.068;
 const push=(e.printDir||0),shift=deflect*5;
 tf(x+shift*cos(push),Y-(1-s)*59+shift*sin(push)*SY,flick+tilt*sin(wob)+deflect*.09*dir,(.35+s*.65)*(1+squash),(.35+s*.65)*(1-squash));
 g.globalAlpha=dim?.56*s:s;
 if(f>.24&&!reducedMotion){
   platePrint(e.image,cyan,-6*f,1,h,dir);
   platePrint(e.image,pink,6*f,-1,h,dir)
 }
 sprite(e.image,0,0,h,.5,.5,dir);
 if(f>.06){
   g.globalAlpha*=f*f*(reducedMotion?.36:.72);
   platePrint(e.image,force<.75?e.printInk:cream,0,0,h,dir)
 }
 end()
 if(k==='j'&&e.guard||k==='q'&&mobs.some(e=>e.escort))shield(x,Y,wide*.60,h*.59,blue);
 if(car&&e.phase)shield(x,Y,wide*.61,h*.57,e.phase===1?blue:orange);
 if(e.ice>0&&e!==boss){
  for(let i=0;i<3;i++){let v=t*6+i*TAU/3;spark(x+cos(v)*wide*.53,Y+sin(v)*h*.38,6,blue,v,4,.45,cream,1)}
 }
 let top=Y-h*.51-14;
 if(e.guard&&e.wind<=0&&e.age>.26){let key=k==='j'?(input==='mouse'?'Q':'L2'):(input==='mouse'?'E':'R2'),c=k==='j'?blue:orange;
   if(input==='touch')key=k==='j'?'LIFT':'INK';
   let w=input==='touch'?46:29;rect(x-w/2,top-10,w,20,'#160c2edd',4,c,1.3);small(key,x,top,14,c,'center',.6)
 }
 if(e.wind>0){tf(x,top);poly([-10,8,0,-10,10,8],yellow,ink,1.6);ln(0,-4,0,2,ink,2.5);dot(0,5,1.5,ink);end()}
 if(!large&&e.hp<e.max&&e.hp>0){let v=y+7;rect(x-19,v,38,4,ink,1);rect(x-18,v+.7,36*clamp(e.hp/e.max),2.6,e.ice>0?blue:'#ff945f')}
}
function warningPaint(){
 for(let s of spawns){
   let f=clamp(1-s.wait);tf(s.x,s.y*SY,0,1,SY);g.globalAlpha=f;
   dot(0,0,38+16*(1-f),null,'#ffd6aa',2);
   arc(0,0,32,-PI/2,TAU*f-PI/2,'#ffd076',4);
   for(let i=0;i<4;i++){g.rotate(PI/2);ln(0,28,0,44,cream,2)}
   end()
 }
 for(let w of warnings){
  tf(w.x,w.y*SY,0,1,SY);let c=w.mine?yellow:'#ff7754';dot(0,0,w.r,w.mine?'#ffe9ae33':'#d72d3878',c,2.5);
  arc(0,0,w.r-6,-PI/2,-PI/2+TAU*(1-w.left/w.full),cream,3.5);
  ln(-10,0,10,0,c,2);ln(0,-10,0,10,c,2);end();
  if(!w.mine&&w.left<.37){let y=w.y*SY-w.left*810;oval(w.x,y,5,17,navy,cream,1);ln(w.x,y-70,w.x,y-17,'#ffbd87bd',3)}
 }
 for(let e of mobs){
  if(e.escort&&boss&&boss.hp>0){ln(boss.x,boss.y*SY-50,e.x,e.y*SY-38,'#30dfff72',6);ln(boss.x,boss.y*SY-50,e.x,e.y*SY-38,'#fffdda',1.3)}
  if(e===boss||e.wind<=0||e.k==='j'||e.streetTell)continue;
  let x=e.x,y=e.y*SY-16,a=e.a,v=e.k==='q'?403:e.k==='k'?456:e.k==='c'?206:301,X=x+v*cos(a),Y=y+v*sin(a)*SY;
  ln(x,y,X,Y,'#ff755244',e===boss?71:20);g.setLineDash([14,9]);g.lineDashOffset=-t*114;ln(x,y,X,Y,'#c04030bd',4);ln(x,y,X,Y,'#fff1bc',1.7);g.setLineDash([]);
 }
}
function missiles(){
 for(let s of shots){
  if(paintRound(s))continue;
  let x=s.x,y=s.y*SY-26,c=s.kind==='ice'?blue:s.kind==='blast'?orange:yellow;
  if(s.kind==='comet'){
    c=s.col;
    for(let j=1;j<s.trail.length;j+=2){
      let a=s.trail[j-1],b=s.trail[j+1]||s.trail[j];g.globalAlpha=1-j*.056;
      ln(a.x,a.y*SY-26,b.x,b.y*SY-26,c,12-j*.61)
    }
    g.globalAlpha=1;dot(x,y,21,sun(x,y,21,c,c+'00'));spark(x,y,14,cream,t*12,5,.43,c,2)
  }
  tf(x,y,elliptic(s.a));ln(-35,0,0,0,grad(-35,0,3,0,c+'00',c),7);ln(-17,0,1,0,paper,2.9);oval(0,0,7,4.3,c,'#00232db0',1);oval(1,0,4,2.5,'white');end()
 }
 for(let b of bullets){
  let x=b.x,y=b.y*SY-26,r=b.r*.96,col=b.tint?'#fb087b':'#ff1f21';
  oval(x+3,y+26,r,r*.52,'#07284755');ln(x-b.vx*.07,y-b.vy*.07*SY,x,y,col+'a8',r*1.55);
  dot(x,y,r+3.1,black);dot(x,y,r+1.1,'#581b32','#fffbdc',1.6);
  dot(x,y,r-1,col);dot(x,y,r*.57,'#ffb65e');dot(x-1,y-1,r*.39,'#fffee3')
 }
}
function aftermath(){
 for(let q of parts){
   let f=q.age/q.life,k=1-f,x=q.x,y=q.y*SY-q.z;
   g.globalAlpha=clamp(2.6*k);
   if(q.type==='bloom')chrysanthemum(x,y,f,q.r,q.col,q.n,q.ang);
   else if(q.type==='pull'){let u=lerp(x,p.x,f),v=lerp(y,p.y*SY-26,f);ln(x,y,u,v,q.col,4*k);spark(u,v,10,q.col,f,4)}
   else if(q.type==='ring'){let r=q.r*ease(f);oval(x,y,r,r*SY,null,q.col,q.w*k+.38)}
   else if(q.type==='text'){
    let s=q.text,m=s[0]==='+'?15:16;g.shadowColor='#00192b';g.shadowBlur=4;g.shadowOffsetY=1;small(s,x,y-35*f,m,q.col,'center',1.3);g.shadowBlur=0;g.shadowOffsetY=0
   }else if(q.type==='zap'){
    let path=[x,y];for(let i=1;i<9;i++)path.push(lerp(x,q.X,i/9)+sin(i*13+t*80)*9,lerp(y,q.Y*SY-q.z,i/9)+cos(i*9+t*52)*8);
    path.push(q.X,q.Y*SY-q.z);poly(path,null,q.col+'9b',8*k,false);poly(path,null,cream,3*k,false)
   }else if(q.type==='chip'){tf(x,y,q.ang+f*6);rect(-q.r,-3,q.r*2,6,'#b76629',.4,cream,1);end()}
   else if(q.type==='spark')spark(x,y,q.r*k*2.4,cream,t*4,4,.2,q.col,1.3);
   else{
    ln(x,y,x-q.vx*.035*k,y-q.vy*.035*k,q.col,k*q.r+.2);
    dot(x,y,q.r*.4*k,'#fff5be')
   }
 }
 g.globalAlpha=1
}
// Firework shells open into stars that coast, slow down and fall.
function chrysanthemum(x,y,f,r,c,n=28,angle=0){
 g.save();g.globalCompositeOperation='lighter';
 let R=r*(1-(1-f)**2.75),fade=clamp((1-f)*1.88);
 if(f<.5){g.globalAlpha=.8-1.58*f;dot(x,y,r*.85,sun(x,y,r*.85,c+'95',c+'00'))}
 for(let j=0;j<n;j++){
   let a=j*TAU/n+angle,d=R*(.78+.20*sin(j*37.64)),dx=cos(a)*d,dy=sin(a)*d;
   let X=x+dx,Y=y+dy+r*f*f*.34;
   g.globalAlpha=fade*.72;
   ln(X,Y,X-dx*(1-f)*.46,Y-dy*(1-f)*.46-6*f,c,(1-f)*2.5+.3);
   g.globalAlpha=fade;
   if(j%3===1)spark(X,Y,5-3*f,cream,a,4,.29,c,.9);
   else dot(X,Y,(1-f)*1.8+.62,'white',c,1);
   if(f>.21&&j%2)dot(x+dx*.61,y+dy*.61+r*f*f*.27,1.4,c)
 }
 g.restore()
}
function world(){
 tf(projectX(cam.x),projectY(cam.y),0,cam.z*(1+lens.z));g.translate(-cam.x,-cam.y);
 ground();courierPaint();districtPaint();runnerTrails();warningPaint();
 let crossing=boss&&boss.hp>0&&p.y<boss.y&&p.y>boss.y-(boss.k==='q'?418:565)&&abs(p.x-boss.x)<339;
 // When their silhouettes overlap, key the runner in front with a tight outline.
 let queue=[...mobs,...props,p].sort((a,b)=>a.y-b.y);
 if(crossing)queue.push(queue.splice(queue.indexOf(p),1)[0]);
 for(let b of queue){
  if(b===p){
    if(crossing){
      let y=p.y*SY-36;dot(p.x,y,83,sun(p.x,y,83,'#080418ed','#08041899','#08041800'));
      oval(p.x,p.y*SY,32,12,black,'#00efff',4)
    }
    playerPaint();continue
  }
  if(b===boss){giantPaint(b);continue}
  let occludes=b.y>p.y&&b.y<p.y+(b===boss?230:112)&&abs(b.x-p.x)<(b===boss?120:54);
  if(!b.type){foePaint(b,occludes);continue}
  let x=b.x,y=b.y*SY,sz=({barrel:70,crate:83,rock:103})[b.type];
  shadow(x+3,y+3,sz*.61,sz*.18,.47);
  tf(x,y);if(occludes)g.globalAlpha=.49;
  if(b.hit>.045&&b.type!=='rock')g.filter='brightness(1.7)';
  scenerySprite(b.type,0,0,sz);
  if(b.type==='rock')dot(0,-42,31,sun(0,-42,31,'#ffa729a0','#ff6f2400'));
  end()
 }
 atmosphere();aftermath();pressPaint();missiles();end();focusLines();
 if(!reducedMotion&&flash>0)rect(0,0,W,H,'rgba(255,248,217,'+min(.14,flash)+')');
 if(danger>0)rect(0,0,W,H,sun(640,360,730,'#ec270900','#ec270900','rgba(238,64,14,'+danger+')'))
}

// The simulation owns the camera kick, afterimages and print strikes. Each
// exposure is held for its full interval, even on high refresh rate screens.
// The palette is split only at the point of contact. Incoming shots stay on top.
const prefersLowMotion=typeof matchMedia==='function'&&matchMedia('(prefers-reduced-motion: reduce)').matches;
let reducedMotion=readStat('fx')?readStat('fx')===2:prefersLowMotion;
const lens={};
function resetImpact(){
 Object.assign(lens,{x:0,y:0,u:0,v:0,z:0,anchorX:0,anchorY:0,border:null,
   last:-10,rank:0,graze:-10,ink:-10,round:-10});
 traces.length=0;
}
resetImpact();
function toggleImpact(){
 reducedMotion=!reducedMotion;writeStat('fx',reducedMotion?2:1);
 resetImpact();shake=flash=freeze=0
}
function projectX(x){return 640+lens.x+(x-cam.x)*cam.z*(1+lens.z)-lens.anchorX*lens.z}
function projectY(y){return 370+lens.y+(y-cam.y)*cam.z*(1+lens.z)-lens.anchorY*lens.z}
function kickLens(a,force){
 if(reducedMotion)return;
 const dx=cos(a)*force,dy=sin(a)*force;
 // Immediate displacement, then a critically controlled spring return.
 lens.x=clamp(lens.x+dx,-13,13);lens.y=clamp(lens.y+dy,-11,11);
 lens.u=clamp(lens.u+dx*10,-136,136);lens.v=clamp(lens.v+dy*10,-130,130)
}
function impactStep(dt){
 shake*=Math.exp(-16*dt);danger=max(0,danger-dt);flash=max(0,flash-dt);
 if(lens.border&&t-lens.border.at>.3)lens.border=null;
 if(traces.length)traces=traces.filter(q=>t-q.at<q.life);
 if(reducedMotion)return;
 // Substeps keep the elastic return identical at 30, 60 and 144 Hz.
 lens.u-=dt*(lens.x*1150+lens.u*47);
 lens.v-=dt*(lens.y*1150+lens.v*47);
 lens.x+=lens.u*dt;lens.y+=lens.v*dt;
 lens.z*=Math.exp(-dt*11);
 if(lens.z<.0001)lens.z=0;
 if(shake>.2)kickLens(1.48,min(7,shake*.84));
 shake=0
}
function punch(o,a,color,weight,ticks,zoom,lines=false){
 if(reducedMotion||mode!=='play')return;
 // A scattergun hitting nine times, multiple chain arcs and a simultaneous
 // room clear all get a single accent. The most important event takes it.
 const gap=t-lens.last;
 if(gap<(weight>=4?.12:weight>=3?.21:.39)&&weight<=lens.rank)return;
 if(weight===1&&gap<.52)return;
 lens.last=t;lens.rank=weight;
 const z=o===boss?108:28;
 lens.anchorX=clamp((o.x-cam.x)*cam.z,-290,290);
 lens.anchorY=clamp((o.y*SY-z-cam.y)*cam.z,-173,173);
 lens.z=max(lens.z,zoom);
 kickLens(a,min(8,weight*1.38));
 freeze=max(freeze,ticks/120);
 if(lines)lens.border={x:o.x,y:o.y*SY-z,at:t,c:color,weight}
}
function pressMark(o,a,c,r,type='mark',height=26){
 if(traces.length>=32)traces.shift();
 traces.push({x:o.x,y:o.y*SY-height,at:t,a,c,r,type,life:type==='tear'?.43:type==='rail'?.18:.205})
}
function fireAccent(id,kind,dir,delay,stock=0){
 const c=kind==='ice'?blue:kind==='blast'?orange:guns[id].color;
 const a=elliptic(dir),heavy=delay>.35;
 const power=(heavy?1.46:delay<.1?.7:1)+(stock?.48:0);
 p.flare={a,c,power,at:t};
 if(delay>.09||t-lens.round>.095){
   lens.round=t;
   kickLens(a+PI,(heavy?3.1:delay<.1?.38:.92)+stock*.48)
 }
 if(!reducedMotion&&id===7){
   // A travelling strip, capped by the live round's collision point.
   const shot=shots.find(s=>s.life>0&&s.id===7&&s.age===0);
   if(shot)traces.push({at:t,type:'rail',life:.22,c,x:p.x,y:p.y*SY-26,shot})
 }
}
function muzzlePaint(){
 const f=p.flare;
 if(!f||p.last==='swipe')return;
 const age=t-f.at,k=1-age/.082;
 if(k<=0)return;
 const c=f.c;
 tf(37,-4,0,(.47+.53*k)*f.power*(reducedMotion?.67:1),(.21+.79*k)*f.power);
 g.globalAlpha*=min(1,k*2);
 dot(9,0,33,sun(9,0,33,c+'99',c+'00'));
 poly([-6,-3,11,-8,4,-18,22,-6,46,0,24,5,8,16,12,6,-6,4],c,ink,1.5);
 poly([-6,-2,9,-4,8,-9,19,-3,36,0,16,3,8,8,10,3,-6,2],cream);
 if(f.power>1.25){ln(21,-10,34,-15,c,3);ln(24,9,42,14,cream,2)}
 end()
}
// Flat separations made from each enemy's alpha channel. No per-frame canvas
// reads or filters. Multiplying the mask keeps every irregular edge intact.
const inksBySprite=new Map();
function plateFor(name,c){
 let id=name+c;
 if(!inksBySprite.has(id)){
   const raw=img[name];if(!raw)return;
   const h=174,w=Math.ceil(raw.width/raw.height*h);
   inksBySprite.set(id,stamp(w,h,()=>{
     g.drawImage(raw,0,0,w,h);g.globalCompositeOperation='source-in';g.fillStyle=c;g.fillRect(0,0,w,h)
   }))
 }
 return inksBySprite.get(id)
}
function platePrint(name,c,x,y,h,dir){
 let b=plateFor(name,c);if(!b)return;
 let w=h*b.width/b.height;tf(x,y,0,dir,1);
 g.drawImage(b,-w*.5,-h*.5,w,h);end()
}
function hitPress(e,a,col,strength){
 const giant=e===boss;
 const pos={x:e.x-cos(a)*e.r*.5,y:e.y-sin(a)*e.r*.5};
 const z=giant?57:e.k==='b'?44:31;
 const dead=e.hp<=0;
 if(e.printAt===undefined||t-e.printAt>.052||strength>1||dead){
   e.printAt=t;e.printDir=a;e.printInk=col;e.printWeight=strength;
   if(dead&&!giant){
     pressMark(e,a,col,1,'tear',z);
     const q=traces[traces.length-1];
     q.name=e.image;q.h=e.height*(e.escort?.79:1);q.dir=cos(e.facing)>0?1:-1;
   }
   pressMark(pos,a,col,dead?(giant?162:59):strength>1?48:strength<.75?16:27,strength>1||dead?'burst':'mark',z)
 }
 if(giant&&dead){
   punch(e,a,red,7,19,.105,true);fx('bossHit');rumble(8)
 }else if(dead){
   const last=!spawns.length&&!mobs.some(o=>o!==e&&o.hp>0)&&wave+1>=island.waves?.length;
   if(last&&!boss)punch(e,a,col,5,9,.052,true);
   else punch(e,a,col,3,5,.021)
 }else if(strength>=2)punch(e,a,col,4,7,.037,true);
 else if(strength>1)punch(e,a,col,2,3,.014);
 else if(strength>=1&&!giant)punch(e,a,col,1,2,.008)
}
function tearPrint(q,f){
 if(!img[q.name]||!q.h)return;
 const w=q.h*img[q.name].width/img[q.name].height,h=q.h;
 const sign=cos(q.a)<0?-1:1;
 const progress=clamp(f*1.86);
 tf(q.x,q.y,-.09*sign);
 g.globalAlpha*=clamp((.61-f)*3.5);
 if(!reducedMotion){
   platePrint(q.name,cyan,(-5-progress*11)*sign,1,h,q.dir);
   platePrint(q.name,pink,(6+progress*11)*sign,-2,h,q.dir)
 }
 // The final impression shears along an angled tear in the paper.
 for(let i of [-1,1]){
   tf(i*progress*sign*21,progress*i*12+progress*progress*29,i*progress*.57);
   g.beginPath();g.moveTo(-w,10);g.lineTo(w,-10);g.lineTo(w,i*h);g.lineTo(-w,i*h);g.closePath();g.clip();
   platePrint(q.name,ink,0,0,h,q.dir);
   g.globalAlpha*=1-progress;
   sprite(q.name,0,0,h,.5,.5,q.dir);
   end()
 }
 end()
}
function pressPaint(){
 for(let q of traces){
   const f=clamp((t-q.at)/q.life);
   if(q.type==='tear'){tearPrint(q,f);continue}
   if(q.type==='rail'){
     const b=q.shot;
     g.save();g.globalAlpha*=1-f;
     ln(q.x,q.y,b.x,b.y*SY-26,q.c+'87',11*(1-f));
     ln(q.x,q.y,b.x,b.y*SY-26,cream,2.8*(1-f));end();continue
   }
   let u=ease(f),r=q.r*(reducedMotion?.75:1),k=1-f;
   tf(q.x,q.y,elliptic(q.a));g.globalAlpha*=min(1,k*2);
   if(q.type==='burst'){
     let span=r*(.79+u*.96);
     for(let i=0;i<11;i++){
       let a=i*2.4+q.at;
       tf(0,0,a);
       let from=span*(.06+u*.47),to=span*(.76+.21*sin(19*i)),w=r*.11*k;
       poly([from,-w,to,0,from,w],i%3?q.c:cream,ink,1.4*k);
       if(i%2===0)dot(to+w*2,2,w*.66,q.c,ink,1.3);
       end()
     }
   }
   if(f<.52){
     const hot=r*(q.type==='burst' ? .66 : 1)*(1-.87*f);
     spark(0,0,hot,q.c,.23,6,.42,ink,max(1.4,r*.072));
     spark(0,0,hot*.8,cream,.23,6,.23)
   }
   for(let i=-1;i<=1;i++){
     let d=r*(.27+u),Y=i*r*(.22+u*.53);
     tf(d,Y,i*.62);
     poly([0,-r*.09*k,r*k*(i?.53:.89),0,0,r*.09*k],i?q.c:cream,ink,k*1.4);end()
   }
   end()
 }
}
function runnerTrails(){
 if(reducedMotion)return;
 for(let q of wake){
   if(!q.roll||q.age>.19)continue;
   const f=q.age/.19,k=1-f;
   tf(q.x,q.y*SY-24,elliptic(q.dir));
   g.globalAlpha=.72*k;
   poly([16,-16,-26,-14,-62*k,-3,-42,0,-69*k,14,9,13],ink);
   poly([20,-12,-8,-11,-72*k,0,-10,9,17,14],rollFlash?cyan:red);
   ln(-50*k,-13,5,-11,cream,2.6*k);
   ln(-26*k,9,15,13,yellow,2*k);end()
 }
}
function focusLines(){
 const q=lens.border;if(!q||reducedMotion)return;
 const f=clamp((t-q.at)/.30);
 if(f>=1)return;
 const x=clamp(projectX(q.x),110,W-110),y=clamp(projectY(q.y),65,H-65);
 g.save();g.globalAlpha=.84*(1-f)**2;
 for(let j=0;j<34;j++){
   const a=j*2.4+q.at,v=cos(a),w=sin(a);
   const d=min((v<0?-x:W-x)/v,(w<0?-y:H-y)/w);
   const len=min(d*.34,(.36+.32*(1+cos(j*7.4)))*q.weight*27)*(1-.62*f);
   const r=1+(j%4)*1.3;
   tf(x+d*v,y+d*w,a);
   poly([15,-r,-len,0,15,r],j%3===0?q.c:j%3===2?black:cream);end()
 }
 end()
}
