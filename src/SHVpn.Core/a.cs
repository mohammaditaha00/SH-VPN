using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
namespace X9;
public sealed class N1{public string i="",p="",h="",r="",n="",c="",t="";public int o;public Dictionary<string,string>q=new(StringComparer.OrdinalIgnoreCase);public int?g;public double j;public bool f;public int w;public string k=>p+"|"+h+"|"+o+"|"+(q.TryGetValue("id",out var x)?x:q.TryGetValue("pw",out var y)?y:U1.H(r));}
public static class U1{
 public static string B64(string s){s=s.Trim().Replace('-','+').Replace('_','/');while(s.Length%4!=0)s+="=";return Encoding.UTF8.GetString(Convert.FromBase64String(s));}
 public static bool TryB64(string s,out string o){o="";try{if(s.Length<8)return false;o=B64(s);return o.Length>0;}catch{return false;}}
 public static Dictionary<string,string> Q(string s){var d=new Dictionary<string,string>(StringComparer.OrdinalIgnoreCase);if(string.IsNullOrEmpty(s))return d;foreach(var a in s.TrimStart('?').Split('&')){var b=a.Split('=',2);if(b.Length>0)d[Uri.UnescapeDataString(b[0])]=b.Length>1?Uri.UnescapeDataString(b[1].Replace("+"," ")):"";}return d;}
 public static string H(string s)=>Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(s)))[..16].ToLowerInvariant();
 public static string J(object o)=>JsonSerializer.Serialize(o);
}
public static class P1{
 static readonly string[] Sc={"vless","vmess","trojan","ss","shadowsocks","hysteria2","hy2","hysteria","tuic","wireguard","wg","socks","socks5","http","https","masque","aether","naive","brook","juicity","anytls"};
 public static List<string> Links(string txt){
  var r=new List<string>();if(string.IsNullOrWhiteSpace(txt))return r;
  var t=txt.Trim().Trim('﻿');
  if(!t.Contains("://")&&U1.TryB64(t.Replace("\n","").Replace("\r",""),out var d)&&d.Contains("://"))t=d;
  foreach(var raw in t.Split(new[]{'\n','\r'},StringSplitOptions.RemoveEmptyEntries)){
   var l=raw.Trim().Trim('"',',','\'');if(l.StartsWith("//")||l.StartsWith("#"))continue;
   var m=System.Text.RegularExpressions.Regex.Match(l,@"(vless|vmess|trojan|ss|shadowsocks|hysteria2|hy2|hysteria|tuic|wireguard|wg|socks5?|https?|masque|aether|naive|anytls)://\S+");
   if(m.Success)r.Add(m.Value.TrimEnd('"',',',')',']'));
  }
  return r;
 }
 public static N1 Parse(string l){
  try{
   var ix=l.IndexOf("://");if(ix<1)return null;var sc=l[..ix].ToLowerInvariant();var rest=l[(ix+3)..];
   var name="";var hi=rest.IndexOf('#');if(hi>=0){name=Uri.UnescapeDataString(rest[(hi+1)..]);rest=rest[..hi];}
   var n=new N1{r=l,n=name,p=sc switch{"hy2"=>"hysteria2","shadowsocks"=>"ss","wg"=>"wireguard","socks5"=>"socks",_=>sc}};
   if(sc=="vmess"){
    if(!U1.TryB64(rest,out var js))return null;using var doc=JsonDocument.Parse(js);var e=doc.RootElement;
    string G(string k)=>e.TryGetProperty(k,out var v)?v.ToString():"";
    n.h=G("add");n.o=int.Parse(G("port"));n.n=G("ps");n.q["id"]=G("id");n.q["aid"]=G("aid");n.q["net"]=G("net");n.q["type"]=G("type");n.q["host"]=G("host");n.q["path"]=G("path");n.q["tls"]=G("tls");n.q["sni"]=G("sni");n.q["scy"]=G("scy");n.q["alpn"]=G("alpn");n.q["fp"]=G("fp");
   }else if(sc=="aether"){
    n.q=U1.Q(rest.TrimStart('?'));n.h="aether";n.o=443;
    var cc=n.q.TryGetValue("nat64",out var a)?a:n.q.TryGetValue("handshake_via",out var b)?b:"";
    if(cc.Length==2)n.c=cc.ToUpperInvariant();
   }else{
    string query="";var qi=rest.IndexOf('?');if(qi>=0){query=rest[(qi+1)..];rest=rest[..qi];}
    n.q=U1.Q(query);
    var at=rest.LastIndexOf('@');string user="",hp=rest;
    if(at>=0){user=Uri.UnescapeDataString(rest[..at]);hp=rest[(at+1)..];}
    if(sc=="ss"&&at<0){if(!U1.TryB64(rest,out var d))return null;var a2=d.LastIndexOf('@');if(a2<0)return null;user=d[..a2];hp=d[(a2+1)..];}
    if(sc=="ss"&&at>=0&&!user.Contains(':')&&U1.TryB64(user,out var du))user=du;
    var ci=hp.LastIndexOf(':');if(ci<1)return null;
    n.h=hp[..ci].Trim('[',']');if(!int.TryParse(hp[(ci+1)..].Split('/')[0],out n.o))return null;
    if(sc=="ss"){var c=user.Split(':',2);if(c.Length<2)return null;n.q["method"]=c[0];n.q["pw"]=c[1];}
    else if(sc=="tuic"){var c=user.Split(':',2);n.q["id"]=c[0];n.q["pw"]=c.Length>1?c[1]:"";}
    else if(sc is "vless" or "vmess"){n.q["id"]=user;}
    else if(sc=="wireguard"){n.q["privatekey"]=user;}
    else n.q["pw"]=user;
   }
   if(n.o<1||n.o>65535||string.IsNullOrWhiteSpace(n.h))return null;
   n.i=U1.H(n.k+"|"+n.r.Length);return n;
  }catch{return null;}
 }
 public static List<N1> Many(IEnumerable<string> links){
  var seen=new HashSet<string>();var r=new List<N1>();
  foreach(var l in links){var n=Parse(l);if(n==null)continue;if(seen.Add(n.k))r.Add(n);}
  return r;
 }
}
