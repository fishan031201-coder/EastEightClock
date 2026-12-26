using System;
using System.Threading.Tasks;
using System.Windows;
using Forms=System.Windows.Forms;
namespace EastEight {
    sealed partial class ClockWindow {
        readonly Sky layer=new Sky();
        readonly System.Windows.Controls.Grid panel=new System.Windows.Controls.Grid{Width=ClockFace.W,Height=ClockFace.H};
        readonly Forms.ToolStripMenuItem headline=new Forms.ToolStripMenuItem();
        readonly Forms.ToolStripMenuItem weatherMenu=new Forms.ToolStripMenuItem("天气动画");
        readonly Forms.ToolStripMenuItem refresh=new Forms.ToolStripMenuItem("立即更新");
        readonly Forms.ToolStripMenuItem status=new Forms.ToolStripMenuItem{Enabled=false};
        readonly Options prefs=Weather.Read<Options>("weather")??new Options();
        Bulletin data=Weather.Read<Bulletin>("forecast");
        DateTime next=DateTime.MinValue,previewUntil=DateTime.MinValue;
        int preview=-1;
        bool sampleDay,fetching,failed,done; int failures;
        void Mount(){
            if(!prefs.HasSite())prefs.Site=null;
            if(data!=null && (prefs.Site==null || data.site!=prefs.Site.Key))data=null;
            panel.Children.Add(layer);panel.Children.Add(display);Content=panel;
        }
        void SetupWeather(){
            var enabled=new Forms.ToolStripMenuItem("显示天气动画"){Checked=prefs.Enabled};
            var live=new Forms.ToolStripMenuItem("跟随当前天气"){Checked=prefs.Live};
            var demo=new Forms.ToolStripMenuItem("预览动画（15 秒）");
            string[] labels={"晴天","晴夜","多云","阴天","雾","下雨","下雪","雷雨"};
            int[] modes={0,0,2,3,45,63,73,95};
            for(int i=0;i<labels.Length;i++){
                int item=i;
                demo.DropDownItems.Add(labels[i],null,delegate {
                    preview=modes[item];sampleDay=item!=1;previewUntil=DateTime.UtcNow.AddSeconds(15);PaintWeather();
                });
            }
            demo.DropDownItems.Add("结束预览",null,delegate {preview=-1;PaintWeather();});
            enabled.Click+=delegate{enabled.Checked=prefs.Enabled=!prefs.Enabled;next=DateTime.MinValue;Changed();};
            live.Click+=delegate{live.Checked=prefs.Live=!prefs.Live;Changed();};
            refresh.Click+=delegate{preview=-1;RequestForecast();};
            var city=new Forms.ToolStripMenuItem("更改地点…");
            city.Click+=delegate{Dispatcher.BeginInvoke(new Action(ChooseSite));};
            headline.Click+=delegate{Dispatcher.BeginInvoke(new Action(ChooseSite));};
            weatherMenu.DropDownItems.AddRange(new Forms.ToolStripItem[]{enabled,live,demo,new Forms.ToolStripSeparator(),city,refresh,status});
            menu.Items.Add(headline);menu.Items.Add(weatherMenu);
            menu.Items.Add(new Forms.ToolStripSeparator());
            PaintWeather();
        }
        void ChooseSite(){
            using(var picker=new CityDialog(prefs.Site)){
                picker.TopMost=Topmost;
                if(picker.ShowDialog()!=Forms.DialogResult.OK)return;
                if(!picker.ClearRequested && picker.Selected==null)return;
                prefs.Site=picker.ClearRequested ? null : picker.Selected;
                data=null;failed=false;failures=0;next=DateTime.MinValue;
                if(!Weather.ClearCache())Forms.MessageBox.Show("无法清除本机的天气缓存，请检查文件权限。","天气设置");
                Changed();RequestForecast();
            }
        }
        void Changed(){
            preview=-1;
            if(!Weather.Write("weather",prefs))Forms.MessageBox.Show("设置未能写入本机，重启后可能仍会使用之前的地点。","天气设置");
            PaintWeather();
        }
        async void RequestForecast(){
            if(fetching||done||!prefs.CanFetch())return;
            fetching=true;refresh.Enabled=false;PaintWeather();
            var place=prefs.Site;
            try {
                var result=await Task.Run(()=>Weather.Load(place));
                if(done || place!=prefs.Site || !prefs.CanFetch())return;
                data=result;Weather.Write("forecast",data);failed=false;failures=0;
            } catch(Exception) {if(place==prefs.Site && prefs.CanFetch()){failed=true;failures++;}}
            finally{
                fetching=false;
                if(!done){
                    refresh.Enabled=true;
                    next=place==prefs.Site?DateTime.UtcNow.AddMinutes(failed?(failures<3?0.5:5):30):DateTime.MinValue;
                    PaintWeather();
                }
            }
        }
        void WeatherTick(){
            if(prefs.CanFetch() && !fetching && (DateTime.UtcNow>=next || next-DateTime.UtcNow>TimeSpan.FromMinutes(31)))RequestForecast();
            PaintWeather();
        }
        void PaintWeather(){
            var now=Dates.InChina(DateTime.UtcNow);
            int i=data==null?-1:data.Index(now);
            bool fresh=data!=null && data.Fresh(now);
            bool realtime=prefs.Live&&fresh;
            int c=realtime?data.current.weather_code.Value:i>=0?data.daily.weather_code[i].Value:-1;
            bool day=data!=null&&data.IsDay(now,i);
            bool demo=preview>=0 && DateTime.UtcNow<previewUntil;
            layer.Set(demo?preview:prefs.Enabled?c:-1,demo?sampleDay:day,dark);
            refresh.Enabled=prefs.CanFetch()&&!fetching;
            string title=!prefs.HasSite()?"设置天气地点…":!prefs.Enabled?"天气已暂停":(c<0?(fetching?"更新中":"暂无数据"):(realtime?"当前":"今日")+Weather.Name(c));
            if(prefs.CanFetch() && fresh && data.current.temperature_2m.HasValue)title+="  ·  现在 "+data.current.temperature_2m.Value.ToString("0.#")+" °C";
            if(demo)title+="  ·  预览中";
            if(headline.Text!=title)headline.Text=title;
            string caption=title.Length>61?title.Substring(0,61):title;
            if(tray.Text!=caption)tray.Text=caption;
            string source=!prefs.CanFetch()?"未自动查询天气":"Open-Meteo  ·  "+(fetching?"正在更新":failed?(i<0?"离线，稍后重试":"缓存 "+data.fetched):data!=null?"更新于 "+data.fetched:"等待更新");
            if(status.Text!=source)status.Text=source;
        }
    }
}
