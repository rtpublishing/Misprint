using UnityEngine;
using V=UnityEngine.Vector2;
using static UnityEngine.Mathf;

public partial class Misprint {
    float clearedAt=-10,restoredAt=-10,watchedAt=-10,pickTime=-10;
    int picked,discarded;
    V pickFrom,discardFrom;
    readonly Stamp[] doorHalf={new Stamp(),new Stamp()};
    float ClearAge=>t-clearedAt;
    float RestoreAge=>t-restoredAt;
    void ResetSceneCues(){
        clearedAt=watchedAt=restoredAt=pickTime=-10;
        foreach(var c in street.cover)c.brokenAt=-10;
    }
    // Retire the hitboxes now. Only the two halves of each round survive the bell.
    void RingOff(){
        foreach(var shot in shots){
            if(flecks.Count>=480)break;
            float rot=Angle(shot.vel);
            for(int side=-1;side<=1;side+=2){
                float angle=rot+side*PI/2;
                var f=NewFleck(shot.pos,side>0?cream:gold,4,reduced?.13f:.29f,0);
                f.vel=Dir(angle)*(reduced?14:88);
                f.vz=reduced?0:102;f.spin=angle*3;
            }
        }
        shots.Clear();
        foreach(var line in streaks){
            for(int j=0;j<8;j++){
                var f=NewFleck(V.Lerp(line.a,line.b,(j+.5f)/8),gold,4,.13f+.016f*j,0);
                f.vz=reduced?0:71;f.spin=j;
            }
        }
        streaks.Clear();
    }
    void OpenHatch(V v,bool open,bool shortcut){
        float time=open?(shortcut?RestoreAge:ClearAge):0;
        V p=P(v),top=p-Y*(22*zoom);
        float w=174*zoom,h=w*stamps["streetProp5"].h/stamps["streetProp5"].w;
        float u=open?SmoothStep(0,1,Clamp01((time-.065f)/.37f)):0;
        Shadow(p,89,30);
        if(open){
            Sprite("streetProp4",top,w,0);
            Glow(p,133*zoom,71*zoom,Fade(gold,.32f*u));
        }
        if(u>=1)return;
        if(reduced||!open){if(!open)Sprite("streetProp5",top,w,0);return;}
        var src=stamps["streetProp5"];
        // Fold the two leaves toward their hinges. The padlock catches the light first.
        float midX=(src.uv0.x+src.uv1.x)*.5f;
        for(int i=0;i<2;i++){
            float side=i*2-1;
            var half=doorHalf[i];
            half.uv0=new V(i==0?src.uv0.x:midX,src.uv0.y);
            half.uv1=new V(i==1?src.uv1.x:midX,src.uv1.y);
            float width=w*(1-u)*.5f;
            Quad(half,top+X*side*(w*.5f-width*.5f)-Y*Sin(PI*u)*17*zoom,width,h,-side*.08f*Sin(PI*u),false,Color.white);
        }
        float lift=Clamp01(time*2.42f);
        V spark=p+Y*8-Y*lift*77;
        Star(spark,18*Sin(PI*lift),cream,lift*1.7f);
        for(int i=-4;i<=4;i++){
            V q=p+new V(i*22*lift,21*lift-Abs(i)*5*Sin(PI*lift))*zoom;
            Oval(q,9*lift,4*lift,Fade(gold,(1-lift)*.48f));
        }
    }
    void Debris(Cover box){
        V p=P(box.pos);float age=t-box.brokenAt,z=zoom;
        if(box.can){
            Oval(p,63*z,32*z,Fade(soot,.59f));
            Ring(p,52*z,26*z,5*z,Fade(night,.46f));
            if(!reduced&&age<.96f)for(int j=0;j<7;j++){
                float u=Clamp01(age*1.32f-j*.051f);
                V q=p+new V(Sin(j*64)*43*(1+u),-32*u-61*u*u)*z;
                Oval(q,(8+19*u)*z,(7+12*u)*z,Fade(soot,.51f*Sin(PI*u)));
                Glow(q,26*z,18*z,Fade(gold,Max(0,.77f-2*u)));
            }
        }else{
            // Each splinter comes down in exactly the patch where it remains on return.
            float a=Clamp01(age*2.44f),fall=reduced?0:4*a*(1-a);
            for(int j=0;j<8;j++){
                V q=p+new V(52*Sin(j*27+box.pos.x),22*Cos(j*7.17f))*z*(1-(reduced?0:Pow(1-a,2)));
                V at=q-Y*(fall*(31+j*9)*z);
                float turn=j*1.55f+fall*(j%3-1)*1.74f;
                RectFill(q,(12+j)*z,5*z,Fade(night,.54f),turn);
                RectFill(at,(10+j)*z,3*z,Fade(j%2==0?gold:Hex("b77a47"),.67f-.29f*a),turn);
            }
        }
    }
    void TakeIssue(Delivery d,int i){
        pickTime=t;pickFrom=d.Spot(i);
        picked=i==0?d.first:d.second;
        discarded=d.Count==2?(i==0?d.second:d.first):-1;
        discardFrom=d.Spot(1-i);
    }
    void CarryIssue(){
        float age=t-pickTime;
        if(age>=.37f||reduced)return;
        float u=Clamp01(age/.37f),ease=SmoothStep(0,1,u);
        V at=V.Lerp(P(pickFrom)-Y*38,P(hero)-Y*29*zoom,ease)-Y*Sin(u*PI)*89;
        if(picked>=0)Sprite("rack"+picked,at,119-79*u,0,-.18f+u*.71f,false,Fade(Color.white,1-u*u));
        else Envelope(at,65-57*u,mint);
        if(discarded>=0){
            V p=P(discardFrom)-Y*34;
            Sprite("rack"+discarded,p,117*(1-ease),0,-.18f-.55f*u,false,Fade(cream,1-u));
            Ring(p,56*(1-ease),21*(1-ease),2,Fade(gold,1-u));
        }
    }
    void SeenAtDoor(){
        if(reduced||t>.188f||lastRoom<0||tryingGun)return;
        float u=Clamp01(t/.188f);
        // Clear the centre first so there is never a blind step on entering a room.
        float w=314*Pow(1-u,3);
        for(int i=-1;i<=1;i+=2){
            V p=mid+X*i*(650-w*.5f);
            RectFill(p,w,780,Fade(night,.94f),i*.023f);
            RectFill(p-X*i*w*.5f,4,780,Fade(accent,1-u),i*.023f);
        }
    }
}
