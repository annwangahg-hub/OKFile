using System;using System.Reflection;using System.IO;using System.Windows.Forms;using System.Linq;using System.Collections.Generic;using System.Diagnostics;using System.Drawing;
class Smoke{
static void CheckItems(ToolStripItemCollection items,string page){
 foreach(ToolStripItem item in items){
 if(item is ToolStripSeparator)continue;
 var sub=item as ToolStripDropDownItem;
 if(sub!=null&&sub.HasDropDownItems){CheckItems(sub.DropDownItems,page);continue;}
 var flags=BindingFlags.NonPublic|BindingFlags.Static|BindingFlags.Instance;
 var key=typeof(ToolStripItem).GetFields(flags).Single(k=>k.Name.ToLower()=="eventclick").GetValue(null);
 var bag=(System.ComponentModel.EventHandlerList)typeof(System.ComponentModel.Component).GetProperty("Events",flags).GetValue(item,null);
 Console.WriteLine(page+" "+item.Text+" wired="+(bag[key]!=null));
 if(item.Enabled&&bag[key]==null)throw new Exception("No action "+item.Text);
 }}
static void inventory(Form a,string page){
Audit128.Check(walk(a).OfType<ButtonBase>(),page);foreach(var menu in walk(a).Where(x=>x.Visible&&x.ContextMenuStrip!=null).Select(x=>x.ContextMenuStrip).Distinct()){
 if(menu.IsDisposed)throw new Exception("disposed menu");
 CheckItems(menu.Items,page);
}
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
t.GetMethod("ContextActions",flags).Invoke(a,null);t.GetMethod("Init080",flags).Invoke(a,null);var nav=(Dictionary<string,Button>)t.GetField("nav080",flags).GetValue(a);var panes=(Dictionary<string,Form>)t.GetField("panes080",flags).GetValue(a);
foreach(var key in new[]{"首页","下载管理","文件搜索","设置","收藏夹","暂存篮","工具中心","下载管理"}){
nav[key].PerformClick();tick(80);Console.WriteLine(key+" "+string.Join(",",panes.Values.Where(f=>f.Visible).Select(f=>f.Name)));
if(key!="文件搜索"&&panes.Values.Count(f=>f.Visible)!=1)return 8;
inventory(a,key);
}
var lv=walk(panes["下载管理"]).OfType<ListView>().First();Console.WriteLine(lv.Bounds);var pt=lv.Items[0].Bounds;Console.WriteLine(pt);
foreach(string name in new[]{"OnMouseDown","OnMouseUp"})typeof(ListView).GetMethod(name,flags).Invoke(lv,new object[]{new MouseEventArgs(MouseButtons.Right,1,35,pt.Top+6,0)});tick(220);if(t.GetField("prev7",flags).GetValue(a)!=null)return 10;foreach(string name in new[]{"OnMouseDown","OnMouseUp"})typeof(ListView).GetMethod(name,flags).Invoke(lv,new object[]{new MouseEventArgs(MouseButtons.Left,1,35,pt.Top+6,0)});
tick(1000);var p=t.GetField("prev7",flags).GetValue(a) as Process;Console.WriteLine("preview="+(p!=null&&!p.HasExited));if(p==null||p.HasExited)return 11;p.CloseMainWindow();
var fixture=Path.GetFullPath(Path.Combine("..","demo080-"+Guid.NewGuid().ToString("N")));
for(int i=0;i<153;i++)Directory.CreateDirectory(Path.Combine(fixture,"empty"+i));
t.GetMethod("Go080",flags).Invoke(a,new object[]{"电脑清理",new Action(()=>t.GetMethod("CleanupAt",flags).Invoke(a,new object[]{fixture}))});tick(1500);
inventory(a,"电脑清理");var clean=panes["电脑清理"];Action<string> click=x=>walk(clean).OfType<Button>().First(b=>b.Text.StartsWith(x)).PerformClick();
click("空文件夹");click("全选");tick(150);nav["下载管理"].PerformClick();nav["电脑清理"].PerformClick();tick(150);
var lst=walk(clean).OfType<ListView>().First();Console.WriteLine(lst.CheckedItems.Count);if(lst.CheckedItems.Count!=150)return 12;click("下一页");tick(150);Console.WriteLine(lst.CheckedItems.Count);if(lst.CheckedItems.Count!=3)return 13;nav["文件搜索"].PerformClick();foreach(var label in new[]{"管理目录","扫描"}){var button=walk(a).OfType<Button>().First(b=>b.Visible&&b.Text.Trim().StartsWith(label)&&b.Text.Contains("▾"));button.PerformClick();tick(70);button.Focus();nav["首页"].PerformClick();tick(70);nav["文件搜索"].PerformClick();tick(70);}a.Close();return 0;
}catch(Exception ex){Console.WriteLine(ex.GetBaseException().ToString());return 9;}}}



class Audit128 {
 static bool Wired(ButtonBase b){
 if(b is CheckBox || b is RadioButton)return true;
 var flags=BindingFlags.NonPublic|BindingFlags.Static|BindingFlags.Instance;
 var key=typeof(Control).GetField("EventClick",flags).GetValue(null);
 var bag=(System.ComponentModel.EventHandlerList)typeof(System.ComponentModel.Component).GetProperty("Events",flags).GetValue(b,null);
 return bag[key]!=null||DialogResult128(b);
 }
 static bool DialogResult128(ButtonBase b){return b is Button&&((Button)b).DialogResult!=DialogResult.None;}
 public static void Check(IEnumerable<ButtonBase> buttons,string page){
 foreach(var b in buttons.Where(x=>x.Visible)){
 var rect=b.RectangleToScreen(b.ClientRectangle);
 bool scroll=false;
 for(Control p=b.Parent;p!=null;p=p.Parent){
 if(p is ScrollableControl&&((ScrollableControl)p).AutoScroll)scroll=true;
 rect=System.Drawing.Rectangle.Intersect(rect,p.RectangleToScreen(p.ClientRectangle));
 }
 string name=page+" | "+b.Text.Trim().Replace("\r"," ").Replace("\n"," ");
 File.AppendAllText("audit128.txt",name+"\t"+(Wired(b)?"wired":"MISSING")+"\t"+(b.Enabled?"on":"off")+"\t"+(rect.Width<5||rect.Height<5?(scroll?"scroll":"HIDDEN"):"visible")+"\t"+b.GetType().Name+Environment.NewLine);
 }}
}

