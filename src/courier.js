// Each unlisted address has its own activity in the city. The blue ink in
// the magazine is the only currency. No second experience or quest bar.
const residents={
 1:{x:212,y:-282,cost:2,number:11,name:'NOI',shop:'ALTERATIONS',color:'#ff6864',reply:'I double-stitched the lining. Try it now.',result:'Coat blocks one hit',epilogue:'Noi leaves your coat out on the peg.'},
 5:{x:123,y:-419,cost:2,number:24,name:'LEK',shop:'NIGHT TRAM',color:'#15dfe4',reply:'I’ll see you on the tracks. You’re safe.',result:'Safe crossing at Third Rail',epilogue:'Lek rings twice on his way past.'},
 6:{x:-180,y:-479,cost:3,number:36,name:'DAO',shop:'CLOCK REPAIR',color:'#ffbd40',reply:'Set your watch back half a second.',result:'Incoming shots slow down near you',epilogue:'Dao opens ten minutes early, as usual.'}
};
const postHere=()=>residents[room],delivered=id=>flags.has('post'+id);
let courierNote=null,postedAt=-20,postalRoom=-1,mailTimed=0;
function courierReset(){courierNote=null;postedAt=-20;postalRoom=-1;mailTimed=0}
function courierArrive(to,from){
 courierNote=null;
 if(to===4&&delivered(5))courierNote={at:t+.94,s:'LEK   /   THE TRACK IS CLEAR',c:cyan,d:2.6};
 if(to===0&&from===-1)mailTimed=0
}
function courierCleared(id){
 if(residents[id])mailTimed=t+3.2
}
function courierStep(dt){
 if(courierNote&&t>courierNote.at+courierNote.d)courierNote=null;
}
function courierPace(b){
 if(!delivered(6))return 1;
 return .64+.36*clamp((dist(p,b)-110)/58)
}
function courierUse(){
 if(mode!=='play')return false;
 if(takeGun())return true;
 const a=postHere();
 if(!a||!cleared.has(room)||dist(a,p)>136||delivered(room))return counterInteract();
 if(p.stock<a.cost){
   courierNote={at:t,s:props.some(b=>b.type==='barrel'&&b.hp>0)?'SHOOT A RED BARREL FOR INK':'TRADE A SPARE GUN AT A SHOP FOR INK',c:yellow,d:2.2};fx('select');return true
 }
 flags.add('post'+room);p.stock-=a.cost;
 if(room===1)p.guard=true;
 postedAt=t;postalRoom=room;courierNote={at:t+.36,s:a.name+'    /    '+a.result.toUpperCase(),c:yellow,d:3.4,quote:a.reply};
 ring(a,cyan,171,.63);fx('stamp');rumble(3);return true
}
function folded(x,y,s,color,ang=-.13){
 tf(x,y,ang,s);
 rect(-18,-12,36,24,color,1.4,black,2.8);
 poly([-17,11,0,-3,17,11],null,black,1.4,false);
 poly([-17,-10,0,3,17,-10],color,black,2.1,false);dot(0,3,3.2,red,black,1);end()
}
// Print a shophouse upward in two offset layers. Its tenant opens the
// shutters when the letter lands. No collision is added after combat.
function houseFace(a,progress,age){
 let c=a.color;
 tf(0,0);
 rect(-107,-267*progress,226,267*progress+4,'#fff');g.clip();
 poly([-82,0,64,0,102,-12,102,-182,63,-192,-82,-181],black,black,6);
 rect(-81,-183,143,182,'#ffe0a0',0,black,4);
 poly([62,-178,101,-185,101,-10,62,-1],'#8a3a3b',black,4);
 for(let k=0;k<10;k++)ln(66,-20-k*16,99,-29-k*16,'#b15649',2);
 for(let i=0;i<3;i++){
   let x=i*43-53;
   rect(x-16,-154,33,54,'#26304b',8,black,3);
   rect(x-12,-151,24,46,i%2?'#ffb62c':'#ffe486',7);
   ln(x-14,-131,x+14,-131,black,3);ln(x,-153,x,-104,black,2);
   ln(x-14,-103,x+16,-103,'#884239',4);
 }
 rect(-85,-99,151,6,c,0,black,2);
 poly([-97,-166,65,-166,109,-179,54,-206,-44,-206],c,black,5);
 for(let i=0;i<12;i++){let x=-89+i*13;ln(x,-169,x*.61+11,-203,black,2)}
 ln(-91,-171,65,-171,paper,3);
 rect(-55,-199,95,31,black,3);block(a.shop,-8,-184,17,paper,'center',.94);
 if(a===residents[6]){
   dot(-5,-217,25,paper,black,5);
   for(let k=0;k<12;k++)dot(-5+sin(k*PI/6)*20,-217+cos(k*PI/6)*20,1.3,ink);
   ln(-5,-217,-5+sin(t*.38)*17,-217-cos(t*.38)*17,red,3);
   ln(-5,-217,-18,-222,black,3)
 }else{
   ln(39,-203,39,-236,black,4);poly([39,-235,72,-233+sin(t*4)*3,63,-225,76,-218,39,-219],c,black,2.4)
 }
 rect(-72,-81,120,80,'#4c1930',1,black,3);
 rect(-67,-77,110,69,'#ff9a38',1);
 let k=ease((age-.32)/.48);
 for(let q of [-1,1]){
   let x=-12+(q<0?-55:55*k);
   rect(x,-78,55*(1-k),73,'#372537',0,black,2);
   for(let v=0;v<6;v++)ln(x,-11-v*11,x+55*(1-k),-11-v*11,'#342034',2)
 }
 // Locals are a calico, a tram conductor with spectacles, and a horned owl.
 tf(-13,-27+27*(1-k)+sin(time*3)*1.5);
 let ch=a===residents[1]?'#e56b3d':a===residents[5]?'#a69dc8':'#7d5b41';
 oval(0,8,18,21,c,black,3);
 for(let i of [-1,1]){
   poly([i*19,-18,i*20,-37,i*6,-29],ch,black,3);
   if(i>0){ln(14,10,29,-6+sin(time*6)*4,black,11);dot(29,-6+sin(time*6)*4,6,paper,black,2)}
 }
 oval(0,-14,21,19,ch,black,3);
 for(let i of [-1,1]){dot(i*8,-15,8,paper,black,1.8);oval(i*8,-15,2.5,Math.sin(time*2)> .983?.3:4,black)}
 poly([-4,-8,4,-8,0,-2],yellow,black,1.5);
 if(a===residents[5]){rect(-23,-37,46,10,cyan,4,black,2.6);rect(-21,-29,42,4,black);dot(0,-32,3,yellow)}
 end();
 rect(-75,-14,126,15,c,0,black,3);
 for(let j=0;j<9;j++){
  let x=j*17-86;
  poly([x+7,-96,x+24,-96,x+17,-73,x,-73],j%2?c:paper,black,1.8);
  oval(x+9,-73,8,4,j%2?c:paper,black,1.5)
 }
 for(let i of [-74,51]){ln(i,-71,i,-45,black,3);oval(i,-46,8,14,'#ff4f37',black,2);ln(i,-48,i,-43,yellow,8)}
 end()
}
function courierPaint(){
 if(delivered(6)&&bullets.length&&bullets.some(b=>dist(b,p)<170)){
    tf(p.x,p.y*SY-18,0,1,SY);
    arc(0,0,148,0,TAU,'#ffe08c55',2);
    for(let i=0;i<12;i++){g.rotate(PI/6);ln(0,142,0,149,'#ffe08caa',3)}
    end()
 }
 if(room===4&&delivered(5)){
   for(let x=-806;x<=806;x+=162){ln(x,-39,x+70,-39,'#65fafb9a',3);ln(x,42,x+70,42,'#65fafb9a',3)}
 }
 let a=postHere();if(!a)return;
 let ready=cleared.has(room),printed=delivered(room),age=postalRoom===room?t-postedAt:5;
 tf(a.x,a.y*SY);
 if(!ready){
   // Keep the letter visible as a floor inlay under combat tells.
   g.globalAlpha=.44;oval(0,0,58,31,'#502738',paper,2.6);folded(0,-2,1.46,paper);end();return
 }
 let close=dist(a,p)<=136;
 if(printed){
   shadow(0,0,125,26,.8);
   tf(0,0);if(p.y<a.y&&p.y>a.y-414&&abs(p.x-a.x)<142)g.globalAlpha=.37;
   houseFace(a,ease((age-.10)/.91),age);end();
   if(age<1.53){
     for(let i=0;i<14;i++){
       let l=clamp(age*.94-i*.031),x=sin(i*4.27)*112;
       tf(x+16*sin(l*8+i),-43-190*l-68*sin(PI*l),i+l*6);
       g.globalAlpha=sin(PI*l);rect(-16,-10,32,20,i%3?paper:a.color,0,black,2);ln(-10,-5,6,-5,black,2);ln(-10,0,11,0,black,2);end()
     }
   }
 }else{
  oval(0,0,91,46,'#09253c99',close?cyan:'#f7dcaf',3);
  tf(0,0,0,1,.5);g.setLineDash([11,9]);g.lineDashOffset=-t*34;dot(0,0,101+sin(t*5)*4,null,close?cyan:'#ffe788aa',3);end()
 }
 tf(printed?71:0,printed?9:0,0,printed?.72:1);
 shadow(0,3,50,12,.58);
 rect(-29,-13,58,15,black,4);rect(-23,-78,46,68,'#ed293b',5,black,4);
 rect(9,-72,11,61,'#861b36',1);ln(-17,-70,-17,-15,'#ff9676',3);
 oval(0,-80,25,15,'#fc423c',black,3);rect(-30,-81,60,9,'#ee403b',3,black,3);
 rect(-15,-66,30,9,black,2);rect(-12,-52,24,27,paper,1,black,2);block(String(a.number),0,-39,20,black);
 if(!printed){folded(0,-112+sin(t*5)*6,1.25,yellow);badge(a.name+'  /  '+a.shop,0,-157,paper,21)}
 end();end()
}
function courierOverlay(){
 let item=nearbyGun(),a=postHere(),near=a&&cleared.has(room)&&!delivered(room)&&dist(p,a)<=136;
 if(item||near){
    let key=padUI()?'X':mobile()?'TAP':'F',s=item?'TAKE '+guns[item.id].name.toUpperCase():'DELIVER TO '+a.name+'   /   '+a.cost+' INK';
    if(!item&&p.stock<a.cost)s='NEED '+(a.cost-p.stock)+' MORE INK';
    if(item&&item.pair)badge('PICK ONE     /     '+guns[item.id].note.toUpperCase(),640,487,paper,19);
    let hit=hitButton('deliver',640,545,384,63,courierUse,false);
    tf(640,545,-.042);slash(0,0,369,52,black);
    slash(-143,0,61,36,hit?cyan:yellow);block(key,-143,0,23,black,'center',1.19);
    block(s,30,0,27,hit?yellow:paper,'center',1.15);end()
 }else if(a&&cleared.has(room)&&!delivered(room)){
    let dx=(a.x-cam.x)*cam.z,dy=(a.y*SY-54-cam.y)*cam.z;
    if(abs(dx)>567||abs(dy)>268){
      let f=min(546/abs(dx),236/abs(dy));
      folded(640+dx*f,370+dy*f,1.05+.064*sin(t*6),yellow)
    }
    if(t<mailTimed&&opening<=0)badge('RED LETTERBOX    /    '+a.name+'    /    '+a.cost+' INK',640,581,yellow,23)
 }
 if(!near&&!item&&room===1&&roomTime>1.65&&!cleared.has(1)&&roomTime<9){
   const key=mobile()?'LIFT':padUI()?'L2':'Q',alt=mobile()?'INK':padUI()?'R2':'E'
   const note=stolen>0?alt+'    /    FIRE ALL INK':key+'    /    CATCH INCOMING SHOTS'
   if(stolen===0||firedBack===0)badge(note,640,641,yellow,20)
 }else if(room===7&&drops.length&&!item&&cleared.has(room)){
   badge('PICK ONE    /    '+drops.map(x=>guns[x.id].name.toUpperCase()).join('   OR   '),640,580,paper,23)
 }
 if(courierNote&&t>=courierNote.at&&t<courierNote.at+courierNote.d){
   let q=courierNote;
   tf(640,(q.quote?526:131)-(1-ease((t-q.at)*7))*42,-.024);
   let w=max(300,q.s.length*12+18);slash(0,0,w,39,black);block(q.s,0,0,22,q.c,'center',1.13);
   if(q.quote){slash(0,37,516,39,paper);label('“'+q.quote+'”',0,37,18,black)}end()
 }
}
function morningEdition(){
 let complete=plates===3 && [1,5,6].every(delivered);
 vista(complete?'morning':'cut');
 const district=plates===3?'BOTH DISTRICTS IN PRINT':plates===1?'EAST END CUT':'WEST END CUT';
 tf(-810*(1-ease(mt*2.2)),0,-.026);
 poly([0,20,655,20,600,84,628,94,548,183,-20,194],black);
 comic(complete?'MORNING':'LAST EDITION',complete?259:289,94,complete?116:93,paper,-.035,1.2);
 slash(241,183,455,41,yellow,-.02);block(district,241,183,29,black,'center',1.24);
 let j=0;
 for(let id of [1,5,6]){
  let a=residents[id],kept=delivered(id);
  tf(-598*(1-ease((mt-.24-.14*j)*3)),253+j*53,.012);
  slash(236,0,524,46,black,-.01);folded(43,0,.72,kept?yellow:'#938796');
  label(kept?a.epilogue:'No forwarding address for '+a.name[0]+a.name.slice(1).toLowerCase()+'.',73,-1,18,kept?paper:'#e2d6ba','left');end();j++
 }
 end();
 tabButton('again','NEW RUN',254,517,302,73,begin,true);
 tabButton('quit','TITLE',209,621,215,57,titleScreen)
}
