using UnityEngine;
using V=UnityEngine.Vector2;
using static UnityEngine.Mathf;

public partial class Misprint {
    // All camera motion is in pixels. The street, aiming inverse and bodies
    // share one projection. Timings are tied to the 120 Hz simulation.
    V lensShift,lensSpeed,lookAhead,focusPoint,impactAt;
    float magnification,lastAccent,impactTime,lastMuzzle;
    int accentRank;
    Color impactInk;
    bool bufferedTrigger;
    struct Lamp { public V pos;public Color color;public float start,duration,radius; }
    readonly Lamp[] lights=new Lamp[12];
    int nextLamp;
    float Framing=>ReprintActive&&!reduced?1+magnification:1;
    void ResetExposure(){
        lensShift=lensSpeed=lookAhead=focusPoint=V.zero;
        lastAccent=impactTime=lastMuzzle=-10;magnification=hitStop=0;
        bufferedTrigger=false;accentRank=nextLamp=0;
        System.Array.Clear(lights,0,lights.Length);
    }
    void KickView(V direction,float force){
        if(!ReprintActive||reduced)return;
        V d=new V(direction.x,direction.y*.645f).normalized*force;
        lensShift=V.ClampMagnitude(lensShift+d,11);
        lensSpeed=V.ClampMagnitude(lensSpeed+d*9,130);
    }
    void LensFire(int id,float a,Color color){
        if(!ReprintActive||t-lastMuzzle<.093f)return;
        lastMuzzle=t;
        float impulse=Book[id].gap>.35f?3.4f:Book[id].gap<.1f?.55f:1.15f;
        KickView(-Dir(a),impulse);
        LightPulse(hero+Dir(a)*(Barrel(id)+20),Color.Lerp(color,gold,.32f),172+impulse*34,.12f);
    }
    void LightPulse(V pos,Color c,float radius,float life){
        if(!ReprintActive||reduced)return;
        lights[nextLamp]=new Lamp{pos=pos,color=c,start=t,duration=life,radius=radius};
        nextLamp=(nextLamp+1)%lights.Length;
    }
    void Strike(V at,Color c,int rank,int ticks,float push,V direction){
        if(!ReprintActive||reduced||state!=State.Game)return;
        float gap=t-lastAccent;
        if(gap<(rank>=4?.13f:rank>=3?.21f:.39f)&&rank<=accentRank)return;
        lastAccent=t;accentRank=rank;
        V d=at-cam;
        focusPoint=new V(Clamp(d.x*zoom,-285,285),Clamp((d.y*.645f-32)*zoom,-165,165));
        magnification=Max(magnification,arena&&rank<7?Min(push,.024f):push);
        KickView(direction,Min(8,rank*1.34f));
        hitStop=Max(hitStop,ticks*dt);
        if(rank>=3){
            impactTime=t;impactAt=at;impactInk=c;
            LightPulse(at,c,145+rank*39,.19f);
        }
    }
    void ImpactOnFoe(Foe f,float amount,bool broken){
        if(!ReprintActive||reduced)return;
        V dir=(f.pos-hero).normalized;
        if(f.hp<=0){
            bool last=!f.boss&&wave>=street.waves.Length&&!foes.Exists(x=>x!=f&&!x.dead);
            Strike(f.pos,f.boss?gold:cream,f.boss?7:last?5:3,f.boss?18:last?9:5,f.boss?.085f:last?.046f:.021f,dir);
        }else if(broken)Strike(f.pos,gold,4,7,.033f,dir);
        else if(amount>=43)Strike(f.pos,gold,2,3,.014f,dir);
        else if(!f.boss&&amount>=12)Strike(f.pos,cream,1,2,.006f,dir);
    }
    void LensTick(float step){
        if(!ReprintActive)return;
        if(reduced){lensShift=lensSpeed=lookAhead=V.zero;magnification=hitStop=0;return;}
        lensSpeed-=(lensShift*1150+lensSpeed*47)*step;
        lensShift+=lensSpeed*step;
        magnification*=Exp(-11*step);
        V lead=V.zero;
        if(!clear&&!arena&&state==State.Game){
            lead=-new V(aim.x,aim.y*.645f).normalized*(fire?38:20)-move*13;
            if(roll>=0)lead=lookAhead;
        }
        lookAhead=V.Lerp(lookAhead,lead,1-Exp(-step*5.6f));
    }
    V LensOffset(){
        if(reduced)return V.zero;
        if(!ReprintActive)return new V(Sin(clockTime*246),Cos(clockTime*188))*shake;
        V grain=new V(Sin(t*127),Cos(t*91))*Min(2.7f,shake*.36f);
        return lensShift+lookAhead-focusPoint*magnification+grain;
    }
    void DrawStrike(){
        float age=t-impactTime;
        if(!ReprintActive||reduced||age<0||age>.245f)return;
        float k=1-age/.245f;k*=k;
        V center=P(impactAt)-Y*26*zoom;
        center=new V(Clamp(center.x,110,1170),Clamp(center.y,65,655));
        if(accentRank>=4){
            Sprite("shade",mid,1440,830,0,false,Fade(night,.5f*k));
            for(int j=0;j<28;j++){
                V v=Dir(j*2.4f+impactTime);
                float length=Min((v.x<0?0-center.x:1280-center.x)/v.x,(v.y<0?0-center.y:720-center.y)/v.y);
                V edge=center+v*length,n=new V(-v.y,v.x)*(2+j%4);
                float extent=Min(length*.26f,(10+8*Cos(j*7.41f))*accentRank)*(.4f+.6f*k);
                Tri(edge+n,edge-v*extent,edge-n,Fade(j%3==0?impactInk:j%3==1?night:cream,.71f*k));
            }
        }
        for(int j=0;j<11;j++){
            V v=Dir(j*2.4f+impactTime);
            V a=center+v*(28+age*219);
            Line(a,a+v*(14+j%4*9),2.1f,Fade(j%3==0?impactInk:cream,.86f*k));
        }
    }
}
