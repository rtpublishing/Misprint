using UnityEngine;
using V=UnityEngine.Vector2;

public partial class Misprint {
    bool worldFilm;
    static readonly int[] streetGuns={2,10,6,7,13,23};
    void WorldFilm(){
        int k=frame/396,u=frame%396;
        rollPressed=pressed=fire=lift=printDown=back=accept=interact=swapPressed=mapTap=false;
        move=V.zero;
        if(k==6){
            if(u==0){Debug.Log("Returning neighbours "+neighbours);runner=0;NewRun();hero=Y*387;}
            aim=-Y;move=u<46?-Y:V.zero;pointer=P(-Y*17);return;
        }
        if(u==0){
            runner=(k+2)%3;NewRun();Loadout(streetGuns[k]);
            Enter(junction[k],-1);ClearRoom();postTime=0;
            hero=sideStairs[k]-X*127;SnapFloor(ref hero,21);
            cam=hero*.76f;
        }
        if(u<61){
            V dir=sideStairs[k]-hero;aim=dir.normalized;
            if(dir.magnitude>73)move=aim;
        }else if(u==61){Enter(38+2*k,junction[k]);}
        else if(u<277){
            aim=X;
            if(foes.Count==0)move=X;
            else Pilot();
        }else{
            if(u==277){
                Enter(39+k*2,38+k*2);
                StartMachine(0);hero=Machine(1)-Y*188;cam=Machine(1)-Y*166;aim=Y;
            }
            if(V.Distance(hero,Machine(1))>109)move=Y;
            aim=Y;
            if(k==1&&u==286)rollPressed=true;
            if(k==2&&u>=285&&!power[k])fire=true;
            lift=k==3;
            interact=u>=299&&!power[k];
            if(power[k]){move=hero.x>-286?-X:V.zero;aim=hero.x< -252?X:-X;}
        }
        pointer=P(hero+aim*312);
    }
    // No damage protection, warping during a fight or free gear. Spawn at
    // the threshold, use the ordinary pilot and walk out under normal rules.
    void DistrictTrials(System.Action<bool,string> check){
        for(int k=0;k<6;k++){
            int finishes=0;
            for(int trial=0;trial<6;trial++){
                runner=trial%3;NewRun();dice=new System.Random(833+trial);
                Enter(38+k*2,junction[k]);
                for(int i=0;i<12000&&state==State.Game&&!WorkshopRoom;i++){
                    if(i%6==0){
                        fire=lift=printDown=interact=rollPressed=false;move=V.zero;
                        if(!clear)Pilot();
                        else{
                            Flow();move=Navigate(EastExit);aim=move;
                            interact=CloseTo(EastExit);
                            if(interact){Actions();break;}
                        }
                        if(rollPressed)buffer=.105f;
                    }
                    clockTime+=dt;Step();
                }
                if(WorkshopRoom&&hp>0&&kills>=6)finishes++;
            }
            check(finishes>0,quarters[k]+" normal damage, issue gun and walk to workshop "+finishes+"/6");
        }
        move=V.zero;fire=lift=printDown=interact=rollPressed=false;runner=0;
    }
    void WorldChecks(System.Action<bool,string> check){
        DistrictTrials(check);
        for(int k=0;k<6;k++){
            string name=quarters[k]+" / ";
            runner=0;NewRun();Enter(junction[k],-1);ClearRoom();
            Flow();
            check(paths[Cell(sideStairs[k])]>0&&Allowed(sideStairs[k],18,false),name+"entrance on connected floor");
            hero=sideStairs[k];arrival=0;interact=true;Actions();interact=false;
            check(room==38+k*2&&!clear&&Allowed(hero,18,false),name+"street entrance");
            if(room!=38+k*2)continue;
            int old=pack.Count;
            Loadout(0);
            for(int i=0;i<9600&&!clear&&state==State.Game;i++){
                if(i%6==0){
                    move=V.zero;fire=lift=rollPressed=printDown=false;Pilot();
                    if(rollPressed)buffer=.115f;
                }
                hurt=1;Step();
            }
            check(clear&&kills>=6&&pack.Count==old,name+"both waves, no gun drop, kills "+kills);
            if(!clear)continue;
            move=V.zero;fire=lift=rollPressed=printDown=false;
            Flow();check(paths[Cell(EastExit)]>0&&paths[Cell(WestExit)]>0,name+"walkable exits");
            void Use(V at){hero=at;arrival=0;interact=true;Actions();interact=false;}
            Use(WestExit);
            check(room==junction[k]&&Allowed(hero,18,false),name+"return to street");
            Use(sideStairs[k]);Use(EastExit);
            check(room==39+2*k&&Allowed(hero,18,false),name+"machine room");
            if(room!=39+2*k)continue;
            Flow();check(paths[Cell(Machine(0))]>0&&paths[Cell(Machine(1))]>0&&paths[Cell(EastExit)]>0,name+"both machines connected");
            Use(EastExit);check(room==39+2*k,name+"no early shortcut");
            for(int i=0;i<2;i++){
                V p=Machine(i);
                aim=i==0?-Y:Y;move=V.zero;hero=p-aim*154;
                if(k==1){rollCool=0;buffer=.1f;}
                else if(k==2)fire=true;
                else if(k==3){hero=p;lift=true;}
                else {if(k==5)while(!Beat)Step();Use(p);}
                for(int j=0;j<90;j++)Step();
                lift=fire=false;
            }
            check(power[k],name+"machine restored");
            Use(EastExit);
            check(room==outlet[k]&&Allowed(hero,18,false)&&power[k],name+"permanent shortcut this run");
        }
        // Isolate each earned ability in a quiet street with a fresh magazine.
        NewRun();Enter(1,0);hero=V.zero;clear=true;aim=X;
        power[0]=true;power[1]=true;power[2]=true;
        shots.Add(new Slug{pos=hero+X*72,life=3,r=7});
        buffer=.1f;Step();
        check(shots.Count==0&&roll>=0,"Pump clears a live round on roll");
        check(Mathf.Abs(rollCool-RollTime)<.001f,"Bloom recovery timing");
        for(int i=0;i<90;i++)Step();
        fire=true;Step();fire=false;
        check(!hotChamber&&lastElement==1,"Kiln charges only the first shot on landing");
        ClearFire();power[3]=true;ink=2;lift=true;
        shots.Add(new Slug{pos=hero+aim*98,life=3,r=7});
        HostileTick();lift=false;
        check(shots.Count==0&&System.Array.Exists(rounds,b=>b.on&&b.element<0),"Aerial sends a frost bolt back");
        power[4]=true;check(WaterDrag(X*300)<1,"Diner slows bullets away from the water");
        power[5]=true;Loadout(0);ClearFire();octave=0;
        for(int i=0;i<7;i++)Shoot(pack[0],0);
        check(System.Array.FindAll(rounds,b=>b.on).Length==8&&pack[0].ammo==303,"Radio echoes shot seven without spending an eighth round");
        NewRun();
        check(neighbours==63,"All six neighbours appear next morning");
        check(System.Array.TrueForAll(power,p=>!p),"New morning resets services");
    }
}
