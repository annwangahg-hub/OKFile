using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Windows.Forms;
using System.Threading;
partial class OKFile {
 sealed class Addition144 {
 public string path;
 public DateTime utc;
 public bool found;
 public string Line(){return utc.Ticks+"\t"+path;}
 }
 const int MaxRecent144=50000;
 static bool Within144(string path,string root){
 return path.StartsWith(root.TrimEnd('\\','/')+Path.DirectorySeparatorChar,StringComparison.OrdinalIgnoreCase);
 }
 static bool Hidden144(FileAttributes attributes){
 const FileAttributes skip=FileAttributes.Hidden|FileAttributes.System|FileAttributes.Temporary|FileAttributes.Offline|FileAttributes.ReparsePoint|(FileAttributes)0x440000;
 return (attributes&skip)!=0;
 }
 static readonly HashSet<string> Skip144=new HashSet<string>(new[]{"Windows","Program Files","Program Files (x86)","ProgramData","AppData","System Volume Information","$Recycle.Bin","Recovery","Temp","tmp","node_modules","__pycache__","CacheStorage","Code Cache","GPUCache","INetCache","Caches","$WINDOWS.~BT","WindowsApps","Config.Msi","PerfLogs"},CI);
 static bool Excluded144(string path){
 if(CI.Equals(path,home)||Within144(path,home))return true;
 foreach(var name in path.Split('\\','/')){
 if(name.StartsWith(".")||name.StartsWith("~")||Skip144.Contains(name))return true;
 if(CI.Equals(name,"Cache")&&!System.Text.RegularExpressions.Regex.IsMatch(path,@"(?i)[\\/](wxwork|wecom|企业微信)[\\/].*?[\\/]Cache([\\/]|$)"))return true;
 }
 return false;
 }
 static bool Ignore144(string name){
 return IgnoreDownloadName140(name)||CI.Equals(name,"desktop.ini")||CI.Equals(name,"Thumbs.db")||
 System.Text.RegularExpressions.Regex.IsMatch(name,@"(?i)\.(log|etl|dmp|lock|lck|pf|cache|wal|shm|db-journal|tmp\d*)$");
 }
 static string Kind144(string path){
 switch(Path.GetExtension(path).ToLowerInvariant()){
 case ".htm":case ".html":return "HTML";
 case ".rpp":case ".rpp-bak":return "REAPER";
 case ".wav":case ".mp3":case ".aif":case ".aiff":case ".flac":case ".ogg":case ".opus":case ".m4a":case ".wem":case ".wma":return "音频";
 case ".mp4":case ".mov":case ".avi":case ".mkv":case ".webm":return "视频";
 case ".zip":case ".rar":case ".7z":case ".tar":case ".gz":return "压缩包";
 case ".png":case ".jpg":case ".jpeg":case ".webp":case ".gif":case ".bmp":case ".svg":case ".tif":return "图片";
 case ".doc":case ".docx":case ".xlsx":case ".xls":case ".pdf":case ".ppt":case ".pptx":case ".md":case ".csv":case ".txt":case ".rtf":return "文档";
 default:return "其他";
 }}
 static DateTime Since144(DateTime now,int period){
 if(period==1)return now.AddMinutes(-10);
 if(period==2)return now.AddHours(-1);
 return now.ToLocalTime().Date.AddDays(period==3?0:period==4?-6:-29).ToUniversalTime();
 }
 static bool Match144(Addition144 row,string term,string kind,DateTime since){
 return row.utc>=since&&(kind=="全部类型"||Kind144(row.path)==kind)&&row.path.IndexOf(term,StringComparison.OrdinalIgnoreCase)>=0;
 }
 static string[] Drives144(){
 var paths=new List<string>();
 foreach(var drive in DriveInfo.GetDrives())try{
 if((drive.DriveType==DriveType.Fixed||drive.DriveType==DriveType.Removable)&&drive.IsReady)paths.Add(drive.RootDirectory.FullName);
 }catch(IOException){}catch(UnauthorizedAccessException){}
 return paths.OrderBy(x=>x,CI).ToArray();
 }
 // Single writer. The UI only reads published snapshots, never the working dictionaries.
 sealed class RecentIndex144 {
 public readonly Dictionary<string,Addition144> rows=new Dictionary<string,Addition144>(CI);
 public readonly Dictionary<string,long> stamps=new Dictionary<string,long>(CI);
 public int errors,reads;
 public readonly Catalog150 search=new Catalog150();
 public string[] roots;
 public DateTime now;
 public CancellationToken token;
 public Action progress;
 public RecentIndex144(string[] scope,DateTime utc,CancellationToken ct){roots=scope;now=utc;token=ct;}
 bool Allowed(string path){return roots.Any(r=>Within144(path,r)||CI.Equals(path,r))&&!Excluded144(path);}
 public void Load(IEnumerable<string> lines){
 foreach(var line in lines){
 token.ThrowIfCancellationRequested();
 int split=line.IndexOf('\t');long ticks;
 if(split<1||!long.TryParse(line.Substring(0,split),out ticks)||ticks<1||ticks>DateTime.MaxValue.Ticks)continue;
 string p=line.Substring(split+1);
 if(!Path.IsPathRooted(p)||Excluded144(p)||p.StartsWith(@"\\")||p.IndexOfAny(Path.GetInvalidPathChars())>=0)continue;
 if(ticks<Since144(now,0).Ticks||ticks>now.Ticks||Ignore144(Path.GetFileName(p)))continue;
 rows[p]=new Addition144{path=p,utc=new DateTime(ticks,DateTimeKind.Utc),found=Allowed(p)&&File.Exists(p)};
 }
 }
 public void LoadDirs(IEnumerable<string> lines){
 foreach(string line in lines){
 token.ThrowIfCancellationRequested();
 int split=line.IndexOf('\t');long ticks;
 if(split<1||!long.TryParse(line.Substring(0,split),out ticks))continue;
 string p=line.Substring(split+1);
 if(Allowed(p))stamps[p]=ticks;
 }}
 public Addition144[] Sorted(){
 var since=Since144(now,0);
 return rows.Values.Where(x=>x.utc>=since).OrderByDescending(x=>x.utc).ThenBy(x=>x.path,CI).Take(MaxRecent144).ToArray();
 }
 public void Trim(){
 if(rows.Count<=MaxRecent144)return;
 var keep=Sorted();rows.Clear();foreach(var x in keep)rows[x.path]=x;
 }
 void Add(FileInfo f){
 if(Ignore144(f.Name)||Hidden144(f.Attributes))return;
 var created=f.CreationTimeUtc;
 if(created<Since144(now,0)||created>DateTime.UtcNow.AddSeconds(2))return;
 rows[f.FullName]=new Addition144{path=f.FullName,utc=created,found=true};
 if(rows.Count>MaxRecent144+10000)Trim();
 }
 public void Reconcile(bool rebuild){
 errors=reads=0;
 if(rebuild)stamps.Clear();
 var pending=new Queue<string>(roots.Concat(stamps.Keys).Distinct(CI));
 var visited=new HashSet<string>(pending,CI);
 var pulse=System.Diagnostics.Stopwatch.StartNew();
 while(pending.Count>0){
 token.ThrowIfCancellationRequested();
 var p=pending.Dequeue();
 if(pulse.ElapsedMilliseconds>1500&&progress!=null){progress();pulse.Restart();}
 try{
 var d=new DirectoryInfo(p);
 if(!d.Exists){errors++;stamps.Remove(p);continue;}
 if(Excluded144(p)||(!CI.Equals(d.FullName,Path.GetPathRoot(d.FullName))&&Hidden144(d.Attributes))){stamps.Remove(p);continue;}
 long tick=d.LastWriteTimeUtc.Ticks,old;
 if(stamps.TryGetValue(p,out old)&&tick==old)continue;
 stamps.Remove(p);reads++;var indexed=new List<Entry150>();
 foreach(var n in d.EnumerateFileSystemInfos()){
 token.ThrowIfCancellationRequested();
 try{
 if(Hidden144(n.Attributes)||n.Name.StartsWith(".")||n.Name.StartsWith("~"))continue;
 if(n is DirectoryInfo){
 if(!Excluded144(n.FullName)&&visited.Add(n.FullName))pending.Enqueue(n.FullName);
 }else if(!Ignore144(n.Name)){indexed.Add(new Entry150((FileInfo)n));Add((FileInfo)n);}
 }catch(IOException){errors++;}catch(UnauthorizedAccessException){errors++;}
 }
 search.Put(new Bucket150(p,indexed));stamps[p]=tick;
 }catch(IOException){errors++;}catch(UnauthorizedAccessException){errors++;}catch(System.Security.SecurityException){errors++;}
 }
 Trim();
 }
 public bool Change(string path){
 token.ThrowIfCancellationRequested();
 if(!Allowed(path)||Ignore144(Path.GetFileName(path)))return false;
 try{
 if(Directory.Exists(path)){
 if(Hidden144(File.GetAttributes(path)))return false;
 var sub=new RecentIndex144(new[]{path},now,token);
 sub.Reconcile(true);errors+=sub.errors;
 foreach(var bucket in sub.search.Snapshot())search.Put(bucket);
 foreach(var x in sub.rows)rows[x.Key]=x.Value;
 foreach(var x in sub.stamps)stamps[x.Key]=x.Value;
 Trim();return true;
 }
 if(File.Exists(path)){
 var f=new FileInfo(path);
 if(Hidden144(f.Attributes))return false;
 for(var d=f.Directory;d!=null&&d.Parent!=null;d=d.Parent)if(Hidden144(d.Attributes))return false;
 Add(f);return rows.ContainsKey(path);
 }
 Addition144 prev;
 if(rows.TryGetValue(path,out prev)){rows[path]=new Addition144{path=path,utc=prev.utc,found=false};return true;}
 if(stamps.Remove(path)){
 foreach(var x in rows.Values.Where(x=>Within144(x.path,path)).ToArray())rows[x.path]=new Addition144{path=x.path,utc=x.utc,found=false};
 foreach(var p in stamps.Keys.Where(p=>Within144(p,path)).ToArray())stamps.Remove(p);
 return true;
 }
 }catch(IOException){errors++;}catch(UnauthorizedAccessException){errors++;}
 return false;
 }
 }
 sealed class RecentFeed144 {
 readonly CancellationTokenSource stop=new CancellationTokenSource();
 readonly object gate=new object();
 readonly HashSet<string> delta=new HashSet<string>(CI);
 readonly Dictionary<string,FileSystemWatcher> watches=new Dictionary<string,FileSystemWatcher>(CI);
 readonly string record=Path.Combine(home,"recentFiles144.txt"),catalog=Path.Combine(home,"recentFoldersIndex144.txt");
 public volatile Bucket150[] searchable=new Bucket150[0];
 public volatile bool ready;
 public volatile Addition144[] snapshot=new Addition144[0];
 public volatile string status="准备读取全盘索引…";
 public volatile string[] scope=new string[0];
 int rescan;
 public void Request(){Interlocked.Exchange(ref rescan,2);}
 public void Refresh(){Interlocked.CompareExchange(ref rescan,1,0);}
 public void Close(){stop.Cancel();}
 void Enqueue(string path){
 if(Excluded144(path)||Ignore144(Path.GetFileName(path)))return;
 lock(gate){if(delta.Count>=30000)Interlocked.CompareExchange(ref rescan,1,0);else delta.Add(path);}
 }
 public void Watch(string[] roots144){
 foreach(var old in watches.Keys.Except(roots144,CI).ToArray()){watches[old].Dispose();watches.Remove(old);}
 foreach(var root in roots144){
 if(watches.ContainsKey(root))continue;
 FileSystemWatcher w=null;
 try{
 w=new FileSystemWatcher(root){IncludeSubdirectories=true,NotifyFilter=NotifyFilters.FileName|NotifyFilters.DirectoryName,InternalBufferSize=65536};
 w.Created+=(s,e)=>Enqueue(e.FullPath);w.Deleted+=(s,e)=>Enqueue(e.FullPath);
 w.Renamed+=(s,e)=>{Enqueue(e.OldFullPath);Enqueue(e.FullPath);};
 w.Error+=(s,e)=>Interlocked.CompareExchange(ref rescan,1,0);
 w.EnableRaisingEvents=true;watches[root]=w;
 }catch(Exception){if(w!=null)w.Dispose();}
 }
 }
 public void Run(){RunWith(Drives144);}
 public void RunWith(Func<string[]> drives){
 var ct=stop.Token;
 try{
 var index=new RecentIndex144(drives(),DateTime.UtcNow,ct);
 scope=index.roots;Watch(scope);
 if(File.Exists(record)){
 index.Load(File.ReadLines(record));snapshot=index.Sorted();
 index.search.Restore(index.stamps,scope,ct);
 }
 index.progress=()=>{status="正在核对全盘目录 · 已读取 "+index.reads+" 个目录";snapshot=index.Sorted();};
 bool first=true,dirty=false;
 DateTime check=DateTime.UtcNow.AddSeconds(20),save=DateTime.MinValue,day=DateTime.Today;
 while(!ct.IsCancellationRequested){
 index.now=DateTime.UtcNow;
 int request=Interlocked.Exchange(ref rescan,0);
 if(index.now>=check||request>0){
 var next=drives();
 if(!scope.SequenceEqual(next,CI)||watches.Count!=next.Length){
 scope=next;index.roots=next;request=Math.Max(request,1);
 }
 check=index.now.AddSeconds(20);
 }
 if(first||request>0){
 status="正在核对 "+scope.Length+" 个磁盘的文件索引…";
 if(request>0){foreach(var w in watches.Values)w.Dispose();watches.Clear();Watch(scope);}
 foreach(var p in index.stamps.Keys.Where(p=>!scope.Any(root=>Within144(p,root)||CI.Equals(root,p))).ToArray())index.stamps.Remove(p);
 index.Reconcile(request==2);
 index.search.Prune(index.stamps);searchable=index.search.Snapshot();ready=true;
 index.now=DateTime.UtcNow;
 foreach(var x in index.rows.Values.ToArray()){
 ct.ThrowIfCancellationRequested();
 bool exists=scope.Any(root=>Within144(x.path,root))&&File.Exists(x.path);
 if(x.found!=exists)index.rows[x.path]=new Addition144{path=x.path,utc=x.utc,found=exists};
 }
 snapshot=index.Sorted();
 Save713(record,snapshot.Select(x=>x.Line()));
 if(request==2||index.reads>0)index.search.Save(index.stamps,ct);
 Save713(catalog,new[]{index.search.count.ToString()});
 first=false;dirty=false;
 }
 string[] batch;
 lock(gate){batch=delta.ToArray();delta.Clear();}
 index.now=DateTime.UtcNow;
 bool changed=day!=DateTime.Today;day=DateTime.Today;
 foreach(var path in batch)changed|=index.Change(path);
 if(batch.Length>0){index.search.Update(batch,index.stamps,ct);searchable=index.search.Snapshot();}
 if(changed){index.Trim();snapshot=index.Sorted();dirty=true;}
 if(dirty&&DateTime.UtcNow>=save){
 Save713(record,snapshot.Select(x=>x.Line()));save=DateTime.UtcNow.AddSeconds(4);dirty=false;
 }
 status="已索引 "+index.search.count+" 个文件 · 本地磁盘 "+scope.Length+" 个 · 实时监听 "+watches.Count+" 个"+(index.errors>0?" · 跳过 "+index.errors+" 处不可访问项":"")+(snapshot.Length>=MaxRecent144?" · 已达记录上限":"");
 if(ct.WaitHandle.WaitOne(850))break;
 }
 if(dirty)Save713(record,snapshot.Select(x=>x.Line()));
 }catch(OperationCanceledException){}catch(Exception ex){status="索引暂停 · "+ex.Message;}
 finally{foreach(var w in watches.Values)w.Dispose();watches.Clear();}
 }
 }
 RecentFeed144 feed144;
 Task worker144;
 void StartRecent144(){
 if(worker144!=null&&!worker144.IsCompleted)return;
 var feed=feed144=new RecentFeed144();
 FormClosed+=(sender,args)=>feed.Close();
 worker144=Task.Run((Action)feed.Run);
 }
 Action showRecent144;
 void Recent144(TabControl tabs){
 var tab=new TabPage("最近新增");tabs.TabPages.Add(tab);
 Action select=()=>{if(!tab.IsDisposed)tabs.SelectedTab=tab;};showRecent144=select;
 var bar=new FlowLayoutPanel{Dock=DockStyle.Top,AutoSize=true,WrapContents=true};
 var actions=new FlowLayoutPanel{Dock=DockStyle.Bottom,AutoSize=true};
 var hint=new Label{Dock=DockStyle.Bottom,Height=Px(44),AutoEllipsis=true};
 var list=new ListView{Dock=DockStyle.Fill,View=View.Details,FullRowSelect=true,MultiSelect=false,HideSelection=false,ShowItemToolTips=true};
 foreach(var name in new[]{"创建时间 ↓","文件名","类型","所在目录","状态"})list.Columns.Add(name,Px(new[]{145,230,70,325,100}[list.Columns.Count]));
 tab.Controls.AddRange(new Control[]{list,hint,actions,bar});
 var term=new TextBox{Width=Px(155)};
 var kind=new ComboBox{DropDownStyle=ComboBoxStyle.DropDownList,Width=Px(102)};
 kind.Items.AddRange(new[]{"全部类型","HTML","音频","视频","REAPER","压缩包","图片","文档","其他"});kind.SelectedIndex=0;
 var period=new ComboBox{DropDownStyle=ComboBoxStyle.DropDownList,Width=Px(110)};
 period.Items.AddRange(new[]{"最近 30 天","最近 10 分钟","最近 1 小时","今天","最近 7 天"});period.SelectedIndex=0;
 bar.Controls.AddRange(new Control[]{new Label{Text="搜索",AutoSize=true},term,kind,period});
 var data=new Addition144[0];
 Func<Addition144> selected=()=>list.SelectedItems.Count==0?null:list.SelectedItems[0].Tag as Addition144;
 int page=0,pages=1,total=0;const int limit=300;
 Action render=()=>{
 var saved=selected();
 string key=term.Text.Trim(),filter=kind.Text;
 var since=Since144(DateTime.UtcNow,period.SelectedIndex);
 var selectedRows=data.Where(x=>x.utc>=since&&(filter=="全部类型"||Kind144(x.path)==filter));
 var matches=key==""?selectedRows.ToArray():new Search150(key).Rank(selectedRows,x=>{var row=PathRow150(x.path,Path.GetFileName(x.path),x.utc.ToLocalTime(),-1,false,tags);row.createdAt=row.when;return row;}).ToArray();
 total=matches.Length;pages=Math.Max(1,(total+limit-1)/limit);page=Math.Min(page,pages-1);
 int top=list.Items.Count>0&&list.TopItem!=null?list.TopItem.Index:0;
 list.BeginUpdate();
 try{
 list.Items.Clear();
 foreach(var row in matches.Skip(page*limit).Take(limit)){
 string p=row.path;
 var item=new ListViewItem(new[]{row.utc.ToLocalTime().ToString("MM-dd HH:mm:ss"),Path.GetFileName(p),Path.GetExtension(p).TrimStart('.').ToUpperInvariant(),Path.GetDirectoryName(p),row.found?"在目录中":"未找到"});
 item.Tag=row;item.ToolTipText=p;list.Items.Add(item);
 if(saved!=null&&CI.Equals(saved.path,p))item.Selected=true;
 }
 }finally{list.EndUpdate();}
 if(top>0&&top<list.Items.Count)list.TopItem=list.Items[top];
 };
 Action describe=()=>{hint.Text=(feed144==null?"准备中":feed144.status)+"\r\n"+total+" 项 · 第 "+(page+1)+" / "+pages+" 页 · 按创建时间排序 · 最多保留 30 天、50,000 个路径";};
 var timer=new System.Windows.Forms.Timer{Interval=1100};
 int ticks=0;
 Action refresh=()=>{
 if(!tab.Visible||tab.IsDisposed)return;
 if(feed144==null)StartRecent144();
 var next=feed144.snapshot;
 if(next!=data||++ticks%10==0){data=next;render();}
 describe();
 };
 Action reset=()=>{page=0;list.Items.Clear();render();describe();};
 Action open=()=>{
 var row=selected();if(row==null)return;
 if(!row.found||!File.Exists(row.path)){MessageBox.Show(tab,"原路径未找到，请检查文件是否移动。");return;}
 Open140(row.path);
 };
 B6(bar,"刷新",()=>{StartRecent144();feed144.Refresh();hint.Text="正在核对新增和移除的文件…";});
 B6(bar,"磁盘范围",()=>MessageBox.Show(tab,String.Join("   ",feed144.scope)+"\r\n覆盖已就绪的本地固定盘和可移动盘。跳过网络位置、系统与缓存目录、隐藏项、链接和离线占位文件。只记录路径和创建时间。","最近新增"));
 B6(bar,"重建索引",()=>{StartRecent144();feed144.Request();hint.Text="已请求重新扫描本地磁盘…";});
 B6(actions,"打开",open);
 B6(actions,"定位",()=>{var row=selected();if(row!=null&&row.found)Locate6(row.path);});
 B6(actions,"复制完整路径",()=>{var row=selected();if(row!=null)Clipboard.SetText(row.path);});
 B6(actions,"上一页",()=>{if(page>0){page--;list.Items.Clear();render();describe();}});
 B6(actions,"下一页",()=>{if(page+1<pages){page++;list.Items.Clear();render();describe();}});
 list.DoubleClick+=(s,e)=>{try{open();}catch(Exception ex){hint.Text=ex.Message;}};
 term.TextChanged+=(s,e)=>reset();period.SelectedIndexChanged+=(s,e)=>reset();kind.SelectedIndexChanged+=(s,e)=>reset();
 tab.VisibleChanged+=(s,e)=>{if(tab.Visible){refresh();timer.Start();}else timer.Stop();};
 timer.Tick+=(s,e)=>refresh();
 tab.Disposed+=(s,e)=>{timer.Dispose();if(showRecent144==select)showRecent144=null;};
 }
}
