using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using System.Collections;
using System.IO;
using System.Collections.Generic;
using V=UnityEngine.Vector2;

public partial class Misprint {
    bool testInput;
    Keyboard testKeys;Mouse testMouse;Gamepad testPad;Touchscreen testScreen;
    // Only the local Unity input system receives these test events. No OS input.
    IEnumerator ControlCheck(){
        var eof=new WaitForEndOfFrame();
        InputSystem.settings.backgroundBehavior=InputSettings.BackgroundBehavior.IgnoreFocus;
        var kb=testKeys=InputSystem.AddDevice<Keyboard>();
        var mouse=testMouse=InputSystem.AddDevice<Mouse>();
        var controller=testPad=InputSystem.AddDevice<Gamepad>();
        var lines=new List<string>();
        int errors=0;
        void Check(bool pass,string label){
            lines.Add((pass?"PASS ":"FAIL ")+label+"    "+state);
            if(!pass){errors++;Debug.LogError("Failed control "+label+" state "+state+" pointer "+pointer);File.WriteAllLines(Path.Combine(take,"Controls.txt"),lines);}
        }
        void Keys(params Key[] keys)=>InputSystem.QueueStateEvent(kb,new KeyboardState(keys));
        void Pad(GamepadState value)=>InputSystem.QueueStateEvent(controller,value);
        void Click(float x,float y,bool down=true){
            V pos=new V(Screen.width*.5f+(x-640)*scale,Screen.height*.5f+(360-y)*scale);
            InputSystem.QueueStateEvent(mouse,new MouseState{position=pos}.WithButton(MouseButton.Left,down));
        }
        void Page(string name){
            // Hidden players have no presentable swap chain. Verify the actual
            // RawImage, its canvas fit, and the pixels bound to that display.
            Canvas.ForceUpdateCanvases();
            var front=display.texture as RenderTexture;
            if(!display.isActiveAndEnabled||front==null||!front.IsCreated()){
                Check(false,name+" active canvas");return;
            }
            var rect=display.rectTransform.rect;
            Check(Mathf.Abs(rect.width-1280*scale)<1&&Mathf.Abs(rect.height-720*scale)<1
                &&display.canvas.renderMode==RenderMode.ScreenSpaceOverlay
                &&display.mainTexture==front,name+" canvas fit");
            var page=new Texture2D(front.width,front.height,TextureFormat.RGB24,false);
            var active=RenderTexture.active;RenderTexture.active=front;
            page.ReadPixels(new Rect(0,0,page.width,page.height),0,0,false);
            RenderTexture.active=active;page.Apply();
            File.WriteAllBytes(Path.Combine(take,name+".jpg"),page.EncodeToJPG(94));
            int light=0,dark=0;
            for(int y=0;y<page.height;y+=8)for(int x=0;x<page.width;x+=8){
                float v=page.GetPixel(x,y).grayscale;
                if(v>.35f)light++;if(v<.2f)dark++;
            }
            if(name=="Vault"||name=="After the reel"){
                // The unlit negative space above the lamp must contain both reel rims.
                foreach(int x0 in new[]{592,688}){
                    int brass=0;
                    for(int x=x0-32;x<x0+32;x++)for(int y=145;y<208;y++){
                        Color c=page.GetPixel(x*page.width/1280,(719-y)*page.height/720);
                        if(c.r>.54f&&c.r>c.b*1.35f)brass++;
                    }
                    Check(brass>130,name+" visible reel at "+x0+" pixels "+brass);
                }
            }
            Check(light>65&&dark>150,name+" display "+light+" "+dark);Destroy(page);
        }
        yield return eof;yield return eof;yield return eof;
        Page("Menu");
        Keys(Key.DownArrow);yield return eof;Keys();yield return eof;
        Check(choice==1,"Keyboard focus");
        Keys(Key.UpArrow);yield return eof;Keys();yield return eof;
        Click(250,476);yield return eof;
        Check(state==State.Help,"Mouse help");
        Keys(Key.DownArrow);yield return eof;Keys();yield return eof;
        Check(state==State.Help&&lesson==3,"Change demonstration");Page("Demo");
        Click(250,476,false);Keys(Key.Space);yield return eof;
        Check(state==State.Help&&lesson==2,"Space demonstrates the roll");Keys();yield return eof;
        Keys(Key.Escape);yield return eof;
        Check(state==State.Title,"Back to title");Keys();yield return eof;
        Click(241,620);yield return eof;
        Check(state==State.Credits&&bylines.Count>0,"Shared credits");Page("Credits");
        Click(241,620,false);yield return eof;
        Keys(Key.Escape);yield return eof;Keys();yield return eof;
        Check(state==State.Title,"Return from credits");
        int beforeRange=edition;var savedPlate=tomorrow;
        Keys(Key.G);yield return eof;Keys();yield return eof;
        Check(state==State.Rack&&prior==State.Title,"Title rack");Page("StartRack");
        Keys(Key.Enter);yield return eof;Keys();yield return eof;
        Check(tryingGun&&state==State.Game&&pack[slot].id==0,"Try the clock gun");Page("Trial");
        Check(loaded?.lines.Count==5&&!openingShot,"A fresh fan for the range");
        TickFire(true,0);
        Check(loaded==null&&darts.Count==5,"The trial gun releases its five lanes");
        Keys(Key.R);yield return eof;Keys();yield return eof;
        Check(tryingGun&&pack[slot].id==1&&runner==1,"Switch to Air Mail in range");
        Check(loaded?.lines.Count==5&&darts.Count==0,"Switching resets the trial");
        Keys(Key.Escape);yield return eof;Keys();yield return eof;
        Check(!tryingGun&&state==State.Rack&&rackPick==1&&beforeRange==edition,"Range preserves edition");
        Check(loaded==null&&tomorrow==savedPlate,"Range leaves tomorrow alone");
        Keys(Key.Escape);yield return eof;Keys();yield return eof;
        Click(257,404);yield return eof;
        Check(state==State.Story,"Mouse new run");
        Click(257,404,false);sceneTime=.85f;yield return eof;Page("Alarm");
        Click(257,404,false);Keys(Key.Space);yield return eof;
        Check(state==State.Game&&room==0&&hp==6,"Skip intro");
        Keys();yield return eof;
        Page("Depot");
        Keys(Key.G);yield return eof;Keys();yield return eof;
        int previous=rackPick;
        Keys(Key.RightArrow);yield return eof;Check(state==State.Rack&&rackPick==(previous+1)%24,"Inspect next gun");
        Keys();Click(1181,540);yield return eof;Click(1181,540,false);yield return eof;
        Check(state==State.Rack&&rackPick==23,"Last weapon on pegboard");Page("Rack");
        Keys();yield return eof;Keys(Key.Escape);yield return eof;Keys();yield return eof;
        Keys(Key.F);yield return eof;
        Check(shopping,"Open crew desk");
        Keys();yield return new WaitForSecondsRealtime(.29f);yield return eof;
        Page("Counter");
        bool savedPip=crewPip;crewPip=false;
        Click(641,333);yield return eof;Click(641,333,false);yield return eof;
        Check(shopping&&runner==0,"Locked shift keeps current runner");Page("Locked");
        crewPip=true;yield return new WaitForSecondsRealtime(.19f);
        Click(641,333);yield return eof;Click(641,333,false);yield return eof;
        Check(!shopping&&runner==1,"Take Pip's shift with pointer");
        Page("Pip");
        Keys(Key.F);yield return eof;Keys();yield return new WaitForSecondsRealtime(.28f);
        Keys(Key.LeftArrow);yield return eof;Keys();yield return eof;
        Keys(Key.Enter);yield return eof;Keys();yield return eof;
        Check(!shopping&&runner==0,"Hand back to the courier with keyboard");
        crewPip=savedPip;
        Keys(Key.F);yield return eof;Keys();yield return new WaitForSecondsRealtime(.29f);yield return eof;
        Check(shopping,"Reopen desk for the courier");
        Keys(Key.Escape);yield return eof;
        Check(!shopping,"Close crew desk");
        Keys();yield return eof;
        Keys(Key.Tab);yield return eof;
        Check(state==State.Map,"Open map");
        Check(!studioPage&&InRun&&book.floors.Length==6,"Station and six floors");Page("Map");Keys();yield return eof;
        Keys(Key.RightArrow);yield return eof;Check(studioPage&&state==State.Map,"Switch to floor route");Page("StudioMap");
        Keys();yield return eof;Click(533,61);yield return eof;
        Check(!studioPage&&state==State.Map,"Return to station");Click(533,61,false);yield return eof;
        Keys(Key.Tab);yield return eof;
        Check(state==State.Game,"Back from map");Keys();yield return eof;
        Check(NextHop()==1,"Compass leads north to market");
        int initialAmmo=pack[slot].ammo;
        Click(1209,53);yield return eof;
        Check(state==State.Map,"Click compass");
        Click(1209,53,false);yield return eof;
        Keys(Key.Escape);yield return eof;Keys();yield return eof;
        Check(state==State.Game&&pack[slot].ammo==initialAmmo,"Map closes without firing");
        Keys(Key.Escape);yield return eof;Keys();yield return eof;
        Keys(Key.UpArrow);yield return eof;Keys();yield return eof;
        Keys(Key.Enter);yield return eof;Keys();yield return eof;
        Check(state==State.Pause&&quitting,"End run needs confirmation");
        Keys(Key.Escape);yield return eof;Keys();yield return eof;
        Check(!quitting&&choice==0&&state==State.Pause,"Cancel end run");
        Keys(Key.Enter);yield return eof;Keys();yield return eof;
        Page("Resumed");
        Check(state==State.Game&&activeHint.width>0,"Context prompt ready");
        Click(activeHint.center.x,activeHint.center.y);yield return eof;
        Check(shopping&&pack[slot].ammo==initialAmmo,"Click prompt without firing");
        Click(640,440,false);yield return new WaitForSecondsRealtime(.3f);yield return eof;
        Keys(Key.Escape);yield return eof;Keys();yield return eof;
        Check(!shopping&&state==State.Game,"Leave shop");
        if(pack.Count==0){Application.Quit(1);yield break;}
        int ammo=pack[slot].ammo;float origin=hero.x;
        Keys(Key.D);Click(902,367);yield return eof;
        Check(hero.x>origin&&pack[slot].ammo<ammo&&aim.x>.8f,"Strafe and aim");
        Keys(Key.D,Key.Space);Click(902,367,false);yield return eof;
        Check(roll>=0&&safe,"Roll");Keys();yield return eof;
        for(int i=0;i<63;i++)yield return eof;
        Check(roll<0&&rollCool<=0,"Roll recovery");
        Pad(new GamepadState{leftStick=V.up,rightStick=V.left});yield return eof;
        Check(pad&&move.y<-.8f&&aim.x<-.8f&&fire,"Twin sticks");
        Pad(new GamepadState{leftTrigger=.95f});yield return eof;
        Check(lift,"Left trigger");
        Pad(new GamepadState{rightTrigger=.95f});yield return eof;
        Check(printTimer>0&&ink==3,"Right trigger");
        Pad(new GamepadState().WithButton(GamepadButton.South));yield return eof;
        Check(roll>=0&&safe,"Gamepad roll");
        Pad(new GamepadState().WithButton(GamepadButton.Start));yield return eof;
        Check(state==State.Pause,"Pause");Page("Pause");
        Pad(default);yield return eof;
        Pad(new GamepadState().WithButton(GamepadButton.South));yield return eof;
        Check(state==State.Game,"Resume");
        Pad(default);yield return eof;
        Keys(Key.D);yield return eof;
        for(int i=0;i<180&&hero.x<330;i++)yield return eof;
        Keys(Key.W);yield return eof;
        for(int i=0;i<236&&hero.y>-267;i++)yield return eof;
        Check(hero.y<-160,"Pass east side of stand");
        Keys(Key.A);yield return eof;
        for(int i=0;i<181&&hero.x>5;i++)yield return eof;
        Keys(Key.W);yield return eof;
        for(int i=0;i<191&&room==0;i++)yield return eof;
        Keys();yield return eof;
        Check(room==1&&!clear,"Walk north into Ink Market");
        for(int i=0;i<57;i++)yield return eof;
        Page("Street");
        Check(NextHop()==2&&LegNow.right==12,"Market offers two branches");
        Check(LegNow.west[4]==16&&LegNow.east[4]==16&&LegNow.nodes.Length==20,"Both paths reach the projector");
        Check(foes.Count>0,"Encounter boots");
        rollPressed=printDown=lift=swapPressed=false;activeHint=default;
        Check(TouchAction(new V(1152,600),true)&&rollPressed&&!printDown,"Roll edge never prints");
        rollPressed=false;
        Check(TouchAction(new V(1245,655),true)&&!rollPressed&&!printDown,"Ammunition ignores gestures");
        Check(!TouchAction(new V(226,633),true)&&!swapPressed,"Move beside swap");
        charge=1;Check(TouchAction(new V(87,114),true)&&lift&&printDown,"Wipe triggers together");
        lift=printDown=fire=false;move=V.zero;
        NewRun();GiveGun(4);slot=0;Change(State.Pause);yield return eof;
        Keys(Key.R);yield return eof;Keys();yield return eof;
        Check(slot==1&&state==State.Pause,"Swap at pause");Page("Pack");
        Keys(Key.G);yield return eof;Keys();yield return eof;
        Click(709,134);yield return eof;Click(709,134,false);yield return eof;
        Keys(Key.Enter);yield return eof;Keys();yield return eof;
        Check(state==State.Pause&&slot==0,"Equip the inspected weapon");
        // Feed real touch events through the same Unity Input System path as a tablet.
        testScreen=InputSystem.AddDevice<Touchscreen>();
        void Finger(int id,float x,float y,UnityEngine.InputSystem.TouchPhase phase){
            V pos=new V(Screen.width*.5f+(x-640)*scale,Screen.height*.5f+(360-y)*scale);
            InputSystem.QueueStateEvent(testScreen,new TouchState{touchId=id,phase=phase,position=pos});
        }
        Enter(1,0);
        Finger(11,100,669,UnityEngine.InputSystem.TouchPhase.Began);yield return eof;
        Finger(11,159,669,UnityEngine.InputSystem.TouchPhase.Moved);
        Finger(12,1152,600,UnityEngine.InputSystem.TouchPhase.Began);yield return eof;
        Check(usingTouch&&move.x>.9f&&roll>=0&&slot==0&&!printDown,"Virtual touch runs and rolls together");
        Finger(11,159,669,UnityEngine.InputSystem.TouchPhase.Ended);
        Finger(12,1152,600,UnityEngine.InputSystem.TouchPhase.Ended);yield return eof;
        for(int i=0;i<49;i++)yield return eof;
        Finger(13,1245,655,UnityEngine.InputSystem.TouchPhase.Began);yield return eof;
        Check(slot==1&&!fire&&!rollPressed,"Tap equipped gun to swap");Page("Touch");
        Finger(13,1245,655,UnityEngine.InputSystem.TouchPhase.Ended);yield return eof;
        Finger(14,1149,53,UnityEngine.InputSystem.TouchPhase.Began);yield return eof;
        Check(state==State.Map,"Tap compass to map");
        Finger(14,1149,53,UnityEngine.InputSystem.TouchPhase.Ended);yield return eof;
        Finger(15,1175,63,UnityEngine.InputSystem.TouchPhase.Began);yield return eof;
        Check(state==State.Game,"Tap back to street");
        Finger(15,1175,63,UnityEngine.InputSystem.TouchPhase.Ended);yield return eof;
        Finger(16,1080,460,UnityEngine.InputSystem.TouchPhase.Began);yield return eof;
        Finger(16,1015,460,UnityEngine.InputSystem.TouchPhase.Moved);yield return eof;
        Check(aim.x<-.95f&&fire,"Drag to aim left on touch");
        Finger(16,1015,460,UnityEngine.InputSystem.TouchPhase.Ended);yield return eof;
        InputSystem.RemoveDevice(testScreen);testScreen=null;
        Keys();Pad(default);yield return eof;
        NewRun();won[2]=true;Enter(16,2);yield return new WaitForSecondsRealtime(.82f);yield return eof;Page("Projection room");
        hero=vaultCenter;yield return eof;
        Pad(new GamepadState().WithButton(GamepadButton.West));yield return eof;
        Check(opened[0]&&!claimed[0],"X starts the projector");
        Check(pad&&!usingTouch&&UseKey=="X","Controller replaces touch prompts");
        Pad(default);hero=Plinth(0);yield return new WaitForSecondsRealtime(.55f);yield return eof;
        Page("Vault");int chosen=picks[0];
        Pad(new GamepadState().WithButton(GamepadButton.West));yield return eof;
        Check(claimed[0]&&pack.Count==2&&pack[slot].id==chosen,"X takes and equips the prize");
        Pad(default);yield return eof;
        Pad(new GamepadState().WithButton(GamepadButton.RightShoulder));yield return eof;
        Check(slot==0,"RB cycles back to starter");
        yield return new WaitForSecondsRealtime(.54f);yield return eof;Page("After the reel");
        Pad(default);yield return eof;
        runner=0;NewRun();Enter(1,0);
        hero=address+Y*102;cam=hero;aim=X;guard=false;ink=5;
        yield return eof;Page("Closed stall");
        foes.Clear();ClearRoom();yield return new WaitForSecondsRealtime(.93f);yield return eof;
        Page("Noi");Check(FloorMap,"Campaign minimap active");
        int savedHealth=hp,savedInk=ink;
        hp=1;ink=2;yield return eof;Page("Last hit");hp=savedHealth;ink=savedInk;
        Pad(new GamepadState().WithButton(GamepadButton.West));yield return eof;
        Check(delivered[1]&&guard&&ink==4,"Tailor grants shield for two ink");
        Pad(default);yield return eof;
        Pad(new GamepadState().WithButton(GamepadButton.North));yield return eof;
        Check(state==State.Map&&studioPage,"Y opens the current floor");Page("District map");
        Pad(default);Change(State.Game);
        for(int i=0;i<book.floors.Length;i++){
            floorNo=i;int stop=LegNow.east[3];Enter(stop,LegNow.east[2]);Spawn();t=3.7f;
            yield return eof;Page("Crossing "+i);
            Change(State.Map);studioPage=true;yield return eof;Page("Floor "+i);Change(State.Game);
        }
        floorNo=0;
        Pad(default);yield return eof;
        Change(State.Game);
        foreach(int n in new[]{5,6}){
            floorNo=1;Enter(n,3);hero=address+Y*82;cam=hero;foes.Clear();ClearRoom();ink=6;
            yield return new WaitForSecondsRealtime(.9f);yield return eof;Page(n==5?"Lek":"Dao");
            Keys(Key.F);yield return eof;
            Check(delivered[n]&&ink==(n==5?4:3),"Resident exchange "+n);
            Keys();yield return eof;
        }
        floorNo=0;Enter(7,16);Change(State.Game);foes.Clear();ClearRoom();
        hero=street.doors[street.doors.Length-1].pos+Y*206;cam=hero;
        yield return new WaitForSecondsRealtime(1.4f);yield return eof;Page("Departure");
        NewRun();floorNo=4;Enter(37,-1);Change(State.Game);
        hp=1;hurt=0;guard=false;order='s';scars=0;Release(giant);
        shots[0].pos=hero;HostileTick();sceneTime=1.8f;yield return eof;Page("Tomorrow");
        Check(state==State.Lost&&tomorrow?.lines.Count==45,"The phone has the fatal spiral");
        NewRun();Enter(1,0);Spawn();hero=cam=V.zero;aim=X;t=3.5f;trainRide=-5;
        yield return eof;Page("First shot");
        FireCopy(0);for(int n=0;n<73;n++)TickCopy();
        yield return eof;Page("Reprint");
        Check(darts.Count>0&&loaded==null,"The stolen volley is moving");
        NewRun();floorNo=4;opponents[4]=0;Enter(37,-1);Change(State.Game);
        hero=new V(-480,195);giant.pos=new V(225,0);FrameDuel(true);
        order='s';giant.angle=Angle(hero-giant.pos);t=4;Release(giant);
        hurt=9;for(int j=0;j<195;j++)HostileTick();
        yield return eof;Page("Longwave");
        for(int i=0;i<6;i++){
            NewRun();floorNo=i;Enter(origins[i],-1);Spawn();
            hero=cam=V.zero;t=4;trainRide=-5;yield return eof;Page("Light "+i);
        }
        // Draw each outcome in succession to catch stale images after a change of runner.
        Change(State.Won);
        string[] outcomes={"Daybreak","DaybreakPip","DaybreakMin","Seven"};
        for(int i=0;i<outcomes.Length;i++){
            runner=i%3;plates=i==3?2:3;sceneTime=3;
            yield return eof;
            Check(rooftop && rooftop.name==outcomes[i],"Ending "+outcomes[i]);
            Page(outcomes[i]);
        }
        InputSystem.RemoveDevice(kb);InputSystem.RemoveDevice(mouse);InputSystem.RemoveDevice(controller);
        File.WriteAllLines(Path.Combine(take,"Controls.txt"),lines);
        Debug.Log("CONTROLS COMPLETE "+errors+" errors");
        Application.Quit(errors==0?0:1);
    }
}
