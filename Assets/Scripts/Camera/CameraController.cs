using System;
namespace Nightwire {
public class CameraController {
    public V center=new V(16,5);
    public const float Half=16;
    public void Tick(GameManager g,V aim,float dt){
        V pos=g.p.Hand;
        V target=pos+new V(0,1.2f)+(aim-center)*.24f;
        target.x=Maths.Clamp(target.x,Half,g.width-Half);target.y=Maths.Clamp(target.y,5,9);
        center=V.Lerp(center,target,dt*6);
        center.y=Maths.Clamp(center.y,pos.y-7.5f,pos.y+7.5f);
        center.x=Maths.Clamp(center.x,pos.x-13,pos.x+13);
        center.x=Maths.Clamp(center.x,Half,g.width-Half);center.y=Maths.Clamp(center.y,5,9);
    }
    public V Offset(GameManager g){
        V jitter=g.cfg.shake?new V(Maths.Sin(g.clock*192),Maths.Cos(g.clock*128))*(g.shake*.53f):new V();
        return center-new V(16,9)+jitter;
    }
}
}