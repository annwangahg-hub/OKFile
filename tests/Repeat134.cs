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
var name=lv.CheckedItems.Cast<ListViewItem>().Select(i=>i.SubItems[4].Text).First(p=>p.Contains("样本"));box.Text="样本";tick(900);System.Threading.SynchronizationContext.SetSynchronizationContext(new WindowsFormsSynchronizationContext());
var menu=lv.ContextMenuStrip;
Action show=()=>{menu.Show(lv,60,45);tick(100);if(!menu.Visible)throw new Exception("menu unavailable");};
Func<string,ToolStripItem> entry=k=>menu.Items.Cast<ToolStripItem>().Single(z=>z.Available&&z.Text.StartsWith(k));
Action<string> act=k=>{var z=entry(k);if(!z.Enabled)throw new Exception(k);menu.Close();z.PerformClick();tick(120);};
Action wait=()=>{tick(200);for(int j=0;j<150&&!lv.Enabled;j++)tick(100);if(!lv.Enabled)throw new Exception("timeout");};
Action<int> right=i=>{var bounds=lv.Items[i].Bounds;typeof(ListView).GetMethod("OnMouseDown",flags).Invoke(lv,new object[]{new MouseEventArgs(MouseButtons.Right,1,80,bounds.Top+5,0)});show();};
for(int iteration=0;iteration<5;iteration++){right(0);if(menu.Items[0].Text!="打开"||!menu.Items[0].Enabled)return 30;
entry("快速预览");entry("Windows 属性");entry("定位保留项");
bool detail=false;
using(var tm=new Timer{Interval=60}){
tm.Tick+=(s,e)=>{foreach(Form w in Application.OpenForms.Cast<Form>().ToArray())if(w.Text=="清理详情"){
var txt=w.Controls.OfType<TextBox>().Single().Text;if(txt.Contains("正在读取"))continue;detail=txt.Contains(name)&&txt.Contains("SHA-256")&&txt.Contains("保留项")&&txt.Contains("修改");w.Close();}};
tm.Start();act("查看详情");for(int j=0;j<50&&!detail;j++)tick(100);tm.Stop();}
if(!detail)return 31;a.Activate();lv.Focus();tick(400);
Console.WriteLine("PASS file open entry, preview entry, properties entry and details");
}right(0);entry("对比副本");act("取消勾选");if(lv.CheckedItems.Count!=0)return 12;
right(0);act("勾选选中行");if(lv.CheckedItems.Count!=1)return 13;
click("刷新");wait();if(box.Text!="样本"||lv.CheckedItems.Count!=1||lv.Items.Count!=1)return 14;
Console.WriteLine("PASS toggle, refresh and preserve");
right(0);
System.Threading.SynchronizationContext.SetSynchronizationContext(new WindowsFormsSynchronizationContext());bool preview=false;
using(var timer=new Timer{Interval=60}){
timer.Tick+=(s,e)=>{foreach(Form w in Application.OpenForms.Cast<Form>().ToArray())if(w.Modal&&w.Text.Contains("电脑清理")){preview=true;((Button)w.CancelButton).PerformClick();}};
timer.Start();act("移至回收站");wait();timer.Stop();}
if(!preview||!File.Exists(name))return 21;
Console.WriteLine("PASS right click recycle cancel");
right(0);act("忽略");if(lv.Items.Count!=0)return 15;
show();act("恢复显示");if(lv.Items.Count!=1)return 16;
right(0);act("勾选选中行");File.AppendAllText(name,"change");show();act("刷新");wait();if(lv.CheckedItems.Count!=0||lv.Items.Count!=0)return 17;
Console.WriteLine("PASS ignore restore changed");
box.Clear();tick(500);click("全部");tick(100);
var only=walk(clean).OfType<CheckBox>().Single(b=>b.Text=="只看文件夹");only.Checked=true;tick(100);
if(lv.Items.Count<2)return 18;
lv.Items[0].Selected=true;right(1);if(lv.SelectedIndices.Count!=1||!lv.Items[1].Selected)return 19;entry("打开（进入文件夹");menu.Close();
lv.Items[0].Selected=true;right(1);entry("比较两个");menu.Close();
lv.SelectedItems.Clear();right(0);var opened=lv.Items[0].SubItems[4].Text;act("打开（进入文件夹");tick(900);
File.WriteAllText(Path.Combine(opened,"fresh.txt"),"a");
typeof(Form).GetMethod("OnKeyDown",flags).Invoke(clean,new object[]{new KeyEventArgs(Keys.F5)});wait();
if(!lv.Items.Cast<ListViewItem>().Any(i=>i.SubItems[1].Text=="fresh.txt"))return 20;
Console.WriteLine("PASS targeting multi folder F5");
a.Close();return 0;}catch(Exception e){Console.WriteLine(e);return 9;}}}






