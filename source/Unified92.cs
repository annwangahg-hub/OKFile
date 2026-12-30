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
 var a=line.Split('\t');DateTime at;if(a.Length<3||!DownloadPath82(a[2])||!DateTime.TryParse(a[0],out at))continue;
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
 if(isDir&&folders.Contains(f.FullName)&&!rows.ContainsKey(f.FullName))continue;
 Asset92 x;
 if(!rows.TryGetValue(f.FullName,out x)){
 x=new Asset92(f.FullName,parent==null?"企业微信":parent.src,f.LastWriteTime,isDir);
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
 var top=panel(DockStyle.Top);var bar=panel(DockStyle.Bottom);var filters=panel(DockStyle.Top);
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
 int mode=0,page=0;const int limit=250;
 var pages=new List<Button>();var index=new Index92();var rows=new List<Asset92>();
 var expanded=new HashSet<string>(CI);var folded=new HashSet<string>(CI);
 Func<string,HashSet<string>> read=k=>new HashSet<string>(File.Exists(Local(k))?File.ReadAllLines(Local(k)):new string[0],CI);
 var done=read("done90");var fav=read("favorites92");
 var map=new Dictionary<string,Asset92>(CI);
 Func<Asset92[]> selected=()=>list.SelectedItems.Cast<ListViewItem>().Select(i=>map[(string)i.Tag]).ToArray();
 Func<Asset92> one=()=>{var sel=selected();if(sel.Length!=1)throw new IOException("请选中一项");return sel[0];};
 int total=0;
 Action render=()=>{
 if(tab.IsDisposed)return;
 var prior=new HashSet<string>(list.SelectedItems.Cast<ListViewItem>().Select(i=>(string)i.Tag),CI);
 int scroll=list.TopItem==null?0:list.TopItem.Index;
 string term=search.Text.Trim();
 var now95=DateTime.Now;var filterKind95=kind.SelectedIndex;var label95=kind.Text;var date95=time.SelectedIndex;bool offline95=offline.Checked,raw95=raw.Checked;
 string source95=mode>=1&&mode<=3?pages[mode].Text:"";
 var match=rows.Where(x=>
 (mode==0||mode<=3&&x.src==source95||mode==4&&x.extracted||mode==5&&x.key!=null&&!done.Contains(x.key)||mode==6&&fav.Contains(x.path))&&
 (filterKind95==0||label95==x.kind)&&Date713(x.when,date95,now95)&&
 (!offline95||x.status=="离线新增")&&(term==""||x.path.IndexOf(term,StringComparison.OrdinalIgnoreCase)>=0)&&
 (!x.hiddenZip||raw95||label95=="压缩包"||mode==6||term!="")).ToList();
 if(grouped.Checked)match=match.OrderBy(x=>x.group,CI).ThenByDescending(x=>x.number).ThenByDescending(x=>x.when).ToList();
 else if(kind.SelectedIndex==0&&term==""&&mode!=6&&mode!=5){
 var children=match.Where(x=>x.parent!=null).ToLookup(x=>x.parent,CI);
 var paths=new HashSet<string>(match.Select(x=>x.path),CI);var sorted=new List<Asset92>();
 Action<Asset92> append=null;append=x=>{sorted.Add(x);if(x.folder&&!folded.Contains(x.path))foreach(var child in children[x.path])append(child);};
 foreach(var x in match)if(x.parent==null||!paths.Contains(x.parent))append(x);
 match=sorted;}
 total=match.Count;page=Math.Max(0,Math.Min(page,(total==0?0:(total-1)/limit)));
 list.BeginUpdate();try{
 list.Items.Clear();list.Groups.Clear();list.ShowGroups=grouped.Checked;
 var display125=new List<ListViewItem>(limit);var groups=new Dictionary<string,ListViewGroup>(CI);
 foreach(var x in match.Skip(page*limit).Take(limit)){
 string prefix=x.folder?(folded.Contains(x.path)||x.archive==null&&!expanded.Contains(x.path)?"▶ ":"▼ "):x.parent!=null?"    · ":"";
 string state=x.key!=null&&done.Contains(x.key)?"已处理":x.status;
 var item=new ListViewItem(new[]{x.when.ToString("MM-dd HH:mm:ss"),x.src,prefix+(fav.Contains(x.path)?"★ ":"")+Path.GetFileName(x.path),x.kind,state,(x.version+" "+x.pair+" "+x.note).Trim(),x.path}){Tag=x.path,Name=x.folder?"folder91":"",ToolTipText=x.path};
 if(x.folder)item.BackColor=Color.FromArgb(249,232,239);
 if(grouped.Checked){ListViewGroup g;if(!groups.TryGetValue(x.group,out g)){g=new ListViewGroup(x.group);groups[x.group]=g;list.Groups.Add(g);}item.Group=g;}
 if(prior.Contains(x.path))item.Selected=true;display125.Add(item);}
 list.Items.AddRange(display125.ToArray());
 if(!grouped.Checked&&scroll>0&&scroll<list.Items.Count&&prior.Count>0)list.TopItem=list.Items[scroll];
 }finally{list.EndUpdate();}
 count.Text=total+" 项 · "+(page+1)+" / "+Math.Max(1,(total+limit-1)/limit)+" 页  ·  单击试听，双击打开目录，Ctrl / Shift 多选"+(index.errors>0?" · 部分目录不可读":"");
 };
 int tick=0;bool loading=false,again=false;int version=-1;string signature=null;
 Action<bool> load=null;
 load=async force=>{
 if(tab.IsDisposed||halt)return;
 if(loading){again|=force;return;}loading=true;
 try{
 int v=history713;var roots=Read6("wx90").Concat(Read6("downloadOrigins713").Where(l=>l.EndsWith("\t企业微信")).Select(l=>l.Split('\t')[0])).Concat(sources.Where(p=>Regex.IsMatch(p,@"(?i)\\(wxwork|企业微信|wecom)(\\|$)"))).ToArray();
 var log=Read6("downloads6").ToArray();var origins=Read6("downloadOrigins713").ToArray();var open=new HashSet<string>(expanded,CI);
 if(force||version<0)count.Text="正在读取下载记录和企微附件…";
 bool quick=!force&&v==version&&signature!=null&&tick%36!=0;
 string sig=null;Dictionary<string,Asset92> lookup125=null;
 var data=await Task.Run(()=>{
 if(quick&&index.Unchanged(roots,log,open,origins))return null;
 var result=index.Scan(roots,log,origins,open,force);
 sig=String.Join("\n",result.Select(x=>x.path+x.key+x.status+x.when.Ticks+x.note));
 lookup125=result.ToDictionary(x=>x.path,CI);return result;});
 if(data==null)return;await WaitMove126();
 if(tab.IsDisposed||halt||!tab.Visible){signature=null;version=-1;return;}

 if(force||version!=v||signature!=sig){
 rows=data;map=lookup125;done=read("done90");signature=sig;version=v;render();}
 }catch(Exception ex){if(!tab.IsDisposed)count.Text="刷新失败 · "+ex.Message;}
 finally{loading=false;if(again){again=false;load(true);}}
 };
 Action reset=()=>{page=0;render();};
 foreach(string source in new[]{"全部下载","企业微信","浏览器","微信","已解压","待处理","收藏"}){
 int n=pages.Count;pages.Add(B6(top,source,()=>{mode=n;foreach(var b in pages)b.BackColor=Color.White;pages[n].BackColor=Color.FromArgb(233,210,219);reset();load(false);}));}
 pages[0].BackColor=Color.FromArgb(233,210,219);
 switch92=i=>{if(!tab.IsDisposed){tabs.SelectedTab=tab;pages[i].PerformClick();}};
 B6(top,"刷新",()=>load(true));B6(top,"上一页",()=>{if(page>0){page--;render();}});
 B6(top,"下一页",()=>{if((page+1)*limit<total){page++;render();}});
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
 list.ItemDrag+=(s,e)=>{var files=selected().Select(x=>x.path).ToArray();if(files.Length>0)list.DoDragDrop(new DataObject(DataFormats.FileDrop,files),DragDropEffects.Copy);};
 B6(bar,"展开 / 收起",()=>{var x=one();if(!x.folder)throw new IOException("请选择文件夹");
 if(folded.Remove(x.path)){expanded.Add(x.path);render();load(false);}
 else if(x.archive!=null||expanded.Contains(x.path)){folded.Add(x.path);render();}
 else{expanded.Add(x.path);signature=null;load(true);}});
 B6(bar,"定位",()=>Locate6(one().path));
 B6(bar,"复制路径",()=>{var files=selected();if(files.Length>0)CopyPaths(files.Select(x=>x.path).ToArray());});
 B6(bar,"导入 REAPER",()=>{
 var files=selected().Select(x=>x.path).ToArray();
 Confirm93(tab,files);
 });
 B6(bar,"对比版本",async ()=>{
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
 }catch(Exception ex){if(!tab.IsDisposed)MessageBox.Show(tab,ex.Message);}
 });
 B6(bar,"永久保存",async ()=>{
 try{var files=selected().Select(x=>x.path).ToArray();if(files.Length==0||files.Any(Directory.Exists))throw new IOException("请展开文件夹并选中要复制的文件");
 using(var dlg=new FolderBrowserDialog{Description="复制到工作目录，重名自动编号，原文件保留"}){
 if(dlg.ShowDialog(tab)!=DialogResult.OK)return;string dir=dlg.SelectedPath;
 if(sources.Concat(Read6("wx90")).Any(root=>Under(dir,root))||Source713(dir+"\\file","")=="企业微信")throw new IOException("请选择监听目录和企微缓存之外的工作目录。");
 count.Text="复制中…";var msg=await Task.Run(()=>Save92(dir,files));if(!tab.IsDisposed)count.Text=msg;}}
 catch(Exception ex){if(!tab.IsDisposed)MessageBox.Show(tab,ex.Message);}});
 B6(bar,"收藏 / 取消",()=>{var sel=selected();bool remove=sel.All(x=>fav.Contains(x.path));foreach(var x in sel)if(remove)fav.Remove(x.path);else fav.Add(x.path);Directory.CreateDirectory(home);File.WriteAllLines(Local("favorites92"),fav);render();});
 B6(bar,"标为已处理",()=>{var sel=selected().Where(x=>x.key!=null).ToArray();if(sel.Length==0)throw new IOException("请选择文件");done=read("done90");foreach(var x in sel)done.Add(x.key);Directory.CreateDirectory(home);File.WriteAllLines(Local("done90"),done);render();});
 B6(bar,"恢复待处理",()=>{done=read("done90");foreach(var x in selected())done.Remove(x.key);File.WriteAllLines(Local("done90"),done);render();});
 B6(bar,"解压",()=>{var x=one();if(x.kind!="压缩包"||!File.Exists(x.path))throw new IOException("请选择仍在原位的压缩包");
 var existing=rows.FirstOrDefault(y=>CI.Equals(y.archive,x.path)&&Directory.Exists(y.path));
 if(existing!=null){Process.Start("explorer.exe",Q(existing.path));return;}Unpack6(x.path);});
 B6(bar,"核对并回收 ZIP",()=>{var x=one();ZipReview6(x.archive??x.path);});
 var timer=new Timer{Interval=800};
 timer.Tick+=(s,e)=>{if(Visible&&!moving82&&!tab.IsDisposed&&tab.Visible&&tabs.SelectedTab==tab&&(version!=history713||++tick%6==0))load(false);};
 tab.Disposed+=(s,e)=>timer.Dispose();load(false);timer.Start();
 }
}

