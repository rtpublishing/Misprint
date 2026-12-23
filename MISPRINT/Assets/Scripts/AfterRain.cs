using UnityEngine;
using V=UnityEngine.Vector2;
using static UnityEngine.Mathf;
public partial class Misprint {
    // Print the foot of each silhouette first. Each broken line samples the same
    // frame as the body, from the shoes upwards, with wind rippling the surface.
    void WetPrint(string key,V at,float width,float height,bool flip,float alpha){
        if(!stamps.TryGetValue(key,out var src))return;
        if(width==0)width=height*src.w/src.h;
        if(height==0)height=width*src.h/src.w;
        int n=width>250?21:12;
        float count=1f/n,phase=reduced?0:t*4;
        float x0=flip?src.uv1.x:src.uv0.x,x1=flip?src.uv0.x:src.uv1.x;
        for(int j=0;j<n;j++){
            float v=j*count,v1=v+count*(j%3==0?.84f:1);
            float a=Lerp(src.uv1.y,src.uv0.y,v),b=Lerp(src.uv1.y,src.uv0.y,v1);
            Color32 tint=Fade(Color.white,alpha*(1-v*v)*(.72f+.25f*Sin(j*5.3f+phase)));
            V p=at+Y*(height*v)+X*(Sin(j*4.4f+phase)*2.8f-width*.5f);
            V d=X*width,u=Y*height*(v1-v);
            int i=verts.Count;
            DotVertex(p,new V(x0,a),tint);DotVertex(p+d,new V(x1,a),tint);
            DotVertex(p+d+u,new V(x1,b),tint);DotVertex(p+u,new V(x0,b),tint);
            indices.Add(i);indices.Add(i+1);indices.Add(i+2);indices.Add(i);indices.Add(i+2);indices.Add(i+3);
        }
    }
    void LightStreet(){
        if(InRun&&arena)StageLight();
        if(room==0){
            V origin=P(V.zero);
            foreach(float x in new[]{-183f,154f}){
                Glow(origin+new V(x,-124),93,104,Fade(Hex("ff6527"),.34f));
                Glow(origin+new V(x,28),80,49,Fade(Hex("ff7429"),.13f));
            }
            Glow(origin+new V(-14,43),279,102,Fade(Hex("ffb830"),.19f));
            Glow(origin+new V(410,-253),185,153,Fade(Hex("ffb637"),.23f));
        }
        foreach(var d in street.doors){
            V p=P(d.pos);
            if(p.x<-190||p.x>1470||p.y<-150||p.y>870)continue;
            Color c=Locked(d)?red:Hex(rooms[d.to].col);
            V dir=d.dir,perp=new V(-dir.y,dir.x);
            for(int j=-1;j<=1;j+=2){
                V u=p+perp*j*73*zoom;
                Glow(u,91*zoom,69*zoom,Fade(c,.46f));
                Oval(u,4*zoom,3*zoom,cream);
            }
        }
        V foot=P(hero);
        Glow(foot,172*zoom,87*zoom,Fade(safe?cyan:Hex("ffbf58"),safe?.36f:.12f));
        if(!reduced&&muzzle>.02f){
            V strike=foot+new V(aim.x,aim.y*.645f)*67*zoom;
            Glow(strike,223*zoom,125*zoom,Fade(gold,.41f*muzzle));
            Glow(strike,83*zoom,41*zoom,Fade(cream,.38f*muzzle));
        }
        if(reduced||Treasure||InRun&&room==0)return;
        if(street.world>0&&!services&&!tryingGun){Weather();return;}
        // Ringlets drift with the camera. Rain is below aiming lines and projectiles.
        bool indoor=room==8||room==9||room>=26;
        if(!indoor){
            for(int i=0;i<79;i++){
                V u=new V(Repeat(i*347.65f-cam.x*zoom-t*127,1380)-50,Repeat(i*i*39.57f-cam.y*.645f*zoom+t*701,829)-62);
                Line(u,u+new V(-2.2f,12.4f)*(i%4==0?1.5f:.78f),1,Fade(cream,i%3==0?.155f:.08f));
            }
            for(int j=0;j<27;j++){
                float step=t*1.12f+j*.618f,u=Repeat(step,1),s=Mathf.Floor(step);
                V world=new V(Repeat(j*281.7f+s*814,street.w*2)-street.w,Repeat(j*378+s*375.6f,street.h*2)-street.h);
                if(!Floor(world))continue;
                V p=P(world);
                if(p.x<0||p.x>1280||p.y<0||p.y>720)continue;
                Ring(p,zoom*(4+19*u),zoom*(1+6*u),1.2f,Fade(cream,(1-u)*.29f));
            }
        }
        if(!indoor&&(move.sqrMagnitude>.05f||roll>=0)){
            for(int k=1;k<4;k++){
                V p=P(tail[k*4])-Y*2;
                float u=Repeat(walk*.18f+k*.31f+t*.9f,1);
                Ring(p,zoom*(11+u*26),zoom*(4+u*10),safe?2:1.3f,Fade(safe?cyan:cream,(1-u)*(safe?.73f:.34f)),.13f,2.92f);
            }
        }
        for(int i=0;i<8;i++){
            float a=t*.72f+i*9,b=Sin(a*.61f);
            V p=new V(Repeat(i*359.2f-cam.x*zoom-t*44,1400)-60,Repeat(i*653.2f-cam.y*.645f*zoom+Sin(a)*27+t*17,810)-42);
            float d=Sin(a*2.7f+i),w=zoom*(17+6*b);
            Oval(p+new V(3,21+14*b),w*.5f,2,Fade(night,.28f));
            RectFill(p,w,Max(1,Abs(d)*w*.79f),Fade(cream,.35f),b*.8f);
            Line(p-X*w*.3f,p+X*w*.26f,1.4f,Fade(night,.43f));
        }
    }
    readonly Stamp serving=new Stamp();
    void Window(){
        if(InRun)return;
        V origin=P(V.zero);
        for(int i=1;i<=2;i++){
            float bob=reduced?0:Sin(t*(i==1?3:2)+i)*1.4f;
            bool courier=i==runner;
            V p=origin+new V(i==1?-58:68,-83+bob);
            var src=stamps[courier?"hero1x0":i==1?"pigeon0":"cat0"];
            float height=courier?115:106,cut=origin.y-66;
            float portion=Clamp01(.5f+(cut-p.y)/height);
            serving.uv0=src.uv0;serving.uv1=new V(src.uv1.x,Lerp(src.uv0.y,src.uv1.y,portion));
            Oval(new V(p.x,cut),36,4,Fade(night,.36f));
            Quad(serving,new V(p.x,cut-height*portion*.5f),height*src.w/src.h,height*portion,0,i==2,new Color32(255,231,200,255));
        }
        if(!reduced)for(int j=0;j<3;j++){
            float u=Repeat(t*.48f+j*.33f,1);
            V at=origin+new V(30+5*Sin(u*5),-82-u*53);
            Ring(at,3+4*u,7+5*u,1.4f,Fade(cream,.45f*(1-u)),PI*.47f,2.24f);
        }
    }
}
