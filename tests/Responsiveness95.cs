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
var path=Path.Combine(d,"sample.png");using(var b=new Bitmap(40,40))b.Save(path,System.Drawing.Imaging.ImageFormat.Png);
File.WriteAllText(Path.Combine(d,"downloads6.txt"),"2026-12-28 10:00:00\t已接收\t"+path+"\t");
var wx=Directory.CreateDirectory(Path.Combine(d,"WXWork","123","Cache","File","2026-12")).FullName;
var folder=Directory.CreateDirectory(Path.Combine(wx,"sample (2)")).FullName;
var wav=Path.Combine(folder,"boss_v2.wav");var video=Path.Combine(folder,"boss_v2.mp4");
File.WriteAllText(wav,"new");File.WriteAllText(video,"vid");File.WriteAllText(Path.Combine(wx,"boss_v1.wav"),"old");
File.WriteAllLines(Path.Combine(d,"wx90.txt"),new[]{Path.Combine(d,"WXWork")});
File.WriteAllText(Path.Combine(d,"downloads6.txt"),"2026-12-29 10:00:00\t已解压\t"+Path.Combine(wx,"sample.zip")+"\t "+folder);
for(int i=0;i<5000;i++)File.WriteAllText(Path.Combine(wx,"step"+i+".wav"),"x");t.GetMethod("Init080",flags).Invoke(a,null);
var nav=(Dictionary<string,Button>)t.GetField("nav080",flags).GetValue(a);var panes=(Dictionary<string,Form>)t.GetField("panes080",flags).GetValue(a);
var verbs=(string[])t.GetField("verbs",flags).GetValue(null);
for(int i=0;i<verbs.Length;i++)verbs[i]=@"Software\OKFileTest\"+Guid.NewGuid().ToString("N");
t.GetField("hot",flags).SetValue(a,false);t.GetField("switch63",flags).SetValue(a,new ToolStripMenuItem());
var watch=Stopwatch.StartNew();long last=0,gap=0;int beats=0;
using(var pulse=new Timer{Interval=25}){
pulse.Tick+=(o,e)=>{long now=watch.ElapsedMilliseconds;gap=Math.Max(gap,now-last);last=now;beats++;};pulse.Start();
nav["下载管理"].PerformClick();tick(200);
var tab=walk(panes["下载管理"]).OfType<TabControl>().First().SelectedTab;
var lv=walk(tab).OfType<ListView>().Single();
for(int j=0;j<300&&lv.Items.Count<200;j++)tick(50);
if(lv.Items.Count<200)throw new Exception("no download rows "+lv.Items.Count);
Console.WriteLine("rows="+lv.Items.Count+" load="+watch.ElapsedMilliseconds+"ms");
var input=walk(tab).OfType<TextBox>().First();
var timer=Stopwatch.StartNew();
for(int j=0;j<16;j++)input.Text="step"+j;
Console.WriteLine("typing="+timer.ElapsedMilliseconds+"ms");tick(400);input.Clear();tick(300);
for(int i=0;i<8;i++){
nav["设置"].PerformClick();tick(60);
var f=panes["设置"];var box=f.Controls.OfType<CheckBox>().First(b=>b.Text.Contains("资源管理器")&&b.Text.Contains("右键"));
if(box.Checked)throw new Exception("test keys not isolated");
box.Checked=true;box.Checked=false;
var before=t.GetField("queue",flags).GetValue(a);
f.Controls.OfType<Button>().Single(b=>b.Text=="保存设置").PerformClick();
for(int k=0;k<150&&!f.IsDisposed;k++)tick(20);
if(!f.IsDisposed)throw new Exception("save timeout");
if(before!=t.GetField("queue",flags).GetValue(a)){if(t.Assembly.GetName().Version.Build>=5)return 10;Console.WriteLine("watchers reset");}
nav["下载管理"].PerformClick();tick(70);}
tick(200);pulse.Stop();
Console.WriteLine("beats="+beats+" maxGapMs="+gap);if(gap>1800||beats<10)return 7;
}
a.Close();return 0;}catch(Exception e){Console.WriteLine(e);return 9;}}}

