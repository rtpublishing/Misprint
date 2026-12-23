using UnityEngine;
using V=UnityEngine.Vector2;
using static UnityEngine.Mathf;

public partial class Misprint {
    // Each district has a daylight source and a different colour of electric light.
    static readonly Color[] skylight={Hex("83ccff"),Hex("91efce"),Hex("c4edff"),Hex("bc9df9"),Hex("abafff"),Hex("75bacf")};
    static readonly Color[] lamplight={Hex("ffa24a"),Hex("ffdc83"),Hex("fbb98a"),Hex("ff834f"),Hex("ef82bd"),Hex("ff712b")};
    static readonly float[] slope={.61f,-.38f,.28f,-.76f,.84f,-.53f};
    int LightFloor=>tryingGun?0:floorNo;
    void SetStreetLight(){
        bool inside=ReprintActive&&block!=null&&backdrop.mainTexture==block;
        if(!inside){backdrop.SetVector("_Pavement",Vector4.zero);return;}
        V origin=P(V.zero)-mid,foot=P(hero)-mid;
        Color sky=skylight[LightFloor],lamp=lamplight[LightFloor];
        backdrop.SetVector("_Pavement",new Vector4(origin.x,origin.y,1/zoom,services||Treasure?.39f:1));
        backdrop.SetVector("_Skylight",new Vector4(sky.r,sky.g,sky.b,slope[LightFloor]));
        backdrop.SetVector("_Practical",new Vector4(lamp.r,lamp.g,lamp.b,room*157%480-256));
        backdrop.SetVector("_Courier",new Vector4(foot.x,foot.y,0,0));
    }
    // The strongest nearby flash replaces the default sky direction for one shadow.
    V ShadowDirection(V pos,out float strength){
        V dir=new V(-slope[LightFloor],.42f);
        strength=0;
        foreach(var l in lights){
            if(l.duration<=0||t-l.start>=l.duration||reduced)continue;
            V d=pos-l.pos;
            float u=(1-(t-l.start)/l.duration)*(1-d.sqrMagnitude/(l.radius*l.radius));
            if(u>strength){strength=u;dir=V.Lerp(new V(-slope[LightFloor],.42f),new V(d.x,d.y*.64f).normalized,Clamp01(u*1.7f));}
        }
        return dir;
    }
    void CastInk(string key,V world,V baseAt,float w,float h,bool flip){
        if(!ReprintActive||!stamps.TryGetValue("mask"+key,out var src))return;
        V dir=ShadowDirection(world,out float f);
        if(w<=0)w=h*src.w/src.h;
        V tip=baseAt+dir*h*(.68f+.3f*f);
        V side=X*w*.47f;
        int i=verts.Count;
        float a=flip?src.uv1.x:src.uv0.x,b=flip?src.uv0.x:src.uv1.x;
        Color near=Fade(night,.59f+f*.22f),far=Fade(night,.11f+f*.16f);
        DotVertex(tip-side,new V(a,src.uv0.y),far);DotVertex(tip+side,new V(b,src.uv0.y),far);
        DotVertex(baseAt+side,new V(b,src.uv1.y),near);DotVertex(baseAt-side,new V(a,src.uv1.y),near);
        indices.Add(i);indices.Add(i+1);indices.Add(i+2);indices.Add(i);indices.Add(i+2);indices.Add(i+3);
    }
    void Reflected(V at,Color c,float power,float size,int seed){
        float phase=reduced?0:t*2;
        for(int j=0;j<15;j++){
            float u=j/15f,k=Sin(seed+j*8.7f+phase);
            V a=at+new V((k*7+Cos(j*11)*16)*u,u*136)*size;
            RectFill(a,(7+20*Abs(k))*(1.3f-u*.58f)*size,Max(1,2.8f*size),Fade(c,power*(1-u)*(.65f+.35f*k)));
        }
    }
    void PavementLight(){
        if(!ReprintActive)return;
        float z=zoom;
        Color warm=lamplight[LightFloor],cool=skylight[LightFloor];
        if(!services&&!Treasure){
            foreach(var b in street.cover){
                if(b.life<=0)continue;
                V q=P(b.pos),dir=ShadowDirection(b.pos,out float f);
                V d=dir*(77*z*(1+f)),side=X*36*z;
                V a=q-side,c=q+side;
                Color shade=Fade(night,.46f+.19f*f);
                Tri(a,c,c+d,shade);Tri(a,a+d,c+d,shade);
                Glow(q+d*.72f,62*z,22*z,Fade(night,.49f));
                if(b.can){
                    Glow(q,160*z,77*z,Fade(warm,.38f));
                    Reflected(q,warm,.31f,z,b.pos.GetHashCode()%73);
                }
            }
            foreach(var d in street.doors){
                V q=P(d.pos);
                if(q.x< -260||q.x>1540||q.y< -300||q.y>930)continue;
                Color c=Locked(d)?warm:cool;
                Glow(q,267*z,146*z,Fade(c,.31f));
                if(d.dir.y<=0)Reflected(q,c,.37f,z,room);
            }
            if(arena&&giant!=null&&!clear){
                V q=P(giant.pos);
                Glow(q-Y*61*z,448*z,388*z,Fade(cool,.33f));
                Glow(q+Y*137*z,310*z,89*z,Fade(warm,.33f));
            }
            if(!reduced)for(int j=0;j<36;j++){
                float w=Repeat(j*178.33f+room*78+t*7,2*street.w)-street.w;
                float y=Repeat(j*359.41f-t*17,2*street.h)-street.h;
                float u=Repeat((w+y*.645f*slope[LightFloor]+room*157%480-256)*.001f+.5f,1)-.5f;
                if(Abs(u)>.2f)continue;
                V q=P(new V(w+9*Cos(t+j),y));
                Oval(q,1.55f,1.55f,Fade(cream,(1-Abs(u)*5)*.55f));
            }
        }
        if(reduced)return;
        foreach(var l in lights){
            if(l.duration<=0||t-l.start>=l.duration)continue;
            float u=(t-l.start)/l.duration,r=l.radius*z*(.84f+u*.35f),k=(1-u)*(1-u);
            V q=P(l.pos);
            Glow(q,r,r*.55f,Fade(l.color,k*.60f));
            Glow(q,r*.42f,r*.16f,Fade(cream,k*.46f));
            if(l.duration>.15f)Reflected(q,l.color,k*.66f,z,room);
        }
        for(int i=0;i<darts.Count;i+=Max(1,darts.Count/15)){
            var d=darts[i];if(d.wait<=0)Glow(P(d.pos),54*z,21*z,Fade(cyan,.22f));
        }
    }
}
