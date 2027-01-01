using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using System.IO.Compression;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using System.Diagnostics;
using System.Text;
using System.Drawing;
using System.Security.Cryptography;
partial class OKFile{
 Button downloadsButton;
 bool halt,unpacking,enabledZip,notifyZip=true,unzip=true,compare=true;
 int generation;
 List<string> records=new List<string>(),sources=new List<string>();
 ListBox activity;
 string rules="wav;flac;mp3 | | 音频素材 | 标记\r\nexe;msi;msix | | 安装包 | 标记\r\nzip;rar;7z | | 压缩包 | 解压\r\npdf;docx;xlsx;pptx | | 工作文档 | 标记";
 static string config{get{return Path.Combine(home,"downloads042.txt");}}
 static string DefaultDownloads(){
 try{var p=Microsoft.Win32.Registry.GetValue(@"HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Explorer\User Shell Folders","{374DE290-123F-4565-9164-39C4925E467B}",null) as string;if(!String.IsNullOrEmpty(p))return Environment.ExpandEnvironmentVariables(p);}catch{}
 return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),"Downloads");}
 static string Seven{get{return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles),"7-Zip","7z.exe");}}
 void Record(string message){
 string line=DateTime.Now.ToString("HH:mm:ss")+"   "+message;records.Insert(0,line);if(records.Count>200)records.RemoveAt(200);
 if(activity!=null&&!activity.IsDisposed)activity.Items.Insert(0,line);
 if(!busy)status.Text=line;}
 class PassiveTip:Form{protected override bool ShowWithoutActivation{get{return true;}}} void Toast(string message,string titleText="解压完成"){
 if((!notifyZip&&titleText=="解压完成")||halt)return;
 var tip=new PassiveTip{FormBorderStyle=FormBorderStyle.None,ShowInTaskbar=false,StartPosition=FormStartPosition.Manual,TopMost=true,BackColor=Color.FromArgb(231,216,219),ClientSize=new Size(Px(360),Px(94))};
 var area=Screen.FromControl(this).WorkingArea;tip.Location=new Point(area.Right-tip.Width-18,area.Bottom-tip.Height-18);
 var l=new Label{Text="OKFile    ·    "+titleText+"\r\n"+message,Dock=DockStyle.Fill,Padding=new Padding(12),Font=Font,AutoEllipsis=true,UseMnemonic=false};tip.Controls.Add(l);
 var t=new Timer{Interval=4200};t.Tick+=(s,e)=>tip.Close();tip.FormClosed+=(s,e)=>t.Dispose();l.Click+=(s,e)=>tip.Close();tip.Show();t.Start();}
 void StartZip(){
 try{if(!File.Exists(config)){var legacy=Path.Combine(home,"download041.txt");if(File.Exists(legacy))sources.Add(File.ReadAllLines(legacy)[1]);if(sources.Count==0)sources.Add(DefaultDownloads());return;}
 var lines=File.ReadAllLines(config);enabledZip=lines[0]=="on";unzip=lines[1]=="on";notifyZip=lines[2]=="on";compare=lines[3]=="on";rules=Encoding.UTF8.GetString(Convert.FromBase64String(lines[4]));sources=lines.Skip(5).ToList();if(enabledZip)WatchAll();}
 catch(Exception ex){Record("请检查下载设置 "+ex.Message);}}
 void DownloadOptions(){
 {var f=new Form{Icon=Icon,Text="下载管理   /   OKFile",BackColor=BackColor,Font=Font,StartPosition=FormStartPosition.CenterParent,ClientSize=new Size(Px(766),Px(528)),AutoScroll=true};
 f.SuspendLayout();var tabs=new TabControl();tabs.SuspendLayout();Put(f,tabs,Px(16),Px(54),Px(732),Px(404));
 var a=new TabPage("监听目录");var b=new TabPage("自定义规则");var c=new TabPage("处理记录");Center713(tabs);Recent144(tabs);tabs.TabPages.AddRange(new[]{a,b,c});
 foreach(TabPage pg in tabs.TabPages){pg.BackColor=BackColor;pg.AutoScroll=true;}
 Action<Control,Control,int,int,int,int> put=(p,k,x,y,w,h)=>Put(p,k,Px(x),Px(y),Px(w),Px(h));
 var ask713=new CheckBox{Text="下载后询问导入 REAPER",Checked=!opts6.Contains(NoAsk)};put(a,ask713,14,332,305,30);var zip713=new CheckBox{Text="解压后询问回收 ZIP",Checked=!opts6.Contains(NoZipAsk)};put(a,zip713,325,332,335,30);
 var on=new CheckBox{Text="启用下载监听",Checked=enabledZip};put(f,on,22,10,156,33);
 var unzipBox=new CheckBox{Text="自动解压",Checked=unzip};put(f,unzipBox,190,10,120,33);
 var pop=new CheckBox{Text="下载完成通知",Checked=notifyZip};put(f,pop,326,10,160,33);
 var dup=new CheckBox{Text="按内容检查重复下载",Checked=compare};put(f,dup,502,10,224,33);
 var dirs=new ListBox{HorizontalScrollbar=true};dirs.Items.AddRange(sources.ToArray());put(a,dirs,14,16,688,145);
 int left93=Px(14);Action<string,Action> btn=(txt,fn)=>{var bt=new Button{Text=txt,BackColor=Color.White,FlatStyle=FlatStyle.Flat};bt.FlatAppearance.BorderSize=0;bt.Click+=(s,e)=>fn();a.Controls.Add(bt);bt.Size=ActionSize93(bt);bt.Location=new Point(left93,Px(170));left93=bt.Right+Px(8);};
 var origins713=Read6("downloadOrigins713");
 Action<string> add=label=>{using(var picker=new FolderBrowserDialog{Description=label,ShowNewFolderButton=false}){if(picker.ShowDialog(f)==DialogResult.OK){if(!dirs.Items.Cast<string>().Contains(picker.SelectedPath,CI))dirs.Items.Add(picker.SelectedPath);origins713.RemoveAll(x=>CI.Equals(x.Split((char)9)[0],picker.SelectedPath));if(label.Contains("微信"))origins713.Insert(0,picker.SelectedPath+"\t"+(label.Contains("企业")?"企业微信":"微信"));}}};
 btn("+ 下载目录",()=>add("选择任意下载目录"));btn("+ 微信",()=>add("请选择微信的接收文件夹，例如 msg\\file 或 FileStorage\\File"));btn("+ 企业微信",()=>add("请选择企业微信的接收文件夹，例如 FileRecv"));btn("移出监听",()=>{if(dirs.SelectedIndex>=0)dirs.Items.RemoveAt(dirs.SelectedIndex);});
 put(a,new Label{Text="只处理开启后新出现的文件。监听目录顶层和直接下级的 YYYY-MM 月份目录。\r\n微信和企业微信请选择实际接收目录，不读取聊天记录。保存后以当时文件为基线。\r\n企微仅监测目录变化，压缩包需手动解压。其他来源自动解压到同级新文件夹。\r\n"+(File.Exists(Seven)?"已检测到 7-Zip   ·   支持 ZIP / 7Z / RAR":"未检测到 7-Zip   ·   暂仅支持 ZIP")},14,212,687,115);
 put(b,new Label{Text="每行一条，按从上到下首条匹配。扩展名（分号分隔或 *） | 文件名包含 | 分类名 | 动作\r\n动作可用 标记、解压、跳过。分类只显示在处理记录中。解压还需开启总开关。"},12,15,695,59);
 var edit=new TextBox{Multiline=true,ScrollBars=ScrollBars.Both,WordWrap=false,Text=rules};put(b,edit,12,78,690,213);
 put(b,new Label{Text="例   zip;7z | Foley | 拟音素材 | 解压\r\n未匹配的普通文件只记录，压缩包跟随自动解压开关。"},12,305,685,60);
 activity=new ListBox{HorizontalScrollbar=true};activity.Items.AddRange(records.ToArray());put(c,activity,12,12,690,294);
 put(c,new Label{Text="单击媒体预览，双击其他记录定位。版本识别仅供参考。下载中心保留最近 500 条下载记录。"},12,316,686,36);
 activity.MouseClick+=(s,e)=>{int at=activity.IndexFromPoint(e.Location);if(at>=0&&e.Button==MouseButtons.Left)DownloadClick080(activity.Items[at].ToString().Split('|').Last().Trim());};
 activity.DoubleClick+=(s,e)=>{string line=activity.SelectedItem as string;if(line==null)return;string path=line.Split('|').Last().Trim();if(!ClickFile080(path)&&File.Exists(path))Process.Start("explorer.exe","/select,\""+path+"\"");};
 var save=new Button{Text="保存设置",BackColor=Color.FromArgb(229,215,218)};f.Controls.Add(save);save.Size=ActionSize93(save);save.Location=new Point(Px(745)-save.Width,Px(476));
 put(f,new Label{Text="离线新增在下次启动时提醒 · 不自动移动或删除"},21,480,550,34);
 save.Click+=(s,e)=>{try{
 if(unpacking)throw new Exception("请等待当前文件处理完成");
 var paths=dirs.Items.Cast<string>().ToList();if(on.Checked&&(paths.Count==0||paths.Any(p=>!Directory.Exists(p))))throw new Exception("请检查监听目录是否可用");
 ParseRules(edit.Text);Write6("downloadOrigins713",origins713.Where(x=>paths.Contains(x.Split((char)9)[0],CI)));
 if(ask713.Checked)opts6.Remove(NoAsk);else opts6.Add(NoAsk);
 if(zip713.Checked){opts6.Remove(NoZipAsk);opts6.Add("解压后询问回收");}else{opts6.Add(NoZipAsk);opts6.Remove("解压后询问回收");}Write6("prefs6",opts6);
 Directory.CreateDirectory(home);File.WriteAllLines(config,new[]{on.Checked?"on":"off",unzipBox.Checked?"on":"off",pop.Checked?"on":"off",dup.Checked?"on":"off",Convert.ToBase64String(Encoding.UTF8.GetBytes(edit.Text))}.Concat(paths));
 generation++;enabledZip=on.Checked;unzip=unzipBox.Checked;notifyZip=pop.Checked;compare=dup.Checked;sources=paths;rules=edit.Text;if(enabledZip)WatchAll();else{downloadsButton.Text="下载管理";Record("已关闭监听");}f.Close();}
 catch(Exception ex){MessageBox.Show(f,ex.Message);}};
 tabs.Anchor|=AnchorStyles.Bottom|AnchorStyles.Right;save.Anchor=AnchorStyles.Bottom|AnchorStyles.Right;foreach(var l in f.Controls.OfType<Label>())l.Anchor=AnchorStyles.Left|AnchorStyles.Bottom;
 tabs.ResumeLayout(false);f.ResumeLayout(true);f.Disposed+=(s,e)=>activity=null;if(building080)Mount080(f,"下载管理");else using(f)f.ShowDialog(this);}}


 static List<string[]> ParseRules(string text){
 var list=new List<string[]>();foreach(var line in text.Split('\n')){
 if(line.Trim()=="")continue;var r=line.Split('|').Select(s=>s.Trim()).ToArray();
 if(r.Length!=4||r[0]==""||r[2]==""||!new[]{"标记","解压","跳过"}.Contains(r[3]))throw new Exception("规则格式错误   "+line);
 list.Add(r);}return list;}
 static string[] MatchRule(string p,string text){
 string ext=Path.GetExtension(p).TrimStart('.');
 return ParseRules(text).FirstOrDefault(r=>(r[0]=="*"||r[0].Split(';').Any(z=>z.Trim().TrimStart('.').Equals(ext,StringComparison.OrdinalIgnoreCase)))&&Contains(Path.GetFileName(p),r[1]))??new[]{"","","其他","解压"};}
 static IEnumerable<DirectoryInfo> WatchFolders73(DirectoryInfo root,bool allMonths=false){
 yield return root;
 foreach(var d in root.EnumerateDirectories()){
 if((d.Attributes&FileAttributes.ReparsePoint)!=0)continue;
 if(Regex.IsMatch(d.Name,@"^20\d\d[-_](0[1-9]|1[0-2])$")){yield return d;continue;}
 if(!root.Name.Equals("WXWork",StringComparison.OrdinalIgnoreCase)||!Regex.IsMatch(d.Name,@"^[0-9]+$"))continue;
 DirectoryInfo[] months;
 try{
 var cache=new DirectoryInfo(Path.Combine(d.FullName,"Cache"));
 var files=new DirectoryInfo(Path.Combine(cache.FullName,"File"));
 if(!cache.Exists||(cache.Attributes&FileAttributes.ReparsePoint)!=0||!files.Exists||(files.Attributes&FileAttributes.ReparsePoint)!=0)continue;
 months=files.GetDirectories("20??-??").Where(m=>Regex.IsMatch(m.Name,@"^20\d\d-(0[1-9]|1[0-2])$")&&(m.Attributes&FileAttributes.ReparsePoint)==0).OrderByDescending(m=>m.Name).Take(allMonths?int.MaxValue:2).ToArray();
 }catch(IOException){continue;}catch(UnauthorizedAccessException){continue;}
 foreach(var month in months)yield return month;
 }
 }
 // Snapshot polling and immediate create/rename alerts must agree.
 static bool IgnoreDownloadName140(string name){
 return IsLocalStateFile(name)||Regex.IsMatch(name,@"(?i)^(\.|~)|\.(crdownload|download|part|partial|tmp|temp|aria2|opdownload)$");
 }
 static bool IsLocalStateFile(string name){return CI.Equals(name,"Local State");}
 static bool VisibleDownloadPath(string path){
 return DownloadPath82(path)&&!IsLocalStateFile(Path.GetFileName(path));
 }
 static Dictionary<string,string> Snapshot(string path){return Snapshot142(path,new string[0]);}
 static Dictionary<string,string> Snapshot142(string path,string[] roots){
 bool passive=WeCom142(Path.Combine(path,"_"),roots);
 var found=new Dictionary<string,string>(StringComparer.OrdinalIgnoreCase);
 var root=new DirectoryInfo(path);
 foreach(var folder in WatchFolders73(root)){
 foreach(var f in folder.EnumerateFiles()){
 try{if(!IgnoreDownloadName140(f.Name)&&(!(passive||WeCom142(f.FullName,roots))||Resident142(f.Attributes,f.Length))&&(f.Attributes&(FileAttributes.ReparsePoint|FileAttributes.System|FileAttributes.Offline|FileAttributes.Hidden))==0)
 found[f.FullName]=f.Length+"-"+f.LastWriteTimeUtc.Ticks;}catch(IOException){}}
 }return found;}
 static string Digest(string p){using(var h=SHA256.Create())using(var stream=File.OpenRead(p))return Convert.ToBase64String(h.ComputeHash(stream));}
 static string Duplicate(string p,List<string> allFiles){
 var info=new FileInfo(p);if(info.Length==0)return "";string hash=null;
 foreach(var other in allFiles){if(String.Equals(other,p,StringComparison.OrdinalIgnoreCase))continue;
 try{var f=new FileInfo(other);if(!f.Exists||f.Length!=info.Length||(f.Attributes&FileAttributes.ReparsePoint)!=0)continue;
 if(hash==null)hash=Digest(p);if(hash==Digest(other))return "内容重复 "+other+"   ";}catch(IOException){}catch(UnauthorizedAccessException){}}
 return "";}
 static Version ReadVersion(string path,out string key){
 string name=Path.GetFileNameWithoutExtension(path);var m=Regex.Match(name,@"(?i)(?:^|[ _.-]|(?<=\D))v?(\d+(?:\.\d+){1,3})(?!\d)");
 key=Regex.Replace(m.Success?name.Remove(m.Index,m.Length):name,@"(?i)\s*\(\d+\)|[ _.-]","").ToLowerInvariant();
 Version v;if(m.Success&&Version.TryParse(m.Groups[1].Value,out v))return v;
 try{if(Path.GetExtension(path).ToLowerInvariant()==".exe"){var f=FileVersionInfo.GetVersionInfo(path);if(f.FileVersion!=null)return new Version(f.FileMajorPart,f.FileMinorPart,f.FileBuildPart,f.FilePrivatePart);}}catch{}
 return null;}
 static string VersionsOf(string path,List<string> files){
 if(!Package(path))return "";
 string key;var v=ReadVersion(path,out key);if(v==null||key=="")return "";
 Version best=null;
 foreach(var p in files){if(p==path||!String.Equals(Path.GetExtension(p),Path.GetExtension(path),StringComparison.OrdinalIgnoreCase))continue;
 string other;var w=ReadVersion(p,out other);if(w!=null&&key==other&&(best==null||w>best))best=w;}
 return "版本 "+v+(best==null?"":v>best?"（较新，已有 "+best+"）":v<best?"（较旧，已有 "+best+"）":"（同版本）")+"   ";}
 void EnableZip(string path){sources=new List<string>{path};enabledZip=true;notifyZip=false;WatchAll();}
 Action<string> openExtracted92=dir=>{using(var proc=Process.Start(new ProcessStartInfo("explorer.exe",Q(dir)){UseShellExecute=false})){}};
 void AutoOpen92(string output){
 if(output==null||halt||IsDisposed||Disposing)return;
 try{
 if(Directory.Exists(output)&&!Reparse(output))openExtracted92(output);
 }catch(Exception e){Log82("open-folder",e);Record("已解压，无法打开目录 | "+output);}
 }
 bool zipReady;
 async void WatchAll(){zipReady=false;Record("正在后台读取监听目录…");
 int id=++generation;var dirs=sources.ToArray();var initialRoots=WeComRoots142();var trackers=new Dictionary<string,Tracker>();var latest=new Dictionary<string,Dictionary<string,string>>();var retries=new Dictionary<string,int>();
 downloadsButton.Text="下载管理";
 var changed93=new System.Collections.Concurrent.ConcurrentDictionary<string,byte>();var fallback93=new System.Collections.Concurrent.ConcurrentDictionary<string,byte>();var watchers=new List<FileSystemWatcher>();early713.Clear();try{
 foreach(string folder in dirs)try{latest[folder]=await Task.Run(()=>Snapshot142(folder,initialRoots));if(halt||id!=generation)return;trackers[folder]=new Tracker(latest[folder]);Fast713(folder,id,watchers,()=>changed93[folder]=1,()=>fallback93[folder]=1);try{await Initial713(folder,latest[folder],id);}catch(Exception err){Record("离线记录失败 "+err.Message);}if(halt||id!=generation)return;}catch(Exception ex){Record("目录不可用 "+folder+" "+ex.Message);}
 zipReady=true;Record("已监听 "+trackers.Count+" 个目录");
 int cycle62=0;while(!halt&&generation==id){
 await Task.Delay(2500);if(halt||id!=generation)return;
 if(paused6)continue;bool reconcile93=cycle62++%24==0;if(reconcile93)Poll62(dirs,id);var jobs=new List<string>();var passiveRoots=WeComRoots142();
 foreach(var folder in dirs){
 byte signal93;if(!changed93.TryRemove(folder,out signal93)&&!reconcile93&&!fallback93.ContainsKey(folder)&&trackers.ContainsKey(folder)&&!trackers[folder].Pending93)continue;try{var snap=await Task.Run(()=>Snapshot142(folder,passiveRoots));if(halt||id!=generation)return;
 latest[folder]=snap;if(!trackers.ContainsKey(folder)){trackers[folder]=new Tracker(snap);Fast713(folder,id,watchers,()=>changed93[folder]=1,()=>fallback93[folder]=1);await Initial713(folder,snap,id);if(halt||generation!=id)return;}
 string path=trackers[folder].Next(snap);if(path!=null)jobs.Add(path);if(trackers[folder].Dirty){var saved=trackers[folder].Known();string file713=Base713(folder);try{await Task.Run(()=>Save713(file713,saved));trackers[folder].Dirty=false;}catch(Exception err){Record("监听记录失败 "+err.Message);}}}
 catch(Exception){if(trackers.Remove(folder))Record("目录暂不可用 "+folder);latest.Remove(folder);}}
 if(jobs.Count==0)continue;
 // A browser download must never cause hashing or version probing of a WeCom file.
 var files=latest.Values.SelectMany(v=>v.Keys).Distinct(StringComparer.OrdinalIgnoreCase).Where(x=>!WeCom142(x,passiveRoots)).ToList();
 foreach(var p in jobs.Distinct(StringComparer.OrdinalIgnoreCase)){
 if(halt||generation!=id)return;
 unpacking=true;
 try{
 var rule=MatchRule(p,rules);if(rule[3]=="跳过"){Record("规则跳过 | "+p);continue;}
 job6=Path.GetFileName(p);string output=null,origin="";
 if(WeCom142(p,passiveRoots)){
 // Tracker already observed three matching metadata snapshots. Never open for readiness.
 string stamp=latest.Values.First(v=>v.ContainsKey(p))[p];
 if(!Stable142(p,stamp)){
 foreach(var tracker in trackers.Values)tracker.Retry(p);
 continue;
 }
 Record("企微目录新增 · 未打开 | "+p);
 Notice6(p,"企微目录新增",null);
 continue;
 }
 string details=await Task.Run(()=>{
 using(var lockFile=File.Open(p,FileMode.Open,FileAccess.Read,FileShare.None)){}
 origin=Origin6(p);string note=(compare?Duplicate(p,files):"")+VersionsOf(p,files);
 if(unzip&&rule[3]=="解压"&&Regex.IsMatch(p,@"\.(rar|7z|zip)$",RegexOptions.IgnoreCase))output=ExtractZip(p);
 return note;});
 Record("["+rule[2]+"]   "+details+(output==null?"已接收":"已解压到 "+output)+" | "+p);
 retries.Remove(p);
 if(!halt&&id==generation){
 AutoOpen92(output);
 try{Notice6(p,details+origin,output);if(Allow141(p))NotifyVersion(p,files);}catch(Exception notice){Log82("download-notice",notice);}
 }
 }catch(Exception ex){int n;retries.TryGetValue(p,out n);if((ex is IOException||ex is InvalidDataException)&&n<3){retries[p]=n+1;foreach(var t in trackers.Values)t.Retry(p);Record("等待下载完成 | "+p);}else Record("跳过 "+ex.Message+" | "+p);}
 finally{unpacking=false;}
 }} }finally{foreach(var w in watchers)w.Dispose();}}

 class Pending{public string last;public int ticks;}
 class Tracker{public bool Pending93{get{return wait.Count!=0||Dirty||more93;}}
 HashSet<string> known;Dictionary<string,Pending> wait=new Dictionary<string,Pending>(StringComparer.OrdinalIgnoreCase);
 public Tracker(Dictionary<string,string> initial){known=new HashSet<string>(initial.Keys,StringComparer.OrdinalIgnoreCase);}
 bool more93;public string Next(Dictionary<string,string> files){more93=false;
 if(known.RemoveWhere(path=>!files.ContainsKey(path))>0)Dirty=true;
 foreach(var gone in wait.Keys.Where(path=>!files.ContainsKey(path)).ToArray())wait.Remove(gone);
 foreach(var pair in files){
 if(known.Contains(pair.Key))continue;
 Pending p;
 if(!wait.TryGetValue(pair.Key,out p)||p.last!=pair.Value){wait[pair.Key]=new Pending{last=pair.Value};continue;}
 if(++p.ticks>=2){Dirty=true;known.Add(pair.Key);wait.Remove(pair.Key);more93=true;return pair.Key;}
 }return null;}
 public bool Dirty;public string[] Known(){return known.ToArray();}public void Retry(string path){Dirty=true;known.Remove(path);}
 }


 class Part{public string FullName;public long Length;public ZipArchiveEntry native;}
 static void Pipe(string arguments,Stream to,long limit,bool exact){
 if(!File.Exists(Seven))throw new InvalidOperationException("RAR / 7Z 需要安装 64 位 7-Zip");
 var start=new ProcessStartInfo(Seven,arguments){UseShellExecute=false,CreateNoWindow=true,RedirectStandardOutput=true,RedirectStandardError=true,RedirectStandardInput=true};
 using(var proc=Process.Start(start)){
 proc.StandardInput.Close();proc.BeginErrorReadLine();
 using(var timer=new System.Threading.Timer(_=>{try{proc.Kill();}catch{}},null,180000,System.Threading.Timeout.Infinite)){
 try{var buf=new byte[65536];int n;while((n=proc.StandardOutput.BaseStream.Read(buf,0,buf.Length))>0){if(cancelExtract6)throw new OperationCanceledException("已取消解压");if((limit-=n)<0)throw new InvalidOperationException("解压长度超过限制");to.Write(buf,0,n);}
 proc.WaitForExit();if(proc.ExitCode!=0||exact&&limit!=0)throw new InvalidDataException("加密、分卷、损坏或解压超时");}
 finally{if(!proc.HasExited)proc.Kill();}}}}
 static List<Part> ListExternal(string source,string stage){
 var parts=new List<Part>();var data=new MemoryStream();
 Pipe("l -slt -ba -sccUTF-8 -p- -- \""+source+"\"",data,8388608,false);
 foreach(string block in Regex.Split(Encoding.UTF8.GetString(data.ToArray()).TrimEnd('\r','\n'),@"\r?\n\r?\n")){
 var fields=new Dictionary<string,string>();
 foreach(string row in block.Split('\n')){if(row.Trim()=="")continue;int pos=row.IndexOf(" = ");if(pos<1)throw new InvalidOperationException("压缩目录信息异常");fields.Add(row.Substring(0,pos),row.Substring(pos+3).TrimEnd('\r'));}
 string name=fields["Path"];SafePath(stage,name);
 if(fields.ContainsKey("Encrypted")&&fields["Encrypted"]=="+"||fields.ContainsKey("Symbolic Link")||fields.ContainsKey("Hard Link"))throw new InvalidOperationException("不处理加密或链接条目");
 if((fields.ContainsKey("Attributes")&&fields["Attributes"].StartsWith("D"))||(fields.ContainsKey("Folder")&&fields["Folder"]=="+"))name=name.TrimEnd('\\','/')+"/";
 parts.Add(new Part{FullName=name,Length=long.Parse(fields["Size"])});}
 return parts;}

 [DllImport("kernel32.dll",CharSet=CharSet.Unicode,SetLastError=true)]
 static extern Microsoft.Win32.SafeHandles.SafeFileHandle CreateFileW(string path,uint access,uint sharing,IntPtr sec,uint creation,uint flags,IntPtr template);
 static void Zone(string path){
 using(var h=CreateFileW(path+":Zone.Identifier",0x40000000,0,IntPtr.Zero,2,128,IntPtr.Zero)){
 if(h.IsInvalid)throw new InvalidOperationException("目标盘无法写入下载来源标记，已跳过");
 using(var f=new FileStream(h,FileAccess.Write)){
 var bytes=System.Text.Encoding.ASCII.GetBytes("[ZoneTransfer]\r\nZoneId=3\r\n");f.Write(bytes,0,bytes.Length);}}}
 static string SafePath(string root,string raw){
 string s=raw.Replace('/','\\');if(s.EndsWith("\\"))s=s.Substring(0,s.Length-1);
 foreach(var name in s.Split('\\')){
 if(name==""||name=="."||name==".."||name.TrimEnd(' ','.')!=name||name.IndexOfAny(Path.GetInvalidFileNameChars())>=0||Regex.IsMatch(name,@"^(con|prn|aux|nul|com[0-9¹²³]|lpt[0-9¹²³]) *(?:\.|$)",RegexOptions.IgnoreCase))throw new InvalidOperationException("包含不安全的文件路径");}
 string full=Path.GetFullPath(Path.Combine(root,s));
 if(!full.StartsWith(root.TrimEnd('\\')+"\\",StringComparison.OrdinalIgnoreCase)||full.Length>=248)throw new InvalidOperationException("路径异常或过长");
 return full;}
 static volatile bool cancelExtract6;static string ExtractZip(string source){cancelExtract6=false;
 var info=new FileInfo(source);
 if((info.Attributes&(FileAttributes.Offline|FileAttributes.ReparsePoint|FileAttributes.System))!=0||info.Length>2147483648L)throw new InvalidOperationException("仅支持本地 2 GB 以内压缩包");
 string folder=info.DirectoryName;
 string stem=Path.GetFileNameWithoutExtension(source).TrimEnd(' ','.');if(stem=="")stem="Archive";
 string stage=Path.Combine(folder,".OKZip-"+Guid.NewGuid().ToString("N").Substring(0,12));
 var made=new List<string>();var dirs=new HashSet<string>(StringComparer.OrdinalIgnoreCase);
 bool published=false;
 bool native=source.EndsWith(".zip",StringComparison.OrdinalIgnoreCase);
 using(var file=File.Open(source,FileMode.Open,FileAccess.Read,native?FileShare.None:FileShare.Read))
 using(var archive=native?new ZipArchive(file,ZipArchiveMode.Read):null){
 var parts=native?archive.Entries.Select(e=>new Part{FullName=e.FullName,Length=e.Length,native=e}).ToList():ListExternal(source,stage);
 if(parts.Count==0||parts.Count>10000)throw new InvalidOperationException("空包或超过 10000 项");
 var paths=new HashSet<string>(StringComparer.OrdinalIgnoreCase);
 long total=0;
 foreach(var e in parts){
 if(!paths.Add(SafePath(stage,e.FullName)))throw new InvalidOperationException("压缩包内条目重名");
 if(e.Length<0||e.Length>4294967296L-total)throw new InvalidOperationException("解压总量超过 4 GB");
 total+=e.Length;}
 if(Directory.Exists(stage)||File.Exists(stage))throw new InvalidOperationException("临时目录冲突");
 try{
 Directory.CreateDirectory(stage);dirs.Add(stage);byte[] buffer=new byte[65536];
 foreach(var entry in parts){
 var dest=SafePath(stage,entry.FullName);
 bool directory=entry.FullName.EndsWith("/")||entry.FullName.EndsWith("\\");
 string parent=directory?dest:Path.GetDirectoryName(dest);
 Directory.CreateDirectory(parent);
 for(string cur=parent;cur!=stage;cur=Path.GetDirectoryName(cur)){
 if((File.GetAttributes(cur)&FileAttributes.ReparsePoint)!=0)throw new InvalidOperationException("跳过链接");
 dirs.Add(cur);}
 if(directory)continue;
 using(var output=new FileStream(dest,FileMode.CreateNew,FileAccess.Write,FileShare.None)){
 made.Add(dest);if(!native){Pipe("x -so -spd -p- -bsp0 -- \""+source+"\" \""+entry.FullName+"\"",output,entry.Length,true);}else using(var input=entry.native.Open()){long left=entry.Length;int n;
 while((n=input.Read(buffer,0,buffer.Length))>0){if(cancelExtract6)throw new OperationCanceledException("已取消解压");left-=n;if(left<0)throw new InvalidDataException("文件长度异常");output.Write(buffer,0,n);}
 if(left!=0)throw new InvalidDataException("压缩包不完整");}}
 Zone(dest);}
 for(int i=1;i<10000;i++){
 var target=SafePath(folder,stem+(i==1?"":" ("+i+")"));
 if(Directory.Exists(target)||File.Exists(target))continue;
 if(cancelExtract6)throw new OperationCanceledException("已取消解压");var only=Directory.GetFileSystemEntries(stage);if(only.Length==1&&Directory.Exists(only[0])&&String.Equals(Path.GetFileName(only[0]),stem,StringComparison.OrdinalIgnoreCase)){Directory.Move(only[0],target);try{Directory.Delete(stage,false);}catch{}}else Directory.Move(stage,target);published=true;return target;}
 throw new InvalidOperationException("同名目录过多");
 }finally{if(!published){
 foreach(var path in made)try{File.Delete(path);}catch{}
 foreach(var path in dirs.OrderByDescending(p=>p.Length))try{Directory.Delete(path,false);}catch{}
 }}
 }}
 static void MakeZip(string path,string name){
 using(var stream=File.Open(path,FileMode.CreateNew,FileAccess.Write))using(var archive=new ZipArchive(stream,ZipArchiveMode.Create))
 using(var w=new StreamWriter(archive.CreateEntry(name).Open()))w.Write("OKFile");}
 static int LocalStateTest(){
 var dir=Directory.CreateDirectory(Path.Combine(home,"state-"+Guid.NewGuid().ToString("N"))).FullName;
 var tracker=new Tracker(Snapshot(dir));
 var state=Path.Combine(dir,"Local State");
 File.WriteAllText(state,"fixture");
 if(Snapshot(dir).ContainsKey(state)||VisibleDownloadPath(state)||VisibleDownloadPath(Path.Combine(dir,"local STATE")))return 209;
 var wav=Path.Combine(dir,"Local State.wav");
 File.WriteAllText(wav,"audio");
 for(int i=0;i<2;i++)if(tracker.Next(Snapshot(dir))!=null)return 210;
 if(tracker.Next(Snapshot(dir))!=wav)return 211;
 var other=Path.Combine(dir,"LICENSE");
 File.WriteAllText(other,"keep");
 var log=new[]{state,wav,other}.Select(path=>"2026-12-30 09:00:00\t已接收\t"+path+"\t").ToArray();
 foreach(var roots in new[]{new string[0],new[]{dir}}){
 var rows=new Index92().Scan(roots,log,new string[0],new HashSet<string>(CI),true);
 if(rows.Count!=2||!rows.Any(x=>x.path==wav)||!rows.Any(x=>x.path==other))return 212;}
 if(!Snapshot(dir).ContainsKey(other)||File.ReadAllText(state)!="fixture")return 213;
 return 0;
 }
 static int ZipTest(){int stateCheck=LocalStateTest();if(stateCheck!=0)return stateCheck;int ct713=CenterTest713();if(ct713!=0)return ct713;
 string folder=Path.Combine(home,"downloads");Directory.CreateDirectory(folder);
 MakeZip(Path.Combine(folder,"old.zip"),"old.txt");
 var tracker=new Tracker(Snapshot(folder));string p=Path.Combine(folder,"素材.zip");
 MakeZip(p+".crdownload","inner/readme.txt");
 if(tracker.Next(Snapshot(folder))!=null)return 41;File.Move(p+".crdownload",p);
 if(tracker.Next(Snapshot(folder))!=null||tracker.Next(Snapshot(folder))!=null||tracker.Next(Snapshot(folder))!=p)return 42;
 var dest=ExtractZip(p);
 if(File.ReadAllText(Path.Combine(dest,"inner","readme.txt"))!="OKFile"||!File.Exists(p))return 43;
 if(!ExtractZip(p).EndsWith(" (2)")||tracker.Next(Snapshot(folder))!=null)return 44;
 string bad=Path.Combine(folder,"bad.zip");MakeZip(bad,"../escape.txt");try{ExtractZip(bad);return 45;}catch(InvalidOperationException){}
 if(File.Exists(Path.Combine(folder,"escape.txt")))return 46;
 string nested=Path.Combine(folder,"Music.zip");MakeZip(nested,"Music/mix.txt");if(!File.Exists(Path.Combine(ExtractZip(nested),"mix.txt")))return 51;
 foreach(var ext in new[]{"rar","7z"}){
 var src=Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"test."+ext);if(!File.Exists(src))continue;
 var tst=Path.Combine(folder,"check."+ext);File.Copy(src,tst);var output=ExtractZip(tst);
 if(ext=="rar"&&File.ReadAllText(Path.Combine(output,"sample.txt"))!="OKFile")return 52;
 if(ext=="7z"&&!File.Exists(Path.Combine(output,"sample","test.wav")))return 53;
 Console.WriteLine(ext+" passed");}
 var app=new OKFile();app.notifyZip=false;
 var other=Path.Combine(home,"wechat");Directory.CreateDirectory(other);
 var opened92=new List<string>();app.openExtracted92=opened92.Add;app.AutoOpen92(null);app.AutoOpen92(Path.Combine(other,"missing"));
 app.sources=new List<string>{folder,other};app.WatchAll();for(int j=0;j<300&&!app.zipReady;j++){Application.DoEvents();System.Threading.Thread.Sleep(20);}if(!app.zipReady)return 58;
 var month=Path.Combine(other,"2026-12");Directory.CreateDirectory(month);
 Directory.CreateDirectory(Path.Combine(month,"chat"));MakeZip(Path.Combine(month,"chat.zip"),"note.txt");
 if(!VersionsOf("Tool-v1.2.exe",new List<string>{"Tool-v1.1.exe"}).Contains("较新"))return 54;
 if(MatchRule("x.wav",app.rules)[2]!="音频素材")return 55;
 if(Duplicate(Path.Combine(dest,"inner","readme.txt"),new List<string>{Path.Combine(folder,"Music","mix.txt")})=="")return 56;
 MakeZip(Path.Combine(folder,"live.zip"),"ok.txt");
 var timer=System.Diagnostics.Stopwatch.StartNew();
 while(timer.ElapsedMilliseconds<18000&&(opened92.Count<2||!File.Exists(Path.Combine(folder,"live","ok.txt"))||!File.Exists(Path.Combine(month,"chat (2)","note.txt")))){Application.DoEvents();System.Threading.Thread.Sleep(40);}
 app.halt=true;if(!File.Exists(Path.Combine(month,"chat (2)","note.txt")))return 57;if(!File.Exists(Path.Combine(folder,"live","ok.txt"))||Directory.Exists(Path.Combine(folder,"old")))return 47;
 if(opened92.Count!=2||!opened92.Contains(Path.Combine(month,"chat (2)"))||!opened92.Contains(Path.Combine(folder,"live")))return 175;Console.WriteLine("ZIP OK + exact auto-open targets");return 0;}
}















