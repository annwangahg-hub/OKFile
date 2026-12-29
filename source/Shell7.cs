using System;
using System.IO;
using System.Linq;
using System.Drawing;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Diagnostics;
using System.Runtime.InteropServices;
using Microsoft.Win32;
using System.Collections.Concurrent;
partial class OKFile {
 [DllImport("shell32.dll",CharSet=CharSet.Unicode)]static extern void SHChangeNotify(uint id,uint flags,string p,IntPtr extra);
 void ColorMenu7(string dir){
 var menu=new ContextMenuStrip();
 foreach(var col in new[]{"HotPink","CornflowerBlue","MediumSeaGreen","Orange","Orchid","Default"}){
 var item=menu.Items.Add(col=="Default"?"还原默认颜色":col,null,(s,e)=>{try{
 if(!Directory.Exists(dir)||Reparse(dir)||Blocked(dir,Exclusions())||Directory.GetParent(dir)==null)throw new IOException("目录受保护");
 string ini=Path.Combine(dir,"desktop.ini");bool exists=File.Exists(ini);
 if(exists&&!File.ReadAllText(ini).StartsWith(";OKFile7\r\n"))throw new IOException("已有自定义 desktop.ini，将保留原设置。");
 if(MessageBox.Show("设置 "+dir+"\n将修改该目录的 Windows 文件夹图标。","文件夹颜色",MessageBoxButtons.OKCancel)!=DialogResult.OK)return;
 bool ro=(File.GetAttributes(dir)&FileAttributes.ReadOnly)!=0;
 if(exists){ro=File.ReadAllText(ini).Contains(";OriginalRO");File.SetAttributes(ini,FileAttributes.Normal);File.Delete(ini);}
 if(col=="Default"){if(exists&&!ro)File.SetAttributes(dir,File.GetAttributes(dir)&~FileAttributes.ReadOnly);}
 else{
 Directory.CreateDirectory(home);string ico=Path.Combine(home,"folder7-"+col+".ico");
 using(var b=new Bitmap(64,64))using(var g=Graphics.FromImage(b))using(var brush=new SolidBrush(Color.FromName(col)))using(var ms=new MemoryStream()){
 g.FillRectangle(brush,3,9,25,12);g.FillRectangle(brush,3,16,58,39);g.FillRectangle(Brushes.WhiteSmoke,7,21,50,8);g.FillRectangle(brush,2,25,60,32);b.Save(ms,System.Drawing.Imaging.ImageFormat.Png);
 using(var w=new BinaryWriter(File.Create(ico))){w.Write(new byte[]{0,0,1,0,1,0,64,64,0,0,1,0,32,0});w.Write((int)ms.Length);w.Write(22);w.Write(ms.ToArray());}}
 File.WriteAllText(ini,";OKFile7\r\n"+(ro?";OriginalRO\r\n":"")+"[.ShellClassInfo]\r\nIconResource="+ico+",0\r\n",System.Text.Encoding.Unicode);
 File.SetAttributes(ini,FileAttributes.Hidden|FileAttributes.System);File.SetAttributes(dir,File.GetAttributes(dir)|FileAttributes.ReadOnly);}
 SHChangeNotify(0x2000,5,dir,IntPtr.Zero);
 }catch(Exception err){MessageBox.Show(err.Message);}});
 if(col!="Default")item.ForeColor=Color.FromName(col);}
 menu.Show(Cursor.Position);}
 string TempDir7{get{return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory),"OKFile_临时");}}
 void Temp7(){
 var dir=TempDir7;Directory.CreateDirectory(dir);var menu=new ContextMenuStrip();
 menu.Items.Add("打开桌面临时区",null,(s,e)=>Process.Start("explorer.exe",Q(dir)));
 menu.Items.Add("从暂存篮移入…",null,async(s,e)=>{if(basket.Count==0){MessageBox.Show("请先把文件加入暂存篮");return;}if(transfer6||busy||refreshing)return;
 var files=basket.ToArray();if(MessageBox.Show(String.Join("\n",files.Take(10))+"\n移入 "+dir+" 共 "+files.Length+" 项？","确认移动",MessageBoxButtons.YesNo)!=DialogResult.Yes)return;
 transfer6=true;try{foreach(string p in files){var dest=Path.Combine(dir,Path.GetFileName(p));await Task.Run(()=>File.Move(p,dest));Track("移动",p,dest);Push6("temp7",dest+"\t"+DateTime.UtcNow.Ticks);basket.Remove(p);Translate(p,dest);}Save(false);}catch(Exception err){MessageBox.Show(err.Message);}finally{transfer6=false;}});
 menu.Show(Cursor.Position);}
 void TempAlert7(){
 if(!Directory.Exists(TempDir7))return;try{var dates=Read6("temp7");int n=0;int maxDays90=Days90();
 foreach(var p in Directory.EnumerateFiles(TempDir7)){var line=dates.FirstOrDefault(x=>x.StartsWith(p+"\t",StringComparison.OrdinalIgnoreCase));long ticks;
 if(line==null||!long.TryParse(line.Split('\t')[1],out ticks)){Push6("temp7",p+"\t"+DateTime.UtcNow.Ticks);continue;}
 if(ticks<DateTime.UtcNow.AddDays(-maxDays90).Ticks)n++;}
 if(n>0)Toast("桌面临时区有 "+n+" 项已到提醒时间，建议检查。","临时文件提醒");}catch(IOException){}catch(UnauthorizedAccessException){}}
 ConcurrentQueue<string> events7=new ConcurrentQueue<string>();volatile bool track7;
 void Event7(string type,string path,string dest=""){
 if(!track7||Under(path,home)||events7.Count>=1500)return;
 events7.Enqueue(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")+"\t"+type+"\t"+path+"\t"+dest);}
 void Drain7(){
 if(events7.IsEmpty)return;
 var rows=new List<string>();string x;while(rows.Count<500&&events7.TryDequeue(out x))rows.Add(x);rows.Reverse();
 try{Write6("events7",rows.Concat(Read6("events7")));}catch(Exception e){status.Text=e.Message;}}
 [DllImport("user32.dll")]static extern short GetAsyncKeyState(int mouseButton);
 [DllImport("user32.dll")]static extern IntPtr WindowFromPoint(Point p);
 static bool Blank7(Point pt){
 try{var ui=System.Windows.Automation.AutomationElement.FromPoint(new System.Windows.Point(pt.X,pt.Y));
 return ui.Current.ControlType==System.Windows.Automation.ControlType.List||ui.Current.ClassName=="UIItemsView";}catch{return false;}}
 static string ExplorerDir7(IntPtr h,IntPtr view,bool up){
 dynamic shell=Activator.CreateInstance(Type.GetTypeFromProgID("Shell.Application"));try{
 object only=null;int n=0;foreach(dynamic w in shell.Windows()){try{if((int)(long)w.HWND!=(int)h.ToInt64())continue;n++;only=w;
 if(Tab63((object)w,view)){n=1;break;}}catch{}}
 if(n!=1||Explorer6()!=h)return null;dynamic window=only;
 string dir=window.Document.Folder.Self.Path;if(!Path.IsPathRooted(dir))return null;
 if(up&&Directory.GetParent(dir)!=null&&Explorer6()==h)window.Navigate(Directory.GetParent(dir).FullName);return dir;
 }finally{Marshal.FinalReleaseComObject(shell);}}
 void Gesture7(){
 bool left=false,mid=false,reading=false;long last=0;Point point=Point.Empty;IntPtr lastView=IntPtr.Zero;
 var watch=Stopwatch.StartNew();long recent=0;var pulse=new Timer{Interval=40};
 pulse.Tick+=async(s,e)=>{
 if(!opts6.Contains("双击空白返回")&&!opts6.Contains("中键收藏菜单")&&!opts6.Contains("最近目录记录"))return;
 var h=Explorer6();if(h==IntPtr.Zero){last=0;return;}
 var pt=Cursor.Position;var v=WindowFromPoint(pt);for(int i=0;i<12&&v!=IntPtr.Zero&&Class63(v)!="SHELLDLL_DefView";i++)v=GetParent(v);
 if(v==IntPtr.Zero)return;
 var parent7=v;for(int i=0;i<14&&parent7!=h&&parent7!=IntPtr.Zero;i++)parent7=GetParent(parent7);if(parent7!=h)return;
 bool l=(GetAsyncKeyState(1)&0x8000)!=0,m=(GetAsyncKeyState(4)&0x8000)!=0;
 bool up=false;
 if(l&&!left&&opts6.Contains("双击空白返回")){
 long now=watch.ElapsedMilliseconds;
 up=last>0&&lastView==v&&now-last<SystemInformation.DoubleClickTime&&Math.Abs(pt.X-point.X)<=SystemInformation.DoubleClickSize.Width&&Math.Abs(pt.Y-point.Y)<=SystemInformation.DoubleClickSize.Height;
 last=up?0:now;point=pt;lastView=v;}
 left=l;
 if(m&&!mid&&opts6.Contains("中键收藏菜单")){
 var menu=new ContextMenuStrip();foreach(var line in Read6("pins6")){var dir=line.Split('\t')[0];menu.Items.Add(dir,null,(ss,ee)=>{if(Directory.Exists(dir))Process.Start("explorer.exe",Q(dir));});}
 menu.Items.Add("管理收藏目录",null,(ss,ee)=>{Reveal();Hub(5);});menu.Show(pt);}
 mid=m;
 if(reading||!up&&(!opts6.Contains("最近目录记录")||watch.ElapsedMilliseconds<recent))return;
 recent=watch.ElapsedMilliseconds+2200;reading=true;
 try{var path=await Task.Run(()=>up&&!Blank7(pt)?null:ExplorerDir7(h,v,up));
 if(path!=null&&opts6.Contains("最近目录记录")&&Read6("recent7").FirstOrDefault()!=path)Push6("recent7",path);}
 catch(Exception err){if(!halt)status.Text=err.Message;}finally{reading=false;}};
 pulse.Start();FormClosed+=(s,e)=>pulse.Dispose();}
 const string key7=@"Software\Microsoft\Windows\CurrentVersion\Run";
 static bool canStart7=true;
 static bool Startup7(){try{using(var k=Registry.CurrentUser.OpenSubKey(key7))return k!=null&&(string)k.GetValue("OKFile")==Q(Application.ExecutablePath)+" --quiet";}catch(System.Security.SecurityException){canStart7=false;return false;}catch(UnauthorizedAccessException){canStart7=false;return false;}}
 static void Startup7(bool on){using(var k=Registry.CurrentUser.CreateSubKey(key7)){
 if(on)k.SetValue("OKFile",Q(Application.ExecutablePath)+" --quiet");else if(Startup7())k.DeleteValue("OKFile",false);}}
 uint searchKey7=70,previewKey7=32,bagKey7=66;bool bagReady7,light7;
 void Keys7(){
 var keys=Read6("keys7");if(keys.Count==3&&keys.All(x=>{uint n;return uint.TryParse(x,out n);})&&uint.Parse(keys[0])>=65&&uint.Parse(keys[0])<=90&&uint.Parse(keys[2])>=65&&uint.Parse(keys[2])<=90&&new[]{"32","114","119","120"}.Contains(keys[1])){searchKey7=uint.Parse(keys[0]);previewKey7=uint.Parse(keys[1]);bagKey7=uint.Parse(keys[2]);}
 UnregisterHotKey(Handle,504);bagReady7=opts6.Contains("启用暂存篮快捷键")&&RegisterHotKey(Handle,504,0x4003,bagKey7);Hot();Release6();}
 void Start7(){tray.ContextMenuStrip.Items.Insert(0,new ToolStripMenuItem("复制收藏路径",null,(s,e)=>Pins90()));
 Keys7();track7=opts6.Contains("文件变动记录");Gesture7();
 tray.ContextMenuStrip.Items.Insert(0,new ToolStripMenuItem("文件助手",null,(s,e)=>{Reveal();Work7();}));
 tray.ContextMenuStrip.Items.Insert(1,new ToolStripMenuItem("统一设置与诊断",null,(s,e)=>Prefs7()));
 int n=0;var tick7=new Timer{Interval=2000};tick7.Tick+=(s,e)=>{Drain7();if(n++%43200==0){TempAlert7();Remind90();}};tick7.Start();
 FormClosed+=(s,e)=>{tick7.Dispose();Drain7();};}
 void Prefs7(){
 using(var f=Window6("统一设置与诊断",660,530)){
 var bar=new FlowLayoutPanel{Dock=DockStyle.Bottom,Height=Px(100),Padding=new Padding(6)};
 var panel=new FlowLayoutPanel{Dock=DockStyle.Fill,AutoScroll=true,Padding=new Padding(15)};
 f.Controls.Add(panel);f.Controls.Add(bar);
 var set=new Dictionary<string,CheckBox>();
 foreach(var name in new[]{"登录时静默启动","极简常驻","双击空白返回","中键收藏菜单","最近目录记录","文件变动记录",lookKey63,"启动检查更新","记录复制的文件路径","每周下载体检","解压后询问回收","Alt+空格搜索","启用暂存篮快捷键","停用波形缓存"}){
 var b=new CheckBox{Width=Px(285),Height=Px(32),Text=name,Checked=name=="登录时静默启动"?Startup7():opts6.Contains(name)};if(name=="登录时静默启动"&&!canStart7){b.Enabled=false;b.Text+="（系统限制）";}panel.Controls.Add(b);set.Add(name,b);}
 Func<string,uint,Keys[],ComboBox> keys=(label,code,items)=>{panel.Controls.Add(new Label{Width=Px(275),Height=Px(28),Text=label});var box=new ComboBox{Width=Px(250),DropDownStyle=ComboBoxStyle.DropDownList};box.Items.AddRange(items.Cast<object>().ToArray());box.SelectedItem=(Keys)code;panel.Controls.Add(box);return box;};
 var letters=Enumerable.Range(65,26).Select(i=>(Keys)i).ToArray();
 var sKey=keys("全局搜索   Ctrl + Alt +",searchKey7,letters);var pKey=keys("资源管理器预览",previewKey7,new[]{Keys.Space,Keys.F3,Keys.F8,Keys.F9});var bKey=keys("暂存篮   Ctrl + Alt +",bagKey7,letters);
 panel.Controls.Add(new Label{Text="极简常驻将从下次启动生效，暂停后台索引监听，保留预览、搜索和下载。",Width=Px(595),Height=Px(49)});
 B6(bar,"保存设置",()=>{
 if(sKey.SelectedItem.Equals(bKey.SelectedItem)&&set["启用暂存篮快捷键"].Checked)throw new IOException("搜索与暂存篮快捷键不能相同");
 if(Startup7()!=set["登录时静默启动"].Checked)Startup7(set["登录时静默启动"].Checked);
 if(set["解压后询问回收"].Checked)opts6.Remove(NoZipAsk);else opts6.Add(NoZipAsk);
 foreach(var kv in set.Where(x=>x.Key!="登录时静默启动")){if(kv.Value.Checked)opts6.Add(kv.Key);else opts6.Remove(kv.Key);}
 Write6("keys7",new[]{sKey,pKey,bKey}.Select(x=>((int)(Keys)x.SelectedItem).ToString()));SetLook63(set[lookKey63].Checked);Hot6();Keys7();track7=opts6.Contains("文件变动记录");f.Close();});
 B6(bar,"健康检查",()=>MessageBox.Show("程序  "+AppVersion+"\n搜索  "+hotStatus+"\n暂存篮  "+(bagReady7?"已注册":"未开启或冲突")+"\n预览  "+(!opts6.Contains(lookKey63)?"未启用":warn63?"按键冲突":"等待文件列表焦点")+"\n下载  "+(zipReady?"已监听":"未监听")+"\n索引  "+roots.Count+" 个目录\n最近预览错误  "+(Read6("lookErrors7").FirstOrDefault()??"未记录"),"运行状态"));
 B6(bar,"系统与更新",Setup);B6(bar,"下载规则",DownloadOptions);B6(bar,"清理策略",Cleanup);B6(bar,"文件助手",()=>{f.Close();Work7();});f.ShowDialog(this);}}
}


