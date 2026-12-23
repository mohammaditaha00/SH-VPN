using System.Net;
using System.Net.Sockets;
namespace X9;
public static class F1{
 static readonly HttpClient H=new(new HttpClientHandler{AllowAutoRedirect=false,AutomaticDecompression=DecompressionMethods.All}){Timeout=TimeSpan.FromSeconds(12)};
 static bool BadHost(string h){
  if(h.Equals("localhost",StringComparison.OrdinalIgnoreCase)||h.EndsWith(".local"))return true;
  if(IPAddress.TryParse(h,out var ip)){
   var b=ip.GetAddressBytes();
   if(IPAddress.IsLoopback(ip))return true;
   if(b.Length==4&&(b[0]==10||b[0]==127||(b[0]==172&&b[1]>=16&&b[1]<=31)||(b[0]==192&&b[1]==168)||(b[0]==169&&b[1]==254)||b[0]==0))return true;
  }
  return false;
 }
 public static async Task<string> Get(string url,CancellationToken ct){
  for(int hop=0;hop<5;hop++){
   if(!Uri.TryCreate(url,UriKind.Absolute,out var u)||u.Scheme is not ("http" or "https")||BadHost(u.Host))return null;
   using var req=new HttpRequestMessage(HttpMethod.Get,u);
   req.Headers.UserAgent.ParseAdd("v2rayNG/1.8.5");
   using var res=await H.SendAsync(req,HttpCompletionOption.ResponseHeadersRead,ct);
   if((int)res.StatusCode is >=300 and <400&&res.Headers.Location!=null){url=new Uri(u,res.Headers.Location).ToString();continue;}
   if(!res.IsSuccessStatusCode)return null;
   await using var st=await res.Content.ReadAsStreamAsync(ct);
   using var ms=new MemoryStream();var buf=new byte[8192];int r;
   while((r=await st.ReadAsync(buf,ct))>0){if(ms.Length+r>6_000_000)return null;ms.Write(buf,0,r);}
   return System.Text.Encoding.UTF8.GetString(ms.ToArray());
  }
  return null;
 }
 public static async Task<List<N1>> All(IEnumerable<string> seeds,IProgress<string> pr,CancellationToken ct){
  var seen=new HashSet<string>(StringComparer.OrdinalIgnoreCase);var links=new List<string>();var extra=new List<N1>();
  var level=seeds.ToList();
  for(int depth=0;depth<3&&level.Count>0;depth++){
   var next=new List<string>();
   using var sem=new SemaphoreSlim(8);
   var tasks=level.Where(u=>seen.Add(u.Split('#')[0])).Select(async u=>{
    await sem.WaitAsync(ct);try{
     var txt=await Get(u,ct);if(txt==null)return;
     lock(links){
      extra.AddRange(P2.Any(txt));
      foreach(var l in P1.Links(txt)){
       var sc=l.Split("://")[0];
       if(sc is "http" or "https"){if(!seen.Contains(l.Split('#')[0]))next.Add(l);}
       else links.Add(l);
      }
     }
    }catch{}finally{sem.Release();}
   });
   await Task.WhenAll(tasks);
   pr?.Report($"depth{depth}:{links.Count}");
   level=next.Distinct().Take(40).ToList();
  }
  var nodes=P1.Many(links).Concat(extra).GroupBy(n=>n.k).Select(g=>g.First()).ToList();
  return nodes.Take(900).ToList();
 }
 public static async Task<int?> TcpPing(string host,int port,int timeout=2500){
  try{
   var sw=System.Diagnostics.Stopwatch.StartNew();
   using var c=new TcpClient();using var cts=new CancellationTokenSource(timeout);
   await c.ConnectAsync(host,port,cts.Token);sw.Stop();
   return (int)Math.Max(1,sw.ElapsedMilliseconds);
  }catch{return null;}
 }
}
