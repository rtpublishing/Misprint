// Inspect an entire district in a single frame, with the actual static and
// animated passes active. No change to the release bundle or application state.
const {createCanvas,loadImage,GlobalFonts,Path2D}=require('@napi-rs/canvas');
const fs=require('node:fs'),vm=require('node:vm'),assert=require('node:assert/strict');
for(let n of ['Sans','Display','Condensed'])GlobalFonts.registerFromPath('art/'+n+'.ttf','Sea'+n);
async function main(){
 const board=createCanvas(1280,720);board.style={};
 let base=fs.readFileSync('Misprint-Midnight.html','utf8').split('<script>')[1].split('</script>')[0];
 let sources=JSON.parse(base.match(/const packed=(.*);/)[1]),images={};for(let [k,s] of Object.entries(sources))images[k]=await loadImage(Buffer.from(s.split(',')[1],'base64'));
 const math=Object.create(Math);let seed=117;math.random=()=>((seed=Math.imul(seed,1664525)+1013904223>>>0)/4294967296);
 const list=process.argv.slice(2).map(Number),rList=list.length?list:Array.from({length:19},(_,i)=>i);
 const panel=createCanvas(480*3,270*Math.ceil(rList.length/3)),ctx=panel.getContext('2d');let idx=0;
 fs.mkdirSync('test/ground',{recursive:true});
 const c={console,assert,Math:math,Path2D,images,rList,edge:process.env.EDGE||'',snap:n=>{if(list.length)fs.writeFileSync('test/ground/'+n+'.jpg',board.toBuffer('image/jpeg',94));ctx.drawImage(board,idx%3*480,Math.floor(idx/3)*270,480,270);idx++},document:{querySelector:()=>board,addEventListener(){},createElement:()=>createCanvas(1,1)},window:{},navigator:{getGamepads:()=>[]},localStorage:{getItem:()=>null,setItem(){}},requestAnimationFrame:()=>{}};
 vm.createContext(c);
 // During development, optionally load just the changed layers over an older
 // bundle by giving the original src directory as GROUND_BASE.
 for(let part of ['city','island','place','district']){
  const old=fs.readFileSync((process.env.GROUND_BASE||'src')+'/'+part+'.js','utf8');
  const src=fs.readFileSync('src/'+part+'.js','utf8');
  if(base.includes(old))base=base.replace(old,()=>src);else assert(base.includes(src));
 }
 vm.runInContext(base.split('start().catch')[0],c);
 vm.runInContext(`
 Object.assign(img,images);mast();time=2;input='mouse';mouse.x=886;mouse.y=431;begin();
 for(let r of rList){
   if(r)travel(r,-1);if(mode==='duel')skipDuel();
   for(const o of props)assert(walkable(o.x,o.y,o.r),'cover outside ground at '+r);
   for(const [x,y] of dust)assert(island.runs.some(([l,t,r,b])=>x>l+54&&x<r-54&&y>t*SY+64&&y<b*SY-64),'dust over a gap at '+r);
   if(island.plate)assert(floorHere(...island.plate));
   cam.x=0;cam.y=-55;cam.z=330/(island.h*SY+281);
   if(edge){
     cam.x=(edge.includes('W')?-.75:edge.includes('E')?.75:0)*island.w;
     cam.y=(edge.includes('S')?.82:edge.includes('N')?-.82:0)*island.h*SY;
     cam.z=.806
   }
   flash=shake=0;t=4.32;roomTime=3.01;
   tf(640,360,0,cam.z);g.translate(-cam.x,-cam.y);ground();courierPaint();districtPaint();atmosphere();end();
   snap('district'+r+edge)
 }
 `,c);
 fs.writeFileSync('test/ground/contact'+c.edge+'.jpg',panel.toBuffer('image/jpeg',94));console.log('Rendered',rList.length,'districts');
}
main().catch(e=>{console.error(e.stack.slice(-1000));process.exit(1)})
