using UnityEngine;
using V=UnityEngine.Vector2;
using static UnityEngine.Mathf;

public partial class Misprint {
    [System.Serializable] class Leg {public string name,a,b; public int first,left,right,vault,lockRoom,boss;public int[] west,east,nodes;}
    [System.Serializable] class Token {public string name,skill;}
    [System.Serializable] class Runbook {public Room[] rooms;public Leg[] floors;public Token[] trinkets;}
    Runbook book;
    Room[] original;
    bool storyRun,trialRun,travelFilm;
    int trophies,foundArms;
    float trainRide;
    int floorNo,branch,keepsakes,coins,hammerCount;
    int[] station=new int[4],opponents=new int[6],picks=new int[12];
    bool[] opened=new bool[6],claimed=new bool[6],both=new bool[6];
    float chestTime,grabTime,arrivalTime,dustTime,hitStop;
    int grabChoice,grabOther;
    V collectedAt,otherAt;
    static readonly V gunCabinet=Y*656;
    bool InRun=>storyRun&&!tryingGun;
    bool Treasure=>InRun&&room==LegNow.vault;
    Leg LegNow=>book.floors[floorNo];
    bool Alt=>opponents[floorNo]!=0;
    Wave[] Lineup(Room sector)=>InRun&&Alt&&sector.remix!=null&&sector.remix.Length==sector.waves.Length?sector.remix:sector.waves;
    bool Has(int n)=>InRun&&(keepsakes&(1<<n))!=0;
    string Judge=>Alt?LegNow.b:LegNow.a;
    string Region=>floorNo==0?"I":floorNo==1?"II":floorNo==2?"III":floorNo==3?"IV":floorNo==4?"V":"VI";
    static readonly int[] origins={1,3,20,26,32,8};
    static readonly string[] trades={"Quartermaster","Watchmaker","Sick bay","Gunsmith"};
    static readonly V[] stalls={new V(-621,-325),new V(621,-325),new V(-608,433),new V(608,433)};
    static readonly string[] improvements={
       "One extra starting ink","Two extra starting ink","Start with a full wipe",
       "Roll recovery -12 ms","Roll recovery -24 ms","Roll recovery -36 ms",
       "Shield on the first floor","Heal after clean vaults","Shield every other floor",
       "Faster reloads","Stronger starting weapon","First kill drops ammo"};
    void StartBook(){
        if(original==null)original=rooms;
        storyRun=!proof||trialRun||travelFilm||testInput;
        if(!storyRun){rooms=original;return;}
        if(book==null)book=JsonUtility.FromJson<Runbook>(Resources.Load<TextAsset>("Campaign").text);
        rooms=book.rooms;AllocateRooms(rooms.Length);
        lastBlock=-1;floorNo=0;keepsakes=hammerCount=0;
        if(!proof){
            coins=PlayerPrefs.GetInt("SunTokens",0);
            trophies=PlayerPrefs.GetInt("TrophyWall",0);foundArms=PlayerPrefs.GetInt("RegisteredArms",0);
            for(int i=0;i<4;i++)station[i]=Clamp(PlayerPrefs.GetInt("Kiosk"+i,0),0,3);
        }
        for(int i=0;i<6;i++){
            opened[i]=claimed[i]=both[i]=false;
            opponents[i]=((edition+i*3)&1)^(i==0?0:dice.Next(2));
            peeled[book.floors[i].vault]=true;
        }
        for(int i=0;i<12;i++)picks[i]=-1;
        guard=station[2]>0;
        ink=Min(6,4+station[0]);
        if(station[0]==3)charge=1;
    }
    void Bank(int amount){
        coins+=amount;
        if(!proof){
            PlayerPrefs.SetInt("SunTokens",coins);
            PlayerPrefs.SetInt("TrophyWall",trophies);PlayerPrefs.SetInt("RegisteredArms",foundArms);
            for(int i=0;i<4;i++)PlayerPrefs.SetInt("Kiosk"+i,station[i]);
            PlayerPrefs.Save();
        }
    }
    int Stall(){
        for(int i=0;i<4;i++)if(V.Distance(hero,stalls[i])<156)return i;
        return -1;
    }
    void JourneyArrive(int from){
        chestTime=grabTime=arrivalTime=dustTime=-10;hitStop=0;
        ClearPressure();trainRide=-5;cleanStreet=true;
        if(room==0){
            if(from<0)hero=Y*198;
            cam=hero*.55f;zoom=.72f;
        }
        for(int i=0;i<6;i++)if(room==origins[i]&&floorNo!=i){
            floorNo=i;
            if(Has(7)||station[2]==3&&i%2==0)guard=true;
            hero=Y*(street.h-164);SnapFloor(ref hero,20);cam=hero;
            arrivalTime=0;trainRide=0;aim=-Y;
        }
        if(room==LegNow.first&&!won[room]){arrivalTime=0;cleanFloor=true;if(from==0)trainRide=0;}
        if(room==LegNow.left||room==LegNow.right)branch=room;
        if(Treasure){
            hero=Y*293;aim=-Y;zoom=.83f;cam=V.zero;
            if(!opened[floorNo])chestTime=-20;
            if(!both[floorNo]&&LegNow.right!=0&&won[LegNow.right]&&won[LegNow.left]){
                both[floorNo]=true;Bank(1);guard=true;
                Note("BOTH STREETS   /   SHIELD AND ONE SUN");
            }
        }
        if(arena&&!clear)ResetJudge();
    }
    V receiptAt;
    void JourneyClear(){
        receiptAt=hero;
        if(Detour){Supply(.12f);return;}
        if(arena){
            bool clean=cleanFloor;
            trophies|=1<<Style;
            Bank(clean?3:2);
            foreach(var g in pack)g.ammo=Min(g.max,g.ammo+Max(1,RoundToInt(g.max*.32f)));
            hp=Min(6,hp+1);
            if(clean)guard=true;
            StreetScore();
            if(room==9){plates=3;Change(State.Won);Score("win");return;}
            if(reduced)Note(clean?"Three suns and a shield":"Two suns and supplies");
            arrivalTime=t;
        }else{
            foreach(var g in pack)g.ammo=Min(g.max,g.ammo+Max(1,RoundToInt(g.max*(g.id<3?.122f:.068f))));
            if(street.bonus>0){
                if(street.bonus==1){
                    if(hp<6){hp++;Note("Dressing   +1 health");}
                    else {guard=true;Note("Shield");}
                }else if(street.bonus==2)Supply(.55f);
                else{Bank(1);Note("+1 sun");}
                Burst(hero,gold,12);return;
            }
            if(room==LegNow.left||room==LegNow.right){
                if(LegNow.right!=0&&room==LegNow.left){
                    float before=charge;charge=Min(1,charge+.5f);
                    Note(before>=1?"Wipe ready":charge>=1?"Wipe charged":"Wipe +50%");
                }else if(LegNow.right!=0&&cleanStreet){Bank(1);Note("Clean street   +1 sun");}
                else if(!opened[floorNo]&&reduced)Note("Projector key");
            }
        }
    }
    bool JourneyLocked(Gate d){
        if(!clear)return true;
        
        if(Treasure&&d.dir.y<0&&!claimed[floorNo])return true;
        if(arena&&d.dir.y<0&&ClearAge<.6f)return true;
        return false;
    }
    static readonly V vaultCenter=new V(0,-58);
    static V Plinth(int j)=>new V(j==0?-287:287,157);
    int SelectGun(int skip){
        int start=dice.Next(21);
        for(int i=0;i<21;i++){
            int id=3+(start+i)%21;
            if(ShOwned(id)<0&&id!=skip)return id;
        }
        return 3;
    }
    int SelectToken(int skip){
        int start=dice.Next(12);
        for(int i=0;i<12;i++){
            int k=(i+start)%12;
            bool covered=k==11&&power[0]||k==5&&power[2]||k==4&&power[3]||k==3&&delivered[6];
            if(!covered&&!Has(k)&&k+24!=skip)return k+24;
        }
        return 24;
    }
    static bool ShortBarrel(int id)=>id==6||id==8||id==9||id==12||id==15||id==18||id==19||id==21||id==23;
    void Unseal(){
        int j=floorNo*2;
        bool gun=floorNo==0||floorNo==2&&pack.Count<3;
        picks[j]=gun&&pack.Count<3?SelectGun(-1):SelectToken(-1);
        picks[j+1]=floorNo==0&&pack.Count<3?SelectGun(picks[j]):SelectToken(picks[j]);
        // Always offer complementary ranges at the first vault.
        if(floorNo==0&&picks[j]<24){
            bool close=ShortBarrel(picks[j]);
            for(int n=0;n<21&&ShortBarrel(picks[j+1])==close;n++){
                int id=3+(n+picks[j])%21;
                if(ShOwned(id)<0&&ShortBarrel(id)!=close)picks[j+1]=id;
            }
        }
        opened[floorNo]=true;chestTime=t;
        if(station[2]>=2&&cleanFloor)hp=Min(6,hp+1);
        Sound("projector");if(!reduced)Burst(vaultCenter,gold,9,95);
    }
    void Wear(int item){
        keepsakes|=1<<item;
        if(item==7)guard=true;
        
    }
    string Prize(int id)=>id<24?ShGunName(id):book.trinkets[id-24].name;
    int NearGift(){
        for(int i=0;i<2;i++)if(V.Distance(hero,Plinth(i))<158)return i;
        return -1;
    }
    bool JourneyAction(){
        if(!interact)return false;
        if(room==0){
            if(V.Distance(hero,gunCabinet)<141){prior=State.Game;Change(State.Rack);return true;}
            int k=Stall();
            if(k<0)return false;
            int price=station[k]+1;
            if(station[k]==3||coins<price){Sound("pop");return true;}
            station[k]++;Bank(-price);Burst(stalls[k],gold,24);Sound("coffer");
            if(k==0){ink=Min(6,ink+1);if(station[k]==3)charge=1;}
            if(k==2)guard=true;
            Note(improvements[k*3+station[k]-1]);return true;
        }
        if(!Treasure||claimed[floorNo])return false;
        if(!opened[floorNo]){
            if(V.Distance(hero,vaultCenter)>179)return false;
            Unseal();return true;
        }
        int near=NearGift();
        if(near<0||t-chestTime<.45f)return false;
        int id=picks[2*floorNo+near];
        if(id<24){if(!GiveGun(id))return false;newGun=true;unlockedGun=id;}
        else Wear(id-24);
        grabTime=t;grabChoice=id;grabOther=picks[2*floorNo+1-near];
        collectedAt=Plinth(near);otherAt=Plinth(1-near);
        claimed[floorNo]=true;clearedAt=t;Note(Prize(id));Sound("bell");Burst(collectedAt,gold,21);return true;
    }
    bool cleanFloor,cleanStreet;
    int RouteHint(){
        if(Detour)return -1;
        if(room==0)return destination==10||destination==11?destination:1;
        if(services)return street.doors[0].to;
        if(arena)return floorNo<5?origins[floorNo+1]:-1;
        foreach(var path in new[]{LegNow.west,LegNow.east}){
            int at=System.Array.IndexOf(path,room);
            if(at>=0&&at+1<path.Length)return path[at+1];
        }
        return street.doors.Length>0?street.doors[0].to:-1;
    }
}
