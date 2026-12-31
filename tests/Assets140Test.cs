using System.Collections.Generic;
using System;
using System.IO;
using System.Threading;
using System.Reflection;
class Assets140Test {
 static Type app;
 static BindingFlags flags=BindingFlags.NonPublic|BindingFlags.Static;
 static object Call(string name,params object[] args){
 try{return app.GetMethod(name,flags).Invoke(null,args);}catch(TargetInvocationException ex){throw ex.InnerException;}
 }
 static void Check(bool pass,string label){if(!pass)throw new Exception(label);Console.WriteLine("PASS "+label);}
 static void Reject(Action test,string label){try{test();}catch(IOException){Check(true,label);return;}throw new Exception(label);}
 [STAThread]static int Main(){
 app=Assembly.LoadFrom("OKFile.exe").GetType("OKFile");
 var root=Directory.CreateDirectory(Path.Combine(Path.GetTempPath(),"okfile-test-"+Guid.NewGuid().ToString("N"))).FullName;
 try{
 app.GetField("home",flags).SetValue(null,root);
 var wav=Path.Combine(root,"李白 语音_V1.wav");File.WriteAllText(wav,"a");
 var rules="企业微信|wav|语音|配音/中文\n*|wav|*|其他";
 var dir=(string)Call("Route140",root,rules,wav,"企业微信");
 Check(dir==Path.Combine(root,"配音","中文"),"first match");
 Check((string)Call("Route140",root,rules,wav,"浏览器")==Path.Combine(root,"其他"),"fallback");
 Check(Call("Route140",root,rules,"a.png","其他")==null,"unmatched");
 Reject(()=>Call("Child140",root,"../other"),"traversal");
 Reject(()=>Call("Child140",root,"C:/temp"),"absolute path");
 Call("Ensure140",root,dir,false);Check(!Directory.Exists(dir),"dry run");
 Call("Ensure140",root,dir,true);Check(Directory.Exists(dir),"nested layout");
 var dst=Path.Combine(dir,"voice.wav");
 var model=app.GetNestedType("Copy140",BindingFlags.NonPublic);
 var job=Activator.CreateInstance(model,true);
 model.GetField("src").SetValue(job,wav);model.GetField("dest").SetValue(job,dst);
 model.GetField("length").SetValue(job,1L);model.GetField("stamp").SetValue(job,File.GetLastWriteTimeUtc(wav));
 Call("CopyOne140",root,job);
 Check(File.Exists(wav)&&File.ReadAllText(dst)=="a","copy keeps original");
 Reject(()=>Call("CopyOne140",root,job),"no overwrite");
 File.AppendAllText(wav,"b");Reject(()=>Call("CopyOne140",root,job),"changed source");
 foreach(var name in new[]{"李白_V2修改.zip","李白_Final.zip","李白_V2.1.zip","李白v3.zip","李白 (2).zip"})
 Check((string)Call("Group140",name)=="李白.zip",name);
 Check((string)Call("Group140","脚步_012.wav")=="脚步_012.wav","take numbers");
 var project=Path.Combine(root,"Main.rpp");File.WriteAllText(project,"  FILE \""+Path.GetFileName(wav)+"\" 0\n");
 var other=Path.Combine(dir,"second.rpp");File.WriteAllText(other,"FILE \""+wav+"\"\n");
 var report=(string)Call("Refs140",new[]{root,dir},wav,CancellationToken.None);
 Check(report.Contains(project)&&report.Contains(other)&&report.Contains("引用 2"),"relative and absolute references");
 Reject(()=>Call("Guard100",new[]{root},new[]{wav},CancellationToken.None),"block referenced file");
 var history=System.Runtime.Serialization.FormatterServices.GetUninitializedObject(app);GC.SuppressFinalize(history);
 File.WriteAllText(Path.Combine(root,"history6.txt"),"2026-01-02 00:00:00\t移动\told.wav\t"+wav+"\t1");
 File.WriteAllText(Path.Combine(root,"usage140.txt"),"2026-01-01 00:00:00\t启动预览\told.wav");
 var timeline=(string)app.GetMethod("Timeline140",BindingFlags.Instance|BindingFlags.NonPublic).Invoke(history,new object[]{wav});
 Check(timeline.Contains("启动预览")&&timeline.Contains("移动"),"history across move");
 var issues=new List<string>();
 Action<string,Action> probe=(label,test)=>{try{test();}catch(Exception ex){Console.WriteLine("FAIL "+label+" "+ex.Message);issues.Add(label);}};
 File.Delete(other);
 foreach(var line in new[]{"FILE `李白 语音_V1.wav`","FILE\t\"李白 语音_V1.wav\"","file '李白 语音_V1.wav'","FILE \"李白 语音_V1.wav"}){
 File.WriteAllText(project,line);
 probe(line,()=>Reject(()=>Call("Guard100",new[]{root},new[]{wav},CancellationToken.None),"guard "+line));
 }
 File.WriteAllText(project,"FILE \"missing.wav\"");
 Check(((string)Call("Refs140",new[]{root},wav,CancellationToken.None)).Contains("引用 0"),"no false match");
 Check(((string)Call("Refs140",new[]{Path.Combine(root,"missing")},wav,CancellationToken.None)).Contains("结果不完整"),"missing root reported");
 try{Call("Refs140",new[]{root},wav,new CancellationToken(true));throw new Exception("cancel");}catch(OperationCanceledException){Console.WriteLine("PASS cancel");}
 probe("outside root",()=>Reject(()=>Call("Ensure140",root,root+"-outside",false),"outside root"));
 Reject(()=>Call("Child140",root,"audio/../child"),"nested traversal");
 Reject(()=>Call("Child140",root,"a/CON.txt"),"reserved name");
 Reject(()=>Call("Route140",root,"*|wav|*|../oops",wav,"其他"),"unsafe rule");
 Reject(()=>Call("Route140",root,"broken",wav,"其他"),"invalid rule");
 Check((string)Call("Route140",root,"*|WAV|*|one\n*|wav|*|two",wav,"其他")==Path.Combine(root,"one"),"rule order and case");
 Check((string)Call("Group140","李白_Final.wav")!="李白.zip","different types");
 Check((string)Call("Group140","李白_V1.wav")!=(string)Call("Group140","李白_1.wav"),"take vs version");
 File.WriteAllText(Path.Combine(root,"usage140.txt"),"2026-01-01 00:00:00\t启动预览\tother.wav");
 Check(!((string)app.GetMethod("Timeline140",BindingFlags.Instance|BindingFlags.NonPublic).Invoke(history,new object[]{wav})).Contains("other.wav"),"unrelated history excluded");
 Check(Directory.GetFiles(dir,".okfile-*.tmp").Length==0,"no partial file after collision");
 Check(File.ReadAllText(dst)=="a","existing copy preserved");
 Reject(()=>Call("Ensure140",root,Path.Combine(root,"folder","..","..","escape"),true),"normalized path escape");
 File.WriteAllText(project,"FILE \"broken\nFILE `"+Path.GetFileName(wav)+"`");
 string partial=(string)Call("Refs140",new[]{root},wav,CancellationToken.None);
 Check(partial.Contains(project)&&partial.Contains("结果不完整"),"invalid record followed by valid reference");
 File.WriteAllText(project,"file\t\""+Path.GetFileName(wav)+"\" 0");
 Check(((string)Call("Refs140",new[]{root},wav,CancellationToken.None)).Contains(project),"tab separated lookup");
 File.WriteAllText(project,"FILE \""+dst+"\"");
 Reject(()=>Call("Guard100",new[]{root},new[]{dir},CancellationToken.None),"protect parent directory");
 Check((int)Call("DownloadGap122",3)==0,"multi import gap");
 Check((bool)Call("IsLocalStateFile","LOCAL STATE")&&!(bool)Call("IsLocalStateFile","Local State.wav"),"download filter");
 foreach(var method in new[]{"Card713","Prompt122"}){
 var entry=app.GetMethod(method,BindingFlags.NonPublic|BindingFlags.Instance);
 var il=entry.GetMethodBody().GetILAsByteArray();
 var labels=new List<string>();
 for(int i=0;i<il.Length-4;i++){
 if(il[i]!=0x72||il[i+4]!=0x70)continue;
 try{labels.Add(entry.Module.ResolveString(BitConverter.ToInt32(il,i+1)));}catch(ArgumentException){}
 }
 Check(labels.Contains("打开")&&!labels.Contains("预览"),"compiled popup label "+method);
 }
 if(issues.Count>0)return 1;
 return 0;
 }finally{Directory.Delete(root,true);}
 }
}
