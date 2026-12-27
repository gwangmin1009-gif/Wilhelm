using UnityEngine;
using System.Collections.Generic;
namespace Nightwire {
public sealed class UnityWorld:IPhysics {
    const int Solid=8;
    readonly Launcher host;
    Transform root;
    int revision=-1;
    Rigidbody2D player;
    BoxCollider2D body;
    readonly List<Rigidbody2D> actors=new List<Rigidbody2D>();
    readonly List<Transform> ammo=new List<Transform>();
    public UnityWorld(Launcher launcher){host=launcher;}
    static Vector2 XY(V a)=>new Vector2(a.x,a.y);
    Transform Spawn(GameObject prefab)=>Object.Instantiate(prefab,root).transform;
    public void Sync(GameManager game){
        if(revision!=game.revision){
            revision=game.revision;
            if(root){root.gameObject.SetActive(false);Object.Destroy(root.gameObject);}
            root=new GameObject("Sector "+game.stage).transform;
            actors.Clear();ammo.Clear();
            foreach(var s in game.map.walls){
                Transform t=Spawn(s.grate?host.deck:host.wall);
                t.position=new Vector3((s.l+s.r)/2,(s.t+s.b)/2);
                t.GetComponent<BoxCollider2D>().size=new Vector2(s.r-s.l,s.t-s.b);
            }
            player=Spawn(host.archer).GetComponent<Rigidbody2D>();
            body=player.GetComponent<BoxCollider2D>();
            foreach(var e in game.guards)actors.Add(Spawn(e.rifle?host.ranged:host.guard).GetComponent<Rigidbody2D>());
            Physics2D.SyncTransforms();
        }
        player.position=XY(game.p.pos);
        if(body.size.y!=game.p.H){body.size=new Vector2(.64f,game.p.H);body.offset=new Vector2(0,game.p.H*.5f);}
        for(int i=0;i<actors.Count;i++){
            EnemyController e=game.guards[i];actors[i].position=XY(e.pos);
            if(!e.Alive)actors[i].gameObject.SetActive(false);
        }
        while(ammo.Count<game.shots.Count)ammo.Add(Spawn(host.arrow));
        for(int i=0;i<ammo.Count;i++){
            var t=ammo[i];bool show=i<game.shots.Count;
            if(t.gameObject.activeSelf!=show)t.gameObject.SetActive(show);
            if(show){t.position=XY(game.shots[i].pos);t.right=XY(game.shots[i].Direction);}
        }
    }
    public float Ray(V a,V b){
        Vector2 d=XY(b-a);
        if(d.sqrMagnitude<.0000001f)return 2;
        var hit=Physics2D.Raycast(XY(a),d,d.magnitude,1<<Solid);
        return hit.collider?hit.fraction:2;
    }
    public float Sweep(V p,float h,bool horizontal,float amount){
        if(amount==0)return 0;
        // Keep the horizontal sweep outside the floor's contact tolerance.
        const float skin=.025f;
        Vector2 dir=(horizontal?Vector2.right:Vector2.up)*Mathf.Sign(amount);
        var hit=Physics2D.BoxCast(XY(p)+Vector2.up*(h/2),new Vector2(.64f-2*skin,h-2*skin),
            0,dir,Mathf.Abs(amount)+skin,1<<Solid);
        if(!hit.collider)return amount;
        return Mathf.Sign(amount)*Mathf.Clamp(hit.distance-skin,0,Mathf.Abs(amount));
    }
}
}
