using System.Collections.Generic;
using UnityEngine;
using V=UnityEngine.Vector2;
using static UnityEngine.Mathf;

public partial class Misprint {
    // A volley belongs to a single release. Its score outlives individual
    // bullets, including the ones that already hit cover before the roll.
    [System.Serializable] struct Impression {
        public V offset;
        public float angle,speed,delay,bend;
    }
    [System.Serializable] class Plate {
        public List<Impression> lines=new List<Impression>();
    }
    class InkDart {
        public V pos,offset;
        public float angle,speed,wait,bend,age,damage,lifetime,height;
        public bool follow;
        public Foe inside;
        public Dictionary<Foe,float> hits;
    }
    enum DeliveryMode { Direct, Wide, Stream, Impact, Bank, Fuse }
    static DeliveryMode DeliveryFor(int id)=>id switch {
        2 or 9 or 18=>DeliveryMode.Wide,
        3 or 10 or 11=>DeliveryMode.Stream,
        7 or 13=>DeliveryMode.Impact,
        4 or 17=>DeliveryMode.Bank,
        6 or 12 or 14 or 16 or 19 or 23=>DeliveryMode.Fuse,
        _=>DeliveryMode.Direct
    };
    static bool CarriesPrint(DeliveryMode mode)=>mode==DeliveryMode.Bank||mode==DeliveryMode.Fuse||mode==DeliveryMode.Impact;
    static float PrintAngle(float a,bool wide)=>wide?a+.82f*Sin(a):a;
    const string MorningKey="Misprint.firstShot.v1";
    Plate writing,loaded,tomorrow;
    readonly List<InkDart> darts=new List<InkDart>();
    float copyLight;
    bool taughtCopy,openingShot;
    bool ReprintActive=>InRun||tryingGun;

    Plate RecordVolley(V pos,float angle,float speed,float bend,float delay){
        if(!ReprintActive)return null;
        writing??=new Plate();
        writing.lines.Add(new Impression{offset=pos,angle=angle,speed=speed,bend=bend,delay=delay});
        return writing;
    }
    // Keep the lanes of an advancing wall, the empty wedge of a ring and
    // the timing of a spiral. Scale space and time once, at capture.
    static Plate CutPlate(Plate source){
        if(source==null||source.lines.Count==0||source.lines.Count>96)return null;
        V center=V.zero,heading=V.zero;
        foreach(var b in source.lines){center+=b.offset;heading+=Dir(b.angle);}
        center/=source.lines.Count;
        float axis=heading.magnitude>.55f*source.lines.Count?Angle(heading):source.lines[0].angle;
        V along=Dir(axis),side=new V(-along.y,along.x);
        var result=new Plate();
        foreach(var b in source.lines){
            V d=V.ClampMagnitude((b.offset-center)*.4f,123);
            result.lines.Add(new Impression{offset=new V(V.Dot(d,along),V.Dot(d,side)),
                angle=b.angle-axis,speed=Clamp(b.speed*2.15f,520,1400),delay=b.delay/2.15f,bend=b.bend*2.15f});
        }
        return result;
    }
    void SaveFatal(Plate source){
        tomorrow=CutPlate(source);
        if(proof)return;
        if(tomorrow==null)PlayerPrefs.DeleteKey(MorningKey);
        else PlayerPrefs.SetString(MorningKey,JsonUtility.ToJson(tomorrow));
        PlayerPrefs.Save();
    }
    static bool GoodPlate(Plate plate){
        if(plate?.lines==null||plate.lines.Count<1||plate.lines.Count>96)return false;
        foreach(var b in plate.lines)
            if(!(b.speed>=520&&b.speed<=1400&&b.delay>=0&&b.delay<=2&&
                 Abs(b.angle)<100&&Abs(b.bend)<12&&b.offset.sqrMagnitude<15500))return false;
        return true;
    }
    void MorningLoad(){
        if(!proof&&PlayerPrefs.HasKey(MorningKey)){
            try{tomorrow=JsonUtility.FromJson<Plate>(PlayerPrefs.GetString(MorningKey));}
            catch(System.ArgumentException){tomorrow=null;}
            if(!GoodPlate(tomorrow)){tomorrow=null;PlayerPrefs.DeleteKey(MorningKey);}
        }
        loaded=InRun?tomorrow:null;
        openingShot=loaded!=null;
        taughtCopy=!proof&&PlayerPrefs.GetInt("Misprint.copied")!=0;
    }
    void ResetReprintRoom(){
        writing=null;copyLight=0;darts.Clear();
    }
    bool CopyShot(Slug b){
        if(!ReprintActive||!safe||loaded!=null||b.delay>0||state!=State.Game)return false;
        loaded=CutPlate(b.volley);
        if(loaded==null)return false;
        if(!taughtCopy&&!proof&&InRun)PlayerPrefs.SetInt("Misprint.copied",1);
        if(InRun)taughtCopy=true;
        copyLight=.42f;
        Sound("bell");Boom(b.pos,cyan,77);Burst(b.pos,cyan,7,144);
        Strike(hero,cyan,3,5,.023f,aim);
        return true;
    }
    void FireCopy(float angle,Round carrier=null){
        if(!ReprintActive||loaded==null||state!=State.Game||!foes.Exists(f=>!f.dead))return;
        var mode=DeliveryFor(pack[slot].id);
        if(CarriesPrint(mode)&&carrier==null)return;
        Plate plate=loaded;loaded=null;copyLight=0;
        if(openingShot&&InRun){
            tomorrow=null;openingShot=false;
            if(!proof){PlayerPrefs.DeleteKey(MorningKey);PlayerPrefs.Save();}
        }
        if(CarriesPrint(mode)){
            carrier.print=plate;
            LightPulse(hero,cyan,132,.14f);
        }else PrintAt(plate,hero,angle,mode,null);
    }
    void UnpackRound(Round s,Foe target=null){
        if(s.print==null)return;
        var plate=s.print;s.print=null;
        V spot=new V(s.x,s.y);
        if(!Floor(spot))spot=new V(s.x0,s.y0);
        PrintAt(plate,spot,s.a,DeliveryFor(s.id),target);
    }
    void PrintAt(Plate plate,V origin,float angle,DeliveryMode mode,Foe target){
        bool wide=mode==DeliveryMode.Wide,stream=mode==DeliveryMode.Stream,remote=CarriesPrint(mode);
        V along=Dir(angle),side=new V(-along.y,along.x);
        int count=plate.lines.Count;
        float damage=Min(47,61/Sqrt(count));
        var hits=new Dictionary<Foe,float>();
        // At contact let one lane strike the carrier's victim. The remaining
        // lanes must be able to leave its body, especially on huge bosses.
        if(remote&&target==null)foreach(var f in foes)
            if(!f.dead&&V.Distance(f.pos,origin)<=f.r+16){target=f;break;}
        int center=0;
        for(int i=1;i<count;i++)if(Cos(plate.lines[i].angle)>Cos(plate.lines[center].angle))center=i;
        for(int i=0;i<count;i++){
            var b=plate.lines[i];
            float speed=b.speed*(wide?1.22f:1);
            float wait=b.delay*(wide?.41f:1)+(stream?i*Min(.07f,.34f/Max(1,count-1)):0);
            darts.Add(new InkDart{pos=origin,offset=along*b.offset.x+side*b.offset.y*(wide?1.28f:1),
                speed=speed,angle=angle+PrintAngle(b.angle,wide),wait=wait,bend=b.bend,damage=damage,hits=hits,
                lifetime=wide?465/speed:1.56f,follow=stream&&i>0,height=remote?0:45,
                inside=i==center?null:target});
        }
        Sound("snap");Boom(origin,cyan,remote?94:68);
        LightPulse(origin,cyan,remote?356:238,.25f);
        Strike(origin,cyan,remote?4:2,remote?5:2,remote?.028f:.013f,along);
    }
    void TickCopy(){
        for(int i=darts.Count-1;i>=0;i--){
            var d=darts[i];
            if(d.wait>0){d.wait-=dt;continue;}
            if(d.follow){d.pos=hero;d.follow=false;}
            d.angle+=d.bend*dt;
            d.pos+=Dir(d.angle)*(d.speed*dt)+d.offset*(Clamp01((d.age+dt)*7)-Clamp01(d.age*7));
            d.age+=dt;
            if(d.age>d.lifetime||!Floor(d.pos)||ShotWall(d.pos,d.damage)){
                darts.RemoveAt(i);
                if(state!=State.Game)break;
                continue;
            }
            foreach(var f in foes){
                if(f.dead)continue;
                if((f.pos-d.pos).sqrMagnitude>(f.r+10)*(f.r+10)){
                    if(d.inside==f)d.inside=null;
                    continue;
                }
                if(d.inside==f)continue;
                d.hits.TryGetValue(f,out float priorDamage);
                float n=Min(d.damage,94-priorDamage);
                if(n>0){d.hits[f]=priorDamage+n;Hit(f,n);Burst(d.pos,cyan,3,94);}
                darts.RemoveAt(i);break;
            }
            if(state!=State.Game)break;
        }
        if(state!=State.Game)darts.Clear();
    }
    void DrawCopy(){
        if(!ReprintActive)return;
        foreach(var d in darts){
            if(d.wait>0)continue;
            V q=P(d.pos)-Y*(26+d.height*Clamp01(1-d.age*4))*zoom,v=Dir(d.angle);
            v=new V(v.x,v.y*.645f).normalized;
            V side=new V(-v.y,v.x);
            V tail=q-v*Min(36,d.age*552)*zoom;
            Line(tail,q,8*zoom,night);Line(tail,q,5*zoom,cyan);
            Line(tail+side*5*zoom,q,1.5f,stock);
            RectFill(q,14*zoom,14*zoom,night,Angle(v)+.7854f);
            RectFill(q,11*zoom,11*zoom,cyan,Angle(v)+.7854f);
            RectFill(q,6*zoom,6*zoom,cream,Angle(v)+.7854f);
        }
    }
    void DrawImprint(){
        if(!ReprintActive||loaded==null||clear)return;
        V at=P(hero);
        float rotation=Angle(aim);
        var mode=DeliveryFor(pack[slot].id);
        float radius=zoom*(120+(reduced?0:copyLight*115));
        V forward=Dir(rotation),side=new V(-forward.y,forward.x);
        bool compact=loaded.lines.Count<=7;
        if(compact&&roll<0)at-=Y*68*zoom;
        if(CarriesPrint(mode)&&roll<0){
            at=P(hero+forward*178)-Y*44*zoom;
            radius=zoom*44;
            Ring(at,radius+7,radius*.645f+5,2,cyan,rotation+.33f,5.62f);
        }
        int i=0;
        foreach(var b in loaded.lines){
            float reach=radius*(.99f-Min(.38f,b.delay*.45f));
            if(mode==DeliveryMode.Stream)reach+=32*zoom*(i++%3);
            V v=Dir(rotation+PrintAngle(b.angle,mode==DeliveryMode.Wide)+b.bend*.081f);
            V delta=v*reach+(forward*b.offset.x+side*b.offset.y)*(radius*.003f);
            delta.y*=.645f;v.y*=.645f;v.Normalize();
            V end=at+delta,from=end-v*(compact?16:7);
            Line(from,end,compact?5:3,night);Line(from,end,compact?2.8f:1.7f,cyan);
            if(compact){Oval(end,4,4,night);Oval(end,2.7f,2.7f,cream);}
        }
    }
    // The wake-up screen plays the lethal attack in reverse, then shows
    // the same lanes leaving the courier's gun in the new colour.
    void MorningReplay(V glass){
        float u=reduced?1.82f:Repeat(sceneTime,2.6f);
        bool incoming=u<.91f;
        float k=incoming?1-u/.91f:Clamp01((u-.91f)/1.05f);
        Color c=incoming?red:cyan;
        Sprite("Window",glass,284,489);
        RectFill(glass,284,489,Fade(night,.76f));
        Glow(glass,242,285,Fade(c,.16f));
        V hub=glass-Y*8;
        foreach(var b in tomorrow.lines){
            float phase=Min(.76f,b.delay*.74f);
            float r=Clamp01((k-phase)*1.2f);
            if(r<=0)continue;
            V v=Dir(b.angle-PI*.5f+b.bend*.15f*r);
            V point=hub+v*(22+87*r)+new V(b.offset.y,-b.offset.x)*.12f*r;
            V tail=point-v*(incoming?-1:1)*13;
            Line(tail,point,5,c);Oval(point,5,5,night);Oval(point,4,4,c);Oval(point,2,2,cream);
        }
        Star(hub,reduced?10:10+16*(1-k),cream);
        ShadowText("Tomorrow's first shot",glass+Y*183,19,cream);
    }
    void CopyHint(){
        if(room!=1||clear||taughtCopy||loaded!=null||t<1.45f||t>7||postTime>0)return;
        ShadowText("Roll through a bullet to copy the volley",new V(640,654),20,cream);
    }
}
