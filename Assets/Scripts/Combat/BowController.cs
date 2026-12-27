using System;
namespace Nightwire {
public static class BowController {
    public static ArrowProjectile Create(GameManager g){
        var p=g.p;var c=g.cfg;
        return new ArrowProjectile(p.Hand,(p.aim-p.Hand).Unit*(c.arrowMin+(c.arrowMax-c.arrowMin)*p.charge),c.arrowGravity,p.charge);
    }
    public static void Tick(GameManager g,Controls input,float dt){
        var p=g.p;p.aim=input.aim;p.reload-=dt;
        if(input.press&&p.reload<=0){p.drawing=true;p.charge=0;}
        if(input.cancel){p.drawing=false;p.charge=0;}
        if(!p.drawing)return;
        p.charge=Math.Min(1,p.charge+dt/g.cfg.chargeTime);
        if(input.release){
            var a=Create(g);g.shots.Add(a);g.stats.arrows++;p.recoil=.1f;
            g.Burst(p.Hand+a.Direction*.6f,3,0);
            p.drawing=false;p.charge=0;p.reload=g.cfg.recovery;
        }
    }
}
}