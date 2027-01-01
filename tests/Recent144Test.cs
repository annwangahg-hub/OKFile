using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using System.Collections;
class Recent144Test {
 static Type app=Assembly.LoadFrom("OKFile.exe").GetType("OKFile");
 static BindingFlags flags=BindingFlags.Static|BindingFlags.NonPublic;
 static object Invoke(object obj,string name,params object[] args){
 try{return (obj==null?app.GetMethod(name,flags):obj.GetType().GetMethod(name)).Invoke(obj,args);}
 catch(TargetInvocationException e){throw e.InnerException;}}
 static object Field(object obj,string name){return obj.GetType().GetField(name).GetValue(obj);}
 static object New(string name,params object[] args){return Activator.CreateInstance(app.GetNestedType(name,BindingFlags.NonPublic),BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.Instance,null,args,null);}
 static void Check(bool ok,string label){if(!ok)throw new Exception(label);Console.WriteLine("PASS "+label);}
 static object[] Values(object i,string name){return ((IEnumerable)(name=="Sorted"?Invoke(i,name):Field(i,name))).Cast<object>().ToArray();}
 static bool Has(object index,string path,bool found){return Values(index,"snapshot").Any(r=>(string)Field(r,"path")==path&&(bool)Field(r,"found")==found);}
 static void Wait(Func<bool> ready,string label){for(int i=0;i<110;i++){if(ready()){Check(true,label);return;}Thread.Sleep(100);}throw new Exception(label);}
 static string Write(string dir,string name){var path=Path.GetFullPath(Path.Combine(dir,name));Directory.CreateDirectory(Path.GetDirectoryName(path));File.WriteAllText(path,"x");return path;}
 static int Main(){
 var root=Directory.CreateDirectory(Path.GetFullPath("recent-test-"+Guid.NewGuid().ToString("N"))).FullName;
 var a=Path.Combine(root,"A");var b=Path.Combine(root,"B");var home=Directory.CreateDirectory(Path.Combine(root,"settings")).FullName;
 app.GetField("home",flags).SetValue(null,home);
 try{
 var html=Write(a,"自建/很深/中文 页面.HTML");var wav=Write(b,"导出/音效.wav");
 foreach(var name in new[]{"Local State","a.crdownload",".test","~temp","z.tmp","cache/a.html","Windows/setup.txt","AppData/file.wav","node_modules/a.js","desktop.ini","log.log","Thumbs.db","abc.part","Program Files/UI.html"})Write(a,name);
 var scope=new[]{a,b};var now=DateTime.UtcNow;
 Func<object> create=()=>New("RecentIndex144",scope,DateTime.UtcNow,CancellationToken.None);
 var ix=create();Invoke(ix,"Reconcile",false);
 var rows=Values(ix,"Sorted");
 Check(rows.Length==2,"two roots and noise exclusion");
 Check(rows.Any(x=>(string)Field(x,"path")==html),"nested HTML backfill");
 Check(rows.Any(x=>(string)Field(x,"path")==wav),"WAV export");
 foreach(var k in new[]{"a.htm|HTML","a.html.txt|文档","a.WAV|音频","project.RPP|REAPER","a.zip|压缩包","a.MP4|视频","a.webp|图片","x.xyz|其他"}){
 var z=k.Split('|');Check((string)Invoke(null,"Kind144",z[0])==z[1],k);}
 var entry=rows.Single(r=>(string)Field(r,"path")==html);
 Check((bool)Invoke(null,"Match144",entry,"中文","HTML",now.AddDays(-1)),"search filename");
 Check(!(bool)Invoke(null,"Match144",entry,"","音频",now.AddDays(-1)),"type exclusion");
 Check((DateTime)Invoke(null,"Since144",now,1)==now.AddMinutes(-10),"10 min");
 Check((DateTime)Invoke(null,"Since144",now,2)==now.AddHours(-1),"1 hour");
 foreach(int p in new[]{0,3,4})Check(((DateTime)Invoke(null,"Since144",now,p)).ToLocalTime()==now.ToLocalTime().Date.AddDays(p==0?-29:p==3?0:-6),"day "+p);
 Check((bool)Invoke(null,"Hidden144",FileAttributes.Offline)&&(bool)Invoke(null,"Hidden144",FileAttributes.ReparsePoint),"skip placeholders");
 Invoke(ix,"Reconcile",false);Check((int)Field(ix,"reads")==0,"unchanged directories skipped");
 string[] lines=rows.Select(r=>(string)Invoke(r,"Line")).ToArray();
 var stamps=((IDictionary)Field(ix,"stamps"));var catalog=stamps.Keys.Cast<string>().Select(x=>stamps[x]+"\t"+x).ToArray();
 File.Delete(wav);var off=Write(b,"导出/关机后.rpp");
 Directory.SetLastWriteTimeUtc(Path.GetDirectoryName(off),now.AddSeconds(-5));
 var second=create();Invoke(second,"Load",(object)lines);Invoke(second,"LoadDirs",(object)catalog);Invoke(second,"Reconcile",false);
 Check(Values(second,"Sorted").Any(x=>(string)Field(x,"path")==off),"offline additions");
 Check(Values(second,"Sorted").Any(x=>(string)Field(x,"path")==wav&&!(bool)Field(x,"found")),"missing history");
 Check((int)Field(second,"reads")==1,"only changed directory");
 using(File.Open(html,FileMode.Open,FileAccess.ReadWrite,FileShare.None))Check((bool)Invoke(second,"Change",html),"no content read");
 var cancelled=New("RecentIndex144",scope,now,new CancellationToken(true));
 try{Invoke(cancelled,"Reconcile",false);throw new Exception("cancel");}catch(OperationCanceledException){Check(true,"cancel");}
 for(int run=0;run<2;run++){
 var feed=New("RecentFeed144");var task=Task.Run(()=>Invoke(feed,"RunWith",new Func<string[]>(()=>scope)));
 try{
 Wait(()=>Has(feed,html,true)&&File.Exists(Path.Combine(home,"recentFoldersIndex144.txt")),"feed startup "+run);
 var newFile=Write(a,"new"+run+".html");
 Wait(()=>Has(feed,newFile,true),"live created "+run);
 var target=newFile+".wav";File.Move(newFile,target);
 Wait(()=>Has(feed,newFile,false)&&Has(feed,target,true),"live renamed "+run);
 File.Delete(target);Wait(()=>Has(feed,target,false),"live deletion "+run);
 var extract=Write(root,"staging/nested/x.htm");
 var dest=Path.Combine(b,"unpacked"+run);
 Directory.Move(Path.GetDirectoryName(Path.GetDirectoryName(extract)),dest);
 Wait(()=>Has(feed,Path.Combine(dest,"nested","x.htm"),true),"unpacked folder "+run);
 if(run==1){
 Check(Has(feed,Path.Combine(a,"new0.html"),false),"persistent history");
 scope=new[]{a};Invoke(feed,"Refresh");
 Wait(()=>Has(feed,off,false),"detach disk retains record");
 var reconnected=Write(b,"新增盘.html");
 scope=new[]{a,b};Invoke(feed,"Refresh");
 Wait(()=>Has(feed,reconnected,true)&&Has(feed,off,true),"attach disk and rescan");
 Invoke(feed,"Request");
 Wait(()=>Has(feed,reconnected,true)&&Has(feed,off,true),"visible during rebuild");
 }
 }finally{Invoke(feed,"Close");task.Wait();}
 }
 return 0;
 }finally{Directory.Delete(root,true);}
 }
}
