using System;
using System.Windows;
using System.Windows.Media;
using System.Windows.Threading;
using System.Diagnostics;

namespace EastEight {
    sealed class Sky : FrameworkElement {
        readonly Stopwatch watch=Stopwatch.StartNew();
        readonly DispatcherTimer timer=new DispatcherTimer(DispatcherPriority.Background);
        int code=-1;
        bool daylight,dark;
        double time;
        static readonly Geometry cloud=Shape("M-51,10 C-65,9 -64,-12 -46,-12 C-42,-28 -25,-30 -16,-23 C-3,-50 31,-42 33,-15 C60,-18 68,10 48,10 Z");
        static readonly Geometry moon=Shape("M6,-17 A18,18 0 1 0 17,8 A17,17 0 0 1 6,-17 Z");
        static readonly Geometry star=Shape("M0,-5 Q0.8,-0.7 4,0 Q0.8,0.7 0,5 Q-0.8,0.7 -4,0 Q-0.8,-0.7 0,-5 Z");
        static readonly Geometry bolt=Shape("M2,-4 L-11,17 L-2,17 L-7,34 L13,9 L4,9 L11,-4 Z");
        static readonly Geometry snow=Shape("M-4,0 L4,0 M-2,-3.46 L2,3.46 M2,-3.46 L-2,3.46");
        static Geometry Shape(string s){var geo=Geometry.Parse(s);geo.Freeze();return geo;}
        static Brush Fill(string hex){var f=new SolidColorBrush((Color)ColorConverter.ConvertFromString(hex)); f.Freeze();return f;}
        static Pen Line(Brush b,double w){var pen=new Pen(b,w){StartLineCap=PenLineCap.Round,EndLineCap=PenLineCap.Round};pen.Freeze();return pen;}
        static Brush Fade(string a,string b,bool radial=false){
            Color start=(Color)ColorConverter.ConvertFromString(a),end=(Color)ColorConverter.ConvertFromString(b);
            GradientBrush g=radial ? (GradientBrush)new RadialGradientBrush(start,end) : new LinearGradientBrush(start,end,90);
            g.Freeze();return g;
        }
        static readonly Brush sunHalo=Fade("#A8FFAC35","#00FFAC35",true), moonHalo=Fade("#AF74BFFF","#007694FF",true);
        static readonly Brush gold=Fade("#FFFFEDA4","#DFFF9B34"), ivory=Fade("#FFF7FFFF","#B98EDBFF");
        static readonly Brush white=Fill("#EEF8FFFF"), sky=Fill("#DC1677C0"), frosty=Fill("#E9A3E7FF");
        static readonly Brush silver=Fade("#B0E8FAFF","#144196DB"), slate=Fade("#AC79A4DF","#301D447B");
        static readonly Brush steel=Fade("#C69BB6E0","#386367B9"), grey=Fade("#C498B1D0","#307489A3");
        static readonly Pen ray=Line(Fill("#E8FFB637"),2.2), flake=Line(white,1.3), blueFlake=Line(sky,1.35);
        static readonly Pen rain=Line(Fade("#3191D3FF","#FF79DBFF"),1.6), deepRain=Line(Fade("#182884D1","#E81572C8"),1.7);
        static readonly Pen mist=Line(Fill("#9ED0E9F4"),3), dimMist=Line(Fill("#AE57819B"),3);
        static readonly double[,] seeds=new double[60,5];
        static Sky(){
            var random=new Random(7125);
            for(int i=0;i<60;i++) for(int j=0;j<5;j++) seeds[i,j]=random.NextDouble();
        }
        public Sky(){
            Width=280;Height=94;VerticalAlignment=VerticalAlignment.Top;IsHitTestVisible=false;
            timer.Interval=TimeSpan.FromMilliseconds(50);
            timer.Tick+=delegate {time=watch.Elapsed.TotalSeconds;InvalidateVisual();};
            Unloaded+=delegate {timer.Stop();};
            IsVisibleChanged+=delegate {Run();};
        }
        void Run(){
            if(code>=0 && IsVisible){
                var pace=TimeSpan.FromMilliseconds(code>=51 ? 50 : 83);
                if(timer.Interval!=pace)timer.Interval=pace;
                if(!timer.IsEnabled)timer.Start();
            }else timer.Stop();
        }
        public void Set(int weather,bool day,bool darkText){
            if(code==weather && daylight==day && dark==darkText) return;
            code=weather;daylight=day;dark=darkText;Run();InvalidateVisual();
        }
        internal void Frame(double seconds){timer.Stop();time=seconds;InvalidateVisual();}
        void Stamp(DrawingContext dc,Geometry shape,Brush fill,Pen pen,double x,double y,double scale,double opacity,double angle=0){
            dc.PushOpacity(opacity);
            var m=Matrix.Identity;m.Scale(scale,scale);m.Rotate(angle);m.Translate(x,y);
            dc.PushTransform(new MatrixTransform(m));
            dc.DrawGeometry(fill,pen,shape);
            dc.Pop();dc.Pop();
        }
        void Orb(DrawingContext dc){
            double x=112+4*Math.Sin(time*.41),y=30+2*Math.Sin(time*.65);
            if(daylight){
                dc.DrawEllipse(sunHalo,null,new Point(x,y+6),68,37);
                for(int i=0;i<12;i++){
                    double a=time*.19+i*Math.PI/6,dx=Math.Cos(a),dy=Math.Sin(a);
                    double r=26+2*Math.Sin(time*1.5+i);
                    dc.DrawLine(ray,new Point(x+dx*21,y+dy*21),new Point(x+dx*r,y+dy*r));
                }
                dc.DrawEllipse(gold,null,new Point(x,y),16.5,16.5);
            }else{
                dc.DrawEllipse(moonHalo,null,new Point(x,y+6),59,36);
                Stamp(dc,moon,dark?sky:ivory,null,x,y,1,.94,Math.Sin(time*.6)*6);
                for(int i=0;i<19;i++){
                    double pulse=.5+.5*Math.Sin(time*(1+seeds[i,4])+seeds[i,3]*6.28);
                    Stamp(dc,star,dark?sky:white,null,11+256*seeds[i,0],7+71*seeds[i,1],.35+seeds[i,2]*.63,.24+.72*pulse);
                }
            }
        }
        void Cloud(DrawingContext dc,double x,double y,double scale,double speed,double offset,Brush fill,double alpha){
            Stamp(dc,cloud,fill,null,x+16*Math.Sin(time*speed+offset),y+2*Math.Sin(time*.55+offset),scale,alpha);
        }
        void Fall(DrawingContext dc,bool flakes){
            bool light=code==51||code==56||code==61||code==71||code==80||code==85;
            int n=flakes?(light?21:36):(light?34:code==63||code==53?39:56);
            for(int i=0;i<n;i++){
                double size=.5+seeds[i,2]*.65, v=(flakes?15:(light?65:110))*size;
                double y=(seeds[i,0]*83+v*time)%83+7;
                double x=21+248*seeds[i,1]+(flakes?8*Math.Sin(time*(.8+seeds[i,3])+i):-y*.19);
                double alpha=Math.Min(1,Math.Min((y-7)/23,(90-y)/15))*(.55+seeds[i,4]*.45);
                if(flakes) {
                    if(i%3==0)Stamp(dc,snow,null,dark?blueFlake:flake,x,y,size,alpha,time*30+i*40);
                    else {dc.PushOpacity(alpha);dc.DrawEllipse(dark?sky:white,null,new Point(x,y),size*1.9,size*1.9);dc.Pop();}
                }else{
                    double len=size*(light?9:12);
                    dc.PushOpacity(alpha);
                    dc.DrawLine(dark?deepRain:rain,new Point(x+len*.19,y-len),new Point(x,y));
                    dc.Pop();
                }
            }
        }
        protected override void OnRender(DrawingContext dc){
            if(code<0)return;
            var pale=dark?slate:silver;
            if(code<=2)Orb(dc);
            if(code==0)return;
            if(code<=2){
                Cloud(dc,160,49,.8,.21,.4,pale,.85);
                if(code==2)Cloud(dc,68,62,.77,.25,3.2,pale,.95);
                return;
            }
            bool fog=code==45||code==48,storm=code>=95;
            bool flakes=(code>=71&&code<=77)||code==85||code==86;
            if(!fog){
                var tone=storm?steel:dark?slate:pale;
                Cloud(dc,71,40,.85,.21,.2,tone,.91);
                Cloud(dc,192,35,.78,.21,3.2,tone,.89);
                Cloud(dc,130,49,1.08,.29,1.7,storm?grey:tone,.95);
            }
            if(code==3)Cloud(dc,210,66,.82,.31,2.2,pale,.65);
            if(fog){
                for(int j=0;j<8;j++){
                    double x=30+(j*71)%126+19*Math.Sin(time*.48+j*1.5);
                    dc.PushOpacity(.72+.24*Math.Sin(time*.55+j));
                    dc.DrawLine(dark?dimMist:mist,new Point(x,14+j*9),new Point(x+64+j%3*14,14+j*9));dc.Pop();
                }
            }
            if(code>=51)Fall(dc,flakes);
            if(storm)Stamp(dc,bolt,gold,null,113+6*Math.Sin(time*.6),35,1.35,.81+.18*Math.Cos(time*2.1));
        }
    }
}
