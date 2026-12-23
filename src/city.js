// Each studio cell has a fixed physical address on the same sheet.
// A door leads down a corridor to the seam of the *next* room.
const rooms=[];
const rowsY=[-6610,-4280,-2130,0,1820,3520];
function district(name,x,y,col,kind,runs,actors='',cover=[],extra={}){
 let w=max(...runs.map(a=>max(abs(a[0]),abs(a[2])))),h=max(...runs.map(a=>max(abs(a[1]),abs(a[3]))));
 rooms.push({id:rooms.length,name,grid:[x,y],X:x*2100,Y:rowsY[y+3],col,kind,runs,paving:runs.slice(),w,h,d:w+h,doors:[],waves:actors?actors.split('/'):[],cover,...extra});
}
function bay(w,h,m=158){return [[-w,-h+m,w,h-m],[-w+m,-h,w-m,h]]}
const box=(x,y)=>[x,y,'crate'],can=(x,y)=>[x,y,'barrel'];
// Reading the floor from the depot: the market faces a locked rail crossing.
// Either colored plate opens it. Stores and booths make safe loops back to
// that spine. Nothing in an outer alley or a sealed envelope is mandatory.
district('First Edition',0,2,'#ffd027','hub',bay(780,610,178),'',[],{start:true});
district('Ink Market',0,1,'#05d9eb','street',
 [[-852,-208,852,217],[-258,-700,258,700],[-676,-381,640,377],[-512,-562,498,-276],[-479,266,432,528]],
 'cc/bbc',[box(-362,84),box(-360,169),can(389,-158),box(337,262),can(-217,-311)],
 // First the two stalls, then a pair of airborne deliveries with covering fire.
 {sites:[[[-236,152],[255,86]],[[-528,-85],[528,-85],[0,-399]]]});
// West route. The stamp sites bookend the unprinted span. Take a longer
// outer lane behind cover, print straight up it, or arrive from Paper Route.
district('Paper Cut',-1,1,'#f77750','street',
 [[-862,-191,862,214],[-212,-780,212,-430],[-775,-658,-421,143],[-682,-720,156,-461],[-208,171,209,780],[-550,75,627,519],[423,-584,775,73],[132,-658,615,-485]],
 'jcc/bbj',[can(-555,-240),can(570,311),box(-244,233),box(364,-30),box(413,-581)],
 {bridge:{area:[-129,-499,129,-132],ends:[[0,-493],[0,-128]]},
  sites:[[[5,-92],[-460,-41],[472,73]],[[-540,-481],[559,-397],[0,-592]]]});
district('Union Yard',1,1,'#f65895','belt',
 [[-900,-145,900,145],[-194,-781,194,-401],[-201,411,201,781],[-722,-614,-390,565],[-632,-662,640,-314],[347,-624,738,611],[-634,325,641,632]],
 'rcc/rrb',[box(-436,-180),box(492,264),can(-114,483),can(469,-486)],
 // East route. Across the center is a clear shot at the rollers. To go
 // north, turn with the sorting belts and cut around either end of the pit.
 {belts:[[-631,-587,623,-400,1],[-616,359,558,545,-1]],
  sites:[[[32,0],[-543,71],[551,-148]],[[-496,-493],[478,487],[0,0]]]});
// Reunion. The first train passes before either platform squad can fire.
// Duck into the waiting bays, or bait the rolling press onto the track.
district('Third Rail',0,0,'#fa3546','rail',
 [[-936,-137,936,137],[-148,-802,148,802],[-847,-587,-502,578],[440,-529,853,569],[-627,-690,617,-300],[-658,295,572,599]],
 'bcc/jrbb',[box(-573,-388),box(568,391),can(632,-353),can(-510,393)],{train:true,
  sites:[[[0,-411],[-602,252],[643,-187]],[[-127,-438],[0,417],[-710,-308],[711,337]]]});
// West plate. The tide carries the courier out of one postmark and into the
// next. The north bank offers a sheltered line to the plate on the far left.
district('West End',-1,0,'#00e2ed','tide',
 [[-906,-183,906,173],[-191,28,207,750],[-711,-441,-367,468],[-698,-648,464,-283],[302,-501,674,531],[-601,305,599,561]],
 'jbc/jjbb',[can(-551,214),box(-134,-41),box(532,-193),can(-55,458)],{plate:[-455,-461],bit:1,flood:true,
  sites:[[[-536,-343],[428,289],[0,24]],[[-395,-527],[435,-375],[-392,370],[323,379]]]});
// East plate. A flock cuts the courtyard diagonally. Roll through it to
// catch a parcel, then take the high street behind the line of shutters.
district('East End',1,0,'#ff3b84','street',
 [[-876,-213,876,208],[-238,36,238,746],[-685,-644,-371,481],[-600,-692,534,-391],[318,-673,727,398],[-540,318,385,582],[98,-452,381,-294]],
 'bbb/ccrc',[can(-510,-181),box(385,86),box(75,452),can(274,-493),box(-375,2),box(-296,29)],{plate:[530,-453],bit:2,
  sites:[[[0,-69],[-473,114],[547,100]],[[424,-577],[-506,-437],[528,-299],[-262,438]]]});
// Both boss approaches are clear. Duel cues take over at their thresholds.
district('Dog Track',0,-1,'#ffd229','hound',
 [...bay(1320,995,214),[-954,-1090,954,1090]],'q',[],{lock:true});
// The Bindery repeats the belts, reversed, with a narrow center spine. The
// third shift pairs the two guard types. West is a quiet optional resupply.
district('The Bindery',0,-2,'#e99440','belt',
 [[-905,-166,329,196],[-165,-785,185,785],[-725,-571,-366,624],[366,-570,725,624],[-601,361,556,653],[-615,-607,517,-322],[121,-211,675,43]],
 'rjj/brbc/jr',[box(134,195),can(-416,-105),can(525,126),box(-361,-444)],{belts:[[-609,-556,606,-353,-1],[-614,380,569,568,1]],
  sites:[[[0,16],[-513,399],[461,432]],[[498,-327],[-587,-137],[-462,-515],[590,0]],[[3,-463],[9,483]]]});
district('Stop Press',0,-3,'#fa1746','press',
 [...bay(1420,1065,171),[-976,-1175,976,1175]],'k',[],{lock:true});
district('The Perch',1,2,'#00daba','shop',bay(714,551),'',[],{vendor:'pigeon'});
district('Paper Route',-1,2,'#fc8842','arcade',bay(710,547),'',[],{vendor:'pigeon'});
// Long Wharf's detached west pier is reached from the south. A risky detour
// gets the courier close to the secret passage under the dock.
district('Long Wharf',-2,1,'#5ddef3','tide',
 [[-397,-742,134,745],[78,-227,819,227],[329,-612,671,568],[-453,-605,577,-342],[-776,-393,-496,338],[-642,232,605,528]],
 'rjc/bbcb',[can(-253,290),can(413,-462),box(54,-161)],{flood:true,
  sites:[[[-277,42],[497,327],[-201,-401]],[[-604,156],[-646,-161],[492,86],[-95,546]]]});
district('Nine Lives',-2,0,'#ff9948','shop',bay(676,559),'',[],{vendor:'cat'});
// Split Run. Glide across the open center or send both rollers into the
// same lane by printing a bridge. The Overprint booth can do it in advance.
district('Split Run',2,1,'#4f86fa','street',
 [[-817,-224,-338,221],[-634,-604,315,-258],[-571,-426,-318,278],[-209,-749,180,-353],[209,-549,649,533],[-586,187,438,539],[-165,398,173,746]],
 'bjb/rbr',[box(-283,338),can(396,122),can(-187,-419)],{bridge:{area:[-140,-326,70,267],ends:[[-26,-310],[-26,251]]},
  sites:[[[412,-309],[-67,353],[479,314]],[[-31,-462],[-465,76],[-26,416]]]});
district('Overprint',2,0,'#cf81ee','arcade',bay(700,511),'',[],{vendor:'cat'});
district('Dead Letters',-2,2,'#ffbe17','secret',bay(546,462),'',[],{secret:true,cache:[14,5,3]});
district('The Back Page',2,2,'#ffdb54','secret',bay(490,438),'',[],{secret:true,cache:[8,4,17]});
district('Lost Property',-1,-2,'#faf66e','secret',bay(576,485),'',[],{secret:true,cache:[19,13,20]});
function link(a,b){
 let u=rooms[a],v=rooms[b],dx=v.X-u.X,dy=v.Y-u.Y;
 let sx=Math.sign(dx),sy=Math.sign(dy);
 let bx=sx*u.w,by=sy*u.h,x=dx-sx*v.w+sx*62,y=dy-sy*v.h+sy*62;
 let dir=sx?(sx>0?'E':'W'):(sy>0?'S':'N');
 let ax=bx-sx*55,ay=by-sy*55;
 let strip=[min(ax,x)-(sx?0:117),min(ay,y)-(sy?0:122),max(ax,x)+(sx?0:117),max(ay,y)+(sy?0:122)];
 let passage={x,y,bx,by,to:b,dir,sx,sy,dx,dy,strip};
 u.doors.push(passage);u.paving.push(strip)
}
for(let [a,b] of [[0,1],[0,10],[0,11],[1,2],[1,3],[1,4],[2,5],[2,12],[2,11],[3,6],[3,14],[3,10],[4,5],[4,6],[4,7],[7,8],[8,9],[5,13],[6,15],[12,13],[14,15],[12,16],[14,17],[8,18]]){link(a,b);link(b,a)}
let plates=0,seen=new Set(),cleared=new Set(),flags=new Set(),saved={},trail=[],backDelay=0,arrival=0,cut=0;
function sealed(d){return rooms[d.to].secret&&!flags.has('peel'+d.to)}
function unlocked(d){
 if(!cleared.has(room)||sealed(d))return false;
 if(room===4&&d.to===7&&!plates)return false;
 return true
}
function exits(){return island.doors.map(d=>({...d,open:unlocked(d)}))}
function covers(x,y,a){return x>=a[0]&&x<=a[2]&&y>=a[1]&&y<=a[3]}
function floorHere(x,y){
 for(let a of island.runs)if(covers(x,y,a))return true;
 if(island.bridge&&flags.has('bridge'+room)&&covers(x,y,island.bridge.area))return true;
 if(cleared.has(room))for(let d of island.doors)if(unlocked(d)&&covers(x,y,d.strip))return true;
 return false
}
function walkable(x,y,r=18){
 return floorHere(x,y)&&(!r||floorHere(x-r,y)&&floorHere(x+r,y)&&floorHere(x,y-r)&&floorHere(x,y+r))
}
function keep(o,r=o.r||18){
 if(walkable(o.x,o.y,r))return;
 let d=Infinity,X,Y;
 for(let a of island.runs){
  let x=clamp(o.x,a[0]+r,a[2]-r),y=clamp(o.y,a[1]+r,a[3]-r);
  let dd=(x-o.x)**2+(y-o.y)**2;
  if(dd<d){d=dd;X=x;Y=y}
 }
 o.x=X;o.y=Y
}
function outside(o,d){return !walkable(o.x,o.y,max(0,-d))}
function separate(o,b,k=1){let x=o.x-b.x,y=o.y-b.y,l=hyp(x,y)||.001,d=(b.r+o.r-l)*k;if(d>0){o.x+=x/l*d;o.y+=y/l*d;return true}}
function move(o,x,y){
 if(walkable(o.x+x,o.y,o.r))o.x+=x;
 if(walkable(o.x,o.y+y,o.r))o.y+=y;
 for(const b of props)if(b.hp>0)separate(o,b);
 keep(o)
}
function trainPos(){return -1450+((roomTime+1.45)%5.75-1.75)*940}
function canPrint(){
 let b=island.bridge;
 return b&&!flags.has('bridge'+room)&&b.ends.some(([x,y])=>hyp(p.x-x,p.y-y)<127)
}
