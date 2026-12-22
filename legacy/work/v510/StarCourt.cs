using System.Windows.Controls;
using System;
using System.Windows.Automation;
using System.IO;
using System.Diagnostics;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using System.Windows.Interop;
using System.Runtime.InteropServices;
using System.Reflection;
using Forms=System.Windows.Forms;
using P=System.Windows.Point;
class StarCourt:Window {
 [StructLayout(LayoutKind.Sequential)] struct Box{public int x,y,r,b;}
 [DllImport("user32.dll")]static extern IntPtr GetForegroundWindow();
 [DllImport("user32.dll")]static extern uint GetWindowThreadProcessId(IntPtr h,out int pid);
 [DllImport("user32.dll")]static extern bool GetClientRect(IntPtr h,out Box b);
 [DllImport("user32.dll")]static extern bool ClientToScreen(IntPtr h,ref Box b);
 [DllImport("user32.dll")]static extern bool IsIconic(IntPtr h);
 [DllImport("user32.dll")]static extern bool IsWindowVisible(IntPtr h);
 [DllImport("user32.dll")]static extern int GetWindowLong(IntPtr h,int k);
 [DllImport("user32.dll")]static extern int SetWindowLong(IntPtr h,int k,int v);
 [DllImport("user32.dll")]static extern bool SetWindowPos(IntPtr h,IntPtr after,int x,int y,int w,int height,int flags);
 [DllImport("user32.dll")]static extern bool SetProcessDpiAwarenessContext(IntPtr c);
 [DllImport("user32.dll")]static extern IntPtr WindowFromPoint(System.Drawing.Point p);
 static string folder=AppDomain.CurrentDomain.BaseDirectory;
 static string settings=Path.Combine(folder,"preferences.txt");
 static bool test;static System.Threading.EventWaitHandle quit;
 static StreamWriter log;
 IntPtr handle,target;
 Forms.NotifyIcon tray;
 DispatcherTimer timer=new DispatcherTimer();
 Stopwatch clock=Stopwatch.StartNew();
 Box previous; bool active,paused,full,night,off;
 int strength=26,scale=80; double t,last;
 BitmapImage girl=Load("original"),baby=Load("sleep");
 static BitmapImage Load(string id){
 var im=new BitmapImage();using(var stream=Assembly.GetExecutingAssembly().GetManifestResourceStream(id)){
 im.BeginInit();im.CacheOption=BitmapCacheOption.OnLoad;im.StreamSource=stream;im.EndInit();im.Freeze();return im;}}
 static bool Match(IntPtr h){
 int pid;GetWindowThreadProcessId(h,out pid);
 try{using(var p=Process.GetProcessById(pid)){
 if(p.ProcessName!="ChatGPT" && p.ProcessName!="Codex")return false;
 string f=p.MainModule.FileName;
 return f.StartsWith(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles),"WindowsApps","OpenAI.Codex_"),StringComparison.OrdinalIgnoreCase)&&f.IndexOf("__2p2nqsd0c76g0\\app\\",StringComparison.OrdinalIgnoreCase)>0;}}
 catch{return false;}}
 void Save(){if(test)return;try{File.WriteAllText(settings,string.Join(",",strength,scale,full,night,paused,autoColor,adapt,quiet,stars,showGirl,showPet,showTop));}catch(IOException){}catch(UnauthorizedAccessException){}}
 void Read(){try{var v=File.ReadAllText(settings).Split(',');strength=Math.Max(0,Math.Min(100,int.Parse(v[0])));scale=Math.Max(50,Math.Min(100,int.Parse(v[1])));full=bool.Parse(v[2]);night=bool.Parse(v[3]);paused=bool.Parse(v[4]);if(v.Length>=12){autoColor=bool.Parse(v[5]);adapt=bool.Parse(v[6]);quiet=bool.Parse(v[7]);stars=bool.Parse(v[8]);showGirl=bool.Parse(v[9]);showPet=bool.Parse(v[10]);showTop=bool.Parse(v[11]);}}catch{}}
 Forms.ToolStripMenuItem Add(string s,Action f){
 var item=new Forms.ToolStripMenuItem(s);tray.ContextMenuStrip.Items.Add(item);
 item.Click+=delegate{f();Save();InvalidateVisual();};return item;}
 void Menu(){
 tray=new Forms.NotifyIcon();tray.Icon=System.Drawing.SystemIcons.Application;tray.Text="星庭 StarCourt V5.10 · 右键设置，双击显隐";
 tray.ContextMenuStrip=new Forms.ContextMenuStrip();
 var hide=Add("暂时隐藏",()=>off=!off);
 var layout=Add("中央星盘",()=>full=!full);
 var color=Add("自动匹配窗口明暗",()=>autoColor=!autoColor);
 var dark=Add("手动深色配色",()=>{autoColor=false;night=!night;});
 var space=Add("自动避让侧栏",()=>{adapt=!adapt;located=false;left=0;right=1;nextScan=0;});
 var reduce=Add("阅读时淡化星盘",()=>quiet=!quiet);
 var sky=Add("繁星",()=>stars=!stars);
 var figure=Add("龙娘与光环",()=>showGirl=!showGirl);
 var pet=Add("睡龙",()=>showPet=!showPet);
 var decor=Add("星座与日月坠",()=>showTop=!showTop);
 var stop=Add("暂停动画",()=>paused=!paused);
 tray.ContextMenuStrip.Items.Add("-");
 var alpha=Add("透明度",()=>{});alpha.Enabled=false;
 Add("增加可见度 5%",()=>strength=Math.Min(100,strength+5));
 Add("降低可见度 5%",()=>strength=Math.Max(0,strength-5));
 var size=Add("龙娘",()=>{});size.Enabled=false;
 Add("放大龙娘",()=>scale=Math.Min(100,scale+5));Add("缩小龙娘",()=>scale=Math.Max(50,scale-5));
 Add("恢复默认",()=>{strength=26;scale=80;full=night=paused=off=false;autoColor=adapt=quiet=stars=showGirl=showPet=showTop=true;});
 tray.ContextMenuStrip.Items.Add("-");
 var exit=new Forms.ToolStripMenuItem("退出星庭");exit.Click+=delegate{Close();};tray.ContextMenuStrip.Items.Add(exit);
 tray.ContextMenuStrip.Opening+=delegate{color.Checked=autoColor;space.Checked=adapt;reduce.Checked=quiet;sky.Checked=stars;figure.Checked=showGirl;pet.Checked=showPet;decor.Checked=showTop;hide.Checked=off;layout.Checked=full;dark.Checked=night;stop.Checked=paused;alpha.Text="装饰不透明度 "+strength+"%";size.Text="龙娘大小 "+scale+"%";};
 tray.DoubleClick+=delegate{off=!off;};tray.Visible=true;
 tray.ShowBalloonTip(2800,"星庭 V5 已运行","星庭按钮左键切换昼夜，右键打开设置。再次运行程序退出。",Forms.ToolTipIcon.Info);
 }
 public StarCourt(){
 Title="StarCourt V5.10";WindowStyle=WindowStyle.None;ResizeMode=ResizeMode.NoResize;AllowsTransparency=true;Background=Brushes.Transparent;ShowInTaskbar=false;ShowActivated=false;Focusable=false;IsHitTestVisible=false;
 Width=2;Height=2;Left=-5000;Top=-5000;Read();
 SourceInitialized+=delegate{
 handle=new WindowInteropHelper(this).Handle;
 SetWindowLong(handle,-20,GetWindowLong(handle,-20)|0x080000a0);
 InitBadge();if(test){
 foreach(double mode in new double[]{0,1}){
 var v=new DrawingVisual();using(var dc=v.RenderOpen()){ConstellationPoint(dc,new P(24,24),cream,0,1.57,mode);}
 var img=new RenderTargetBitmap(48,48,96,96,PixelFormats.Pbgra32);img.Render(v);byte[] bytes=new byte[48*48*4];img.CopyPixels(bytes,192,0);
 log.WriteLine("darkMode="+mode+" haloAlpha="+bytes[(30*48+30)*4+3]);
 }}
 if(test)log.WriteLine("taskbar="+Taskbar(FindWindow("Shell_TrayWnd",null))+" dark="+Command("切换到深色主题")+" light="+Command("切换到浅色主题"));if(!test)Menu();
 timer.Interval=TimeSpan.FromMilliseconds(65);timer.Tick+=Tick;timer.Start();
 };
 Closed+=delegate{timer.Stop();if(panel!=null)panel.Close();if(badge!=null)badge.Close();if(tray!=null){tray.Visible=false;tray.Dispose();}};
 }
 [DllImport("user32.dll")]static extern IntPtr GetAncestor(IntPtr window,int mode);
 [DllImport("user32.dll")]static extern IntPtr GetDC(IntPtr h);
 [DllImport("user32.dll")]static extern int ReleaseDC(IntPtr h,IntPtr dc);
 [DllImport("gdi32.dll")]static extern uint GetPixel(IntPtr dc,int x,int y);
 bool autoColor=true,adapt=true,quiet=true,busy,chat,stars=true,showGirl=true,showPet=true,showTop=true;
 double left,right=1,nextScan,nextColor,level,mix;
 bool IsDark(Box a){
 int votes=0,valid=0;
 IntPtr dc=GetDC(IntPtr.Zero);if(dc==IntPtr.Zero)return night;
 try{
 for(int i=0;i<9;i++){
 int x=(int)(a.r*(left+(right-left)*(.14+.09*i))),y=(int)(a.b*(.23+.22*(i%3)));
 if(GetForegroundWindow()!=target||GetAncestor(WindowFromPoint(new System.Drawing.Point(a.x+x,a.y+y)),2)!=target)continue;
 uint c=GetPixel(dc,a.x+x,a.y+y);if(c==uint.MaxValue)continue;
 valid++;double light=(c&255)*.2126+((c>>8)&255)*.7152+((c>>16)&255)*.0722;
 votes+=light<110?-1:light>155?1:0;
 }
 }finally{ReleaseDC(IntPtr.Zero,dc);}
 if(test)log.WriteLine("valid="+valid+" votes="+votes);return votes<=-3||votes<3&&night;
 }
 class LayoutInfo{
 public double l,r,top;public bool home,chat,document,blocked,found;
 public int count;
 }
 int misses; bool located; double inset;
 static LayoutInfo MeasureApp(IntPtr app,Box box){
 var result=new LayoutInfo();
 var walker=TreeWalker.ControlViewWalker;
 var pending=new System.Collections.Generic.Queue<AutomationElement>();
 pending.Enqueue(AutomationElement.FromHandle(app));
 var watch=Stopwatch.StartNew();double limit=box.x+box.r;
 while(pending.Count>0&&result.count<210&&watch.ElapsedMilliseconds<720){
 var e=pending.Dequeue();
 for(var node=walker.GetFirstChild(e);node!=null&&result.count++<210;node=walker.GetNextSibling(node)){
 var b=node.Current.BoundingRectangle;
 if(b.IsEmpty||b.Width<100||b.Height<44||b.Bottom<box.y||b.Top>box.y+box.b)continue;
 var kind=node.Current.ControlType;
 string css=node.Current.ClassName??"";
 if(kind==ControlType.Window||css.Contains("codex-dialog")||css.Contains("image-preview-dialog")){result.blocked=true;return result;}
 if(kind==ControlType.Document){
 if(result.document){if(b.Left>box.x+box.r*.2)limit=Math.Min(limit,b.Left);else result.blocked=true;continue;}
 result.document=true;
 }
 if(css.Contains("app-shell-left-panel"))continue;
 bool home=css.Contains("[container-type:size]")&&css.Contains("has-[[data-work-on")&&b.Height>box.b*.52;
 if(home||css.Contains("group/thread-scroll-layout")||css.Contains("thread-scroll-container")){
 result.home=home;result.found=true;result.l=Math.Max(0,(b.Left-box.x)/box.r);result.r=Math.Min(1,(b.Right-box.x)/box.r);result.top=Math.Max(0,(b.Top-box.y)/box.b);
 }
 if(css.Contains("ms-auto")&&css.Contains("shrink-0")&&b.Height>box.b*.56&&b.Left>box.x+box.r*.2){limit=Math.Min(limit,b.Left);continue;}
 if(b.Height>box.b*.46&&b.Width>=255)pending.Enqueue(node);
 if(result.found&&b.Width>250&&b.Height>=55&&b.Height<box.b*.58&&b.Bottom>box.y+box.b*.1&&b.Top<box.y+box.b*.76&&b.Left>=box.x+result.l*box.r-2&&b.Right<=box.x+result.r*box.r+2)result.chat=true;
 }}
 result.r=Math.Min(result.r,(limit-box.x)/box.r);
 result.found=result.found&&!result.blocked&&(result.r-result.l)*box.r>350;
 return result;
 }
 void Scan(Box box,double now){
 if(autoColor&&now>=nextColor){nextColor=now+1.25;night=IsDark(box);}
 if(busy||now<nextScan)return;
 busy=true;nextScan=now+(located?.85:.38);
 var app=target;
 System.Threading.Tasks.Task.Run(delegate{
 LayoutInfo info=null;
 try{info=MeasureApp(app,box);}catch(Exception){}
 if(Dispatcher.HasShutdownStarted)return;
 Dispatcher.BeginInvoke(new Action(delegate{
 busy=false;
 if(target!=app||!previous.Equals(box))return;if(changing||GetForegroundWindow()!=app&&located)return;
 if(info==null||!info.document||(!info.found&&!info.blocked)){
 if(++misses<4)return;
 }else misses=0;
 if(info==null){located=false;InvalidateVisual();return;}
 if(test)log.WriteLine("home="+info.home+" found="+info.found+" document="+info.document+" bounds="+Math.Round(info.l*box.r)+".."+Math.Round(info.r*box.r)+" chat="+info.chat+" night="+night+" nodes="+info.count);
 located=info.document&&info.found;inset=info.top;if(!located){InvalidateVisual();return;}
 left=adapt?info.l:0;right=info.r;chat=!info.home&&info.chat;InvalidateVisual();
 }));
 });
 }
 static Brush Blend(Brush a,Brush b,double f){
 var x=((SolidColorBrush)a).Color;var y=((SolidColorBrush)b).Color;
 return new SolidColorBrush(Color.FromRgb((byte)(x.R+(y.R-x.R)*f),(byte)(x.G+(y.G-x.G)*f),(byte)(x.B+(y.B-x.B)*f)));
 }

 Window badge,panel; IntPtr badgeH,panelH; bool panelNight;
 System.Windows.Controls.Border chip;
 System.Windows.Controls.TextBlock caption;
 [DllImport("user32.dll")]static extern uint GetDpiForWindow(IntPtr h);
 Window Floating(string title,double width,double height){
 return new Window{Title=title,WindowStyle=WindowStyle.None,ResizeMode=ResizeMode.NoResize,AllowsTransparency=true,Background=Brushes.Transparent,ShowInTaskbar=false,ShowActivated=false,Width=width,Height=height,Left=-5000,Top=-5000,Topmost=false};
 }
 void InitBadge(){
 badge=Floating("星庭设置",94,24);
 caption=new TextBlock{Text="✦ 星庭  v5.10",FontSize=12,FontWeight=FontWeights.SemiBold,VerticalAlignment=VerticalAlignment.Center,HorizontalAlignment=HorizontalAlignment.Center};
 chip=new Border{Child=caption,CornerRadius=new CornerRadius(13),BorderThickness=new Thickness(1),Cursor=System.Windows.Input.Cursors.Hand,ToolTip="左键切换昼夜 · 右键打开设置"};
 badge.Content=chip;
 badgeH=new WindowInteropHelper(badge).EnsureHandle();
 SetWindowLong(badgeH,-20,GetWindowLong(badgeH,-20)|0x08000080);
 chip.MouseLeftButtonUp+=(sender,e)=>{e.Handled=true;if(!changing)ChangeTheme();};
 chip.MouseRightButtonUp+=(sender,e)=>{e.Handled=true;if(!changing)TogglePanel();};
 ToolTipService.SetInitialShowDelay(chip,320);
 chip.MouseEnter+=delegate{chip.Opacity=1;};chip.MouseLeave+=delegate{chip.Opacity=.92;};
 panel=Floating("星庭 · 外观设置",298,635);
 panelH=new WindowInteropHelper(panel).EnsureHandle();
 panel.Deactivated+=delegate{if(panel.IsVisible)panel.Hide();};
 panel.PreviewKeyDown+=delegate(object sender,System.Windows.Input.KeyEventArgs e){if(e.Key==System.Windows.Input.Key.Escape)panel.Hide();};
 }
 int lastX=int.MinValue,lastY,lastD;
 void Anchor(Box a){
 double d=Math.Max(1,GetDpiForWindow(target)/96.0);
 int x=a.x+(located&&right<.99?(int)(a.r*right-112*d):a.r-(int)(282*d)),y=a.y+(int)(6*d);
 if(changing)return;if(!badge.IsVisible){badge.Show();lastX=int.MinValue;}
 if(panelNight!=night||chip.Background==null){
 panelNight=night;chip.Background=Ink(night?"#29243F":"#F4F0FE");chip.BorderBrush=Ink(night?"#75608F":"#D7C9EE");caption.Foreground=Ink(night?"#F3DAA1":"#72539D");}
 if(lastX!=x||lastY!=y||lastD!=(int)(94*d)){lastX=x;lastY=y;lastD=(int)(94*d);SetWindowPos(badgeH,IntPtr.Zero,x,y,lastD,(int)(24*d),0x14);}
 if(panel.IsVisible){
 var area=Forms.Screen.FromHandle(target).WorkingArea;
 int width=(int)(298*d),height=Math.Min((int)(635*d),Math.Min(a.b-(int)(46*d),area.Height-12));
 int px=Math.Max(area.Left,Math.Min(x+(int)(94*d)-width,area.Right-width));
 int py=Math.Max(area.Top,Math.Min(a.y+(int)(36*d),area.Bottom-height));
 SetWindowPos(panelH,IntPtr.Zero,px,py,width,height,0x50);
 }}
 StackPanel stack;Brush text,accent,muted;
 void Label(string value,bool heading){
 stack.Children.Add(new TextBlock{Text=value,FontSize=heading?16:12,FontWeight=FontWeights.SemiBold,Foreground=heading?text:accent,Margin=new Thickness(0,heading?0:11,0,6)});
 }
 void Switch(string name,bool state,Action<bool> update){
 var toggle=new CheckBox{Content=name,IsChecked=state,Foreground=text,FontSize=13,Margin=new Thickness(0,4,0,4),VerticalContentAlignment=VerticalAlignment.Center};
 toggle.Click+=delegate{update(toggle.IsChecked==true);Save();InvalidateVisual();};stack.Children.Add(toggle);}
 void Range(string name,int start,int end,int val,Action<int> update){
 var row=new DockPanel{Margin=new Thickness(0,5,0,4)};
 var value=new TextBlock{Text=name+"  "+val+"%",Foreground=text,Width=112,VerticalAlignment=VerticalAlignment.Center};
 var slider=new Slider{Minimum=start,Maximum=end,Value=val,TickFrequency=1,IsSnapToTickEnabled=true,IsMoveToPointEnabled=true};
 slider.ValueChanged+=delegate{int n=(int)slider.Value;value.Text=name+"  "+n+"%";update(n);InvalidateVisual();};
 slider.PreviewMouseLeftButtonUp+=delegate{Save();};slider.LostKeyboardFocus+=delegate{Save();};
 row.Children.Add(value);row.Children.Add(slider);stack.Children.Add(row);}
 void BuildPanel(){
 text=Ink(night?"#F7F2FF":"#362E4A");accent=Ink(night?"#DAC0FF":"#7850A2");muted=Ink(night?"#AC9FC3":"#796D8E");
 stack=new StackPanel{Margin=new Thickness(17,14,17,14)};
 var title=new DockPanel();var close=new Button{Content="×",Width=25,Height=25,Foreground=text,Background=Brushes.Transparent,BorderThickness=new Thickness(0),FontSize=18};close.Click+=delegate{panel.Hide();};DockPanel.SetDock(close,Dock.Right);title.Children.Add(close);
 title.Children.Add(new TextBlock{Text="✦  星庭   /   外观设置",FontSize=16,FontWeight=FontWeights.SemiBold,Foreground=text,VerticalAlignment=VerticalAlignment.Center});stack.Children.Add(title);
 Label("显示",false);
 Switch("启用星庭",!off,v=>off=!v);
 Range("不透明度",0,100,strength,v=>strength=v);
 Range("龙娘大小",50,100,scale,v=>scale=v);
 var presets=new System.Windows.Controls.Primitives.UniformGrid{Columns=2,Margin=new Thickness(0,7,0,0)};
 string[] codes={"codex-theme-v1:{\"codeThemeId\":\"codex\",\"theme\":{\"accent\":\"#BEA3FF\",\"accentSource\":\"custom\",\"contrast\":60,\"fonts\":{\"code\":null,\"ui\":null},\"ink\":\"#F6F2FF\",\"opaqueWindows\":true,\"semanticColors\":{\"diffAdded\":\"#40C977\",\"diffRemoved\":\"#FA423E\",\"skill\":\"#C5B8FF\"},\"surface\":\"#12132E\"},\"variant\":\"dark\"}","codex-theme-v1:{\"codeThemeId\":\"codex\",\"theme\":{\"accent\":\"#7859B1\",\"accentSource\":\"custom\",\"contrast\":45,\"fonts\":{\"code\":null,\"ui\":null},\"ink\":\"#352D48\",\"opaqueWindows\":true,\"semanticColors\":{\"diffAdded\":\"#00A240\",\"diffRemoved\":\"#BA2623\",\"skill\":\"#7859B1\"},\"surface\":\"#FFFFFF\"},\"variant\":\"light\"}"};
 for(int i=0;i<2;i++){
 int index=i;var btn=new Button{Content=i==0?"复制永夜配色":"复制白昼配色",Height=28,Background=Brushes.Transparent,Foreground=accent,BorderBrush=accent,Margin=new Thickness(1)};
 btn.Click+=delegate{try{Clipboard.SetText(codes[index]);btn.Content="已复制 · 外观中导入";}catch{btn.Content="请重试";}};presets.Children.Add(btn);}
 stack.Children.Add(presets);
 Label("场景适配",false);
 var themeButton=new Button{Content="☀  切换客户端与星庭明暗  ☾",Background=Ink("#72529C"),Foreground=Brushes.White,BorderThickness=new Thickness(0),Height=31,Margin=new Thickness(0,3,0,5)};
 themeButton.Click+=delegate{ChangeTheme();};stack.Children.Add(themeButton);
 Switch("跟随窗口明暗",autoColor,v=>{autoColor=v;nextColor=0;});
 Switch("自动避让侧栏",adapt,v=>{adapt=v;located=false;left=0;right=1;nextScan=0;});
 Switch("阅读时淡化星盘",quiet,v=>quiet=v);
 Label("图层与动效",false);
 Switch("中央星盘",full,v=>full=v);
 Switch("繁星",stars,v=>stars=v);
 Switch("龙娘与光环",showGirl,v=>showGirl=v);
 Switch("沉睡的小龙",showPet,v=>showPet=v);
 Switch("龙星座与日月坠",showTop,v=>showTop=v);
 Switch("播放动画",!paused,v=>paused=!v);
 var done=new Button{Content="完成",Foreground=Brushes.White,Background=Ink("#7956A8"),Height=31,BorderThickness=new Thickness(0),Margin=new Thickness(0,12,0,0)};
 done.Click+=delegate{Save();panel.Hide();};stack.Children.Add(done);
 panel.Content=new Border{CornerRadius=new CornerRadius(14),BorderThickness=new Thickness(1),BorderBrush=Ink(night?"#57496D":"#D6C8E7"),Background=Ink(night?"#211E33":"#FFFDFF"),Child=new ScrollViewer{VerticalScrollBarVisibility=ScrollBarVisibility.Auto,Content=stack}};
 }
 [DllImport("user32.dll",CharSet=CharSet.Unicode)]static extern int GetClassName(IntPtr hwnd,System.Text.StringBuilder cls,int length);
 [DllImport("user32.dll")]static extern bool SetForegroundWindow(IntPtr h);
 [DllImport("user32.dll")]static extern IntPtr FindWindow(string cls,string name);
 static bool Taskbar(IntPtr h){
 if(h==IntPtr.Zero)return false;
 var name=new System.Text.StringBuilder(128);
 GetClassName(GetAncestor(h,2),name,name.Capacity);
 return name.ToString()=="Shell_TrayWnd"||name.ToString()=="Shell_SecondaryTrayWnd"||name.ToString()=="NotifyIconOverflowWindow"||name.ToString()=="TopLevelWindowForOverflowXamlIsland";
 }
 bool changing=false;
 static AutomationElement SearchBox(IntPtr window){
 if(GetForegroundWindow()!=window)return null;
 var f=AutomationElement.FocusedElement;
 int pid;GetWindowThreadProcessId(window,out pid);
 if(f==null||f.Current.ProcessId!=pid||f.Current.ControlType!=ControlType.ComboBox)return null;
 var parent=TreeWalker.ControlViewWalker.GetParent(f);
 if(parent==null||!parent.Current.ClassName.Contains("unified-search-surface"))return null;
 var dialog=TreeWalker.ControlViewWalker.GetParent(parent);
 return dialog!=null&&dialog.Current.ClassName.Contains("command-menu-dialog")?f:null;
 }
 static int Command(string name){
 if(name==null)return 0;
 string s=name.Trim().Replace(" ","").ToLowerInvariant();
 if(s=="切换至深色模式"||s=="切换至暗色主题"||s=="切换为暗色主题"||s=="切换到深色外观"||s=="switchtodarktheme"||s=="switchtodarkmode"||s=="切换到深色主题"||s=="切换为深色主题"||s=="切换到深色模式"||s=="切换至深色主题"||s=="切换到暗色主题"||s=="切换为深色模式")return 1;
 if(s=="切换至浅色模式"||s=="切换至亮色主题"||s=="切换为亮色主题"||s=="切换到浅色外观"||s=="switchtolighttheme"||s=="switchtolightmode"||s=="切换到浅色主题"||s=="切换为浅色主题"||s=="切换到浅色模式"||s=="切换至浅色主题"||s=="切换到亮色主题"||s=="切换为浅色模式")return -1;
 return 0;
 }
 static int NativeSwitch(IntPtr window){
 if(GetForegroundWindow()!=window||!Match(window))return 0;
 Forms.SendKeys.SendWait("^+p");System.Threading.Thread.Sleep(170);
 AutomationElement input=null;
 for(int i=0;i<28&&input==null;i++){System.Threading.Thread.Sleep(45);input=SearchBox(window);}
 if(input==null)return 0;
 object vp;
 if(!input.TryGetCurrentPattern(ValuePattern.Pattern,out vp))return 0;
 var value=(ValuePattern)vp;
 if(value.Current.IsReadOnly||value.Current.Value.Length>0)return 0;
 value.SetValue("theme");
 bool opened=false;for(int i=0;i<17;i++){
 System.Threading.Thread.Sleep(i==0?180:92);
 if(GetForegroundWindow()!=window)return 0;
 var focused=SearchBox(window);if(focused==null)continue;var root=TreeWalker.ControlViewWalker.GetParent(focused);
 if(!opened&&i==5){object retry;if(focused.TryGetCurrentPattern(ValuePattern.Pattern,out retry)&&((ValuePattern)retry).Current.Value.Length==0)((ValuePattern)retry).SetValue("theme");}var rows=root.FindAll(TreeScope.Descendants,new PropertyCondition(AutomationElement.ControlTypeProperty,ControlType.ListItem));
 foreach(AutomationElement row in rows){
 if(row.Current.ControlType!=ControlType.ListItem)continue;string label=row.Current.Name;object sub;if(!opened&&(label=="主题 Codex"||label=="Theme Codex"||label=="Themes Codex"||label=="主题"||label=="Theme")&&row.TryGetCurrentPattern(InvokePattern.Pattern,out sub)&&GetForegroundWindow()==window){opened=true;((InvokePattern)sub).Invoke();System.Threading.Thread.Sleep(90);break;}int mode=Command(label);if(mode==0||!opened)continue;
 AutomationElement item=row;
 for(int j=0;j<5&&item!=null;j++,item=TreeWalker.ControlViewWalker.GetParent(item)){
 if(item.Current.ControlType==ControlType.Window||item.Current.ControlType==ControlType.ComboBox)break;
 if(item.Current.IsOffscreen)continue;
 object action;
 if(item.TryGetCurrentPattern(InvokePattern.Pattern,out action)&&GetForegroundWindow()==window){
 ((InvokePattern)action).Invoke();return mode;}
 if(item.TryGetCurrentPattern(SelectionItemPattern.Pattern,out action)&&((SelectionItemPattern)action).Current.IsSelected&&GetForegroundWindow()==window){
 Forms.SendKeys.SendWait("{ENTER}");return mode;}
 }
 }}
 return 0;
 }
 async void ChangeTheme(){
 if(changing||target==IntPtr.Zero)return;
 panel.Hide();SetForegroundWindow(target);transitionDark=ReadOrigin(target);covered=false;changing=true;transitionStart=clock.Elapsed.TotalSeconds;transitionEnd=-1;confirmedAt=-1;destination=0;timer.Interval=TimeSpan.FromMilliseconds(18);
 var window=target;
 try{
 
 InvalidateVisual();if(!await WaitCover(window)){NotifyTheme();return;}if(test)log.WriteLine("cover ready="+covered);
 int result=await System.Threading.Tasks.Task.Run(()=>{int mode=0;try{mode=NativeSwitch(window);return mode;}finally{if(mode==0&&SearchBox(window)!=null&&GetForegroundWindow()==window)Forms.SendKeys.SendWait("{ESC}");}});if(test)log.WriteLine("originDark="+transitionDark+" native="+result+" elapsed="+(clock.Elapsed.TotalSeconds-transitionStart));
 if(result!=0){
 destination=result;confirmedAt=clock.Elapsed.TotalSeconds;autoColor=true;night=result>0;mix=night?1:0;nextColor=clock.Elapsed.TotalSeconds+1.5;Save();InvalidateVisual();
 }else NotifyTheme();
 }catch(Exception){NotifyTheme();}finally{FinishTransition();}
 }
 async void FinishTransition(){
 var app=target;
 await System.Threading.Tasks.Task.Delay(destination==0?105:320);
 int stable=0;
 for(int i=0;i<14&&stable<2;i++){
 bool closed=await System.Threading.Tasks.Task.Run(()=>MenuClosed(app));
 stable=closed?stable+1:0;
 await System.Threading.Tasks.Task.Delay(45);}
 if(test)log.WriteLine("closed="+stable);
 transitionEnd=clock.Elapsed.TotalSeconds;
 await System.Threading.Tasks.Task.Delay(330);changing=false;nextScan=0;InvalidateVisual();
 }
 void NotifyTheme(){if(tray!=null)tray.ShowBalloonTip(3500,"星庭","未确认主题命令。可在 Codex 的 Ctrl + Shift + P 菜单搜索 theme，选择切换主题。",Forms.ToolTipIcon.Info);}

 void TogglePanel(){
 if(panel.IsVisible){panel.Hide();return;}
 BuildPanel();panel.Show();Anchor(previous);panel.Activate();}

 [DllImport("user32.dll")]static extern IntPtr GetWindow(IntPtr h,int cmd);
 [DllImport("user32.dll")]static extern bool IsWindow(IntPtr h);
 [DllImport("dwmapi.dll")]static extern int DwmGetWindowAttribute(IntPtr h,int attr,out int data,int size);
 IntPtr seenForeground;double retry;
 bool Cloaked(IntPtr h){int n;return DwmGetWindowAttribute(h,14,out n,4)==0&&n!=0;}
 void ChooseWindow(IntPtr fg,double now){
 if(target!=IntPtr.Zero&&!IsWindow(target)){target=IntPtr.Zero;located=false;}
 if(fg==target&&target!=IntPtr.Zero||fg==panelH||fg==badgeH||fg==handle)return;
 if(fg==seenForeground&&(target!=IntPtr.Zero||now<retry))return;
 seenForeground=fg;retry=now+1.2;
 IntPtr candidate=IntPtr.Zero;
 if(fg!=IntPtr.Zero&&!Taskbar(fg)&&GetWindow(fg,4)==IntPtr.Zero){
 int id;GetWindowThreadProcessId(fg,out id);int current;GetWindowThreadProcessId(target,out current);
 if((target==IntPtr.Zero||current==id||!IsWindowVisible(target)||IsIconic(target))&&Match(fg))candidate=fg;}
 if(candidate==IntPtr.Zero&&target==IntPtr.Zero){
 foreach(var p in Process.GetProcessesByName("ChatGPT"))using(p){
 try{var a=p.MainWindowHandle;if(a!=IntPtr.Zero&&Match(a)){candidate=a;break;}}catch{}}
 }
 if(candidate!=IntPtr.Zero&&candidate!=target){target=candidate;located=false;InvalidateVisual();nextColor=nextScan=0;}
 }
 void StackAbove(IntPtr layer,IntPtr app){
 if(layer==IntPtr.Zero||app==IntPtr.Zero)return;
 IntPtr prev=GetWindow(app,3);
 if(prev==layer)return;
 if(prev!=IntPtr.Zero&&(GetWindowLong(prev,-20)&8)!=0)prev=IntPtr.Zero;
 SetWindowPos(layer,prev,0,0,0,0,0x213);
 }
 void ArrangeLayers(){
 if(!active||target==IntPtr.Zero)return;
 if(changing&&GetForegroundWindow()==target&&IsVisible){
 if(GetWindow(target,3)!=handle)StackAbove(handle,target);
 if(badge.IsVisible)badge.Hide();
 return;
 }
 IntPtr baseWin=target;
 if(IsVisible){StackAbove(handle,target);baseWin=handle;}
 if(badge.IsVisible)StackAbove(badgeH,baseWin);
 }
 bool transitionDark;
 bool covered;
 [DllImport("dwmapi.dll")]static extern int DwmFlush();
 async System.Threading.Tasks.Task<bool> WaitCover(IntPtr app){
 for(int i=0;i<40;i++){
 if(app!=target||GetForegroundWindow()!=app)return false;
 if(covered&&GetWindow(app,3)==handle){
 await System.Threading.Tasks.Task.Delay(40);
 DwmFlush();
 return GetForegroundWindow()==app&&GetWindow(app,3)==handle;}
 await System.Threading.Tasks.Task.Delay(20);
 }
 return false;
 }
 static bool MenuClosed(IntPtr app){
 if(GetForegroundWindow()!=app)return true;
 try{
 var focus=AutomationElement.FocusedElement;
 var w=TreeWalker.ControlViewWalker;
 for(int i=0;i<5&&focus!=null;i++,focus=w.GetParent(focus)){
 if((focus.Current.ClassName??"").Contains("command-menu-dialog"))return false;}
 return true;
 }catch{return false;}
 }
 bool ReadOrigin(IntPtr app){
 var a=previous;var samples=new System.Collections.Generic.List<int>();
 IntPtr dc=GetDC(IntPtr.Zero);if(dc==IntPtr.Zero)return night;
 try{
 for(int i=0;i<21;i++){
 int x=a.x+(int)(a.r*(left+(right-left)*(.22+.093*(i%7)))),y=a.y+(int)(a.b*(.105+.16*(i/7)));
 if(GetForegroundWindow()!=app||GetAncestor(WindowFromPoint(new System.Drawing.Point(x,y)),2)!=app)continue;
 uint c=GetPixel(dc,x,y);if(c!=uint.MaxValue)samples.Add((int)((c&255)*.2126+((c>>8)&255)*.7152+((c>>16)&255)*.0722));
 }}finally{ReleaseDC(IntPtr.Zero,dc);}
 samples.Sort();if(samples.Count<5)return night;
 int median=samples[samples.Count/2];return median<105||median<155&&night;
 }

 void Tick(object sender,EventArgs args){
 if(!test&&quit.WaitOne(0)){Close();return;} double now=clock.Elapsed.TotalSeconds;
 if(test&&now>3.3&&!renderChecked&&located){
 renderChecked=true;var img=new RenderTargetBitmap((int)ActualWidth,(int)ActualHeight,96,96,PixelFormats.Pbgra32);img.Render(this);
 int stride=img.PixelWidth*4;byte[] px=new byte[stride*img.PixelHeight];img.CopyPixels(px,stride,0);int inside=0,outside=0,peak=0;
 for(int iy=0;iy<img.PixelHeight;iy++)for(int ix=0;ix<img.PixelWidth;ix++)if(px[iy*stride+4*ix+3]>0){if(ix>=Math.Ceiling(right*img.PixelWidth)||ix<Math.Floor(left*img.PixelWidth)||iy<Math.Floor(inset*img.PixelHeight))outside++;else {inside++;if(ix>img.PixelWidth*(right-(right-left)*.22)&&iy>img.PixelHeight*.66)peak=Math.Max(peak,(int)px[iy*stride+4*ix+3]);}}
 log.WriteLine("outside="+outside+" inside="+inside+" girlAlpha="+peak+" slider="+strength);}
 if(test&&now>6){log.WriteLine("frames="+frames+" active="+active);Close();return;}
 IntPtr fg=GetForegroundWindow();
 ChooseWindow(fg,now);
 Box a;
 if(target==IntPtr.Zero||IsIconic(target)||Cloaked(target)||!IsWindowVisible(target)||!GetClientRect(target,out a)||a.r<540||a.b<380||!ClientToScreen(target,ref a)){
 if(active){Hide();active=false;}if(badge.IsVisible)badge.Hide();if(panel.IsVisible)panel.Hide();last=now;timer.Interval=TimeSpan.FromMilliseconds(170);return;}
 timer.Interval=TimeSpan.FromMilliseconds(changing?18:paused?140:fg==target?65:155);
 if(!active||!previous.Equals(a)){
 if(!previous.Equals(a)){if(a.r!=previous.r||a.b!=previous.b){located=false;left=0;right=1;}nextScan=0;}previous=a;if(!active)Show();
 SetWindowPos(handle,IntPtr.Zero,a.x,a.y,a.r,a.b,0x14);active=true;
 if(test)log.WriteLine("client="+a.r+"x"+a.b+" flags="+GetWindowLong(handle,-20).ToString("X"));
 }
 Anchor(a);ArrangeLayers();
 if(test&&now>1.5&&!tested){tested=true;
 var pt=new System.Drawing.Point(a.x+(located&&right<.99?(int)(a.r*right-68):a.r-230),a.y+17);
 log.WriteLine("taskbar="+Taskbar(FindWindow("Shell_TrayWnd",null)));log.WriteLine("badge hit="+(WindowFromPoint(pt)==badgeH));
 BuildPanel();panel.Show();Anchor(a);log.WriteLine("panel controls="+stack.Children.Count);panel.Hide();}
 if(off&&!changing){if(IsVisible)Hide();ArrangeLayers();last=now;return;}if(!IsVisible){Show();SetWindowPos(handle,IntPtr.Zero,a.x,a.y,a.r,a.b,0x14);Anchor(a);}
 if(!panel.IsVisible&&!changing&&(!located||fg==target))Scan(a,now);
 double dt=Math.Min(.18,now-last),old=level,prevMix=mix;
 if(!paused)t+=dt;
 level+=((quiet&&chat?1:0)-level)*Math.Min(1,dt*5);
 mix+=((night?1:0)-mix)*Math.Min(1,dt*5);
 if(changing||!paused||Math.Abs(level-old)>.0001||Math.Abs(mix-prevMix)>.0001)InvalidateVisual();last=now;
 if(test&&frames>3&&!checkedHit){
 checkedHit=true;
 var hit=WindowFromPoint(new System.Drawing.Point(a.x+a.r*9/10,a.y+a.b*4/5));
 int p1,p2;GetWindowThreadProcessId(hit,out p1);GetWindowThreadProcessId(target,out p2);
 log.WriteLine("hit underlying app="+(p1==p2)+" focus preserved="+(GetForegroundWindow()==target));}
 }
 bool renderChecked;bool tested;bool checkedHit;int frames;
 static Brush Ink(string c){var b=new SolidColorBrush((Color)ColorConverter.ConvertFromString(c));b.Freeze();return b;}
 static Brush gold=Ink("#BB812D"),cream=Ink("#FFE1A0"),purple=Ink("#8462BC"),lilac=Ink("#D8C2FF");
 static void Star(DrawingContext d,Brush b,double x,double y,double r){
 var g=new StreamGeometry();using(var z=g.Open()){z.BeginFigure(new P(x,y-r),true,true);for(int i=1;i<8;i++){double a=i*Math.PI/4,k=i%2==1?r*.25:r;z.LineTo(new P(x+.86*k*Math.Sin(a),y-k*Math.Cos(a)),true,false);}}g.Freeze();d.DrawGeometry(b,null,g);}
 static void Ring(DrawingContext d,Pen p,double x,double y,double r,int n,double angle){
 d.DrawEllipse(null,p,new P(x,y),r,r);d.DrawEllipse(null,p,new P(x,y),r*.958,r*.958);
 for(int i=0;i<n;i++){double a=i*2*Math.PI/n+angle,u=Math.Cos(a),v=Math.Sin(a),k=(i%6==0?1.16:1.046)*r;d.DrawLine(p,new P(x+r*u,y+r*v),new P(x+k*u,y+k*v));}}
  void FrameArt(DrawingContext d,double w,double h,Brush g,Brush l,double unit){
 d.PushOpacity(.55);
 var line=new Pen(g,.85);
 d.DrawRectangle(null,line,new Rect(9,9,w-18,h-18));
 d.DrawRectangle(null,new Pen(g,.48),new Rect(13,13,w-26,h-26));
 foreach(double x in new double[]{11,w-11})foreach(double y in new double[]{11,h-11})Star(d,g,x,y,8);
 d.Pop();
 d.PushOpacity(.068);var mesh=new Pen(l,.6);
 for(double j=-h;j<w+h;j+=Math.Max(108,unit*174)){
 d.DrawLine(mesh,new P(j,0),new P(j+h,h));d.DrawLine(mesh,new P(j,0),new P(j-h,h));}
 d.Pop();
 }
 void PhaseArc(DrawingContext d,Brush g,double cx,double cy,double r){
 for(int k=-3;k<=3;k++){
 double a=k*.24,z=r*.024;P p=new P(cx+r*.62*Math.Sin(a),cy+r*.62*Math.Cos(a));
 d.DrawEllipse(null,new Pen(g,.7),p,z,z);
 if(k!=0)d.DrawGeometry(g,null,new CombinedGeometry(GeometryCombineMode.Exclude,new EllipseGeometry(p,z,z),new EllipseGeometry(new P(p.X+k*z*.54,p.Y),z,z)));}
 }
 static readonly RadialGradientBrush starGlow=MakeGlow();
 static RadialGradientBrush MakeGlow(){
 var b=new RadialGradientBrush();
 b.GradientStops.Add(new GradientStop(Color.FromArgb(166,255,242,198),0));
 b.GradientStops.Add(new GradientStop(Color.FromArgb(74,255,215,146),.25));
 b.GradientStops.Add(new GradientStop(Color.FromArgb(20,255,203,138),.57));
 b.GradientStops.Add(new GradientStop(Color.FromArgb(0,255,202,140),1));
 b.Freeze();return b;
 }
 static void ConstellationPoint(DrawingContext d,P p,Brush g,int i,double t,double dark){
 bool major=i%3==0;
 double b=major?.6+.4*Math.Sin(t*(1+i*.03)+i):.9;
 if(dark>.001){
 double radius=major?13+7*b:8.5;
 d.PushOpacity(dark*(major?.25+.68*b:.36));
 d.DrawEllipse(starGlow,null,p,radius,radius);d.Pop();}
 d.PushOpacity(b);Star(d,g,p.X,p.Y,major?10:5);d.Pop();
 }
 double transitionStart=-1,transitionEnd=-1;
 double confirmedAt=-1; int destination;
 static double Ease(double v){v=Math.Max(0,Math.Min(1,v));return v*v*(3-2*v);}
 double Tone(double now,double confirmed,int direction){
 double origin=transitionDark?1:0;
 if(confirmed<0||direction==0)return origin;
 return origin+((direction>0?1:0)-origin)*Ease((now-confirmed)/.29);
 }
 void Veil(DrawingContext d,double w,double h){
 double now=clock.Elapsed.TotalSeconds,age=now-transitionStart;
 if(!changing||target==IntPtr.Zero)return;
 double enter=Math.Min(1,age/.20),exit=transitionEnd<0?0:Math.Min(1,(now-transitionEnd)/.32);
 
 double aIn=enter*enter*(3-2*enter),aOut=exit*exit*(3-2*exit);
   if(enter>=1&&exit<=0)covered=true;d.PushOpacity(aIn*(1-aOut));
   var bg1=Ink("#12132E");var bg2=Brushes.White;
 double m=Tone(now,confirmedAt,destination);
 var color=Blend(bg2,bg1,m);var accent=Blend(gold,cream,Math.Min(1,m*1.85));
 d.DrawRectangle(color,null,new Rect(-2,-2,w+4,h+4));
 double x=w*.5,y=h*.5,r=Math.Min(w,h)*.083;
 var pen=new Pen(accent,1.4);
 Ring(d,pen,x,y,r,48,age*1.42);
 Ring(d,pen,x,y,r*.79,12,-age*.78);
 Star(d,accent,x,y,r*(.32+.06*Math.Sin(age*7)));
 var random=new Random(709);
 for(int i=0;i<105;i++){
 double a=random.NextDouble()*Math.PI*2,rad=r*(1.28+random.NextDouble()*4.9)+age*22;
 Star(d,i%2==0?accent:lilac,x+rad*Math.Cos(a),y+rad*Math.Sin(a),1+random.NextDouble()*3);
 }
 d.Pop();
 }
 protected override void OnRender(DrawingContext d){
 base.OnRender(d);frames++; double w=ActualWidth,h=ActualHeight;if(w<400||h<300)return;
 if(!located||strength==0){if(changing)Veil(d,w,h);return;}
 if(changing&&transitionEnd<0&&clock.Elapsed.TotalSeconds-transitionStart>=.2){Veil(d,w,h);return;}
 DrawScene(d,w,h);if(changing)Veil(d,w,h);
 }
 DrawingGroup cache;double cacheW,cacheH;bool cacheNight;
 void DrawScene(DrawingContext d,double w,double h){double top=h*inset;h-=top;double offset=w*left;w*=right-left;if(w<350)return;d.PushTransform(new TranslateTransform(offset,top));Brush g=Blend(gold,cream,mix),l=Blend(purple,lilac,mix);var pen=new Pen(g,1.2);var fine=new Pen(l,1);double unit=Math.Min(w/1672,h/941);
 d.PushClip(new RectangleGeometry(new Rect(0,0,w,h)));
 double fade=1;
 d.PushOpacity(strength/100.0*fade);
 double shoulder=Math.Max(.045,Math.Min(.31,(w-785)/w*.5));
 double middle=1-level*.59;
 var mask=new LinearGradientBrush();mask.MappingMode=BrushMappingMode.Absolute;mask.StartPoint=new P(0,0);mask.EndPoint=new P(w,0);
 mask.GradientStops.Add(new GradientStop(Colors.White,0));mask.GradientStops.Add(new GradientStop(Colors.White,shoulder*.55));
 var dim=Color.FromArgb((byte)(255*middle),255,255,255);
 mask.GradientStops.Add(new GradientStop(dim,shoulder));mask.GradientStops.Add(new GradientStop(dim,1-shoulder));mask.GradientStops.Add(new GradientStop(Colors.White,1-shoulder*.55));mask.GradientStops.Add(new GradientStop(Colors.White,1));
 d.PushOpacityMask(mask);
 FrameArt(d,w,h,g,l,unit);
 if(full||stars){
 var rng=new Random(709);double cx=w*.47,cy=h*.44,r=Math.Min(h*.36,w*.315);
 d.PushOpacity(.78-.18*level);if(stars){
 if(cache==null||cacheW!=w||cacheH!=h||cacheNight!=night){
 cacheNight=night;cacheW=w;cacheH=h;cache=new DrawingGroup();
 using(var sky=cache.Open()){
 for(int i=0;i<2030;i++){double u=rng.NextDouble()*w,v=55+rng.NextDouble()*(h-85);if(i>=1050){v=h*(.09+.88*Math.Pow((u-cx)/w,2)+.085*(rng.NextDouble()+rng.NextDouble()+rng.NextDouble()-1.5));}if(Math.Abs(u-cx)<r*.8&&Math.Abs(v-cy)<r*.68)continue;
 if(i%31!=0)sky.DrawEllipse(i%2==0?(night?cream:gold):(night?lilac:purple),null,new P(u,v),.9,.9);}
 
 }cache.Freeze();}
 d.DrawDrawing(cache);
 for(int i=0;i<65;i++){double u=(i*413.71)%w,v=32+(i*217.953)%(h-64);if(Math.Abs(u-cx)>r*.8||Math.Abs(v-cy)>r*.68)Star(d,g,u,v,unit*(5+Math.Sin(t+i)));}
 }if(full){d.PushOpacity(1-.48*level);Ring(d,fine,cx,cy,r,120,t*.028);Ring(d,fine,cx,cy,r*.78,12,-t*.012);PhaseArc(d,g,cx,cy,r);
 var dotted=new Pen(l,1);dotted.DashStyle=DashStyles.Dash;
 for(int i=0;i<4;i++){
 double rx=r*(.8-i*.045),ry=r*(.3+i*.057),a=t*6.283/(new int[]{81,106,67,132})[i]+i*1.57;
 d.PushTransform(new RotateTransform(new double[]{23,-24,12,-8}[i],cx,cy));d.DrawEllipse(null,dotted,new P(cx,cy),rx,ry);
 double u=cx+rx*Math.Cos(a),v=cy+ry*Math.Sin(a);
 if(i==0)Star(d,g,u,v,12*unit);else if(i==1)Ring(d,pen,u,v,7*unit,12,0);else if(i==2)d.DrawGeometry(l,null,new CombinedGeometry(GeometryCombineMode.Exclude,new EllipseGeometry(new P(u,v),9*unit,9*unit),new EllipseGeometry(new P(u+4*unit,v-4*unit),8*unit,8*unit)));else{d.DrawEllipse(null,pen,new P(u,v),7*unit,7*unit);d.DrawEllipse(null,pen,new P(u,v),13*unit,3*unit);}d.Pop();}
 d.Pop();}d.Pop();}
 d.Pop();
 if(showGirl){double sw=Math.Min(unit*565*scale/100,w*.33),sh=sw*girl.PixelHeight/girl.PixelWidth,x=w-sw-19,y=h-sh+2+unit*2*(1+Math.Sin(t*1.08));
 Ring(d,pen,x+sw*.54,y+sh*.19,sw*.32,48,-t*.029);
 d.DrawImage(girl,new Rect(x,y,sw,sh));Star(d,g,x+.106*sw,y+.30*sh+unit*4*Math.Sin(t*1.23),sw*.055);
 }if(showPet){double bw=unit*278;d.DrawImage(baby,new Rect(14,h-bw*.667-14+unit*3*Math.Sin(.88*t),bw,bw*baby.PixelHeight/baby.PixelWidth));
 }if(showTop){d.PushTransform(new TranslateTransform(26,32));d.PushTransform(new ScaleTransform(unit,unit));
 var pts=new P[]{new P(16,92),new P(34,56),new P(62,47),new P(92,30),new P(86,67),new P(112,81),new P(139,57),new P(169,52),new P(201,64),new P(122,98),new P(100,128),new P(68,132),new P(44,161),new P(57,185),new P(86,183),new P(101,167),new P(62,103),new P(40,84)};
 d.DrawGeometry(null,pen,Geometry.Parse("M16 92L34 56 62 47 92 30 86 67 112 81 139 57 169 52 154 38 180 47 172 36 194 49 201 64 182 59 164 66 153 83 140 103 122 98 100 128 68 132 44 161 57 185 86 183 101 167 89 169 M16 92L40 84 62 103 86 67 40 84 34 56M62 47L100 128 M86 67L122 98 112 81"));
 for(int i=0;i<pts.Length;i++)ConstellationPoint(d,pts[i],g,i,t,mix);d.Pop();d.Pop();
 double px=w*.86,py=13;d.PushTransform(new RotateTransform(2*Math.Sin(t*.82),px,py));d.DrawLine(pen,new P(px,py),new P(px,py+unit*39));py+=unit*81;
 Ring(d,pen,px,py,42*unit,24,0);if(night)d.DrawGeometry(l,null,new CombinedGeometry(GeometryCombineMode.Exclude,new EllipseGeometry(new P(px,py),25*unit,25*unit),new EllipseGeometry(new P(px+10*unit,py-10*unit),22*unit,22*unit)));else{d.DrawEllipse(g,null,new P(px,py),15*unit,15*unit);Ring(d,pen,px,py,22*unit,16,t*.07);}
 d.DrawLine(pen,new P(px,py+42*unit),new P(px,py+77*unit));Star(d,l,px,py+78*unit,13*unit);d.Pop();}d.Pop();d.Pop();d.Pop();
 }
 [STAThread]static void Main(string[] args){
 quit=new System.Threading.EventWaitHandle(false,System.Threading.EventResetMode.AutoReset,"Local\\StarCourtV510Exit");if(args.Length>0&&args[0]=="--exit"){quit.Set();return;}if(args.Length>0&&args[0]=="--launch"){Process.Start("explorer.exe","shell:AppsFolder\\OpenAI.Codex_2p2nqsd0c76g0!App");}test=args.Length>0&&args[0]=="--verify";if(test)log=new StreamWriter(Path.Combine(Environment.CurrentDirectory,"work/v510/verify.txt")){AutoFlush=true};
 bool fresh;using(var m=new System.Threading.Mutex(true,"Local\\StarCourtV510"+(test?"Test":""),out fresh)){
 if(!fresh){if(!test&&args.Length==0)quit.Set();return;}SetProcessDpiAwarenessContext(new IntPtr(-4));var app=new Application();var win=new StarCourt();app.Run(win);if(test)log.Dispose();}
 }
}








