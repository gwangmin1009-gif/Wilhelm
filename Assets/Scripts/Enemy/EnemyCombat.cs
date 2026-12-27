using System;
namespace Nightwire {
public static class EnemyCombat {
    public static void Tick(GameManager g,EnemyController e,float dt){
        V d=e.last-e.Eye;var c=g.cfg;
        if(e.wind>0){
            if(e.wind>.16f)e.lockOn=e.last;
            e.wind-=dt;
            if(e.wind<=0){
                if(e.rifle)g.shots.Add(new ArrowProjectile(e.Eye,(e.lockOn-e.Eye).Unit*c.shotSpeed,0,0,true));
                else if((g.p.Hand-e.Eye).Len<1.85f && (g.p.pos.x-e.pos.x)*e.face>-.35f && g.map.Clear(e.Eye,g.p.Hand))g.Hurt();
                e.cool=e.rifle?.78f:.47f;e.flash=.14f;
            }
            return;
        }
        e.face=Maths.Sign(d.x);
        if(!e.rifle&&d.Len>1.45f){e.Move(e.last.x,c.chase,dt);return;}
        if(e.cool<=0){e.lockOn=e.last;e.wind=e.rifle?c.gunWindup:c.meleeWindup;}
    }
}
}