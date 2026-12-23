using UnityEngine;
using V=UnityEngine.Vector2;
using static UnityEngine.Mathf;

public partial class Misprint {
    // The rack, the till and the courier all use one engraving per gun.
    static readonly float[] lengthInHand={77,84,132,114,78,122,154,171,88,146,149,130,155,162,140,106,159,80,168,151,146,85,138,178};
    static readonly float[] bore={.46f,.46f,.44f,.51f,.37f,.5f,.45f,.57f,.45f,.53f,.44f,.5f,.5f,.52f,.47f,.32f,.41f,.38f,.59f,.48f,.48f,.47f,.54f,.78f};
    // Fractional grip and bore on the source engraving. The art rotates about the grip.
    static readonly float[] gripX={.14f,.17f,.15f,.13f,.15f,.15f,.13f,.12f,.15f,.16f,.16f,.15f,.12f,.14f,.15f,.12f,.13f,.17f,.14f,.14f,.12f,.14f,.15f,.13f};
    static readonly float[] gripY={.76f,.75f,.78f,.77f,.70f,.76f,.81f,.81f,.76f,.76f,.74f,.73f,.73f,.77f,.72f,.71f,.72f,.68f,.67f,.73f,.72f,.71f,.76f,.84f};
    float GripHeight(int id){
        var art=stamps["rack"+id];
        return HandSize(id)*art.h/art.w;
    }
    float BoreOffset(int id)=>InRun?(bore[id]-gripY[id])*GripHeight(id)*(aim.x<0?-1:1):0;
    bool chargedShot;
    float HandSize(int id)=>lengthInHand[id]*(InRun?.81f:1);
    float Barrel(int id)=>HandSize(id)*(InRun?.98f-gripX[id]:lengthInHand[id]>100?.81f:.91f);
    void DrawIron(Gun gun){
        int id=gun.id;
        string key="rack"+id;
        bool left=InRun?aim.x<0:Cos(yaw)<0;
        float width=HandSize(id),h=width*stamps[key].h/stamps[key].w;
        V center=At(width*(width>100?.31f:.42f),(.5f-bore[id])*h*(left?-1:1));
        if(InRun)center=At(width*(.5f-gripX[id]),(.5f-gripY[id])*h*(left?-1:1));
        float angle=left?yaw-PI:yaw;
        if(id==7&&move.sqrMagnitude<.025f&&muzzle<.1f&&roll<0){
            V a=At(Barrel(id),BoreOffset(id)),b=At(778,BoreOffset(id));
            Line(a,b,1.5f,Fade(red,.49f));Glow(a,15,13,Fade(red,.7f));
        }
        Keyline(key,center,width*inkScale,0,angle,left,night,1.65f*inkScale);
        Sprite(key,center,width*inkScale,0,angle,left);
        if(InRun){
            Oval(pen,6.2f*inkScale,5.6f*inkScale,night,yaw);
            Oval(pen,5.1f*inkScale,4.2f*inkScale,Hex("644833"),yaw);
            Line(At(-3,left?2:-2),At(3,left?2:-2),1.8f*inkScale,Hex("e0b17a"));
        }
        if(lengthInHand[id]>100){
            float pump=(id==2||id==5?21:6)*muzzle;
            V knuckle=At(width*.32f-pump,(left?-1:1)*Max(6,h*.135f));
            if(InRun)knuckle=At(width*.32f-pump*.44f,BoreOffset(id)+(left?-1:1)*h*(id==23?.012f:.105f));
            Oval(knuckle,5.6f*inkScale,4.6f*inkScale,night,yaw);
            Oval(knuckle,4.6f*inkScale,3.7f*inkScale,Hex("76523c"),yaw);
            if(id==10||id==13||id==18||id==22){
                for(int j=0;j<3;j++){
                    V vent=At(width*(.47f+j*.075f),reduced?0:Sin(j*2.1f+t*(6+39*spin))*5);
                    Glow(vent,13*inkScale,8*inkScale,Fade(gun.color,.43f+muzzle*.28f));
                    Oval(vent,2.6f*inkScale,2*inkScale,cream);
                }
            }
        }
        if(id==0&&gun.hammer==5&&gun.ammo>0){
            V at=At(width*.38f,0);
            Glow(at,23*inkScale,21*inkScale,Fade(gold,reduced?.35f:.50f+.25f*Sin(t*19)));
            Star(at,6*inkScale,cream);
        }
    }
    void DrawFlash(int id, Color accentColor){
        float tip=Barrel(id),u=Clamp01(flash/.06f);
        V m=At(tip,BoreOffset(id));
        Color tint=lastElement<0?cyan:lastElement>0?gold:accentColor;
        if(reduced){Oval(m,4*inkScale,3*inkScale,cream);return;}
        bool big=chargedShot||id==2||id==6||id==12||id==23;
        float d=(big?56:id==10?21:36)*inkScale*(.5f+.5f*u);
        V a=Dir(yaw)*d,b=new V(-a.y,a.x);
        Glow(m,2*d,1.32f*d,Fade(tint,u*.67f));
        for(int i=-1;i<=1;i++){
            V end=m+a*(i==0?1.33f:.53f)+b*(i*.43f);
            Tri(m-b*.21f,end,m+b*.21f,Fade(tint,u));
            Tri(m-b*.12f,V.Lerp(m,end,.78f),m+b*.12f,Fade(bone,u));
        }
        if(id==7)Star(At(27,Cos(yaw)<0?19:-19),37*inkScale*u,cream);
        if(chargedShot||id==9)Ring(m,22*inkScale,22*inkScale,3*inkScale,cream);
    }

    // Bounded purely visual effects use their own sequence, isolated from encounter RNG.
    struct Hull {public V at,v;public float age;public bool red;}
    struct Negative {public V at;public char kind;public float life;public bool left;}
    struct Spill {public V at;public float life,next;public int element;}
    readonly Hull[] hulls=new Hull[24];
    readonly Negative[] negatives=new Negative[9];
    readonly Spill[] spills=new Spill[4];
    int hullIndex,photoIndex,spillIndex;
    void ClearAftermath(){
        chargedShot=false;
        hullIndex=photoIndex=spillIndex=0;
        System.Array.Clear(spills,0,spills.Length);
        System.Array.Clear(negatives,0,negatives.Length);
        System.Array.Clear(hulls,0,hulls.Length);
    }
    void Eject(int id,float a){
        if(reduced||touring||(id!=0&&id!=2&&id!=3&&id!=5&&id!=10&&id!=11))return;
        for(int i=0;i<(id==2?2:1);i++){
            int j=hullIndex++%hulls.Length;
            hulls[j]=new Hull{at=hero+Dir(a)*18,v=-Dir(a)*(102+27*i)+Dir(a+PI*.5f)*Sin(12.5f*j+j)*87,red=id==2,age=.001f};
        }
    }
    void SpillCoffee(V p,int element){
        spills[spillIndex++%spills.Length]=new Spill{at=p,life=1.26f,next=.24f,element=element};
        Sound("steam");
    }
    void TickAftermath(float step){
        for(int i=0;i<hulls.Length;i++)if(hulls[i].age>0&&hulls[i].age<1)hulls[i].age+=step;
        for(int i=0;i<negatives.Length;i++)if(negatives[i].life>0)negatives[i].life-=step;
        for(int i=0;i<spills.Length;i++){
            ref Spill pool=ref spills[i];
            if(pool.life<=0)continue;
            pool.life-=step;
            pool.next-=step;
            if(pool.next>0)continue;
            pool.next+=.24f;
            foreach(Foe f in foes)if(!f.dead&&(f.pos-pool.at).sqrMagnitude<Pow(106+f.r,2))Hit(f,4,pool.element);
        }
    }
    void DrawSpills(){
        foreach(var pool in spills){
            if(pool.life<=0)continue;
            float f=Clamp01(pool.life*4),r=106*zoom;
            V p=P(pool.at);
            Oval(p,r,r*.645f,Fade(Hex("43160b"),.87f*f));
            Ring(p,r,r*.645f,2.5f*zoom,Fade(gold,.8f*f));
            for(int i=0;i<7;i++){
                float c=reduced?.4f:Repeat(t*1.81f+i*.36f,1);
                V b=p+new V(Cos(i*8),Sin(i*8)*.64f)*(.72f*r);
                Ring(b,(4+c*17)*zoom,(3+c*11)*zoom,2*zoom,Fade(cream,f*(1-c)));
                if(!reduced)Glow(b-Y*62*zoom*c,r*.13f,r*.26f,Fade(cream,.57f*f*Sin(PI*c)));
            }
        }
    }
    void DrawAftermath(float sc){
        if(reduced)return;
        foreach(var h in hulls){
            float u=h.age;if(u<=0||u>=1)continue;
            float lift=u<.36f?29*(1-u/.36f)+39*Sin(PI*u/.36f):u<.53f?11*Sin(PI*(u-.36f)/.17f):0;
            V p=P(h.at+h.v*Min(u,.57f))-Y*lift*sc;
            float a=Min(u,.53f)*25+h.v.y,f=Clamp01(2-2*u);
            RectFill(p,17*sc,8*sc,Fade(night,f),a);
            RectFill(p,14*sc,5*sc,Fade(h.red?red:gold,f),a);
            RectFill(p+Dir(a)*5*sc,3*sc,6*sc,Fade(cream,f),a);
        }
        foreach(var n in negatives){
            if(n.life<=0)continue;
            float a=n.life/.56f;V p=P(n.at)-Y*47*sc;
            Keyline(celNames[n.kind-'a',3],p,0,114*sc,0,n.left,Fade(cyan,a*.85f),2*sc);
            Sprite("mask"+celNames[n.kind-'a',3],p,0,114*sc,0,n.left,Fade(a>.79f?cream:night,a));
        }
    }
    void DrawBody(Round s,V p,float sc){
        float h=sc*(reduced?54:79)*Clamp01(s.life*8);
        if(h<=0)return;
        V at=p-Y*(reduced?19:22+36*Sin(PI*Clamp01(s.age/.34f)))*sc;
        string art=celNames[s.payload-'a',3];
        float tilt=reduced?0:s.age*20*Sign(s.vx);
        Keyline(art,at,0,h,tilt,false,gold,2*sc);
        Sprite(art,at,0,h,tilt,false);
    }

    // Only first-generation shots can trigger an encore. All secondary
    // projectiles still use normal cover, elemental damage and kill credit.
    void FinishRound(Round s,Foe f){
        V p=f.pos;
        switch(s.id){
            case 1:{
                Foe next=Acquire(s,480,PI+.01f);
                if(next==null)break;
                var letter=Emit(1,s.element,p.x,p.y,Angle(next.pos-p),.68f*s.dmg,940,11,.67f);
                if(letter==null)break;
                letter.child=true;
                Sound("forward");AddShock(p.x,p.y,64,cyan);
                break;
            }
            case 2:case 4:case 9:{
                if(s.id==2&&s.age>.25f||s.id==4&&s.banks!=0)break;
                var body=Emit(2,s.element,p.x,p.y,s.a,s.id==4?32:16,882,32,.34f);
                if(body==null)break;
                body.child=true;body.payload=f.kind;
                Sound("thud");AddShock(p.x,p.y,86,gold);
                break;
            }
            case 7:
                negatives[photoIndex++%negatives.Length]=new Negative{at=p,kind=f.kind,life=.56f,left=Cos(f.angle)<0};
                Sound("shutter");
                break;
            case 8:
                if(!s.returning)break;
                for(int j=shots.Count-1;j>=0;j--)if(ToLine(shots[j].pos,p,hero)<43){
                    Burst(shots[j].pos,cyan,3);shots.RemoveAt(j);
                }
                AddArc(p.x,p.y,hero.x,hero.y,cyan);
                break;
            case 21:
                for(int j=0;j<8;j++){
                    var pop=Emit(21,s.element,p.x,p.y,s.a+PI*j/4,8,590,7,.46f);
                    if(pop!=null){pop.child=true;pop.side=j;}
                }
                Sound("pop");AddShock(p.x,p.y,81,gold);
                break;
        }
    }
}
