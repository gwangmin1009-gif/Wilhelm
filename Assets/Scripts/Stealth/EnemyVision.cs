using System;
namespace Nightwire {
public static class EnemyVision {
    public static float Exposure(GameManager g,EnemyController e){
        var p=g.p;int count=0;
        for(int k=0;k<3;k++){
            V mark=p.pos+new V(0,p.H*(.14f+.38f*k)),d=mark-e.Eye;
            if(d.Len>g.cfg.view)continue;
            if(e.face*d.x<d.Len*Maths.Cos(g.cfg.cone*.00872664626f))continue;
            if(g.map.Clear(e.Eye,mark))count++;
        }
        return count/3f;
    }
}
}