using System.Text.Json;
namespace X9;
public sealed class Ctry{public string fa="",en="",continent="other";}
public static class G1{
 public static Dictionary<string,Ctry> Map=new();
 public static void Load(string json){try{Map=JsonSerializer.Deserialize<Dictionary<string,Ctry>>(json,new JsonSerializerOptions{PropertyNameCaseInsensitive=true})??new();}catch{}}
 public static string Fa(string cc)=>Map.TryGetValue(cc,out var c)?c.fa:cc;
 public static string Cont(string cc)=>Map.TryGetValue(cc,out var c)?c.continent:"other";
 public static void Detect(N1 n){
  if(n.c.Length==2)return;
  var s=n.n??"";
  for(int i=0;i+1<s.Length;i++){
   int a=char.ConvertToUtf32(s,i);
   if(a>=0x1F1E6&&a<=0x1F1FF&&i+2<s.Length){
    int b=char.ConvertToUtf32(s,i+2);
    if(b>=0x1F1E6&&b<=0x1F1FF){n.c=""+(char)('A'+a-0x1F1E6)+(char)('A'+b-0x1F1E6);return;}
   }
  }
  foreach(var kv in Map){
   if(s.Contains(kv.Value.fa)||s.Contains(kv.Value.en,StringComparison.OrdinalIgnoreCase)){n.c=kv.Key;return;}
  }
  var toks=System.Text.RegularExpressions.Regex.Split(s,@"[^A-Za-z]+").Where(x=>x.Length==2).Select(x=>x.ToUpperInvariant());
  foreach(var t in toks)if(Map.ContainsKey(t)&&t is not ("SS" or "WS" or "IP" or "ID")){n.c=t;return;}
  n.c="";
 }
}
