using UnityEngine;
using V=UnityEngine.Vector2;
using static UnityEngine.Mathf;

public partial class Misprint {
    // Cut the illustration on its original UVs. The strips keep their printed
    // faces while the rollers pull them apart, each on its own arc.
    Stamp[] cutHound,cutPress;
    const int strips=13;
    Stamp[] CutPlate(string key){
        Stamp src=stamps[key];
        var bands=new Stamp[strips];
        for(int j=0;j<strips;j++){
            float x=Lerp(src.uv0.x,src.uv1.x,j/(float)strips);
            float right=Lerp(src.uv0.x,src.uv1.x,(j+1)/(float)strips);
            bands[j]=new Stamp{uv0=new V(x,src.uv0.y),uv1=new V(right,src.uv1.y)};
        }
        return bands;
    }
    void LastImpression(){
        if(channelBoss&&!InRun){
            float q=Clamp01(sceneTime*.77f);
            V pos=P(giant.pos);
            if(q<1)Sprite("wake"+giant.kind+2,pos,677*zoom,Max(1,677*zoom*(1-q*q)*stamps["wake"+giant.kind+2].h/stamps["wake"+giant.kind+2].w));
            Line(pos-X*320*(1-q),pos+X*320*(1-q),3,cream);
            if(q>=1)Label("NO SIGNAL",pos,37,cream);
            return;
        }
        bool dog=room==7,flip=Cos(giant.angle)<0;
        float u=sceneTime,split=Clamp01((u-.46f)*.8f);
        float fade=1-Clamp01((u-1.16f)*1.71f);
        Color sign=dog?Hex("ff4082"):gold;
        string key=InRun?BossPlate(2):dog?"wakeq2":"wakek2";
        V center=P(giant.pos);
        if(!reduced)center+=new V(Sin(u*57)*3,2*Cos(u*39));
        float width=InRun?Min(658,535f*stamps[key].w/stamps[key].h)*zoom:(dog?760:830)*zoom;
        if(fade>0){
            RectFill(mid,1280,720,Fade(night,.31f*fade));
            float v=Clamp01(u*2);
            if(!reduced){
                for(int i=0;i<48;i++){
                    V d=Dir(i*PI/24+u*.08f),n=new V(d.y,-d.x);
                    float tip=width*(.26f+.14f*Sin(i*48)+v*.2f);
                    Tri(center+d*tip,center+d*980+n*43,center+d*980-n*43,Fade(i%4==0?sign:cream,(i%4==0?.17f:.065f)*fade));
                }
            }
            Glow(center,width,width*.92f,Fade(sign,fade*.6f));
            var cuts=InRun?(cutHound??(cutHound=CutPlate(key))):dog?(cutHound??(cutHound=CutPlate(key))):(cutPress??(cutPress=CutPlate(key)));
            float band=width/strips,h=width*stamps[key].h/stamps[key].w;
            for(int j=0;j<strips;j++){
                float q=(j-6)/6f,r=Sin(828*j+97);
                float a=reduced?0:Clamp01((split-.067f*(1+r))*1.32f);
                V distance=new V(q*(420+133*r)*a,(630*a-335-235*r)*a);
                V at=center+X*band*(j-6)+distance;
                float turn=a*(1.21f*r-q*.6f);
                Stamp strip=cuts[flip?strips-1-j:j];
                float w=band+.42f;
                float slip=(2+11*v)*Clamp01(split*6)*fade;
                if(slip>.05f)Quad(strip,at-X*slip,w,h,turn,flip,Fade(cyan,fade*.89f));
                if(slip>.05f)Quad(strip,at+X*slip,w,h,turn,flip,Fade(red,fade*.89f));
                Quad(strip,at,w,h,turn,flip,Fade(Color.white,fade));
                if(u>.22f&&u<.84f&&j<strips-1){
                    float k=Clamp01((u-.22f-j*.014f)*7.5f);
                    V tip=at+new V(band*.5f,h*(k-.5f));
                    Line(at+new V(band*.5f,-h*.5f),tip,2,Fade(cream,Clamp01(1-a*3)));
                    if(k>0&&k<1)Star(tip,21,cream);
                }
            }
        }
        if(InRun)return;
        if(u>.42f){
            float s=Clamp01((u-.42f)*5);
            V at=mid+Y*(181+12*(1-s))+X*Pow(1-s,3)*1040;
            float w=dog?527:462;
            Ticket(at+new V(7,8),w,88,red);Ticket(at-X*6,w,88,cyan);Ticket(at,w,88,night);
            Head(dog?"OFF THE LEASH":"STOP PRESS",at,69,cream);
            Ticket(at+Y*56,w*.55f,28,gold);
            Label(dog?"K-9    /    OUT OF PRINT":"CITY EDITION    /    12:00",at+Y*56,18,night);
        }
    }
}
