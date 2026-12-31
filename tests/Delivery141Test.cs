using System.Collections.Generic;
using System;
using System.IO;
using System.Threading;
using System.Reflection;
class Delivery141Test {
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
 System.Threading.Thread.CurrentThread.CurrentCulture=System.Globalization.CultureInfo.InvariantCulture;
 var dir=Directory.CreateDirectory(Path.Combine(root,"projects")).FullName;
 string project=Path.Combine(dir,"mix.rpp"),wav=Path.Combine(dir,"a.wav");
 File.WriteAllText(project,"FILE a.wav\nFILE a.wav\nFILE b.wav");
 File.WriteAllText(wav,"test");
 Func<string,bool,string> scan=(target,force)=>(string)Call("Index141",new[]{dir},target,CancellationToken.None,force);
 Check(scan(wav,false).Contains("共 2 次"),"reference count");
 Check(scan(wav,false).Contains("复用 1"),"persistent reuse");
 Check(scan("",false).Contains("b.wav"),"offline media");
 File.WriteAllText(Path.Combine(dir,"b.wav"),"restored");
 Check(scan("",false).Contains("不可访问 0"),"recheck restored media");
 Check(scan("",true).Contains("复用 0"),"rebuild");
 File.WriteAllText(project,"FILE c.wav");
 File.WriteAllText(Path.Combine(root,"rpp100.txt"),dir);
 Reject(()=>Call("Protect141",(object)new[]{Path.Combine(dir,"c.wav")}),"new uncached reference blocked");
 Check(scan(wav,false).Contains("引用 0"),"changed project");
 // Reproduce an edit that preserves both the file length and the timestamp.
 var fixedUtc=new DateTime(2026,1,1,0,0,0,DateTimeKind.Utc);
 var prefix143=new string(' ',70000)+"\n";
 File.WriteAllText(project,prefix143+"FILE a.wav");
 File.SetLastWriteTimeUtc(project,fixedUtc);
 long originalSize=new FileInfo(project).Length;
 Check(scan(wav,false).Contains("共 1 次"),"seed same-stamp cache");
 File.WriteAllText(project,prefix143+"FILE z.wav");
 File.SetLastWriteTimeUtc(project,fixedUtc);
 Check(new FileInfo(project).Length==originalSize&&File.GetLastWriteTimeUtc(project)==fixedUtc,"same metadata fixture");
 var z=Path.Combine(dir,"z.wav");
 string fresh=scan(z,false);
 Check(fresh.Contains("复用 0")&&fresh.Contains("共 1 次"),"detect changed content past 64 KiB");
 Check(scan(wav,false).Contains("引用 0"),"discard obsolete reference");
 Check(scan("",false).Contains("z.wav"),"show new missing media");
 Check(scan(z,false).Contains("复用 1"),"reuse refreshed cache");
 using(File.Open(project,FileMode.Open,FileAccess.ReadWrite,FileShare.None)){
 var locked=scan(z,false);
 Check(locked.Contains("结果不完整")&&locked.Contains("复用 0"),"never trust cache for locked project");
 }
 File.Delete(project);Check(scan("",false).Contains("已查 0"),"deleted project");
 var rules=new[]{"企业微信|仅限|wav,zip","*|后缀|db","*|名称|ignore.wav",@"*|目录|H:\cache","企业微信|仅限|rpp"};
 Func<string,string,bool> alert=(p,s)=>(bool)Call("Alert141",p,s,rules);
 Check(!alert("Local State","浏览器"),"system suppression");
 Check(!alert("ignore.WAV","企业微信"),"name");
 Check(alert("a.RPP","企业微信")&&alert("a.WAV","企业微信"),"allowlist union");
 Check(!alert("a.mp4","企业微信")&&alert("a.mp4","微信"),"source scope");
 Check(!alert(@"H:\cache\sub\a.wav","其他")&&alert(@"H:\cache2\a.wav","其他"),"subtree boundary");
 Check(!alert("a.DB","其他"),"extension");
 Check((string)Call("AlertSource141",@"H:\audio\sub\a.wav",new[]{"H:\\audio\t微信","H:\\audio\\sub\t企业微信"})=="企业微信","mapped source");
 Func<int,int,double,string> tone=(samples,pad,gain)=>{
 using(var w=new BinaryWriter(File.Create(wav))){
 w.Write(0x46464952);w.Write(36+samples*2);w.Write(0x45564157);w.Write(0x20746d66);w.Write(16);
 w.Write((short)1);w.Write((short)1);w.Write(48000);w.Write(96000);w.Write((short)2);w.Write((short)16);
 w.Write(0x61746164);w.Write(samples*2);
 for(int i=0;i<samples;i++)w.Write((short)(i<pad||i>=samples-pad?0:Math.Round(gain*32767*Math.Sin(2*Math.PI*i/48))));
 }
 object[] a={wav,48000,16,1,false,new[]{-26,-16,-1,200,200,-55},CancellationToken.None};
 var report=(string)Call("Wav90",a);Console.WriteLine(report);return report;};
 string data=tone(48000,0,.1);
 Check(data.Contains("LUFS-I -23.0")&&data.Contains("dBTP -20.0"),"1 kHz -20 dBFS");
 Check(tone(48000,0,1).Contains("疑似削波"),"rail frames");
 Check(tone(48000,14400,.1).Contains("头静音/尾静音"),"both pads");
 Check(tone(4800,0,.1).Contains("不可测"),"short sound");
 Check(tone(48000,0,0).Contains("全程低于"),"silent wave");
 tone(48000,12000,.1);
 using(var writer=new BinaryWriter(File.OpenWrite(wav))){
 writer.BaseStream.Position=44;
 for(int i=0;i<12000;i++)writer.Write((short)(i%2==0?100:-100));
 writer.BaseStream.Position=44+36000*2;
 for(int i=0;i<12000;i++)writer.Write((short)(i%2==0?100:-100));
 }
 var review=(string)Call("Wav90",wav,0,0,0,false,new[]{-40,-1,0,500,500,-55},CancellationToken.None);
 Check(review.StartsWith("底噪")&&review.Contains("-50.3 dBFS"),"low level warning");
 Check(!((string)Call("Wav90",wav,0,0,0,false,new[]{-40,-1,0,500,500,-45},CancellationToken.None)).StartsWith("底噪"),"custom noise threshold");
 try{Call("Wav90",wav,0,0,0,false,new[]{-40,-1,0,500,500,-55},new CancellationToken(true));throw new Exception("cancel");}
 catch(OperationCanceledException){Console.WriteLine("PASS cancel WAV");}
 var roots142=new[]{dir};
 Func<string,bool> passive=p=>(bool)Call("WeCom142",p,roots142);
 Check(passive(@"H:\WXWork\55\Cache\File\2026-12\new.zip")&&passive(@"C:\WeCom\a.zip"),"WeCom cache roots");
 Check(passive(wav)&&!passive(dir+"2/a.zip")&&!passive(@"C:\Downloads\browser.zip"),"mapped and browser boundary");
 foreach(var attr in new[]{FileAttributes.Offline,FileAttributes.ReparsePoint,FileAttributes.SparseFile,FileAttributes.Temporary,(FileAttributes)0x40000,(FileAttributes)0x400000,(FileAttributes)0x100000})
 Check(!(bool)Call("Resident142",attr,100L),"skip "+attr);
 var empty=Path.Combine(dir,"not-ready.zip");File.WriteAllText(empty,"");
 var zip=Path.Combine(dir,"stable.zip");File.WriteAllText(zip,"abc");
 var snap=(Dictionary<string,string>)Call("Snapshot142",dir,roots142);
 Check(!snap.ContainsKey(empty)&&snap.ContainsKey(zip),"metadata snapshot");
 using(File.Open(zip,FileMode.Open,FileAccess.ReadWrite,FileShare.None)){
 Check((bool)Call("Stable142",zip,snap[zip]),"metadata check while content locked");
 }
 File.AppendAllText(zip,"def");
 Check(!(bool)Call("Stable142",zip,snap[zip]),"growing file deferred");
 foreach(string path in Environment.GetCommandLineArgs()){
 if(!path.EndsWith(".wav"))continue;
 Console.WriteLine(path+" "+Call("Wav90",path,0,0,0,false,new[]{-26,-16,-1,200,200,-55},CancellationToken.None));
 }
 return 0;
 }finally{Directory.Delete(root,true);}
 }
}
