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
var dir=Directory.CreateDirectory(Path.Combine(Environment.CurrentDirectory,"downloads129-"+Guid.NewGuid().ToString("N"))).FullName;
var second=Directory.CreateDirectory(Path.Combine(dir,"second")).FullName;var late=Path.Combine(dir,"late.wav");var early=Path.Combine(dir,"early.wav");var middle=Path.Combine(dir,"mid.mp4");
foreach(string p in new[]{early,late,middle})File.WriteAllText(p,"test");
File.WriteAllLines(Path.Combine(d,"downloads6.txt"),new[]{"2026-12-30 11:00:00\t已接收\t"+late+"\t","2025-12-30 11:00:00\t已接收\t"+early+"\t","2026-01-01 08:00:00\t已接收\t"+middle+"\t"});
t.GetMethod("Init080",flags).Invoke(a,null);
var nav=(Dictionary<string,Button>)t.GetField("nav080",flags).GetValue(a);var panes=(Dictionary<string,Form>)t.GetField("panes080",flags).GetValue(a);
((List<string>)t.GetField("sources",flags).GetValue(a)).Add(second);nav["下载管理"].PerformClick();tick(400);
var tab=walk(panes["下载管理"]).OfType<TabControl>().First().SelectedTab;
var lv=walk(tab).OfType<ListView>().Single();for(int j=0;j<100&&lv.Items.Count!=3;j++)tick(50);
Func<string[]> order=()=>lv.Items.Cast<ListViewItem>().Select(i=>(string)i.Tag).ToArray();
if(!order().SequenceEqual(new[]{late,middle,early}))return 3;
var latest=walk(tab).OfType<Button>().Single(z=>z.Text=="定位最新");
latest.PerformClick();tick(100);if(lv.SelectedItems.Count!=1||(string)lv.SelectedItems[0].Tag!=late)return 4;
var pin=walk(tab).OfType<CheckBox>().Single(z=>z.Text=="最新在前");pin.Checked=true;tick(100);if(order()[0]!=late)return 5;
var target=Path.Combine(dir,"moved.wav");Console.WriteLine(dir);File.Move(late,target);
for(int j=0;j<120&&!order().Contains(target);j++)tick(60);
if(!order().Contains(target)||order().Contains(late))return 6;
Console.WriteLine("PASS latest and external rename");
File.Delete(early);for(int j=0;j<120&&order().Contains(early);j++)tick(60);
if(order().Contains(early))return 7;
Console.WriteLine("PASS deletion");
using(var native=(Form)Activator.CreateInstance(t.GetNestedType("Native130",flags),true)){
var n=(int)native.GetType().GetMethod("RunMenu").Invoke(native,new object[]{new[]{target,middle},true});Console.WriteLine("native commands "+n);if(n<1)return 8;}
var next=Path.Combine(second,"move2.wav");File.Move(target,next);
for(int j=0;j<120&&!order().Contains(next);j++)tick(60);
if(!order().Contains(next)||order().Contains(target))return 10;Console.WriteLine("PASS moved across watched roots");
a.Close();return 0;}catch(Exception ex){Console.WriteLine(ex);return 9;}}}



