// All registration marks are in floor space, including the time and distance
// along each strip. Painting reads the locked attack rather than predicting it.
function districtPaint(){
 if(!blanks.length&&!stain.some(s=>s.seal!=null&&roomTime-s.seal<2.1)&&!mobs.some(e=>e.streetTell&&e.lane))return;
 g.save();clipPavement();
 // The canceled postmark is a short-lived stain rather than another hazard.
 for(let s of stain)if(s.seal!=null&&roomTime-s.seal<2.1){
   const a=roomTime-s.seal;
   tf(s.x,s.y*SY,0,1,SY);g.rotate(s.tilt);
   g.globalAlpha=.66*clamp((2.1-a)/1.6);
   const c='#eb315d';
   for(let r of [80,92])dot(0,0,r,null,c,r===80?3:5);
   for(let i of [-1,1])ln(-52,i*37,52,i*37,c,6);
   for(let i of [-1,0,1])spark(i*41,0,i?17:23,c,0,5,.46);
   end()
 }
 for(let q of blanks){
   const start=max(0,(q.age-blankLife)*q.speed);
   const hot=clamp((q.age-blankDelay)*q.speed,0,q.l);
   if(start>=q.l)continue;
   tf(q.x,q.y*SY,0,1,SY);g.rotate(q.a);
   const w=blankWidth;
   ln(start,0,q.l,0,'#1c1025d9',w*2+6);
   ln(start,0,q.l,0,'#fff6d8ed',w*2);
   if(hot>start){
     ln(start,0,hot,0,'#ed3d43ea',w*2-11);
     for(let i=20;i<hot-8;i+=37){
       if(i<start+8)continue;
       poly([i-7,-13,i+1,-13,i+11,0,i+1,13,i-7,13,i+3,0],cream);
       for(let h of [-1,1])dot(i,h*(w-3),2.8,ink)
     }
   }
   end()
 }
 for(let e of mobs){
   if(!e.streetTell||!e.lane||e.hp<=0)continue;
   if(e.k==='b'&&e.rush>0){
     // Contrails follow the folded tips over the actual missing paper.
     tf(e.x,e.y*SY-29,0,1,SY);g.rotate(e.a);
     const trail=min(e.lane.run,176);
     for(let i of [-1,1]){
       poly([-8,29*i,-trail,33*i,-4,21*i],'#33e3ffd1');
       poly([-9,24*i,-trail*.7,25*i,-8,20*i],cream)
     }
     end()
   }
   if(e.wind<=0)continue;
   const q=e.lane,f=clamp(1-e.wind/e.wait),color=f>.76?cream:'#ff9a60';
   tf(q.x,q.y*SY,0,1,SY);
   if(e.k==='j'){
     // A postmark. The clock closes around seven pips that will fly out.
     dot(0,0,q.r,'#f3265070','#33172b',7);
     dot(0,0,q.r,null,'#ff554b',4);
     dot(0,0,q.r-14,null,'#ffb7a888',2.6);
     arc(0,0,q.r-6,-PI/2,-PI/2+TAU*f,cream,7);
     const scale=1+.25*(1-f);
     spark(0,0,32*scale,'#cf2548c7',-.16,5,.48,color,2.6);
     g.rotate(q.a);
     for(let i=1;i<8;i++){
       g.rotate(PI/4);
       poly([69,-7,81,0,69,7],null,color,3,false);
       dot(50,0,5,'#ff3250',cream,2)
     }
   }else{
     g.rotate(q.a);
     if(e.k==='c'){
       // The jaws spit staples down separate lanes.
       for(let i=0;i<e.count;i++){
         const off=e.scatter*(i-(e.count-1)/2);
         tf(0,0,off);
         g.globalAlpha=(i===(e.count-1)/2?1:.81)*(.76+.24*f);
         g.setLineDash([15,10]);g.lineDashOffset=-t*83;
         ln(23,0,q.l,0,'#4d102c',6.7);ln(23,0,q.l,0,color,3.4);
         end()
       }
     }else{
       // The broad tread is the impact width. The narrower dive has two
       // fold marks aimed along the loose sheets' launch directions.
       const air=e.k==='b',w=q.span;
       rect(0,-w,q.l,w*2,air?'#ff834433':'#ff434343',4);
       for(let side of [-1,1]){
         const y=w*side;
         ln(19,y,q.l,y,'#671432c2',5.5);ln(19,y,q.l,y,color,2);
         if(air){
           tf(42,0,side*.29);
           g.setLineDash([11,8]);ln(8,0,min(q.l,172),0,'#ffe198b5',2);end()
         }
       }
       g.globalAlpha=.64+.36*f;
       for(let i=41+(t*142)%59;i<q.l-9;i+=59)
          poly([i-12,-w*.57,i,0,i-12,w*.57],null,color,4,false);
       arc(q.l,0,w,-PI/2,PI/2,color,3.4);
       ln(0,-w,q.l*f,-w,cream,4);
     }
   }
   end()
 }
 g.restore()
}
