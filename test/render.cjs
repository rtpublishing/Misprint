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
 Object.assign(img,images);mast();time=2;paint();snap('title');showCredits();paint();snap('credits');back();prologue();mt=3;paint();snap('intro');change('title');
 help();paint();snap('guide');input='mouse';mouse.x=886;mouse.y=431;begin();
 change('atlas');paint();snap('rack');change('play');
 for(let r=0;r<19;r++){
   if(r)travel(r,-1);
   if(mode==='duel'){
    duelTick(.72);paint();snap('arena'+r);duelTick(1.01);paint();snap('duel'+r);skipDuel();
   }
   for(let j=0;j<278;j++)if(mode==='play')sim(1/120);
   flash=shake=0;paint();snap('city'+r);
   if(!r){pause();paint();snap('paused');resume();atlas();paint();snap('map0');atlas()}
   if([0,10,11,13,15].includes(r)){counterInteract();paint();snap('service'+r);counterClose()}
 }
 flags.add('peel16');flags.add('peel17');flags.add('peel18');plates=1;change('map');paint();snap('map');change('win');paint();snap('won');plates=3;paint();snap('both');change('lose');paint();snap('lost');
 `,c)
}
main().catch(e=>{console.error(e.stack.slice(-990));process.exit(1)})
