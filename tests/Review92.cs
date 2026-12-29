using System;using System.Reflection;using System.IO;using System.Windows.Forms;using System.Linq;using System.Collections.Generic;using System.Diagnostics;using System.Drawing;
class Smoke{
static void inventory(Form a,string page){
var rows=walk(a).OfType<ButtonBase>().Where(b=>b.Visible).Select(b=>page+" | "+b.Text.Trim().Replace("\r"," ").Replace("\n"," ")).Distinct();
File.AppendAllLines("buttons.txt",rows);
}
static IEnumerable<Control> walk(Control c){foreach(Control k in c.Controls){yield return k;foreach(var z in walk(k))yield return z;}}
static void tick(int ms){var sw=Stopwatch.StartNew();while(sw.ElapsedMilliseconds<ms){Application.DoEvents();System.Threading.Thread.Sleep(10);}}
[STAThread]static int Main(string[] args){if(args.Length>0){Console.WriteLine(args[0]);return (int)Assembly.LoadFrom("OKFile.exe").EntryPoint.Invoke(null,new object[]{args});}
AppDomain.CurrentDomain.UnhandledException+=(sender,args90)=>{var err=(Exception)args90.ExceptionObject;Console.WriteLine("FATAL "+err.GetType().Name+" "+err.Message);Console.WriteLine(err.StackTrace);};Control.CheckForIllegalCrossThreadCalls=true;Application.SetUnhandledExceptionMode(UnhandledExceptionMode.ThrowException);Application.EnableVisualStyles();int code=99;var pump=new Timer{Interval=15};pump.Tick+=(sender90,arg90)=>{pump.Stop();try{code=Start90();}finally{Application.ExitThread();}};pump.Start();Application.Run();return code;}static int Start90(){
try{
var t=Assembly.LoadFrom("OKFile.exe").GetType("OKFile");var flags=BindingFlags.Instance|BindingFlags.NonPublic|BindingFlags.Static;
var d=Directory.CreateDirectory(Path.GetFullPath(Guid.NewGuid().ToString("N"))).FullName;
t.GetField("home",flags).SetValue(null,d);var a=(Form)Activator.CreateInstance(t,true);a.Opacity=0;a.Show();tick(50);
var path=Path.Combine(d,"sample.png");using(var b=new Bitmap(40,40))b.Save(path,System.Drawing.Imaging.ImageFormat.Png);
File.WriteAllText(Path.Combine(d,"downloads6.txt"),"2026-12-28 10:00:00\t已接收\t"+path+"\t");
t.GetMethod("Init080",flags).Invoke(a,null);var nav=(Dictionary<string,Button>)t.GetField("nav080",flags).GetValue(a);var panes=(Dictionary<string,Form>)t.GetField("panes080",flags).GetValue(a);
var links=(FlowLayoutPanel)t.GetField("links080",flags).GetValue(a);
var log=new HashSet<string>();int n=0;
Action<Button> tap=b=>{if(!b.Visible||!b.Enabled)throw new Exception("hidden "+b.Text);log.Add(b.Text.Trim());n++;if(n%25==0)Console.WriteLine(n+" "+b.Text+" handles "+Process.GetCurrentProcess().HandleCount);b.PerformClick();};
Action<string> go=k=>{tap(nav[k]);tick(25);};
Action<string> top=k=>{tap(links.Controls.OfType<Button>().Single(b=>b.Text==k));tick(35);};
var root=Directory.CreateDirectory(Path.Combine(d,"WXWork","123","Cache","File")).FullName;
var month=Directory.CreateDirectory(Path.Combine(root,"2026-11")).FullName;
var downloads=Path.Combine(d,"downloads6.txt");
File.WriteAllLines(downloads,Enumerable.Range(1,272).Select(i=>"2026-11-01 12:00:00\t已接收\t"+Path.Combine(d,"item"+i+".pdf")+"\thttps://example.org/"));
File.WriteAllText(Path.Combine(month,"clip_v1.wav"),"a");
File.WriteAllText(Path.Combine(month,"clip_v2.wav"),"b");
File.WriteAllLines(Path.Combine(d,"wx90.txt"),new[]{root});
t.GetField("sources",flags).SetValue(a,new List<string>{root});
go("下载管理");tick(700);
var dl=panes["下载管理"];var tab=walk(dl).OfType<TabControl>().First().SelectedTab;
var lv=walk(tab).OfType<ListView>().Single();
Action<string> hit=k=>{tap(walk(tab).OfType<Button>().Single(b=>b.Text==k));tick(60);};
Action<int> expect=k=>{if(lv.Items.Count!=k)throw new Exception("rows="+lv.Items.Count+" expected="+k);};
foreach(int w in new[]{1050,1280,1550}){
a.ClientSize=new Size(w,780);tick(120);
foreach(var b in walk(tab).OfType<ButtonBase>().Where(x=>x.Visible)){
if(!b.Parent.ClientRectangle.Contains(b.Bounds))throw new Exception("clip "+b.Text);}
Console.WriteLine("width "+w+" list "+lv.Size);
}
expect(250);hit("下一页");expect(24);hit("上一页");expect(250);
hit("浏览器");expect(250);hit("微信");expect(0);hit("收藏");expect(0);hit("已解压");expect(0);
top("企业微信附件");expect(2);top("待处理");expect(2);
hit("企业微信");
var cats=walk(tab).OfType<ComboBox>().First();
for(int i=0;i<cats.Items.Count;i++){cats.SelectedIndex=i;tick(25);expect(i<2?2:0);}
cats.SelectedIndex=0;
var group=walk(tab).OfType<CheckBox>().Single(x=>x.Text=="按素材分组");group.Checked=true;tick(70);
if(lv.Groups.Count!=1)throw new Exception("groups");group.Checked=false;
lv.Items[0].Selected=true;lv.Items[1].Selected=true;hit("收藏 / 取消");hit("收藏");expect(2);
hit("标为已处理");hit("待处理");expect(0);
hit("收藏");foreach(ListViewItem item in lv.Items)item.Selected=true;
hit("恢复待处理");hit("收藏 / 取消");expect(0);hit("待处理");expect(2);
var nextMonth=Directory.CreateDirectory(Path.Combine(root,"2026-12")).FullName;
File.WriteAllText(Path.Combine(nextMonth,"new.mp4"),"new");
tick(5700);expect(3);
hit("刷新");tick(300);expect(3);
Console.WriteLine("PASS monthly discovery, paging, group, batch state and favorites");
foreach(var name in new[]{"首页","文件搜索","下载管理","设置","收藏夹","暂存篮","工具中心"}){
foreach(var dest in new[]{"首页","文件搜索","下载管理","设置","收藏夹","暂存篮","工具中心"}){
go(name);go(dest);if((string)t.GetField("active080",flags).GetValue(a)!=dest)throw new Exception("route "+name+" -> "+dest);
}}
Console.WriteLine("PASS 49 routes total clicks "+n);a.Close();return 0;
}catch(Exception ex){Console.WriteLine(ex.GetBaseException());return 9;}}}
