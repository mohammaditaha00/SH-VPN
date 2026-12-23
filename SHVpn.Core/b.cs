using System.Text;
using System.Text.Json.Nodes;
namespace X9;
public static class C1{
 static string G(N1 n,string k,string d="")=>n.q.TryGetValue(k,out var v)&&v!=""?v:d;
 static bool B(N1 n,string k)=>G(n,k) is "1" or "true" or "True";
 static string Y(string s)=>"\""+s.Replace("\\","\\\\").Replace("\"","\\\"")+"\"";
 static readonly string[] Ciphers={"aes-128-gcm","aes-192-gcm","aes-256-gcm","chacha20-ietf-poly1305","chacha20-poly1305","xchacha20-ietf-poly1305","2022-blake3-aes-128-gcm","2022-blake3-aes-256-gcm","none"};
 public static bool MihomoOk(N1 n){
  if(n.p=="ss")return Ciphers.Contains(G(n,"method","aes-256-gcm").ToLowerInvariant());
  if(n.p=="wireguard")return G(n,"privatekey").Length>20&&G(n,"publickey").Length>20;
  if(n.p is "vless" or "vmess" or "tuic")return Guid.TryParse(G(n,"id"),out _);
  return n.p is "trojan" or "hysteria2" or "hysteria" or "socks" or "http";
 }
 public static string MihomoProxy(N1 n,string nm){
  var s=new StringBuilder();void A(string k,string v){if(!string.IsNullOrEmpty(v))s.Append($"    {k}: {v}\n");}
  s.Append($"  - name: {Y(nm)}\n    type: {(n.p=="socks"?"socks5":n.p)}\n    server: {Y(n.h)}\n    port: {n.o}\n");
  switch(n.p){
   case "ss":A("cipher",Y(G(n,"method","aes-256-gcm").Replace("chacha20-poly1305","chacha20-ietf-poly1305").Replace("xchacha20-poly1305","xchacha20-ietf-poly1305")));A("password",Y(G(n,"pw")));A("udp","true");break;
   case "vmess":case "vless":
    A("uuid",Y(G(n,"id")));if(n.p=="vmess"){A("alterId",G(n,"aid","0"));A("cipher",Y(G(n,"scy","auto")));}
    var net=G(n,"net",G(n,"type","tcp"));if(net=="")net="tcp";A("network",Y(net));
    var sec=G(n,"security",G(n,"tls"));A("tls",sec is "tls" or "reality"?"true":"false");
    A("servername",Y(G(n,"sni",G(n,"host"))));A("client-fingerprint",Y(G(n,"fp","chrome")));A("flow",Y(G(n,"flow")));
    if(sec=="reality"){s.Append($"    reality-opts:\n      public-key: {Y(G(n,"pbk"))}\n      short-id: {Y(G(n,"sid"))}\n");}
    if(net=="ws")s.Append($"    ws-opts:\n      path: {Y(G(n,"path","/"))}\n      headers:\n        Host: {Y(G(n,"host",G(n,"sni")))}\n");
    if(net=="grpc")s.Append($"    grpc-opts:\n      grpc-service-name: {Y(G(n,"serviceName",G(n,"path")))}\n");
    if(net is "xhttp" or "splithttp")s.Append($"    xhttp-opts:\n      path: {Y(G(n,"path","/"))}\n      host: {Y(G(n,"host"))}\n");
    A("udp","true");break;
   case "trojan":A("password",Y(G(n,"pw")));A("sni",Y(G(n,"sni",G(n,"peer"))));A("skip-cert-verify",B(n,"allowInsecure")||B(n,"insecure")?"true":"false");
    var tn=G(n,"type","tcp");if(tn=="ws")s.Append($"    network: \"ws\"\n    ws-opts:\n      path: {Y(G(n,"path","/"))}\n      headers:\n        Host: {Y(G(n,"host"))}\n");
    A("udp","true");break;
   case "hysteria2":A("password",Y(G(n,"pw")));A("sni",Y(G(n,"sni")));A("skip-cert-verify",B(n,"insecure")?"true":"false");
    if(G(n,"obfs")!="")s.Append($"    obfs: {Y(G(n,"obfs"))}\n    obfs-password: {Y(G(n,"obfs-password"))}\n");
    A("up",Y(G(n,"up")));A("down",Y(G(n,"down")));break;
   case "hysteria":A("auth-str",Y(G(n,"pw")));A("sni",Y(G(n,"peer",G(n,"sni"))));A("skip-cert-verify","true");A("up",Y(G(n,"upmbps")));A("down",Y(G(n,"downmbps")));break;
   case "tuic":A("uuid",Y(G(n,"id")));A("password",Y(G(n,"pw")));A("sni",Y(G(n,"sni")));A("congestion-controller",Y(G(n,"congestion_control","bbr")));
    A("udp-relay-mode",Y(G(n,"udp_relay_mode","native")));A("skip-cert-verify",B(n,"allow_insecure")||B(n,"insecure")?"true":"false");
    if(G(n,"alpn")!="")s.Append($"    alpn: [{string.Join(",",G(n,"alpn").Split(',').Select(Y))}]\n");break;
   case "wireguard":A("private-key",Y(G(n,"privatekey")));A("public-key",Y(G(n,"publickey")));A("pre-shared-key",Y(G(n,"presharedkey")));
    var addr=G(n,"address","172.16.0.2/32").Split(',')[0];A("ip",Y(addr.Split('/')[0]));A("udp","true");A("mtu",G(n,"mtu"));
    if(G(n,"reserved")!="")s.Append($"    reserved: [{G(n,"reserved")}]\n");break;
   case "socks":case "http":A("username",Y(G(n,"id",G(n,"pw").Contains(':')?G(n,"pw").Split(':')[0]:"")));A("password",Y(G(n,"pw").Contains(':')?G(n,"pw").Split(':',2)[1]:G(n,"pw")));break;
   case "masque":A("private-key",Y(G(n,"pw")));A("public-key",Y(G(n,"publickey")));A("sni",Y(G(n,"sni")));A("udp","true");break;
  }
  return s.ToString();
 }
 public static string Mihomo(List<N1> ns,int port,int api,string secret,string sel,bool tun,bool ipv6,string dns){
  var s=new StringBuilder();
  s.Append($"mixed-port: {port}\nallow-lan: false\nmode: rule\nlog-level: warning\nipv6: {(ipv6?"true":"false")}\nexternal-controller: 127.0.0.1:{api}\nsecret: {Y(secret)}\ngeodata-mode: false\ngeo-auto-update: false\n");
  if(tun)s.Append("tun:\n  enable: true\n  stack: system\n  auto-route: true\n  auto-detect-interface: true\n  dns-hijack: [any:53]\n");
  var dn=dns=="cloudflare"?"1.1.1.1":dns=="google"?"8.8.8.8":"223.5.5.5";
  s.Append($"dns:\n  enable: true\n  listen: 127.0.0.1:{port+53}\n  enhanced-mode: fake-ip\n  fake-ip-range: 198.18.0.1/16\n  nameserver: [{dn}, 8.8.8.8]\n  fallback-filter:\n    geoip: false\nproxies:\n");
  for(int i=0;i<ns.Count;i++)s.Append(MihomoProxy(ns[i],"n"+i));
  s.Append("proxy-groups:\n  - name: SEL\n    type: select\n    proxies: [");
  s.Append(string.Join(",",ns.Select((_,i)=>"n"+i)));s.Append("]\nrules:\n  - DOMAIN-SUFFIX,ir,DIRECT\n  - MATCH,SEL\n");
  return s.ToString();
 }
 static JsonObject Tls(N1 n,bool force=false){
  var sec=G(n,"security",G(n,"tls"));if(!force&&sec is not ("tls" or "reality"))return null;
  var t=new JsonObject{["enabled"]=true,["server_name"]=G(n,"sni",G(n,"host",n.h)),["insecure"]=B(n,"insecure")||B(n,"allowInsecure")||B(n,"allow_insecure")};
  if(G(n,"fp")!="")t["utls"]=new JsonObject{["enabled"]=true,["fingerprint"]=G(n,"fp")};
  if(sec=="reality")t["reality"]=new JsonObject{["enabled"]=true,["public_key"]=G(n,"pbk"),["short_id"]=G(n,"sid")};
  if(G(n,"alpn")!="")t["alpn"]=new JsonArray(G(n,"alpn").Split(',').Select(x=>(JsonNode)x).ToArray());
  return t;
 }
 static JsonObject Tr(N1 n){
  var net=G(n,"net",G(n,"type","tcp"));
  return net switch{
   "ws"=>new JsonObject{["type"]="ws",["path"]=G(n,"path","/"),["headers"]=new JsonObject{["Host"]=G(n,"host",G(n,"sni"))}},
   "grpc"=>new JsonObject{["type"]="grpc",["service_name"]=G(n,"serviceName",G(n,"path"))},
   "http"=>new JsonObject{["type"]="http",["path"]=G(n,"path","/"),["host"]=new JsonArray(G(n,"host"))},
   _=>null};
 }
 public static JsonObject Sing(N1 n,string tag){
  var o=new JsonObject{["tag"]=tag,["server"]=n.h,["server_port"]=n.o};
  switch(n.p){
   case "ss":o["type"]="shadowsocks";o["method"]=G(n,"method","aes-256-gcm");o["password"]=G(n,"pw");break;
   case "vmess":o["type"]="vmess";o["uuid"]=G(n,"id");o["alter_id"]=int.TryParse(G(n,"aid","0"),out var ai)?ai:0;o["security"]=G(n,"scy","auto");break;
   case "vless":o["type"]="vless";o["uuid"]=G(n,"id");if(G(n,"flow")!="")o["flow"]=G(n,"flow");break;
   case "trojan":o["type"]="trojan";o["password"]=G(n,"pw");break;
   case "hysteria2":o["type"]="hysteria2";o["password"]=G(n,"pw");
    if(G(n,"obfs")!="")o["obfs"]=new JsonObject{["type"]=G(n,"obfs"),["password"]=G(n,"obfs-password")};break;
   case "tuic":o["type"]="tuic";o["uuid"]=G(n,"id");o["password"]=G(n,"pw");o["congestion_control"]=G(n,"congestion_control","bbr");break;
   case "wireguard":o["type"]="wireguard";o["private_key"]=G(n,"privatekey");o["peer_public_key"]=G(n,"publickey");
    if(G(n,"presharedkey")!="")o["pre_shared_key"]=G(n,"presharedkey");
    o["local_address"]=new JsonArray(G(n,"address","172.16.0.2/32").Split(',').Select(x=>(JsonNode)x.Trim()).ToArray());
    if(G(n,"reserved")!="")o["reserved"]=new JsonArray(G(n,"reserved").Split(',').Select(x=>(JsonNode)int.Parse(x.Trim())).ToArray());break;
   case "socks":o["type"]="socks";o["version"]="5";break;
   case "http":o["type"]="http";break;
   default:return null;
  }
  var tls=Tls(n,n.p is "trojan" or "hysteria2" or "tuic");if(tls!=null)o["tls"]=tls;
  var tr=Tr(n);if(tr!=null&&(n.p is "vmess" or "vless" or "trojan"))o["transport"]=tr;
  return o;
 }
 public static string SingBox(List<N1> ns,int port,int api,string secret,bool ipv6){
  var outs=new JsonArray();var tags=new JsonArray();
  for(int i=0;i<ns.Count;i++){var o=Sing(ns[i],"n"+i);if(o!=null){outs.Add(o);tags.Add("n"+i);}}
  outs.Add(new JsonObject{["type"]="selector",["tag"]="SEL",["outbounds"]=tags,["default"]=tags.Count>0?tags[0].GetValue<string>():null});
  outs.Add(new JsonObject{["type"]="direct",["tag"]="direct"});
  var root=new JsonObject{
   ["log"]=new JsonObject{["level"]="warn"},
   ["dns"]=new JsonObject{["servers"]=new JsonArray(new JsonObject{["tag"]="dns",["address"]="1.1.1.1",["detour"]="SEL"}),["final"]="dns"},
   ["inbounds"]=new JsonArray(new JsonObject{["type"]="mixed",["tag"]="in",["listen"]="127.0.0.1",["listen_port"]=port}),
   ["outbounds"]=outs,
   ["route"]=new JsonObject{["final"]="SEL",["auto_detect_interface"]=true},
   ["experimental"]=new JsonObject{["clash_api"]=new JsonObject{["external_controller"]=$"127.0.0.1:{api}",["secret"]=secret}}
  };
  return root.ToJsonString();
 }
 public static string Xray(N1 n,int port){
  JsonObject ob;var sec=G(n,"security",G(n,"tls"));var net=G(n,"net",G(n,"type","tcp"));if(net=="")net="tcp";
  var stream=new JsonObject{["network"]=net=="xhttp"?"xhttp":net,["security"]=sec==""?"none":sec};
  if(sec=="reality")stream["realitySettings"]=new JsonObject{["serverName"]=G(n,"sni"),["fingerprint"]=G(n,"fp","chrome"),["publicKey"]=G(n,"pbk"),["shortId"]=G(n,"sid")};
  else if(sec=="tls")stream["tlsSettings"]=new JsonObject{["serverName"]=G(n,"sni",G(n,"host")),["fingerprint"]=G(n,"fp","chrome"),["allowInsecure"]=B(n,"insecure")||B(n,"allowInsecure")};
  if(net=="ws")stream["wsSettings"]=new JsonObject{["path"]=G(n,"path","/"),["headers"]=new JsonObject{["Host"]=G(n,"host",G(n,"sni"))}};
  if(net=="grpc")stream["grpcSettings"]=new JsonObject{["serviceName"]=G(n,"serviceName",G(n,"path"))};
  if(net is "xhttp" or "splithttp")stream["xhttpSettings"]=new JsonObject{["path"]=G(n,"path","/"),["host"]=G(n,"host")};
  switch(n.p){
   case "vless":ob=new JsonObject{["protocol"]="vless",["settings"]=new JsonObject{["vnext"]=new JsonArray(new JsonObject{["address"]=n.h,["port"]=n.o,["users"]=new JsonArray(new JsonObject{["id"]=G(n,"id"),["encryption"]="none",["flow"]=G(n,"flow")})})},["streamSettings"]=stream};break;
   case "vmess":ob=new JsonObject{["protocol"]="vmess",["settings"]=new JsonObject{["vnext"]=new JsonArray(new JsonObject{["address"]=n.h,["port"]=n.o,["users"]=new JsonArray(new JsonObject{["id"]=G(n,"id"),["alterId"]=0,["security"]=G(n,"scy","auto")})})},["streamSettings"]=stream};break;
   case "trojan":ob=new JsonObject{["protocol"]="trojan",["settings"]=new JsonObject{["servers"]=new JsonArray(new JsonObject{["address"]=n.h,["port"]=n.o,["password"]=G(n,"pw")})},["streamSettings"]=stream};break;
   case "ss":ob=new JsonObject{["protocol"]="shadowsocks",["settings"]=new JsonObject{["servers"]=new JsonArray(new JsonObject{["address"]=n.h,["port"]=n.o,["method"]=G(n,"method","aes-256-gcm"),["password"]=G(n,"pw")})}};break;
   case "wireguard":ob=new JsonObject{["protocol"]="wireguard",["settings"]=new JsonObject{["secretKey"]=G(n,"privatekey"),["address"]=new JsonArray(G(n,"address","172.16.0.2/32").Split(',').Select(x=>(JsonNode)x.Trim()).ToArray()),["peers"]=new JsonArray(new JsonObject{["publicKey"]=G(n,"publickey"),["endpoint"]=$"{n.h}:{n.o}",["allowedIPs"]=new JsonArray("0.0.0.0/0","::/0")})}};break;
   default:return null;
  }
  var root=new JsonObject{["log"]=new JsonObject{["loglevel"]="warning"},
   ["inbounds"]=new JsonArray(new JsonObject{["listen"]="127.0.0.1",["port"]=port,["protocol"]="mixed",["settings"]=new JsonObject{["udp"]=true}}),
   ["outbounds"]=new JsonArray(ob,new JsonObject{["protocol"]="freedom",["tag"]="direct"}),
   ["routing"]=new JsonObject{["domainStrategy"]="IPIfNonMatch",["rules"]=new JsonArray(new JsonObject{["type"]="field",["ip"]=new JsonArray("geoip:ir"),["outboundTag"]="direct"})}};
  return root.ToJsonString();
 }
}
