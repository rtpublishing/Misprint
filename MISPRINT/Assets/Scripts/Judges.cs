using UnityEngine;
using System.Collections.Generic;
using V=UnityEngine.Vector2;
using static UnityEngine.Mathf;

public partial class Misprint {
    // Timings and footprints are shared by the warning and its damage check.
    class Danger {
        public V a,b;
        public float born,due,end,r;
        public int count; public bool hit,ring;
    }
    readonly List<Danger> dangers=new List<Danger>(48);
    static readonly string[] repertoire={"cfcmo","xmlox","tctbf","mgcmx","pftps","lgxsf","mcomf","ogmxg","sptls","xslwg","txmfsp","sogwxt"};
    static readonly string[] judges={"wakeq","judgeJ1_","judgeJ2_","judgeJ3_","wakeg","judgeJ5_","wakeo","judgeJ7_","wakew","judgeJ9_","wakek","judgeJ11_"};
    static readonly int[] judgeLife={2150,2540,2860,3240,3540,4100};
    int Style=>floorNo*2+(Alt?1:0);
    int sequence,scars,streetBeat,fallenHere;
    float nextSiren,warning,restTime,trailHP,landAt;
    V dashFrom,dashTo,footingBefore,approach,aimedAt;
    char order;
    string BossPlate(int cel)=>judges[Style]+cel;
    void ResetJudge(){
        if(giant==null)return;
        cutHound=null;
        giant.max=giant.hp=judgeLife[floorNo];
        giant.timer=.92f;giant.r=Style==0?139:157;
        giant.dir=(hero-giant.pos).normalized;giant.angle=Angle(giant.dir);
        giant.state=Idle;giant.phase=0;sequence=scars=0;order=' ';trailHP=1;
        dashTo=giant.pos;landAt=-10;
    }
    void ClearPressure(){dangers.Clear();nextSiren=room==1?6.1f:3.65f;streetBeat=fallenHere=0;footingBefore=hero;approach=V.zero;}
    void Mark(V a,V b,float r,float time,float stay=.12f,int count=0,bool circle=false){
        dangers.Add(new Danger{a=a,b=b,r=r,born=t,due=t+time,end=t+time+stay,count=count,ring=circle});
    }
    void Mine(V spot,float r,float time,int n=0){Mark(spot,spot,r,time,.107f,n);}
    void Lane(V at,float angle,float r,float time,float stay=.125f){
        V d=Dir(angle)*2210;
        Mark(at-d,at+d,r,time,stay);
    }
    void Spokes(V at,float start,int n,float speed,float curve=0,float delay=0,int missing=-1){
        for(int i=0;i<n;i++)if(i!=missing)Hostile(at,start+i*2*PI/n,speed,12,curve,delay);
    }
    void PressureTick(){
        approach=V.Lerp(approach,V.ClampMagnitude((hero-footingBefore)/dt,555),dt*10);footingBefore=hero;
        if(clear){dangers.Clear();return;}
        if(!arena&&!Detour&&foes.Count>0&&t>=nextSiren){
            V anticipated=hero+approach*.55f;
            int n=streetBeat++;
            float phase=(n%2)*PI*.5f;
            switch(floorNo){
                case 0: Mine(anticipated,137,.94f);break;
                case 1: Lane(anticipated,phase,56,.92f);break;
                case 2: Lane(hero,phase+.67f,52,.91f);Mine(anticipated,119,1.36f);break;
                case 3: Mine(hero,151,.92f,6);Mine(anticipated,145,1.42f);break;
                case 4: Mark(hero,hero,268,.93f,.15f,0,true);break;
                default: Lane(anticipated,.83f,53,.89f);Lane(anticipated,-.83f,53,1.24f);break;
            }
            Sound("warning");nextSiren=t+Max(3.24f,5.3f-floorNo*.32f);
        }
        for(int i=dangers.Count-1;i>=0;i--){
            Danger q=dangers[i];
            if(q.end<t){dangers.RemoveAt(i);continue;}
            if(q.due>t)continue;
            bool circle=q.ring;
            if(!q.hit){
                q.hit=true;Shake(arena?3.9f:2.4f);Sound("stamp");
                if(q.a==q.b&&!circle){Burst(q.a,gold,12,243);Boom(q.a,red,q.r*.71f);}
                if(q.count>0){writing=null;Spokes(q.a,.42f,q.count,249+floorNo*17);writing=null;}
                if(!arena)foreach(var f in foes)if(!f.dead&&Affected(q,f.pos))Hit(f,24);
            }
            if(Affected(q,hero))Hurt(q.a);
        }
        if(arena&&giant!=null)trailHP=MoveTowards(trailHP,giant.hp/giant.max,dt*(giant.flash>0?.032f:.38f));
    }
    bool Affected(Danger q,V p)=>q.ring?Abs(V.Distance(p,q.a)-q.r)<40:ToLine(p,q.a,q.b)<q.r;
    void DeathChime(Foe f){
        fallenHere++;
        if(Has(6)||station[3]==3&&fallenHere==1){
            foreach(var gun in pack)gun.ammo=Min(gun.max,gun.ammo+Max(1,gun.max/35));
        }
        if(f.boss){dangers.Clear();Sound("knell");}
        else if(!reduced)Shake(3.8f);
    }
    void ThinkJudge(Foe f){
        f.timer-=dt;
        float frac=f.hp/f.max;
        int phase=frac<.30f?2:frac<.67f?1:0;
        if(phase>scars&&f.state==Idle){
            scars=f.phase=phase;f.timer=.53f;
            Sound("knell");Boom(f.pos,gold,270);Shake(8);Burst(f.pos,gold,30,453);
            Spokes(f.pos,Angle(hero-f.pos)+.2f,10+2*scars,254);
        }
        V delta=hero-f.pos;
        if(f.state==Idle){
            f.dir=delta.normalized;
            f.angle=Angle(f.dir);
            V flank=new V(-f.dir.y,f.dir.x)*(sequence%2==1?.85f:-.85f);
            V dir=V.ClampMagnitude(f.dir*Clamp((delta.magnitude-471)/165,-.58f,1.25f)+flank,1);
            if(!Floor(f.pos+dir*86,144))dir=-f.pos.normalized;
            MoveBody(ref f.pos,dir*(dt*(173+23*floorNo+scars*48)),140);
            if(f.timer<=0)Prepare(f);
        }else if(f.state==Wind&&f.timer<=0){
            f.state=Act;f.performed=f.age;f.timer=order=='c'?.43f:.24f;
            Release(f);
        }else if(f.state==Act){
            if(order=='c'){
                float u=Clamp01(1-f.timer/.43f);
                f.pos=V.Lerp(dashFrom,dashTo,1-Pow(1-u,2));
                if(landAt<t&&u<.85f){landAt=t+.052f;Burst(f.pos,gold,4,96);}
            }
            if(f.timer<=0){
                f.state=Idle;f.timer=restTime;
                if(order=='c'){
                    Sound("slam");Shake(7);Boom(f.pos,red,180);
                    Spokes(f.pos,f.angle+.14f,9+scars*2,265+floorNo*18);
                }
            }
        }
        if(V.Distance(hero,f.pos)<f.r*.86f)Hurt(f.pos);
    }
    void Prepare(Foe f){
        string script=repertoire[Style];
        order=script[sequence++%script.Length];
        f.state=Wind;
        warning=Max(.55f,(order=='c'?.82f:order=='s'?.69f:.93f)-.055f*scars-.015f*floorNo);
        f.timer=f.aux=warning;
        restTime=Max(.38f,(order=='s'?1.6f:order=='m'?1.14f:.92f)-scars*.13f-floorNo*.047f);
        aimedAt=hero+approach*(order=='f'?.36f:.59f);
        f.dir=(aimedAt-f.pos).normalized;
        if(f.dir==V.zero)f.dir=Y;
        f.angle=Angle(f.dir);float a=f.angle;
        V normal=new V(-f.dir.y,f.dir.x);
        Sound("warning");
        switch(order){
            case 'c':
                dashFrom=dashTo=f.pos;
                for(int j=1;j<=68;j++){
                    V v=f.pos+f.dir*23*j;if(!Floor(v,155))break;dashTo=v;
                }
                Mark(f.pos,dashTo,95,warning,.097f);break;
            case 'x':
                Lane(aimedAt,a+.82f,68,warning);Lane(aimedAt,a-.82f,68,warning+.235f);
                if(scars>0)Lane(hero,a+PI*.5f,56,warning+.56f);
                break;
            case 'm':
                for(int i=-1;i<=1;i++)Mine(aimedAt+normal*i*294,148,warning+.224f*(i+1),i==0?5+scars:0);
                break;
            case 'l':
                for(int j=-2;j<=2;j++)if(j!=(sequence%2==0?1:-1))Lane(aimedAt+normal*(j*251),a,62,warning+(j+2)*.081f,.16f);
                break;
            case 'o':Mark(f.pos,f.pos,Clamp((hero-f.pos).magnitude,235,810),warning,.207f,0,true);break;
            case 't':
                bool vertical=sequence%2==0;
                for(int j=-2;j<=2;j++)if(j!=(scars==2?-1:1)){
                    V near=aimedAt+(vertical?X:Y)*251*j;
                    Lane(near,vertical?PI/2:0,69,warning+.066f*(j+2),.18f);
                }
                break;
            case 'g':
                for(int i=0;i<7;i++)Mine(hero+Dir(i*PI/4+a)*292,111,warning+.064f*i);
                Mine(hero,146,warning+.69f,8);break;
            case 'p':
                Mine(hero,112,warning,6);Mine(aimedAt,145,warning+.32f,6);break;
            case 'w':
                Lane(hero,PI*.5f,63,warning);
                Mark(hero,hero,334,warning+.4f,.16f,0,true);break;
            case 'b':case 'f':case 's':break;
        }
    }
    void Release(Foe f){
        float a=f.angle,v=319+15*floorNo+scars*29;
        V at=f.pos;
        Sound("bossHit");Shake(order=='c'?6:3);
        if(order=='s'){
            int count=15+scars*4;
            for(int i=0;i<count;i++)for(int side=0;side<3;side++)
                Hostile(at,a+side*2*PI/3+i*(Alt?-.233f:.233f),v*.86f,11,Alt?-.19f:.19f,i*.086f);
        }else if(order=='o'||order=='w'||order=='b'){
            int rays=14+scars*3;
            for(int i=0;i<2+scars;i++)Spokes(at,a+i*PI/rays,rays,v*(1-i*.069f),Alt?.18f:-.18f,i*.23f,(sequence+i)%rays);
        }else if(order=='f'||order=='p'){
            for(int i=0;i<3+scars;i++)for(int j=-3;j<=3;j++)
                Hostile(at,a+j*.208f+(i%2==0?0:.09f),v+100-i*28,12,0,i*.162f);
        }else if(order!='c'){
            for(int i=-2-scars;i<=2+scars;i++)Hostile(at,a+i*.278f,v);
        }
    }
    void DrawPressure(){
        foreach(var q in dangers){
            float u=Clamp01((t-q.born)/(q.due-q.born));
            V a=P(q.a),b=P(q.b);float r=q.r*zoom;
            Color c=q.hit?cream:u>.78f?Hex("ffb85c"):red;
            if(q.a==q.b){
                if(!q.ring)Oval(a,r,r*.645f,Fade(red,q.hit?.53f:.09f+.13f*u));
                Ring(a,r,r*.645f,q.ring?80*zoom:q.hit?9:3,Fade(c,q.ring&&!q.hit?.34f:.96f));
                float dial=q.ring?r:Max(2,r*(1-u));
                Ring(a,dial,dial*.645f,2.2f,cream,-PI*.5f,PI*2*u);
                for(int j=0;j<8;j++){V d=Dir(j*PI/4);d.y*=.645f;Line(a+d*(r-11),a+d*(r+4),3,c);}
            }else{
                V tangent=(q.b-q.a).normalized,normal=new V(-tangent.y,tangent.x);
                V shift=new V(normal.x,normal.y*.645f)*r;
                Tri(a+shift,a-shift,b+shift,Fade(c,q.hit?.48f:.15f));Tri(b+shift,a-shift,b-shift,Fade(c,q.hit?.48f:.15f));
                for(int j=-1;j<=1;j+=2)Line(a+j*shift,b+j*shift,q.hit?6:2.3f,c);
                Line(a,b,q.hit?11:1.35f,Fade(cream,q.hit?1:u*.8f));
            }
        }
        if(giant==null||giant.dead||giant.state!=Wind||"bfs".IndexOf(order)<0)return;
        int n=order=='f'?7:order=='s'?3:14;
        for(int i=0;i<n;i++){
            V d=Dir(giant.angle+(order=='f'?(i-3)*.208f:i*PI*2/n));
            Line(P(giant.pos+d*136),P(giant.pos+d*709),2,Fade(red,.7f));
        }
    }
}
