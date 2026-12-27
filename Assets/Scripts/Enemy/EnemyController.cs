using System;
namespace Nightwire {
public enum Mode {Patrol,Suspicious,Alert,Combat,Search,Dead}
public sealed class EnemyController {
    public V pos,last,lockOn;
    public readonly float lo,hi,patrolStart;
    public int face,hp;
    public float meter,timer,cool,wind,stun,flash;
    public readonly bool rifle;
    public bool moving;
    public Mode mode;
    public bool Alive=>mode!=Mode.Dead;
    public bool Engaged=>mode==Mode.Alert||mode==Mode.Combat;
    public V Eye=>pos+new V(0,1.36f);
    public Slab Body=>new Slab(pos.x-.37f,pos.y,.74f,1.68f);
    public EnemyController(V point,float left,float right,int direction,bool ranged,int health,float chaseLimit=float.NaN){
        pos=last=point;face=direction;patrolStart=left;lo=float.IsNaN(chaseLimit)?left:chaseLimit;hi=right;rifle=ranged;hp=health;
    }
    public void Move(float x,float speed,float dt){
        float end=Maths.Clamp(x,lo,hi),dx=end-pos.x;
        if(Math.Abs(dx)<.012f)return;
        face=Maths.Sign(dx);pos.x+=face*Math.Min(Math.Abs(dx),speed*dt);moving=true;
    }
    public void Tick(GameManager g,float dt){
        if(!Alive)return;
        var c=g.cfg;moving=false;stun-=dt;flash-=dt;cool-=dt;
        if(stun>0)return;
        float exposure=EnemyVision.Exposure(g,this);
        if(exposure>0){
            last=g.p.Hand;
            meter=Math.Min(1,meter+dt*exposure/((pos-g.p.pos).Len<2?c.close:c.detect));
            if(!Engaged){
                if(meter>=1){
                    mode=Mode.Alert;timer=.13f;g.Detected(this);
                }else mode=Mode.Suspicious;
            }
        }else if(!Engaged)meter=Math.Max(0,meter-dt/c.decay);
        if(mode==Mode.Alert){
            timer-=dt;if(timer<=0)mode=Mode.Combat;return;
        }
        if(mode==Mode.Combat){
            if(exposure<=0 && !(wind>0&&wind<=.16f)){
                mode=Mode.Search;timer=c.search;meter=.4f;wind=0;return;
            }
            EnemyCombat.Tick(g,this,dt);return;
        }
        if(mode==Mode.Suspicious){
            if(exposure>0||meter>0)return;
            mode=Mode.Search;timer=c.search;
        }
        if(mode==Mode.Search){
            timer-=dt;
            if(timer<=0){mode=Mode.Patrol;return;}
            Move(last.x,c.patrol*1.65f,dt);
            if(!moving&&(int)(timer/.92f)!=(int)((timer+dt)/.92f))face=-face;
            return;
        }
        if(!rifle){
            if(pos.x>=hi-.015f)face=-1;
            if(pos.x<=patrolStart+.015f)face=1;
            Move(face>0?hi:patrolStart,c.patrol,dt);
        }
    }
}
}