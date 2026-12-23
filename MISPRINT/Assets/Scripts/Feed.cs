using UnityEngine;
using V=UnityEngine.Vector2;
using static UnityEngine.Mathf;

public partial class Misprint {
    int views,previousViews;
    float queuedAt=-9;
    bool StudioFoe(Foe f)=>StudioStreet||"ehp".IndexOf(f.kind)>=0;
    bool AtDoor(){
        foreach(var d in street.doors)if((hero-d.pos).magnitude<123)return true;
        return false;
    }
    char echo;
    Foe aired;
    float airTime;
    bool receivedHealth,receivedAmmo;
    V watchOrigin;
    void PlayMark(V q,float a){
        Oval(q,11,11,Fade(night,a));
        Tri(q+new V(-4,-6),q+new V(-4,6),q+X*7,Fade(gold,a));
    }
    void NextClip(){
        if(echo!=default){
            float u=reduced?1:SmoothStep(0,1,Clamp01((clockTime-queuedAt)*1.55f));
            V dest=new V(1205,158);
            V from=TelevisionStreet?P(TV)-Y*30*zoom:watchOrigin;
            V pos=V.Lerp(from,dest,u)-Y*(45*Sin(PI*u));
            Sprite("wake"+echo+1,pos,0,74-12*u);
            PlayMark(pos+new V(21,20),1);
            if(u<1&&receivedHealth)Sprite("pulse1",V.Lerp(from, new V(43+43*((hp-1)/2),41),u),42,0);
            if(u<1&&receivedAmmo)ShIcon(2,V.Lerp(from, new V(1133,658),u),.66f);
        }
        if(aired==null||aired.dead||t-airTime>1.4f)return;
        float v=Clamp01((t-airTime)*1.8f);
        V at=P(aired.pos);
        float a=Clamp01((1.4f-t+airTime)*4);
        Ring(at,41,19,2,Fade(gold,a),0,PI*2);
        PlayMark(at+new V(34,-64),a);
        if(!reduced&&v<1){
            for(int i=0;i<7;i++){
                float f=Clamp01(v*1.48f-i*.08f);
                V q=V.Lerp(new V(1205,158),at+new V(34,-64),f)-Y*(66*Sin(PI*f));
                Oval(q,4,3,Fade(gold,1-f));
            }
        }
    }
    bool channelBoss=>room==25||room==31||room==37;
    int broadcasts=>(won[25]?1:0)+(won[31]?1:0)+(won[37]?1:0);
    bool offer=>TelevisionStreet&&clear&&!looted[room]&&echo==default&&(hp<6||ShGap(false)>0);
    char recommendation=>room<26?'e':room<32?'h':'p';
    bool WatchNext(){
        if(channelBoss){Enter(19,room);return true;}
        if(!offer||!NearTV)return false;
        receivedHealth=hp<6;receivedAmmo=ShGap(false)>0;watchedAt=t;queuedAt=clockTime;watchOrigin=P(TV)-Y*30*zoom;
        looted[room]=true;views++;
        if(!proof)PlayerPrefs.SetInt("Clips",views);
        echo=recommendation;hp=Min(6,hp+1);
        Supply(.22f);Sound("snap");postTime=0;return true;
    }
    float FeedLife(char k){
        switch(k){
            case 'g':case 'o':case 'w':return 1380+broadcasts*235;
            case 'l':return 46;
            case 'e':case 'i':case 't':return 57;
            case 'u':case 'd':case 'n':return 95;
            default:return 74;
        }
    }
    Foe Favourite(Foe phone){
        Foe best=null;float d=560;
        foreach(var a in foes)if(a.kind!='l'&&!a.dead&&V.Distance(a.pos,phone.pos)<d){
            best=a;d=V.Distance(a.pos,phone.pos);
        }
        return best;
    }
    bool Protected(Foe victim){
        foreach(var a in foes)if(a.kind=='l'&&a.cold<=0&&!a.dead&&Favourite(a)==victim)return true;
        return false;
    }
    void FeedThink(Foe f){
        char k=f.kind;V delta=hero-f.pos;
        float dist=delta.magnitude;
        float ds=dt*(f.cold>0&&!f.boss?.62f:1);
        f.timer-=ds;
        if(f.boss){
            int phase=f.hp>f.max*.66f?0:f.hp>f.max*.33f?1:2;
            if(phase>f.phase){
                f.phase=phase;f.state=Tool;f.timer=1.26f;
                Sound("charge");Sweep(hero,172);Boom(f.pos,PhaseColor(f),339);return;
            }
        }
        if(f.state==Tool||f.state==Stun){
            if(f.timer<=0){
                if(f.state==Tool)for(int j=0;j<20;j++)Hostile(f.pos,j*Tau/20,273,12,.14f);
                f.state=Idle;f.timer=.2f;
            }
            return;
        }
        if(f.state==Idle){
            f.dir=delta.normalized;f.angle=Angle(delta);
            bool rush=k=='e'||k=='i';
            if(f.boss){
                V goal=new V(Sin(f.age*.83f)*370,Cos(f.age*1.3f)*197-135);
                MoveBody(ref f.pos,(goal-f.pos).normalized*ds*133,f.r);
            }else{
                float range=rush?207:k=='a'||k=='d'?495:k=='h'||k=='v'?462:k=='n'?279:384;
                Footing(f,range,rush?181:k=='l'?108:129,ds);
                delta=hero-f.pos;dist=delta.magnitude;f.dir=delta.normalized;f.angle=Angle(delta);
            }
            if(f.timer>0)return;
            if(!f.boss){
                if(dist>(rush?512:708)||!CanSignal(f))return;
                if(k!='h'&&k!='t'&&k!='d'&&!OpenShot(f.pos,hero))return;
                if(rush&&!ClearLine(f.pos,hero,f.r*.83f))return;
                Signal(f);
            }
            string playlist=k=='g'?"afdaef":k=='o'?"hnihnd":"putvpu";
            f.pattern=f.boss?playlist[f.seq%playlist.Length]:k;
            f.seq++;f.origin=f.pos;f.target=hero;
            f.state=Wind;f.aux=f.timer=f.boss?.94f:k=='a'||k=='u'?.91f:.66f;
            if(f.pattern=='t'&&f.boss)f.target=hero+Dir(f.angle+PI*.5f)*330;
            if(f.pattern=='t'&&!f.boss){
                V next=hero+Dir(f.angle+.65f)*315;
                SnapFloor(ref next,38);
                if(V.Distance(hero,next)>183&&Allowed(next,35,false))f.target=next;
                else f.target=f.pos;
            }
            if(f.pattern=='u')f.angle=f.seq%2==0?0:PI*.5f;
            Sound("warn");return;
        }
        if(f.state==Wind&&f.timer<=0){
            f.state=Act;f.timer=f.pattern=='e'||f.pattern=='i'?.38f:.17f;
            FireChannel(f);Sound("fire");
        }
        if(f.state==Act){
            if(f.pattern=='e'||f.pattern=='i'){
                V dir=f.dir;
                if(f.pattern=='i'&&f.timer<.19f)dir=Dir(f.angle+(f.seq%2==0?1:-1)*.9f);
                MoveBody(ref f.pos,dir*ds*(f.boss?1030:1260),f.r);
            }
            if(f.timer<=0){
                if(f.pattern=='i')for(int j=-2;j<=2;j++)Hostile(f.pos,f.angle+j*.54f,294);
                f.state=Idle;f.timer=f.boss?.74f-f.phase*.14f:1.12f+Rand(0,.37f);f.flank=-f.flank;f.rethink=0;
            }
        }
    }
    void FireChannel(Foe f){
        int more=f.boss?f.phase+1:0;
        float a=f.angle;
        V p=f.pos,side=Dir(a+PI*.5f);
        void Fan(V pos,float center,int n,float spread,float speed,float wait=0){
            for(int j=0;j<n;j++)Hostile(pos,center+spread*(j-(n-1)*.5f),speed,11,0,wait);
        }
        switch(f.pattern){
            case 'a':
                for(int j=0;j<3;j++)Fan(p,a,more>0?3:1,.31f,708,j*.13f);
                break;
            case 'd':
                int count=12+4*more;
                for(int j=1;j<count;j++)Hostile(p,a+j*Tau/count,255,13,.115f);
                break;
            case 'f':
                for(int j=-4-more;j<=4+more;j++)if(j!=(f.seq%2==0?1:-1))Hostile(p+side*j*76,a,307,14);
                break;
            case 'h':
                for(int j=-more/2;j<=more/2;j++){
                    V pos=f.target+side*j*265;
                    Boom(pos,gold,96);Fan(pos,0,8,Tau/8,256,.14f);
                }
                break;
            case 'l':Fan(p,a,3,.35f,259);break;
            case 'n':
                for(int j=0;j<4+more;j++)for(int z=-1;z<=1;z+=2)
                    Hostile(p,a+z*(.57f+j*.065f),346,12,-z*.69f,j*.11f);
                break;
            case 'p':
                for(int j=0;j<6+more;j++)Fan(p,a+(j-2.5f)*.153f,1,0,396,j*.095f);
                break;
            case 't':
                Fan(p,a,3,.23f,329);
                if(!f.boss){Burst(f.pos,cream,11);f.pos=f.target;}

                Fan(f.target,Angle(hero-f.target),3,.25f,324,.36f);
                break;
            case 'u':
                for(int j=0;j<3;j++)for(int z=-1;z<=1;z+=2){
                    V dir=Dir(a+PI*.5f*(j%2));
                    Fan(p,Angle(dir*z),3+2*more,.148f,410,j*.44f);
                }
                break;
            case 'v':
                for(int j=0;j<6+more;j++)for(int z=0;z<3;z++)
                    Hostile(p,a+z*Tau/3+j*.29f,248,11,.32f,.106f*j);
                break;
        }
        if(f.boss&&f.phase>0)for(int j=0;j<9+3*f.phase;j++)Hostile(p,a+(j+.5f)*Tau/(9+3*f.phase),219,11,f.kind=='w'?-.26f:0,.23f);
    }
    void FeedTell(Foe f){
        V q=P(f.pos);
        if(f.kind=='l'&&f.cold<=0){
            var a=Favourite(f);
            if(a!=null){Line(q,P(a.pos),3,Fade(gold,.8f));WorldRing(a.pos,63,gold,3);}
        }
        if(f.state==Tool||f.state==Stun){
            WorldRing(f.pos,248,PhaseColor(f),5);return;
        }
        if(f.state!=Wind)return;
        float u=1-f.timer/f.aux;
        V side=Dir(f.angle+PI*.5f);
        void Lane(V from,V to){
            Line(P(from),P(to),(4+u*7)*zoom,Fade(red,.32f));
            Line(P(from),P(to),1.7f,Fade(cream,.45f+u*.5f));
        }
        void Target(V p){WorldRing(p,38+97*(1-u),red,4);Register(P(p),24,cream);}
        switch(f.pattern){
            case 'a':Lane(f.pos,f.pos+f.dir*1460);break;
            case 'e':case 'i':
                V stop=f.pos+f.dir*(f.pattern=='e'?475:240);
                Lane(f.pos,stop);
                if(f.pattern=='i')Lane(stop,stop+Dir(f.angle+(f.seq%2==0?1:-1)*.9f)*238);
                break;
            case 'f':
                Line(P(f.pos-side*339),P(f.pos+side*339),3,red);
                Register(P(f.pos+side*(f.seq%2==0?76:-76)),22,mint);break;
            case 'u':Lane(f.pos-Dir(f.angle)*920,f.pos+Dir(f.angle)*920);break;
            case 't':Target(f.target);break;
            case 'h':
                Target(f.target);if(f.boss&&f.phase>=1){Target(f.target+side*265);Target(f.target-side*265);}break;
            case 'p':Lane(f.pos,f.pos+Dir(f.angle-.38f+.76f*u)*837);break;
            default:WorldRing(f.pos,f.r+20+(1-u)*64,red,3);break;
        }
    }
}
