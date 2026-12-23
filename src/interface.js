function hitButton(key,x,y,w,h,action,focus=true){
 const on=input==='mouse'&&abs(mouse.x-x)<w/2&&abs(mouse.y-y)<h/2;
 if(on)hover=key;
 let index=buttons.filter(b=>b.focus).length;
 buttons.push({key,x,y,w,h,action,focus});
 return on||input!=='mouse'&&focus&&index===cursor
}
function icon(n,x,y,r,c){
 tf(x,y,0,r/16);if(n==='pause'){rect(-9,-10,6,20,c,1);rect(3,-10,6,20,c,1)}
 else if(n==='sound'){
  poly([-13,-5,-7,-5,0,-12,0,12,-7,5,-13,5],c);
  if(mute){ln(5,-4,13,4,c,2.3);ln(13,-4,5,4,c,2.3)}
  else{arc(0,0,7,-.9,.9,c,2);arc(0,0,12,-.9,.9,c,2)}
 }else if(n==='full')for(let j=0;j<4;j++){g.rotate(PI/2);poly([5,-11,11,-11,11,-5],null,c,2.6,false)}
 else if(n==='close'){ln(-8,-8,8,8,c,2.6);ln(-8,8,8,-8,c,2.6)}
 else if(n==='bolt'||n==='chain')poly([4,-14,-10,2,-1,2,-5,15,11,-3,2,-3,7,-14],c);
 else if(n==='blast')for(let j of [-1,0,1]){tf(0,10,j*.47);rect(-2,-20,4,14,c,2);dot(0,-24,2.3,c);end()}
 else if(n==='dash'){arc(0,0,10,.4,PI*1.91,c,2.3);poly([6,-7,14,-6,11,1],c)}
 else if(n==='heart'){rect(-12,-4,24,8,c,1);rect(-4,-12,8,24,c,1)}
 else if(n==='guard'){poly([0,-14,11,-9,10,5,0,14,-10,5,-11,-9],null,c,2);ln(0,-11,0,11,c,1.8)}
 else if(n==='speed'||n==='twin')for(let a of [-5,5])poly([-11,6+a,0,-3+a,11,6+a],null,c,4,false)
 else if(n==='bomb'){dot(0,0,9,c);for(let l=0;l<8;l++){g.rotate(PI/4);ln(0,8,0,14,c,2)}}
 else spark(0,0,15,c,0,8,.41);
 end()
}
let newsprint;
function mast(){
 newsprint=stamp(1280,720,()=>{g.drawImage(img.paper,0,0,1280,720);rect(0,0,W,H,'#100e20e8');dots(0,0,1280,720,'#0809146b',9,2)})
}
const padUI=()=>input==='pad',mobile=()=>input==='touch';
function comic(n,x,y,h,c=paper,r=-.09,z=1.2,bg=black){
 tf(x,y,r);g.font='700 '+h+'px SeaDisplay,sans-serif';let w=g.measureText(n).width*z;
 tf(0,0,0,z,1);g.textBaseline='middle';g.textAlign='center';g.strokeStyle=bg;g.lineWidth=h*.17;g.lineJoin='round';g.strokeText(n,1,h*.082);g.fillStyle=c;g.fillText(n,0,h*.045);end();end();return w
}
function tabButton(key,s,x,y,w,h,fn,hero=false,ang=-.066){
 let hot=hitButton(key,x,y,w,h,fn);
 tf(x+(hot?10:0),y,ang,hot?1.055:1);
 let a=w/2,b=h/2,fill=hot?yellow:hero?paper:black,c=hot||hero?black:paper;
 poly([-a+9,-b-1,a+12,-b+4,a-4,b+6,-a-7,b+1],black);
 poly([-a+2,-b-4,a-2,-b+1,a-13,b-1,-a-4,b-4],fill,hot?black:paper,hero?3:1.8);
 if(hero||hot){poly([-a-14,-7,-a+14,-15,-a+23,1,-a+7,15,-a-16,11,-a-7,2],red);poly([-a+1,-5,-a+12,0,-a+1,6],paper)}
 g.font='700 '+h*.79+'px SeaDisplay,sans-serif';let fit=Math.min(1.24,(w-58)/Math.max(1,g.measureText(s).width));block(s,2,-2,h*.79,c,'center',fit);
 if(hot){let k=a+10+sin(time*9)*5;poly([k+24,-11,k+18,1,k+36,5,k-4,11,k+6,1,k-6,-5],cyan,black,2)}
 end()
}
function roundButton(n,x,y,fn,focus=false){
 let a=hitButton(n,x,y,46,46,fn,focus);tf(x,y,-.1);
 poly([-21,-17,23,-21,18,18,-21,21],a?yellow:black,paper,2);
 icon(n,0,0,14,a?black:paper);end()
}
function vista(n){
 let z=1.028+.008*sin(time*1.6);
 tf(640,360,0,z);g.drawImage(img[n],-640,-360,W,H);end()
}
function title(){
 vista('title');
 for(let j=0;j<11;j++){
   let k=(time*1.5+j*1.47)%2,h=361+12*j;
   if(k<1){g.globalAlpha=sin(k*PI)*.55;ln(0,h,100+235*k,h-22-31*k,j%3?black:paper,1.8)}
 }
 g.globalAlpha=1;
 tf(328,387,-.116);slash(0,0,219,37,black);block('MIDNIGHT EDITION',0,-1,22,yellow,'center',1.18);end();
 tabButton('start','RUN THE PRESS',259,478,339,78,prologue,true,-.13);
 tabButton('moves','HOW TO PLAY',228,577,262,56,help,false,-.09);
 tabButton('route','GUN RACK',206,645,214,49,()=>{change('atlas')},false,-.065);
 tabButton('credits','CREDITS',1105,641,192,48,()=>showCredits(),false,-.065);
 roundButton('sound',1172,48,toggleSound);roundButton('full',1226,48,full)
}
function prologue(){change('intro');fx('zip')}
function intro(){
 // The last five seconds on the clock tower keep repeating.
 const quiet=typeof reducedMotion!=='undefined'&&reducedMotion;
 const cycle=quiet?1:mt%5.6, rewind=ease((cycle-5.05)/.51), beat=min(5,floor(cycle)+ease((cycle%1)*12))-5*rewind;
 const z=quiet?1:1.021+.0036*beat;
 tf(640,360,0,z);g.drawImage(img.vanish,-640,-360,W,H);
 tf(-640,-360);
 const m=1.034, cx=640+(514-640)/m,cy=360+(135-360)/m;
 tf(cx,cy,-.045,.84,1);const sweep=(beat-5)*TAU/60;
 ln(0,3,16*sin(sweep),-16*cos(sweep),'#953332',1.8);dot(0,0,1.9,'#2b1114');
 end();end();end();
 let slide=quiet?0:1-ease(mt*4.5);
 tf(220-540*slide,78,-.065);
 slash(-17,8,492,82,red,0,24);slash(-9,-1,492,82,black,0,24);
 block('READ ALL ABOUT IT',5,-3,58,yellow,'center',1.16);end();
 tf(-820*(quiet?0:1-ease((mt-.06)*4.4)),0);
 poly([-5,515,763,477,729,510,794,501,719,720,-5,720],black);
 ln(43,526,120,522,red,5);
 label('Every day is like that Bill Murray movie where he',43,557,25,paper,'left');
 label('wakes up and replays the same day...',43,591,25,paper,'left');
 label('The city is trapped in purgatory.',43,644,25,paper,'left');
 label('I deliver the news, but nothing changes...',43,678,25,yellow,'left');
 end();
 tabButton('go','LET’S GO',1065,609,282,68,begin,true,-.13)
}
function inkHud(){
 let X=640+(p.x-cam.x)*cam.z,Y=370+(p.y*SY-cam.y-26)*cam.z;
 if(X<315&&Y<125)g.globalAlpha=.33;
 tf(142,51,-.043);
 poly([-143,-56,166,-40,132,-8,154,4,96,34,-165,29],black,paper,2.5);
 poly([-124,-38,-56,-38,-70,33,-152,48],red,black,3);
 if(runner==='rabbit')sprite('hero1x0',-99,2,114,.5,.49);else merchantSprite(runner,-99,37,76);
 for(let i=0;i<7;i++){
   let x=-47+i*25;
   poly([x+5,-24,x+26,-25,x+18,-5,x-2,-5],i<p.hp?red:'#422937',paper,1.75)
 }
 for(let i=0;i<6;i++){let x=-42+i*21;rect(x,4,16,11,i<p.stock?cyan:'#242735',1,i<p.stock?paper:'#757891',1.3)}
 block('INK',101,10,15,paper,'center',1.3);
 ln(-45,23,91,23,'#48344d',4);ln(-45,23,-45+p.charge*1.36,23,yellow,4);
 if(p.guard)spark(127,1,14,cyan,.27,6,.6,black,2);
 end();g.globalAlpha=1;
 if(boss&&boss.hp>0){
   tf(625,38,-.012);slash(0,0,503,52,black,0,17);
   block(room===7?'PAPER HOUND':'THE EDITOR',-211,-7,26,paper,'left',1.3);
   block(boss.phase===2?'PRINT':boss.phase===1?'LIFT':room===7?'K-9':'FINAL EDITION',207,-5,19,boss.phase===1?cyan:yellow,'right',1.15);
   rect(-213,10,426,7,'#574152');rect(-213,10,426*clamp(boss.hp/boss.max),7,boss.phase===1?cyan:red);end()
 }
 if(Y<136&&X>974)g.globalAlpha=.34;
 let mm=hitButton('map',1055,52,152,82,atlas,false);
 tf(1056,50,-.044);slash(0,0,164,76,black,0,9);
 for(let i=0;i<2;i++){let ok=plates&(1<<i),c=i?pink:cyan;
  tf(-52+i*38,0,i?.069:-.1);rect(-15,-22,30,44,ok?c:'#22202c',1,c,2);block(i?'E':'W',0,1,27,ok?black:c);end()}
 block('MAP',36,-7,25,mm?yellow:paper,'center',1.25);small(mobile()?'TAP':padUI()?'Y':'TAB',35,15,12,yellow);end();
 roundButton('pause',1220,44,pause);g.globalAlpha=1
}
function hud(){
 edgeThreats();inkHud();gunHUD();counterOverlay();courierOverlay();
 if(mobile())hitButton("guns",1125,669,298,81,()=>switchGun(1),false);
 if(mobile())touchPads();
 else{
   tf(0,0,-.018);poly([0,663,294,663,267,705,-3,710],black);
   for(let i=0;i<2;i++){let x=36+i*115,c=(i?rt:lt)?yellow:paper;
    slash(x,684,40,26,c,-.06,5);block(padUI()?(i?'R2':'L2'):(i?'E':'Q'),x,685,20,ink);
    block(i?'PRINT':'LIFT',x+24,685,23,(i?rt:lt)?yellow:paper,'left',1.15)}
   end();
   if(p.charge>=100)badge((padUI()?'L2 + R2':'Q + E')+'   WIPE',356,680,yellow,22);
   if(p.cool>0){tf(projectX(p.x),projectY(p.y*SY)+3,0,1,.53);
     arc(0,0,34,.4,PI-.4,black,6);arc(0,0,34,.4,.4+(PI-.8)*clamp(1-p.cool/(got('quick')?.43:.82)),cyan,4);end()}
 }
 if(dock&&t-dock.at<2.1){
   let c=dock.kind==='plate'?island.col:yellow;
   let str=dock.kind==='plate'?(plates===3?'BOTH PLATES':(plates===1?'WEST':'EAST')+' PLATE'):guns[dock.id].name.toUpperCase();
   tf(640,612,-.09);slash(0,0,330,59,c);comic(str,0,0,51,paper,0,1.29);end()
 }else if(opening>0&&room!==0){
   g.globalAlpha=clamp(opening*3);tf(640,641+(1-ease((1.3-opening)*4))*130,-.053);slash(0,6,350,50,island.col);comic(island.name.toUpperCase(),0,0,52,paper,0,1.24);end();g.globalAlpha=1
 }else if(room===0&&!mobile()&&trail.length===1&&roomTime<8)badge(padUI()?'LEFT STICK   /   MOVE        RIGHT STICK   /   FIRE':'WASD   /   MOVE        MOUSE   /   FIRE        SPACE   /   DASH',640,681,paper,18);
 if(island.plate){
   if(!(plates&island.bit)){
     let [x,y]=island.plate,dx=x-p.x,dy=(y-p.y)*SY;
     if(abs(x-cam.x)>562||abs(y*SY-cam.y)>269){
       let a=Math.atan2(dy,dx);tf(640+cos(a)*413,360+sin(a)*227,a);
       poly([-14,-15,17,0,-14,15,-6,0],island.bit===1?cyan:pink,black,3);end()
     }
   }
 }
 // Aiming reticle. Reflecting shots have a white hot core.
 if(!hover&&input==='mouse'){
   tf(mouse.x,mouse.y,t*.63);
   for(let i=0;i<4;i++){g.rotate(PI*.5);ln(0,-8,0,-20,black,5);ln(0,-9,0,-19,lt?cyan:rt?yellow:paper,2.1)}
   dot(0,0,2,paper,black,1);end()
 }
 if(sceneShift>.1){
   let u=clamp((.29-sceneShift)/.19);
   poly([0,0,1290-W*u,0,1020-W*u,720,0,720],black);
   ln(1290-W*u,0,1020-W*u,720,island.col,15)
 }
}
function guide(){
 g.drawImage(newsprint,0,0);poly([0,0,606,0,352,720,0,720],cyan);
 tf(238,342,-.16);sprite('hero1x4',0,-41,540,.5,.5);sprite('weapon',92,3,112,.38,.75);end();
 comic('MOVES',253,542,126,yellow,-.11,1.38);
 roundButton('close',1225,46,back);
 let rows=[['MOVE','WASD','Left stick'],['FIRE','Hold click','Right stick'],['DASH','Space','A / LB'],['LIFT','Q / right click','LT / L2'],['PRINT','E / middle click','RT / R2'],['WIPE','Q + E','Both triggers'],['GUN','R / Wheel','RB / R1'],['USE','F','X / Square'],['MAP','Tab','Y / Triangle']];
 tf(838,228,-.037);
 for(let [j,[n,a,b]] of rows.entries()){
   let y=j*43-173;slash(0,y,608,39,j===3?cyan:j===4?yellow:paper);
   block(n,-263,y,29,black,'left',1.25);label(a,-105,y,18,black,'left');label(b,128,y,18,black,'left')
 }
 end();
 let lines=mobile()?['Drag left to move and right to fire. Tap a gun to switch.','Lift steals ink. Ink fires it back or prints a bridge.','Tap a red letterbox prompt to restore an address.']:['Lift catches shots and strips shields. Print breaks armor.','Keep some ink for bridges and red letterboxes.','F to deliver, shop or take a gun. Clear a room to move on.'];
 lines.forEach((s,j)=>label(s,513,466+j*34,20,j===1?yellow:paper,'left'));
 tabButton('go',previous==='title'?'START':'BACK',964,627,247,66,previous==='title'?prologue:back,true)
}
function overlay(){
 if(mode==='pause'){
   world();rect(0,0,W,H,'#0c071c89');poly([0,0,619,0,436,720,0,720],black);
   dots(0,39,413,681,'#29233c',11,2);
   comic('HOLD IT!',266,140,121,paper,-.14,1.3);
   tabButton('resume','RESUME',237,300,316,72,resume,true);
   tabButton('help','MOVES',226,404,272,62,help);
   tabButton('effects',reducedMotion?'FX  /  LOW':'FX  /  FULL',204,488,243,55,toggleImpact);
   tabButton('quit','TITLE',181,562,212,52,titleScreen);
   roundButton('sound',126,650,toggleSound,true);roundButton('full',206,646,full,true);return
 }
 if(mode==='win'){morningEdition();return}
 world();rect(0,0,W,H,'#1d0c24c6');poly([0,0,593,0,251,720,0,720],red);
 sprite('snap',916,369,411,.5,.5,-1);
 slash(379,134,816,147,paper,-.13);comic('PULPED!',369,128,115,paper,-.13,1.18);
 tf(312,248,-.09);slash(0,0,577,45,black);block('THE PRESS ROLLS ON',0,0,29,paper,'center',1.18);end();
 tabButton('again','RETRY',254,517,302,73,begin,true);
 tabButton('quit','TITLE',209,621,215,57,titleScreen)
}
