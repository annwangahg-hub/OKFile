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
var fixture=Directory.CreateDirectory(Path.Combine("..","old92-"+Guid.NewGuid().ToString("N"))).FullName;
File.WriteAllText(Path.Combine(fixture,"project.rpp"),"");
foreach(var n in new[]{"OKFile-0.7.3-win64","OKFile-1.2.1-win64","OKLifeDesk-2.9-Windows","OKLifeDesk-2.9.2-Windows","OKView-1.2.2-Windows-x64","OKView-1.2.3-Windows-x64"}){
var dir=Directory.CreateDirectory(Path.Combine(fixture,n)).FullName;
if(n.Contains("0.7.3"))File.Copy("OKFile.exe",Path.Combine(dir,"OKFile.exe"));else File.WriteAllText(Path.Combine(dir,"sample.txt"),"sample");}t.GetMethod("Go080",flags).Invoke(a,new object[]{"电脑清理",new Action(()=>t.GetMethod("CleanupAt",flags).Invoke(a,new object[]{fixture}))});tick(1800);
var clean=panes["电脑清理"];Action<string> click=x=>walk(clean).OfType<Button>().First(b=>b.Text.StartsWith(x)).PerformClick();
var lv=walk(clean).OfType<ListView>().First();var box=(TextBox)walk(clean).First(c=>c.Name=="cleanupSearch");
walk(clean).OfType<NumericUpDown>().First().Value=2;
click("扫描分析");tick(300);
var old=walk(clean).OfType<Button>().First(b=>b.Text.StartsWith("旧版本"));
for(int i=0;i<120&&!lv.Enabled;i++)tick(100);
if(!lv.Enabled||!old.Enabled)throw new Exception("scan timeout");
click("旧版本");tick(250);
walk(clean).OfType<CheckBox>().Single(b=>b.Text=="只看文件夹").Checked=true;tick(120);foreach(ListViewItem row in lv.Items)Console.WriteLine(row.SubItems[1].Text+" "+row.SubItems[3].Text);
var names=lv.Items.Cast<ListViewItem>().Select(z=>z.SubItems[1].Text).ToList();
if(!names.Contains("OKView-1.2.2-Windows-x64")||!names.Contains("OKLifeDesk-2.9-Windows")||!names.Contains("OKFile-1.2.1-win64")||!names.Contains("OKFile-0.7.3-win64")||names.Contains("OKView-1.2.3-Windows-x64"))return 42;
click("全选");tick(200);if(lv.CheckedItems.Count!=0)return 43;
Console.WriteLine("PASS protected rows");a.Close();return 0;}catch(Exception e){Console.WriteLine(e);return 9;}}}
