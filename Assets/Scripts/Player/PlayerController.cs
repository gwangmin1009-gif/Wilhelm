namespace Nightwire {
public sealed class PlayerController {
    public V pos,aim; public int hp,facing=1;
    public bool crouch,ground=true,onDeck,airUsed,drawing;
    public float vy,dash,ready,invincible,charge,reload,drop,steps,buffer,coyote,recoil;
    public int dashDir;
    public PlayerController(V point,int health){pos=point;hp=health;}
    public float H=>crouch?.79f:1.65f;
    public V Hand=>pos+new V(0,H*.63f);
    public Slab Body=>new Slab(pos.x-.32f,pos.y,.64f,H);
}
}