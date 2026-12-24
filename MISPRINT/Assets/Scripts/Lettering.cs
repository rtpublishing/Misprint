using UnityEngine;
using V=UnityEngine.Vector2;
using static UnityEngine.Mathf;
public partial class Misprint {
    static readonly string[] patternNotes={
        "Every sixth shot punches through",
        "Kills forward the letter once",
        "Up close, kills launch the body",
        "Three-shot burst",
        "Hits harder after each bounce",
        "Twin spikes halt a rush",
        "Kills leave boiling coffee",
        "Pierces a line of enemies",
        "Kills on return clear a path",
        "Widening shock wave",
        "Speeds up as you fire",
        "Two crossing streams",
        "Proximity mines",
        "Arcs between enemies",
        "Sticky kills wipe nearby shots",
        "Converging iron filings",
        "Splits into a fan",
        "Ricochets between targets",
        "Close-range flame",
        "Electric fence",
        "Orbits before flying out",
        "Kills throw a second party",
        "Three passing blades",
        "A starburst on impact"
    };
    int rackPick;
    V menuPointer;
    bool studioPage;
    int lesson=2;
    float demoStart;
    Texture2D backRoom,survey,shutter,perch,lives;
    void Painting(ref Texture2D image,string key,float focus=0){
        if(!image)image=Resources.Load<Texture2D>("Streets/"+key);
        InitPaving();backdrop.mainTexture=image;
        float extra=reduced?0:Pow(Clamp01(1-sceneTime*5),3)*focus;
        StreetPlate(V.zero,640+extra,360+extra*.5625f);
    }
    Color stock=>Hex("f1e1bd");
    Color letterInk=>Hex("181829");
    Color rust=>Hex("ad2636");
    void MenuLine(int i,V p,string label){
        bool on=i==choice;
        if(on){
            Sprite("dart",p-X*(117+(reduced?0:3*Sin(clockTime*5))),38,0,-.07f,false,Hex("edba78"));
            Sprite("flourish",p+Y*25,185,13,0,false,Hex("ba533d"));
        }
        ShadowText(label,p,on?46:38,on?Hex("f2bc78"):stock,2);
    }
    void Preferences(){
        for(int i=0;i<2;i++){
            V p=new V(966+i*182,672);
            if(!usingTouch)Keycap(i==0?"M":"V",p-X*57,34);
            ShadowText(i==0?(muted?"Sound off":"Sound on"):(reduced?"Motion low":"Motion full"),p+X*17,17,!pad&&Inside(p,161,51)?gold:cream);
        }
    }
    void BackLink(){
        V p=new V(1149,63);
        if(!usingTouch)Keycap(pad?"B":"Esc",p,55);
        ShadowText("Back",p+X*61,20,!pad&&Inside(p+X*30,125,48)?gold:cream);
    }
    static readonly string[] lessons={"Move","Fire","Roll","Use","Swap","Catch","Print","Wipe","Route","Pause"};
    static readonly string[] keysKb={"WASD","Mouse 1","Space","F","R","Q","E","Q + E","Tab","Esc"};
    static readonly string[] keysPad={"L stick","R stick","A","X","RB","LT","RT","LT + RT","Y","Start"};
    static readonly string[] keysTouch={"Drag left","Drag right","Roll","Use","Swap","Lift","Print","Lift + Print","Map","II"};
    int LessonAt(V p)=>Abs(p.x-933)<289&&p.y>=102&&p.y<582?(int)((p.y-102)/48):-1;
    void HelpPage(){
        Painting(ref backRoom,"BackRoom",16);
        var keys=usingTouch?keysTouch:pad?keysPad:keysKb;
        for(int i=0;i<10;i++){
            V a=new V(918,126+i*48);
            if(lesson==i)Sprite("dart",a-X*222,30,0,0,false,gold);
            Keycap(keys[i],a-X*126,Max(57,Measure(keys[i],17,0)+25));
            ShadowText(lessons[i].ToUpperInvariant(),a+X*22,32,lesson==i?gold:cream,2,-1);
        }
        BackLink();
        if(!usingTouch&&!pad){Keycap("G",new V(844,669));ShadowText("Gun rack",new V(930,669),19,cream);}
        float u=reduced?.45f:Repeat((clockTime-demoStart)*.52f,1);
        V foot=new V(246,396);
        float jump=Clamp01((u-.24f)*2.78f);
        bool rolling=lesson==2&&jump>0&&jump<1;
        if(lesson==0)foot+=X*(88-95*Cos(u*2*PI));
        if(lesson==2)foot+=X*192*jump;
        if(lesson==3)foot+=X*105*SmoothStep(0,1,Clamp01(u*2));
        Oval(foot,43,10,Fade(soot,.86f));
        if(rolling){
            int frame=Clamp((int)(jump*6),0,5);
            Sprite("hare"+(frame==0||frame==5?4:frame==1?5:frame==4?7:6),foot-Y*(40+33*Sin(PI*jump)),0,83);
            Ring(foot,48,10,2,cyan);
        }else{
            int pose=lesson==0||lesson==3&&u<.5f?1+(int)(u*18)%8:0;
            Sprite("hare"+(pose==0?8:pose%4),foot-Y*57,0,121);
        }
        V hand=foot+new V(42,-39);
        if(lesson==0)Line(new V(212,417),new V(450,417),2,stock);
        if(lesson==1||lesson==4){
            int id=lesson==4&&u>.5f?2:0;
            Sprite("rack"+id,hand,85,0);
            for(int j=0;j<3;j++){
                V z=hand+X*(41+212*Repeat(u*2+j/3f,1))+Y*(id==2?(j-1)*27:0);
                Line(z-X*24,z,4,gold);Oval(z,5,5,cream);
            }
        }
        if(lesson==2){
            for(int j=-1;j<=1;j++){
                if(u<.42f){
                    V z=new V(526-u*404,353+j*u*98);Oval(z,12,12,red);Oval(z,6,6,cream);
                }else{
                    V dir=Dir(j*.34f),z=hand+dir*(29+Max(0,u-.61f)*313);
                    Line(z-dir*15,z,6,cyan);Oval(z,5,5,cream);
                }
            }
        }
        if(lesson==5){
            float d=Min(u,.54f);
            V z=new V(526-d*364,353);
            Ring(hand,82,73,3,cyan,-1.05f,2.1f);
            if(u<.54f){Oval(z,13,13,red);Oval(z,7,7,cream);}
            else Sprite("bead1",z-Y*(u-.54f)*121,33,0);
        }
        if(lesson==3){Sprite("coat2",new V(452,335),0,133);if(u>.47f)Sprite("pulse1",new V(386,258),52,0);}
        if(lesson==6)for(int i=-2;i<=2;i++){
            V q=hand+Dir(i*.18f)*(39+177*Repeat(u*2,1));Line(q-X*19,q,7,red);Oval(q,4,4,gold);
        }
        if(lesson==7){
            for(int j=0;j<6;j++)if(u<.54f)Oval(hand+Dir(-.84f+j*.33f)*132,9,9,red);
            if(u<.78f)Ring(hand,231*u,155*u,5,cyan,-.92f,1.84f);
        }
        if(lesson==8)for(int j=0;j<3;j++){
            V q=new V(362+69*j,371-j*36);
            if(j>0)Line(q-new V(69,-36),q,3,cream);
            Oval(q,8,8,u*3>j?gold:cream);
        }
        if(lesson==9)for(int i=0;i<2;i++)RectFill(new V(404+31*i,341),21,70,stock);
        ShadowText(lessons[lesson].ToUpperInvariant(),new V(355,239),43,gold,2);
        ShadowText(lesson==2?"Roll through one bullet. Fire the whole volley.":lesson==7?"Full charge":lesson==5?"Shots into ink":lesson==6?"Volley or bridge":keys[lesson],new V(352,527),lesson==2?20:23,cream);
    }
    int RackAt(V p){
        int x=FloorToInt((p.x-632)/155),y=FloorToInt((p.y-94)/81);
        return x>=0&&x<4&&y>=0&&y<6?x+y*4:-1;
    }
    readonly Round rackRound=new Round();
    void RackPage(){
        Boot();
        Painting(ref backRoom,"BackRoom",16);
        BackLink();
        int id=rackPick;
        var spec=Book[id];
        Color tone=Hex(spec.hex);
        float beat=reduced?.43f:Repeat((clockTime-demoStart)/Max(.63f,spec.gap+ .36f),1);
        for(int j=0;j<24;j++){
            V q=new V(709+155*(j%4),134+81*(j/4));
            bool on=j==id;
            for(int i=-1;i<=1;i+=2)RectFill(q+new V(i*27,12),7,19,Hex("bd895e"));
            if(on){
                Glow(q,111,72,Fade(gold,.4f));
                Sprite("flourish",q+Y*36,112,12,-.06f,false,gold);
                q-=Y*6;
            }
            Sprite("rack"+j,q+new V(2,5),on?133:109,0,-.07f,false,Fade(soot,.87f));
            Sprite("rack"+j,q,on?133:109,0,-.07f);
            if(InRun&&prior!=State.Title&&(foundArms&(1<<j))!=0&&ShOwned(j)<0)Sprite("safe4",q+new V(57,-25),19,0);
            if(prior!=State.Title&&ShOwned(j)>=0)Star(q+new V(57,-25),11,gold);
        }
        V center=new V(351,324);
        ShadowText(spec.name.Replace('’','\'').ToUpperInvariant(),center-Y*96,42,cream,2);
        Sprite("rack"+id,center-X*(92+12*Max(0,1-beat*6)),181,0,-.04f);
        V start=center-X*12;
        if(beat<.16f)Star(start,24*(1-beat*6),gold);
        int count=id==2?9:id==3||id==16||id==22?3:id==5||id==11||id==19?2:id==15||id==18?7:id==21?12:1;
        for(int j=0;j<count;j++){
            float k=j-(count-1)*.5f;
            float f=id==3?Clamp01(beat*1.55f-j*.24f):id==2?beat*(1-.052f*Abs(k)):beat;
            V q=start+X*(182*f);
            if(id==1||id==8)q-=Y*Sin(f*PI)*39;
            if(id==8)q.x=start.x+Sin(f*PI)*182;
            if(id==4||id==17)q+=Y*(PingPong(f*4+1,2)-1)*60;
            if(id==9)q-=X*23*f;
            if(id==11)q+=Y*k*64*Sin(f*PI*3);
            else if(id==21||id==20)q=start+X*84+Dir(f*5+j*PI/6)*67*f;
            else q+=Y*k*(id==15?18*(1-f):id==16?Max(0,f-.5f)*76:id==19?42:id==5?15:id==22?27:14*f);
            if(id==13||id==7||id==19)Line(start,q,3,tone);
            if(id==12||id==14)q.y+=f*54;
            if(id==12)q.x=start.x+94*f;
            if(id==10)q.x=start.x+182*f*f;
            if(id==6||id==23){
                if(f>.74f){Star(q,(f-.74f)*134,tone);continue;}
            }
            // Preview the live projectile art, including the alarm round.
            rackRound.id=id;rackRound.age=f*.52f;rackRound.radius=id==9?25+43*f:spec.radius;
            rackRound.side=id==0?1:j;rackRound.child=id==16&&f>.51f;
            pen=q;yaw=Angle(q-start);inkScale=id==2?.65f:id==21?.73f:1;
            if(id==12||id==14)DrawLiveMine(rackRound,tone,inkTrim[id]);
            else DrawHead(rackRound,tone,inkTrim[id]);
        }
        ShadowText(patternNotes[id],center+Y*99,20,tone);
        ShadowText(spec.ammo+" rounds     "+(1/spec.gap).ToString("0.0")+" / sec",center+Y*205,19,stock);
        if(prior==State.Title){
            V q=new V(351,611);
            Stroke(q,264,50,soot,-.03f);
            ShadowText(usingTouch?"Tap to try":pad?"A    Try gun":"Enter    Try gun",q,24,gold);
        }
        if(prior!=State.Title&&ShOwned(id)>=0)ShadowText(ShOwned(id)==slot?"In hand":usingTouch?"Tap preview to equip":pad?"A    Equip":"Enter    Equip",new V(933,670),23,gold);
    }
    // Routes follow the actual door graph, including shortcuts and the plate gate.
    static readonly V[] stops={
        new V(625,531),new V(595,436),new V(335,449),new V(872,439),new V(639,333),
        new V(368,343),new V(930,337),new V(681,252),new V(555,195),new V(663,128),
        new V(903,546),new V(364,534),new V(132,415),new V(155,302),new V(1148,430),
        new V(1108,264),new V(153,523),new V(1127,533),new V(339,199),new V(695,627),
        new V(423,226),new V(272,205),new V(108,233),new V(398,339),new V(233,330),new V(127,421),
        new V(823,222),new V(978,236),new V(1146,243),new V(862,348),new V(1015,375),new V(1160,435),
        new V(640,347),new V(497,440),new V(475,536),new V(783,442),new V(809,554),new V(660,608)
    };
    V Station(int id)=>studioPage&&id==19?new V(636,150):stops[id];
    bool Mapped(int i)=>studioPage?i>=19:i<=19&&(i<16||i==room||i==19||peeled[i]);
    int pointed=-1,destination=-1;
    int NextHop(){
        if(InRun)return RouteHint();
        if(Detour)return -1;
        bool page=studioPage;
        int old=pointed;
        studioPage=room>19||room==19&&(destination>=20||destination<0&&plates==0);
        pointed=destination;
        if(pointed>=0&&!Mapped(pointed))pointed=19;
        if(room==19&&!studioPage&&pointed<0)pointed=0;
        int j=TraceRoute();
        studioPage=page;pointed=old;
        if(j<0||j==room||prevStop[room]!=room)return -1;
        while(prevStop[j]!=room){if(prevStop[j]<0||prevStop[j]==j)return -1;j=prevStop[j];}
        return j;
    }
    int[] prevStop=new int[38],pendingStop=new int[38];
    int TraceRoute(){
        int root=Mapped(room)?room:19,end=1,best=-1;
        for(int i=0;i<38;i++)prevStop[i]=-1;
        pendingStop[0]=prevStop[root]=root;
        for(int k=0;k<end;k++){
            int j=pendingStop[k];
            bool prize=studioPage?(j==25||j==31||j==37)&&!won[j]:plates==0?(j==5||j==6):j==9;
            if(best==-1&&prize)best=j;
            foreach(var door in rooms[j].doors){
                int next=door.to;
                if(!Mapped(next)||prevStop[next]!=-1||next==7&&plates==0)continue;
                prevStop[next]=j;pendingStop[end++]=next;
            }
        }
        return pointed>=0&&Mapped(pointed)&&prevStop[pointed]!=-1?pointed:best;
    }
    void Pencil(V a,V b,Color c,float width){
        V dir=b-a,normal=new V(dir.y,-dir.x).normalized;
        V last=a;
        for(int k=1;k<=8;k++){
            V p=V.Lerp(a,b,k/8f)+normal*(k==8?0:Sin(a.x*.029f+k*.71f)*3);
            Line(last,p,width,c);last=p;
        }
    }
    void MapPage(){
        if(InRun){JourneyMap();return;}
        Painting(ref survey,"Survey",9);
        if(Detour){DistrictMap();return;}
        if(!usingTouch){Keycap(pad?"<":"A",new V(387,62));Keycap(pad?">":"D",new V(893,62));}
        for(int j=0;j<2;j++){
            V p=new V(530+220*j,62);
            bool on=studioPage==(j==1);
            Stroke(p,217,57,on?letterInk:stock,j==0?-.018f:.017f);
            Label(j==0?"CITY":"STUDIO ROW",p,33,on?cream:letterInk,2);
        }
        Stroke(new V(1172,62),187,59,night,-.055f);BackLink();
        int target=TraceRoute();
        for(int i=0;i<38;i++)if(Mapped(i))foreach(var road in rooms[i].doors)if(road.to>i&&Mapped(road.to)){
            V a=Station(i),b=Station(road.to);
            Pencil(a,b,stock,11);Pencil(a,b,won[i]&&won[road.to]?Hex("106361"):Fade(letterInk,.72f),4);
        }
        for(int j=target;j>=0&&prevStop[j]!=j;j=prevStop[j]){
            V a=Station(prevStop[j]),b=Station(j);
            Pencil(a,b,rust,7);
            float u=reduced?.55f:Repeat(clockTime*.6f,1);
            V q=V.Lerp(a,b,u);
            Oval(q,6,6,rust);Oval(q,3,3,gold);
        }
        if(!studioPage&&plates==0){
            V lockAt=new V(660,305);Ring(lockAt-Y*5,7,11,4,letterInk);
            RectFill(lockAt+Y*5,23,17,rust);
            Stroke(lockAt-X*56,90,28,stock,-.02f);Label("Plate",lockAt-X*26,17,rust,0,1);
        }
        for(int i=0;i<38;i++)if(Mapped(i)){
            V p=Station(i);
            bool here=i==room, boss=i==7||i==9||i==25||i==31||i==37;
            bool prize=i==5||i==6||i>=25&&boss;
            Color c=here||i==target?rust:won[i]?Hex("135e58"):letterInk;
            if(here||i==target||pointed==i){
                Ring(p,22,19,3,rust,.1f,6.8f);Ring(p+X*3,24,17,2,rust,-1.7f,3.9f);
            }
            Oval(p,14,14,c);Oval(p,10,10,prize?gold:stock);
            if(boss)Star(p,10,rust,.65f);
            else if(won[i]){Line(p-X*6,p+Y*5,3,c);Line(p+Y*5,p+new V(7,-6),3,c);}
            else if(prize)RectFill(p,11,13,rust,.14f);
            if(here){Line(p,p+new V(-13,-28),4,letterInk);Oval(p+new V(-14,-29),12,12,letterInk);Oval(p+new V(-14,-31),10,10,red);Oval(p+new V(-18,-34),3,3,cream);}
            if(i==junction[rooms[i].world]&&seen[i]){
                V marker=p+new V(31,-18);
                Oval(marker,16,16,power[rooms[i].world]?gold:stock);
                Sprite("relic"+(rooms[i].world*2+1),marker,29,0);
            }
            V q=p+Y*29;
            float w=Measure(rooms[i].name,19,0);
            Stroke(q,w*1.27f+30,34,here?rust:stock,.015f*Sin(i));
            Label(rooms[i].name,q,19,here?cream:c,0);
        }
        V info=new V(171,134);
        if(!studioPage){
            Stroke(info,204,76,letterInk,-.03f);
            Label("PLATES",info-X*28,27,cream,2);
            for(int i=0;i<2;i++){
                V q=info+X*(26+27*i);
                RectFill(q,20,26,cream,.08f);RectFill(q,15,21,(plates&(1<<i))!=0?gold:letterInk,.08f);
            }
        }
    }
}
