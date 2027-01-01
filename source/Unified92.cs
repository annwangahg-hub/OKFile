using System;
using System.Linq;
using System.Collections.Generic;
using System.IO;
using System.Drawing;
using System.Diagnostics;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
partial class OKFile {
 void DownloadMenu129(ListView list,Func<Asset92[]> selected,Action preview,Action reload,Label message){
 var menu=list.ContextMenuStrip;
 var reaper=new ToolStripMenuItem("导入 REAPER");
 while(menu.Items.Count>0){var it=menu.Items[0];menu.Items.RemoveAt(0);reaper.DropDownItems.Add(it);}
 Func<string,Action,ToolStripMenuItem> add=(label,run)=>{
 var command=new ToolStripMenuItem(label);command.Click+=(s,e)=>{try{if(selected().Length>0)run();}catch(Exception ex){MessageBox.Show(list,ex.Message,"下载管理");}};
 menu.Items.Add(command);return command;};
 Func<string[]> paths=()=>selected().Select(x=>x.path).ToArray();
 Func<string> single=()=>paths().Single();
 var open=add("打开",()=>{var p=single();if(!File.Exists(p)&&!Directory.Exists(p))throw new IOException("项目已移动或删除");Open140(p);});
 var peek=add("快速预览",preview);peek.ShortcutKeyDisplayString="空格";
 var locate=add("在资源管理器中显示",()=>Locate6(single()));
 menu.Items.Add(reaper);menu.Items.Add(new ToolStripSeparator());
 Action<bool> clip=cut=>{
 var files=paths();var data=new DataObject();data.SetData(DataFormats.FileDrop,files);
 data.SetData("Preferred DropEffect",new MemoryStream(BitConverter.GetBytes(cut?2:1)));
 Clipboard.SetDataObject(data,true);message.Text=(cut?"已剪切 ":"已复制 ")+files.Length+" 项，可到目标文件夹粘贴";};
 var cutItem=add("剪切",()=>clip(true));cutItem.ShortcutKeyDisplayString="Ctrl+X";
 var copy=add("复制",()=>clip(false));copy.ShortcutKeyDisplayString="Ctrl+C";
 add("复制完整路径",()=>CopyPaths(paths()));
 add("复制文件名",()=>Clipboard.SetText(String.Join(Environment.NewLine,paths().Select(Path.GetFileName))));
 menu.Items.Add(new ToolStripSeparator());
 var rename=add("重命名…",()=>OpenRename112(selected().Select(x=>new Item(x.path,x.size,x.when)).ToList()));rename.ShortcutKeyDisplayString="F2";
 var remove=add("删除到回收站…",()=>Delete129(selected(),list,reload,message));remove.ShortcutKeyDisplayString="Del";
 menu.Items.Add(new ToolStripSeparator());
 var props=add("属性",()=>{var x=selected().Single();MessageBox.Show(list,x.path+"\r\n\r\n来源："+x.src+"\r\n记录时间："+x.when.ToString("yyyy-MM-dd HH:mm:ss")+"\r\n类型："+x.kind+(x.folder?"":"\r\n大小："+fmt(x.size))+"\r\n状态："+x.status+" "+x.note,"属性");});
 var native=add("Windows 更多选项…",()=>Shell130(paths(),reload,list));
 Action update=()=>{
 var a=selected();bool any=a.Length>0,one=a.Length==1,files=any&&a.All(x=>!x.folder&&x.key!=null);
 bool valid=any&&a.All(x=>x.folder?x.note!="目录不可用":x.key!=null);
 native.Enabled=valid&&a.Select(x=>Path.GetDirectoryName(x.path)).Distinct(CI).Count()==1;
 open.Enabled=locate.Enabled=one&&valid;props.Enabled=one;peek.Enabled=one&&files;
 reaper.Enabled=files&&a.All(x=>Importable(x.path));cutItem.Enabled=copy.Enabled=valid;
 rename.Enabled=files;rename.Text=one?"重命名…":"批量重命名…";remove.Enabled=valid&&!transfer6&&!unpacking&&!pendingExit127;
 };
 menu.Opening+=(s,e)=>{if(list.SelectedItems.Count==0){e.Cancel=true;return;}update();};
 list.MouseDown+=(s,e)=>{if(e.Button!=MouseButtons.Right)return;var row=list.GetItemAt(e.X,e.Y);
 if(row==null||!row.Selected)list.SelectedItems.Clear();if(row!=null){row.Selected=true;row.Focused=true;}};
 list.KeyDown+=(s,e)=>{
 if(e.Handled||list.SelectedItems.Count==0)return;
 var cmd=e.KeyData==Keys.Delete?remove:e.KeyData==Keys.F2?rename:e.KeyData==(Keys.Control|Keys.C)?copy:e.KeyData==(Keys.Control|Keys.X)?cutItem:e.KeyData==Keys.Enter?open:null;
 if(cmd!=null){e.SuppressKeyPress=true;update();if(cmd.Enabled)cmd.PerformClick();else message.Text="当前选择不支持此操作";}};
 }
 static Candidate Prepare129(Asset92 x,List<string> safe){
 var p=x.path;if(!Path.IsPathRooted(p)||Path.GetDirectoryName(p)==null||Risk123(p,safe)!=null||Reparse(Path.GetDirectoryName(p)))throw new IOException("路径受保护或无效："+p);
 if(safe.Any(root=>Under(root,p)))throw new IOException("包含受保护目录："+p);
 if(x.folder&&x.note=="目录不可用")throw new IOException("目录不可用，请刷新后再操作");
 var c=x.folder?new Candidate(new DirectoryInfo(p)):new Candidate(new FileInfo(p));
 if(x.folder){
 c.manualFolder82=true;long bytes;c.snapshot74=Inspect74(p,safe,out bytes,System.Threading.CancellationToken.None,true);c.size=bytes;
 if(c.snapshot74==null)throw new IOException("无法安全核对整个文件夹："+p);
 }else if(x.key==null||x.key!=Key90(new FileInfo(p)))throw new IOException("文件已变化，请刷新后再操作："+p);
 c.why=x.folder?"整个文件夹及其中所有子目录和文件":"下载管理中手动选择的文件";c.kind=x.folder?"文件夹":"下载文件";ValidateItem(c,safe);return c;
 }
 async void Delete129(Asset92[] selected,ListView list,Action reload,Label message){
 if(transfer6||unpacking||pendingExit127||selected.Length==0)return;
 var dirs=new HashSet<string>(selected.Where(x=>x.folder).Select(x=>x.path),CI);
 Asset92[] targets;try{targets=selected.Where(x=>!Inside126(Path.GetDirectoryName(x.path),dirs)).ToArray();}catch(Exception ex){message.Text=ex.Message;return;}
 var caption="确认移至 Windows 回收站";
 transfer6=true;int n=0;list.Enabled=false;
 try{
 message.Text="正在复核下载文件…";
 var safe=await Task.Run(()=>Exclusions());
 var batch=await Task.Run(()=>{var roots=Protected141();if(roots.Count>0)Guard100(roots,targets.Select(x=>x.path),System.Threading.CancellationToken.None);
 return targets.Select(x=>Prepare129(x,safe)).ToList();});
 if(list.IsDisposed||pendingExit127||!PreviewPlan(this,batch,false)||pendingExit127)return;
 await Task.Run(()=>{var roots=Protected141();if(roots.Count>0)Guard100(roots,batch.Select(z=>z.p),System.Threading.CancellationToken.None);});
 using(var bin=new Bin94())foreach(var c in batch){
 await bin.Run(()=>Recycle(c,()=>{try{ValidateItem(c,safe);return true;}catch{return false;}}));
 n++;Track("回收",c.p,"");}
 }catch(Exception ex){MessageBox.Show(list,"已回收 "+n+" 项，后续已停止。\r\n"+ex.Message,caption);}
 finally{transfer6=false;if(!list.IsDisposed){list.Enabled=true;message.Text="已移至回收站 "+n+" 项";if(n>0)reload();}}
 }
 Action<int> switch92;
 void Switch92(int i){if(switch92!=null)switch92(i);}
 static string Batch92(string[] files,string result){
 if(files.Length==1)return Top715(Path.GetFullPath(files[0]),result);
 var lua=Top715(files[0],result);
 var rows=String.Join(",",files.Reverse().Select(x=>"{"+Literal715(Path.GetFullPath(x))+","+Literal715(Path.GetFileNameWithoutExtension(x))+"}"));
 return lua.Replace("local before=r.CountTracks(project)","local files={"+rows+@"}
for _,pair in ipairs(files) do if not r.file_exists(pair[1]) then done('missing') return end end
local created={}")
 .Replace(" r.InsertTrackAtIndex(0,false)",@" for _,pair in ipairs(files) do
 local file,name=pair[1],pair[2]
 local before=r.CountTracks(project)
 r.InsertTrackAtIndex(0,false)")
 .Replace(" r.GetSetMediaTrackInfo_String"," table.insert(created,track)\n r.GetSetMediaTrackInfo_String")
 .Replace(" r.UpdateItemInProject(item)"," r.UpdateItemInProject(item)\n r.SetEditCurPos2(project,cursor,false,false)\n end")
 .Replace("if not ok and track and r.ValidatePtr2(project,track,'MediaTrack*') and r.CountTrackMediaItems(track)==0 then r.DeleteTrack(track) end","if not ok then for _,tr in ipairs(created) do if r.ValidatePtr2(project,tr,'MediaTrack*') then r.DeleteTrack(tr) end end end");
 }
 class Asset92 {
 public string path,src,status,parent,archive,key,kind,group,version="",pair="",note="";
 public DateTime when;public long size; public bool folder,extracted,hiddenZip;
 public Version number;
 public Asset92(string p,string source,DateTime at,bool dir=false){
 path=p;src=source;when=at;folder=dir;status="待处理";
 string ext=Path.GetExtension(p).ToLowerInvariant();
 kind=dir?"文件夹":Regex.IsMatch(ext,@"^\.(zip|7z|rar)$")?"压缩包":Regex.IsMatch(ext,@"^\.(mp4|mov|avi|mkv|webm|wmv|m4v)$")?"视频":Importable(p)||ext==".wma"?"音频":Regex.IsMatch(ext,@"^\.(png|jpg|jpeg|webp|gif|bmp|tiff?)$")?"图片":Regex.IsMatch(ext,@"^\.(docx?|xlsx?|pptx?|txt|pdf|csv|md|rtf)$")?"文档":"其他";
 string name=dir?Path.GetFileName(p):Path.GetFileNameWithoutExtension(p);
 name=Regex.Replace(name,@" \(\d+\)$","");
 var m=Regex.Match(name,@"(?i)^(.+?)[ _.-]*(?:v(?:er)?|版本)[ _.-]?(\d+(?:\.\d+){0,3})$");
 group=name;
 if(m.Success&&Version.TryParse(m.Groups[2].Value+(m.Groups[2].Value.Contains(".")?"":".0"),out number)){
 group=m.Groups[1].Value;version="v"+m.Groups[2].Value;}
 }
 }
 class Cache92 {public long stamp;public FileSystemInfo[] files;}
 static string[] ExpandVideo131(IEnumerable<string> roots,List<string> watch132){
 var result=new HashSet<string>(roots,CI);
 var videos=new HashSet<string>(CI);
 foreach(var p in result)try{
 var d=new DirectoryInfo(p);
 if(!d.Exists||Reparse(d.FullName))continue;
 if(Regex.IsMatch(d.Name,@"^20\d\d[-_]\d\d$"))d=d.Parent;
 if(d==null)continue;
 if(CI.Equals(d.Name,"WXWork")){
 foreach(var child in d.EnumerateDirectories())if(Regex.IsMatch(child.Name,@"^\d+$")&&SafeNode(child))videos.Add(Path.Combine(child.FullName,"Cache","Video"));
 }else if((CI.Equals(d.Name,"File")||CI.Equals(d.Name,"Video"))&&d.Parent!=null&&CI.Equals(d.Parent.Name,"Cache"))
 videos.Add(Path.Combine(d.Parent.FullName,"Video"));
 }catch(IOException){}catch(UnauthorizedAccessException){}catch(ArgumentException){}
 foreach(var v in videos)try{
 var dir=new DirectoryInfo(v);if(!dir.Exists){if(dir.Parent!=null&&dir.Parent.Exists&&!Reparse(dir.Parent.FullName))watch132.Add(dir.Parent.FullName);continue;}if(Reparse(v))continue;
 watch132.Add(dir.FullName);
 foreach(var month in dir.EnumerateDirectories())if(Regex.IsMatch(month.Name,@"^20\d\d[-_](0[1-9]|1[0-2])$")&&SafeNode(month))result.Add(month.FullName);
 }catch(IOException){}catch(UnauthorizedAccessException){}
 return result.OrderBy(x=>x,CI).ToArray();
 }
 class Index92 {
 readonly Dictionary<string,Cache92> cache=new Dictionary<string,Cache92>(CI);
 public int reads,errors;
 string lastPlan;long rootStamp;
 static long RootStamp(string[] roots){
 long stamp=0;
 foreach(var root in roots.Distinct(CI)){
 var d=new DirectoryInfo(root);
 if(!d.Exists)continue;
 stamp^=d.LastWriteTimeUtc.Ticks;
 if(CI.Equals(d.Name,"WXWork"))foreach(var child in d.GetDirectories())if(Regex.IsMatch(child.Name,@"^\d+$")&&SafeNode(child))stamp^=Directory.GetLastWriteTimeUtc(Path.Combine(child.FullName,"Cache","File")).Ticks;
 if(d.Parent!=null&&CI.Equals(d.Parent.Name,"File"))stamp^=d.Parent.LastWriteTimeUtc.Ticks;
 }return stamp;
 }
 public bool Unchanged(string[] roots,string[] log,HashSet<string> open,string[] origins){
 var plan=String.Join("\n",roots.Concat(log).Concat(open).Concat(origins));
 foreach(var dir in cache.Keys)if(Directory.GetLastWriteTimeUtc(dir).Ticks!=cache[dir].stamp)return false;
 return lastPlan==plan&&errors==0&&RootStamp(roots)==rootStamp;
 }
 public List<Asset92> Scan(string[] roots,string[] log,string[] origins,HashSet<string> expand,bool refresh){
 reads=errors=0;rootStamp=RootStamp(roots);
 var rows=new Dictionary<string,Asset92>(CI);
 var folders=new HashSet<string>(CI);
 var visited=new HashSet<string>(CI);
 Action<Asset92> add=x=>{
 if(rows.ContainsKey(x.path))return;
 if(!x.folder&&x.key==null){try{var fi=new FileInfo(x.path);if(fi.Exists){x.key=Key90(fi);x.size=fi.Length;}else x.note="原文件不在";}catch(IOException){x.note="不可用";}catch(UnauthorizedAccessException){x.note="不可用";}}
 rows[x.path]=x;};
 foreach(var line in log){
 var a=line.Split('\t');DateTime at;if(a.Length<3||!VisibleDownloadPath(a[2])||!DateTime.TryParse(a[0],out at))continue;
 var src=Source713(a[2],a.Length>3?a[3]:"");
 foreach(var l in origins){var pair=l.Split('\t');if(pair.Length==2&&Under(a[2],pair[0])){src=pair[1];break;}}
 var folder=Output91(a);
 if(folder!=null){
 add(new Asset92(folder,src,at,true){archive=a[2],extracted=true,status="解压文件夹"});
 folders.Add(folder);}
 add(new Asset92(a[2],src,at){status=a[1]});
 }
 foreach(var root in roots.Distinct(CI))try{
 var d=new DirectoryInfo(root);
 if(Regex.IsMatch(d.Name,@"^20\d\d[-_]\d\d$")&&d.Parent!=null&&CI.Equals(d.Parent.Name,"File"))d=d.Parent;
 if(!d.Exists||Reparse(d.FullName)){errors++;continue;}
 foreach(var f in WatchFolders73(d,true))if(!CI.Equals(f.Name,"WXWork"))folders.Add(f.FullName);
 }catch(IOException){errors++;}catch(UnauthorizedAccessException){errors++;}
 var queue=new Queue<string>(folders);
 while(queue.Count>0){
 var dir=queue.Dequeue();if(!visited.Add(dir))continue;
 try{
 var di=new DirectoryInfo(dir);if(!di.Exists||Reparse(dir)){if(rows.ContainsKey(dir))rows[dir].note="目录不可用";continue;}
 Asset92 parent;rows.TryGetValue(dir,out parent);
 Cache92 c;long stamp=di.LastWriteTimeUtc.Ticks;
 if(refresh||!cache.TryGetValue(dir,out c)||c.stamp!=stamp){
 reads++;c=new Cache92{stamp=stamp,files=di.GetFileSystemInfos()};cache[dir]=c;}
 var archives=new HashSet<string>(c.files.OfType<FileInfo>().Where(f=>Regex.IsMatch(f.Name,@"(?i)\.(zip|7z|rar)$")).Select(f=>f.FullName),CI);
 foreach(var f in c.files){
 if(!SafeNode(f)||(f.Attributes&FileAttributes.Hidden)!=0||Regex.IsMatch(f.Name,@"(?i)^(\.|~)|\.(crdownload|download|part|partial|tmp|temp|aria2|opdownload)$"))continue;
 bool isDir=f is DirectoryInfo;
 if(!isDir&&IsLocalStateFile(f.Name))continue;
 if(isDir&&folders.Contains(f.FullName)&&!rows.ContainsKey(f.FullName))continue;
 Asset92 x;
 if(!rows.TryGetValue(f.FullName,out x)){
 x=new Asset92(f.FullName,parent==null?"企业微信":parent.src,!isDir&&f.CreationTime>f.LastWriteTime?f.CreationTime:f.LastWriteTime,isDir);
 if(!isDir){var fi=(FileInfo)f;x.key=Key90(fi);x.size=fi.Length;}
 if(parent!=null){x.parent=dir;x.extracted=parent.extracted;}
 if(isDir){var zip=new[]{".zip",".rar",".7z"}.Select(e=>f.FullName+e).FirstOrDefault(archives.Contains);
 if(zip!=null){x.archive=zip;x.extracted=true;x.status="同名目录";}}
 add(x);}
 if(isDir&&(expand.Contains(x.path)||x.archive!=null))queue.Enqueue(x.path);
 }
 }catch(IOException){errors++;}catch(UnauthorizedAccessException){errors++;}
 }
 foreach(var row in rows.Values.Where(x=>x.archive!=null)){
 Asset92 zip;if(rows.TryGetValue(row.archive,out zip)&&row.note==""&&zip.when<=row.when&&row.status=="解压文件夹"){
 zip.hiddenZip=true;zip.parent=row.path;}}
 foreach(var group in rows.Values.Where(x=>!x.folder).GroupBy(x=>x.group,CI)){
 foreach(var same in group.GroupBy(x=>Path.GetExtension(x.path),CI)){
 var versions=same.Where(x=>x.number!=null).OrderByDescending(x=>x.number).ToArray();
 if(versions.Length>1&&versions.First().number!=versions.Last().number)
 foreach(var x in versions)x.version+=x.number==versions.First().number?" 最新":" 旧版";}
 foreach(var pair in group.GroupBy(x=>Path.Combine(Path.GetDirectoryName(x.path),Path.GetFileNameWithoutExtension(x.path)),CI)){
 if(pair.Any(x=>x.kind=="音频")&&pair.Any(x=>x.kind=="视频"))foreach(var x in pair.Where(y=>y.kind=="音频"||y.kind=="视频"))x.pair="音视频配对";}
 }
 foreach(var old in cache.Keys.Where(d=>!visited.Contains(d)).ToArray())cache.Remove(old);
 lastPlan=String.Join("\n",roots.Concat(log).Concat(expand).Concat(origins));
 return rows.Values.OrderByDescending(x=>x.when).ToList();
 }
 }

 static string Save92(string dest,string[] paths){
 if(Reparse(dest))throw new IOException("保存目录包含链接");
 foreach(var p in paths)if(!File.Exists(p)||!SafeNode(new FileInfo(p))||Reparse(Path.GetDirectoryName(p)))throw new IOException("请只选择可读文件："+p);
 foreach(var p in paths){
 string name=Path.GetFileNameWithoutExtension(p),ext=Path.GetExtension(p);
 for(int n=1;;n++){
 var output=Path.Combine(dest,name+(n==1?"":" ("+n+")")+ext);
 if(File.Exists(output)||Directory.Exists(output))continue;
 File.Copy(p,output,false);break;}
 }
 return "已复制 "+paths.Length+" 项到 "+dest;
 }
 void Center713(TabControl tabs){
 var tab=new TabPage("下载中心"){BackColor=BackColor};tabs.TabPages.Add(tab);tabs.SelectedTab=tab;
 Func<DockStyle,FlowLayoutPanel> panel=d=>new FlowLayoutPanel{Dock=d,AutoSize=true,AutoSizeMode=AutoSizeMode.GrowAndShrink,Padding=new Padding(2)};
 tab.SuspendLayout();var top=panel(DockStyle.Top);var bar=panel(DockStyle.Bottom);var filters=panel(DockStyle.Top);
 top.SuspendLayout();bar.SuspendLayout();filters.SuspendLayout();
 var count=new Label{Dock=DockStyle.Bottom,Height=Px(25),AutoEllipsis=true};
 var list=new ListView{Dock=DockStyle.Fill,View=View.Details,FullRowSelect=true,HideSelection=false,MultiSelect=true,ShowItemToolTips=true};
 tab.Controls.AddRange(new Control[]{list,count,bar,filters,top});
 foreach(var col in new[]{"时间","来源","文件名","类型","状态","版本 / 配对","路径"})list.Columns.Add(col,Px(new[]{124,80,275,78,110,168,380}[list.Columns.Count]));
 Columns100(list,"downloads");
 Func<string[],ComboBox> combo=items=>{var b=new ComboBox{DropDownStyle=ComboBoxStyle.DropDownList,Width=Px(105)};b.Items.AddRange(items);b.SelectedIndex=0;filters.Controls.Add(b);return b;};
 var kind=combo(new[]{"全部类型","音频","视频","压缩包","文件夹","文档","图片","其他"});
 var time=combo(new[]{"全部时间","今天","昨天","最近 7 天","最近 30 天","最近 3 天"});
 var search=new TextBox{Width=Px(210)};
 var grouped=new CheckBox{Text="按素材分组",AutoSize=true};
 var offline=new CheckBox{Text="仅离线新增",AutoSize=true};
 var raw=new CheckBox{Text="显示原包",AutoSize=true};
 filters.Controls.AddRange(new Control[]{new Label{Text="搜索",AutoSize=true},search,grouped,offline,raw});
 bool ascending129=false;list.Columns[0].Text="时间 ↓";
 int mode=0,page=0;const int limit=250;
 var pages=new List<Button>();var index=new Index92();var rows=new List<Asset92>();
 var expanded=new HashSet<string>(CI);var folded=new HashSet<string>(CI);
 Func<string,HashSet<string>> read=k=>new HashSet<string>(File.Exists(Local(k))?File.ReadAllLines(Local(k)):new string[0],CI);
 var done=new HashSet<string>(CI);var fav=new HashSet<string>(CI);bool loaded132=false,drag135=false;
 var map=new Dictionary<string,Asset92>(CI);
 Func<Asset92[]> selected=()=>{
 var result135=new List<Asset92>();
 foreach(ListViewItem row135 in list.SelectedItems){
 Asset92 asset135;var key135=row135.Tag as string;
 if(key135==null||!map.TryGetValue(key135,out asset135))return new Asset92[0];
 result135.Add(asset135);}
 return result135.ToArray();};
 Func<Asset92> one=()=>{var sel=selected();if(sel.Length!=1)throw new IOException("请选中一项");return sel[0];};
 Action<string,string> onMove135=(from135,to135)=>{
 if(fav.Remove(from135))fav.Add(to135);
 loaded132=false;};
 moved135+=onMove135;tab.Disposed+=(s,e)=>moved135-=onMove135;
 var sync130=new Sync130();tab.Disposed+=(s,e)=>Task.Run(()=>sync130.Dispose());
 bool newest130=true,jump130=false;string latest130=null;
 int total=0;
 Action render=()=>{
 if(tab.IsDisposed)return;
 var prior=new HashSet<string>(list.SelectedItems.Cast<ListViewItem>().Select(i=>(string)i.Tag),CI);
 var top135=list.ShowGroups||list.Items.Count==0?null:list.TopItem;
 int scroll=top135==null?0:top135.Index;
 string term=search.Text.Trim();
 var now95=DateTime.Now;var filterKind95=kind.SelectedIndex;var label95=kind.Text;var date95=time.SelectedIndex;bool offline95=offline.Checked,raw95=raw.Checked;
 string source95=mode>=1&&mode<=3?pages[mode].Text:"";
 var match=rows.Where(x=>
 (mode==0||mode<=3&&x.src==source95||mode==4&&x.extracted||mode==5&&x.key!=null&&!done.Contains(x.key)||mode==6&&fav.Contains(x.path))&&
 (filterKind95==0||label95==x.kind)&&Date713(x.when,date95,now95)&&
 (!offline95||x.status=="离线新增")&&
 (!x.hiddenZip||raw95||label95=="压缩包"||mode==6||term!="")).ToList();
 match=(!newest130&&ascending129?match.OrderBy(x=>x.when):match.OrderByDescending(x=>x.when)).ToList();
 if(term!="")match=new Search150(term).Rank(match,x=>new Search150.Row(x.path,Path.GetFileName(x.path),x.when,x.size,tags.ContainsKey(x.path)?tags[x.path]:null,x.kind,x.src,x.folder),ascending129).ToList();
 if(grouped.Checked)match=match.OrderBy(x=>x.group,CI).ToList();
 else if(kind.SelectedIndex==0&&term==""&&mode!=6&&mode!=5){
 var children=match.Where(x=>x.parent!=null).ToLookup(x=>x.parent,CI);
 var paths=new HashSet<string>(match.Select(x=>x.path),CI);var sorted=new List<Asset92>();
 Action<Asset92> append=null;append=x=>{sorted.Add(x);if(x.folder&&!folded.Contains(x.path))foreach(var child in children[x.path])append(child);};
 foreach(var x in match)if(x.parent==null||!paths.Contains(x.parent))append(x);
 match=sorted;}
 latest130=match.Where(x=>x.parent==null&&(x.key!=null||x.folder)).OrderByDescending(x=>x.when).Select(x=>x.path).FirstOrDefault();
 if(jump130&&latest130!=null)page=match.FindIndex(x=>CI.Equals(x.path,latest130))/limit;
 total=match.Count;page=Math.Max(0,Math.Min(page,(total==0?0:(total-1)/limit)));
 list.BeginUpdate();try{
 list.Items.Clear();list.Groups.Clear();list.ShowGroups=grouped.Checked;
 string project140="",rules140="";
 try{project140=Config140("project","");if(project140!="")rules140=Config140("rules",Rules140);}catch(Exception ex){Log82("classification",ex);}
 var display125=new List<ListViewItem>(limit);var groups=new Dictionary<string,ListViewGroup>(CI);
 foreach(var x in match.Skip(page*limit).Take(limit)){
 string prefix=x.folder?(folded.Contains(x.path)||x.archive==null&&!expanded.Contains(x.path)?"▶ ":"▼ "):x.parent!=null?"    · ":"";
 string state=x.key!=null&&done.Contains(x.key)?"已处理":x.status;
 var item=new ListViewItem(new[]{x.when.ToString("MM-dd HH:mm:ss"),x.src,prefix+(fav.Contains(x.path)?"★ ":"")+Path.GetFileName(x.path),x.kind,state,(x.version+" "+x.pair+" "+x.note).Trim(),x.path}){Tag=x.path,Name=x.folder?"folder91":"",ToolTipText=x.path};
 if(!x.folder&&project140!="")try{
 var folder140=Route140(project140,rules140,x.path,x.src);
 if(folder140!=null){item.SubItems[5].Text+=" · 建议 "+Path.GetFileName(folder140);item.ToolTipText+="\r\n建议归类到 "+folder140;}
 }catch(Exception ex){project140="";Log82("classification",ex);}
 if(CI.Equals(x.path,latest130))item.BackColor=Color.FromArgb(255,222,234);else if(x.folder)item.BackColor=Color.FromArgb(249,232,239);
 if(grouped.Checked){ListViewGroup g;if(!groups.TryGetValue(x.group,out g)){g=new ListViewGroup(x.group);groups[x.group]=g;list.Groups.Add(g);}item.Group=g;}
 if(prior.Contains(x.path))item.Selected=true;display125.Add(item);}
 list.Items.AddRange(display125.ToArray());
 if(jump130){jump130=false;var target=display125.FirstOrDefault(i=>CI.Equals((string)i.Tag,latest130));if(target!=null){list.SelectedItems.Clear();target.Selected=true;target.Focused=true;target.EnsureVisible();list.Focus();scroll=0;}}
 if(!grouped.Checked&&scroll>0&&scroll<list.Items.Count&&prior.Count>0)list.TopItem=list.Items[scroll];
 }finally{list.EndUpdate();}
 count.Text=total+" 项 · "+(page+1)+" / "+Math.Max(1,(total+limit-1)/limit)+" 页  ·  单击试听，双击打开目录，Ctrl / Shift 多选"+(index.errors>0?" · 部分目录不可读":"");
 };
 int tick=0;bool loading=false,again=false;int version=-1;string signature=null;
 Action<bool> load=null;
 load=async force=>{
 if(tab.IsDisposed||halt)return;
 if(loading){again|=force;if(force)count.Text="正在刷新，完成后将重新读取…";return;}loading=true;
 try{
 int v=history713;var tracked=sources.ToArray();var open=new HashSet<string>(expanded,CI);
 var changed130=sync130.dirty;sync130.dirty=false;
 var moves130=new Dictionary<string,string>(CI);
 if(force||version<0)count.Text="正在读取下载记录和企微附件…";
 bool quick=!changed130&&!force&&v==version&&signature!=null&&tick%108!=0;
 string sig=null;Dictionary<string,Asset92> lookup125=null;
 var before132=done;HashSet<string> done132=null,fav132=null;
 var data=await Task.Run(()=>{
 var roots=Read6("wx90").Concat(Read6("downloadOrigins713").Where(l=>l.EndsWith("\t企业微信")).Select(l=>l.Split('\t')[0])).Concat(tracked.Where(p=>Regex.IsMatch(p,@"(?i)\\(wxwork|企业微信|wecom)(\\|$)"))).ToArray();
 var watch132=new List<string>();roots=ExpandVideo131(roots,watch132);var log=Read6("downloads6").ToArray();var origins=Read6("downloadOrigins713").ToArray();
 sync130.Watch(watch132.Take(4).Concat(tracked).Concat(roots.Where(z=>Regex.IsMatch(z,@"(?i)\\Cache\\Video\\20\d\d[-_]\d\d$")).OrderByDescending(z=>z).Take(2)).Concat(log.Select(z=>z.Split((char)9)).Where(z=>z.Length>2&&DownloadPath82(z[2])).Select(z=>Path.GetDirectoryName(z[2]))));
 if(quick&&index.Unchanged(roots,log,open,origins))return null;
 done132=read("done90");if(!loaded132)fav132=read("favorites92");
 moves130=sync130.Move(log);
 var result=index.Scan(roots,log,origins,open,force||changed130);
 sync130.Remember(result,log);
 var recycled129=new HashSet<string>(Read6("history6").Select(z=>z.Split((char)9)).Where(z=>z.Length>=3&&z[1]=="回收").Select(z=>z[2]),CI);
 result.RemoveAll(x=>(x.folder?x.note=="目录不可用":x.key==null)&&recycled129.Contains(x.path));
 sig=String.Join("\n",result.Select(x=>x.path+x.key+x.status+x.when.Ticks+x.note));
 lookup125=result.ToDictionary(x=>x.path,CI);return result;});
 if(data==null||tab.IsDisposed||list.IsDisposed||halt)return;
 await WaitMove126();
 while(!tab.IsDisposed&&!list.IsDisposed&&!halt&&(moving82||transfer6||drag135||list.ContextMenuStrip!=null&&list.ContextMenuStrip.Visible))await Task.Delay(100);
 if(tab.IsDisposed||list.IsDisposed||halt)return;
 if(!loaded132&&fav132!=null&&history713==v){fav=fav132;loaded132=true;}
 if(moves130.Count>0){
 var log135=Local("downloads6");if(File.Exists(log135))Save713(log135,File.ReadAllLines(log135).Select(z=>Sync130.Rewrite(z,moves130)).ToArray());
 foreach(var pair in moves130)if(fav.Remove(pair.Key))fav.Add(pair.Value);
 if(loaded132)Save713(Local("favorites92"),fav);history713++;}
 if(history713!=v){again=true;return;}
 if(tab.IsDisposed||halt||!tab.Visible){signature=null;version=-1;return;}

 if(force||version!=v||signature!=sig){
 var prev131=latest130;rows=data;map=lookup125;if(Object.ReferenceEquals(before132,done))done=done132;signature=sig;version=v;render();if(newest130&&!grouped.Checked&&page==0&&list.Items.Count>0&&!CI.Equals(prev131,latest130))list.TopItem=list.Items[0];}
 }catch(Exception ex){if(!tab.IsDisposed)count.Text="刷新失败 · "+ex.Message;}
 finally{loading=false;if(again){again=false;load(true);}}
 };
 Action reset=()=>{page=0;render();};
 foreach(string source in new[]{"全部下载","企业微信","浏览器","微信","已解压","待处理","下载星标"}){
 int n=pages.Count;pages.Add(B6(top,source,()=>{mode=n;foreach(var b in pages)b.BackColor=Color.White;pages[n].BackColor=Color.FromArgb(233,210,219);reset();load(false);}));}
 pages[0].BackColor=Color.FromArgb(233,210,219);
 switch92=i=>{if(!tab.IsDisposed){tabs.SelectedTab=tab;pages[i].PerformClick();}};
 B6(top,"刷新",()=>load(true));B6(top,"上一页",()=>{if(page>0){page--;render();}});
 B6(top,"下一页",()=>{if((page+1)*limit<total){page++;render();}});
 var pin130=new CheckBox{Text="最新在前",Checked=true,AutoSize=true};filters.Controls.Add(pin130);
 pin130.CheckedChanged+=(s,e)=>{newest130=pin130.Checked;ascending129=!newest130;list.Columns[0].Text=ascending129?"时间 ↑":"时间 ↓";reset();};
 B6(top,"定位最新",()=>{jump130=true;render();if(latest130==null)count.Text="当前筛选没有可定位的下载";});
 list.ColumnClick+=(s,e)=>{if(e.Column!=0)return;pin130.Checked=!pin130.Checked;list.Columns[0].Text=ascending129?"时间 ↑":"时间 ↓";reset();if(list.Items.Count>0)list.TopItem=list.Items[0];};
 time.SelectedIndexChanged+=(s,e)=>reset();kind.SelectedIndexChanged+=(s,e)=>reset();
 foreach(var cb in new[]{grouped,offline,raw})cb.CheckedChanged+=(s,e)=>reset();
 var debounce95=new Timer{Interval=150};debounce95.Tick+=(s,e)=>{debounce95.Stop();reset();};
 search.TextChanged+=(s,e)=>{debounce95.Stop();debounce95.Start();};
 tab.Disposed+=(s,e)=>debounce95.Dispose();
 Action preview=()=>{var x=one();if(x.folder){if(!Directory.Exists(x.path))throw new IOException("目录不可用："+x.path);Process.Start("explorer.exe",Q(x.path));}else Peek(x.path);};
 var play=B6(bar,"预览",preview);
 list.SelectedIndexChanged+=(s,e)=>play.Text=list.SelectedItems.Count==1&&list.SelectedItems[0].Name=="folder91"?"打开":"预览";
 ClickList080(list,i=>i>=0&&i<list.Items.Count&&list.Items[i].Name!="folder91"?list.Items[i].Tag as string:null);
 list.DoubleClick+=(s,e)=>{try{var x=one();if(x.folder)preview();else if(!ClickFile080(x.path))Locate6(x.path);}catch(Exception ex){count.Text=ex.Message;}};
 list.KeyDown+=(s,e)=>{if(e.KeyCode==Keys.Space){e.SuppressKeyPress=true;play.PerformClick();}};
 SequenceMenu100(list,()=>selected().Select(x=>x.path).ToArray());
 list.ItemDrag+=(s,e)=>{
 if(drag135||transfer6||moving82)return;
 drag135=true;
 try{var files=selected().Select(x=>x.path).ToArray();
 if(files.Length>0)list.DoDragDrop(new DataObject(DataFormats.FileDrop,files),DragDropEffects.Copy);}
 catch(Exception ex){if(!tab.IsDisposed)count.Text="拖动已停止 · "+ex.Message;}
 finally{drag135=false;}
 };
 B6(bar,"展开 / 收起",()=>{var x=one();if(!x.folder)throw new IOException("请选择文件夹");
 if(folded.Remove(x.path)){expanded.Add(x.path);render();load(false);}
 else if(x.archive!=null||expanded.Contains(x.path)){folded.Add(x.path);render();}
 else{expanded.Add(x.path);signature=null;load(true);}});
 B6(bar,"定位",()=>Locate6(one().path));
 B6(bar,"复制路径",()=>{var files=selected();if(files.Length>0)CopyPaths(files.Select(x=>x.path).ToArray());});
 B6(bar,"导入 REAPER",()=>{
 var files=selected().Select(x=>x.path).ToArray();
 Confirm100(tab,files,DownloadGap122(files.Length));
 });
 Button compare130=null;compare130=B6(bar,"对比版本",async ()=>{
 compare130.Enabled=false;compare130.Text="对比中…";
 try{
 var x=one();
 var other=rows.Where(y=>!CI.Equals(y.path,x.path)&&!y.folder&&y.key!=null&&CI.Equals(y.group,x.group)&&CI.Equals(Path.GetExtension(y.path),Path.GetExtension(x.path)))
 .OrderByDescending(y=>y.number).ThenByDescending(y=>y.when).FirstOrDefault();
 if(x.folder||x.key==null||other==null)throw new IOException("请选择有同名或版本匹配的文件");
 bool same=await Task.Run(()=>{if(x.size!=other.size)return false;
 using(var h=System.Security.Cryptography.SHA256.Create())
 using(var a=File.OpenRead(x.path))using(var b=File.OpenRead(other.path))return h.ComputeHash(a).SequenceEqual(h.ComputeHash(b));});
 if(tab.IsDisposed)return;
 string summary=(same?"内容一致":"内容不同")+"\r\n当前："+x.path+"\r\n对照："+other.path;
 if(Importable(other.path)){if(MessageBox.Show(tab,summary+"\r\n预览对照文件？","版本对比",MessageBoxButtons.YesNo)==DialogResult.Yes)Peek(other.path);}
 else MessageBox.Show(tab,summary);
 }catch(Exception ex){if(!tab.IsDisposed)MessageBox.Show(tab,ex.Message);}finally{if(!tab.IsDisposed){compare130.Enabled=true;compare130.Text="对比版本";}}
 });
 Button save130=null;save130=B6(bar,"永久保存",async ()=>{
 if(transfer6||pendingExit127){count.Text="请等待当前文件操作结束";return;}save130.Enabled=false;save130.Text="准备复制…";transfer6=true;
 try{var picked130=selected();var files=picked130.Select(x=>x.path).ToArray();if(files.Length==0||picked130.Any(x=>x.folder))throw new IOException("请展开文件夹并选中要复制的文件");
 using(var dlg=new FolderBrowserDialog{Description="复制到工作目录，重名自动编号，原文件保留"}){
 if(dlg.ShowDialog(tab)!=DialogResult.OK)return;string dir=dlg.SelectedPath;
 if(sources.Concat(Read6("wx90")).Any(root=>Under(dir,root))||Source713(dir+"\\file","")=="企业微信")throw new IOException("请选择监听目录和企微缓存之外的工作目录。");
 save130.Text="复制中…";count.Text="复制中…";var msg=await Task.Run(()=>Save92(dir,files));if(!tab.IsDisposed)count.Text=msg;}}
 catch(Exception ex){if(!tab.IsDisposed)MessageBox.Show(tab,ex.Message);}finally{transfer6=false;if(!tab.IsDisposed){save130.Enabled=true;save130.Text="永久保存";}}});
 B6(bar,"下载星标 / 取消",()=>{var sel=selected();bool remove=sel.All(x=>fav.Contains(x.path));foreach(var x in sel)if(remove)fav.Remove(x.path);else fav.Add(x.path);Directory.CreateDirectory(home);File.WriteAllLines(Local("favorites92"),fav);render();});
 B6(bar,"标为已处理",()=>{var sel=selected().Where(x=>x.key!=null).ToArray();if(sel.Length==0)throw new IOException("请选择文件");done=read("done90");foreach(var x in sel)done.Add(x.key);Directory.CreateDirectory(home);File.WriteAllLines(Local("done90"),done);render();});
 B6(bar,"恢复待处理",()=>{done=read("done90");foreach(var x in selected())done.Remove(x.key);File.WriteAllLines(Local("done90"),done);render();});
 B6(bar,"解压",()=>{var x=one();if(x.kind!="压缩包"||!File.Exists(x.path))throw new IOException("请选择仍在原位的压缩包");
 var existing=rows.FirstOrDefault(y=>CI.Equals(y.archive,x.path)&&Directory.Exists(y.path));
 if(existing!=null){Process.Start("explorer.exe",Q(existing.path));return;}Unpack6(x.path);});
 B6(bar,"核对并回收 ZIP",()=>{var x=one();ZipReview6(x.archive??x.path);});
 DownloadMenu129(list,selected,preview,()=>{signature=null;load(true);},count);
 Menu140(list.ContextMenuStrip,()=>selected().Select(x=>x.path).ToArray(),p=>map[p].src,render);
 top.ResumeLayout(false);bar.ResumeLayout(false);filters.ResumeLayout(false);tab.ResumeLayout(true);
 var timer=new Timer{Interval=250};tab.VisibleChanged+=(s,e)=>{timer.Enabled=tab.Visible;if(tab.Visible)load(false);};
 timer.Tick+=(s,e)=>{if(Visible&&!moving82&&!tab.IsDisposed&&tab.Visible&&tabs.SelectedTab==tab&&(sync130.dirty||version!=history713||++tick%18==0))load(false);};
 tab.Disposed+=(s,e)=>timer.Dispose();load(false);timer.Start();
 }
}

