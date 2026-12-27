using System;
using System.IO;
using Nightwire;
class Mechanics {
    static GameManager g;
    static int checks,bad;
    static void Check(string msg,bool condition){
        checks++;if(!condition)bad++;Console.WriteLine((condition?"PASS ":"FAIL ")+msg);
    }
    static void Frames(int n,Controls c=default){for(int j=0;j<n;j++)g.Tick(c);}
    static bool Near(float x,float y)=>Math.Abs(x-y)<.02f;
    static int Main(string[] args){
        g=new GameManager(new Rules());
        var e=g.guards[0];g.p.pos=new V(5.6f,0);
        float standing=EnemyVision.Exposure(g,e);g.p.crouch=true;
        Check("partial cover",standing>0&&standing<1);
        Check("crouch occlusion",EnemyVision.Exposure(g,e)==0);
        g.p.pos=new V(21,0);e.pos=new V(16,0);e.face=1;
        Check("solid wall blocks sight",EnemyVision.Exposure(g,e)==0);
        var bullet=new ArrowProjectile(e.Eye,new V(19,0),0,0,true);
        Check("wall blocks gunfire",bullet.Tick(g,.4f)&&g.dying<=0);
        g.Restart();e=g.guards[0];
        
        var arrow=new ArrowProjectile(new V(16,1),new V(45,0),0,1);
        Check("swept impact",arrow.Tick(g,.12f)&&Near(arrow.pos.x,18));
        Check("lure not player location",e.mode==Mode.Search&&Near(e.last.x,18)&&!e.Engaged);
        Check("sound alone cannot confirm a target",!g.guards[1].Engaged&&g.stats.alerts==0);
        Frames(40);Check("investigation",e.pos.x>13.1f);
        g.Restart();e=g.guards[0];g.p.pos=new V(13,5.8f);
        var down=new ArrowProjectile(g.p.Hand,new V(0,-45),15,.1f);
        Check("downshot through grate",down.Tick(g,.21f)&&!e.Alive&&g.stats.above==1&&g.stats.silent==1);
        g.Restart();e=g.guards[0];g.p.pos=new V(9,0);Frames(88);
        Check("alert",e.Engaged&&g.stats.alerts==1&&g.guards[1].mode==Mode.Patrol);
        HealthSystem.Hit(g,e,new ArrowProjectile(g.p.Hand,new V(1,0),15,.13f));
        Check("weak combat shot and stun",e.hp==1&&e.stun>0);
        HealthSystem.Hit(g,e,new ArrowProjectile(g.p.Hand,new V(1,0),15,.13f));
        Check("second weak shot",!e.Alive&&g.stats.loud==1);
        g.Restart();e=g.guards[0];e.mode=Mode.Combat;
        HealthSystem.Hit(g,e,new ArrowProjectile(g.p.Hand,new V(1,0),15,1));
        Check("charged kill",!e.Alive);
        g.Restart();g.stats=new PlaytestLogger();g.p.pos=new V(9,0);Frames(110);
        g.p.pos=new V(5.6f,0);Frames(720,new Controls{duck=true});
        Check("search then stealth",g.stats.hidden==1&&!g.alerted&&g.stats.deaths==0);
        g.Restart();g.stats=new PlaytestLogger();g.p.pos=new V(10.6f,0);Frames(240);
        Check("melee death and automatic respawn",g.stats.deaths==1&&Near(g.p.pos.x,2)&&g.Remaining==2&&g.shots.Count==0&&g.stats.seconds>1.5);
        g.Restart();g.stats=new PlaytestLogger();g.p.pos=new V(27,0);Frames(255);
        Check("ranged kill",g.stats.deaths==1);
        g.Restart();g.Tick(new Controls{dash=true,walk=1});g.Hurt();Frames(17);
        Check("dash distance and invulnerability",Near(g.p.pos.x,5)&&g.dying<=0);
        g.Restart();g.Tick(new Controls{jump=true,held=true});Frames(52,new Controls{held=true});
        Check("jump apex",Near(g.p.pos.y,3.5f));
        g.Restart();g.Tick(new Controls{jump=true});Frames(52);
        Check("jump cutoff",g.p.pos.y<2);
        g.Restart();g.Tick(new Controls{press=true});g.Tick(new Controls{cancel=true,release=true});
        Check("cancel",!g.p.drawing&&g.shots.Count==0);
        g.Tick(new Controls{press=true,release=true,aim=new V(5,8)});
        Check("bow kicks on release",g.p.recoil>0);
        Frames(600);
        Check("bow settles at rest without drifting",g.p.recoil==0);
        g.Restart();g.paused=true;float start=g.stats.seconds;Frames(90);
        Check("pause",g.stats.seconds==start);
        if(args.Length>0){
            var dir=args[0];g=new GameManager(new Rules(),dir);g.Hurt();Frames(40);g.Restart();
            var lines=File.ReadAllLines(Path.Combine(dir,"playtest.csv"));
            Check("CSV",lines.Length>=3&&lines[0].Split(',').Length==12&&lines[lines.Length-2].Contains(",death,")&&lines[lines.Length-1].Contains(",retry,"));
        }
        Console.WriteLine("{0}/{1} passed",checks-bad,checks);return bad;
    }
}
