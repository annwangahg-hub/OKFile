using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Drawing;
using System.Windows.Forms;
using System.Threading;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Text.RegularExpressions;
partial class OKFile{
 static string DesktopGroup90(string p){
 if(Directory.Exists(p))return "文件夹";
 var ext=Path.GetExtension(p).ToLowerInvariant();
 if(Regex.IsMatch(ext,@"^\.(exe|lnk|url|msi)$"))return "软件与快捷方式";
 if(Regex.IsMatch(ext,@"^\.(wav|mp3|m4a|ogg|flac|rpp|wproj|aiff|bwf)$"))return "音频与工程";
 if(Regex.IsMatch(ext,@"^\.(mov|mp4|png|jpg|gif|webp|jpeg|avi)$"))return "图片与视频";
 if(Regex.IsMatch(ext,@"^\.(zip|rar|7z)$"))return "压缩包";
 if(Regex.IsMatch(ext,@"^\.(docx?|xlsx?|pdf|pptx?|txt|csv)$"))return "文档";
 return "其他";
 }
 int Days90(){int d;return int.TryParse(Read6("tempDays90").FirstOrDefault(),out d)&&d>=1&&d<=365?d:7;}
 List<Row90> Temporary90(int days){
 var rows=new List<Row90>();var paths=new HashSet<string>(CI);
 foreach(var line in Read6("temp90").Concat(Read6("temp7"))){
 var a=line.Split('\t');long ticks;
 if(a.Length<2||!long.TryParse(a[1],out ticks)||ticks<0||ticks>DateTime.UtcNow.Ticks||!File.Exists(a[0])||!paths.Add(a[0]))continue;
 var date=new DateTime(ticks,DateTimeKind.Utc);int age=(DateTime.UtcNow-date).Days;
 rows.Add(new Row90(age>=days?"到期":"临时",Path.GetFileName(a[0]),"已加入 "+age+" 天 · 仅提醒",a[0],"",date.ToLocalTime().ToString("yyyy-MM-dd HH:mm")));
 }
 if(Directory.Exists(TempDir7))foreach(var p in Directory.EnumerateFiles(TempDir7))if(paths.Add(p))rows.Add(new Row90("临时",Path.GetFileName(p),"桌面临时目录",p));
 return rows;}
 async void Remind90(){
 try{var days=Days90();var n=await Task.Run(()=>Temporary90(days).Count(x=>x.group=="到期"&&!Under(x.path,TempDir7)));
 if(n>0&&!halt&&!IsDisposed)Toast(n+" 项临时文件已满 "+days+" 天，未移动或删除。","临时区");}catch(Exception ex){Log82("temp",ex);}}
 static List<Row90> History90(IEnumerable<string> history,IEnumerable<string> events,bool trace,string root,int days){
 var rows=new List<Row90>();var changes=new List<string[]>();var limit=DateTime.Now.AddDays(-days);
 foreach(var a in history.Concat(events).Distinct(CI).Select(line=>line.Split('\t')).Where(a=>a.Length>=4).OrderByDescending(a=>a[0],StringComparer.Ordinal)){
 DateTime dt;if(!DateTime.TryParse(a[0],out dt)||!DownloadPath82(a[2]))continue;
 bool moved=Regex.IsMatch(a[1],"^(改名|移动|移动或改名|撤销改名|归档|恢复)$")&&DownloadPath82(a[3]);
 if(moved||!trace){
 string dest=moved||a[1]=="复制"?a[3]:a[2];
 if(trace)for(int j=changes.Count-1;j>=0;j--){var later=changes[j];if(Under(dest,later[2]))dest=later[3]+dest.Substring(later[2].Length);}
 if((days==0||dt>=limit)&&(root==""||Under(a[2],root)||Under(dest,root)))
 rows.Add(new Row90(a[1],Path.GetFileName(a[2]),trace?(File.Exists(dest)||Directory.Exists(dest)?"找到路径":"路径已失效"):"变动记录",dest,a[2],a[0]));
 }
 if(moved)changes.Add(a);
 }
 return rows;
 }
 static string Key90(FileInfo fi){return fi.FullName+"\t"+fi.Length+"\t"+fi.LastWriteTimeUtc.Ticks;}
 static List<Row90> Inbox90(IEnumerable<string> dirs,IEnumerable<string> received,IEnumerable<string> handled,bool wx,bool includeDone,CancellationToken ct){
 var rows=new List<Row90>();var visited=new HashSet<string>(CI);var done=new HashSet<string>(handled,CI);
 Action<string> add=p=>{
 if(!visited.Add(p))return;
 try{var f=new FileInfo(p);if(IsLocalStateFile(f.Name)||!f.Exists||(f.Attributes&(FileAttributes.System|FileAttributes.ReparsePoint|FileAttributes.Hidden|FileAttributes.Offline))!=0||Regex.IsMatch(f.Name,@"(?i)^(\.|~)|\.(crdownload|download|part|partial|tmp|temp|aria2|opdownload)$"))return;
 string id=Key90(f);bool ready=done.Contains(id);if(ready&&!includeDone)return;
 rows.Add(new Row90(ready?"已处理":"待处理",f.Name,Path.GetFileName(f.DirectoryName)+" · "+fmt(f.Length),p,"",f.LastWriteTime.ToString("yyyy-MM-dd HH:mm:ss")){key=id});}
 catch(IOException){}catch(UnauthorizedAccessException){}};
 if(!wx)foreach(var line in received){var a=line.Split('\t');if(a.Length>=3&&DownloadPath82(a[2]))add(a[2]);}
 foreach(string raw in dirs.Distinct(CI)){
 ct.ThrowIfCancellationRequested();var d=new DirectoryInfo(raw);
 if(Regex.IsMatch(d.Name,@"^20\d\d[-_]\d\d$")&&d.Parent!=null&&CI.Equals(d.Parent.Name,"File"))d=d.Parent;
 if(!d.Exists){rows.Add(new Row90("目录不可用",d.Name,"请检查附件目录",d.FullName));continue;}
 foreach(var folder in WatchFolders73(d,true)){
 ct.ThrowIfCancellationRequested();foreach(var file in folder.EnumerateFiles()){ct.ThrowIfCancellationRequested();add(file.FullName);}
 }}
 return rows.OrderByDescending(r=>r.time).ToList();
 }
 void TempAdd90(IEnumerable<string> paths){
 var files=paths.Distinct(CI).ToArray();
 if(files.Length==0)throw new IOException("请先选择文件");
 var lines=files.Select(p=>p+"\t"+DateTime.UtcNow.Ticks).Concat(Read6("temp90")).GroupBy(l=>l.Split((char)9)[0],CI).Select(g=>g.First()).ToList();
 if(lines.Count>500)throw new IOException("临时区最多 500 条，请先移出已处理项");
 Write6("temp90",lines);
 }
 void Pins90(){
 var menu=new ContextMenuStrip();DisposeMenu081(menu);
 foreach(var pin in book151.Rows){var path=pin.PathName;menu.Items.Add(path,null,(s,e)=>CopyPaths(new[]{path}));}
 menu.Items.Add("管理路径收藏…",null,(s,e)=>{Reveal();NavigateHub080(5);});menu.Show(Cursor.Position);
 }
 static string Csv90(string s){s=s??"";if(Regex.IsMatch(s,@"^\s*[=+\-@]"))s="'"+s;return "\""+s.Replace("\"","\"\"")+"\"";}
 static void Export90(string path,List<Row90> rows){
 using(var w=new StreamWriter(path,false,new UTF8Encoding(true))){w.WriteLine("分类,名称或ID,说明,时间,路径,原路径或参考");
 foreach(var row in rows)w.WriteLine(String.Join(",",row.Cells().Select(Csv90)));}}
 Form desk90;Action refresh90;ComboBox pages90;
 void Panel90(int start){
 if(desk90!=null&&!desk90.IsDisposed){if(pages90.SelectedIndex==start&&refresh90!=null)refresh90();else pages90.SelectedIndex=start;if(desk90.WindowState==FormWindowState.Minimized)desk90.WindowState=FormWindowState.Normal;desk90.Activate();return;}
 var f=Window6("OKFile  ·  工作台",1040,650);desk90=f;f.MinimumSize=new Size(Px(790),Px(480));f.AutoScaleMode=AutoScaleMode.None;
 var header=new FlowLayoutPanel{Dock=DockStyle.Top,Height=Px(50),Padding=new Padding(Px(8)),WrapContents=false,BackColor=Color.FromArgb(235,216,223)};
 var tools=new FlowLayoutPanel{Dock=DockStyle.Top,AutoSize=true,Padding=new Padding(Px(6)),WrapContents=true};
 var footer=new FlowLayoutPanel{Dock=DockStyle.Bottom,AutoSize=true,Padding=new Padding(Px(6))};
 var hint=new Label{Dock=DockStyle.Bottom,Height=Px(45),Padding=new Padding(Px(10),0,0,0),TextAlign=ContentAlignment.MiddleLeft,ForeColor=Color.FromArgb(101,62,79)};
 var grid=new DataGridView{Dock=DockStyle.Fill,ReadOnly=true,VirtualMode=true,AllowUserToAddRows=false,AllowUserToDeleteRows=false,AllowUserToResizeRows=false,RowHeadersVisible=false,SelectionMode=DataGridViewSelectionMode.FullRowSelect,MultiSelect=true,BorderStyle=BorderStyle.None,BackgroundColor=Color.White,GridColor=Color.FromArgb(245,237,240),CellBorderStyle=DataGridViewCellBorderStyle.SingleHorizontal};
 grid.DefaultCellStyle.SelectionBackColor=Color.FromArgb(239,211,222);grid.DefaultCellStyle.SelectionForeColor=Color.Black;grid.RowTemplate.Height=Px(30);grid.ColumnHeadersHeight=Px(35);
 int[] widths={120,230,295,150,370,370};foreach(var name in new[]{"分类","名称 / ID","说明","时间","路径","原路径 / 参考"}){int i=grid.Columns.Count;grid.Columns.Add("c"+i,name);grid.Columns[i].Width=Px(widths[i]);grid.Columns[i].SortMode=DataGridViewColumnSortMode.NotSortable;}
 f.Controls.AddRange(new Control[]{grid,tools,header,hint,footer});
 Func<string[],int,ComboBox> combo=(values,width)=>{var b=new ComboBox{DropDownStyle=ComboBoxStyle.DropDownList,Width=Px(width)};b.Items.AddRange(values);b.SelectedIndex=0;return b;};
 var preset141=combo(new[]{"仅规格","语音","音效","音乐","CG"},90);
 var pages=combo(new[]{"桌面分区","临时文件区","文件去向","文件夹时间线","企业微信附件","WAV 交付检查","台词表核对","新旧回包对比","路径收藏","待处理收件箱"},166);pages90=pages;
 var searchBox=new TextBox{Width=Px(193)};header.Controls.Add(pages);header.Controls.Add(new Label{Text="搜索",AutoSize=true,Padding=new Padding(0,Px(5),0,0)});header.Controls.Add(searchBox);
 var spec=combo(new[]{"48000","44100","96000","192000","不限"},87);var bits=combo(new[]{"24","16","32","不限"},60);var channels=combo(new[]{"不限","1","2","6","8"},62);
 var period=combo(new[]{"今天内（24h）","7 天","30 天","全部"},123);var column=new TextBox{Text="A",Width=Px(43)};
 var days=new NumericUpDown{Minimum=1,Maximum=365,Value=Days90(),Width=Px(65)};
 var done=new CheckBox{Text="含已处理",AutoSize=true};var category=combo(new[]{"全部分区","音频与工程","文档","文件夹","压缩包","图片与视频","软件与快捷方式","其他"},140);
 string root="",reference="",scope="",message="";var rows=new List<Row90>();var visible=new List<Row90>();int mode=-1;
 grid.CellValueNeeded+=(s,e)=>{if(e.RowIndex>=0&&e.RowIndex<visible.Count)e.Value=visible[e.RowIndex].Cells()[e.ColumnIndex];};
 Action filter=()=>{var key=searchBox.Text.Trim();visible=rows.Where(x=>(mode!=0||category.SelectedIndex==0||category.Text==x.group)&&(key==""||x.Cells().Any(v=>v!=null&&v.IndexOf(key,StringComparison.OrdinalIgnoreCase)>=0))).ToList();grid.RowCount=visible.Count;grid.ClearSelection();grid.Invalidate();hint.Text="显示 "+visible.Count+" / "+rows.Count+" 项   ·   "+message;};
 Func<List<Row90>> selected=()=>grid.SelectedRows.Cast<DataGridViewRow>().Where(r=>r.Index<visible.Count).Select(r=>visible[r.Index]).ToList();
 Func<Row90> one=()=>{var sel=selected();if(sel.Count!=1)throw new IOException("请选中一行");return sel[0];};
 Func<string> folder=()=>{using(var d=new FolderBrowserDialog{ShowNewFolderButton=false})return d.ShowDialog(f)==DialogResult.OK?d.SelectedPath:null;};
 CancellationTokenSource current=null;Action load=null;
 load=()=>{
 if(f.IsDisposed||f.Disposing||!IsHandleCreated||Disposing)return;
 if(current!=null)current.Cancel();var job=current=new CancellationTokenSource();var ct=job.Token;
 rows=new List<Row90>();message="正在读取，可停止…";filter();
 try{
 int k=mode;var limits141=k==5?Limits141(preset141.SelectedIndex):null;var dir=root;var other=reference;var col=column.Text;int rate,depth,ch;int.TryParse(spec.Text,out rate);int.TryParse(bits.Text,out depth);int.TryParse(channels.Text,out ch);
 int span=new[]{1,7,30,0}[period.SelectedIndex];var folderFilter=scope;bool both=done.Checked;var roots90=sources.ToArray();int age=(int)days.Value;
 if(k==2||k==3)Drain7();
 string summary="";
 Task.Run(()=>{
 var list=new List<Row90>();
 if(k==0){
 var desktop=Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory);
 foreach(var entry in new DirectoryInfo(desktop).EnumerateFileSystemInfos()){ct.ThrowIfCancellationRequested();if((entry.Attributes&(FileAttributes.Hidden|FileAttributes.System))==0)list.Add(new Row90(DesktopGroup90(entry.FullName),entry.Name,"双击打开目录或预览",entry.FullName,"",entry.LastWriteTime.ToString("yyyy-MM-dd HH:mm")));}
 summary="虚拟分组 · 原文件留在桌面";return list.OrderBy(x=>x.group).ThenBy(x=>x.name).ToList();}
 if(k==1){summary="到期只提醒 · 移出列表不删除文件";return Temporary90(age);}
 if(k==2||k==3){summary=(folderFilter==""?"已记录的路径":folderFilter)+" · 最近操作和监听事件各最多 500 条";return History90(Read6("history6"),Read6("events7"),k==2,folderFilter,k==2?0:span);}
 if(k==4||k==9){
 var wx=Read6("wx90").Concat(Read6("downloadOrigins713").Where(l=>l.EndsWith("\t企业微信")).Select(l=>l.Split('\t')[0])).Concat(roots90.Where(p=>Regex.IsMatch(p,@"(?i)\\(wxwork|企业微信|wecom)(\\|$)"))).Distinct(CI).ToArray();
 summary=k==4?"选企业微信 Cache\\File 或 WXWork 目录 · 跨月只读汇总":"下载记录与企业微信附件 · 处理状态手动标记";
 return Inbox90(wx,Read6("downloads6"),(File.Exists(Local("done90"))?File.ReadAllLines(Local("done90")):new string[0]),k==4,k==4||both,ct);}
 if(k==8){summary="从托盘右键复制收藏路径，在打开或保存窗口粘贴";return book151.Rows.Where(x=>x.Folder).Select(x=>x.PathName).Select(p=>new Row90("常用目录",Path.GetFileName(p),"复制路径后粘贴到地址栏",p)).ToList();}
 if(dir==""||k!=5&&other==""){summary=k==5?"选择交付目录，递归检查 WAV 文件头":k==6?"选择录音目录和台词表 · 第一张表，ID 列与 WAV 文件名匹配":"分别选择新版和旧版目录，按相对路径核对 WAV";return list;}
 list=Audio90(k,dir,other,col,rate,depth,ch,ct,limits141);summary=String.Join("   ",list.GroupBy(x=>x.group).Select(g=>g.Key+" "+g.Count()))+"   ·   "+dir+(other==""?"":"  /  "+other);return list;
 },ct).ContinueWith(task=>{
 var failure=task.Exception;
 try{
 BeginInvoke((MethodInvoker)(()=>{
 try{
 if(current!=job||ct.IsCancellationRequested||task.IsCanceled||f.IsDisposed||f.Disposing||desk90!=f)return;
 if(failure!=null){message="读取未完成 · "+failure.GetBaseException().Message;}
 else{rows=task.Result;message=summary;}
 filter();
 }finally{if(current==job)current=null;job.Dispose();}
 }));
 }catch(InvalidOperationException){job.Dispose();}
 },TaskScheduler.Default);
 }catch(Exception ex){if(current==job)current=null;job.Dispose();message="读取未完成 · "+ex.Message;filter();}
 };
 refresh90=load;B6(header,"刷新",load);B6(header,"停止",()=>{if(current!=null){current.Cancel();message="已停止";filter();}});
 B6(header,"导出 CSV",()=>{if(visible.Count==0)return;using(var save=new SaveFileDialog{Filter="CSV 文件|*.csv",FileName=pages.Text+".csv"})if(save.ShowDialog(f)==DialogResult.OK)Export90(save.FileName,visible);});
 Action<string,Action> button=(name,fn)=>B6(tools,name,fn);
 Action<string> label=text=>tools.Controls.Add(new Label{AutoSize=true,Text=text,Padding=new Padding(0,Px(6),0,0)});
 Action preview=()=>{var row=one();var p=row.path==""?row.other:row.path;if(Directory.Exists(p))System.Diagnostics.Process.Start("explorer.exe",Q(p));else if(File.Exists(p))Peek(p);else throw new IOException("路径已失效");};
 B6(footer,"预览 / 进入",preview);B6(footer,"定位",()=>{var path=one().path;if(!File.Exists(path)&&!Directory.Exists(path))throw new IOException("当前路径不存在");Locate6(path);});
 B6(footer,"复制路径",()=>{var paths=selected().Select(x=>x.path).Where(x=>x!="").ToArray();if(paths.Length>0)CopyPaths(paths);});
 B6(footer,"加入临时区",()=>{var paths=selected().Select(x=>x.path).Where(File.Exists).ToArray();if(paths.Length==0)throw new IOException("请选择文件");var items=Read6("temp90").Where(l=>!paths.Contains(l.Split('\t')[0],CI)).ToList();if(paths.Length+items.Count>500)throw new IOException("临时区最多 500 条，请先移出已处理项");Write6("temp90",paths.Select(p=>p+"\t"+DateTime.UtcNow.Ticks).Concat(items));pages.SelectedIndex=1;});
 B6(footer,"关闭",()=>f.Close());
 grid.CellDoubleClick+=(s,e)=>{if(e.RowIndex>=0)try{preview();}catch(Exception ex){hint.Text=ex.Message;}};
 grid.KeyDown+=(s,e)=>{if(e.KeyCode==Keys.Space){e.SuppressKeyPress=true;try{preview();}catch(Exception ex){hint.Text=ex.Message;}}};
 Action config=()=>{
 mode=pages.SelectedIndex;grid.Columns[2].Width=Px(mode==5?1050:295);searchBox.Clear();root=reference=scope="";
 foreach(Control old in tools.Controls.Cast<Control>().ToArray()){tools.Controls.Remove(old);if(old is Button||old is Label)old.Dispose();}
 if(mode==0){tools.Controls.Add(category);button("临时文件区",()=>pages.SelectedIndex=1);}
 if(mode==1){label("提醒天数");tools.Controls.Add(days);button("保存天数",()=>{Write6("tempDays90",new[]{days.Value.ToString()});load();});button("添加文件",()=>{using(var d=new OpenFileDialog{Multiselect=true})if(d.ShowDialog(f)==DialogResult.OK){var data=d.FileNames.Select(p=>p+"\t"+DateTime.UtcNow.Ticks).Concat(Read6("temp90")).GroupBy(l=>l.Split('\t')[0],CI).Select(g=>g.First()).ToList();if(data.Count>500)throw new IOException("临时区最多 500 条");Write6("temp90",data);load();}});
 button("移出临时列表",()=>{var paths=selected().Select(x=>x.path).ToArray();if(paths.Any(p=>Under(p,TempDir7)))throw new IOException("桌面临时目录内的实际文件请用资源管理器移动。");Write6("temp90",Read6("temp90").Where(l=>!paths.Contains(l.Split('\t')[0],CI)));load();});button("原桌面临时目录",Temp7);}
 if(mode==2||mode==3){
 if(mode==3)tools.Controls.Add(period);
 button("筛选目录",()=>{var p=folder();if(p!=null){scope=p;load();}});button("所有记录",()=>{scope="";load();});
 button("监听设置",()=>{Prefs7();load();});label("外部变动需开启实时索引和文件变动记录");}
 if(mode==4||mode==9){
 if(mode==9)tools.Controls.Add(done);
 button("添加企业微信目录",()=>{var p=folder();if(p!=null){Write6("wx90",new[]{p}.Concat(Read6("wx90")).Distinct(CI));load();}});
 button("移出手动目录",()=>{var p=folder();if(p!=null){Write6("wx90",Read6("wx90").Where(l=>!CI.Equals(l,p)));load();}});
 Action<bool> mark=yes=>{var ids=new HashSet<string>(selected().Select(x=>x.key).Where(x=>!String.IsNullOrEmpty(x)),StringComparer.Ordinal);if(ids.Count==0)throw new IOException("请先选择附件");var path=Local("done90");var state=File.Exists(path)?File.ReadAllLines(path):new string[0];var rest=state.Where(l=>!ids.Contains(l));Directory.CreateDirectory(home);File.WriteAllLines(path,yes?ids.Concat(rest):rest);load();};
 button("标为已处理",()=>mark(true));button("恢复待处理",()=>mark(false));}
 if(mode==8){button("收藏目录",()=>{var p=folder();if(p!=null){Pin6(p,"MistyRose");load();}});button("取消收藏",()=>{Pin6(one().path,"");load();});}
 if(mode>=5&&mode<=7){
 button(mode==7?"选择新版":"选择录音目录",()=>{var p=folder();if(p!=null){root=p;load();}});
 if(mode==5){tools.Controls.Add(preset141);button("质检阈值",()=>{EditLimits141(preset141.SelectedIndex,preset141.Text);if(root!="")load();});label("Hz");tools.Controls.Add(spec);label("位深");tools.Controls.Add(bits);label("声道");tools.Controls.Add(channels);}
 if(mode==6){button("台词表",()=>{using(var d=new OpenFileDialog{Filter="台词表|*.xlsx;*.csv;*.tsv"})if(d.ShowDialog(f)==DialogResult.OK){reference=d.FileName;load();}});label("ID 列");tools.Controls.Add(column);label("首张表 · 建议 ID 存为文本");}
 if(mode==7){button("选择旧版",()=>{var p=folder();if(p!=null){reference=p;load();}});button("试听旧版",()=>{var p=one().other;if(File.Exists(p))Peek(p);else hint.Text="没有对应的旧版文件";});}
 button("开始核对",load);}
 load();};
 pages.SelectedIndexChanged+=(s,e)=>config();category.SelectedIndexChanged+=(s,e)=>filter();searchBox.TextChanged+=(s,e)=>filter();period.SelectedIndexChanged+=(s,e)=>load();done.CheckedChanged+=(s,e)=>load();
 foreach(var control in new Control[]{spec,bits,channels,column,preset141})control.TextChanged+=(s,e)=>{if(mode==5||mode==6){if(current!=null)current.Cancel();rows=new List<Row90>();message="规格已改变，请点击开始核对";filter();}};
 f.FormClosed+=(s,e)=>{if(current!=null){current.Cancel();current=null;}desk90=null;pages90=null;refresh90=null;
 foreach(Control disposable in new Control[]{period,category,done,spec,bits,channels,column,preset141,days})if(disposable.Parent==null)disposable.Dispose();};
 if(start==0)config();else pages.SelectedIndex=start;f.Show(this);
 }
}
