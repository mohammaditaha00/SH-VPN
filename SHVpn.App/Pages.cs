using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
namespace X9;
public static class Pages{
 static StackPanel Head(string icon,string title,string sub){
  var sp=new StackPanel{FlowDirection=FlowDirection.RightToLeft,Margin=new Thickness(4,6,4,16)};
  var r=new StackPanel{Orientation=Orientation.Horizontal};
  r.Children.Add(new TextBlock{Text=icon,FontFamily=new FontFamily("Segoe MDL2 Assets"),FontSize=34,Foreground=Ui.W,VerticalAlignment=VerticalAlignment.Center});
  var t=new StackPanel{Margin=new Thickness(14,0,0,0)};
  t.Children.Add(Ui.T(title,30,true));t.Children.Add(Ui.T(sub,14,false,Ui.M));r.Children.Add(t);sp.Children.Add(r);return sp;}
 public static Grid Speed(MainWindow m){
  var g=new Grid{Margin=new Thickness(26,4,26,20)};
  g.RowDefinitions.Add(new RowDefinition{Height=GridLength.Auto});g.RowDefinitions.Add(new RowDefinition());g.RowDefinitions.Add(new RowDefinition{Height=new GridLength(190)});
  g.Children.Add(Head("","تست سرعت اینترنت","بررسی سرعت اتصال شما به سرورها و اینترنت"));
  var body=new Grid();Grid.SetRow(body,1);
  body.ColumnDefinitions.Add(new ColumnDefinition{Width=new GridLength(1.2,GridUnitType.Star)});
  body.ColumnDefinitions.Add(new ColumnDefinition{Width=new GridLength(420)});
  var gauge=new Canvas{Width=380,Height=330,HorizontalAlignment=HorizontalAlignment.Center};
  DrawGauge(gauge,0);
  var val=Ui.T("0.0",52,true,Ui.W,TextAlignment.Center);
  var unit=Ui.T("Mbps",18,false,Ui.M,TextAlignment.Center);
  var center=new StackPanel{HorizontalAlignment=HorizontalAlignment.Center,VerticalAlignment=VerticalAlignment.Center,Margin=new Thickness(0,70,0,0)};
  center.Children.Add(val);center.Children.Add(unit);
  var gw=new Grid();gw.Children.Add(gauge);gw.Children.Add(center);
  var status=Ui.T("آماده تست",14,false,Ui.M,TextAlignment.Center);
  var left=new StackPanel();left.Children.Add(gw);left.Children.Add(status);
  var btns=new StackPanel{Orientation=Orientation.Horizontal,HorizontalAlignment=HorizontalAlignment.Center,Margin=new Thickness(0,12,0,0)};
  CancellationTokenSource cts=null;
  var downV=Ui.T("— Mbps",22,true);var upV=Ui.T("— Mbps",22,true);var pingV=Ui.T("— ms",22,true);
  var start=Ui.Btn("شروع تست",async()=>{
   cts=new CancellationTokenSource();status.Text=m.core.on?"در حال تست سرعت با VPN...":"در حال تست سرعت بدون VPN...";
   try{
    int port=m.core.on?17890:0;
    var (d,p)=await Spd.Down(port,v=>m.Dispatcher.Invoke(()=>{val.Text=v.ToString("0.0");DrawGauge(gauge,v);}),cts.Token);
    downV.Text=d.ToString("0.0")+" Mbps";pingV.Text=p+" ms";val.Text=d.ToString("0.0");DrawGauge(gauge,d);
    status.Text="در حال تست آپلود...";
    var u=await Spd.Up(port,v=>m.Dispatcher.Invoke(()=>{val.Text=v.ToString("0.0");DrawGauge(gauge,v);}),cts.Token);
    upV.Text=u.ToString("0.0")+" Mbps";DB.Speed(d,u,p);status.Text="تست کامل شد";
   }catch{status.Text="تست متوقف یا ناموفق بود";}
  },16,Ui.BL);start.Padding=new Thickness(34,12,34,12);
  btns.Children.Add(start);
  btns.Children.Add(Ui.Btn("توقف",()=>cts?.Cancel(),15,Ui.GL2));
  left.Children.Add(btns);body.Children.Add(left);
  var side=new StackPanel{Margin=new Thickness(20,10,0,0)};Grid.SetColumn(side,1);
  side.Children.Add(Metric("","سرعت دانلود",downV,Ui.Br("#0A84FF")));
  side.Children.Add(Metric("","سرعت آپلود",upV,Ui.Br("#BF5AF2")));
  side.Children.Add(Metric("","پینگ",pingV,Ui.GR));
  body.Children.Add(side);g.Children.Add(body);
  var hist=DB.SpeedRows();
  var chart=Ui.Card(new StackPanel{FlowDirection=FlowDirection.RightToLeft,Children={
   Ui.T("نمودار سرعت",16,true),
   Ui.Chart(hist.Select(x=>x.Item2).Reverse().ToList(),980,110,Ui.Br("#38B6FF"))}},20,new Thickness(18));
  Grid.SetRow(chart,2);g.Children.Add(chart);return g;
 }
 static Border Metric(string icon,string title,TextBlock val,Brush c){
  var g=new Grid{FlowDirection=FlowDirection.RightToLeft};
  g.ColumnDefinitions.Add(new ColumnDefinition{Width=GridLength.Auto});g.ColumnDefinitions.Add(new ColumnDefinition());
  g.Children.Add(new Border{Width=54,Height=54,CornerRadius=new CornerRadius(27),Background=c,
   Child=new TextBlock{Text=icon,FontFamily=new FontFamily("Segoe MDL2 Assets"),FontSize=24,Foreground=Ui.W,HorizontalAlignment=HorizontalAlignment.Center,VerticalAlignment=VerticalAlignment.Center}});
  var t=new StackPanel{Margin=new Thickness(14,2,0,0)};Grid.SetColumn(t,1);
  t.Children.Add(Ui.T(title,14,false,Ui.M));t.Children.Add(val);g.Children.Add(t);
  var card=Ui.Card(g,20,new Thickness(16));card.Margin=new Thickness(0,0,0,14);return card;}
 static void DrawGauge(Canvas c,double v){
  c.Children.Clear();double cx=190,cy=190,r=150;
  for(int i=0;i<=40;i++){
   double a=Math.PI*(0.85+1.3*i/40.0);
   var col=i<14?Color.FromRgb(10,180,255):i<28?Color.FromRgb(80,90,255):Color.FromRgb(220,40,220);
   c.Children.Add(new Line{X1=cx+Math.Cos(a)*(r-14),Y1=cy+Math.Sin(a)*(r-14),X2=cx+Math.Cos(a)*r,Y2=cy+Math.Sin(a)*r,
    Stroke=new SolidColorBrush(col),StrokeThickness=9,StrokeStartLineCap=PenLineCap.Round,StrokeEndLineCap=PenLineCap.Round});
  }
  foreach(var (num,frac) in new[]{(0,0.0),(25,.18),(50,.36),(100,.58),(150,.8),(200,1.0)}){
   double a=Math.PI*(0.85+1.3*frac);
   var t=Ui.T(num+(num==200?"+":""),14,false,Ui.M,TextAlignment.Center);
   Canvas.SetLeft(t,cx+Math.Cos(a)*(r-42)-18);Canvas.SetTop(t,cy+Math.Sin(a)*(r-42)-10);c.Children.Add(t);}
  double f=Math.Min(1,v/200.0);double na=Math.PI*(0.85+1.3*f);
  c.Children.Add(new Line{X1=cx,Y1=cy,X2=cx+Math.Cos(na)*(r-34),Y2=cy+Math.Sin(na)*(r-34),Stroke=Ui.W,StrokeThickness=5,StrokeEndLineCap=PenLineCap.Round});
  var dot=new Ellipse{Width=18,Height=18,Fill=Ui.W};Canvas.SetLeft(dot,cx-9);Canvas.SetTop(dot,cy-9);c.Children.Add(dot);
 }
 public static Grid Stats(MainWindow m){
  var g=new Grid{Margin=new Thickness(26,4,26,20)};
  g.RowDefinitions.Add(new RowDefinition{Height=GridLength.Auto});g.RowDefinitions.Add(new RowDefinition{Height=GridLength.Auto});
  g.RowDefinitions.Add(new RowDefinition());g.RowDefinitions.Add(new RowDefinition{Height=GridLength.Auto});
  var head=new Grid();var globe=Ui.Img("Assets/globe.png",260,130);globe.HorizontalAlignment=HorizontalAlignment.Left;head.Children.Add(globe);
  var t=new StackPanel{HorizontalAlignment=HorizontalAlignment.Right,FlowDirection=FlowDirection.RightToLeft};
  t.Children.Add(Ui.T("آمار و مصرف",34,true));t.Children.Add(Ui.T("مشاهده جزئیات مصرف اینترنت و آمار استفاده از برنامه",14,false,Ui.M));
  head.Children.Add(t);g.Children.Add(head);
  var rows=DB.UsageRows();long td=rows.Sum(x=>x.Item3),tu=rows.Sum(x=>x.Item2);
  var cards=new Grid{Margin=new Thickness(0,10,0,14)};Grid.SetRow(cards,1);
  for(int i=0;i<4;i++)cards.ColumnDefinitions.Add(new ColumnDefinition());
  var dur=m.core.on?(DateTime.Now-m.core.since).ToString(@"hh\:mm\:ss"):"00:00:00";
  (string,string,string)[] cs={("",dur,"مدت اتصال"),("",Ui.Fmt(td),"دانلود"),("",Ui.Fmt(tu),"آپلود"),("",Ui.Fmt(td+tu),"کل مصرف")};
  for(int i=0;i<4;i++){var c=Ui.Card(new StackPanel{FlowDirection=FlowDirection.RightToLeft,Children={
   Ui.T(cs[i].Item2,23,true),Ui.T(cs[i].Item3,13,false,Ui.M)}},18,new Thickness(18));
   c.Margin=new Thickness(6);Grid.SetColumn(c,i);cards.Children.Add(c);}
  g.Children.Add(cards);
  var body=new Grid();Grid.SetRow(body,2);
  body.ColumnDefinitions.Add(new ColumnDefinition{Width=new GridLength(1.4,GridUnitType.Star)});
  body.ColumnDefinitions.Add(new ColumnDefinition{Width=new GridLength(360)});
  var chart=Ui.Card(new StackPanel{FlowDirection=FlowDirection.RightToLeft,Children={
   Ui.T("نمودار مصرف",17,true),
   Ui.Chart(rows.Select(x=>(x.Item2+x.Item3)/1048576.0).Reverse().ToList(),620,210,Ui.Br("#38B6FF"))}},20,new Thickness(18));
  body.Children.Add(chart);
  double pct=td+tu>0?100.0*td/(td+tu):0;
  var detail=Ui.Card(new StackPanel{FlowDirection=FlowDirection.RightToLeft,Children={
   Ui.T("جزئیات مصرف",17,true),
   Ui.T(Ui.Fmt(td+tu),30,true,Ui.W,TextAlignment.Center),Ui.T("کل مصرف",13,false,Ui.M,TextAlignment.Center),
   Ui.T($"دانلود: {Ui.Fmt(td)}  ({pct:0.0}%)",15),Ui.T($"آپلود: {Ui.Fmt(tu)}  ({100-pct:0.0}%)",15)}},20,new Thickness(18));
  detail.Margin=new Thickness(16,0,0,0);Grid.SetColumn(detail,1);body.Children.Add(detail);g.Children.Add(body);
  var hist=new StackPanel{FlowDirection=FlowDirection.RightToLeft};
  hist.Children.Add(Ui.T("تاریخچه مصرف",16,true));
  foreach(var r in rows.Take(3))hist.Children.Add(Ui.T($"{r.Item1}    دانلود {Ui.Fmt(r.Item3)}    آپلود {Ui.Fmt(r.Item2)}    کل {Ui.Fmt(r.Item2+r.Item3)}",14,false,Ui.M));
  if(rows.Count==0)hist.Children.Add(Ui.T("هنوز مصرفی ثبت نشده است",14,false,Ui.M));
  var hc=Ui.Card(hist,18,new Thickness(18));Grid.SetRow(hc,3);hc.Margin=new Thickness(0,14,0,0);g.Children.Add(hc);
  return g;
 }
 static Border ToggleRow(MainWindow m,string label,Func<bool> get,Action<bool> set){
  var g=new Grid{FlowDirection=FlowDirection.RightToLeft,Margin=new Thickness(0,7,0,7)};
  g.ColumnDefinitions.Add(new ColumnDefinition());g.ColumnDefinitions.Add(new ColumnDefinition{Width=GridLength.Auto});
  g.Children.Add(Ui.T(label,15));
  var cb=new CheckBox{IsChecked=get(),VerticalAlignment=VerticalAlignment.Center};Grid.SetColumn(cb,1);
  cb.Checked+=(o,e)=>{set(true);DB.SaveSt(m.st);};cb.Unchecked+=(o,e)=>{set(false);DB.SaveSt(m.st);};
  g.Children.Add(cb);return new Border{Child=g};}
 static Border ComboRow(MainWindow m,string label,string[] opts,Func<string> get,Action<string> set){
  var g=new Grid{FlowDirection=FlowDirection.RightToLeft,Margin=new Thickness(0,7,0,7)};
  g.ColumnDefinitions.Add(new ColumnDefinition());g.ColumnDefinitions.Add(new ColumnDefinition{Width=new GridLength(190)});
  g.Children.Add(Ui.T(label,15));
  var cb=new ComboBox{ItemsSource=opts,SelectedItem=get(),FontFamily=Ui.Font,FontSize=14,Padding=new Thickness(10,6,10,6),Background=Ui.GL2,Foreground=Ui.W,BorderBrush=Ui.BD};
  Grid.SetColumn(cb,1);cb.SelectionChanged+=(o,e)=>{if(cb.SelectedItem!=null){set(cb.SelectedItem.ToString());DB.SaveSt(m.st);}};
  g.Children.Add(cb);return new Border{Child=g};}
 public static Grid Settings(MainWindow m){
  var g=new Grid{Margin=new Thickness(26,4,26,20)};
  g.RowDefinitions.Add(new RowDefinition{Height=GridLength.Auto});g.RowDefinitions.Add(new RowDefinition());g.RowDefinitions.Add(new RowDefinition{Height=GridLength.Auto});
  g.Children.Add(Head("","تنظیمات برنامه","تنظیمات دلخواه خود را مدیریت کنید"));
  var body=new Grid();Grid.SetRow(body,1);
  body.ColumnDefinitions.Add(new ColumnDefinition());body.ColumnDefinitions.Add(new ColumnDefinition());
  body.RowDefinitions.Add(new RowDefinition());body.RowDefinitions.Add(new RowDefinition());
  var general=new StackPanel{FlowDirection=FlowDirection.RightToLeft};
  general.Children.Add(Ui.T("تنظیمات عمومی",18,true));
  general.Children.Add(ToggleRow(m,"شروع خودکار با ویندوز",()=>m.st.autostart,v=>m.st.autostart=v));
  general.Children.Add(ToggleRow(m,"اتصال خودکار به آخرین سرور",()=>m.st.autoconnect,v=>m.st.autoconnect=v));
  general.Children.Add(ToggleRow(m,"نمایش اعلان‌ها",()=>m.st.notify,v=>m.st.notify=v));
  general.Children.Add(ToggleRow(m,"حالت خودکار سرور (کمترین پینگ)",()=>m.st.auto,v=>m.st.auto=v));
  general.Children.Add(ComboRow(m,"زبان برنامه",new[]{"فارسی","English"},()=>m.st.lang=="fa"?"فارسی":"English",v=>m.st.lang=v=="فارسی"?"fa":"en"));
  general.Children.Add(ComboRow(m,"حالت ظاهر",new[]{"تیره"},()=>"تیره",v=>m.st.theme="dark"));
  var c1=Ui.Card(general,20,new Thickness(20));c1.Margin=new Thickness(6);body.Children.Add(c1);
  var conn=new StackPanel{FlowDirection=FlowDirection.RightToLeft};
  conn.Children.Add(Ui.T("تنظیمات اتصال",18,true));
  conn.Children.Add(ComboRow(m,"پروتکل اتصال",new[]{"VLESS","VMess","Trojan","Shadowsocks","Hysteria2","WireGuard"},()=>m.st.proto,v=>m.st.proto=v));
  conn.Children.Add(ComboRow(m,"نوع هسته",new[]{"Mihomo","sing-box","Xray","خودکار"},()=>m.st.core,v=>m.st.core=v));
  conn.Children.Add(ComboRow(m,"تنظیمات DNS",new[]{"cloudflare","google","پیش‌فرض"},()=>m.st.dns,v=>m.st.dns=v));
  conn.Children.Add(ToggleRow(m,"تونل کامل سیستمی (TUN)",()=>m.st.tun,v=>m.st.tun=v));
  conn.Children.Add(ToggleRow(m,"فعال‌سازی تونلینگ IPV6",()=>m.st.ipv6,v=>m.st.ipv6=v));
  var c2=Ui.Card(conn,20,new Thickness(20));c2.Margin=new Thickness(6);Grid.SetColumn(c2,1);body.Children.Add(c2);
  var upd=new StackPanel{FlowDirection=FlowDirection.RightToLeft};
  upd.Children.Add(Ui.T("تنظیمات بروزرسانی",18,true));
  upd.Children.Add(ToggleRow(m,"بررسی خودکار نسخه جدید",()=>m.st.autoupdate,v=>m.st.autoupdate=v));
  upd.Children.Add(ComboRow(m,"بازه بررسی آپدیت (ساعت)",new[]{"1","6","12","24"},()=>m.st.refresh.ToString(),v=>m.st.refresh=int.Parse(v)));
  upd.Children.Add(Ui.Btn("↻ بررسی بروزرسانی جدید",async()=>{await m.core.UpdateCores();MessageBox.Show("هسته‌ها بررسی شدند.","SH VPN");},14,Ui.GL2));
  var c3=Ui.Card(upd,20,new Thickness(20));c3.Margin=new Thickness(6);Grid.SetRow(c3,1);body.Children.Add(c3);
  var other=new StackPanel{FlowDirection=FlowDirection.RightToLeft};
  other.Children.Add(Ui.T("سایر تنظیمات",18,true));
  other.Children.Add(ToggleRow(m,"ذخیره لاگ‌ها",()=>m.st.logs,v=>m.st.logs=v));
  other.Children.Add(Ui.T("مسیر ذخیره فایل‌ها: "+DB.Dir,12,false,Ui.M));
  other.Children.Add(Ui.Btn("↻ بازنشانی تنظیمات",()=>{m.st=new St();DB.SaveSt(m.st);m.Show("settings");},14,Ui.GL2));
  var c4=Ui.Card(other,20,new Thickness(20));c4.Margin=new Thickness(6);Grid.SetRow(c4,1);Grid.SetColumn(c4,1);body.Children.Add(c4);
  g.Children.Add(body);
  var ver=Ui.Card(Ui.T("نسخه برنامه: 1.3.0",14,false,Ui.M,TextAlignment.Center),16,new Thickness(12));
  Grid.SetRow(ver,2);g.Children.Add(ver);return g;
 }
 public static Grid Support(MainWindow m){
  var g=new Grid{Margin=new Thickness(26,4,26,20)};
  g.RowDefinitions.Add(new RowDefinition{Height=GridLength.Auto});g.RowDefinitions.Add(new RowDefinition());g.RowDefinitions.Add(new RowDefinition{Height=GridLength.Auto});
  g.Children.Add(Head("","پشتیبانی","در صورت نیاز، از راه‌های زیر با ما در ارتباط باشید"));
  var body=new Grid();Grid.SetRow(body,1);
  body.ColumnDefinitions.Add(new ColumnDefinition());body.ColumnDefinitions.Add(new ColumnDefinition());
  body.RowDefinitions.Add(new RowDefinition());body.RowDefinitions.Add(new RowDefinition());
  Border Box(string title,string desc,string btn,Action act,int r,int c){
   var sp=new StackPanel{FlowDirection=FlowDirection.RightToLeft};
   sp.Children.Add(Ui.T(title,19,true));sp.Children.Add(Ui.T(desc,14,false,Ui.M));
   var b=Ui.Btn(btn,act,15,Ui.GL2);b.Height=50;b.Margin=new Thickness(0,16,0,0);sp.Children.Add(b);
   var card=Ui.Card(sp,20,new Thickness(22));card.Margin=new Thickness(7);Grid.SetRow(card,r);Grid.SetColumn(card,c);return card;}
  body.Children.Add(Box("ارسال تیکت پشتیبانی","مشکلات و سوالات خود را از طریق تیکت برای ما ارسال کنید","✉ ارسال تیکت",
   ()=>Process.Start(new ProcessStartInfo("mailto:SHvPN.DEV@gmail.com"){UseShellExecute=true}),0,0));
  body.Children.Add(Box("ارتباط از طریق تلگرام","برای دریافت پشتیبانی سریع، به کانال پشتیبانی تلگرام ما بپیوندید","✈ پیوستن به تلگرام",
   ()=>Process.Start(new ProcessStartInfo("https://t.me/SHvPNapp"){UseShellExecute=true}),0,1));
  var faq=new StackPanel{FlowDirection=FlowDirection.RightToLeft};
  faq.Children.Add(Ui.T("سوالات متداول",19,true));
  foreach(var (q,a) in new[]{("چطور وصل شوم؟","در داشبورد دکمه CONNECT را بزنید؛ بهترین سرور خودکار انتخاب می‌شود."),
   ("سرورها چطور مرتب می‌شوند؟","بر اساس پینگ واقعی، از کمترین به بیشترین؛ سرورهای خراب پنهان‌اند."),
   ("حالت خودکار چیست؟","هر ۱۰ ثانیه پینگ بررسی و در صورت بهتر بودن سرور دیگر، اتصال نرم جابه‌جا می‌شود.")}){
   var ex=new Expander{Header=q,Content=Ui.T(a,13,false,Ui.M),Foreground=Ui.W,FontFamily=Ui.Font,FontSize=14,Margin=new Thickness(0,6,0,0)};
   faq.Children.Add(ex);}
  var fc=Ui.Card(faq,20,new Thickness(22));fc.Margin=new Thickness(7);Grid.SetRow(fc,1);body.Children.Add(fc);
  var contact=new StackPanel{FlowDirection=FlowDirection.RightToLeft};
  contact.Children.Add(Ui.T("اطلاعات تماس",19,true));
  contact.Children.Add(Ui.T("در صورت نیاز به راهنمایی بیشتر با ما در تماس باشید",14,false,Ui.M));
  contact.Children.Add(Ui.T("🕐 پشتیبانی: 24 ساعته",15));
  contact.Children.Add(Ui.T("🌐 SHvPN.DEV@gmail.com",15));
  var cc=Ui.Card(contact,20,new Thickness(22));cc.Margin=new Thickness(7);Grid.SetRow(cc,1);Grid.SetColumn(cc,1);body.Children.Add(cc);
  g.Children.Add(body);
  var foot=Ui.Card(new StackPanel{FlowDirection=FlowDirection.RightToLeft,Children={
   Ui.T("ما همیشه در کنار شما هستیم",16,true),
   Ui.T("تیم پشتیبانی SH VPN آماده پاسخگویی به سوالات و مشکلات شما می‌باشد.",13,false,Ui.M)}},18,new Thickness(20));
  Grid.SetRow(foot,2);g.Children.Add(foot);return g;
 }
 public static Grid About(MainWindow m){
  var g=new Grid{Margin=new Thickness(26,4,26,20)};
  g.RowDefinitions.Add(new RowDefinition());g.RowDefinitions.Add(new RowDefinition{Height=GridLength.Auto});g.RowDefinitions.Add(new RowDefinition{Height=GridLength.Auto});
  var body=new Grid();body.ColumnDefinitions.Add(new ColumnDefinition());body.ColumnDefinitions.Add(new ColumnDefinition{Width=new GridLength(520)});
  var left=new StackPanel{HorizontalAlignment=HorizontalAlignment.Center,VerticalAlignment=VerticalAlignment.Center};
  var shield=new Grid{Width=190,Height=190,HorizontalAlignment=HorizontalAlignment.Center};
  shield.Children.Add(Ui.Shield(190));
  var dot=new Ellipse{Width=20,Height=20,Fill=Ui.BL,HorizontalAlignment=HorizontalAlignment.Right,VerticalAlignment=VerticalAlignment.Top,Margin=new Thickness(0,18,18,0)};
  shield.Children.Add(dot);left.Children.Add(shield);
  left.Children.Add(new TextBlock{Text="SH VPN",FontSize=44,FontWeight=FontWeights.Bold,Foreground=Ui.W,HorizontalAlignment=HorizontalAlignment.Center,Margin=new Thickness(0,14,0,0)});
  left.Children.Add(new TextBlock{Text="VPN Client for Windows",FontSize=17,Foreground=Ui.M,HorizontalAlignment=HorizontalAlignment.Center});
  body.Children.Add(left);
  var sp=new StackPanel{FlowDirection=FlowDirection.RightToLeft};
  sp.Children.Add(Ui.T("درباره ما",28,true,Ui.W,TextAlignment.Center));
  sp.Children.Add(Ui.T("SH VPN یک سرویس قدرتمند و مطمئن برای دسترسی آزاد به اینترنت است. با استفاده از جدیدترین فناوری‌ها و هسته ویندوزی، تجربه‌ای سریع، پایدار و امن را برای شما فراهم می‌کنیم.",16,false,Ui.M,TextAlignment.Center));
  foreach(var item in new[]{"اتصال پایدار و پرسرعت","امنیت بالا و حفظ حریم خصوصی","رابط کاربری ساده و مدرن","پشتیبانی ۲۴ ساعته"}){
   var r=new StackPanel{Orientation=Orientation.Horizontal,Margin=new Thickness(0,10,0,0)};
   r.Children.Add(Ui.T("✔",16,true,Ui.GR));r.Children.Add(Ui.T("  "+item,16));sp.Children.Add(r);}
  var card=Ui.Card(sp,24,new Thickness(30));Grid.SetColumn(card,1);body.Children.Add(card);
  g.Children.Add(body);
  var cards=new Grid{Margin=new Thickness(0,16,0,0)};Grid.SetRow(cards,1);
  for(int i=0;i<4;i++)cards.ColumnDefinitions.Add(new ColumnDefinition());
  (string,string,string)[] cs={("</>","نسخه برنامه","1.3.0"),("📅","تاریخ انتشار","2026/12/23"),("⊞","سازگار با","Windows 10/11"),("✉","ایمیل پشتیبانی","SHvPN.DEV@gmail.com")};
  for(int i=0;i<4;i++){var c=Ui.Card(new StackPanel{FlowDirection=FlowDirection.RightToLeft,Children={
   Ui.T(cs[i].Item1+"  "+cs[i].Item2,14,false,Ui.M,TextAlignment.Center),
   Ui.T(cs[i].Item3,i==3?15:19,true,Ui.W,TextAlignment.Center)}},18,new Thickness(16));
   c.Margin=new Thickness(6);Grid.SetColumn(c,i);cards.Children.Add(c);}
  g.Children.Add(cards);
  var foot=Ui.Card(Ui.T("♥  با SH VPN، همیشه متصل بمانید ...",16,false,Ui.W,TextAlignment.Center),24,new Thickness(16));
  Grid.SetRow(foot,2);foot.Margin=new Thickness(0,14,0,0);g.Children.Add(foot);
  return g;
 }
}
