using UnityEngine;
using System.Collections.Generic;
using V=UnityEngine.Vector2;
using static UnityEngine.Mathf;

public partial class Misprint {
    class Fleck {
        public V pos,vel,a;
        public float z,vz,r,life,max,spin;
        public Color color;
        public int kind;
    }
    List<Fleck> flecks=new List<Fleck>(512);
    Stack<Fleck> pool=new Stack<Fleck>();
    V[] tail=new V[16];int sample;
    void ClearEffects(){for(int i=0;i<16;i++)tail[i]=hero;sample=0;}
    Fleck NewFleck(V p,Color c,float r,float life,int k){
        var a=pool.Count>0?pool.Pop():new Fleck();
        a.pos=p;a.r=r;a.color=c;a.kind=k;a.life=a.max=life;a.z=0;a.vz=0;a.vel=V.zero;
        flecks.Add(a);return a;
    }
    void Shake(float pixels){shake=Max(shake,pixels);}
    void Burst(V pos,Color color,int count=9,float power=220){
        for(int i=0;i<count&&flecks.Count<390;i++){
            float rad=Rand(0,6.28f),v=Rand(.22f,1)*power;
            var a=NewFleck(pos,color,Rand(2,6),Rand(.17f,.54f),i%4==0?1:0);
            a.vel=Dir(rad)*v;a.vz=Rand(15,173);a.z=Rand(4,27);a.spin=rad*6;
        }
    }
    void Boom(V pos,Color color,float radius=100){NewFleck(pos,color,radius,.32f,2);}
    void Trace(V a,V b){NewFleck(b,gold,8,.17f,3).a=a;}
    void AdvanceEffects(float delta){
        if(sample++%2==0){for(int i=15;i>0;i--)tail[i]=tail[i-1];tail[0]=hero;}
        for(int i=flecks.Count-1;i>=0;i--){
            var f=flecks[i];f.life-=delta;
            if(f.life<=0){pool.Push(f);flecks[i]=flecks[flecks.Count-1];flecks.RemoveAt(flecks.Count-1);continue;}
            if(f.kind>1)continue;
            f.pos+=f.vel*delta;f.vz-=500*delta;f.z=Max(0,f.z+f.vz*delta);
            if(f.z==0){f.vz*=-.4f;f.vel*=.75f;}
        }
    }
    void DrawFx(){
        foreach(var f in flecks){
            float u=f.life/f.max,s=f.r*zoom;
            V q=P(f.pos)-Y*f.z*zoom;
            Color c=Fade(f.color,Min(1,2*u));
            if(f.kind==2){
                float r=s*(1-u*u);Glow(q,s*1.7f,s*1.5f,Fade(c,(reduced?.18f:.48f)*u));
                Ring(q,r,r*.79f,1+u*6,Fade(c,u),1-u,4.7f);
                if(!reduced)for(int j=0;j<8;j++){V a=Dir(j*PI/4+.36f);Tri(q+a*(s*.48f),q+a*r*1.2f,q+a*s*.48f+Dir(j*PI/4+1.95f)*s*.14f*u,Fade(cream,u*.68f));}
                continue;
            }
            if(f.kind==3){Line(P(f.a)-Y*21,q-Y*27,s*u,c);Line(P(f.a)-Y*23,q-Y*30,2,cream);continue;}
            if(reduced&&f.kind==1)continue;
            if(f.kind==1)Star(q,s*2*u,c,f.spin);else RectFill(q,s*(1+u),s*.81f,c,f.spin*f.life);
        }
        if(wipe>0){float r=(.55f-wipe)*3000;Ring(P(hero),r,r*.82f,15*wipe,cyan);Ring(P(hero),r+17,r*.82f+17,5*wipe,red);}
    }
    void DrawShots(){
        foreach(var b in shots){
            V q=P(b.pos);float r=Max(7,b.r*zoom);
            if(b.delay>0){
                if(arena&&InRun){if(b.delay<.088f)Glow(q,31,30,Fade(gold,.21f));}
                else Register(q,r+4,red,Min(9,b.delay*13));
                continue;
            }
            Oval(q+Y*r,1.14f*r,.46f*r,Fade(night,.55f));
            if(!reduced)Glow(q,3.15f*r,3.15f*r,Fade(red,.37f));
            V d=new V(b.vel.x,b.vel.y*.645f).normalized;
            Tri(q+new V(-d.y,d.x)*r*.8f,q-d*r*2.15f,q+new V(d.y,-d.x)*r*.8f,Hex("ff174c",.77f));
            Oval(q,r+2.7f,r+2.7f,night);Oval(q,r+1,r+1,cream);Oval(q,r,r,Hex("fc1644"));
            Oval(q,r*.54f,r*.54f,Hex("ff9a58"));Oval(q-Y*r*.1f,r*.40f,r*.42f,Color.white);
        }
    }
    void Scarf(V q,float side){
        V last=q;for(int i=1;i<13;i++){
            float u=i/12f;
            V delta=(P(tail[i])-P(hero))*.41f;
            V tip=q+delta+new V(-side*45*u,8*u*Sin(i*.56f-11*t)-7*u)*zoom;
            Line(last,tip,(13-6*u)*zoom,Hex("98152c"));Line(last-Y*1.6f,tip-Y*1.6f,(9-5*u)*zoom,red);
            if(i==12)Line(tip,tip+X*side*3,5,gold);
            last=tip;
        }
    }
    string[,] couriers;
    void DrawHero(){
        if(couriers==null){
            couriers=new string[10,9];for(int i=0;i<10;i++)for(int j=0;j<9;j++)couriers[i,j]=(i<8?"hero"+i+"x":i==8?"pigeon":"cat")+j;
        }
        float z=Max(zoom,.68f),side=aim.x>=0?1:-1;
        V p=P(hero);Shadow(p,39,11);
        Glow(p-Y*23*z,104*z,86*z,Fade(gold,.145f));
        if((delivered[6]||Has(3))&&shots.Exists(b=>(b.pos-hero).sqrMagnitude<40000)){
            Ring(p,174*zoom,112*zoom,1.5f,Fade(gold,.57f));
            for(int j=0;j<12;j++){
                float a=PI*j/6;
                V u=new V(Cos(a),Sin(a)*.645f);
                Line(p+u*165*zoom,p+u*174*zoom,2,gold);
            }
        }
        if(guard){Ring(p-Y*36*z,46*z,52*z,2,cyan);Star(p+new V(32,-66)*z,9,cream);}
        if(roll<0&&lift){
            float range=runner==1?1.55f:1.075f;
            Color col=ink<6?cyan:gold;float a=Angle(aim)-range;
            for(int j=0;j<18;j++)Tri(p,P(hero+Dir(a+range*j/9)*166),P(hero+Dir(a+range*(j+1)/9)*166),Fade(col,.12f));
            Ring(p,166*zoom,107*zoom,catchFlash>0?6:2,col,a,range*2);
            for(int i=0;i<3;i++){float r=(166-(t*166+39*i)%117)*zoom;Ring(p,r,r*.645f,1.3f,Fade(col,.5f),a+.12f,2*range-.24f);}
        }
        float tilt=Atan2(aim.y*.645f,aim.x);
        if(ReprintActive){DrawCourier(p,z,tilt);return;}
        bool behind=aim.y<-.38f;
        if(behind&&roll<0)DrawGun(p-Y*29*z,tilt);
        int pose=move.sqrMagnitude>.04f?1+(FloorToInt(walk)%8):0;
        if(pose>0&&V.Dot(aim,move)<0)pose=9-pose;
        int facing=runner==0?(RoundToInt(Angle(aim)*4/PI)+8)%8:7+runner;
        string art=couriers[facing,pose];
        float h=runner==0?152:134,angle=0;
        bool flip=runner!=0&&side<0;
        V center=p-Y*(h*(runner==0?.315f:.414f)+Sin(t*5)*1.25f)*z;
        if(roll>=0){
            float u=Clamp01(roll/rollLength);
            int frame=u<.071f?0:u<.204f?1:u<.36f?2:u<.50f?3:u<.71f?4:5;
            side=rollDir.x>=0?1:-1;
            float liftOff=safe?Sin(roll*PI/AirTime)*27:0;
            if(runner==0){
                art="roll"+frame;flip=side<0;
                h=frame==0?75:frame==1?54:frame==2?65:frame==3?69:frame==4?61:83;
                center=p-Y*z*(h*.49f+liftOff);
                angle=side*(frame==2||frame==3?(u*7.1f-(frame==2?1.96f:3.13f)):0);
            }else{
                int cell=frame==0||frame>=4?2:frame==1?0:1;
                art="crew"+((runner-1)*3+cell);flip=side<0;
                h=cell==0?53:cell==1?70:68;center=p-Y*(h*.49f+liftOff)*z;
                angle=side*(frame==0?-.12f:frame==1?.13f:frame==2?-.72f:frame==3?.42f:frame==4?-.28f:.02f);
            }
            if(!reduced&&safe){
                V tangent=new V(rollDir.x,rollDir.y*.645f).normalized;
                V normal=new V(-tangent.y,tangent.x);
                for(int j=-2;j<=2;j++){
                    V bias=normal*(j*12*z);
                    Line(p+bias-tangent*31*z,P(tail[10])+bias,(j==0?3:1.5f)*z,Fade(j%2==0?cream:cyan,.59f));
                }
            }
            if(safe&&!reduced){
                for(int i=3;i>0;i--)Sprite(art,center+P(tail[i*3])-p,0,h*z,angle,flip,Fade(i==1?cyan:red,.29f/i));
                Ring(p,37*z,12*z,2,cyan);
            }
            if(!reduced&&frame>=4){
                // Compress the landing, then bring the shoulders and ears back up.
                float land=Clamp01((u-.50f)*2);
                float down=Sin(PI*Pow(land,.58f));
                float squeeze=1-.146f*down;
                center+=Y*h*z*.48f*(1-squeeze);
                h*=squeeze;
                angle+=side*(.19f*down-.07f*Sin(land*PI*2));
                if(land>.72f){
                    float stand=(land-.72f)/.28f;
                    V into=p-Y*(runner==0?43:50)*z;
                    center=V.Lerp(center,into,stand);
                    h*=1+.13f*stand;
                    if(stand>.57f){art=couriers[facing,0];h=runner==0?150:131;flip=runner>0&&aim.x<0;}
                }
            }
            if(roll>=AirTime&&roll<AirTime+.08f)Ring(p,46*z,12*z,2,Fade(cream,1-(roll-AirTime)/.08f));
        }
        if(roll<0)WetPrint(art,p-Y*10*z,h*z,h*z*.61f,flip,.36f);
        if(runner==0)Scarf(center+Y*(roll<0?8:0),side);
        if(arena||hurt>.93f||safe){
            float shift=safe?4:2;
            Sprite(art,center-X*shift,0,h*z,angle,flip,cyan);
            Sprite(art,center+X*shift,0,h*z,angle,flip,red);
        }
        if(roll>=AirTime){
            for(int j=0;j<12;j++)Ring(p,41*z,12*z,2.4f,red,j*PI/6+t*2.5f,.32f);
        }
        Keyline(art,center,0,h*z,angle,flip,roll<0?cream:safe?cyan:red,safe?3.5f:2.3f);
        Sprite(art,center,0,h*z,angle,flip,hurt>.15f&&Sin(t*39)<-.28f?Fade(Color.white,.63f):Color.white);
        if(!behind&&roll<0)DrawGun(p-Y*29*z,tilt);
        Oval(p,6,5,night);Oval(p,3.9f,3.3f,safe?cyan:cream);
        if(roll<0&&rollCool>0){
            float progress=1-Clamp01(rollCool/Recovery);
            Ring(p,30*z,10*z,3.6f,night,0,PI);
            Ring(p,30*z,10*z,1.9f,cream,0,PI*progress);
        }
    }
    void DrawScene(){
        DrawStreet();LightStreet();
        DrawSpills();if(InRun)DrawPressure();
        foreach(var f in foes)if(!f.dead)DrawTell(f);
        foreach(var f in foes)if(!f.dead)DrawFoe(f);
        DrawFire();DrawFx();DrawCopy();DrawStrike();DrawImprint();DrawHero();CarryIssue();DrawShots();SeenAtDoor();
        Sprite("shade",mid,1730,1040,0,false,Fade(night,.64f));
        if(hurtFlash>0)Sprite("shade",mid,1370,770,0,false,Fade(red,reduced?hurtFlash:hurtFlash*1.87f));
        if(state==State.Game&&!shopping&&!pad&&!usingTouch){
            V p=pointer;float r=11+kick*3;Ring(p,r,r,2,night);
            for(int i=0;i<4;i++){V d=Dir(i*PI*.5f);
                Line(p+d*(r-4),p+d*(r+7),5,night);Line(p+d*(r-4),p+d*(r+7),2.5f,cream);}
            Oval(p,2,2,gold);
        }
    }
}
