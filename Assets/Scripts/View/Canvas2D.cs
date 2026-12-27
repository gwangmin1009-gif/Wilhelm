using System;
using System.Collections.Generic;
using static Nightwire.Maths;
namespace Nightwire {
// Logical coordinates are in world units, with the origin at bottom left.
public abstract partial class Canvas2D {
    protected abstract void Quad(V p,V q,V r,V s,int color,float alpha);
    protected abstract void Text(float x,float y,float size,string label,int color,bool center);
    protected virtual void Begin(){}
    protected virtual void End(){}
    GameManager g;V off;protected V Origin=>off;
    const int mint=0x46fbe2,white=0xe6f3fa,red=0xff555e,gold=0xffcb68,ink=0x080e1b,
        muted=0x89a6be,ice=0x87dfff,green=0x74ffa7;
    readonly List<V> path=new List<V>();
    void Box(float x,float y,float w,float h,int col,float a=1){
        x-=off.x;y-=off.y;
        if(x+w<0||x>32||y+h<0||y>18||w<=0||h<=0)return;
        Quad(new V(x,y),new V(x+w,y),new V(x+w,y+h),new V(x,y+h),col,a);
    }
    void Tri(V a,V b,V c,int col,float alpha=1)=>Quad(a-off,b-off,c-off,c-off,col,alpha);
    void Line(V a,V b,float w,int col,float alpha=1){
        V d=(b-a).Unit;V n=new V(-d.y,d.x)*(w*.5f);
        Quad(a-n-off,b-n-off,b+n-off,a+n-off,col,alpha);
    }
    protected virtual void Disc(V p,float radius,int col,float alpha=1,int count=16){
        V a=p+new V(radius,0);
        for(int k=1;k<=count;k++){
            float t=6.2831853f*k/count;V b=p+new V(Cos(t),Sin(t))*radius;Tri(p,a,b,col,alpha);a=b;
        }
    }
    void Label(float x,float y,float h,string s,int c,bool center=false)=>Text(x-off.x,y-off.y,h,s,c,center);
    void Meter(float x,float y,float w,float f,int col){
        Box(x,y,w,.075f,0x38445b);Box(x,y,w*Clamp(f,0,1),.075f,col);
    }
    public void Paint(GameManager game){
        g=game;Begin();off=default;Sky();off=g.cam.Offset(g);
        Door();
        foreach(var e in g.guards)if(e.Alive)Sight(e);
        foreach(var s in g.map.walls)Platform(s);
        foreach(var e in g.guards)if(e.Alive)Person(e);
        foreach(var spark in g.sparks){
            float fade=1-spark.age/spark.ttl;var pos=spark.point;
            if(spark.type==1)Box(pos.x-.24f,pos.y-.85f,.43f,1.24f,mint,fade*.17f);
            else Line(pos,pos+spark.velocity*.031f,.065f,spark.type==2?red:ice,fade);
        }
        var p=g.p;
        if(p.drawing&&g.cfg.trajectory){
            TrajectoryPreview.Sample(g,path);
            foreach(V t in path)Box(t.x-.033f,t.y-.033f,.066f,.066f,ice);
        }
        if(g.dying<=0)Person(null);
        foreach(var a in g.shots){
            V d=a.Direction,n=new V(-d.y,d.x);
            Line(a.pos-d*.71f,a.pos,.15f,a.hostile?red:ice,.22f);
            Line(a.pos-d*.67f,a.pos,.047f,a.hostile?gold:ice);
            Tri(a.pos+d*.05f,a.pos-d*.17f+n*.095f,a.pos-d*.17f-n*.095f,a.hostile?red:white);
        }
        if(g.debug)foreach(var e in g.guards)if(e.Alive){
            Line(e.Eye,e.last,.022f,gold,.7f);
            Label(e.pos.x,e.pos.y+2.65f,.26f,e.mode.ToString(),white,true);
        }
        V cursor=p.aim-off;off=default;Hud(cursor);End();
    }
    void Sky(){
        for(int i=0;i<54;i++){
            float t=i/54f;
            int c=((int)(16+50*(1-t))<<16)|((int)(20+66*(1-t))<<8)|(int)(46+81*(1-t));
            Box(0,i/3f,32,.36f,c);
        }
        V cam=g.cam.Offset(g);
        V moon=new V(24-cam.x*.095f,13.65f-(cam.y+4)*.1f);
        Disc(moon,3.25f,0xb695fe,.06f,36);Disc(moon,2.51f,0xe4b5ff,.09f,32);
        Disc(moon,1.96f,0xf6b5a2,1,48);
        for(int i=0;i<5;i++)Box(moon.x-3+i*.19f,moon.y-.48f-i*.27f,6-i*.37f,.034f+i*.027f,0x343053,.67f);
        for(int layer=0;layer<3;layer++){
            float par=.12f+layer*.12f;
            for(int k=-1;k<33;k++){
                float x=k*1.75f-cam.x*par;
                if(x>32||x< -3)continue;
                int hash=(k+19)*727+layer*457;
                float h=9.6f-layer*1.63f+(hash*13%29)*.147f-(cam.y+4)*par;
                int c=layer==0?0x313656:layer==1?0x202b48:0x131c32;
                Box(x,0,1.87f,h,c);Box(x+.21f,h,.74f,.24f,c);
                if(hash%3==0){
                    Box(x+.34f,h,.045f,1.38f,c);Box(x+.3f,h+1.35f,.12f,.1f,red,.8f);
                    Box(x+.55f,h,.05f,.64f,c);
                }
                for(int j=0;j<6;j++){
                    if((hash+j)%4==0)continue;
                    Box(x+.18f+(j%2)*.68f,h-.36f-.49f*(j/2),hash%3==0?.12f:.43f,.09f,
                        hash%5==0?0xfba18e:0x75c2e3,.16f+.08f*(j%3));
                }
                if(layer==1&&hash%4==0)Box(x+.13f,h-2.63f,.06f,2.37f,0xff8ba1,.54f);
            }
        }
        for(int i=0;i<3;i++){
            float baseX=-2-cam.x*.47f+i*17,top=16.15f-(cam.y+4)*.43f;
            Box(baseX,0,.19f,top+.5f,0x11192d);
            Box(baseX-.51f,top-.11f,1.25f,.12f,0x11192d);
            for(int k=0;k<18;k++){
                float u=k/18f,v=(k+1)/18f;
                Line(new V(baseX+17*u,top-8*u*(1-u)),new V(baseX+17*v,top-8*v*(1-v)),.042f,0x12192c);
            }
        }
        for(int i=0;i<68;i++){
            float x=(i*7.21f+g.clock*.28f)%32,y=18-(i*3.27f+g.clock*5.6f)%18;
            Line(new V(x,y),new V(x-.017f,y+.23f),.016f,ice,.18f);
        }
    }
    void Platform(Slab s){
        float w=s.r-s.l,h=s.t-s.b;
        if(s.grate){
            Box(s.l,s.b,w,h,0x45566e);
            Box(s.l,s.t-.052f,w,.052f,0xb2c6da);
            for(float x=s.l+.16f;x<s.r-.2f;x+=.48f)Box(x,s.b,.23f,.066f,0x1c293e);
            Box(s.l,s.t-.16f,.13f,.16f,ice);Box(s.r-.13f,s.t-.16f,.13f,.16f,ice);
            return;
        }
        Box(s.l,s.b,w,h,0x0a1020);Box(s.l,s.t-.17f,w,.17f,0x45566a);
        Box(s.l,s.t-.05f,w,.05f,0x8395a6);
        for(float x=s.l+.12f;x<s.r-.4f;x+=1.6f){
            Box(x,s.b+.12f,Math.Min(s.r-x-.1f,1.52f),h-.41f,0x121c2d);
            Box(x+.06f,s.t-.4f,.08f,.08f,0x495770);
            if(h>2)for(int j=0;j<4;j++)Box(x,s.t-1-j*.14f,Math.Min(s.r-x-.1f,1.13f),.05f,ink);
        }
        if(w<3&&s.l>=0&&s.r<=g.width){
            for(int i=0;i<3;i++)Line(new V(s.l+.18f+i*.22f,s.t-.17f),new V(s.l+.29f+i*.22f,s.t-.02f),.105f,gold);
        }
        if(s.t==0)for(float x=1;x<g.width;x+=4)Box(x,-.32f,.95f,.055f,ice,.62f);
    }
    void Door(){
        float x=g.exit.x;int c=g.Remaining==0?green:0x5aab8a;
        Box(x-.91f,0,1.82f,2.72f,ink);
        Box(x-.75f,0,1.5f,2.5f,c,.13f);Box(x-.75f,0,.06f,2.5f,c);
        Box(x+.69f,0,.06f,2.5f,c);Box(x-.75f,2.45f,1.5f,.06f,c);
        Label(x,2.97f,.27f,g.Remaining==0?"EXIT  >":"LOCKED",c,true);
        Line(new V(x-.2f,1.5f),new V(x+.15f,1.18f),.08f,c);Line(new V(x+.15f,1.18f),new V(x-.2f,.86f),.08f,c);
    }
}
}