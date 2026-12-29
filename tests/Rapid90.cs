using System;using System.Reflection;using System.IO;using System.Windows.Forms;using System.Linq;using System.Collections.Generic;using System.Diagnostics;using System.Drawing;
class Smoke{
static void inventory(Form a,string page){
var rows=walk(a).OfType<ButtonBase>().Where(b=>b.Visible).Select(b=>page+" | "+b.Text.Trim().Replace("\r"," ").Replace("\n"," ")).Distinct();
File.AppendAllLines("buttons.txt",rows);
}
static IEnumerable<Control> walk(Control c){foreach(Control k in c.Controls){yield return k;foreach(var z in walk(k))yield return z;}}
static void tick(int ms){var sw=Stopwatch.StartNew();while(sw.ElapsedMilliseconds<ms){Application.DoEvents();System.Threading.Thread.Sleep(10);}}
[STAThread]static int Main(string[] args){if(args.Length>0){Console.WriteLine(args[0]);return (int)Assembly.LoadFrom("OKFile.exe").EntryPoint.Invoke(null,new object[]{args});}
AppDomain.CurrentDomain.UnhandledException+=(sender,args90)=>{var err=(Exception)args90.ExceptionObject;Console.WriteLine("FATAL "+err.GetType().Name+" "+err.Message);Console.WriteLine(err.StackTrace);};Control.CheckForIllegalCrossThreadCalls=true;Application.EnableVisualStyles();Application.SetUnhandledExceptionMode(UnhandledExceptionMode.ThrowException);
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
var names=new[]{"桌面分区","临时区","文件去向","时间线","企业微信附件","WAV 检查","台词核对","回包对比","路径收藏","待处理"};
for(int r=0;r<5;r++){
for(int i=0;i<10;i++){
go(i<4?"首页":i==4||i==9?"下载管理":i==8?"收藏夹":"工具中心");
top(names[i]);if(i==4||i==9){if(!panes["下载管理"].Visible)throw new Exception("download route");continue;}var f=(Form)t.GetField("desk90",flags).GetValue(a);f.Opacity=0;var pages=(ComboBox)t.GetField("pages90",flags).GetValue(a);
if(!f.Visible||pages.SelectedIndex!=i)throw new Exception("wrong page "+i);
var controls=walk(f).OfType<Button>().Where(b=>b.Visible).ToList();
foreach(var b in controls.Where(b=>b.Text=="刷新"||b.Text=="停止"))tap(b);
if(r==0)foreach(var b in controls)if(!b.Parent.ClientRectangle.Contains(b.Bounds))Console.WriteLine("clipped "+i+" "+b.Text);
if(i%2==0)tap(controls.Single(b=>b.Text=="关闭"));tick(20);
}
go("下载管理");var tab=walk(panes["下载管理"]).OfType<TabControl>().First();
for(int j=0;j<tab.TabCount;j++){tab.SelectedIndex=j;tick(30);foreach(var cb in walk(tab.SelectedTab).OfType<CheckBox>().Where(q=>q.Visible)){bool was=cb.Checked;cb.Checked=!was;cb.Checked=was;log.Add(cb.Text);}}
tab.SelectedIndex=0;
go("设置");foreach(var cb in walk(panes["设置"]).OfType<CheckBox>()){bool was=cb.Checked;cb.Checked=!was;cb.Checked=was;log.Add(cb.Text);}
GC.Collect();GC.WaitForPendingFinalizers();go("首页");go("首页");go("暂存篮");go("收藏夹");go("工具中心");top("返回搜索");tick(80);
}
Console.WriteLine("clicks="+n+" labels="+log.Count);Console.WriteLine(String.Join(",",log));
var trayPanel=(Form)t.GetField("desk90",flags).GetValue(a);if(trayPanel!=null)trayPanel.Close();
a.Close();return 0;
}catch(Exception e){Console.WriteLine(e.GetBaseException().GetType().Name+" "+e.GetBaseException().Message+" "+e.GetBaseException().StackTrace);return 9;}}}


