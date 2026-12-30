using System;using System.IO;using System.Reflection;using System.Collections;using System.Collections.Generic;using System.Windows.Forms;
class Safety125{
[STAThread] static int Main(){
var t=Assembly.LoadFrom("OKFile.exe").GetType("OKFile");var f=BindingFlags.Static|BindingFlags.Instance|BindingFlags.NonPublic|BindingFlags.Public;
string root=Directory.CreateDirectory("fixture125").FullName;
t.GetField("home",f).SetValue(null,root);
var type=t.GetNestedType("Candidate",f);
var all=(IList)Activator.CreateInstance(typeof(List<>).MakeGenericType(type));
var chosen=(IList)Activator.CreateInstance(all.GetType());
var picked=Activator.CreateInstance(typeof(HashSet<>).MakeGenericType(type));
var dir=Directory.CreateDirectory(Path.Combine(root,"A"));
var folder=Activator.CreateInstance(type,new object[]{dir});all.Add(folder);chosen.Add(folder);
var token=System.Threading.CancellationToken.None;
object original=null,alt=null;
foreach(var path in new[]{Path.Combine(dir.FullName,"a.wav"),Path.Combine(root,"b.wav")}){
 File.WriteAllText(path,"abc");
 var item=Activator.CreateInstance(type,new object[]{new FileInfo(path)});
 type.GetField("kind").SetValue(item,"重复文件");type.GetField("keep").SetValue(item,original==null);
 type.GetField("sha").SetValue(item,t.GetMethod("Checksum",f).Invoke(null,new object[]{path,token}));
 all.Add(item);if(original==null)original=item;else alt=item;}
Func<IList> plan=()=>(IList)t.GetMethod("Plan125",f).Invoke(null,new object[]{all,chosen,picked});
var swaps=plan();if(swaps.Count!=1)return 1;
Action validate=()=>t.GetMethod("Check125",f).Invoke(null,new object[]{swaps,token});
validate();chosen.Add(alt);
try{plan();return 2;}catch(TargetInvocationException e){if(!(e.InnerException is IOException))throw;}
chosen.Remove(alt);
var file=Path.Combine(root,"b.wav");var stamp=File.GetLastWriteTimeUtc(file);File.WriteAllText(file,"xyz");File.SetLastWriteTimeUtc(file,stamp);
try{validate();return 3;}catch(TargetInvocationException e){if(!(e.InnerException is IOException))throw;}
File.WriteAllText(file,"abc");File.SetLastWriteTimeUtc(file,stamp);validate();
var completed=(IList)Activator.CreateInstance(all.GetType());
Action apply=()=>t.GetMethod("Apply125",f).Invoke(null,new object[]{all,picked,swaps,completed});
apply();if((bool)type.GetField("keep").GetValue(alt))return 4;
completed.Add(folder);apply();if(!(bool)type.GetField("keep").GetValue(alt))return 5;
Console.WriteLine("PASS blocked missing candidate, changed contents, partial and successful promotion");
using(var app=(Form)Activator.CreateInstance(t,true)){
 app.Opacity=0;app.Show();Application.DoEvents();
 t.GetMethod("ContextActions",f).Invoke(app,null);t.GetMethod("Keys7",f).Invoke(app,null);
 string status=(string)t.GetMethod("State111",f).Invoke(app,new object[]{0});Console.WriteLine(status);
 if(status.Contains("(5)")){
 var e=new KeyEventArgs(Keys.Control|Keys.Alt|Keys.F);typeof(Form).GetMethod("OnKeyDown",f).Invoke(app,new object[]{e});
 var q=(Form)t.GetField("quick",f).GetValue(app);if(q==null||!e.SuppressKeyPress)return 6;q.Close();Console.WriteLine("PASS in-app search fallback");}
 t.GetMethod("Clear110",f).Invoke(app,null);}
return 0;}}
