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
t.GetField("home",flags).SetValue(null,d);var a=(Form)Activator.CreateInstance(t,true);a.Opacity=0;a.Show();a.Hide();a.Show();tick(50);
var path=Path.Combine(d,"sample.png");using(var b=new Bitmap(40,40))b.Save(path,System.Drawing.Imaging.ImageFormat.Png);
File.WriteAllText(Path.Combine(d,"downloads6.txt"),"2026-12-28 10:00:00\t已接收\t"+path+"\t");
t.GetMethod("Init080",flags).Invoke(a,null);var nav=(Dictionary<string,Button>)t.GetField("nav080",flags).GetValue(a);var panes=(Dictionary<string,Form>)t.GetField("panes080",flags).GetValue(a);
var fixture=Directory.CreateDirectory(Path.Combine("..","old92-"+Guid.NewGuid().ToString("N"))).FullName;
var wav=Path.Combine(fixture,"A.wav");File.WriteAllText(wav,"one");
File.WriteAllText(Path.Combine(fixture,"data.json"),"two");
File.WriteAllText(Path.Combine(fixture,"system.sys"),"protected");
File.WriteAllText(Path.Combine(fixture,"test.docx"),"document");
File.WriteAllText(Path.Combine(fixture,"plain.txt"),"hello");
var sub=Directory.CreateDirectory(Path.Combine(fixture,"folder")).FullName;
File.WriteAllText(Path.Combine(sub,"inside.txt"),"inside");
t.GetMethod("Go080",flags).Invoke(a,new object[]{"电脑清理",new Action(()=>t.GetMethod("CleanupAt",flags).Invoke(a,new object[]{fixture}))});tick(750);
var clean=panes["电脑清理"];Action<string> click=x=>{var b=walk(clean).OfType<Button>().First(u=>u.Text.StartsWith(x));Console.WriteLine(x+" visible "+b.Visible+" enabled "+b.Enabled+" active="+t.GetField("active080",flags).GetValue(a));if(!b.Enabled)throw new Exception("disabled "+x);b.PerformClick();};
var lv=walk(clean).OfType<ListView>().First();
Func<string,CheckBox> box=x=>walk(clean).OfType<CheckBox>().Single(k=>k.Text==x);
Func<string,ListViewItem> row=x=>lv.Items.Cast<ListViewItem>().FirstOrDefault(k=>k.SubItems[1].Text==x);
Action<bool,string> check=(ok,msg)=>{if(!ok)throw new Exception(msg);};
click("扫描分析");tick(400);for(int i=0;i<120&&!lv.Enabled;i++)tick(100);
var all=walk(clean).OfType<Button>().First(b=>b.Text.StartsWith("全选"));for(int i=0;i<120&&!all.Enabled;i++)tick(100);check(all.Enabled,"controls did not recover");Console.WriteLine("disabled "+String.Join(",", clean.Controls.Cast<Control>().Where(c=>!c.Enabled).Select(c=>c.Text)));foreach(ListViewItem li in lv.Items)Console.WriteLine(li.SubItems[1].Text+" "+li.Text);
check(row("system.sys")==null&&row("A.wav")!=null,"visibility");
box("显示受保护项").Checked=true;
row("system.sys").Checked=true;check(!row("system.sys").Checked,"hard lock");
box("显示受保护项").Checked=false;
click("全选");check(!row("A.wav").Checked,"default");click("清空");
lv.SelectedItems.Clear();row("A.wav").Selected=true;lv.ContextMenuStrip.Show(lv,50,45);tick(100);var action133=lv.ContextMenuStrip.Items.Cast<ToolStripItem>().Single(x=>x.Available&&x.Text.StartsWith("勾选选中行"));lv.ContextMenuStrip.Close();action133.PerformClick();
check(row("A.wav").Checked,"unlock");click("清空");
box("普通文件管理模式").Checked=true;check(row("inside.txt")==null,"scope");
box("全选包含谨慎项").Checked=true;click("全选");
tick(80);foreach(ListViewItem it in lv.Items)Console.WriteLine(it.SubItems[1].Text+" "+it.Checked);foreach(var l in walk(clean).OfType<Label>())Console.WriteLine(l.Text);foreach(string n in new[]{"plain.txt","data.json","test.docx","A.wav","folder"})check(row(n).Checked,"bulk "+n);
click("反选");check(lv.CheckedItems.Count==0,"invert");
row("A.wav").Checked=true;
var tm=new Timer{Interval=80};bool preview=false;
tm.Tick+=(o,e)=>{foreach(Form win in Application.OpenForms.Cast<Form>().ToArray())if(win.Modal&&win.Text.Contains("电脑清理")){preview=true;win.DialogResult=DialogResult.Cancel;}};
tm.Start();click("预览移至回收站");tm.Stop();check(preview&&File.Exists(wav),"cancel");Console.WriteLine("PASS levels and review");
a.Dispose();return 0;}catch(Exception e){Console.WriteLine(e);return 9;}}}






