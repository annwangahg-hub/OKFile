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
var dir=Directory.CreateDirectory(Path.Combine(Path.GetTempPath(),"downloads129-"+Guid.NewGuid().ToString("N"))).FullName;
var late=Path.Combine(dir,"late.wav");var early=Path.Combine(dir,"early.wav");var middle=Path.Combine(dir,"mid.mp4");
foreach(string p in new[]{early,late,middle})File.WriteAllText(p,"test");
File.WriteAllLines(Path.Combine(d,"downloads6.txt"),new[]{"2026-12-30 11:00:00\t已接收\t"+late+"\t","2025-12-30 11:00:00\t已接收\t"+early+"\t","2026-01-01 08:00:00\t已接收\t"+middle+"\t"});
t.GetMethod("Init080",flags).Invoke(a,null);
var nav=(Dictionary<string,Button>)t.GetField("nav080",flags).GetValue(a);var panes=(Dictionary<string,Form>)t.GetField("panes080",flags).GetValue(a);
nav["下载管理"].PerformClick();tick(400);
var tab=walk(panes["下载管理"]).OfType<TabControl>().First().SelectedTab;
var lv=walk(tab).OfType<ListView>().Single();for(int j=0;j<100&&lv.Items.Count!=3;j++)tick(50);
Func<string[]> order=()=>lv.Items.Cast<ListViewItem>().Select(i=>(string)i.Tag).ToArray();
if(!order().SequenceEqual(new[]{late,middle,early}))return 3;
typeof(ListView).GetMethod("OnColumnClick",flags).Invoke(lv,new object[]{new ColumnClickEventArgs(0)});
if(!order().SequenceEqual(new[]{early,middle,late}))return 4;
Console.WriteLine("PASS dates");
var menu=lv.ContextMenuStrip;
Func<string,ToolStripMenuItem> find=k=>menu.Items.OfType<ToolStripMenuItem>().Single(x=>x.Text.StartsWith(k));
lv.Items[0].Selected=true;lv.Items[1].Selected=true;menu.Show(lv,12,30);tick(80);
if(find("打开").Enabled||!find("删除").Enabled||!find("复制完整").Enabled||find("导入").DropDownItems.Count!=4)return 5;
menu.Close();tick(80);Console.WriteLine("PASS multi and REAPER");
bool preview=false;using(var timer=new Timer{Interval=50}){
timer.Tick+=(s,e)=>{foreach(Form w in Application.OpenForms.Cast<Form>().ToArray())if(w.Modal){preview=w.Text.Contains("电脑清理");((Button)w.CancelButton).PerformClick();}};
System.Threading.SynchronizationContext.SetSynchronizationContext(new WindowsFormsSynchronizationContext());timer.Start();find("删除").PerformClick();for(int j=0;j<150&&!lv.Enabled;j++)tick(50);timer.Stop();}
if(!preview||!File.Exists(late)||!File.Exists(middle)||!lv.Enabled)return 6;
Console.WriteLine("PASS cancel");
var type=t.GetNestedType("Asset92",flags);var x1=Activator.CreateInstance(type,new object[]{dir,"测试",DateTime.Now,true});
bool rejected=false;try{t.GetMethod("Prepare129",flags).Invoke(null,new object[]{x1,new List<string>{dir}});}catch(TargetInvocationException ex){rejected=ex.InnerException is IOException;}
if(!rejected)return 7;
Console.WriteLine("PASS protected folder");
find("批量重命名").PerformClick();tick(150);if(!panes["批量改名"].Visible)return 8;
Console.WriteLine("PASS rename");a.Close();return 0;}catch(Exception e){Console.WriteLine(e);return 9;}}}



