using UnityEngine;
using V=UnityEngine.Vector2;
using static UnityEngine.Mathf;

public partial class Misprint {
    // Title only. Never enter through a paused run, spend a drop, or increment Edition.
    bool tryingGun;
    int savedRunner;
    void TryGun(int id){
        if(!tryingGun)savedRunner=runner;
        tryingGun=true;rackPick=id;runner=id<3?id:savedRunner;
        hp=6;kills=stage=0;charge=0;ink=4;echo=default;
        Loadout(id);
        foreach(var c in rooms[1].cover)c.life=c.can?12:38;
        Enter(1,0);clear=false;hero=new V(-263,0);aim=X;ClearEffects();
        cam=new V(-55,-58);delay=.35f;
        // Identical opening fan for every trial. Never take a plate from tomorrow.
        for(int lane=-2;lane<=2;lane++)RecordVolley(V.zero,lane*.24f,310,0,0);
        loaded=CutPlate(writing);writing=null;openingShot=false;
        Target('b',-45,0,34,23,.93f);
        Target('c',134,0,66,26,1.45f);
        Target('c',293,-116,66,26,1.97f);
        void Target(char kind,float x,float y,float life,float radius,float timer){
            V point=new V(x,y);
            foes.Add(new Foe{kind=kind,pos=point,origin=point,hp=life,max=life,r=radius,dir=-X,timer=timer});
        }
    }
    void RangeTick(){
        if(pack[slot].ammo==0)pack[slot].ammo=pack[slot].max;
        if(foes.Count!=0||(delay-=dt)>0)return;
        delay=.94f;strikeCount=0;
        if(wave>=street.waves.Length)wave=0;
        Spawn();
    }
    void LeaveRange(){
        tryingGun=false;runner=savedRunner;
        loaded=null;ResetReprintRoom();ResetExposure();
        ClearFire();shots.Clear();foes.Clear();ClearEffects();
        prior=State.Title;Change(State.Rack);pack.Clear();Score("title");
    }
    void RangeLabel(){
        V p=new V(154,50);
        Stroke(p,317,71,Fade(soot,.83f),-.035f);
        ShadowText(Book[rackPick].name.ToUpperInvariant(),p,29,cream);
        ShadowText(kills+"   "+(kills==1?"kill":"kills"),new V(116,103),22,gold);
        ShadowText(usingTouch?"Tap gun to switch":pad?"RB    Next gun":"R    Next gun",new V(1160,621),18,cream);
        Stroke(new V(1160,53),195,55,night);
        ShadowText(usingTouch?"Gun rack":pad?"Start    Rack":"Esc    Rack",new V(1160,53),21,cream);
    }

    // Deterministic inputs for a short capture of the playable range.
    static readonly int[] filmGuns={0,1,2,6,7,9,13,21,22,23};
    void GunFilm(){
        upTap=downTap=leftTap=rightTap=rollPressed=pressed=back=accept=interact=mapTap=swapPressed=false;
        move=V.zero;fire=lift=printDown=false;
        if(frame==0){prior=State.Title;Change(State.Rack);rackPick=0;pointer=new V(330,265);}
        if(frame<99)return;
        int n=(frame-99)/152,beat=(frame-99)%152;
        if(n>=filmGuns.Length)return;
        if(beat==0){TryGun(filmGuns[n]);editList.Add(frame+" range "+rackPick);}
        Foe target=null;
        foreach(Foe f in foes)if(!f.dead&&(target==null||(f.pos-hero).sqrMagnitude<(target.pos-hero).sqrMagnitude))target=f;
        if(target!=null){
            aim=(target.pos-hero).normalized;pointer=P(target.pos)-Y*26*zoom;
            fire=beat>13;
        }
        if(beat>41&&beat<121)move=(n%2==0?Y:-Y)*.38f;
        if(beat==122&&(n==1||n==4||n==7)){move=Y;rollPressed=true;}
        if(beat==151)editList.Add(frame+" hits "+kills);
    }
}
