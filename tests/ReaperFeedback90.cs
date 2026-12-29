using System;using System.IO;using System.Reflection;using System.Linq;using System.Windows.Forms;using System.Drawing;using System.Collections.Generic;
class ReaperFeedback90 {
[System.Runtime.InteropServices.DllImport("user32.dll")]static extern bool IsWindowVisible(IntPtr h);
[STAThread] static int Main(){
Control.CheckForIllegalCrossThreadCalls=true;
Application.SetUnhandledExceptionMode(UnhandledExceptionMode.ThrowException);
Application.EnableVisualStyles();
var t=Assembly.LoadFrom("OKFile.exe").GetType("OKFile");var flags=BindingFlags.Static|BindingFlags.Instance|BindingFlags.NonPublic;
var dir=Directory.CreateDirectory(Guid.NewGuid().ToString("N")).FullName;
t.GetField("home",flags).SetValue(null,dir);t.GetField("db",flags).SetValue(null,Path.Combine(dir,"catalog.bin"));
File.WriteAllLines(Path.Combine(dir,"desktop05.ini"),new[]{"False","False","False"});
File.WriteAllText(Path.Combine(dir,"prefs6.txt"),"");
File.WriteAllLines(Path.Combine(dir,"downloads042.txt"),new[]{"off","off","off","off","",dir});
using(var app=(Form)Activator.CreateInstance(t,true)){
app.Opacity=0;app.Show();Application.DoEvents();
 // STARTF_USESHOWWINDOW can suppress the first Show in the hidden test runner.
 if(!app.Visible || !IsWindowVisible(app.Handle)){app.Hide();app.Show();Application.DoEvents();}
int pid=System.Diagnostics.Process.GetCurrentProcess().Id;string exe=Application.ExecutablePath;
var window=t.GetMethod("ImportWindow90",flags);
if((IntPtr)window.Invoke(null,new object[]{pid,exe})!=app.Handle||(IntPtr)window.Invoke(null,new object[]{pid,"wrong"})!=IntPtr.Zero)throw new Exception("target");
Func<string,bool,Form> show=(status,temp)=>(Form)t.GetMethod("ImportResult90",flags).Invoke(app,new object[]{status,"test & 1.wav",temp,pid,exe});
int count=Application.OpenForms.Count;
foreach(var status in new[]{"failed","wrong","missing","recording",""}){
try{show(status,false);throw new Exception(status);}catch(TargetInvocationException e){if(!(e.InnerException is IOException))throw;}
if(Application.OpenForms.Count!=count)throw new Exception("false success");}
foreach(bool temp in new[]{true,false}){
var tip=show("ok",temp);Application.DoEvents();
var msg=tip.Controls[0].Text;
if(!tip.Visible||tip.TopMost||tip.Opacity!=0||!msg.Contains("测试模拟")||msg.Contains("导入成功")||!msg.Contains(temp?"临时工程":"当前工程")||!msg.Contains("test & 1.wav"))throw new Exception(msg);
if(!msg.Contains("未导入"))throw new Exception("simulation");
if(temp)tip.Close();
var sw=System.Diagnostics.Stopwatch.StartNew();
while(!tip.IsDisposed&&sw.ElapsedMilliseconds<6500){Application.DoEvents();System.Threading.Thread.Sleep(10);}
if(!tip.IsDisposed)throw new Exception("timer");
}
Console.WriteLine("PASS");}
return 0;}}
