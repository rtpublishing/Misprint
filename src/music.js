// THE LATE EDITION • score for Misprint
// All instruments and foley generated from oscillators and filtered noise.
window.Jukebox=(()=>{
  'use strict';
  const R=32000, TAU=2*Math.PI, {sin,exp,min,max,abs,imul,sqrt}=Math;
  const pitches=Array.from({length:128},(_,i)=>440*2**((i-69)/12));
  const hz=m=>pitches[m];
  let ac,out,score,fxBus,room,clock,step=0,nextAt=0,scene='title';
  let inks=0,act='',revealing=false,phase=0;
  let running=false,muted=false,paused=false,hidden=document.hidden,round=0,duel=0;
  let rng=139452;
  const random=()=>((rng=imul(rng,1664525)+1013904223>>>0)/4294967296);
  const pending=[], pcm={}, bank={}, active=new Map(), fired={};
  function sample(id,len,play,attack=.001,fade=.021,hall=0){
    // Build instruments a few milliseconds at a time between title frames.
    const a=new Float32Array(Math.ceil(R*len));
    let s=7363+id.charCodeAt(1)*19,h=0,m=0,b=0,low=0,peak=.01,index=0,dc=0;
    pending.push(count=>{
      const end=min(index+count,a.length);
      for(let i=index;i<end;i++){
        const t=i/R;
        s=imul(s,1664525)+1013904223>>>0;
        const n=s/2147483648-1;
        h+=.45*(n-h);m+=.13*(n-m);b+=.043*(n-b);low+=.014*(b-low);
        // Remove subsonic energy after the nonlinear amp, before gating.
        const wave=play(t,t*TAU,n-h,2*(h-m),5*(m-b),8*(b-low),low*15);
        dc+=.00395*(wave-dc);
        a[i]=(wave-dc)*min(1,t/attack,(len-t)/fade);
      }
      index=end;
      if(index<a.length)return false;
      if(hall)for(const [delay,g] of [[3271,.43],[2213,-.49],[1459,.61],[873,.71],[487,-.69]]){
        const weight=g*hall;
        for(let i=a.length-1;i>=delay;i--)a[i]+=weight*a[i-delay];
      }
      for(let i=0;i<a.length;i++)peak=max(peak,abs(a[i]));
      for(let i=0;i<a.length;i++)a[i]/=peak;
      pcm[id]=a;return true;
    });
  }
  const glide=(t,start,end,k)=>TAU*(end*t+(start-end)*(1-exp(-k*t))/k);
  const fold=x=>x/(1+.66*abs(x));
  // A quick thumb strike and a separate string pop. The fret transient
  // carries most of the high partials, leaving the neck pickup to sustain.
  for(let pop=0;pop<2;pop++){
    sample(pop?'pull':'slap',1.12,(t,u,h,m,b,l)=>{
      const p=glide(t,hz(37)*(pop?1.55:1.17),hz(37),89);
      const f=sin(p)+.62*sin(2*p+.2)*exp(-2.8*t)+.38*sin(3.001*p)*exp(-4.4*t);
      const overtone=(.65*sin(4.003*p)+.36*sin(5.007*p)-.24*sin(6.018*p)+
        .42*sin(7.03*p)+.2*sin(11.06*p))*exp(-13*t);
      const clank=(sin(17.14*p)+sin(23.02*p)+sin(31*p)+2.1*b+1.5*m)*exp(-91*t);
      return fold(1.2*f+(pop?.96:.47)*overtone+(pop?.62:.35)*clank)*exp(-2.39*t);
    },.00086,.086,.012);
  }
  sample('clav',.575,(t,u,h,m,b)=>{
    const p=glide(t,hz(61)*1.084,hz(61),126);
    return fold(.92*sin(p)+.43*sin(p*1.998)+.58*sin(3.006*p)+.42*sin(5.01*p)+
      .26*sin(7.02*p)+(.47*b+.45*h+.18*m)*exp(-93*t))*exp(-7.26*t);
  },.0013,.035,.07);
  sample('tines',2.22,(t,u,h,m,b)=>{
    const p=u*hz(63),v=sin(p+.31*exp(-4*t)*sin(p*2.001));
    const bar=.41*sin(p*.9973)+.31*sin(p*2.004)*exp(-3*t)+
      .37*sin(p*5.79)*exp(-12*t)+.09*sin(p*9.71)*exp(-23*t);
    return (v+bar+.17*b*exp(-77*t))*(.95+.05*sin(4.5*u))*exp(-1.65*t);
  },.004,.13,.16);
  // Two slightly different bells on a horn line. The lower player
  // leans into the pitch a couple of milliseconds later.
  for(const [name,key,scoop,vib] of [['horn',70,.932,5.7],['bone',58,.909,5.2]]){
    sample(name,1.42,(t,u,h,m,b)=>{
      const p=glide(t,hz(key)*scoop,hz(key),47)+.215*sin(vib*u)*min(1,t*4.7);
      const reed=sin(p)-.74*sin(2*p+.13)+.69*sin(3*p-.08)-.51*sin(4*p)+.32*sin(5*p+.1);
      const bite=(.33*sin(7*p+.28)-.24*sin(8*p)+.17*sin(9*p)+.115*sin(11*p))*(.48+exp(-6*t));
      return fold(.75*reed+bite+b*(.08+.24*exp(-38*t)))*
        (.92+.052*sin(5.5*u)+.3*exp(-19*abs(t-.043)))*exp(-.44*t);
    },name==='bone'?.024:.014,.104,.165);
  }
  // Funk guitar, moving resonant peak and a three-sample double.
  let v0=0,v1=0,v2=0;
  sample('wah',.968,(t,u,h,m,b)=>{
    const p=glide(t,hz(61)*1.06,hz(61),94);
    const string=q=>fold(1.6*sin(q)+.85*sin(2*q)+.76*sin(q*3.002)+.61*sin(q*5.002)+.31*sin(q*9.01));
    const amp=(string(p)+.61*string(p*1.004+.3)+.54*(b+h)*exp(-48*t));
    // bandpass state-variable filter
    const c=.14+.34*exp(-21*abs(t-.055));
    v0+=c*v1;v2=amp-v0-.31*v1;v1+=c*v2;
    return fold(.56*amp+.7*v1)*exp(-4.55*t);
  },.002,.088,.087);
  // Two pickup-dependent voices. A struck metal bar for the cool plate,
  // a distorted electric guitar played down near the bridge for the warm one.
  sample('vibes',1.29,(t,u,h,m,b)=>{
    const p=hz(76)*u;
    const bar=sin(p)+.34*sin(p*3.997)*exp(-7*t)+.18*sin(8.823*p)*exp(-21*t);
    return (bar+.45*b*exp(-156*t))*exp(-2.67*t)*(.86+.14*sin(u*6.1));
  },.002,.127,.214);
  sample('drive',.668,(t,u,h,m,b)=>{
    const p=glide(t,hz(53)*1.05,hz(53),68);
    const strings=sin(p)+.77*sin(p*1.0043+.91)+.68*sin(p*2)+.4*sin(p*3.002)+
      .26*sin(p*4.998)+.24*sin(p*6.013);
    return fold(2.49*strings+1.66*(h+b)*exp(-32*t))*exp(-3.38*t);
  },.0015,.062,.073);
  sample('wack',.093,(t,u,h,m,b,l)=>((m+b+.75*h)*.86+.64*sin(glide(t,470,1100,21)))*exp(-43*t),.0007);
  sample('kick',.421,(t,u,h,m,b,l,a)=>fold(1.75*sin(glide(t,193,54,47))+.24*sin(glide(t,242,69,34))+
    (.82*b+.66*m+.45*h)*exp(-138*t))*exp(-8.31*t),.00045,.051);
  sample('snare',.409,(t,u,h,m,b,l)=>{
    const wire=(m+1.07*h+.82*b+.42*l)*(.74+.33*exp(-46*abs(t-.032)));
    const skin=sin(glide(t,263,186,49))+.49*sin(321*u+.22)+.36*sin(383*u)*exp(-13*t);
    return skin*exp(-23*t)+wire*exp(-14.4*t)+.41*h*exp(-177*t);
  },.00045,.055,.096);
  sample('clap',.333,(t,u,h,m,b)=>{
    const hits=exp(-234*t)+.86*exp(-264*abs(t-.011))+.61*exp(-245*abs(t-.024))+.58*exp(-18*t);
    return (b+.94*m+.64*h)*hits;
  },.0004,.037,.146);
  sample('rim',.18,(t,u,h,m,b,l)=>(.82*sin(875*u)+sin(1421*u)+.37*sin(2294*u))*exp(-41*t)
     +(.78*m+1.1*b+.35*h)*exp(-105*t),.00065,.042,.078);
  for(const [id,len,damp] of [['tick',.135,43],['open',.534,9],['crash',1.37,3.6]]){
    sample(id,len,(t,u,h,m,b)=>{
      const ring=(sin(u*6899)+sin(u*5521)+sin(u*3523)+sin(u*8176))*sin(u*2295);
      return (h+.46*m+(id==='crash'?.38*b:.065*b)+.08*ring)*exp(-damp*t);
    },id==='crash'?.012:.0007,len*.22,.04);
  }
  sample('tom',.423,(t,u,h,m,b,l)=>((sin(glide(t,192,129,19))+
     .55*sin(glide(t,266,198,20)))+(.52*l+.65*m+b)*exp(-98*t))*exp(-9*t),.00054);
  // Inkjet, type slugs, brush, paper peel, old rotary press
  sample('splat',.185,(t,u,h,m,b,l,a)=>(b+.33*m+.38*l+.19*h)*exp(-52*t)+
    (sin(glide(t,917,143,60))+.51*l)*exp(-27*t)+.23*h*exp(-82*abs(t-.029)),.00052);
  sample('slug',.206,(t,u,h,m,b,l)=>.61*(m+b+.34*h)*exp(-93*t)+
    (.6*sin(711*u)+sin(1274*u)+.24*sin(2440*u))*exp(-34*t),.0003);
  sample('spray',.345,(t,u,h,m,b,l)=>(m+.7*h+b+.41*l+.51*sin(glide(t,628,1336,7)))*exp(-5*t),.019,.156);
  sample('rip',.477,(t,u,h,m,b,l)=>{
    const teeth=.74+.64*sin(glide(t,107,39,4))+.22*sin(u*117);
    return (.65*h+m+b+.8*l)*teeth*(1-.39*t)+.38*sin(glide(t,320,975,2))*exp(-8*t);
  },.005,.098);
  sample('roller',.592,(t,u,h,m,b,l,a)=>{
    const spool=glide(t,18,64,5),motor=.84*sin(3*spool)+.37*sin(6*spool);
    return (motor+.57*b+.92*l+.23*m+.38*a)*(.6+.42*sin(spool));
  },.028,.105);
  sample('woosh',.32,(t,u,h,m,b,l,a)=>(b+.94*l+.24*m+.64*a+.12*h+.36*sin(glide(t,470,102,7)))*(.78+.29*sin(11*u)),.051,.263);
  sample('grab',.276,(t,u,h,m,b)=>sin(glide(t,433,1172,27))*exp(-15*t)+.51*m*exp(-35*t),.007,.054,.096);
  sample('thump',.42,(t,u,h,m,b,l,a)=>(m+h+.89*b)*exp(-93*t)+
    (.73*l+.9*a+.45*b+sin(glide(t,341,59,41)))*exp(-12*t),.00036);
  sample('pain',.393,(t,u,h,m,b,l)=>{
    const p=glide(t,368,81,9.1);
    return fold(sin(p)+.8*sin(2.13*p)+.48*sin(3.1*p)+.61*b+.67*l)*exp(-7.4*t);
  },.001);
  sample('blast',1.158,(t,u,h,m,b,l,a)=>{
    const tear=exp(-62*t)+.49*exp(-58*abs(t-.057))+.19*exp(-33*abs(t-.147));
    return (.92*m+.82*h+.85*b+.55*l)*tear+(.78*b+1.17*l+1.33*a+sin(glide(t,177,42,25)))*exp(-5.48*t);
  },.00092,.235,.084);
  sample('grease',1.13,(t,u,h,m,b,l,a)=>{
    const p=glide(t,159,43,3.66)+.71*sin(6.6*u)+.23*sin(42*u);
    return fold(1.2*sin(p)+1.1*sin(2*p)+.94*sin(3*p)+.61*sin(7*p)+.46*b+.33*a)*exp(-1.9*t);
  },.013,.42,.168);
  // The Editor. A winding chest feeds a slightly mistuned rank of pipes.
  // Give the octave stops a few milliseconds to fill before the reed speaks.
  sample('pipes',1.96,(t,u,h,m,b,l)=>{
    const p=hz(53)*u+.023*sin(5.3*u),swell=.93-.04*sin(3.1*u);
    const wood=.69*sin(.5004*p)+sin(p)+.66*sin(1.998*p)+.26*sin(3*p+.6);
    const brass=.31*sin(4.002*p)+.24*sin(5.006*p)+.25*sin(6.001*p)+
                .17*sin(8.01*p)+.11*sin(9*p)+.095*sin(11.998*p);
    return fold(swell*(wood+brass*min(1,t*23))+.5*(b+.8*m)*exp(-43*t)+.044*l);
  },.019,.145,.258);
  sample('casting',1.21,(t,u,h,m,b,l,a)=>{
    const iron=sin(163*u)+.7*sin(411*u)+.65*sin(701*u)+.38*sin(1102*u);
    const teeth=(1-.42*sin(27*u))*(.52*b+.45*h+.3*m)*exp(-23*t);
    return .64*iron*exp(-6.5*t)+.28*sin(954*u)*exp(-3.8*t)
      +teeth+(1.4*sin(glide(t,172,48,42))+a+1.2*l)*exp(-9*t);
  },.001,.15,.235);
  // The Hound. Two band-limited throats form a bark that trails into air.
  sample('bark',.487,(t,u,h,m,b,l,a)=>{
    const p=glide(t,243,59,8.4)+.64*sin(32*u)+.4*sin(14*u)+.055*b;
    const howl=sin(p)+sin(2.017*p)+.76*sin(2.98*p)+.44*sin(4*p)+.54*sin(6.05*p)+.28*sin(9.11*p);
    return fold(howl+.3*l+.4*b+.2*m)*exp(-6.3*t)*(.9+.11*sin(24*u))+
      .17*(l+2*a)*exp(-3.6*t);
  },.008,.157,.12);
  sample('saw',.568,(t,u,h,m,b,l)=>{
    const blade=glide(t,728,138,4),chatter=.57+.39*sin(blade*.085);
    const whine=sin(blade+.33*sin(2.79*blade))+.41*sin(1.98*blade);
    return fold(chatter*(.72*whine+1.2*b+m*.73+h*.45)+(l+1.27*m)*exp(-29*t))*exp(-3.26*t);
  },.002,.141,.07);
  function prime(budget){
    while(pending.length&&budget.timeRemaining()>3){
      if(pending[0](2048))pending.shift();
    }
    if(pending.length)window.requestIdleCallback(prime);
  }
  if(window.requestIdleCallback)window.requestIdleCallback(prime);
  else if(window.setTimeout){
    const pump=()=>{
      if(!pending.length)return;
      if(pending[0](6144))pending.shift();
      if(pending.length)window.setTimeout(pump,1);
    };
    window.setTimeout(pump,1);
  }
  function unpack(){
    // An immediate start can beat the title's idle synth. Finish in small
    // slices instead of blocking the first input while building every sample.
    if(pending.length&&window.setTimeout){
      for(let i=0;i<3&&pending.length;i++)if(pending[0](2048))pending.shift();
      if(pending.length){window.setTimeout(unpack,2);return}
    }
    while(pending.length)pending.shift()(Infinity);
    for(const [key,values] of Object.entries(pcm)){
      const buf=ac.createBuffer(1,values.length,R);
      buf.getChannelData(0).set(values);bank[key]=buf;delete pcm[key];
    }
    on();
  }
  function play(id,t,v,rate=1,pan=0,span=0,bus=score,release=.056){
    const source=ac.createBufferSource(),g=ac.createGain();
    source.buffer=bank[id];source.playbackRate.value=rate;g.gain.value=v;
    const d=span?min(span,source.buffer.duration/rate):source.buffer.duration/rate;
    if(span){
      g.gain.setValueAtTime(v,t+d-min(d*.43,release));
      g.gain.linearRampToValueAtTime(0,t+d);
    }
    source.connect(g);
    if(pan && ac.createStereoPanner){
      const p=ac.createStereoPanner();p.pan.value=pan;g.connect(p);p.connect(bus);
    } else g.connect(bus);
    active.set(source,{bus,end:t+d});source.onended=()=>active.delete(source);
    source.start(t); if(span)source.stop(t+d);
  }
  const base={pipes:53,vibes:76,drive:53,slap:37,pull:37,clav:61,tines:63,horn:70,bone:58,wah:61};
  function tone(id,n,t,v,d=0,p=0,bus=score){
    play(id,t,v,2**((n-base[id])/12),p,d,bus,id==='tines'?.13:id==='pipes'?.112:id==='slap'?.017:.042);
  }
  // Root, lower fifth, then the four voices of each keyboard voicing.
  const chords={
    Em:[40,35,55,59,62,66],A:[33,40,55,61,64,66],
    C:[36,31,55,59,62,64],B:[35,42,57,63,66,74],
    G:[31,38,54,59,62,69],Am:[33,40,55,60,64,71],
    D:[38,33,54,60,64,71],F:[41,36,57,60,64,67],
    Eb:[39,34,55,58,61,65],E:[40,35,56,61,63,66],
    Fm:[42,37,57,61,64,68],Fs:[42,37,58,61,64,68],
    Cm:[37,32,56,59,64,68],Bm:[35,42,57,62,66,73],
    Ab:[32,39,54,60,63,70],Bb:[34,41,56,62,65,67],
    Bd:[35,42,57,60,63,66],Es:[40,35,56,60,62,67],
    Ebl:[40,35,55,56,62,67],Dm:[38,33,53,57,60,64]
  };
  // Capital letters are up an octave. x = A sharp, s = G sharp,
  // h = C sharp, i = D sharp, f = F sharp, n = F natural.
  const notes={m:55,k:57,l:59,c:60,h:61,d:62,i:63,e:64,n:65,f:66,g:67,s:68,a:69,x:70,b:71,
    C:72,H:73,D:74,I:75,E:76,N:77,F:78,G:79,S:80,A:81,X:82,B:83};
  function chart(rows){
    return rows.map(s=>{
      const [name,...groups]=s.split(' '),line=groups.join('');
      if(!chords[name]||line.length!==16||[...line].some(c=>!notes[c]&&c!=='.'&&c!=='-'))throw Error(s);
      return {chord:chords[name],line};
    });
  }
  const masthead=chart([
    'Em e..g -.a. -b.. .-ag','A f..e ---- d..e .gf.',
    'Em e..g -.a. -D.. .-ba','B f..i ..-l ..d. i.-.',
    'C g.b. ..D. -E.. .-Db','G a... .... --g. -f.d',
    'Am e..g .ab. ..C. b.-a','B f... -.D. i... .-di',
    'Em E..D .-b. -a.g ..e.','A f.-e ---- f..e .-fa',
    'Em b.g. ..e. -d.e ..g.','G b..a -.b. -D.. ....',
    'C E... D..b -g.. .-ab','D C..a ..f. -d.. .-ef',
    'B i..f .ab. ..D. -if.','Bd a... .... -i.. .-di'
  ]);
  const edition=chart([
    // Opening run, short stabs answered by bass and three-note fills.
    'Em e..g -.a. -b.. .-ag','A f..e ---- --d. e.gf',
    'Em e..g -.a. -D.. .-ba','B f..i ---- -.D. b..a',
    'C g..b -.D. -E.. .-DG','D F..E ..D. ---- -.ab',
    'Am C..b a.-g .-e. ..ga','B b..a .-f. i.-l ..di',
    // Delivery route, Wah against the horn section.
    'Em b.-b .-a. .geb ....','G a.d. .-f. g.-a ..bd',
    'A H.-H .-b. .afH ....','Em b.g. .-d. e.-g ..ab',
    'C E..D .-b. g..e ....','Am C..b .-a. g..e ..ga',
    'Fs x..H .-E. ..F. E..H','B D.-b ..a. f..i ..di',
    // Late city, an open eight with a new key center.
    'Fm f..a ..b. -H.. ....','Bm D... .-H. -a.. .-ga',
    'E B..S -.F. E..I ..HF','A E... .... .-H. b.af',
    'Dm a..C .-E. ..N. ..ED','G b..a .-g. ..d. g.ab',
    'C E..D -b.g .-eb ..D.','B I..F ..a. .-b. -afi',
    // Return to the opening hook.
    'Em e..g -.a. -b.. .-ag','A f..e ---- --g. a.xb',
    'Em E..D -.b. -g.. .-ef','Es g..s -.b. -D.. ..DC',
    'Am E..C .-a. .-eg ..ab','D D..C .-a. .-fa ..CD',
    'G b..a g.-f .-da ..g.','B f..i ---- b.ag f.id'
  ]);
  // A two-note bark becomes a big-band chase. The middle eight gives
  // the growling lower brass a chance to lead the line.
  const track=chart([
    'Am a.-a -.C. -E.D .-Ca','D f.-f -.a. -D.C .-af',
    'Am a.-a -.C. -E.G .-ED','E b.-b -.s. -e.g .-sb',
    'F a.C. -E.G -.E. D..C','G b.D. -F.A -.G. F..D',
    'Am E.C. -a.b C..b a.-g','E s..e -s.b D..H b.sb',
    'Am k..c -e.. -g.e ..dc','Bb x.-n -d.. -n.g ..ax',
    'Am a..g -e.. -d.c ..ek','G m.-l -d.. -g.a ..lb',
    'F n.a. C..E ...D .-Ca','Fm f.a. H..E ...D .-Ha',
    'G g.b. D..F -a.b D..F','E s.b. D..E -D.b s.eg',
    'Am a.-a -.C. -E.D .-Ca','D F..D -a.. C.D. F.-E',
    'Am E.-E -.G. -A.G .-EC','E b.s. -b.D E..D .-sb',
    'F C.a. n.a. C.-E ..CD','G D.b. g.b. D.-F ..DE',
    'Am E.G. A..G E.D. C..a','E b..s -e.b .-sb D.bs'
  ]);
  const press=chart([
    'Ebl e.-e -g.a x.b. -.Db','F n.-n -g.a C..b a.gn',
    'Ebl e.-e -g.a x.b. -.DE','B I.F. ..D. b.a. -if.',
    'Am C.C. -b.a g..e -ag.','Bb x.x. -a.g n..d -gn.',
    'C g.b. -D.E ..G. E.D.','Bd I..F -I.C a.f. i.id',
    'Em E.b. .-D. g..a -xbb','D D.a. .-C. f..e -fd.',
    'C C.g. .-b. e..d -eg.','B b.f. .-a. i..d -ifl',
    'Bb x..n -.d. -x.. -an.','A a..e -.h. -a.. -gf.',
    'Ab s..i -.c. -s.. -fi.','B f..i ..D. b.ag f.id',
    'Fm f.-f -a.b H.E. -.FH','G g.-g -a.b D..H b.ag',
    'Fm f.-f -a.b H.E. -.EF','Fs E.F. ..H. x.s. -fs.',
    'Bm D..H -b.a f.b. -ab.','C E..D -C.b g.C. -bc.',
    'D F..E -D.C a.b. -CD.','B I..F -I.D b.a. f.if',
    'Em E... -.D. b..g -.ab','G D... -.b. a..g -.dg',
    'Am C... -.b. a..e -.ga','B b..a -f.i -.fi ..b.',
    'Em e..g -.a. -b.. .-ag','C E..D -b.g ..e. -b.D',
    'D F..E -D.a -.CD ..EF','B I..D .-b. a..f .-di'
  ]);
  const tunes={title:masthead,play:edition,boss:press,
    clear:chart(['D f..a .-C. D.a. -D..','Em E... .... .... ....']),
    win:chart(['C e..g -.b. -D.. --b.','D a.C. ..D. -E.F -a.b','E E... .... .... ....']),
    lose:chart(['Am C..b .-a. --g. e...','Bd i... .... l..d ....','Em e... .... .... ....'])};
  const bpm={title:109,play:132,boss:157,clear:158,win:145,lose:86};
  const short=()=>scene==='clear'||scene==='win'||scene==='lose';
  // Bass shapes specify subdivision, scale position, gate, emphasis.
  const riffs=[
   [[0,0,2.63],[3,1,1.12],[6,2,1.45],[8,0,1.41],[10,3,.86],[11,2,.92],[14,1,1.33],[15,4,.8]],
   [[0,0,2.38],[3,2,1.46],[5,1,.99],[7,0,2.12],[10,2,1.24],[13,0,.85],[14,4,1.35]],
   [[0,0,2.91],[4,1,1.39],[6,2,1.16],[8,0,2.4],[11,2,1.33],[13,1,1.18],[15,4,.92]],
   [[0,0,2.15],[3,1,.98],[4,2,1.42],[7,3,1],[8,0,1.68],[11,1,1.54],[13,2,1.37],[15,4,.9]]
  ];
  const feet=[[0,3,6,8,11],[0,2,7,10,14],[0,6,8,10,13],[0,3,7,8,11,14]];
  const sprint=[[0,3,6,8,11,14],[0,3,6,9,10,14],[0,3,6,8,11,14],[0,2,6,8,9,12,14]];
  const tread=[[0,2,8,10,11],[0,1,6,8,11,14],[0,2,8,10,11],[0,1,6,7,8,10,14]];
  // The sting is scored against the cut. Ten divisions to the close-up
  // at 1.02 s, then 24 divisions to the release back to the arena at 3.5 s.
  // These cues share the music bus so a skip can cancel them mid-phrase.
  function reveal(i,t,d){
    const dog=act==='hound';
    if(!i){
      play('kick',t,.192,.84);
      play('woosh',t,.18,.55,.22);
      if(dog){
        play('bark',t+.06,.22,.72,-.31);
        play('bark',t+.32,.174,.92,.2);
        play('grease',t,.092,1.25);
        tone('pull',33,t,.135,d*4.18);
      }else{
        play('casting',t,.17,.71,-.19);
        play('roller',t+.13,.137,.65,.09);
        tone('pipes',40,t,.129,d*9.8);
        tone('pipes',47,t+.071,.076,d*8.2,.25);
      }
    }
    if(i<10){
      if(i===3||i===5||i===7||i===8)play('tom',t,.094+i*.007,1.66-i*.112,-.52+i*.09);
      if(i===6)play('rip',t,.088,1.29,-.51);
      if(i===7)play('woosh',t,.237,.84,.12);
      if(i===9)play('snare',t,.106,1.36);
      return;
    }
    const j=i-10;
    if(j===0||j===8||j===16){
      const r=dog?[33,38,40][j/8]:[40,41,35][j/8];
      play('kick',t,.157,.88);tone('slap',r,t,.154,d*6.7);
      if(!dog){
        play('casting',t+.016,.104,j===16?.66:.91,.31);
        const notes=j===0?[40,47,55,62]:j===8?[41,48,57,60]:[35,47,57,63];
        notes.forEach((n,k)=>tone('pipes',n,t+.009*k,k?.073:.11,d*7.96,(k%2?.28:-.3)));
      }else if(j)play('bark',t+.076,.096,j===8?1.13:.89,.23);
    }
    if([4,12,20,22,23].includes(j))play('snare',t,.159,1+j*.009,-.16);
    if([3,6,11,14,18].includes(j))play('kick',t,.132,.92);
    if(j%2===0)play('tick',t+.009,.065,.89,.39);
    if(!dog&&j%4===2)play('slug',t,.086,.48,-.4);
    const line=dog
     ?[69,0,0,69,0,0,72,0,74,0,0,69,0,0,72,0,71,0,68,0,64,68,71,74]
     :[64,0,0,0,0,0,66,67,69,0,0,0,0,0,72,0,71,0,0,0,66,69,66,63];
    if(line[j]){
      const gate=(j>=20?.87:j%8===0&&!dog?5.84:j%8===0?2.73:1.38)*d;
      tone('bone',line[j]-12,t+.012,.115,gate,-.29);
      tone('horn',line[j],t,dog?.142:.107,gate,.15);
      if(dog&&j%8===0)tone('wah',line[j]-12,t,.13,d*2.1,.43);
    }
  }
  function arrange(i,when,d){
    const song=tunes[scene],bar=Math.floor(i/16)%song.length,e=i%16,part=bar>>3;
    const {chord:c,line}=song[bar],after=song[(bar+1)%song.length].chord;
    const quiet=scene==='title',rush=scene==='boss',sting=short(),final=sting&&bar===song.length-1;
    const fill=bar%4===3,turn=bar%8===7,bridge=part===2;
    const stamp=rush&&act==='editor',dog=rush&&act==='hound';
    const t=when+(e%2?(rush?.005:.013):0)+(e?.005*random():0);
    const hit=(id,v,rate=1,p=0,delay=0)=>play(id,t+delay,v,rate,p);
    const chord=(id,gain,len,pan,offset=0,n=4)=>{
      for(let j=0;j<n;j++)tone(id,c[2+j],t+offset+.004*j,gain,len*d,pan);
    };
    const beat=(bar+(part===1?1:0))%4;
    if(!e&&(final&&scene!=='lose'||!sting&&bar%8===0))hit('crash',quiet?.05:.088,1,.28);
    if(final){
      if(e)return;
      hit('kick',.16);tone('slap',c[0],t,.163,d*11);
      chord('tines',.077,14,-.22);
      tone('horn',notes[line[0]],t,.09,.69,.19);
      return
    }
    if(sting){
      if(e%4===0)tone('slap',c[(e/4)%2],t,.126,d*3.2);
      if(e===0||e===6||e===10)chord('tines',.064,4,.32);
      if(scene!=='lose'){
        if(e%8===0||e===11)hit('kick',.14);
        if(e%8===4)hit('snare',.132);
        if(e%2===1)hit('tick',.045,.87);
      }
    }else{
      // The anticipations move between guitar, bass and keys across each phrase.
      const root=c[0],walk=after[0]+(after[0]<=root?1:-1);
      for(const [pos,k,dur] of riffs[beat])if(pos===e){
        const note=[root,c[1],root+12,root+10,walk][k];
        const v=(k===0?.165:k===2?.135:k===1?.124:.105)*(quiet?.83:1);
        tone(k===2||k===3?'pull':'slap',note,t,v,dur*d);
      }
      if((stamp?tread:dog?sprint:feet)[beat].includes(e)||(rush&&!act&&e===9))
        hit('kick',e?.14:.178,(stamp?.86:1)+random()*.036);
      if(stamp&&(e===0||e===8||e===11&&fill)){
        hit('casting',e?.069:.103,e===8?.96:.74,e===8?-.28:.31);
        hit('tom',.13,e===8?.72:.63,-.15,.022);
      }
      if(dog&&(e===3||e===6||e===11||e===14)&&!turn){
        hit('rim',.084,e===3||e===11?1.23:.93,.29);
        if(!bridge||bar%2)tone('wah',root+19,t,.069,d*.97,-.32);
      }
      // Keep the tempo stable and open up the arrangement as armor changes.
      if((dog||stamp)&&phase){
        if(e===0||e===8){
          tone(dog?'bone':'pipes',root+12,t,.081,(phase===1?4:6)*d,-.18);
          if(phase===2)tone(dog?'wah':'pipes',root+19,t+.009,.055,d*2.2,.34);
        }
        if(phase===2&&(e===2||e===7||e===13)){
          if(dog)hit('tom',.096,e===2?1.07:e===7?.89:.73,-.36+.064*e);
          else hit('casting',.061,e===13?.75:1.17,-.32);
        }
      }
      if(e%8===4){
        hit('snare',quiet?.175:.261,.98+random()*.05,-.09,.007);
        hit('clap',.108,.92,.22,.016)
      }
      if((e===7&&bar%2||e===10&&fill||e===15&&bar%2===0)&&!turn)hit('snare',.058,1.09,-.23);
      if(e===14&&!turn||e===6&&bar%2===1)hit('open',.091,1.18,.37);
      else if(e%2===0||e===3||e===11||rush&&e%4===1)hit('tick',e%4===2?.095:e%2===0?.058:.041,.956+.16*random(),.36);
      if(turn&&e>=12){
        hit('tom',e===13?.105:.143,1.42-(e-12)*.23,.31-(e-12)*.23);
        if(e===15)hit('snare',.074,1.16,.16,.35*d);
      }
      if(stamp){
        // Sustained open fifth on the pedals. Each pair of short offbeat
        // punches answers the brass like a second, higher manual.
        if(!e){
          tone('pipes',root,t,.082,d*14.7,-.08);
          tone('pipes',root+7,t+.013,.055,d*9.2,.11);
        }
        if(e===0||e===6||e===10||turn&&e===14){
          chord('pipes',e?.045:.059,e===0?5.47:e===10?4.15:1.75,-.24,.013,3);
        }
        if(e===3||e===11)hit('slug',.071,.51,.41);
      }else if(e===0||e===6||e===(bridge?11:14)){
        const gate=quiet||bridge?e?4.35:7.12:e===0?3.7:1.67;
        chord('tines',quiet?.06:.050,gate,.27);
      }
      if((e===2||e===9||e===11||e===15&&!fill)&&!quiet&&!stamp){
        chord('wah',rush?.048:.042,e===2||e===11?1.35:.81,-.45,.006,3);
      }else if(e===5||e===13||rush&&e===1)hit('wack',.058,1+random()*.23,-.41);
      if(e===7||e===10&&bar%2===0||e===3&&part===1)
        tone('clav',c[e===7?3:4],t,.074,d*1.04,.36);
    }
    // Stagger the two lines so a player who rescues both plates hears
    // the two halves complete one another without displacing the tune.
    if(!quiet&&!sting){
      if(inks&1){
        let j=(bar%2?[6,11,13,15]:[1,3,6,10]).indexOf(e);
        if(j!==-1){
          const m=c[(bar%2?[4,5,4,3]:[3,4,5,4])[j]]+12;
          tone('vibes',m,t+.006,j===2?.084:.073,3.2*d,.51);
        }
      }
      if(inks&2){
        let j=(bar%2?[0,3,8,10]:[0,5,8,14]).indexOf(e);
        if(j!==-1){
          const m=[c[0]+12,c[1]+12,c[0]+12,c[0]+22][j];
          tone('drive',m,t,.087,(j===0?3.14:1.52)*d,-.49);
          if(j%2===0)tone('drive',m+7,t+.008,.058,1.51*d,-.29);
        }
      }
    }
    const note=notes[line[e]];
    if(!note)return;
    let len=1;while(line[e+len]==='.')len++;
    const span=d*(len+.02),accent=(len===1?.72:1)*(e===0?1.08:1);
    const voice=stamp&&part===1?'pipes':quiet&&bar<8?'tines':part===1&&!rush?'wah':bridge&&!rush?'clav':'horn';
    tone(voice,note,t,.133*accent,span,.09);
    if(voice==='horn'&&scene!=='lose'&&(len>=2||rush||e===0)){
      tone('bone',note-12,t+.009,.086*accent,span+.02,-.26);
      if(len>=3&&!quiet||rush&&e===0){
        let harmony=c.slice(2).filter(p=>p<note-2&&p>=note-9).at(-1);
        if(harmony)tone('horn',harmony,t+.016,.063*accent,span,.28)
      }
    }else if(voice==='pipes'){
      tone('pipes',note-12,t+.011,.088,span+.045,.28);
      if(e%4===0)tone('bone',note-12,t,.093,span,-.31);
    }else if(!quiet&&len>=3){
      tone('horn',note,t+.015,.072,span+.012,-.19);
    }
  }
  function tick(){
    if(!running)return;
    const now=ac.currentTime,d=15/bpm[scene];
    if(nextAt<now-.025)nextAt=now+.005;
    while(nextAt<now+.147){
      if(revealing){
        if(step>=34)break;
        const interval=step<10?.102:2.48/24;
        reveal(step++,nextAt,interval);nextAt+=interval;continue;
      }
      if(short()&&step>=tunes[scene].length*16){
        clearInterval(clock);clock=0;break;
      }
      arrange(step++,nextAt,d);nextAt+=d;
    }
  }
  function on(){
    if(!ac||!bank.slap||running||muted||paused||hidden)return;
    running=true;
    // Give the encounter its synchronous dog/press selection before queuing
    // any generic boss voices. Other modes start in the first audio block.
    nextAt=ac.currentTime+(scene==='boss'&&!act ? .157 : .013);
    score=ac.createGain();score.gain.value=.86;score.connect(out);
    // Small room return, with the upper harmonics gently damped.
    room=ac.createDelay(1);room.delayTime.value=30/bpm[scene];
    const wall=ac.createBiquadFilter(),returnGain=ac.createGain();
    wall.frequency.value=3250;returnGain.gain.value=.129;
    score.connect(room);room.connect(wall);wall.connect(returnGain);returnGain.connect(out);
    fxBus.gain.setTargetAtTime(.87,ac.currentTime,.006);
    clock=setInterval(tick,31);tick();
  }
  function off(quiet){
    if(!ac)return;
    clearInterval(clock);clock=0;
    const now=ac.currentTime;
    if(running){
      score.gain.setTargetAtTime(0,now,quiet?.006:.026);
      room.disconnect();running=false;
    }
    if(quiet)fxBus.gain.setTargetAtTime(0,now,.006);
    for(const [voice,{bus,end}] of active){
      if(quiet||bus===score){
        const cut=now+(quiet?.031:.137);
        if(end>cut)voice.stop(cut);
        active.delete(voice);
      }
    }
  }
  function transport(){if(muted||paused||hidden)off(true);else on();}
  function init(){
    try{
      if(!ac){
        const Audio=window.AudioContext||window.webkitAudioContext;
        if(!Audio)return;
        ac=new Audio({latencyHint:'interactive'});
        out=ac.createGain();fxBus=ac.createGain();
        const limiter=ac.createDynamicsCompressor();
        limiter.threshold.value=-12;limiter.ratio.value=4;limiter.knee.value=10;
        limiter.attack.value=.005;limiter.release.value=.114;
        out.gain.value=.89;
        fxBus.connect(out);out.connect(limiter);limiter.connect(ac.destination);
        unpack();
      }
      if(ac.state==='suspended'||ac.state==='interrupted')ac.resume().catch(()=>{});
      on();
    }catch(error){console.warn('Audio unavailable',error);}
  }
  function mode(value){
    if(value==='title'||(value==='play'&&(scene==='lose'||scene==='win')))inks=0;
    if(value===scene||!Object.prototype.hasOwnProperty.call(tunes,value))return;
    off(false);scene=value;step=0;act='';revealing=false;phase=0;
    tunes.boss=press;bpm.boss=157;
    if(scene==='title'){round=duel=chain=0;lastCatch=-1;}
    if(scene==='play')step=[0,256,128,384][round++%4];
    if(scene==='boss')step=[0,256][duel++%2];
    on();
  }
  function bossCue(which){
    if(scene!=='boss')return;
    if(which==='fight'){
      if(!revealing)return;
      off(false);revealing=false;
    }else{
      if(revealing)return;
      off(false);revealing=true;
      const dog=which==='dogIntro';
      act=dog?'hound':'editor';bpm.boss=dog?166:148;
      tunes.boss=dog?track:press;
    }
    step=0;on();
  }
  const gap={shot:.049,ice:.113,blast:.103,enemy:.099,hit:.053,break:.081,coin:.095,telegraph:.212,
    boom:.154,kill:.111,pop:.076,shield:.064,combo:.27,select:.062,click:.046};
  // In gun order. Pair each trigger transient with its own mechanical tail.
  // The shot rate and gun sway never depend on the music clock.
  const triggers=[
    [['splat',.166,1],['slug',.042,1.64,.034]],
    [['rip',.117,2.42],['woosh',.151,1.59,.041]],
    [['thump',.23,.81],['rip',.148,1.55,.019],['wack',.086,1.36,.077]],
    [['splat',.156,1.47],['rim',.086,.86,.011]],
    [['tom',.151,2.23],['slug',.102,.79],['grab',.06,.77,.043]],
    [['slug',.154,.91],['clap',.144,1.55,.022],['slug',.101,1.26,.058]],
    [['thump',.23,.66],['blast',.116,1.1,.024],['spray',.132,.81,.052]],
    [['snare',.174,.74],['grab',.102,1.53],['casting',.076,1.77,.053]],
    [['woosh',.165,1.24],['rim',.087,.52,.024],['spray',.131,1.51,.074]],
    [['kick',.179,.82],['woosh',.163,.89,.019],['rip',.13,1.11,.05]],
    [['splat',.091,1.99],['slug',.065,1.35,.008]],
    [['grab',.079,.84,0,-.41],['grab',.07,1.26,.02,.41],['splat',.127,1.44]],
    [['thump',.176,.84],['roller',.085,1.34],['slug',.09,.61,.23]],
    [['grab',.11,.57],['grease',.085,2.65,.01],['slug',.096,1.83,.027]],
    [['splat',.18,.64],['rip',.101,1.56,.028],['splat',.099,1.69,.079]],
    [['roller',.122,2.51],['rim',.098,.46,.012,-.33],['slug',.079,.72,.04,.34]],
    [['splat',.153,1.24],['snare',.17,1.36,.034],['spray',.074,1.69,.058]],
    [['slug',.14,1.29],['tom',.128,2.45,.006],['rim',.091,1.44,.062]],
    [['spray',.085,1.31],['thump',.091,1.83,.012]],
    [['thump',.156,1.2],['grease',.108,1.81,.024],['grab',.084,1.48,.121]],
    [['grab',.088,.66,.03,-.32],['woosh',.157,1.44],['grab',.079,.99,.19,.28]],
    [['thump',.177,1.31],['clap',.17,.84,.014],['rip',.089,.95,.024],['crash',.044,1.44]],
    [['rip',.127,2.25,0,-.24],['rip',.094,2.08,.041,.25],['wack',.133,.79,.074]],
    [['blast',.168,.73],['grab',.103,.57,.032],['casting',.11,1.32,.055],['woosh',.14,.61,.084]]
  ];
  gap.shot10=.033;gap.shot18=.056;
  let lastCatch=-1,chain=0;
  function fx(key){
    if(key==='start')inks=0;
    if(key==='cyan')inks|=1;
    if(key==='red')inks|=2;
    if(key==='dogIntro'||key==='pressIntro'||key==='fight')bossCue(key);
    if(key==='boss'&&act&&!revealing)phase=min(2,phase+1);
    if(!ac||!running||muted||paused||hidden)return;
    const now=ac.currentTime;
    if(now-(fired[key]??-10)<(gap[key]||.073))return;
    fired[key]=now;
    const bend=.938+random()*.123,pan=random()*.47-.235;
    const s=(id,v,rate=1,delay=0,p=pan)=>play(id,now+delay,v,rate,p,0,fxBus);
    const run=(id,notes,d,v)=>notes.forEach((n,i)=>tone(id,n,now+i*d,v,.4,pan,fxBus));
    if(key.length>4&&key.startsWith('shot')){
      const kit=triggers[Number(key.slice(4))];
      if(kit){
        for(const [id,v,rate,delay,p] of kit)s(id,v,rate*bend,delay,p);
        return;
      }
    }
    switch(key){
      case 'shot':s('splat',.166,bend);s('slug',.042,1.64,.034);break;
      case 'ice':s('spray',.147,bend*1.18);s('woosh',.117,bend*1.59);break;
      case 'blast':s('thump',.246,bend);s('splat',.158,.76,.034);s('rip',.063,2.43,.043);break;
      case 'enemy':s('splat',.08,bend*.627);break;
      case 'hit':s('slug',.139,bend);break;
      case 'break':s('rip',.18,1.69);s('slug',.121,.58,.013);s('thump',.121,1.24,.047);break;
      case 'roll':s('woosh',.261,bend);s('spray',.07,bend*1.47,.081);break;
      case 'hurt':s('pain',.213,bend);s('thump',.183,.65);s('snare',.103,.69,.014);break;
      case 'kill':s('blast',.214,bend*1.67);s('rip',.125,1.81,.037);break;
      case 'pop':s('splat',.127,bend*1.68);break;
      case 'boom':s('blast',.357,bend);s('blast',.105,bend*.93,.162,-.29);s('rip',.103,.82,.112,.31);break;
      case 'boss':s('grease',.231,.87);s('thump',.189,.81,.015);s('blast',.13,.74,.189);break;
      case 'bossHit':
        s('blast',.237,.9);s('crash',.161,.81,.004,.19);
        if(act==='hound'){s('bark',.194,.62,.02,-.16);s('rip',.153,1.39,.067,.21)}
        else{s('casting',.192,.71,.026,-.21);s('roller',.129,1.13,.045,.23)}
        break;
      case 'fight':
        s('thump',.172,.78);s('crash',.113,1.03,.016,-.31);
        s(act==='hound'?'bark':'casting',.135,act==='hound'?1.19:1.22,.033,.23);
        break;
      case 'open':
        s('slug',.128,.73,.001,-.44);s('slug',.107,.62,.043,.39);
        s('roller',.181,1.62,.019);s('casting',.157,.76,.289,-.17);s('thump',.151,.7,.311);
        break;
      case 'gun':
        s('slug',.166,1.03,0,-.17);s('rip',.089,2.84,.014,.22);
        s('slug',.146,.76,.108);s('thump',.144,1.54,.121);s('rim',.078,1.37,.129);
        break;
      case 'saw':
        s('thump',.219,.85);s('saw',.219,bend,.014);s('casting',.101,bend*1.38,.041);
        break;
      case 'cut':
        s('rip',.203,1.56,0,-.45);s('slug',.164,.54,.023);
        s('casting',.172,1.68,.043,.32);s('snare',.083,.68,.092);
        break;
      case 'howl':
        s('bark',.244,bend*.91,0,-.12);s('bark',.125,bend*.65,.031,.18);
        s('woosh',.12,1.31,.048);break;
      case 'telegraph':s('rim',.122,.654);s('rim',.119,.97,.098);break;
      case 'coin':s('slug',.077,1.28);tone('tines',88,now,.059,.16,pan,fxBus);break;
      case 'glance':s('rim',.101,.69);s('slug',.082,1.31,.027);break;
      case 'salvo':s('spray',.137,.61);run('clav',[64,71,74,78,83],.035,.103);break;
      case 'shield':
        chain=now-lastCatch<.51?min(5,chain+1):0;lastCatch=now;
        s('grab',.075,1+.05*chain);
        tone('tines',[64,67,71,74,78,83][chain],now,.094,.51,pan,fxBus);break;
      case 'combo':run('clav',[76,79,83],.047,.102);s('spray',.105,1.32);break;
      case 'upgrade':run('horn',[64,67,71,74],.049,.084);s('snare',.101,.94,.154);break;
      case 'heal':run('tines',[67,71,74,78],.078,.13);break;
      case 'select':s('rim',.114,1.15);s('wack',.061,1.4,.01);break;
      case 'click':s('slug',.163,.82);s('rim',.078,1.1,.048);break;
      case 'start':s('snare',.169,.951);s('rip',.111,1.91,.034);break;
      case 'wave':s('woosh',.139,.79);s('rim',.112,.84,.069);s('rim',.113,1.27,.148);break;
      case 'door':s('slug',.135,.67);s('roller',.14,1.63,.035);s('thump',.125,1.38,.338);break;
      case 'zip':s('rip',.196,1.24,0,-.27);s('rip',.101,1.54,.094,.32);s('wack',.117,.66,.339);break;
      case 'stamp':s('roller',.196,1.03);s('slug',.109,.54);s('thump',.215,.89,.51);s('snare',.086,1.34,.53);break;
      case 'cyan':s('wack',.099);run('vibes',[71,74,76,78,83],.051,.124);break;
      case 'red':s('thump',.149);run('drive',[47,50,52,59],.048,.114);run('wah',[59,62,64,71],.048,.071);break;
      case 'edit':s('wack',.093);run('wah',[59,62,64,71],.057,.093);run('tines',[71,74,76,83],.057,.083);break;
    }
  }
  document.addEventListener('visibilitychange',()=>{hidden=document.hidden;transport();});
  return {init,mode,fx,mute(value){muted=!!value;transport();},pause(value){paused=!!value;transport();}};
})();
