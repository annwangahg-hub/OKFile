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
foreach(var n in new[]{"OKFile-0.5.5-win64","OKFile-0.6.0-win64","OKFile-0.6.1-win64","回包_v1","回包_v2","音效-1.0","音效-2.0"}){
var dir=Directory.CreateDirectory(Path.Combine(fixture,n)).FullName;File.WriteAllText(Path.Combine(dir,n.StartsWith("OKFile")?"OKFile.exe":"file.wav"),"sample");}
var wav=Path.Combine(fixture,"样本.wav");File.WriteAllBytes(wav,new byte[16777216]);File.Copy(wav,Path.Combine(fixture,"样本 (1).wav"));
var paths=new List<string>();var disk=t.GetMethod("Disk94",flags);
disk.Invoke(null,new object[]{new[]{fixture},"回包",System.Threading.CancellationToken.None,new Action<string[]>(r=>paths.AddRange(r))});
if(paths.Count!=2)throw new Exception("directory search");
paths.Clear();disk.Invoke(null,new object[]{new[]{fixture},"file.WAV",System.Threading.CancellationToken.None,new Action<string[]>(r=>paths.AddRange(r))});
if(paths.Count!=4)throw new Exception("recursive search "+paths.Count);
Console.WriteLine("PASS disk");
t.GetMethod("Go080",flags).Invoke(a,new object[]{"电脑清理",new Action(()=>t.GetMethod("CleanupAt",flags).Invoke(a,new object[]{fixture}))});tick(1800);
var clean=panes["电脑清理"];Action<string> click=x=>walk(clean).OfType<Button>().First(b=>b.Text.StartsWith(x)).PerformClick();
var lv=walk(clean).OfType<ListView>().First();var box=(TextBox)walk(clean).First(c=>c.Name=="cleanupSearch");
for(int i=0;i<160&&!lv.Enabled;i++)tick(100);
click("重复文件");click("全选");tick(600);if(lv.CheckedItems.Count<1)return 2;
var name=lv.CheckedItems.Cast<ListViewItem>().Select(i=>i.SubItems[4].Text).First(p=>p.Contains("样本"));box.Text="样本";tick(900);a.Close();tick(350);
for(int r=0;r<2;r++){
if(r==1)File.AppendAllText(name,"changed");
a=(Form)Activator.CreateInstance(t,true);a.Opacity=0;a.Show();tick(100);t.GetMethod("Init080",flags).Invoke(a,null);
t.GetMethod("Go080",flags).Invoke(a,new object[]{"电脑清理",new Action(()=>t.GetMethod("CleanupAt",flags).Invoke(a,new object[]{fixture}))});
panes=(Dictionary<string,Form>)t.GetField("panes080",flags).GetValue(a);clean=panes["电脑清理"];lv=walk(clean).OfType<ListView>().First();box=(TextBox)walk(clean).First(c=>c.Name=="cleanupSearch");
tick(120);for(int i=0;i<160&&!lv.Enabled;i++)tick(100);
Console.WriteLine("reload "+r+" rows="+lv.Items.Count+" checked="+lv.CheckedItems.Count+" filter="+box.Text);
if(!lv.Enabled||box.Text!="样本"||lv.CheckedItems.Count!=(1-r))return 3+r;
a.Close();tick(400);}
return 0;}catch(Exception e){Console.WriteLine(e);return 9;}}}
