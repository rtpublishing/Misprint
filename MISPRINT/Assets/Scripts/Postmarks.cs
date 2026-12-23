using UnityEngine;
using V=UnityEngine.Vector2;
using static UnityEngine.Mathf;
public partial class Misprint {
    struct Cancellation {public V at;public float born;public string name;public Color color;public int face;}
    Cancellation[] cancelled=new Cancellation[30];int strikeCount;
    void CancelWorker(Foe f){
        if(f.boss||strikeCount==cancelled.Length)return;
        cancelled[strikeCount++]=new Cancellation{
            at=f.pos,born=t,face=Cos(f.angle)<0?-1:1,
            name="maskwake"+f.kind+3,
            color=f.kind=='s'||f.kind=='j'?Hex("fa6597"):f.kind=='m'||f.kind=='r'?gold:cyan
        };
    }
    void InkMarks(){
        for(int i=0;i<strikeCount;i++){
            var b=cancelled[i];V p=P(b.at);
            float k=Max(0,1-(t-b.born)*6),z=zoom*(1+(reduced?0:k*k*.7f));
            Color c=Fade(b.color,.22f+.39f*k);
            if(k>0&&!reduced){
                // The last silhouette stamps into the floor stain.
                float h=zoom*(40+64*k);
                Sprite(b.name,p-Y*h*.33f*k,0,h,b.face*(1-k)*.31f,b.face<0,Fade(cream,k*.72f));
                Ring(p,63*z*(1-k),29*z*(1-k),3,Fade(b.color,k));
            }
            Ring(p,49*z,31*z,3*z,c);Ring(p,43*z,27*z,1.5f*z,c);
            Sprite(b.name,p-X*(5*b.face),0,32*z,b.face*.2f,b.face<0,c);
            for(int l=-1;l<=1;l++){
                V q=p+new V(25*b.face,l*8)*z;
                for(int j=1;j<9;j++){
                    V a=p+new V((25+j*8)*b.face,l*8-Sin(j*PI/4)*5)*z;
                    Line(q,a,2*z,c);q=a;
                }
            }
        }
        if(reduced||street.world>0)return;
        // Loose broadsheets flip in the light and trail their ground shadows.
        for(int i=0;i<17;i++){
            float u=(i*.618f+t*.085f)%1,a=Sin(u*PI);
            V pos=new V((i*937+t*56)%(street.w*2)-street.w,Sin(i*119)*street.h*.87f+u*175);
            if(!OnGround(pos))continue;
            V q=P(pos);
            Oval(q+X*15,13*zoom,4*zoom,Fade(night,.37f*a));
            V c=q-Y*(22+31*a)*zoom;float r=Sin(u*PI*2+i)*.46f,z=zoom*(.78f+.32f*Sin(i*291));
            float h=5+12*Abs(Sin(u*12));
            RectFill(c,26*z,h*z,Fade(cream,.43f*a),r);
            V down=new V(-Sin(r),Cos(r));
            RectFill(c-down*h*z*.27f,20*z,2.5f*z,Fade(night,.52f*a),r);
            RectFill(c+down*h*z*.16f,17*z,z,Fade(night,.45f*a),r);
        }
    }
    void PhaseClock(){
        if(!arena||clear||giant==null||giant.dead||giant.state!=Tool||reduced)return;
        float v=1-Clamp01(giant.timer/(plates==3?1.15f:.92f));
        V q=P(giant.pos);Color c=Fade(giant.phase==1?cyan:gold,.66f*Sin(PI*v));
        float r=zoom*(318+660*v);
        for(int i=0;i<60;i++){
            float a=PI*i/30+(1-v)*(1-v);
            V dir=new V(Cos(a),Sin(a)*.645f);
            Line(q+dir*r,q+dir*(r+(i%5==0?92:31)*zoom),i%5==0?6:2,c);
        }
        Ring(q,r,r*.645f,3,c);
    }
}
