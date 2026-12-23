using UnityEngine;
using V=UnityEngine.Vector2;
using static UnityEngine.Mathf;

public partial class Misprint {
    float homeTime=-9,plateTime=-9;
    // The counter is part of the back wall. A slatted shutter rolls up after combat.
    void DrawMail(){
        if(!post)return;
        float z=zoom,h=184*z;
        V foot=P(address)-Y*34*z;
        bool paid=delivered[room],near=V.Distance(hero,address)<146;
        float open=!clear?0:reduced?1:SmoothStep(0,1,Clamp01((ClearAge-.1f)/.64f));
        float warmth=open*(paid?.34f:near?1:.81f);
        V counter=foot-Y*43*z,light=foot+new V(-63,-110)*z;
        Color amber=Hex("ffae4f");
        Shadow(foot,115,22);
        Glow(foot+Y*6*z,186*z,62*z,Fade(amber,.37f*warmth));
        Sprite(room==1?"kiosk0":room==5?"kiosk1":"kiosk2",foot-Y*h*.5f,h,h,0,false,Color.Lerp(Hex("6d7182"),Color.white,open));
        float low=115-80*open;
        for(int i=0;i<10;i++){
            float row=low-i*8;
            float size=Min(8,row-35);if(size<=0)break;
            V pos=foot+Y*(row-184-size*.5f)*z;
            RectFill(pos,121*z,(size+.5f)*z,Hex("211a18"));
            if(size>1)RectFill(pos,118*z,(size-1)*z,Hex(i%2==0?"49372b":"40332c"));
            if(size>3)RectFill(pos-Y*(size*.5f-1.3f)*z,116*z,1*z,Hex("926c49"));
        }
        if(open<1){
            V lip=foot+Y*(low-184)*z;
            RectFill(lip,126*z,5*z,Hex("291b16"));RectFill(lip,122*z,2*z,Hex("bd8b52"));
        }
        float shimmer=reduced?1:1+.06f*Sin(5*t)+.04f*Sin(11*t);
        Glow(light,72*z,79*z,Fade(amber,.64f*shimmer*warmth));
        Glow(light,18*z,22*z,Fade(cream,warmth));
        if(open>.01f&&!paid&&!reduced)for(int i=0;i<7;i++){
            float u=Repeat(i*.39f+t*.48f,1);
            V q=counter+new V(Sin(14*i+u)*73,37-u*69)*z;
            Oval(q,1.2f*z,1.4f*z,Fade(cream,.72f*Sin(u*PI)*open));
        }
        if(paid&&t-homeTime<.69f&&!reduced){
            float u=Clamp01((t-homeTime)/.69f);
            V q=V.Lerp(counter,P(hero)-Y*48*z,SmoothStep(0,1,u))-Y*Sin(PI*u)*72*z;
            Glow(q,58*z,57*z,Fade(amber,Sin(PI*u)));
            Sprite(room==1?"keepsake7":room==5?"safe3":"keepsake3",q,(39+14*Sin(u*PI))*z,0,-.22f+.5f*u,false,Fade(Color.white,Clamp01((1-u)*5)));
        }
    }
    void PlatePress(){
        if(street.bit==0)return;
        V q=P(street.plate);Color color=street.bit==1?cyan:gold;
        float age=t-plateTime;
        if(clear&&age>=1.4f)return;
        Shadow(q,99,36);
        Ring(q,97*zoom,46*zoom,3,Fade(color,.65f));
        for(int j=0;j<24;j++){
            float a=PI*j/12;
            V v=new V(Cos(a),Sin(a)*.47f);
            Line(q+v*79*zoom,q+v*92*zoom,2,Fade(color,.59f));
        }
        if(!clear){
            Glow(q,142*zoom,85*zoom,Fade(color,.27f));
            Sprite("plate",q-Y*15*zoom,97*zoom,0,-.06f,false,Fade(cream,.84f));
        }else if(age<1.4f){
            float u=Clamp01((age-.32f)/.95f),e=u*u*(3-2*u);
            V at=V.Lerp(q,new V(1110,45),e)-Y*(31+Sin(u*PI)*116);
            Glow(at,184,142,Fade(color,.62f*(1-u)));
            Sprite("plate",at,149-97*u,0,-.18f+e*.33f);
        }else Register(q,29*zoom,color);
    }
}
