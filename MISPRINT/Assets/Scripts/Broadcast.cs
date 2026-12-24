using UnityEngine;
using V=UnityEngine.Vector2;
using static UnityEngine.Mathf;

public partial class Misprint {
    Color parchment=>Hex("f3dfb9");
    Color soot=>Hex("110e0d");
    void SignalFloor(){
        if(room==19){
            V p=P(V.zero)-103*zoom*Y;
            Glow(p,306*zoom,280*zoom,Fade(accent,.33f));
            Sprite("etchz",p,288*zoom,0);
            for(int i=0;i<3;i++){
                V pos=P(new V(389*(i-1),i==1?372:-12));
                int channel=i==0?20:i==1?32:26;
                Color hue=won[channel+5]?mint:Hex(rooms[channel].col);
                Ring(pos,92*zoom,92*zoom,2,hue);
                Sprite("wake"+"gwo"[i]+1,pos,151*zoom,0,0,false,won[channel+5]?Fade(cream,.29f):Color.white);
                if(won[channel+5])Line(pos-X*83,pos+X*83,5,mint);
            }
        }
        if(room>19&&!arena){
            // The ticker stays at the edge, out of the line of fire.
            V top=P(new V(0,-street.h+61));
            if(top.y>60&&top.y<665){
                string item=room<26?"LOCAL NEWS           7:00 AM           LIVE":room<32?"ORDER  079            PICK UP AT WINDOW  3":"ON AIR             103.7 FM             LINE ONE";
                RectFill(top,638*zoom,38*zoom,soot);
                Label(item,top,20*zoom,accent);
            }
        }
        if(reduced)return;
        for(int i=0;i<37;i++){
            V p=new V(Repeat(i*641,street.w*2)-street.w,Repeat(i*247-t*46,street.h*2)-street.h);
            Line(P(p),P(p)-Y*(i%5+1),1.5f,Fade(accent,.47f));
        }
    }
    void Monitor(V pos,bool hot){
        Color c=hot?red:parchment;
        V q=pos-Y*25*zoom;
        RectFill(q,85*zoom,68*zoom,soot);
        RectFill(q,77*zoom,60*zoom,c);
        RectFill(q,73*zoom,56*zoom,night);
        if(!hot){
            Sprite("wake"+(room<26?'g':room<32?'o':'w')+1,q,52*zoom,0,0,false,Fade(cream,.85f));
            RectFill(q+new V(29,22)*zoom,6*zoom,3*zoom,mint);
        }
        for(int j=-4;j<=4;j++)RectFill(q+Y*j*5*zoom,(53+Sin(j*7+(reduced?0:t*13))*7)*zoom,2*zoom,Fade(c,hot?.47f:.17f));
        if(hot){Glow(q,52,51,Fade(red,.65f));Label("!",q,39*zoom,cream);}
    }
    void SignalTitle(){
        Painting(ref shutter,"Shutter");
        if(!reduced){
            float t=clockTime;
            Glow(new V(1116,395),89,80,Fade(Hex("bad3dd"),.09f+.035f*Sin(t*3)));
            Glow(new V(904,158),135,128,Fade(Hex("ffcd88"),.13f+.01f*Sin(t*13)));
            for(int i=0;i<58;i++){
                V q=new V(1156+(i*67)%124,Repeat(t*(207+i%5*32)+i*113,641));
                Line(q,q+new V(-2,17),1.2f,Fade(cream,.29f));
            }
            for(int i=0;i<9;i++){
                float u=Repeat(t*.84f+i*.347f,1);
                Ring(new V(76+i*145,664+(i*37)%54),4+24*u,1+5*u,1.3f,Fade(stock,.45f*(1-u)));
            }
        }
        for(int i=0;i<4;i++)MenuLine(i,new V(241,404+72*i),i==0?"WAKE UP":i==1?"CONTROLS":i==2?"GUN RACK":"CREDITS");
        Preferences();
    }
    // Only a completed delivery carries the runner into the next minute.
    Texture2D rooftop;
    string RooftopKey=>plates!=3?"Seven":runner==1?"DaybreakPip":runner==2?"DaybreakMin":"Daybreak";
    void Daybreak(){
        string key=RooftopKey;
        if(rooftop && rooftop.name!=key)rooftop=null;
        Painting(ref rooftop,key);
        if(plates!=3)return;
        float dawn=reduced?1:SmoothStep(0,1,Clamp01((sceneTime-1.16f)/1.7f));
        RectFill(mid,1280,720,Fade(Hex("101725"),.25f*(1-dawn)));
        Glow(new V(880,119),370,233,Fade(Hex("ffda9e"),.13f*dawn));
    }
    Texture2D bedside;
    // Keep the clock and glass in register when the same shot returns.
    void Alarm(bool again){
        if(bedside==null)bedside=Resources.Load<Texture2D>("Streets/Alarm");
        InitPaving();backdrop.mainTexture=bedside;StreetPlate(V.zero,640,360);
        V glass=new V(774,339);
        if(again&&InRun&&tomorrow!=null){MorningReplay(glass);return;}
        float beat=reduced?1.31f:Max(0,sceneTime-.31f);
        float live=reduced?1:Clamp01(beat*8);
        if(live>0){
            int start=(again?views:previousViews)%3;
            float u=Repeat(beat,1.74f);
            char person="chui"[(start+FloorToInt(beat/1.74f))%4];
            int cel=u<.26f?0:u<.49f?1:u<.71f?0:u<1.16f?2:u<1.53f?3:0;
            float fade=reduced?1:Clamp01((1.74f-u)*9);
            float flicker=live*fade;
            float rise=(1-fade)*48;
            Sprite("Window",glass,284,489,0,false,Fade(Color.white,flicker));
            Oval(glass+Y*153,99,18,Fade(night,.61f*flicker));
            string key=celNames[person-'a',cel];
            float height=Min(297,274*stamps[key].h/stamps[key].w);
            Sprite(key,glass+Y*(155-height*.5f-rise),0,height,0,false,Fade(Color.white,flicker));
            if(cel==3&&person=='h'&&!reduced)Glow(glass+new V(75,-28),164,164,Fade(cream,Clamp01(1-(u-1.16f)*6)));
            Glow(glass-X*119,415,377,Fade(cyan,.213f*flicker));
            Glow(new V(418,351),176,160,Fade(Hex("b5cee1"),.14f*flicker));
            Oval(new V(382,303),1.55f,1.9f,Fade(cream,.88f*flicker));
            RectFill(new V(386,306),1.8f,3.7f,Fade(cream,.32f*flicker));
            RectFill(glass+new V(-129+129*u/1.74f,231),258*u/1.74f,3,Fade(cream,flicker));
        }
    }
    void SignalStory(){
        Alarm(false);
        Label(usingTouch?"Tap to skip":pad?"A   Skip":"Space   Skip",new V(1204,658),18,cream,0,1);
    }
    bool TelevisionStreet=>!InRun&&!tryingGun&&(room==1||room>=20&&room<38&&!arena);
    static readonly V[] sets={
        new V(-376,-274),V.zero,new V(-376,-274),new V(-252,-274),new V(-252,0),V.zero,
        new V(-252,0),new V(-252,0),V.zero,new V(-376,-274),new V(-252,-274),V.zero,
        new V(-376,-274),new V(-252,0),new V(-376,-274),new V(-376,-274),V.zero,V.zero
    };
    V TV=>room==1?new V(-376,-184):TelevisionStreet?sets[room-20]:V.zero;
    bool NearTV=>TelevisionStreet&&V.Distance(hero,TV)<138;
    void DrawTelevision(){
        V foot=P(TV),screen=foot-Y*30*zoom;
        Shadow(foot,56,13);
        Sprite("streetProp3",foot-Y*41*zoom,109*zoom,0,0,false,offer?Color.white:Hex("a9a19a"));
        bool on=offer;
        float spent=t-watchedAt;
        if(!on&&(reduced||spent>.36f))return;
        screen-=X*8*zoom;
        float gain=on?(reduced?1:SmoothStep(0,1,Clamp01((ClearAge-.04f)/.33f))):1-SmoothStep(0,1,spent/.36f);
        Glow(screen,61,44,Fade(cyan,.53f*gain));
        for(int i=-5;i<=5;i++){
            float width=(on?55:53*(.39f+gain*.61f))-(reduced?0:6*Sin(t*68+i*2.3f));
            RectFill(screen+Y*i*3*gain*zoom,width*zoom,1.4f,Fade(cream,on?.18f:.52f*gain));
        }
        if(!on){Star(screen,10*Sin(gain*PI),cream);return;}
        if(gain<.53f)return;
        PlayMark(screen,gain);
        float sign=reduced?1:Clamp01((V.Distance(hero,TV)-138)/32)*gain;
        if(!NearTV)ShadowText("Watch",foot-Y*(93+10*sign)*zoom,16,Fade(cream,sign));
    }
    void WatchPrompt(){
        if(channelBoss&&clear){Hint(new V(640,653),UseKey,"Back to Studio Row");return;}
        if(!offer||!NearTV)return;
        V p=new V(usingTouch?510:640,610);
        string gain=hp<6?(ShGap(false)>0?"Half a heart and ammo":"Half a heart"):"Ammo";
        Hint(p,UseKey,"Watch for "+gain.ToLowerInvariant());
        Stroke(p+Y*46,302,40,night,-.01f);
        Sprite("wake"+recommendation+1,p+new V(-118,46),0,42);
        Label("Extra enemy next fight",p+new V(17,46),18,gold,0);
    }
}
