using System;
using System.Globalization;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Effects;
using System.Windows.Controls;
using System.Windows.Shapes;

namespace EastEight {
    static class Dates {
        static readonly ChineseLunisolarCalendar Calendar = new ChineseLunisolarCalendar();
        static readonly string[] Months = {"","正","二","三","四","五","六","七","八","九","十","冬","腊"};
        static readonly string[] Days = {"","初一","初二","初三","初四","初五","初六","初七","初八","初九","初十",
          "十一","十二","十三","十四","十五","十六","十七","十八","十九","二十",
          "廿一","廿二","廿三","廿四","廿五","廿六","廿七","廿八","廿九","三十"};
        public static DateTime InChina(DateTime utc) {
            return DateTime.SpecifyKind(utc.AddHours(8), DateTimeKind.Unspecified);
        }
        public static string[] Rows(DateTime d) {
            string[] rows = {d.ToString("yyyy年M月d日", CultureInfo.InvariantCulture),
                "星期" + "日一二三四五六"[(int)d.DayOfWeek],"农历","超出范围"};
            if (d < Calendar.MinSupportedDateTime || d > Calendar.MaxSupportedDateTime) return rows;
            int cycle=Calendar.GetSexagenaryYear(d)-1;
            int m=Calendar.GetMonth(d), leap=Calendar.GetLeapMonth(Calendar.GetYear(d));
            bool extra=leap==m;
            if(leap>0 && m>=leap) m--;
            rows[2]="农历  "+"甲乙丙丁戊己庚辛壬癸"[cycle%10]+"子丑寅卯辰巳午未申酉戌亥"[cycle%12]+"年";
            rows[3]=(extra ? "闰" : "")+Months[m]+"月"+Days[Calendar.GetDayOfMonth(d)];
            return rows;
        }
    }

    sealed class ClockFace : FrameworkElement {
        public const double W=280,H=166;
        static readonly CultureInfo Locale = CultureInfo.GetCultureInfo("zh-CN");
        static readonly Typeface Hours=Face("Segoe UI Semilight",FontWeights.Normal);
        static readonly Typeface Seconds=Face("Segoe UI",FontWeights.Normal);
        static readonly Typeface Zone=Face("Segoe UI",FontWeights.SemiBold);
        static readonly Typeface Chinese=Face("Microsoft YaHei UI",FontWeights.Normal);
        static Typeface Face(string family,FontWeight w) {
            return new Typeface(new FontFamily(family),FontStyles.Normal,w,FontStretches.Normal);
        }
        static readonly Geometry Page=Geometry.Parse("M22,104 L36,104 M25,98 L25,102 M33,98 L33,102 M26,108 L27,108 M31,108 L32,108");
        static readonly Geometry Crescent=Geometry.Parse("M31,128 A7.6,7.6 0 1 0 37,138 A8,8 0 0 1 31,128 Z");
        static readonly Geometry Sparkle=Geometry.Parse("M36,127 L36.9,129.6 39.5,130.5 36.9,131.4 36,134 35.1,131.4 32.5,130.5 35.1,129.6 Z");
        static readonly Brush Mint = Solid(152,255,228), Teal=Solid(0,97,98), Ink=Solid(14,31,46);
        static Brush Solid(byte r,byte g,byte b) {
            var bsh=new SolidColorBrush(Color.FromRgb(r,g,b)); bsh.Freeze(); return bsh;
        }
        Brush main,detail;
        string time;
        string[] rows;
        DateTime lastDay;
        public ClockFace() {
            Width=W; Height=H;
            TextOptions.SetTextFormattingMode(this,TextFormattingMode.Ideal);
            TextOptions.SetTextRenderingMode(this,TextRenderingMode.Grayscale);
            SetTheme(false);
            Update(Dates.InChina(DateTime.UtcNow));
        }
        public void SetTheme(bool darkText) {
            main=darkText ? Ink : Brushes.White;
            detail=darkText ? Teal : Mint;
            Effect=new DropShadowEffect{BlurRadius=5, ShadowDepth=1.2, Direction=270,
                Color=darkText ? Colors.White : Colors.Black,Opacity=0.90};
            InvalidateVisual();
        }
        public void Update(DateTime now) {
            if(rows==null || lastDay!=now.Date) { lastDay=now.Date; rows=Dates.Rows(now); }
            time=now.ToString("HHmmss", CultureInfo.InvariantCulture);
            InvalidateVisual();
        }
        void Label(DrawingContext dc,string s,Typeface font,double size,Brush b,double x,double y,double align) {
            var t=new FormattedText(s,Locale,FlowDirection.LeftToRight,font,size,b,VisualTreeHelper.GetDpi(this).PixelsPerDip);
            dc.DrawText(t,new Point(x-align*t.Width,y-t.Baseline));
        }
        protected override void OnRender(DrawingContext dc) {
            base.OnRender(dc);
            double[] positions={40,83,146,189};
            for(int i=0;i<4;i++) Label(dc,time[i].ToString(),Hours,81,main,positions[i],78,0.5);
            dc.DrawEllipse(detail,null,new Point(114.5,37),3.8,3.8);
            dc.DrawEllipse(detail,null,new Point(114.5,63),3.8,3.8);
            Label(dc,"UTC+8",Zone,14.5,detail,240,34,0.5);
            Label(dc,time[4].ToString(),Seconds,38,main,229.5,78,0.5);
            Label(dc,time[5].ToString(),Seconds,38,main,250.5,78,0.5);
            var stroke=new Pen(detail,1.7){StartLineCap=PenLineCap.Round, EndLineCap=PenLineCap.Round, LineJoin=PenLineJoin.Round};
            dc.DrawRoundedRectangle(null,stroke,new Rect(21.5,100,15,13),2,2);
            dc.DrawGeometry(null,stroke,Page);
            dc.DrawGeometry(null,stroke,Crescent);
            dc.DrawGeometry(detail,null,Sparkle);
            Label(dc,rows[0],Chinese,17.5,main,49,113,0);
            Label(dc,rows[1],Chinese,17.5,main,260,113,1);
            Label(dc,rows[2],Chinese,17,main,49,142,0);
            Label(dc,rows[3],Chinese,17,main,260,142,1);
        }
    }
}
