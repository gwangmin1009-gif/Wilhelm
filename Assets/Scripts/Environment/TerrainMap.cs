using System;
using System.Collections.Generic;
namespace Nightwire {
public struct Slab {
    public float l,b,r,t;
    public bool grate;
    public Slab(float x,float y,float w,float h,bool open=false){l=x;r=x+w;b=y;t=y+h;grate=open;}
    // Parametric segment clipping. The first hit is in [0,1].
    static bool Clip(float a,float d,float lo,float hi,ref float near,ref float far){
        if(Math.Abs(d)<.000001f) return a>=lo && a<=hi;
        float u=(lo-a)/d,v=(hi-a)/d;
        near=Math.Max(near,Math.Min(u,v));far=Math.Min(far,Math.Max(u,v));return near<=far;
    }
    public float Cast(V a,V z){
        float near=0,far=1;
        return Clip(a.x,z.x-a.x,l,r,ref near,ref far)&&Clip(a.y,z.y-a.y,b,t,ref near,ref far)?near:2;
    }
}
public interface IPhysics {
    float Ray(V a,V b);
    float Sweep(V feet,float height,bool horizontal,float amount);
}
public class TerrainMap {
    public readonly List<Slab> walls=new List<Slab>();
    public IPhysics physics;
    public float Ray(V a,V b){
        if(physics!=null)return physics.Ray(a,b);
        float hit=2;
        foreach(var s in walls)if(!s.grate)hit=Math.Min(hit,s.Cast(a,b));
        return hit;
    }
    public bool Clear(V a,V b)=>Ray(a,b)>1;
    public bool Fits(V p,float height){
        foreach(var s in walls)if(!s.grate && p.x+.32f>s.l && p.x-.32f<s.r && p.y<s.t-.002f && p.y+height>s.b+.002f)return false;
        return true;
    }
    public float Sweep(V p,float h,bool horizontal,float d){
        if(physics!=null)return physics.Sweep(p,h,horizontal,d);
        foreach(var s in walls){
            if(s.grate)continue;
            if(horizontal){
                if(p.y>=s.t-.001f||p.y+h<=s.b+.001f)continue;
                if(d>0&&p.x+.32f<=s.l+.001f)d=Math.Min(d,s.l-p.x-.32f);
                if(d<0&&p.x-.32f>=s.r-.001f)d=Math.Max(d,s.r-p.x+.32f);
            }else{
                if(p.x+.32f<=s.l+.001f||p.x-.32f>=s.r-.001f)continue;
                if(d>0&&p.y+h<=s.b+.001f)d=Math.Min(d,s.b-p.y-h);
                if(d<0&&p.y>=s.t-.001f)d=Math.Max(d,s.t-p.y);
            }
        }
        return d;
    }
}
}