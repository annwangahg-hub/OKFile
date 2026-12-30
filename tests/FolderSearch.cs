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
var fixture=Path.GetFullPath(Path.Combine("..","folderQA-"+Guid.NewGuid().ToString("N")));
for(int i=0;i<153;i++)Directory.CreateDirectory(Path.Combine(fixture,"empty"+i));
foreach(string name in new[]{"Human Foley Armor Movement","Mantrika Easy Setup","REAPER","素材中文"})File.WriteAllText(Path.Combine(Directory.CreateDirectory(Path.Combine(fixture,name)).FullName,"demo.wav"),"sound");
t.GetMethod("Go080",flags).Invoke(a,new object[]{"电脑清理",new Action(()=>t.GetMethod("CleanupAt",flags).Invoke(a,new object[]{fixture}))});tick(1800);
var clean=panes["电脑清理"];Action<string> click=x=>walk(clean).OfType<Button>().First(b=>b.Text.StartsWith(x)).PerformClick();
var lv=walk(clean).OfType<ListView>().First();var box=(TextBox)walk(clean).First(c=>c.Name=="cleanupSearch");
Action<string> search=q=>{box.Text=q;tick(310);Console.WriteLine(q+" "+lv.Items.Count+" checked="+lv.CheckedItems.Count);};
Func<string,ListViewItem> folder=n=>lv.Items.Cast<ListViewItem>().First(x=>x.SubItems[1].Text==n);
search("foLEY");var row=folder("Human Foley Armor Movement");var y=row.Bounds.Top+row.Bounds.Height/2;var checkX=Enumerable.Range(0,50).First(k=>lv.HitTest(k,y).Location==ListViewHitTestLocations.StateImage);var xy=new IntPtr((y<<16)|checkX);SendMessage(lv.Handle,513,new IntPtr(1),xy);SendMessage(lv.Handle,514,IntPtr.Zero,xy);tick(50);Console.WriteLine("checkbox click="+row.Checked);if(lv.CheckedItems.Count!=1)return 10;
search("中文");folder("素材中文").Checked=true;search("foley");if(lv.CheckedItems.Count!=1)return 11;
bool swap=false,preview=false;using(var timer=new Timer{Interval=100}){timer.Tick+=(s,e)=>{foreach(Form dialog in Application.OpenForms.Cast<Form>().ToArray())if(dialog.Modal){if(dialog.Text.Contains("选择保留副本")){var pick=walk(dialog).OfType<ComboBox>().Single();swap=pick.Items.Count==1&&pick.Text.Contains("Mantrika");dialog.DialogResult=swap?DialogResult.OK:DialogResult.Cancel;return;}preview=walk(dialog).OfType<Button>().Any(b=>b.Text.Contains("(1)"));dialog.DialogResult=DialogResult.Cancel;}};timer.Start();click("预览移至回收站");for(int j=0;j<80&&!preview;j++)tick(100);}
Console.WriteLine("single preview "+preview);if(!swap||!preview||!Directory.Exists(Path.Combine(fixture,"Human Foley Armor Movement")))return 12;
walk(clean).OfType<CheckBox>().First(b=>b.Text=="显示受保护项").Checked=true;search("REAPER");folder("REAPER").Checked=true;if(lv.CheckedItems.Count!=0)return 13;
search("NO_MATCH_123");if(lv.Items.Count!=0)return 14;
click("×");tick(200);if(lv.Items.Count!=150)return 15;click("下一页");tick(100);if(lv.CheckedItems.Count!=2)return 16;
click("清空");search("Mantrika");row=folder("Mantrika Easy Setup");row.Checked=true;row.Checked=false;if(lv.CheckedItems.Count!=0)return 17;
var pt=row.Bounds;typeof(ListView).GetMethod("OnMouseDoubleClick",flags).Invoke(lv,new object[]{new MouseEventArgs(MouseButtons.Left,2,60,pt.Top+5,0)});tick(1200);
Console.WriteLine("entered "+box.Text+" count "+lv.Items.Count);if(box.Text!=""||folder("demo.wav")==null)return 18;
a.Close();return 0;
}catch(Exception ex){Console.WriteLine(ex.GetBaseException());return 9;}}}



