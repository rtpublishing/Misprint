using UnityEngine;
using V=UnityEngine.Vector2;
using static UnityEngine.Mathf;

public partial class Misprint {
    void BossStrip(){
        if(InRun){DrawJudgeBar();return;}
        float hpLeft=Clamp01(giant.hp/giant.max);
        int phase=giant.phase;
        Color palette=PhaseColor(giant);
        V c=new V(640,56);
        ShadowText(channelBoss?street.name:room==7?"Paper Hound":"The Editor",c-Y*27,25,cream,0);
        string cue=giant.state==Stun?"Stunned":phase==1?(usingTouch?"Lift":pad?"LT  Chill":"Q  Chill"):phase==2?(usingTouch?"Print":pad?"RT  Heat":"E  Heat"):"";
        if(cue!="")ShadowText(cue,c+new V(245,-26),17,palette,0,1);
        Stroke(c,651,22,soot,-.004f);
        RectFill(c,494,8,Hex("482537"));
        if(hpLeft>0)Stroke(c-X*(247*(1-hpLeft)),514*hpLeft,14,giant.flash>.075f?cream:palette);
        for(int i=-1;i<=1;i+=2){
            RectFill(c+X*i*82,4,13,night,.18f);
            Sprite("dart",c+X*i*266,21,0,0,i>0,stock);
        }
    }
}
