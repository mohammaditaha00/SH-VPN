using System.Text.Json;
using System.Text.RegularExpressions;
namespace X9;
public static class P2{
 public static List<N1> Any(string txt){
  var r=P1.Many(P1.Links(txt));
  if(r.Count>0)return r;
  try{if(txt.TrimStart().StartsWith("{"))return Json(txt);}catch{}
  try{if(txt.Contains("proxies:"))return Clash(txt);}catch{}
  try{if(txt.Contains("[Interface]"))return WgConf(txt);}catch{}
  return r;
 }
 static N1 Mk(string p,string h,int o,string name){var n=new N1{p=p,h=h,o=o,n=name,r=p+"://"+h+":"+o};n.i=U1.H(n.k+name);return n;}
 static List<N1> Json(string txt){
  var r=new List<N1>();using var d=JsonDocument.Parse(txt);var root=d.RootElement;
  JsonElement outs=default;bool has=false;
  if(root.TryGetProperty("outbounds",out outs))has=true;
  if(!has)return r;
  foreach(var o in outs.EnumerateArray()){
   try{
    string G(string k)=>o.TryGetProperty(k,out var v)?v.ToString():"";
    var type=G("type");if(type=="")type=G("protocol");
    var tag=G("tag");
    if(type is "selector" or "urltest" or "direct" or "freedom" or "block" or "dns")continue;
    string host=G("server");int port=int.TryParse(G("server_port"),out var pp)?pp:0;
    var n=Mk(type switch{"shadowsocks"=>"ss",_=>type},host,port,tag);
    n.q["id"]=G("uuid");n.q["pw"]=G("password");n.q["method"]=G("method");n.q["flow"]=G("flow");
    if(o.TryGetProperty("tls",out var tls)&&tls.ValueKind==JsonValueKind.Object){
     n.q["security"]="tls";n.q["sni"]=tls.TryGetProperty("server_name",out var sn)?sn.ToString():"";
     if(tls.TryGetProperty("reality",out var re)&&re.ValueKind==JsonValueKind.Object){
      n.q["security"]="reality";n.q["pbk"]=re.TryGetProperty("public_key",out var pk)?pk.ToString():"";
      n.q["sid"]=re.TryGetProperty("short_id",out var si)?si.ToString():"";}
    }
    if(o.TryGetProperty("transport",out var tr)&&tr.ValueKind==JsonValueKind.Object){
     n.q["net"]=tr.TryGetProperty("type",out var tt)?tt.ToString():"tcp";
     n.q["path"]=tr.TryGetProperty("path",out var pa)?pa.ToString():"";}
    // Xray style
    if(o.TryGetProperty("settings",out var st)&&st.ValueKind==JsonValueKind.Object){
     if(st.TryGetProperty("vnext",out var vn)&&vn.GetArrayLength()>0){
      var v=vn[0];n.h=v.GetProperty("address").ToString();n.o=v.GetProperty("port").GetInt32();
      var u=v.GetProperty("users")[0];n.q["id"]=u.TryGetProperty("id",out var id)?id.ToString():"";
      n.q["flow"]=u.TryGetProperty("flow",out var fl)?fl.ToString():"";}
     if(st.TryGetProperty("servers",out var sv)&&sv.GetArrayLength()>0){
      var v=sv[0];n.h=v.GetProperty("address").ToString();n.o=v.GetProperty("port").GetInt32();
      n.q["pw"]=v.TryGetProperty("password",out var pw)?pw.ToString():"";
      n.q["method"]=v.TryGetProperty("method",out var me)?me.ToString():"";}
    }
    if(o.TryGetProperty("streamSettings",out var ss)&&ss.ValueKind==JsonValueKind.Object){
     n.q["net"]=ss.TryGetProperty("network",out var nw)?nw.ToString():"tcp";
     n.q["security"]=ss.TryGetProperty("security",out var se)?se.ToString():"";
     if(ss.TryGetProperty("realitySettings",out var rs)){
      n.q["pbk"]=rs.TryGetProperty("publicKey",out var pk)?pk.ToString():"";
      n.q["sid"]=rs.TryGetProperty("shortId",out var si)?si.ToString():"";
      n.q["sni"]=rs.TryGetProperty("serverName",out var sn)?sn.ToString():"";}}
    if(n.h.Length>0&&n.o>0){n.i=U1.H(n.k+tag);r.Add(n);}
   }catch{}
  }
  return r;
 }
 static List<N1> Clash(string txt){
  var r=new List<N1>();var blocks=Regex.Split(txt,@"(?m)^\s*-\s+name:");
  foreach(var b in blocks.Skip(1)){
   try{
    string F(string k){var m=Regex.Match(b,@"(?m)^\s*"+k+@":\s*""?([^""\n]+)""?");return m.Success?m.Groups[1].Value.Trim():"";}
    var name=b.Split('\n')[0].Trim().Trim('"');
    var type=F("type");var n=Mk(type=="socks5"?"socks":type,F("server"),int.Parse(F("port")),name);
    n.q["id"]=F("uuid");n.q["pw"]=F("password");n.q["method"]=F("cipher");n.q["sni"]=F("servername")!=""?F("servername"):F("sni");
    n.q["net"]=F("network");n.q["flow"]=F("flow");
    if(F("tls")=="true")n.q["security"]="tls";
    var pbk=Regex.Match(b,@"public-key:\s*""?([^""\n]+)");if(pbk.Success){n.q["security"]="reality";n.q["pbk"]=pbk.Groups[1].Value.Trim();}
    var sid=Regex.Match(b,@"short-id:\s*""?([^""\n]+)");if(sid.Success)n.q["sid"]=sid.Groups[1].Value.Trim();
    n.q["privatekey"]=F("private-key");n.q["publickey"]=F("public-key");
    if(n.h.Length>0&&n.o>0)r.Add(n);
   }catch{}
  }
  return r;
 }
 static List<N1> WgConf(string txt){
  string F(string k){var m=Regex.Match(txt,@"(?mi)^"+k+@"\s*=\s*(.+)$");return m.Success?m.Groups[1].Value.Trim():"";}
  var ep=F("Endpoint").Split(':');if(ep.Length<2)return new();
  var n=Mk("wireguard",ep[0],int.Parse(ep[1]),"WireGuard");
  n.q["privatekey"]=F("PrivateKey");n.q["publickey"]=F("PublicKey");n.q["presharedkey"]=F("PresharedKey");
  n.q["address"]=F("Address");return new(){n};
 }
}
