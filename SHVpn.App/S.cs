using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Net;
using System.Net.Http;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Microsoft.Data.Sqlite;
using Microsoft.Win32;
namespace X9;
public sealed class St{public bool auto=true,autostart,autoconnect=true,notify=true,logs,ipv6,tun,autoupdate=true;public string lang="fa",theme="dark",proto="VLESS",core="Mihomo",dns="cloudflare",path="";public int refresh=6;public string last="";public List<string> fav=new();}
public static class DB{
 public static string Dir=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),"SH VPN");
 static string Cs=>new SqliteConnectionStringBuilder{DataSource=Path.Combine(Dir,"sh.db")}.ToString();
 public static void Init(){Directory.CreateDirectory(Dir);using var c=new SqliteConnection(Cs);c.Open();
  using var cmd=c.CreateCommand();cmd.CommandText="PRAGMA user_version=1;CREATE TABLE IF NOT EXISTS usage(day TEXT PRIMARY KEY,up INTEGER,down INTEGER);CREATE TABLE IF NOT EXISTS sessions(start TEXT,end TEXT,server TEXT);CREATE TABLE IF NOT EXISTS speed(ts TEXT,down REAL,up REAL,ping INTEGER);";cmd.ExecuteNonQuery();}
 public static void Usage(long up,long down){try{using var c=new SqliteConnection(Cs);c.Open();using var cmd=c.CreateCommand();
  cmd.CommandText="INSERT INTO usage(day,up,down)VALUES($d,$u,$w)ON CONFLICT(day)DO UPDATE SET up=up+$u,down=down+$w";
  cmd.Parameters.AddWithValue("$d",DateTime.Now.ToString("yyyy-MM-dd"));cmd.Parameters.AddWithValue("$u",up);cmd.Parameters.AddWithValue("$w",down);cmd.ExecuteNonQuery();}catch{}}
 public static List<(string,long,long)> UsageRows(){var r=new List<(string,long,long)>();try{using var c=new SqliteConnection(Cs);c.Open();using var cmd=c.CreateCommand();cmd.CommandText="SELECT day,up,down FROM usage ORDER BY day DESC LIMIT 30";using var rd=cmd.ExecuteReader();while(rd.Read())r.Add((rd.GetString(0),rd.GetInt64(1),rd.GetInt64(2)));}catch{}return r;}
 public static void Speed(double d,double u,int p){try{using var c=new SqliteConnection(Cs);c.Open();using var cmd=c.CreateCommand();cmd.CommandText="INSERT INTO speed VALUES($t,$d,$u,$p)";cmd.Parameters.AddWithValue("$t",DateTime.Now.ToString("s"));cmd.Parameters.AddWithValue("$d",d);cmd.Parameters.AddWithValue("$u",u);cmd.Parameters.AddWithValue("$p",p);cmd.ExecuteNonQuery();}catch{}}
 public static List<(string,double,double,int)> SpeedRows(){var r=new List<(string,double,double,int)>();try{using var c=new SqliteConnection(Cs);c.Open();using var cmd=c.CreateCommand();cmd.CommandText="SELECT ts,down,up,ping FROM speed ORDER BY ts DESC LIMIT 20";using var rd=cmd.ExecuteReader();while(rd.Read())r.Add((rd.GetString(0),rd.GetDouble(1),rd.GetDouble(2),rd.GetInt32(3)));}catch{}return r;}
 public static void Session(string server){try{using var c=new SqliteConnection(Cs);c.Open();using var cmd=c.CreateCommand();cmd.CommandText="INSERT INTO sessions VALUES($s,'',$v)";cmd.Parameters.AddWithValue("$s",DateTime.Now.ToString("s"));cmd.Parameters.AddWithValue("$v",server);cmd.ExecuteNonQuery();}catch{}}
 public static List<string> LoadCustomSubs(){try{var j=Encoding.UTF8.GetString(ProtectedData.Unprotect(File.ReadAllBytes(Path.Combine(Dir,"subs.bin")),null,DataProtectionScope.CurrentUser));
   return JsonSerializer.Deserialize<List<string>>(j)??new();}catch{return new();}}
 public static void SaveCustomSubs(List<string> l){try{Directory.CreateDirectory(Dir);
   File.WriteAllBytes(Path.Combine(Dir,"subs.bin"),ProtectedData.Protect(Encoding.UTF8.GetBytes(JsonSerializer.Serialize(l)),null,DataProtectionScope.CurrentUser));}catch{}}
 public static St LoadSt(){try{return JsonSerializer.Deserialize<St>(File.ReadAllText(Path.Combine(Dir,"settings.json")))??new St();}catch{return new St();}}
 public static void SaveSt(St s){try{Directory.CreateDirectory(Dir);File.WriteAllText(Path.Combine(Dir,"settings.json"),JsonSerializer.Serialize(s));}catch{}}
 public static void SaveCache(List<N1> ns){try{var j=JsonSerializer.Serialize(ns.Select(n=>new[]{n.r,n.c,n.g?.ToString()??""}));
   File.WriteAllBytes(Path.Combine(Dir,"cache.bin"),ProtectedData.Protect(Encoding.UTF8.GetBytes(j),null,DataProtectionScope.CurrentUser));}catch{}}
 public static List<N1> LoadCache(){try{var j=Encoding.UTF8.GetString(ProtectedData.Unprotect(File.ReadAllBytes(Path.Combine(Dir,"cache.bin")),null,DataProtectionScope.CurrentUser));
   var a=JsonSerializer.Deserialize<List<string[]>>(j);var r=P1.Many(a.Select(x=>x[0]));
   foreach(var n in r){var m=a.FirstOrDefault(x=>x[0]==n.r);if(m!=null){n.c=m[1];if(int.TryParse(m[2],out var g))n.g=g;}}return r;}catch{return new();}}
}
public static class Subs{
 public static List<string> Seed(){
  var key=Convert.FromBase64String(string.Concat(Z8.K0.Concat(Z8.K1).Concat(Z8.K2).Concat(Z8.K3)));
  var enc=Convert.FromBase64String(string.Concat(Z8.D));
  var ks=new List<byte>();for(int i=0;ks.Count<enc.Length;i++)ks.AddRange(SHA256.HashData(key.Concat(BitConverter.GetBytes(i)).ToArray()));
  return Encoding.UTF8.GetString(enc.Select((b,i)=>(byte)(b^ks[i])).ToArray()).Split('\n').Where(x=>x.Length>8).ToList();
 }
 public static List<string> Get(){
  var key=Convert.FromBase64String(string.Concat(Z9.K0.Concat(Z9.K1).Concat(Z9.K2).Concat(Z9.K3)));
  var enc=Convert.FromBase64String(string.Concat(Z9.D));
  var ks=new List<byte>();for(int i=0;ks.Count<enc.Length;i++)ks.AddRange(SHA256.HashData(key.Concat(BitConverter.GetBytes(i)).ToArray()));
  var plain=enc.Select((b,i)=>(byte)(b^ks[i])).ToArray();
  var list=Encoding.UTF8.GetString(plain).Split('\n').Where(x=>x.Length>8).ToList();
  var mirrors=new List<string>();
  foreach(var u in list){
   var m=System.Text.RegularExpressions.Regex.Match(u,@"raw\.githubusercontent\.com/([^/]+)/([^/]+)/(?:refs/heads/)?([^/]+)/(.+)");
   if(m.Success)mirrors.Add($"https://cdn.jsdelivr.net/gh/{m.Groups[1].Value}/{m.Groups[2].Value}@{m.Groups[3].Value}/{m.Groups[4].Value}");
  }
  return list.Concat(mirrors).ToList();
 }
}
public sealed class Core{
 public Process pm,ps,px,pa;public string dir,secret=Guid.NewGuid().ToString("N")[..16];
 public List<N1> mh=new(),sg=new();public N1 cur;public bool on;public DateTime since;
 public long upT,downT;long pu,pd;
 static readonly HttpClient H=new(){Timeout=TimeSpan.FromSeconds(6)};
 public string CoresDir=>Path.Combine(DB.Dir,"cores");
 public void Extract(){
  Directory.CreateDirectory(CoresDir);var mark=Path.Combine(CoresDir,".v1");
  if(File.Exists(mark)&&File.Exists(Path.Combine(CoresDir,"mihomo.exe")))return;
  using var st=Assembly.GetExecutingAssembly().GetManifestResourceStream("SHVpn.App.Assets.cores.zip")
    ??Assembly.GetExecutingAssembly().GetManifestResourceNames().Where(x=>x.EndsWith("cores.zip")).Select(x=>Assembly.GetExecutingAssembly().GetManifestResourceStream(x)).First();
  using var zip=new ZipArchive(st);
  foreach(var e in zip.Entries){if(e.FullName.EndsWith("/"))continue;var rel=e.FullName.Replace("cores/","");
   var dst=Path.Combine(CoresDir,rel);Directory.CreateDirectory(Path.GetDirectoryName(dst));
   using var i=e.Open();using var o=File.Create(dst);i.CopyTo(o);}
  File.WriteAllText(mark,"1");
 }
 Process Run(string exe,string args,string wd=null){
  var p=new Process{StartInfo=new ProcessStartInfo{FileName=Path.Combine(CoresDir,exe),Arguments=args,WorkingDirectory=wd??CoresDir,UseShellExecute=false,CreateNoWindow=true,RedirectStandardOutput=true,RedirectStandardError=true}};
  p.EnableRaisingEvents=true;
  p.Exited+=(o,e)=>{try{File.AppendAllText(Path.Combine(DB.Dir,"cores.log"),DateTime.Now+" "+exe+" exited\n");}catch{}};
  p.Start();p.BeginOutputReadLine();p.BeginErrorReadLine();return p;
 }
 static async Task<bool> WaitPort(int port,int ms=6000){var sw=Stopwatch.StartNew();while(sw.ElapsedMilliseconds<ms){
   try{using var c=new System.Net.Sockets.TcpClient();await c.ConnectAsync("127.0.0.1",port);return true;}catch{await Task.Delay(150);}}return false;}
 public async Task<bool> StartMihomo(List<N1> ns,St st){
  Extract();mh=ns.Where(C1.MihomoOk).Take(700).ToList();if(mh.Count==0)return false;
  File.WriteAllText(Path.Combine(CoresDir,"m.yaml"),C1.Mihomo(mh,17890,19090,secret,"n0",st.tun,st.ipv6,st.dns));
  if(pm==null||pm.HasExited)pm=Run("mihomo.exe","-d \""+CoresDir+"\" -f m.yaml");
  else{try{using var req=new HttpRequestMessage(HttpMethod.Put,"http://127.0.0.1:19090/configs?force=true");
    req.Headers.Authorization=new("Bearer",secret);req.Content=new StringContent("{\"path\":\""+Path.Combine(CoresDir,"m.yaml").Replace("\\","\\\\")+"\"}",Encoding.UTF8,"application/json");
    await H.SendAsync(req);}catch{}}
  return await WaitPort(19090);
 }
 public async Task StartSing(List<N1> ns,St st){
  sg=ns.Where(n=>C1.Sing(n,"x")!=null).Take(80).ToList();if(sg.Count==0)return;
  File.WriteAllText(Path.Combine(CoresDir,"s.json"),C1.SingBox(sg,17891,19091,secret,st.ipv6));
  if(ps==null||ps.HasExited)ps=Run("sing-box.exe","run -c s.json");
  await WaitPort(19091,4000);
 }
 async Task<int?> Delay(int api,string name){
  try{using var req=new HttpRequestMessage(HttpMethod.Get,$"http://127.0.0.1:{api}/proxies/{name}/delay?url=http://www.gstatic.com/generate_204&timeout=4000");
   req.Headers.Authorization=new("Bearer",secret);using var r=await H.SendAsync(req);if(!r.IsSuccessStatusCode)return null;
   using var d=JsonDocument.Parse(await r.Content.ReadAsStringAsync());
   return d.RootElement.TryGetProperty("delay",out var v)?v.GetInt32():null;}catch{return null;}
 }
 public async Task PingAll(List<N1> ns,Action<int,int> prog,CancellationToken ct){
  var list=mh;int done=0;using var sem=new SemaphoreSlim(32);
  var tasks=list.Select(async (n,i)=>{await sem.WaitAsync(ct);try{n.g=await Delay(19090,"n"+i);}catch{n.g=null;}
   finally{sem.Release();prog?.Invoke(Interlocked.Increment(ref done),list.Count);}});
  await Task.WhenAll(tasks);
  foreach(var n in ns.Where(x=>x.p=="aether"))n.g=await F1.TcpPing("162.159.198.1",443,2000);
  var dead=list.Where(n=>n.g==null&&n.p is not ("hysteria2" or "hysteria" or "tuic" or "wireguard")).ToList();
  using var sem2=new SemaphoreSlim(48);
  await Task.WhenAll(dead.Select(async n=>{await sem2.WaitAsync(ct);try{n.g=await F1.TcpPing(n.h,n.o,1800);}finally{sem2.Release();}}));
 }
 public async Task PingTop(List<N1> ns){
  var top=ns.Where(n=>mh.Contains(n)).Take(40).ToList();using var sem=new SemaphoreSlim(24);
  await Task.WhenAll(top.Select(async n=>{await sem.WaitAsync();try{n.g=await Delay(19090,"n"+mh.IndexOf(n));}finally{sem.Release();}}));
 }
 async Task<bool> Select(int api,string name){
  try{using var req=new HttpRequestMessage(HttpMethod.Put,$"http://127.0.0.1:{api}/proxies/SEL");
   req.Headers.Authorization=new("Bearer",secret);req.Content=new StringContent("{\"name\":\""+name+"\"}",Encoding.UTF8,"application/json");
   using var r=await H.SendAsync(req);return r.IsSuccessStatusCode;}catch{return false;}
 }
 string prevProxy;int prevEnable=-1;
 void SetProxy(string server){
  try{using var k=Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Internet Settings",true);
   if(prevEnable<0){prevEnable=(int)(k.GetValue("ProxyEnable")??0);prevProxy=k.GetValue("ProxyServer") as string;}
   if(server==null){k.SetValue("ProxyEnable",prevEnable);if(prevProxy!=null)k.SetValue("ProxyServer",prevProxy);}
   else{k.SetValue("ProxyEnable",1);k.SetValue("ProxyServer",server);k.SetValue("ProxyOverride","<local>");}
  }catch{}
 }
 public static async Task<bool> Verify(int port){
  try{var h=new HttpClientHandler{Proxy=new WebProxy($"http://127.0.0.1:{port}"),UseProxy=true};
   using var c=new HttpClient(h){Timeout=TimeSpan.FromSeconds(5)};
   using var r=await c.GetAsync("https://cp.cloudflare.com/generate_204");return (int)r.StatusCode<400;}catch{return false;}
 }
 public async Task<bool> Connect(N1 n,St st,List<N1> all){
  cur=n;
  if(n.p=="aether"){
   var proto=n.q.TryGetValue("protocol",out var pr)?pr:"masque";
   var args=proto switch{"wg-over-masque"=>"--gool","mim"=>"--mim",_=>"--masque"};
   if(n.q.TryGetValue("nat64",out var cc))args+=$" --nat64 {cc}";
   if(n.q.TryGetValue("handshake_via",out var hv))args+=$" --handshake-via {hv}";
   if(n.q.TryGetValue("transport",out var tr)&&tr=="h2")args+=" --h2";
   args+=" --balanced -4 --bind 127.0.0.1:1819 --http-proxy 127.0.0.1:1820 --quick-reconnect --config \""+Path.Combine(CoresDir,"aether.toml")+"\"";
   if(pa==null||pa.HasExited)pa=Run("aether.exe",args);
   if(!await WaitPort(1820,20000))return false;
   SetProxy("127.0.0.1:1820");on=await Verify(1820);
  }else if(st.core=="Xray"&&C1.Xray(n,17892)!=null){
   File.WriteAllText(Path.Combine(CoresDir,"x.json"),C1.Xray(n,17892));
   try{px?.Kill(true);}catch{}px=Run("xray.exe","run -c x.json");
   if(!await WaitPort(17892))return false;
   SetProxy("127.0.0.1:17892");on=await Verify(17892);
  }else{
   int ix=mh.IndexOf(n);if(ix<0)return false;
   if(!await Select(19090,"n"+ix))return false;
   var second=all.Where(x=>x!=n&&sg.Contains(x)).OrderBy(x=>x.g??9999).FirstOrDefault();
   if(second!=null)await Select(19091,"n"+sg.IndexOf(second));
   SetProxy("127.0.0.1:17890");on=await Verify(17890);
   if(!on&&second!=null){SetProxy("127.0.0.1:17891");on=await Verify(17891);if(on)cur=second;}
  }
  if(on){since=DateTime.Now;pu=pd=0;DB.Session(G1.Fa(n.c));}
  return on;
 }
 public void Disconnect(){on=false;SetProxy(null);
  try{pa?.Kill(true);}catch{}try{px?.Kill(true);}catch{}}
 public async Task<(long up,long down,long upT,long downT)> Traffic(){
  try{using var req=new HttpRequestMessage(HttpMethod.Get,"http://127.0.0.1:19090/connections");
   req.Headers.Authorization=new("Bearer",secret);using var r=await H.SendAsync(req);
   using var d=JsonDocument.Parse(await r.Content.ReadAsStringAsync());
   long u=d.RootElement.GetProperty("uploadTotal").GetInt64(),w=d.RootElement.GetProperty("downloadTotal").GetInt64();
   var du=Math.Max(0,u-pu);var dw=Math.Max(0,w-pd);pu=u;pd=w;upT+=du;downT+=dw;
   if(on&&(du>0||dw>0))DB.Usage(du,dw);
   return (du,dw,upT,downT);}catch{return (0,0,upT,downT);}
 }
 public void StopAll(){Disconnect();foreach(var p in new[]{pm,ps,px,pa})try{p?.Kill(true);}catch{}}
 public async Task UpdateCores(){
  // بررسی نسخه‌های رسمی و جایگزینی در زمان قطع بودن
  var repos=new[]{("MetaCubeX/mihomo","mihomo"),("SagerNet/sing-box","sing-box"),("XTLS/Xray-core","xray")};
  foreach(var (repo,name) in repos){
   try{using var req=new HttpRequestMessage(HttpMethod.Get,$"https://api.github.com/repos/{repo}/releases/latest");
    req.Headers.UserAgent.ParseAdd("SH-VPN");using var r=await H.SendAsync(req);if(!r.IsSuccessStatusCode)continue;
    using var d=JsonDocument.Parse(await r.Content.ReadAsStringAsync());
    var tag=d.RootElement.GetProperty("tag_name").GetString();
    File.WriteAllText(Path.Combine(CoresDir,name+".ver"),tag);}catch{}
  }
 }
}
public static class Spd{
 public static async Task<(double mbps,int ping)> Down(int proxyPort,Action<double> prog,CancellationToken ct){
  var h=new HttpClientHandler();if(proxyPort>0){h.Proxy=new WebProxy($"http://127.0.0.1:{proxyPort}");h.UseProxy=true;}
  using var c=new HttpClient(h){Timeout=TimeSpan.FromSeconds(30)};
  var sw=Stopwatch.StartNew();using var pr=await c.GetAsync("https://speed.cloudflare.com/__down?bytes=0",ct);int ping=(int)sw.ElapsedMilliseconds;
  long total=0;sw.Restart();
  using var res=await c.GetAsync("https://speed.cloudflare.com/__down?bytes=25000000",HttpCompletionOption.ResponseHeadersRead,ct);
  await using var st=await res.Content.ReadAsStreamAsync(ct);var buf=new byte[65536];int r;
  while((r=await st.ReadAsync(buf,ct))>0){total+=r;prog?.Invoke(total*8.0/1e6/Math.Max(.1,sw.Elapsed.TotalSeconds));
   if(sw.Elapsed.TotalSeconds>12)break;}
  return (total*8.0/1e6/Math.Max(.1,sw.Elapsed.TotalSeconds),ping);
 }
 public static async Task<double> Up(int proxyPort,Action<double> prog,CancellationToken ct){
  var h=new HttpClientHandler();if(proxyPort>0){h.Proxy=new WebProxy($"http://127.0.0.1:{proxyPort}");h.UseProxy=true;}
  using var c=new HttpClient(h){Timeout=TimeSpan.FromSeconds(30)};
  var data=new byte[8_000_000];new Random().NextBytes(data);
  var sw=Stopwatch.StartNew();
  using var res=await c.PostAsync("https://speed.cloudflare.com/__up",new ByteArrayContent(data),ct);
  var mbps=data.Length*8.0/1e6/Math.Max(.1,sw.Elapsed.TotalSeconds);prog?.Invoke(mbps);return mbps;
 }
}
