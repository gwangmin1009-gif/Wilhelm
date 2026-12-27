using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using System.Diagnostics;
using System.Collections.Generic;
using Nightwire;

sealed class Surface : Canvas2D {
    public Graphics target;
    readonly PointF[] pts=new PointF[4];
    readonly SolidBrush brush=new SolidBrush(Color.Black);
    static Color Ink(int c,float a)=>Color.FromArgb((int)(255*Maths.Clamp(a,0,1)),(c>>16)&255,(c>>8)&255,c&255);
    static PointF XY(V p)=>new PointF(p.x*50,900-p.y*50);
    protected override void Quad(V a,V b,V c,V d,int col,float alpha){
        brush.Color=Ink(col,alpha);
        if(a.y==b.y&&a.x==d.x&&c.y==d.y&&c.x==b.x){
            target.FillRectangle(brush,a.x*50,900-c.y*50,(b.x-a.x)*50,(c.y-a.y)*50);return;
        }
        pts[0]=XY(a);pts[1]=XY(b);pts[2]=XY(c);pts[3]=XY(d);target.FillPolygon(brush,pts);
    }
    protected override void Disc(V p,float radius,int col,float alpha=1,int count=16){
        V at=p-Origin;brush.Color=Ink(col,alpha);
        target.FillEllipse(brush,(at.x-radius)*50,900-(at.y+radius)*50,radius*100,radius*100);
    }
    readonly Dictionary<float,Font> fonts=new Dictionary<float,Font>();
    protected override void Text(float x,float y,float size,string s,int c,bool center){
        if(!fonts.TryGetValue(size,out var f))fonts[size]=f=new Font("Segoe UI",size*50,FontStyle.Bold,GraphicsUnit.Pixel);
        brush.Color=Ink(c,1);
        var measure=target.MeasureString(s,f);
        target.DrawString(s,f,brush,50*x-(center?measure.Width/2:0),900-y*50-measure.Height/2);
    }
    public void Render(Graphics gr,float scale,float x,float y,GameManager g){
        target=gr;gr.Clear(Color.Black);gr.TranslateTransform(x,y);gr.ScaleTransform(scale,scale);
        gr.SetClip(new Rectangle(0,0,1600,900));gr.SmoothingMode=SmoothingMode.AntiAlias;
        gr.TextRenderingHint=System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
        Paint(g);
    }
}
sealed class Preview : Form {
    readonly Surface view=new Surface();
    readonly Session session=new Session(new GameManager(new Rules(),Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"Nightwire")));
    readonly Stopwatch clock=Stopwatch.StartNew();
    readonly Timer timer=new Timer{Interval=8};
    readonly HashSet<Keys> keys=new HashSet<Keys>();
    bool restart,pause,debug,next;
    Controls input;Point mouse=new Point(640,360);
    float ScaleFactor=>Math.Max(.001f,Math.Min(ClientSize.Width/1600f,ClientSize.Height/900f));
    float LeftPad=>(ClientSize.Width-1600*ScaleFactor)/2;
    float TopPad=>(ClientSize.Height-900*ScaleFactor)/2;
    Preview(){
        Text="NIGHTWIRE   /   Windows playtest";BackColor=Color.Black;DoubleBuffered=true;StartPosition=FormStartPosition.CenterScreen;
        int w=Math.Min(1440,Screen.PrimaryScreen.WorkingArea.Width-100);
        ClientSize=new Size(w,w*9/16);
        KeyDown+=(s,e)=>{
            if(!keys.Add(e.KeyCode))return;
            switch(e.KeyCode){
                case Keys.Space:input.jump=true;break;
                case Keys.ShiftKey:input.dash=true;break;
                case Keys.R:restart=true;break;
                case Keys.Escape:pause=true;break;
                case Keys.F1:debug=true;break;
                case Keys.Enter:next=true;break;
            }
        };
        KeyUp+=(s,e)=>keys.Remove(e.KeyCode);
        MouseMove+=(s,e)=>mouse=e.Location;
        MouseDown+=(s,e)=>{mouse=e.Location;if(e.Button==MouseButtons.Left)input.press=true;if(e.Button==MouseButtons.Right)input.cancel=true;};
        MouseUp+=(s,e)=>{mouse=e.Location;if(e.Button==MouseButtons.Left)input.release=true;};
        Deactivate+=(s,e)=>{keys.Clear();input=default;session.game.p.drawing=false;if(!session.game.clear)session.game.paused=true;};
        timer.Tick+=(s,e)=>{
            double dt=clock.Elapsed.TotalSeconds;clock.Restart();
            input.held=keys.Contains(Keys.Space);input.duck=keys.Contains(Keys.S);
            input.walk=(keys.Contains(Keys.D)?1:0)-(keys.Contains(Keys.A)?1:0);
            input.aim=new V((mouse.X-LeftPad)/ScaleFactor/50,18-(mouse.Y-TopPad)/ScaleFactor/50);
            session.Frame(dt,input,restart,pause,debug,next);
            input=default;restart=pause=debug=next=false;Invalidate();
        };
        timer.Start();
    }
    protected override void OnPaint(PaintEventArgs e){view.Render(e.Graphics,ScaleFactor,LeftPad,TopPad,session.game);}
    [STAThread]
    static void Main(string[] args){
        if(args.Length>=2&&args[0]=="--capture"){
            using(var img=new Bitmap(1120,630))using(var gr=Graphics.FromImage(img)){
                var g=new GameManager(new Rules(),null,args.Length>2?int.Parse(args[2]):1);
                for(int k=0;k<80;k++)g.Tick(new Controls{walk=1,held=true,jump=k==16,aim=new V(13,1),press=k==44});
                new Surface().Render(gr,.7f,0,0,g);img.Save(args[1],System.Drawing.Imaging.ImageFormat.Png);
            }
            return;
        }
        Application.EnableVisualStyles();Application.Run(new Preview());
    }
}