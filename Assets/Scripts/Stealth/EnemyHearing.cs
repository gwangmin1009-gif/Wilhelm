namespace Nightwire {
public static class EnemyHearing {
    public static void Listen(EnemyController e,V point,float radius,float time){
        if(!e.Alive||e.Engaged||(e.pos-point).Len>radius)return;
        e.last=point;e.timer=time;e.mode=Mode.Search;
        e.face=Maths.Sign(point.x-e.pos.x);
    }
}
}