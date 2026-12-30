using System;using System.Reflection;using System.IO;using System.Windows.Forms;using System.Linq;using System.Collections.Generic;using System.Diagnostics;using System.Drawing;
class Smoke{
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
var cache=Path.Combine(d,"WXWork","123","Cache");
Directory.CreateDirectory(Path.Combine(cache,"File","2026-12"));
var video=Directory.CreateDirectory(Path.Combine(cache,"Video","2026-12")).FullName;
File.WriteAllText(Path.Combine(video,"first.mov"),"test");
File.WriteAllLines(Path.Combine(d,"wx90.txt"),new[]{Path.Combine(cache,"File","2026-12")});
var expected=new DirectoryInfo(Path.Combine(cache,"Video","2026-12")).GetFiles("*.mov").OrderByDescending(f=>f.LastWriteTime).First();t.GetMethod("Init080",flags).Invoke(a,null);
var nav=(Dictionary<string,Button>)t.GetField("nav080",flags).GetValue(a);var panes=(Dictionary<string,Form>)t.GetField("panes080",flags).GetValue(a);
nav["下载管理"].PerformClick();tick(400);
var tab=walk(panes["下载管理"]).OfType<TabControl>().First().SelectedTab;
var lv=walk(tab).OfType<ListView>().Single();for(int i=0;i<300&&lv.Items.Count==0;i++)tick(100);
if(lv.Items.Count==0)return 21;
var first=lv.Items[0];Console.WriteLine(first.SubItems[0].Text+" "+first.SubItems[3].Text);
if((string)first.Tag!=expected.FullName)return 22;
foreach(var name in new[]{"second.mp4","new.mov"}){
if(name=="new.mov")video=Directory.CreateDirectory(Path.Combine(cache,"Video","2027-01")).FullName;
var path=Path.Combine(video,name);File.WriteAllText(path+".tmp","incomplete");tick(700);
if(lv.Items.Cast<ListViewItem>().Any(x=>((string)x.Tag).EndsWith(".tmp")))return 23;
var sw=Stopwatch.StartNew();File.Move(path+".tmp",path);
for(int j=0;j<180&&(lv.Items.Count==0||(string)lv.Items[0].Tag!=path);j++)tick(100);
Console.WriteLine(name+" "+sw.ElapsedMilliseconds+"ms rows="+lv.Items.Count);
if(lv.Items.Count==0||(string)lv.Items[0].Tag!=path)return 24;
}a.Close();return 0;}catch(Exception e){Console.WriteLine(e.GetType());return 9;}}}

