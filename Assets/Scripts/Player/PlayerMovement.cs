using System;
namespace Nightwire {
public static class PlayerMovement {
    public static void Tick(GameManager g,Controls i,float dt){
        var p=g.p;var r=g.cfg;
        p.ready-=dt;p.invincible-=dt;p.drop-=dt;p.steps-=dt;
        p.recoil=Math.Max(0,p.recoil-dt);
        p.buffer=i.jump?r.buffer:p.buffer-dt;p.coyote=p.ground?r.coyote:p.coyote-dt;
        p.crouch=i.duck||!g.map.Fits(p.pos,1.65f);
        if(i.walk!=0)p.facing=i.walk;
        if(i.duck&&i.jump&&p.onDeck){
            p.drop=.18f;p.ground=false;p.coyote=p.buffer=0;p.vy=-3;
        }
        if(i.dash&&p.ready<=0&&(p.ground||!p.airUsed)){
            p.airUsed=!p.ground;p.dashDir=p.facing;p.ready=r.cooldown;
            p.dash=r.dashTime;p.invincible=r.evade;p.vy=0;g.Noise(p.pos,r.dashNoise);
        }
        bool dash=p.dash>0;
        if(!dash&&p.buffer>0&&p.coyote>0){
            p.vy=(float)Math.Sqrt(2*r.gravity*r.jump);p.buffer=p.coyote=0;p.ground=false;
        }
        float dx=i.walk*dt*r.speed*(p.crouch?.43f:1)*(p.drawing?r.drawMove:1);
        if(dash){
            dx=p.dashDir*r.dashRange*Math.Min(dt,p.dash)/r.dashTime;
            p.dash=Math.Max(0,p.dash-dt);g.Effect(p.Hand,new V(0,0),.15f,1);
        }
        p.pos.x+=g.map.Sweep(p.pos,p.H,true,dx);
        float gravity=r.gravity*(p.vy<0?r.fall:i.held?1:2.45f);
        float dy=dash?0:p.vy*dt-.5f*gravity*dt*dt;
        if(!dash)p.vy-=gravity*dt;
        bool was=p.ground;p.ground=p.onDeck=false;
        float step=g.map.Sweep(p.pos,p.H,false,dy);
        if(dy<=0 && p.drop<=0){
            foreach(var s in g.map.walls){
                if(!s.grate||p.pos.x+.32f<=s.l||p.pos.x-.32f>=s.r)continue;
                if(p.pos.y>=s.t-.001f && p.pos.y+step<=s.t+.001f){
                    step=s.t-p.pos.y;p.onDeck=true;
                }
            }
        }
        if(Math.Abs(step-dy)>.000001f||p.onDeck)p.vy=0;
        p.pos.y+=step;
        if(dy<=0&&(p.onDeck||g.map.Sweep(p.pos,p.H,false,-.015f)>-.014f)){
            p.ground=true;p.airUsed=false;p.vy=0;
            if(!was)g.Noise(p.pos,r.landing);
            if(!dash&&!p.crouch&&i.walk!=0&&p.steps<=0){p.steps=.28f;g.Noise(p.pos,r.footstep);}
        }
    }
}
}
