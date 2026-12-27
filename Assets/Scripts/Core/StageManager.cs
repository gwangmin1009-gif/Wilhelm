namespace Nightwire {
public sealed class StageManager {
    readonly GameManager g;
    public StageManager(GameManager game){g=game;}
    void Block(float x,float y,float w,float h)=>g.map.walls.Add(new Slab(x,y,w,h));
    void Deck(float x,float top,float w)=>g.map.walls.Add(new Slab(x,top-.18f,w,.18f,true));
    void Guard(float x,float y,float lo,float hi,int dir,bool rifle=false,float chaseLimit=float.NaN){
        g.guards.Add(new EnemyController(new V(x,y),lo,hi,dir,rifle,g.cfg.enemyHP,chaseLimit));
    }
    public static readonly string[] Names={"SALT PIER","GLASS VIADUCT","RELAY NINE"};
    public void Load(int stage){
        g.width=stage==1?32:stage==2?44:56;
        g.exit=new V(g.width-2,0);g.p=new PlayerController(new V(2,0),g.cfg.health);
        Block(-2,-5,g.width+4,5);Block(-1,0,1,18);Block(g.width,0,1,18);
        if(stage==1){
            Block(6,0,1.6f,1.17f);Block(18,0,2,2.9f);
            Deck(3.5f,3,5.3f);Deck(7.8f,5.8f,9.6f);Deck(16.6f,8.5f,6);
            Deck(21,5.4f,6);Deck(26,2.6f,4);
            Guard(13,0,12.15f,16,-1,false,8.05f);Guard(24,0,21,28,1,true);
        }else if(stage==2){
            Block(5,0,1.6f,1.2f);Block(15,0,1.2f,3);Block(25,0,2,1.2f);Block(36,0,1,2.65f);
            Block(10,3,5,.48f);Block(28,3,6,.48f);
            Deck(2.5f,2.8f,5);Deck(6,5.6f,5);Deck(9,8.4f,9);Deck(16,5.7f,8);
            Deck(18,2.8f,5);Deck(21,8.4f,9);Deck(28,11.1f,7);Deck(31,6,8);Deck(37,3,5);
            Guard(13,0,12.15f,14,-1,false,7.1f);Guard(20,5.7f,17,23,-1,true);
            Guard(22,0,17,24,1);Guard(31,3.48f,29,33,-1,true);
        }else{
            Block(5,0,1.6f,1.2f);Block(15,0,2,3);Block(24,0,1.4f,1.2f);
            Block(34,0,2,3);Block(46,0,2,1.18f);Block(26,3,6,.5f);Block(40,3,5,.5f);
            Deck(2,3,6);Deck(6,5.8f,8);Deck(11,8.6f,9);Deck(16,5.8f,8);
            Deck(18,2.8f,5);Deck(21,11.4f,7);Deck(24,8.6f,10);Deck(27,6,6);
            Deck(33,5.8f,6);Deck(35,8.6f,9);Deck(42,11.4f,8);Deck(44,6.2f,7);Deck(48,3,6);
            Guard(13,0,12.15f,14,-1,false,7.1f);Guard(20,5.8f,17,23,1,true);Guard(21,0,18,23,-1);
            Guard(29,3.5f,26.6f,31.4f,1);Guard(41,3.5f,40.6f,44,-1,true);Guard(51,0,49,54,-1);
        }
    }
}
}