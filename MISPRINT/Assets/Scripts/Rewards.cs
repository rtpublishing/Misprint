using UnityEngine;
using V=UnityEngine.Vector2;
using static UnityEngine.Mathf;

public partial class Misprint {
    class Delivery {
        public int first,second;
        public V center;
        public V Spot(int i)=>center+(second<0?V.zero:X*(i==0?-151:151));
        public int Count=>second<0?1:2;
    }
    Delivery[] mail=new Delivery[50];
    int Choose(int first,int last){
        int n=last-first+1,start=dice.Next(n);
        for(int j=0;j<n;j++){
            int id=first+(start+j)%n;
            if(ShOwned(id)<0)return id;
        }
        return -1;
    }
    void DropIssue(bool boss){
        int first=-1,second=-1;V center=V.zero;
        if(boss){
            if(!newGun){
                first=11;second=plates==1?Choose(4,8):plates==2?Choose(12,17):Choose(18,21);
            }
            center=new V(Clamp(hero.x,-800,800),Clamp(hero.y-108,-763,850));
        }else if(!secretGun){
            first=room==16?Choose(3,10):room==17?Choose(12,18):Choose(19,23);secretGun=true;
        }
        if(!boss)clearedAt=t;
        mail[room]=new Delivery{first=first,second=second,center=center};
    }
    bool Claim(){
        var drop=mail[room];if(drop==null)return false;
        for(int i=0;i<drop.Count;i++){
            V at=drop.Spot(i);if((at-hero).magnitude>151)continue;
            int gun=i==0?drop.first:drop.second;
            if(gun>=0&&GiveGun(gun)){
                newGun=true;unlockedGun=gun;Note("NEW ISSUE   /   "+ShGunName(gun));Sound("bell");
            }else{
                Supply(.24f);ink=Min(6,ink+2);Note("FRESH CARTRIDGES   /   TWO INK");
            }
            TakeIssue(drop,i);
            mail[room]=null;
            Burst(at,gold,22);return true;
        }
        return false;
    }
    void DrawIssue(){
        var d=mail[room];if(d==null)return;
        for(int i=0;i<d.Count;i++){
            int id=i==0?d.first:d.second;
            V spot=d.Spot(i),p=P(spot);
            bool active=(spot-hero).sqrMagnitude<=151*151;
            Color c=id<0?mint:gold;
            Glow(p,135,80,Fade(c,.32f));Ring(p,56,21,2,c);
            for(int j=0;j<3;j++)Ring(p,64,25,3,cream,t+j*2*PI/3,.64f);
            float u=reduced?1:Clamp01((ClearAge-i*.08f)/.46f);
            V at=p-Y*(36+Sin(t*4+i)*6+104*Pow(1-u,2)+14*Sin(u*PI*2)*Sin(u*PI));
            if(u<1){Star(at,13*Sin(u*PI),cream);Ring(p,81*u,35*u,3,Fade(gold,1-u));}
            if(id>=0)Sprite("rack"+id,at,120,0,-.18f);else Envelope(at,73,c);
            if(active)Hint(P(hero)+Y*58,UseKey,id<0?"Take supplies":Book[id].name.Replace('’','\''));
        }
    }
}
