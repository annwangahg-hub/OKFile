using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using System.Diagnostics;
using System.Threading.Tasks;
using Microsoft.Win32;
using System.Collections.Concurrent;
[assembly:System.Reflection.AssemblyVersion("0.9.4.0")]
[assembly:System.Reflection.AssemblyFileVersion("0.9.4.0")]
[assembly:System.Reflection.AssemblyProduct("OKFile")]
partial class OKFile{
 [DllImport("user32.dll",SetLastError=true)]static extern bool RegisterHotKey(IntPtr h,int id,uint mod,uint key);
 [DllImport("user32.dll")]static extern bool UnregisterHotKey(IntPtr h,int id);
 NotifyIcon tray;bool exiting,registered,live=true,hot=true,hideClose=true,refreshing,starting;
 Timer tick=new Timer{Interval=650};
 static string pref{get{return Path.Combine(home,"desktop05.ini");}}
 static string inbox{get{return Path.Combine(home,"commands");}}
 static System.Threading.Mutex singleton;
 static string Q(string s){return "\""+s+"\"";}
  static string AppVersion{get{return typeof(OKFile).Assembly.GetName().Version.ToString(3);}}
 static string OtherCopy(){
 var current=Process.GetCurrentProcess();
 foreach(var p in Process.GetProcessesByName("OKFile")){
 using(p)try{if(p.Id==current.Id||p.SessionId!=current.SessionId)continue;
 var file=p.MainModule.FileName;
 var v=FileVersionInfo.GetVersionInfo(file).FileVersion;
 if(!String.Equals(file,Application.ExecutablePath,StringComparison.OrdinalIgnoreCase)||v!=typeof(OKFile).Assembly.GetName().Version.ToString())return "运行中  "+v+"\r\n"+file;
 }catch{}}
 return null;}
 static bool First(string[] a){
 bool first;singleton=new System.Threading.Mutex(true,@"Local\OKFile05-"+System.Security.Principal.WindowsIdentity.GetCurrent().User.Value,out first);
  if(!first&&a.Length==0){
 var other=OtherCopy();
 while(other!=null){
 var answer=MessageBox.Show(other+"\r\n\r\n你刚打开的是  "+AppVersion+"\r\n"+Application.ExecutablePath+"\r\n\r\n请在任务栏右下角找到 OKFile，右键选「退出」，再点「重试」。点窗口 X 可能仅隐藏到托盘。\r\n如要保留原快捷方式，也可取消并在旧版「设置更新」里点击「检查在线更新」。","OKFile · 另一份程序正在运行",MessageBoxButtons.RetryCancel,MessageBoxIcon.Information);
 if(answer!=DialogResult.Retry)return false;
 try{first=singleton.WaitOne(1200);}catch(System.Threading.AbandonedMutexException){first=true;}
 if(first)break;
 }
 }
 if(!first&&a.Length==1&&a[0]=="--quiet")return false;if(!first||a.Length==2){
 Directory.CreateDirectory(inbox);string tmp=Path.Combine(inbox,Guid.NewGuid().ToString("N"));
 var valid=a.Length==2&&new[]{"--find","--rename","--select","--copy","--tools","--reaper"}.Contains(a[0])&&Path.IsPathRooted(a[1]);
 File.WriteAllLines(tmp,valid?a:new[]{"--show",""});File.Move(tmp,tmp+".cmdfile");}
 return first;}
 protected override void WndProc(ref Message m){if(m.Msg==0x312&&m.WParam.ToInt32()==504){Reveal();Hub(4);return;}if(m.Msg==0x312&&m.WParam.ToInt32()==503){Selected6();return;}if(m.Msg==0x312&&m.WParam.ToInt32()>=501&&m.WParam.ToInt32()<=502){Quick();return;}base.WndProc(ref m);}
 void Reveal(){if(!Enabled)return;Show();if(WindowState==FormWindowState.Minimized)WindowState=FormWindowState.Normal;Activate();BringToFront();}
 Form quick;
 static int Disk94(IEnumerable<string> roots,string word,System.Threading.CancellationToken ct,Action<string[]> report){
 var todo=new Queue<string>(roots);int skipped=0,count=0;var batch=new List<string>();var watch=Stopwatch.StartNew();
 while(todo.Count>0){
 ct.ThrowIfCancellationRequested();
 try{foreach(var entry in new DirectoryInfo(todo.Dequeue()).EnumerateFileSystemInfos()){
 ct.ThrowIfCancellationRequested();
 if((entry.Attributes&(FileAttributes.Offline|FileAttributes.ReparsePoint))!=0){skipped++;continue;}
 if(entry is DirectoryInfo)todo.Enqueue(entry.FullName);
 if(entry.Name.IndexOf(word,StringComparison.OrdinalIgnoreCase)>=0){batch.Add(entry.FullName);count++;}
 if(batch.Count>0&&(batch.Count>=50||watch.ElapsedMilliseconds>200||count==1000)){report(batch.ToArray());batch.Clear();watch.Restart();}
 if(count==1000)return -1;
 }}catch(UnauthorizedAccessException){skipped++;}catch(IOException){skipped++;}catch(System.Security.SecurityException){skipped++;}
 }
 if(batch.Count>0)report(batch.ToArray());return skipped;
 }
 void AllDisks94(){
 Quick();if(quick!=null&&!quick.IsDisposed)quick.Controls.OfType<CheckBox>().First(x=>x.Name=="allDisks94").Checked=true;
 }
 void Quick(){
 if(!Enabled)return;if(busy){Toast("索引正在更新，请稍后搜索。","全局搜索");return;}
 if(quick!=null&&!quick.IsDisposed){quick.Activate();return;}
 var f=new Form{Icon=System.Drawing.Icon.ExtractAssociatedIcon(Application.ExecutablePath),Text="OKFile   ·   快速搜索    /    已索引文件",StartPosition=FormStartPosition.CenterScreen,Font=Font,BackColor=BackColor,ClientSize=new Size(Px(730),Px(468)),KeyPreview=true,MinimizeBox=false,MaximizeBox=false,FormBorderStyle=FormBorderStyle.FixedDialog};
 quick=f;var q=new TextBox{Font=new Font(Font.FontFamily,14)};Put(f,q,Px(15),Px(16),Px(530),Px(38));
 var disk=new CheckBox{Name="allDisks94",Text="全盘搜索",Appearance=Appearance.Button,TextAlign=ContentAlignment.MiddleCenter};Put(f,disk,Px(553),Px(16),Px(99),Px(36));
 var start=new Button{Text="搜索",Visible=false};Put(f,start,Px(655),Px(16),Px(60),Px(36));
 var results=new ListView{FullRowSelect=true,MultiSelect=false,HideSelection=false,View=View.Details};Put(f,results,Px(15),Px(65),Px(699),Px(313));results.Columns.Add("文件名",Px(250));results.Columns.Add("所在位置",Px(425));
 var foot=new Label{Text="输入关键词   ·   ↑ ↓ 选择    Enter 定位    Ctrl + Enter 在主窗口查看    Esc 关闭"};Put(f,foot,Px(15),Px(391),Px(697),Px(27));
 var engine=new Button{Text="启动 Everything",BackColor=Color.White,Visible=false};
 Put(f,engine,Px(15),Px(422),Px(146),Px(32));
 var fallback=new Button{Text="逐目录搜索",BackColor=Color.White,Visible=false};
 Put(f,fallback,Px(170),Px(422),Px(115),Px(32));
 var hint=new Label{Text="Everything 支持 *.wav、ext:wav 和 path: 等语法",Visible=false,TextAlign=ContentAlignment.MiddleLeft};
 Put(f,hint,Px(295),Px(422),Px(425),Px(32));
 System.Threading.CancellationTokenSource active94=null;
 int seq=0;var delay=new Timer{Interval=130};Action reset94=()=>{seq++;delay.Stop();if(active94!=null){active94.Cancel();active94=null;}results.Items.Clear();
 bool fast=disk.Checked&&Everything94.Server()!=IntPtr.Zero;
 start.Visible=disk.Checked;start.Text="搜索";engine.Visible=disk.Checked&&!fast&&File.Exists(Everything94.Exe);fallback.Visible=disk.Checked;hint.Visible=disk.Checked;
 f.Text=disk.Checked?"OKFile   ·   全盘搜索 / "+(fast?"Everything":"本地固定盘"):"OKFile   ·   快速搜索 / 已索引文件";
 f.ClientSize=new Size(Px(730),Px(disk.Checked?468:428));
 foot.Text=disk.Checked?(fast?"Everything 已连接 · 输入即搜，双击定位":"Everything 未连接 · 按 Enter 逐目录搜索本地固定盘"):"输入关键词搜索已索引文件   ·   Enter 定位";
 if((!disk.Checked||fast)&&q.Text.Trim()!="")delay.Start();};
 engine.Click+=async(s,e)=>{
 engine.Enabled=false;foot.Text="正在连接 Everything…";
 try{
 if(Everything94.Server()==IntPtr.Zero)Process.Start(new ProcessStartInfo(Everything94.Exe,"-startup"){UseShellExecute=false});
 for(int n=0;n<40&&!f.IsDisposed&&Everything94.Server()==IntPtr.Zero;n++)await Task.Delay(250);
 if(!f.IsDisposed){reset94();q.Focus();if(disk.Checked&&Everything94.Server()!=IntPtr.Zero)foot.Text="Everything 已启动 · 首次加载索引时结果可能不全，请稍后再搜";}
 }catch(Exception ex){if(!f.IsDisposed)foot.Text=ex.Message;}
 finally{if(!f.IsDisposed)engine.Enabled=true;}
 };
 disk.CheckedChanged+=(s,e)=>{reset94();q.Focus();};q.TextChanged+=(s,e)=>reset94();
 Func<bool,bool,Task> query94=async(forceSlow,automatic)=>{
 delay.Stop();
 if(active94!=null){active94.Cancel();foot.Text="正在停止…";return;}
 var word=q.Text.Trim();if(word.Length==0){q.Focus();return;}
 var server=forceSlow?IntPtr.Zero:Everything94.Server();
 if(automatic&&server==IntPtr.Zero){foot.Text="Everything 未连接 · 按 Enter 搜索本地固定盘";engine.Visible=File.Exists(Everything94.Exe);return;}
 int id=++seq;results.Items.Clear();start.Text="停止";foot.Text="正在搜索本地固定盘…";
 var src=active94=new System.Threading.CancellationTokenSource();
 try{
 if(server!=IntPtr.Zero){
 foot.Text="Everything 搜索中…";
 var found=await new Everything94().Query(server,word,src.Token);
 if(id!=seq||f.IsDisposed)return;
 src.Token.ThrowIfCancellationRequested();
 if(found!=null){
 f.Text="OKFile   ·   全盘搜索 / Everything";engine.Visible=false;
 results.BeginUpdate();try{foreach(var p in found.Take(1000))results.Items.Add(new ListViewItem(new[]{Path.GetFileName(p),Path.GetDirectoryName(p)}){Tag=p});}finally{results.EndUpdate();}
 if(results.Items.Count>0)results.Items[0].Selected=true;
 foot.Text="Everything · "+(found.Length>1000?"显示前 1000 项":found.Length+" 项")+"   ·   双击定位，或切换逐目录搜索";
 return;}
 if(automatic){foot.Text="Everything 未响应 · 可点击逐目录搜索";return;}
 }
 f.Text="OKFile   ·   全盘搜索 / 本地固定盘";
 var progress=new Progress<string[]>(paths=>{if(f.IsDisposed||id!=seq)return;
 results.BeginUpdate();try{foreach(var p in paths)results.Items.Add(new ListViewItem(new[]{Path.GetFileName(p),Path.GetDirectoryName(p)}){Tag=p});}finally{results.EndUpdate();}
 foot.Text="搜索中 · 已找到 "+results.Items.Count+" 项   ·   双击定位";});
 int skipped=await Task.Run(()=>Disk94(DriveInfo.GetDrives().Where(v=>v.DriveType==DriveType.Fixed&&v.IsReady).Select(v=>v.Name),word,src.Token,((IProgress<string[]>)progress).Report));
 if(!f.IsDisposed&&id==seq)foot.Text=(skipped<0?"仅显示前 1000 项，请缩小范围":"找到 "+results.Items.Count+" 项 · 跳过 "+skipped+" 项")+"   ·   双击定位";
 }catch(OperationCanceledException){if(!f.IsDisposed&&id==seq)foot.Text="已停止 · 保留当前结果";}
 catch(Exception ex){if(!f.IsDisposed&&id==seq)foot.Text=ex.Message;}
 finally{src.Dispose();if(active94==src){active94=null;if(!f.IsDisposed)start.Text="搜索";}}
 };
 start.Click+=async(s,e)=>await query94(false,false);
 fallback.Click+=async(s,e)=>{reset94();await query94(true,false);};
 delay.Tick+=async(s,e)=>{delay.Stop();if(disk.Checked){await query94(false,true);return;}int key=seq;string word=q.Text.Trim();if(word=="")return;
 try{var pred=Filter(word);var snapshot=all.ToArray();var labels=new Dictionary<string,string>(tags,StringComparer.OrdinalIgnoreCase);
 var matches=await Task.Run(()=>{workerLabels=labels;try{return snapshot.Where(x=>{if(key!=seq)return false;return pred(x);}).Take(151).ToArray();}finally{workerLabels=null;}});
 if(f.IsDisposed||key!=seq)return;
 results.BeginUpdate();foreach(var item in matches.Take(150))results.Items.Add(new ListViewItem(new[]{item.name,Path.GetDirectoryName(item.path)}){Tag=item.path});results.EndUpdate();
 if(results.Items.Count>0)results.Items[0].Selected=true;foot.Text=(matches.Length>150?"前 150":matches.Length.ToString())+" 项    ·    Enter 定位    Ctrl + Enter 查看全部    Esc 关闭";
 }catch{if(!f.IsDisposed)foot.Text="请缩小搜索范围";}};
 Action locate=()=>{if(results.SelectedItems.Count==0)return;string p=(string)results.SelectedItems[0].Tag;if(File.Exists(p)||Directory.Exists(p)){Process.Start("explorer.exe","/select,"+Q(p));f.Close();}else foot.Text="原文件已不可用";};
 results.DoubleClick+=(s,e)=>locate();f.KeyDown+=(s,e)=>{
 if(e.KeyCode==Keys.Escape)f.Close();
 else if(e.KeyCode==Keys.Enter){if(disk.Checked){if(fallback.Focused)fallback.PerformClick();else if(engine.Focused)engine.PerformClick();else if(results.Focused||q.Focused&&results.SelectedItems.Count>0&&active94==null)locate();else if(active94==null)start.PerformClick();}else if(e.Control&&!busy){Reveal();view.SelectedIndex=0;ClearHits();search.Text=q.Text;ShowRows();f.Close();}else locate();}
 else if(q.Focused&&results.Items.Count>0&&(e.KeyCode==Keys.Down||e.KeyCode==Keys.Up)){int n=results.SelectedIndices.Count==0?0:results.SelectedIndices[0];n=Math.Max(0,Math.Min(results.Items.Count-1,n+(e.KeyCode==Keys.Down?1:-1)));results.Items[n].Selected=true;results.EnsureVisible(n);}else return;e.SuppressKeyPress=true;};
 f.FormClosed+=(s,e)=>{seq++;if(active94!=null)active94.Cancel();delay.Dispose();quick=null;};if(Everything94.Server()!=IntPtr.Zero)disk.Checked=true;else reset94();if(!realSession)f.Opacity=0;f.Show();q.Focus();}
 [ThreadStatic]static Dictionary<string,string> workerLabels;
 static string[] verbs={@"Software\Classes\*\shell\OKFileView05",@"Software\Classes\*\shell\OKFileRename05",@"Software\Classes\Directory\shell\OKFileSearch05",@"Software\Classes\*\shell\OKFileCopy05",@"Software\Classes\Directory\shell\OKFileCopy05",@"Software\Classes\Directory\Background\shell\OKFileCopy05",@"Software\Classes\*\shell\OKFileTools07",@"Software\Classes\Directory\shell\OKFileTools07",@"Software\Classes\Directory\Background\shell\OKFileTools07",@"Software\Classes\*\shell\OKFileReaper093"};
 static bool ShellReady7(){using(var r=Registry.CurrentUser.OpenSubKey(verbs[9]+@"\command"))using(var k=Registry.CurrentUser.OpenSubKey(verbs[6]+@"\command"))return r!=null&&Contains((string)r.GetValue("",""),Application.ExecutablePath)&&k!=null&&Contains((string)k.GetValue("",""),Application.ExecutablePath);}
 static bool Installed(){using(var k=Registry.CurrentUser.OpenSubKey(verbs[0]+@"\command"))return k!=null&&Contains((string)k.GetValue("",""),Application.ExecutablePath);}
 static void Shell(bool install){
 for(int i=0;i<verbs.Length;i++){
 string command=Q(Application.ExecutablePath)+" "+new[]{"--select","--rename","--find","--copy","--copy","--copy","--tools","--tools","--tools","--reaper"}[i]+(i==5||i==8?" \"%V\"":" \"%1\"");
 if(install){using(var k=Registry.CurrentUser.CreateSubKey(verbs[i])){
 k.SetValue("",new[]{"OKFile · 查看文件","OKFile · 批量改名预览","OKFile · 搜索此目录","OKFile · 复制完整路径","OKFile · 复制完整路径","OKFile · 复制当前文件夹路径","OKFile · 文件助手","OKFile · 文件助手","OKFile · 文件助手","OKFile · 导入 REAPER"}[i]);if(i==9)k.SetValue("AppliesTo",String.Join(" OR ",media93.Select(x=>"System.FileExtension:=\"."+x+"\"")));k.SetValue("Icon",Q(Application.ExecutablePath)+",0");k.SetValue("MultiSelectModel","Document");using(var sub=k.CreateSubKey("command"))sub.SetValue("",command);}}
 else{using(var k=Registry.CurrentUser.OpenSubKey(verbs[i]+@"\command"))if(k==null||!String.Equals((string)k.GetValue("",""),command,StringComparison.OrdinalIgnoreCase))continue;
 Registry.CurrentUser.DeleteSubKey(verbs[i]+@"\command",false);Registry.CurrentUser.DeleteSubKey(verbs[i],false);}
 }}
 bool asking93;
 void Confirm93(IWin32Window owner,string[] files){
 if(files.Length==0||files.Any(p=>!Importable(p)||!File.Exists(p)))throw new IOException("请确认所选音视频或 MIDI 文件存在且格式受支持。");
 int pid=Running715();if(pid<0)throw new IOException("多个 REAPER 实例，请保留一个目标实例。");
 string msg=(pid>0?"导入当前工程最上方":"新建 REAPER 临时工程并导入")+" "+files.Length+" 个素材？每个素材单独一轨。\r\n"+String.Join("\r\n",files.Take(8).Select(Path.GetFileName))+(files.Length>8?"\r\n…":"");
 if(MessageBox.Show(owner,msg,"确认导入",MessageBoxButtons.YesNo,MessageBoxIcon.Question,MessageBoxDefaultButton.Button2)==DialogResult.Yes)Send92(files,pid==0,pid);
 }
 void Commands(){
 if(asking93)return;
 if(!Directory.Exists(inbox))return;
 var files=Directory.GetFiles(inbox,"*.cmdfile");if(files.Length==0||files.Any(p=>(DateTime.UtcNow-File.GetLastWriteTimeUtc(p)).TotalMilliseconds<500))return;
 var batch=new List<Item>();var copied=new List<string>();var media=new List<string>();
 foreach(var p in files){try{var a=File.ReadAllLines(p);File.Delete(p);if(a.Length!=2)continue;if(a[0]=="--reaper"){if(Path.IsPathRooted(a[1]))media.Add(Path.GetFullPath(a[1]));continue;}if(a[0]=="--copy"){if(Path.IsPathRooted(a[1]))copied.Add(a[1]);continue;}Reveal();
 string path=a[1];if(a[0]=="--rename"&&File.Exists(path))batch.Add(new Item(new FileInfo(path)));
 else if(a[0]=="--select"&&File.Exists(path)){if(!expanded){expanded=true;ResizeD();}list.SelectedIndices.Clear();int at=rows.FindIndex(x=>String.Equals(path,x.path,StringComparison.OrdinalIgnoreCase));if(at>=0){list.Items[at].Selected=true;list.EnsureVisible(at);}else Details(new Item(new FileInfo(path)));status.Text="已打开文件详情。未索引文件可从对应目录添加到索引。";}
 else if(a[0]=="--tools"){Work7(path,Directory.Exists(path)?0:path.EndsWith(".rpp",StringComparison.OrdinalIgnoreCase)?6:10);}else if(a[0]=="--find"&&Directory.Exists(path)){view.SelectedIndex=0;ClearHits();search.Text="path:"+Q(path.TrimEnd('\\')+"\\");ShowRows();status.Text="仅搜索已索引内容。未收录时请添加目录并手动扫描。";}}
 catch(Exception e){status.Text=e.Message;}}
 if(media.Count>0){asking93=true;try{Confirm93(Visible?this:null,media.Distinct(StringComparer.OrdinalIgnoreCase).ToArray());}catch(Exception err){MessageBox.Show(err.Message,"导入 REAPER");}finally{asking93=false;}}
 if(copied.Count>0)CopyPaths(copied);if(batch.Count>0){external=batch.GroupBy(x=>x.path,StringComparer.OrdinalIgnoreCase).Select(g=>g.First()).ToList();try{Rename(false);}finally{external=null;}}}
 List<Item> external;
 void CopyPaths(IEnumerable<string> paths){try{var a=paths.Distinct(StringComparer.OrdinalIgnoreCase).ToArray();if(a.Length==0)return;Clipboard.SetText(String.Join(Environment.NewLine,a));status.Text="已复制 "+a.Length+" 条完整路径";}catch{status.Text="剪贴板忙，请重试";}}
 void ContextActions(){KeyDown+=(s,e)=>{if(hot&&e.Control&&e.Alt&&e.KeyCode==(Keys)searchKey7&&!registered){Quick();e.SuppressKeyPress=true;}};
 var menu=new ContextMenuStrip();menu.Items.Add("加入暂存篮",null,(s,e)=>{foreach(int i in list.SelectedIndices)basket.Add(rows[i].path);Hub(4);});menu.Items.Add("复制完整路径",null,(s,e)=>CopyPaths(list.SelectedIndices.Cast<int>().Select(n=>rows[n].path)));menu.Items.Add("定位原文件",null,(s,e)=>Locate());menu.Items.Add("批量改名预览",null,(s,e)=>Rename(false));menu.Items.Add("加入临时区（原位置不变）",null,(s,e)=>{try{TempAdd90(list.SelectedIndices.Cast<int>().Select(n=>rows[n].path));Panel90(1);}catch(Exception ex){MessageBox.Show(ex.Message);}});
 menu.Items.Add("收藏所在目录",null,(s,e)=>{try{if(list.SelectedIndices.Count==1){Pin6(Path.GetDirectoryName(rows[list.SelectedIndices[0]].path),"MistyRose");Panel90(8);}else MessageBox.Show("请选择一个文件");}catch(Exception ex){MessageBox.Show(ex.Message);}});list.ContextMenuStrip=menu;
 list.KeyDown+=(s,e)=>{if(e.Control&&e.KeyCode==Keys.C){e.SuppressKeyPress=true;CopyPaths(list.SelectedIndices.Cast<int>().Select(n=>rows[n].path));}};
 }
 Size ActionSize93(Button b){return new Size(TextRenderer.MeasureText(b.Text,b.Font).Width+Px(22),Math.Max(Px(30),b.Font.Height+Px(10)));}
 void Setup(){
 {var d=new Form{Icon=System.Drawing.Icon.ExtractAssociatedIcon(Application.ExecutablePath),Text="OKFile "+AppVersion+"    /    设置与更新",Font=Font,BackColor=BackColor,StartPosition=FormStartPosition.CenterParent,ClientSize=new Size(Px(560),Px(410)),AutoScroll=true};
 Func<string,bool,int,CheckBox> cb=(label,val,y)=>{var box=new CheckBox{Text=label,Checked=val};Put(d,box,Px(22),Px(y),Px(505),Px(33));return box;};
 var a=cb("关闭窗口时保留在系统托盘",hideClose,15);
 var b=cb("全局快速搜索    Ctrl + Alt + "+(Keys)searchKey7+"   ·   "+hotStatus,hot,56);
 var c=cb("运行时自动更新已扫描目录的索引",live,97);
 var shell=cb("启用资源管理器右键菜单（当前 Windows 用户）",Installed(),138);
 var look63=cb("资源管理器空格预览    ·    选中单个本地文件后按空格",opts6.Contains(lookKey63),178);var desc=new Label{Text="Windows 11 可在「显示更多选项」查看菜单。移动软件后请重新启用。\r\n通过 GitHub 在线更新。保留原索引及上一版程序。"};
 Put(d,desc,Px(25),Px(215),Px(510),Px(46));
 var actions=new List<Button>();Action<string,Action> btn=(text,action)=>{var u=new Button{Text=text,BackColor=Color.White};actions.Add(u);d.Controls.Add(u);u.Click+=(s,e)=>{try{action();}catch(Exception err){MessageBox.Show(err.Message);}};};
 btn("回退上一版",()=>Upgrade(d,true));btn("检查在线更新",()=>Online(d));
  var location=new TextBox{Text=Application.ExecutablePath,ReadOnly=true,TabStop=false,BackColor=Color.White};Put(d,location,Px(23),Px(344),Px(338),Px(32));
 var tip=new ToolTip();d.Disposed+=(s,e)=>tip.Dispose();tip.SetToolTip(location,Application.ExecutablePath+"  ·  双击定位程序");location.DoubleClick+=(s,e)=>Process.Start("explorer.exe","/select,"+Q(Application.ExecutablePath));
 btn("保存设置",()=>{if(shell.Checked!=Installed()||shell.Checked&&!ShellReady7())Shell(shell.Checked);SetLook63(look63.Checked);hideClose=a.Checked;hot=b.Checked;live=c.Checked;Directory.CreateDirectory(home);File.WriteAllLines(pref,new[]{hideClose.ToString(),hot.ToString(),live.ToString()});MonitorRoots();Hot();d.Close();});
 bool fitting=false;
 Action fit=()=>{
 if(fitting)return;fitting=true;d.SuspendLayout();d.AutoScrollPosition=Point.Empty;
 try{
 int margin=Px(22),gap=Px(8),w=Math.Max(Px(160),d.ClientSize.Width-2*margin),y=Px(12);
 foreach(var box in new[]{a,b,c,shell,look63}){
 int h=Math.Max(Px(32),TextRenderer.MeasureText(box.Text,box.Font,new Size(w-Px(28),0),TextFormatFlags.WordBreak).Height+Px(10));
 box.SetBounds(margin,y,w,h);y+=h+Px(3);}
 y+=gap;desc.SetBounds(margin,y,w,TextRenderer.MeasureText(desc.Text,desc.Font,new Size(w-Px(6),0),TextFormatFlags.WordBreak).Height+Px(6));
 y=desc.Bottom+gap;location.SetBounds(margin,y,w,location.PreferredHeight);y=location.Bottom+Px(14);
 int x=0,height=ActionSize93(actions[0]).Height;
 foreach(var button in actions){
 int width=Math.Min(w,ActionSize93(button).Width);
 if(x>0&&x+width>w){x=0;y+=height+gap;}
 if(button==actions.Last())x=w-width;
 button.SetBounds(margin+x,y,width,height);x+=width+gap;}
 d.AutoScrollMinSize=new Size(0,y+height+margin);
 }finally{d.ResumeLayout();fitting=false;}};
 d.ClientSizeChanged+=(s,e)=>fit();d.FontChanged+=(s,e)=>fit();fit();
 if(building080)Mount080(d,"设置");else using(d)d.ShowDialog(this);}}
 string hotStatus="";void Hot(){
 if(registered)UnregisterHotKey(Handle,501);registered=hot&&RegisterHotKey(Handle,501,0x4003,searchKey7);
 int err=Marshal.GetLastWin32Error();hotStatus=!hot?"未开启":registered?"已注册":err==1409?"已占用":"注册失败 "+err;if(hot&&!registered)status.Text="Ctrl+Alt+"+(Keys)searchKey7+" "+hotStatus+"，请从托盘打开快速搜索。";}
 void Desktop(){
 starting=true;LoadCleanup();ContextActions();
 if(File.Exists(pref)){var v=File.ReadAllLines(pref);if(v.Length==3){hideClose=v[0]=="True";hot=v[1]=="True";live=v[2]=="True";}}
 tray=new NotifyIcon{Icon=Icon.ExtractAssociatedIcon(Application.ExecutablePath),Text="OKFile "+AppVersion+"",Visible=true,ContextMenuStrip=new ContextMenuStrip()};
 tray.DoubleClick+=(s,e)=>Reveal();tray.ContextMenuStrip.Items.Add("打开 OKFile",null,(s,e)=>Reveal());tray.ContextMenuStrip.Items.Add("快速搜索",null,(s,e)=>Quick());tray.ContextMenuStrip.Items.Add("设置与更新",null,(s,e)=>{if(Enabled&&!busy){Reveal();Setup();}});
 tray.ContextMenuStrip.Items.Add("退出",null,(s,e)=>{if(!Enabled||busy||transfer6||unpacking||refreshing){MessageBox.Show("请先关闭弹窗，等待或停止当前任务");return;}exiting=true;Close();});
 FormClosed+=(s,e)=>{tick.Stop();StopWatching();if(registered)UnregisterHotKey(Handle,501);tray.Visible=false;tray.Dispose();if(quick!=null)quick.Close();};
 MonitorRoots();Hot();tick.Tick+=(s,e)=>{if(!busy&&Enabled&&!refreshing&&!halt){try{Commands();if(Enabled&&!busy)FlushIndex();}catch(Exception err){status.Text=err.Message;}}};tick.Start();
 }


 List<FileSystemWatcher> watchers=new List<FileSystemWatcher>();
 ConcurrentQueue<string> queue=new ConcurrentQueue<string>();
 volatile bool overflow;
 void StopWatching(){foreach(var w in watchers)w.Dispose();watchers.Clear();queue=new ConcurrentQueue<string>();}
 void MonitorRoots(){
 StopWatching();if(light7||!live||!File.Exists(db))return;
 foreach(var p in roots)try{
 var w=new FileSystemWatcher(p){IncludeSubdirectories=true,InternalBufferSize=32768,NotifyFilter=NotifyFilters.FileName|NotifyFilters.DirectoryName|NotifyFilters.LastWrite|NotifyFilters.Size};
 var q=queue;Action<string> add=path=>{if(path.StartsWith(home+"\\",StringComparison.OrdinalIgnoreCase)||path.IndexOf("\\.OKZip-",StringComparison.OrdinalIgnoreCase)>=0)return;if(q.Count<50000)q.Enqueue(path);else overflow=true;};
 FileSystemEventHandler change=(s,e)=>add(e.FullPath);
 w.Created+=change;w.Deleted+=change;w.Changed+=change;w.Changed+=(s,e)=>Event7("修改",e.FullPath);w.Created+=(s,e)=>Event7("新增",e.FullPath);w.Deleted+=(s,e)=>Event7("删除",e.FullPath);w.Renamed+=(s,e)=>{Event7("移动或改名",e.OldFullPath,e.FullPath);add(e.OldFullPath);add(e.FullPath);};w.Error+=(s,e)=>overflow=true;watchers.Add(w);w.EnableRaisingEvents=true;
 }catch{overflow=true;}
 if(watchers.Count>0)status.Text="已监听 "+watchers.Count+" 个索引目录    ·    Ctrl + Alt + F 快速搜索";}
 static bool SafeNode(FileSystemInfo f){return (f.Attributes&(FileAttributes.ReparsePoint|FileAttributes.System|FileAttributes.Offline))==0&&!f.FullName.Equals(home,StringComparison.OrdinalIgnoreCase);}
 static List<Item> Delta(List<Item> current,HashSet<string> changed){
 var update=new Dictionary<string,Item>(StringComparer.OrdinalIgnoreCase);
 var gone=new HashSet<string>(StringComparer.OrdinalIgnoreCase);
 foreach(var p in changed){
 try{
 if(File.Exists(p)){var x=new FileInfo(p);if(SafeNode(x))update[p]=new Item(x);else gone.Add(p);}
 else if(Directory.Exists(p)){
 var work=new Stack<DirectoryInfo>();work.Push(new DirectoryInfo(p));
 while(work.Count>0){var d=work.Pop();if(!SafeNode(d))continue;
 foreach(var f in d.EnumerateFileSystemInfos()){if(!SafeNode(f))continue;if(f is DirectoryInfo)work.Push((DirectoryInfo)f);else update[f.FullName]=new Item((FileInfo)f);}}
 }else gone.Add(p);
 }catch(IOException){}catch(UnauthorizedAccessException){}}
 var next=new List<Item>(current.Count);var seen=new HashSet<string>(StringComparer.OrdinalIgnoreCase);
 foreach(var x in current){
 if(gone.Contains(x.path))continue;
 string d=Path.GetDirectoryName(x.path);while(d!=null&&gone.Count>0&&!gone.Contains(d))d=Path.GetDirectoryName(d);
 if(d!=null&&gone.Contains(d))continue;
 Item newer;if(update.TryGetValue(x.path,out newer)){update.Remove(x.path);if(newer.size!=x.size||newer.date!=x.date){next.Add(newer);continue;}}
 next.Add(x);}
 next.AddRange(update.Values);return next;}
 async void FlushIndex(){
 if(overflow){overflow=false;status.Text="监听丢失事件或目录不可用，请手动重扫以校准索引。";}
 if(renderPending||!live||queue.IsEmpty||busy||refreshing||external!=null||input.Focused)return;
 refreshing=true;
 try{
 string p;var paths=new HashSet<string>(StringComparer.OrdinalIgnoreCase);
 while(paths.Count<3000&&queue.TryDequeue(out p))paths.Add(p);
 var before=all;var oldQueue=queue;var snapshot=before.ToList();
 var result=await Task.Run(()=>{
 var changed=Delta(snapshot,paths);if(changed.Count==snapshot.Count&&changed.SequenceEqual(snapshot))return null;
 var multi=new HashSet<string>(changed.GroupBy(x=>x.key).Where(g=>g.Count()>1).Select(g=>g.Key));return Tuple.Create(changed,multi);});
 if(result==null)return;var after=result.Item1;
 if(oldQueue!=queue||halt)return;
 if(before!=all||busy||!Enabled||input.Focused){foreach(var path in paths)queue.Enqueue(path);return;}
 if(!before.SequenceEqual(snapshot)){foreach(var path in paths)queue.Enqueue(path);return;}
 var chosen=list.SelectedIndices.Cast<int>().Select(i=>rows[i].path).ToArray();
 all=after;foreach(var item in all)item.version=result.Item2.Contains(item.key);stamp=DateTime.Now;RequestRows(chosen,false);
 var currentStamp=stamp;var rootsSnapshot=roots.ToArray();int failures=skipped;var stable=after.ToArray();var scratch=db+"."+Guid.NewGuid();
 await Task.Run(()=>{using(var w=new BinaryWriter(File.Open(scratch,FileMode.CreateNew,FileAccess.Write))){
 w.Write(currentStamp.ToBinary());w.Write(failures);w.Write(rootsSnapshot.Length);foreach(var root in rootsSnapshot)w.Write(root);w.Write(stable.Length);
 foreach(var i in stable){w.Write(i.path);w.Write(i.size);w.Write(i.date.ToBinary());}}});
 if(halt||oldQueue!=queue||busy||after!=all||stamp!=currentStamp||!stable.SequenceEqual(after)){File.Delete(scratch);return;}
 File.Replace(scratch,db,null);status.Text="索引已更新    ·    "+paths.Count+" 个变化路径    ·    "+stamp.ToString("HH:mm:ss");
 }catch(Exception e){status.Text="索引更新未完成，请重扫。"+e.Message;}finally{refreshing=false;}}


 static int IntegrationTest(){
 Application.EnableVisualStyles();
 var folder=Path.Combine(install,Guid.NewGuid().ToString("N"));Directory.CreateDirectory(folder);home=Path.Combine(folder,"index");db=Path.Combine(home,"catalog.bin");
 var app=new OKFile();app.Opacity=0;app.Show();
 string src=Path.Combine(folder,"src");Directory.CreateDirectory(src);app.Add(src);app.Save(true);app.MonitorRoots();
 var old=Path.Combine(src,"voice.wav");File.WriteAllText(old,"audio");
 Action wait=()=>{System.Threading.Thread.Sleep(350);app.FlushIndex();var timer=Stopwatch.StartNew();while(app.refreshing&&timer.ElapsedMilliseconds<5000){Application.DoEvents();System.Threading.Thread.Sleep(40);}};
 wait();if(app.all.Count!=1)return 31;
 var newer=Path.Combine(src,"new.wav");File.Move(old,newer);wait();if(app.all.Count!=1||app.all[0].path!=newer)return 32;
 File.Delete(newer);wait();if(app.all.Count!=0)return 33;
 app.StopWatching();app.Desktop();app.Close();if(app.Visible||app.IsDisposed||!app.tray.Visible)return 35;app.Quick();if(app.quick==null||!app.quick.Visible)return 36;app.quick.Close();app.Reveal();if(!app.Visible)return 37;Console.WriteLine("tray search ok, hotkey "+app.registered);app.exiting=true;app.Close();Console.WriteLine("index ok");
 var archive=Path.Combine(folder,"test.zip");Pack(install,archive);var stage=Path.Combine(folder,"stage");var v=Stage(archive,stage);
 var target=Path.Combine(folder,"target");Directory.CreateDirectory(target);foreach(var n in core)File.WriteAllText(Path.Combine(target,n),"old");
 Swap(target,stage);if(!File.Exists(Path.Combine(target,"OKFile.previous.zip"))||HashFile(Path.Combine(target,"OKFile.exe"))!=HashFile(Application.ExecutablePath))return 34;
 var archive2=Path.Combine(folder,"next.zip");Pack(target,archive2);var previous=Path.Combine(folder,"previous");Stage(archive2,previous);Swap(target,previous);var restored=Path.Combine(folder,"restored");Stage(Path.Combine(target,"OKFile.previous.zip"),restored);Swap(target,restored);Console.WriteLine("update + restore ok "+v);return 0;}


 static string install{get{return AppDomain.CurrentDomain.BaseDirectory;}}
 static string backup{get{return Path.Combine(install,"OKFile.previous.zip");}}
 static string[] core={"OKFile.exe","vault.dll"};
 static string HashFile(string path){using(var s=File.OpenRead(path))using(var sha=System.Security.Cryptography.SHA256.Create())return BitConverter.ToString(sha.ComputeHash(s)).Replace("-","");}
 static void Pack(string folder,string target){
 using(var stream=File.Open(target,FileMode.CreateNew,FileAccess.Write))using(var z=new System.IO.Compression.ZipArchive(stream,System.IO.Compression.ZipArchiveMode.Create)){
 foreach(string n in core)using(var input=File.OpenRead(Path.Combine(folder,n)))using(var o=z.CreateEntry(n).Open())input.CopyTo(o);}}
 static Version Stage(string zip,string dest){
 Directory.CreateDirectory(dest);
 using(var src=File.OpenRead(zip))using(var z=new System.IO.Compression.ZipArchive(src,System.IO.Compression.ZipArchiveMode.Read)){
 foreach(var n in core){var entry=z.Entries.Single(x=>x.FullName.Equals(n,StringComparison.OrdinalIgnoreCase));if(entry.Length<100||entry.Length>128000000)throw new IOException("更新包大小异常");
 using(var input=entry.Open())using(var o=File.Open(Path.Combine(dest,n),FileMode.CreateNew,FileAccess.Write)){
 byte[] bytes=new byte[65536];int count;while((count=input.Read(bytes,0,bytes.Length))>0){if(o.Length+count>entry.Length)throw new IOException("更新包长度异常");o.Write(bytes,0,count);}if(o.Length!=entry.Length)throw new IOException("更新包不完整");}
 }}
 string exe=Path.Combine(dest,core[0]);var meta=FileVersionInfo.GetVersionInfo(exe);
 if(meta.ProductName!="OKFile"||System.Reflection.AssemblyName.GetAssemblyName(exe).Name!="OKFile")throw new IOException("不兼容的 OKFile 更新包");
 return new Version(meta.FileVersion);}
 static void TryReplace(string src,string dst,string bak){
 for(int i=0;;i++)try{File.Replace(src,dst,bak);return;}
 catch(IOException){if(i>=6||!File.Exists(src)||!File.Exists(dst))throw;System.Threading.Thread.Sleep(250);}
 catch(UnauthorizedAccessException){if(i>=6||!File.Exists(src)||!File.Exists(dst))throw;System.Threading.Thread.Sleep(250);}}
 static void Swap(string dir,string stage){
 var previous=Path.Combine(dir,"OKFile.previous.zip");var newBackup=Path.Combine(stage,"previous.zip");Pack(dir,newBackup);
 if(File.Exists(previous))TryReplace(newBackup,previous,null);else File.Move(newBackup,previous);
 var moved=new List<string>();try{foreach(var n in core){if(HashFile(Path.Combine(stage,n))==HashFile(Path.Combine(dir,n)))continue;TryReplace(Path.Combine(stage,n),Path.Combine(dir,n),Path.Combine(stage,n+".old"));moved.Add(n);}}
 catch{foreach(var n in moved)TryReplace(Path.Combine(stage,n+".old"),Path.Combine(dir,n),null);throw;}}
 static int ApplyLocal(string[] args){
 try{
 var proc=Process.GetProcessById(int.Parse(args[1]));if(!String.Equals(proc.MainModule.FileName,Path.Combine(install,"OKFile.exe"),StringComparison.OrdinalIgnoreCase))throw new IOException("请将主程序命名为 OKFile.exe 后重试");
 var stage=Path.Combine(install,Guid.Parse(args[2]).ToString("N"));
 File.WriteAllText(Path.Combine(stage,"ready"),"ok");if(!proc.WaitForExit(25000))throw new IOException("原程序尚未退出");
 if(HashFile(Path.Combine(stage,core[0]))!=args[3]||HashFile(Path.Combine(stage,core[1]))!=args[4])throw new IOException("更新文件已发生变化");
 Swap(install,stage);try{foreach(var n in core){File.Delete(Path.Combine(stage,n+".old"));File.Delete(Path.Combine(stage,n));}File.Delete(Path.Combine(stage,"ready"));Directory.Delete(stage,false);}catch(IOException){}catch(UnauthorizedAccessException){}
 Process.Start(Path.Combine(install,"OKFile.exe"));return 0;
 }catch(Exception e){MessageBox.Show("安装更新失败，请核对程序目录及备份。"+e.Message);return 1;}}
 void Upgrade(Form settings,bool rollback,string online=null,Version expected=null){
 if(transfer6||unpacking||busy||refreshing)throw new IOException("请等待当前任务结束");
 if(!CI.Equals(Application.ExecutablePath,Path.Combine(install,"OKFile.exe")))throw new IOException("请先将主程序恢复为 OKFile.exe，再打开更新。");string zip=rollback?backup:online;
 if(!rollback&&(online==null||expected==null))throw new IOException("请重新检查在线更新");
 if(!File.Exists(zip))throw new IOException(rollback?"还没有上一版备份":"下载文件缺失，请重试");
 var id=Guid.NewGuid().ToString("N");string stage=Path.Combine(install,id);
 bool keep=false;
 try{
 Version version=Stage(zip,stage);if(expected!=null&&version.ToString(3)!=expected.ToString())throw new IOException("版本不符");Version now=typeof(OKFile).Assembly.GetName().Version;
 if(!rollback&&version<=now)throw new IOException("请选择高于 "+now.ToString(3)+" 的版本。");
 if(MessageBox.Show(settings,"当前 "+now.ToString(3)+"   →   "+version.ToString(3)+"\r\n"+zip+"\r\n将备份现有程序并重启。该功能不验证发布者签名，仅安装可信来源的包。","确认更新",MessageBoxButtons.YesNo,MessageBoxIcon.Warning,MessageBoxDefaultButton.Button2)!=DialogResult.Yes)return;
 if(transfer6||unpacking||busy||refreshing)throw new IOException("请等待当前文件任务结束");if(prev7!=null&&!prev7.HasExited){prev7.CloseMainWindow();if(!prev7.WaitForExit(1500))throw new IOException("请关闭预览窗口再重试。");}
 string helper=Path.Combine(install,"OKFile.LocalUpdate."+now+".exe");if(!File.Exists(helper)||HashFile(helper)!=HashFile(Application.ExecutablePath)){if(File.Exists(helper))helper=Path.Combine(install,"OKFile.LocalUpdate."+id+".exe");File.Copy(Application.ExecutablePath,helper);}
 var p=Process.Start(helper,"--apply "+Process.GetCurrentProcess().Id+" "+id+" "+HashFile(Path.Combine(stage,core[0]))+" "+HashFile(Path.Combine(stage,core[1])));
 for(int i=0;i<100&&!File.Exists(Path.Combine(stage,"ready"));i++)System.Threading.Thread.Sleep(50);
 if(!File.Exists(Path.Combine(stage,"ready")))throw new IOException("更新助手未能启动，请退出托盘后将完整 ZIP 解压至独立目录");
 keep=true;halt=true;exiting=true;if(settings!=this)settings.Close();BeginInvoke((Action)(()=>Close()));
 }finally{if(!keep&&Directory.Exists(stage)){foreach(string n in core)File.Delete(Path.Combine(stage,n));Directory.Delete(stage,false);}}
 }
}























