using Nightwire;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

// Exercise the same keyboard mapping on a separate session, against the live stage 1 colliders.
// No operating system input, changes to player progress or writes to the playtest log.
public static class ControlCheck {
    [MenuItem("Nightwire/Check controls in Play Mode")]
    public static void Run(){
        var host=Object.FindFirstObjectByType<Launcher>();
        if(!Application.isPlaying || !host || !GameObject.Find("Sector 1")){
            Debug.LogWarning("Start Main in Play Mode on sector 1 first.");return;
        }
        host.StartCoroutine(Verify(host));
    }
    static System.Collections.IEnumerator Verify(Launcher host){
        yield return null;
        var g=new GameManager(new Rules());
        var test=new Session(g);
        g.map.physics=new UnityWorld(host);
        var previous=Keyboard.current;
        var keyboard=InputSystem.AddDevice<Keyboard>("Nightwire Test Keyboard");
        System.Collections.IEnumerator Frame(params Key[] keys){
            yield return null;
            InputState.Change(keyboard,new KeyboardState(keys));
            Launcher.Drive(test,keyboard,null,new V(18,10),.05f,null);
            if(previous!=null)previous.MakeCurrent();
        }
        void Check(bool ok,string action){
            if(!ok)throw new System.InvalidOperationException("Nightwire check failed: "+action+" at "+g.p.pos.x+", "+g.p.pos.y);
        }
        try{
            float dx=g.map.Sweep(g.p.pos,g.p.H,true,.07f);
            Check(dx>.06f,"horizontal floor clearance "+dx);
            yield return Frame(Key.D);
            Check(keyboard.dKey.isPressed,"D input");
            yield return Frame(Key.D);yield return Frame();
            Check(g.p.pos.x>2.6f,"walk");
            yield return Frame(Key.Space);yield return Frame(Key.Space);yield return Frame();
            Check(g.p.pos.y>1,"jump");
            yield return Frame(Key.R);yield return Frame();
            Check(g.revision==2&&g.p.ground&&Mathf.Abs(g.p.pos.x-2)<.02f,"retry");
            yield return Frame(Key.LeftShift);yield return Frame();yield return Frame();yield return Frame();
            Check(Mathf.Abs(g.p.pos.x-5)<.02f,"dash");
            yield return Frame(Key.S);
            Check(g.p.crouch&&EnemyVision.Exposure(g,g.guards[0])==0,"crouch");
            yield return Frame(Key.F1);yield return Frame();
            Check(g.debug,"debug");
            Debug.Log("Nightwire PASS | D, Space, R, Shift, S, F1 | Unity Physics2D and Input System");
        }finally{
            InputSystem.RemoveDevice(keyboard);
            previous?.MakeCurrent();
        }
    }
}
