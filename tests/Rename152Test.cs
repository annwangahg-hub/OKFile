using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Linq.Expressions;
class Rename152Test {
 const BindingFlags flags=BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.Static|BindingFlags.Instance;
 static Type app=Assembly.LoadFrom("OKFile.exe").GetType("OKFile"),rule=app.GetNestedType("Rule112",flags),item=app.GetNestedType("Item",flags);
 static void Check(bool ok,string label){if(!ok)throw new Exception(label);Console.WriteLine("PASS "+label);}
 static object R(int m,string a="",string b="",bool enabled=true){
 var x=Activator.CreateInstance(rule,true);rule.GetField("mode").SetValue(x,m);
 rule.GetField("a").SetValue(x,a);rule.GetField("b").SetValue(x,b);rule.GetField("enabled").SetValue(x,enabled);return x;}
 static Func<string,int,string> Run(params object[] rules){
 var input=Array.CreateInstance(rule,rules.Length);Array.Copy(rules,input,rules.Length);
 return (Func<string,int,string>)rule.GetMethod("Compile").Invoke(null,new object[]{input});}
 static void Reject(Action action,string name){try{action();}catch(TargetInvocationException){Check(true,name);return;}throw new Exception(name);}
 static object Unpack(string s){return rule.GetMethod("Unpack").Invoke(null,new object[]{s});}
 static string Field(object o,string n){return (string)o.GetType().GetField(n).GetValue(o);}
 static void Main(){
 Check(Run(R(0,"A","B"))("Attack",0)=="Bttack","replace");
 Check(Run(R(1,"LiBai_"),R(2,"_Mix"))("Attack",0)=="LiBai_Attack_Mix","prefix suffix");
 Check(Run(R(3,"_","2"))("AB",0)=="A_B","insert");
 Check(Run(R(4,"Demo"))("DemoA",0)=="A","delete");
 Check(Run(R(5,@"(\d+)","_$1"))("A123",0)=="A_123","regex");
 Check(Run(R(6,"1","3"))("A9",0)=="A9001","legacy numbering");
 Check(Run(R(7,"VO_{name}_{n}"))("A",2)=="VO_A_003","template");
 Check(Run(R(8))("Abo",0)=="ABO"&&Run(R(9))("ABo",0)=="abo","case");
 Check(Run(R(10,"2","99"))("ABC",0)=="A","remove by position");
 Check(Run(R(10,"2","1"))("A🎧B",0)=="AB","delete whole emoji");
 Check(Run(R(3,"X","3"))("A🎧B",0)=="A🎧XB","insert after emoji");
 Check(Run(R(10,"5","2"))("ABC",0)=="ABC","position out of range");
 Check(Run(R(11))("  A-__ B  ",0)=="A_B","separators");
 Check(Run(R(12))("李白Attack_03",0)=="Attack_03","Han");
 Check(Run(R(13))("  A   B  ",0)=="A B","spaces");
 Check(Run(R(14,"1","3"))("Attack_009",0)=="Attack_001","replace serial");
 Check(Run(R(14,"1","3"))("Attack",1)=="Attack_002","append serial");
 Check(Run(R(14,"1","3"))("123",0)=="001","numeric stem");
 Check(Run(R(7,"VO"),R(15))("A_0009",0)=="VO_0009","restore original serial");
 Check(Run(R(14,"1","3"),R(15))("A_0009",0)=="A_0009","replace with preserved digits");
 Check(Run(R(15))("Attack",0)=="Attack","no serial");
 Check(Run(R(1,"A"),R(0,"A","B"))("X",0)=="BX"&&Run(R(0,"A","B"),R(1,"A"))("X",0)=="AX","order");
 Check(Run(Unpack("1,QUJf,"))("X",0)=="AB_X","old preset");
 var disabled=R(1,"音;频,","",false);
 var saved=(string)rule.GetMethod("Pack").Invoke(disabled,null);
 Check(Run(Unpack(saved))("X",0)=="X"&&Field(Unpack(saved),"a")=="音;频,","disabled preset");
 Reject(()=>Unpack("99,,"),"invalid preset");Reject(()=>Run(R(10,"0","1")),"invalid position");
 Reject(()=>Run(R(14,"1","0")),"invalid width");Reject(()=>Run(R(5,"[")),"invalid regex");
 var dir=Directory.CreateDirectory("rename-"+Guid.NewGuid().ToString("N")).FullName;
 var files=(IList)Activator.CreateInstance(typeof(List<>).MakeGenericType(item));
 foreach(var name in new[]{"Attack.wav","Idle.wav"}){
 string path=Path.Combine(dir,name);File.WriteAllText(path,"original");// Only the metadata used by MakePlan112 is needed. The application constructor uses Windows vault.dll for file categories.
 var meta=new FileInfo(path);var row=FormatterServices.GetUninitializedObject(item);
 item.GetField("path").SetValue(row,path);item.GetField("name").SetValue(row,name);
 item.GetField("size").SetValue(row,meta.Length);item.GetField("date").SetValue(row,meta.LastWriteTime);files.Add(row);}
 var instance=FormatterServices.GetUninitializedObject(app);GC.SuppressFinalize(instance);
 var x=Expression.Parameter(item);var n=Expression.Parameter(typeof(int));
 Func<string,IList> plan=pattern=>{
 var fn=Run(R(7,pattern));
 var stem=Expression.Call(typeof(Path).GetMethod("GetFileNameWithoutExtension",new[]{typeof(string)}),Expression.Field(x,"path"));
 var build=Expression.Lambda(Expression.Invoke(Expression.Constant(fn),stem,n),x,n).Compile();
 return (IList)app.GetMethod("MakePlan112",flags).Invoke(instance,new object[]{files,build,new Func<string,bool>(p=>false)});};
 var preview=plan("LiBai_{name}_{n}");
 Check(Field(preview[0],"dest")==Path.Combine(dir,"LiBai_Attack_001.wav")&&Field(preview[1],"issue")=="","preview keeps directory and extension");
 Check(Directory.GetFiles(dir).Length==2&&File.ReadAllText(Path.Combine(dir,"Attack.wav"))=="original","preview only");
 Check(plan("same").Cast<object>().All(c=>Field(c,"issue")=="批次内重名"),"collision");
 Check(Field(plan("CON")[0],"issue")=="名称无效","reserved name");
 File.WriteAllText(Path.Combine(dir,"VO_001.wav"),"other");
 Check(Field(plan("VO_{n}")[0],"issue")!="","existing target");
 var flags153=BindingFlags.NonPublic|BindingFlags.Static;
 app.GetField("home",flags153).SetValue(null,dir);
 string db=Path.Combine(dir,"catalog.bin"),journal=db+".rename";
 app.GetField("db",flags153).SetValue(null,db);
 File.WriteAllText(journal,"previous");
 var late=plan("late_{n}");var occupied=Path.Combine(dir,"late_002.wav");
 File.WriteAllText(occupied,"other");
 try{app.GetMethod("Commit",flags).Invoke(instance,new object[]{late,false,true});throw new Exception("expected collision");}
 catch(TargetInvocationException error){Check(error.InnerException is IOException,"late conflict rejected");}
 Check(File.ReadAllText(occupied)=="other"&&File.ReadAllText(Path.Combine(dir,"Attack.wav"))=="original"&&!File.Exists(Path.Combine(dir,"late_001.wav")),"rollback preserves both files");
 Check(File.ReadAllText(journal)=="previous","previous undo retained");
 var disk=app.GetMethod("MoveBatch153",flags);
 disk.Invoke(instance,new object[]{preview,false});
 var renamed=Field(preview[0],"dest");
 Check(File.ReadAllText(renamed)=="original"&&!File.Exists(Path.Combine(dir,"Attack.wav")),"disk rename success");
 using(var reader=new BinaryReader(File.OpenRead(journal))){
 Check(reader.ReadInt32()==2&&reader.ReadString()==Path.Combine(dir,"Attack.wav")&&reader.ReadString()==renamed,"undo journal paths");
 }
 // Rebuild reverse metadata without loading the native Windows classification component.
 foreach(var c in preview){
 var row=c.GetType().GetField("file").GetValue(c);string before=Field(row,"path"),after=Field(c,"dest");
 item.GetField("path").SetValue(row,after);c.GetType().GetField("dest").SetValue(c,before);
 }
 disk.Invoke(instance,new object[]{preview,true});
 Check(File.ReadAllText(Path.Combine(dir,"Idle.wav"))=="original"&&!File.Exists(renamed),"disk undo success");
 foreach(var c in preview){
 var row=c.GetType().GetField("file").GetValue(c);item.GetField("path").SetValue(row,Field(c,"dest"));
 }
 Check(Directory.GetFiles(dir,"*.bak").Length==0,"journal backup cleared");
 File.AppendAllText(Path.Combine(dir,"Attack.wav"),"changed");
 Check(Field(plan("new_{name}")[0],"issue").Contains("已变"),"changed source");
 }
}
