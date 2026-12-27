using System;
namespace Nightwire {
public sealed class ArrowProjectile {
    public V start,v,pos;
    public float age,gravity,charge;
    public bool hostile;
    public ArrowProjectile(V origin,V velocity,float drop,float draw,bool enemy=false){
        start=pos=origin;v=velocity;gravity=drop;charge=draw;hostile=enemy;
    }
    public V At(float t)=>start+v*t-new V(0,.5f*gravity*t*t);
    public V Direction=>(v-new V(0,gravity*age)).Unit;
    public float Trace(GameManager g,V end,out EnemyController target){
        float first=g.map.Ray(pos,end);target=null;
        if(!hostile)foreach(var e in g.guards){
            if(!e.Alive)continue;
            float q=e.Body.Cast(pos,end);
            if(q<first){first=q;target=e;}
        }
        return first;
    }
    public bool Tick(GameManager g,float dt){
        age+=dt;V end=At(age);
        var hit=Trace(g,end,out var enemy);
        if(hostile&&g.p.invincible<=0){
            float n=g.p.Body.Cast(pos,end);
            if(n<hit){g.Hurt();return true;}
        }
        if(hit<=1){
            pos=V.Lerp(pos,end,hit);
            if(enemy!=null)HealthSystem.Hit(g,enemy,this);
            else {
                g.Burst(pos,5,0);
                if(!hostile)g.Noise(pos,g.cfg.impact);
            }
            return true;
        }
        pos=end;return age>4||pos.y< -1;
    }
}
}