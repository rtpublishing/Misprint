// Headless navigation and combat checks. Run from the project root using Node.
// The driver only writes normal controller inputs. The standalone geometry
// fixtures are isolated in their own context and never used in a playthrough.
const readGameSource = require('./source.cjs');
const vm = require('node:vm');
const assert = require('node:assert/strict');

// This function is also injected unmodified into the gameplay capture script.
// After begin(), call the returned driver at 30 Hz, immediately before four
// sim(1/120) ticks. This test pilot does not modify in-game position, items,
// damage, cooldowns, or enemy behavior. All distances are in world coordinates.
function pilot(options = {}) {
  let ticks = 0, seenRoom = -1, gridKey = '', grid, pos = 0, lastTarget;
  const rnd=seeded(179);
  const seedOffset=()=>rnd()-.5;
  const aim = (dx,dy) => {
    const len = hyp(dx,dy)||1;
    aimX=dx/len; aimY=dy/len;
    mouse.x=640+(p.x+dx-cam.x)*cam.z;
    mouse.y=370+((p.y+dy)*SY-26-cam.y)*cam.z;
  };
  function blocked(x,y){
    if(island.kind==='hub')return abs(x+151)<139&&y<0&&y>-123;
    return ['arcade','shop'].includes(island.kind)&&abs(x)<112&&y<0&&y>-123;
  }
  function line(from,to,r=18,cover=true) {
    const length=dist(from,to);
    if(length<.05)return true;
    const dx=(to.x-from.x)/length,dy=(to.y-from.y)/length;
    if(cover)for(const b of props){
      if(b.hp<=0)continue;
      const t=clamp((b.x-from.x)*dx+(b.y-from.y)*dy,0,length);
      if(hyp(from.x+dx*t-b.x,from.y+dy*t-b.y)<b.r+r-.01)return false;
    }
    for(let i=16;i<length;i+=16){
      const x=from.x+i*dx,y=from.y+i*dy;
      if(!walkable(x,y,r)||blocked(x,y))return false;
    }
    return true;
  }
  // Connected components on a clearance grid. Both the paths and the cells
  // have to fit the character, so a diagonal cannot slip through a pinch.
  function clearanceGrid(step=40,r=19){
    const box=(island.paving||island.runs).reduce(([w,h],[a,b,c,d])=>[max(w,abs(a),abs(c)),max(h,abs(b),abs(d))],[island.w,island.h]);
    let cells=[],ox=Math.floor(-box[0]/step),oy=Math.floor(-box[1]/step);
    const at=new Map(), tag=(i,j)=>i+10000*j;
    for(let j=oy;j<=-oy;j++)for(let i=ox;i<=-ox;i++){
      const cell={x:i*step,y:j*step,links:[],id:cells.length};
      if(!walkable(cell.x,cell.y,r)||blocked(cell.x,cell.y))continue;
      if(props.some(b=>b.hp>0&&dist(cell,b)<b.r+r))continue;
      at.set(tag(i,j),cell);cells.push(cell);
      for(const [di,dj] of [[-1,0],[0,-1],[-1,-1],[1,-1]]){
        const o=at.get(tag(i+di,j+dj)); if(!o||!line(cell,o,r))continue;
        cell.links.push(o);o.links.push(cell);
      }
    }
    let component=0,counts=[];
    for(const c of cells){
      if(c.group)continue;
      let q=[c];c.group=++component;
      for(const a of q)for(const v of a.links)if(!v.group){v.group=component;q.push(v)}
      counts.push(q.length);
    }
    function nearest(point,group){
      let n,best=Infinity;
      for(const c of cells){
        if(group&&group!==c.group)continue;
        const d=(c.x-point.x)**2+(c.y-point.y)**2;
        if(d<best){n=c;best=d}
      }
      return n;
    }
    let generation=0;
    function walk(from,target){
      if(line(from,target,r))return target;
      let start=nearest(from);if(!start)return target;
      let end=nearest(target,start.group);
      generation++;
      const q=[end];end.visit=generation;end.next=null;
      for(const c of q){
        if(c===start)break;
        for(const to of c.links)if(to.visit!==generation){
          to.visit=generation;to.next=c;q.push(to)
        }
      }
      let next=start;
      for(let c=start.next;c;c=c.next){
        if(line(from,c,r))next=c;
        else if(next!==start)break;
      }
      if(next===start&&start.next)next=start.next;
      return next;
    }
    function distance(from,to){
      const source=nearest(from),dest=nearest(to);
      const d=new Float64Array(cells.length);d.fill(Infinity);d[source.id]=0;
      const q=[source];
      for(const v of q)for(const a of v.links){
        const w=d[v.id]+dist(v,a);
        if(d[a.id]>w+.001){d[a.id]=w;q.push(a)}
      }
      return Math.round(d[dest.id]);
    }
    return {walk,nearest,cells,counts,distance};
  }
  const presets = {
    fast:[1,2,5,4,7,8,9],
    east:[1,3,6,4,7,8,9],
    both:[1,2,5,4,6,4,7,8,9],
    showcase:[10,0,11,2,1,3,6,4,5,13,5,4,7,8,9],
    tour:[10,3,14,17,14,15,6,4,1,2,11,2,12,16,12,13,5,4,7,8,18,8,9],
  };
  const shopped=new Set(),show=options.route==='showcase'||options.route==='tour';
  const plan = Array.isArray(options.route) ? options.route : presets[options.route||'fast'];
  if(!plan)throw Error('Unknown route '+options.route);
  const secretAt = id=>rooms[id].kind==='secret';
  const directions={N:[0,-1],S:[0,1],E:[1,0],W:[-1,0]};
  let previousWaypoint,targetDoor,lastMove=0;
  function refresh(){
    const key=[room,props.length,plates,flags.size,cleared.size].join('/');
    if(gridKey===key)return;
    gridKey=key;grid=clearanceGrid();lastTarget=null;
  }
  function enter(){
    seenRoom=room;lastMove=-999;targetDoor=null;previousWaypoint=null;gridKey='';
  }
  function pickDoor(id){
    const todo=[room],prev=new Map([[room,null]]);
    for(const n of todo){
      if(n===id)break;
      for(const d of n===room?exits():rooms[n].doors){
        if(prev.has(d.to)||n===room&&!d.open&&!secretAt(d.to))continue;
        if(d.to!==id&&(secretAt(d.to)||rooms[d.to].kind==='press'||rooms[d.to].kind==='hound'&&!cleared.has(d.to)))continue;
        prev.set(d.to,n===room?d:prev.get(n));todo.push(d.to)
      }
    }
    return prev.get(id);
  }
  function settingsMail(){return !!options.mail}
  function goal(){
    targetDoor=null;
    if(!cleared.has(room))return null;
    if(nearbyGun())courierUse();
    if(settingsMail()&&postHere()&&!delivered(room)&&p.stock>=postHere().cost){
      const a=postHere(); if(dist(p,a)<92)courierUse();else return {x:a.x,y:a.y,key:"post"}
    }
    if(drops.length){
      const item=drops.find(d=>d.id!==undefined);
      if(item)return {x:item.x,y:item.y,key:'gun'}
    }
    if(show&&['shop','arcade'].includes(island.kind)&&!shopped.has(room)){
      const kiosk={x:0,y:36,key:'shop'};
      if(dist(kiosk,p)<55){shopped.add(room);counterInteract();return null}
      return kiosk
    }
    const plate=island.plate;
    if(plate && !(plates&island.bit))return {x:plate[0],y:plate[1],key:'plate'};
    while(plan[pos]===room)pos++;
    if(pos===plan.length)return null;
    const d=pickDoor(plan[pos]);
    if(!d)return null;
    targetDoor=d;
    if(!d.open&&secretAt(d.to))return {x:d.bx-d.sx*62,y:d.by-d.sy*62,to:d.to};
    const [dx,dy]=directions[d.dir];
    const beyond=dist(p,d)<96?48:0;
    return {x:d.x+dx*beyond,y:d.y+dy*beyond,to:d.to}
  }
  function chooseTarget(){
    let best=Infinity, target;
    for(const e of mobs) {
      if(e.hp<=0||e.age<.12)continue;
      const d=dist(p,e), obstructed=!line(p,e,6);
      const w=d+(obstructed?600:0)-(e.rush>0?290:0)-(e.wind>0?120:0)-
          (e.ice>0&&d<305?125:0)-(e.k==='b'?52:0)+(e===boss&&mobs.length>1?130:0);
      if(w<best){best=w;target=e}
    }
    return target;
  }
  // Predict movement through a short arc, preserving a dashing escape route.
  function act(target,waypoint,finish){
    const e=target,d=e?dist(e,p):Infinity, enemies=mobs.filter(o=>dist(p,o)<360&&o.hp>0);
    const avoid=bullets.filter(b=>!b.dead&&dist(p,b)<216);
    firing=!!e; lt=rt=false;
    const aimBase=e?angle(p,e):waypoint?angle(p,waypoint):p.dir;
    let a=aimBase+seedOffset()*.087;
    let hunt=false;
    if(e) {
      let pull=a,score=0;
      for(const b of avoid){
        if((b.x-p.x)*b.vx+(b.y-p.y)*b.vy>0)continue;
        const u=angle(p,b);
        let value=55*cos(u-a)-.27*dist(b,p);
        for(const o of avoid)if(abs(turn(u,angle(p,o)))<.76)value+=95;
        if(value>score){pull=u;score=value}
      }
      hunt=score>0&&p.stock<6&&(p.stock<3||score>=156);
      if(hunt&&abs(turn(a,pull))>.68)a=pull;
      const vacuum = e.k==='j'&&e.guard||e===boss&&e.phase===1 || (!e.ice&&e!==boss&&e.k!=='r'&&e.k!=='c'&&d<330);
      const launch = p.stock>0&&!hunt&&e.phase!==1&&(p.stock>=3||e.k==='r'||e===boss||e.ice||d<320);
      lt=!!(hunt||!launch&&vacuum);
      rt=!!(launch||!lt&&d<351&&(e.k==='r'||e===boss&&e.phase===2||e.ice>0));
      if(!hunt&&e===boss&&e.phase===2){lt=false;rt=true}
      if(p.charge>=100&&(bullets.length>15||mobs.length>=4||boss&&bullets.length>8))lt=rt=true;
    }
    const len=e?d:150;
    aim(len*cos(a),len*sin(a));
    if(options.detour&&canPrint())rt=false;
    if(island.bridge&&p.stock&&canPrint()&&!options.detour){
      lt=false;rt=firing=true;
    }
    if(!e&&targetDoor&&!targetDoor.open&&secretAt(targetDoor.to)){
      lt=firing=dist(p,{x:targetDoor.bx,y:targetDoor.by})<172;rt=false;aim(targetDoor.x-p.x,targetDoor.y-p.y);
    }
    let best=-1e6,result=0,worst=0;
    const seek=waypoint?angle(p,waypoint):0;
    const count=boss?16:12;
    const giant=boss?.giant;
    const reach=[2,8,9,12,18,20].includes(p.pack?.[p.slot].id)?325:840;
    if(e&&d>reach&&!lt&&!rt)firing=false;
    if(e&&d>1020&&!lt&&!rt)firing=false;
    const strafe=cos(runTime*.9)>0?1:-1;
    for(let i=0;i<count+(waypoint?1:0);i++){
      const v=i===count?seek:i*TAU/count,dx=cos(v),dy=sin(v);
      let value=(waypoint?260*cos(seek-v):47*cos(a+strafe*PI/2-v))+20*(mx*dx+my*dy);
      let risk=0;
      for(const dt of [.072,.165,.28]){
        const q={x:p.x+dx*320*dt,y:p.y+dy*320*dt};
        if(!walkable(q.x,q.y,18)&&!finish)value-=180;
        for(const b of props)if(b.hp>0&&dist(q,b)<b.r+18)value-=136;
        if(giant){
          for(const w of giant.targets)if(!w.hit&&w.due<giant.u+dt+.12&&dist(w,q)<w.r+18)risk+=310;
          for(const w of giant.cuts)if(!w.hit&&w.due<giant.u+dt+.17&&abs((q.y-w.y)*cos(w.a)-(q.x-w.x)*sin(w.a))<w.width+18)risk+=315;
        }
        for(const w of warnings)if(!w.mine&&w.left<dt+.09&&dist(w,q)<w.r+18)risk+=170;
        for(const b of avoid){
          if(hunt&&abs(turn(a,angle(p,b)))<.83&&dist(p,b)<174)continue;
          let z=hyp(b.x+b.vx*dt-q.x,b.y+b.vy*dt-q.y);
          if(z<26)risk+=370;else if(z<57)risk+=2*(57-z);
        }
        for(let f of enemies){
          let speed=f.k==='r'?640:f.k==='q'?1010+f.stage*75:735;
          let shift=f.rush>0?speed*min(f.rush,dt):f.wind>0&&f.wind<dt&&f.k!=='c'&&f.k!=='j'?(dt-f.wind)*speed:0;
          let z=hyp(q.x-f.x-cos(f.a)*shift,q.y-f.y-sin(f.a)*shift)-f.r;
          if(z<36)risk+=230;else if(z<85)risk+=85-z;
        }
        if(giant){
        for(const w of giant.cuts)if(!w.hit){
          const d2=(p.y-w.y)*cos(w.a)-(p.x-w.x)*sin(w.a);
          if(abs(d2)<w.width+64)value+=176*(d2>0?1:-1)*(dy*cos(w.a)-dx*sin(w.a));
        }
        for(const w of giant.targets)if(!w.hit&&dist(w,p)<w.r+83)value-=103*cos(angle(p,w)-v);
        if(giant.name==='charge'&&boss.wind>.05){
          let a=angle(boss,p)-boss.a;
          if(cos(a)>0&&abs(sin(a))*dist(boss,p)<172)value+=205*(sin(a)>0?1:-1)*sin(v-boss.a)
        }
      }
      if(!waypoint&&e){
          let desired=!p.pack?.some(g=>g.ammo>0)?e.r+52:e===boss?e.r+(reach<400?106:180):e.k==='r'?157:220;
          value-=.32*abs(desired-dist(e,q));
          if(hunt)value+=16*cos(v-a);
        }
      }
      if(!waypoint)for(const exit of exits())if(exit.open&&dist(exit,p)<164)value-=140*cos(angle(p,exit)-v);
      value-=risk*(p.inv>.2?.1:1);
      if(!waypoint)value+=seedOffset()*28;
      if(value>best){best=value;result=v;worst=risk}
    }
    mx=cos(result);my=sin(result);
    if(waypoint&&!e&&finish){mx=cos(seek);my=sin(seek)}
    if(!e&&!waypoint)mx=my=0;
    const rush=enemies.some(o=>(o.rush>0||o.wind>0&&o.wind<.21&&['b','r','k','q'].includes(o.k))&&dist(o,p)<o.r+201);
    if(!p.cool&&p.inv<.1&&(worst>202||rush||avoid.some(b=>dist(p,b)<70&&(!hunt||abs(turn(a,angle(p,b)))>.98))))rollRequest=.1;
  }
  function drive(){
    ticks++;
    if(room!==seenRoom)enter();
    if(ticks-lastMove<(boss?2:4))return;
    lastMove=ticks;
    const obj=goal(),e=chooseTarget();
    let destination=obj;
    if(p.pack?.length&&p.pack.some(g=>g.ammo>0)){
      const best=[2,11,15,22,23,10,7,14,6,13,17,1,3,4,0];
      if(!p.pack[p.slot].ammo||boss&&boss.age<1.2&&p.pack.some(g=>g.ammo>0&&best.includes(g.id))&&!best.includes(p.pack[p.slot].id))switchGun(1);
    }
    if(!obj&&!e&&!cleared.has(room)&&dist(p,{x:0,y:0})>320)destination={x:0,y:0};
    if(!destination&&e&&(dist(e,p)>(e===boss?425:295)||!line(p,e,5)))destination=e;
    const finish=obj===destination&&obj&&dist(p,obj)<120&&!blocked((p.x+obj.x)/2,(p.y+obj.y)/2);
    if(destination&&!finish&&!line(p,destination,19)){
      refresh();
      previousWaypoint=grid.walk(p,destination);
    } else previousWaypoint=destination;
    lastTarget=destination;
    act(e,previousWaypoint,finish);
    if(!e&&previousWaypoint&&(!island.train||abs(trainPos()-p.x)>420||abs(p.y)>140)){mx=cos(angle(p,previousWaypoint));my=sin(angle(p,previousWaypoint))}
    if(!e&&!p.cool&&!p.dash&&waypointLength()>=460&&line(p,previousWaypoint,23))rollRequest=.1;
    function waypointLength(){return previousWaypoint?dist(p,previousWaypoint):0}
  }
  // Fixed button timings approximate throwing at each of the three lanes.
  // These inputs have no access to either booth's private target state.
  let frames=0,lastArcade=-1;
  drive.booth=()=>{
    if(room!==lastArcade){frames=0;lastArcade=room}
    frames++;
    boothTick(1/30);
    if(island.vendor==='pigeon'){
      if([15,34,54,87,133,161].includes(frames))boothInput();
      if(frames>174&&mode==='booth')counterClose()
    }else{
      if(frames===15||frames===165)boothInput();
      if(frames>210&&mode==='booth')counterClose()
    }
  };
  drive.scan=clearanceGrid;
  drive.status=()=>({room,plan,pos,next:plan[pos],target:lastTarget?.key||lastTarget?.to||lastTarget?.k,waypoint:previousWaypoint&&[previousWaypoint.x,previousWaypoint.y],door:targetDoor});
  return drive;
}

function runtime(){
 return readGameSource({music: false})+'\n; buildIsland=()=>{};\n';
}
function context(seed){
  const math=Object.create(Math);
  math.random=()=>((seed=Math.imul(seed,1664525)+1013904223>>>0)/4294967296);
  const ctx=vm.createContext({
    Math:math,console,assert,
    window:{Jukebox:new Proxy({},{get:()=>()=>{}})},localStorage:(()=>{const data=new Map();return {getItem:k=>data.get(k),setItem:(k,v)=>data.set(k,String(v))}})(),
    document:{querySelector:()=>({style:{},getContext:()=>({})})},
    buildIsland(){}
  });
  return ctx;
}
function boot(seed=21){
  const ctx=context(seed),code=runtime();
  vm.runInContext(code+'\n;'+pilot.toString()+'\n',ctx);
  return ctx;
}

function exercise(settings) {
  const drive=pilot(settings);
  input=settings.mouse?'mouse':'pad';begin();
  assert.equal(seen.size,1,'map should reveal only the starting room');
  assert.equal(room,0);assert.equal(island.kind,'hub');
  let timeline=[],last,damage=0,captured=0,released=0,dashes=0,firstPlate=null;
  let vendorVisits=0,maxSeam=0,actualGuns=new Set(),duels=new Set();
  for(let frame=0;frame<30*(settings.maxTime||360);frame++){
    time+=1/30;mt+=1/30;clickLock-=1/30;
    if(mode==='duel'){duels.add(room);duelTick(1/30);continue}
    if(mode==='booth'){drive.booth();continue}
    if(mode==='shop'){vendorVisits++;if(p.stock>0)counterBuy(0);if(mode==='shop')counterClose();continue}
    if(mode!=='play')break;
    if(!last||last.room!==room){
      last={room,start:+runTime.toFixed(2),hp0:p.hp,plate0:plates};
      timeline.push(last);
      if(settings.log)console.log('Room',room,island.name,'plates',plates,'exits',exits().map(d=>d.to+(d.open?'':'*')));
    }
    const hp=p.hp,cool=p.cool;
    drive();
    for(let sub=0;sub<4&&mode==='play';sub++){
      const stock=p.stock,old=room,X=p.x+island.X,Y=p.y+island.Y,prior=heldGun(),rounds=prior.ammo;
      sim(1/120);
      if(prior.ammo<rounds)actualGuns.add(prior.id);
      if(old!==room){
        assert(seen.has(room),'visited room not revealed');
        if(island.secret)assert(flags.has('peel'+room),'secret entrance not unlocked');
        if(!cleared.has(room))assert(exits().every(d=>!d.open),'combat must lock every entrance');
        if(mobs.length||spawns.length)assert(!cleared.has(room),'cleared room respawned its enemies');
        assert(cleared.has(old),'left a sealed room');
        assert(island.doors.some(q=>q.to===old),'skipped a room');
        maxSeam=max(maxSeam,hyp(X-(p.x+island.X),Y-(p.y+island.Y)));
        assert(maxSeam<14,'abrupt position discontinuity at door '+old+' > '+room+' moved '+maxSeam);
      }
      if(p.stock>stock)captured+=p.stock-stock;
      if(p.stock<stock)released+=stock-p.stock;
      assert(Number.isFinite(p.x)&&Number.isFinite(p.y)&&Number.isFinite(p.hp),'state must stay finite');
      assert(Number.isInteger(p.stock)&&p.stock>=0&&p.stock<=6,'ink overflow');
      if(p.pack)assert(p.pack.every(g=>Number.isInteger(g.ammo)&&g.ammo>=0&&g.ammo<=guns[g.id].max),'ammunition out of bounds');
    }
    if(cool<=0&&p.cool>0)dashes++;
    damage+=max(0,hp-p.hp);
    if(firstPlate===null&&plates)firstPlate=plates;
    if(runTime-last.start>(boss?95:45))break;
    last.duration=+(runTime-last.start).toFixed(2);last.hp=p.hp;
    if(settings.log&&frame%30===0)console.log('+',runTime.toFixed(2),room,Math.round(p.x),Math.round(p.y),'hp',p.hp,'ink',p.stock,'mobs',mobs.map(o=>o.k+Math.ceil(o.hp)),drive.status().waypoint,'guns',p.pack?.map(g=>g.id+'x'+g.ammo).join(','),drive.status().next);
  }
  return {vendorVisits,maxSeam,guns:[...actualGuns],duels:[...duels],crew:['pigeon','cat'].filter(crewReady),boosts,cleared:Array.from(cleared),seed:settings.seed,route:settings.route,control:input,mode,plates,firstPlate,flags:Array.from(flags),elapsed:+runTime.toFixed(2),captured,released,stolen,firedBack,damage,dashes,hp:p.hp,timeline,where:drive.status()};
}

function run(settings={}){
  const ctx=context(settings.seed??21);
  ctx.settings=settings;
  return vm.runInContext('(()=>{\n'+runtime()+'\n'+pilot.toString()+'\nreturn ('+exercise.toString()+')(settings)})()',ctx);
}

module.exports={pilot,run,boot};


// Independently check each room after clearing it. The gate must be reachable
// with every crate intact. Boss gates and secret gates are tested in the unlocked state.
function geometryCase(){
  begin();
  const info=[];
  const check=pilot(),graph=new Set([0]);
  for(const id of graph)for(const d of rooms[id].doors)graph.add(d.to);
  assert.equal(graph.size,rooms.length,'unreachable room');
  const promote=()=>{plates=3;for(let i=0;i<rooms.length;i++)cleared.add(i);flags.add('hound')};
  promote();
  for(let id=0;id<rooms.length;id++){
    room=id;island=rooms[id];props=[];
    for(const d of island.doors)assert(rooms[d.to].doors.some(q=>q.to===id), 'one-way door: '+id+' -> '+d.to);
    const sides=exits(),tests=sides.map(d=>d.open?d:{x:d.bx??d.x,y:d.by??d.y,to:d.to});
    if(island.plate)tests.push({x:island.plate[0],y:island.plate[1],to:'plate'});
    if(island.vendor)tests.push({x:0,y:36,to:'counter'});
    if(island.bridge)for(const [x,y] of island.bridge.ends)tests.push({x,y,to:'bridge'});
    for(let on=0;on<=Number(!!island.bridge);on++){
      if(on)flags.add('bridge'+id);
      props=island.cover.map(([x,y,type])=>({x,y,r:type==='barrel'?34:41,hp:1}));
      const covered=check.scan(24,19);
      assert(covered.cells.length>30,'empty room '+id);
      const component=covered.counts.indexOf(max(...covered.counts))+1;
      const far=tests.map(obj=>({target:obj.to,gap:Math.round(dist(obj,covered.nearest(obj,component)))}));
      info.push({room:id,shape:island.name,bridged:!!on,sides:sides.map(d=>d.to),components:covered.counts,
        worst:max(...far.map(v=>v.gap)),problems:far.filter(q=>q.gap>(q.target==='plate'?58:q.target==='bridge'?118:56))});
    }
  }
  return info;
}
function geometry(){return vm.runInContext('(()=>{\n'+runtime()+'\n'+pilot.toString()+'\nreturn ('+geometryCase.toString()+')()})()',context(21))}
module.exports.geometry=geometry;
if(require.main===module){
  const arg=process.argv.slice(2);
  if(arg[0]==='geometry'||!arg.length){
    const rows=geometry();
    for(const r of rows)console.log('Room',r.room,r.shape,r.bridged?'bridge open':'',r.components.join('/'),'cells, doors',r.sides.join(','),'worst approach distance',r.worst,...r.problems);
    assert(!rows.some(r=>r.problems.length),'Some map targets are unreachable');
  }
  if(arg[0]!=='geometry'){
    const routes=arg.length?[arg[0]]:['fast','east','showcase','tour'];
    for(const route of routes){
      const res=run({route,seed:Number(arg[1]||21),mouse:arg.includes('mouse'),log:arg.includes('log'),detour:arg.includes('detour')});
      console.log(route,res.control,res.mode,res.elapsed,'s, plates',res.plates,'weapons',res.guns.join(','),'largest seam',res.maxSeam.toFixed(2),'crew',res.crew,'damage',res.damage,'ink gained/spent',res.captured,res.released,'dashes',res.dashes,'rooms',res.timeline.map(o=>o.room).join(' > '),res.flags);
      if(res.mode!=='win'){console.log(res.where);process.exitCode=1;continue}
      assert.equal(res.plates,route==='fast'?1:route==='east'?2:3);
      assert.equal(res.duels.join(','),'7,9');
      assert(res.cleared.includes(7)&&res.cleared.includes(9));
      if(route==='tour'){
        assert.equal(new Set(res.timeline.map(a=>a.room)).size,19);
        assert.equal(res.vendorVisits,2);
        for(const i of [16,17,18])assert(res.flags.includes('peel'+i));
      }
    }
  }
}
