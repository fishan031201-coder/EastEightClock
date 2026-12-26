using System;
using System.IO;
using System.Windows;
using System.Windows.Media;
using System.Windows.Controls;
using System.Windows.Media.Imaging;
using System.Globalization;
namespace EastEight {
 class Test {
  static void Check(bool ok,string label) {
    if(!ok) throw new Exception(label); Console.WriteLine("PASS "+label);
  }
  [STAThread] static void Main() {
    var next=Dates.InChina(new DateTime(2026,2,16,16,0,0,DateTimeKind.Utc));
    Check(next==new DateTime(2026,2,17) && Dates.Rows(next)[3]=="正月初一" && Dates.Rows(next)[2]=="农历  丙午年","New year at 16:00 UTC");
    Check(Dates.Rows(next.AddSeconds(-1))[3]=="腊月廿九" && Dates.Rows(next.AddSeconds(-1))[2]=="农历  乙巳年","One second before");
    Check(Dates.Rows(new DateTime(2025,7,25))[3]=="闰六月初一","Leap month");
    Check(Dates.Rows(new DateTime(2025,8,23))[3]=="七月初一","Following month");
    Check(Dates.Rows(new DateTime(2024,2,10))[3]=="正月初一","2024 lunar new year");
    var cal=new ChineseLunisolarCalendar(); int total=0;
    for(var d=cal.MinSupportedDateTime;d<=cal.MaxSupportedDateTime;d=d.AddDays(1)) {
       var r=Dates.Rows(d); if(r[3].Length<4||r[3].Length>5)throw new Exception(d.ToString()); total++;
    }
    Console.WriteLine("PASS "+total+" lunar dates formatted");
    var canvas=new Canvas{Width=560,Height=332};
    var dates=new DateTime[]{new DateTime(2026,12,23,18,23,39),new DateTime(2026,2,17,0,1,9),new DateTime(2025,7,25,11,11,11),new DateTime(2026,10,18,20,58,58)};
    for(int i=0;i<4;i++){
      var surface=new Grid{Width=280,Height=166,Background=new SolidColorBrush((Color)ColorConverter.ConvertFromString(new string[]{"#22394C","#F4F1EA","#81868F","#1E1E21"}[i]))};
      Canvas.SetTop(surface,i/2*166); Canvas.SetLeft(surface,i%2*280);
      var face = new ClockFace(); face.SetTheme(i==1);face.Update(dates[i]);surface.Children.Add(face);canvas.Children.Add(surface);
    }
    canvas.Measure(new Size(560,332));canvas.Arrange(new Rect(0,0,560,332));canvas.UpdateLayout();
    var render=new RenderTargetBitmap(1120,664,192,192,PixelFormats.Pbgra32);render.Render(canvas);
    var png=new PngBitmapEncoder();png.Frames.Add(BitmapFrame.Create(render));using(var fs=File.Create("build/calendar.png"))png.Save(fs);
  }
 }
}
