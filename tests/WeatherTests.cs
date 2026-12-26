using System;
using System.IO;
using System.Windows;
using System.Windows.Media;
using System.Windows.Controls;
using System.Windows.Media.Imaging;
using System.Web.Script.Serialization;
namespace EastEight {
    class Tests {
        [STAThread] static void Main(string[] args){
            var prefs=new Options();
            if(prefs.Site!=null || prefs.CanFetch())throw new Exception("Unexpected default city");
            prefs.Site=new PlaceInfo{name="Test"};
            if(!prefs.CanFetch())throw new Exception("City not enabled");
            prefs.Enabled=false;
            if(prefs.CanFetch())throw new Exception("Disabled forecasts should not run");
            prefs.Enabled=true;
            prefs.Site=null;
            if(prefs.CanFetch())throw new Exception("Cleared city should not fetch");
            Console.WriteLine("PASS weather is opt-in");
            if(args.Length>0) {
                try { var report=Weather.Load(new PlaceInfo{name="Test"});
                var now=Dates.InChina(DateTime.UtcNow);
                Console.WriteLine(report.current.time+" daily="+report.daily.weather_code[report.Index(now)]+" current="+report.current.weather_code+" day="+report.IsDay(now,report.Index(now)));
                var serialized=new JavaScriptSerializer().Serialize(report);
                var copy=new JavaScriptSerializer().Deserialize<Bulletin>(serialized);
                if(copy.Index(now)!=0||copy.Index(now.AddDays(1))!=1||copy.Index(now.AddDays(2))!=-1||copy.Fresh(now.AddDays(1)))throw new Exception("forecast boundary");
                Console.WriteLine("Cache and rollover passed");}catch(Exception e){while(e!=null){Console.WriteLine(e.GetType().Name);e=e.InnerException;}Environment.ExitCode=1;}
                return;
            }
            var canvas=new Canvas{Width=840,Height=498};
            var weather=new int[]{0,1,2,3,51,73,45,95,63};
            var t=new DateTime(2026,12,23,18,35,28);
            for(int i=0;i<9;i++){
                var surface=new Grid{Width=280,Height=166,Background=new SolidColorBrush((Color)ColorConverter.ConvertFromString(i==8?"#f2f0e8":"#142A3D"))};
                Canvas.SetTop(surface,i/3*166);Canvas.SetLeft(surface,i%3*280);
                var sky=new Sky();sky.Set(weather[i],i!=1,i==8);sky.Frame(4.5);
                var face=new ClockFace();face.SetTheme(i==8);face.Update(t);
                surface.Children.Add(sky);surface.Children.Add(face);canvas.Children.Add(surface);
            }
            canvas.Measure(new Size(840,498));canvas.Arrange(new Rect(0,0,840,498));canvas.UpdateLayout();
            var render=new RenderTargetBitmap(1260,747,144,144,PixelFormats.Pbgra32);render.Render(canvas);
            var png=new PngBitmapEncoder();png.Frames.Add(BitmapFrame.Create(render));using(var fs=File.Create("build/weather.png"))png.Save(fs);
        }
    }
}
