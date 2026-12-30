using System;using System.Reflection;using System.IO;using System.Windows.Forms;using System.Linq;using System.Collections.Generic;using System.Diagnostics;using System.Drawing;
class Smoke{
[System.Runtime.InteropServices.DllImport("user32.dll")]static extern IntPtr SendMessage(IntPtr hwnd,int msg,IntPtr wp,IntPtr lp);
static void inventory(Form a,string page){
var rows=walk(a).OfType<ButtonBase>().Where(b=>b.Visible).Select(b=>page+" | "+b.Text.Trim().Replace("\r"," ").Replace("\n"," ")).Distinct();
File.AppendAllLines("buttons.txt",rows);
}
static IEnumerable<Control> walk(Control c){foreach(Control k in c.Controls){yield return k;foreach(var z in walk(k))yield return z;}}
static void tick(int ms){var sw=Stopwatch.StartNew();while(sw.ElapsedMilliseconds<ms){Application.DoEvents();System.Threading.Thread.Sleep(10);}}
[STAThread]static int Main(string[] args){if(args.Length>0){Console.WriteLine(args[0]);return (int)Assembly.LoadFrom("OKFile.exe").EntryPoint.Invoke(null,new object[]{args});}
Application.EnableVisualStyles();Application.SetUnhandledExceptionMode(UnhandledExceptionMode.ThrowException);
try{
var t=Assembly.LoadFrom("OKFile.exe").GetType("OKFile");var flags=BindingFlags.Instance|BindingFlags.NonPublic|BindingFlags.Static;
var d=Directory.CreateDirectory(Path.GetFullPath(Guid.NewGuid().ToString("N"))).FullName;
t.GetField("home",flags).SetValue(null,d);var a=(Form)Activator.CreateInstance(t,true);a.Opacity=0;a.Show();tick(50);
var path=Path.Combine(d,"sample.png");using(var img=new Bitmap(40,40))img.Save(path,System.Drawing.Imaging.ImageFormat.Png);
File.WriteAllText(Path.Combine(d,"downloads6.txt"),"2026-12-28 10:00:00\t已接收\t"+path+"\t");
t.GetMethod("Init080",flags).Invoke(a,null);var nav=(Dictionary<string,Button>)t.GetField("nav080",flags).GetValue(a);var panes=(Dictionary<string,Form>)t.GetField("panes080",flags).GetValue(a);
Action<string> call=name=>t.GetMethod(name,flags).Invoke(a,null);
call("ContextActions");call("Keys7");
var cfg=(Array)t.GetField("bindings110",flags).GetValue(a);
var b=cfg.GetValue(10);var bt=b.GetType();
bt.GetField("on").SetValue(b,true);bt.GetField("scope").SetValue(b,2);
var key=(Keys)bt.GetField("key").GetValue(b);
if((bool)t.GetMethod("Valid110",flags).Invoke(null,new object[]{Keys.Control|Keys.Q,10}))return 3;
call("Clear110");
var result=(string)t.GetMethod("Probe110",flags).Invoke(a,new object[]{cfg,true});
if(result!="")throw new Exception(result);
t.GetMethod("Save110",flags).Invoke(a,new object[]{cfg});call("Load110");
Func<Keys,bool> send=k=>{var e=new KeyEventArgs(k);typeof(Form).GetMethod("OnKeyDown",flags).Invoke(a,new object[]{e});return e.SuppressKeyPress;};
if(!send(key)||!panes["下载管理"].Visible)return 4;
Console.WriteLine("PASS save reload local download");
nav["文件搜索"].PerformClick();
cfg=(Array)t.GetField("bindings110",flags).GetValue(a);b=cfg.GetValue(10);
bt.GetField("scope").SetValue(b,0);
var errors=(int[])t.GetField("errors111",flags).GetValue(a);var denied=(HashSet<int>)t.GetField("denied110",flags).GetValue(a);
denied.Add(10);errors[10]=1409;if(send(key))return 5;
errors[10]=5;var args132=new object[]{new Message(),key};if(!(bool)t.GetMethod("ProcessCmdKey",flags).Invoke(a,args132)||!panes["下载管理"].Visible)return 6;
bt.GetField("scope").SetValue(b,4);if(send(key))return 7;
bt.GetField("scope").SetValue(b,0);bt.GetField("on").SetValue(b,false);if(send(key))return 8;
Console.WriteLine("PASS error5 local, conflict blocked, app scope and disabled respected");call("Clear110");a.Close();
return 0;}catch(Exception ex){Console.WriteLine(ex);return 9;}}}


