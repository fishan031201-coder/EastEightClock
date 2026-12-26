using System;
using System.IO;
using System.Net;
using System.Globalization;
using System.Text;
using System.Threading.Tasks;
using System.Web.Script.Serialization;
using Forms=System.Windows.Forms;
using Drawing=System.Drawing;

namespace EastEight {
    public class PlaceInfo {
        public string name,admin1,admin2,country;
        public double latitude,longitude;
        public string Key { get {return latitude.ToString("0.00",CultureInfo.InvariantCulture)+","+longitude.ToString("0.00",CultureInfo.InvariantCulture);} }
        public override string ToString(){return name+"    "+(admin2==null?"":admin2+"  ")+admin1+"  "+country;}
    }
    class Lookup {public PlaceInfo[] results {get;set;} }
    class Options {
        public PlaceInfo Site;
        public bool HasSite(){
            return Site!=null && !String.IsNullOrWhiteSpace(Site.name) &&
                Math.Abs(Site.latitude)<=90 && Math.Abs(Site.longitude)<=180;
        }
        public bool CanFetch(){return Enabled && HasSite();}
        public bool Live=false, Enabled=true;
    }
    class Conditions {
        public string time {get;set;}
        public double? temperature_2m {get;set;}
        public int? weather_code {get;set;}
        public int is_day {get;set;}
    }
    class Forecast {
        public string[] time {get;set;}
        public string[] sunrise {get;set;}
        public string[] sunset {get;set;}
        public int?[] weather_code {get;set;}
    }
    class Bulletin {
        public Conditions current {get;set;}
        public Forecast daily {get;set;}
        public string site {get;set;}
        public string fetched {get;set;}
        public int Index(DateTime now){
            if(daily==null||daily.time==null||daily.weather_code==null)return -1;
            int i=Array.IndexOf(daily.time,now.ToString("yyyy-MM-dd",CultureInfo.InvariantCulture));
            return i>=0 && i<daily.weather_code.Length && daily.weather_code[i]!=null ? i : -1;
        }
        public bool Fresh(DateTime now){
            DateTime stamp;
            if(current==null || current.weather_code==null || !Parse(current.time,out stamp))return false;
            return stamp.Date==now.Date && Math.Abs((now-stamp).TotalMinutes)<90;
        }
        static bool Parse(string s,out DateTime result){
            return DateTime.TryParseExact(s,"yyyy-MM-dd'T'HH:mm",CultureInfo.InvariantCulture,DateTimeStyles.None,out result);
        }
        public bool IsDay(DateTime now,int i){
            DateTime dawn,dusk;
            if(i>=0 && daily.sunrise!=null && daily.sunset!=null && i<daily.sunrise.Length && i<daily.sunset.Length &&
               Parse(daily.sunrise[i],out dawn) && Parse(daily.sunset[i],out dusk))return now>=dawn&&now<dusk;
            return Fresh(now)?current.is_day==1:now.Hour>=6&&now.Hour<18;
        }
    }
    static class Weather {
        static readonly string folder=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"EastEightClock");
        public static string Fetch(string url) {
            ServicePointManager.SecurityProtocol=SecurityProtocolType.Tls12;var req=(HttpWebRequest)WebRequest.Create(url);
            req.AllowAutoRedirect=false;req.UserAgent="EastEightClock/2.0";req.Timeout=12000;req.ReadWriteTimeout=12000;
            req.Headers[HttpRequestHeader.AcceptEncoding]="identity";
            using(var resp=req.GetResponse())
            using(var stream=new StreamReader(resp.GetResponseStream(),Encoding.UTF8)){
                var buf=new char[131072];
                int length=stream.ReadBlock(buf,0,buf.Length);
                if(length==buf.Length)throw new InvalidDataException();
                return new String(buf,0,length);
            }
        }
        public static T Read<T>(string name) where T:class{
            try {return new JavaScriptSerializer().Deserialize<T>(File.ReadAllText(Path.Combine(folder,name+".json")));}catch(Exception){return null;}
        }
        public static bool Write(string file,object value){
            try {Directory.CreateDirectory(folder);File.WriteAllText(Path.Combine(folder,file+".json"),new JavaScriptSerializer().Serialize(value));return true;}catch(IOException){return false;}catch(UnauthorizedAccessException){return false;}
        }
        public static bool ClearCache(){
            try {
                if(Directory.Exists(folder)){
                    File.Delete(Path.Combine(folder,"forecast.json"));
                    File.Delete(Path.Combine(folder,"connection.json"));
                }
                return true;
            }catch(IOException){return false;}catch(UnauthorizedAccessException){return false;}
        }
        public static Bulletin Load(PlaceInfo p){
            if(p==null)throw new ArgumentNullException("p");
            string[] xy=p.Key.Split(',');
            var url="https://api.open-meteo.com/v1/forecast?latitude="+xy[0]+"&longitude="+xy[1]+"&current=temperature_2m,weather_code,is_day&daily=weather_code,sunrise,sunset&timezone=Asia%2FShanghai&forecast_days=2";
            var b=new JavaScriptSerializer().Deserialize<Bulletin>(Fetch(url));
            b.site=p.Key;b.fetched=Dates.InChina(DateTime.UtcNow).ToString("MM-dd HH:mm",CultureInfo.InvariantCulture);
            if(b.Index(Dates.InChina(DateTime.UtcNow))<0)throw new InvalidDataException();
            return b;
        }
        public static PlaceInfo[] Search(string input){
            string url="https://geocoding-api.open-meteo.com/v1/search?name="+Uri.EscapeDataString(input)+"&count=15&language=zh&format=json";
            return new JavaScriptSerializer().Deserialize<Lookup>(Fetch(url)).results??new PlaceInfo[0];
        }
        public static string Name(int c){
            switch(c){
                case 0:return "晴";case 1:return "大部晴朗";case 2:return "多云";case 3:return "阴";
                case 45:case 48:return "雾";case 51:case 53:case 55:return "毛毛雨";
                case 56:case 57:case 66:case 67:return "冻雨";
                case 61:return "小雨";case 63:return "中雨";case 65:return "大雨";
                case 71:return "小雪";case 73:return "中雪";case 75:return "大雪";case 77:return "雪粒";
                case 80:case 81:case 82:return "阵雨";case 85:case 86:return "阵雪";
                case 95:case 97:return "雷雨";case 96:case 99:return "雷雨伴冰雹";
                default:return "暂无数据";
            }
        }
    }
    sealed class CityDialog : Forms.Form {
        readonly Forms.TextBox field=new Forms.TextBox{Left=18,Top=17,Width=289,MaxLength=64};
        readonly Forms.ListBox places=new Forms.ListBox{Left=18,Top=58,Width=374,Height=161,IntegralHeight=false,HorizontalScrollbar=true};
        readonly Forms.Label hint=new Forms.Label{Left=18,Top=228,Width=382,Height=35,Text="搜索时会将输入的地名发送给 Open-Meteo。"};
        readonly Forms.Button search=new Forms.Button{Text="搜索",Left=316,Top=14,Width=76,Height=32};
        public bool ClearRequested {get;private set;}
        public PlaceInfo Selected {get{return places.SelectedItem as PlaceInfo;}}
        public CityDialog(PlaceInfo site){
            Text="天气地点";Font=new Drawing.Font("Microsoft YaHei UI",10);
            FormBorderStyle=Forms.FormBorderStyle.FixedDialog;StartPosition=Forms.FormStartPosition.CenterScreen;
            MaximizeBox=false;MinimizeBox=false;ClientSize=new Drawing.Size(410,311);
            if(site!=null){
                field.Text=site.name;
                places.Items.Add(site);places.SelectedIndex=0;
            }
            var ok=new Forms.Button{Text="使用此地点",Left=276,Top=261,Width=116,Height=34};
            var reset=new Forms.Button{Text="清除地点和缓存",Left=18,Top=261,Width=164,Height=34};
            Controls.AddRange(new Forms.Control[]{field,places,hint,search,ok,reset});
            AcceptButton=search;
            field.TextChanged+=delegate{places.Items.Clear();hint.Text="搜索时会将输入的地名发送给 Open-Meteo。";};
            search.Click+=async delegate{
                string key=field.Text.Trim();
                if(key.Length<2){hint.Text="请至少输入两个字。";return;}
                places.Items.Clear();search.Enabled=false;hint.Text="正在搜索…";
                try{
                    var results=await Task.Run(()=>Weather.Search(key));
                    if(IsDisposed||field.Text.Trim()!=key)return;
                    places.Items.Clear();places.Items.AddRange(results);
                    if(results.Length>0)places.SelectedIndex=0;
                    hint.Text=results.Length>0?"请选择匹配地区，再点「使用此地点」。":"未找到匹配地点，请尝试去掉市、区、县或使用拼音。";
                }catch(Exception){if(!IsDisposed)hint.Text="搜索失败，请检查网络后重试。";}
                finally{if(!IsDisposed)search.Enabled=true;}
            };
            reset.Click+=delegate{ClearRequested=true;DialogResult=Forms.DialogResult.OK;};
            ok.Click+=delegate{if(Selected!=null)DialogResult=Forms.DialogResult.OK;};
            places.DoubleClick+=delegate{if(Selected!=null)DialogResult=Forms.DialogResult.OK;};
        }
    }
}
