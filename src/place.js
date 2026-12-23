// Night shift. Architecture is cut to the actual silhouette of each block.
// The two static passes are baked into the street cache. Only lights,
// rotating machinery, small signals and reflected color run per frame.
const {placeBackdrop,placeFloor,placeLife}=(()=>{
 const K='#0b0819',dk='#211537',pale='#fff3ce',robin='#39edf8',flame='#ff3345',lemon='#ffda36',brass='#b16a35',orchid='#ff43af',sides=[-1,1];
 const north=b=>b.doors.some(d=>d.dir==='N');
 const ridge=(b,x)=>Math.min(b.h,...b.runs.filter(r=>x>=r[0]&&x<=r[2]).map(r=>r[1]))*SY;
 const inkbox=(x,y,w,h,c=dk,r=1,t=4)=>rect(x,y,w,h,c,r,K,t);
 const metal=(x,w)=>grad(x,0,x+w,0,'#772139','#ef9b45','#fff1a6','#f8bb37','#8e3e2d','#532239');
 const ghost=(x,y,c,r)=>dot(x,y,r,sun(x,y,r,c+'b9',c+'39',c+'00'));
 function bolt(x,y,r=4,c=pale){dot(x,y,r,K);dot(x-1,y-1,r*.57,c)}
 function bulb(x,y,c=lemon,r=4){
   dot(x,y,r+1,K);dot(x,y,r,c);dot(x-r*.28,y-r*.28,r*.53,'#fffafa')
 }
 function sign(s,x,y,w,h,c=pale,outline=K){
   tf(x,y);g.font='700 '+h+'px SeaDisplay,sans-serif';g.textBaseline='middle';g.textAlign='center';
   g.scale(Math.min(1.6,w/max(1,g.measureText(s).width)),1);
   if(outline){g.strokeStyle=outline;g.lineWidth=h*.17;g.strokeText(s,0,h*.086)}
   g.fillStyle=c;g.fillText(s,0,h*.045);end()
 }
 function crown(x,y,r,c,st=K){
   tf(x,y,0,r/100);
   poly([-79,34,-98,-59,-46,-11,0,-83,46,-11,98,-59,79,34],c,st,6);
   rect(-79,39,158,23,c,4,st,5);
   for(let s of sides){dot(96*s,-61,9,c,st,5);dot(s*51,11,7,st)}
   dot(0,-84,11,c,st,6);poly([-17,-3,0,-27,17,-3,0,21],st);end()
 }
 function paw(x,y,r,c){
   tf(x,y,0,r/70);oval(0,24,42,24,c);dot(0,10,26,c);
   for(let d of sides){oval(d*46,-10,13,20,c,null,0,d*.48);oval(d*17,-37,14,23,c,null,0,d*.17)}end()
 }
 function wheel(x,y,r,theta=0,c=brass,detail=true){
   tf(x,y,theta,r/100);
   for(let j=0;j<16;j++){rect(-10,78,20,21,K);g.rotate(TAU/16)}
   dot(0,0,77,null,K,19);
   for(let j=0;j<16;j++){rect(-7,77,14,17,c);g.rotate(TAU/16)}
   for(let j=0;j<8;j++){rect(-7,0,14,75,c);g.rotate(PI/4)}
   dot(0,0,77,null,c,12);dot(0,0,32,c,K,5);dot(0,0,15,K);
   if(detail){
    arc(0,0,81,-2.8,-1,pale,3);arc(0,0,71,.1,2.5,pale,2);
    for(let j=0;j<8;j++){bolt(0,77,4);g.rotate(PI/4)}
   }end()
 }
 function truss(x,y,w,h,c='#684a83'){
   inkbox(x,y,w,h,'#1c1431');
   for(let j=x;j<x+w-h;j+=h*1.9){
     let pts=[j,y+h,j+h*.92,y+2,j+h*1.84,y+h];
     poly(pts,null,K,10,false);poly(pts,null,c,4,false)
   }
   for(let v of [y,y+h]){ln(x,v,x+w,v,K,11);ln(x,v-2,x+w,v-2,c,5);ln(x,v-3,x+w,v-3,pale,1)}
 }
 function raceLight(cx,cy,s,d){
   tf(cx,cy,0,s*d,s);
   for(let k of sides){
     ln(25*k,120,12*k,0,K,13);ln(25*k,119,12*k,0,'#4a3b78',7);
   }
   for(let j=0;j<4;j++)poly([-19,35+j*21,17,25+j*21,-19,56+j*21],null,'#49416a',5,false);
   tf(0,0,-.15);
   inkbox(-119,-43,232,94,'#392c6b',9,7);
   inkbox(-111,-52,234,90,'#26234e',8,5);
   for(let i=-2;i<=2;i++)for(let j of [-26,12]){
     let x=i*45+7;
     inkbox(x-20,j-16,40,34,'#5148a3',5);
     rect(x-16,j-13,32,24,j===12?'#fae08c':'#a9edff',4);
     rect(x-12,j-10,24,16,'#fffffb',4)
   }
   end();end()
 }
 function dogTrack(b){
   const w=b.w,H=b.h*SY,rnd=seeded(7092);
   // Two tiers of print-cut crowd, lit fans and miniature racing pennants.
   for(let x=-w-40;x<w+60;x+=122){
     if(north(b)&&Math.abs(x+61)<212)continue;
     let y=ridge(b,x+61);
     if(y>80)continue;
     tf(x,y);inkbox(-10,-213,148,300,'#1c163d');
     for(let j=0;j<5;j++){
       let v=-175+43*j;
       inkbox(-10,v,148,31,'#342161',2,2);
       for(let i=0;i<5;i++){
         let u=i*25+5+j%2*7,z=v-3+rnd()*14,k=10+rnd()*3;
         let c=['#99619e','#4f3f9d','#c07eb4','#efd07e','#7855ae','#3d95c3'][floor(rnd()*6)];
         oval(u,z+14,14,12,c,K,3);
         if(rnd()>.42)poly([u-k,z-3,u-k,z-17,u,z-9,u+k,z-17,u+k,z-3],c,K,3);
         oval(u,z,k,k*.78,c,K,3);
         for(let d of sides)dot(u+5*d,z+1,2,K);
         if(rnd()>.82){
          let q=7+rnd()*10;ln(u-5,z-6,u-q,z-24,K,6);ln(u-5,z-6,u-q,z-24,rnd()>.5?robin:orchid,3)
         }
       }
     }
     truss(-6,-59,134,24);
     rect(-4,-26,135,21,'#29173e',0,K,4);
     ln(0,-18,126,-18,x>0?robin:orchid,5);end()
   }
   for(let d of sides){
     for(let j=0;j<2;j++){
       let x=d*w*(.44+j*.35),y=ridge(b,x);
       raceLight(x,y-237+(j?52:0),j?.8:1.1,d);
       tf(x+d*134,y-83);ln(0,79,0,-144,K,7);
       poly([0,-144,100*d,-131,76*d,-105,99*d,-78,0,-88],d>0?robin:orchid,K,4);paw(39*d,-113,26,K);end()
     }
     for(let j of sides){
      let x=(w+95)*d,y=j*H*.61;
      tf(x,y,0,d,1);
      inkbox(-115,-116,225,261,'#43203c',12,6);
      for(let i=-3;i<=3;i++){
       let zz=i*34+14;
       inkbox(-105,zz-14,203,28,i%2?'#d27b31':'#973945',5);
       ln(-94,zz-7,80,zz-7,i%2?lemon:'#ff504b',7)
      }
      for(let i of sides){
       tf(55,72*i,0,1,.77);
       dot(0,7,62,K);dot(0,0,61,'#40395c',K,7);dot(0,0,43,'#161427',K,7);
       arc(0,0,52,PI,PI*1.57,'#a799b3',4);arc(0,0,51,.25,1.9,'#a799b3',2);
       for(let k=0;k<9;k++){g.rotate(.703);rect(-5,41,10,21,K)}end()
      }end()
     }
   }
   if(!north(b)){
    tf(0,ridge(b,0)-112);
    inkbox(-316,-117,632,188,'#ef3857',17,9);
    inkbox(-305,-104,610,154,'#281335',8,8);
    dots(-291,-92,590,133,'#ac427178',7,2);
    for(let i=-13;i<=13;i++)for(let y of [-99,59])bulb(i*21,y,lemon,5);
    for(let d of sides){paw(253*d,-25,44,lemon);for(let j=0;j<5;j++)rect(224*d,-56+j*15,59*d,5,'#ffdc1033')}
    sign('DOG   TRACK',0,-21,412,102,pale);
    end()
   }
 }
 function pipe(x,y,h,w){
   inkbox(x-w*.5,y-h,w,h+62,metal(x-w*.5,w),5,5);
   oval(x,y-h,w*.49,w*.23,'#502032',lemon,3);
   oval(x,y-h+2,w*.36,w*.13,K);
   for(let v of [y-h+16,y-15,y-7]){
    inkbox(x-w*.63,v,w*1.26,10,metal(x-w*.7,w*1.4),2,3)
   }
   if(h>92)inkbox(x-w*.35,y-64,w*.7,24,K,2,1)
 }
 function glass(x,y,s){
   tf(x,y,0,s);
   for(let [r,c] of [[164,K],[154,brass],[148,'#ffe477'],[140,K],[132,'#672844']])dot(0,0,r,c);
   for(let i=0;i<16;i++){
     tf(0,0,TAU*i/16);
     poly([0,-133,-23,-89,-13,-62,0,-52,13,-62,23,-89],i%2?'#fd4956':'#ef923e',K,5);
     poly([0,-114,-8,-85,0,-71,8,-85],i%2?'#ff9690':'#fae184');
     dot(0,-144,4,K);g.rotate(PI/16);dot(0,-112,10,'#6acafa',K,4);end()
   }
   dot(0,0,62,'#882137',K,6);dot(0,0,55,null,lemon,4);
   crown(0,3,41,lemon);end()
 }
 function temple(b){
   const w=b.w,H=b.h*SY;
   for(let s of sides){
     for(let i=1;i<23;i++){
       let x=s*w*i/21,y=ridge(b,x);
       if(north(b)&&abs(x)<214)continue;
       if(y>50)y=-H*.66;
       let h=108+(sin(i*.63)**2)*155;
       pipe(x,y,h,51)
     }
     for(let i=0;i<3;i++){
       let x=w*s*(.27+i*.305),y=ridge(b,x);
       tf(x,y);
       inkbox(-72,-222,144,248,'#771838',5,7);
       inkbox(-54,-214,108,226,grad(-54,0,54,0,'#350e24','#a61f37','#450c27'),1,4);
       for(let d of sides){
        pipe(51*d,-35,220,19);dot(51*d,-268,14,lemon,K,3)
       }
       poly([-76,-226,0,-325,76,-226],flame,K,7);poly([-51,-229,0,-291,51,-229],lemon,K,5);
       spark(0,-307,24,pale,0,4,.31,K,3);glass(0,-160,.51);
       for(let v of [-41,-19])inkbox(-71,v,142,20,metal(-71,142),2,4);
       end()
     }
     for(let j of sides){
       let x=s*(w+41),y=j*H*.59;
       tf(x,y,0,s,1);
       inkbox(-127,-158,302,375,'#491738',7,6);
       for(let d of sides)wheel(56,92*d,95,d,brass);
       for(let i of [1,0,-1])pipe(151+i*34,100,218-i*41,36);
       for(let d of sides){
         let v=d*77;
         inkbox(-83,v-39,194,79,grad(0,v-39,0,v+40,'#85142b','#ff6c55','#e52332','#5e0e26'),11,7);
         oval(109,v,24,38,'#ce7037',K,6);oval(110,v,14,24,'#ffe8a0',K,4)
       }
       rect(-32,-88,92,187,'#f2dbab',2,K,5);
       for(let i=-6;i<7;i++)rect(-24,13*i,74-i*i*.4,5,'#b16a3569');
       end()
     }
   }
   if(!north(b)){
     tf(0,ridge(b,0));
     poly([-255,60,-221,-200,0,-362,221,-200,255,60],'#611631',K,11);
     glass(0,-149,1.08);
     for(let s of sides){
       pipe(s*200,0,272,54);
       poly([s*171,-260,s*200,-340,s*230,-260],lemon,K,5);spark(200*s,-338,20,pale,0,4,.34,brass,4)
     }
     inkbox(-151,-52,302,68,'#41112a',8,6);sign('STOP PRESS',0,-20,265,56,lemon);
     end()
   }
 }
 function tower(x,y,s,d=1){
   tf(x,y,0,s*d,s);
   // Radio relay cantilever, porcelain insulators, beacon cage.
   for(let j=0;j<6;j++){
     let a=41-j*5,b=-40*j,c=a-5,h=b-40;
     poly([-a,b,c,h,-c,h,a,b],null,K,12,false);
     poly([-a,b,c,h,-c,h,a,b],null,j%2?flame:pale,7,false)
   }
   for(let t of sides){ln(42*t,10,11*t,-243,K,14);ln(42*t,10,11*t,-243,t===1?flame:pale,6)}
   ln(0,-224,0,-300,K,12);ln(0,-224,0,-300,robin,5);
   for(let j=0;j<3;j++)inkbox(-30,-236-j*11,60,10,pale,3);
   inkbox(-23,-270,46,10,flame,4);inkbox(-12,-292,24,27,'#ff3149',8);
   bulb(0,-297,flame,9);
   tf(0,-147,-.59);
   oval(0,0,65,30,'#475181',K,5);oval(0,-10,64,24,pale,K,5);oval(0,-11,51,18,'#77c8d7',K,3);
   ln(0,-9,0,-56,K,8);ln(-45,-13,0,-56,K,4);ln(45,-13,0,-56,K,4);bulb(0,-56,lemon,8);end();end()
 }
 function stackOfPapers(x,y,s,d=1){
   tf(x,y,-.08,d*s,s);
   for(let n=0;n<3;n++){
    const u=n*3-6,v=-n*25;
    inkbox(u-55,v-29,106,29,'#d89262',1);
    for(let j=0;j<3;j++)ln(u-50,v-6*j-6,u+46,v-6*j-6,j===2?'#754257':'#ffc882',2);
    poly([u-55,v-29,u-43,v-63,u+64,v-63,u+51,v-29],'#fff2d6',K,4);
    for(let i=0;i<3;i++){ln(u+1,v-56+i*8,u+41-i*2,v-56+i*8,'#873851',4)}
    poly([u-41,v-35,u-33,v-57,u-3,v-57,u-9,v-35],'#343461');
    poly([u+8,v-2,u+8,v-29,u+19,v-62],null,'#ee3534',6,false)
   }
   end()
 }
 function booth(x,y,s,f,mode,accent){
   tf(x,y,0,s);
   const hub=mode==='hub',rare=mode==='secret';
   const tint=accent,dark=hub?'#2b315b':'#521e45';
   // Side return, dark reveals and enamel panels.
   tf(0,0,0,f,1);
   poly([135,-10,183,-42,183,-189,136,-157],dark,K,6);
   for(let j=0;j<6;j++)ln(151,-59-j*13,171,-71-j*13,K,5);
   poly([-149,-164,-94,-201,182,-201,145,-164],'#f19f53',K,7);
   end()
   inkbox(-144,-176,288,192,'#2c1734',5,7);
   inkbox(-132,-149,264,142,pale,7,4);
   inkbox(-122,-129,244,90,dark,2,4);
   for(let n=0;n<3;n++){
     let v=-117+n*29;
     for(let i=-6;i<=6;i++){
      let u=i*17,h=9+(i*i+n+5)%5*3,c=['#e7bd6e','#db3b3e','#8ccfc3','#ffdd96','#8783cc'][abs(i+7*n)%5];
      inkbox(u-6,v+15-h,12,h,c,1,2);rect(u-4,v+9-h*.35,7,3,pale)
     }
     inkbox(-121,v+13,242,7,'#f0ab64',1,2)
   }
   truss(-151,-22,302,22,'#694669');
   for(let f of sides){
     inkbox(f*131-8,-146,16,140,tint,3);inkbox(f*131-15,-48,30,43,dark,3);bolt(f*131,-28,6)
   }
   if(hub){
     // Radio desk and stacked speakers.
     inkbox(-155,-204,310,69,dark,8,6);
     inkbox(-114,-198,228,55,accent,6,4);
     sign(f===1?'ON AIR':'LATE NEWS',0,-169,201,50,K,null);
     for(let d of sides)for(let j=0;j<4;j++)bulb(d*132,-190+13*j,lemon,4);
     for(let j=0;j<2;j++){
       tf(f*143,-41-j*90,-.037);
       inkbox(-45,-47,90,94,'#331941',5,5);inkbox(-37,-40,74,79,'#492a4b',3,2);
       for(let [r,c] of [[32,K],[29,accent],[24,K],[17,'#3b355c'],[11,K],[8,'#817da0']])dot(0,0,r,c);
       for(let d of sides)for(let q of sides)bolt(33*d,34*q,3);end()
     }
   }else{
     inkbox(-151,-210,302,62,rare?'#583844':dark,7,7);
     sign(rare?(f===1?'Z':'A'):f===1?'INK':'ARMS',0,-178,191,49,pale);
     for(let d of sides){spark(d*127,-181,15,lemon,0,4,.32,K,3)}
     for(let j=-5;j<=5;j++){
       const x=j*28,c=j%2?tint:pale;
       inkbox(x-14,-139,28,33,c,12,4);
       poly([x-14,-123,x+14,-123,x+12,-154,x-12,-154],c,K,2);
       rect(x-10,-135,19,3,'#fffa')
     }
   }
   inkbox(-141,-49,282,14,'#ffcd76',3,4);
   if(rare||hub)stackOfPapers(-80*f,-9,.63);
   end()
 }
 function gameCabinet(x,y,s,d,c){
   tf(x,y,0,s*d,s);
   poly([-61,-18,-34,-53,-34,-198,-77,-214,-77,-130,-51,-88],'#562073',K,5);
   inkbox(-63,-97,126,113,'#591840',3,5);
   inkbox(-58,-57,116,66,c,3,5);inkbox(-33,-52,67,54,'#261539',5);
   for(let i of sides)inkbox(i*15-5,-39,10,24,'#ffbb30',2,2);
   inkbox(-72,-212,144,124,'#291339',8,6);
   inkbox(-61,-200,122,88,'#433770',3,5);
   inkbox(-54,-194,108,77,grad(-33,-179,16,-116,'#0e1027','#723a86'),6,3);
   for(let j=0;j<8;j++)ln(-50+j*13,-119,0,-171,'#ff38ac84',1.5);
   for(let j=0;j<6;j++)ln(-50,-119-j*8,50,-119-j*8,'#ff38ac7c',1);
   dot(0,-161,25,'#fe6952');for(let j=0;j<5;j++)ln(-24,-163+j*6,24,-163+j*6,'#371741',j+1);
   poly([-51,-194,24,-194,-30,-120,-51,-119],'#fff2');
   inkbox(-76,-243,152,47,c,7,6);for(let d of sides)spark(48*d,-220,13,pale,0,4,.35,K,3);
   poly([-6,-239,-22,-218,-7,-218,-17,-202,18,-226,2,-226,14,-239],lemon,K,3);
   inkbox(-74,-89,148,22,'#42204c',4);
   poly([-74,-84,-56,-112,56,-112,74,-84],c,K,5);ln(-35,-98,-40,-125,K,7);bulb(-40,-124,flame,10);
   for(let i=0;i<3;i++)oval(16+i*17,-98,7,4,i===1?lemon:flame,K,2);
   end()
 }
 function gallery(b){
   const hue=b.col||robin,w=b.w,H=b.h*SY,hub=b.kind==='hub',shop=b.kind==='shop',arcade=b.kind==='arcade';
   for(let d of sides){
     let x=d*w*.59,y=ridge(b,x),s=Math.min(1.15,w/598),c=arcade?d>0?robin:orchid:hub?d>0?lemon:robin:hue;
     if(y>=0)y=-.5*H;
     if(arcade){
       for(let j=0;j<3;j++)gameCabinet(x+(j-1)*155*d*s,y+18*(j%2),s,d,j%2?lemon:c)
     }else{
       if(hub)tower(x-d*82,y-108,.81,d);
       if(!shop&&!hub)wheel(x,y-153,123,.24,brass);
       booth(x,y+12,s,d,b.kind,c)
     }
     let x2=w*d*.914,y2=ridge(b,x2);
     if(y2>=-100)y2=-H*.52;
     if(!arcade)scenerySprite(hub?'palm':shop?'lamp':'tower',x2,y2+8,204*s,d);
     if(shop||hub)stackOfPapers(x+d*159*s,y-9,s*.75);
     tf(d*(w+63),H*.74);
     shadow(0,0,167,70,.64);
     if(arcade)gameCabinet(0,9,.65,d,d===1?orchid:robin);
     else{
       scenerySprite(hub?'kiosk':shop?'broadsheet':'tank',0,0,153*s,d);
       stackOfPapers(-64*d,34,.6,d)
     }end()
   }
   if(!north(b)){
    let y=ridge(b,0);
    if(arcade){
     tf(0,y-83);inkbox(-163,-79,326,122,'#e52a71',12,7);
     inkbox(-150,-70,300,100,'#291544',7,5);
     for(let i=-6;i<=6;i++)for(let j of [-63,31])bulb(21*i,j,lemon,5);
     sign('ARCADE',0,-13,257,82,robin);end()
    }else if(hub){
     tf(0,y-105);
     for(let j=0;j<3;j++)inkbox(-129+j*17,-185-j*24,258-j*34,302+j*24,'#5b3748',6,6);
     for(let d of sides)for(let j=0;j<3;j++)inkbox(d*(72+j*20)-6,-224+j*25,12,312-j*25,metal(d*(72+j*20)-6,12),3);
     dot(0,-140,78,K);dot(0,-140,71,lemon);dot(0,-140,64,pale,K,5);
     for(let i=0;i<12;i++){tf(0,-140,i*PI/6);ln(0,-45,0,-54,K,5);end()}
     ln(0,-140,0,-179,K,7);ln(0,-140,-19,-169,K,6);dot(0,-140,7,flame,K,3);
     inkbox(-167,-55,334,91,'#bd3342',11,5);sign('First Edition',0,-9,285,66,pale);
     truss(-168,42,336,41);end()
    }else if(!shop){
     let D=min(151,w*.24);
     truss(-D*.9,y-32,D*1.8,50,brass);
     tf(0,y-D+12);dot(0,0,D,'#3d293e',K,8);wheel(0,0,D*.91,0,brass);dot(0,0,D*.43,K);crown(0,0,D*.3,lemon);end()
    }else scenerySprite('broadsheet',0,y+25,203)
   }
 }
 // The southern side of each arena is seen first, looking in from the road.
 // A service balcony carries the animated apparatus outside the playing area.
 function balcony(b,press){
   const w=b.w,H=b.h*SY;
   for(let s of sides){
     const c=press?brass:s>0?robin:orchid;
     let band=w*.459,span=w*.312;
     tf(s*band,H+97);
     inkbox(-span-20,-112,span*2+40,227,'#24142e',9,9);
     truss(-span-21,87,2*span+42,25,press?brass:'#574364');
     for(let j=-6;j<=6;j++){
       let u=j*span/7;
       inkbox(u-19,4,38,58,press?'#441b2d':'#17182d',5,3);
       for(let k=0;k<4;k++)ln(u-12,15+12*k,u+12,15+12*k,press?'#944531':'#543268',5)
     }
     for(let d of sides){
       let x=d*(span-59);
       if(press){
         tf(x,37);
         inkbox(-96,-58,190,124,'#59243a',4,6);
         for(let i=0;i<4;i++)inkbox(-95,-18+i*17,188,15,grad(-75,0,85,0,'#641129','#a62532','#e6482b'),3,3);
         for(let j of sides){
           inkbox(j*79-8,-39,18,117,metal(j*79-8,18),2,4);
           bolt(j*79,58,7)
         }
         end()
       }else{
         tf(x,45);
         inkbox(-81,-36,163,98,'#7a3657',14,6);
         for(let j=-1;j<=1;j++){
           inkbox(j*48-22,-24,44,68,'#15162b',6,3);
           for(let k=0;k<4;k++)rect(j*48-14,-12+13*k,28,8,k===0?flame:k===1?lemon:c,2)
         }
         end()
       }
     }
     inkbox(-212,-7,424,93,c,6,7);
     inkbox(-204,1,408,75,press?'#591733':'#16102f',6,6);
     sign(press?(s>0?'EDITION':'FINAL'):(s>0?'TRACK':'DOG'),0,41,236,72,press?'#f9db86':pale);
     for(let d of sides){
       if(press)crown(d*164,41,31,lemon);
       else paw(d*166,40,30,c)
     }
     // Suspended harnesses on the underside of each deck.
     for(let j=0;j<3;j++){
       g.beginPath();g.moveTo(-span+j*43,107);g.quadraticCurveTo(-69,281-j*54,span*.45+j*70,108);fill(null,K,10);
       g.beginPath();g.moveTo(-span+j*43,102);g.quadraticCurveTo(-69,276-j*54,span*.45+j*70,104);fill(null,press?'#9a4a3f':'#75467c',4)
     }
     end()
   }
 }
 function foyer(b){
   const w=b.w,H=b.h*SY,type=b.kind;
   for(let s of sides){
     const col=type==='hub'?(s>0?lemon:robin):b.col;
     // Bent corner platform around the high return of the curb.
     tf(0,0,0,s,1);
     const u=w*.61;
     poly([u*.91,H*.56,w+170,H*.41,w+189,H*.967,w+47,H+39,u,H+39],K,K,7);
     poly([u,H*.64,w+167,H*.46,w+176,H*.922,w+35,H+29,u,H+29],'#2f2740',K,4);
     for(let j=0;j<9;j++)ln(u+24+j*42,H*.64,u+21+j*42,H+18,'#493051',18);
     ln(u,H+21,w+33,H+21,col,4);ln(w+33,H+21,w+176,H*.92,col,4);
     // Suspended radio wires and insulators tie both side stalls to the yard.
     if(type==='hub'){
       for(let j=0;j<3;j++){
         let y=-H-83+j*16;
         g.beginPath();g.moveTo(w*.62,y);g.quadraticCurveTo(w*.804,y+179,w*.985,y+111);fill(null,K,5)
       }
     }
     end()
   }
   if(type==='hub'){
     tf(0,H+97);
     // Recess for the dispatch belt on the south wall.
     inkbox(-540,-94,1080,170,'#3d3450',4,7);
     inkbox(-519,-21,1038,78,K,6);
     for(let j=-18;j<=18;j++)inkbox(j*28-12,-17,24,66,'#564e70',6,4);
     for(let d of sides){
       for(let k=0;k<8;k++)poly([d*(211+k*37),63,d*(211+k*37+17),63,d*(200+k*37+17),84,d*(200+k*37),84],d>0?lemon:robin,K,3);
       inkbox(d*496-33,-37,66,119,'#d33c42',8,7);
       for(let j=0;j<3;j++)inkbox(d*496-19,-19+j*32,38,22,K,4)
     }
     end()
   }
 }
 // Position each business on a straight north-facing kerb. Choose its x
 // coordinate to clear the gate and any deliveries on the same street.
 // Height is measured from the local kerb, never from the room's bounds.
 const frontage={
   'Ink Market':[[-390,'kiosk',193],[380,'broadsheet',201]],
   'Paper Cut':[[-487,'factory',233],[421,'tank',202]],
   'Union Yard':[[-484,'diner',190],[478,'tower',232]],
   'Third Rail':[[-454,'radio',168],[431,'tank',177]],
   'West End':[[-415,'radio',205],[294,'palm',165]],
   'East End':[[-470,'factory',217],[435,'tower',215]],
   'The Bindery':[[-448,'tower',204],[365,'factory',212]],
   'Long Wharf':[[-290,'lamp',141],[457,'tank',221]],
   'Split Run':[[-428,'diner',178],[455,'broadsheet',188]]
 };
 function shopfronts(b){
   for(const [x,name,h] of frontage[b.name]||[]){
     const y=ridge(b,x),s=Math.sign(x);
     let half=Math.ceil(h*img[name].width/img[name].height*.5)+13;
     // A section of road may end in a step. In that case the outer end of
     // the loading bay needs a shorter footing so it doesn't span the gap.
     while(half>24&&(ridge(b,x-half)!==y||ridge(b,x+half)!==y))half-=5;
     const u=half;
     tf(x,y);
     poly([-u+17,-74,u-17,-74,u,-56,u,9,-u,9,-u,-56],K,K,7);
     poly([-u+18,-70,u-18,-70,u-3,-54,u-3,-17,-u+3,-17,-u+3,-54],'#534463',K,3);
     const beam=b.kind==='belt'?brass:'#786486';
     for(let j=-u+18;j<u-18;j+=26)ln(j,-66,j,-28,'#3c3250',4);
     shadow(0,-41,u*.91,28,.81);
     scenerySprite(name,0,-43,h,s);
     // The ribbed fascia overlaps the near edge of the sprite and is
     // itself hidden behind the paving. The mounting bolts sit on the rail.
     truss(-u,-23,2*u,29,beam);
     for(const d of sides){
       let v=d*(u-13);
       inkbox(v-9,-32,18,37,'#322542',3,3);bolt(v,-20,5,b.col)
     }
     ln(-u+30,-12,u-30,-12,b.col,4);
     end()
   }
 }
 function placeBackdrop(b){
   tf(0,0);
   switch(b.kind){
    case 'hound':dogTrack(b);balcony(b,false);break;
    case 'press':temple(b);balcony(b,true);break;
    case 'hub':case 'arcade':case 'shop':case 'secret':foyer(b);gallery(b);break;
    default:shopfronts(b)
   }
   end()
 }
 function chevrons(x,y,w,h,c,n=4){
   tf(x,y);for(let j=0;j<n;j++){
      let u=-w*.62*j;poly([u-w*.43,-h*.5,u+w*.04,-h*.5,u+w*.54,0,u+w*.04,h*.5,u-w*.43,h*.5,u+w*.07,0],c)
   }end()
 }
 function register(r,c){
   dot(0,0,r,null,c,4);dot(0,0,r*.923,null,c,2);
   for(let j=0;j<8;j++){tf(0,0,j*PI/4);ln(0,r*.818,0,r*1.105,c,3);end()}
 }
 function raceFloor(b){
   const w=b.w,H=b.h*SY,rnd=seeded(7761);
   rect(-w,-H,w*2,H*2,grad(-w,-H,w,H,'#18265ac1','#49235981','#161338b4'));
   tf(0,0,0,1,SY);
   let R=min(w*.52,b.h*.665);
   rect(-w*.91,-b.h*.81,w*1.82,b.h*1.62,'#19192f73',R,null);
   for(let i=0;i<6;i++){
     let pad=i*46;
     let a=w*.915-pad,z=b.h*.813-pad;
     if(z<=0||a<=0)break;
     rect(-a,-z,a*2,z*2,null,max(65,R-pad),i===0?'#d48da86a':'#b59eba54',i===0?12:3)
   }
   for(let s of sides){
    tf(0,s*b.h*.68,s>0?0:PI);
    for(let i=-3;i<4;i++)for(let k=0;k<3;k++)rect(i*44-21,k*44-70,44,44,(k+i)%2?'#fff3cc28':'#160c2d62');
    for(let d of sides){
     chevrons(d*337,0,42,87,'#ffa34142',5);
     ln(d*191,67,d*395,67,'#e39ad045',4)
    }end()
   }
   for(let s of sides){
    tf(s*w*.821,0,s*PI/2);chevrons(68,0,45,145,'#fcb67d42',5);end()
   }
   // A deliberately faded derby seal under the competitors.
   tf(0,0,-.12);
   g.globalAlpha=.19;
   const rad=min(w*.32,b.h*.405);
   for(let v of [1,.97,.72])dot(0,0,rad*v,null,'#ccacd6',v===1?11:5);
   for(let s of sides){
     tf(0,0,s*PI/2);
     for(let i=0;i<8;i++){g.rotate(PI/17);rect(-21,rad*.761,42,rad*.16,i%2===0?'#e9b6a0':'#8e83b7')}
     end()
   }
   paw(0,-20,rad*.72,'#f9b063');
   for(let i=0;i<3;i++){
     let y=27+i*26;
     poly([-rad*.79,y+51,rad*.71,y-99,-rad*.71,y+65],K)
   }
   end();end();
   // Gouges and tire marks around the turn.
   for(let j=0;j<4;j++){
     tf(w*.68*(j%2?1:-1),H*.51*(j<2?-1:1),j*2.59,1,SY);
     for(let k=0;k<26;k++){
       let a=rnd()*.52,f=rnd()*.71;
       arc(0,0,205+rnd()*38+(k%2?0:88),a,a+f,'#070c1f3d',2+rnd()*5)
     }end()
   }
 }
 function pressFloor(b){
   const w=b.w,H=b.h*SY,r=min(w*.49,b.h*.61);
   rect(-w,-H,w*2,H*2,grad(-w,-H,w,H,'#181431d1','#772b3f65','#241224da'));
   tf(0,0,0,1,SY);
   // Marquetry, cut paper roundels and a roll of unprinted newsprint.
   for(let s of sides){
     tf(0,0,0,s,1);
     rect(0,-b.h,207,b.h*2,'#9820386c');rect(199,-b.h,12,b.h*2,'#f5b15669');
     rect(216,-b.h,8,b.h*2,'#f7944557');
     for(let j=-12;j<12;j++){
       let y=j*87;
       poly([175,y-31,192,y,175,y+31,158,y],'#fbac4951');
       dot(174,y+44,5,'#fac87767')
     }
     for(let z of sides){
       tf(0,0,0,1,z);
       for(let j=0;j<4;j++){
         let d=j*13;
         poly([221+d,b.h*.86-d,w*.538-d,b.h*.86-d,w*.90-d,b.h*.46-d,w*.90-d,0],null,j===1?'#ffcf6e71':'#fd97563e',j===1?9:3,false)
       }
       let x=w*.487,y=b.h*.617;
       dot(x,y,136,'#2318338a','#e9a65b4b',9);
       dot(x,y,120,null,'#e9a65b4b',3);
       tf(x,y,0,1,z);crown(0,0,76,'#cf905b69','#563044');end();
       end()
     }
     end()
   }
   tf(0,0);g.globalAlpha=.25;
   dot(0,0,r,'#170f2e','#f1a556',15);
   for(let i=0;i<32;i++){
     let a=TAU/32;
     tf(0,0,a*i);
     arc(0,0,r*.962,-a*.36,a*.36,i%2?'#f1a556':'#ffa997',r*.045);
     poly([-r*.056,r*.876,0,r*.694,r*.056,r*.876],i%2?'#d27159':'#dc9952');
     if(i%4===0)poly([-r*.12,r*.53,0,r*.882,r*.12,r*.53],'#eac886');
     end()
   }
   for(let v of [.922,.683,.636,.58])dot(0,0,r*v,null,'#e8aa5b',5);
   crown(0,r*.01,r*.454,'#ffca72','#271525');end();end()
 }
 function hubFloor(b){
   const w=b.w,H=b.h*SY;
   rect(-w,-H,w*2,H*2,grad(-w,-H,w,H,'#2851829e','#449baa5a','#182048ad'));
   tf(0,0,0,1,SY);
   // A winged letter, with a brass railway dial in the tilework.
   let r=min(303,b.h*.57,b.w*.452);
   for(let s of sides){
     tf(0,0,0,s,1);
     rect(r-7,-141,w,282,'#0a1f3957');
     for(let d of sides){
       tf(0,0,0,1,d);
       for(let j=0;j<3;j++)ln(r+5,141+8*j,w,141+8*j,j===1?'#f2ab57a0':'#e9e9c56f',j===1?11:3);
       for(let j=0;j<3;j++)ln(145+8*j,r+5,145+8*j,b.h,j===0?'#f1c86a77':'#fff6c64d',4);
       for(let j=0;j<5;j++){
         let y=193+j*32,sum=w*.89;
         poly([215,y,sum-j*42,y,sum-j*42-27,y+21,215,y+21],j%2?'#71eaee20':'#19264632')
       }
       for(let j=0;j<12;j++)rect(198+j*36,b.h*.9,15,39,'#efda9552');
       end()
     }
     for(let j=0;j<10;j++){
       let x=r*1.16+j*38;
       if(x>w*.81)break;
       rect(x,-102,24,204,'#fbf5d623')
     }
     end()
   }
   dot(0,0,r,'#1127408e','#070f2859',26);
   for(let v of [1,.966,.782,.758])dot(0,0,r*v,null,v===1?'#caa06999':'#dfdda46e',v===1?11:4);
   for(let j=0;j<60;j++){
     tf(0,0,TAU/60*j);
     if(j%5===0)poly([-13,r*.816,0,r*.94,13,r*.816],'#fbc46d80');
     else ln(0,r*.887,0,r*.921,'#bce4d459',5);
     end()
   }
   tf(0,0,-.15,r*.0054);
   g.globalAlpha=.31;
   for(let s of sides){
    tf(0,0,0,s,1);
    for(let j=0;j<4;j++){
     let y=j*16-35,x=139-j*11;
     poly([53,y,x,y,x-10,y+11,53,y+11],'#ffd688');
    }end()
   }
   rect(-77,-48,154,98,'#fffae0',4,K,7);
   poly([-75,45,0,-12,75,45],null,K,6,false);
   poly([-77,-46,0,13,77,-46],'#fffae0',K,7,false);end();end()
 }
 function shopFloor(b){
   const w=b.w,H=b.h*SY,pip=b.vendor!=='cat';
   rect(-w,-H,w*2,H*2,pip?'#1675739a':'#77426999');
   tf(0,0,0,1,SY);tf(0,0,PI/4);
   for(let y=-15;y<=15;y++)for(let x=-15;x<=15;x++){
    if(abs(x)+abs(y)>17)continue;
    rect(x*86,y*86,86,86,(x+y)%2?'#fddcb824':'#19113030',0,'#31163577',2)
   }
   end();
   let col=pip?'#eef6c99c':'#f9b86095',shadow=pip?'#12273d8f':'#2d1737bc';
   let rw=w*.704,rh=b.h*.616;
   for(let v of [1,.923,.878])rect(-rw*v,-rh*v,2*rw*v,2*rh*v,v===1?shadow:null,24,v===.923?col:shadow,v===1?13:4);
   for(let d of sides){
     let x=d*rw*.643;
     tf(x,0,0,d,1);g.globalAlpha=.42;
     dot(0,0,96,null,col,4);dot(0,0,88,null,col,1);
     if(!pip)paw(0,0,70,col);
     else{
       for(let j=0;j<4;j++)poly([-49,-32+j*28,-33,-46+j*28,74-24*j,-46+j*28,53-24*j,-32+j*28],col)
     }
     end();
     for(let i=0;i<9;i++)rect(d*(rw-5),rh*(i*.215-.9),d*28,9,col)
   }
   end()
 }
 function pennyFloor(b){
   const w=b.w,H=b.h*SY;
   rect(-w,-H,w*2,H*2,grad(0,-H,0,H,'#28244aaf','#793a6857','#241842cc'));
   tf(0,0,0,1,SY);
   let r=min(b.h*.58,w*.36);
   for(let s of sides){
    tf(0,0,0,s,1);
    for(let j=0;j<4;j++){
      let x=r*1.16+j*31,c=[orchid,robin,lemon,orchid][j];
      arc(x+46,-41,64+j*5,PI,PI*1.61,c+'66',9);
      ln(x+46-64-j*5,-41,x+46-64-j*5,r*.66,c+'66',9);
      ln(x+46-64-j*5,r*.66,x-161,r*1.07,c+'66',9);
      for(let n=0;n<3;n++)spark(x+91,151*n-130,21,c+'90',0,4,.43)
    }
    end()
   }
   dot(0,0,r,'#21113180','#71366288',24);
   tf(0,0);g.globalAlpha=.36;spark(0,0,r*.92,orchid,.15,13,.61,lemon,6);end();
   end()
 }
 function vaultFloor(b){
   let w=b.w,H=b.h*SY;
   rect(-w,-H,w*2,H*2,grad(-w,-H,w,H,'#3c222cb2','#9b4b4068','#412540ab'));
   tf(0,0,0,1,SY);
   for(let d of sides){
     for(let j=0;j<7;j++){
       let y=b.h*(j*.28-.88);
       stackOfPapers(w*d*.79,y,.4,d)
     }
   }
   tf(0,0);g.globalAlpha=.25;wheel(0,0,min(w,b.h)*.82,-.11,'#f7bb63');end();end()
 }
 function blockStamp(b){
   const w=b.w,H=b.h*SY,col=b.col;
   rect(-w,-H,w*2,H*2,grad(-w,-H,w,H,col+'2d','#26152e2e','#10153061'));
   tf(0,0,0,1,SY);
   if(b.kind==='rail'){
      for(let s of sides){
        for(let j=0;j<3;j++)ln(-w,s*(105+13*j),w,s*(105+13*j),j===0?'#21192a':'#e8b5666a',6);
        for(let j=-w;j<w;j+=90)poly([j,s*141,j+37,s*141,j+15,s*178,j-22,s*178],'#f6aa447d')
      }
   }
   if(b.kind==='tide'){
     for(let j=-4;j<=4;j++)for(let x=-6;x<=6;x++){
       let u=x*145+j%2*73,v=j*145;
       for(let r=1;r<4;r++)arc(u,v,24*r,PI,TAU,'#58dee04f',3)
     }
   }
   if(b.kind==='belt'){
     for(let j=-w;j<w;j+=119)for(let k=-b.h;k<b.h;k+=121){
        rect(j,k,110,112,'#1c233737',4,'#15172c68',3);
        for(let x of [12,96])for(let y of [11,97])dot(j+x,k+y,4,'#2418346f')
     }
   }
   const hash=[...b.name].reduce((h,c)=>((h*31+c.charCodeAt(0))>>>0),31);
   const rnd=seeded(hash),wires=hash%3;
   let largest=b.runs.slice().sort((a,d)=>(d[2]-d[0])*(d[3]-d[1])-(a[2]-a[0])*(a[3]-a[1]))[0];
   let [x,y,u,v]=largest,aw=u-x,ah=v-y,rad=min(aw*.35,ah*.35,225);
   for(let [x,y,u,v] of b.runs.slice(0,4)){
     const span=u-x,h=v-y;
     tf((x+u)/2,(y+v)/2,h>span?-.5*PI:0);
     let l=max(span,h)*.5-38,d=min(span,h)*.34;
     if(l>170&&d>69){
       for(let j of sides){
         ln(-l,d*j,l,d*j,'#e9e4c326',4);
         ln(-l,(d-11)*j,l,(d-11)*j,'#2018373d',8)
       }
       if(wires===1)for(let j=-l;j<l;j+=85)rect(j,-4,40,7,'#f7e7a337');
       if(wires===2)chevrons(l-49,0,47,min(113,d*1.72),'#fee0a52c',4)
     }
     end()
   }
   tf((x+u)/2,(y+v)/2,aw>ah?-.12:-1.43);
   g.globalAlpha=.15;register(rad,pale);
   sign(b.name.toUpperCase(),0,0,min(534,max(aw,ah)*.76),min(117,rad*.91),pale);end();
   if(b.kind==='street')for(let j=0;j<12;j++){
    let x=rnd()*w*2-w,y=rnd()*b.h*2-b.h;
    tf(x,y,rnd()*.34-.17);g.globalAlpha=.29;
    poly([-22,-14,22,-14,22,7,15,15,-22,15],pale,K,1);
    for(let k=0;k<4;k++)rect(-17,k*5-10,18+rnd()*12,3,K);
    end()
   }
   end()
 }
 function placeFloor(b){
   tf(0,0);
   switch(b.kind){
    case 'hound':raceFloor(b);break;
    case 'press':pressFloor(b);break;
    case 'hub':hubFloor(b);break;
    case 'shop':shopFloor(b);break;
    case 'arcade':pennyFloor(b);break;
    case 'secret':vaultFloor(b);break;
    default:blockStamp(b)
   }
   end()
 }
 function floodlight(x,y,s,c,a,t){
   const score=boss?.giant;
   const follow=score?score.fallen!==undefined?ease((t-score.fallen)*2):['howl','retool','charge'].includes(score.name)?sin(PI*clamp(score.u/score.length))**2:0:0;
   const tx=lerp(x+s*1012*sin(t*.57+a),boss?.x||0,follow),ty=lerp(y+1198+159*cos(t*1.04+a),(boss?.y||0)*SY,follow);
   poly([x-72,y-11,x+82,y+5,tx+173,ty,tx-170,ty],grad(x,y,tx,ty,c+'53',c+'12',c+'09'));
   oval(tx,ty,171,73,c+'08');ghost(x,y,c,183)
 }
 function blade(x,y,r,s,t){
   tf(x,y,t*s,r/111);
   for(let i=0;i<10;i++){
     g.rotate(PI/5);
     poly([-11,5,-31,93,3,90,16,68,18,7],i%2?'#7e73ba':'#9685bf',K,3)
   }
   dot(0,0,33,'#373354',K,4);dot(0,0,17,K);dot(0,0,9,robin);end()
 }
 function balconyLights(b,t,press){
   let w=b.w,H=b.h*SY;
   if(cam.y<H-360/cam.z-40)return;
   for(let s of sides){
     let band=w*.459,span=w*.312;
     tf(s*band,H+97);
     for(let d of sides){
       let x=d*(span-59);
       if(press){
         wheel(x,43,62,t*d*s*.84,'#e39640',false)
       }else{
         let i=floor(t*5+s+100)%3;
         let v=33+13*(i===0?0:i===1?1:2);
         ghost(x+48*(i-1),v,i===0?flame:i===1?lemon:robin,34)
       }
     }
     for(let i=-4;i<=4;i++){
       let q=(t*9+100-i*s)%9;
       if(q<2)dot(46*i,2,4,press?'#fff7c2':'#ffebd6')
     }
     end()
   }
 }
 function depotBelt(b,t){
   let y=b.h*SY+97;
   if(cam.y<y-360/cam.z-49)return;
   tf(0,y);
   g.save();g.beginPath();g.rect(-458,-32,916,89);g.clip();
   for(let i=0;i<6;i++){
     let u=1214-((t*91+194*i)%1164)-612;
     tf(u,11,-.12);
     inkbox(-61,-27,122,60,'#e0a477',3,4);
     for(let k=0;k<2;k++)ln(-55,20-k*5,56,20-k*5,'#724257',2);
     poly([-60,11,64,11,60,-30,-65,-30],pale,K,3);
     rect(-53,-24,40,30,'#314665');
     for(let i=0;i<4;i++)ln(-5,-20+7*i,45-i*3,-20+7*i,K,3);
     ln(-27,-28,-22,31,flame,6);end()
   }
   end();
   for(let d of sides){
     let x=d*496,v=-7+(floor(5*t+d+41)%3)*32;
     rect(x-13,v-7,26,14,lemon,3);ghost(x,v,lemon,29)
   }
   end()
 }
 function placeLife(b,t){
   const w=b.w,H=b.h*SY;
   tf(0,0);
   if(boss?.giant&&(b.kind==='hound'||b.kind==='press')){
     let cue=boss.giant,r=b.kind==='hound'?min(w*.32,b.h*.405):min(w*.49,b.h*.61),st=boss.stage;
     let c=st===1?robin:st===2?'#ffbc28':'#ffd2a4',rise=cue.name==='retool'?sin(PI*clamp(cue.u/cue.length)):0;
     tf(0,0,0,1,SY);
     // The derby seal and the press windows respond to tool changes.
     g.globalAlpha=.07+.12*rise+.035*cue.kick;
     for(let i=0;i<8;i++){
       let a=i*PI/4+t*(st===1?-.38:.23);
       arc(0,0,r*.983,a,a+.31,c,9);
       if(st>0)arc(0,0,r*.734,-a,-a+.17,c,7)
     }
     if(rise>0){
       dot(0,0,r,sun(0,0,r,c+'02',c+'89',c+'00'));
       for(let i=0;i<12;i++){
         tf(0,0,i*PI/6);poly([0,r*.62,-33,r,33,r],c);end()
       }
     }
     end()
   }
   if(b.kind==='hound'){
     balconyLights(b,t,false);
     for(let s of sides){
       const c=s===1?robin:orchid;
       for(let j=0;j<2;j++){
         let x=s*w*(.44+j*.35),y=ridge(b,x)-237+(j?52:0);
         if(j)ghost(x,y,c,123);
         else floodlight(x,y,s,boss?.stage===1?robin:boss?.stage===2?'#fff1a2':'#e7eeff',s*4.5,t)
       }
       for(let j=0;j<4;j++){
         let x=s*(257+j*214),y=ridge(b,x)-122,v=sin(t*6.4+j*2+s);
         if(v>.87)spark(x,y,33*(v-.85)*5,pale,PI/4+.4*v,4,.13)
       }
       for(let j of sides){
         let x=s*(w+92),y=j*H*.61;
         if(abs(cam.x-x)<640/cam.z+135&&abs(cam.y-y)<360/cam.z+165){
           tf(x,y,0,s,1);
           for(let i of sides){
             tf(55,i*72,0,1,.77);blade(0,0,49,i,t*2.2);end()
           }end()
         }
       }
       for(let a of sides){
         let r=(t*.28+(s===a?0:.5))%1;
         let x=(r-.5)*w*1.194,y=H*.777*a;
         ln(x*a,y,(x-74)*a,y,grad(x*a,y,(x-74)*a,y,s===1?'#ffa05858':'#40eaff76','#ffffff00'),5)
       }
     }
   }else if(b.kind==='press'){
     balconyLights(b,t,true);
     for(let s of sides){
       let x=s*w*.301,y=-H-109;
       tf(x,y);
       poly([-119,-81,60,-81,417*s,H*1.93,57*s,H*1.95],grad(0,-81,0,H*1.95,'#ffbc5551','#ff746c05'));
       end();
       const note=boss?.giant?.name==='crown'?boss.giant.kick:0;
       ghost(x,y,boss?.stage===1?robin:'#ff9829',132+sin(t*2)*29+115*note);
       x=s*(w+41);
       for(let j of sides){
         let y=j*H*.59;
         if(abs(cam.x-x)>640/cam.z+230||abs(cam.y-y)>360/cam.z+238)continue;
         tf(x,y,0,s,1);
         wheel(97,153*j,66,t*s*j,'#dab05d',false);
         let v=40-(t*89)%40;
         for(let i=-2;i<=1;i++)rect(-26,v+34*i,74,2,'#610c2269');
         // Paper strips winding across two exposed rollers.
         for(let i of sides){
           oval(111,77*i,6,14,'#aa5264');
           tf(111,77*i,0,.56,1);g.rotate(t*4*i);ln(0,-10,0,10,K,3);end()
         }
         end()
       }
     }
   }else if(b.kind==='hub'||b.kind==='shop'||b.kind==='arcade'||b.kind==='secret'){
     if(b.kind==='hub')depotBelt(b,t);
     for(let s of sides){
       let x=s*w*.59,y=ridge(b,x),a=min(1.15,w/598);
       if(b.kind==='hub'){
         let flash=max(.17,sin(t*4+s)*.5+.5);
         tf(x-s*82,y-108,0,s*.81,.81);
         ghost(0,-297,'#ff3241',32+flash*47);
         for(let i=0;i<3;i++){
           let r=(t*.64+i/3)%1;
           for(let sign of sides)arc(0,-296,26+r*119,(sign>0?0:PI)-.6,(sign>0?0:PI)+.6,'rgba(128,249,255,'+(.42*(1-r))+')',3)
         }
         end()
         let c=s>0?lemon:robin;
         tf(x,y+12,0,a);
         for(let j of sides)for(let i=0;i<4;i++)if((floor(t*8)+i)%4===0)ghost(j*132,-190+13*i,c,19);
         for(let i=0;i<2;i++){
           let r=.5+.5*cos(t*7.01);
           dot(143*s,-41-i*90,16+6*r,null,c+'7f',2.7)
         }
         end()
       }else if(b.kind==='arcade'){
         for(let i=-1;i<=1;i++){
           const u=x+s*i*155*a,v=y+18*((i+1)%2);
           tf(u,v,0,s*a,a);let q=(t*.85+i*.317+2)%1;
           rect(-48,-190+q*66,96,3,'#fef7ff68');
           if(q>.73)ghost(0,-220,robin,45);end()
         }
       }else if(b.kind==='shop'){
         tf(x,y+12,0,a);
         for(let j of sides){
           let r=sin(t*2+s+j);
           if(r>0)spark(j*127,-181,27*r,pale,t*2,4,.13)
         }
         end()
       }else{
         let a=t*.27+s;
         dot(s*w*.63,-H+sin(a)*14,112,sun(s*w*.63,-H,112,'#ffcf3047','#ffcf3000'))
       }
     }
   }else if(b.kind==='rail'){
     for(let s of sides){
       let r=(t*1.23)%1,u=w-68;
       ln(-w,77*s,w,77*s,'#ffb75a2e',4);
       rect(s*(2*u*r-u)-66,77*s-2,132,4,'#fffaad59')
     }
   }
   end()
 }
 return {placeBackdrop,placeFloor,placeLife};
})();




