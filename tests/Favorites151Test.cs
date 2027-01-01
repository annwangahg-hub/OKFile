using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Runtime.Serialization;
class Favorites151Test {
 const BindingFlags flags=BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.Instance|BindingFlags.Static;
 static Type t=Assembly.LoadFrom(Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"OKFile.exe")).GetType("OKFile");
 static object Get(object x,string n){return (x==null?t:x.GetType()).GetField(n,flags).GetValue(x);}
 static void Set(object x,string n,object v){(x==null?t:x.GetType()).GetField(n,flags).SetValue(x,v);}
 static object Call(object x,string n,params object[] args){return x.GetType().GetMethod(n,flags).Invoke(x,args);}
 static void Check(bool yes,string label){if(!yes)throw new Exception(label);Console.WriteLine("PASS "+label);}
 static object New(){
 var app=FormatterServices.GetUninitializedObject(t);
 GC.SuppressFinalize(app); // No WinForms handle or resources were initialized.
 Set(app,"book151",Activator.CreateInstance(t.GetNestedType("Book151",flags),true));
 Set(null,"fav",new HashSet<string>(StringComparer.OrdinalIgnoreCase));
 Set(null,"tags",new Dictionary<string,string>(StringComparer.OrdinalIgnoreCase));
 return app;
 }
 static void Main(){
 Directory.SetCurrentDirectory(Directory.CreateDirectory("favtest-"+Guid.NewGuid().ToString("N")).FullName);
 var dir=Directory.CreateDirectory("测试目录").FullName;var file=Path.Combine(dir,"李白.wav");
 File.WriteAllText(file,"unchanged");var db=Path.GetFullPath("catalog.bin");
 Set(null,"home",Directory.GetCurrentDirectory());Set(null,"db",db);
 File.WriteAllLines("pins6.txt",new[]{dir+"\tLavender",dir.ToUpperInvariant()+"\tWhite","bad"});
 using(var w=new BinaryWriter(File.Create(db+".marks"))){w.Write(1);w.Write(file);w.Write("标签");w.Write(1);w.Write(file);}
 var a=New();Call(a,"ReadCatalog");var b=Get(a,"book151");var rows=(IList)Get(b,"Rows");
 Check(rows.Count==2,"legacy merge and deduplicate");
 Check((bool)Get(rows[0],"Folder")&&(string)Get(rows[0],"Tint")=="Lavender","folder color");
 Check(!(bool)Get(rows[1],"Folder"),"starred file");
 Check(Call(b,"Find",file.ToUpperInvariant())==rows[1],"case insensitive");
 Set(rows[1],"Alias","语音 01");Set(rows[1],"Group","主线");Set(rows[1],"Tint","Honeydew");
 Call(b,"Move",rows[1],-1,null);Check((string)Get(rows[0],"Alias")=="语音 01","move up");
 Call(b,"Move",rows[0],-1,null);Check((string)Get(rows[0],"Alias")=="语音 01","top boundary");
 Call(b,"Move",rows[0],1,"主线");Check((string)Get(rows[0],"Alias")=="语音 01","group boundary");
 Call(a,"Save",false);a=New();Call(a,"ReadCatalog");b=Get(a,"book151");rows=(IList)Get(b,"Rows");
 Check((string)Get(rows[0],"Alias")=="语音 01"&&(string)Get(rows[0],"Group")=="主线"&&(string)Get(rows[0],"Tint")=="Honeydew","persist alias group color order");
 Check(((Dictionary<string,string>)Get(null,"tags"))[file]=="标签","preserve tags");
 Call(a,"Translate",file,file+"2");Check(Call(b,"Find",file+"2")==rows[0],"move preserves metadata");
 Call(a,"Translate",file+"2",file);
 rows.RemoveAt(1);((HashSet<string>)Get(null,"fav")).Clear();Call(a,"Save",false);
 a=New();Call(a,"ReadCatalog");b=Get(a,"book151");rows=(IList)Get(b,"Rows");
 Check(rows.Count==0,"removed legacy favorites stay removed");
 Check(File.ReadAllText(file)=="unchanged"&&Directory.Exists(dir),"untouched original");
 Call(a,"Add151",new[]{file,dir,file},"素材");
 Check(rows.Count==2&&(string)Get(rows[1],"Group")=="素材","mixed drop and duplicate");
 Call(a,"Add151",new[]{file},"其他");
 Check(rows.Count==2&&(string)Get(rows[0],"Group")=="素材","duplicate preserves group");
 var extra=Path.Combine(dir,"extra.txt");File.WriteAllText(extra,"ok");
 try{Call(a,"Add151",new[]{extra,extra+"missing"},"");throw new Exception("unexpected success");}catch(TargetInvocationException){}
 Check(rows.Count==2&&!((HashSet<string>)Get(null,"fav")).Contains(extra),"mixed invalid batch rollback");
 rows.Clear();
 var stars=(HashSet<string>)Get(null,"fav");stars.Clear();for(int i=0;i<650;i++)stars.Add("file"+i);
 Call(a,"Save",false);a=New();Call(a,"ReadCatalog");b=Get(a,"book151");
 Check(((IList)Get(b,"Rows")).Count==650,"more than 500");
 using(var f=File.OpenWrite(db+".marks"))f.SetLength(f.Length-3);
 a=New();try{Call(a,"ReadCatalog");}catch(TargetInvocationException){}
 Check((bool)Get(a,"broken151"),"detect truncated storage");
 try{Call(a,"Save",false);throw new Exception("unprotected");}catch(TargetInvocationException e){Check(e.InnerException is IOException,"protect original records");}
 }
}
