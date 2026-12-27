using System;
namespace Nightwire {
[Serializable]
public class Rules {
    public float speed=8, jump=3.5f, gravity=34, fall=1.55f, coyote=.12f, buffer=.12f;
    public float dashRange=3, dashTime=.15f, cooldown=.6f, evade=.1f;
    public int health=1, enemyHP=2, heavyDamage=2, weakDamage=1, enemyDamage=1;
    public float chargeTime=.6f, arrowMin=18, arrowMax=45, recovery=.25f, drawMove=.65f, arrowGravity=15, lethal=.8f;
    public float view=10, cone=100, detect=.7f, close=.2f, decay=1.5f, search=5, alarm=8;
    public float patrol=1.25f, chase=5.8f, meleeWindup=.32f, gunWindup=.64f, shotSpeed=19;
    public float footstep=2.4f, landing=4, dashNoise=5, impact=7, stun=.24f, hitPause=.04f;
    public bool trajectory=true, shake=true, hitStop=true;
}
public struct V {
    public float x,y;
    public V(float x,float y){this.x=x;this.y=y;}
    public float Len => (float)Math.Sqrt(x*x+y*y);
    public V Unit => Len<.00001f ? new V(1,0):this*(1/Len);
    public static V operator +(V a,V b)=>new V(a.x+b.x,a.y+b.y);
    public static V operator -(V a,V b)=>new V(a.x-b.x,a.y-b.y);
    public static V operator *(V a,float n)=>new V(a.x*n,a.y*n);
    public static V Lerp(V a,V b,float t)=>a+(b-a)*Maths.Clamp(t,0,1);
}
public static class Maths {
    public static float Clamp(float n,float a,float b)=>Math.Max(a,Math.Min(n,b));
    public static float Sin(float v)=>(float)Math.Sin(v);
    public static float Cos(float v)=>(float)Math.Cos(v);
    public static int Sign(float x)=>x<0?-1:1;
}
public struct Controls {
    public int walk;
    public bool duck,jump,held,dash,press,release,cancel;
    public V aim;
}
}