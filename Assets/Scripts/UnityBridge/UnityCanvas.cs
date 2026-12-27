using System.Collections.Generic;
using UnityEngine;
namespace Nightwire {
public sealed class UnityCanvas:Canvas2D {
    public readonly Mesh mesh=new Mesh{name="Nightwire dynamic geometry"};
    readonly List<Vector3> positions=new List<Vector3>(10000);
    readonly List<Color32> colors=new List<Color32>(10000);
    readonly List<int> tris=new List<int>(15000);
    struct Caption { public float x,y,size; public string label; public Color32 color; public bool center; }
    readonly List<Caption> captions=new List<Caption>();
    GUIStyle style;
    static Color32 Ink(int c,float alpha=1)=>new Color32((byte)(c>>16),(byte)(c>>8),(byte)c,(byte)(Mathf.Clamp01(alpha)*255));
    protected override void Begin(){positions.Clear();colors.Clear();tris.Clear();captions.Clear();}
    protected override void Quad(V a,V b,V c,V d,int color,float alpha){
        int i=positions.Count;var shade=Ink(color,alpha);
        positions.Add(new Vector3(a.x,a.y));positions.Add(new Vector3(b.x,b.y));
        positions.Add(new Vector3(c.x,c.y));positions.Add(new Vector3(d.x,d.y));
        for(int n=0;n<4;n++)colors.Add(shade);
        tris.Add(i);tris.Add(i+1);tris.Add(i+2);tris.Add(i);tris.Add(i+2);tris.Add(i+3);
    }
    protected override void End(){
        mesh.Clear();mesh.SetVertices(positions);mesh.SetColors(colors);mesh.SetTriangles(tris,0);
    }
    protected override void Text(float x,float y,float size,string label,int color,bool center){
        captions.Add(new Caption{x=x,y=y,size=size,label=label,color=Ink(color),center=center});
    }
    public void DrawText(Rect viewport){
        if(Event.current.type!=EventType.Repaint)return;
        if(style==null)style=new GUIStyle(GUI.skin.label){fontStyle=FontStyle.Bold,padding=new RectOffset(),wordWrap=false};
        float s=viewport.width/32;
        GUI.BeginGroup(new Rect(viewport.x,Screen.height-viewport.yMax,viewport.width,viewport.height));
        foreach(var cap in captions){
            style.alignment=cap.center?TextAnchor.MiddleCenter:TextAnchor.MiddleLeft;
            style.fontSize=Mathf.Max(5,Mathf.RoundToInt(cap.size*s));
            style.normal.textColor=cap.color;
            GUI.Label(new Rect((cap.x-(cap.center?12:0))*s,(17-cap.y)*s,24*s,2*s),cap.label,style);
        }
        GUI.EndGroup();
    }
}
}
