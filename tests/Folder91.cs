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
var zip=Path.Combine(d,"中文 文件.zip");var dest=Path.Combine(d,"中文 文件 (2)");Directory.CreateDirectory(dest);
var rec="2026-12-29 15:20:57\t已解压\t"+zip+"\t备注 "+dest;
File.AppendAllLines(Path.Combine(d,"downloads6.txt"),new[]{"",rec,rec,rec.Replace(" (2)",""),rec+"\\invalid"});
t.GetMethod("Init080",flags).Invoke(a,null);var nav=(Dictionary<string,Button>)t.GetField("nav080",flags).GetValue(a);var panes=(Dictionary<string,Form>)t.GetField("panes080",flags).GetValue(a);
foreach(var key in new[]{"首页","下载管理","文件搜索","设置","收藏夹","暂存篮","工具中心","下载管理"}){
nav[key].PerformClick();tick(80);Console.WriteLine(key+" "+string.Join(",",panes.Values.Where(f=>f.Visible).Select(f=>f.Name)));
if(key!="文件搜索"&&panes.Values.Count(f=>f.Visible)!=1)return 8;
inventory(a,key);
}
var lv=walk(panes["下载管理"]).OfType<ListView>().First();Console.WriteLine(lv.Bounds);tick(400);var folders=lv.Items.Cast<ListViewItem>().Where(x=>x.Name=="folder91").ToArray();
if(folders.Length!=2||!dest.Equals(folders[0].Tag)||lv.Items.Count!=3)return 40;
folders[0].Selected=true;tick(100);
if(!walk(panes["下载管理"]).OfType<Button>().Any(b=>b.Text=="打开"&&b.Visible))return 41;
Console.WriteLine("PASS folders, duplicate records, numbered destination, missing ZIP, Open button");
a.Close();return 0;}catch(Exception ex){Console.WriteLine(ex);return 9;}}}

