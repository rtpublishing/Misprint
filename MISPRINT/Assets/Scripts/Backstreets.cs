using UnityEngine;
using V=UnityEngine.Vector2;
using static UnityEngine.Mathf;

public partial class Misprint {
    // Every side street re-enters the original road network. A restored service
    // opens a second outlet and stays with the courier until the next morning.
    static readonly string[] quarters={"Low Water","Glass Gardens","The Foundry","Whiteout","After Hours","Longwave"};
    static readonly int[] junction={1,3,8,20,26,32},outlet={12,14,4,24,30,36};
    static readonly V[] sideStairs={new V(235,259),new V(-585,315),new V(-534,187),new V(431,-358),new V(438,234),new V(-443,348)};
    static readonly string[] serviceNames={"Roll clears nearby shots","Faster roll recovery","First round after a roll burns","Catches return a frost bolt","Incoming rounds slow down","Every seventh shot echoes"};
    static readonly string[] tasks={"Prime both pumps","Roll through both blooms","Fire into both kilns","Hold catch at both aerials","Run the order across the diner","Tune both horns on the beat"};
    readonly bool[] power=new bool[6];
    readonly int[] lit=new int[6];
    bool hotChamber;
    float tune,deadline;
    int octave,neighbours;
    int DistrictID=>street.world;
    bool Detour=>room>=38&&room<50;
    bool StudioStreet=>room>=50?DistrictID>=3:room>=20&&room<38||room>=44;
    bool WorkshopRoom=>Detour&&(room&1)!=0;
    bool InStreet=>room!=19&&!services&&!tryingGun;
    bool HasStop=>room==junction[DistrictID]&&!tryingGun;
    V WestExit=>-X*731;
    V EastExit=>X*731;
    V Machine(int side)=>Y*(side==0?-371:371);
    bool Beat=>Cos(t*PI)>.03f;
    float Recovery=>RollTime+(power[1]&&!tryingGun?0:Max(0,(runner==2?.041667f:.075f)-(InRun?station[1]*.012f:0)));
    void ResetDistricts(){
        for(int k=0;k<6;k++){lit[k]=0;power[k]=false;}
        hotChamber=false;octave=0;
    }
    void StreetScore()=>Score(InStreet?"quarter"+DistrictID:"play");
    void ArrivalDistrict(){
        tune=deadline=0;
        if(WorkshopRoom&&DistrictID==4&&!power[4])lit[4]=0;
        if(Detour){
            hero=X*(lastRoom>room?552:-542);
            aim=lastRoom>room?-X:X;
            SnapFloor(ref hero,20);
            cam=hero*.54f;
        }else if(lastRoom>=38&&lastRoom<50){
            hero=HasStop?sideStairs[DistrictID]:room==4?-Y*255:V.zero;
            SnapFloor(ref hero,20);
            for(int i=1;i<=60&&!Allowed(hero,20,false);i++){
                V site=hero+Dir(2.4f*i)*(34+5*i);
                if(Allowed(site,20,false))hero=site;
            }
            cam=hero*.72f;
        }
    }
    void Ride(int dest){
        Sound("roll");Enter(dest,room);arrival=.3f;
    }
    bool CloseTo(V at)=>V.Distance(hero,at)<137;
    bool UseDistrict(){
        if(!clear||tryingGun||arrival>0)return false;
        int k=DistrictID;
        if(HasStop&&CloseTo(sideStairs[k])){Ride(38+2*k);return true;}
        if(!Detour)return false;
        if(CloseTo(WestExit)){Ride(WorkshopRoom?room-1:junction[k]);return true;}
        if(CloseTo(EastExit)&&(!WorkshopRoom||power[k])){Ride(WorkshopRoom?(InRun?junction[k]:outlet[k]):room+1);return true;}
        if(!WorkshopRoom||power[k])return false;
        for(int i=0;i<2;i++){
            if(!CloseTo(Machine(i))||(lit[k]&(1<<i))!=0)continue;
            if(k==0||k==2&&pack[slot].ammo==0||k==4&&(i==0||deadline>t)||k==5&&Beat)StartMachine(i);
            else if(k==5)Sound("pop");
            return true;
        }
        return false;
    }
    void StartMachine(int i){
        int k=DistrictID,mask=1<<i;
        if((lit[k]&mask)!=0)return;
        lit[k]|=mask;
        if(k==4&&i==0)deadline=t+5.5f;
        tune=0;
        V v=Machine(i);
        Burst(v,cream,24,260);Boom(v,accent,158);Sound("edit");
        if(lit[k]!=3)return;
        neighbours|=1<<k;
        if(!proof){PlayerPrefs.SetInt("Neighbours",neighbours);PlayerPrefs.Save();}
        if(InRun)Bank(1);restoredAt=t;power[k]=true;Sound("bell");Boom(hero,gold,340);
        Note(serviceNames[k]);
    }
    void ReturnSpark(){
        V axis=aim;
        float d=1400;
        foreach(var f in foes)if(!f.dead&&V.Distance(f.pos,hero)<d){
            d=V.Distance(f.pos,hero);axis=(f.pos-hero).normalized;
        }
        Emit(0,-1,hero.x,hero.y,Angle(axis),12,1320,8,.95f);
    }
    void DistrictTick(){
        if(!InStreet)return;
        int k=DistrictID;
        if(WorkshopRoom&&!power[k]){
            if(k==4&&lit[k]==1&&t>deadline){lit[k]=0;Sound("pop");}
            bool tuning=false;
            for(int i=0;i<2;i++){
                if((lit[k]&(1<<i))!=0)continue;
                V v=Machine(i);
                if(k==1&&roll>=0&&V.Distance(hero,v)<92)StartMachine(i);
                if(k==2)foreach(var round in rounds)if(round.on&&(new V(round.x,round.y)-v).sqrMagnitude<80*80){StartMachine(i);break;}
                if(k==3&&lift&&CloseTo(v)){tuning=true;tune+=dt;if(tune>=.52f)StartMachine(i);}
            }
            if(!tuning)tune=0;
        }
        if(arena||clear)return;
        // The car, heat and sunlight are opportunities to lead a pursuer into danger.
        if(k==1||k==2||k==3){
            foreach(var f in foes)if(!f.dead&&!f.boss){
                if(k==1&&InBeam(f.pos))f.cold=Max(f.cold,.19f);
                if(k==2&&Pulse<dt&&Abs(f.pos.x)<154)Hit(f,38,1);
                if(k==3&&Pulse>=4.8f&&Abs(f.pos.y)<90&&Abs(f.pos.x-CarX)<108)Hit(f,dt*244);
            }
        }else if(k==5&&Pulse<dt){Sweep(V.zero,330);Boom(V.zero,gold,330);Sound("bell");}
    }
    float Pulse=>t%7;
    float CarX=>(Pulse-5.87f)*1240;
    bool InBeam(V p)=>Abs(p.x+.34f*p.y-310*Cos(.58f*t))<111;
    V DistrictFlow(V p){
        if(!InStreet||clear||arena||DistrictID!=0||street.kind=="tide"||Abs(p.y)>111)return V.zero;
        return X*(power[0]?0:83*Sin(t*1.58f));
    }
    float WaterDrag(V p){
        if(tryingGun)return 1;
        if(DistrictID==4&&!arena&&Abs(p.x)<184)return .60f;
        return power[4]?.88f:1;
    }
}
