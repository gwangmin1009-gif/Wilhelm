using System;
using System.Collections.Generic;
namespace Nightwire {
public sealed class Spark {
    public V point,velocity; public int type;public float age,ttl;
}
public sealed class GameManager {
    public const float Dt=1f/120;
    public readonly Rules cfg;
    public readonly TerrainMap map=new TerrainMap();
    public readonly List<EnemyController> guards=new List<EnemyController>();
    public readonly List<ArrowProjectile> shots=new List<ArrowProjectile>();
    public readonly List<Spark> sparks=new List<Spark>();
    public PlayerController p;
    public CameraController cam;
    public int stage,revision;
    public float width,clock,shake,freeze,warning,dying;
    public V exit;
    public bool paused,clear,debug,alerted,trackedEscape;
    public PlaytestLogger stats;
    public readonly string folder;
    readonly Random random=new Random(18);
    public int Remaining { get {int n=0;foreach(var e in guards)if(e.Alive)n++;return n;} }
    public GameManager(Rules rules,string directory=null,int initial=1){
        cfg=rules;folder=directory;Load(initial,true);
    }
    public void Load(int index,bool fresh){
        stage=index;revision++;cam=new CameraController();
        if(fresh)stats=new PlaytestLogger();
        map.walls.Clear();guards.Clear();shots.Clear();sparks.Clear();
        clock=shake=freeze=warning=dying=0;clear=paused=alerted=trackedEscape=false;
        new StageManager(this).Load(stage);
    }
    public void Restart(){
        if(!clear&&dying<=0)stats.Write(folder,stage,"retry");
        Load(stage,clear);
    }
    public void Next(){if(clear)Load(stage%3+1,true);}
    public void Effect(V pos,V vel,float ttl,int type)=>sparks.Add(new Spark{point=pos,velocity=vel,type=type,ttl=ttl});
    public void Burst(V point,int count,int type){
        for(int n=0;n<count;n++)Effect(point,new V((float)random.NextDouble()-.5f,(float)random.NextDouble()-.25f)*13,.13f+.24f*(float)random.NextDouble(),type);
    }
    public void Noise(V point,float range){
        foreach(var e in guards)EnemyHearing.Listen(e,point,range,cfg.search);
    }
    public void Detected(EnemyController guard){
        if(!alerted){stats.alerts++;warning=.7f;alerted=true;}
        foreach(var e in guards)if(e!=guard&&(e.pos-guard.pos).Len<=cfg.alarm)
            EnemyHearing.Listen(e,guard.last,float.MaxValue,cfg.search);
    }
    public void Hurt(){
        if(p.invincible>0||dying>0||clear)return;
        p.hp-=cfg.enemyDamage;
        if(p.hp>0){p.invincible=.45f;return;}
        stats.deaths++;dying=.15f;Burst(p.Hand,20,0);stats.Write(folder,stage,"death");
    }
    public void Tick(Controls input){
        if(clear||paused)return;
        if(dying>0){
            dying-=Dt;Particles(Dt*.18f);if(dying<=0)Load(stage,false);return;
        }
        stats.seconds+=Dt;
        if(freeze>0){freeze-=Dt;return;}
        clock+=Dt;shake=Math.Max(0,shake-Dt);warning=Math.Max(0,warning-Dt);
        PlayerMovement.Tick(this,input,Dt);
        BowController.Tick(this,input,Dt);
        foreach(var e in guards){e.Tick(this,Dt);if(dying>0)return;}
        for(int j=shots.Count-1;j>=0;j--){
            if(shots[j].Tick(this,Dt))shots.RemoveAt(j);
            if(dying>0)return;
        }
        if(alerted){
            bool fight=false,looking=false;
            foreach(var e in guards){fight|=e.Engaged;looking|=e.Alive&&e.mode!=Mode.Patrol;}
            stats.exposed+=Dt;
            if(!fight&&!looking){alerted=false;if(Remaining>0&&trackedEscape)stats.hidden++;trackedEscape=false;}
            else if(!fight)trackedEscape=true;
        }
        Particles(Dt);cam.Tick(this,input.aim,Dt);
        if(Remaining==0&&(p.pos-exit).Len<1.35f){
            clear=true;stats.Write(folder,stage,"clear");
        }
    }
    void Particles(float dt){
        for(int j=sparks.Count-1;j>=0;j--){
            var s=sparks[j];s.age+=dt;
            if(s.age>=s.ttl){sparks.RemoveAt(j);continue;}
            s.point+=s.velocity*dt;s.velocity.y-=dt*16;
        }
    }
}
}