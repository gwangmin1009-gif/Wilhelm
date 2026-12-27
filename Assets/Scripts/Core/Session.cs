using System;
namespace Nightwire {
// Latch input between variable refresh frames and the next 120 Hz gameplay step.
public class Session {
    public readonly GameManager game;
    Controls pending;double debt;
    public Session(GameManager g){game=g;}
    public void Frame(double elapsed,Controls c,bool restart,bool pause,bool debug,bool enter,Action sync=null){
        var g=game;
        if(debug)g.debug=!g.debug;
        if(restart||pause||(enter&&g.clear)){
            if(restart)g.Restart();else if(enter&&g.clear)g.Next();
            else {g.paused=!g.paused;g.p.drawing=false;g.p.charge=0;}
            pending=default;debt=0;sync?.Invoke();return;
        }
        if(g.clear||g.paused)return;
        pending.jump|=c.jump;pending.dash|=c.dash;pending.press|=c.press;
        pending.release|=c.release;pending.cancel|=c.cancel;
        pending.held=c.held;pending.duck=c.duck;pending.walk=c.walk;
        debt+=Math.Min(elapsed,.1);
        while(debt>=GameManager.Dt){
            pending.aim=c.aim+g.cam.Offset(g);
            g.Tick(pending);sync?.Invoke();
            pending.jump=pending.dash=pending.press=pending.cancel=pending.release=false;
            debt-=GameManager.Dt;
        }
    }
}
}