using UnityEngine;
using V=UnityEngine.Vector2;
using static UnityEngine.Mathf;

public partial class Misprint {
    void StageLight(){
        V origin=P(V.zero);float z=zoom;
        if(floorNo==1){
            for(int j=-1;j<=1;j++){
                V c=origin+X*j*618*z;
                for(int k=-11;k<=11;k++)RectFill(c+Y*55*k*z,241*z,16*z,Fade(soot,.52f));
                for(int k=-1;k<=1;k+=2){
                    V l=c+X*k*83*z;
                    RectFill(l,15*z,1218*z,Fade(soot,.81f));
                    RectFill(l-X*4*z,3*z,1218*z,Fade(stock,.48f));
                }
            }
        }
        if(clear||giant==null)return;
        Color glow=floorNo==0?Hex("fb9545"):floorNo==1?Hex("ffb92d"):floorNo==2?Hex("8ccaff"):floorNo==3?Hex("d34b24"):floorNo==4?Hex("c893f3"):Hex("ff5725");
        V at=P(giant.pos);
        float f=reduced?0:Cos(t*1.45f+floorNo);
        Glow(at,543*z,429*z,Fade(glow,.11f+.03f*f));
        if(floorNo==2||floorNo==4){
            for(int j=-1;j<=1;j+=2){
                V a=origin+new V(799*j,-729)*z,b=at+X*132*j*z;
                V v=(b-a).normalized,n=new V(v.y,-v.x);
                Tri(a,b+n*143*z,b-n*143*z,Fade(glow,.078f));Glow(b,231*z,97*z,Fade(glow,.19f));
            }
        }
        if(reduced)return;
        if(scars>0){
            float phase=scars==1?.45f:.92f;
            Sprite("shade",mid,1540,875,0,false,Fade(scars==1?glow:Hex("e9270c"),phase*(.36f+.11f*Sin(5*t))));
            for(int i=0;i<32;i++){
                float u=Repeat(i*.61f+t*.7f,1);
                V p=P(giant.pos)+new V((i*113)%432-216+Sin(u*7+i)*18,111-u*512)*z;
                Line(p,p+Y*7*z,1.7f,Fade(glow,phase*Sin(u*PI)));
            }
        }
    }
    // Registration points are relative to the feet, measured on each right-facing cel.
    static readonly V[] hareWrist={new V(5,65),new V(9,69),new V(4,64),new V(11,68),V.zero,V.zero,V.zero,V.zero,new V(18,66),new V(9,66),new V(21,78),new V(2,70)};
    static readonly V[] coatWrist={new V(8,64),new V(12,67),new V(5,64),new V(14,67),new V(12,66),new V(8,69),new V(13,67),new V(10,68)};
    void DrawCourier(V p,float z,float tilt){
        bool rolling=roll>=0,moving=move.sqrMagnitude>.04f;
        bool flip=rolling?rollDir.x<0:aim.x<0;
        int stride=FloorToInt(walk*.64f)%4;
        if(V.Dot(move,aim)<0)stride=3-stride;
        int pose=moving?stride:hurtFlash>.08f?11:muzzle>.48f?10:fire?9:8;
        float hop=reduced?0:moving?Abs(Sin(walk*1.007f))*6:Sin(t*3.6f)*1.4f;
        float h=runner==0?129:121,angle=0;
        if(rolling){
            float u=Clamp01(roll/rollLength);
            pose=u<.108f?4:u<.31f?5:u<.63f?6:u<.79f?7:4;
            h=pose==4?77:pose==5?63:pose==6?81:78;
            hop=safe?Sin(roll*PI/AirTime)*34:0;
            if(pose==6&&!reduced)angle=(flip?-1:1)*(u-.47f)*13.3f;
            else if(pose==5)angle=-.21f*(flip?-1:1);
        }
        int cel=runner==0?pose:rolling?(pose==6?(runner==1?9:11):(runner==1?8:10)):(runner-1)*4+(moving?stride%2:fire&&muzzle>.4f?3:2);
        string key=(runner==0?"hare":"coat")+cel;
        V center=p-Y*z*(h*.5f-5+hop)+X*z*(flip?1:-1)*(rolling?1:9);
        V wrist=rolling?V.zero:runner==0?hareWrist[cel]:coatWrist[cel];
        V hand=p+new V((flip?-1:1)*wrist.x,-wrist.y-hop)*z;
        CastInk(key,hero,p,0,h*z,flip);
        if(rolling&&!reduced){
            V back=p-P(hero-rollDir*48);
            for(int j=1;j<=3;j++){
                V a=center+Y*(h*z*.24f*(j-2))-back*.52f;
                Line(a,a-back*(.9f+.4f*j),1.5f,Fade(safe?cyan:gold,.33f));
            }
        }
        if(safe){Glow(p,66*z,15*z,Fade(cyan,.49f));Keyline(key,center,0,h*z,angle,flip,cyan,1.8f*z);}
        else if(!rolling){
            Glow(center,83*z,103*z,Fade(soot,.72f));
            Sprite("mask"+key,center+new V(1,3)*z,0,h*z,angle,flip,Fade(soot,.83f));
            Sprite("mask"+key,center-new V(1.6f,1.7f)*z,0,h*z,angle,flip,Fade(Hex("ffd09a"),.69f));
        }
        Sprite(key,center,0,h*z,angle,flip,hurt>.15f&&Sin(t*39)<-.28f?Fade(Color.white,.58f):Color.white);
        if(!rolling)DrawGun(hand,tilt);
        if(!reduced&&moving&&roll<0&&t-dustTime>.13f){
            dustTime=t;
            var dust=NewFleck(hero-move*19,Fade(cream,.35f),4,.17f,0);dust.vel=-move*49;dust.vz=85;
        }
        if(!clear||rolling){
            Oval(p,6,5,night);Oval(p,3.6f,3,safe?cyan:rolling?red:cream);
            if(!rolling&&rollCool>0){
                Ring(p,28*z,9*z,3.6f,night,0,PI);
                Ring(p,28*z,9*z,1.9f,cream,0,PI*(1-Clamp01(rollCool/Recovery)));
            }
        }
    }
    void JudgeIntro(){
        float q=sceneTime;
        float a=Clamp01(q*3)*Clamp01((3.12f-q)*3.2f);
        if(a<=0)return;
        V c=mid+X*(reduced?0:60*(1-a));
        RectFill(mid,1280,720,Fade(soot,.88f*a));
        Glow(c+X*210,487,508,Fade(Hex("aa3820"),.55f*a));
        Sprite(BossPlate(q<1.61f?0:2),c+new V(209,10),0,675+q*16,0,true,Fade(Color.white,a));
        V sign=c+new V(-302,61);
        Glow(sign,444,150,Fade(soot,a));
        Label(Region+"    "+LegNow.name.ToUpperInvariant(),sign-Y*67,22,Fade(gold,a),1);
        Line(sign-X*155-Y*39,sign+X*155-Y*39,1,Fade(gold,a));
        string title=Judge.ToUpperInvariant();
        Label(title,sign+Y*19,Min(88,532/Measure(title,1,2)),Fade(cream,a),2);
        Sprite("flourish",sign+Y*77,221,19,0,false,Fade(gold,a));
    }
    void DrawJudgeBar(){
        V c=new V(640,57);
        float life=Clamp01(giant.hp/giant.max);
        float width=554;
        Sprite("brass",c-Y*11,727,0);
        Glow(c-Y*21,523,72,Fade(soot,.91f));
        RectFill(c,width,13,Hex("270e11"));
        float prev=Clamp01(trailHP);
        if(prev>0)RectFill(c-X*width*.5f*(1-prev),prev*width,13,Hex("d4a164"));
        if(life>0){
            V end=c-X*width*.5f*(1-life);
            RectFill(end,width*life,13,Hex("a51f21"));
            RectFill(end-Y*3,width*life,4,Hex("e24634"));
            RectFill(end-Y*5,width*life,1,Hex("ffca74"));
            if(giant.flash>0)Glow(end+X*(width*life*.5f),15,18,Fade(cream,giant.flash*6));
        }
        for(int i=0;i<2;i++){
            V p=c+X*width*(i==0?-.2f:.17f);
            RectFill(p,3,14,night);RectFill(p-Y*9,8,8,night,.785f);RectFill(p-Y*9,5,5,gold,.785f);
        }
        ShadowText(Judge.ToUpperInvariant(),c-Y*29,24,cream,2);
    }
    void JourneyDoor(Gate d,bool lettering=false){
        bool shut=Locked(d),prize=d.to==LegNow.vault,warden=d.to==LegNow.boss;
        bool forward=d.dir.y<0;
        V p=P(d.pos),dir=d.dir;
        bool on=p.x>44&&p.x<1236&&p.y>69&&p.y<666;
        float z=zoom;
        Color lamp=shut?red:won[d.to]&&!prize?mint:gold;
        float age=ClearAge-(arena&&forward?.60f:0);
        float u=shut?0:reduced?1:SmoothStep(0,1,Clamp01(age/.62f));
        if(!lettering&&p.x>-97&&p.x<1377&&p.y>-16&&p.y<899){
            float solid=.31f+.69f*Clamp01((V.Distance(hero,d.pos)-76)/112);
            Shadow(p,96,23);
            float h=(warden?206:173)*z;
            V at=p-Y*h*.4f;
            if(u>0){
                Sprite(warden?"safe8":"safe7",at,0,h,0,false,Fade(Color.white,solid));
                Color light=warden?Hex("eb5c30"):Hex("ffb652");
                V sill=p+Y*h*.065f;
                Glow(sill,h*.8f,h*.26f,Fade(light,.53f*u));
                Glow(at,h*.52f,h*.6f,Fade(light,.26f*u));
                if(!reduced)for(int i=0;i<8;i++){
                    float v=Repeat(.44f*t+i*.39f,1);
                    V fleck=sill+new V(.29f*Sin(i*6.67f+v*.67f),-.48f*v)*h;
                    Oval(fleck,1.3f*z,1.9f*z,Fade(cream,u*Sin(PI*v)*.77f));
                }
            }
            // The grille slides apart, clearing the lit threshold.
            if(u<1){
                var gate=stamps["safe6"];
                float gateWidth=h*gate.w/gate.h,half=gateWidth*.5f*(1-u);
                for(int i=0;i<2;i++){
                    float sign=i*2-1;
                    var leaf=doorHalf[i];
                    leaf.uv0=new V(Lerp(gate.uv0.x,gate.uv1.x,i==0?0:.5f+.5f*u),gate.uv0.y);
                    leaf.uv1=new V(Lerp(gate.uv0.x,gate.uv1.x,i==0?.5f-.5f*u:1),gate.uv1.y);
                    Quad(leaf,at+X*sign*(gateWidth-half)*.5f,half,h,0,false,Fade(Hex("b79e91"),solid*(1-u*u)));
                }
            }
        }
        if(!lettering||!clear||shut||u<.45f)return;
        string name=prize?"Projection room":warden?Judge:arena&&forward?book.floors[Min(5,floorNo+1)].name:rooms[d.to].name;
        if(room==0&&forward)name="I    "+LegNow.name;
        if(Treasure&&!forward&&!won[d.to])name="Shield  +  1 sun";
        if(room==0&&d.to==10)name="Gun shop";
        if(room==0&&d.to==11)name="Arcade";
        if(!on&&won[d.to]&&!prize&&!forward)return;
        V tag=p-Y*(on?138*z:0);
        if(!on){
            V delta=p-mid;
            tag=mid+delta/Max(1,Max(Abs(delta.x)/524,Abs(delta.y)/249));
        }
        float size=18;
        float w=Measure(name,size,0)+42;
        tag.x=Clamp(tag.x,w/2+14,1266-w/2);tag.y=Clamp(tag.y,93,619);
        if(tag.y<144&&tag.x>985)tag.y=144;
        if(!on)Sprite("dart",tag+dir*(dir.y==0?w/2:20),16,0,Angle(dir),false,lamp);
        Glow(tag,w*.82f,27,Fade(soot,.86f));
        ShadowText(name,tag,size,won[d.to]&&!prize?stock:cream);
        if(room==LegNow.first&&LegNow.right!=0&&!won[d.to]&&(d.to==LegNow.left||d.to==LegNow.right)){
            Glow(tag+Y*21,140,26,Fade(soot,.83f));
            ShadowText(d.to==LegNow.left?(charge>=1?"Wipe ready":"Wipe +50%"):"No hits   +1 sun",tag+Y*21,16,gold);
        }
    }
    void DrawReceipt(){
        if(!clear||reduced||ClearAge>1.7f)return;
        bool key=(room==LegNow.left||room==LegNow.right)&&!opened[floorNo];
        if(!key&&!arena)return;
        int amount=key?1:cleanFloor?3:2;
        V destination=key?PlanOrigin+Y*53:new V(206,46);
        for(int i=0;i<amount;i++){
            float u=Clamp01((ClearAge-.08f-i*.13f)/1.12f);
            if(u<=0||u>=1)continue;
            V a=P(receiptAt)+new V(30*i-14*(amount-1),-79);
            V spot=V.Lerp(a,destination,SmoothStep(0,1,Clamp01((u-.22f)/.78f)))-Y*Sin(PI*u)*68;
            float size=Min(1,u*10)*Clamp01((1-u)*7);
            Glow(spot,47,44,Fade(gold,.54f*size));
            Sprite(key?"safe3":"safe4",spot,(key?45:34)*size,0,-.15f+u*.42f);
        }
    }
    void DrawTerminal(){
        for(int i=0;i<4;i++){
            V p=P(stalls[i]);int n=station[i];float z=zoom;
            Shadow(p,135,38);
            Glow(p-Y*47,127,145,Fade(gold,.16f+n*.12f));
            float size=187+19*n;
            Sprite("desk"+(i+4*Min(2,n)),p-Y*(.41f*size*z),0,size*z,0,false,n==0?Hex("b6a896"):Color.white);
            if(n==3){Glow(p-Y*112,126,122,Fade(gold,.32f));Sprite("safe4",p-Y*177,36,0);}
            for(int j=0;j<3;j++){V b=p+new V((j-1)*16,20);RectFill(b,11,11,night,.785f);RectFill(b,7,7,j<n?gold:Hex("786b57"),.785f);}
            ShadowText(trades[i],p+Y*46,18,cream);
        }
        V locker=P(gunCabinet);
        Shadow(locker,107,29);
        Sprite("safe5",locker-Y*28,111,0);
        Sprite("rack7",locker-Y*36,129,0,-.23f);
        ShadowText("Armory",locker+Y*26,19,gold);
        for(int i=0;i<12;i++)if((trophies&(1<<i))!=0){
            V seal=P(new V((i%6-2.5f)*217,i<6?-579:-721));
            Shadow(seal,72,20);
            Glow(seal-Y*29,68,68,Fade(gold,.41f));
            Sprite(judges[i]+"0",seal-Y*38,0,92,0,false,Hex("d3b279"));
            Sprite("safe4",seal,27,0);
        }
        V desk=P(V.zero);
        Shadow(desk,123,32);
        Sprite(runner==1?"hare8":"coat2",desk+new V(47,-53),0,115,0,true);
        Sprite(runner==2?"hare8":"coat6",desk+new V(-43,-55),0,126);
        Sprite("corner1",desk-Y*16,94,0);
        if(!ShopNear())ShadowText("Dispatch",desk+Y*38,19,gold);
        DustMotes();
    }
    void DustMotes(){
        if(reduced)return;
        for(int i=0;i<63;i++){
            float u=Repeat(.062f*t+i*.433f,1);
            V p=P(new V((i*71.56f)%1670-835+21*Cos(u*8+i),710-1508*u));
            Oval(p,1.35f,1.48f,Fade(gold,.45f*Sin(u*PI)));
        }
    }
    void DrawPrize(int id,V p,float size,float a){
        if(id<0||a<=0||size<.01f)return;
        bool weapon=id<24;
        string key=weapon?"rack"+id:"keepsake"+(id-24);
        Sprite(key,p,(weapon?138:68)*size,0,weapon?-.16f:0,false,Fade(Color.white,a));
    }
    // Rotate only the film discs. The belt and the two supports stay on the casing.
    void FilmReel(V origin,float size,float x,float phase){
        V pivot=new V(x,.185f),center=origin+pivot*size;
        V tex=new V(6+x,1-pivot.y);
        int root=verts.Count;
        DotVertex(center,tex,Color.white);
        for(int i=0;i<=36;i++){
            float a=i*PI/18;
            V offset=Dir(a-phase)*.151f;
            DotVertex(center+Dir(a)*(.151f*size),tex+new V(offset.x,-offset.y),Color.white);
            if(i>0){indices.Add(root);indices.Add(root+i);indices.Add(root+i+1);}
        }
    }
    void DrawTreasure(){
        V baseAt=P(vaultCenter),machine=baseAt-Y*90,bulb=machine+Y*10;
        bool open=opened[floorNo],spent=claimed[floorNo];
        float time=t-chestTime,closing=spent?(reduced?1:Clamp01((t-grabTime)*2.45f)):0;
        float lit=open?(reduced?1:SmoothStep(0,1,time*3))*(1-closing):0;
        Shadow(baseAt,104,23);
        Glow(machine,191,177,Fade(Hex("ef972b"),.17f+.26f*lit));
        DustMotes();
        Sprite("Projector",machine,194,194);
        if(open&&!reduced){
            float run=Min(time,spent?grabTime-chestTime+.408f:time);
            float angle=2.8f*run-.18f*(1-Exp(-12*run));
            FilmReel(machine-new V(97,97),194,.249f,angle);
            FilmReel(machine-new V(97,97),194,.746f,angle*.81f);
        }
        if(!open){
            Glow(bulb,30,30,Fade(gold,.4f));Sprite("safe3",bulb,36,0,.25f);
            return;
        }
        if(closing>=1)return;
        float u=reduced?1:SmoothStep(0,1,time*2.3f);
        for(int j=0;j<2;j++){
            V at=P(Plinth(j));
            int id=picks[floorNo*2+j];
            bool near=!spent&&NearGift()==j;
            V target=at-Y*(123+(reduced?0:3*Sin(3*t+j)));
            V to=V.Lerp(bulb,target,u);
            if(spent)to=V.Lerp(target,id==grabChoice?P(hero)-Y*42:bulb,SmoothStep(0,1,closing));
            Color tint=near?cream:Hex("ffce7e");
            V beam=V.Lerp(bulb,target,u*(1-closing)),normal=Y*38*u*(1-closing);
            Tri(bulb,beam-normal,beam+normal,Fade(tint,lit*(near?.22f:.12f)));
            Tri(bulb,beam-normal*.54f,beam+normal*.54f,Fade(tint,lit*.09f));
            if(!reduced)for(int i=0;i<19;i++){
                float f=Repeat(i*.39f+t*(.23f+.025f*(i%6)),1);
                V dust=V.Lerp(bulb,beam+normal*Sin(i*71),f);
                Oval(dust,1.1f,1.1f,Fade(cream,lit*Sin(PI*f)*.8f));
            }
            Glow(to,123,92,Fade(tint,lit*(near?.50f:.28f)));
            Glow(at,112,28,Fade(tint,lit*(near?.48f:.21f)));
            Ring(at,78,14,near?2:1,Fade(tint,lit*.81f));
            DrawPrize(id,to,u*(1-.74f*closing)*(near?1.13f:1),u*(1-closing));
        }
        Glow(bulb,82,75,Fade(gold,lit));
        Oval(bulb,13,13,Fade(cream,lit));Glow(bulb,88,9,Fade(cream,lit*.63f));
    }
    void PrizeLabels(){
        for(int j=0;j<2;j++){
            int id=picks[2*floorNo+j];
            V p=P(Plinth(j))+Y*46;
            string detail=id<24?patternNotes[id]:book.trinkets[id-24].skill;
            Glow(p+Y*11,240,47,Fade(soot,.95f));
            ShadowText(Prize(id),p,21,NearGift()==j?gold:cream);
            ShadowText(detail,p+Y*25,Min(17,351/Max(1,Measure(detail,1,0))),stock);
        }
    }
    void JourneyHUD(){
        if(clear)foreach(var d in street.doors)JourneyDoor(d,true);
        DrawReceipt();
        if(!arena&&!clear&&t>.72f){
            foreach(var enemy in foes){
                if(enemy.dead)continue;
                V v=P(enemy.pos)-mid-Y*32;
                if(Abs(v.x)<644&&Abs(v.y)<365)continue;
                V p=mid+v/Max(Abs(v.x)/586,Abs(v.y)/249),axis=v.normalized;
                V tangent=new V(-axis.y,axis.x);
                Tri(p+axis*13,p-axis*9+tangent*10,p-axis*9-tangent*10,soot);
                Tri(p+axis*9,p-axis*6+tangent*6,p-axis*6-tangent*6,enemy.state==Wind?gold:red);
            }
        }
        if(room==0||Treasure||arena&&clear){
            Sprite("safe4",new V(206,46),34,0);
            ShadowText(coins.ToString(),new V(232,46),24,gold,0,-1);
        }
        if(room==0){
            if(V.Distance(hero,gunCabinet)<141)Hint(new V(640,624),UseKey,"Inspect guns");
            int k=Stall();
            if(k>=0){
                string s=station[k]==3?"Fully restored":improvements[k*3+station[k]]+"    "+(station[k]+1)+" sun"+(station[k]==0?"":"s");
                Hint(new V(640,629),UseKey,s);
            }
        }
        if(trainRide>=0&&t<.44f&&!reduced){
            float f=Pow(1-Clamp01(t/.44f),3);
            for(int j=-1;j<=1;j+=2){
                V lip=mid+X*j*(640-640*f);
                RectFill(lip+X*j*320,640,730,soot);
                RectFill(lip,7,740,Hex("907044"));
                for(int h=0;h<6;h++)RectFill(lip+X*j*(54+94*h),3,738,Hex("423021"));
            }
        }
        if(!arena&&arrivalTime>=0&&t-arrivalTime<3.22f&&postTime<=0){
            float a=Clamp01((3.22f-t+arrivalTime)*2);
            ShadowText(Region+"     "+LegNow.name.ToUpperInvariant(),new V(640,52),33,Fade(cream,a),2);
        }
        if(Treasure&&!claimed[floorNo]){
            int j=NearGift();
            if(!opened[floorNo]){
                if(V.Distance(hero,vaultCenter)<179)Hint(new V(640,602),UseKey,"Start projector");
                else ShadowText("Projection room",new V(640,49),31,cream,2);
            }else if(t-chestTime>=.45f){
                PrizeLabels();
                if(j>=0)Hint(new V(640,582),UseKey,"Take "+Prize(picks[2*floorNo+j]));
                else ShadowText("Choose one",new V(640,582),21,gold);
            }
        }
        if(pack.Count>1&&!services&&!usingTouch){
            V at=new V(969,662);
            int next=(slot+1)%pack.Count;var saved=pack[next];
            Glow(at,106,52,Fade(night,.97f));
            Sprite("rack"+saved.id,at-X*16,68,0,-.16f,false,saved.ammo==0?Hex("987c74"):stock);
            ShadowText(saved.ammo.ToString(),at+X*27,19,saved.ammo>0?stock:red,0,-1);
            ShadowText(pad?"RB":"R",at-X*17+Y*25,15,stock);
        }
        if(Treasure&&claimed[floorNo]&&grabChoice<24&&t-grabTime<4&&postTime<=0)ShadowText((pad?"RB":usingTouch?"Tap gun":"R")+"   Change weapon",new V(640,615),19,cream);
        int count=0;for(int i=0;i<12;i++)if(Has(i))DrawPrize(i+24,new V(36+count++*34,154),.46f,1);
    }
    bool FloorMap=>InRun&&room!=0&&room!=10&&room!=11;
    V PlanOrigin=>new V(usingTouch?1094:1171,0);
    void DrawFloorPlan(){
        V root=PlanOrigin;
        Leg f=LegNow;
        int spur=38+2*rooms[f.first].world;
        V Pt(float x,float y)=>root+new V(x,y);
        Color brass=Hex("dfba79"),faint=Hex("8d847d"),inkLine=Hex("171314");
        Glow(Pt(0,66),147,99,Fade(night,.94f));
        void Track(V a,V b,bool used){
            Line(a,b,5,Fade(night,.93f));Line(a,b,used?2.5f:1.6f,used?brass:faint);
        }
        V entry=Pt(0,85),vault=Pt(0,53),boss=Pt(0,14),side=Pt(0,112);
        void Stop(int id,V at){
            bool here=id==room,done=won[id],reward=id==f.vault,judge=id==f.boss;
            Color rim=here?cream:done?brass:seen[id]?stock:faint;
            if(here){
                float pulse=reduced?0:Sin(t*4)*1.3f;
                Glow(at,28,27,Fade(gold,.69f));
                Ring(at,13+pulse,13+pulse,4,night);Ring(at,13+pulse,13+pulse,2,cream);
            }
            if(reward||judge){
                Oval(at,12,10,night);
                Sprite(judge?"safe8":"Projector",at,judge?20:25,0,0,false,!judge&&claimed[floorNo]?stock:Color.white);
                if(judge&&!done)Glow(at,14,14,Fade(red,.41f));
            }else if(id>=38||id==13||id==15){
                RectFill(at,14,14,night,.7854f);RectFill(at,11,11,rim,.7854f);
                RectFill(at,8,8,done?brass:inkLine,.7854f);
                if(id<38)Sprite("safe4",at,15,0);
            }else{
                RectFill(at,23,17,night);RectFill(at,20,14,rim);
                RectFill(at,17,11,done?Hex("7e572f"):inkLine);
                if(done&&!here)RectFill(at,10,5,brass);
            }
            if(here){Oval(at,5.6f,5.6f,night);Oval(at,3.9f,3.9f,cyan);}
        }
        Track(entry,side,seen[spur]);Track(side,side-X*34,seen[spur+1]);
        Stop(spur,side);Stop(spur+1,side-X*34);
        void Branch(int id,int sign){
            if(id==0)return;
            V roomAt=entry+X*sign*44,corner=vault+X*sign*44;
            Track(entry,roomAt,seen[id]);Track(roomAt,corner,won[id]);Track(corner,vault,won[id]);
            if(floorNo==1){
                int shop=sign<0?13:15;V counter=roomAt+X*sign*33;
                Track(roomAt,counter,seen[shop]);Stop(shop,counter);
            }
            Stop(id,roomAt);
        }
        Branch(f.left,-1);Branch(f.right,1);
        Track(vault,boss,claimed[floorNo]);
        if(f.lockRoom!=0)Stop(f.lockRoom,Pt(0,33));
        Stop(f.first,entry);Stop(f.vault,vault);Stop(f.boss,boss);
        ShadowText(Region,Pt(-57,23),19,brass,2);
        ShadowText(usingTouch?"Map":pad?"Y":"Tab",Pt(50,112),15,stock);
    }
    void MapStation(int id,V p){
        bool current=id==room;
        Color c=current?cream:won[id]?gold:Hex("968469");
        Oval(p,15,15,soot);Ring(p,14,14,2,c);Oval(p,7,7,current?red:c);
        string name=id==LegNow.vault?"Projection room":id==LegNow.boss?Judge:rooms[id].name;
        ShadowText(name,p+Y*33,Min(19,180/Measure(name,1,0)),c);
        if(current)Ring(p,20,20,1.6f,gold);
        if(id!=LegNow.vault&&rooms[id].waves.Length>0){
            bool b=id==LegNow.boss;float h=b?126:65;
            string key=b?BossPlate(1):"wake"+Lineup(rooms[id])[0].chars[0]+"0";
            Sprite(key,p-Y*(h*.5f+16),0,h,0,b,current||won[id]?Color.white:Hex("ad9e8a"));
        }
        if(id==LegNow.vault)Sprite("Projector",p-Y*45,59,0);
    }
    void StationPage(){
        Sprite("safe4",new V(102,55),33,0);Label(coins.ToString(),new V(132,55),23,gold,0,-1);
        for(int i=0;i<4;i++){
            int n=station[i];V p=new V(193+298*i,232);
            Glow(p,166,157,Fade(gold,.14f+.044f*n));
            Sprite("desk"+(i+4*Min(n,2)),p,0,161+7*n);
            for(int j=0;j<3;j++)RectFill(p+new V((j-1)*17,105),8,8,j<n?gold:Hex("665340"),PI/4);
            Label(trades[i],p+Y*139,29,cream,2);
            string text=n==3?"Fully restored":improvements[i*3+n];
            Label(text,p+Y*169,Min(17,252/Max(1,Measure(text,1,0))),stock,0);
            if(n<3){
                Sprite("safe4",p+new V(-11,197),20,0);
                Label((n+1).ToString(),p+new V(8,197),18,gold,0);
            }
        }
        for(int j=-1;j<=1;j++){
            int id=j<0?11:j==0?1:10;
            V p=new V(640+j*263,547);
            string name=j<0?"Arcade":j==0?"Low Water":"Gun shop";
            Color c=room==0&&id==RouteHint()?gold:stock;
            if(id==1)Sprite("safe7",p-Y*14,0,88);
            else if(id==10)Sprite("rack7",p-Y*14,167,0,-.15f);
            else Sprite("relic11",p-Y*14,0,78);
            Label(name,p+Y*50,23,c,0);
        }
        Footer(room==0?(usingTouch?"Tap a destination":pad?"D-pad   Route       Y   Return":"Click to set compass      Tab   Return"):(pad?"D-pad   Route":"Tab    Return"));
    }
    void JourneyMap(){
        RectFill(mid,1280,720,Fade(soot,.95f));
        Glow(mid,700,622,Fade(accent,.125f));
        ShadowText("STATION",new V(526,45),26,studioPage?stock:gold,2);
        ShadowText("ROUTE",new V(749,45),26,studioPage?gold:stock,2);
        Sprite("flourish",new V(studioPage?749:526,66),118,10,0,false,gold);
        if(!studioPage){StationPage();return;}
        V a=new V(120,146);
        for(int i=0;i<6;i++){
            V b=a+X*208*i;
            Color c=i==floorNo?cream:i<floorNo?gold:Hex("857863");
            if(i>0)Line(b-X*206,b,2,c);
            RectFill(b,18,18,soot,.7854f);RectFill(b,13,13,c,.7854f);
            Label(book.floors[i].name,b-Y*33,23,c,2);
        }
        V st=new V(147,306),left=new V(368,247),right=new V(368,398),vault=new V(616,306),end=new V(1109,306);
        Leg l=LegNow;
        if(l.right==0)left.y=306;
        Line(st,left,2,gold);Line(left,vault,2,gold);Line(vault,end,2,gold);
        if(l.right!=0){Line(st,right,2,gold);Line(right,vault,2,gold);MapStation(l.right,right);}
        MapStation(l.first,st);MapStation(l.left,left);MapStation(l.vault,vault);
        if(l.lockRoom>0)MapStation(l.lockRoom,new V(865,306));
        MapStation(l.boss,end);
        if(services||Detour)Label(street.name,mid+Y*79,22,gold);
        if(HasStop||Detour){Sprite("streetProp4",new V(147,403),76,0);Label(rooms[38+2*DistrictID].name,new V(147,447),16,stock,0);}
        Line(new V(106,478),new V(1174,478),1,Fade(gold,.5f));
        int count=0;
        foreach(var g in pack){
            V p=new V(141,514+count++*54);
            DrawPrize(g.id,p,.66f,1);Label(Prize(g.id),p+X*62,19,cream,0,-1);
        }
        count=0;for(int i=0;i<12;i++)if(Has(i)){
            V p=new V(491+361*(count/3),515+55*(count%3));count++;
            DrawPrize(i+24,p,.55f,1);Label(Prize(i+24),p+new V(34,-10),18,cream,0,-1);
            Label(book.trinkets[i].skill,p+new V(34,10),15,gold,0,-1);
        }
        Footer(usingTouch?"Tap to return":pad?"Y    Return":"Tab    Return");
    }
}
