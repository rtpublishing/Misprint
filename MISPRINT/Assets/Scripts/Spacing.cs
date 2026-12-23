using UnityEngine;
using V=UnityEngine.Vector2;
using static UnityEngine.Mathf;

public partial class Misprint {
    float nextAttack;
    bool OpenShot(V a,V b){
        foreach(var prop in street.cover)
            if(prop.life>0&&ToLine(prop.pos,a,b)<37)return false;
        return true;
    }
    bool ThreatVisible(Foe f){
        V d=f.pos-cam;
        return Abs(d.x)*zoom<597&&Abs(d.y*.645f-28)*zoom<319;
    }
    bool CanSignal(Foe f){
        if(t<nextAttack||!ThreatVisible(f))return false;
        int raised=0;
        foreach(var other in foes)if(other!=f&&!other.dead&&other.state==Wind){
            if(++raised>=2)return false;
            // Don't stack two charges on the same side of the courier.
            if(IsRush(f.kind)&&IsRush(other.kind)&&V.Dot((hero-f.pos).normalized,(hero-other.pos).normalized)>.4f)return false;
        }
        return true;
    }
    static bool IsRush(char k)=>k=='r'||k=='b'||k=='i'||k=='e';
    void Signal(Foe f){
        nextAttack=t+(room==1?.31f:IsRush(f.kind)?.235f:.17f);
        f.rethink=0;
    }
    // A worker picks a short step and finishes it. Backliners seek a firing
    // angle, chargers close the gap, and screeners stay near their partner.
    void Footing(Foe f,float range,float pace,float delta){
        V to=hero-f.pos;
        float d=to.magnitude;
        if((f.rethink-=delta)<=0){
            bool rush=IsRush(f.kind),canSee=OpenShot(f.pos,hero);
            V front=to.normalized,side=new V(-front.y,front.x);
            if(f.flank==0)f.flank=foes.IndexOf(f)%2==0?1:-1;
            V dir;
            if(!ThreatVisible(f)||d>range+158||!ClearLine(f.pos,hero,Min(25,f.r))){
                dir=Chase(f.pos);
            }else if(!canSee){
                // Peek around cover, including when there is no walkable path straight ahead.
                V left=f.pos+side*123,right=f.pos-side*123;
                float Quality(V at)=>!Allowed(at,f.r,false)?-1:OpenShot(at,hero)?2:0;
                float l=Quality(left),r=Quality(right);
                if(l!=r)f.flank=l>r?1:-1;
                dir=Max(l,r)>0?side*f.flank:Chase(f.pos);
            }else{
                float forward=Clamp((d-range)/112,-1,1);
                if(rush)forward=d>range?.96f:d<95?-.4f:.17f;
                float across=rush?.28f:f.kind=='j'?.21f:f.kind=='d'?0:.67f;
                dir=front*forward+side*(across*f.flank);
                if(f.kind=='d'&&d<range+85)dir=V.zero;
                if(f.kind=='l'&&Favourite(f) is Foe partner){
                    V anchor=partner.pos+(partner.pos-hero).normalized*118+side*49*f.flank;
                    dir=V.ClampMagnitude((anchor-f.pos)/110,1);
                }
                if(!rush&&Abs(forward)<.36f&&f.timer<.28f)dir*=.21f;
            }
            V repel=V.zero;
            foreach(var other in foes){
                if(other==f||other.dead)continue;
                V away=f.pos-other.pos;
                float space=f.r+other.r+89;
                if(away.sqrMagnitude<space*space)repel+=away.normalized*Clamp01(1-away.magnitude/space)*1.9f;
            }
            if(InRun&&ThreatVisible(f)&&canSee){
                // Pairs split across the firing axis. Rushers cut off the exit
                // while a gunner on the same bearing seeks the free shoulder.
                V lead=hero+approach*.47f;
                if(rush&&d>168&&Allowed(lead,22,false))
                    dir=V.Lerp(dir,(lead-f.pos).normalized,.56f);
                else if(!rush&&"jld".IndexOf(f.kind)<0){
                    foreach(var mate in foes)if(mate!=f&&!mate.dead&&V.Dot((hero-mate.pos).normalized,front)>.74f){
                        float off=V.Dot(f.pos-mate.pos,side);
                        dir+=side*(off>=0?1:-1)*.92f;
                        break;
                    }
                }
                foreach(var cut in dangers)if(cut.due-t<.49f&&Affected(cut,f.pos+dir*65)){
                    V escape=cut.a==cut.b?(f.pos-cut.a).normalized:side*f.flank;
                    if(!Affected(cut,f.pos+escape*72))dir=escape;
                }
            }
            dir=V.ClampMagnitude(dir+repel,1);
            V probe=f.pos+dir*56;
            if(!Allowed(probe,f.r,false)||HazardAt(probe,22)){
                f.flank=-f.flank;
                V turn=side*f.flank;
                dir=Allowed(f.pos+turn*57,f.r,false)?turn:Chase(f.pos);
            }
            f.step=dir;f.rethink=rush?.117f:.184f;
        }
        if(MoveBody(ref f.pos,f.step*(delta*pace),f.r))f.rethink=Min(f.rethink,.045f);
    }
}
