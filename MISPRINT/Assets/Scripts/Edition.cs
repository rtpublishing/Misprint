using UnityEngine;
using V=UnityEngine.Vector2;
using static UnityEngine.Mathf;

public partial class Misprint {
    int choice;
    bool quitting,holdMouse;
    Rect activeHint;
    int hintRoom;
    bool InPrompt(V p)=>hintRoom==room&&activeHint.Contains(p);
    bool CompassHere=>!arena||clear;
    void ClickHud(){
        if(pressed&&state==State.Game&&!shopping){
            if(tryingGun&&Inside(new V(1160,53),205,75))back=true;
            else if(FloorMap?Inside(PlanOrigin+Y*64,192,128):CompassHere&&Inside(new V(1209,61),99,111))mapTap=true;
            else if(InPrompt(pointer))interact=true;
            else return;
            holdMouse=true;
        }
        if(!fire)holdMouse=false;
        else if(holdMouse||shopping||state!=State.Game){holdMouse=true;fire=false;}
    }
    bool Inside(V c,float w,float h)=>Abs(pointer.x-c.x)<=w*.5f&&Abs(pointer.y-c.y)<=h*.5f;
    static V ActionPoint(int i)=>new V(852+119*i,599);
    static bool OnButton(V point,V center,float w,float h)=>Abs(point.x-center.x)<=w*.5f&&Abs(point.y-center.y)<=h*.5f;
    bool TouchAction(V start,bool tap){
        if(InPrompt(start)){interact|=tap;return true;}
        if(tryingGun&&OnButton(start,new V(1160,53),205,75)){back|=tap;return true;}
        if(FloorMap?OnButton(start,new V(1094,64),192,128):OnButton(start,new V(1149,53),91,91)){mapTap|=tap;return true;}
        if(OnButton(start,new V(1232,53),67,62)){back|=tap;return true;}
        for(int i=3;i>=0;i--)if(OnButton(start,ActionPoint(i),119,62)){
            if(i==3)rollPressed|=tap;
            if(i==2)printDown=true;
            if(i==1)lift=true;
            if(i==0)interact|=tap;
            return true;
        }
        if(charge>=1&&OnButton(start,new V(87,114),141,54)){lift=printDown=true;return true;}
        if(!services&&(room!=19||InRun)&&OnButton(start,new V(1166,668),213,77)){
            if(tryingGun||pack.Count>1)swapPressed|=tap;return true;
        }
        return false;
    }
    void TouchControls(){
        var ts=testInput?testScreen:UnityEngine.InputSystem.Touchscreen.current;
        if(ts==null)return;
        foreach(var touch in ts.touches){
            if(!touch.press.isPressed)continue;
            bool tap=touch.press.wasPressedThisFrame;usingTouch=true;pad=false;
            V loc=touch.position.ReadValue(),a=touch.startPosition.ReadValue();
            V p=mid+new V(loc.x-Screen.width*.5f,Screen.height*.5f-loc.y)/scale;
            V start=mid+new V(a.x-Screen.width*.5f,Screen.height*.5f-a.y)/scale;
            pointer=p;
            if(shopping||state!=State.Game){pressed|=tap;continue;}
            if(TouchAction(start,tap))continue;
            if(start.x<640)move=V.ClampMagnitude((p-start)/50,1);
            else{
                // Choose one reference point when contact begins. Tiny finger movements
                // cannot flip a shot between absolute aiming and a relative stick.
                bool stick=start.x>961&&start.y>345;
                V dir=stick?p-start:p-P(hero);
                if(dir.sqrMagnitude>(stick?100:4)){aim=new V(dir.x,dir.y/.645f).normalized;fire=true;}
                
            }
        }
    }
    void MenuTick(float delta){
        bool go=accept||rollPressed||pressed;
        bool hover=!pad&&!usingTouch&&pointer!=menuPointer;
        menuPointer=pointer;
        if(pressed&&(state==State.Title||state==State.Pause)&&Inside(new V(1058,672),363,55)){
            if(pointer.x<1057){music.mute=sfx.mute=muted=!muted;PlayerPrefs.SetInt("Quiet",muted?1:0);}
            else{reduced=!reduced;PlayerPrefs.SetInt("Calm",reduced?1:0);}
            return;
        }
        switch(state){
            case State.Title:
                if(upTap||downTap)choice=(choice+(upTap?3:1))%4;
                if(pressed||hover&&!upTap&&!downTap){
                    if(Inside(new V(241,512),322,284))choice=Clamp(RoundToInt((pointer.y-404)/72),0,3);
                    else if(pressed)return;
                }
                if(go){
                    prior=State.Title;
                    if(choice==0){Change(State.Story);Sound("start");}
                    else if(choice==3){ReadBylines();Change(State.Credits);}
                    else Change(choice==1?State.Help:State.Rack);
                }
                if(back)Application.Quit();
                break;
            case State.Credits:
                if(back||pressed&&Inside(new V(1175,63),138,58))Change(State.Title);
                else if(leftTap||upTap||pressed&&pointer.x<480)bylinePage=Max(0,bylinePage-1);
                else if(go||rightTap||downTap){
                    if(bylinePage+1<BylinePages)bylinePage++;
                    else Change(State.Title);
                }
                break;
            case State.Story:
                if(back)Change(State.Title);else if(go||sceneTime>5.8f)NewRun();break;
            case State.Duel:
                cam=V.Lerp(giant.pos,V.Lerp(hero,giant.pos,.47f),Clamp01((sceneTime-2.55f)*1.25f));
                zoom=Lerp(.94f,.56f,Clamp01((sceneTime-2.5f)*1.3f));
                if(go||sceneTime>=3.6f){Change(State.Game);FrameDuel(true);hurt=.45f;Sound("clang");}
                break;
            case State.Collapse:
                cam=V.Lerp(cam,giant.pos,delta*3);zoom=Lerp(zoom,.8f,delta*3);t+=delta;AdvanceEffects(delta);
                if((int)(sceneTime*8)!=(int)((sceneTime-delta)*8)){
                    V spot=giant.pos+Dir(Rand(0,PI*2))*Rand(32,309);
                    Burst(spot,cream,19,453);Boom(spot,red,Rand(72,245));Sound("boom");Shake(5);
                }
                if(sceneTime>=2.35f){shake=0;foes.Clear();Change(State.Game);ClearRoom();}
                break;
            case State.Map:
                if(InRun){
                    if(leftTap||rightTap){studioPage=!studioPage;Sound("snap");}
                    else if(pressed&&Inside(new V(640,49),428,71)){studioPage=pointer.x>=640;Sound("snap");}
                    else if(pressed&&!studioPage&&room==0&&Inside(new V(640,546),752,103)){
                        destination=pointer.x>767?10:pointer.x<517?11:1;Sound("bell");
                    }else if(mapTap||back||go||pressed)Change(State.Game);
                    break;
                }
                if(Detour){if(mapTap||back||go||pressed)Change(State.Game);break;}
                if(leftTap||rightTap||pressed&&(Inside(new V(387,62),40,46)||Inside(new V(893,62),40,46))){studioPage=!studioPage;pointed=-1;Sound("roll");}
                else if(pressed&&Inside(new V(640,62),440,66)){studioPage=pointer.x>=640;pointed=-1;Sound("roll");}
                else if(mapTap||back||go&&!pressed||pressed&&Inside(new V(1175,63),138,58))Change(State.Game);
                else if(upTap||downTap){
                    int j=pointed<0?room:pointed;
                    do{j=(j+(upTap?37:1))%38;}while(!Mapped(j));
                    destination=pointed=j;
                }else if(pressed||hover){
                    int pick=-1;
                    float best=1;
                    for(int i=0;i<38;i++)if(Mapped(i)){
                        V v=pointer-Station(i)-Y*9;
                        float d=v.x*v.x/4900+v.y*v.y/1521;
                        if(d<best){pick=i;best=d;}
                    }
                    if(pressed){destination=pick;Sound("snap");}
                    pointed=pick>=0?pick:destination;
                }
                break;
            case State.Pause:
                if(upTap||downTap)choice=(choice+(upTap?3:1))%4;
                if(pressed||hover&&!downTap&&!upTap){
                    if(Inside(new V(273,396),347,246))choice=Clamp(RoundToInt((pointer.y-300)/64),0,3);
                    else if(pressed){int i=RoundToInt((pointer.x-272)/116+(pack.Count-1)*.5f);if(pointer.y>=571&&pointer.y<687&&i>=0&&i<pack.Count&&!quitting){slot=i;Sound("snap");}return;}
                }
                if(choice!=3)quitting=false;
                if(!quitting&&pack.Count>1&&(swapPressed||leftTap||rightTap)){slot=(slot+pack.Count+(leftTap?-1:1))%pack.Count;Sound("snap");}
                if(back&&quitting){choice=0;quitting=false;}
                else if(back)Change(State.Game);
                else if(go){
                    prior=State.Pause;
                    if(choice==3){
                        if(quitting){quitting=false;choice=0;Change(State.Title);Score("title");}
                        else{quitting=true;Sound("snap");}
                    }
                    else Change(choice==0?State.Game:choice==1?State.Help:State.Rack);
                }
                break;
            case State.Help:{
                if(back||pressed&&Inside(new V(1175,63),138,58)){Change(prior);break;}
                int selected=lesson;
                var kb=testInput?testKeys:UnityEngine.InputSystem.Keyboard.current;
                if(kb!=null&&(kb.wKey.wasPressedThisFrame||kb.aKey.wasPressedThisFrame||kb.sKey.wasPressedThisFrame||kb.dKey.wasPressedThisFrame))selected=0;
                else if(pressed&&pointer.x<620)selected=1;
                else if(rollPressed)selected=2;
                else if(interact)selected=3;
                else if(swapPressed)selected=4;
                else if(lift&&printDown)selected=7;
                else if(lift)selected=5;
                else if(printDown)selected=6;
                else if(mapTap)selected=8;
                else if(upTap||leftTap||downTap||rightTap)selected=(lesson+(upTap||leftTap?9:1))%10;
                else if(pressed||hover)selected=LessonAt(pointer);
                if(rollPressed||interact||swapPressed||mapTap)demoStart=clockTime;
                if(selected>=0&&selected!=lesson){lesson=selected;demoStart=clockTime;Sound("snap");}
                break;
            }
            case State.Rack:
                if(prior==State.Title&&!back&&(accept||rollPressed||pressed&&Inside(new V(351,399),424,490))){TryGun(rackPick);break;}
                if(back||go&&!pressed||pressed&&Inside(new V(1175,63),138,58)){
                    if(!back&&!pressed&&prior!=State.Title&&ShOwned(rackPick)>=0)slot=ShOwned(rackPick);
                    Change(prior);break;
                }
                if(pressed&&prior!=State.Title&&Inside(new V(351,324),412,222)&&ShOwned(rackPick)>=0){slot=ShOwned(rackPick);Sound("snap");Change(prior);break;}
                int was=rackPick;
                if(rightTap||leftTap||upTap||downTap)rackPick=(rackPick+24+(rightTap?1:leftTap?-1:downTap?4:-4))%24;
                else if(hover||pressed){
                    int target=RackAt(pointer);
                    if(target>=0)rackPick=target;
                    else if(pressed)demoStart=clockTime;
                }
                if(was!=rackPick){demoStart=clockTime;Sound("snap");}
                break;
            case State.Won:case State.Lost:
                if(sceneTime>.57f){
                    if(back||state==State.Won&&go){choice=0;Change(State.Title);Score("title");}
                    else if(go)NewRun();
                }break;
        }
    }
    void Draw(){
        activeHint=default;
        switch(state){
            case State.Title:
                SignalTitle();break;
            case State.Credits:DrawBylines();break;
            case State.Story:SignalStory();break;
            case State.Help:HelpPage();break;
            case State.Rack:RackPage();break;
            case State.Map:MapPage();break;
            case State.Pause:
                DrawScene();RectFill(mid,1280,720,Fade(night,.36f));
                Stroke(new V(139,360),945,956,Fade(soot,.93f),-.067f);
                ShadowText("7:00 AM",new V(273,137),87,stock,2);
                Sprite("flourish",new V(270,182),304,24,.018f,false,red);
                ShadowText(street.name,new V(273,223),23,gold);
                for(int i=0;i<4;i++)MenuLine(i,new V(273,300+i*64),i==0?"RESUME":i==1?"CONTROLS":i==2?"GUN RACK":quitting?"END RUN?":"END RUN");
                if(quitting)ShadowText("Confirm to lose this run",new V(273,567),18,gold);
                else{
                    for(int i=0;i<pack.Count;i++){
                        V at=new V(272+116*(i-(pack.Count-1)*.5f),615);
                        Sprite("rack"+pack[i].id,at,96,0,-.13f);
                        ShadowText(pack[i].ammo.ToString(),at+Y*45,21,i==slot?gold:cream,2);
                        if(i==slot)Sprite("flourish",at+Y*61,84,8,0,false,gold);
                    }
                }
                Preferences();break;
            case State.Duel:DrawScene();Duel();break;
            case State.Collapse:
                DrawScene();
                LastImpression();break;
            case State.Lost:case State.Won:
                bool wonRun=state==State.Won;
                if(wonRun)Daybreak();
                else Alarm(true);
                Sprite("vignette",new V(640,560),1280,329,0,false,night);
                if(InRun){
                    ShadowText(Region+"    "+LegNow.name.ToUpperInvariant(),new V(73,609),33,cream,2,-1);
                    Sprite("safe4",new V(88,656),31,0);ShadowText(coins+"   at the station",new V(118,657),21,gold,0,-1);
                }
                if(wonRun)Label(plates==3&&sceneTime>1.16f?"7:01 AM":"7:00 AM",new V(72,540),77,cream,2,-1);
                Hint(new V(1057,621),usingTouch?"Tap":pad?"A":"Enter",wonRun?"Main menu":"Wake up");
                if(!wonRun&&!usingTouch)Label(pad?"B   Main menu":"Esc   Main menu",new V(1057,674),16,cream,0);
                break;
            default:
                if(!shopping)DrawScene();
                if(shopping)ShopDraw();else Hud();
                break;
        }
    }
    void Head(string s,V at,float size,Color c){
        float off=reduced?2:2+Max(0,1-sceneTime*4)*12;
        Label(s,at+new V(-off,3),size,cyan,2);Label(s,at+new V(off,2),size,red,2);
        Label(s,at,size,c,2);
    }
    void Footer(string s){ShadowText(s,new V(640,665),21,cream,1);}
    void Duel(){
        if(InRun){JudgeIntro();return;}
        float q=sceneTime;
        if(q<.48f||q>3.26f)return;
        float p=Clamp01((q-.48f)*4.5f)*Clamp01((3.26f-q)*4);
        V c=mid+X*(1-p)*1430;
        int cel=q<.84f?1:q<1.34f?2:q<2.55f?3:1;
        string key=celNames[giant.kind-'a',cel];
        if(channelBoss){
            RectFill(c,1280,720,soot);
            Sprite(key,c+X*276,664+q*9,0,0,true);
            V at=c-X*316;
            Line(at-X*211,at+X*211,2,accent);
            Label(room==25?"LOCAL NEWS":room==31?"FOOD COURT":"TALK RADIO",at-Y*49,29,accent);
            Label(street.name.ToUpperInvariant(),at+Y*72,Min(88,532/Measure(street.name.ToUpperInvariant(),1,2)),cream,2);
            ShadowText(usingTouch?"Tap to skip":pad?"A   Skip":"Space   Skip",c+new V(552,292),18,cream,0,1);return;
        }
        Sprite("paper",c,1290,726,0,false,Hex("ead5a9"));
        Color ink=Hex("251d2b");
        RectFill(c-X*280,1300,482,ink,-.115f);
        RectFill(c+X*405,744,735,Hex("b03228"),-.115f);
        Sprite("mask"+key,c+new V(221,19),1040+q*18,0,0,true,Fade(night,.74f));
        Sprite(key,c+new V(246,-3),1040+q*18,0,0,true);
        Stroke(c+new V(-305,191),930,156,ink,-.06f);
        Sprite("vignette",c+Y*143,1290,434,0,false,night);
        Label(room==7?"PAPER HOUND":"THE EDITOR",c+new V(-547,178),97,cream,2,-1);
        Sprite("flourish",c+new V(-399,240),318,25,0,false,red);
        Label(usingTouch?"Tap to skip":pad?"A   Skip":"Space   Skip",c+new V(552,292),18,cream,0,1);
    }
    string UseKey=>usingTouch?"Use":pad?"X":"F";
    void Stroke(V p,float w,float h,Color c,float r=0)=>Sprite("swash",p,w,h,r,false,c);
    void Keycap(string key,V p,float width=36){
        Sprite("cap",p,width,34);
        Label(key,p-Y*2,17,night,0);
    }
    void Hint(V p,string key,string text,int cost=0){
        float w=Measure(text,19,0),k=Max(36,Measure(key,17,0)+21),width=w+k+74+cost*22;
        p.x=Clamp(p.x,width*.5f,1280-width*.5f);p.y=Clamp(p.y,45,675);
        if(state==State.Game){
            hintRoom=room;
            activeHint=new Rect(p.x-width*.5f,p.y-27,width,54);
        }
        Stroke(p,width,54,night);
        p-=X*(cost*11);
        Keycap(key,p-X*(w*.5f+5),k);
        Label(text,p+X*(k*.5f+5),19,cream,0);
        for(int i=0;i<cost;i++)GaugeMark(p+X*((w+k)*.5f+22+i*21),18,false);
    }
    void ShadowText(string text,V p,float size,Color c,int font=0,int align=0){
        for(int i=0;i<4;i++)Label(text,p+Dir(.7854f+1.5708f*i)*2.7f+Y,size,Fade(night,c.a),font,align);
        Label(text,p,size,c,font,align);
    }
    // Pressure and ink share the geometry of the press. Each larger red pair
    // still represents two hits. The smaller reservoirs pay for services.
    void GaugeMark(V p,float size,bool health){
        float s=size/20;
        Color brass=Hex("d5b884"),inkMetal=Hex("b1d3cf");
        if(health){
            RectFill(p,17*s,7*s,night);RectFill(p,7*s,17*s,night);
            RectFill(p,15*s,5*s,brass);RectFill(p,5*s,15*s,brass);
        }else{
            V v=new V(0,9*s);
            Tri(p-v,p+new V(-7,2)*s,p+new V(7,2)*s,inkMetal);
            Line(p-v,p+Y*2*s,1.6f*s,night);Oval(p,2*s,2*s,night);
            RectFill(p+Y*4*s,11*s,3*s,inkMetal);RectFill(p+Y*8*s,10*s,2*s,inkMetal);
        }
    }
    void VitalSigns(V p){
        int shownHp=hp,shownInk=ink;
        if(shopping&&TickReceipt<1){
            shownInk=RoundToInt(Lerp(oldInk,ink,Clamp01(TickReceipt*1.5f)));
            if(TickReceipt<.82f)shownHp=oldHp;
        }
        V c=p+new V(52,12);
        Color bronze=Hex("95724b"),face=Hex("151618"),edge=Hex("d0ad70");
        Glow(c,138,67,Fade(soot,.8f));
        void Plate(V origin,float w,float h,Color color){
            RectFill(origin,w-12,h,color);RectFill(origin,w,h-12,color);
            for(int j=-1;j<=1;j+=2)for(int k=-1;k<=1;k+=2){
                V corner=origin+new V(j*(w/2-6),k*(h/2-6));
                Tri(corner,corner+6*j*X,corner+6*k*Y,color);
            }
        }
        Plate(c+Y*2,164,61,night);Plate(c,160,57,bronze);Plate(c,156,53,face);
        Line(c+new V(-48,-22),c+new V(-48,19),1,bronze);
        for(int j=-1;j<=1;j+=2){
            V pin=c+X*73*j;
            Oval(pin,2.5f,2.5f,bronze);Oval(pin-Y*.6f,1,1,edge);
        }
        Line(c+new V(-74,-26),c+new V(74,-26),1,edge);
        GaugeMark(c+new V(-62,-10),22,true);GaugeMark(c+new V(-62,11),19,false);
        for(int i=0;i<6;i++){
            float x=-46+i*18+(i/2)*3;
            V bar=c+new V(x+9,-10);
            RectFill(bar,18,20,Hex("060709"));
            RectFill(bar,17,17,Hex("3c2a24"));
            if(i<shownHp){
                float beat=reduced?0:shownHp<=2?.21f*Pow(Max(0,Sin(clockTime*6)),3):0;
                Color tone=Color.Lerp(Hex("c34534"),Hex("ffc181"),beat+(!reduced?Clamp01(hurtFlash*2):0));
                RectFill(bar,17,16,tone);RectFill(bar-Y*7,17,2,Hex("ed8962"));
                RectFill(bar+Y*7,17,3,Hex("742c25"));
            }else Line(bar+new V(-4,5),bar+new V(4,-5),1,bronze);
            V well=c+new V(-37+i*19.2f,11);
            RectFill(well,20,11,Hex("060709"));RectFill(well,17,8,Hex("303737"));
            if(i<shownInk){
                RectFill(well,17,8,Hex("65afa9"));RectFill(well-Y*3,17,2,Hex("c0dad0"));
            }
        }
        if(guard){
            V badge=c+new V(-62,-10);
            Ring(badge,12,12,2,cream);Glow(badge,22,21,Fade(gold,.52f));
            RectFill(c+new V(11,-22),114,2,cream);
        }
        if(!shopping){
            V rail=c+new V(0,23);
            RectFill(rail,143,3,Hex("433422"));
            if(charge>0)RectFill(rail-X*71.5f*(1-charge),143*charge,3,gold);
        }
    }
    void Hud(){
        if(tryingGun)RangeLabel();
        else{
        VitalSigns(new V(43,41));
        if(charge>=1){
            if(usingTouch)Stroke(new V(87,114),141,54,night);
            ShadowText(usingTouch?"Wipe":pad?"LT + RT":"Q + E",new V(87,usingTouch?114:97),18,gold);
        }
        V nav=new V(usingTouch?1149:1209,53);
        if(usingTouch){
            Stroke(new V(1232,53),76,59,night);
            Label("II",new V(1232,53),22,cream,0);
        }
        if(FloorMap)DrawFloorPlan();
        else if(CompassHere||usingTouch){
            Oval(nav,42,42,Fade(soot,.82f));Ring(nav,39,39,2.5f,stock);
            for(int i=0;i<16;i++){
                V d=Dir(i*PI/8);Line(nav+d*32,nav+d*37,2,Fade(stock,.72f));
            }
            int hop=NextHop();
            foreach(var d in street.doors){
                if(d.to>=16&&d.to<=18&&!peeled[d.to])continue;
                bool lead=d.to==hop&&!Locked(d);
                V tip=nav+d.dir*(lead?33:21);
                Line(nav,tip,7,night);Line(nav,tip,lead?5:3,lead?gold:cream);
                Oval(tip,8,8,night);Oval(tip,5,5,Locked(d)?red:lead?gold:won[d.to]?cyan:cream);
            }
            Oval(nav,11,11,night);Oval(nav,7,7,gold);
            ShadowText(usingTouch?"Map":pad?"Y":Inside(new V(1209,61),99,111)?"Map":"Tab",nav+Y*53,16,cream);
        }
        if(InRun){JourneyHUD();CopyHint();}
        if(!DistrictPrompt()){
        if(post&&clear&&!delivered[room]&&V.Distance(hero,address)<146)
            {
                V at=P(hero)+Y*59;
                if(room==1&&guard)ShadowText("Shield intact",at,19,cream);
                else Hint(at,UseKey,room==1?"Noi    Block one hit":room==5?"Lek    Safe rail crossing":"Dao    Slow nearby bullets",room==6?3:2);
            }
        else if(!InRun&&(room>=20||room==1))WatchPrompt();
        }
        NextClip();
        }
        if(!services&&(room!=19||InRun)){
            var gun=pack[slot];
            V stock=new V(1126,656);
            Glow(stock+X*46,203,103,Fade(night,.94f));
            Sprite("rack"+gun.id,stock,112,0,-.16f);
            ShadowText(gun.ammo.ToString(),new V(1245,655),42,gun.ammo*4<gun.max?red:cream,2,1);
            if(!InRun&&!usingTouch&&gun.ammo==0&&pack.Count>1)Keycap(pad?"RB":"R",stock-X*85,47);
            if(gun.id==0){
                for(int i=0;i<12;i++){
                    float r=(i-5.5f)*.056f;
                    V z=new V(1164+Sin(r)*256,691-(1-Cos(r))*204);
                    int rounds=gun.load>0?FloorToInt(12*(1-gun.load/.7f)):gun.clip;
                    Color c=i<Min(rounds,gun.ammo)?gun.load>0?cyan:rounds<=3?red:gold:Hex("51465a");
                    bool bell=gun.load<=0&&i<Min(rounds,gun.ammo)&&(gun.hammer+rounds-i)%6==0;
                    RectFill(z,12,21,night,-r);RectFill(z,8,16,bell?cream:c,-r);
                    if(bell)Star(z-Y*6,6,gold,r);
                    Line(z-X*4+Y*4,z+X*4+Y*4,2,night);
                }
                if(gun.load>0){V p=P(hero)+Y*15;Ring(p,22,8,2,soot);Ring(p,22,8,2,cyan,-PI*.5f,2*PI*(1-gun.load/.7f));}
            }else{
                float f=gun.load>0?1-Clamp01(gun.load/.7f):(float)gun.ammo/Max(1,gun.max);
                Stroke(new V(1164,687),211,14,night);
                if(f>0)RectFill(new V(1081+83*f,687),166*f,5,gun.load>0?cyan:gun.color);
            }
        }
        if(arena&&!clear&&giant!=null)BossStrip();
        else if(postTime>0){
            string words=note.Replace("   /   ","  ").Replace(" / ","  ");
            float size=Min(22,545/Max(1,Measure(words,1)));
            V p=new V(640,44-(reduced?0:16*Clamp01(1-postTime*4)));
            Stroke(p,Measure(words,size)*1.14f+65,48,night);Label(words,p,size,gold);
        }
        if(usingTouch){
            for(int i=0;i<4;i++){V p=ActionPoint(i);Stroke(p,119,62,night);Label(i==0?"Use":i==1?"Lift":i==2?"Print":"Roll",p,22,cyan,0);}
            if((tryingGun||pack.Count>1)&&!services&&(room!=19||InRun))Sprite("dart",new V(1067,656),26,0,0,false,gold);
        }
    }
}
