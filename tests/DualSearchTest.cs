using System;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
class DualSearchTest {
 static Type type=Assembly.LoadFrom("OKFile.exe").GetType("DualSearch");
 static object Plan(string word,bool scoped=false){return Activator.CreateInstance(type,word,scoped);}
 static object Get(object p,string n){return type.GetField(n).GetValue(p);}
 static void Check(bool b,string label){if(!b)throw new Exception(label);Console.WriteLine("PASS "+label);}
 static Task<string[]> Run(object p,Func<string,int,CancellationToken,Task<string[]>> provider,int page=0,CancellationToken ct=default(CancellationToken)){
 return (Task<string[]>)type.GetMethod("TryExternal").Invoke(p,new object[]{provider,page,ct});
 }
 static void Main(){
 foreach(string word in new[]{"李白","*.wav","ext:wav","path:Audio","size:>10mb","lb gj","李白攻击.wav",@"D:\音效","今天.wav","\"今天\"" }){
 var p=Plan(word);
 Check(!(bool)Get(p,"Local")&&!(bool)Get(p,"Strict")&&Run(p,(s,i,c)=>Task.FromResult(new[]{s})).Result[0]==word,word);
 }
 foreach(string word in new[]{"今天生成的 HTML","最近一小时新增的 WAV","昨天企微收到的压缩包","tag:战斗","name:攻击","大于500MB的视频","local:lb gj","李白 -草稿","最新版","REAPER 工程"}){
 Check(Run(Plan(word),(s,i,c)=>{throw new Exception();}).Result==null,word);
 }
 foreach(string word in new[]{"ev:*.wav","regex:foo","dm:today","folder:foo","a | b","!foo","file:abc","<a b>"}){
 var p=Plan(word);
 Check((bool)Get(p,"Strict")&&Run(p,(s,i,c)=>Task.FromResult(new string[0])).Result.Length==0,word);
 }
 Check((string)Get(Plan("EV: *.wav"),"Word")=="*.wav","prefix");
 Check((string)Get(Plan("local:lb gj"),"Word")=="lb gj","pinyin");
 Check((bool)Get(Plan("foo",true),"Local"),"scope");
 Check(Run(Plan("foo"),(s,i,c)=>Task.FromResult(new[]{i.ToString()}),3).Result[0]=="3000","offset");
 Check(Run(Plan("foo"),(s,i,c)=>Task.FromResult(new string[0]),1).Result.Length==0,"empty page");
 Check(Run(Plan("lb gj"),(s,i,c)=>Task.FromResult(new string[0])).Result==null,"no literal hit");
 Check(Run(Plan("foo"),(s,i,c)=>Task.FromResult<string[]>(null)).Result==null,"offline");
 Check(Run(Plan("foo"),(s,i,c)=>{throw new TimeoutException();}).Result==null,"timeout");
 var stop=new CancellationTokenSource();
 Check(Run(Plan("foo"),(s,i,c)=>{stop.Cancel();return Task.FromResult(new[]{"late"});},0,stop.Token).IsCanceled,"late reply");
 Check(Run(Plan("foo"),(s,i,c)=>{throw new Exception();},0,stop.Token).IsCanceled,"cancelled");
 }
}
