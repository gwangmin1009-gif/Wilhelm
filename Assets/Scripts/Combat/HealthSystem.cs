namespace Nightwire {
public static class HealthSystem {
    public static void Hit(GameManager g,EnemyController e,ArrowProjectile a){
        bool stealth=!e.Engaged;
        g.stats.hits++;
        e.hp-=stealth?e.hp:a.charge>=g.cfg.lethal?g.cfg.heavyDamage:g.cfg.weakDamage;
        if(g.cfg.hitStop)g.freeze=g.cfg.hitPause;
        if(e.hp<=0){
            e.mode=Mode.Dead;g.Burst(a.pos,19,2);g.shake=.16f;
            if(stealth)g.stats.silent++;else g.stats.loud++;
            if(a.start.y>=e.pos.y+2)g.stats.above++;
        }else{
            e.stun=g.cfg.stun;e.wind=0;e.cool=.15f;g.Burst(a.pos,7,2);
        }
    }
}
}