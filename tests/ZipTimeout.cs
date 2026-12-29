using System;using System.IO;using System.Reflection;using System.Collections;using System.Collections.Generic;using System.Diagnostics;using System.Windows.Forms;
class ZipTimeout {
[STAThread]static int Main(){
Application.SetUnhandledExceptionMode(UnhandledExceptionMode.ThrowException);
var t=Assembly.LoadFrom("OKFile.exe").GetType("OKFile");var flags=BindingFlags.Instance|BindingFlags.NonPublic;
var c=t.GetNestedType("Candidate",BindingFlags.NonPublic);var a=(Form)Activator.CreateInstance(t,true);
var path=Path.GetFullPath(Guid.NewGuid()+".zip");File.WriteAllBytes(path,new byte[]{80,75,5,6,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0});
var item=Activator.CreateInstance(c,new object[]{new FileInfo(path)});c.GetField("kind").SetValue(item,"已解压 ZIP");
var items=(IList)Activator.CreateInstance(typeof(List<>).MakeGenericType(c));items.Add(item);
for(int i=0;i<4;i++){
bool counted=false,closed=false;var sw=Stopwatch.StartNew();
using(var timer=new Timer{Interval=100}){
timer.Tick+=(s,e)=>{if(Application.OpenForms.Count==0)return;var f=Application.OpenForms[0];f.Opacity=0;
if(f.Text.Contains("秒后自动关闭"))counted=true;
if(sw.ElapsedMilliseconds>(i==0?20000:i==1?16000:500)){closed=true;f.DialogResult=i==3?DialogResult.OK:DialogResult.Cancel;}};
timer.Start();var result=(bool)t.GetMethod("PreviewPlan",flags).Invoke(a,new object[]{null,items,false,i!=1});
Console.WriteLine(i+" "+sw.ElapsedMilliseconds+" ms countdown="+counted+" result="+result);
if(result!=(i==3)||counted!=(i!=1)||closed!=(i!=0)||i==0&&sw.ElapsedMilliseconds<15000||!File.Exists(path))return 1;
}}
return 0;}}
