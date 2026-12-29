using System;using System.Reflection;using System.IO;using System.Windows.Forms;
class Recovery{
[STAThread]static int Main(){
var t=Assembly.LoadFrom("OKFile.exe").GetType("OKFile");var flags=BindingFlags.Static|BindingFlags.NonPublic;
var dir=Directory.CreateDirectory(Guid.NewGuid().ToString("N")).FullName;
t.GetField("home",flags).SetValue(null,dir);
t.GetMethod("Guard82",flags).Invoke(null,null);
var a=(Form)Activator.CreateInstance(t,true);a.Opacity=0;t.GetField("shell82",flags).SetValue(null,a);
var b=new Button();a.Controls.Add(b);int n=0;
b.Click+=(s,e)=>{if(++n<=20)throw new ObjectDisposedException("ContextMenuStrip");};
var timer=new Timer{Interval=30};
timer.Tick+=(s,e)=>{if(n==21){timer.Stop();a.Close();return;}
t.GetField("lastNotice82",flags).SetValue(null,DateTime.UtcNow);
b.PerformClick();};
timer.Start();Application.Run(a);
var log=File.ReadAllText(Path.Combine(dir,"errors082.log"));int errors=log.Split(new[]{"ObjectDisposedException"},StringSplitOptions.None).Length-1;
Console.WriteLine("clicks="+n+" recorded="+errors);return n==21&&errors==20?0:1;}}
