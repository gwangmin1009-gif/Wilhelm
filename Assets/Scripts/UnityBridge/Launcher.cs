using UnityEngine;
using UnityEngine.InputSystem;
namespace Nightwire {
public sealed class Launcher:MonoBehaviour {
    [Range(1,3)] public int sector=1;
    public Tuning balance;
    public GameObject archer,guard,ranged,wall,deck,arrow;
    public Shader flat;
    Camera lens;
    UnityCanvas canvas;
    UnityWorld world;
    Session session;
    GameManager game;
    Material mat;Transform drawing;
    void Awake(){
        Application.targetFrameRate=120;
        lens=Camera.main;lens.orthographic=true;lens.orthographicSize=9;
        canvas=new UnityCanvas();canvas.mesh.MarkDynamic();
        drawing=new GameObject("Flat artwork",typeof(MeshFilter),typeof(MeshRenderer)).transform;
        drawing.GetComponent<MeshFilter>().sharedMesh=canvas.mesh;
        mat=new Material(flat);drawing.GetComponent<MeshRenderer>().sharedMaterial=mat;
        game=new GameManager(balance.rules,Application.persistentDataPath,sector);
        session=new Session(game);world=new UnityWorld(this);game.map.physics=world;Sync();
        Debug.Log("Nightwire | CSV folder "+Application.persistentDataPath);
    }
    void Sync()=>world.Sync(game);
    void Update(){
        float aspect=Screen.width/(float)Mathf.Max(1,Screen.height);
        float w=Mathf.Min(1,(16f/9)/aspect),h=Mathf.Min(1,aspect/(16f/9));
        lens.rect=new Rect((1-w)/2,(1-h)/2,w,h);
        var k=Keyboard.current;var m=Mouse.current;
        if(k!=null&&m!=null){
            Vector2 mouse=m.position.ReadValue();Rect vp=lens.pixelRect;
            Drive(session,k,m,new V((mouse.x-vp.x)*32/vp.width,(mouse.y-vp.y)*18/vp.height),Time.unscaledDeltaTime,Sync);
        }
        V o=game.cam.Offset(game);drawing.position=new Vector3(o.x,o.y);
        lens.transform.position=new Vector3(o.x+16,o.y+9,-10);
        canvas.Paint(game);
    }
    public static void Drive(Session target,Keyboard k,Mouse m,V aim,float delta,System.Action sync){
        var c=new Controls{
            walk=(k.dKey.isPressed?1:0)-(k.aKey.isPressed?1:0),duck=k.sKey.isPressed,
            jump=k.spaceKey.wasPressedThisFrame,held=k.spaceKey.isPressed,
            dash=k.leftShiftKey.wasPressedThisFrame||k.rightShiftKey.wasPressedThisFrame,
            press=m!=null&&m.leftButton.wasPressedThisFrame,release=m!=null&&m.leftButton.wasReleasedThisFrame,
            cancel=m!=null&&m.rightButton.wasPressedThisFrame,aim=aim
        };
        target.Frame(delta,c,k.rKey.wasPressedThisFrame,k.escapeKey.wasPressedThisFrame,
            k.f1Key.wasPressedThisFrame,k.enterKey.wasPressedThisFrame,sync);
    }
    void OnApplicationFocus(bool focus){
        if(!focus&&game!=null&&!game.clear){game.paused=true;game.p.drawing=false;}
    }
    void OnGUI(){if(canvas!=null)canvas.DrawText(lens.pixelRect);}
    void OnDestroy(){if(canvas!=null)Destroy(canvas.mesh);if(mat)Destroy(mat);}
}
}
