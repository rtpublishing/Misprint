// Optional deterministic controller for build checks and gameplay capture.
// Enabled only by -controls, -proof, -range, -tour, or -reel. Writes to a dedicated local QA folder.
using UnityEngine;
using V=UnityEngine.Vector2;
using System.IO;
using System.Collections;
using System.Collections.Generic;
using static UnityEngine.Mathf;

public partial class Misprint {
    bool proof,reel,touring,ends,showcase,gunFilm,handlingFilm;
    bool EndShot=>state==State.Title||state==State.Story||state==State.Lost||state==State.Won;
    string take;
    RenderTexture plate;
    Texture2D proofPage;
    int frame,filmRoom=-1,filmStep,filmStopped,filmIdle;
    bool filmMap;
    int segment,offerFrame;
    readonly int[] filmRoute={0,19,20,23,24,25,19,26,27,28,31,19,32,33,34,37,19,0,1,4,7,8,9};
    V filmLast;
    List<string> editList=new List<string>();
    void Film(){
        // A straight playthrough. Only use actions available to the player.
        rollPressed=pressed=back=accept=interact=mapTap=swapPressed=false;
        if(state!=State.Game){
            fire=lift=printDown=false;move=V.zero;
            if(state==State.Title&&sceneTime>1.6f||state==State.Story&&sceneTime>2.2f)accept=true;
            if(state==State.Map&&sceneTime>1.87f)mapTap=true;
            if((state==State.Won||state==State.Lost)&&sceneTime>3.6f)filmStopped=1;
            return;
        }
        if(filmRoom!=room){
            if(segment<filmRoute.Length-1&&filmRoute[segment+1]==room)segment++;
            filmRoom=room;filmStep=filmIdle=offerFrame=0;
            editList.Add(frame+" "+street.name+" health "+hp+" guns "+pack.Count);
        }
        if(filmStep++%3!=0){pointer=P(hero+aim*300)-Y*24;return;}
        if((hero-filmLast).magnitude<1)filmIdle++;else filmIdle=0;
        filmLast=hero;fire=lift=printDown=false;move=V.zero;
        if(clear){
            if(t>=nextFlow)Flow();
            if(room==19&&!filmMap){
                filmMap=mapTap=true;return;
            }
            if((room==20||hp<=4&&room>=20)&&offer){
                if(!NearTV)move=Navigate(TV);else if(offerFrame++>=19)interact=true;
            }else if(channelBoss){
                if(offerFrame++>=18)interact=true;
            }else if(room==1&&!delivered[room]&&ink>=2&&filmIdle<35){
                move=Navigate(address);interact=(hero-address).magnitude<140;
            }else if(mail[room]!=null){
                V q=mail[room].Spot(0);move=Navigate(q);interact=(q-hero).magnitude<147;
            }else{
                int i=segment;
                if(i>=0&&i<filmRoute.Length-1)foreach(var d in street.doors)if(d.to==filmRoute[i+1]){
                    move=Navigate(d.pos);aim=d.dir;
                    if((d.pos-hero).magnitude<100)move=(d.pos-hero).normalized;
                }
            }
            if(filmIdle>14){fire=true;aim=move;}
        }else Pilot();
        pointer=P(hero+aim*300)-Y*24;
    }
    List<string> cues=new List<string>();
    int[][] tours={new int[]{0,1,2,5,4,7,8,9},new int[]{0,1,3,6,4,7,8,9},new int[]{0,1,2,5,4,6,4,7,8,9},new int[]{0,11,0,10,0,1,2,12,16,12,13,5,4,6,15,6,3,14,17,14,3,6,4,7,8,18,8,9},
        new int[]{19,20,21,22,25,19,26,27,28,31,19,32,33,34,37,19,0,1,4,7,8,9},
        new int[]{19,32,35,36,37,19,26,29,30,31,19,20,23,24,25,19,0,1,4,7,8,9},
        new int[]{19,26,27,28,31,19,20,23,24,25,19,32,33,34,37,19,0,1,4,7,8,9}};
    void InitProof(){
        var args=System.Environment.GetCommandLineArgs();
        bool range=System.Array.IndexOf(args,"-range")>=0;
        study=System.Array.IndexOf(args,"-study")>=0;
        bool audit=System.Array.IndexOf(args,"-audit")>=0;
        trialRun=audit||System.Array.IndexOf(args,"-campaign")>=0;
        touring=trialRun||study||range||System.Array.IndexOf(args,"-tour")>=0;
        ends=System.Array.IndexOf(args,"-bookends")>=0;
        showcase=System.Array.IndexOf(args,"-showcase")>=0;
        gunFilm=System.Array.IndexOf(args,"-arsenal")>=0;
        worldFilm=System.Array.IndexOf(args,"-worlds")>=0;
        travelFilm=System.Array.IndexOf(args,"-journey")>=0;
        handlingFilm=travelFilm||System.Array.IndexOf(args,"-handling")>=0;
        reel=handlingFilm||worldFilm||gunFilm||showcase||ends||System.Array.IndexOf(args,"-reel")>=0;
        testInput=System.Array.IndexOf(args,"-controls")>=0;
        proof=testInput||touring||reel||System.Array.IndexOf(args,"-proof")>=0;
        if(!proof)return;
        take=Path.GetFullPath(Path.Combine(Application.dataPath,"../../Workshop",handlingFilm?"Handling Reel":worldFilm?"World Reel":gunFilm?"Gun Reel":showcase?"Counter Reel":ends?"Bookends":reel?"Studio Reel":"Proof"));
        Directory.CreateDirectory(take);
        Application.targetFrameRate=-1;QualitySettings.vSyncCount=0;
        if(audit){StartCoroutine(AuditCampaign(args));return;}
        if(trialRun){StartCoroutine(CampaignTest(args));return;}
        if(study){StartCoroutine(Study(args));return;}
        if(testInput){StartCoroutine(ControlCheck());return;}
        if(!touring){
            int width=reel?1600:1280;
            proofPage=new Texture2D(width,width*9/16,TextureFormat.RGB24,false);
            StartCoroutine(Capture());
        }
        else StartCoroutine(range?Practice():Tour());
    }
    void RecordCue(string name){if(reel&&proof)cues.Add(frame+" "+name);}
    void ProofInput(){
        if(touring)return;
        if(travelFilm){JourneyFilm();return;}
        if(handlingFilm){HandlingFilm();return;}
        if(worldFilm){WorldFilm();return;}
        if(gunFilm){GunFilm();return;}
        if(showcase){CounterFilm();return;}
        if(reel){Film();return;}
        rollPressed=pressed=fire=lift=printDown=back=accept=interact=swapPressed=mapTap=false;
        pointer=new V(900,340);move=V.zero;
        {
            switch(frame){
                case 2260:runner=0;NewRun();Enter(10,0);ink=6;hp=5;OpenShop();break;
                case 2286:shCur=2;break;
                case 2311:shCur=0;ShAct(0);break;
                case 2336:ShClose();Enter(13,5);OpenShop();break;
                case 2361:ShClose();runner=2;Loadout(2);OpenShop();break;
                case 2386:ShClose();runner=0;NewRun();Enter(11,0);OpenShop();break;
                case 2411:ShStartBooth();break;
                case 2436:ShClose();Enter(15,6);OpenShop();break;
                case 2461:ShStartBooth();break;
                case 2486:ShClose();NewRun();OpenShop();crewPip=false;shCur=1;break;
                case 2511:ShClose();Change(State.Help);lesson=2;break;
                case 2536:lesson=5;demoStart=clockTime;break;
                case 2561:lesson=6;demoStart=clockTime;break;
                case 2586:Change(State.Rack);rackPick=2;break;
                case 2611:Change(State.Map);pointed=15;break;
                case 2636:plates=3;pointed=-1;break;
                case 2661:Enter(19,0);Change(State.Map);break;
                case 1144:NewRun(false);break;
                case 1751:NewRun();Enter(1,0);hero=cam=V.zero;ClearRoom();hp=4;break;
                case 1755:interact=true;break;
                case 1789:Enter(2,1);hero=cam=new V(14,341);break;
                case 1859:Change(State.Story);break;
                case 1863:Enter(24,23);hero=cam=new V(-107,-102);wave=1;break;
                case 1995:Enter(30,29);hero=cam=new V(-90,204);wave=1;break;
                case 2127:Enter(36,35);hero=cam=new V(109,-77);wave=1;break;
                case 1155:Change(State.Map);break;
                case 1160:Enter(20,19);hero=new V(217,0);cam=V.zero;break;
                case 1240:Enter(26,19);hero=new V(-138,0);cam=V.zero;break;
                case 1320:Enter(32,19);hero=new V(0,-190);cam=V.zero;break;
                case 1400:Enter(25,22);hero=new V(180,493);break;
                case 1460:case 1560:case 1660:accept=true;break;
                case 1550:Enter(31,28);hero=new V(166,473);break;
                case 1650:Enter(37,34);hero=new V(167,429);break;
                case 2:Change(State.Help);break;
                case 4:Change(State.Rack);break;
                case 6:NewRun(true);aim=Dir(PI*.28f);break;
                case 8:OpenShop();break;
                case 10:shopping=false;Enter(1,0);break;
                case 106:case 110:case 116:case 123:case 131:case 137:case 141:break;
                case 145:Enter(5,2);break;
                case 210:OpenShop();shopping=false;Enter(7,4);break;
                case 295:accept=true;break;
                case 506:Enter(9,8);Change(State.Game);break;
                case 696:Change(State.Map);break;
                case 701:Change(State.Game);Enter(10,0);OpenShop();break;
                case 707:shopping=false;Enter(11,0);OpenShop();break;
                case 715:shopping=false;Enter(15,6);OpenShop();break;
                case 722:shopping=false;Enter(13,5);OpenShop();break;
                case 727:shopping=false;Enter(3,1);runner=1;break;
                case 800:Change(State.Won);plates=3;break;
                case 806:runner=0;NewRun(true);won[1]=true;Enter(1,0);hero=address+X*112;ClearEffects();cam=address-Y*69;break;
                case 812:interact=true;break;
                case 904:Enter(4,1);hero=Y*219;cam=V.zero;t=3.55f;break;
                case 936:Enter(8,7);hero=Y*208;cam=V.zero;break;
                case 1040:Enter(7,4);Change(State.Game);FrameDuel(true);giant.hp=5;Hit(giant,20);break;
            }
            if(frame>=1863&&frame<2260&&state==State.Game){
                move=Dir(t*2.4f);if(foes.Count>0)aim=(foes[0].pos-hero).normalized;
                fire=t>1.63f;pointer=P(hero+aim*225);if(frame==1960||frame==2092||frame==2224)rollPressed=true;
            }
            if(frame==106){rollPressed=true;rollDir=aim=X;move=X;}
            if((frame==380||frame==570)&&giant!=null)giant.hp=giant.max*.30f;
            if(frame>=145&&frame<806&&state==State.Game){move=Dir(t*1.6f);if(foes.Count>0)aim=(foes[0].pos-hero).normalized;fire=frame%100<45;pointer=P(hero+aim*245);}
        }
    }
    IEnumerator Capture(){
        var eof=new WaitForEndOfFrame();
        var small=new HashSet<int>{1,3,5,7,9,100,106,110,116,123,131,137,141,195,276,375,451,560,678,699,703,711,717,724,796,802,810,825,880,917,996,1044,1080,1110,1140,1152,1157,1232,1311,1395,1457,1545,1645,1745,1753,1786,1841,1860,1957,1972,1992,2089,2104,2124,2221,2236,2256,2282,2307,2332,2357,2382,2407,2432,2457,2482,2507,2532,2557,2582,2607,2632,2657,2682};
        bool openingOnly=reel&&System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-openingOnly")>=0;
        while(true){
            yield return eof;
            if(reel?frame%2==0&&(!ends||EndShot):small.Contains(frame)){

                var old=RenderTexture.active;RenderTexture.active=plate;
                proofPage.ReadPixels(new Rect(0,0,plate.width,plate.height),0,0,false);
                RenderTexture.active=old;
                if(frame<=1)Debug.Log("Proof size "+Screen.width+" x "+Screen.height+" page "+plate.width+" vertices "+sheet.vertexCount);
                File.WriteAllBytes(Path.Combine(take,(reel?(frame/2).ToString("D5"):frame.ToString("D3"))+".jpg"),proofPage.EncodeToJPG(94));
            }
            if(reel&&frame%600==0){Debug.Log("Film "+frame+" "+state+" "+room+" "+hp+" "+hero);File.WriteAllLines(Path.Combine(take,"Timeline.txt"),editList);}
            if(++frame>=(travelFilm?2424:handlingFilm?1212:worldFilm?2532:gunFilm?99+152*filmGuns.Length:showcase?1860:openingOnly?780:reel?30000:2690)||filmStopped!=0){
                if(reel){
                    editList.Add(frame+" "+state+" "+kills+" kills");
                    File.WriteAllLines(Path.Combine(take,"Timeline.txt"),editList);
                }
                File.WriteAllLines(Path.Combine(take,"Cues.txt"),cues);
                Debug.Log("PROOF COMPLETE");Application.Quit();yield break;
            }
        }
    }
    V Navigate(V goal){
        V delta=goal-hero;
        if(delta.magnitude<67)return delta.normalized;
        int q=Cell(goal),best=q,bestScore=999999;
        for(int y=-4;y<=4;y++)for(int x=-4;x<=4;x++){
            int j=q+x+y*N;if(j<1||j>=paths.Length-1||paths[j]<=0)continue;
            int s=(int)(At(j)-goal).sqrMagnitude;
            if(s<bestScore){best=j;bestScore=s;}
        }
        for(int i=0;i<145&&paths[best]>3;i++){
            int a=best;foreach(int d in sides)if(paths[a+d]>0&&paths[a+d]<paths[best])best=a+d;
            if(a==best)break;
        }
        return (At(best)-hero).normalized;
    }
    void Pilot(){
        Foe near=null;float distance=9999;
        foreach(var f in foes){
            float dist=(f.pos-hero).magnitude;
            if(dist<distance&&!f.dead){near=f;distance=dist;}
        }
        if(near==null)return;
        aim=(near.pos-hero).normalized;fire=true;
        if(pack[slot].ammo<=0)for(int j=0;j<pack.Count;j++)if(pack[j].ammo>0){slot=j;break;}
        float soon=100;
        foreach(var b in shots){
            V u=hero-b.pos;float z=V.Dot(u,b.vel)/Max(1,b.vel.sqrMagnitude);
            if(z>0&&z<soon&&(u-z*b.vel).magnitude<27)soon=z;
        }
        lift=ink<6;printDown=ink>0&&distance<790&&t%.94f<.1f||charge>=1;
        if(charge>=1)lift=true;
        // Routes around open water count even when the target is close.
        bool cutter=pack[slot].ammo<=0;
        bool acrossGap=InRun&&!arena&&!ClearLine(hero,near.pos,1);
        if(acrossGap&&!cutter)fire=false;
        bool screened=acrossGap;
        if(InRun&&!arena)foreach(var prop in street.cover)if(prop.life>0&&prop.iron&&ToLine(prop.pos,hero,near.pos)<51)screened=true;
        V nav=(screened||distance>760||cutter&&distance>near.r+105)&&!arena?Navigate(near.pos):V.zero;
        float best=-999999;
        for(int i=0;i<16;i++){
            V dir=Dir(i*PI/8),p=hero+dir*113;
            if(!Allowed(p,19,false)||!Allowed(hero+dir*33,19,false)||!Allowed(hero+dir*69,19,false))continue;
            float s=V.Dot(dir,nav)*180+V.Dot(dir,new V(-aim.y,aim.x))*40;
            s-=Abs((p-near.pos).magnitude-(cutter?near.r+90:arena?560:315))*.43f;
            foreach(var e in foes)s-=Max(0,e.r+(cutter&&e==near?67:127)-(p-e.pos).magnitude)*2;
            foreach(var b in shots){
                V vel=b.vel-ScreenStep(dir)*HeroSpeed;
                float time=Clamp(V.Dot(hero-b.pos,vel)/Max(1,vel.sqrMagnitude),0,.37f);
                s-=Max(0,53-(hero-b.pos-vel*time).magnitude)*6;
            }
            if(InRun)foreach(var q in dangers)if(q.due-t<.43f&&Affected(q,p))s-=400;
            foreach(var b in streaks)s-=Max(0,60-ToLine(p,b.a,b.b))*4;
            if(room==4&&trainTime>3.3f&&Abs(p.y)<160)s-=220;
            if(s>best){best=s;move=dir;}
        }
        if(InRun)foreach(var danger in dangers)if(danger.due-t<.123f&&Affected(danger,hero+ScreenStep(move)*42))rollPressed=true;
        if(soon<.105f||distance<near.r+58)rollPressed=true;
    }
    IEnumerator Practice(){
        yield return null;
        var report=new List<string>();int errors=0;
        void Check(bool ok,string note){report.Add((ok?"PASS ":"FAIL ")+note);if(!ok)errors++;}
        NewRun(true);Enter(7,4);Change(State.Game);
        foreach(int distance in new int[]{186,460,680}){
            for(int id=0;id<24;id++){
                Loadout(id);aim=X;hero=V.zero;var gun=pack[slot];
                foes.Clear();flecks.Clear();var dummy=new Foe{pos=X*distance,hp=20000,max=20000,r=distance<500?31:175,kind='c'};foes.Add(dummy);
                for(int j=0;j<950;j++){TickFire(j<720,0);clockTime+=dt;t+=dt;AdvanceEffects(dt);}
                float dps=(20000-dummy.hp)/6;
                Check(gun.ammo<gun.max&&gun.ammo>=0&&((distance>200&&id>2)||dps>0),gun.name+" @ "+distance+" DPS "+dps.ToString("F1")+" used "+(gun.max-gun.ammo));
            }
            yield return null;
        }
        void Simulate(int ticks,bool hold=false){
            for(int i=0;i<ticks;i++){TickFire(hold,0);clockTime+=dt;t+=dt;AdvanceEffects(dt);}
        }
        Foe Target(float x,float life=34,float radius=25){
            var f=new Foe{kind='b',pos=X*x,hp=life,max=life,r=radius};foes.Add(f);return f;
        }
        void BeginTest(int id){
            Loadout(id);foes.Clear();flecks.Clear();shots.Clear();strikeCount=0;
            aim=X;hero=V.zero;roll=-1;kills=0;
        }
        for(int id=0;id<Book.Length;id++){
            BeginTest(id);var victim=Target(186);
            Simulate(310,true);Simulate(130);
            Check(victim.dead&&victim.hp<=0&&kills==1,Book[id].name+" kills exactly once");
        }
        BeginTest(0);var a1=Target(152,1000);var a2=Target(282,1000);var a3=Target(421,1000);var a4=Target(579,1000);
        Simulate(108,true);Simulate(100);
        Check(pack[0].ammo==304&&a1.hp==909&&a2.hp==979&&a3.hp==979&&a4.hp==1000,"Only sixth shot hits three targets");
        BeginTest(1);Target(159,11);Target(298,11);Target(398,11);
        Simulate(1,true);Simulate(155);Check(kills==2,"Letter forwards once");
        BeginTest(2);Target(120,34);var behind=Target(275,100);
        Simulate(1,true);Simulate(106);Check(kills==1&&behind.hp==84,"Shotgun sends its victim into the next enemy");
        BeginTest(3);Simulate(1,true);roll=0;Simulate(27);
        Check(System.Array.FindAll(rounds,r=>r.on).Length==1,"Roll interrupts burst");
        BeginTest(6);Target(158);var soak=Target(203,200);
        Simulate(1,true);Simulate(195);Check(kills==1&&soak.hp==96,"Coffee delivers five scalds");
        BeginTest(7);Target(181);Target(358);Simulate(1,true);Simulate(26);
        Check(kills==2&&photoIndex==2,"Double exposure");
        BeginTest(21);Target(155,25);var party=Target(296,90);Simulate(1,true);Simulate(100);
        Check(kills==1&&party.hp==82,"Party sends one encore");
        foreach(int id in new[]{8,23}){
            BeginTest(id);var big=Target(178,900,165);big.boss=true;
            Simulate(1,true);Simulate(183);
            Check(id==8?big.hp==852:big.hp<835,Book[id].name+" point blank damage "+(900-big.hp).ToString("F1"));
        }
        Loadout(0);foes.Clear();
        for(int j=0;j<11200;j++)TickFire(true,0);
        Check(pack[0].ammo==0,"Dead Ringer empties");
        Supply(.2f);int a=pack[0].ammo;
        for(int j=0;j<185;j++)TickFire(true,0);
        Check(a>0&&pack[0].ammo<a,"Dead Ringer fires after empty refill");
        for(int i=0;i<3;i++){
            runner=i;NewRun(true);Check(Allowed(hero,18,false)&&!Allowed(V.zero,18,false),"Clear launch and solid counter "+i);hurt=0;move=X;buffer=.1f;Step();
            Hurt(V.zero);Check(safe&&hp==6,"Protected launch "+i);
            for(int k=0;k<40;k++)Step();
            Hurt(V.zero);Check(!safe&&hp==5,"Exposed landing "+i);
            while(roll>=0)Step();
            Check(Abs(hero.x-216)<2,"Roll distance "+hero.x);
        }
        runner=0;NewRun(true);Enter(10,0);OpenShop();ink=4;ShBuyGun(0);
        Check(pack.Count==1&&ink==4,"Cannot buy early");ink=6;ShBuyGun(0);
        Check(pack.Count==2&&ink==1&&newGun,"First purchase");shopping=false;Enter(13,5);OpenShop();
        ink=6;ShBuyGun(0);Check(pack.Count==2&&ink==6,"Cannot buy twice");shopping=false;
        OpenShop();slot=1;ink=4;int heldGun=pack[1].id;
        ShTrade();Check(pack.Count==2&&shTradeId==heldGun,"First press reserves sale");
        ShopTick(4.1f);Check(shTradeId==-1&&pack.Count==2&&ink==4,"Unconfirmed sale expires");
        ShTrade();Check(shTradeId==heldGun&&pack.Count==2&&ink==4,"Expired sale re-arms");
        ShTrade();Check(pack.Count==1&&ink==6&&shTradeId==-1,"Second press sells once");
        GiveGun(heldGun);shopping=false;
        foreach(int n in new[]{16,17,18}){Enter(n,-1);hero=V.zero;Claim();}
        Check(pack.Count==3,"One secret gun per run");
        NewRun(true);Enter(7,4);Change(State.Game);ClearRoom();hero=mail[7].Spot(0);Claim();Check(pack.Count==2,"Hound gives a gun for a starter-only bag");
        Enter(16,12);hero=V.zero;Claim();int count=pack.Count;Enter(7,4);ClearRoom();hero=mail[7].Spot(0);Claim();Check(pack.Count==count,"Hound does not double award");
        runner=0;NewRun(true);
        for(int desk=0;desk<2;desk++){
            int address=desk==0?11:15;
            Enter(address,desk==0?0:6);OpenShop();
            for(int replay=0;replay<2;replay++){
                ShNewBooth();ShStartBooth();
                int before=ink;
                for(int n=0;n<4600&&sbPhase<6;n++){
                    if(sbPhase==1&&!sbShot){
                        if(ShInWin(0))ShToss(0);else if(ShInWin(1))ShToss(1);
                    }
                    if(sbPhase==2&&!sbSpin){
                        int best=20,first=-1;
                        for(int code=1;code<64;code++){
                            int i=code&3,j=(code>>2)&3,k=code>>4;
                            if(i+j+k>=best)continue;
                            bool valid=true;
                            for(int z=0;z<3;z++)if(((sbPlate[z]+i*SB_GEAR[sbRound,0,z]+j*SB_GEAR[sbRound,1,z]+k*SB_GEAR[sbRound,2,z])%4)!=0)valid=false;
                            if(valid){first=i>0?0:j>0?1:2;best=i+j+k;}
                        }
                        if(first>=0)ShTurn(first,false);
                    }
                    ShBoothTick(dt);
                }
                Check(sbPhase==6&&bridge[desk==0?2:14]&&ink==Min(6,before+1-replay),"Booth "+desk+" replay "+replay);
            }
            ShClose(true);
        }
        Check(crewPip&&crewMin,"Both recruits");
        Enter(0,11);OpenShop();pack[0].ammo=100;ShShift(1);
        Check(pack.Count==1&&pack[0].id==1&&pack[0].ammo<68,"Shift without restock");
        OpenShop();ShShift(2);Check(pack.Count==1&&pack[0].id==2&&pack[0].ammo<41,"Min takes over");
        GiveGun(4);ink=1;Enter(13,5);OpenShop();ShTrade();Check(pack.Count==2,"First trade tap");
        ShTrade();Check(pack.Count==1&&ink==3,"Trade confirmed");ShClose(true);
        hp=1;hurt=0;Hurt(V.zero);Check(state==State.Lost,"Last hit");NewRun(true);
        Check(hp==6&&plates==0&&pack.Count==1&&room==0&&!routeWon&&!overprintWon,"Retry with new stock");
        GiveGun(5);GiveGun(10);Check(!GiveGun(19)&&pack.Count==3,"Bag limit after delayed cache");
        foreach(int arenaID in new[]{7,9}){
            NewRun(true);Enter(arenaID,4);Change(State.Game);
            float extent=arenaID==7?291:424;
            bool fits=true;
            for(int k=0;k<144;k++){
                hero=Dir(k*PI/24)*870;giant.pos=Dir(k*PI/17)*670;
                FrameDuel(k==0);V feet=P(hero),body=P(giant.pos);
                fits&=feet.y>113&&feet.y<646&&feet.x>=35&&feet.x<=1245
                    &&body.y-extent*zoom>78&&body.y+extent*zoom<678
                    &&body.x-400*zoom>8&&body.x+400*zoom<1272;
            }
            Check(fits,"Duel framing "+arenaID);
            for(int phase=1;phase<3;phase++){
                giant.state=Tool;giant.phase=phase;
                Hit(giant,15,phase==1?1:-1);
                Check(giant.state==Tool,"Mismatched round "+phase);
                Hit(giant,15,phase==1?-1:1);
                Check(giant.state==Stun,"Jam the press "+phase);
            }
        }
        NewRun();Enter(1,0);hero=address;ClearRoom();hp=3;
        delivered[1]=true;Check(!WatchNext(),"No clip purchase at the mailbox");
        hero=TV;
        Check(WatchNext()&&hp==4&&!WatchNext(),"Clip pays once");
        Enter(2,1);Spawn();Check(foes.Count==4&&echo==default&&StudioFoe(foes[3]),"Clip adds one reporter in Paper Cut");
        NewRun();Enter(20,19);hero=TV;ClearRoom();hp=6;pack[0].ammo-=20;
        Check(WatchNext()&&hp==6&&!WatchNext(),"Clip respects health cap");
        Enter(25,22);Check(foes.Count==2&&giant.kind=='g'&&echo==default,"Extra enemy alongside studio truck");
        WorldChecks(Check);
        FootworkChecks(Check);
        File.WriteAllLines(Path.Combine(take,"Range.txt"),report);
        Debug.Log("RANGE COMPLETE "+errors+" errors");Application.Quit(errors>0?1:0);
    }
    IEnumerator Tour(){
        yield return null;
        var data=new List<string>();
        foreach(int route in new int[]{0,1,2,3,4,5,6}){
            int samples=System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-samples")>=0?18:3;
            for(int seed=0;seed<samples;seed++){
                runner=seed%3;NewRun(route<4);dice=new System.Random(1+seed);int[] order=tours[route];
                int index=0,steps=0,last=-1,idle=0;bool done=false;V prev=hero;
                while(steps++<90000){
                    if(room!=last){last=room;data.Add("Entry "+room+" hp "+hp+" pack "+pack.Count+" ammo "+pack[slot].ammo+" time "+runTime.ToString("F1"));idle=0;}
                    if(state==State.Duel)Change(State.Game);
                    if(state==State.Collapse){foes.Clear();Change(State.Game);ClearRoom();}
                    if(state==State.Lost||state==State.Won){done=state==State.Won;break;}
                    if(steps%6==1){
                        rollPressed=lift=printDown=interact=fire=false;move=V.zero;
                        if(clear&&index<order.Length-1){
                            if(t>=nextFlow)Flow();
                            if(route>=4&&channelBoss)interact=true;
                            else if(route>=4&&offer&&hp<=4){move=Navigate(TV);interact=NearTV;}
                            else if(mail[room]!=null&&(room!=7||route!=1)){V parcel=mail[room].Spot(0);move=Navigate(parcel);interact=(parcel-hero).magnitude<=148;}
                            else foreach(var d in street.doors)if(d.to==order[index+1]){
                                move=Navigate(d.pos);lift=d.to>=16&&d.to<=18;aim=d.dir;
                                if((d.pos-hero).magnitude<100)move=(d.pos-hero).normalized;
                            }
                            if(idle>25)fire=true;
                            int current=room;Actions();if(room!=current){index++;continue;}
                        }else Pilot();
                        if(rollPressed)buffer=.1f;
                        if((prev-hero).magnitude<1)idle++;else idle=0;prev=hero;
                        if(idle>95){data.Add("Stuck "+room+" "+hero);break;}
                    }
                    clockTime+=dt;Step();
                    if(float.IsNaN(hero.x)||hp>6||ink<0||ink>6||pack.Count>3)throw new System.Exception("Run invariant");
                    if(steps%1800==0)yield return null;
                }
                string msg="Route "+route+" seed "+seed+" crew "+runner+" won "+done+" room "+room+" hp "+hp+" ink "+ink+" kills "+kills+" plates "+plates+" pack "+pack.Count+" ammo "+pack[slot].ammo+" elapsed "+runTime.ToString("F1");
                data.Add(msg);Debug.Log(msg);File.WriteAllLines(Path.Combine(take,"Routes.txt"),data);yield return null;
            }
        }
        Debug.Log("TOUR COMPLETE");Application.Quit();
    }
}
