using UnityEngine;
using V=UnityEngine.Vector2;
using System.IO;
using System.Collections;
using System.Collections.Generic;
using static UnityEngine.Mathf;

public partial class Misprint {
    void PilotTravel(bool right,bool preview=false){
        interact=rollPressed=fire=printDown=lift=swapPressed=false;move=V.zero;
        if(!clear){Pilot();return;}
        if(t>=nextFlow)Flow();
        if(Treasure&&!claimed[floorNo]){
            bool open=opened[floorNo];V pos=open?Plinth(right?1:0):vaultCenter;
            if(preview&&open&&t-chestTime<1.15f)return;
            if((hero-pos).magnitude>89)move=Navigate(pos);
            else interact=!preview||(open?t-chestTime>2.17f:t>1.37f);
            aim=(pos-hero).normalized;return;
        }
        if(preview&&Treasure&&t-grabTime<.88f)return;
        int next=RouteHint();
        if(room==LegNow.first&&right&&LegNow.right!=0)next=LegNow.right;
        foreach(var d in street.doors)if(d.to==next){
            if(Locked(d))return;
            move=Navigate(d.pos);aim=d.dir;
            if(V.Distance(hero,d.pos)<119){move=(d.pos-hero).normalized;interact=V.Distance(hero,d.pos)<80;}
            return;
        }
    }
    void JourneyFilm(){
        rollPressed=pressed=fire=lift=printDown=back=accept=interact=swapPressed=mapTap=false;
        move=V.zero;
        if(frame==0){runner=0;NewRun();opponents[0]=0;hero=Y*301;}
        if(frame==156){Enter(1,0);}
        if(frame==485){Enter(2,1);}
        if(frame==710){won[1]=won[2]=true;Enter(16,2);}
        if(frame==1009){Change(State.Map);}
        if(frame==1118){Change(State.Game);Enter(7,16);}
        if(frame==1588){floorNo=2;opponents[2]=1;Enter(25,24);Change(State.Game);giant.hp=giant.max*.59f;}
        if(frame==2344){floorNo=0;Enter(0,1);hero=Y*335;cam=hero*.55f;}
        if(frame==1900){floorNo=5;opponents[5]=0;Enter(9,18);Change(State.Game);giant.hp=giant.max*.26f;}
        if(state==State.Duel&&sceneTime>1.8f)accept=true;
        if(state!=State.Game)return;
        if(filmRoom!=room){
            filmRoom=room;editList.Add(frame+" "+street.name+" health "+hp+" guns "+pack.Count);
        }
        if(frame>=2344)return;
        if(frame<156){move=frame<55?-X:frame<141?-Y:V.zero;aim=-Y;}
        else if(Treasure&&!claimed[floorNo])PilotTravel(false,true);
        else if(!clear){Pilot();if(foes.Count==0&&t<.45f)move=aim;}
        if(frame==264){rollPressed=true;move=X;}
        pointer=P(hero+aim*322)-Y*29*zoom;
    }
    IEnumerator CampaignTest(string[] args){
        yield return null;
        var log=new List<string>();int errors=0;
        void Test(bool ok,string label){log.Add((ok?"PASS ":"FAIL ")+label);if(!ok)errors++;}
        runner=0;NewRun();
        Enter(1,0);Spawn();hero=V.zero;aim=move=X;
        FireFan(X*90,PI,260,3,.24f,false);
        QueueDodge();
        for(int j=0;j<25;j++)Step();
        Test(loaded?.lines.Count==3&&hp==6,"Roll prints a fan");
        move=V.zero;
        for(int j=0;j<40;j++)Step();
        fire=true;Step();fire=false;
        Test(loaded==null&&darts.Count==3,"One trigger releases all three lanes");
        NewRun();Enter(7,16);Change(State.Game);order='s';scars=0;giant.angle=0;
        Release(giant);
        Test(shots.Count==45&&shots[0].volley.lines.Count==45,"Delayed boss spiral is one attack");
        hp=1;hurt=0;guard=false;shots[0].pos=hero;HostileTick();
        Test(state==State.Lost&&tomorrow?.lines.Count==45,"Fatal round saves spiral");
        Test(tomorrow!=null&&GoodPlate(JsonUtility.FromJson<Plate>(JsonUtility.ToJson(tomorrow))),"Morning pattern survives serialization");
        NewRun();FireCopy(0);Test(loaded?.lines.Count==45&&darts.Count==0,"Firing in Dispatch preserves the spiral");
        Enter(1,0);Spawn();FireCopy(0);
        Test(darts.Count==45&&tomorrow==null&&loaded==null&&darts[44].wait>.5f,"Morning copy fires once in combat");
        for(int id=0;id<Book.Length;id++){
            NewRun();Enter(1,0);Loadout(id);aim=X;hero=-X*279;
            var dummy=new Foe{kind='c',hp=3000,max=3000,pos=X*194,r=29};
            foes.Add(dummy);
            FireFan(hero+X*130,PI,255,3,.24f,false);
            loaded=CutPlate(shots[0].volley);shots.Clear();
            int left=pack[0].ammo;
            TickFire(true,0);
            var route=DeliveryFor(id);
            Test(loaded==null&&left==pack[0].ammo+1,"One trigger "+id);
            if(CarriesPrint(route)){
                Test(darts.Count==0&&System.Array.FindAll(rounds,s=>s.on&&s.print!=null).Length==1,"Single carrier "+id);
                if(id==12){
                    for(int tick=0;tick<84;tick++)TickFire(false,0);
                    Test(darts.Count==0,"Mine waits");
                    dummy.pos=-X*19;
                }
                for(int tick=0;tick<240&&darts.Count==0;tick++)TickFire(false,0);
            }
            Test(darts.Count==3,"Three reprinted lanes "+id);
            if(darts.Count==3){
                if(route==DeliveryMode.Stream)Test(darts[2].wait>darts[1].wait&&darts[1].wait>0,"Stagger "+id);
                if(route==DeliveryMode.Wide)Test(darts[2].angle>.38f&&darts[2].lifetime<1,"Scatter "+id);
                if(CarriesPrint(route))Test(darts[0].pos.x>hero.x+89,"Remote burst "+id);
            }
            for(int tick=0;tick<80;tick++)TickFire(false,0);
            Test(darts.Count==3,"No child prints "+id);
        }
        NewRun();Enter(1,0);Loadout(4);aim=X;hero=new V(-216,147);aim=-Y;
        foes.Add(new Foe{kind='c',pos=X*492,r=29,hp=300,max=300});
        FireFan(hero+X*130,PI,255,3,.24f,false);loaded=CutPlate(shots[0].volley);shots.Clear();
        TickFire(true,0);for(int n=0;n<65&&darts.Count==0;n++)TickFire(false,0);
        Test(darts.Count==3&&Sin(darts[1].angle)>.8f,"Bank shot fires on reflection");
        bool saveMotion=reduced;reduced=true;ResetExposure();Strike(hero,cyan,4,7,.04f,X);
        Test(hitStop==0&&LensOffset()==V.zero&&Framing==1,"Reduced motion has no shake, zoom or freeze");
        reduced=false;Strike(hero,cyan,4,7,.04f,X);float firstHold=hitStop;
        Strike(hero,cyan,1,1,.01f,-X);
        Test(firstHold>0&&firstHold==hitStop&&Framing>1,"Multi-hit pause keeps highest priority");
        reduced=saveMotion;
        tomorrow=null;NewRun();
        power[0]=power[2]=power[3]=delivered[6]=true;
        bool distinct=true;
        for(int i=0;i<64;i++){
            int a=SelectToken(-1),b=SelectToken(a);
            distinct&=a!=b;
            foreach(int k in new[]{a,b})distinct&=k!=35&&k!=29&&k!=28&&k!=27;
        }
        Test(distinct,"Passives avoid effects already granted by services");
        NewRun();Enter(12,1);
        V walk=new V(164,281);
        for(int i=0;i<77;i++)MoveBody(ref walk,-Y,19);
        Test(walk.y<210,"Long Wharf pavement meets at the turn");
        floorNo=1;Enter(LegNow.east[3],LegNow.east[2]);
        walk=new V(-281,-287);
        for(int i=0;i<80;i++)MoveBody(ref walk,-X,19);
        Test(walk.x< -350,"Cold Frame loop is open");
        NewRun();Enter(2,1);charge=.1f;ClearRoom();
        Test(Abs(charge-.6f)<.001f,"West route charges the wipe");
        int beforeSun=coins;Enter(12,1);ClearRoom();
        Test(coins==beforeSun+1,"Untouched east route awards a sun");
        NewRun();Enter(12,1);hurt=0;guard=true;Hurt(hero+X);
        int touched=coins;ClearRoom();Test(coins==touched&&!cleanStreet,"Shield hit breaks clean street bonus");
        NewRun();coins=24;interact=true;
        for(int k=0;k<4;k++){
            hero=stalls[k];
            for(int i=0;i<3;i++)JourneyAction();
            Test(station[k]==3,"Workshop "+k);
        }
        Test(coins==0,"Workshop prices");
        NewRun();Test(guard&&charge==1&&ink==6,"Station persists across runs");
        station=new int[4];NewRun();
        for(int k=0;k<6;k++){
            floorNo=k;Leg leg=LegNow;
            Test(leg.nodes.Length>=18&&leg.nodes.Length<=22,"District size "+k);
            foreach(int j in leg.nodes){
                if(j>=38&&j<50)continue;
                if(j==0)continue;
                int from=rooms[j].doors.Length>0?rooms[j].doors[0].to:-1;
                Enter(j,from);Flow();
                foreach(var d in street.doors){
                    bool path=false;
                    for(int i=1;i<paths.Length;i++)if(paths[i]>0&&(At(i)-d.pos).sqrMagnitude<140*140){path=true;break;}
                    Test(path,"Street "+j+" to "+d.to);
                }
                Test(Allowed(hero,18,false),"Spawn "+j);
            }
            foreach(var path in new[]{leg.west,leg.east})for(int m=1;m<path.Length;m++)
                Test(System.Array.Exists(rooms[path[m-1]].doors,d=>d.to==path[m]),"Route link "+path[m-1]+" to "+path[m]);
            Enter(leg.vault,leg.west[3]);interact=true;
            Gate next=System.Array.Find(street.doors,d=>d.dir.y<0);
            Test(Locked(next),"Sealed vault "+k);
            hero=vaultCenter;Actions();t+=.5f;
            Test(opened[k]&&picks[2*k]!=picks[2*k+1]&&(k!=0||picks[0]<24&&picks[1]<24),"Distinct choices "+k);
            hero=Plinth(0);Actions();interact=false;
            Test(claimed[k]&&!Locked(next),"Lift opens "+k);
        }
        Test(pack.Count==3,"Two new weapons at most");
        NewRun();GiveGun(3);GiveGun(9);Enter(16,2);hero=vaultCenter;interact=true;Actions();t+=.55f;
        Test(picks[0]>=24&&picks[1]>=24,"Full bag offers two passives");
        hero=Plinth(1);Actions();Test(claimed[0]&&Has(picks[1]-24),"Full bag can still leave");
        int oldCoins=coins;won[2]=won[12]=true;Enter(16,12);Enter(16,2);
        Test(coins==oldCoins+1&&guard,"Pay both sides just once");
        for(int k=0;k<6;k++){
            NewRun();floorNo=k;int i=DistrictID;
            Enter(LegNow.first,-1);i=DistrictID;ClearRoom();hero=sideStairs[i];arrival=0;interact=true;Actions();
            Test(room==38+i*2,"Open side street "+i);
            ClearRoom();arrival=0;hero=EastExit;Actions();Test(room==39+i*2,"Workshop "+i);
            if(room==39+i*2){
                StartMachine(0);StartMachine(1);hero=EastExit;arrival=0;Actions();
                Test(room==junction[i]&&floorNo==k&&power[i],"Repair and rejoin "+i);
            }
            interact=false;
        }
        for(int k=0;k<12;k++){NewRun();Wear(k);Test(Has(k),"Equip item "+k);}
        
        for(int k=0;k<12;k++){
            Test(stamps.ContainsKey("keepsake"+k)&&stamps.ContainsKey("bastion"+k)&&stamps.ContainsKey("desk"+k),"Complete item set "+k);
            for(int cel=0;cel<4;cel++)Test(stamps.ContainsKey(judges[k]+cel),"Portrait "+k+"/"+cel);
            for(int mode=0;mode<2;mode++){
                NewRun();floorNo=k/2;opponents[floorNo]=k%2;Enter(LegNow.boss,-1);Change(State.Game);
                int hits=0;int elapsed=0;int peak=0;
                for(int j=0;j<dtLimit&&state==State.Game;j++){
                    if(j%6==0){
                        fire=printDown=lift=rollPressed=false;move=V.zero;
                        if(mode==1)Pilot();
                        else{
                            V v=giant.pos-hero;aim=v.normalized;fire=true;
                            move=(new V(-aim.y,aim.x)+aim*Clamp((v.magnitude-522)/150,-1,1)).normalized;
                        }
                        if(rollPressed)QueueDodge();
                    }
                    int hp0=hp;clockTime+=dt;Step();if(hp<hp0){hits++;hp=6;}
                    peak=Max(peak,shots.Count);elapsed=j;
                }
                log.Add("Duel "+Judge+" "+(mode==0?"orbit":"react")+" hits "+hits+" peak "+peak+" seconds "+(elapsed*dt).ToString("F1")+" moves "+sequence+" phase "+scars+" hp "+giant.hp.ToString("F0"));
                Test(sequence>2&&peak>0&&scars>=1,"Attacks "+k+"/"+mode);
                yield return null;
            }
        }
        bool longer=System.Array.IndexOf(args,"-samples")>=0;
        for(int test=0;test<(longer?14:4);test++){
            bool probe=test<2,right=test%2!=0;
            move=aim=V.zero;rollPressed=fire=lift=printDown=interact=swapPressed=false;
            clockTime=0;tomorrow=null;
            runner=probe?0:(test-2)%3;NewRun();dice=new System.Random(443+test);
            for(int k=0;k<6;k++)opponents[k]=test%2;
            int last=-1,steps=0,received=0;
            while(steps++<99000){
                if(state==State.Duel)Change(State.Game);
                if(state==State.Collapse){foes.Clear();Change(State.Game);ClearRoom();}
                if(state==State.Lost||state==State.Won)break;
                if(room!=last){
                    log.Add("Enter "+room+" hp "+hp+" hits "+received+" gun "+pack[slot].id+" ammo "+pack[slot].ammo+" time "+runTime.ToString("F1"));
                    last=room;
                }
                if(t>94){log.Add("Stalled "+room+" "+hero+" move "+move+" clear "+clear+" near "+(foes.Count>0?foes[0].pos:V.zero));break;}
                if(steps%6==1){
                    PilotTravel(right);
                    if(rollPressed)QueueDodge();
                    int from=room;Actions();if(from!=room)continue;
                }
                int old=hp;clockTime+=dt;Step();if(hp<old){received++;if(probe)hp=6;}
                if(steps%1800==0)yield return null;
            }
            Test(state==State.Won||state==State.Lost,"Route reached an ending "+test);
            if(probe)Test(state==State.Won&&System.Array.TrueForAll(claimed,x=>x),"Through all six vaults and bosses, right="+right);
            string msg="Route "+test+(probe?" replenished":" normal")+" crew "+runner+" "+state+" hits "+received+" room "+room+" kills "+kills+" guns "+pack.Count+" seconds "+runTime.ToString("F1");
            log.Add(msg);Debug.Log(msg);
            File.WriteAllLines(Path.Combine(take,"Campaign.txt"),log);
            yield return null;
        }
        Debug.Log("CAMPAIGN COMPLETE "+errors+" failures");Application.Quit(errors==0?0:1);
    }
    const int dtLimit=9300;
}
