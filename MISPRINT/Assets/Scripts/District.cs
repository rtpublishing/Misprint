using UnityEngine;
using V=UnityEngine.Vector2;
using static UnityEngine.Mathf;
public partial class Misprint {
    Mesh paving;
    Texture2D block;
    Color accent;
    int lastBlock=-1;
    Vector3[] corners=new Vector3[4];
    void InitPaving(){
        if(paving==null){
            paving=new Mesh();
            paving.vertices=corners;paving.uv=new V[]{new V(0,1),new V(1,1),new V(1,0),new V(0,0)};
            paving.colors=new Color[]{Color.white,Color.white,Color.white,Color.white};
            paving.triangles=new int[]{0,1,2,0,2,3};
        }
    }
    void PrepStreet(){
        InitPaving();
        if(!study&&room!=lastBlock){
            var old=block;
            block=Resources.Load<Texture2D>(InRun&&room==0?"Streets/Terminal":Treasure?"Streets/Vault":room==0?"Streets/Dawn":"Streets/Block"+(street.art!=0?street.art:InRun&&room==19?7:room));
            backdrop.mainTexture=block;
            if(old!=null&&old!=block)Resources.UnloadAsset(old);
            lastBlock=room;
        }
        nextFlow=0;accent=Hex(street.col);trainTime=2.3f;trainX=-1590;
    }
    void StreetPlate(V center,float w,float h){
        corners[0]=new Vector3(center.x-w,h-center.y,0);corners[1]=new Vector3(center.x+w,h-center.y,0);
        corners[2]=new Vector3(center.x+w,-h-center.y,0);corners[3]=new Vector3(center.x-w,-h-center.y,0);
        paving.vertices=corners;paving.RecalculateBounds();includeStreet=true;
    }
    void DrawStreet(){
        V center=P(V.zero)-mid;
        float w=(street.w+512)*zoom,h=(Ceil(street.h*.645f)+420)*zoom;
        if(InRun&&room==0){w=1490*zoom;h=w*.56f;center-=Y*123*zoom;}
        else if(Treasure){w=820*zoom;h=w*.625f;center-=Y*43*zoom;}
        else if(room==0){w=672;h=w*992/1586;}
        backdrop.mainTexture=block;
        StreetPlate(center,street.flipX?-w:w,street.flipY?-h:h);
        PavementLight();
        if(Treasure){DrawTreasure();foreach(var d in street.doors)Door(d);return;}
        if(InRun&&room==0)DrawTerminal();
        InkMarks();PhaseClock();if(room==19&&!InRun)SignalFloor();DistrictFloor();
        if(street.kind=="tide"){
            for(int i=0;i<55;i++){
                V z=new V((i*728.27f+t*57)%2200-1100,(i*457.38f)%1700-850);
                if(OnGround(z))continue;
                V q=P(z);Line(q,q+X*(26+Sin(i+t*3)*15),1.5f,Fade(cyan,.28f));
            }
        }
        foreach(var b in street.belts){
            V centerB=P(b.Center);
            float length=(b.x2-b.x)*zoom,size=(b.y2-b.y)*.645f*zoom;
            RectFill(centerB,length,size,night);RectFill(centerB,length-5,size-8,Hex("182236"));
            for(float x=27+(t*102)%53;x<b.x2-b.x-27;x+=53){
                V at=centerB+X*b.dir*(x*zoom-length/2);
                RectFill(at,2,size-12,night);
                for(int s=-1;s<=1;s+=2)Line(at-X*b.dir*11+Y*s*12,at+X*b.dir*4,4,Fade(accent,.48f));
            }
            for(int j=-1;j<=1;j+=2)RectFill(centerB+Y*j*(size*.5f-4),length,3,Fade(cream,.33f));
        }
        if(room==4&&!clear){
            if(trainTime>=3.4f&&trainTime<4.6f){
                RectFill(P(V.zero),2540*zoom,116*zoom,Fade(red,.22f+.1f*Sin(36*t)));
                for(int j=-1;j<=1;j+=2)Line(P(new V(-1200,90*j)),P(new V(1200,90*j)),3,red);
                if(Abs(hero.y)<237)ShadowText("Train",P(new V(hero.x,-132)),20,gold);
                for(int j=-3;j<=3;j++)Sprite("dart",P(X*(j*275+Repeat(t*198,125))),38,0,0,false,gold);
            }
            if(trainTime>4.6f){
                V at=P(new V(trainX,0));
                Glow(at+X*424*zoom,290,77,Fade(gold,.53f));
                for(int j=-1;j<=1;j++){
                    V ctr=at+X*271*j*zoom;
                    RectFill(ctr+Y*27*zoom,271*zoom,66*zoom,Fade(night,.81f));
                    Sprite("tram",ctr-Y*22*zoom,285*zoom,0,-.111f);
                    for(int i=0;i<4;i++){
                        float u=Repeat(t*3+i*.25f,1);
                        Star(ctr+new V(-116-u*119,20+u*u*34)*zoom,11*(1-u),gold,.16f);
                    }
                }
            }
            if(delivered[5])for(int x=-890;x<=890;x+=135)for(int s=-1;s<=1;s+=2){
                V p=P(new V(x,s*69));Line(p,p+X*74*zoom,3,cyan);
            }
        }
        if(room==2||room==14){
            var a=street.span;V c=P(a.Center);
            float len=(a.y2-a.y)*.645f*zoom,width=(a.x2-a.x)*zoom;
            RectFill(c,width,len,bridge[room]?Hex("204857"):Fade(cyan,.06f));
            for(float j=-len/2;j<len/2;j+=21*zoom)RectFill(c+Y*j,width,2,Fade(cyan,bridge[room]?.35f:.13f));
            for(int j=-1;j<=1;j+=2)RectFill(c+X*j*width/2,2,len,Fade(cyan,.6f));
            if(!bridge[room])Label("E   PRINT SPAN",c,20,cyan);
        }
        if(arena){
            V c=P(V.zero);
            for(int i=0;i<12;i++){
                float a=PI*i/6+t*.052f;
                V axis=new V(Cos(a),Sin(a)*.645f);
                V z=c+axis*850*zoom;
                Glow(z,244*zoom,172*zoom,Fade(accent,.092f));
                if(i%3==0)Line(c+axis*515*zoom,z,1.8f,Fade(cream,.11f));
            }
        }
        foreach(var d in street.doors)Door(d);
        foreach(var b in streaks){V a=P(b.a),c=P(b.b);
            Line(a,c,33*zoom,Fade(night,Min(1,b.life)));Line(a,c,24*zoom,Fade(red,Min(.8f,b.life)));
            Line(a,c,6*zoom,Fade(cream,Min(.84f,b.life)));
        }
        if(services)ShopStreet();
        if(clear)DrawIssue();
        PlatePress();DrawMail();
        foreach(var b in street.cover){
            if(b.life<=0){Debris(b);continue;}
            V q=P(b.pos);Shadow(q,39,12);
            StreetObject(q,b);
        }
        if(!clear&&!arena&&foes.Count==0&&wave<street.waves.Length)foreach(var p in Lineup(street)[wave].sites){
            V a=P(p);Register(a,28,cream,delay*18);
            Ring(a,44,23,2,Fade(cream,.5f));
        }
    }
    void Shadow(V q,float w,float h){
        Oval(q+new V(w*.26f,h*.13f)*zoom,w*1.13f*zoom,h*1.04f*zoom,Fade(night,.42f),-.077f);
        Glow(q+Y*4,1.64f*w*zoom,2*h*zoom,Fade(Color.black,.76f));
        Oval(q,w*zoom,h*zoom,Fade(night,.58f));
    }
    void Envelope(V q,float w,Color c){
        RectFill(q,w+4,w*.59f+4,night);RectFill(q,w,w*.59f,c);
        for(int i=-1;i<=1;i+=2)Line(q+new V(.48f*i,-.26f)*w,q+Y*w*.055f,2,night);
        RectFill(q+Y*2,w*.21f,w*.21f,red,.78f);
    }
    void Door(Gate d){
        if(InRun){JourneyDoor(d);return;}
        bool torn=d.to>=16&&d.to<=18&&!peeled[d.to],locked=Locked(d);
        V at=P(d.pos),v=d.dir,perp=new V(-v.y,v.x);
        if(clear&&!locked&&ClearAge<.45f&&!reduced){
            float u=ClearAge/.45f;
            for(int i=-1;i<=1;i+=2){
                V pin=at+perp*i*68*zoom*SmoothStep(0,1,u);
                Line(pin,at+perp*i*68*zoom,7,night);
                Star(pin,13*Sin(PI*u),gold,u);
                Glow(pin,59,38,Fade(gold,.54f*Sin(PI*u)));
            }
        }
        bool small=at.x<40||at.y<65||at.x>1240||at.y>648;
        V pos=at-v*58*zoom;
        if(small){
            if(!clear||locked&&d.to<16||torn&&V.Distance(hero,d.pos)>260)return;
            V dir=pos-mid;
            pos=mid+dir*Min(534/Max(1,Abs(dir.x)),258/Max(1,Abs(dir.y)));
        }
        Color c=locked?(torn?cyan:red):won[d.to]?mint:gold;
        if(!small){
            Line(at-68*perp*zoom,at+68*perp*zoom,12*zoom,night);
            Line(at-67*perp*zoom,at+67*perp*zoom,5*zoom,c);
            Glow(at,101*zoom,65*zoom,Fade(c,.28f));
        }
        if(!clear)return;
        if(torn&&V.Distance(hero,d.pos)>285){if(!small)Label("///",pos,19,cyan);return;}
        bool close=V.Distance(hero,d.pos)<258;
        if(room==19)c=d.to==0?cream:won[d.to+5]?mint:Hex(rooms[d.to].col);
        pos.x=Clamp(pos.x,35,1245);pos.y=Clamp(pos.y,42,637);
        if(room==0&&v.y<0)pos.y=46;
        if(room==0&&v.y>0)pos.y=649;
        if(room==0&&v.x!=0){pos.y+=55;pos.x=v.x<0?46:1234;}
        V tip=pos+v*(reduced?0:Sin(t*3)*3);
        Sprite("dart",tip,32,0,Angle(v),false,c);
        if(!close&&room!=0&&room!=19&&!locked)return;
        string msg=torn?(pad?"LT  Peel":"Q  Peel"):locked?"Needs a plate":rooms[d.to].name;
        if(room==19)msg=d.to==0?"First Edition":d.to==20?"Local News":d.to==26?"Food Court":"Talk Radio";
        float w=Measure(msg,19,0);
        V label=pos-v*(v.x==0?29:w*.5f+24);
        if(v.y!=0&&Abs(label.x-P(hero).x)<95&&Abs(label.y-P(hero).y+42)<99)label.x+=135;
        label.x=Clamp(label.x,18+w/2,1262-w/2);
        ShadowText(msg,label,19,cream);
    }
}
