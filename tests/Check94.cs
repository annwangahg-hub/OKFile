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
walk(clean).OfType<NumericUpDown>().First().Value=2;
click("扫描分析");tick(300);
var old=walk(clean).OfType<Button>().First(b=>b.Text.StartsWith("旧版本"));
for(int i=0;i<120&&!lv.Enabled;i++)tick(100);
if(!lv.Enabled||!old.Enabled)throw new Exception("scan timeout");
click("旧版本");tick(250);
walk(clean).OfType<CheckBox>().Single(b=>b.Text=="只看文件夹").Checked=true;tick(120);foreach(ListViewItem row in lv.Items)Console.WriteLine(row.SubItems[1].Text+" "+row.SubItems[3].Text);
if(lv.Items.Count!=4)return 42;
click("全选");tick(200);
if(lv.CheckedItems.Count!=1||lv.CheckedItems[0].SubItems[1].Text!="OKFile-0.5.5-win64")return 43;
click("反选");tick(150);if(lv.CheckedItems.Count!=0)return 44;
Console.WriteLine("PASS select and invert");
var manual=lv.Items.Cast<ListViewItem>().First(r=>r.SubItems[1].Text=="回包_v1");manual.Checked=true;tick(100);if(!manual.Checked)return 45;manual.Checked=false;
Console.WriteLine("PASS manual");
walk(clean).OfType<CheckBox>().Single(b=>b.Text=="只看文件夹").Checked=false;
click("重复文件");tick(150);click("全选");tick(100);
if(lv.CheckedItems.Count==0)throw new Exception("no duplicate");
var tm=new Timer{Interval=50};bool preview=false;
tm.Tick+=(o,e)=>{foreach(var form in Application.OpenForms.Cast<Form>().ToArray()){
var go=walk(form).OfType<Button>().FirstOrDefault(k=>k.DialogResult==DialogResult.OK&&k.Visible&&k.Enabled&&k.Text.Contains("回收"));
if(go!=null){tm.Stop();preview=true;go.PerformClick();return;}}};
tm.Start();click("预览移至回收站");tm.Stop();if(!preview)return 46;
var stop=walk(clean).OfType<Button>().First(b=>b.Text.StartsWith("停止"));if(!stop.Enabled)return 47;stop.PerformClick();tick(900);
if(!File.Exists(wav)||!File.Exists(Path.Combine(fixture,"样本 (1).wav"))||!old.Enabled)return 48;
Console.WriteLine("PASS stop review before recycle");
nav["文件搜索"].PerformClick();tick(100);walk(a).OfType<Button>().First(b=>b.Visible&&b.Text=="全盘搜索").PerformClick();tick(200);
var quick=(Form)t.GetField("quick",flags).GetValue(a);if(!quick.Controls.OfType<CheckBox>().Single().Checked)return 49;quick.Close();Console.WriteLine("PASS toolbar");a.Close();return 0;}catch(Exception e){Console.WriteLine(e);return 9;}}}





