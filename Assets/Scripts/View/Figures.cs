using System;
using static Nightwire.Maths;
namespace Nightwire {
public abstract partial class Canvas2D {
    int Tone(EnemyController e)=>e.Engaged?red:e.mode==Mode.Patrol?white:gold;
    void Sight(EnemyController e){
        float angle=g.cfg.cone*.00872665f;V prev=e.Eye;
        for(int n=0;n<=40;n++){
            float a=angle*(n/20f-1);
            V end=e.Eye+new V(Cos(a)*e.face,Sin(a))*g.cfg.view;
            V tip=V.Lerp(e.Eye,end,g.map.Ray(e.Eye,end));
            if(n>0)Tri(e.Eye,prev,tip,Tone(e),g.debug?.19f:.055f);
            if(n==0||n==40)Line(e.Eye,tip,.018f,Tone(e),.19f);
            prev=tip;
        }
    }
    void Person(EnemyController e){
        var p=g.p;bool hero=e==null;
        V feet=hero?p.pos:e.pos;
        int c=hero?mint:Tone(e);
        int f=hero?(p.drawing?Sign(p.aim.x-p.pos.x):p.facing):e.face;
        float h=hero?p.H:1.68f;
        bool moving=hero?Math.Abs(p.pos.x-oldX)>.001f:e.moving;
        if(hero)oldX=p.pos.x;
        float stride=hero&&!p.ground?.31f:moving?.34f*Sin(g.clock*(hero?21:11)):.14f;
        V hip=feet+new V(0,h*.39f),head=feet+new V(f*(h<1?.24f:.06f),h*.83f);
        Line(hip,feet+new V(stride,.06f),.18f,c,.75f);
        Line(hip,feet+new V(-stride,.06f),.155f,c);
        Line(hip,head,.48f,ink);
        Line(hip,head,.35f,c);
        Line(hip+new V(.04f,0),head,.18f,0x1d3446);
        Disc(head,.29f,ink,1,8);Disc(head,.244f,c,1,8);
        Box(head.x+(f>0?-.02f:-.29f),head.y-.133f,.31f,.21f,ink);
        Box(head.x+(f>0?.08f:-.26f),head.y-.02f,.18f,.053f,hero?white:red);
        if(hero){
            V neck=head-new V(0,.24f);
            Tri(neck,neck+new V(-f*.12f,-.17f),neck+new V(-f*(moving?1.07f:.7f),-.2f+Sin(g.clock*8)*.13f),mint);
            V d=(p.aim-p.Hand).Unit,n=new V(-d.y,d.x);
            V hand=p.Hand+d*(.58f-p.recoil*1.6f),pull=hand-d*(p.drawing?.31f+p.charge*.34f:.23f);
            Line(p.Hand,hand,.115f,mint);
            for(int j=-1;j<=1;j+=2){
                V tip=hand+n*(j*.56f)-d*.25f;
                Line(hand,tip,.065f,white);Line(pull,tip,.025f,mint);
            }
            if(p.drawing)Line(pull,hand+d*.25f,.047f,ice);
            if(p.invincible>0)Disc(p.Hand,.9f,mint,.21f);
        }else{
            V hand=e.Eye+new V(f*.13f,-.26f);
            V d=e.wind>0?(e.lockOn-e.Eye).Unit:new V(f,0);
            if(e.rifle){
                Line(hand,hand+d*.8f,.14f,c);
                Line(hand+d*.67f,hand+d*.8f,.17f,red);
            }else{
                Line(hand,hand+new V(f*.36f,0),.13f,c);
                Line(hand+new V(f*.36f,0),hand+new V(f*.69f,.35f),.065f,white);
            }
            if(e.meter>0)Meter(feet.x-.55f,feet.y+1.89f,1.1f,e.meter,c);
            if(e.mode!=Mode.Patrol)Label(feet.x,feet.y+2.22f,.42f,e.Engaged?"!":"?",c,true);
            if(e.wind>0){
                V end=e.Eye+d*(e.rifle?14:1.75f);
                Line(e.Eye,V.Lerp(e.Eye,end,g.map.Ray(e.Eye,end)),e.wind<.16f?.075f:.033f,red);
                if(!e.rifle)Disc(hand,.89f,red,.15f);
            }
            if(e.flash>0)Line(hand,hand+d*(e.rifle?1:1.65f),.18f,gold,e.flash*6);
        }
    }
    float oldX;
    void Hud(V cur){
        var st=g.stats;var p=g.p;
        Box(.55f,16.42f,8.95f,1.08f,ink,.92f);Box(.55f,16.42f,.08f,1.08f,mint);
        Label(.92f,16.96f,.42f,"NIGHTWIRE",mint);
        Label(4.05f,16.96f,.32f,"0"+g.stage+"   /   "+StageManager.Names[g.stage-1],white);
        Box(21.36f,16.42f,10.07f,1.08f,ink,.92f);
        Label(21.68f,16.96f,.32f,"HOSTILES  "+g.Remaining,white);
        Label(24.88f,16.96f,.32f,"DEATHS  "+st.deaths,muted);
        Label(27.64f,16.96f,.32f,TimeSpan.FromSeconds(st.seconds).ToString(@"mm\:ss\.ff"),white);
        Label(.82f,1.62f,.28f,"DASH",mint);Meter(.85f,1.21f,2.8f,1-p.ready/g.cfg.cooldown,mint);
        Label(4.67f,1.5f,.32f,"A / D  MOVE      SPACE  JUMP      S  HIDE      S + SPACE  DROP      SHIFT  DASH",white);
        Label(4.67f,.83f,.30f,"LMB  DRAW / RELEASE      RMB  CANCEL      R  RETRY      ESC  PAUSE      F1  INSPECT",muted);
        Label(27.51f,1.52f,.31f,"ALERTS   "+st.alerts,g.alerted?red:muted);
        Label(27.51f,.83f,.28f,"KILLS   "+(st.silent+st.loud),muted);
        if(g.alerted||g.Remaining==0){
            Box(13.36f,16.58f,5.28f,.75f,ink,.93f);
            Label(16,16.96f,.31f,g.Remaining==0?"EXIT OPEN  >":"COMPROMISED",g.Remaining==0?green:red,true);
        }
        if(g.warning>0||g.dying>0){
            float a=g.dying>0?1:g.warning;
            for(int i=0;i<8;i++){float alpha=a*(8-i)*.048f;Box(i*.1f,0,.11f,18,red,alpha);Box(31.9f-i*.1f,0,.11f,18,red,alpha);}
            Box(0,0,32,.08f,red,a);Box(0,17.92f,32,.08f,red,a);
        }
        if(g.debug){
            Box(.6f,14.95f,11.4f,.94f,ink,.95f);
            Label(.84f,15.4f,.29f,$"X {p.pos.x:F1}   Y {p.pos.y:F1}   HITS {st.hits}/{st.arrows}   HIGH {st.above}   REHIDE {st.hidden}",ice);
        }
        if(st.error!=null)Label(16,14,.35f,"CSV WRITE FAILED",red,true);
        if(g.paused||g.clear){
            Box(0,0,32,18,ink,.75f);Box(9,6,14,6,0x141e31);Box(9,11.91f,14,.09f,mint);
            Label(16,10.68f,.72f,g.clear?(g.stage==3?"RUN COMPLETE":"SECTOR CLEAR"):"PAUSED",mint,true);
            Label(16,9.4f,.35f,$"{st.seconds:F2} s    /    DEATHS {st.deaths}    /    ALERTS {st.alerts}",white,true);
            Label(16,8.56f,.32f,$"STEALTH {st.silent}    /    COMBAT {st.loud}    /    HIGH {st.above}    /    HITS {st.hits} of {st.arrows}",muted,true);
            Label(16,7.1f,.34f,g.clear?(g.stage==3?"ENTER    NEW RUN":"ENTER    NEXT SECTOR"):"ESC    RESUME      /      R    RESTART",white,true);
            return;
        }
        for(int k=0;k<4;k++){
            V dir=new V(Cos(k*1.5708f),Sin(k*1.5708f));
            Line(cur+dir*.1f,cur+dir*.28f,.047f,p.reload>0?red:mint);
        }
        if(p.drawing)Meter(cur.x-.58f,cur.y-.61f,1.16f,p.charge,p.charge>=g.cfg.lethal?gold:mint);
    }
}
}
