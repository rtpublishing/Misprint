using UnityEngine;
using System.Collections.Generic;
using V=UnityEngine.Vector2;
using static UnityEngine.Mathf;

public partial class Misprint {
    [System.Serializable] class Stamp {
        public string key;
        public float x,y,w,h,advance;
        public V uv0,uv1;
    }
    [System.Serializable] class Index {public Stamp[] sprites;}
    Dictionary<string,Stamp> stamps=new Dictionary<string,Stamp>();
    Stamp[,] glyphs=new Stamp[3,128];
    Mesh sheet;
    Material colorPlate,backdrop;
    UnityEngine.UI.RawImage display;
    UnityEngine.Rendering.CommandBuffer pass;
    bool includeStreet;
    Camera lens;
    List<Vector3> verts=new List<Vector3>(32000);
    List<Vector2> uv=new List<Vector2>(32000);
    List<Color32> colors=new List<Color32>(32000);
    List<int> indices=new List<int>(48000);
    float scale;
    V cam,offset;
    static readonly V mid=new V(640,360),X=V.right,Y=V.up;
    static readonly Color night=Hex("090b1a"),cream=Hex("fff3cf"),red=Hex("ff384e"),gold=Hex("ffd034"),mint=Hex("83fac6"),cyan=Hex("4dfaff");
    static Color Hex(string s,float alpha=1){
        int i=s[0]=='#'?1:0;
        int value=0;
        while(i<s.Length){int ch=s[i++];value=(value<<4)+(ch<=57?ch-48:(ch|32)-87);}
        return new Color((value>>16)/255f,((value>>8)&255)/255f,(value&255)/255f,alpha);
    }
    static Color Fade(Color c,float alpha){c.a=alpha;return c;}
    static V Dir(float angle)=>new V(Cos(angle),Sin(angle));
    static float Angle(V d)=>Atan2(d.y,d.x);
    V P(V world)=>mid+offset+new V(world.x-cam.x,(world.y-cam.y)*.645f)*zoom;
    V World(V q)=>cam+new V(q.x-640-offset.x,(q.y-360-offset.y)/.645f)/(zoom*Framing);
    void InitDraw(){
        var texture=Resources.Load<Texture2D>("Ink");
        var table=JsonUtility.FromJson<Index>(Resources.Load<TextAsset>("Index").text);
        foreach(var s in table.sprites){
            stamps[s.key]=s;
            s.uv0=new V((s.x+.5f)/4096,1-(s.y+.5f)/4096);
            s.uv1=new V((s.x+s.w-.5f)/4096,1-(s.y+s.h-.5f)/4096);
            if(s.key.StartsWith("f")&&s.key.Length>3&&s.key[2]=='_')glyphs[s.key[1]-48,int.Parse(s.key.Substring(3))]=s;
        }
        var cast=JsonUtility.FromJson<Index>(Resources.Load<TextAsset>("Cast").text);
        foreach(var s in cast.sprites){
            s.uv0=new V(2+(s.x+.5f)/4096,1-(s.y+.5f)/4096);
            s.uv1=new V(2+(s.x+s.w-.5f)/4096,1-(s.y+s.h-.5f)/4096);
            stamps[s.key]=s;
            stamps["mask"+s.key]=new Stamp{w=s.w,h=s.h,uv0=s.uv0+X*2,uv1=s.uv1+X*2};
        }
        var go=new GameObject("Ink on paper",typeof(RectTransform),typeof(Canvas));
        var cv=go.GetComponent<Canvas>();cv.renderMode=RenderMode.ScreenSpaceOverlay;
        var surface=new GameObject("Finished page",typeof(RectTransform),typeof(CanvasRenderer),typeof(UnityEngine.UI.RawImage));
        surface.transform.SetParent(go.transform,false);
        display=surface.GetComponent<UnityEngine.UI.RawImage>();display.raycastTarget=false;
        var shader=Resources.Load<Shader>("InkScreen");
        colorPlate=new Material(shader){mainTexture=texture};backdrop=new Material(shader);
        colorPlate.SetTexture("_Cast",Resources.Load<Texture2D>("Cast"));
        var film=Resources.Load<Texture2D>("Projector");
        colorPlate.SetTexture("_FilmArt",film);
        if(film==null||!colorPlate.HasTexture("_FilmArt"))Debug.LogError("Film projector texture missing");
        stamps["Projector"]=new Stamp{w=1,h=1,uv0=new V(6,1),uv1=new V(7,0)};
        pass=new UnityEngine.Rendering.CommandBuffer{name="Pull both plates"};
        sheet=new Mesh{name="Late edition",indexFormat=UnityEngine.Rendering.IndexFormat.UInt32};sheet.MarkDynamic();
        var c=new GameObject("Midnight").AddComponent<Camera>();c.clearFlags=CameraClearFlags.SolidColor;c.backgroundColor=night;
        lens=c;c.cullingMask=0;c.orthographic=true;c.orthographicSize=360;
        c.gameObject.AddComponent<AudioListener>();
    }
    void Flush(){
        for(int n=0;n<2;n++){
            RectFill(new V(640,n==0?-1000:1720),6000,2000,night);
            RectFill(new V(n==0?-1000:2280,360),2000,6000,night);
        }
        sheet.Clear();sheet.SetVertices(verts);sheet.SetUVs(0,uv);sheet.SetColors(colors);sheet.SetTriangles(indices,0);
        int w=proof&&!testInput?(reel?1600:1280):Clamp(RoundToInt(1280*scale/16)*16,960,2560);
        if(plate==null||plate.width!=w){
            if(plate!=null){plate.Release();Destroy(plate);}
            plate=new RenderTexture(w,w*9/16,0,RenderTextureFormat.ARGB32);
            plate.name="City edition";plate.Create();display.texture=plate;
        }
        display.rectTransform.sizeDelta=new V(1280,720)*scale;
        pass.Clear();pass.SetRenderTarget(plate);
        pass.SetViewport(new Rect(0,0,plate.width,plate.height));
        pass.ClearRenderTarget(false,true,night);
        if(includeStreet){SetStreetLight();pass.DrawMesh(paving,Matrix4x4.identity,backdrop,0,0);}
        pass.DrawMesh(sheet,Matrix4x4.identity,colorPlate,0,0);
        Graphics.ExecuteCommandBuffer(pass);includeStreet=false;
        verts.Clear();indices.Clear();colors.Clear();uv.Clear();
    }
    void DotVertex(V p,V tex,Color32 c){verts.Add(new Vector3(p.x-640,360-p.y,0));uv.Add(tex);colors.Add(c);}
    void Quad(Stamp s,V center,float w,float h,float radians,bool flip,Color32 c){
        if(c.a==0||w<=0||h<=0)return;
        float co=Cos(radians),si=Sin(radians);
        V dx=new V(co,si)*(w*.5f),dy=new V(-si,co)*(h*.5f);
        int i=verts.Count;float x0=flip?s.uv1.x:s.uv0.x,x1=flip?s.uv0.x:s.uv1.x;
        DotVertex(center-dx-dy,new V(x0,s.uv0.y),c);DotVertex(center+dx-dy,new V(x1,s.uv0.y),c);
        DotVertex(center+dx+dy,new V(x1,s.uv1.y),c);DotVertex(center-dx+dy,new V(x0,s.uv1.y),c);
        indices.Add(i);indices.Add(i+1);indices.Add(i+2);
        indices.Add(i);indices.Add(i+2);indices.Add(i+3);
    }
    void Tri(V a,V b,V c,Color col){
        int i=verts.Count;V u=stamps["white"].uv0;
        DotVertex(a,u,col);DotVertex(b,u,col);DotVertex(c,u,col);
        indices.Add(i);indices.Add(i+1);indices.Add(i+2);
    }
    void Sprite(string name,V center,float width,float height,float radians=0,bool flip=false,Color? tint=null){
        if(!stamps.TryGetValue(name,out var s))return;
        if(height==0)height=width*s.h/s.w;
        if(width==0)width=height*s.w/s.h;
        Quad(s,center,width,height,radians,flip,tint??Color.white);
    }
    Dictionary<string,string> cutouts=new Dictionary<string,string>();
    void Keyline(string name,V center,float w,float h,float radians,bool flip,Color ink,float radius){
        if(!cutouts.TryGetValue(name,out var mask))cutouts[name]=mask="mask"+name;
        if(!stamps.TryGetValue(mask,out var s))return;
        if(w==0)w=h*s.w/s.h;else if(h==0)h=w*s.h/s.w;
        for(int j=0;j<8;j++)Quad(s,center+Dir(j*PI/4)*radius,w,h,radians,flip,ink);
    }
    void RectFill(V center,float w,float h,Color c,float radians=0)=>Quad(stamps["white"],center,w,h,radians,false,c);
    void Oval(V center,float rx,float ry,Color c,float radians=0)=>Quad(stamps["disc"],center,rx*2,ry*2,radians,false,c);
    void Glow(V center,float rx,float ry,Color c)=>Quad(stamps["glow"],center,rx*2,ry*2,0,false,c);
    void Line(V a,V b,float width,Color color)=>RectFill((a+b)*.5f,(b-a).magnitude+.5f,width,color,Angle(b-a));
    void Ring(V center,float rx,float ry,float thick,Color c,float start=0,float span=6.283185f){
        int n=Clamp(CeilToInt(Abs(span)*Sqrt(Max(Abs(rx),Abs(ry)))*.72f),5,90);
        V prev=center+new V(rx*Cos(start),ry*Sin(start));
        for(int i=1;i<=n;i++){float q=start+span*i/n;V p=center+new V(rx*Cos(q),ry*Sin(q));Line(prev,p,thick,c);prev=p;}
    }
    void Star(V center,float radius,Color c,float radians=0){
        V a=Dir(radians)*radius,b=new V(-a.y,a.x);
        Tri(center+a,center+b*.135f,center-b*.135f,c);Tri(center-a,center+b*.135f,center-b*.135f,c);
        Tri(center+b,center+a*.135f,center-a*.135f,c);Tri(center-b,center+a*.135f,center-a*.135f,c);
    }
    float Measure(string s,float size,int font=1){
        float w=0;foreach(char k in s)w+=(glyphs[font,k<127?k:63]?.advance??0);return w*size/64;
    }
    void Label(string text,V center,float height,Color color,int font=1,int align=0){
        float k=height/64,x=center.x-(align+1)*.5f*Measure(text,height,font);
        foreach(char ch in text){
            var s=glyphs[font,ch<127?ch:63];if(s==null)continue;
            if(ch!=' ')Quad(s,new V(x+(s.w*.5f-9)*k,center.y+2*k),s.w*k,s.h*k,0,false,color);
            x+=s.advance*k;
        }
    }
    void Ticket(V center,float w,float h,Color c){
        float d=Min(h*.22f,w*.22f);RectFill(center,w-2*d,h,c);
        V a=center-new V(w/2-d,h/2),b=center+new V(w/2-d,h/2);
        Tri(a,a+h*Y,a+h*Y-d*X,c);Tri(b,b-h*Y,b-h*Y+d*X,c);
    }
    void Register(V p,float r,Color c,float gap=0){
        Line(p-X*r,p+X*r,1.6f,c);Line(p-Y*r,p+Y*r,1.6f,c);
        Ring(p-X*gap,r*.66f,r*.66f,1.6f,gap>0?cyan:c);
        if(gap>0)Ring(p+X*gap,r*.66f,r*.66f,1.6f,red);
    }
}
