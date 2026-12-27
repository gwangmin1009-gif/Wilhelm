using System;
using System.Collections.Generic;
using Nightwire;
class RouteTests {
    static GameManager g;
    static int frame;
    static void Step(Controls i){
        frame++;g.Tick(i);
        if(g.stats.alerts!=0||g.stats.deaths!=0)Fail("spotted");
        if(g.clear)return;
    }
    static void Fail(string msg){
        Console.WriteLine("FAIL {0} at {1} ({2:F1},{3:F1})",msg,frame,g.p.pos.x,g.p.pos.y);
        foreach(var e in g.guards)Console.WriteLine("{0} @ {1:F2},{2} dir {3} seen {4:F2}",e.mode,e.pos.x,e.pos.y,e.face,e.meter);
        throw new Exception(msg);
    }
    static void Go(float x,bool jump=false,bool down=false){
        for(int i=0;i<350;i++){
            float dx=x-g.p.pos.x;
            if(g.clear)return;
            if(Math.Abs(dx)<.04f&&g.p.ground&&(!jump||i>2))return;
            Step(new Controls{walk=Math.Abs(dx)<.04f?0:Math.Sign(dx),jump=i==0&&jump,held=true,duck=i==0&&down});
        }
        Fail("Go "+x);
    }
    static void Shoot(int n,int charge=69){
        EnemyController e=g.guards[n];
        if(!e.Alive)Fail("already dead");
        while(g.p.reload>0||g.freeze>0)Step(default);
        for(int i=0;i<charge;i++)Step(new Controls{press=i==0,aim=e.Eye});
        float speed=g.cfg.arrowMin+(g.cfg.arrowMax-g.cfg.arrowMin)*Math.Min(1,g.p.charge+GameManager.Dt/g.cfg.chargeTime);
        V aim=e.pos+new V(0,.84f);
        for(int i=0;i<6;i++){
            float t=(aim-g.p.Hand).Len/speed;
            aim=e.pos+new V(e.moving?e.face*t*g.cfg.patrol:0,(n==0?1.48f:.88f)+g.cfg.arrowGravity*t*t*.5f);
        }
        Step(new Controls{release=true,aim=aim});
        for(int i=0;i<150&&e.Alive;i++)Step(default);
        if(e.Alive)Fail("miss "+n);
        while(g.freeze>0)Step(default);
    }
    static void Run(int stage){
        g=new GameManager(new Rules(),null,stage);frame=0;
        if(stage==1){
            Shoot(0);Go(5,true);Go(9,true);Go(13);Shoot(1);Go(23);Go(30);
        }
        if(stage==2){
            Shoot(0);Go(5,true);Go(9,true);Shoot(1);Go(11,true);
            Go(17);Shoot(2);Go(22,true);Shoot(3);Go(31);Go(38);Go(42);Go(42,true,true);
        }
        if(stage==3){
            Shoot(0);Go(5,true);Go(9,true);Go(13,true);Shoot(1);Go(17);Shoot(2);
            Go(22,true);Shoot(3);Go(27);Go(32);Shoot(4);Go(38);Go(43,true);Shoot(5);Go(49);Go(54);Go(54,true,true);
        }
        if(!g.clear||g.Remaining>0)Fail("exit");
        Console.WriteLine("PASS stage {0} {1} frames, {2} hits, {3} alerts, {4} high",stage,frame,g.stats.hits,g.stats.alerts,g.stats.above);
    }
    public static int Main(){
        int fails=0;for(int n=1;n<=3;n++)try{Run(n);}catch(Exception){fails++;}
        return fails;
    }
}