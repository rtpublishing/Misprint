using UnityEngine;
using static UnityEngine.Mathf;
using System.IO;
using System.Collections;
using V=UnityEngine.Vector2;

public partial class Misprint {
    // Isolated campaign rooms, not the legacy city study. The same fresh kit,
    // approach, world seed and input noise are used on each side of an edit.
    // Experimental controller. Approximate a centred viewport, keep a target for
    // several observations and act on the PREVIOUS observation. This uses visible
    // game objects and motion vectors, not recorded inputs or pixel recognition.
    class Attention {
        public Foe target;
        public int hold,side=1,next,stuck;
        public V last;
    }
    Decision Observe(Decision previous,Attention view,System.Random noise,int tick){
        move=previous.move;aim=previous.aim;lift=previous.lift;printDown=previous.print;
        fire=previous.fire;rollPressed=previous.roll;
        view.next=tick+noise.Next(13,23);
        bool Visible(V point){
            V d=(point-hero)*zoom;
            return Abs(d.x)<609&&Abs(d.y*.645f)<322;
        }
        bool stalled=move.sqrMagnitude>.4f&&(hero-view.last).sqrMagnitude<64;
        view.last=hero;
        view.stuck=stalled?view.stuck+1:0;
        if(view.stuck==1||noise.NextDouble()<.044)view.side*=-1;
        Foe focus=null;
        float rank=9999;
        foreach(var enemy in foes){
            if(enemy.dead||!Visible(enemy.pos))continue;
            float cost=(enemy.pos-hero).magnitude;
            if(enemy==view.target&&tick<view.hold)cost*=.47f;
            if(cost<rank){focus=enemy;rank=cost;}
        }
        if(focus!=view.target){view.target=focus;view.hold=tick+noise.Next(48,107);}
        V to=focus!=null?focus.pos-hero:-hero;
        float distance=to.magnitude;
        V face=to.normalized,side=new V(-face.y,face.x);
        bool blocked=false;
        foreach(var prop in street.cover)if(prop.life>0&&prop.iron&&Visible(prop.pos)&&ToLine(prop.pos,hero,hero+to)<48)blocked=true;
        float wanted=arena?486:314;
        float approach=focus==null?1:Clamp((distance-wanted)/185,-1,1);
        V stride=face*approach+side*view.side*(blocked?1.9f:.72f);
        if(blocked)stride+=face*.42f;
        float soon=.41f;
        V avoid=V.zero;
        foreach(var shot in shots){
            V d=hero-shot.pos;
            if(!Visible(shot.pos)||d.sqrMagnitude>235*235)continue;
            float at=V.Dot(d,shot.vel)/Max(1,shot.vel.sqrMagnitude);
            if(at<0||at>soon||(d-shot.vel*at).magnitude>42)continue;
            soon=at;
            V dodge=new V(-shot.vel.y,shot.vel.x).normalized;
            avoid=V.Dot(stride,dodge)<0?-dodge:dodge;
        }
        if(avoid!=V.zero)stride=avoid+.35f*stride;
        if(view.stuck>2)stride=Dir((float)noise.NextDouble()*PI*2);
        // Look just far enough ahead to pick a neighbouring walkable direction.
        V walk=V.zero;
        for(int k=0;k<8;k++){
            V option=Dir(Round(Angle(stride)*4/PI)*PI/4+(k%2==0?-1:1)*((k+1)/2)*PI/4*view.side);
            if(Allowed(hero+ScreenStep(option)*48,19,false)){walk=option;break;}
        }
        bool danger=soon<.31f||focus!=null&&distance<focus.r+83;
        float error=((float)noise.NextDouble()-.5f)*.21f;
        bool wipeNow=charge>=1&&danger;
        return new Decision{move=walk,aim=Dir(Angle(face)+error),fire=focus!=null,
            roll=danger&&!wipeNow&&noise.NextDouble()<.77,lift=wipeNow||ink<5&&soon<.41f,
            print=wipeNow||ink>0&&focus!=null&&!previous.print&&noise.NextDouble()<.18};
    }
    IEnumerator AuditCampaign(string[] args){
        yield return null;
        int index=System.Array.IndexOf(args,"-seeds");
        int seeds=index>=0 && index+1<args.Length && int.TryParse(args[index+1],out var value)
            ?Mathf.Clamp(value,1,100):2;
        int count=0,errors=0;
        bool observe=System.Array.IndexOf(args,"-observer")>=0;
        NewRun();
        using(var file=new StreamWriter(Path.Combine(take,"Campaign audit.csv"),false)){
            file.WriteLine("seed,floor,room,entry,runner,lineup,input,result,ticks,hp_lost,first_hit_tick,peak_projectiles,kills,rolls,copies,ammo_left,blocked_ticks");
            for(int seed=0;seed<seeds;seed++)for(int level=0;level<book.floors.Length;level++){
                var leg=book.floors[level];
                foreach(int id in leg.nodes){
                    if(rooms[id].waves.Length==0)continue;
                    int entry=id==leg.first?(level==0?0:book.floors[level-1].boss):id>=38&&id<50?leg.first:rooms[id].doors[0].to;
                    foreach(var path in new[]{leg.west,leg.east}){
                        int indexOnRoute=System.Array.IndexOf(path,id);
                        if(indexOnRoute>0)entry=path[indexOnRoute-1];
                    }
                    for(int who=0;who<3;who++)for(int alt=0;alt<2;alt++)for(int lag=observe?2:0;lag<(observe?3:2);lag++){
                        runner=who;clockTime=0;tomorrow=null;
                        move=aim=V.zero;rollPressed=lift=printDown=interact=fire=swapPressed=false;
                        NewRun();
                        int rng=120007+seed*1009+id*19;
                        dice=new System.Random(rng);
                        var noise=new System.Random(rng+412);
                        floorNo=id==leg.first?0:level;opponents[level]=alt;
                        stage=level*4+(id==leg.first?0:id==leg.boss?3:id==leg.lockRoom?2:1);
                        Enter(id,entry);
                        if(state==State.Duel)Change(State.Game);
                        Decision pending=default;var view=new Attention();
                        int tick=0,first=-1,peak=0,rolls=0,copies=0,blocked=0;
                        while(!clear&&state==State.Game&&tick<10800){
                            if(observe?tick==view.next:tick%(lag==0?6:12)==0){
                                move=V.zero;fire=lift=printDown=rollPressed=false;
                                if(observe)pending=Observe(pending,view,noise,tick);
                                else if(lag==0)Pilot();else pending=DelayedPilot(pending,noise);
                                if(rollPressed)QueueDodge();
                            }
                            bool started=roll<0,empty=loaded==null;
                            V initial=hero;
                            clockTime+=dt;Step();tick++;
                            if(started&&roll>=0)rolls++;
                            if(empty&&loaded!=null)copies++;
                            if(move.sqrMagnitude>.5f&&(hero-initial).sqrMagnitude<.01f)blocked++;
                            if(hp<6&&first<0)first=tick;
                            peak=Mathf.Max(peak,shots.Count);
                        }
                        string result=state==State.Lost?"lost":clear||state==State.Collapse||state==State.Won?"clear":"timeout";
                        if(result=="timeout")foreach(var target in foes)if(!target.dead)
                            Debug.Log($"Audit timeout seed {seed} room {id} runner {who} lineup {alt} lag {lag} hero {hero} target {target.kind} at {target.pos} ammo {pack[slot].ammo}");
                        if(result=="timeout"||floorNo!=level||float.IsNaN(hero.x+hero.y)||hp>6||ink<0||ink>6)errors++;
                        file.WriteLine(string.Join(",",seed,level+1,id,entry,who,alt,observe?"observer":lag==0?"reactive":"delayed",result,tick,6-hp,first,peak,kills,rolls,copies,pack[slot].ammo,blocked));
                        count++;
                    }
                    file.Flush();yield return null;
                }
                Debug.Log("Campaign audit seed "+seed+" floor "+(level+1)+" rooms played "+count);
            }
        }
        Debug.Log("AUDIT COMPLETE "+count+" fights "+errors+" errors");
        Application.Quit(errors==0?0:1);
    }
}
