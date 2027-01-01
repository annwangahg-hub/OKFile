using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Reflection;
using System.Linq;
class Search150Test {
 static Type t=Assembly.LoadFrom("OKFile.exe").GetType("OKFile");
 static BindingFlags flags=BindingFlags.Static|BindingFlags.NonPublic;
 static object New(string n,params object[] args){return Activator.CreateInstance(t.GetNestedType(n,BindingFlags.NonPublic),BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.Instance,null,args,null);}
 static object C(string m,params object[] a){return t.GetMethod(m,flags).Invoke(null,a);}
 static int failures;
 static void Check(bool pass,string msg){Console.WriteLine((pass?"PASS ":"FAIL ")+msg);if(!pass)failures++;}
 static string Write(string dir,string n){var p=Path.GetFullPath(Path.Combine(dir,n));Directory.CreateDirectory(Path.GetDirectoryName(p));File.WriteAllText(p,"test");return p;}
 static object field(object o,string n){return o.GetType().GetField(n).GetValue(o);}
 static object invoke(object o,string n,params object[] a){return o.GetType().GetMethod(n).Invoke(o,a);}
 static int Main(){
 string root=Directory.CreateDirectory(Path.GetFullPath("qtest"+Guid.NewGuid().ToString("N"))).FullName;
 try{
 var home=Directory.CreateDirectory(Path.Combine(root,"settings")).FullName;t.GetField("home",flags).SetValue(null,home);
 var dir=Path.Combine(root,"files");
 var lb=Write(dir,"李白.wav");var v1=Write(dir,"李白_技能_攻击_001_V1.wav");var v2=Write(dir,"李白_技能_攻击_001_V2.wav");
 File.SetLastWriteTime(v1,DateTime.Now.AddDays(-1));
 Write(dir,"李白/备注.txt");Write(dir,"李白/配音.wav");Write(dir,"李白_技能_002.wav");Write(dir,"李白_技能_0012.wav");
 var html=Write(dir,"设计/今日报告.html");Write(dir,"设计/昨日报告.htm");
 Write(dir,"脚步/Foley_Dirt_001.wav");var rpp=Write(dir,"测试.rpp");
 File.SetLastWriteTime(rpp,DateTime.Today.AddDays(-((int)DateTime.Today.DayOfWeek+6)%7-2));
 var zip=Write(dir,"WXWork/素材.zip");var excel=Write(dir,"语音.xlsx");
 var date=DateTime.Now.AddDays(-1).ToString("yyyy-MM-dd HH:mm:ss");
 File.WriteAllLines(Path.Combine(home,"downloads6.txt"),new[]{date+"\t已接收\t"+zip+"\t企微",date+"\t已接收\t"+lb+"\t"});
 File.WriteAllText(Path.Combine(home,"usage140.txt"),DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")+"\t请求打开\t"+excel);
 Func<string,string[]> find=word=>{var list=new List<string>();C("Disk94",new[]{dir},word,CancellationToken.None,new Action<string[]>(list.AddRange));return list.ToArray();};
 Write(dir,"回包_v1/file.wav");Write(dir,"回包_v2/file.wav");
 Check(find("回包").Length==2&&find("回包").All(Directory.Exists),"folder name does not match every child");
 Check(find("path:回包").Length==4&&find("回包 wav").Length==2,"explicit and combined path search");
 Check(find("李白").FirstOrDefault()==lb,"exact before path");
 foreach(string q in new[]{"李白攻击","李白技能","攻击 李白","李白 001","李白001","libai","lb gj","LB","李白 wav","*.wav","ext:wav","name:李白","size:>=4b ext:wav"})Check(find(q).Contains(v2),q);
 Check(find("李白001").Length==2&&find("李白 001").Length==2,"ID boundaries");
 Check(find("李白 -V2").Contains(v1)&&!find("李白 -V2").Contains(v2),"negation");
 Check(find("*.html").Length==1&&find("ext:htm;html").Length==2,"HTML extension filters");
 Check(find("name:*.wav").Contains(v2),"filename wildcard");
 Check(!find("-name:*.wav").Contains(v2),"exclude filename wildcard");
 Check(find("name:李白_技能_攻击_00?_V2.wav").SequenceEqual(new[]{v2}),"name question wildcard");
 Check(find("path:设计").Contains(html),"path field");
 Check(find("Foley Dirt").Length==1&&find("脚步 wav").Length==1,"English and path");
 Check(find("今日 报告").Contains(html),"multiple terms");
 Check(find("今天生成的 HTML").Contains(html),"today");
 Check(find("最近一小时新增的 WAV").Contains(lb),"hour");
 Check(find("昨天下载的音频").SequenceEqual(new[]{lb}),"downloads");
 Check(find("昨天企微收到的压缩包").SequenceEqual(new[]{zip}),"wecom");
 Check(find("上周修改的 REAPER 工程").Contains(rpp),"last week");
 Check(find("最近打开过的 Excel").Contains(excel),"history");
 Check(find("李白最新版本的语音").Contains(v2)&&!find("李白最新版本的语音").Contains(v1),"latest");
 var row=C("PathRow150",zip,"素材.zip",DateTime.Now,600L*1024*1024,false,null);
 Check((int)invoke(New("Search150","大于 500MB 的视频"),"Score",row)<0,"size and type");
 Check((int)invoke(New("Search150","大于500MB的压缩包"),"Score",row)>=0,"size");
 for(int i=0;i<1101;i++)Write(dir,"bulk/asset_"+i+".wav");
 Check(find("asset_").Distinct().Count()==1101,"no 1000 cap");
 var index=New("RecentIndex144",new[]{dir},DateTime.UtcNow,CancellationToken.None);
 invoke(index,"Reconcile",false);var catalog=field(index,"search");var stamps=field(index,"stamps");
 invoke(catalog,"Save",stamps,CancellationToken.None);
 var reload=New("Catalog150");invoke(reload,"Restore",stamps,new[]{dir},CancellationToken.None);
 Func<string,string[]> lookup=q=>(string[])C("Find150",C("CatalogRows150",invoke(reload,"Snapshot"),null,CancellationToken.None),New("Search150",q),CancellationToken.None);
 var labels=new Dictionary<string,string>{{lb,"男主"}};
 var tagged=C("CatalogRows150",invoke(reload,"Snapshot"),labels,CancellationToken.None);
 Check(((string[])C("Find150",tagged,New("Search150","tag:男主"),CancellationToken.None)).SequenceEqual(new[]{lb}),"tag filter");
 Check(lookup("asset_").Length==1101,"persistent catalog");
 Check(lookup("lb gj").Contains(v2),"pinyin in catalog");
 File.Delete(v1);var added=Write(dir,"新生成.html");
 invoke(reload,"Update",new[]{v1,added},stamps,CancellationToken.None);
 Check(lookup("新生成").Contains(added)&&!lookup("李白").Contains(v1),"increment");
 Check(lookup("今天生成的 HTML").Contains(added),"new HTML");
 var huge=New("Search150","size:>"+new string('9',500)+"mb");
 Check((int)invoke(huge,"Score",row)<0,"invalid size does not crash");
 try{C("Disk94",new[]{dir},"xxx",new CancellationToken(true),new Action<string[]>(x=>{}));Check(false,"cancelled search");}
 catch(TargetInvocationException e){Check(e.InnerException is OperationCanceledException,"cancelled search");}
 return failures;
 }finally{Directory.Delete(root,true);}
 }
}
