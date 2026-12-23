using System.Collections.Generic;
using UnityEngine;
using V=UnityEngine.Vector2;
using static UnityEngine.Mathf;

public partial class Misprint {
    const int BylineRows=5;
    int bylinePage;
    int BylinePages=>Max(1,(bylines.Count+BylineRows-1)/BylineRows);
    readonly List<(string name,string work)> bylines=new();

    void ReadBylines(){
        bylinePage=0;bylines.Clear();
#if UNITY_EDITOR
        var source=System.IO.File.ReadAllText(System.IO.Path.Combine(Application.dataPath,"../../CREDITS.md"));
#else
        var source=Resources.Load<TextAsset>("Credits").text;
#endif
        int row=0;
        foreach(string line in source.Split('\n')){
            if(!line.TrimStart().StartsWith("|")||row++<2)continue;
            var cells=line.Split('|');
            if(cells.Length==5)bylines.Add((cells[2].Trim(),cells[3].Trim()));
        }
    }
    void DrawBylines(){
        Painting(ref backRoom,"BackRoom");
        RectFill(mid,1280,720,Fade(night,.82f));
        BackLink();
        ShadowText("MISPRINT",new V(640,77),61,stock,2);
        Sprite("flourish",new V(640,123),240,20,0,false,red);
        int first=bylinePage*BylineRows,count=Min(BylineRows,bylines.Count-first);
        for(int i=0;i<count;i++){
            var credit=bylines[first+i];
            var at=mid+Y*((i-(count-1)*.5f)*86);
            Label(credit.name,at,Min(32,920/Max(1,Measure(credit.name,1,1))),gold,1);
            Label(credit.work,at+Y*31,Min(21,980/Max(1,Measure(credit.work,1,1))),stock,1);
        }
        if(BylinePages>1)ShadowText("<     "+(bylinePage+1)+" / "+BylinePages+"     >",new V(640,644),22,cream);
        ShadowText("Rising Tide Publishing",new V(640,684),17,stock);
    }
}
