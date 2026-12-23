// 1280 x 720 artboard. Projected coordinates are independent of the display resolution.
const W=1280,H=720,SY=.645,PI=Math.PI,TAU=PI*2,sin=Math.sin,cos=Math.cos,sqrt=Math.sqrt,abs=Math.abs,min=Math.min,max=Math.max,floor=Math.floor,rand=Math.random,hyp=Math.hypot;
const canvas=document.querySelector('canvas'),img={},sound=window.Jukebox;
let g=canvas.getContext('2d',{alpha:false}),dpi=1;
const clamp=(v,a=0,b=1)=>max(a,min(b,v)),lerp=(a,b,f)=>a+(b-a)*f,between=(a,b)=>lerp(a,b,rand()),pick=a=>a[floor(rand()*a.length)],dist=(a,b)=>hyp(a.x-b.x,a.y-b.y),angle=(a,b)=>Math.atan2(b.y-a.y,b.x-a.x),turn=(a,b)=>Math.atan2(sin(b-a),cos(b-a)),ease=a=>1-(1-clamp(a))**3;
function seeded(n){return ()=>((n=Math.imul(n,1664525)+1013904223>>>0)/4294967296)}
function readStat(k){try{return +localStorage.getItem('misprint:'+k)||0}catch{return 0}}
function writeStat(k,v){try{localStorage.setItem('misprint:'+k,v)}catch{}}
let mute=!!readStat('mute'),best=readStat('best');
const navy='#101022',ink='#0a0913',yellow='#ffde14',cream='#fff5d6',red='#ff293d',mint='#8ce6cc',blue='#29e6ff',orange='#ffd020',gold='#ffdf00';
function grad(x,y,X,Y,...cs){const a=g.createLinearGradient(x,y,X,Y);cs.forEach((c,i)=>a.addColorStop(i/(cs.length-1),c));return a}
function sun(x,y,r,...cs){const a=g.createRadialGradient(x,y,0,x,y,r);cs.forEach((c,i)=>a.addColorStop(i/(cs.length-1),c));return a}
function stamp(w,h,fn,scale=1){const prev=g,c=document.createElement('canvas');c.width=Math.ceil(w*scale);c.height=Math.ceil(h*scale);g=c.getContext('2d');g.scale(scale,scale);g.lineCap='round';g.lineJoin='round';fn();g=prev;return c}
function tf(x,y,ang=0,sx=1,sy=sx){g.save();g.translate(x,y);if(ang)g.rotate(ang);g.scale(sx,sy)}
function end(){g.restore()}
function fill(c,stroke,lw=1){if(c){g.fillStyle=c;g.fill()}if(stroke){g.lineWidth=lw;g.strokeStyle=stroke;g.stroke()}}
function rect(x,y,w,h,c,r=0,st,lw){g.beginPath();g.roundRect(x,y,w,h,r);fill(c,st,lw)}
function oval(x,y,w,h,c,st,lw,rot=0){g.beginPath();g.ellipse(x,y,max(0,w),max(0,h),rot,0,TAU);fill(c,st,lw)}
function dot(x,y,r,c,st,lw){oval(x,y,r,r,c,st,lw)}
function poly(ps,c,st,lw,closed=true){g.beginPath();for(let i=0;i<ps.length;i+=2)g.lineTo(ps[i],ps[i+1]);if(closed)g.closePath();fill(c,st,lw)}
function ln(x,y,X,Y,c,w=1){poly([x,y,X,Y],null,c,w,false)}
function arc(x,y,r,a,b,c,w){g.beginPath();g.arc(x,y,r,a,b);fill(null,c,w)}
function spark(x,y,r,c,a=0,n=4,inset=.29,st,lw){let ps=[];for(let i=0;i<2*n;i++){let t=a+i*PI/n,m=i%2?inset*r:r;ps.push(x+m*sin(t),y-m*cos(t))}poly(ps,c,st,lw)}
function txt(s,x,y,size,c='#fff',stroke=null,sw=0,align='center',weight=0){
 g.textAlign=align;g.textBaseline='middle';g.font='700 '+size+'px SeaSans,sans-serif';y+=size*.055;
 if(stroke){g.strokeStyle=stroke;g.lineWidth=sw;g.strokeText(s,x,y)}
 if(weight){g.strokeStyle=c;g.lineWidth=weight;g.strokeText(s,x,y)}
 g.fillStyle=c;g.fillText(s,x,y)
}
function heavy(s,x,y,size,c='white',stroke=navy,sw=size*.16,align='center'){txt(s,x,y,size,c,stroke,sw,align,size*.065)}
function sprite(n,x,y,h,ax=.5,ay=1,flip=1,sx=1){const s=img[n];if(!s)return;let w=h*s.width/s.height*sx;if(flip===1)g.drawImage(s,x-w*ax,y-h*ay,w,h);else{tf(x,y,0,-1,1);g.drawImage(s,-w*ax,-h*ay,w,h);end()}}
function shadow(x,y,w,h,alpha=.34){tf(x,y,0,w,h);dot(0,0,1,sun(0,0,1,'rgba(26,19,65,'+alpha+')','rgba(20,21,45,'+alpha*.78+')','rgba(40,27,70,0)'));end()}
const fx=n=>sound.fx(n);
const keys=new Set(),mouse={x:640,y:360,held:false,left:false,right:false},padKeys=[],fingers=new Map();
let input='mouse',pad=null,buttons=[],hover='',cursor=0,mode='title',previous='',time=0,t=0,mt=0,freeze=0,shake=0,flash=0,opening=0,danger=0,clickLock=0,selectLock=0,rollRequest=0;
let cam={x:0,y:0,z:1},mx=0,my=0,aimX=0,aimY=0,firing=false,lt=false,rt=false,p,room=0,score=0,wave=0,kills=0,combo=0,chain=0,boosts=[],choices=[],island,boss;
let shots=[],mobs=[],bullets=[],drops=[],props=[],parts=[],warnings=[],timer=0,spawns=[],tip='',tipTime=0,tipCol=cream,runTime=0,roomTime=0,won=false;
function change(s){mode=s;mt=0;cursor=0;hover='';clickLock=.16;buttons=[];mouse.held=mouse.left=mouse.right=false;rollRequest=0;fingers.clear();if(s!=='play')canvas.style.cursor='default'}
function setTip(s,col=cream,d=2.1){tip=s;tipCol=col;tipTime=d}
function point(x,y){
 const z=cam.z*(1+lens.z);
 return {x:(x-640-lens.x+lens.anchorX*lens.z)/z+cam.x,y:((y-370-lens.y+lens.anchorY*lens.z)/z+cam.y+26)/SY}
}

let wake=[], traces=[], rollFlash=0;
function label(s,x,y,size,c=cream,align='center',face='Sans',track=0){
  g.font='700 '+size+'px Sea'+face+', sans-serif';g.fillStyle=c;g.textBaseline='middle';g.textAlign=align;
  if(!track){g.fillText(s,x,y+size*.035);return}
  let chars=Array.from(String(s)), widths=chars.map(v=>g.measureText(v).width),len=widths.reduce((a,v)=>a+v,0)+track*(chars.length-1);
  let u=x-(align==='left'?0:align==='center'?len/2:len);g.textAlign='left';
  for(let j=0;j<chars.length;j++){g.fillText(chars[j],u,y+size*.035);u+=widths[j]+track}
}
function small(s,x,y,size=16,c=cream,align='center',track=1.7){label(s,x,y,size,c,align,'Condensed',track)}
function roman(s,x,y,size,c=cream,align='center',track=0){label(s,x,y,size,c,align,'Display',track)}
