using UnityEngine;
using V=UnityEngine.Vector2;
using static UnityEngine.Mathf;

public partial class Misprint {
    static readonly V[] atDawn={new V(-385,-61),new V(433,319),new V(-587,262),new V(-546,-151),new V(426,-78),new V(601,225)};
    void Neighbour(int k,V pos,float height){
        float h=height*zoom;
        V p=P(pos);
        Shadow(p,h*.44f,13);
        Glow(p-Y*h*.46f,h,h*.9f,Fade(gold,.16f));
        Sprite("local"+2*k,p-Y*h*.45f,0,h,0,pos.x>0);
        if(reduced)return;
        if(k==0||k==1||k==4)for(int j=0;j<4;j++){
            float u=Repeat(t*.54f+j*.25f,1);
            V q=p+new V((pos.x>0?-1:1)*(.18f+.04f*Sin(6*u+t)),-.72f-u*.39f)*h;
            Oval(q,1+3*u,2+2*u,Fade(cream,.44f*(1-u)));
        }
        if(k==2)Glow(p+new V(.09f,-.24f)*h,29,19,Fade(red,.5f+.3f*Sin(t*9)));
        if(k==3||k==5)for(int j=0;j<2;j++){
            float u=Repeat(t*.46f+.5f*j,1);
            Ring(p-Y*h*.73f,h*(u+.28f),h*(u+.28f),2,Fade(gold,.49f*(1-u)),3.8f,1.68f);
        }
    }
    void StreetObject(V p,Cover prop){
        if(prop.iron){
            Sprite("bastion"+(2*floorNo),p-Y*32*zoom,0,87*zoom,0,false,Hex("d4d5dc"));
            return;
        }
        int cell=prop.can?2:prop.life<=22?1:0;
        float h=(prop.can?91:78)*zoom;
        V center=p-Y*h*.36f;
        if(InRun&&!prop.can)Sprite("bastion"+(2*floorNo+1),center,0,h,0,false,prop.life<23?Hex("ac8e79"):Color.white);
        else Sprite("streetProp"+cell,center,0,h);
        if(prop.can){
            Glow(center-Y*h*.42f,27,24,Fade(red,reduced?.36f:.43f+.14f*Sin(9*t)));
        }else if(prop.life<=22)Oval(p+Y*4*zoom,10*zoom,2*zoom,Fade(night,.55f));
    }
    void StepsAt(V v,bool open,string label,int direction){
        V p=P(v);
        float z=zoom;
        bool shortcut=WorkshopRoom&&direction==1;
        OpenHatch(v,open,shortcut);
        if(!clear||!open||V.Distance(hero,v)<137||!reduced&&(shortcut?RestoreAge:ClearAge)<.33f)return;
        float show=reduced?1:SmoothStep(0,1,Clamp01(((shortcut?RestoreAge:ClearAge)-.33f)*6));
        show*=reduced?1:Clamp01((V.Distance(hero,v)-137)/37);
        V sign=p-Y*(83+13*show)*z;
        float width=Measure(label,17,0)+32;
        Stroke(sign,width,30,Fade(night,show),-.023f);
        Label(label,sign,17,Fade(gold,show),0);
        if(direction!=0)Sprite("dart",sign+X*direction*(width*.5f+8),22,0,direction>0?0:PI,false,gold);
    }
    void Weather(){
        int k=DistrictID;
        float time=t;
        for(int i=0;i<62;i++){
            float s=.48f+.68f*Repeat(i*.618f,1);
            float dx=k==3?-157:k==5?149:k==1?66:15;
            float dy=k==1?36:k==2?-99:k==3?114:k==4?-58:14;
            V p=new V(Repeat(i*i*35.34f-cam.x*zoom*s+time*dx*s+Sin(i+time*1.5f)*23,1380)-50,
                Repeat(i*457.23f-cam.y*zoom*s*.645f+time*dy*s+Sin(time*.9f+i)*14,810)-45);
            if(k==1)RectFill(p,9*s,(2+2*Sin(i+time*4))*s,Fade(i%3==0?cream:accent,.49f),i+time*2);
            if(k==2){if(i%4==0)Glow(p,12,14,Fade(gold,.35f));Line(p,p+new V(2,5)*s,2*s,Fade(accent,.67f));}
            if(k==3){Oval(p,s*2.4f,s*2,Fade(cream,.57f));Line(p,p+new V(8,-6)*s,1,Fade(cream,.18f));}
            if(k==4){float r=(2+i%5)*s;Ring(p,r,r,1,Fade(cyan,.29f));Oval(p-new V(.41f,.45f)*r,1,1,Fade(cream,.68f));}
            if(k==5)Line(p,p+Dir(.3f*Sin(i+time))*9*s,1.6f*s,Fade(gold,.44f));
        }
    }
    void DistrictFloor(){
        if(room==0){for(int j=0;j<6;j++)if((neighbours&(1<<j))!=0)Neighbour(j,atDawn[j],j==4?129:113);}
        if(!InStreet)return;
        int k=DistrictID;
        V origin=P(V.zero);
        if(!clear&&!arena){
            if(k==0&&!power[0])for(int i=0;i<23;i++){
                V v=new V((i*463)%1800-900-52*Cos(t*1.58f),Sin(i*47)*89);
                if(Floor(v,14))Line(P(v),P(v+X*37),1.7f,Fade(cyan,.38f));
            }
            if(k==1){
                V a=P(new V(310*Cos(.58f*t),0)),d=new V(-.34f,.645f)*street.h*zoom;
                Line(a-d,a+d,196*zoom,Fade(gold,.08f));
                for(int i=-4;i<5;i++)Line(a-d+X*22*i*zoom,a+d+X*22*i*zoom,6+i,Fade(cream,.047f));
            }
            if(k==2){
                bool warn=Pulse>5.65f;
                for(int i=-4;i<=4;i++){
                    V v=Y*128*i;
                    if(!OnGround(v))continue;
                    V p=P(v);
                    RectFill(p,304*zoom,32*zoom,Fade(night,.48f));
                    for(int j=-7;j<=7;j++)RectFill(p+X*j*20*zoom,8*zoom,24*zoom,Fade(warn?gold:accent,warn?.78f:.31f),.26f);
                    if(Pulse<.82f||warn)Glow(p,201*zoom,86*zoom,Fade(accent,warn?.24f:.55f*(1-Pulse)));
                }
            }
            if(k==3){
                for(int i=-1;i<=1;i+=2)RectFill(origin+Y*i*49*zoom,street.w*2*zoom,4,Fade(Pulse>3.72f?gold:night,.59f));
                if(Pulse>=4.8f){V p=P(X*CarX);Shadow(p,125,46);Sprite("relic7",p-Y*78*zoom,220*zoom,0,-.06f);}
            }
            if(k==4){
                for(int i=-2;i<=2;i++)RectFill(origin+X*70*i*zoom,84*zoom,street.h*1.27f*zoom,Fade(cyan,.074f));
                for(int i=0;i<34;i++){
                    V p=P(new V(166*Sin(i*53+t*.63f),589-Repeat(i*337+t*132,1190)));
                    Ring(p,4+i%5,4+i%5,1,Fade(cyan,.32f));
                }
            }
            if(k==5){
                for(int i=0;i<3;i++){
                    float r=(330-Repeat(t*94+i*110,330))*zoom;
                    Ring(origin,r,r*.645f,2,Fade(gold,.26f));
                }
                Ring(origin,330*zoom,213*zoom,3,Fade(cream,.59f),-PI/2,PI*2*Pulse/7);
            }
        }
        if(TelevisionStreet)DrawTelevision();
        if(HasStop){
            StepsAt(sideStairs[k],clear,"Side route",0);
            if(clear&&power[k])Neighbour(k,sideStairs[k]+X*(sideStairs[k].x<0?165:-165),143);
        }
        if(!Detour)return;
        StepsAt(WestExit,clear,"Back",-1);
        StepsAt(EastExit,clear&&(!WorkshopRoom||power[k]),WorkshopRoom?(InRun?"Return":"Shortcut"):rooms[room+1].name,1);
        if(!WorkshopRoom||!clear)return;
        for(int i=0;i<2;i++){
            V v=Machine(i),p=P(v);
            bool on=(lit[k]&(1<<i))!=0;
            string key=i==0?(k==4?"local8":k==3?"relic6":"relic"+(k*2+1)):"local"+(k*2+1);
            Beacon(v,2*k+1,on,149,key);
            if(power[k]&&i==1){
                float arrive=reduced?1:SmoothStep(0,1,Clamp01(RestoreAge/.54f));
                if(arrive>.01f)Neighbour(k,v-X*(83+92*arrive)-Y*(Sin(arrive*PI)*24),151*arrive);
            }
            if(!on&&(k==3||k==5)){
                float u=k==3?tune/.52f:Repeat(t*.5f,1);
                Ring(p,103*zoom,63*zoom,4,Fade(cream,.45f));
                if(k==3&&CloseTo(v))Ring(p,103*zoom,63*zoom,5,gold,-PI/2,2*PI*u);
                if(k==5){
                    Ring(p,103*zoom,63*zoom,7,gold,-PI*.49f,PI*.98f);
                    Oval(p+new V(103*Cos(u*PI*2),63*Sin(u*PI*2))*zoom,8,8,Beat?gold:cream);
                }
            }
            if(power[k])for(int j=0;j<14;j++){
                V q=V.Lerp(v,EastExit,Repeat((float)j/14+(reduced?0:t*.24f),1));
                Oval(P(q),3,2,gold);
            }
        }
    }
    void Beacon(V v,int id,bool on,float height,string picture=null){
        V p=P(v);float z=zoom,h=height*z;
        Color c=on?gold:accent;
        Shadow(p,height*.52f,21);
        Glow(p-Y*h*.54f,h*1.2f,h,Fade(c,on?.54f:.28f));
        for(int i=0;i<2;i++)Ring(p,(82+i*8)*z,(45+i*5)*z,2.5f,Fade(c,i==0?.79f:.46f));
        Sprite(picture??("relic"+id),p-Y*h*.4f,0,h);
        if(on)Star(p-Y*h,9,cream);
        else if(!CloseTo(v))Star(p-Y*h-Y*(12+(reduced?0:Sin(t*4)*6)),7,c);
    }
    void Guide(V v,int id){
        V p=P(v);
        if(p.x>42&&p.y>97&&p.x<1238&&p.y<645)return;
        V dir=p-mid;
        V q=mid+dir/Max(Abs(dir.x)/581,Abs(dir.y)/262);
        Oval(q,25,25,Fade(night,.81f));Ring(q,24,24,2,gold);
        if(id<0)Sprite("streetProp4",q,37,0);else Sprite("relic"+id,q,36,0);
        V a=dir.normalized,b=new V(-a.y,a.x);
        Tri(q+a*37,q+a*25+b*7,q+a*25-b*7,gold);
    }
    bool DistrictPrompt(){
        if(!InStreet)return false;
        int k=DistrictID;
        if((Detour||HasStop&&!InRun)&&t<3.65f&&!arena&&postTime<0){
            ShadowText(Detour?street.name:quarters[k],new V(640,54),36,cream,2);
        }
        if(!clear)return false;
        V pos=P(hero)+Y*64;
        if(HasStop){
            if(CloseTo(sideStairs[k])){Hint(pos,UseKey,"Side route to "+rooms[38+k*2].name);return true;}
        }
        if(!Detour)return false;
        if(!FloorMap){
        V nav=new V(usingTouch?1149:1209,53);
        Line(nav-X*29,nav-X*10,3,cream);
        Oval(nav-X*28,4,4,cream);
        if(!WorkshopRoom||power[k]){Line(nav+X*10,nav+X*29,3,gold);Oval(nav+X*28,5,5,gold);}
        else for(int j=0;j<2;j++){V m=nav+Y*(j==0?-25:25);Oval(m,6,6,(lit[k]&(1<<j))==0?accent:gold);}
        }
        Guide(WestExit,-1);
        if(!WorkshopRoom||power[k])Guide(EastExit,-1);
        if(CloseTo(WestExit))Hint(pos,UseKey,"Return to "+rooms[WorkshopRoom?room-1:junction[k]].name);
        else if(CloseTo(EastExit)&&(!WorkshopRoom||power[k]))Hint(pos,UseKey,(WorkshopRoom?(InRun?"Return to ":"Shortcut to "):"Enter ")+rooms[WorkshopRoom?(InRun?junction[k]:outlet[k]):room+1].name);
        else if(WorkshopRoom&&!power[k]){
            if(postTime<=0)ShadowText(tasks[k],new V(640,640),20,cream);
            if(k==4&&lit[k]==1)Ring(P(hero),41,26,4,gold,-PI/2,2*PI*Clamp01((deadline-t)/5.5f));
            for(int i=0;i<2;i++){
                if((lit[k]&(1<<i))!=0||k==4&&i==1&&lit[k]==0)continue;
                V v=Machine(i);
                Guide(v,k*2+1);
                if(!CloseTo(v))continue;
                string key=k==1?(pad?"A":usingTouch?"Roll":"Space"):k==2&&pack[slot].ammo>0?(pad?"RS":usingTouch?"Aim":"Fire"):k==3?(pad?"LT":usingTouch?"Catch":"Q"):UseKey;
                string task=k==0?"Prime":k==1?"Through the bloom":k==2?"Light kiln":k==3?"Hold to tune":k==4?(i==0?"Take order":"Serve"):Beat?"Tune":"Wait for gold";
                Hint(pos,key,task);
            }
        }
        return true;
    }
    void DistrictMap(){
        int k=DistrictID;
        Stroke(new V(1172,62),187,59,night,-.055f);BackLink();
        Label(quarters[k],new V(640,106),64,letterInk,2);
        for(int i=0;i<4;i++){
            int id=i==0?junction[k]:i==3?outlet[k]:37+k*2+i;
            V p=new V(207+i*289,307+Sin(i*3.72f)*42);
            if(i<3)Pencil(p+X*93,new V(p.x+196,307+Sin((i+1)*3.72f)*42),i==2&&!power[k]?Fade(letterInk,.35f):rust,5);
            if(room==id)Ring(p,99,92,4,rust);
            if(i==0||i==3)Sprite(i==0?"corner"+2*k:"local"+2*k,p,0,132,0,i==3);
            else Sprite("relic"+(k*2+i-1),p,0,142);
            Stroke(p+Y*124,229,44,room==id?rust:stock);
            Label(rooms[id].name,p+Y*124,25,room==id?cream:letterInk,0);
        }
        Label(power[k]?serviceNames[k]:tasks[k],new V(640,553),31,letterInk,0);
        for(int i=0;i<2;i++)Oval(new V(617+i*46,608),11,11,(lit[k]&(1<<i))!=0?rust:letterInk);
    }
}
