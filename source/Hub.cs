using System;
using System.Linq;
using System.IO;
using System.Drawing;
using System.Windows.Forms;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Diagnostics;
using System.Text.RegularExpressions;
using System.Runtime.InteropServices;
partial class OKFile{
string Local(string key){return Path.Combine(home,key+".txt");}
List<string> Read6(string k){try{return File.ReadLines(Local(k)).Take(500).ToList();}catch{return new List<string>();}}
void Write6(string k,IEnumerable<string> lines){Directory.CreateDirectory(home);File.WriteAllLines(Local(k),lines.Take(500));}
void Push6(string k,string line){try{Write6(k,new[]{line}.Concat(Read6(k)).Distinct(CI));}catch(Exception e){status.Text="记录写入失败 "+e.Message;}}
void Track(string action,string from,string to){try{var f=new FileInfo(to==""?from:to);Push6("history6",String.Join("\t",DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),action,from,to,f.Exists?f.Length+"-"+f.LastWriteTimeUtc.Ticks:""));}catch(Exception e){status.Text=e.Message;}}
Form Window6(string title,int w,int h){return new Form{Icon=Icon,Text="OKFile   /   "+title,AutoScaleMode=AutoScaleMode.None,Font=Font,BackColor=Color.FromArgb(250,244,246),ClientSize=new Size(Px(w),Px(h)),StartPosition=FormStartPosition.CenterScreen};}
Button B6(Control bar,string name,Action click){var b=new Button{AutoSize=true,MinimumSize=new Size(0,Px(29)),AutoSizeMode=AutoSizeMode.GrowAndShrink,Padding=new Padding(Px(5),Px(1),Px(5),Px(1)),Text=name,BackColor=Color.White,FlatStyle=FlatStyle.Flat};b.FlatAppearance.BorderSize=0;b.Click+=(s,e)=>{try{click();}catch(Exception ex){MessageBox.Show(ex.Message);}};bar.Controls.Add(b);return b;}
Candidate CompareFiles(Candidate a,List<Candidate> group){
 using(var d=Window6("选择保留的副本",800,310)){
 var pick=new ComboBox{Dock=DockStyle.Top,DropDownStyle=ComboBoxStyle.DropDownList};var pane=new TableLayoutPanel{Dock=DockStyle.Fill,ColumnCount=2,RowCount=1};
 pane.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,50));pane.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,50));
 var opts=group.Where(x=>x!=a).OrderByDescending(x=>x.keep).ToList();pick.Items.AddRange(opts.Select(x=>x.p).ToArray());
 Candidate result=null;Action show=()=>{pane.Controls.Clear();foreach(var x in new[]{a,opts[pick.SelectedIndex]}){
 var p=new Panel{Dock=DockStyle.Fill,Padding=new Padding(9),BackColor=Color.White};pane.Controls.Add(p);
 var t=new TextBox{Multiline=true,ReadOnly=true,BorderStyle=BorderStyle.None,Dock=DockStyle.Fill,BackColor=Color.White,Text=x.p+"\r\n\r\n"+fmt(x.size)+"\r\n修改于 "+x.time.ToLocalTime()+"\r\nSHA-256 一致"};
 var b=B6(p,"保留这一份",()=>{result=x;d.Close();});b.Dock=DockStyle.Bottom;b.BackColor=Color.MistyRose;p.Controls.Add(t);t.BringToFront();}};
 pick.SelectedIndexChanged+=(s,e)=>show();pick.SelectedIndex=0;d.Controls.Add(pane);d.Controls.Add(pick);d.ShowDialog();return result;}}
void PeekWindow(string path){
 var d=Window6(Path.GetFileName(path),690,475);d.KeyPreview=true;d.KeyDown+=(s,e)=>{if(e.KeyCode==Keys.Escape||e.KeyCode==Keys.Space)d.Close();};
 var t=new TextBox{Dock=DockStyle.Fill,ReadOnly=true,Multiline=true,ScrollBars=ScrollBars.Vertical,Text=path,BackColor=Color.White};
 Place7(d);d.Controls.Add(t);d.Shown+=async(s,e)=>{try{
 if(Regex.IsMatch(path,@"(?i)\.(png|bmp|jpg|jpeg|gif|tif|tiff|ico|webp)$")){
 var img=await Task.Run(()=>{return Image64(path);});if(d.IsDisposed){img.Dispose();return;}t.Visible=false;var p=new PictureBox{BackColor=Color.FromArgb(38,33,30),Dock=DockStyle.Fill,Image=img,SizeMode=PictureBoxSizeMode.Zoom};d.Controls.Add(p);p.BringToFront();d.FormClosed+=(ss,ee)=>img.Dispose();p.DoubleClick+=(ss,ee)=>p.SizeMode=p.SizeMode==PictureBoxSizeMode.Zoom?PictureBoxSizeMode.CenterImage:PictureBoxSizeMode.Zoom;}
 else if(Regex.IsMatch(path,@"(?i)\.(txt|md|csv|log|json|xml|ini|srt|cs)$"))t.Text=await Task.Run(()=>{using(var f=File.OpenText(path)){char[] a=new char[65536];return new string(a,0,f.ReadBlock(a,0,a.Length));}});
 else if(path.EndsWith(".wav",StringComparison.OrdinalIgnoreCase)){var sound=new System.Media.SoundPlayer(path);d.FormClosed+=(ss,ee)=>{sound.Stop();sound.Dispose();};sound.Play();}
 else{var f=new FileInfo(path);t.Text=path+"\r\n"+fmt(f.Length)+"  ·  "+f.LastWriteTime+"\r\n此格式仅显示文件信息。";}
 }catch(Exception err){Error7(err.Message);if(!d.IsDisposed)t.Text=err.Message;}};Application.Run(d);}
HashSet<string> basket=new HashSet<string>(CI);
volatile bool paused6;
Form float6,hub6;
Action refresh6;
string active6="";
void Float6(){
 if(float6!=null&&!float6.IsDisposed){float6.Activate();return;}
 var f=float6=Window6("暂存篮",220,68);f.TopMost=true;f.AllowDrop=true;var bar=new FlowLayoutPanel{Dock=DockStyle.Fill};f.Controls.Add(bar);
 B6(bar,"拖入暂存",()=>Hub(4));B6(bar,"搜索",Quick);
 f.DragEnter+=(s,e)=>e.Effect=e.Data.GetDataPresent(DataFormats.FileDrop)?DragDropEffects.Copy:DragDropEffects.None;
 f.DragDrop+=(s,e)=>{foreach(string p in (string[])e.Data.GetData(DataFormats.FileDrop))if(File.Exists(p))basket.Add(p);f.Text="暂存篮 · "+basket.Count+" 项";Hub(4);};f.Show();}
class Entry6{public string path,note;public long bytes;public DateTime date;public string[] raw;public Entry6(string p,string n="",long b=-1,DateTime t=default(DateTime)){path=p;note=n;bytes=b;date=t;}}
void Locate6(string p){if(!String.IsNullOrEmpty(p))Process.Start("explorer.exe","/select,"+Q(p));}
async void Transfer6(bool move){
 if(busy||refreshing||transfer6||basket.Count==0)return;
 using(var dialog=new FolderBrowserDialog()){if(dialog.ShowDialog()!=DialogResult.OK)return;
 var files=basket.ToArray();string dir=dialog.SelectedPath;
 if(MessageBox.Show(String.Join("\n",files.Take(8))+"\n共 "+files.Length+" 项 · "+(move?"移动":"复制")+"到 "+dir+"\n同名文件不会覆盖。","确认操作",MessageBoxButtons.OKCancel,MessageBoxIcon.Warning,MessageBoxDefaultButton.Button2)!=DialogResult.OK)return;
 transfer6=true;try{
 if(move)await Task.Run(()=>{var guardRoots=Protected141();if(guardRoots.Count>0)Guard100(guardRoots,files,System.Threading.CancellationToken.None);});
 foreach(var p in files){
 var dest=Path.Combine(dir,Path.GetFileName(p));active6="正在处理 "+p;await Task.Run(()=>{if(move)File.Move(p,dest);else File.Copy(p,dest,false);});
 basket.Remove(p);Track(move?"移动":"复制",p,dest);if(move)AfterMove135(p,dest);}
 }catch(Exception e){MessageBox.Show("已停止，未完成项保留在暂存篮。\n"+e.Message);}finally{transfer6=false;active6="";if(move)try{Save(false);}catch(Exception e){MessageBox.Show(e.Message);}if(!halt&&!IsDisposed&&!Disposing&&refresh6!=null)try{refresh6();}catch(Exception err135){Log82("Transfer6.refresh",err135);}}}}
bool transfer6;
void Undo6(Entry6 row){
 var r=row.raw;if(r==null||r.Length<5)return;
 if(r[1]=="回收"){Process.Start("explorer.exe","shell:RecycleBinFolder");return;}
 if(r[1]=="改名"){Rename(true);return;}
 if(r[1]!="归档"&&r[1]!="移动"){MessageBox.Show("该操作只提供记录。");return;}
 var f=new FileInfo(r[3]);if(!f.Exists||r[4]!=f.Length+"-"+f.LastWriteTimeUtc.Ticks||File.Exists(r[2])||Directory.Exists(r[2]))throw new IOException("文件已变更或目标已存在");
 if(MessageBox.Show(r[3]+"\n恢复到\n"+r[2],"恢复文件",MessageBoxButtons.OKCancel)!=DialogResult.OK)return;
 Protect141(new[]{r[3]});File.Move(r[3],r[2]);Track("恢复",r[3],r[2]);AfterMove135(r[3],r[2]);Save(false);refresh6();}

ComboBox page6;
void Hub(int initial=0){
 if(stage080!=null&&!building080){NavigateHub080(initial);return;}
 if(hub6!=null&&!hub6.IsDisposed){page6.SelectedIndex=initial;hub6.Activate();refresh6();return;}
 var d=hub6=Window6("工具中心",970,580);
 var bar=new FlowLayoutPanel{Dock=DockStyle.Top,Height=Px(102),Padding=new Padding(8),AutoScroll=true};
 var page=page6=new ComboBox{Width=Px(150),DropDownStyle=ComboBoxStyle.DropDownList};
 page.Items.AddRange("文件时间线|磁盘空间|大文件|长期未修改|暂存篮|收藏与颜色|剪贴板路径|操作历史|下载记录|下载体检|后台任务".Split('|'));
 var filter=new ComboBox{Width=Px(112),DropDownStyle=ComboBoxStyle.DropDownList};
 var info=new Label{Dock=DockStyle.Bottom,Height=Px(32),TextAlign=ContentAlignment.MiddleLeft,AutoEllipsis=true};
 var lv=new ListView{View=View.Details,FullRowSelect=true,MultiSelect=true,Dock=DockStyle.Fill,VirtualMode=true,HideSelection=false};
 foreach(var c in new[]{"名称","大小","时间","说明","完整路径"})lv.Columns.Add(c,Px(c=="完整路径"?500:c=="时间"?160:c=="大小"?94:240));
 var map=new Panel{Dock=DockStyle.Top,Height=Px(153),Visible=false};
 d.Controls.AddRange(new Control[]{lv,map,bar,info});
 List<Entry6> data=new List<Entry6>();int epoch=0;
 Func<Entry6> selected=()=>lv.SelectedIndices.Count==0?null:data[lv.SelectedIndices[0]];
 lv.RetrieveVirtualItem+=(s,e)=>{if(e.ItemIndex>=data.Count){e.Item=new ListViewItem("");return;}var x=data[e.ItemIndex];
 e.Item=new ListViewItem(new[]{Path.GetFileName(x.path),x.bytes<0?"":fmt(x.bytes),x.date==default(DateTime)?"":x.date.ToString("yyyy-MM-dd HH:mm"),x.note,x.path});
 if(page.SelectedIndex==5)e.Item.BackColor=Color.FromName(x.note);};
 ClickList080(lv,i=>page.SelectedIndex==8&&i<data.Count?data[i].path:null);
 lv.DoubleClick+=(s,e)=>{var x=selected();if(page.SelectedIndex==8&&x!=null&&ClickFile080(x.path))return;if(x!=null&&page.SelectedIndex!=10)Locate6(x.path);};
 Keys714(lv);lv.KeyDown+=(s,e)=>{if(page.SelectedIndex!=10&&e.KeyCode==Keys.Space&&selected()!=null){e.SuppressKeyPress=true;Peek(selected().path);}};
 map.Paint+=(s,e)=>{long total=data.Sum(x=>x.bytes);int left=0,i=0;foreach(var x in data.Take(20)){if(total==0)break;int w=(int)(map.Width*(double)x.bytes/total);var box=new Rectangle(left,2,Math.Max(0,w-2),map.Height-5);
 using(var b=new SolidBrush(new[]{Color.Pink,Color.PowderBlue,Color.PaleGoldenrod,Color.Thistle,Color.LightSeaGreen}[i++%5]))e.Graphics.FillRectangle(b,box);
 if(w>50)TextRenderer.DrawText(e.Graphics,Path.GetFileName(x.path)+"\n"+fmt(x.bytes),Font,box,Color.Black,TextFormatFlags.HorizontalCenter|TextFormatFlags.VerticalCenter|TextFormatFlags.EndEllipsis);left+=w;}};
 refresh6=()=>{if(d.IsDisposed||d.Disposing||page.SelectedIndex<0)return;
 int token=++epoch,k=page.SelectedIndex,n=Math.Max(0,filter.SelectedIndex);
 lv.SelectedIndices.Clear();lv.VirtualListSize=0;data=new List<Entry6>();map.Visible=k==1;map.Invalidate();
 if(k==10){info.Text="任务状态每秒刷新 · 停止监听不影响已下载文件";return;}
 if(busy||refreshing){info.Text="索引更新中，完成后点刷新";return;}
 info.Text="读取中…";var items=k<4?all.ToArray():new Item[0];var bag=basket.ToArray();var dirs=sources.ToArray();
 Task.Run(()=>{
 if(k==0&&n==4)return items.Select(x=>{try{return new Entry6(x.path,"创建时间",x.size,File.GetCreationTime(x.path));}catch{return null;}}).Where(x=>x!=null&&x.date>=DateTime.Today.AddDays(-6)).OrderByDescending(x=>x.date).ToList();
 if(k==1)return items.GroupBy(x=>Path.GetDirectoryName(x.path),CI).Select(g=>new Entry6(g.Key,g.Count()+" 个文件",g.Sum(x=>x.size))).OrderByDescending(x=>x.bytes).ToList();
 if(k<4){
 DateTime now=DateTime.Today;
 var q=items.Where(x=>k==0?n==0||n==1&&x.date>=now||n==2&&x.date.Date==now.AddDays(-1)||n==3&&x.date>=now.AddDays(-((int)now.DayOfWeek+6)%7):k==2?x.size>=new long[]{500,1024,5120}[n]*1048576:x.date<now.AddMonths(-new[]{6,12,24}[n]));
 return (k==2?q.OrderByDescending(x=>x.size):k==3?q.OrderBy(x=>x.date):q.OrderByDescending(x=>x.date)).Select(x=>new Entry6(x.path,"修改时间",x.size,x.date)).ToList();}
 if(k==4)return bag.Select(x=>new Entry6(x)).ToList();
 if(k==9)return Audit6(dirs);
 var log=Read6(new[]{"pins6","clip6","history6","downloads6"}[k-5]);
 return log.Select(x=>x.Split('\t')).Where(r=>r.Length>=(k==5?2:k==6?1:4)&&(k!=8||VisibleDownloadPath(r[2]))).Select(r=>k==5?new Entry6(r[0],r[1]):k==6?new Entry6(r[0]):new Entry6(r[2],r[1]+"   "+r[3],-1,DateTime.Parse(r[0])){raw=r}).ToList();}).ContinueWith(task=>{
 var failure=task.Exception;
 try{BeginInvoke((MethodInvoker)(()=>{
 if(d.IsDisposed||d.Disposing||token!=epoch||page.SelectedIndex!=k)return;
 if(failure!=null||task.IsCanceled){info.Text=failure==null?"已停止":failure.GetBaseException().Message;return;}
 var result=task.Result;
 if(token!=epoch||d.IsDisposed)return;
 data=result;lv.VirtualListSize=data.Count;lv.Invalidate();map.Invalidate();
 info.Text="   "+data.Count+" 项   "+fmt(data.Sum(x=>Math.Max(0,x.bytes)))+"    "+(k<4?"当前索引范围 · 双击定位，空格预览":k==9?"下载目录顶层 · 同大小仅表示疑似重复":"双击定位原文件");
 }));}catch(InvalidOperationException){}},TaskScheduler.Default);};
 Action config=()=>{
 int k=page.SelectedIndex;bar.Height=Px(k==1||k==0||k==2||k==3?56:102);var retired=bar.Controls.Cast<Control>().Where(x=>x!=page&&x!=filter).ToArray();bar.Controls.Clear();foreach(var c90 in retired)c90.Dispose();bar.Controls.Add(page);filter.Items.Clear();
 if(k==0||k==2||k==3){filter.Items.AddRange((k==0?"全部|今天|昨天|本周|近七天新增":k==2?"500 MB|1 GB|5 GB":"半年|一年|两年").Split('|'));bar.Controls.Add(filter);filter.SelectedIndex=0;}
 Action<string,Action> add=(t,a)=>B6(bar,t,a);
 add("文件助手",()=>Work7());add("统一设置",Prefs7);add("刷新",refresh6);add("悬浮窗",Float6);
 if(k!=10){add("定位",()=>{if(selected()!=null)Locate6(selected().path);});add("复制路径",()=>CopyPaths(lv.SelectedIndices.Cast<int>().Select(i=>data[i].path))); }
 if(k==0||k==2||k==3||k==8||k==9)add("加入暂存",()=>{foreach(int i in lv.SelectedIndices)if(k!=1)basket.Add(data[i].path);info.Text="暂存篮 "+basket.Count+" 项";});
 if(k==4){add("解压选中项",()=>{if(selected()!=null&&Regex.IsMatch(selected().path,@"(?i)\.(rar|zip|7z)$"))Unpack6(selected().path);});add("添加文件",()=>{using(var p=new OpenFileDialog{Multiselect=true})if(p.ShowDialog()==DialogResult.OK){foreach(var path in p.FileNames)basket.Add(path);refresh6();}});add("复制到",()=>Transfer6(false));add("移动到",()=>Transfer6(true));add("移出暂存",()=>{foreach(int i in lv.SelectedIndices)basket.Remove(data[i].path);refresh6();});add("批量改名",()=>{try{external=basket.Select(p=>new Item(new FileInfo(p))).ToList();if(external.Count>0)Rename(false);}finally{external=null;}});}
 if(k==5){add("收藏目录",()=>{using(var p=new FolderBrowserDialog())if(p.ShowDialog()==DialogResult.OK){Pin6(p.SelectedPath,"MistyRose");refresh6();}});foreach(var color in new[]{"MistyRose","LightCyan","Honeydew","Lavender"}){var b=B6(bar,"●",()=>{if(selected()!=null){Pin6(selected().path,color);refresh6();}});b.BackColor=Color.FromName(color);}add("取消收藏",()=>{if(selected()!=null){Pin6(selected().path,"");refresh6();}});add("打开目录",()=>{if(selected()!=null&&Directory.Exists(selected().path))Process.Start("explorer.exe",Q(selected().path));});}
 if(k==6){add("清空记录",()=>{Write6("clip6",new string[0]);refresh6();});}
 if(k==7)add("撤销 / 回收站",()=>{if(selected()!=null)Undo6(selected());});
 if(k==8){add("下载设置",DownloadOptions);add("查看来源与详情",()=>{if(selected()!=null)MessageBox.Show(selected().note);});add("核对并回收 ZIP",()=>{if(selected()!=null)ZipReview6(selected().path);});}
 if(k==9)add("深度查重",Cleanup);
 if(k==10){add("取消解压",()=>cancelExtract6=true);add("暂停 / 继续",()=>paused6=!paused6);add("停止索引",()=>{cancel=true;paused6=false;});add("停止下载监听",()=>{generation++;zipReady=false;});add("继续监听",()=>{if(enabledZip&&!zipReady&&!unpacking)WatchAll();});add("检查更新",()=>Online(d));add("更新日志",()=>Process.Start("https://github.com/annwangahg-hub/OKFile/releases"));}
 if(k==10||k==6||k==9||k==8){foreach(var label in (k==10?"启动检查更新":k==6?"记录复制的文件路径":k==9?"每周下载体检":"解压后询问回收").Split('|')){
 var cb=new CheckBox{AutoSize=true,Text=label,Checked=opts6.Contains(label)};bar.Controls.Add(cb);cb.CheckedChanged+=(s,e)=>{if(label==lookKey63){SetLook63(cb.Checked);return;}if(label=="解压后询问回收"){if(cb.Checked)opts6.Remove(NoZipAsk);else opts6.Add(NoZipAsk);}if(cb.Checked)opts6.Add(label);else opts6.Remove(label);Write6("prefs6",opts6);Hot6();};}}
 refresh6();};
 var timer=new Timer{Interval=450};timer.Tick+=(s,e)=>{if(page.Visible&&page.SelectedIndex==10){data=new List<Entry6>{new Entry6("托管内存",GC.GetTotalMemory(false)/1048576+" MB"),new Entry6("文件索引",busy?status.Text:"空闲"),new Entry6("下载监听",zipReady?"运行中":"未监听"),new Entry6("解压与核对",unpacking?job6:"空闲"),new Entry6("暂存篮",transfer6?active6:"空闲")};lv.VirtualListSize=data.Count;lv.Invalidate();info.Text=(paused6?"已暂停扫描和新下载队列":"运行中")+"   "+(busy?status.Text:"索引空闲")+"   "+(unpacking?"下载处理中 "+job6:zipReady?"监听中":"未监听")+"   "+active6;}};timer.Start();
 d.FormClosed+=(s,e)=>{timer.Dispose();epoch++;refresh6=null;};page.SelectedIndexChanged+=(s,e)=>config();filter.SelectedIndexChanged+=(s,e)=>{if(filter.SelectedIndex>=0)refresh6();};page.SelectedIndex=initial;if(building080)Mount080(d,"工具中心");else d.Show(this);}
void Pin6(string path,string color){var a=Read6("pins6").Where(x=>!CI.Equals(x.Split('\t')[0],path)).ToList();if(color!="")a.Insert(0,path+"\t"+color);Write6("pins6",a);}

HashSet<string> opts6=new HashSet<string>();string job6="";
[DllImport("user32.dll")]static extern uint GetClipboardSequenceNumber();
uint seq6;bool reading95;
 async void ReadPaths95(uint revision){
 reading95=true;try{
 List<string> valid=null;
 using(var worker=new Bin94()){await worker.Run(()=>{
 var paths=Clipboard.ContainsFileDropList()?Clipboard.GetFileDropList().Cast<string>():Clipboard.ContainsText()?Clipboard.GetText().Split('\n'):new string[0];
 valid=paths.Take(100).Select(p=>p.Trim().Trim('"')).Where(p=>Regex.IsMatch(p,@"^[a-zA-Z]:\\[^<>|""\r\n\t]*$")).ToList();
 });}
 if(IsDisposed||halt||!opts6.Contains("记录复制的文件路径")||revision!=GetClipboardSequenceNumber())return;
 if(valid.Count>0)Write6("clip6",valid.Concat(Read6("clip6")).Distinct(CI).Take(100));
 }catch(Exception){}finally{reading95=false;}
 }
void Hot6(){Sync110();seq6=GetClipboardSequenceNumber();}
List<Entry6> Audit6(string[] dirs){
 var a=new List<Entry6>();foreach(string dir in (dirs.Length==0?new[]{DefaultDownloads()}:dirs).Distinct(CI))try{foreach(var f in new DirectoryInfo(dir).EnumerateFiles())if(SafeNode(f)&&!IsLocalStateFile(f.Name))a.Add(new Entry6(f.FullName,"",f.Length,f.LastWriteTime));}catch(IOException){}catch(UnauthorizedAccessException){}
 foreach(var g in a.GroupBy(x=>x.bytes)){bool dup=g.Key>0&&g.Count()>1;foreach(var x in g)x.note=(dup?"同大小 · 待核实 ":"")+(x.date<DateTime.Today.AddDays(-30)?"超过 30 天":"近期");}return a.OrderByDescending(x=>x.bytes).ToList();}
async void Weekly6(){if(!opts6.Contains("每周下载体检"))return;
 DateTime last;if(DateTime.TryParse(Read6("audit6").FirstOrDefault(),out last)&&last.AddDays(7)>DateTime.Now)return;
 try{var dirs=sources.ToArray();var r=await Task.Run(()=>Audit6(dirs));if(halt||IsDisposed)return;
 Toast(r.Count+" 项 · "+fmt(r.Sum(x=>x.bytes))+" · 同大小待核实 "+r.Count(x=>x.note.StartsWith("同大小"))+" 项","下载体检");Write6("audit6",new[]{DateTime.Now.ToString("s")});}catch(Exception ex){status.Text=ex.Message;}}
void Start6(){
 opts6=new HashSet<string>(Read6("prefs6"));if(!File.Exists(Local("prefs6")))opts6.Add(lookKey63);if(!opts6.Contains(NoZipAsk))opts6.Add("解压后询问回收");Hot6();Listen6();
 tray.ContextMenuStrip.Items.Insert(0,new ToolStripMenuItem("工具中心",null,(s,e)=>{Reveal();Hub();}));
 tray.ContextMenuStrip.Items.Insert(1,new ToolStripMenuItem("迷你悬浮窗",null,(s,e)=>Float6()));
 var t=new Timer{Interval=1000};int count=0;t.Tick+=(s,e)=>{if(count++%3600==0)Weekly6();if(!opts6.Contains("记录复制的文件路径")||seq6==GetClipboardSequenceNumber())return;
 if(reading95)return;
 seq6=GetClipboardSequenceNumber();ReadPaths95(seq6);};
 t.Start();FormClosed+=(s,e)=>{t.Dispose();if(float6!=null)float6.Close();};
 if(opts6.Contains("启动检查更新"))Online(this,true);}
static string Origin6(string p){try{
 using(var f=OpenZone6(p+":Zone.Identifier",0x80000000,7,IntPtr.Zero,3,0,IntPtr.Zero)){if(f.IsInvalid)return "";
 using(var sr=new StreamReader(new FileStream(f,FileAccess.Read))){for(int i=0;i<30&&!sr.EndOfStream;i++){var line=sr.ReadLine();Uri u;if(line!=null&&line.StartsWith("HostUrl=")&&Uri.TryCreate(line.Substring(8),UriKind.Absolute,out u)&&(u.Scheme=="https"||u.Scheme=="http"))return u.Scheme+"://"+u.Authority+u.AbsolutePath;}}}
 }catch{}return "";}
[DllImport("kernel32.dll",EntryPoint="CreateFileW",CharSet=CharSet.Unicode)]static extern Microsoft.Win32.SafeHandles.SafeFileHandle OpenZone6(string p,uint access,uint share,IntPtr sec,uint mode,uint attrs,IntPtr template);
void ZipReview6(string p){ZipReview6(p,false);} async void ZipReview6(string p,bool automatic){
 if(!p.EndsWith(".zip",StringComparison.OrdinalIgnoreCase)){MessageBox.Show("仅支持 ZIP 完整性核对");return;}
 try{var a=new Candidate(new FileInfo(p)){kind="已解压 ZIP",why="压缩包内文件逐字节一致",refPath=Path.Combine(Path.GetDirectoryName(p),Path.GetFileNameWithoutExtension(p))};
 var proof=automatic?new ZipProof82():null;await Task.Run(()=>ValidateItem(a,Exclusions(),proof));if(halt||IsDisposed)return;
 if(PreviewPlan(this,new List<Candidate>{a},false,automatic)){await Task.Run(()=>{Protect141(new[]{a.p});ValidateItem(a,Exclusions(),proof,true);});if(halt||IsDisposed)return;Recycle(a);Track("回收",p,"");}}
 catch(Exception e){MessageBox.Show("已保留原包。"+e.Message);}}
void Notice6(string p,string note,string output){
 if(IsLocalStateFile(Path.GetFileName(p)))return;
 try{Write6("downloads6",new[]{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")+"\t"+(output==null?(note=="企微目录新增"?"目录新增":"已接收"):"已解压")+"\t"+p+"\t"+note+" "+(output??"")}.Concat(Read6("downloads6").Where(line=>Output91(line.Split((char)9))!=null||!CI.Equals(line.Split((char)9).ElementAtOrDefault(2),p))));history713++;}catch(Exception ex){Record(ex.Message);}
 if(!Allow141(p))return;
 bool early=early713.ContainsKey(p);
 bool ask=Importable(p)&&!opts6.Contains(NoAsk);
 if(notifyZip&&ask&&!early)Ask713(p);
 if(notifyZip&&(!ask&&!early||output!=null||note.Contains("内容重复")))Card713(p,note,output,false);
 if(output!=null&&opts6.Contains("解压后询问回收")&&p.EndsWith(".zip",StringComparison.OrdinalIgnoreCase)&&CI.Equals(output,Path.Combine(Path.GetDirectoryName(p),Path.GetFileNameWithoutExtension(p))))ZipReview6(p,true);
 }
 void Card713(string p,string note,string output,bool fast){
 if(IsLocalStateFile(Path.GetFileName(p))||!Allow141(p))return;
 var f=new PassiveTip{Icon=Icon,Text=note=="企微目录新增"?"OKFile · 企微目录新增":note.Contains("内容重复")?"发现重复下载":"OKFile · 下载完成",TopMost=true,ShowInTaskbar=false,StartPosition=FormStartPosition.Manual,BackColor=BackColor,ClientSize=new Size(Px(690),Px(95))};
 var area=Screen.FromControl(this).WorkingArea;f.Location=new Point(area.Right-f.Width-14,area.Bottom-f.Height-14);
 var bar=new FlowLayoutPanel{Dock=DockStyle.Bottom,Height=Px(50)};f.Controls.Add(bar);
 f.Controls.Add(new Label{Dock=DockStyle.Top,Height=Px(38),Text=output==null?Path.GetFileName(p)+"   "+note:"已解压到 "+Path.GetFileName(output),UseMnemonic=false,AutoEllipsis=true});
 if(output!=null){B6(bar,"打开文件夹",()=>{try{if(Directory.Exists(output))Process.Start("explorer.exe",Q(output));else MessageBox.Show(output+" 已移动或无法访问");}catch(Exception ex){MessageBox.Show(ex.Message);}});B6(bar,"定位",()=>Locate6(output));}else{B6(bar,"打开",()=>Open140(p));B6(bar,"定位",()=>Locate6(p));}B6(bar,"下载记录",()=>{Reveal();Hub(8);});B6(bar,"移动到",()=>MoveCard7(p));B6(bar,"回收…",()=>Card7(p));B6(bar,"忽略同名",()=>{Mute141(new[]{p});f.Close();});
 if(output==null&&(!fast||!unzip)&&Regex.IsMatch(p,@"(?i)\.(zip|rar|7z)$"))B6(bar,"解压",()=>Unpack6(p));
 var t=new Timer{Interval=8500};t.Tick+=(s,e)=>f.Close();f.FormClosed+=(s,e)=>t.Dispose();f.Show();t.Start();}

async void Unpack6(string path){if(unpacking)return;unpacking=true;try{var dest=await Task.Run(()=>ExtractZip(path));Notice6(path,"",dest);}catch(Exception e){MessageBox.Show(e.Message);}finally{unpacking=false;}}
}








