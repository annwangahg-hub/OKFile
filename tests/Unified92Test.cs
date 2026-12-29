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
t.GetMethod("Init080",flags).Invoke(a,null);
var nav=(Dictionary<string,Button>)t.GetField("nav080",flags).GetValue(a);var panes=(Dictionary<string,Form>)t.GetField("panes080",flags).GetValue(a);
nav["下载管理"].PerformClick();tick(700);
var tab=walk(panes["下载管理"]).OfType<TabControl>().First().SelectedTab;
var lv=walk(tab).OfType<ListView>().Single();
Action<string> tap=k=>{var b=walk(tab).OfType<Button>().First(x=>x.Text==k);if(!b.Visible||!b.Enabled)throw new Exception("button "+k);b.PerformClick();tick(120);};
Func<string,ListViewItem> row=p=>lv.Items.Cast<ListViewItem>().Single(x=>p.Equals(x.Tag));
tap("企业微信");
if(lv.Items.Count!=4||!row(wav).SubItems[5].Text.Contains("最新")||!row(video).SubItems[5].Text.Contains("配对"))throw new Exception("pair/version "+lv.Items.Count);
row(folder).Selected=true;tap("展开 / 收起");if(lv.Items.Count!=2)throw new Exception("fold");tap("展开 / 收起");if(lv.Items.Count!=4)throw new Exception("expand");
row(folder).Selected=false;row(wav).Selected=true;tap("收藏 / 取消");tap("收藏");if(lv.Items.Count!=1)throw new Exception("fav");
tap("标为已处理");tap("待处理");if(lv.Items.Count!=2)throw new Exception("done "+lv.Items.Count);
tap("全部下载");row(wav).Selected=true;tap("恢复待处理");tap("已解压");if(lv.Items.Count!=3)throw new Exception("extracted");
var search=walk(tab).OfType<TextBox>().Single();search.Text="v1";search.Text="v2.wav";for(int j=0;j<40&&lv.Items.Count!=1;j++)tick(20);if(lv.Items.Count!=1||!wav.Equals(lv.Items[0].Tag))throw new Exception("search");search.Clear();
tap("企业微信");row(wav).Selected=true;File.WriteAllText(Path.Combine(wx,"extra.wav"),"new");tick(5500);
if(lv.Items.Count!=5||!row(wav).Selected)throw new Exception("live update "+lv.Items.Count);
var dir=Directory.CreateDirectory(Path.Combine(d,"save")).FullName;
File.WriteAllText(Path.Combine(dir,"boss_v2.wav"),"kept");
var files=new[]{wav,video};
t.GetMethod("Save92",flags).Invoke(null,new object[]{dir,files});
if(File.ReadAllText(Path.Combine(dir,"boss_v2.wav"))!="kept"||File.ReadAllText(Path.Combine(dir,"boss_v2 (2).wav"))!="new"||!File.Exists(wav))throw new Exception("save");
var lua=(string)t.GetMethod("Batch92",flags).Invoke(null,new object[]{files,"result"});
if(!lua.Contains("local files=")||!lua.Contains("for _,pair")||!lua.Contains("local created=")||!lua.Contains("done(ok and"))throw new Exception("batch");
Console.WriteLine("PASS unified");a.Close();return 0;}catch(Exception e){Console.WriteLine(e);return 9;}}}

