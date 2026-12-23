// Rehearse an authored room with common random numbers. Only active under -study.
using System.Collections;
using System.IO;
using UnityEngine;
using V=UnityEngine.Vector2;
using static UnityEngine.Mathf;
public partial class Misprint{
    bool study;
    // A stress test. Retain the pilot's steering, but delay every input by one
    // decision and introduce small aim errors and missed rolls on a separate RNG.
    struct Decision {
        public V move,aim;
        public bool lift,print,roll,fire;
    }
    Decision DelayedPilot(Decision previous,System.Random noise){
        Pilot();
        float theta=((float)noise.NextDouble()-.5f)*.22f;
        Decision next=new Decision{
            aim=new V(aim.x*Cos(theta)-aim.y*Sin(theta),aim.x*Sin(theta)+aim.y*Cos(theta)),
            move=move,lift=lift,print=printDown,roll=noise.NextDouble()>.28&&rollPressed,fire=fire
        };
        aim=previous.aim;move=previous.move;lift=previous.lift;printDown=previous.print;
        fire=previous.fire;rollPressed=previous.roll;
        return next;
    }
    IEnumerator Study(string[] args){
        int Read(string key,int fallback){
            int i=System.Array.IndexOf(args,key);
            return i>=0&&i+1<args.Length&&int.TryParse(args[i+1],out int v)?v:fallback;
        }
        bool lagged=System.Array.IndexOf(args,"-latency")>=0;
        int cap=Clamp(Read("-seeds",4),1,4096),budget=Clamp(Read("-minutes",10),1,180);
        int firstSeed=Clamp(Read("-firstSeed",0),0,1000000);
        string[] patterns={"authored","reverse","fan","twoPlates"};
        var wall=System.Diagnostics.Stopwatch.StartNew();
        string path=Path.Combine(take,lagged?"Delayed.csv":"Encounters.csv");
        int count=0;
        using(var log=new StreamWriter(path,false)){
            log.WriteLine("seed,room,entry,runner,interval_ticks,formation,result,ticks,hp_lost,first_hit_tick,kills,peak_projectiles,catches,ammo_left,spawns_shifted");
            for(int seed=firstSeed;seed<firstSeed+cap;seed++){
                for(int id=1;id<rooms.Length;id++){
                    var r=rooms[id];if(r.waves.Length==0)continue;
                    bool titan=id==7||id==9||id==25||id==31||id==37;
                    int entry=titan?(id==7?4:id==9?8:id-3):r.doors[seed%r.doors.Length].to;
                    if(entry>=16&&entry<=18)entry=r.doors[0].to;
                    var authored=r.waves;
                    for(int who=0;who<3;who++)foreach(int interval in new int[]{6,18}){
                        for(int pass=0;pass<(titan?2:3);pass++){
                            int variant=titan&&pass==1?3:pass;
                            runner=who;
                            clockTime=0;move=aim=V.zero;rollPressed=lift=printDown=interact=fire=false;
                            NewRun(true);stage=id==1?0:4;
                            plates=variant==3?3:1;
                            dice=new System.Random(10000+seed*41+id);
                            int shifted=0;
                            if(!titan){
                                r.waves=new Wave[authored.Length];
                                for(int j=0;j<authored.Length;j++){
                                    var w=authored[j];V[] points=(V[])w.sites.Clone();
                                    if(variant==1)System.Array.Reverse(points,0,w.chars.Length);
                                    if(variant==2){
                                        for(int k=0;k<w.chars.Length;k++){
                                            float angle=(k+.5f)*2*PI/w.chars.Length+j*1.38f+(seed%7)*.44f;
                                            points[k]=new V(Cos(angle)*r.w*.65f,Sin(angle)*r.h*.65f);
                                        }
                                    }
                                    for(int k=0;k<w.chars.Length;k++)if(V.Distance(points[k],w.sites[k])>1)shifted++;
                                    r.waves[j]=new Wave{sites=points,chars=w.chars};
                                }
                            }
                            Enter(id,entry);if(state==State.Duel)Change(State.Game);
                            var noise=new System.Random(70000+seed*41+id);
                            Decision pending=default;
                            int steps=0,peak=0,lost=0,first=-1;
                            while(!clear&&state==State.Game&&steps<(titan?18000:9000)){
                                if(steps%interval==0){
                                    rollPressed=lift=printDown=interact=fire=false;move=V.zero;
                                    if(lagged)pending=DelayedPilot(pending,noise);else Pilot();
                                    if(rollPressed)buffer=.1f;
                                }
                                int prev=hp;clockTime+=dt;Step();steps++;
                                if(hp<prev){lost+=prev-hp;if(first<0)first=steps;}
                                peak=Max(peak,shots.Count);
                                if(float.IsNaN(hero.x)||float.IsNaN(hero.y)||hp>6||ink<0||ink>6)throw new System.Exception("Study invariant");
                            }
                            string outcome=state==State.Lost?"lost":clear||state==State.Collapse||state==State.Won?"clear":"timeout";
                            log.WriteLine(string.Join(",",seed,id,entry,runner,interval,patterns[variant],outcome,steps,lost,first,kills,peak,catchCount,pack[slot].ammo,shifted));
                            r.waves=authored;count++;
                        }
                        if(count%18==0){log.Flush();yield return null;}
                    }
                }
                log.Flush();
                Debug.Log("Study round "+(seed+1)+" fights "+count+" seconds "+wall.Elapsed.TotalSeconds.ToString("F2"));
                if(wall.Elapsed.TotalMinutes>=budget||File.Exists(Path.Combine(take,"Stop study.txt")))break;
            }
        }
        Debug.Log("STUDY COMPLETE "+count);Application.Quit();
    }
}

