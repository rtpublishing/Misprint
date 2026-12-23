const {createCanvas,loadImage,GlobalFonts,Path2D}=require('@napi-rs/canvas'),fs=require('fs'),vm=require('vm');
for(let n of ['Sans','Display','Condensed']) GlobalFonts.registerFromPath('art/'+n+'.ttf','Sea'+n);
async function main(){
 const board=createCanvas(1280,720);board.style={};
 let h=fs.readFileSync('Misprint-Midnight.html','utf8').split('<script>')[1].split('</script>')[0];
 let sources=JSON.parse(h.match(/const packed=(.*);/)[1]),images={};for(let [k,s] of Object.entries(sources))images[k]=await loadImage(Buffer.from(s.split(',')[1],'base64'));
 let math=Object.create(Math),seed=14;math.random=()=>((seed=Math.imul(seed,1664525)+1013904223>>>0)/4294967296);
 let settings={},c={console,Math:math,Path2D,images,snap:(n)=>fs.writeFileSync('test/'+n+'.jpg',board.toBuffer('image/jpeg',91)),document:{querySelector:()=>board,addEventListener(){},createElement:()=>createCanvas(1,1)},window:{},navigator:{getGamepads:()=>[]},localStorage:{getItem:k=>settings[k],setItem:(k,v)=>settings[k]=v},requestAnimationFrame:()=>{}};
 vm.createContext(c);vm.runInContext(h.split('start().catch')[0],c);
 vm.runInContext(`
 Object.assign(img,images);mast();time=2;paint();snap('title');prologue();mt=3;paint();snap('intro');change('title');
 help();paint();snap('guide');input='mouse';mouse.x=886;mouse.y=431;begin();

 for(let id of [1,5,6]){
   travel(id,-1);mobs=[];spawns=[];cleared.add(id);opening=0;
   let a=postHere();p.x=a.x-70;p.y=a.y+62;cam=follow();
   p.stock=4;paint();snap('post'+id);courierUse();t+=1.5;
   paint();snap('house'+id)
 }
 travel(4,-1);p.x=0;p.y=40;cam=follow();t+=1.52;roomTime=1.9;paint();snap('track');
 plates=3;change('win');mt=3;paint();snap('final-morning');
 flags.delete('post6');paint();snap('final-cut');
 `,c)
}
main().catch(e=>{console.error(e.stack.slice(-990));process.exit(1)})
