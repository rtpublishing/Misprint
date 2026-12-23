// Hound and Editor. The armatures and moving cut lines share the attack clock.
// Telegraph positions are locked at the cue, never at the instant of impact.
const {giantInit,giantStep,giantGround,giantPaint,giantFall}=(()=>{
 const steel='#6e658d',hot='#ff3454',brass='#ffb800',pearl='#ffeac3';
 const pitch='#130e25',shadowInk='#251847',rouge='#c01942',tide='#26eaff';
 const houndCycle=[['charge','bark','pin','howl'],['pin','charge','howl','bark'],['howl','charge','pin','bark','charge']];
 const editorCycle=[['crown','proof','barrage','slice'],['slice','proof','barrage','crown'],['barrage','slice','crown','proof','slice']];
 const color=e=>e.phase===1?tide:e.phase===2?brass:e.k==='q'?'#ff4384':'#ff4238';
 function giantInit(e){
   const dog=e.k==='q';
   e.hp=e.max=dog?3750:6200;e.r=dog?108:129;e.height=dog?275:350;
   e.image=dog?'hound':'press';e.wind=e.rush=e.act=e.phase=e.stage=e.guard=0;
   e.giant={name:'idle',u:0,length:.54,beat:0,flip:1,turn:1,kick:0,stomp:0,
     after:[],targets:[],cuts:[]};
   // Keep a free shot down the entry aisle even when doors are off center.
   e.x=0;e.y=-310;keep(e,e.r);e.facing=angle(e,p)
 }
 function next(e,name,length){
   const b=e.giant;
   b.name=name;b.u=0;b.beat=0;b.length=length;e.wind=e.rush=0;
   b.targets=[];b.cuts=[]
 }
 function start(e){
   const h=e.k==='q',s=e.stage,b=e.giant,deck=(h?houndCycle:editorCycle)[s];
   const name=deck[e.act++%deck.length];
   b.turn*=-1;
   next(e,name,({charge:1.25,pin:2.14,bark:1.95,howl:2.25,slice:1.86,crown:2.8,barrage:3.26,proof:2.43})[name]);
   e.a=angle(e,p);b.angle=e.a;fx('telegraph');
   if(name==='charge'){
     // Truncate the rush before the edge. Render exactly the same corridor.
     let d=max(425,min(dist(e,p)+145,1270)),a=e.a;
     if(dist(e,p)<162)d=444;
     for(let i=10;i<=d;i+=10)if(!walkable(e.x+i*cos(a),e.y+i*sin(a),e.r+4)){d=max(0,i-10);break}
     if(d<188){next(e,'bark',1.95);return}
     b.from={x:e.x,y:e.y};b.len=d;b.wind=.98-s*.075;
     b.run=d/(1010+s*75);b.length=b.wind+b.run+.39;e.wait=e.wind=b.wind;
   }
   if(name==='pin'){
     // The two blades come down in sequence. Clear both marks with one sidestep.
     let a=e.a+PI/2;
     for(let sign of [-1,1]){
       const offset=sign===b.turn?0:230*b.turn;
       let w={x:p.x+cos(a)*offset,y:p.y+sin(a)*offset,sign,due:sign===b.turn?1.05:1.39,r:128+s*9};
       keep(w,64);b.targets.push(w)
     }
   }
   if(name==='slice'){
     let a=(e.act+s+(b.turn<0?1:0))%4*PI/4,extra=s&&!(plates&s);
     // A missing plate adds a perpendicular guillotine only for its own color.
     b.cuts.push({x:p.x,y:p.y,a,due:1.13,width:76});
     if(extra)b.cuts.push({x:p.x,y:p.y,a:a+PI/2,due:1.40,width:67});
   }
 }
 function bang(e,amt=1){
   e.giant.kick=1;e.giant.stomp=1;
   fx(e.giant.name==='slice'?'cut':e.giant.name==='pin'?'saw':'stamp');kickLens(elliptic(angle(e,p)),5*amt);rumble(4*amt)
 }
 function fire(e,origin,a,speed,r=12,tint=0){
   // Never materialize a projectile inside a player who just dodged in close.
   if(dist(p,origin)<70)return;
   pellet(e,a,speed,r,tint,origin.x,origin.y)
 }
 function flurry(e,origin,a,speed,count,delta,r=12,tint=0){
   for(let i=0;i<count;i++)fire(e,origin,a+(i-(count-1)/2)*delta,speed,r,tint);
   e.giant.kick=1;fx('enemy')
 }
 function corona(e,j,n,speed,offset,notch=0){
   for(let i=0;i<n;i++){
     const a=offset+TAU*i/n;
     if(notch&&abs(turn(a,e.giant.angle))<notch)continue;
     fire(e,e,a,speed*(1+.07*cos(i*TAU*4/n)),j%2?11:13,(j+(i>>1))%2)
   }
   e.giant.kick=1;ring(e,color(e),e.r+36,.38,12,4);fx('enemy')
 }
 function orbit(e,dt){
   const b=e.giant,v=dist(e,p),h=e.k==='q',speed=h?187:130,
     a=angle(e,p)+b.turn*(v>700?.13:v>440?.87:1.97);
   let x=cos(a)*speed,y=sin(a)*speed;
   if(abs(e.x)>790&&x*e.x>0)x=-x;
   if(abs(e.y)>555&&y*e.y>0)y=-y;
   move(e,x*dt,y*dt)
 }
 function giantStep(e,dt){
   if(!e.giant)giantInit(e);
   const b=e.giant, h=e.k==='q', stage=e.hp/e.max<.32?2:e.hp/e.max<.66?1:0;
   b.u+=dt;b.kick=max(0,b.kick-dt*5.7);b.stomp=max(0,b.stomp-dt*3.4);
   for(let o of b.after)o.age+=dt;
   b.after=b.after.filter(a=>a.age<.33);
   if(stage!==e.stage){
     // A stagger cancels queued blade strikes and gives a visible changeover.
     e.stage=stage;e.phase=stage;e.act=0;
     next(e,'retool',.94);punch(e,-PI*.5,color(e),5,10,.048,true);fx('boss');rumble(6);
     ring(e,color(e),440,.84,16,9);burst(e,color(e),18,290,96);
     for(let b of bullets)if(dist(b,p)<180)b.dead=true;
     bullets=bullets.filter(b=>!b.dead);
     return
   }
   if(b.u>=b.length){
     if(b.name==='idle'||b.name==='retool')start(e);
     else{next(e,'idle',.64-stage*.115);e.phase=0}
     return
   }
   const u=b.u,s=e.stage,j=b.beat;
   if(abs(cos(e.facing))>.20)b.flip=cos(e.facing)>0?1:-1;
   if(b.name==='idle'){orbit(e,dt);return}
   // A brief neutral interval between attacks rewards closing the distance.
   if(b.name==='retool'){
     // An unprinted color makes the new armor discharge a broken ring.
     if(!j&&u>=.70&&!(plates&s)){
       b.angle=angle(e,p);
       corona(e,1,h?14:18,203,b.angle+.24,.52);b.beat++
     }
     return
   }
   e.phase=s;
   if(b.name==='charge'){
     e.wind=max(0,b.wind-u);
     if(e.wind>0)return;
     const elapsed=u-b.wind;
     if(elapsed<b.run){
       e.rush=b.run-elapsed;
       e.x=b.from.x+cos(e.a)*b.len*elapsed/b.run;e.y=b.from.y+sin(e.a)*b.len*elapsed/b.run;
       if(elapsed>j*.075){
         b.beat++;b.after.push({x:e.x,y:e.y,age:0,flip:b.flip});
         if(!j)fx('roll');
         if(j%2===1&&(s>0&&!(plates&s)))for(let k of [-1,1])fire(e,e,e.a+k*PI/2,195,11,j%2)
       }
     }else if(e.rush>0){
       e.rush=0;e.x=b.from.x+cos(e.a)*b.len;e.y=b.from.y+sin(e.a)*b.len;
       bang(e);burst(e,brass,16,256,15);ring(e,pearl,263,.43,7,11);
       // Leave the side the player dodged toward open on impact.
       b.angle=angle(e,p);corona(e,0,15+s*2,209,e.a,.58)
     }
     return
   }
   if(b.name==='pin'){
     for(let target of b.targets)if(!target.hit&&u>=target.due){
       target.hit=true;
       bang(e);ring(target,brass,target.r*1.26,.35,7,12);burst(target,pearl,14,205,10);splat(target.x,target.y,'#1d1436',1.8);
       if(dist(target,p)<target.r+8)hitHero(target);
       for(let i=0;i<10+s*2;i++){
         const a=i*TAU/(10+s*2)+u;
         if(abs(turn(a,angle(target,p)))>.48)fire(e,target,a,194+10*s,11,i%2)
       }
     }
     return
   }
   if(b.name==='bark'){
     if(j<3&&u>=.45+j*.44){
       const a=b.angle+b.turn*(j-1)*.11;
       if(!j)fx('howl');
       flurry(e,e,a,336+25*j,7+s*2,.145,13,j%2);
       if(j===2&&s>0)corona(e,j,14,225,a,.72);
       b.beat++
     }
     if(u>1.3)orbit(e,dt);
     return
   }
   if(b.name==='howl'){
     if(j<5&&u>.45+j*.285){
       const offset=b.angle+b.turn*(j*.139);
       for(let i=0;i<5;i++)for(let arm of [-1,1])fire(e,e,offset+TAU*i/5+arm*.067,221+s*17,11,(j+i)%2);
       b.kick=1;fx('enemy');
       if(!j)fx('howl');b.beat++
     }
     if(u>1.1)orbit(e,dt);return
   }
   if(b.name==='slice'){
     for(let c of b.cuts)if(!c.hit&&u>=c.due){
       c.hit=true;bang(e,1.46);
       const d=abs((p.y-c.y)*cos(c.a)-(p.x-c.x)*sin(c.a));
       if(d<c.width+8)hitHero(c);
       for(let i=-5;i<=5;i++)burst({x:c.x+cos(c.a)*190*i,y:c.y+sin(c.a)*190*i},pearl,4,250,11,'chip')
     }
     if(!j&&u>=1.44){
       b.beat++;corona(e,j,20,232,e.a,.51)
     }
     return
   }
   if(b.name==='crown'){
     if(j<5&&u>.43+j*.387){
       const count=19+3*s,base=b.angle+b.turn*.084*j;
       for(let i=0;i<count;i++){
         let a=base+TAU*i/count;
         if(abs(turn(a,b.angle+b.turn*.23*j))<.19)continue;
         fire(e,e,a,213+18*s+67*cos(TAU*5*i/count),j%2?11:13,i%2)
       }
       b.beat++;b.kick=1;fx('enemy');ring(e,brass,200,.36,27,4)
     }
     if(u>1.1)orbit(e,dt);return
   }
   if(b.name==='barrage'){
     if(j<14+s*2&&u>=.42+j*.126){
       for(let sign of [-1,1]){
         const pos={x:e.x+sign*217,y:e.y-72};
         const a=b.angle+sign*(.94-j*.089)+b.turn*.26*sin(j*.44);
         fire(e,pos,a,311+s*22,11,sign>0?1:0)
       }
       if(j%4===0){fx('enemy');flurry(e,e,j*.14+b.angle,203,6,TAU/6,12,j%2)}
       b.side=j%2?1:-1;b.kick=1;b.beat++
     }
     orbit(e,dt);return
   }
   if(b.name==='proof'){
     if(!j){
       b.beat++;
       for(let i=-3;i<=3;i++){
         const w={x:p.x+cos(b.angle+PI/2)*i*218,y:p.y+sin(b.angle+PI/2)*i*218};
         if(!walkable(w.x,w.y,28))continue;
         let delay=1.25+.12*i*b.turn;
         warnings.push({...w,r:90,left:delay,full:delay})
       }
     }
     if(u>1.38&&j===1){
       flurry(e,e,b.angle,278,11,.153,12,1);b.beat++;fx('edit')
     }
     if(u>1.62)orbit(e,dt)
   }
 }
 function giantFall(e){
   if(!e.giant||e.giant.fallen!==undefined)return;
   e.giant.fallen=t;e.wind=e.rush=0;
   p.inv=max(p.inv,1.95);
   for(let j=0;j<4;j++){
     const k={x:e.x+cos(j*1.83)*101,y:e.y+sin(j*1.83)*73};
     ring(k,shells[j],300+j*55,.6+j*.27,j*34,13-j);
     burst(k,shells[j],13,330,j*40)
   }
   splat(e.x,e.y,'#251335',4.5)
 }
 // Hardware is cached at twice the drawing size. Only joints, trim, piston reach,
 // recoil and blade/breech angle animate, leaving the heavy metal rigid.
 let dogSkin=null,cutter=null,firingHead=null;
 function forged(){
   if(cutter)return;
   const dog=img.hound;
   dogSkin=stamp(dog.width,dog.height,()=>{
     g.drawImage(dog,0,0);
     // Index the pink armor into midnight blue, with a fuchsia specular rim.
     const px=g.getImageData(0,0,dog.width,dog.height),v=px.data;
     for(let i=0;i<v.length;i+=4){
       const r=v[i],a=v[i+1],b=v[i+2];
       if(r>57&&b>a*1.21&&r>a*1.36&&r>b*.88&&b>35){
         const l=clamp((r*.28+b*.3+a*.42)/180),f=clamp((l-.61)*2.55);
         v[i]=14+46*l+f*180;v[i+1]=9+26*l+f*93;v[i+2]=30+109*l+f*110
       }
     }
     g.putImageData(px,0,0)
   });
   cutter=stamp(178,178,()=>{
     tf(89,89);
     const teeth=[];
     for(let i=0;i<17;i++){
       const a=i*TAU/17;
       for(let [d,r] of [[0,66],[.18,83],[.24,68]])teeth.push(cos(a+d)*r,sin(a+d)*r)
     }
     poly(teeth,grad(0,-80,32,83,'#fff6ea','#9797ba','#d4f1ff','#534a72',pearl),pitch,4);
     for(let i=0;i<17;i++){
       tf(0,0,i*TAU/17);poly([64,0,81,14,58,9],i%3===1?pearl:'#5c4d84');end()
     }
     dot(0,0,62,'#ff7e00',pitch,5);
     dot(0,0,55,'#ffdb09',pitch,2);
     for(let i=0;i<10;i++){
       tf(0,0,TAU*i/10);poly([37,-9,56,-9,53,2,33,10],pitch);end()
     }
     dot(0,0,35,'#351055',pitch,4);dot(0,0,27,rouge,hot,3);
     for(let i=0;i<6;i++)dot(22*cos(i*PI/3),22*sin(i*PI/3),2.6,pearl);
     dot(0,0,15,grad(0,-12,0,12,pearl,'#727090','#edefed'),pitch,3);
     spark(0,0,10,pitch,0,6,.67);end()
   },2);
   firingHead=stamp(132,132,()=>{
     tf(66,66);
     dot(0,0,61,grad(0,-60,0,60,'#feffc2','#f69700','#9d3625','#ffc411'),pitch,6);
     dot(0,0,52,pitch,'#ffd941',3);dot(0,0,46,'#4b3a65','#9089ab',2);
     for(let i=0;i<6;i++){
       let a=i*TAU/6,x=cos(a)*33,y=sin(a)*33;
       dot(x,y,14,'#211637',pitch,2);dot(x,y,11,'#631741','#aaaaca',2);
       dot(x,y,8,'#ff3131');dot(x,y,5.5,'#ffe750');dot(x-1.2,y-1.4,3,'#fff');
       dot(cos(a+PI/6)*49,sin(a+PI/6)*49,2,pearl)
     }
     dot(0,0,16,rouge,pitch,3);spark(0,0,13,yellow,.5,5,.48);end()
   },2)
 }
 function joint(x,y,r,c){
   dot(x,y,r,c,pitch,5);dot(x,y,r*.7,shadowInk,pearl,1.9);
   dot(x,y,r*.49,grad(x,y-r*.4,x,y+r*.4,pearl,steel,'#a391c6'),pitch,2);
   ln(x-r*.24,y+r*.15,x+r*.24,y-r*.15,pitch,4)
 }
 function link(a,b,col,thin=false){
   const w=thin?10:17,d=dist(a,b);
   tf(a.x,a.y,angle(a,b));
   ln(0,0,d,0,pitch,w*2+8);
   ln(0,0,d,0,grad(0,-w,0,w,'#ffffdb',steel,'#b6bbc0','#332746'),w*2);
   ln(0,2,d,2,pitch,3);
   const l=min(d*.68,thin?61:111);
   rect(3,-w-2,l,2*w+4,col,4,pitch,4);
   ln(8,-w+2,l,-w+2,pearl,2);
   for(let i=11;i<l-5;i+=14)ln(i,2,i-4,w-2,shadowInk,5);
   if(d>145)for(let i=134;i<d-23;i+=35)rect(i,-w-3,8,w*2+6,brass,1,pitch,3);
   end()
 }
 function arm(e,sign,rise,death=0){
   const b=e.giant,dog=e.k==='q',u=b.u,v=sin(t*5+sign),warm=color(e);
   let col=dog?brass:'#fc3d20';
   const root={x:sign*(dog?73:100),y:-128+rise},
     elbow={x:sign*(dog?179:197),y:(dog?-139:-227)+rise+v*9},
     wrist={x:sign*(dog?199:220),y:(dog?-44:-82)+rise+v*14};
   const pulse=b.name==='retool'?sin(PI*u/b.length):0;
   let kick=!dog&&(b.name!=='barrage'||b.side===sign)?b.kick:0;
   wrist.y-=kick*21+pulse*94;
   elbow.x+=sign*(pulse*32+11*sin(t*3));
   if(b.name==='charge'){
     let rev=clamp(u/b.wind);
     wrist.x+=sign*rev*33;wrist.y-=rev*28
   }
   if(dog&&b.name==='pin'&&!death){
     const z=b.targets.find(q=>q.sign===sign);
     if(z){
       const reach=clamp((u-z.due+.48)/.48)**2*(1-ease((u-z.due-.1)/.57));
       wrist.x=lerp(wrist.x,z.x-e.x,reach);
       wrist.y=lerp(wrist.y,(z.y-e.y)*SY-16,reach)-sin(reach*PI)*114;
       elbow.x=lerp(elbow.x,wrist.x*.49+sign*92,reach);
       elbow.y=lerp(elbow.y,wrist.y*.5-94,reach)
     }
   }
   if(death){wrist.x+=sign*death*385;wrist.y+=death*83-sin(death*PI)*225}
   g.save();
   if(!death&&p.y<e.y&&abs(p.x-e.x-wrist.x)<114&&abs((p.y-e.y)*SY-26-wrist.y)<121)g.globalAlpha*=.31;
   if(!death){
     g.beginPath();g.moveTo(root.x,root.y);g.quadraticCurveTo(elbow.x+sign*69,elbow.y-119,wrist.x,wrist.y);
     g.strokeStyle=pitch;g.lineWidth=15;g.stroke();g.strokeStyle=warm;g.lineWidth=6;g.stroke();
     link(root,elbow,col);link(elbow,wrist,col,true);
     joint(elbow.x,elbow.y,30,col)
   }
   tf(wrist.x,wrist.y,sign*.06+death*sign*4.1);
   if(dog){
     const speed=b.name==='charge'||b.name==='pin'?1:0;
     tf(0,0,.06*sign,1,.86);
     dot(0,0,100,sun(0,0,100,'#ffed7f39','#ff813c00'));
     tf(0,0,sign*t*(4.4+speed*6));g.drawImage(cutter,-89,-89,178,178);end();
     arc(0,0,77,3.51,4.58,'#fffef3',4);
     if(speed){
       arc(0,0,83,sign*t*12,sign*t*12+2.1,'#fff6ab',2.5);
       for(let i=0;i<6;i++){
         const k=(t*6+i*.178)%1;
         ln(sign*(56+k*51),52-56*k*k,sign*(57+k*71),51-76*k*k,brass,2.6)
       }
     }
     end()
   }else{
     rect(-56,-70,112,81,grad(-56,-60,56,-60,'#761d3d','#ff6745','#cd2723','#6e154b'),9,pitch,6);
     for(let i=0;i<4;i++)rect(-49+i*26,-63,15,50,grad(-41+i*26,-61,-27+i*26,-56,'#908abb',shadowInk),3,pitch,2);
     rect(-58,-51,116,11,brass,3,pitch,3);
     tf(0,0,sign*t*(b.name==='barrage'?5:1.3),1,.94);g.drawImage(firingHead,-66,-66,132,132);end();
     if(kick>.2){
       dot(0,0,95*kick,sun(0,0,95*kick,'#fff49f','#ff210000'));
       spark(0,0,76*kick,pearl,t*7,7,.33,brass,3)
     }
   }
   end();g.restore()
 }
 function halo(e,rise){
   const b=e.giant,dog=e.k==='q',col=color(e),s=e.stage;
   const R=dog?171:217,dy=(dog?-87:-134)+rise;
   dot(0,dy,R*1.32,sun(0,dy,R*1.32,col+'73',col+'12',col+'00'));
   if(!dog){
     tf(0,dy-.15*R,sin(t*.7)*.13,1,.88);
     for(let i=0;i<19;i++){
       let a=(i-9)*.147,k=(i%3===0?1.06:.97)+.03*sin(5*t+i);
       tf(0,0,a);poly([-10,-R*.58,-11,-R*k,0,-R*k-13,11,-R*k,10,-R*.6],i%3===0?brass:rouge,pitch,4);
       ln(-6,-R*k+3,-6,-R*.67,pearl,2);if(i%3===0)dot(0,-R*k,4,col,pitch,2);end()
     }
     end()
   }
   if(s&&e.phase){
     tf(0,dy,0,1,.84);
     for(let i=0;i<3;i++){
       let a=t*(s===2?-1.2:.97)+i*TAU/3;
       arc(0,0,R+6,a,a+1.83,pitch,11);arc(0,0,R+6,a,a+1.83,col,5);
       arc(0,0,R+13,a+.2,a+1.76,pearl,1.6);
       spark((R+6)*cos(a),(R+6)*sin(a),16,pearl,a,4,.34,col,2)
     }
     end()
   }
 }
 function undercarriage(e,rise){
   const dog=e.k==='q';
   for(let side of [-1,1]){
     // Tread shoes and bogies rotate fastest on a charge.
     const speed=e.rush>0?8:1;
     tf(side*(dog?76:81),-15+rise*.35,-.085*side);
     rect(-45,-30,90,64,'#292338',15,pitch,5);
     for(let i=0;i<4;i++){
       let y=22-i*13+(t*73*speed)%13;
       rect(-41,y-9,81,9,grad(-41,y,39,y,steel,'#252435','#706885'),3,pitch,2);
       ln(-35,y-8,-20,y-8,pearl,1)
     }
     for(let i=0;i<4;i++)dot(side*43,-17+i*13,4,steel,pitch,2);
     end();
     // Piston exhaust gives a mechanical cue before the next release.
     tf(side*(dog?58:87),rise-(dog?232:258),side*.24);
     for(let i=0;i<4;i++){
       let k=(i*.25+t*(1.17+speed*.15)+side*.21+2)%1;
       tf(0,0);g.globalAlpha*=.31*(1-k);
       dot(3+sin(t*4+i)*8+side*k*19,-14-k*81,7+16*k,pearl,pitch,1.6);end()
     }
     rect(-12,-8,24,95,grad(-13,4,13,4,'#63527c',pearl,steel,shadowInk),5,pitch,4);
     for(let i=0;i<3;i++)rect(-15,10+i*14,30,7,steel,3,pitch,2.5);
     oval(0,-8,14,6,pitch,pearl,2.6);end()
   }
 }
 function body(e,rise,spin=0){
   const dog=e.k==='q',b=e.giant,h=e.height,fl=b.flip,k=b.kick;
   const wind=e.wind>0?1-e.wind/e.wait:0;
   const tilt=(dog?.045:.017)*sin(t*(dog?6:4))+spin+fl*(e.rush>0?.094:-.06*wind);
   tf(0,2+rise,tilt,fl*(1+wind*.075),1-wind*.075);
   const dx=dog?-38:0,dy=dog?-.85:-.81,w=h*img[e.image].width/img[e.image].height;
   g.drawImage(dog?dogSkin:img[e.image],dx-(dog?.5:.568)*w,dy*h,w,h);
   for(let [x,y] of (dog?[[41,-84],[103,-104]]:[[-8,-74],[53,-105]])){
     const glow=dog?'#ff164b':brass;
     let z=dog?33:24;
     dot(x,y,z,sun(x,y,z,glow+'df',glow+'00'));
     if(dog){
       oval(x,y,8,11,'#ff2719',pitch,1.9,x>75?.35:-.4);oval(x,y-1,3,8,pearl);
       if(wind>.05||e.rush>0)ln(x,y,x-76,y+16,'#ff37499d',5)
     }
     if(e.phase||e.rush>0)spark(x,y,15+5*k,pearl,t,4,.14)
   }
   if(!dog){
     // The paper tongue extends under feed pressure and snaps back on recoil.
     tf(43,-35,-.49,1.18,1);
     let length=89+10*sin(t*5)+k*38;
     g.beginPath();g.moveTo(-43,0);g.lineTo(43,0);g.bezierCurveTo(50,length*.4,37,length*.65,44,length);
     g.lineTo(-47,length-5);g.bezierCurveTo(-39,length*.6,-49,length*.47,-43,0);
     fill('#fff5d7',pitch,4);rect(-36,7,32,23,pitch);spark(-20,18,10,pearl,-.14,5,.54);
     for(let i=0;i<12;i++){let y=8+i*7;if(y>length-11)break;ln(y<33?1:-35,y,34-i%3*3,y,pitch,3)}
     // The sheet curls out around a spinning cylinder.
     tf(-5,length-4,.055);
     rect(-52,-11,101,23,grad(0,-11,0,12,'#c5956c',pearl,'#fffbe5','#af7951'),9,pitch,3);
     oval(42,0,8,11,pearl,pitch,3);arc(42,0,5,-1.41+t*8,3.0+t*8,pitch,1.9);
     end();end()
   }
   end();
   if(e.hit>.02){
     let k=clamp((e.hit-.02)/.075);
     tf(0,0);g.globalAlpha*=k*.7;
     for(let i=0;i<9;i++){
       const a=i*TAU/9+t*3;
       ln(124*cos(a),-84+sin(a)*102,cos(a)*171,-84+sin(a)*149,pearl,3)
     }end()
   }
 }
 function giantPaint(e){
   if(!e.giant)return;
   forged();
   const b=e.giant,dog=e.k==='q',grow=.75+.25*ease(e.age/.27),rev=b.name==='retool'?sin(PI*b.u/b.length):0;
   const rise=sin(t*(dog?8:4))*5+b.stomp*12-b.kick*7-rev*38;
   shadow(e.x,e.y*SY+7,dog?262:304,dog?77:90,.77);
   const hidden=p.y<e.y&&p.y>e.y-(dog?403:537)&&abs(p.x-e.x)<(dog?212:213);
   tf(e.x,e.y*SY,0,grow);

   halo(e,rise);undercarriage(e,rise);
   arm(e,-1,rise);arm(e,1,rise);
   body(e,rise);
   if(e.phase){
     const offset=dog?-202:-277;
     tf(hidden&&abs(p.x-e.x)<72?(p.x>e.x?-104:104):0,offset,-.12);
     let hint=input==='pad'?(e.phase===1?'L2':'R2'):input==='touch'?(e.phase===1?'LIFT':'INK'):(e.phase===1?'Q':'E');
     let width=hint.length*12+19;
     poly([-width/2-3,-15,width/2+7,-15,width/2,15,-width/2-8,15],color(e),pitch,3);
     heavy(hint,0,0,19,pitch,null,0,'center');end()
   }
   end()
 }
 // All attack lines are drawn in flattened world space so their widths and
 // ends coincide with collision checks even when aiming diagonally.
 function cutLine(c,u){
   let k=clamp(u/c.due),delta=u-c.due,hit=delta>=0,d=c.width;
   if(delta>.43)return;
   tf(c.x,c.y*SY,0,1,SY);g.rotate(c.a);
   g.globalAlpha=hit?1-delta/.43:.76+.16*sin(k*k*19);
   if(hit){
     rect(-3120,-d,6240,d*2,'#ff3042');
     let w=d*(1-clamp(delta/.26));
     if(w>1.1)rect(-3120,-w,6240,w*2,'#fff8c5');
     ln(-3120,0,3120,0,pearl,6)
   }else{
     rect(-3120,-d,6240,d*2,'#750e3ba0');
     for(let i=-33;i<=33;i++){
       let x=i*82+floor(t*200)%82;
       poly([x,-d,x+28,-d,x-31,d,x-59,d],'#f632637e')
     }
     for(let sign of [-1,1]){
       ln(-3120,d*sign,3120,d*sign,pitch,11);ln(-3120,d*sign,3120,d*sign,hot,6);
       ln(-3120,d*(1-k)*sign,3120,d*(1-k)*sign,'#fff1a9',4)
     }
     g.setLineDash([24,18]);g.lineDashOffset=-t*151;
     ln(-3120,0,3120,0,pearl,3);g.setLineDash([]);
     for(let i=-9;i<=9;i++){
       const x=i*245;dot(x,0,26,pitch,hot,6);
       for(let s of [-1,1])ln(x-11,11*s,x+11,-11*s,pearl,5)
     }
   }
   end()
 }
 function sawMark(o,u){
   const f=clamp(u/o.due);
   if(f>=1)return;
   tf(o.x,o.y*SY,0,1,SY);
   const r=o.r;
   dot(0,0,r,'#c211495f',pitch,8);dot(0,0,r,null,hot,3.5);
   dot(0,0,r*f,'#ff4d4434',pearl,4);
   arc(0,0,r-13,-PI/2,-PI/2+TAU*f,'#ffddb9',6);
   for(let i=0;i<8;i++){
     tf(0,0,t*1.56+i*PI/4);poly([-9,-r-8,9,-r-8,0,-r+9],hot,pitch,2);end()
   }
   ln(-24,-24,24,24,pearl,6);ln(-24,24,24,-24,pearl,6);end()
 }
 function chargeLine(e){
   const b=e.giant,d=e.r,u=b.u,k=clamp(u/b.wind);
   if(u>b.wind+b.run)return;
   tf(b.from.x,b.from.y*SY,0,1,SY);g.rotate(e.a);
   let progress=e.rush>0?b.len*clamp((u-b.wind)/b.run):0;
   g.globalAlpha=1;
   rect(progress,-d,b.len-progress,d*2,k<.78?'#ff214139':'#ff325f6e');
   dot(b.len,0,d,'#f0213748',hot,5);
   for(let sign of [-1,1]){
     ln(progress,d*sign,b.len,d*sign,pitch,9);
     ln(progress,d*sign,b.len,d*sign,hot,5);
     ln(progress,d*sign*.9,b.len,d*sign*.9,pearl,2);
     ln(progress,d*sign*(1-k),b.len,d*sign*(1-k),'#fff9bfad',5)
   }
   for(let x=progress+30+(u*192)%96;x<b.len-18;x+=96)
     poly([x-25,-42,x+21,0,x-25,42,x-7,0],k<.83?hot:pearl,pitch,2);
   end()
 }
 function fallAnimation(e){
   forged();
   const b=e.giant,u=t-b.fallen,k=clamp(u/1.88),dog=e.k==='q';
   if(k>=1)return;
   tf(e.x,e.y*SY);shadow(0,0,308*(1-k),75*(1-k),.72);
   const cut=clamp((u-.29)/1.11);
   // Blades shear from their axles before the chassis breaks down.
   tf(0,0);g.globalAlpha*=1-clamp((u-1.04)/.42);
   arm(e,-1,0,cut);arm(e,1,0,cut);end();
   if(u<1.07){
     const v=clamp((u-.57)/.5),scale=1-v*.87;
     tf(11*sin(u*43),17*cos(u*72)-sin(v*PI)*66,.24*sin(u*17),scale);
     body(e,0,v*PI*.93);
     end()
   }
   for(let j=0;j<7;j++){
     const q=clamp((u-j*.121)/.51);
     if(!q||q>=1)continue;
     const x=cos(j*2.37)*105,y=-84+sin(j*2.37)*79,z=(j>4?168:103)*sin(q*PI);
     tf(x,y,j*1.18+q*.28);
     dot(0,0,z*1.6,sun(0,0,max(1,z*1.6),'#ffffe1','#ff2b1c00'));
     spark(0,0,z,hot,0,11,.41,pitch,4);spark(0,0,z*.79,brass,.16,9,.33);
     spark(0,0,z*.63,pearl,0,11,.31);end();
   }
   const collapse=clamp((u-.73)/1.13);
   if(collapse>0){
     tf(0,-58);g.globalAlpha=(1-collapse)**.64;
     const f=ease(collapse);
     let r=550*f;
     oval(0,0,r,r*.7,null,pearl,max(.1,15*(1-f)));
     if(collapse<.49) {
       tf(0,0);g.globalAlpha*=1-collapse*2;
       spark(0,0,230+f*144,pearl,collapse*.8,17,.32,brass,5);end()
     }
     for(let i=0;i<68;i++){
       const angle=i*2.4,power=202+371*(1+sin(i*13.14))*.5;
       const x=cos(angle)*power*f,y=sin(angle)*power*f*.68+215*collapse*collapse;
       tf(x,y,i+.38+collapse*i*.29);
       if(i%4){
         const c=i%5===1?brass:i%5===2?hot:i%5===3?tide:pearl;
         const h=6+abs(9*cos(i+collapse*11));
         rect(-8,-h,16,h*2,c,1,pitch,2);ln(-5,-h+4,5,-h+4,pitch,2);
       }else{
         const z=22*(1-collapse)+5;
         spark(0,0,z,pearl,0,4,.26,brass,2.5)
       }
       end()
     }
     end()
   }
   end()
 }
 function giantGround(){
   let e=boss,b=e&&e.giant;
   if(!b)return;
   if(b.fallen!==undefined){fallAnimation(e);return}
   if(e.hp<=0)return;
   if(b.name==='charge'){
     chargeLine(e);
     for(let q of b.after){
       const f=1-q.age/.33;
       tf(q.x,q.y*SY,0,1,SY);g.globalAlpha=.52*f;
       oval(0,0,146,111,hot);
       for(let a of [-51,51]){tf(0,0,e.a);ln(0,a,-174,a,brass,21);ln(0,a,-156,a,pearl,8);end()}
       end()
     }
   }
   for(let c of b.cuts)cutLine(c,b.u);
   for(let z of b.targets)sawMark(z,b.u);
   if(b.name==='bark'&&b.u<.45||b.name==='crown'&&b.u<.43){
     // Short muzzle rays teach the shape of the next volley.
     const n=e.k==='q'?9:20;
     tf(e.x,e.y*SY,0,1,SY);g.globalAlpha=clamp(b.u*3)*.63;
     for(let i=0;i<n;i++){
       const a=b.angle+(n===9?(i-4)*.145:i*TAU/n);
       const r=e.r+73,R=r+46+32*cos(b.u*17);
       ln(cos(a)*r,sin(a)*r,cos(a)*R,sin(a)*R,pearl,4)
     }
     end()
   }
 }
 return {giantInit,giantStep,giantGround,giantPaint,giantFall}
})();
