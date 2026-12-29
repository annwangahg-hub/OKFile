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
for(int i=0;i<320;i++)File.WriteAllText(Path.Combine(wx,"step"+i+".wav"),"x");t.GetMethod("Init080",flags).Invoke(a,null);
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
int clicks=0,dialogs=0;
var user=Process.GetCurrentProcess();
using(var close=new Timer{Interval=30}){
close.Tick+=(o,e)=>{var h=GetActiveWindow();var cls=new System.Text.StringBuilder(64);GetClassName(h,cls,64);if(cls.ToString()!="#32770")return;int pid;GetWindowThreadProcessId(h,out pid);if(pid==user.Id){dialogs++;PostMessage(h,0x10,IntPtr.Zero,IntPtr.Zero);}};
close.Start();
for(int k=0;k<12;k++){
 a.Location=new Point(35+k,50+k);
 a.ClientSize=new Size(1040+k*12,690+k*5);
 foreach(var b in walk(tab).OfType<Button>().Where(b=>b.Visible&&b.Enabled).ToArray()){
 if(k==0&&new[]{"导入 REAPER","预览","展开 / 收起","对比版本","永久保存","解压","标为已处理","定位"}.Contains(b.Text)){
 lv.SelectedItems.Clear();Console.WriteLine("empty: "+b.Text);b.PerformClick();tick(60);clicks++;}
 if(new[]{"收藏 / 取消","标为已处理","恢复待处理"}.Contains(b.Text)){
 if(lv.Items.Count==0)throw new Exception("empty rows");
 lv.Items[0].Selected=true;b.PerformClick();tick(25);clicks++;}
 }
 foreach(var combo in walk(tab).OfType<ComboBox>()){for(int j=0;j<combo.Items.Count;j++){combo.SelectedIndex=j;tick(10);clicks++;}combo.SelectedIndex=0;}
 tick(170);
 nav["文件搜索"].PerformClick();tick(30);
 t.GetMethod("Quick",flags).Invoke(a,null);tick(45);
 var quick=(Form)t.GetField("quick",flags).GetValue(a);
 var q=quick.Controls.OfType<TextBox>().First();q.Text="脚步 "+k;
 var l=quick.Controls.OfType<ListView>().First();
 l.ContextMenuStrip.Show(l,1,1);tick(20);l.ContextMenuStrip.Close();
 quick.Close();tick(30);
 nav["下载管理"].PerformClick();tick(50);
 Console.WriteLine("round="+k+" handles="+user.HandleCount);user.Refresh();
 }
 close.Stop();}
 pulse.Stop();Console.WriteLine("actions="+clicks+" dialogs="+dialogs+" beats="+beats+" maxGapMs="+gap);
 if(gap>=1800||beats<50||clicks<100)return 6;
 }
 a.Close();return 0;}catch(Exception e){Console.WriteLine(e);return 9;}}
 [System.Runtime.InteropServices.DllImport("user32.dll")]static extern IntPtr GetActiveWindow(); [System.Runtime.InteropServices.DllImport("user32.dll")]static extern int GetClassName(IntPtr h,System.Text.StringBuilder b,int n);
 [System.Runtime.InteropServices.DllImport("user32.dll")]static extern int GetWindowThreadProcessId(IntPtr h,out int pid);
 [System.Runtime.InteropServices.DllImport("user32.dll")]static extern bool PostMessage(IntPtr h,int m,IntPtr w,IntPtr l);
}

