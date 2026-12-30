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
var path=Path.Combine(d,"sample.png");using(var b=new Bitmap(40,40))b.Save(path,System.Drawing.Imaging.ImageFormat.Png);
File.WriteAllText(Path.Combine(d,"downloads6.txt"),"2026-12-28 10:00:00\t已接收\t"+path+"\t");
t.GetMethod("Init080",flags).Invoke(a,null);var nav=(Dictionary<string,Button>)t.GetField("nav080",flags).GetValue(a);var panes=(Dictionary<string,Form>)t.GetField("panes080",flags).GetValue(a);
var fixture=Path.GetFullPath(Path.Combine("..","folderQA-"+Guid.NewGuid().ToString("N")));
for(int i=0;i<153;i++)Directory.CreateDirectory(Path.Combine(fixture,"empty"+i));
foreach(string name in new[]{"Human Foley Armor Movement","Mantrika Easy Setup","REAPER","素材中文"})File.WriteAllText(Path.Combine(Directory.CreateDirectory(Path.Combine(fixture,name)).FullName,"demo.wav"),"sound");
t.GetMethod("BindMove82",flags).Invoke(a,null);
Action<string> drag=name=>typeof(Form).GetMethod(name,flags).Invoke(a,new object[]{EventArgs.Empty});
drag("OnResizeBegin");
t.GetMethod("Go080",flags).Invoke(a,new object[]{"电脑清理",new Action(()=>t.GetMethod("CleanupAt",flags).Invoke(a,new object[]{fixture}))});
var lv=walk(panes["电脑清理"]).OfType<ListView>().First();
var c=panes["电脑清理"];var q=walk(c).OfType<TextBox>().Single(x=>x.Name=="cleanupSearch");var btn=walk(c).OfType<Button>().First(x=>x.Text.StartsWith("空文件夹"));
tick(150);Console.WriteLine("search="+q.Enabled+" filter="+btn.Enabled+" list="+lv.Enabled);if(!q.Enabled||!btn.Enabled||lv.Enabled)return 4;
t.GetField("starting",flags).SetValue(a,true);
var quit=walk(a).OfType<Button>().Single(x=>x.Text=="退出"&&x.Visible);
quit.PerformClick();
tick(1000);Console.WriteLine("during drag closed="+a.IsDisposed);
if(!a.IsDisposed)drag("OnResizeEnd");
for(int j=0;j<80&&!a.IsDisposed;j++)tick(40);
Console.WriteLine("after mouse release closed="+a.IsDisposed);
if(!a.IsDisposed)return 6;
if(!Directory.Exists(fixture)||Directory.GetDirectories(fixture).Length!=157)return 7;
return 0;}catch(Exception ex){Console.WriteLine(ex);return 9;}}}
