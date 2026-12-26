using System;
using System.IO;
using System.Globalization;
using System.Threading;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;
using Forms=System.Windows.Forms;
using Drawing=System.Drawing;
using Microsoft.Win32;
using System.Reflection;
using System.Runtime.InteropServices;

[assembly:AssemblyTitle("东八区时钟")]
[assembly:AssemblyDescription("透明桌面时钟 · UTC+8 · 公历和农历")]
[assembly:AssemblyProduct("东八区时钟")]
[assembly:AssemblyVersion("2.0.1.0")]

namespace EastEight {
    class Program {
        [STAThread] public static void Main() {
            bool first;
            using(var wake = new EventWaitHandle(false,EventResetMode.AutoReset,@"Local\EastEightClock_6941a328_Show",out first)) {
                if(!first) { wake.Set();return; }
                Forms.Application.EnableVisualStyles();
                var app=new Application();
                var clock=new ClockWindow();
                var request=ThreadPool.RegisterWaitForSingleObject(wake,delegate(object state,bool timeout){
                    app.Dispatcher.BeginInvoke(new Action(clock.Reveal));
                },null,Timeout.Infinite,false);
                try { app.Run(clock); } finally { request.Unregister(null); }
            }
        }
    }

    sealed partial class ClockWindow : Window {
        readonly ClockFace display=new ClockFace();
        readonly DispatcherTimer timer=new DispatcherTimer(DispatcherPriority.Normal);
        readonly Forms.ContextMenuStrip menu=new Forms.ContextMenuStrip();
        readonly Forms.NotifyIcon tray=new Forms.NotifyIcon();
        readonly Drawing.Icon appIcon=Drawing.Icon.ExtractAssociatedIcon(Assembly.GetExecutingAssembly().Location);
        readonly string settings=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                                           "EastEightClock","preferences.txt");
        readonly double[] factors={0.75,1.0,1.25,1.5,2.0};
        int sizeIndex=1;
        bool dark;
        static readonly Brush hitArea=new SolidColorBrush(Color.FromArgb(1,0,0,0));
        [DllImport("user32.dll")] static extern bool SetForegroundWindow(IntPtr handle);
        [DllImport("user32.dll")] static extern bool SetWindowPos(IntPtr window,IntPtr order,int left,int top,int width,int height,uint flags);
        IntPtr Handle { get {return new WindowInteropHelper(this).Handle;} }

        public ClockWindow() {
            Title="东八区时钟";
            WindowStyle=WindowStyle.None;
            ResizeMode=ResizeMode.NoResize;
            AllowsTransparency=true;
            Background=Brushes.Transparent;
            ShowInTaskbar=false;
            ShowActivated=false;
            WindowStartupLocation=WindowStartupLocation.Manual;
            Mount();
            Cursor=Cursors.SizeAll;
            // Keep the empty area completely clear when idle. Allow dragging through gaps once the pointer enters.
            MouseEnter+=delegate { Background=hitArea; };
            MouseLeave+=delegate { Background=Brushes.Transparent; };
            MouseLeftButtonDown+=delegate(object sender,MouseButtonEventArgs e) {
                if(e.LeftButton!=MouseButtonState.Pressed) return;
                e.Handled=true;
                try { DragMove(); } catch(InvalidOperationException) { return; }
                FitToScreen(); Save();
            };
            MouseRightButtonUp+=delegate(object sender,MouseButtonEventArgs e){e.Handled=true; ShowMenu();};
            Loaded+=delegate {
                Place();
                BuildMenu();
                tray.Text="东八区时钟 · 单击显示，右键设置";
                tray.Icon=appIcon;
                tray.MouseClick+=delegate(object sender,Forms.MouseEventArgs e){
                    if(e.Button==Forms.MouseButtons.Right) ShowMenu();
                    else if(e.Button==Forms.MouseButtons.Left) Reveal();
                };
                tray.Visible=true;
                SystemEvents.DisplaySettingsChanged+=ScreensChanged;
                timer.Tick+=delegate { Tick(); };
                Tick();
            };
            Closed+=delegate {
                done=true; timer.Stop(); SystemEvents.DisplaySettingsChanged-=ScreensChanged;
                tray.Visible=false; tray.Dispose(); appIcon.Dispose(); menu.Dispose();
            };
            Restore();
            ApplySize();
            display.SetTheme(dark);
            if(double.IsNaN(Left)||double.IsNaN(Top)) DefaultPosition();
        }
        void Tick() {
            var now=Dates.InChina(DateTime.UtcNow);
            display.Update(now); WeatherTick();
            timer.Interval=TimeSpan.FromMilliseconds(1010-now.Millisecond);
            if(!timer.IsEnabled)timer.Start();
        }
        void ScreensChanged(object sender,EventArgs args) {
            Dispatcher.BeginInvoke(new Action(FitToScreen));
        }
        void ApplySize() {
            double s=factors[sizeIndex];
            panel.LayoutTransform=new ScaleTransform(s,s);
            Width=ClockFace.W*s; Height=ClockFace.H*s;
        }
        void DefaultPosition() {
            Rect desktop=SystemParameters.WorkArea;
            Left=Math.Max(desktop.Left,desktop.Right-Width-32);
            Top=desktop.Top+36;
        }
        void Place() {
            FitToScreen();
            display.Update(Dates.InChina(DateTime.UtcNow));
        }
        void FitToScreen() {
            if(!IsLoaded) return;
            Matrix toPixels=PresentationSource.FromVisual(this).CompositionTarget.TransformToDevice;
            int x=(int)Math.Round(Left*toPixels.M11),y=(int)Math.Round(Top*toPixels.M22);
            int w=(int)Math.Ceiling(Width*toPixels.M11),h=(int)Math.Ceiling(Height*toPixels.M22);
            Drawing.Rectangle rect=Forms.Screen.FromRectangle(new Drawing.Rectangle(x,y,w,h)).WorkingArea;
            Left=Math.Max(rect.Left,Math.Min(x,rect.Right-w))/toPixels.M11;
            Top=Math.Max(rect.Top,Math.Min(y,rect.Bottom-h))/toPixels.M22;
        }
        public void Reveal() {
            if(!IsLoaded) return;
            WindowState=WindowState.Normal;
            Place();
            SetWindowPos(Handle, Topmost ? new IntPtr(-1) : IntPtr.Zero,0,0,0,0,0x43);
            Activate();
        }
        void Restore() {
            try {
                if(!File.Exists(settings)) return;
                string[] p=File.ReadAllLines(settings);
                if(p.Length!=5) return;
                int choice=int.Parse(p[2],CultureInfo.InvariantCulture);
                if(choice>=0 && choice<factors.Length) sizeIndex=choice;
                Topmost=p[3]=="1"; dark=p[4]=="1";
                double x=double.Parse(p[0],CultureInfo.InvariantCulture),y=double.Parse(p[1],CultureInfo.InvariantCulture);
                if(Math.Abs(x)<100000 && Math.Abs(y)<100000) { Left=x;Top=y; }
            } catch(IOException){} catch(UnauthorizedAccessException){} catch(FormatException){} catch(OverflowException){}
        }
        void Save() {
            try {
                Directory.CreateDirectory(Path.GetDirectoryName(settings));
                File.WriteAllLines(settings,new string[]{Left.ToString(CultureInfo.InvariantCulture),
                    Top.ToString(CultureInfo.InvariantCulture),sizeIndex.ToString(CultureInfo.InvariantCulture),
                    Topmost?"1":"0",dark?"1":"0"});
            } catch(IOException){} catch(UnauthorizedAccessException){}
        }
        void ShowMenu() {
            SetForegroundWindow(Handle);
            menu.Show(Forms.Cursor.Position);
        }
        void BuildMenu() {
            var pin=new Forms.ToolStripMenuItem("始终置顶"){Checked=Topmost};
            pin.Click+=delegate {Topmost=!Topmost;pin.Checked=Topmost;Save();};
            var color=new Forms.ToolStripMenuItem("深色文字"){Checked=dark};
            color.Click+=delegate {dark=!dark;color.Checked=dark;display.SetTheme(dark);PaintWeather();Save();};
            var scale=new Forms.ToolStripMenuItem("时钟大小");
            for(int i=0;i<factors.Length;i++) {
                int index=i;
                var item=new Forms.ToolStripMenuItem((factors[i]*100).ToString("0")+"%"){Checked=i==sizeIndex};
                item.Click+=delegate {
                    double right=Left+Width;
                    sizeIndex=index; ApplySize(); Left=right-Width;
                    FitToScreen(); Save();
                    foreach(Forms.ToolStripMenuItem option in scale.DropDownItems) option.Checked=option==item;
                };
                scale.DropDownItems.Add(item);
            }
            SetupWeather(); menu.Items.Add(pin); menu.Items.Add(color);menu.Items.Add(scale);
            menu.Items.Add("移回右上角",null,delegate{DefaultPosition(); Reveal();Save();});
            menu.Items.Add(new Forms.ToolStripSeparator());
            menu.Items.Add("退出时钟",null,delegate{Dispatcher.BeginInvoke(new Action(Close));});
        }
    }
}
