using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
namespace X9;
public static class Ui{
 public static SolidColorBrush Br(string h)=>new((Color)ColorConverter.ConvertFromString(h));
 public static readonly SolidColorBrush W=Br("#FFFFFF"),M=Br("#B8BEC9"),BL=Br("#0A84FF"),GR=Br("#30D158"),RD=Br("#FF453A"),GL=Br("#CC0D1017"),GL2=Br("#8C1A1E28"),BD=Br("#3DFFFFFF");
 public static FontFamily Font=>new(new Uri("pack://application:,,,/"),"./Assets/fonts/#Vazirmatn");
 public static TextBlock T(string s,double z=14,bool b=false,Brush c=null,TextAlignment a=TextAlignment.Right)=>
  new(){Text=s,FontSize=z,FontWeight=b?FontWeights.Bold:FontWeights.Normal,Foreground=c??W,FontFamily=Font,TextAlignment=a,TextWrapping=TextWrapping.Wrap};
 public static Border Card(UIElement child,double r=20,Thickness? pad=null,Brush bg=null)=>
  new(){Child=child,CornerRadius=new CornerRadius(r),Background=bg??GL,BorderBrush=BD,BorderThickness=new Thickness(1),
   Padding=pad??new Thickness(16),Effect=new System.Windows.Media.Effects.DropShadowEffect{BlurRadius=18,ShadowDepth=4,Opacity=.45,Color=Colors.Black}};
 public static Button Btn(string s,Action act,double z=14,Brush bg=null,Brush fg=null){
  var b=new Button{Content=s,FontFamily=Font,FontSize=z,Foreground=fg??W,Background=bg??GL2,BorderBrush=BD,BorderThickness=new Thickness(1),
   Padding=new Thickness(16,9,16,9),Cursor=System.Windows.Input.Cursors.Hand,Template=Tpl()};
  b.Click+=(o,e)=>act();return b;}
 static ControlTemplate Tpl(){
  var t=new ControlTemplate(typeof(Button));
  var bd=new FrameworkElementFactory(typeof(Border));bd.SetValue(Border.CornerRadiusProperty,new CornerRadius(14));
  bd.SetBinding(Border.BackgroundProperty,new System.Windows.Data.Binding("Background"){RelativeSource=new System.Windows.Data.RelativeSource(System.Windows.Data.RelativeSourceMode.TemplatedParent)});
  bd.SetBinding(Border.BorderBrushProperty,new System.Windows.Data.Binding("BorderBrush"){RelativeSource=new System.Windows.Data.RelativeSource(System.Windows.Data.RelativeSourceMode.TemplatedParent)});
  bd.SetValue(Border.BorderThicknessProperty,new Thickness(1));
  var cp=new FrameworkElementFactory(typeof(ContentPresenter));
  cp.SetValue(ContentPresenter.HorizontalAlignmentProperty,HorizontalAlignment.Center);
  cp.SetValue(ContentPresenter.VerticalAlignmentProperty,VerticalAlignment.Center);
  cp.SetBinding(ContentPresenter.ContentProperty,new System.Windows.Data.Binding("Content"){RelativeSource=new System.Windows.Data.RelativeSource(System.Windows.Data.RelativeSourceMode.TemplatedParent)});
  bd.AppendChild(cp);t.VisualTree=bd;return t;}
 public static Image Img(string path,double w,double h,Stretch st=Stretch.Uniform){
  try{return new Image{Source=new BitmapImage(new Uri("pack://application:,,,/"+path)),Width=w,Height=h,Stretch=st};}catch{return new Image{Width=w,Height=h};}}
 public static Border Flag(string cc,double size){
  var b=new Border{Width=size,Height=size,CornerRadius=new CornerRadius(size/2),BorderBrush=BD,BorderThickness=new Thickness(1),ClipToBounds=true};
  if(cc!=null&&cc.Length==2){
   var im=Img($"Assets/flags/{cc.ToLowerInvariant()}.png",size,size,Stretch.UniformToFill);
   im.Clip=new EllipseGeometry(new Point(size/2,size/2),size/2,size/2);b.Child=im;
  }else b.Child=T("؟",size*.45,true,M,TextAlignment.Center);
  return b;}
 public static Border Shield(double size){
  return new Border{Child=Img("Assets/logo.png",size,size)};
  var g=new Grid{Width=size,Height=size};
  var p=new Path{Stroke=W,StrokeThickness=2,Fill=Br("#33101824"),
   Data=Geometry.Parse($"M {size/2},2 L {size-4},{size*.16} L {size-4},{size*.52} C {size-4},{size*.78} {size*.72},{size*.92} {size/2},{size-2} C {size*.28},{size*.92} 4,{size*.78} 4,{size*.52} L 4,{size*.16} Z")};
  g.Children.Add(p);
  g.Children.Add(new TextBlock{Text="S",FontSize=size*.48,FontWeight=FontWeights.Bold,Foreground=W,HorizontalAlignment=HorizontalAlignment.Center,VerticalAlignment=VerticalAlignment.Center});
  return new Border{Child=g};}
 public static string Fmt(long b)=>b<1024?b+" B":b<1048576?(b/1024.0).ToString("0.0")+" KB":b<1073741824?(b/1048576.0).ToString("0.0")+" MB":(b/1073741824.0).ToString("0.00")+" GB";
 public static Canvas Chart(List<double> vals,double w,double h,Brush line,bool fill=true){
  var c=new Canvas{Width=w,Height=h,ClipToBounds=true};
  if(vals.Count<2)vals=new List<double>{0,0};
  double mx=Math.Max(1,vals.Max()*1.15);
  var pts=new PointCollection();
  for(int i=0;i<vals.Count;i++)pts.Add(new Point(w*i/(vals.Count-1),h-4-(h-12)*vals[i]/mx));
  if(fill){var pg=new Polygon{Fill=new SolidColorBrush(Color.FromArgb(45,10,132,255))};
   foreach(var p in pts)pg.Points.Add(p);pg.Points.Add(new Point(w,h));pg.Points.Add(new Point(0,h));c.Children.Add(pg);}
  c.Children.Add(new Polyline{Points=pts,Stroke=line,StrokeThickness=2.5,StrokeLineJoin=PenLineJoin.Round});
  return c;}
}
