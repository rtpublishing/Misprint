// Streets are part of the printed sheet. Keep the silhouette continuous across
// overlapping strips and expose the separate layers at the cut edges.
const paper='#fff6d9',pink='#ff2c87',cyan='#02ddeb',black='#0b0916';
let cutout,swirl,dust=[],tramStamp=null;
function scenerySprite(n,x,y,h,f=1){
 if(n==='barrel')n='explosive';
 let a=anchors[n]||[.5,.75];sprite(n,x,y,h,a[0],a[1],f)
}
function slash(x,y,w,h,c,tilt=0,z=13){
 tf(x,y,tilt);let a=w/2,b=h/2;poly([-a+z,-b,a,-b-1,a-z,b,-a,b+1],c);end()
}
function block(s,x,y,h,c=paper,align='center',stretch=1){
 tf(x,y,0,stretch,1);g.textAlign=align;g.textBaseline='middle';g.font='700 '+h+'px SeaDisplay,sans-serif';g.fillStyle=c;g.fillText(s,0,h*.045);end()
}
function dots(x,y,w,h,c,step=10,r=2){
 g.fillStyle=c;for(let j=0;j<h;j+=step){g.beginPath();for(let i=0;i<w;i+=step){let X=x+i+((j/step)%2)*step*.5;g.moveTo(X+r,y+j);g.arc(X,y+j,r,0,TAU)}g.fill()}
}
function slabPath(runs,yo=0){
 g.beginPath();for(let [x,y,X,Y] of runs)g.rect(x,y*SY+yo,X-x,(Y-y)*SY)
}
// A stain and a painted lane are marks on the paper. Keep them on the
// pavement, including any bridge that has actually been printed.
function clipPavement(){
 slabPath(island.runs);
 function add([x,y,X,Y]){g.rect(x,y*SY,X-x,(Y-y)*SY)}
 if(island.bridge&&flags.has('bridge'+room))add(island.bridge.area);
 if(cleared.has(room))for(const d of island.doors)if(unlocked(d))add(d.strip);
 g.clip()
}
function inkSpray(x,y,c,s,a){
 tf(x,y,a,s,s*.74);dot(0,0,18,c);
 for(let i=0;i<8;i++){
   g.rotate(2.39);let len=12+8*sin(i*53+a);
   oval(len,0,len,3+i*.61,c);dot(len*2+5,0,i%4+1,c)
 }end()
}
const pages=new Map();
function buildIsland(){
 const k=room;
 if(pages.has(k)){
  let c=pages.get(k);pages.delete(k);pages.set(k,c);cutout=c.cut;dust=c.dust;return
 }
 makeStreet();
 pages.set(k,{cut:cutout,dust});
 while(pages.size>5)pages.delete(pages.keys().next().value);
}
function makeStreet(){
 let rng=seeded(room*8391+216),rnd=(a,b)=>lerp(a,b,rng()),a=island.col;
 let w=island.w+380,h=Math.ceil(island.h*SY)+400;
 // Floor flecks drift only over the printed streets. Keep the narrow ends
 // clear and leave the gaps between districts quiet.
 dust=Array.from({length:47},()=>[rnd(-w,w),rnd(-h,h),rnd(0,6),rnd(3,8)])
   .filter(([x,y])=>island.runs.some(([l,t,r,b])=>x>l+55&&x<r-55&&y>t*SY+65&&y<b*SY-65));
 if(!swirl)swirl=stamp(1536,928,()=>{
    g.drawImage(img.depth,0,0,1536,928);rect(0,0,1536,928,'#08142c63')
 });
 cutout=stamp(2*w,2*h,()=>{
 tf(w,h);
 placeBackdrop(island);
 let arr=island.runs;
 for(let [yo,width,c] of [[55,16,black],[43,9,a],[34,9,black],[30,7,paper],[23,8,black],[20,6,'#ff3853'],[14,5,black],[8,6,paper],[1,7,black]]){
  slabPath(arr,yo);g.lineJoin='round';g.strokeStyle=c;g.lineWidth=width;g.stroke();g.fillStyle=c;g.fill()
 }
 g.save();slabPath(arr);g.clip();
 const c=['#71839e','#5d5b79','#3996ab','#87547c','#796c82','#767eaf','#354c94','#367b78','#995d82','#a68351','#70505e','#79675e'][room%12];
 rect(-w,-h,w*2,h*2,grad(-w*.65,-h*.63,w*.65,h*.63,c,'#403c5b','#292942'));
 g.globalAlpha=.075;g.drawImage(img.paper,-w,-h,w*2,h*2);g.globalAlpha=1;
 let M=room===0||room===5?84:room===10?195:127,H=M*SY;
 for(let y=-16;y<16;y++)for(let i=-17;i<16;i++){
   let X=i*M+(room===2||room===11?y%2*M/2:0),Y=y*H;
   rect(X,Y,M,H,rng()>.45?'#fff2df09':'#13133012',0,'#150f283e',1);
   ln(X+2,Y+1,X+M-2,Y+1,'#ffffff26',1);
   if(rng()>.66)dot(X+6,Y+6,1.6,'#110c2857')
 }
 for(let i=0;i<600;i++){
  let x=rnd(-w,w),y=rnd(-h,h);ln(x,y,x+rnd(1,22),y+rnd(-4,4),'#e9f2ff24',rnd(.6,1.8))
 }
 for(let i=0;i<6;i++)dots(rnd(-island.w,island.w),rnd(-h*.55,h*.55),rnd(80,285),113,'#1b0c2b40',7,1.5);
 placeFloor(island);
 // Delineate only visible cuts, never seams where two continuous paths overlap.
 let X=[...new Set(arr.flatMap(q=>[q[0],q[2]]))].sort((a,b)=>a-b),Y=[...new Set(arr.flatMap(q=>[q[1],q[3]]))].sort((a,b)=>a-b);
 let test=(x,y)=>arr.some(([l,t,r,b])=>x>=l&&x<=r&&y>=t&&y<=b);
 function stripe(x,y,u,v){
   for(let [c,k] of [[black+'66',48],[black,21],[a,13],[paper,3]])ln(x,y,u,v,c,k)
 }
 for(let y of Y)for(let j=1;j<X.length;j++){let x=(X[j-1]+X[j])/2;if(test(x,y+1)!==test(x,y-1))stripe(X[j-1],y*SY,X[j],y*SY)}
 for(let x of X)for(let j=1;j<Y.length;j++){let y=(Y[j-1]+Y[j])/2;if(test(x+1,y)!==test(x-1,y))stripe(x,Y[j-1]*SY,x,Y[j]*SY)}
 if(island.train){
  rect(-990,-54,1980,108,'#141529a5');
  for(let x=-990;x<990;x+=33)rect(x,-42,15,84,'#181329',1,'#72594d',2);
  for(let s of [-1,1]){
    ln(-992,s*28,992,s*28,'#100e1d',10);ln(-992,s*28,992,s*28,'#e3dabd',5);
    for(let x=-988;x<980;x+=42)ln(x,46*s,x+18,46*s,yellow,5)
  }
 }
 for(let d of island.doors){
   tf(d.bx,d.by*SY,({W:0,E:PI,N:PI/2,S:-PI/2})[d.dir]);
   for(let j=0;j<6;j++)rect(44+j*15,-47,7,94,'#fceace3b');end()
 }
 g.restore();
 end()
 });
}
function badge(text,x,y,c=paper,h=18){
 let w=15+text.length*h*.53;
 slash(x,y+2,w+12,h+11,black,-.04,7);tf(x,y,-.04);block(text,0,0,h,c);end()
}
function bridgePaint(){
 let B=island.bridge;if(!B)return;
 let [x,y,X,Y]=B.area;y*=SY;Y*=SY;let w=X-x,h=Y-y;
 let flat=w>h*1.48;
 tf((x+X)/2,(y+Y)/2,flat?0:PI/2);
 if(!flat)[w,h]=[h,w];
 if(flags.has('bridge'+room)){
   rect(-w/2,-h/2,w,h,paper,1,black,6);
   for(let j=-w/2;j<w/2-20;j+=22)rect(j+1,-h/2+3,17,h-6,cyan);
   for(let s of [-1,1])ln(-w/2,s*h/2,w/2,s*h/2,ink,5);
   for(let j=-1;j<2;j++)poly([j*45-7,-17,j*45+4,0,j*45-7,17],null,black,5,false)
 }else{
   g.setLineDash([9,10]);rect(-w/2,-h/2,w,h,'#15cfe721',1,'#c1ffffa9',3);g.setLineDash([]);
   for(let j of [-1,1]){let u=j*w*.46;ln(u,-h*.5,u,h*.5,black,13);ln(u,-h*.47,u,h*.47,cyan,6)}
 }
 end();
 if(!flags.has('bridge'+room)){
  let close=canPrint();badge(close?(p.stock?(input==='pad'?'R2':input==='touch'?'INK':'E')+'   PRINT':'NEED INK'):'1 INK',(x+X)/2,(y+Y)/2,close?yellow:cyan,close?23:16)
 }
}

function bakeNext(d){
 const b=rooms[d.to];
 let r=room,u=island,h=cutout,a=dust;
 try{room=d.to;island=b;buildIsland()}finally{room=r;island=u;cutout=h;dust=a}
}
function alley(d){
 let c=rooms[d.to].col,axis=d.sx?0:PI/2;
 let length=abs(d.x-d.bx)+abs(d.y-d.by)-62;
 let reach=(d.x-p.x)*d.sx+(d.y-p.y)*d.sy;
 if(abs(d.bx-cam.x)>915/cam.z&&d.sx*(d.bx-cam.x)>0||abs(d.by*SY-cam.y)>550/cam.z&&d.sy*(d.by*SY-cam.y)>0)return;
 let show=!seen.has(d.to)?clamp((528-reach)/418):1;
 if(!pages.has(d.to)&&show>0)bakeNext(d);
 let n=pages.get(d.to);
 // Always draw the same physical path at both ends of the seam.
 if(sealed(d))return;
 let dx=d.dx,dy=d.dy*SY;
 if(abs(cam.x-dx)<rooms[d.to].w+970/cam.z&&abs(cam.y-dy)<rooms[d.to].h*SY+590/cam.z){
   if(n&&show>0)g.drawImage(n.cut,dx-n.cut.width/2,dy-n.cut.height/2);
   if(show<1||!n){
     g.globalAlpha=1-show;
     tf(dx,dy);
     slabPath(rooms[d.to].runs,41);fill(black,black,13);
     slabPath(rooms[d.to].runs,10);fill('#292841',c,10);
     g.save();slabPath(rooms[d.to].runs);g.clip();
     for(let i=-10;i<=10;i++)ln(-1330,i*107+178,1330,i*107-178,'#38354e',47);
     g.restore();
     let v=rooms[d.to],newX=-d.sx*(v.w-195),newY=-d.sy*(v.h-191)*SY;
     tf(newX,newY,-.065);slash(0,0,250,88,black);block(v.lock?'!':'?',0,0,68,c);end();
     end();g.globalAlpha=1;
   }
 }
 tf(d.bx,d.by*SY,0,1,SY);g.rotate(Math.atan2(d.sy,d.sx));
 rect(-4,-121,length+8,242,black,0,black,20);
 rect(-8,-114,length+16,228,'#494560',0,black,3);
 for(let j=0;j<length-18;j+=32){
   rect(j,-92,28,184,'#383452');ln(j+2,-92,j+2,92,'#68677d',1);
   for(let a of [-1,1])dot(j+10,a*78,3,black);
 }
 let hue=rooms[min(room,d.to)].col;
 for(let a of [-1,1]){
   ln(-5,112*a,length+5,112*a,black,20);ln(0,112*a,length,112*a,hue,10);ln(0,112*a,length,112*a,paper,2);
   for(let x=26;x<length-30;x+=77){rect(x,106*a-11,35,22,black,0);rect(x+6,106*a-4,25,8,yellow)}
 }
 let travelDir=(room<d.to?1:-1);
 for(let j=0;j<length-30;j+=128){
  let x=j+31;poly([x-9*travelDir,-23,x+10*travelDir,0,x-9*travelDir,23],null,'#efdc9077',8,false)
 }
 if(d.sx&&(island.train||rooms[d.to].train)){
   for(const s of [-1,1]){
     const y=s*28/SY;
     ln(0,y,length,y,black,13);ln(0,y,length,y,'#c9bc99',6)
   }
 }
 end()
}
function exitPaint(d){
 const x=d.bx,y=d.by*SY,L=rooms[d.to],s=sealed(d),open=d.open;
 let close=hyp(p.x-x,p.y-d.by)<237;
 if(s){
    tf(x-d.sx*15,y-d.sy*19,-.14);
    for(let j=0;j<4;j++)slash(-3,j*9-21,83,9,'#18101f',-.05*j);
    poly([35,-28,47,-32,44,13,17,-19],paper,black,2);
    if(close&&cleared.has(room))badge((input==='pad'?'L2':mobile()?'LIFT':'Q')+'  PEEL',0,-57,cyan,21);end();return
 }
 let z=L.col,openingGate=open?ease(clamp((t-unlatched)*2.5)):0;
 let gate=room===4&&d.to===7&&!plates,shade=gate?yellow:open?z:'#ff4057';
 tf(x,y,0,1,SY);
 g.rotate(Math.atan2(d.sy,d.sx));
 rect(-41,-132,82,264,black);
 for(let j=-3;j<=3;j++){let py=j*36;poly([-36,py-7,30,py-22,30,py-10,-36,py+5],open?'#493e31':'#908248')}
 for(let j of [-1,1]){
   rect(-45,j*131-20,90,40,black,6,paper,3);
   rect(-37,j*131-12,74,24,shade,2);
   if(openingGate<1){
     tf(0,133*j,0,1,j);g.scale(1,1-openingGate);
     rect(-35,-135,70,138,'#3b293c',0,black,6);
     for(let i=0;i<4;i++)rect(-29,-128+i*31,58,26,'#9d252d',0,'#dc5851',2);
     rect(-34,-137,68,13,shade);end()
   }
 }
 if(open){let k=sin(7*t)*7;for(let a of [-1,1])poly([k+a*15-14,-38,k+a*15+11,0,k+a*15-14,38],null,paper,9,false)}
 else {dot(0,0,29,black,shade,4);ln(-11,-11,11,11,shade,6);ln(-11,11,11,-11,shade,6)}
 end();
 if(open||gate){
    let q=seen.has(d.to),txt=gate?'NEED A PLATE':q?L.name.toUpperCase():L.lock?(L.kind==='hound'?'DOG TRACK':'STOP PRESS'):L.plate?(L.bit===1?'WEST PLATE':'EAST PLATE'):L.kind==='shop'?'SHOP':L.kind==='arcade'?'ARCADE':L.name.toUpperCase();
    badge(txt,x,y-(d.sy?66:87),close?yellow:paper,close?23:19)
 }
}
function streetLoot(){
 for(let o of drops){
   let x=o.x,y=o.y*SY,c=guns[o.id].color;
   dot(x,y-41,127,sun(x,y-41,127,c+'88',c+'00'));oval(x,y,72,17,black,c,3);
   tf(x,y-50+sin(t*4.5)*7,-.13);drawGunArt(o.id,0,0,127);end();
   badge(guns[o.id].name.toUpperCase(),x,y-112,yellow,20)
 }
}
function ground(){
 const w=cutout.width/2,h=cutout.height/2;
 let f=cam.z;
 g.fillStyle='#0e1732';g.fillRect(cam.x-680/f,cam.y-420/f,1360/f,840/f);
 g.drawImage(swirl,cam.x-774/f-sin((island.X+cam.x)/1881)*79,cam.y-464/f-sin((island.Y*SY+cam.y)/1873)*46,1548/f,928/f);
 rect(cam.x-710/f,cam.y-410/f,1420/f,820/f,'#10152d5c');
 for(let d of island.doors)alley(d);
 
 g.drawImage(cutout,-w,-h);
 placeLife(island,t);
 if(stain.length){
  g.save();clipPavement();
  for(let b of stain)inkSpray(b.x,b.y*SY,b.c+'a7',b.r,b.ang);
  g.restore()
 }
 bridgePaint();
 if(island.belts)for(let [x,y,X,Y,f] of island.belts){
  rect(x,y*SY,X-x,(Y-y)*SY,'#171724af',2,'#070821',3);
  for(let i=0;i<9;i++){
   let u=x+24+((t*132+i*72)%(X-x-42));if(f<0)u=x+X-u;
   poly([u-f*16,y*SY+15,u,(y+Y)*SY/2,u-f*16,Y*SY-15],null,'#e1b5579e',6,false)
  }
 }
 if(island.train){
  const [left,right]=railExtent();
  if(!flags.has('post5')&&trainPos()<-772&&trainPos()>-2170){
   rect(left,-42,right-left,84,'#ff214980');
   for(let x=-759;x<894;x+=232)badge('!!',x,0,yellow,26)
  }
 }
 if(island.flood)for(let i=0;i<34;i++){
  let x=sin(t*1.76+i)*570,y=i*6-99,u=x+53*cos(t*1.76);
  if(floorHere(x,y/SY)&&floorHere(u,y/SY))ln(x,y,u,y,'#17ecff67',3)
 }
 for(let d of exits())exitPaint(d);
 if(island.plate&&!(plates&island.bit)){
  let [x,y]=island.plate,c=island.bit===1?cyan:pink;
  tf(x,y*SY);oval(0,0,66,33,c+'6a',paper,3);
  dot(0,-30,102,sun(0,-27,102,c+'8a',c+'00'));tf(0,-32+6*sin(t*4),-.17);
  rect(-26,-33,52,66,c,2,black,5);rect(-19,-25,38,50,null,0,black,1.7);block(island.bit===1?'W':'E',0,0,45,black);end();
  badge(island.bit===1?'WEST PLATE':'EAST PLATE',0,-99,paper,21);end()
 }
 streetLoot();counterPaint();giantGround()
}
// The train is visible inside Third Rail and on its two east-west approaches
// while the gates are open. End the carriages at the physical portals.
function railExtent(){
 let left=-island.w,right=island.w;
 for(const d of island.doors)if(d.sx&&unlocked(d)){
   if(d.sx<0)left=d.x;else right=d.x
 }
 return [left,right]
}
function atmosphere(){
 for(let [x,y,d,k] of dust){tf(x+41*sin(t*1.7+d),y+51*cos(d+t),t+d);rect(-k,-2,k*2,3,(d>3?cream:yellow)+'88');end()}
 if(island.train){
  let x=trainPos();
  const [left,right]=railExtent();
  if(x>left-326&&x<right+326){
    g.save();g.beginPath();g.rect(left,-155,right-left,236);g.clip();
    if(flags.has('post5')){g.save();g.globalAlpha=.44;ln(x-219,47,x+219,47,cyan,8)}
    for(let j=0;j<2;j++){let X=x+123-j*246;
     shadow(X,26,153,32,.66);ln(X-170,24,X-38,24,cyan,5);
     sprite('tram',X,49,160,.5,.79);dot(X+91,-45,9,flags.has('post5')?cyan:yellow,paper,2)
    }if(flags.has('post5'))g.restore()
    g.restore()
  }
 }
}
