using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using System.Windows.Threading;
namespace X9;
public partial class MainWindow:Window{
 public St st=DB.LoadSt();public Core core=new();public List<N1> nodes=new();public N1 sel;
 string page="dash",cat="all",search="";int pg=1;bool expanded;string expCountry="";
 Grid content=new();TextBlock statusTx,pingTx,downTx,upTx,downB,upB,serverTx,durTx;
 Button connectBtn;Ellipse ring1,ring2;TextBlock connectTx,connectIcon;
 List<double> dHist=new(),uHist=new();DispatcherTimer t1,tAuto;bool busy;
 Dictionary<string,Button> navBtns=new();
 public MainWindow(){
  InitializeComponent();DB.Init();
  var bg=new Image{Source=new BitmapImage(new Uri("pack://application:,,,/Assets/bg.jpg")),Stretch=Stretch.UniformToFill};
  var root=new Grid();root.Children.Add(bg);
  root.Children.Add(new Border{Background=Ui.Br("#6605080D")});
  var main=new Grid();main.ColumnDefinitions.Add(new ColumnDefinition{Width=new GridLength(252)});
  main.ColumnDefinitions.Add(new ColumnDefinition());
  main.Children.Add(Sidebar());Grid.SetColumn(content,1);main.Children.Add(content);
  root.Children.Add(main);Root.Child=root;
  try{var cj=Application.GetResourceStream(new Uri("pack://application:,,,/Assets/countries.json"));
   using var rd=new StreamReader(cj.Stream);G1.Load(rd.ReadToEnd());}catch{}
  nodes=DB.LoadCache();foreach(var n in nodes){G1.Detect(n);if(st.fav.Contains(n.i))n.f=true;}
  sel=nodes.OrderBy(n=>n.g??9999).FirstOrDefault();
  Show("dash");
  t1=new DispatcherTimer{Interval=TimeSpan.FromSeconds(1)};t1.Tick+=async(o,e)=>await Tick();t1.Start();
  tAuto=new DispatcherTimer{Interval=TimeSpan.FromSeconds(10)};tAuto.Tick+=async(o,e)=>await AutoTick();tAuto.Start();
  Loaded+=async(o,e)=>await Boot();
  KeyDown+=(o,e)=>{if(e.Key==Key.Q&&(Keyboard.Modifiers&ModifierKeys.Control)!=0&&(Keyboard.Modifiers&ModifierKeys.Alt)!=0)AdminPanel();};
  Closing+=(o,e)=>{core.StopAll();DB.SaveSt(st);};
  if(st.autostart)SetAutostart(true);
 }
 void SetAutostart(bool on){try{using var k=Microsoft.Win32.Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Run",true);
  if(on)k.SetValue("SH VPN","\""+Environment.ProcessPath+"\"");else k.DeleteValue("SH VPN",false);}catch{}}
 Border Sidebar(){
  var g=new Grid();g.RowDefinitions.Add(new RowDefinition{Height=GridLength.Auto});
  g.RowDefinitions.Add(new RowDefinition());g.RowDefinitions.Add(new RowDefinition{Height=GridLength.Auto});
  var head=new StackPanel{Orientation=Orientation.Horizontal,Margin=new Thickness(20,18,10,8)};
  head.Children.Add(Ui.Shield(38));
  head.Children.Add(new TextBlock{Text="SH VPN",FontSize=21,FontWeight=FontWeights.Bold,Foreground=Ui.W,Margin=new Thickness(12,4,0,0),FontFamily=new FontFamily("Segoe UI")});
  g.Children.Add(head);
  var nav=new StackPanel{Margin=new Thickness(14,14,14,0)};Grid.SetRow(nav,1);
  (string,string,string)[] items={("dash","داشبورد",""),("servers","سرورها",""),("speed","تست سرعت",""),("stats","آمار و مصرف",""),("settings","تنظیمات",""),("support","پشتیبانی",""),("about","درباره برنامه","")};
  foreach(var (id,fa,ic) in items){
   var sp=new StackPanel{Orientation=Orientation.Horizontal,FlowDirection=FlowDirection.RightToLeft};
   sp.Children.Add(new TextBlock{Text=ic,FontFamily=new FontFamily("Segoe MDL2 Assets"),FontSize=19,Foreground=Ui.W,Margin=new Thickness(10,0,0,0),VerticalAlignment=VerticalAlignment.Center});
   sp.Children.Add(Ui.T(fa,15));
   var b=new Button{Content=sp,Height=52,Margin=new Thickness(0,3,0,3),Background=Brushes.Transparent,BorderThickness=new Thickness(0),
    Foreground=Ui.W,Cursor=Cursors.Hand,HorizontalContentAlignment=HorizontalAlignment.Stretch,Padding=new Thickness(16,0,16,0)};
   var idc=id;b.Click+=(o,e)=>Show(idc);navBtns[id]=b;nav.Children.Add(b);
  }
  g.Children.Add(nav);
  var foot=new StackPanel{HorizontalAlignment=HorizontalAlignment.Center,Margin=new Thickness(0,0,0,22)};Grid.SetRow(foot,2);
  foot.Children.Add(Ui.Shield(64));
  foot.Children.Add(new TextBlock{Text="SH VPN",FontSize=15,FontWeight=FontWeights.Bold,Foreground=Ui.W,HorizontalAlignment=HorizontalAlignment.Center,Margin=new Thickness(0,8,0,0)});
  g.Children.Add(foot);
  return new Border{Child=g,Background=Ui.Br("#B30A0D13"),BorderBrush=Ui.BD,BorderThickness=new Thickness(0,0,1,0)};
 }
 public void Show(string p){
  page=p;content.Children.Clear();content.RowDefinitions.Clear();
  foreach(var kv in navBtns)kv.Value.Background=kv.Key==p?Ui.Br("#4DFFFFFF"):Brushes.Transparent;
  var g=new Grid();g.RowDefinitions.Add(new RowDefinition{Height=new GridLength(58)});
  g.RowDefinitions.Add(new RowDefinition());
  g.Children.Add(Header());
  UIElement body=p switch{"dash"=>Dash(),"servers"=>Servers(),"speed"=>Pages.Speed(this),"stats"=>Pages.Stats(this),
   "settings"=>Pages.Settings(this),"support"=>Pages.Support(this),_=>Pages.About(this)};
  Grid.SetRow(body,1);g.Children.Add(body);content.Children.Add(g);
  body.Opacity=0;body.RenderTransform=new TranslateTransform(0,14);
  body.BeginAnimation(OpacityProperty,new DoubleAnimation(0,1,TimeSpan.FromMilliseconds(320)));
  ((TranslateTransform)body.RenderTransform).BeginAnimation(TranslateTransform.YProperty,new DoubleAnimation(14,0,TimeSpan.FromMilliseconds(320)){EasingFunction=new CubicEase{EasingMode=EasingMode.EaseOut}});
 }
 Grid Header(){
  var g=new Grid{Background=Ui.Br("#400A0D13")};
  g.MouseLeftButtonDown+=(o,e)=>{if(e.ClickCount==2)WindowState=WindowState==WindowState.Maximized?WindowState.Normal:WindowState.Maximized;else DragMove();};
  var c=new StackPanel{Orientation=Orientation.Horizontal,HorizontalAlignment=HorizontalAlignment.Center,VerticalAlignment=VerticalAlignment.Center};
  c.Children.Add(new Ellipse{Width=11,Height=11,Fill=core.on?Ui.GR:Ui.W,VerticalAlignment=VerticalAlignment.Center});
  statusTx=Ui.T(core.on?"متصل":"آماده اتصال",15,false,Ui.W,TextAlignment.Center);
  statusTx.Margin=new Thickness(10,0,0,0);c.Children.Add(statusTx);g.Children.Add(c);
  var btns=new StackPanel{Orientation=Orientation.Horizontal,HorizontalAlignment=HorizontalAlignment.Right,VerticalAlignment=VerticalAlignment.Center,Margin=new Thickness(0,0,14,0)};
  foreach(var (s,act) in new[]{("—",(Action)(()=>WindowState=WindowState.Minimized)),("☐",(Action)(()=>WindowState=WindowState==WindowState.Maximized?WindowState.Normal:WindowState.Maximized)),("✕",(Action)Close)}){
   var b=new Button{Content=s,Width=42,Height=34,Background=Brushes.Transparent,BorderThickness=new Thickness(0),Foreground=Ui.W,FontSize=15,Cursor=Cursors.Hand};
   b.Click+=(o,e)=>act();btns.Children.Add(b);}
  g.Children.Add(btns);return g;
 }
 Grid Dash(){
  var g=new Grid{Margin=new Thickness(26,8,26,22)};
  g.ColumnDefinitions.Add(new ColumnDefinition{Width=new GridLength(1.25,GridUnitType.Star)});
  g.ColumnDefinitions.Add(new ColumnDefinition{Width=new GridLength(330)});
  g.RowDefinitions.Add(new RowDefinition());g.RowDefinitions.Add(new RowDefinition{Height=GridLength.Auto});
  g.RowDefinitions.Add(new RowDefinition{Height=GridLength.Auto});
  var center=new Grid{HorizontalAlignment=HorizontalAlignment.Center,VerticalAlignment=VerticalAlignment.Center,Width=360,Height=360};
  ring1=new Ellipse{Width=340,Height=340,Stroke=Ui.Br("#66FFFFFF"),StrokeThickness=2};
  ring2=new Ellipse{Width=300,Height=300,Stroke=Ui.Br("#3388CCFF"),StrokeThickness=14};
  center.Children.Add(ring1);center.Children.Add(ring2);
  var inner=new StackPanel{HorizontalAlignment=HorizontalAlignment.Center,VerticalAlignment=VerticalAlignment.Center};
  connectIcon=new TextBlock{Text="",FontFamily=new FontFamily("Segoe MDL2 Assets"),FontSize=86,Foreground=Ui.W,HorizontalAlignment=HorizontalAlignment.Center};
  connectTx=new TextBlock{Text=core.on?"DISCONNECT":"CONNECT",FontSize=21,Foreground=Ui.M,HorizontalAlignment=HorizontalAlignment.Center,Margin=new Thickness(0,10,0,0),FontFamily=new FontFamily("Segoe UI")};
  inner.Children.Add(connectIcon);inner.Children.Add(connectTx);
  connectBtn=new Button{Width=286,Height=286,Background=Ui.Br("#D90B0E14"),BorderBrush=Ui.Br("#88FFFFFF"),BorderThickness=new Thickness(2),
   Cursor=Cursors.Hand,Content=inner,Template=RoundTpl()};
  connectBtn.Click+=async(o,e)=>await ToggleConnect();
  center.Children.Add(connectBtn);g.Children.Add(center);
  Pulse(ring1,1,1.05,1800);Pulse(ring2,.97,1.02,2400);
  var side=new StackPanel{Margin=new Thickness(22,26,0,0)};Grid.SetColumn(side,1);
  side.Children.Add(SpeedCard("Download","",out downTx,out downB));
  var sp2=SpeedCard("Upload","",out upTx,out upB);sp2.Margin=new Thickness(0,18,0,0);side.Children.Add(sp2);
  g.Children.Add(side);
  var bottom=new Grid{Margin=new Thickness(6,10,0,0)};Grid.SetRow(bottom,1);Grid.SetColumnSpan(bottom,2);
  bottom.ColumnDefinitions.Add(new ColumnDefinition());bottom.ColumnDefinitions.Add(new ColumnDefinition());
  serverTx=Ui.T(sel==null?"Automatic":G1.Fa(sel.c)+(sel.t!=""?" • "+sel.t:""),14,false,Ui.M,TextAlignment.Left);
  var sc=InfoCard("","Server",serverTx,()=>Show("servers"));bottom.Children.Add(sc);
  pingTx=Ui.T(sel?.g!=null?sel.g+" ms":"— ms",14,false,Ui.M,TextAlignment.Left);
  var pc=InfoCard("","Ping",pingTx,()=>Show("servers"));pc.Margin=new Thickness(18,0,0,0);
  Grid.SetColumn(pc,1);bottom.Children.Add(pc);g.Children.Add(bottom);
  var bar=Ui.Card(new Grid{Children={
   new TextBlock{Text="",FontFamily=new FontFamily("Segoe MDL2 Assets"),FontSize=24,Foreground=Ui.W,HorizontalAlignment=HorizontalAlignment.Center},
   new TextBlock{Text="",FontFamily=new FontFamily("Segoe MDL2 Assets"),FontSize=24,Foreground=Ui.W,HorizontalAlignment=HorizontalAlignment.Right,Cursor=Cursors.Hand}
  }},26,new Thickness(70,14,70,14));
  Grid.SetRow(bar,2);Grid.SetColumnSpan(bar,2);bar.Margin=new Thickness(0,16,0,0);g.Children.Add(bar);
  return g;
 }
 ControlTemplate RoundTpl(){
  var t=new ControlTemplate(typeof(Button));
  var bd=new FrameworkElementFactory(typeof(Border));
  bd.SetValue(Border.CornerRadiusProperty,new CornerRadius(999));
  bd.SetBinding(Border.BackgroundProperty,new System.Windows.Data.Binding("Background"){RelativeSource=new System.Windows.Data.RelativeSource(System.Windows.Data.RelativeSourceMode.TemplatedParent)});
  bd.SetBinding(Border.BorderBrushProperty,new System.Windows.Data.Binding("BorderBrush"){RelativeSource=new System.Windows.Data.RelativeSource(System.Windows.Data.RelativeSourceMode.TemplatedParent)});
  bd.SetValue(Border.BorderThicknessProperty,new Thickness(2));
  var cp=new FrameworkElementFactory(typeof(ContentPresenter));
  cp.SetValue(ContentPresenter.HorizontalAlignmentProperty,HorizontalAlignment.Center);
  cp.SetValue(ContentPresenter.VerticalAlignmentProperty,VerticalAlignment.Center);
  cp.SetBinding(ContentPresenter.ContentProperty,new System.Windows.Data.Binding("Content"){RelativeSource=new System.Windows.Data.RelativeSource(System.Windows.Data.RelativeSourceMode.TemplatedParent)});
  bd.AppendChild(cp);t.VisualTree=bd;return t;}
 void Pulse(UIElement el,double a,double b,int ms){
  el.RenderTransformOrigin=new Point(.5,.5);el.RenderTransform=new ScaleTransform(a,a);
  var an=new DoubleAnimation(a,b,TimeSpan.FromMilliseconds(ms)){AutoReverse=true,RepeatBehavior=RepeatBehavior.Forever,EasingFunction=new SineEase{EasingMode=EasingMode.EaseInOut}};
  ((ScaleTransform)el.RenderTransform).BeginAnimation(ScaleTransform.ScaleXProperty,an);
  ((ScaleTransform)el.RenderTransform).BeginAnimation(ScaleTransform.ScaleYProperty,an.Clone());}
 Border SpeedCard(string title,string icon,out TextBlock val,out TextBlock bytes){
  var g=new Grid();g.RowDefinitions.Add(new RowDefinition{Height=GridLength.Auto});g.RowDefinitions.Add(new RowDefinition{Height=new GridLength(44)});
  var top=new StackPanel{Orientation=Orientation.Horizontal};
  top.Children.Add(new Border{Width=46,Height=46,CornerRadius=new CornerRadius(23),BorderBrush=Ui.BD,BorderThickness=new Thickness(1),
   Child=new TextBlock{Text=icon,FontFamily=new FontFamily("Segoe MDL2 Assets"),FontSize=21,Foreground=Ui.W,HorizontalAlignment=HorizontalAlignment.Center,VerticalAlignment=VerticalAlignment.Center}});
  var tx=new StackPanel{Margin=new Thickness(14,0,0,0)};
  tx.Children.Add(Ui.T(title,14,false,Ui.M,TextAlignment.Left));
  val=Ui.T("0.00 Mbps",23,true,Ui.W,TextAlignment.Left);tx.Children.Add(val);
  bytes=Ui.T("0 B",14,false,Ui.M,TextAlignment.Left);tx.Children.Add(bytes);
  top.Children.Add(tx);g.Children.Add(top);
  var ch=Ui.Chart(title=="Download"?dHist:uHist,280,40,Ui.Br("#99FFFFFF"),false);Grid.SetRow(ch,1);g.Children.Add(ch);
  return Ui.Card(g,22,new Thickness(18));
 }
 Border InfoCard(string icon,string title,TextBlock val,Action act){
  var g=new Grid{Cursor=Cursors.Hand};g.ColumnDefinitions.Add(new ColumnDefinition{Width=GridLength.Auto});
  g.ColumnDefinitions.Add(new ColumnDefinition());g.ColumnDefinitions.Add(new ColumnDefinition{Width=GridLength.Auto});
  g.Children.Add(new Border{Width=52,Height=52,CornerRadius=new CornerRadius(26),Background=Ui.GL2,BorderBrush=Ui.BD,BorderThickness=new Thickness(1),
   Child=new TextBlock{Text=icon,FontFamily=new FontFamily("Segoe MDL2 Assets"),FontSize=23,Foreground=Ui.W,HorizontalAlignment=HorizontalAlignment.Center,VerticalAlignment=VerticalAlignment.Center}});
  var tx=new StackPanel{Margin=new Thickness(14,4,0,0)};Grid.SetColumn(tx,1);
  tx.Children.Add(Ui.T(title,15,true,Ui.W,TextAlignment.Left));tx.Children.Add(val);g.Children.Add(tx);
  var ar=Ui.T("›",26,false,Ui.M,TextAlignment.Center);Grid.SetColumn(ar,2);g.Children.Add(ar);
  g.MouseLeftButtonUp+=(o,e)=>act();
  return Ui.Card(g,22,new Thickness(16));
 }
 async Task Boot(){
  try{
   core.Extract();
   var fresh=await F1.All(Subs.Get().Concat(DB.LoadCustomSubs()),null,CancellationToken.None);
   if(fresh.Count==0)fresh=P1.Many(Subs.Seed());
   if(fresh.Count>0){
    foreach(var n in fresh){G1.Detect(n);if(st.fav.Contains(n.i))n.f=true;}
    nodes=fresh;DB.SaveCache(nodes);
   }
   GeoFill();
   sel=nodes.OrderBy(n=>n.g??9999).FirstOrDefault();
   if(page=="servers")Show("servers");else if(page=="dash")Show("dash");
   await core.StartMihomo(nodes,st);
   await core.PingAll(nodes,(d,t)=>Dispatcher.Invoke(()=>{if(statusTx!=null)statusTx.Text=$"تست پینگ {d}/{t}";}),CancellationToken.None);
   nodes=nodes.OrderBy(n=>n.g??99999).ToList();DB.SaveCache(nodes);
   sel=nodes.FirstOrDefault(n=>n.g!=null)??sel;
   await core.StartSing(nodes,st);
   if(st.autoupdate)_=core.UpdateCores();
   if(page=="servers")Show("servers");else if(page=="dash")Show("dash");
   if(statusTx!=null)statusTx.Text=core.on?"متصل":"آماده اتصال";
   if(st.autoconnect&&sel!=null&&!core.on)await ConnectSel(sel);
  }catch(Exception ex){if(statusTx!=null)statusTx.Text="خطا در به‌روزرسانی";Log(ex);}
 }
 void GeoFill(){
  try{
   var asm=System.Reflection.Assembly.GetExecutingAssembly();
   var name=asm.GetManifestResourceNames().First(x=>x.EndsWith("geo.mmdb.gz"));
   using var st2=asm.GetManifestResourceStream(name);
   using var gz=new System.IO.Compression.GZipStream(st2,System.IO.Compression.CompressionMode.Decompress);
   using var ms=new MemoryStream();gz.CopyTo(ms);
   ms.Position=0;using var reader=new MaxMind.Db.Reader(ms);
   foreach(var n in nodes.Where(x=>x.c.Length!=2&&System.Net.IPAddress.TryParse(x.h,out _))){
    try{var r=reader.Find<Dictionary<string,object>>(System.Net.IPAddress.Parse(n.h));
     if(r!=null&&r.TryGetValue("country",out var co)&&co is Dictionary<string,object> cd&&cd.TryGetValue("iso_code",out var iso))n.c=iso.ToString();
    }catch{}
   }
  }catch{}
 }
 void AdminPanel(){
  var w=new Window{Title="SH VPN",Width=640,Height=520,WindowStartupLocation=WindowStartupLocation.CenterOwner,Owner=this,Background=Ui.Br("#0D1017")};
  var sp=new StackPanel{Margin=new Thickness(20),FlowDirection=FlowDirection.RightToLeft};
  sp.Children.Add(Ui.T("لیست کانفیگ و ساب‌ها",20,true));
  sp.Children.Add(Ui.T($"کانفیگ‌های ثبت‌شده: {nodes.Count}  •  فعال: {nodes.Count(n=>n.g!=null)}",14,false,Ui.M));
  var list=new ListBox{Height=220,Background=Ui.GL2,Foreground=Ui.W,FontFamily=Ui.Font,Margin=new Thickness(0,12,0,12)};
  foreach(var u in DB.LoadCustomSubs())list.Items.Add(u);
  if(list.Items.Count==0)list.Items.Add("ساب اضافه‌ای ثبت نشده؛ ساب‌های داخلی فعال‌اند");
  sp.Children.Add(list);
  var tb=new TextBox{FontFamily=Ui.Font,FontSize=14,Padding=new Thickness(10),Background=Ui.GL2,Foreground=Ui.W,ToolTip="لینک ساب جدید"};
  sp.Children.Add(tb);
  var row=new StackPanel{Orientation=Orientation.Horizontal,Margin=new Thickness(0,12,0,0)};
  row.Children.Add(Ui.Btn("افزودن ساب و بروزرسانی",async()=>{
   var u=tb.Text.Trim();if(u.Length<8)return;
   var l=DB.LoadCustomSubs();if(!l.Contains(u))l.Add(u);DB.SaveCustomSubs(l);w.Close();await Boot();
  },15,Ui.BL));
  row.Children.Add(Ui.Btn("حذف انتخاب‌شده",()=>{
   if(list.SelectedItem is string u){var l=DB.LoadCustomSubs();l.Remove(u);DB.SaveCustomSubs(l);list.Items.Remove(u);}
  },15,Ui.GL2));
  sp.Children.Add(row);w.Content=sp;w.ShowDialog();
 }
 void Log(Exception ex){if(st.logs)try{File.AppendAllText(System.IO.Path.Combine(DB.Dir,"log.txt"),DateTime.Now+" "+ex.GetType().Name+"\n");}catch{}}
 public async Task ToggleConnect(){
  if(busy)return;busy=true;
  try{
   if(core.on){core.Disconnect();if(connectTx!=null)connectTx.Text="CONNECT";}
   else{
    if(connectTx!=null)connectTx.Text="CONNECTING";
    var target=st.auto?nodes.Where(n=>n.g!=null).OrderBy(n=>n.g).FirstOrDefault()??sel:sel;
    if(target==null){MessageBox.Show("سروری پیدا نشد؛ اینترنت را بررسی کنید.","SH VPN");return;}
    if(!await ConnectSel(target))MessageBox.Show("اتصال برقرار نشد؛ سرور دیگری را امتحان کنید.","SH VPN");
   }
  }finally{busy=false;if(page=="dash")Show("dash");}
 }
 public async Task<bool> ConnectSel(N1 n){
  sel=n;st.last=n.i;DB.SaveSt(st);
  var ok=await core.Connect(n,st,nodes);
  if(connectTx!=null)connectTx.Text=ok?"DISCONNECT":"CONNECT";
  if(statusTx!=null)statusTx.Text=ok?"متصل":"آماده اتصال";
  return ok;
 }
 async Task Tick(){
  if(page!="dash"||downTx==null)return;
  var (up,down,upT,downT)=await core.Traffic();
  dHist.Add(down*8.0/1e6);uHist.Add(up*8.0/1e6);
  if(dHist.Count>40){dHist.RemoveAt(0);uHist.RemoveAt(0);}
  downTx.Text=(down*8.0/1e6).ToString("0.00")+" Mbps";upTx.Text=(up*8.0/1e6).ToString("0.00")+" Mbps";
  downB.Text=Ui.Fmt(downT);upB.Text=Ui.Fmt(upT);
  if(core.on&&pingTx!=null)pingTx.Text=(core.cur?.g?.ToString()??"—")+" ms";
 }
 async Task AutoTick(){
  if(!st.auto||!core.on||busy)return;
  try{
   await core.PingTop(nodes.Where(n=>n.g!=null).OrderBy(n=>n.g).ToList());
   var best=nodes.Where(n=>n.g!=null).OrderBy(n=>n.g).FirstOrDefault();
   if(best!=null&&best!=core.cur&&(core.cur?.g==null||best.g<core.cur.g-15))await ConnectSel(best);
  }catch{}
 }
 // ---------- Servers ----------
 List<N1> Filtered(){
  var alive=nodes.Where(n=>n.g!=null);
  var r=cat switch{
   "wg"=>alive.Where(n=>n.p=="wireguard"),
   "eu"=>alive.Where(n=>G1.Cont(n.c)=="europe"),
   "am"=>alive.Where(n=>G1.Cont(n.c)=="america"),
   "as"=>alive.Where(n=>G1.Cont(n.c)=="asia"),
   "other"=>alive.Where(n=>G1.Cont(n.c)=="other"),
   _=>alive};
  if(search.Length>0)r=r.Where(n=>G1.Fa(n.c).Contains(search)||n.c.Contains(search,StringComparison.OrdinalIgnoreCase));
  return r.OrderBy(n=>n.g).ToList();
 }
 Grid Servers(){
  var g=new Grid{Margin=new Thickness(26,4,26,20)};
  g.RowDefinitions.Add(new RowDefinition{Height=GridLength.Auto});
  g.RowDefinitions.Add(new RowDefinition{Height=GridLength.Auto});
  g.RowDefinitions.Add(new RowDefinition());
  var head=new Grid();
  var globe=Ui.Img("Assets/globe.png",300,150);globe.HorizontalAlignment=HorizontalAlignment.Left;head.Children.Add(globe);
  var title=new StackPanel{HorizontalAlignment=HorizontalAlignment.Center,FlowDirection=FlowDirection.RightToLeft};
  title.Children.Add(Ui.T("سرورها",38,true,Ui.W,TextAlignment.Center));
  title.Children.Add(Ui.T("انتخاب سرور مناسب برای اتصال پایدار و پرسرعت",15,false,Ui.M,TextAlignment.Center));
  head.Children.Add(title);
  var total=Ui.Card(new StackPanel{FlowDirection=FlowDirection.RightToLeft,Children={
   Ui.T("کل سرورها",14,false,Ui.M),Ui.T(nodes.Count(n=>n.g!=null)+"+",26,true)}},18,new Thickness(18,10,18,10));
  total.HorizontalAlignment=HorizontalAlignment.Right;total.VerticalAlignment=VerticalAlignment.Center;head.Children.Add(total);
  g.Children.Add(head);
  var bar=new Grid{Margin=new Thickness(0,8,0,12)};Grid.SetRow(bar,1);
  bar.ColumnDefinitions.Add(new ColumnDefinition());bar.ColumnDefinitions.Add(new ColumnDefinition{Width=new GridLength(280)});
  var tabs=new StackPanel{Orientation=Orientation.Horizontal,FlowDirection=FlowDirection.RightToLeft};
  (string,string)[] cats={("wg","وایرگارد"),("eu","اروپا"),("am","آمریکا"),("as","آسیا"),("other","سایر"),("all","همه سرورها")};
  foreach(var (id,fa) in cats){
   var alive=nodes.Where(n=>n.g!=null);
   bool any=id switch{"wg"=>alive.Any(n=>n.p=="wireguard"),"eu"=>alive.Any(n=>G1.Cont(n.c)=="europe"),
    "am"=>alive.Any(n=>G1.Cont(n.c)=="america"),"as"=>alive.Any(n=>G1.Cont(n.c)=="asia"),
    "other"=>alive.Any(n=>G1.Cont(n.c)=="other"),_=>alive.Any()};
   var b=Ui.Btn((id=="wg"?"⚡ ":"")+fa,()=>{cat=id;pg=1;expanded=false;Show("servers");},14,
    cat==id?Ui.BL:Ui.GL2,any?Ui.W:Ui.Br("#66707C"));
   b.IsEnabled=any;b.Margin=new Thickness(4,0,4,0);b.Padding=new Thickness(18,10,18,10);tabs.Children.Add(b);
  }
  var autoT=new CheckBox{Content="خودکار",IsChecked=st.auto,Foreground=Ui.W,FontFamily=Ui.Font,FontSize=14,
   VerticalAlignment=VerticalAlignment.Center,Margin=new Thickness(12,0,4,0),FlowDirection=FlowDirection.RightToLeft};
  autoT.Checked+=(o,e)=>{st.auto=true;DB.SaveSt(st);};
  autoT.Unchecked+=(o,e)=>{st.auto=false;DB.SaveSt(st);};
  tabs.Children.Add(autoT);bar.Children.Add(tabs);
  var sb=new TextBox{Text=search,FontFamily=Ui.Font,FontSize=14,Foreground=Ui.W,Background=Ui.GL2,BorderBrush=Ui.BD,
   Padding=new Thickness(14,10,14,10),FlowDirection=FlowDirection.RightToLeft,ToolTip="جستجو در سرورها..."};
  sb.TextChanged+=(o,e)=>{search=sb.Text;pg=1;};
  sb.LostFocus+=(o,e)=>Show("servers");
  Grid.SetColumn(sb,1);bar.Children.Add(sb);g.Children.Add(bar);
  var body=new Grid();Grid.SetRow(body,2);
  body.ColumnDefinitions.Add(new ColumnDefinition{Width=new GridLength(1.35,GridUnitType.Star)});
  body.ColumnDefinitions.Add(new ColumnDefinition{Width=new GridLength(380)});
  body.Children.Add(ServerList());
  var detail=ServerDetail();detail.Margin=new Thickness(18,0,0,0);Grid.SetColumn(detail,1);body.Children.Add(detail);
  g.Children.Add(body);return g;
 }
 Border ServerList(){
  var list=Filtered();
  var groups=list.GroupBy(n=>n.c.Length==2?n.c:"??").Select(gr=>gr.OrderBy(n=>n.g).ToList())
   .OrderBy(gr=>gr[0].g).ToList();
  var rows=new List<(N1,bool,int)>();
  foreach(var gr in groups){
   rows.Add((gr[0],gr.Count>1,gr.Count));
   if(expanded&&expCountry==gr[0].c)foreach(var n in gr.Skip(1))rows.Add((n,false,0));
  }
  int per=7,pages=Math.Max(1,(rows.Count+per-1)/per);if(pg>pages)pg=pages;
  var sp=new StackPanel{FlowDirection=FlowDirection.RightToLeft};
  if(cat=="wg")sp.Children.Add(Ui.T("سرورهای گیمینگ وایرگارد • کمترین پینگ",14,true,Ui.Br("#5EEAD4")));
  foreach(var (n,hasMore,count) in rows.Skip((pg-1)*per).Take(per)){
   var row=new Grid{Cursor=Cursors.Hand};
   row.ColumnDefinitions.Add(new ColumnDefinition{Width=GridLength.Auto});
   row.ColumnDefinitions.Add(new ColumnDefinition());
   row.ColumnDefinitions.Add(new ColumnDefinition{Width=GridLength.Auto});
   row.ColumnDefinitions.Add(new ColumnDefinition{Width=GridLength.Auto});
   row.ColumnDefinitions.Add(new ColumnDefinition{Width=GridLength.Auto});
   row.Children.Add(Ui.Flag(n.c,38));
   var nm=new StackPanel{Margin=new Thickness(12,2,0,0)};Grid.SetColumn(nm,1);
   nm.Children.Add(Ui.T(G1.Fa(n.c)+(n.t!=""?" • "+n.t:""),16,true));
   nm.Children.Add(Ui.T(n.p.ToUpperInvariant(),11,false,Ui.M));row.Children.Add(nm);
   var on=new StackPanel{Orientation=Orientation.Horizontal,VerticalAlignment=VerticalAlignment.Center};Grid.SetColumn(on,2);
   on.Children.Add(new Ellipse{Width=9,Height=9,Fill=Ui.GR,VerticalAlignment=VerticalAlignment.Center});
   on.Children.Add(Ui.T(" آنلاین",13,false,Ui.GR));row.Children.Add(on);
   var pgTx=Ui.T("  "+n.g+" ms  ",14,false,Ui.W);pgTx.VerticalAlignment=VerticalAlignment.Center;
   Grid.SetColumn(pgTx,3);row.Children.Add(pgTx);
   var acts=new StackPanel{Orientation=Orientation.Horizontal};Grid.SetColumn(acts,4);
   if(hasMore){var ex=Ui.Btn(expanded&&expCountry==n.c?"›":"‹",()=>{expanded=!(expanded&&expCountry==n.c);expCountry=n.c;Show("servers");},18,Brushes.Transparent);
    ex.ToolTip=count+" سرور";acts.Children.Add(ex);}
   var star=Ui.Btn(n.f?"★":"☆",()=>{n.f=!n.f;if(n.f)st.fav.Add(n.i);else st.fav.Remove(n.i);DB.SaveSt(st);Show("servers");},18,Brushes.Transparent,n.f?Ui.Br("#FFD60A"):Ui.M);
   acts.Children.Add(star);row.Children.Add(acts);
   var card=Ui.Card(row,16,new Thickness(14,9,14,9),sel==n?Ui.Br("#402A6CB8"):Ui.GL);
   card.Margin=new Thickness(0,4,0,4);
   var nc=n;row.MouseLeftButtonUp+=(o,e)=>{sel=nc;Show("servers");};
   sp.Children.Add(card);
  }
  if(rows.Count==0)sp.Children.Add(Ui.T("سرور فعالی در این دسته نیست",15,false,Ui.M,TextAlignment.Center));
  var pager=new StackPanel{Orientation=Orientation.Horizontal,HorizontalAlignment=HorizontalAlignment.Center,Margin=new Thickness(0,10,0,0)};
  pager.Children.Add(Ui.Btn("‹",()=>{if(pg>1){pg--;Show("servers");}},15,Brushes.Transparent));
  for(int i=1;i<=Math.Min(pages,5);i++){var ii=i;pager.Children.Add(Ui.Btn(i.ToString(),()=>{pg=ii;Show("servers");},14,i==pg?Ui.BL:Brushes.Transparent));}
  if(pages>5)pager.Children.Add(Ui.T("...",14,false,Ui.M));
  pager.Children.Add(Ui.Btn("›",()=>{if(pg<pages){pg++;Show("servers");}},15,Brushes.Transparent));
  sp.Children.Add(pager);
  return Ui.Card(new ScrollViewer{Content=sp,VerticalScrollBarVisibility=ScrollBarVisibility.Auto},22,new Thickness(14));
 }
 Border ServerDetail(){
  var n=sel??Filtered().FirstOrDefault();
  var sp=new StackPanel{FlowDirection=FlowDirection.RightToLeft};
  if(n==null){sp.Children.Add(Ui.T("سروری انتخاب نشده",16,true));return Ui.Card(sp,22);}
  var head=new StackPanel{Orientation=Orientation.Horizontal};
  head.Children.Add(Ui.Flag(n.c,92));
  var tx=new StackPanel{Margin=new Thickness(16,10,0,0)};
  tx.Children.Add(Ui.T(G1.Fa(n.c),28,true));
  tx.Children.Add(Ui.T("● آنلاین",15,false,Ui.GR));head.Children.Add(tx);sp.Children.Add(head);
  var stats=new Grid{Margin=new Thickness(0,18,0,0)};
  stats.ColumnDefinitions.Add(new ColumnDefinition());stats.ColumnDefinitions.Add(new ColumnDefinition());stats.ColumnDefinitions.Add(new ColumnDefinition());
  (string,string)[] ss={("⚡ "+(n.g?.ToString()??"—")+" ms","پینگ"),("👥 —","بار سرور"),("🛡 "+(n.g==null?0:Math.Max(70,100-(n.g.Value/8)))+"%","پایداری")};
  for(int i=0;i<3;i++){var c=Ui.Card(new StackPanel{Children={Ui.T(ss[i].Item1,16,true,Ui.W,TextAlignment.Center),Ui.T(ss[i].Item2,12,false,Ui.M,TextAlignment.Center)}},16,new Thickness(8));
   c.Margin=new Thickness(4);Grid.SetColumn(c,i);stats.Children.Add(c);}
  sp.Children.Add(stats);
  var cb=Ui.Btn("⚡ اتصال به سرور",async()=>{await ConnectSel(n);Show("dash");},17,Ui.BL);
  cb.Height=56;cb.Margin=new Thickness(0,18,0,0);sp.Children.Add(cb);
  var row=new Grid{Margin=new Thickness(0,14,0,0)};
  row.ColumnDefinitions.Add(new ColumnDefinition());row.ColumnDefinitions.Add(new ColumnDefinition());
  row.Children.Add(Ui.Btn("☆ افزودن به علاقه‌مندی‌ها",()=>{n.f=true;if(!st.fav.Contains(n.i))st.fav.Add(n.i);DB.SaveSt(st);Show("servers");},13,Brushes.Transparent));
  var rf=Ui.Btn("↻ بروزرسانی لیست",async()=>await Boot(),13,Brushes.Transparent);Grid.SetColumn(rf,1);row.Children.Add(rf);
  sp.Children.Add(row);
  return Ui.Card(sp,22,new Thickness(20));
 }
}
