// A full-room establishing shot, page tear, screen print, then match back to the arena.
let duelAt=0, openingCam;
function startDuel(){
 change('duel');duelAt=0;openingCam={...cam};fx(boss.k==='q'?'dogIntro':'pressIntro')
}
function skipDuel(){
 if(mode!=='duel')return;
 if(duelAt<3.5)fx('fight');
 cam=follow();boss.age=.56;boss.hit=0;p.inv=1.68;opening=0;keys.clear();change('play');mouse.held=false
}
function duelTick(dt){
 let old=duelAt;duelAt+=dt;
 if(old<1.02&&duelAt>=1.02){fx('bossHit');rumble(5)}
 if(old<3.5&&duelAt>=3.5)fx('fight');
 if(duelAt>=4.1){skipDuel();return}
 let u=ease(duelAt/.76),v=ease((duelAt-3.24)/.83),a=follow();
 cam.x=lerp(lerp(openingCam.x,0,u),a.x,v);
 cam.y=lerp(lerp(openingCam.y,-105,u),a.y,v);
 cam.z=lerp(lerp(openingCam.z,.332,u),a.z,v);
 boss.age=duelAt;boss.giant.stomp=0;
}
function duelPanel(){
 const d=duelAt,dog=boss.k==='q',c=dog?yellow:'#ff335b',pale=dog?pink:yellow;
 world();
 let bars=min(53,d*136,clamp((4.10-d)*2)*53);
 rect(0,0,W,bars,black);rect(0,H-bars,W,bars,black);
 if(d>.70&&d<3.68){
   let l=lerp(-1830,-345,ease((d-.7)/.31))+1750*clamp((d-3.19)/.47)**2;
   let r=lerp(-410,1281,ease((d-.7)/.33));
   tf(0,0);poly([l,0,r+368,0,r,H,l-370,H],c);
   g.clip();
   let z=1.06+clamp((d-1.01)/2.33)*.108+.22*(1-ease((d-.74)/.43));
   tf(829,281,0,z);g.drawImage(img[dog?'dog':'editor'],-829,-281,W,H);end();
   g.globalAlpha=.58;
   for(let j=0;j<34;j++){
     let a=j*2.39996,w=34+64*(1+cos(j)),r=294+(d*529+j*71)%640;
     let x=828+r*cos(a),y=258+r*sin(a)*.81;
     ln(x,y,x+w*cos(a),y+w*sin(a)*.81,j%2?paper:c,1+j%3)
   }
   g.globalAlpha=1;
   let offset=860*(1-ease((d-1.025)/.32))+980*clamp((d-3.06)/.44)**3;
   tf(-offset,0);
   poly([-33,419,733,307,523,388,779,350,541,465,614,485,285,720,-50,720],black);
   tf(103,564,-.135);dots(-156,-73,397,251,'#5a3948',8,2.3);end();
   tf(246,406,-.118);
   slash(0,0,327,42,pale,0,10);block(dog?'Nº 01    /    DOG TRACK':'Nº 02    /    STOP PRESS',0,0,26,black,'center',1.32);
   end();
   comic(dog?'PAPER':'THE',dog?222:172,488,126,paper,-.124,1.58);
   comic(dog?'HOUND':'EDITOR',dog?311:334,598,171,c,-.124,dog?1.43:1.36);
   end();
   for(let i=0;i<48;i++){
     let k=(d*382+i*359)%1620;
     let x=1430-k,y=(i*83+k*.25)%840-40;
     tf(x,y,k*.02+i,1,cos(k*.017)+.26);rect(-13,-5,26,10,i%5===0?c:paper,0,black,1);end()
   }
   end();
   if(d>=1.02&&d<1.155){g.globalAlpha=clamp((1.155-d)/.15);rect(0,0,W,H,paper);g.globalAlpha=1}
   if(d>3.19)ln(l-370,H,l,0,c,18)
 }
 if(d>.5&&d<3.68){
   hitButton('skip',1180,666,160,82,skipDuel,false);badge(mobile()?'SKIP':padUI()?'A  /  SKIP':'SPACE  /  SKIP',1178,667,paper,18)
 }
}
function atlasMenu(){
 g.drawImage(newsprint,0,0);
 slash(241,56,522,80,red,-.082);comic('GUN RACK',227,52,74,paper,-.065,1.52);
 tabButton('return','BACK',1143,55,192,47,back,true);
 for(let n=0;n<24;n++){
   let x=124+n%6*207,y=189+floor(n/6)*140;
   let hot=abs(x-mouse.x)<99&&abs(y-mouse.y)<61;
   tf(x,y,-.055);
   slash(0,0,193,116,hot?yellow:paper,.002,8);
   tf(0,-11,-.085);drawGunArt(n,0,0,hot?171:146);end();
   block(hot?guns[n].note:guns[n].name,0,36,hot?16:21,ink,'center',1.15);end()
 }
}
function mapView(){
 const fog=new Set();
 g.drawImage(newsprint,0,0);
 poly([0,0,333,0,178,720,0,720],red);
 dots(0,0,171,H,'#861830aa',11,2.7);
 comic('CITY',143,122,121,paper,-.12,1.26);comic('MAP',136,224,119,yellow,-.11,1.31);
 tf(166,355,-.087);slash(0,0,314,114,black,.012);block('NEXT STOP',-4,-27,24,paper);
 let next=!plates?'FIND A PLATE':!flags.has('hound')?'DOG TRACK':'STOP PRESS';
 block(next,-6,13,46,yellow,'center',1.05);end();
 for(let j=0;j<2;j++){
   let c=j?pink:cyan;
   tf(145+25*j,468+j*48,-.073);slash(0,1,229,47,black);block(j?'EAST END':'WEST END',-82,1,27,c,'left',1.21);
   block(plates&(1<<j)?'OK':'?',77,1,33,plates&(1<<j)?yellow:paper);end()
 }
 const pos=b=>[778+b.grid[0]*183+b.grid[1]*7,382+b.grid[1]*108-b.grid[0]*6];
 for(let i of seen){
   let b=rooms[i],[x,y]=pos(b);
   for(let d of b.doors){
     let q=seen.has(d.to);if(sealed(d)||q&&d.to<i||!q&&!cleared.has(i))continue;
     let [u,v]=pos(rooms[d.to]);
     if(!q){fog.add(d.to);g.setLineDash([7,7])}
     ln(x,y,u,v,q?black:'#9392a2',q?14:4);if(q)ln(x,y,u,v,cleared.has(i)&&cleared.has(d.to)?yellow:paper,6);
     g.setLineDash([])
   }
 }
 for(let i of fog){let b=rooms[i],[x,y]=pos(b);tf(x,y,-.05);slash(0,0,65,39,'#50485a');block(b.lock?'!':'?',0,0,34,b.lock?red:paper);end()}
 for(let i of seen){
   let b=rooms[i],[x,y]=pos(b),k=room===i;
   tf(x,y,-.048);
   let z=min(123/b.w,71/b.h)/2;
   tf(0,-8,0,z,z*.87);
   for(let [col,w] of [[black,9],[paper,5],[black,2.7],[b.col,.1]]){
     g.beginPath();for(let [a,l,u,v] of b.runs)g.rect(a,l,u-a,v-l);g.lineWidth=w/z;g.strokeStyle=col;g.stroke();g.fillStyle=col;g.fill()
   }end();
   if(k){spark(0,-9,43,yellow,time*.3,10,.73,black,3);merchantSprite(runner,0,25,76)}
   else if(b.lock)sprite(i===9?'press':'hound',0,-12,56,.5,.55);
   else if(b.kind==='shop')merchantSprite(b.vendor,0,14,55);
   else if(b.bit)block((plates&b.bit)?'OK':i===5?'W':'E',0,-6,31,black);
   else if(b.kind==='arcade')block('PLAY',0,-6,20,black);
   else if(b.secret)block('?',0,-5,33,black);
   if(residents[i]&&cleared.has(i))folded(53,-25,.76,delivered(i)?cyan:yellow);
   badge(b.name.toUpperCase(),0,34,k?yellow:paper,18);end()
 }
 if(seen.size===1){
    tf(766,135,-.06);slash(0,0,581,131,black);
    block('THE NIGHT SHIFT',0,-21,61,paper,'center',1.19);
    block('NORTH TO INK MARKET',0,28,28,yellow,'center',1.2);end()
 }
 tabButton('close','BACK IN',153,635,213,55,atlas,true)
}

// Only enemies outside the viewport need a bearing. Keep it clear of the HUD.
function edgeThreats(){
 if(!mobs.length||boss||opening>.6)return;
 for(let o of mobs){
   let x=(o.x-cam.x)*cam.z,y=(o.y*SY-29-cam.y)*cam.z+10;
   if(abs(x)<642&&abs(y)<362)continue;
   let f=min(589/abs(x),251/abs(y));
   tf(640+x*f,360+y*f,Math.atan2(y,x));
   poly([-10,-13,14,0,-10,13,-6,0],o.wind>0?yellow:'#ff4559',black,3);end()
 }
}
