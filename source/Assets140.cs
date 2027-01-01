using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Diagnostics;
partial class OKFile {
 const string Layout140="01_原始回包\r\n02_音频/语音\r\n02_音频/音效\r\n03_视频\r\n04_REAPER\r\n05_文档\r\n06_交付";
 const string Rules140="*|wav,flac,aif,aiff,mp3|语音|02_音频/语音\r\n*|wav,flac,aif,aiff,mp3,ogg|*|02_音频/音效\r\n*|zip,rar,7z|*|01_原始回包\r\n*|mp4,mov,mkv|*|03_视频\r\n*|xlsx,docx,pdf,txt,csv|*|05_文档";
 static string[] Lines140(string s){return s.Split(new[]{'\r','\n'},StringSplitOptions.RemoveEmptyEntries).Select(x=>x.Trim()).Where(x=>x!="").ToArray();}
 static string Child140(string root,string relative){
 var parts=relative.Split('/','\\');
 foreach(var part in parts)if(part.Length==0||part.Trim()!=part||part.EndsWith(".")||part.IndexOfAny(Path.GetInvalidFileNameChars())>=0||Regex.IsMatch(part,@"(?i)^(?:con|prn|aux|nul|com\d|lpt\d)(?:\.|$)|[:*?""<>|]"))throw new IOException("无效的项目子目录："+relative);
 return Path.Combine(root,Path.Combine(parts));
 }
 static void Ensure140(string root,string dir,bool create){
 if(!Directory.Exists(root)||Reparse(root))throw new IOException("项目根目录不可用或包含链接");
 root=Path.GetFullPath(root);
 dir=Path.GetFullPath(dir);
 var prefix=root.TrimEnd(Path.DirectorySeparatorChar,Path.AltDirectorySeparatorChar)+Path.DirectorySeparatorChar;
 if(!CI.Equals(root,dir)&&!dir.StartsWith(prefix,StringComparison.OrdinalIgnoreCase))throw new IOException("目标目录不在项目内");
 var current=root;
 foreach(var part in dir.Substring(root.Length).TrimStart('\\','/').Split(new[]{'\\','/'},StringSplitOptions.RemoveEmptyEntries)){
 current=Child140(current,part);
 if(File.Exists(current))throw new IOException("已有同名文件："+current);
 if(create)Directory.CreateDirectory(current);
 if(Directory.Exists(current)&&Reparse(current))throw new IOException("跳过链接目录："+current);
 }}
 static string Route140(string root,string rules,string path,string source){
 string ext=Path.GetExtension(path).TrimStart('.'),name=Path.GetFileName(path),first=null;
 foreach(string rule in Lines140(rules)){
 var a=rule.Split('|').Select(x=>x.Trim()).ToArray();
 if(a.Length!=4||a.Any(String.IsNullOrEmpty))throw new IOException("请按四列填写规则："+rule);
 var dir=Child140(root,a[3]);
 if(first==null&&(a[0]=="*"||CI.Equals(a[0],source))&&(a[1]=="*"||a[1].Split(',').Any(x=>CI.Equals(x.Trim().TrimStart('.'),ext)))&&(a[2]=="*"||name.IndexOf(a[2],StringComparison.OrdinalIgnoreCase)>=0))first=dir;
 }return first;
 }
 static string Group140(string path){
 var stem=Path.GetFileNameWithoutExtension(path);
 var core=Regex.Replace(stem,@"(?i)(?:[ _.-]+(?:v(?:er)?\d+(?:\.\d+)*|final|rev\d+|修改版?|终版|最终版)|(?<=[\p{L}\d])v\d+(?:\.\d+)*(?:修改版?)?|(?<=\d)修改版?|\s*\(\d+\))+$","").Trim();
 return (core.Length==0?stem:core)+Path.GetExtension(path);
 }
 static readonly Regex FileLine140=new Regex(@"^\s*FILE(?:\s|$)",RegexOptions.IgnoreCase|RegexOptions.CultureInvariant);
 static readonly Regex FileValue140=new Regex(@"^\s*FILE\s+(?:""([^""]+)""|'([^']+)'|`([^`]+)`|([^""'`\s]\S*))(?=\s|$)",RegexOptions.IgnoreCase|RegexOptions.CultureInvariant);
 static string Reference140(string line,string project){
 if(!FileLine140.IsMatch(line))return null;
 var match=FileValue140.Match(line);
 if(!match.Success||line.IndexOf('\uFFFD')>=0)throw new IOException("无法核对引用 · "+project);
 var name=match.Groups.Cast<Group>().Skip(1).First(g=>g.Success).Value;
 return Path.GetFullPath(Path.Combine(Path.GetDirectoryName(project),name));
 }
 static string Refs140(IEnumerable<string> roots,string file,CancellationToken ct){
 return Index141(roots,file,ct,false);
 }
 static List<string> Protected141(){
 try{return File.ReadAllLines(Path.Combine(home,"rpp100.txt")).Where(x=>x!="").ToList();}
 catch(FileNotFoundException){return new List<string>();}
 }
 static void Protect141(IEnumerable<string> paths){
 Guard100(Protected141(),paths,CancellationToken.None);
 }
 // Hash and parse the same read-locked file. Reuse one buffer across projects.
 static string Content143(Stream stream,byte[] buffer,CancellationToken ct){
 using(var digest=System.Security.Cryptography.SHA256.Create()){
 while(true){
 ct.ThrowIfCancellationRequested();
 int n=stream.Read(buffer,0,buffer.Length);
 if(n==0)break;
 digest.TransformBlock(buffer,0,n,buffer,0);
 }
 digest.TransformFinalBlock(buffer,0,0);
 return Convert.ToBase64String(digest.Hash);
 }
 }
 static string Index141(IEnumerable<string> roots,string file,CancellationToken ct,bool rebuild){
 var todo=new Stack<string>(roots.Select(Path.GetFullPath));var seen=new HashSet<string>(CI);
 var buffer143=new byte[65536];
 var hits=new List<string>();int misses=0,total=0,reused=0,count=0,failed=0;
 string target=String.IsNullOrEmpty(file)?null:Path.GetFullPath(file);
 while(todo.Count>0){
 ct.ThrowIfCancellationRequested();var dir=todo.Pop().TrimEnd(Path.DirectorySeparatorChar)+Path.DirectorySeparatorChar;
 if(!seen.Add(dir))continue;
 try{
 if(Reparse(dir)){misses++;continue;}
 foreach(var child in Directory.EnumerateDirectories(dir)){ct.ThrowIfCancellationRequested();todo.Push(child);}
 foreach(var project in Directory.EnumerateFiles(dir,"*.rpp")){
 ct.ThrowIfCancellationRequested();
 try{
 var info=new FileInfo(project);
 if(!CI.Equals(info.Extension,".rpp")||!SafeNode(info)){misses++;continue;}
 total++;
 List<string> refs=null;
 using(var input=new FileStream(project,FileMode.Open,FileAccess.Read,FileShare.Read)){
 var metadata=project+"\t"+input.Length+"\t"+File.GetLastWriteTimeUtc(project).Ticks;
 var stamp=metadata+"\tsha256:"+Content143(input,buffer143,ct);
 string cache;
 using(var hash=System.Security.Cryptography.SHA256.Create())
 cache=Path.Combine(home,"rpp-index-v1",BitConverter.ToString(hash.ComputeHash(System.Text.Encoding.UTF8.GetBytes(project)))+".txt");
 if(!rebuild&&File.Exists(cache)){
 try{var lines=File.ReadAllLines(cache);
 if(lines.Length>=2&&lines[0]==stamp&&lines.Last()=="#"+(lines.Length-2)){
 refs=lines.Skip(1).Take(lines.Length-2).ToList();reused++;}
 }catch(IOException){}
 }
 if(refs==null){
 refs=new List<string>();bool clean=true;
 input.Position=0;
 using(var reader=new StreamReader(input,System.Text.Encoding.UTF8,true,8192,true)){
 string raw;
 while((raw=reader.ReadLine())!=null){
 ct.ThrowIfCancellationRequested();
 try{var reference=Reference140(raw,project);if(reference!=null)refs.Add(reference);}
 catch(IOException){misses++;clean=false;}
 }
 }
 ct.ThrowIfCancellationRequested();
 info.Refresh();if(!info.Exists||metadata!=project+"\t"+info.Length+"\t"+info.LastWriteTimeUtc.Ticks)throw new IOException();
 if(clean)try{Save713(cache,new[]{stamp}.Concat(refs).Concat(new[]{"#"+refs.Count}));}catch(Exception){failed++;}
 }
 }
 if(target==null){
 var missing=new List<string>();
 foreach(var path in refs.Distinct(CI)){ct.ThrowIfCancellationRequested();if(!File.Exists(path))missing.Add(path);}
 if(missing.Count>0){hits.Add(project+"\r\n  "+String.Join("\r\n  ",missing));count+=missing.Count;}
 }else{
 int n=refs.Count(x=>CI.Equals(x,target));if(n>0){count+=n;hits.Add(project+"\r\n  引用 "+n+" 次");}
 }
 }catch(OperationCanceledException){throw;}catch(Exception){misses++;}
 }
 }catch(OperationCanceledException){throw;}catch(Exception){misses++;}
 }
 return "已查 "+total+" 个工程 · 复用 "+reused+(target==null?" · 缺失或不可访问 "+count+" 项，涉及 "+hits.Count+" 个工程":" · 引用 "+hits.Count+" 个工程，共 "+count+" 次")+" · 跳过或读取异常 "+misses+" 处"+(misses>0?"（结果不完整）":"")+(failed>0?" · 缓存写入失败 "+failed:"")+"\r\n"+String.Join("\r\n",hits);
 }
 static string Pick140(IWin32Window owner,string title){
 using(var dlg=new FolderBrowserDialog{Description=title})return dlg.ShowDialog(owner)==DialogResult.OK?dlg.SelectedPath:null;
 }
 void Template140(){
 using(var f=Window6("项目文件夹模板",660,500)){
 var bar=new FlowLayoutPanel{Dock=DockStyle.Bottom,Height=Px(52)};
 var edit=new TextBox{Multiline=true,Dock=DockStyle.Fill,ScrollBars=ScrollBars.Vertical,Text=Config140("layout",Layout140)};
 var name=new TextBox{Dock=DockStyle.Top};
 f.Controls.Add(edit);f.Controls.Add(name);f.Controls.Add(new Label{Dock=DockStyle.Top,Height=Px(40),Text="上栏填写新项目名称。下方每行一个子目录，用 / 分层。只创建目录。"});
 f.Controls.Add(bar);
 B6(bar,"恢复示例",()=>edit.Text=Layout140);
 B6(bar,"保存模板",()=>{var a=Lines140(edit.Text);if(a.Length==0)throw new IOException("模板不能为空");foreach(var d in a)Child140(home,d);Save713(Local("layout140"),a);MessageBox.Show(f,"模板已保存");});
 B6(bar,"预览创建",()=>{
 string parent=Pick140(f,"选择项目的上级目录");if(parent==null)return;
 if(name.Text.IndexOfAny(new[]{'/','\\'})>=0)throw new IOException("请填写单个项目名");
 var root=Child140(parent,name.Text.Trim());
 var dirs=Lines140(edit.Text).Select(d=>Child140(root,d)).Distinct(CI).ToArray();
 if(dirs.Length==0)throw new IOException("请填写子目录");
 foreach(var d in dirs)Ensure140(parent,d,false);
 if(!Plan140(f,"创建缺少的目录，保留已有内容",dirs))return;
 foreach(var d in dirs)Ensure140(parent,d,true);
 Save713(Local("project140"),new[]{root});MessageBox.Show(f,"已设置归类根目录："+root);f.Close();});
 f.ShowDialog(this);}
 }
 string Config140(string key,string fallback){
 var file=Local(key+"140");return File.Exists(file)?File.ReadAllText(file).Trim():fallback;
 }
 bool Plan140(Form owner,string title,IEnumerable<string> rows140){
 using(var d=Window6(title,810,470)){
 var body=new TextBox{Dock=DockStyle.Fill,Multiline=true,ReadOnly=true,ScrollBars=ScrollBars.Both,WordWrap=false,Text=String.Join("\r\n",rows140)};
 var bar=new FlowLayoutPanel{Dock=DockStyle.Bottom,Height=Px(48)};
 var cancelButton=B6(bar,"取消",()=>d.DialogResult=DialogResult.Cancel);d.CancelButton=cancelButton;
 B6(bar,"确认执行",()=>d.DialogResult=DialogResult.OK);
 d.Controls.Add(body);d.Controls.Add(bar);return d.ShowDialog(owner)==DialogResult.OK;}
 }
 sealed class Copy140{public string src,dest;public long length;public DateTime stamp;}
 static void CopyOne140(string root,Copy140 job){
 var src=new FileInfo(job.src);var dir=Path.GetDirectoryName(job.dest);
 if(!src.Exists||!SafeNode(src)||Reparse(src.DirectoryName)||src.Length!=job.length||src.LastWriteTimeUtc!=job.stamp)throw new IOException("源文件已变化或不可用："+job.src);
 Ensure140(root,dir,true);
 using(var input=File.Open(job.src,FileMode.Open,FileAccess.Read,FileShare.Read)){
 if(input.Length!=job.length||File.GetLastWriteTimeUtc(job.src)!=job.stamp)throw new IOException("请重新预览："+job.src);
 var temp=Path.Combine(dir,".okfile-"+Guid.NewGuid().ToString("N")+".tmp");
 bool created=false;
 try{
 using(var output=new FileStream(temp,FileMode.CreateNew,FileAccess.Write)){
 created=true;input.CopyTo(output);output.Flush(true);
 if(output.Length!=job.length)throw new IOException("复制不完整");}
 File.Move(temp,job.dest);created=false;
 }finally{if(created&&File.Exists(temp))File.Delete(temp);}
 }
 }
 void Sort140(string[] files,Func<string,string> origin){
 using(var f=Window6("智能归类 · 首条匹配规则生效",775,490)){
 var root=new TextBox{Dock=DockStyle.Top,ReadOnly=true,Text=Config140("project","")};
 var rulesBox=new TextBox{Dock=DockStyle.Fill,Multiline=true,ScrollBars=ScrollBars.Both,WordWrap=false,Text=Config140("rules",Rules140)};
 var bar=new FlowLayoutPanel{Dock=DockStyle.Bottom,Height=Px(54)};
 f.Controls.Add(rulesBox);f.Controls.Add(root);f.Controls.Add(new Label{Dock=DockStyle.Top,Height=Px(56),Text="来源 | 扩展名（逗号分隔） | 文件名包含 | 目标子目录     * 表示任意\r\n来源可填企业微信、微信、浏览器或其他。仅复制所选文件，不覆盖、不移动原件。"});f.Controls.Add(bar);
 B6(bar,"项目目录",()=>root.Text=Pick140(f,"选择归类根目录")??root.Text);
 B6(bar,"恢复示例",()=>rulesBox.Text=Rules140);
 Action save=()=>{if(!Directory.Exists(root.Text)||Reparse(root.Text))throw new IOException("请选择普通项目目录");Route140(root.Text,rulesBox.Text,"sample.wav","其他");Save713(Local("rules140"),Lines140(rulesBox.Text));Save713(Local("project140"),new[]{root.Text});};
 B6(bar,"保存规则",()=>{save();MessageBox.Show(f,"已保存，选中文件后可预览归类");});
 var execute=B6(bar,"预览归类",async()=>{
 try{
 var destRoot=root.Text;var rulesText=rulesBox.Text;
 if(!Directory.Exists(destRoot)||Reparse(destRoot))throw new IOException("请先选择项目目录");
 var jobs=new List<Copy140>();var preview=new List<string>();var used=new HashSet<string>(CI);
 foreach(var file in files){
 var dir=Route140(destRoot,rulesText,file,origin(file));
 if(dir==null||!File.Exists(file)){preview.Add("跳过（未匹配或不可用） "+file);continue;}
 Ensure140(destRoot,dir,false);
 var dest=Path.Combine(dir,Path.GetFileName(file));
 if(!used.Add(dest)||File.Exists(dest)||Directory.Exists(dest)){preview.Add("跳过（同名） "+file);continue;}
 var info=new FileInfo(file);
 jobs.Add(new Copy140{src=file,dest=dest,length=info.Length,stamp=info.LastWriteTimeUtc});
 preview.Add(file+"  →  "+dest);}
 if(jobs.Count==0){MessageBox.Show(f,"没有可复制项。请检查规则、同名文件和路径。");return;}
 if(!Plan140(f,"复制 "+jobs.Count+" 项 · 跳过 "+(files.Length-jobs.Count)+" 项",preview))return;
 f.Enabled=false;int count=0;
 foreach(var job in jobs){await Task.Run(()=>CopyOne140(destRoot,job));count++;Track("归类复制",job.src,job.dest);}
 MessageBox.Show("已复制 "+count+" 项，原件保留。");f.Close();
 }catch(Exception ex){MessageBox.Show("归类停止，已完成项保留。"+ex.Message);}finally{if(!f.IsDisposed)f.Enabled=true;}
 });execute.Enabled=files.Length>0;
 f.ShowDialog(this);}
 }
 void Open140(string path){
 if(!File.Exists(path)&&!Directory.Exists(path))throw new IOException("文件已移动或不可用");
 Process.Start(new ProcessStartInfo(path){UseShellExecute=true});
 Record140("请求打开",path);
 }
 void Record140(string action,string path){
 try{Push6("usage140",DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")+"\t"+action+"\t"+path);}catch(Exception ex){Log82("usage",ex);}
 }
 string Timeline140(string path){
 var events=new List<string>();var known=new HashSet<string>(CI){path};
 var records=new[]{"history6","downloads6","usage140"}.SelectMany(k=>Read6(k).Select(line=>line.Split('\t')).Where(a=>a.Length>=3).Select(a=>new{key=k,a=a})).OrderByDescending(z=>z.a[0],StringComparer.Ordinal);
 foreach(var z in records){
 var a=z.a;var to=z.key=="history6"&&a.Length>=4?a[3]:"";
 if(!known.Contains(a[2])&&!known.Contains(to))continue;
 if(known.Contains(to)&&Regex.IsMatch(a[1],"^(移动|改名|撤销改名|归档|恢复)$")){known.Remove(to);known.Add(a[2]);}
 events.Add(a[0]+"   "+a[1]+"   "+a[2]+(to==""?"":" → "+to));}
 return "OKFile 本地记录 · 每类最近 500 条 · 按路径关联，同名替换可能混入旧记录\r\n\r\n"+(events.Count==0?"暂无记录":String.Join("\r\n",events));
 }
 void Details140(string path,bool refs){
 var f=Window6(refs?(path==""?"REAPER 工程索引":"REAPER 素材反向查询"):"文件使用追踪",840,470);
 var body=new TextBox{ReadOnly=true,Multiline=true,Dock=DockStyle.Fill,WordWrap=false,ScrollBars=ScrollBars.Both};
 var bar=new FlowLayoutPanel{Dock=DockStyle.Bottom,Height=Px(50)};
 f.Controls.Add(body);f.Controls.Add(bar);
 B6(bar,"复制内容",()=>Clipboard.SetText(body.Text));
 if(!refs){body.Text=Timeline140(path);f.Show(this);return;}
 bar.Height=Px(99);bool missing141=path=="";bool rebuild141=false;
 var roots=Protected141().Where(x=>x!="").Distinct(CI).ToList();
 var cts=new CancellationTokenSource();f.FormClosed+=(o,e)=>cts.Cancel();
 Action scan=async()=>{
 var old=cts;old.Cancel();cts=new CancellationTokenSource();var token=cts.Token;
 var dirs=roots.ToArray();var target141=missing141?"":path;var force141=rebuild141;rebuild141=false;
 var head=(target141==""?"批量检查缺失媒体":path)+"\r\n工程范围："+String.Join(" · ",dirs)+"\r\n";
 body.Text=head+"正在核对已保存的 RPP…";
 try{
 var result=await Task.Run(()=>Index141(dirs,target141,token,force141));
 if(!token.IsCancellationRequested&&!f.IsDisposed)body.Text=head+result;
 }catch(OperationCanceledException){}catch(Exception ex){if(!f.IsDisposed&&!token.IsCancellationRequested)body.Text=ex.Message;}
 };
 B6(bar,"添加查询目录",()=>{var dir=Pick140(f,"添加本次查询目录，不更改清理保护范围");if(dir!=null){if(!roots.Contains(dir,CI))roots.Add(dir);scan();}});
 B6(bar,"保存到保护范围",()=>{Save713(Local("rpp100"),Protected141().Concat(roots).Distinct(CI));MessageBox.Show(f,"已将查询目录加入工程保护范围");});
 B6(bar,"查缺失媒体",()=>{missing141=true;scan();});
 if(path!="")B6(bar,"查当前素材",()=>{missing141=false;scan();});
 B6(bar,"强制重建",()=>{rebuild141=true;scan();});
 B6(bar,"停止",()=>{cts.Cancel();body.Text="已停止查询";});
 B6(bar,"定位当前行工程",()=>{int i=body.GetLineFromCharIndex(body.SelectionStart);if(i<body.Lines.Length&&File.Exists(body.Lines[i])&&CI.Equals(Path.GetExtension(body.Lines[i]),".rpp"))Locate6(body.Lines[i]);});
 f.Show(this);if(roots.Count==0)body.Text=path+"\r\n请添加含 RPP 的工程目录。";else scan();
 }
 void Versions140(string path){
 var f=Window6("文件版本 · "+Group140(path),890,480);
 var list140=new ListView{Dock=DockStyle.Fill,FullRowSelect=true,MultiSelect=false,HideSelection=false,View=View.Details};
 list140.Columns.Add("修改时间",Px(155));list140.Columns.Add("状态",Px(86));list140.Columns.Add("文件名",Px(250));list140.Columns.Add("审听备注",Px(200));list140.Columns.Add("路径",Px(440));
 var bar=new FlowLayoutPanel{Dock=DockStyle.Bottom,Height=Px(58)};
 var stage=new ComboBox{DropDownStyle=ComboBoxStyle.DropDownList,Width=Px(100)};
 stage.Items.AddRange(new[]{"待审听","已审听","需修改","通过","已归档"});
 var note=new TextBox{Width=Px(270),MaxLength=500};
 var hint=new Label{Dock=DockStyle.Top,Height=Px(32),Text="正在匹配同目录和近期下载中的版本…"};
 f.Controls.Add(list140);f.Controls.Add(bar);f.Controls.Add(hint);bar.Controls.Add(stage);bar.Controls.Add(note);
 Func<ListViewItem> pick=()=>list140.SelectedItems.Cast<ListViewItem>().SingleOrDefault();
 list140.SelectedIndexChanged+=(s,e)=>{var item=pick();if(item==null)return;stage.SelectedItem=item.SubItems[1].Text;note.Text=item.SubItems[3].Text;};
 B6(bar,"保存",()=>{
 var item=pick();if(item==null)return;
 var id=(string)item.Tag;
 if(Key90(new FileInfo(item.SubItems[4].Text))!=id)throw new IOException("文件已变化，请重新打开版本管理");
 var memo=note.Text.Replace('\t',' ').Replace('\n',' ').Replace('\r',' ');
 Save713(Local("reviews140"),new[]{id+"\t"+stage.Text+"\t"+memo}.Concat(Read6("reviews140").Where(x=>!x.StartsWith(id+"\t",StringComparison.OrdinalIgnoreCase))).Take(500));
 item.SubItems[1].Text=stage.Text;item.SubItems[3].Text=memo;hint.Text="已保存本地审听状态，未移动或修改文件。";});
 B6(bar,"试听",()=>{if(pick()!=null)Peek(pick().SubItems[4].Text);});
 B6(bar,"定位",()=>{if(pick()!=null)Locate6(pick().SubItems[4].Text);});
 B6(bar,"使用记录",()=>{if(pick()!=null)Details140(pick().SubItems[4].Text,false);});
 f.Shown+=async(s,e)=>{
 try{
 var notes=Read6("reviews140");var recent=Read6("downloads6").Select(x=>x.Split('\t')).Where(a=>a.Length>2&&DownloadPath82(a[2])).Select(a=>a[2]).ToArray();
 var versions=await Task.Run(()=>Directory.EnumerateFiles(Path.GetDirectoryName(path)).Concat(recent).Distinct(CI).Where(p=>CI.Equals(Group140(p),Group140(path))&&File.Exists(p)).Select(p=>new FileInfo(p)).OrderByDescending(i=>i.LastWriteTimeUtc).ToArray());
 if(f.IsDisposed)return;
 foreach(var fi in versions){
 var id=Key90(fi);var row=notes.FirstOrDefault(x=>x.StartsWith(id+"\t",StringComparison.OrdinalIgnoreCase));
 var state=row==null?new[]{"待审听",""}:row.Substring(id.Length+1).Split('\t');
 var item=new ListViewItem(new[]{fi.LastWriteTime.ToString("yyyy-MM-dd HH:mm:ss"),state[0],fi.Name,state.ElementAtOrDefault(1)??"",fi.FullName}){Tag=id};
 list140.Items.Add(item);if(CI.Equals(path,fi.FullName))item.Selected=true;}
 hint.Text="同目录及近期下载 · "+versions.Length+" 个候选 · 按修改时间倒序，同名跨项目请核对路径。状态只作标记。";
 }catch(Exception ex){if(!f.IsDisposed)hint.Text=ex.Message;}
 };
 f.Show(this);
 }
 void Menu140(ContextMenuStrip menu,Func<string[]> files,Func<string,string> origin,Action refresh140=null){
 menu.Items.Add(new ToolStripSeparator());
 Action<string,Action<string[]>> add=(label,action)=>menu.Items.Add(label,null,(s,e)=>{
 try{var paths=files();if(paths.Length==0)throw new IOException("请先选择文件");action(paths);}
 catch(Exception ex){MessageBox.Show(ex.Message);}});
 Func<string[],string> one=paths=>{if(paths.Length!=1)throw new IOException("请单选一个文件");return paths[0];};
 add("加入收藏夹",a=>Add151(a));
 add("REAPER 素材反向查询",a=>Details140(one(a),true));
 add("智能归类…",a=>{var sources140=a.Distinct(CI).ToDictionary(p=>p,p=>origin(p),CI);Sort140(a,p=>sources140[p]);if(refresh140!=null)refresh140();});
 add("文件版本管理",a=>Versions140(one(a)));
 add("文件使用追踪",a=>Details140(one(a),false));
 }
}
