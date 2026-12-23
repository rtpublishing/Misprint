using UnityEngine;
using V=UnityEngine.Vector2;
public partial class Misprint {
    // Short montage. Cut between seeded situations, then use the regular input path.
    void CounterFilm(){
        upTap=downTap=leftTap=rightTap=rollPressed=pressed=back=accept=interact=mapTap=swapPressed=false;
        move=V.zero;fire=lift=printDown=false;
        shNavUntil=shLockUntil=0;
        switch(frame){
            case 0:pointer=new V(52,302);break;
            case 90:accept=true;break;
            case 198:accept=true;break;
            case 279:interact=true;break;
            case 323:rightTap=true;break;
            case 369:back=true;break;
            case 382:mapTap=true;break;
            case 467:rightTap=true;break;
            case 531:mapTap=true;break;
            case 547:Enter(10,0);ink=6;hp=5;OpenShop();break;
            case 599:rightTap=true;break;
            case 641:leftTap=true;break;
            case 661:accept=true;break;
            case 728:ShClose();Enter(13,5);OpenShop();break;
            case 781:rightTap=true;break;
            case 802:accept=true;break;
            case 854:ShClose();Enter(0,10);hero=Y*180;OpenShop();break;
            case 890:rightTap=true;break;
            case 944:accept=true;break;
            case 1008:back=true;break;
            case 1056:downTap=true;break;
            case 1063:accept=true;break;
            case 1151:back=true;break;
            case 1160:case 1172:downTap=true;break;
            case 1180:accept=true;break;
            case 1231:case 1277:case 1315:rightTap=true;break;
            case 1354:back=true;break;
            case 1364:back=true;break;
            case 1372:NewRun();Enter(1,0);hero=cam=V.zero;ClearRoom();hp=4;pack[0].ammo=166;break;
            case 1454:interact=true;break;
            case 1530:Enter(2,1);hero=cam=new V(14,341);break;
            case 1754:hp=1;hurt=0;roll=-1;Hurt(V.zero);break;
        }
        if(frame>=1530&&frame<1754&&state==State.Game){
            if(foes.Count>0)aim=(foes[0].pos-hero).normalized;
            pointer=P(hero+aim*290);fire=frame>1590;
            move=frame<1630?X:-Y;rollPressed=frame==1624;
        }
    }
}

