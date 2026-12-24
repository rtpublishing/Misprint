using UnityEngine;
using System.Collections.Generic;
using V=UnityEngine.Vector2;
using static UnityEngine.Mathf;

public partial class Misprint {
    class Foe {
        public char kind,pattern; public V pos,vel,target,dir,origin,step;
        public float flank,rethink;
        public float stride,performed=-100,rollHit=-10;
        public float hp,max,r,timer,age,flash,cold,angle,aux,prev;
        public int state,phase,guard,seq,count;public bool boss,dead;
        public List<V> pins=new List<V>();
    }
    class Slug {public V pos,vel;public float r,delay,curve,life;public Plate volley;}
    class Slick {public V a,b;public float life;}
    List<Foe> foes=new List<Foe>();
    List<Slug> shots=new List<Slug>();
    List<Slick> streaks=new List<Slick>();
    Foe giant;
    float trainX,trainTime,rollLength,rollCool;
    float[] ammoCredit=new float[24];
    int chargeShots;
    bool OnGround(V p){
        foreach(var a in street.runs)if(a.Has(p))return true;
        return bridge[room]&&street.span.Has(p);
    }
    bool Floor(V p,float radius=0)=>OnGround(p)&&(radius<=0||(OnGround(p+X*radius)&&OnGround(p-X*radius)&&OnGround(p+Y*radius)&&OnGround(p-Y*radius)));
    void SnapFloor(ref V p,float radius){
        if(Floor(p,radius))return;
        float d=float.MaxValue;V best=V.zero;
        foreach(var a in street.runs){
            if(a.x2-a.x<radius*2||a.y2-a.y<radius*2)continue;
            V q=new V(Clamp(p.x,a.x+radius,a.x2-radius),Clamp(p.y,a.y+radius,a.y2-radius));
            if((q-p).sqrMagnitude<d){best=q;d=(p-q).sqrMagnitude;}
        }
        p=best;
    }
    bool Allowed(V q,float radius,bool crush){
        if(!Floor(q,radius))return false;
        if(room==0&&Abs(q.x)<(InRun?109:247)+radius&&q.y>-142-radius&&q.y<11+radius)return false;
        foreach(var b in street.cover)if(b.life>0&&(b.pos-q).sqrMagnitude<(radius+31)*(radius+31)){
            if(!crush||b.iron)return false;Break(b);
        }
        return true;
    }
    bool MoveBody(ref V p,V delta,float radius,bool crush=false){
        V q=p+delta;if(Allowed(q,radius,crush)){p=q;return false;}
        // Project movement onto a round cover edge before trying square wall slides.
        // Moving on a diagonal can otherwise wedge both axes against a crate.
        if(!crush&&delta.sqrMagnitude>0)foreach(var b in street.cover){
            if(b.life<=0)continue;
            V edge=q-b.pos;float size=radius+31;
            if(edge.sqrMagnitude>=size*size||edge.sqrMagnitude<.001f)continue;
            V contact=b.pos+edge.normalized*(size+.015f);
            if((contact-p).sqrMagnitude<delta.sqrMagnitude*1.08f&&Allowed(contact,radius,false)){
                p=contact;return true;
            }
        }
        q=p+X*delta.x;if(Allowed(q,radius,crush))p=q;
        q=p+Y*delta.y;if(Allowed(q,radius,crush))p=q;
        return true;
    }
    void Break(Cover b){
        b.brokenAt=t;b.life=0;Burst(b.pos,b.can?red:gold,14);Sound(b.can?"boom":"break");
        if(!b.can)return;
        if(ink<6){ink++;Burst(b.pos,cyan,6);}
        Shake(9);Boom(b.pos,gold,166);LightPulse(b.pos,gold,445,.32f);
        Strike(b.pos,gold,4,6,.03f,(b.pos-hero).normalized);
        foreach(var f in foes)if(!f.dead&&(f.pos-b.pos).magnitude<164+f.r)Hit(f,85,1);
        if((hero-b.pos).magnitude<126)Hurt(b.pos);
        foreach(var c in street.cover)if(!c.iron&&c.life>0&&(c.pos-b.pos).magnitude<135)Break(c);
    }
    bool ShotWall(V p,float dmg){
        foreach(var b in street.cover)if(b.life>0&&(b.pos-p).sqrMagnitude<36*36){b.life-=dmg;if(b.life<=0&&!b.iron)Break(b);else Burst(p,cream,3,105);return true;}
        return false;
    }
    const int N=83,stepSize=41;
    int[] paths=new int[N*N],queue=new int[N*N];
    static readonly int[] sides={1,-1,N,-N};
    int Cell(V p)=>Clamp(RoundToInt(p.x/stepSize)+N/2,1,N-2)+N*Clamp(RoundToInt(p.y/stepSize)+N/2,1,N-2);
    V At(int i)=>new V(i%N-N/2,i/N-N/2)*stepSize;
    float nextFlow;
    void Flow(){
        nextFlow=t+.23f;int a=0,b=1;queue[0]=Cell(hero);
        System.Array.Clear(paths,0,paths.Length);paths[queue[0]]=1;
        while(a<b){
            int i=queue[a++];foreach(var d in sides){
                int j=i+d;if(j<0||j>=N*N||paths[j]!=0)continue;
                if(!Allowed(At(j),32,false)){paths[j]=-1;continue;}
                paths[j]=paths[i]+1;queue[b++]=j;
            }
        }
    }
    V Chase(V pos){
        V delta=hero-pos;
        bool direct=true;int n=CeilToInt(delta.magnitude/38);
        for(int j=1;j<n;j++)if(!Allowed(pos+delta*((float)j/n),29,false)){direct=false;break;}
        if(direct)return delta.normalized;
        int c=Cell(pos),best=int.MaxValue;V go=hero;
        for(int y=-1;y<=1;y++)for(int x=-1;x<=1;x++){
            int i=c+x+y*N;if(paths[i]<=0||paths[i]>=best)continue;
            best=paths[i];go=At(i);
        }
        return (go-pos).normalized;
    }
    void Spawn(){
        Wave w=Lineup(street)[wave++];
        for(int i=0;i<w.chars.Length;i++){
            char k=w.chars[i];V p=w.sites[i];float life=k=='c'?66:k=='j'?86:k=='b'?34:k=='r'?106:k=='s'?82:k=='m'?93:k=='q'?1850:2700;
            if(arena&&plates==3)life*=.95f;
            float r=k=='b'?23:k=='c'?26:k=='j'?31:k=='r'?36:k=='q'?162:k=='k'?208:31;
            if(StudioStreet){life=FeedLife(k);r=arena?177:k=='e'?25:34;}
            SnapFloor(ref p,r);
            if(!arena){
                life*=room==8?1.15f:1+Min(5,stage)*.027f;
                if((p-hero).magnitude<260||!Allowed(p,r,false)){
                    for(int j=0;j<50;j++){
                        V q=w.sites[i]+Dir(j*2.398f)*(60+9*j);
                        if((q-hero).magnitude>285&&Allowed(q,r,false)){p=q;break;}
                    }
                }
            }
            var f=new Foe{kind=k,hp=life,max=life,r=r,pos=p,origin=p,dir=(hero-p).normalized,timer=arena?1.2f:.64f+.29f*i+Rand(0,.21f),guard=k=='r'?2:k=='j'?1:0,boss=arena};
            if(StudioStreet)f.timer=arena?1:.59f+.43f*i;
            foes.Add(f);if(arena)giant=f;
            Burst(p,cream,9);
        }
        if(wave==1&&echo!=default){
            V p=new V(hero.x<0?351:-351,hero.y<0?329:-329);
            SnapFloor(ref p,34);
            for(int i=0;i<60;i++){
                V q=Dir(i*2.4f)*(327+5*i);
                if((q-hero).magnitude>340&&Allowed(q,34,false)&&!foes.Exists(a=>(a.pos-q).magnitude<155)){p=q;break;}
            }
            float life=FeedLife(echo);
            foes.Add(new Foe{kind=echo,pos=p,origin=p,hp=life,max=life,r=34,timer=2.3f});
            aired=foes[foes.Count-1];airTime=t;echo=default;Burst(p,accent,22);
        }
        Sound("pop");delay=-1;
    }
    void Hit(Foe f,float amount,int element=0){
        if(f.dead)return;
        bool armored=f.guard>0;
        if(InRun){if(Has(8)&&(f.pos-hero).sqrMagnitude<278*278)amount*=1.32f;if(Has(9)&&hp<=2)amount*=1.4f;}
        if(StudioStreet&&f.kind!='l'&&Protected(f))amount*=.35f;
        if(f.boss&&f.phase!=0){
            bool match=f.phase==1?element<0:element>0;
            if(match){
                charge=Min(1,charge+.00035f*amount);
                amount*=1.25f;
                if(f.state==Tool){
                    f.state=Stun;f.timer=1.28f;f.vel=V.zero;
                    Sound("break");Burst(f.pos,PhaseColor(f),24,480);
                    Boom(f.pos,PhaseColor(f),480);Sweep(f.pos,420);
                }
            }else if((f.state==Act||f.state==Wind)&&amount<110)amount*=.84f;
        }
        if(f.guard>0){
            bool correct=f.kind=='j'?element<0:element>0;
            if(correct||amount>110){
                f.guard--;
                if(f.guard<=0){
                    f.state=Stun;f.timer=.74f;
                    Boom(f.pos,element<0?cyan:gold,76);Sound("break");
                }
            }else amount*=.57f;
        }
        if(element<0&&f.guard<=0)f.cold=1.6f;
        if(element>0){if(f.cold>0){f.cold=0;amount*=1.8f;Burst(f.pos,cyan,12);Sound("ice");}else amount*=1.22f;}
        f.hp-=amount;f.flash=.11f;Sound("hit");
        ImpactOnFoe(f,amount,armored&&f.guard==0);
        if(f.hp>0)return;
        if(InRun)DeathChime(f);
        CancelWorker(f);f.dead=true;kills++;Sound("kill");Burst(f.pos,cream,17);Burst(f.pos,red,12);Boom(f.pos,gold,83);Shake(3);
        if(f.boss){Change(State.Collapse);RingOff();ClearFireNext=true;slow=0;Sound("bossHit");}
    }
    bool ClearFireNext;
    void Hurt(V source,Plate cause=null){
        if(tryingGun||hurt>0||safe||state!=State.Game||hp<=0)return;
        if(InRun)cleanFloor=cleanStreet=false;
        Strike(hero,guard?cyan:red,guard?4:6,guard?6:10,guard?.023f:.043f,(hero-source).normalized);
        if(guard)guard=false;else hp--;
        hurt=1.19f;hurtFlash=.34f;slow=.1f;Shake(9);Sound("hurt");Burst(hero,red,20);
        if(hp<=0){if(InRun)SaveFatal(cause);Change(State.Lost);Score("lose");}
    }
    void Hostile(V p,float angle,float speed,float radius=11,float curve=0,float delay=0){
        if(shots.Count>=380||state!=State.Game)return;
        shots.Add(new Slug{pos=p,vel=Dir(angle)*speed,r=radius,delay=delay,curve=curve,life=9,
            volley=RecordVolley(p,angle,speed,curve,delay)});
    }
    void Sweep(V pos,float radius){
        for(int i=shots.Count-1;i>=0;i--)if((shots[i].pos-pos).sqrMagnitude<radius*radius){
            Burst(shots[i].pos,cyan,3);shots.RemoveAt(i);
        }
    }
    void Strip(V a,V b){streaks.Add(new Slick{a=a,b=b,life=3});}
    static float ToLine(V p,V a,V b){V d=b-a;return (p-a-d*Clamp01(V.Dot(p-a,d)/Max(.01f,d.sqrMagnitude))).magnitude;}
    void HostileTick(){
        for(int i=shots.Count-1;i>=0;i--){
            Slug b=shots[i];b.delay-=dt;if(b.delay>0)continue;
            b.life-=dt;if(b.curve!=0)b.vel=Dir(Angle(b.vel)+dt*b.curve)*b.vel.magnitude;
            float dist=(hero-b.pos).magnitude;
            b.pos+=b.vel*dt*((delivered[6]||Has(3))&&dist<200?.68f:1)*WaterDrag(b.pos);
            V d=b.pos-hero;dist=d.magnitude;
            if(b.life<=0||Abs(b.pos.x)>street.w+50||Abs(b.pos.y)>street.h+50||ShotWall(b.pos,8)){
                // A barrel can end a boss fight and retire the whole volley during contact.
                if(i>=shots.Count)return;
                if(b.life<=0)Burst(b.pos,cream,2,83);
                shots.RemoveAt(i);continue;
            }
            if(roll<0&&lift&&ink<6&&dist<166&&V.Dot(d.normalized,aim)>(runner==1?.02f:.473f)){
                var gun=pack[slot];int id=gun.id;
                if(gun.ammo<gun.max){
                    ammoCredit[id]+=gun.max*(id<3?.013f:.004f);
                    int rounds=FloorToInt(ammoCredit[id]);
                    ammoCredit[id]-=rounds;gun.ammo=Min(gun.max,gun.ammo+rounds);
                }
                ink++;charge=Min(1,charge+.0875f);catchFlash=.19f;catchCount++;if((power[3]||Has(4))&&!tryingGun)ReturnSpark();Burst(b.pos,cyan,5);Sound("catch");shots.RemoveAt(i);continue;
            }
            if(safe&&dist<34&&CopyShot(b)){shots.RemoveAt(i);continue;}
            if(dist<12+b.r&&!safe){Hurt(b.pos,b.volley);shots.RemoveAt(i);}
        }
    }
    void InkActions(){
        if(roll>=0)return;
        if(lift&&printDown&&charge>=.999f){
            charge=0;wipe=.54f;Sweep(hero,5000);Sound("wipe");Shake(9);
            foreach(var f in foes)Hit(f,126,1);return;
        }
        if(printDown&&!printOld&&ink>0){
            if((room==2||room==14)&&!bridge[room]&&ToLine(hero,new V(street.span.Center.x,street.span.y),new V(street.span.Center.x,street.span.y2))<230){
                bridge[room]=true;ink--;PrepStreet();Sound("bell");Note("CROSSING PRINTED");
            }else{
                ink--;printTimer=.66f;Sound("fire");Boom(hero,gold,136);
                for(int i=streaks.Count-1;i>=0;i--)if(ToLine(hero,streaks[i].a,streaks[i].b)<220)streaks.RemoveAt(i);
                foreach(var f in foes){
                    V d=f.pos-hero; if(d.magnitude<840&&V.Dot(d.normalized,aim)>.75f){
                        Hit(f,44,1);Burst(f.pos,gold,6);Trace(hero,f.pos);
                    }
                }
            }
        }
    }
    V Conveyor(V p){
        V v=V.zero;
        foreach(var b in street.belts)if(b.Has(p))v+=X*b.dir*114;
        if(street.kind=="tide"&&p.y>0)v+=X*Sin(t*1.88f)*96;
        return v+DistrictFlow(p);
    }
    void EnvironmentTick(){
        if(room==4&&!clear){
            trainTime=(t+2.3f)%7.6f;trainX=-1590+Max(0,trainTime-4.6f)*1250;
            if(trainTime>3.4f&&trainTime<3.4f+dt)Sound("warn");
            if(Abs(hero.y)<92&&Abs(hero.x-trainX)<412&&!delivered[5])Hurt(new V(trainX,0));
            foreach(var f in foes)if(Abs(f.pos.y)<87&&Abs(f.pos.x-trainX)<405)Hit(f,180);
        }
        for(int i=streaks.Count-1;i>=0;i--){var b=streaks[i];b.life-=dt;
            if(b.life<=0)streaks.RemoveAt(i);else if(b.life<2.84f&&ToLine(hero,b.a,b.b)<25)Hurt(b.a);
        }
    }
    float RollDistance(float u){
        u=Clamp01(u/rollLength);return 215*u*(1.63f-.63f*u);
    }
    void Step(){
        LensTick(dt);
        t+=dt;runTime+=dt;arrival-=dt;hurt-=dt;hurtFlash-=dt;postTime-=dt;catchFlash-=dt;wipe-=dt;printTimer-=dt;
        shake=Max(0,shake-dt*43);kick=Max(0,kick-dt*8);
        rollCool-=dt;
        if(move.sqrMagnitude>.01f){lastStride=move.normalized;strideTime=t;}
        if(roll<0&&buffer>0&&rollCool<=0){
            rollCool=Recovery;
            rollLength=RollTime;roll=0;
            if((power[0]||Has(11))&&!tryingGun){
                foreach(var b in shots)if((b.pos-hero).sqrMagnitude<132*132&&CopyShot(b))break;
                Sweep(hero,132);Boom(hero,cyan,132);
            }
            rollDir=queuedDirection!=V.zero?queuedDirection:RequestedDirection;
            queuedDirection=V.zero;buffer=0;Sound("roll");Burst(hero,cream,6,85);
        }
        buffer-=dt;if(buffer<=0)queuedDirection=V.zero;
        if(roll>=0){
            V delta=ScreenStep(rollDir)*(RollDistance(roll+dt)-RollDistance(roll));
            MoveBody(ref hero,delta,18);roll+=dt;
            if(Has(0))foreach(var f in foes)if(f.rollHit+RollTime<t&&(f.pos-hero).magnitude<f.r+38){f.rollHit=t;Hit(f,54);}
            if(roll>=AirTime&&roll-dt<AirTime){Burst(hero,cream,7,96);Sound("pop");}
            if(roll+.00001f>=rollLength){roll=-1;if((power[2]||Has(5))&&!tryingGun)hotChamber=true;
                if(Has(10)){Boom(hero,gold,176);foreach(var f in foes)if((f.pos-hero).magnitude<f.r+176)Hit(f,27);}}
        }else{
            V old=hero;
            MoveBody(ref hero,ScreenStep(move)*HeroSpeed*dt,18);
            walk+=ViewLength(hero-old)*14/HeroSpeed;
        }
        if(t>=nextFlow&&foes.Count>0&&!arena)Flow();
        if(tryingGun)RangeTick();
        else if(!clear&&foes.Count==0){
            if(wave>=street.waves.Length)ClearRoom();
            else if((delay-=dt)<=0)Spawn();
        }
        InkActions();printOld=printDown;liftOld=lift;
        TickFire((fire||bufferedTrigger)&&roll<0,printTimer>0?1:lift?-1:0);
        if(roll<0)bufferedTrigger=false;
        if(state==State.Game&&darts.Count!=0)TickCopy();
        copyLight=Max(0,copyLight-dt);
        if(ClearFireNext){ClearFire();ClearFireNext=false;}
        if(state!=State.Game)return;
        EnvironmentTick();DistrictTick();if(InRun)PressureTick();
        foreach(var f in foes){
            if(f.dead)continue;f.age+=dt;f.flash-=dt;
            if(!f.boss&&f.state==Idle)MoveBody(ref f.pos,Conveyor(f.pos)*dt,f.r);
            writing=null;Think(f);writing=null;
            if(!f.boss&&f.state==Idle)foreach(var o in foes)if(o!=f&&!o.dead){
                V d=f.pos-o.pos;if(d.sqrMagnitude<Pow(o.r+f.r+11,2))MoveBody(ref f.pos,d.normalized*dt*139,f.r);
            }
        }
        for(int j=foes.Count-1;j>=0;j--)if(foes[j].dead)foes.RemoveAt(j);
        if(foes.Count==0&&!clear&&delay<0)delay=.94f;
        if(!clear&&!tryingGun&&foes.Count==0&&wave>=street.waves.Length)RingOff();
        else HostileTick();
        AdvanceEffects(dt);
        if(arena&&!clear&&giant!=null){FrameDuel(false);return;}
        if(Treasure){cam=V.Lerp(cam,V.zero,dt*7);zoom=.83f;return;}
        if(InRun&&room==0){cam=V.Lerp(cam,new V(hero.x*.55f,hero.y*.54f+45),dt*10);zoom=.72f;return;}
        if(room==0){cam=V.Lerp(cam,new V(hero.x*.04f,hero.y*.086f),dt*7.5f);zoom=.758f;return;}
        V target=hero-Y*31;
        if(room==19)target=hero*.64f;
        zoom=Lerp(zoom,room==19?.79f:tryingGun?.93f:.78f,dt*5);
        target.x=Clamp(target.x,-Max(0,street.w-407),Max(0,street.w-407));
        target.y=Clamp(target.y,-Max(0,street.h-320),Max(0,street.h-320));
        cam=V.Lerp(cam,target,dt*11f);
        cam.x=Clamp(cam.x,hero.x-492/zoom,hero.x+492/zoom);
        cam.y=Clamp(cam.y,hero.y-342/zoom,hero.y+302/zoom);
    }
    // Frame the visible ink on the page. The sprite projects much higher than its ground hit box.
    void FrameDuel(bool cut){
        V b=giant.pos;
        float extent=InRun?305:giant.kind=='q'?321:442;
        float bleed=InRun?390:512;
        float left=Min(hero.x-123,b.x-bleed),right=Max(hero.x+123,b.x+bleed);
        float top=Min(hero.y*.645f-165,b.y*.645f-extent);
        float bottom=Max(hero.y*.645f+84,b.y*.645f+extent);
        float fit=Min(InRun?.804f:.738f,Min(1170/(right-left),565/(bottom-top)));
        zoom=cut||zoom>fit?fit:Lerp(zoom,fit,dt*3.6f);
        V target=new V((left+right)*.5f,((top+bottom)*.5f-11/zoom)/.645f);
        cam=cut?target:V.Lerp(cam,target,dt*6.25f);
        cam.x=Clamp(cam.x,right-602/zoom,left+602/zoom);
        cam.y=Clamp(cam.y,(bottom-311/zoom)/.645f,(top+274/zoom)/.645f);
    }
}
