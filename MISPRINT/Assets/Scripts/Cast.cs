using UnityEngine;
using V=UnityEngine.Vector2;
using static UnityEngine.Mathf;

public partial class Misprint {
    // A pair of footfalls, the held anticipation, then the release. A one-tick
    // hit (the shout and the stomp) needs to stay visible after it resolves.
    static readonly string[,] celNames=MakeCels();
    static string[,] MakeCels(){
        var keys=new string[26,4];
        for(int n=0;n<26;n++)for(int i=0;i<4;i++)keys[n,i]="wake"+(char)('a'+n)+i;
        return keys;
    }
    int ActCel(Foe f,float since,bool studio){
        char k=f.kind;
        if(f.state==Stun||f.state==Tool||f.state==Wind)return 2;
        // The time offsets below match FireChannel's scheduled rounds.
        if(studio){
            switch(f.pattern){
                case 'a': if(since<.37f)return since%.13f<.088f?3:2;break;
                case 'u': if(since<1.10f)return since%.44f<.205f?3:2;break;
                case 'n': if(since<.11f*(4+(f.boss?f.phase+1:0)))return since%.22f<.114f?3:1;break;
                case 'p': case 'v': if(since<.61f+(f.boss?.105f*f.phase:0))return 3;break;
                case 't': if(since<.54f)return since>.18f&&since<.33f?2:3;break;
                case 'i': if(since<.19f)return 1;if(since<.56f)return 3;break;
            }
        }else if(f.boss&&f.state==Act){
            var b=minds[Slot(f)];
            if(b.locked==b.beat+1&&since>.19f)return 2;
        }else if((k=='s'||k=='m')&&since>.22f&&since<.47f)return 2;
        if(f.state==Act||since<(k=='j'?.31f:.226f))return 3;
        if(reduced)return 0;
        if(k=='d'||k=='a'||k=='s')return (int)(f.age*(k=='d'?1.9f:4.6f))&1;
        return (int)(f.stride/(f.boss?68:32))&1;
    }
    // The screen and the voice sit above the collision plane. Let a few
    // brush strokes connect the release to the rounds without offsetting hits.
    void Gesture(Foe f,int cel,float since,V c,V at,float w,float h,float side){
        char k=f.kind;
        if(cel<3){
            if("crmdfet".IndexOf(k)>=0){
                float pulse=reduced?.4f:.46f+.13f*Sin(5.2f*f.age);
                V screen=c+new V(w*side*(k=='r'?.27f:.17f),h*(cel==2?-.033f:-.105f));
                Glow(screen,w*.23f,h*.19f,Fade(cyan,pulse));
            }
            return;
        }
        if(reduced)return;
        if(k=='b'||k=='r'||k=='e'||k=='i'){
            V d=new V(Cos(f.angle),Sin(f.angle)*.645f).normalized;
            V n=new V(-d.y,d.x);
            for(int i=-1;i<=1;i++){
                V p=c+n*h*i*.19f-d*w*.23f;
                float step=Repeat(f.age*7+i*.31f,1);
                Tri(p+n*zoom*2,p-d*w*(.38f+.54f*step),p-n*zoom*2,Fade(cream,.72f*(1-step)));
            }
        }
        if(k=='u')since%=.44f;
        if(k=='a')since%=.13f;
        if(k=='n')since%=.22f;
        if(k=='p')since%=.095f;
        if(since>.23f)return;
        float u=since/.23f,intensity=1-u;
        if("cap".IndexOf(k)>=0){
            V mouth=c+new V(side*w*(k=='c'?.21f:k=='p'?.36f:.316f),h*(k=='a'?.012f:-.241f));
            V tip=at+new V(Cos(f.angle),Sin(f.angle)*.645f)*zoom*(k=='a'?708:k=='p'?396:263)*since;
            V d=(tip-mouth).normalized,n=new V(-d.y,d.x)*zoom;
            V start=V.Lerp(mouth,tip,u*u);
            Tri(start+n*9*intensity,tip,start-n*9*intensity,Fade(red,.85f*intensity));
            Line(start,tip,4*zoom*intensity,Fade(cream,intensity));
            Star(mouth,19*zoom*intensity,cream,u);
        }
        if("jnu".IndexOf(k)>=0){
            V p=k=='j'?at:c+new V(k=='u'?side*w*.37f:0,h*.14f);
            Ring(p,(12+u*68)*zoom,(8+u*(k=='j'?14:38))*zoom,5*intensity*zoom,Fade(cream,intensity));
        }
    }
    void DrawCommuter(Foe f){
        bool studio=StudioFoe(f),big=f.boss,arming=f.state==Wind;
        char k=f.kind;
        float since=f.age-f.performed;
        int cel=InRun&&big?(arming?2:f.state==Act?3:(int)(f.stride/55)%2):ActCel(f,since,studio);
        string key=InRun&&big?BossPlate(cel):celNames[k-'a',cel];
        float cue=0;
        if(arming){
            if(studio||big&&InRun)cue=Clamp01(1-f.timer/Max(.01f,f.aux));
            else{var b=minds[Slot(f)];cue=Clamp01(b.traveled/Max(.01f,b.wind));}
        }
        float side=(studio?f.dir.x:Cos(f.angle))<0?-1:1;
        bool flip=side<0;
        float h=big?0:(k=='j'||k=='r'?140:k=='c'?115:k=='b'?119:k=='f'?147:k=='e'?129:136)*zoom;
        var stamp=stamps[key];
        float w=big?(k=='q'?764:k=='k'?845:698)*zoom:h*stamp.w/stamp.h;
        if(big&&InRun)w=Min(658,535f*stamp.w/stamp.h)*zoom;
        if(big)h=w*stamp.h/stamp.w;
        if(!big&&InRun&&w>186*zoom){h*=186*zoom/w;w=186*zoom;}
        float gait=f.stride*PI/(big?68:32);
        float bounce=(reduced||cel>=2||k=='d')?0:Abs(Sin(gait))*(big?8:5);
        float strike=reduced?0:Clamp01(1-since/.21f);
        float recoil=reduced?0:Clamp01(f.flash/.095f);
        float lift=k=='b'&&cel==3?29:k=='j'&&arming?16*cue:0;
        float turn=0;
        if(!reduced){
            turn=side*(.036f*strike-.033f*cue-.043f*recoil);
            if(k=='r'&&cel==3)turn=side*since*12.4f;
            if(k=='v'&&cel==3)turn=side*.15f*Sin(since*21);
            if(k=='g'&&cel<2)turn=Sin(gait)*.047f;
            if(k=='a'&&cel<2)turn=side*.085f*Sin(f.age*14.45f);
            if(k=='p'&&cel==3)turn=side*(since-.26f)*.54f;
        }
        V at=P(f.pos),foot=at+Y*(big?h*.40f:9*zoom);
        V center=foot-Y*(h*.5f+zoom*(bounce+lift))+X*side*(strike-cue-recoil)*w*.038f;
        if(!big&&!reduced&&f.age<.24f){
            float u=Clamp01(f.age/.24f),snap=Sin(PI*u);
            center-=Y*zoom*(31*Pow(1-u,2)-3*snap);
            w*=.86f+.14f*u+.14f*snap;
            h*=.81f+.19f*u+.12f*Sin(PI*u*2);
            Ring(at,54*zoom*u,24*zoom*u,2,Fade(cream,1-u));
            Sprite("mask"+key,center+X*16*(1-u),w,h,turn,flip,Fade(red,.66f*(1-u)));
        }
        float radius=big?w*.385f:Min(w*.38f,53*zoom);
        CastInk(key,f.pos,foot,w,h,flip);
        if(InRun&&big)Sprite("mask"+key,center-new V(3.4f,2.1f)*zoom,w,h,turn,flip,Fade(arming?gold:skylight[floorNo],.79f));
        Glow(foot,1.45f*radius,.51f*radius,Fade(night,.78f));
        Oval(foot,radius*.78f,radius*.147f,Fade(night,.41f));
        WetPrint(key,foot,w,h*(big?.3f:.46f),flip,big?.18f:.27f);
        if(arming)Glow(at,w*.69f,h*.39f,Fade(red,.18f+.24f*cue));
        Color edge=f.flash>.045f?cream:arming?gold:f.cold>.05f?cyan:Hex("eed6ae");
        if(InRun&&!big){
            Glow(center,w*.72f,h*.75f,Fade(soot,.54f));
            Sprite("mask"+key,center-new V(1.2f,1.7f)*zoom,w,h,turn,flip,Fade(arming?gold:Hex("ddc3a1"),.69f));
        }
        if(!InRun||arming&&cue>.7f)Keyline(key,center,w,h,turn,flip,edge,(InRun?1.15f:big?2.6f:1.72f)*zoom);
        if(InRun){
            Glow(foot,radius*1.22f,radius*.28f,Fade(soot,.67f));
            Glow(center-Y*h*.1f,w*.81f,h*.77f,Fade(arming?red:accent,arming?.19f:.09f));
        }
        Sprite(key,center,w,h,turn,flip,f.cold>.05f?Hex("b9f3ff"):Color.white);
        if(f.flash>.014f)Sprite("mask"+key,center,w,h,turn,flip,Fade(cream,(reduced?.18f:InRun&&big?.31f:.58f)*Clamp01(f.flash/.096f)));
        if(arming&&cue>.68f&&!reduced){
            V spot=at+new V(Cos(f.angle),Sin(f.angle)*.645f)*w*.36f;
            Star(spot,(big?27:13)*zoom*Clamp01((cue-.68f)*4),cream,cue*.8f);
        }
        if(!big)Gesture(f,cel,since,center,at,w,h,side);
        if(k=='h'&&strike>0)Glow(center+new V(w*.28f*side,-h*.14f),w*strike,h*strike,Fade(cream,.8f*strike));
        if(f.state==Stun)Star(center-Y*h*.43f,11*zoom,gold,reduced?0:t*3);
    }
}

