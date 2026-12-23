using UnityEngine;
using V=UnityEngine.Vector2;
using static UnityEngine.Mathf;

public partial class Misprint {
    void FootworkChecks(System.Action<bool,string> check){
        runner=0;NewRun();move=V.zero;fire=lift=printDown=interact=false;
        void Ticks(int n){for(int j=0;j<n;j++)Step();}
        foreach(int r in new[]{1,3,5,8,12,38,42}){
            Enter(r,-1);delay=30;
            hero=street.belts.Length>0?street.belts[0].Center:room==1?V.zero:Y*80;SnapFloor(ref hero,18);
            V initial=hero;Ticks(180);bool anchored=hero==initial;
            clear=true;Ticks(90);
            check(anchored&&hero==initial,street.name+" stationary in combat and after clearing");
        }
        Enter(1,-1);clear=true;
        foreach(var c in street.cover)c.life=0;
        foreach(int id in new[]{6,10,12,16,18,23}){
            Loadout(id);hero=V.zero;aim=X;fire=true;Ticks(65);fire=false;
            check(hero==V.zero&&pack[0].ammo<pack[0].max,"Weapon recoil stays on gun "+id);
        }
        Loadout(0);hero=V.zero;
        foreach(V axis in new[]{X,-Y,(X+Y).normalized}){
            hero=V.zero;move=ScreenDirection(axis);Ticks(40);
            V seen=new V(hero.x,hero.y*.645f);
            check((seen-axis*HeroSpeed*40*dt).magnitude<.1f,"Walk speed at screen heading "+axis);
            V at=hero;move=V.zero;Ticks(2);check(hero==at,"Two tick stop "+axis);
            move=-ScreenDirection(axis);Step();
            check(V.Dot(hero-at,move)>0,"Reverse without coasting "+axis);
            hero=V.zero;move=ScreenDirection(axis);QueueDodge();Ticks(29);bool first=safe;
            move=V.zero;Ticks(2);bool second=roll>=0&&!safe;
            Ticks(29);check(first&&second&&roll<0&&Abs(ViewLength(hero)-215)<.2f,"Dodge distance and vulnerable landing "+axis);
            Ticks(18);
        }
        hero=V.zero;move=X;QueueDodge();Ticks(58);
        move=-Y;QueueDodge();move=X;Ticks(14);
        check(roll>=0&&safe&&rollDir==-Y,"Dodge buffer preserves pressed direction");
        NewRun();Enter(1,-1);delay=30;move=V.zero;
        foreach(var c in street.cover)c.life=0;
        var box=street.cover[0];V saved=box.pos;
        box.pos=V.zero;box.life=38;
        hero=X*162;cam=V.zero;
        var gunner=new Foe{kind='c',pos=-X*173,age=2,r=26,hp=61,max=61};foes.Add(gunner);
        Think(gunner);check(gunner.state==Idle&&!OpenShot(gunner.pos,hero),"A crate blocks sight");
        box.pos=saved;box.life=0;gunner.timer=0;Think(gunner);
        bool signalled=gunner.state==Wind;
        V firingFrom=gunner.pos;float locked=gunner.angle;
        var secondGun=new Foe{kind='c',pos=-X*165+Y*117,age=2,r=26,hp=61,max=61};foes.Add(secondGun);Think(secondGun);
        check(signalled&&secondGun.state==Idle,"First volley owns the warning beat");
        hero=-Y*132;
        for(int i=0;i<90&&shots.Count==0;i++){t+=dt;Think(gunner);}
        check(gunner.pos==firingFrom&&shots.Count==3&&V.Dot(shots[1].vel.normalized,Dir(locked))>.999f,"Committed volley follows its original line");
        Enter(1,0);Hostile(hero,0,280);Strip(hero-X*71,hero+X*71);
        ClearRoom();
        check(shots.Count==0&&streaks.Count==0&&flecks.Count>=10,"Last hostile rounds and floor hazards leave harmless fragments");
        hp=4;hero=V.zero;interact=true;Actions();
        check(views==0&&hp==4,"No remote TV purchase");
        hero=TV;Actions();interact=false;
        check(views==1&&hp==5&&echo!=default,"Explicit TV trade adds one enemy");
        for(int i=1;i<38;i++){
            Enter(i,-1);
            if(TelevisionStreet)check(Allowed(TV,18,false)&&(!HasStop||V.Distance(TV,sideStairs[DistrictID])>277),"TV accessible in "+street.name);
        }
        NewRun();
    }
    int offerFrames,stairFrames;
    void HandlingFilm(){
        rollPressed=pressed=fire=lift=printDown=back=accept=interact=swapPressed=mapTap=false;
        move=V.zero;
        if(frame==0){runner=0;NewRun();Enter(1,0);hp=4;}
        if(!clear){Pilot();if(room==1&&foes.Count==0&&t<.7f)move=-Y;}
        else if(room==1&&ClearAge>.69f){
            bool watch=offer;
            V goal=watch?TV:sideStairs[0];
            aim=(goal-hero).normalized;
            if(watch||t-watchedAt>.75f){
                if(V.Distance(hero,goal)>95){Flow();move=Navigate(goal);}
                else interact=watch?++offerFrames==93:++stairFrames==83;
            }
        }
        pointer=P(hero+aim*322)-Y*29*zoom;
    }
}
