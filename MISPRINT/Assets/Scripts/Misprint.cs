using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;
using V=UnityEngine.Vector2;
using static UnityEngine.Mathf;

public partial class Misprint:MonoBehaviour {
    [System.Serializable] class Box {
        public float x,y,x2,y2,dir;
        public bool Has(V p)=>x<=p.x&&p.x<=x2&&y<=p.y&&p.y<=y2;
        public V Center=>new V((x+x2)/2,(y+y2)/2);
    }
    [System.Serializable] class Gate {public V pos,dir;public int to;}
    [System.Serializable] class Cover {public V pos;public bool can,iron;[System.NonSerialized]public float life,brokenAt;}
    [System.Serializable] class Wave {public string chars; public V[] sites;}
    [System.Serializable] class Room {
        public string name,kind,col;
        public V grid,plate;
        public int bit,world,art,bonus;
        public bool flipX,flipY;
        public float w,h;
        public Box[] runs,belts;
        public Box span;
        public Cover[] cover;
        public Wave[] waves,remix;
        public Gate[] doors;
    }
    [System.Serializable] class City {public Room[] rooms;}
    Room[] rooms;
    Room street=>rooms[room];
    const float dt=1f/120f;
    enum State {Title, Story, Game, Duel, Collapse, Pause, Map, Help, Rack, Lost, Won, Credits}
    State state,prior;
    V hero,aim=X,move,rollDir,pointer;
    bool accept,back,pressed,rollPressed,swapPressed,interact,upTap,downTap,leftTap,rightTap,fire,lift,printDown,mapTap,pad,usingTouch;
    int room,plates,ink,hp,runner,runSeed,stage,kills,wave,lastRoom,unlockedGun,edition,catchCount;
    float t,roll=-1,hurt,kick,zoom=1,sceneTime,clockTime,runTime,lag,shake,hurtFlash,walk,buffer,postTime,arrival,delay,printTimer,charge,catchFlash,wipe,slow;
    bool safe=>roll>=0&&roll<AirTime;
    bool reduced,clear,newGun,guard,muted,liftOld,printOld,secretGun;
    bool[] seen,won,bridge,peeled,delivered;
    void AllocateRooms(int count){
        if(seen!=null&&seen.Length>=count)return;
        seen=new bool[count];won=new bool[count];bridge=new bool[count];peeled=new bool[count];
        delivered=new bool[count];looted=new bool[count];mail=new Delivery[count];
    }
    string note="";
    System.Random dice;
    float Rand(float a,float b)=>a+(float)dice.NextDouble()*(b-a);
    bool arena=>InRun&&room==19||room==7||room==9||channelBoss;
    bool services=>room==0||room==10||room==11||room==13||room==15;
    V address=>InRun?(room==1?new V(388,-554):room==5?new V(327,-643):new V(-320,-690)):room==1?new V(234,-312):room==5?new V(136,-463):new V(-199,-529);
    bool post=>room==1||room==5||room==6;
    Dictionary<string,AudioClip> clips=new Dictionary<string,AudioClip>();
    AudioSource music,sfx;
    Dictionary<string,float> lastSfx=new Dictionary<string,float>();
    void Awake(){
        QualitySettings.vSyncCount=0;Application.targetFrameRate=120;
        Application.runInBackground=true;
        rooms=JsonUtility.FromJson<City>(Resources.Load<TextAsset>("City").text).rooms;
        AllocateRooms(rooms.Length);InitDraw();
        foreach(var c in Resources.LoadAll<AudioClip>("Audio"))clips[c.name]=c;
        music=gameObject.AddComponent<AudioSource>();sfx=gameObject.AddComponent<AudioSource>();
        music.loop=true;music.volume=.40f;sfx.volume=.73f;
        muted=PlayerPrefs.GetInt("Quiet")!=0;reduced=PlayerPrefs.GetInt("Calm")!=0;
        music.mute=sfx.mute=muted;
        dice=new System.Random();edition=PlayerPrefs.GetInt("Edition",0);
        previousViews=PlayerPrefs.GetInt("Clips",0);
        ResetShops();Change(State.Title);Score("title");InitProof();
        if(!proof)neighbours=PlayerPrefs.GetInt("Neighbours",0);
        if(proof)music.mute=sfx.mute=true;
    }
    void Score(string name){
        if(!clips.TryGetValue(name,out var c)||music.clip==c)return;
        if(reel)editList.Add(frame+" music "+name);
        music.clip=c;music.loop=name!="win"&&name!="lose";music.Play();
    }
    void Sound(string name){
        if(name=="shoot"&&pack.Count>0)name="shot"+pack[slot].id;
        if(lastSfx.TryGetValue(name,out float when)&&clockTime-when<.054f)return;
        lastSfx[name]=clockTime;
        switch(name){
            case "roar":case "slam": name="bossHit";break;
            case "warn":case "charge": name="boss";break;
            case "crash":case "wipe": name="boom";break;
            case "snap":case "clang":name="break";break;
            case "fire":name="blast";break;
            case "laser":case "catch":name="ice";break;
            case "bell":name="edit";break;
        }
        if(!clips.TryGetValue(name,out var c)){name="pop";c=clips["pop"];}
        if(touring)return;
        sfx.PlayOneShot(c,name=="hit"?.48f:.85f);
        RecordCue(name);
    }
    void Change(State s){if(s==State.Title||s==State.Pause){quitting=false;choice=0;}if(s==State.Map){studioPage=InRun?room!=0:room>=19;pointed=destination;}if(s==State.Rack||s==State.Help)demoStart=clockTime;if(s==State.Rack)rackPick=pack.Count>0?pack[slot].id:0;state=s;sceneTime=0;lag=0;buffer=0;}
    void Note(string message){note=message;postTime=2.35f;}
    void NewRun(bool archive=true){
        runSeed=proof?2107:System.Environment.TickCount;dice=new System.Random(runSeed);
        if(views>0)previousViews=views;
        edition++;if(!proof){PlayerPrefs.SetInt("Edition",edition);PlayerPrefs.SetInt("Clips",0);}
        AllocateRooms(rooms.Length);
        foreach(var b in new[]{seen,won,bridge,peeled,delivered,looted})System.Array.Clear(b,0,b.Length);
        foreach(var r in rooms)foreach(var c in r.cover)c.life=c.can?12:38;
        System.Array.Clear(mail,0,mail.Length);System.Array.Clear(ammoCredit,0,24);
        destination=pointed=-1;hp=6;ink=4;plates=kills=stage=catchCount=0;guard=secretGun=newGun=false;
        charge=runTime=0;unlockedGun=-1;
        StartBook();MorningLoad();
        foreach(var r in rooms)foreach(var c in r.cover)c.life=c.iron?1000000:c.can?12:38;
        ResetDistricts();ResetShops();Loadout(runner);Sound("start");echo=default;views=0;queuedAt=-9;Enter(InRun||archive?0:19,-1);
    }
    void Enter(int to,int from){
        if(to==destination)destination=-1;
        aired=null;lastRoom=from;room=to;seen[to]=true;clear=won[to]||street.waves.Length==0;
        if(clear)won[to]=true;
        homeTime=plateTime=-9;
        hero=new V(0,180);aim=-Y;
        foreach(var d in street.doors)if(d.to==from){hero=d.pos-d.dir*103;aim=-d.dir;}
        SnapFloor(ref hero,19);
        strikeCount=0;rollCool=0;nextFlow=0;giant=null;t=walk=shake=hurtFlash=wipe=kick=catchFlash=printTimer=slow=postTime=0;roll=-1;hurt=.45f;
        printOld=liftOld=false;wave=0;arrival=.56f;delay=.4f;
        shots.Clear();foes.Clear();streaks.Clear();flecks.Clear();ClearFire();ClearEffects();ResetReprintRoom();
        ResetExposure();
        cam=room==0?new V(hero.x*.04f,hero.y*.086f):room==19?hero*.64f:hero;zoom=arena?.56f:room==0?.758f:room==19?.79f:.78f;offset=V.zero;
        PrepStreet();ArrivalDistrict();ResetFooting();ResetSceneCues();
        Change(State.Game);StreetScore();
        if(!clear&&arena){Spawn();Change(State.Duel);Score(room==7?"hound":"editor");Sound("roar");}
        if(InRun)JourneyArrive(from);
        else if(to>=16&&to<=18&&!looted[to]){looted[to]=true;DropIssue(false);}
        
        if(to==4&&delivered[5])Note("LEK   /   THE TRACK IS CLEAR");
        if(to==0&&from<0)previousViews=0;
    }
    bool[] looted;
    void Supply(float pct){
        foreach(var g in pack)g.ammo=Min(g.max,g.ammo+RoundToInt(g.max*(g.id<3?pct:pct*.56f)));
        Note("FRESH CARTRIDGES");Sound("bell");
    }
    void ClearRoom(){
        clearedAt=t;won[room]=clear=true;if(!Detour)stage++;ink=Min(6,ink+1);
        RingOff();Sound("bell");
        if(InRun){JourneyClear();return;}
        if(Detour){Supply(.085f);return;}
        if(street.bit>0){plateTime=t;plates|=street.bit;Note((street.bit==1?"WEST":"EAST")+" PLATE RECOVERED");}

        if(room>=20){
            foreach(var g in pack)if(g.id<3)g.ammo=Min(g.max,g.ammo+RoundToInt(g.max*(arena?.46f:.115f)));
            if(arena){
                StreetScore();
                if(plates==3)Note("BROADCAST ENDED   /   AMMO REFILLED");
                else{
                    int bit=(plates&1)==0?1:2;plates|=bit;
                    Note((bit==1?"WEST":"EAST")+" PLATE RECOVERED   /   THIRD RAIL IS OPEN");
                }
            }
        }else if(room==7){
            hp=Min(6,hp+1);DropIssue(true);StreetScore();
        }else if(room==9){Change(State.Won);Score("win");}
        else if(stage%2==0){foreach(var g in pack)if(g.id<3)g.ammo=Min(g.max,g.ammo+RoundToInt(g.max*.123f));}
    }
    bool Locked(Gate d)=>InRun?JourneyLocked(d):!clear||(d.to==7&&room==4&&plates==0)||(d.to>=16&&d.to<=18&&!peeled[d.to]);
    void Actions(){
        if(!clear)return;
        if(interact&&UseDistrict()||Detour)return;
        if(InRun&&JourneyAction())return;
        if(!InRun&&interact&&(room>=20||room==1)&&WatchNext())return;
        if(interact&&Claim())return;
        if(interact&&ShopNear()){OpenShop();return;}
        if(post&&!delivered[room]&&interact&&(hero-address).magnitude<146){
            int cost=room==6?3:2;
            if(ink<cost){Note("CATCH MORE INK");return;}
            if(room==1&&guard){Note("SHIELD INTACT");return;}
            ink-=cost;delivered[room]=true;homeTime=t;if(room==1)guard=true;
            Sound("edit");
            return;
        }
        foreach(var d in street.doors){
            V dif=hero-d.pos;
            float along=-V.Dot(dif,d.dir),side=Abs(dif.x*d.dir.y-dif.y*d.dir.x);
            if(along>154||along< -72||side>118)continue;
            if(!InRun&&d.to>=16&&d.to<=18&&!peeled[d.to]&&lift){peeled[d.to]=true;Note("HIDDEN PASSAGE");Burst(d.pos,cream,24);Sound("break");}
            if(arrival>0||Locked(d))continue;
            if((along<=36&&V.Dot(move,d.dir)>.1f)||(interact&&along<95)){Enter(d.to,room);return;}
        }
    }
    void InputFrame(){
        var k=testInput?testKeys:Keyboard.current;
        var m=testInput?testMouse:Mouse.current;
        var g=testInput?testPad:Gamepad.current;
        bool D(Key key)=>k!=null&&k[key].wasPressedThisFrame;
        bool H(Key key)=>k!=null&&k[key].isPressed;
        V mouse=m==null?V.zero:m.position.ReadValue();
        pointer=mid+new V(mouse.x-Screen.width*.5f,Screen.height*.5f-mouse.y)/scale;
        pressed=m!=null&&m.leftButton.wasPressedThisFrame;
        fire=m!=null&&m.leftButton.isPressed;lift=H(Key.Q)||(m!=null&&m.rightButton.isPressed);
        printDown=H(Key.E)||(m!=null&&m.middleButton.isPressed);
        rollPressed=D(Key.Space)||D(Key.LeftShift);
        interact=D(Key.F);swapPressed=D(Key.R)||(m!=null&&Abs(m.scroll.ReadValue().y)>0);
        accept=D(Key.Enter)||interact;back=D(Key.Escape);mapTap=D(Key.Tab);
        upTap=D(Key.W)||D(Key.UpArrow);downTap=D(Key.S)||D(Key.DownArrow);
        leftTap=D(Key.A)||D(Key.LeftArrow);rightTap=D(Key.D)||D(Key.RightArrow);
        move=new V((H(Key.D)||H(Key.RightArrow)?1:0)-(H(Key.A)||H(Key.LeftArrow)?1:0),(H(Key.S)||H(Key.DownArrow)?1:0)-(H(Key.W)||H(Key.UpArrow)?1:0)).normalized;
        if(move!=V.zero||pressed||interact||mapTap||swapPressed||rollPressed||accept||back||m!=null&&m.delta.ReadValue().sqrMagnitude>0){pad=false;usingTouch=false;}
        if(g!=null){
            V a=g.leftStick.ReadValue(),b=g.rightStick.ReadValue();
            if(a.sqrMagnitude>.04f){move=new V(a.x,-a.y);pad=true;}
            if(b.sqrMagnitude>.08f){aim=ScreenDirection(new V(b.x,-b.y));pad=true;fire=true;}
            if(g.buttonSouth.wasPressedThisFrame||g.buttonEast.wasPressedThisFrame||g.buttonNorth.wasPressedThisFrame||
               g.buttonWest.wasPressedThisFrame||g.rightShoulder.wasPressedThisFrame||g.leftShoulder.wasPressedThisFrame||
               g.leftTrigger.wasPressedThisFrame||g.rightTrigger.wasPressedThisFrame||g.selectButton.wasPressedThisFrame||
               g.startButton.wasPressedThisFrame||g.dpad.ReadValue().sqrMagnitude>0)pad=true;
            if(pad)usingTouch=false;
            rollPressed|=g.buttonSouth.wasPressedThisFrame||g.leftShoulder.wasPressedThisFrame||(state==State.Game&&!shopping&&g.buttonEast.wasPressedThisFrame);
            interact|=g.buttonWest.wasPressedThisFrame;swapPressed|=g.rightShoulder.wasPressedThisFrame;
            lift|=g.leftTrigger.isPressed;printDown|=g.rightTrigger.isPressed;
            accept|=interact||g.buttonSouth.wasPressedThisFrame;back|=g.startButton.wasPressedThisFrame||(state!=State.Game||shopping)&&g.buttonEast.wasPressedThisFrame;
            mapTap|=g.buttonNorth.wasPressedThisFrame||g.selectButton.wasPressedThisFrame;
            upTap|=g.dpad.up.wasPressedThisFrame;downTap|=g.dpad.down.wasPressedThisFrame;leftTap|=g.dpad.left.wasPressedThisFrame;rightTap|=g.dpad.right.wasPressedThisFrame;
        }
        ClickHud();TouchControls();
        if(move.sqrMagnitude>0)move=ScreenDirection(move)*move.magnitude;
        if(!pad&&!usingTouch&&!shopping&&state==State.Game){
            V dir=World(pointer+Y*29*zoom*Framing)-hero;if(dir.sqrMagnitude>4)aim=dir.normalized;
        }
        if(D(Key.M)){music.mute=sfx.mute=muted=!muted;PlayerPrefs.SetInt("Quiet",muted?1:0);}
        if(D(Key.V)){reduced=!reduced;PlayerPrefs.SetInt("Calm",reduced?1:0);Note(reduced?"REDUCED MOTION":"FULL MOTION");}
        if(tryingGun){if(D(Key.G)||D(Key.H))back=true;return;}
        if(D(Key.H)&&!shopping&&(state==State.Title||state==State.Game||state==State.Pause||state==State.Help)){if(state==State.Help)Change(prior);else {prior=state;Change(State.Help);}}
        if(D(Key.G)&&!shopping&&state==State.Help)Change(State.Rack);
        else if(D(Key.G)&&!shopping&&(state==State.Game||state==State.Pause||state==State.Rack||state==State.Title)){if(state==State.Rack)Change(prior);else {prior=state;Change(State.Rack);}}
    }
    void Update(){
        if(touring)return;
        scale=proof&&!testInput?(reel?1.25f:1):Min(Screen.width/1280f,Screen.height/720f);
        float delta=proof?1f/60:Min(.075f,Time.unscaledDeltaTime);clockTime+=delta;sceneTime+=delta;
        if(proof&&!testInput)ProofInput();else InputFrame();
        if(shopping)ShopTick(delta);
        else if(state==State.Game){
            if(tryingGun&&(back||mapTap))LeaveRange();
            else if(back){choice=0;Change(State.Pause);}
            else if(mapTap)Change(State.Map);
            else {
                if(rollPressed)QueueDodge();
                if(swapPressed&&roll<0&&pack.Count>1){
                    slot=(slot+1)%pack.Count;Sound("pop");
                    if(InRun&&!arena&&postTime<=0)Note(Prize(pack[slot].id));
                }
                if(tryingGun){if(swapPressed)TryGun((rackPick+1)%24);}
                else Actions();
                if(state==State.Game&&!shopping){
                    float held=ReprintActive&&!reduced?Min(hitStop,delta):0;
                    hitStop=Max(0,hitStop-delta);
                    if(held>0&&fire)bufferedTrigger=true;
                    lag+=(delta-held)*(slow>0&&!reduced?.54f:1);slow=Max(0,slow-delta);
                    while(lag>=dt&&state==State.Game){
                        lag-=dt;Step();
                        if(ReprintActive&&hitStop>0){
                            float used=Min(hitStop,lag);lag-=used;hitStop-=used;
                            if(hitStop>0)break;
                        }
                    }
                }
            }
        }else if(state==State.Collapse&&InRun&&hitStop>0&&!reduced){
            sceneTime-=delta;hitStop=Max(0,hitStop-delta);
        }else{
            if(state==State.Collapse&&InRun)for(float left=delta;left>0;left-=dt)LensTick(Min(dt,left));
            MenuTick(delta);
        }
        Cursor.visible=(state!=State.Game||shopping)&&!pad&&!usingTouch;
        offset=LensOffset();
        if(!ends||EndShot){
            float baseZoom=zoom;
            zoom*=Framing;Draw();Flush();zoom=baseZoom;
        }
    }
    void OnApplicationFocus(bool focus){if(!focus&&!proof&&state==State.Game&&!shopping){if(tryingGun)LeaveRange();else Change(State.Pause);}}
}
