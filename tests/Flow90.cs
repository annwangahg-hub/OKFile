using System;using System.Reflection;using System.IO;using System.Windows.Forms;using System.Linq;using System.Collections.Generic;using System.Diagnostics;using System.Drawing;
class Smoke{
static void inventory(Form a,string page){
var rows=walk(a).OfType<ButtonBase>().Where(b=>b.Visible).Select(b=>page+" | "+b.Text.Trim().Replace("\r"," ").Replace("\n"," ")).Distinct();
File.AppendAllLines("buttons.txt",rows);
}
static IEnumerable<Control> walk(Control c){foreach(Control k in c.Controls){yield return k;foreach(var z in walk(k))yield return z;}}
static void tick(int ms){var sw=Stopwatch.StartNew();while(sw.ElapsedMilliseconds<ms){Application.DoEvents();System.Threading.Thread.Sleep(10);}}
[STAThread]static int Main(string[] args){if(args.Length>0){Console.WriteLine(args[0]);return (int)Assembly.LoadFrom("OKFile.exe").EntryPoint.Invoke(null,new object[]{args});}
AppDomain.CurrentDomain.UnhandledException+=(sender,args90)=>{var err=(Exception)args90.ExceptionObject;Console.WriteLine("FATAL "+err.GetType().Name+" "+err.Message);Console.WriteLine(err.StackTrace);};Control.CheckForIllegalCrossThreadCalls=true;Application.SetUnhandledExceptionMode(UnhandledExceptionMode.ThrowException);Application.EnableVisualStyles();int code=99;var pump=new Timer{Interval=15};pump.Tick+=(sender90,arg90)=>{pump.Stop();try{code=Start90();}finally{Application.ExitThread();}};pump.Start();Application.Run();return code;}static int Start90(){
try{
var t=Assembly.LoadFrom("OKFile.exe").GetType("OKFile");var flags=BindingFlags.Instance|BindingFlags.NonPublic|BindingFlags.Static;
var d=Directory.CreateDirectory(Path.GetFullPath(Guid.NewGuid().ToString("N"))).FullName;
t.GetField("home",flags).SetValue(null,d);var a=(Form)Activator.CreateInstance(t,true);a.Opacity=0;a.Show();tick(50);
var path=Path.Combine(d,"sample.png");using(var b=new Bitmap(40,40))b.Save(path,System.Drawing.Imaging.ImageFormat.Png);
File.WriteAllText(Path.Combine(d,"downloads6.txt"),"2026-12-28 10:00:00\t已接收\t"+path+"\t");
t.GetMethod("Init080",flags).Invoke(a,null);var nav=(Dictionary<string,Button>)t.GetField("nav080",flags).GetValue(a);var panes=(Dictionary<string,Form>)t.GetField("panes080",flags).GetValue(a);
var links=(FlowLayoutPanel)t.GetField("links080",flags).GetValue(a);
var log=new HashSet<string>();int n=0;
Action<Button> tap=b=>{if(!b.Visible||!b.Enabled)throw new Exception("hidden "+b.Text);log.Add(b.Text.Trim());n++;if(n%25==0)Console.WriteLine(n+" "+b.Text+" handles "+Process.GetCurrentProcess().HandleCount);b.PerformClick();};
Action<string> go=k=>{tap(nav[k]);tick(25);};
Action<string> top=k=>{tap(links.Controls.OfType<Button>().Single(b=>b.Text==k));tick(35);};
go("暂存篮");go("文件搜索");t.GetMethod("Hub",flags).Invoke(a,new object[]{4});tick(80);if(!panes["工具中心"].Visible)throw new Exception("hidden basket");Console.WriteLine("basket shortcut OK");
var lab=Directory.CreateDirectory(Path.Combine(d,"fake")).FullName;
var holder=t.GetField("sources",flags);holder.SetValue(a,new List<string>{lab});
var menu=(ComboBox)t.GetField("page6",flags).GetValue(a);
var hub=panes["工具中心"];var seen=new HashSet<string>();
Action<Control,string[]> taps=(parent,safe)=>{foreach(var b in walk(parent).OfType<Button>().Where(b=>b.Visible&&b.Enabled&&safe.Contains(b.Text)).ToArray()){seen.Add(b.Text);tap(b);tick(12);}};
for(int j=0;j<2;j++){
for(int k=0;k<menu.Items.Count;k++){
menu.SelectedIndex=k;tick(75);
taps(hub,new[]{"刷新","定位","移出暂存","解压选中项","●","取消收藏","打开目录","加入暂存","查看来源与详情","核对并回收 ZIP","暂停 / 继续","停止索引"});
tick(25);
}
go("工具中心");top("文件助手");var tool=panes["文件助手"];
var nav2=walk(tool).OfType<ListBox>().First();foreach(var input in walk(tool).OfType<TextBox>())if(input.Text.Length>0)input.Text=lab;
for(int k=0;k<nav2.Items.Count;k++){
nav2.SelectedIndex=k;tick(35);
taps(tool,new[]{"全选","反选","停止","清空","取消全选","预览对照图"});
}
go("首页");go("下载管理");
var download=panes["下载管理"];var tabs=walk(download).OfType<TabControl>().First();tabs.SelectedIndex=1;
foreach(var cb in walk(download).OfType<CheckBox>().Where(b=>b.Visible)){bool prev=cb.Checked;cb.Checked=!prev;cb.Checked=prev;}
var watcher=walk(download).OfType<CheckBox>().First(b=>b.Text=="启用下载监听");watcher.Checked=false;
taps(download,new[]{"移出监听","保存设置"});tick(100);
Console.WriteLine("after download save active="+t.GetField("active080",flags).GetValue(a)+" closed="+download.IsDisposed);
if(!download.IsDisposed)return 14;
go("下载管理");if(panes["下载管理"]==download)return 15;
go("工具中心");
}
Console.WriteLine("flow clicks="+n+" "+String.Join(",",seen));
a.Close();return 0;}catch(Exception e){Console.WriteLine(e.GetBaseException());return 9;}}}
