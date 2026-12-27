using System.Collections.Generic;
namespace Nightwire {
public static class TrajectoryPreview {
    public static void Sample(GameManager g,List<V> points){
        points.Clear();var a=BowController.Create(g);float gap=0;
        for(int k=1;k<=300;k++){
            var z=a.At(k*GameManager.Dt);
            float f=a.Trace(g,z,out _);
            if(f<=1){points.Add(V.Lerp(a.pos,z,f));return;}
            gap+=(z-a.pos).Len;
            if(gap>=.37f){points.Add(z);gap-=.37f;}
            a.pos=z;
        }
    }
}
}