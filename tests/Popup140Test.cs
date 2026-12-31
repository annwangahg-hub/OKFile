using System;
using System.IO;
using System.Reflection;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Threading;
class Popup140Test {
 [STAThread] static int Main(string[] args){
 var t=Assembly.LoadFrom("OKFile.exe").GetType("OKFile");
 var flags=BindingFlags.NonPublic|BindingFlags.Instance|BindingFlags.Static;
 var app=FormatterServices.GetUninitializedObject(t);
 GC.SuppressFinalize(app);
 var root=Directory.CreateDirectory(Path.Combine(Path.GetTempPath(),"popup-"+Guid.NewGuid().ToString("N"))).FullName;
 try{
 Action<string,object> set=(k,v)=>t.GetField(k,flags).SetValue(app,v);
 var pending=new HashSet<string>(StringComparer.OrdinalIgnoreCase);
 var early=new Dictionary<string,string>(StringComparer.OrdinalIgnoreCase);
 set("home",root);set("pending713",pending);set("early713",early);set("rules","");
 int failed=0;
 foreach(var name in new[]{"Local State","LOCAL STATE","Local State.wav","LICENSE","test.tmp"}){
 var path=Path.Combine(root,name);
 File.WriteAllText(path,"sample");
 set("notifyZip",true);
 t.GetMethod("Early713",flags).Invoke(app,new object[]{root,path,0});
 bool queued=pending.Contains(path);
 set("notifyZip",false);
 bool expected=name=="Local State.wav"||name=="LICENSE";
 Console.WriteLine((queued==expected?"PASS ":"FAIL ")+name+" queued="+queued);
 if(queued!=expected)failed++;
 Thread.Sleep(450);
 if(!File.Exists(path)||File.ReadAllText(path)!="sample")throw new Exception("file modified");
 }
 var mapped=Directory.CreateDirectory(Path.Combine(root,"custom")).FullName;
 File.WriteAllText(Path.Combine(root,"downloadOrigins713.txt"),mapped+"\t企业微信");
 var wx=Path.Combine(mapped,"example.zip");
 File.WriteAllText(wx,"dummy");
 set("notifyZip",true);
 t.GetMethod("Early713",flags).Invoke(app,new object[]{mapped,wx,0});
 if(pending.Contains(wx)||early.ContainsKey(wx))throw new Exception("unexpected WeCom fast path");
 Console.WriteLine("PASS WeCom bypasses early queue");
 set("notifyZip",false);
 if(args.Length==0){
 string p=Path.Combine(root,"Local State");
 t.GetMethod("Notice6",flags).Invoke(app,new object[]{p,"",null});
 t.GetMethod("Card713",flags).Invoke(app,new object[]{p,"",null,true});
 if(File.Exists(Path.Combine(root,"downloads6.txt"))||early.Count!=0)throw new Exception("unexpected history");
 Console.WriteLine("PASS no download log or popup construction");
 }
 return failed;
 }finally{Directory.Delete(root,true);}
 }
}
