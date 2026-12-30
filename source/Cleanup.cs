using System;
using System.IO;
using System.IO.Compression;
using System.Collections.Generic;
using System.Linq;
using System.Drawing;
using System.Windows.Forms;
using System.Threading.Tasks;
using System.Security.Cryptography;
using System.Text.RegularExpressions;
using System.Runtime.InteropServices;
using System.Diagnostics;
partial class OKFile{
 static void Guard100(IEnumerable<string> roots,IEnumerable<string> paths,System.Threading.CancellationToken ct){
 var targets=new HashSet<string>(paths.Select(Path.GetFullPath),CI);
 var pending=new Stack<string>(roots);
 var seen=new HashSet<string>(CI);
 while(pending.Count>0){
 ct.ThrowIfCancellationRequested();string dir=pending.Pop();
 if(!seen.Add(dir))continue;
 if((File.GetAttributes(dir)&FileAttributes.ReparsePoint)!=0)throw new IOException("工程目录含链接，请缩小保护范围 · "+dir);
 foreach(string sub in Directory.EnumerateDirectories(dir))pending.Push(sub);
 foreach(string project in Directory.EnumerateFiles(dir,"*.rpp")){
 ct.ThrowIfCancellationRequested();
 foreach(string line in File.ReadLines(project)){
 ct.ThrowIfCancellationRequested();var row=line.TrimStart();if(!row.StartsWith("FILE ",StringComparison.OrdinalIgnoreCase))continue;
 var match=Regex.Match(row,@"^FILE\s+(?:""([^""]+)""|'([^']+)'|(\S+))");
 if(!match.Success||row.IndexOf('\uFFFD')>=0)throw new IOException("无法核对引用 · "+project);
 string name=match.Groups[1].Success?match.Groups[1].Value:match.Groups[2].Success?match.Groups[2].Value:match.Groups[3].Value;
 string file=Path.GetFullPath(Path.Combine(dir,name.Trim('`')));
 for(string p=file;p!=null;p=Path.GetDirectoryName(p))if(targets.Contains(p))throw new IOException("已阻止 · "+project+" 引用了 "+file);
 }
 }
 }
 }

 static StringComparer CI=StringComparer.OrdinalIgnoreCase;
 static string cleanPref{get{return Path.Combine(home,"cleanup051.ini");}}
 List<string> lockedPaths=new List<string>();int retain=2;bool remind;
 void LoadCleanup(){try{if(File.Exists(cleanPref)){var s=File.ReadAllLines(cleanPref);retain=Math.Max(1,Math.Min(99,int.Parse(s[0])));remind=s[1]=="on";lockedPaths=s.Skip(2).ToList();}}catch{remind=false;}}
 void SaveCleanup(){Directory.CreateDirectory(home);File.WriteAllLines(cleanPref,new[]{retain.ToString(),remind?"on":"off"}.Concat(lockedPaths));}
 static bool Under(string path,string root){return CI.Equals(path,root.TrimEnd('\\'))||path.StartsWith(root.TrimEnd('\\')+"\\",StringComparison.OrdinalIgnoreCase);}
 static bool Inside126(string path,HashSet<string> roots){
 for(string p=path;!String.IsNullOrEmpty(p);p=Path.GetDirectoryName(p))if(roots.Contains(p.TrimEnd((char)92)))return true;
 return false;}
 static void Remove77(Report report,HashSet<Candidate> picked,List<Candidate> completed,int retainCount){
 if(report==null||completed.Count==0)return;
 var removed=new HashSet<string>(completed.Select(x=>x.p),CI);
 var hashes=new HashSet<string>(completed.Where(x=>x.sha!="").Select(x=>x.sha));
 var groups=new HashSet<string>(completed.Where(x=>x.group!="").Select(x=>x.group),CI);
 var dirs=new HashSet<string>(completed.Where(x=>x.empty).Select(x=>x.p),CI);
 var rows=report.files;
 var roots126=new HashSet<string>(completed.Where(q=>q.empty).Select(q=>q.p.TrimEnd((char)92)),CI);
 if(roots126.Count>0)foreach(var child82 in rows.Where(q=>Inside126(q.p,roots126))){removed.Add(child82.p);if(child82.sha!="")hashes.Add(child82.sha);if(child82.group!="")groups.Add(child82.group);}
 rows.RemoveAll(x=>removed.Contains(x.p));picked.RemoveWhere(x=>removed.Contains(x.p));
 report.folders62.RemoveAll(x=>removed.Contains(x.path));
 var touched=new HashSet<Candidate>();
 foreach(var x in rows){
 if(x.zip76&&dirs.Contains(Path.Combine(Path.GetDirectoryName(x.p),Path.GetFileNameWithoutExtension(x.p)))){
 x.zip76=false;x.why=x.why.Replace(" · 解压一致","");
 if(x.kind=="已解压 ZIP"){x.kind="普通文件";x.keep=true;x.refPath="";x.why="解压目录已移除";picked.Remove(x);}}
 if(x.refPath!=""&&removed.Contains(x.refPath)){x.keep=true;x.why="保留项已移走，暂不清理";picked.Remove(x);}
 if(hashes.Contains(x.sha)||groups.Contains(x.group))touched.Add(x);
 }
 foreach(var g in touched.Where(x=>hashes.Contains(x.sha)).GroupBy(x=>x.sha)){
 bool dup=g.Count()>1;int normalCount=g.Count(y=>!y.browse&&!y.doc);
 foreach(var x in g){
 x.dup76=dup;
 if(!dup)x.why=x.why.Replace(" · 内容重复，仅查看","").Replace(" · 与保护项重复","");
 if(x.kind!="重复文件"||dup&&normalCount>1)continue;
 picked.Remove(x);x.keep=true;x.refPath="";
 if(x.ver!=null){x.kind="软件版本";groups.Add(x.group);}
 else if(x.zip76){x.kind="已解压 ZIP";x.keep=false;x.why="压缩包内文件逐字节一致";x.refPath=Path.Combine(Path.GetDirectoryName(x.p),Path.GetFileNameWithoutExtension(x.p));}
 else{x.browse=true;x.kind=x.audio710?"保护文件":"普通文件";x.why="本组仅剩一份，本次扫描内禁止回收";}
 }}
 foreach(var g in rows.Where(x=>groups.Contains(x.group)&&x.ver!=null).GroupBy(x=>x.group,CI)){
 var newest=g.OrderByDescending(x=>x.ver).First();
 var saved=new HashSet<Version>(g.Select(x=>x.ver).Distinct().OrderByDescending(x=>x).Take(retainCount));
 foreach(var x in g){
 bool promoted=x.old76&&saved.Contains(x.ver);
 x.old76=!saved.Contains(x.ver);
 if(promoted){picked.Remove(x);x.keep=true;}
 if(x.kind=="软件版本"){x.keep=!x.old76;x.refPath=newest.p;x.why=(x.keep?"建议保留 v":"旧版 v")+x.ver;}
 else if(promoted)x.why="保留新版 · 内容重复";
 }}
 }
 static bool Match76(Candidate x,int k){
 return k==0||Category74(x)==k||k==2&&x.old76||k==3&&x.zip76||k==1&&x.dup76;
 }
 static int Category74(Candidate x){
 if(x.keep||x.browse||x.doc)return 0;
 switch(x.kind){case "重复文件":return 1;case "软件版本":case "旧版文件夹":return 2;case "已解压 ZIP":return 3;case "空文件夹":return 4;default:return 0;}
 }
 static bool Packaged712(string root,string file){
 string rel=file.Substring(root.Length+1).Replace('\\','/');
 string name=Path.GetFileName(root);
 if(name.StartsWith("OKLifeDesk-",StringComparison.OrdinalIgnoreCase)&&File.Exists(Path.Combine(root,"Pack.exe")))
 return Regex.IsMatch(rel,@"(?i)^(Start\.cmd|payload\.zip|payload/(icon\.png|[\w/-]+\.(c?js|html)|[\w/-]+-LICENSE(\.txt)?))$");
 if(name.StartsWith("OKSubtitle-",StringComparison.OrdinalIgnoreCase)&&File.Exists(Path.Combine(root,"manifest.json"))&&File.Exists(Path.Combine(root,"subtitle.js")))
 return Regex.IsMatch(rel,@"(?i)^(manifest\.json|icon\d+\.png|[\w-]+\.(js|html)|(models|vendor)/[\w./-]+(\.js|\.onnx|\.wasm|/(\w+_)?config\.json|/tokenizer\.json|-LICENSE(\.txt)?))$");
 if(name.StartsWith("OKSoundVault-",StringComparison.OrdinalIgnoreCase)&&File.Exists(Path.Combine(root,"OKSoundVault.exe")))
 return Regex.IsMatch(rel,@"(?i)^(\.audiolib-update\.lock|OKSoundVault-Replace\.lua|Start-OKSoundVault\.cmd|THIRD_PARTY\.md|resources/(audio_terms\.txt|(icons/(AudioLibExplorer\.iconset/)?)?(AudioLibExplorer|icon_)[\w@-]*\.(png|icns))|licenses/(dependencies\.json|inventory\.json|(.*/)?(LICENSE|NOTICE|COPYING|COPYRIGHT)[\w.-]*|(.*/)?(MIT|Apache|GPL|LGPL|BSD|CC-|SoundTouch|Steinberg|MPL|ISC|Unicode|Zlib|Unlicense)[\w.-]*\.txt))$");
 return false;
 }
 static string Inspect74(string path,List<string> safe,out long bytes,System.Threading.CancellationToken ct,bool manual=false){
 bytes=0;var rows=new List<string>();bool binary=false;
 var todo=new Stack<DirectoryInfo>();todo.Push(new DirectoryInfo(path));
 while(todo.Count>0){
 var d=todo.Pop();if((d.Attributes&(FileAttributes.ReparsePoint|FileAttributes.System|FileAttributes.Hidden|FileAttributes.ReadOnly|FileAttributes.Offline))!=0||Blocked(d.FullName,safe))return null;
 foreach(var entry in d.EnumerateFileSystemInfos()){
 ct.ThrowIfCancellationRequested();
 if(rows.Count>=10000||Risk123(entry.FullName,safe)!=null||(entry.Attributes&(FileAttributes.ReparsePoint|FileAttributes.Hidden|FileAttributes.System|FileAttributes.Offline|FileAttributes.ReadOnly))!=0)return null;
 var file=entry as FileInfo;
 if(file==null)todo.Push((DirectoryInfo)entry);
 else{
 if(!manual&&!Regex.IsMatch(entry.Name,@"(?i)\.(exe|dll|msi|pdb|manifest|ico|cs|rs|ps1)$|^(readme|license|使用说明)(\.md|\.txt)?$")&&!Packaged712(path,entry.FullName))return null;
 if(Regex.IsMatch(entry.Name,@"(?i)\.(exe|msi)$")||(CI.Equals(entry.FullName,Path.Combine(path,"manifest.json"))&&Packaged712(path,entry.FullName)))binary=true;
 bytes+=file.Length;}
 rows.Add(entry.FullName+"|"+entry.LastWriteTimeUtc.Ticks+"|"+(file==null?-1:file.Length));
 }}
 rows.Sort(StringComparer.Ordinal);return (manual||binary)?String.Join("\n",rows):null;
 }
 static bool Locked123(Candidate x){return x.browse||x.kind=="重复文件"&&x.keep;}
 static bool Caution123(Candidate x){return !Locked123(x)&&Category74(x)==0;}
 static string Risk123(string p,List<string> safe){
 if(Blocked(p,safe))return "保护范围 · "+(safe.FirstOrDefault(r=>Under(p,r))??"工程或素材库");
 if(Project(p)||Regex.IsMatch(p,@"(?i)\.(sys|rpp.*|wproj|wwu|bnk|wem|partial|part|crdownload|tmp|download)$")||CI.Equals(Path.GetFileName(p),"OKFile.previous.zip"))return "工程、系统、备份或下载中的文件";
 return null;
 }
 static string Context123(string dir,Dictionary<string,string> memo=null){
 if(Reparse(dir))return "链接目录";
 for(var d=new DirectoryInfo(dir);d!=null&&d.Parent!=null;d=d.Parent){
 if(CI.Equals(d.FullName,DefaultDownloads()))break;
 string value;
 if(memo==null||!memo.TryGetValue(d.FullName,out value)){
 value=d.EnumerateFileSystemInfos().Any(e=>Project(e.FullName))?"所在目录或上级包含工程":null;
 if(memo!=null)memo[d.FullName]=value;}
 if(value!=null)return value;
 }
 return null;
 }
 static void Level123(Candidate x,List<string> safe,string context){
 string risk=Risk123(x.p,safe)??context;
 if(risk!=null){x.browse=true;x.keep=true;x.why=risk;return;}
 if(!x.browse||x.empty||x.kind!="保护文件")return;
 if(x.dup76){x.why="受保护格式的重复组 · 须保留原件";return;}
 x.soft123=true;x.why="音频、配置或插件 · 勾选后需复核";x.browse=false;
 }
 class Candidate{ public bool soft123; public Candidate(){}
 public bool manualFolder82,audio710,old76,zip76,dup76;public string snapshot74;public int retain74;public string p,group="",kind="",why="",refPath="",sha="";public long size;public DateTime time;public Version ver;public bool doc,empty,keep,browse;
 public Candidate(FileSystemInfo f){p=f.FullName;time=f.LastWriteTimeUtc;empty=f is DirectoryInfo;size=empty?0:((FileInfo)f).Length;}
 public bool Same(){try{if(empty)return Directory.Exists(p)&&!Directory.EnumerateFileSystemEntries(p).Any()&&Directory.GetLastWriteTimeUtc(p)==time;
 var f=new FileInfo(p);return f.Exists&&f.Length==size&&f.LastWriteTimeUtc==time&&SafeNode(f);}catch{return false;}}
 }
 // Detection is broader than recycling eligibility. Extra matches are for review only.
 static IEnumerable<Candidate> ReviewDirs92(IEnumerable<DirectoryInfo> dirs,int retain,List<string> safe){
 var matches=new List<Candidate>();
 foreach(var d in dirs){
 if((d.Attributes&(FileAttributes.ReparsePoint|FileAttributes.Hidden|FileAttributes.System|FileAttributes.Offline))!=0)continue;
 Version v;string group=Software(d.Name+".zip",out v);
 if(group==""){
 var m=Regex.Match(d.Name,@"(?i)^(.+?)[ _.-]*(?:v(?:er)?|版本)[ _.-]?(\d{1,6}(?:\.\d{1,6}){0,3})([-_ ].*?)?(?: \(\d+\))?$");
 if(!m.Success||!Regex.IsMatch(m.Groups[1].Value,@"\p{L}"))continue;
 var n=m.Groups[2].Value;
 if(!Version.TryParse(n+(n.Contains(".")?"":".0"),out v))continue;
 group="explicit:"+m.Groups[1].Value+"|"+m.Groups[3].Value;
 }
 matches.Add(new Candidate(d){group="dir92:"+group,ver=FolderVersion131(d,v),browse=true,keep=true,old76=true,kind="旧版文件夹 · 复核"});
 }
 foreach(var g in matches.GroupBy(x=>x.group,CI)){
 var newest=g.OrderByDescending(x=>x.ver).First();
 var saved=g.Select(x=>x.ver).Distinct().OrderByDescending(x=>x).Take(retain).ToList();
 foreach(var x in g.Where(z=>z.ver<newest.ver)){
 x.refPath=newest.p;
 if(!Project(x.p)&&!safe.Any(root=>Under(root,x.p))&&!Blocked(x.p,safe)){
 x.browse=false;x.manualFolder82=true;}
 Version named131;Software(Path.GetFileName(newest.p)+".zip",out named131);x.why="v"+x.ver+" → v"+newest.ver+(named131!=null&&named131!=newest.ver?"（主程序实际版本，目录名 v"+named131+"）":"")+(saved.Contains(x.ver)?" · 保留策略内":" · 非确认软件目录")+(x.browse?" · 仅浏览":" · 手动整夹复核");
 yield return x;
 }}
 }
 static string Software(string p,out Version ver){
 ver=null;var ext=Path.GetExtension(p).ToLowerInvariant();
 if(!Package(p))return "";
 string stem=Regex.Replace(Path.GetFileNameWithoutExtension(p),@"\s*\(\d+\)$","");
 var m=Regex.Match(stem,@"(?i)(?:[ _.-]+(?:v(?:er)?|版本)?[ _-]*|(?:v(?:er)?|版本)[ _-]*)(?<v>\d{1,6}(?:\.\d{1,6}){1,3})(?![\d.])");
 if(!m.Success)m=Regex.Match(stem,@"(?i)[ _.-]*(?:v(?:er)?|版本)[ _-]*(?<v>\d{1,6})(?=$|[ _-])");
 if(!m.Success||m.Index<1)return "";
 string digits=m.Groups["v"].Value;
 if(!Version.TryParse(digits+(digits.Contains(".")?"":".0"),out ver))return "";
 var name=stem.Substring(0,m.Index);if(!Regex.IsMatch(name,@"[\p{L}]"))return "";
 string tail=stem.Substring(m.Index+m.Length).ToLowerInvariant();
 tail=Regex.Replace(tail,@"(?<![a-z0-9])(win32|win64|windows|win|macos|osx|darwin|mac|source|src|installer|setup|portable|x86_64|amd64|x64|aarch64|arm64)(?![a-z0-9])",h=>{var z=h.Value;switch(z){case "windows":return "win";case "win64":return "win-x64";case "macos":case "darwin":case "osx":return "mac";case "src":return "source";case "installer":return "setup";case "x86_64":case "amd64":return "x64";case "aarch64":return "arm64";default:return z;}});
 return name+" "+Regex.Replace(tail,@"[\s._-]+","-").Trim('-')+ext;}
 void NotifyVersion(string p,List<string> files){
 if(!remind)return;Version v;var key=Software(p,out v);if(key=="")return;
 var items=new List<Version>();foreach(var f in files){Version x;if(CI.Equals(key,Software(f,out x)))items.Add(x);}
 int n=items.Distinct().Count()-retain;if(n>0)Toast(key+"   ·   可复查 "+n+" 个旧版本，保留 "+retain+" 版","版本清理提醒");}
 static bool OfficeDoc(string p){return Regex.IsMatch(p,@"\.(docx?|xlsx?|pptx?|pdf|txt|md|rtf|csv|odt)$",RegexOptions.IgnoreCase);}
 static string DocKey(string p){return Path.Combine(Path.GetDirectoryName(p),Regex.Replace(Path.GetFileNameWithoutExtension(p),@"(?i)(?:[\s_.-]*(?:v\d+(?:\.\d+)*|副本\d*|最终(?:确认)?版\d*|修改版\d*|确认版\d*|\(\d+\)|（\d+）))+$","",RegexOptions.None,TimeSpan.FromMilliseconds(150))+Path.GetExtension(p));}
 static bool Media(string p){return Regex.IsMatch(p,@"\.(wav|wave|wem|aiff?|au|flac|mp3|m4a|ogg|opus|wma|caf|bwf|mid|rpp.*|wwu|wproj|bnk|dll|vst3|lnk|sys|ini|cs|cpp|py|js|bat|ps1|db|config|xml|json)$",RegexOptions.IgnoreCase);}
 static bool BlockDir(string p){return Regex.IsMatch(p,@"(?i)(^|\\)(\.git|\.svn|\.p4config|perforce|p4|p4root|wwise|reaper|sound ?library|sfx|sound effects|音效库|素材库|OKFile_文档归档|\.OKZip-[^\\]*|\$Recycle.Bin|System Volume Information)(\\|$)");}
 static bool Loose(string p){return Regex.IsMatch(p,@"(?i)\.rpp(?:-bak)?$");}
 static bool Package(string p){return Regex.IsMatch(p,@"(?i)\.(zip|7z|rar|msi|msix|msixbundle|appx|appxbundle|exe|dmg|pkg|apk|deb|rpm|appimage|cab|tgz)$");}
 static bool Project(string p){return Regex.IsMatch(p,@"(?i)(\.rpp(?:-bak)?|\.wproj|\.uproject|\.p4config|\.p4ignore|\\\.git|\\ProjectSettings)$");}
 List<string> Exclusions(){
 var result=new List<string>(lockedPaths){home,install,Environment.SystemDirectory,Environment.GetFolderPath(Environment.SpecialFolder.Windows),Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles),Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86)};
 
 string p4=Environment.GetEnvironmentVariable("P4ROOT");if(!String.IsNullOrWhiteSpace(p4)&&Path.IsPathRooted(p4))result.Add(p4);
 var downloadPath=DefaultDownloads();foreach(var pr in Process.GetProcesses()){using(pr)try{var p=pr.MainModule.FileName;var d=Path.GetDirectoryName(p);if(!CI.Equals(d,downloadPath)&&!CI.Equals(d,Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory)))result.Add(d);else result.Add(p);}catch{}}
 return result.Where(s=>!String.IsNullOrWhiteSpace(s)).Distinct(CI).ToList();}
 static bool Reparse(string p){for(var d=new DirectoryInfo(p);d!=null;d=d.Parent)if((d.Attributes&FileAttributes.ReparsePoint)!=0)return true;return false;}
 static bool Blocked(string p,List<string> safe){return BlockDir(p)||safe.Any(root=>Under(p,root));}
 sealed class Cache78{
 readonly Dictionary<string,string> previous=new Dictionary<string,string>();
 readonly Dictionary<string,string> current=new Dictionary<string,string>();
 readonly string file;
 public bool warm;public int reused,read;
 static string Key(string input){using(var h=SHA256.Create())return BitConverter.ToString(h.ComputeHash(System.Text.Encoding.UTF8.GetBytes(input))).Replace("-","");}
 public Cache78(string root,bool force){
 file=Path.Combine(home,"scan78",Key(Path.GetFullPath(root).TrimEnd('\\').ToUpperInvariant())+".txt");
 if(force)return;
 try{using(var stream=File.OpenText(file)){
 if(stream.ReadLine()!="OKFile78")return;
 string line;
 while((line=stream.ReadLine())!=null){
 if(line=="end"){warm=true;return;}
 if(line.Length!=108||Convert.FromBase64String(line.Substring(64)).Length!=32)break;
 previous[line.Substring(0,64)]=line.Substring(64);
 }}}catch(IOException){}catch(UnauthorizedAccessException){}catch(FormatException){}
 previous.Clear();}
 public static string Stamp(string p){var f=new FileInfo(p);return p+"|"+f.Length+"|"+f.LastWriteTimeUtc.Ticks+"|"+f.CreationTimeUtc.Ticks;}
 public string Hash(string p,System.Threading.CancellationToken token){
 string stamp=Stamp(p),key=Key("file|"+stamp),value;
 if(previous.TryGetValue(key,out value))reused++;
 else{value=Checksum(p,token);read++;if(Stamp(p)!=stamp)throw new IOException("文件正在变化");}
 current[key]=value;return value;}
 public bool ZipHit(string pair){
 string key=Key("zip|"+pair),value;
 if(!previous.TryGetValue(key,out value))return false;
 current[key]=value;reused++;return true;}
 public void ZipDone(string pair){current[Key("zip|"+pair)]=Convert.ToBase64String(new byte[32]);read++;}
 public bool Save(){
 string tmp=file+Guid.NewGuid().ToString("N");
 try{Directory.CreateDirectory(Path.GetDirectoryName(file));
 using(var w=new StreamWriter(tmp)){w.WriteLine("OKFile78");foreach(var pair in current)w.WriteLine(pair.Key+pair.Value);w.WriteLine("end");}
 if(File.Exists(file))File.Replace(tmp,file,null);else File.Move(tmp,file);return true;
 }catch(IOException){return false;}catch(UnauthorizedAccessException){return false;}finally{try{File.Delete(tmp);}catch{}}}
 }
 // One prompt only. Record identity and NTFS change time while full verification holds read handles.
 sealed class ZipProof82 {
 [StructLayout(LayoutKind.Sequential)] struct Basic { public long created,access,write,change;public uint attrs; }
 [StructLayout(LayoutKind.Sequential)] struct Identity { public uint attrs,c1,c2,a1,a2,w1,w2,volume,hi,lo,links,idHi,idLo; }
 [DllImport("kernel32.dll")] static extern bool GetFileInformationByHandleEx(Microsoft.Win32.SafeHandles.SafeFileHandle h,int id,out Basic b,uint length);
 [DllImport("kernel32.dll")] static extern bool GetFileInformationByHandle(Microsoft.Win32.SafeHandles.SafeFileHandle h,out Identity i);
 readonly Dictionary<string,string> stamps=new Dictionary<string,string>(CI);
 bool usable=true;public bool complete,fast;
 static string Stamp(FileStream stream){
 Basic b;Identity i;var h=stream.SafeFileHandle;
 if(!GetFileInformationByHandleEx(h,0,out b,(uint)Marshal.SizeOf(typeof(Basic)))||b.change<=0||
 !GetFileInformationByHandle(h,out i)||(i.idHi==0&&i.idLo==0))return null;
 return String.Join("|",i.volume,i.idHi,i.idLo,b.created,b.write,b.change,b.attrs,i.hi,i.lo);
 }
 public void Record(FileStream stream){
 if(!usable)return;
 try{
 if(stamps.Count==0){
 var drive=new DriveInfo(Path.GetPathRoot(stream.Name));
 if(drive.DriveType!=DriveType.Fixed||drive.DriveFormat!="NTFS"){usable=false;return;}
 }
 var stamp=Stamp(stream);if(stamp==null)usable=false;else stamps.Add(stream.Name,stamp);
 }catch(Exception){usable=false;}
 }
 public bool Matches(string zip,List<string> safe){
 if(!usable||!complete||stamps.Count<2||!stamps.ContainsKey(Path.GetFullPath(zip)))return false;
 try{
 foreach(var pair in stamps){
 var f=new FileInfo(pair.Key);
 if(!f.Exists||!SafeNode(f)||Blocked(f.FullName,safe)||Reparse(f.DirectoryName))return false;
 using(var read=f.OpenRead())if(Stamp(read)!=pair.Value)return false;
 }
 return true;
 }catch(Exception){return false;}
 }
 }
 static bool Verified(string zip,List<string> safe,System.Threading.CancellationToken token=default(System.Threading.CancellationToken),Cache78 cache=null,ZipProof82 proof=null){
 try{
 var directory=Path.Combine(Path.GetDirectoryName(zip),Path.GetFileNameWithoutExtension(zip));
 if(!Directory.Exists(directory)||Blocked(directory,safe)||Reparse(directory))return false;
 using(var input82=File.OpenRead(zip))using(var arc=new ZipArchive(input82,ZipArchiveMode.Read)){if(proof!=null)proof.Record(input82);
 var entries=arc.Entries.Where(e=>e.Name!=""&&!e.FullName.EndsWith("\\")).ToList();if(entries.Count==0||entries.Count>10000)return false;
 string prefix=Path.GetFileName(directory)+"\\";
 bool strip=entries.All(e=>e.FullName.Replace('/','\\').StartsWith(prefix,StringComparison.OrdinalIgnoreCase));
 var known=new HashSet<string>(CI);long total=0;string zipStamp=cache==null?"":Cache78.Stamp(zip);
 foreach(var entry in entries){
 var name=entry.FullName.Replace('/','\\');if(strip)name=name.Substring(prefix.Length);
 string dest=SafePath(directory,name);var f=new FileInfo(dest);
 if(!known.Add(dest)||!f.Exists||f.Length!=entry.Length||entry.Length>4294967296L-total||!SafeNode(f)||Reparse(f.DirectoryName)||Blocked(dest,safe))return false;
 total+=entry.Length;token.ThrowIfCancellationRequested();string pair=cache==null?"":zipStamp+"|"+Cache78.Stamp(dest);if(cache!=null&&cache.ZipHit(pair))continue;
 using(var left=entry.Open())using(var right=f.OpenRead()){if(proof!=null)proof.Record(right);
 var x=new byte[65536];var y=new byte[65536];long rem=entry.Length;
 while(rem>0){token.ThrowIfCancellationRequested();int n=left.Read(x,0,(int)Math.Min(rem,x.Length));if(n==0||right.Read(y,0,n)!=n)return false;
 for(int j=0;j<n;j++)if(x[j]!=y[j])return false;rem-=n;}if(left.ReadByte()!=-1)return false;}if(cache!=null){if(pair!=Cache78.Stamp(zip)+"|"+Cache78.Stamp(dest))return false;cache.ZipDone(pair);}
 }return true;}}
 catch(OperationCanceledException){throw;}catch{return false;}}
 volatile string cleanStep="";
 static readonly System.Threading.SemaphoreSlim slots100=new System.Threading.SemaphoreSlim(2);
 [ThreadStatic] static long next100;
 [ThreadStatic] static bool audio100;
 static string Checksum(string path,System.Threading.CancellationToken token){
 slots100.Wait(token);
 try{
 if(DateTime.UtcNow.Ticks>=next100){next100=DateTime.UtcNow.AddSeconds(5).Ticks;try{audio100=Running715()!=0;}catch{audio100=true;}}
 return Digest100(path,token);
 }finally{slots100.Release();}
 }
 static string Digest100(string path,System.Threading.CancellationToken token){
 using(var s=File.OpenRead(path))using(var sha=SHA256.Create()){var buf=new byte[131072];int n;
 while((n=s.Read(buf,0,buf.Length))>0){token.ThrowIfCancellationRequested();if(audio100&&s.Position%4194304==0)System.Threading.Thread.Sleep(6);sha.TransformBlock(buf,0,n,buf,0);}sha.TransformFinalBlock(buf,0,0);return Convert.ToBase64String(sha.Hash);}}
 class Report{public List<Folder62> folders62=new List<Folder62>();public List<Candidate> files=new List<Candidate>();public int skips,examined,subdirs;public List<string> reasons=new List<string>();public void Skip(string p,string why){skips++;if(reasons.Count<2000)reasons.Add(why+"    "+p);}}
 Report Analyze(string folder,bool recurse,int count,List<string> safe,System.Threading.CancellationToken token,bool verify=true,Cache78 cache=null){
 var reviewedDirs92=new HashSet<string>(CI);var r=new Report();var dirs=new Stack<string>();dirs.Push(folder);var allFiles=new List<Candidate>();
 if(CI.Equals(Path.GetPathRoot(folder),folder)||Blocked(folder,safe)||Reparse(folder))throw new IOException("请选择未受保护的普通文件夹，不能选择盘符根目录或链接。");
 for(var ancestor=new DirectoryInfo(folder).Parent;ancestor!=null&&ancestor.Parent!=null;ancestor=ancestor.Parent)if(ancestor.EnumerateFileSystemInfos().Any(z=>Project(z.FullName)))throw new IOException("上级目录包含工程标记，已保护。");
 while(dirs.Count>0){
 token.ThrowIfCancellationRequested();var d=dirs.Pop();
 try{
 cleanStep="枚举目录   ·   已检查 "+r.examined+" 个文件    "+d;if(Blocked(d,safe)){r.Skip(d,"保护目录");continue;}
 var children=new List<FileSystemInfo>();bool mixed=false;string marker=null;
 foreach(var child in new DirectoryInfo(d).EnumerateFileSystemInfos()){token.ThrowIfCancellationRequested();children.Add(child);if(children.Count%200==0)cleanStep="正在读取目录   "+children.Count+" 项   "+d;
 if(Project(child.FullName)){if(Loose(child.FullName)&&CI.Equals(d,folder))mixed=true;else{marker=child.FullName;break;}}}
 if(marker!=null){r.Skip(marker,"工程目录保护");continue;}
 var versionPaths=new HashSet<string>(CI);var review79=new Dictionary<string,Folder62>(CI);
 {var group62=Folders62(children.OfType<DirectoryInfo>(),count,safe);r.folders62.AddRange(group62);foreach(var row62 in group62){versionPaths.Add(row62.path);if(row62.older79)review79[row62.path]=row62;}}
 var reviewOnly92=new HashSet<string>(CI);
 foreach(var older in ReviewDirs92(children.OfType<DirectoryInfo>(),count,safe)){
 if(review79.ContainsKey(older.p))continue;
 if(mixed){older.why=older.why.Replace(" · 手动整夹复核","");older.browse=true;older.manualFolder82=false;older.why+=" · 同目录有 REAPER 工程，仅查看";}reviewOnly92.Add(older.p);reviewedDirs92.Add(older.p);r.files.Add(older);
 }
 if(children.Count==0&&d!=folder){if(reviewedDirs92.Contains(d))continue;r.files.Add(new Candidate(new DirectoryInfo(d)){kind="空文件夹",why="扫描时为空"});continue;}
 foreach(var f in children){token.ThrowIfCancellationRequested();if(!(f is DirectoryInfo))r.examined++;if(r.examined%200==0)cleanStep="分析名称   ·   已检查 "+r.examined+" 个文件";
 if(mixed&&!(f is DirectoryInfo)&&!Package(f.Name)&&!verify){r.Skip(f.FullName,"RPP 同级保护，仅分析软件版本目录和独立安装包、压缩包");continue;}
 if((f.Attributes&(FileAttributes.ReparsePoint|FileAttributes.Hidden|FileAttributes.System|FileAttributes.Offline))!=0||Blocked(f.FullName,safe)){r.Skip(f.FullName,"隐藏、系统、链接、离线或受保护");continue;}
 if(f is DirectoryInfo){ if(reviewOnly92.Contains(f.FullName)&&!versionPaths.Contains(f.FullName)){if(recurse)dirs.Push(f.FullName);continue;} if(versionPaths.Contains(f.FullName)){
 Folder62 v;review79.TryGetValue(f.FullName,out v);if(v!=null&&!v.old)continue;
 if(v!=null)try{long bytes;var stamp=Inspect74(f.FullName,safe,out bytes,token);
 if(stamp!=null){review79.Remove(f.FullName);var saved=r.folders62.First(z=>z.key==v.key&&z.v>v.v&&CI.Equals(Path.GetDirectoryName(z.path),d));
 r.files.Add(new Candidate(f){kind="旧版文件夹",old76=true,snapshot74=stamp,retain74=count,size=bytes,refPath=saved.path,why="v"+v.v+" → v"+saved.v+" · 请核对整夹"});}
 else {long manualBytes;
 if(!mixed&&Inspect74(f.FullName,safe,out manualBytes,token,true)!=null){
 review79.Remove(f.FullName);r.files.Add(new Candidate(f){kind="旧版文件夹 · 复核",keep=true,old76=true,manualFolder82=true,why="含其他数据 · 仅可手动整夹复核 v"+v.v});}
 else v.reason=mixed?"同目录有 REAPER 工程":"含保护路径、链接、特殊属性或超过一万项";}
 }catch(IOException){v.reason="目录不可用，刷新后重试";r.Skip(f.FullName,v.reason);}catch(UnauthorizedAccessException){v.reason="无权读取此目录";r.Skip(f.FullName,v.reason);}
 continue;}if(recurse)dirs.Push(f.FullName);else{r.subdirs++;r.Skip(f.FullName,"未勾选含子目录");}continue;}
 if((f.Attributes&FileAttributes.ReadOnly)!=0||(!verify&&Media(f.Name))||CI.Equals(f.Name,"OKFile.previous.zip")||Regex.IsMatch(f.Name,@"(?i)\.(partial|part|crdownload|tmp|download)$")){r.Skip(f.FullName,"受保护格式、只读、备份或下载中");continue;}
 try{var item=new Candidate(f);item.doc=OfficeDoc(item.p);item.audio710=Regex.IsMatch(f.Name,@"(?i)\.(wav|wave|aiff?|au|flac|mp3|m4a|ogg|opus|wma|caf|bwf)$")&&(!mixed||CI.Equals(folder,DefaultDownloads()));if(Media(f.Name)||mixed&&!Package(f.Name)&&!CI.Equals(folder,DefaultDownloads())){item.browse=true;item.keep=true;item.kind="保护文件";item.why="仅核对内容";allFiles.Add(item);continue;}
 if(item.doc)item.group=DocKey(item.p);else item.group=Software(item.p,out item.ver);
 allFiles.Add(item);}catch(Exception e){r.Skip(f.FullName,e.Message);}}
 foreach(var v79 in review79.Values){
 {
 r.files.Add(new Candidate{p=v79.path,empty=true,browse=true,keep=true,old76=true,kind="旧版文件夹 · 复核",refPath=r.folders62.First(z=>z.key==v79.key&&z.v>v79.v&&CI.Equals(Path.GetDirectoryName(z.path),d)).path,why="v"+v79.v+" · "+v79.reason+" · 仅查看"});}
 }
 }catch(IOException e){r.Skip(d,e.Message);}catch(UnauthorizedAccessException e){r.Skip(d,e.Message);}}
 foreach(var g in allFiles.Where(x=>!x.doc&&x.group!="").GroupBy(x=>x.group,CI)){
 token.ThrowIfCancellationRequested();var newest=g.OrderByDescending(y=>y.ver).First().p;var latest=g.Select(x=>x.ver).Distinct().OrderByDescending(x=>x).Take(count).ToList();
 foreach(var x in g){x.keep=latest.Contains(x.ver);x.old76=x.ver<latest.Max();x.kind="软件版本";x.why=x.keep?(x.old76?"保留策略内 · v":"建议保留 v")+x.ver:"旧版 v"+x.ver;x.refPath=newest;}}
 foreach(var g in allFiles.Where(x=>x.doc&&!x.browse).GroupBy(x=>x.group,CI).Where(g=>g.Count()>1)){
 var recent=g.OrderByDescending(x=>x.time).First();
 foreach(var x in g){x.keep=x==recent;x.kind="文档版本";x.why=x.keep?"最近修改，保留":"疑似历史版，仅归档";x.refPath=recent.p;}}
 if(verify)foreach(var same in allFiles.Where(x=>x.size>=0).GroupBy(x=>x.size).Where(g=>g.Count()>1)){
 foreach(var x in same){token.ThrowIfCancellationRequested();cleanStep="按内容查重   "+Path.GetFileName(x.p)+"    "+fmt(x.size);try{x.sha=cache==null?Checksum(x.p,token):cache.Hash(x.p,token);}catch(OperationCanceledException){throw;}catch(Exception e){r.Skip(x.p,e.Message);}}
 foreach(var group in same.Where(x=>x.sha!="").GroupBy(x=>x.sha).Where(g=>g.Count()>1)){
 foreach(var x in group)x.dup76=true;
 var normal=group.Where(x=>!x.browse||x.audio710).ToList();
 foreach(var x in group.Where(x=>x.browse&&!x.audio710))x.why+=" · 内容重复，仅查看";
 if(normal.Count<2)continue;
 var anchor=normal.OrderByDescending(x=>x.keep&&x.ver!=null)
 .ThenBy(x=>Regex.IsMatch(x.p,@"(?i)\\(?:Downloads|WXWork\\[^\\]+\\Cache)\\"))
 .ThenBy(x=>Regex.IsMatch(Path.GetFileNameWithoutExtension(x.p),@"(?:\(\d+\)|（\d+）|副本)$"))
 .ThenBy(x=>x.time).ThenBy(x=>x.p.Length).ThenBy(x=>x.p,CI).First();
 foreach(var x in normal){
 x.browse=false;x.doc=false;x.keep=x==anchor;x.kind="重复文件";x.refPath=anchor.p;
 x.why=x.keep?"保留原件 · 每组一份":x.old76?"旧版 · SHA-256 一致":x.audio710?"音频副本 · SHA-256 一致":"SHA-256 一致";
 }}}
 var memo123=new Dictionary<string,string>(CI);var contexts123=new Dictionary<string,string>(CI);
 foreach(var x in allFiles){
 token.ThrowIfCancellationRequested();
 if(verify&&x.p.EndsWith(".zip",StringComparison.OrdinalIgnoreCase))cleanStep="核对解压内容   "+Path.GetFileName(x.p);
 if(verify&&!x.browse&&x.p.EndsWith(".zip",StringComparison.OrdinalIgnoreCase)&&Verified(x.p,safe,token,cache)){
 x.zip76=true;if(x.kind!=""){x.why+=" · 解压一致";}else{ x.kind="已解压 ZIP";x.why="压缩包内文件逐字节一致";x.refPath=Path.Combine(Path.GetDirectoryName(x.p),Path.GetFileNameWithoutExtension(x.p));}}
 if(x.kind==""){x.kind="普通文件";x.keep=true;x.why="手动选择";}
 if(x.browse||x.keep){
 string dir=Path.GetDirectoryName(x.p),reason;
 if(!contexts123.TryGetValue(dir,out reason)){
 try{reason=Context123(dir,memo123);}catch{reason="无法核对工程路径";}
 contexts123[dir]=reason;}
 Level123(x,safe,reason);}
 r.files.Add(x);}
 return r;}


 sealed class Bin94:IDisposable{
 readonly System.Collections.Concurrent.BlockingCollection<Action> queue=new System.Collections.Concurrent.BlockingCollection<Action>();
 public Bin94(){
 var thread=new System.Threading.Thread(()=>{try{foreach(var job in queue.GetConsumingEnumerable())job();}finally{queue.Dispose();}});
 thread.SetApartmentState(System.Threading.ApartmentState.STA);thread.IsBackground=true;thread.Start();
 }
 public Task Run(Action action){
 var done=new TaskCompletionSource<bool>();
 queue.Add(()=>{try{action();done.SetResult(true);}catch(Exception ex){done.SetException(ex);}});
 return done.Task;}
 public void Dispose(){queue.CompleteAdding();}
 }
 static void Recycle(Candidate item,Func<bool> validate7=null){
 if(new DriveInfo(Path.GetPathRoot(item.p)).DriveType!=DriveType.Fixed)throw new IOException("仅允许本地固定磁盘");
 var op=(ICleanOp)Activator.CreateInstance(Type.GetTypeFromCLSID(new Guid("3AD05575-8857-4850-9277-11B85BDB8E09")));
 IntPtr ptr=IntPtr.Zero;
 try{
 Guid id=new Guid("43826d1e-e718-42ee-bc55-a1e261c37bfe");CreateShell(item.p,IntPtr.Zero,ref id,out ptr);
 var guard=new CleanGuard();guard.Valid=validate7??new Func<bool>(item.Same);op.Flags(0x80000|0x40|0x400|0x4|0x00100000);
 op.DeleteItem(ptr,guard);op.PerformOperations();bool aborted;op.GetAnyOperationsAborted(out aborted);
 if(aborted||!guard.checkedBin||File.Exists(item.p)||Directory.Exists(item.p))throw new IOException("系统未确认可回收，已停止");}
 finally{if(ptr!=IntPtr.Zero)Marshal.Release(ptr);Marshal.FinalReleaseComObject(op);}}
 [DllImport("shell32.dll",EntryPoint="SHCreateItemFromParsingName",ExactSpelling=true,CharSet=CharSet.Unicode,PreserveSig=false)]
 static extern void CreateShell(string p,IntPtr context,ref Guid id,out IntPtr result);
 static void ValidateItem(Candidate x,List<string> safe,ZipProof82 proof=null,bool confirm=false,System.Threading.CancellationToken ct=default(System.Threading.CancellationToken)){
 string parent=Path.GetDirectoryName(x.p);
 if(Locked123(x)||Risk123(x.p,safe)!=null||x.manualFolder82&&x.snapshot74==null)throw new IOException("受保护或未完成复核");
 if((x.keep||x.manualFolder82||x.soft123)&&Context123(parent)!=null)throw new IOException("工程目录受保护");
  if(x.snapshot74!=null){
 long bytes;
 if(x.manualFolder82){if(Reparse(parent)||Inspect74(x.p,safe,out bytes,ct,true)!=x.snapshot74)throw new IOException("文件夹内容或保护状态变化，请重新预览");return;}
 if(Reparse(parent)||!Directory.Exists(x.refPath)||!Folders62(new DirectoryInfo(parent).EnumerateDirectories(),x.retain74,safe).Any(z=>z.old&&CI.Equals(z.path,x.p))||Inspect74(x.p,safe,out bytes,ct)!=x.snapshot74)throw new IOException("旧版文件夹内容或保护状态变化，请重新扫描");
 return;}
 if(!x.Same()||Blocked(x.p,safe)||Reparse(parent)||Directory.EnumerateFileSystemEntries(parent).Any(p=>Project(p)&&(!Loose(p)||!Package(x.p)&&!CI.Equals(parent,DefaultDownloads())))||(File.GetAttributes(x.p)&(FileAttributes.ReadOnly|FileAttributes.Hidden|FileAttributes.ReparsePoint|FileAttributes.System))!=0)throw new IOException("文件已变更或已受保护，请重新扫描");
 
 if(x.kind=="重复文件"&&(String.IsNullOrEmpty(x.sha)||String.IsNullOrEmpty(x.refPath)||CI.Equals(x.p,x.refPath)||Checksum(x.p,ct)!=x.sha||Checksum(x.refPath,ct)!=x.sha))throw new IOException("副本已变更");
 if(x.zip76||x.kind=="已解压 ZIP"){
 if(confirm&&proof!=null&&proof.Matches(x.p,safe)){proof.fast=true;return;}
 if(!Verified(x.p,safe,ct,proof:confirm?null:proof))throw new IOException("解压目录已变化");
 if(!confirm&&proof!=null)proof.complete=true;
 }
 if((x.kind=="软件版本"||x.doc)&&!File.Exists(x.refPath))throw new IOException("保留项已不存在");}
 static string ArchiveDoc(Candidate x){
 string dir=Path.Combine(Path.GetDirectoryName(x.p),"OKFile_文档归档");
 Directory.CreateDirectory(dir);if(Reparse(dir))throw new IOException("禁止链接目录");
 string dest=Path.Combine(dir,Path.GetFileName(x.p));File.Move(x.p,dest);return dest;}


 static List<Candidate> Browse72(string folder,Report report,List<string> safe,System.Threading.CancellationToken ct){
 var context123=Context123(folder);
 var dirs=new List<Candidate>();var known=new Dictionary<string,string>(CI);
 if(report!=null)foreach(var x in report.folders62)known[x.path]=x.reason;
 foreach(var d in new DirectoryInfo(folder).EnumerateDirectories()){
 ct.ThrowIfCancellationRequested();if((d.Attributes&(FileAttributes.Hidden|FileAttributes.System|FileAttributes.ReparsePoint))!=0)continue;
 string why;bool version=known.TryGetValue(d.FullName,out why);if(!version)why=Blocked(d.FullName,safe)?"受保护 · 仅浏览":"双击进入文件夹";
 bool manual=context123==null&&!version&&!safe.Any(z=>Under(z,d.FullName))&&!Blocked(d.FullName,safe)&&!Project(d.FullName)&&(d.Attributes&(FileAttributes.ReadOnly|FileAttributes.Offline))==0;
 dirs.Add(new Candidate(d){browse=!manual,manualFolder82=manual,keep=true,kind=version?"已解压目录":"文件夹",why=manual?"双击进入 · 可手动勾选":version?why:context123??"保护路径、工程、只读或离线"});}
 if(report!=null){var empty=report.files.Where(x=>x.empty).ToDictionary(x=>x.p,CI);for(int i=0;i<dirs.Count;i++){Candidate a;if(empty.TryGetValue(dirs[i].p,out a))dirs[i]=a;}}
 var seen76=new HashSet<string>(CI);
 if(report!=null)foreach(var x in report.files)seen76.Add(x.p);
 foreach(var file in new DirectoryInfo(folder).EnumerateFiles()){
 ct.ThrowIfCancellationRequested();
 try{if(!seen76.Contains(file.FullName)&&(file.Attributes&(FileAttributes.Hidden|FileAttributes.System|FileAttributes.ReparsePoint))==0)
 {
 var reason=Risk123(file.FullName,safe)??context123;
 if((file.Attributes&(FileAttributes.ReadOnly|FileAttributes.Offline))!=0)reason="只读或离线文件";
 if(report!=null&&reason==null)reason="已跳过，详见跳过明细";
 dirs.Add(new Candidate(file){browse=reason!=null,keep=true,soft123=true,kind="文件",why=reason??"未查重 · 手动复核"});}}
 catch(IOException){}catch(UnauthorizedAccessException){}
 }
 return dirs.OrderByDescending(x=>x.empty).ThenBy(x=>x.p,CI).ToList();}
 sealed class Scroll75:IMessageFilter{
 readonly Form owner;readonly ListView rows;
 public Scroll75(Form f,ListView v){owner=f;rows=v;}
 [DllImport("user32.dll")] static extern IntPtr SendMessage(IntPtr hwnd,int msg,IntPtr w,IntPtr l);
 public bool PreFilterMessage(ref Message m){
 if(m.Msg!=0x20A||Form.ActiveForm!=owner||!owner.Enabled||!rows.Enabled||!rows.IsHandleCreated||rows.ContextMenuStrip!=null&&rows.ContextMenuStrip.Visible)return false;
 var pt=Cursor.Position;
 if(!owner.RectangleToScreen(owner.ClientRectangle).Contains(pt))return false;
 if(owner.VerticalScroll.Visible&&!rows.RectangleToScreen(rows.ClientRectangle).Contains(pt))return false;
 if(m.HWnd==rows.Handle)return false;
 SendMessage(rows.Handle,m.Msg,m.WParam,m.LParam);return true;
 }}
 sealed class Swap125{
 public Candidate folder,original,alternate;public List<Candidate> choices;
 }
 static List<Swap125> Plan125(List<Candidate> rows,List<Candidate> chosen,HashSet<Candidate> picked){
 var exclude=new HashSet<string>(chosen.Concat(picked).Select(x=>x.p),CI);
 var folders=chosen.Where(x=>x.empty).ToDictionary(x=>x.p,CI);
 var outside=new HashSet<string>(chosen.Concat(picked).Where(x=>x.empty).Select(x=>x.p.TrimEnd((char)92)),CI);
 var swaps=new List<Swap125>();
 if(folders.Count==0)return swaps;
 foreach(var group in rows.Where(x=>x.kind=="重复文件"&&x.sha!="").GroupBy(x=>x.sha)){
 var original=group.FirstOrDefault(x=>x.keep);if(original==null)continue;
 Candidate folder=null;
 for(string dir=Path.GetDirectoryName(original.p);!String.IsNullOrEmpty(dir);dir=Path.GetDirectoryName(dir))if(folders.TryGetValue(dir,out folder))break;
 if(folder==null)continue;
 var options=group.Where(x=>!x.keep&&!x.browse&&!exclude.Contains(x.p)&&!Inside126(x.p,outside)).OrderBy(x=>x.p.Length).ThenBy(x=>x.p,CI).ToList();
 if(options.Count==0)throw new IOException("没有未勾选的目录外副本，请取消勾选一份副本再试。原件："+original.p);
 swaps.Add(new Swap125{folder=folder,original=original,alternate=options[0],choices=options});
 }
 return swaps;
 }
 bool Choose125(Form owner,List<Swap125> plan){
 using(var d=Window6("整夹回收 · 选择保留副本",810,430)){
 var top=new Label{Dock=DockStyle.Top,Height=Px(58),Padding=new Padding(10),Text="所选目录包含 "+plan.Count+" 份保留原件。逐行核对目录外的替代副本，回收前再次验证内容。\r\n取消不会修改任何文件或保留设置。"};
 var grid=new ListView{Dock=DockStyle.Fill,View=View.Details,FullRowSelect=true,MultiSelect=false,HideSelection=false,ShowItemToolTips=true};
 grid.Columns.Add("随目录回收的原件",Px(360));grid.Columns.Add("改为保留的副本",Px(410));
 foreach(var x in plan)grid.Items.Add(new ListViewItem(new[]{x.original.p,x.alternate.p}));
 var foot=new Panel{Dock=DockStyle.Bottom,Height=Px(159)};
 var paths=new TextBox{ReadOnly=true,Multiline=true,ScrollBars=ScrollBars.Vertical,Dock=DockStyle.Top,Height=Px(72)};
 var box=new ComboBox{DropDownStyle=ComboBoxStyle.DropDownList,Dock=DockStyle.Top,DropDownWidth=Px(800)};
 var bar=new FlowLayoutPanel{Dock=DockStyle.Bottom,Height=Px(49),FlowDirection=FlowDirection.RightToLeft};
 var no=B6(bar,"取消",()=>d.DialogResult=DialogResult.Cancel);d.CancelButton=no;
 B6(bar,"确认副本，继续预览",()=>d.DialogResult=DialogResult.OK);
 int idx=-1;
 box.SelectedIndexChanged+=(o,e)=>{if(idx<0||box.SelectedIndex<0)return;var x=plan[idx];x.alternate=x.choices[box.SelectedIndex];grid.Items[idx].SubItems[1].Text=x.alternate.p;paths.Text="回收  "+x.original.p+"\r\n保留  "+x.alternate.p;};
 grid.SelectedIndexChanged+=(o,e)=>{if(grid.SelectedIndices.Count==0)return;idx=grid.SelectedIndices[0];var x=plan[idx];box.Items.Clear();box.Items.AddRange(x.choices.Select(z=>z.p).ToArray());box.SelectedIndex=x.choices.IndexOf(x.alternate);};
 foot.Controls.Add(box);foot.Controls.Add(paths);foot.Controls.Add(bar);d.Controls.Add(grid);d.Controls.Add(top);d.Controls.Add(foot);
 d.Shown+=(o,e)=>{grid.Items[0].Selected=true;grid.Items[0].Focused=true;};
 return d.ShowDialog(owner)==DialogResult.OK;
 }}
 static void Check125(IEnumerable<Swap125> plan,System.Threading.CancellationToken ct){
 foreach(var x in plan)foreach(var file in new[]{x.original,x.alternate}){
 ct.ThrowIfCancellationRequested();
 if(!file.Same()||Reparse(Path.GetDirectoryName(file.p))||Checksum(file.p,ct)!=x.original.sha||!file.Same())throw new IOException("原件或副本已变动，停止回收："+file.p);
 }}
 static void Apply125(List<Candidate> rows,HashSet<Candidate> picked,IEnumerable<Swap125> plan,List<Candidate> completed){
 var promoted=plan.Where(x=>completed.Contains(x.folder)).ToDictionary(x=>x.original.sha,x=>x.alternate);
 foreach(var x in rows.Where(r=>r.kind=="重复文件")){
 Candidate keep;if(!promoted.TryGetValue(x.sha,out keep))continue;
 x.keep=x==keep;x.refPath=keep.p;if(x.keep){picked.Remove(x);x.why="已更换保留副本";}}
 }
 [DllImport("shell32.dll",CharSet=CharSet.Unicode,ExactSpelling=true)]
 static extern bool SHObjectProperties(IntPtr owner,uint type,string name,string page);
 static string Reason135(Candidate x){
 if(!Locked123(x))return x.why;
 if(x.kind=="重复文件"&&x.keep)return "每组保留一份 · 右键对比副本可更换原件";
 if(x.kind=="版本不符")return x.why+" · 请核对程序实际版本";
 if(x.empty&&x.old76)return x.why+" · 双击进入核对内容，不能整夹回收";
 return x.why+" · 仅可查看或定位";
 }
 static string Detail134(Candidate x){
 string text=Path.GetFileName(x.p)+"\r\n"+x.p+"\r\n\r\n分类    "+x.kind+"\r\n状态    "+(Locked123(x)?"受保护":Caution123(x)?"谨慎清理":"可清理")+"\r\n依据    "+Reason135(x);
 if(!String.IsNullOrEmpty(x.refPath)&&!CI.Equals(x.refPath,x.p))text+="\r\n保留项 / 对应目录    "+x.refPath;
 try{
 FileSystemInfo file=x.empty?(FileSystemInfo)new DirectoryInfo(x.p):new FileInfo(x.p);
 if(!file.Exists)return text+"\r\n\r\n原路径不可用，请刷新。";
 text+="\r\n\r\n类型    "+(x.empty?"文件夹":file.Extension)+"\r\n大小    "+(x.empty?(x.snapshot74==null?"请查看 Windows 属性":fmt(x.size)+"（扫描时）"):fmt(((FileInfo)file).Length))+
 "\r\n创建    "+file.CreationTime.ToString("yyyy-MM-dd HH:mm:ss")+"\r\n修改    "+file.LastWriteTime.ToString("yyyy-MM-dd HH:mm:ss");
 if(!String.IsNullOrEmpty(x.sha))text+="\r\n\r\n扫描时 SHA-256    "+x.sha;
 if(!x.empty&&(file.LastWriteTimeUtc!=x.time||((FileInfo)file).Length!=x.size))text+="\r\n文件已变动，请刷新后再核对。";
 }catch(Exception e){text+="\r\n"+e.Message;}
 return text;
 }
 string testFolder;int testPage;
 void Cleanup(){CleanupAt(DefaultDownloads());}
 void CleanupAt(string start72){
 if(busy||refreshing){MessageBox.Show("索引或文件任务正在进行，请稍后再打开电脑清理。");return;}
 {var f=new Form{Icon=Icon,Text="电脑清理   ·   OKFile",Font=Font,BackColor=BackColor,ClientSize=new Size(Px(1030),Px(642)),StartPosition=FormStartPosition.CenterParent,AutoScroll=true};
 Action<Control,int,int,int,int> add=(ctrl,x,y,w,h)=>Put(f,ctrl,Px(x),Px(y),Px(w),Px(h));
 Func<string,int,int,int,Button> btn=(text,x,y,w)=>{var b=new Button{Text=text,BackColor=Color.White,FlatStyle=FlatStyle.Flat};b.FlatAppearance.BorderSize=0;add(b,x,y,w,36);return b;};
 var path=new TextBox{ReadOnly=true,Text=start72};add(path,18,19,505,30);
 var pick=btn("选择目录",535,14,108);var protect=btn("保护目录",654,14,108);
 var refresh133=btn("刷新",770,14,75);refresh133.Name="cleanupRefresh";var scan=btn("扫描分析",849,14,93);scan.BackColor=Color.FromArgb(230,212,216);var cancelScan=btn("停止",948,14,59);
 var nested=new Label{Text="含子目录",TextAlign=ContentAlignment.MiddleLeft};add(nested,18,67,105,30);
 add(new Label{Text="保留最新版本数"},143,72,131,28);var num=new NumericUpDown{Minimum=1,Maximum=99,Value=retain};add(num,278,66,65,32);
 var alert=new CheckBox{Text="旧版安装包和解压目录提醒",Checked=remind};add(alert,369,66,255,31);
 var save=btn("保存策略",636,62,120);
 var info=new Label{Text="建议保留项可手动勾选。Delete 和右键只预览选中行，文档仅归档。请先将工程及素材库加入保护目录。"};add(info,18,112,545,41);var refs79=new CheckBox{Text="显示受保护项"};add(refs79,571,111,156,32);
 var only72=new CheckBox{Text="只看文件夹"};add(only72,734,111,148,32);
 var up72=btn("上一级",894,108,112);
 int seq72=0;var visible72=new List<Candidate>();
 var list2=new ListView{View=View.Details,FullRowSelect=true,CheckBoxes=true,MultiSelect=true,HideSelection=false,ShowItemToolTips=true};
 var cautious=new CheckBox{Text="全选包含谨慎项",Name="include123"};
 var normal=new CheckBox{Text="普通文件管理模式",Name="normal123"};
 add(cautious,18,240,191,33);add(normal,218,240,194,33);
 add(new Label{Text="绿色 可清理    棕色 谨慎清理    红色 受保护    ·    右键查看操作",TextAlign=ContentAlignment.MiddleLeft},420,240,580,33);
 add(list2,18,276,990,217);list2.Columns.Add("类别",Px(133));list2.Columns.Add("名称",Px(237));list2.Columns.Add("大小",Px(92));list2.Columns.Add("判断依据",Px(186));list2.Columns.Add("完整路径",Px(375));list2.Columns.Add("对应保留项 / 目录",Px(375));
 var total=new Label();add(total,18,507,726,50);
 var prev=btn("上一页",755,505,78);var next=btn("下一页",925,505,78);var pg=new Label{TextAlign=ContentAlignment.MiddleCenter};add(pg,836,504,85,38);
 var searchLabel82=new Label{Text="搜索",TextAlign=ContentAlignment.MiddleLeft};add(searchLabel82,768,62,45,33);
 var search82=new TextBox{Name="cleanupSearch",AccessibleName="搜索名称或路径"};add(search82,814,66,154,29);
 var clear82=btn("×",972,62,36);clear82.AccessibleName="清除搜索";string query82="";
 var details=btn("跳过明细",526,573,117);
 var picked=new HashSet<Candidate>();var catalog=new List<Candidate>();int page=0;const int pageSize=150;bool drawing=false;Report last=null;info.Click+=(s,e)=>{if(last!=null&&last.folders62.Count>0)ShowFolders62(f,last.folders62);};
 int filter74=0;
 var names74=new[]{"全部","重复文件","旧版本","已解压包","空文件夹"};
 var tabs74=new Button[5];var picks74=new Button[5];
 for(int k=0;k<5;k++){
 tabs74[k]=btn(names74[k],18+k*199,154,193);
 tabs74[k].Height=Px(43);
 if(k>0)picks74[k]=btn("勾选"+names74[k],18+k*199,201,193);}
 var deselect=btn("清空",18,201,193);var locate=btn("定位",282,573,94);var allBtn=btn("全选",18,573,124);var flip=btn("反选",150,573,124);
 var ignore100=new HashSet<string>(Read6("ignore100"),CI);
 bool priorRefs133=false,fold100=false;Columns100(list2,"cleanup");
 Func<int,bool,List<Candidate>> collect130=(key,stats)=>{
 bool only=only72.Checked,ordinary=normal.Checked,show=refs79.Checked;
 string dir=path.Text,term=query82;
 var counts=new int[5];var can=new int[5];var bytes=new long[5];int folders=0;
 var found=new List<Candidate>();var others=new List<Candidate>();
 foreach(var x in catalog){
 if(ignore100.Contains(x.p)||only&&!x.empty||term.Length!=0&&x.p.IndexOf(term,StringComparison.OrdinalIgnoreCase)<0||ordinary&&!CI.Equals(Path.GetDirectoryName(x.p),dir))continue;
 bool hidden131=!show&&Locked123(x);if(key==2&&x.kind=="版本不符"){others.Add(x);continue;}if(hidden131&&!(x.empty&&x.old76))continue;int category=Category74(x);
 if(stats)for(int k=0;k<5;k++){
 if(hidden131&&k!=2||k==1&&!show&&category!=1||!Match76(x,k))continue;
 counts[k]++;if(category>0)can[k]++;bytes[k]+=x.size;if(k==2&&x.empty)folders++;}
 if(hidden131&&key!=2||key<0||!Match76(x,key)||key==1&&(!show&&category!=1||fold100&&!x.keep))continue;
 if(key==0||category==key)found.Add(x);else others.Add(x);}
 if(stats)for(int k=0;k<5;k++){
 string label=names74[k]+"  "+(k>0&&last==null?"待扫描":k==0?counts[k]+" 项":can[k]+" 可选 · "+(counts[k]>can[k]?(counts[k]-can[k])+" 其他":fmt(bytes[k])));
 if(k==2&&last!=null)label="旧版本 "+counts[k]+" 项 · 文件夹 "+folders+" 个";
 if(tabs74[k].Text!=label)tabs74[k].Text=label;
 tabs74[k].BackColor=k==filter74?Color.FromArgb(230,202,214):Color.White;}
 found.AddRange(others);if(key==2)return found.OrderByDescending(x=>x.empty&&CI.Equals(Path.GetDirectoryName(x.p),dir)).ThenBy(x=>x.p,CI).ToList();return found;
 };
 Action stats74=()=>collect130(-1,true);
 Func<int,List<Candidate>> filtered79=k=>collect130(k,false);
 var docs=btn("预览归档文档",674,573,150);var trash=btn("预览移至回收站",832,573,176);trash.BackColor=Color.FromArgb(230,212,216);
 bool working=false;System.Threading.CancellationTokenSource token=null;
 Action reset=()=>{allBtn.Text="全选";visible72.Clear();seq72++;last=null;filter74=0;catalog.Clear();stats74();picked.Clear();page=0;pg.Text="";list2.Items.Clear();total.Text="";info.Text="范围或策略已变化，请重新扫描。";};
 bool scanning127=false;
 Action cancel127=()=>{if(token!=null&&!token.IsCancellationRequested)token.Cancel();};
 Action<bool> lockUi=value=>{if(value)stopClean127=cancel127;else if(stopClean127==cancel127)stopClean127=null;working=value;foreach(Control u in f.Controls)u.Enabled=!value||u==info||u==total||(scanning127&&(u==search82||u==clear82||u==only72||u==refs79||tabs74.Contains(u)));cancelScan.Enabled=value&&token!=null;};
 f.FormClosing+=(s,e)=>{if(working){if(token!=null)token.Cancel();e.Cancel=true;}};
 var viewTimer130=new Timer{Interval=250};
 string cache130=null;bool ready130=false;Task saveView130=Task.FromResult(false);
 Action persist130=()=>{
 viewTimer130.Stop();if(!ready130||cache130==null||last==null||normal.Checked)return;
 var saved=new History130{category=filter74,page=page,query=query82};
 foreach(var row in picked)if(!row.empty&&Category74(row)>0)saved.selected.Add(History130.Finger(row));
 var filename=cache130;
 saveView130=saveView130.ContinueWith(t=>saved.SaveView(filename),TaskScheduler.Default);
 };
 viewTimer130.Tick+=(s,e)=>persist130();
 f.Disposed+=(s,e)=>viewTimer130.Dispose();
 f.VisibleChanged+=(s,e)=>{if(!f.Visible&&viewTimer130.Enabled)persist130();};
 FormClosingEventHandler flush130=(s,e)=>{if(viewTimer130.Enabled)persist130();};
 FormClosing+=flush130;f.Disposed+=(s,e)=>FormClosing-=flush130;
 Action refresh=()=>{if(ready130&&!working&&!normal.Checked&&last!=null){viewTimer130.Stop();viewTimer130.Start();}var checkedRows=query82.Length==0?picked.ToArray():visible72.Where(x=>picked.Contains(x)).ToArray();int selected712=visible72.Count(x=>picked.Contains(x));allBtn.Text=selected712==0?"全选":"全选 · "+selected712;
 total.Text=(query82.Length==0?"":"搜索内 · 隐藏已选 "+(picked.Count-checkedRows.Length)+" 项  |  ")+"已选回收 "+checkedRows.Count(x=>normal.Checked||!x.doc)+" 项   ·   选中容量 "+(checkedRows.Any(x=>x.manualFolder82&&x.snapshot74==null)?"预览时计算":fmt(checkedRows.Where(x=>normal.Checked||!x.doc).Sum(x=>x.size)))+"      |      文档归档 "+checkedRows.Count(x=>!normal.Checked&&x.doc)+" 项\r\n移至回收站后仍占磁盘空间。普通模式允许回收文档，清理模式仅归档。";};
 list2.ItemCheck+=(s,e)=>{var item710=(Candidate)list2.Items[e.Index].Tag;if(item710.kind=="重复文件"&&item710.keep){e.NewValue=CheckState.Unchecked;if(!drawing)info.Text="每组保留一份。右键对比可更换原件。";return;}if(item710.browse){e.NewValue=CheckState.Unchecked;if(!drawing)info.Text="仅查看 · "+Reason135(item710);return;}if(working&&!drawing&&token!=null)e.NewValue=e.CurrentValue;};
 list2.ItemChecked+=(s,e)=>{if(!drawing&&e.Item.Tag!=null){var row=(Candidate)e.Item.Tag;e.Item.BackColor=e.Item.Checked?Color.FromArgb(250,229,237):list2.BackColor;if(e.Item.Checked)picked.Add(row);else picked.Remove(row);if(!working)refresh();}};
 Action render=()=>{
 drawing=true;list2.BeginUpdate();try{list2.Items.Clear();
 visible72=collect130(filter74,true);page=Math.Min(page,Math.Max(0,(visible72.Count-1)/pageSize));foreach(var row in visible72.Skip(page*pageSize).Take(pageSize)){
 string label94=(Locked123(row)?"受保护":Caution123(row)?"谨慎清理":"可清理")+" · "+(row.empty?"目录":row.doc&&!normal.Checked?"归档":row.kind=="保护文件"?"文件":row.kind);
 var why135=Reason135(row);
 var li=new ListViewItem(new[]{label94,Path.GetFileName(row.p),row.empty&&row.snapshot74==null?"—":fmt(row.size),why135,row.p,row.refPath}){Tag=row,ToolTipText=why135+"\r\n"+row.p+"\r\n"+row.refPath};
 li.ForeColor=Locked123(row)?Color.Firebrick:Caution123(row)?Color.FromArgb(142,83,20):Color.FromArgb(20,106,75);list2.Items.Add(li);li.Checked=picked.Contains(row);if(li.Checked)li.BackColor=Color.FromArgb(250,229,237);}
 pg.Text=visible72.Count==0?"":(page+1)+" / "+((visible72.Count+pageSize-1)/pageSize);
 }finally{list2.EndUpdate();drawing=false;}refresh();};
 var wait82=new System.Windows.Forms.Timer{Interval=160};
 Action find82=()=>{wait82.Stop();string term=search82.Text.Trim();if(query82==term)return;query82=term;page=0;render();};
 wait82.Tick+=(s,e)=>find82();f.Disposed+=(s,e)=>wait82.Dispose();
 search82.TextChanged+=(s,e)=>{wait82.Stop();wait82.Start();};
 clear82.Click+=(s,e)=>{search82.Clear();find82();search82.Focus();};
 search82.KeyDown+=(s,e)=>{if(e.KeyCode==Keys.Escape||e.KeyCode==Keys.Enter){e.SuppressKeyPress=true;if(e.KeyCode==Keys.Escape)search82.Clear();find82();}};
 prev.Click+=(s,e)=>{if(page>0){page--;render();}};next.Click+=(s,e)=>{if((page+1)*pageSize<visible72.Count){page++;render();}};
 details.Click+=(s,e)=>{if(last==null||last.skips==0){MessageBox.Show(f,"当前暂无跳过记录");return;}
 using(var log=new Form{Icon=System.Drawing.Icon.ExtractAssociatedIcon(Application.ExecutablePath),Text="跳过原因   /   最多列出 2000 条",Font=Font,StartPosition=FormStartPosition.CenterParent,ClientSize=new Size(Px(840),Px(450))}){log.Controls.Add(new TextBox{Multiline=true,Dock=DockStyle.Fill,ReadOnly=true,ScrollBars=ScrollBars.Both,WordWrap=false,Text=String.Join("\r\n",last.reasons)});log.ShowDialog(f);}};
 Action<string> visit72=async dir=>{
 if(working)return;search82.Clear();wait82.Stop();query82="";path.Text=dir;reset();only72.Checked=false;int id=seq72;info.Text="正在读取文件夹…";
 try{var folders72=await Task.Run(()=>Browse72(dir,null,Exclusions(),System.Threading.CancellationToken.None));if(id!=seq72||f.IsDisposed)return;
 catalog=folders72;render();info.Text="当前目录有 "+catalog.Count(x=>x.empty)+" 个文件夹、"+catalog.Count(x=>!x.empty)+" 个文件   ·   双击进入，点「扫描分析」检查文件。";}
 catch(Exception ex){if(!f.IsDisposed&&seq72==id)info.Text=ex.Message;}};
 normal.CheckedChanged+=(s,e)=>{if(working)return;picked.Clear();page=filter74=0;cautious.Checked=false;render();info.Text=normal.Checked?"仅当前目录 · 文档也可预览回收 · 保护项不可解除":"清理模式 · 文档仅归档，批量默认跳过谨慎项";};
 cautious.CheckedChanged+=(s,e)=>{if(working)return;if(!cautious.Checked){picked.RemoveWhere(Caution123);render();}info.Text=cautious.Checked?"全选将包含谨慎项，整夹包含子目录。确认前请核对路径。":"全选仅选绿色可清理项";};
 refs79.CheckedChanged+=(s,e)=>{if(!working){page=0;render();}};only72.CheckedChanged+=(s,e)=>{if(!working){page=0;render();}};
 up72.Click+=(s,e)=>{var parent=Directory.GetParent(path.Text);if(parent!=null)visit72(parent.FullName);};
 list2.MouseDoubleClick+=(s,e)=>{var li=list2.GetItemAt(e.X,e.Y);if(li!=null&&list2.HitTest(e.Location).Location!=ListViewHitTestLocations.StateImage&&((Candidate)li.Tag).empty)visit72(((Candidate)li.Tag).p);};
 if(testFolder==null)f.Shown+=(s,e)=>scan.PerformClick();
 
 pick.Click+=(s,e)=>{using(var p=new FolderBrowserDialog{SelectedPath=path.Text,ShowNewFolderButton=false})if(p.ShowDialog(f)==DialogResult.OK){visit72(p.SelectedPath);}};
 protect.Click+=(s,e)=>{using(var d=new Form{Icon=System.Drawing.Icon.ExtractAssociatedIcon(Application.ExecutablePath),Text="清理保护目录",Font=Font,ClientSize=new Size(Px(600),Px(350)),StartPosition=FormStartPosition.CenterParent}){
 var box=new ListBox{Dock=DockStyle.Fill,HorizontalScrollbar=true};box.Items.AddRange(lockedPaths.ToArray());var panel=new FlowLayoutPanel{Dock=DockStyle.Bottom,Height=Px(56)};
 var plus=new Button{Text="添加保护",AutoSize=true};var minus=new Button{Text="解除选中保护",AutoSize=true};var ok=new Button{Text="保存",AutoSize=true};panel.Controls.AddRange(new Control[]{plus,minus,ok});d.Controls.Add(box);d.Controls.Add(panel);
 plus.Click+=(ss,ee)=>{using(var p=new FolderBrowserDialog{ShowNewFolderButton=false})if(p.ShowDialog(d)==DialogResult.OK)box.Items.Add(p.SelectedPath);};
 minus.Click+=(ss,ee)=>{if(box.SelectedIndex>=0)box.Items.RemoveAt(box.SelectedIndex);};ok.Click+=(ss,ee)=>{lockedPaths=box.Items.Cast<string>().Distinct(CI).ToList();SaveCleanup();d.Close();reset();};d.ShowDialog(f);}};
 num.ValueChanged+=(s,e)=>visit72(path.Text);save.Click+=(s,e)=>{retain=(int)num.Value;remind=alert.Checked;SaveCleanup();info.Text="已保存保留策略。版本提醒需要开启下载监听。";};
 cancelScan.Click+=(s,e)=>{if(token!=null){token.Cancel();cancelScan.Enabled=false;info.Text="正在停止…";}};
 Action<int> bulk=null;int pending78=0;bool refreshRequest133=false;scan.Click+=async(s,e)=>{
 if(working)return;
  bool reload133=refreshRequest133;refreshRequest133=false;
 find82();int cat133=filter74,pos133=page;
 var prior133=new History130();
 if(reload133)foreach(var row in picked)if(!row.empty&&Category74(row)>0)prior133.selected.Add(History130.Finger(row));
 if(viewTimer130.Enabled)persist130();ready130=false;
 bool force78=(Control.ModifierKeys&Keys.Shift)!=0;bool folders78=only72.Checked;reset();if(reload133){filter74=cat133;page=pos133;}only72.Checked=folders78;string folder=path.Text;bool deep=true,verify=true;int k=(int)num.Value;
 token=new System.Threading.CancellationTokenSource();scanning127=true;lockUi(true);cleanStep="检查目录及保护规则";info.Text=cleanStep;
 var elapsed=Stopwatch.StartNew();var pulse=new Timer{Interval=180};pulse.Tick+=(ss,ee)=>{if(token!=null&&!token.IsCancellationRequested)info.Text=elapsed.Elapsed.TotalSeconds.ToString("0.0")+" 秒   ·   "+cleanStep;};pulse.Start();
 try{string message="";
 if(reload133)refresh133.Text="刷新中";else scan.Text="扫描中…";cancelScan.Text="停止";
 cache130=CacheName130(folder,k);
 var saved130=prior133;
 if(!reload133&&!force78&&testFolder==null&&!normal.Checked){
 await saveView130;
 saved130=await Task.Run(()=>History130.Read(cache130));token.Token.ThrowIfCancellationRequested();
 if(saved130.rows.Count>0&&!moving82&&filter74==0&&search82.Text.Length==0){
 catalog=saved130.rows;filter74=saved130.category;page=saved130.page;search82.Text=saved130.query;wait82.Stop();query82=saved130.query;
 render();total.Text="上次扫描结果 · 只读，后台核对完成后恢复有效勾选";
 }}
 var report=await Task.Run(()=>{var safe72=testFolder==null?Exclusions():new List<string>();var cache78=new Cache78(folder,force78);var result=Analyze(folder,deep,k,safe72,token.Token,verify,cache78);
 cleanStep="正在整理结果";result.files=result.files.OrderBy(x=>x.kind).ThenBy(x=>x.group).ThenByDescending(x=>x.ver).ToList();
  var folders72=Browse72(folder,result,safe72,token.Token);
 foreach(var newest131 in folders72.Where(z=>z.empty&&!z.old76)){
 Version named;Software(Path.GetFileName(newest131.p)+".zip",out named);
 if(named==null||(new DirectoryInfo(newest131.p).Attributes&FileAttributes.Offline)!=0)continue;
 var actual=FolderVersion131(new DirectoryInfo(newest131.p),named);
 if(actual<=named)continue;
 newest131.browse=true;newest131.keep=true;newest131.manualFolder82=false;
 newest131.kind="版本不符";newest131.why="主程序 v"+actual+" · 目录名 v"+named+" · 保护";
 }
 result.files=folders72.Concat(result.files.Where(x=>!x.empty||!CI.Equals(Path.GetDirectoryName(x.p),folder))).ToList();
 int n=result.files.Count(x=>Category74(x)>0);
 message="完成   ·   检查 "+result.examined+" 个文件   ·   候选 "+n+"   ·   手动可选 "+result.files.Count(Caution123)+"   ·   受保护 "+result.files.Count(Locked123)+"   ·   跳过 "+result.skips+"   ·   "+elapsed.Elapsed.TotalSeconds.ToString("0.0")+" 秒\r\n";
 if(n==0&&result.files.Count>0)message+=result.files.Any(Caution123)?"谨慎项可手动勾选后预览。":"当前结果受保护，请查看判断依据。";else if(n==0)message+=(result.skips>0?"查看「跳过明细」。":"")+(result.subdirs>0?"可勾选「含子目录」。":"")+(!verify?"勾选「深度查重和 ZIP 核对」可检查内容。":"未找到可清理项。");
 else message+=String.Join("    ",result.files.Where(x=>Category74(x)>0).GroupBy(x=>x.kind).Select(g=>g.Key+" "+g.Count()+" 项 "+fmt(g.Sum(z=>z.size))));
 message="文件夹 "+folders72.Count(x=>x.empty)+" 个   ·   "+message.Replace("完成   ·   ","");
 token.Token.ThrowIfCancellationRequested();bool saved78=cache78.Save();if(testFolder==null)History130.Store(cache130,result.files.ToArray());message=(cache78.warm?"增量扫描":"全量扫描")+" · 复用 "+cache78.reused+" · 新核对 "+cache78.read+(saved78?"":" · 缓存未保存")+"\r\n"+message.Split((char)10)[0];return result;});
 await WaitMove126();if(f.IsDisposed||IsDisposed)return;token.Token.ThrowIfCancellationRequested();last=report;catalog=report.files;
 foreach(var x in catalog)if(!x.empty&&Category74(x)>0&&saved130.selected.Contains(History130.Finger(x)))picked.Add(x);
 ready130=true;render();info.Text=(picked.Count>0?"已恢复 "+picked.Count+" 项勾选 · ":"")+message;if(report.folders62.Count>0&&testFolder==null){info.Text="旧版文件夹（含保护项） "+catalog.Count(x=>x.empty&&Match76(x,2))+" 个 · 点此查看详情\r\n"+message.Split('\n')[0];}
 }catch(OperationCanceledException){info.Text="已停止，未修改文件";}catch(Exception err){info.Text=err.Message;}finally{refresh133.Text="刷新";scan.Text="扫描分析";if(last==null){catalog.Clear();visible72.Clear();list2.Items.Clear();pg.Text="";total.Text="";stats74();}scanning127=false;pulse.Stop();pulse.Dispose();token.Dispose();token=null;lockUi(false);if(ready130)persist130();int queued=pending78;pending78=0;if(queued!=0&&last!=null)bulk(queued);}};
 for(int k=0;k<5;k++){
 int index=k;
 Action<bool> apply=pickRows=>{
 if(scanning127&&!pickRows){filter74=index;page=0;stats74();total.Text="扫描完成后显示："+names74[index];return;}
 if(working)return;
 if(index>0&&last==null){info.Text="请先点击扫描分析，自动检查子目录、重复文件、旧版和 ZIP。";return;}
 filter74=index;page=0;
 if(pickRows){render();bulk(1);return;}
  render();int can79=visible72.Count(x=>Category74(x)>0&&(index!=1||Category74(x)==1));
 info.Text=(index==2?"同组最新版见右侧保留路径 · ":"")+"可清理 "+can79+" · 谨慎 "+visible72.Count(Caution123)+" · 已显示保护 "+visible72.Count(Locked123)+"\r\n默认全选仅含绿色项，保留原件可右键对比。";};
 tabs74[k].Click+=(s,e)=>apply(false);if(k>0)picks74[k].Click+=(s,e)=>apply(true);
 }
 deselect.Click+=(s,e)=>{picked.Clear();working=true;foreach(ListViewItem li in list2.Items)li.Checked=false;working=false;refresh();info.Text="已清空所有分类的勾选。";};
  refresh133.Click+=async(s,e)=>{
 if(working)return;
 if(last!=null){refreshRequest133=true;scan.PerformClick();refreshRequest133=false;return;}
 find82();int id=++seq72;string dir=path.Text;lockUi(true);info.Text="正在刷新当前目录…";
 try{var items=await Task.Run(()=>Browse72(dir,null,Exclusions(),System.Threading.CancellationToken.None));
 if(f.IsDisposed||seq72!=id)return;catalog=items;picked.Clear();render();info.Text="已刷新当前目录 · "+items.Count+" 项 · 点击扫描分析检查重复和旧版本";}
 catch(Exception ex){if(!f.IsDisposed)info.Text="刷新失败 · "+ex.Message;}
 finally{if(!f.IsDisposed)lockUi(false);}
 };
 locate.Click+=(s,e)=>{if(list2.SelectedItems.Count!=1){info.Text="请先单选一个文件或文件夹";return;}
 try{Process.Start("explorer.exe","/select,"+Q(((Candidate)list2.SelectedItems[0].Tag).p));}catch(Exception ex){info.Text="无法定位 · "+ex.Message;}};
 
 bulk=mode=>{
 if(working)return;
 if(last==null&&!normal.Checked){pending78=mode;scan.PerformClick();return;}
 if(fold100&&filter74==1){fold100=false;refs79.Checked=priorRefs133;render();}find82();var eligible=visible72.Where(y=>Category74(y)>0).ToList();
 if(cautious.Checked){
 var inside=new HashSet<string>(CI);
 foreach(var x in visible72)for(var up=Path.GetDirectoryName(x.p);!String.IsNullOrEmpty(up);up=Path.GetDirectoryName(up))inside.Add(up);
 eligible.AddRange(visible72.Where(y=>Caution123(y)&&(!y.manualFolder82||!inside.Contains(y.p))));
 }
 if(mode==1&&eligible.Count>0&&!visible72.Skip(page*pageSize).Take(pageSize).Any(x=>picked.Contains(x)||Category74(x)>0))page=visible72.IndexOf(eligible[0])/pageSize;foreach(var x in eligible)if(mode==2&&picked.Contains(x))picked.Remove(x);else picked.Add(x);
 render();
 var first712=list2.CheckedItems.Cast<ListViewItem>().FirstOrDefault();if(first712!=null&&mode==1)first712.EnsureVisible();
 info.Text=(eligible.Count==0?"当前没有可批量勾选项，请查看「判断依据」。":"当前分类已选 "+visible72.Count(x=>picked.Contains(x))+" 项（含所有页）。")+"  跳过 "+(visible72.Count-eligible.Count)+" 项，合计已选 "+picked.Count+" 项。";
 };
 allBtn.Click+=(s,e)=>bulk(1);flip.Click+=(s,e)=>bulk(2);
 Action<List<Candidate>> finish77=completed=>{
 if(completed.Count==0)return;if(last==null){var done126=new HashSet<Candidate>(completed);catalog.RemoveAll(done126.Contains);picked.ExceptWith(done126);render();return;}
 int offset=list2.TopItem==null?0:list2.TopItem.Index;
 var anchor=list2.TopItem==null?null:(Candidate)list2.TopItem.Tag;
 var selected=new HashSet<Candidate>(list2.SelectedItems.Cast<ListViewItem>().Select(i=>(Candidate)i.Tag));
 Remove77(last,picked,completed,(int)num.Value);
 if(cache130!=null){var file130=cache130;var copy130=catalog.ToArray();saveView130=saveView130.ContinueWith(t=>History130.Store(file130,copy130),TaskScheduler.Default);}
 var left=filtered79(filter74);
 page=Math.Min(page,Math.Max(0,(left.Count-1)/pageSize));
 int found=anchor==null?-1:left.IndexOf(anchor);
 if(found>=0&&found/pageSize==page)offset=found%pageSize;
 render();
 foreach(ListViewItem li in list2.Items)if(selected.Contains((Candidate)li.Tag))li.Selected=true;
 if(list2.Items.Count>0)list2.TopItem=list2.Items[Math.Min(offset,list2.Items.Count-1)];
 };
 Func<bool,Candidate[],Task> execute=async (archive,highlighted)=>{
 find82();var scope126=query82.Length==0?null:new HashSet<Candidate>(visible72);var chosen=(highlighted??picked.ToArray()).Where(x=>!Locked123(x)&&(archive?x.doc:normal.Checked||!x.doc)&&(highlighted!=null||scope126==null||scope126.Contains(x))).OrderBy(x=>x.keep).ThenBy(x=>x.p==x.refPath).ToList();
 if(chosen.Count==0){info.Text=archive?"请勾选要归档的文档":"请先勾选可回收项";return;}
 List<Swap125> swaps125;
 try{swaps125=Plan125(catalog,chosen,picked);}catch(IOException err){info.Text=err.Message;return;}
 if(swaps125.Count>0&&!Choose125(f,swaps125))return;
 var folders82=chosen.Where(x=>x.manualFolder82).ToArray();
 if(folders82.Length>0){
 var roots123=new HashSet<string>(folders82.Select(x=>x.p),CI);
 bool overlap123=false;
 foreach(var row123 in chosen)for(string parent123=Path.GetDirectoryName(row123.p);!String.IsNullOrEmpty(parent123);parent123=Path.GetDirectoryName(parent123))if(roots123.Contains(parent123)){overlap123=true;break;}
 if(overlap123){info.Text="同时选中了文件夹及其内容。请取消其中一项，或切换普通模式仅选当前层。";return;}
 token=new System.Threading.CancellationTokenSource();lockUi(true);info.Text="正在检查文件夹内容、容量和保护目录…";
 try{await Task.Run(()=>{var safe82=Exclusions();foreach(var dir82 in folders82){
 long bytes;var snap=Inspect74(dir82.p,safe82,out bytes,token.Token,true);
 if(snap==null||Reparse(dir82.p))throw new IOException("存在受保护内容、链接或超过一万项，已停止整夹回收。");
 dir82.snapshot74=snap;dir82.size=bytes;dir82.why="整夹回收 · 包含所有子目录和文件";
 }});token.Token.ThrowIfCancellationRequested();}catch(Exception ex){info.Text=token.IsCancellationRequested?"已停止，未修改文件":ex.Message;return;}finally{token.Dispose();token=null;lockUi(false);refresh();}
 if(f.IsDisposed||halt)return;}
 var chosenDirs123=new HashSet<string>(chosen.Where(y=>y.empty).Select(y=>y.p),CI);
 if(chosen.Any(x=>x.zip76&&chosenDirs123.Contains(Path.Combine(Path.GetDirectoryName(x.p),Path.GetFileNameWithoutExtension(x.p))))){info.Text="不能同时回收已核对的 ZIP 和解压目录，请保留一份。";return;}
 if(!PreviewPlan(f,chosen,archive))return;var targets710=new HashSet<string>(chosen.Select(x=>x.p),CI);if(chosen.Any(x=>x.kind=="重复文件"&&targets710.Contains(x.refPath))){MessageBox.Show(f,"请保留每组的原件，可用右键对比更换。");return;}if(chosen.Any(x=>x.snapshot74!=null)&&MessageBox.Show(f,"包含 "+chosen.Count(x=>x.snapshot74!=null)+" 个文件夹，将连同内部文件一起移至回收站。继续吗？","整夹回收确认",MessageBoxButtons.YesNo,MessageBoxIcon.Warning,MessageBoxDefaultButton.Button2)!=DialogResult.Yes)return;
 if(chosen.Any(x=>x.kind=="重复文件"&&x.refPath==x.p)){MessageBox.Show("请至少保留一个副本。右键对比可更换保留项。");return;}
 var confirmed126=new HashSet<Candidate>(chosen);swaps125.RemoveAll(x=>!confirmed126.Contains(x.folder));
 chosen=chosen.OrderBy(x=>x.empty).ToList();
 Bin94 worker94=null;var completed77=new List<Candidate>();token=new System.Threading.CancellationTokenSource();var ct94=token.Token;lockUi(true);cancelScan.Text="停止复核";string failure="";try{
 var safe=await Task.Run(()=>Exclusions());
 var watch100=System.Diagnostics.Stopwatch.StartNew();
 var roots100=Read6("rpp100");
 if(roots100.Count>0){info.Text="核对已保存 REAPER 工程引用…";await Task.Run(()=>Guard100(roots100,chosen.Select(a=>a.p),ct94));}
 bool slow100=await Task.Run(()=>Running715()!=0);
 long total100=chosen.Sum(a=>a.size),bytes100=0;
 foreach(var x in chosen){
 if(slow100)await Task.Delay(10,ct94);
 bytes100+=x.size;
 ct94.ThrowIfCancellationRequested();
 info.Text="复核 "+(completed77.Count+1)+" / "+chosen.Count+"  ·  可停止，已完成项保留处理结果\r\n"+Path.GetFileName(x.p);
 await Task.Run(()=>{ValidateItem(x,safe,ct:ct94);if(x.empty)Check125(swaps125.Where(z=>z.folder==x),ct94);});ct94.ThrowIfCancellationRequested();
 if(archive){var dest=ArchiveDoc(x);completed77.Add(x);Track("归档",x.p,dest);Translate(x.p,dest);Save(false);}else {if(worker94==null)worker94=new Bin94();await worker94.Run(()=>{ct94.ThrowIfCancellationRequested();Recycle(x,()=>{try{if(ct94.IsCancellationRequested)return false;if(x.snapshot74==null&&x.kind!="重复文件")return x.Same();ValidateItem(x,safe,ct:ct94);Check125(swaps125.Where(z=>z.folder==x),ct94);return !ct94.IsCancellationRequested;}catch{return false;}});});completed77.Add(x);Track("回收",x.p,"");}
 }}
 catch(Exception err){failure=ct94.IsCancellationRequested?"已停止，未处理的项目仍在原位。":err.Message;}
 finally{if(worker94!=null)worker94.Dispose();token.Dispose();token=null;cancelScan.Text="停止";lockUi(false);Apply125(catalog,picked,swaps125,completed77);finish77(completed77);info.Text="完成 "+completed77.Count+" / "+chosen.Count+" 项   ·   剩余可清理 "+catalog.Count(x=>Category74(x)>0)+" 项。"+failure;}};
 docs.Click+=async(s,e)=>await execute(true,null);trash.Click+=async(s,e)=>await execute(false,null);
 Func<Task> selection=async()=>{if(working)return;var chosen=list2.SelectedItems.Cast<ListViewItem>().Select(row=>(Candidate)row.Tag).ToArray();if(chosen.Length==0){info.Text="请先选择文件";return;}
 if(chosen.Any(Locked123)){info.Text=Reason135(chosen.First(Locked123));return;}if(!normal.Checked&&chosen.Any(x=>x.doc)&&chosen.Any(x=>!x.doc)){info.Text="请将文档与其他文件分开选择。文档只支持归档。";return;}
 if(!normal.Checked&&chosen[0].doc){await execute(true,chosen);return;}
 await execute(false,chosen);};
  var menu=new ContextMenuStrip();
 Func<Candidate[]> selected133=()=>list2.SelectedItems.Cast<ListViewItem>().Select(i=>(Candidate)i.Tag).ToArray();
 list2.MouseDown+=(s,e)=>{
 if(e.Button!=MouseButtons.Right||working)return;
 var hit=list2.HitTest(e.Location).Item;
 if(hit==null||!hit.Selected)list2.SelectedItems.Clear();
 if(hit!=null){hit.Selected=true;hit.Focused=true;}
 };
  Func<Candidate> single134=()=>!working&&list2.SelectedItems.Count==1?(Candidate)list2.SelectedItems[0].Tag:null;
 Action open134=()=>{
 var x=single134();if(x==null)return;
 if(x.empty){visit72(x.p);return;}
 try{
 if(!File.Exists(x.p)){info.Text="文件已移动或不可用，请刷新";return;}
 if(Regex.IsMatch(x.p,@"(?i)\.(exe|msi|bat|cmd|ps1|com|vbs|wsf|hta|scr|js|url|lnk|reg)$")&&MessageBox.Show(f,"打开可能会运行程序，请确认来源可信。\r\n"+x.p,"确认打开",MessageBoxButtons.OKCancel,MessageBoxIcon.Warning,MessageBoxDefaultButton.Button2)!=DialogResult.OK)return;
 Process.Start(new ProcessStartInfo(x.p){UseShellExecute=true});
 }catch(Exception ex){MessageBox.Show(f,ex.Message,"无法打开文件");}};
 var open133=menu.Items.Add("打开",null,(s,e)=>open134());
 var peek134=menu.Items.Add("快速预览",null,(s,e)=>{var x=single134();if(x!=null&&!x.empty)Peek(x.p);});
 var explorer134=menu.Items.Add("在资源管理器中打开文件夹",null,(s,e)=>{var x=single134();if(x==null||!x.empty)return;
 try{Process.Start("explorer.exe",Q(x.p));}catch(Exception ex){info.Text=ex.Message;}});
 Form current134=null;
 f.VisibleChanged+=(s,e)=>{if(!f.Visible&&current134!=null&&!current134.IsDisposed)current134.Close();};
 var detail134=menu.Items.Add("查看详情与清理依据",null,(s,e)=>{
 var x=single134();if(x==null)return;
 if(current134!=null&&!current134.IsDisposed)current134.Close();
 var d=new Form{Text="清理详情",Icon=Icon,Font=Font,ClientSize=new Size(Px(600),Px(350)),StartPosition=FormStartPosition.CenterParent,BackColor=f.BackColor,Padding=new Padding(Px(14))};current134=d;
 var body=new TextBox{Multiline=true,ReadOnly=true,Dock=DockStyle.Fill,ScrollBars=ScrollBars.Vertical,Text="正在读取…",BackColor=f.BackColor,BorderStyle=BorderStyle.None};
 var close=new Button{Text="关闭",Dock=DockStyle.Bottom,Height=Px(34),DialogResult=DialogResult.Cancel};
 d.Controls.Add(body);d.Controls.Add(close);d.CancelButton=close;close.Click+=(ss,ee)=>d.Close();
 d.Shown+=async(ss,ee)=>{var text=await Task.Run(()=>Detail134(x));if(!body.IsDisposed){body.Text=text;body.Select(0,0);}};
 d.Show(this);});
 var ref134=menu.Items.Add("定位保留项 / 对应目录",null,(s,e)=>{var x=single134();if(x!=null)try{Locate6(x.refPath);}catch(Exception ex){info.Text=ex.Message;}});
 var prop134=menu.Items.Add("Windows 属性",null,(s,e)=>{var x=single134();if(x==null)return;try{if(!SHObjectProperties(f.Handle,2,x.p,null))info.Text="无法查看属性，请刷新后重试";}catch(Exception ex){info.Text=ex.Message;}});
 var copy133=menu.Items.Add("复制完整路径",null,(s,e)=>{var a=selected133();if(working||a.Length==0)return;
 try{Clipboard.SetText(String.Join(Environment.NewLine,a.Select(x=>x.p)));info.Text="已复制 "+a.Length+" 个路径";}catch(Exception ex){info.Text="无法复制 · "+ex.Message;}});
 var toggle133=menu.Items.Add("勾选选中行",null,(s,e)=>{
 if(working)return;
 var rows=list2.SelectedItems.Cast<ListViewItem>().Where(i=>!Locked123((Candidate)i.Tag)).ToArray();
 bool mark=rows.Any(i=>!i.Checked);drawing=true;try{foreach(var i in rows){i.Checked=mark;var item=(Candidate)i.Tag;if(mark)picked.Add(item);else picked.Remove(item);}}
 finally{drawing=false;refresh();}info.Text=(mark?"已勾选 ":"已取消勾选 ")+rows.Length+" 项";});
 var dup133=menu.Items.Add("对比副本并选择保留项",null,(s,e)=>{
 if(working||list2.SelectedItems.Count==0)return;var a=(Candidate)list2.SelectedItems[0].Tag;
 var others=catalog.Where(x=>x.kind=="重复文件"&&x.sha!=""&&x.sha==a.sha).ToList();
 if(a.kind!="重复文件"||others.Count<2){MessageBox.Show("请先深度查重，再选择重复文件。");return;}
 var keep=CompareFiles(a,others);if(keep==null)return;
 foreach(var x in others){x.keep=x==keep;x.refPath=keep.p;x.why=x.keep?"手动保留":"SHA-256 一致";picked.Remove(x);if(!x.keep&&x==a)picked.Add(x);}render();});
 var remove133=menu.Items.Add("移至回收站（先预览选中行）",null,async(s,e)=>await selection());var locate133=menu.Items.Add("定位原文件",null,(s,e)=>locate.PerformClick());var fold133=menu.Items.Add("折叠 / 展开重复组（仅看原件）",null,(s,e)=>{if(working||filter74!=1)return;fold100=!fold100;if(fold100){priorRefs133=refs79.Checked;refs79.Checked=true;}else refs79.Checked=priorRefs133;page=0;render();info.Text=fold100?"重复文件页仅显示原件，已勾选项保持不变":"已展开";});
 var compare133=menu.Items.Add("比较两个文件夹…",null,async(s,e)=>{
 if(working)return;
 var paths=list2.SelectedItems.Cast<ListViewItem>().Select(li=>((Candidate)li.Tag).p).ToArray();
  if(paths.Length==1){
 using(var dlg=new FolderBrowserDialog{Description="选择要与当前文件夹比较的另一个目录",ShowNewFolderButton=false}){
 if(dlg.ShowDialog(f)!=DialogResult.OK)return;
 if(CI.Equals(paths[0],dlg.SelectedPath)){info.Text="请选择两个不同的文件夹";return;}
 paths=new[]{paths[0],dlg.SelectedPath};}}
 if(paths.Length!=2){info.Text="请选择两个文件夹";return;}
 token=new System.Threading.CancellationTokenSource();var ct=token.Token;lockUi(true);info.Text="正在比较相对路径、大小和修改时间…";
 try{
 var diff=await Task.Run(()=>{
 var safe=Exclusions();
 Func<string,Dictionary<string,string>> readDir=root=>{
 long size;string rows=Inspect74(root,safe,out size,ct,true);
 if(rows==null)throw new IOException("目录受保护、含链接或超过一万项");
 return rows.Split(new[]{'\n'},StringSplitOptions.RemoveEmptyEntries).ToDictionary(line=>line.Substring(root.Length,line.IndexOf('|')-root.Length),line=>line.Substring(line.IndexOf('|')),CI);};
 var a=readDir(paths[0]);var b=readDir(paths[1]);
 return a.Keys.Union(b.Keys,CI).Where(k=>!a.ContainsKey(k)||!b.ContainsKey(k)||a[k]!=b[k]).Select(k=>(!a.ContainsKey(k)?"仅 2 ":!b.ContainsKey(k)?"仅 1 ":"属性不同 ")+k).ToArray();});
 ct.ThrowIfCancellationRequested();info.Text="共 "+diff.Length+" 项路径或属性不同";
 MessageBox.Show(f,"1 "+paths[0]+"\r\n2 "+paths[1]+"\r\n"+info.Text+"\r\n"+String.Join("\r\n",diff.Take(20)),"目录对比 · 前 20 项 · 未核对字节");
 }catch(Exception ex){info.Text=ex.Message;}finally{token.Dispose();token=null;lockUi(false);}
 });
 var hide133=menu.Items.Add("忽略选中路径",null,(s,e)=>{if(working)return;foreach(ListViewItem li in list2.SelectedItems){var a=(Candidate)li.Tag;ignore100.Add(a.p);picked.Remove(a);}Write6("ignore100",ignore100);page=0;render();info.Text="已忽略选中路径 · 右键可恢复显示";});
 var restore133=menu.Items.Add("恢复显示忽略项",null,(s,e)=>{if(working)return;Write6("ignore100",new string[0]);ignore100.Clear();render();info.Text="已恢复显示忽略项";});
 var protection134=new ToolStripMenuItem("REAPER 工程保护");menu.Items.Add(protection134);protection134.DropDownItems.Add("保护 REAPER 工程目录…",null,(s,e)=>{if(working)return;using(var dlg=new FolderBrowserDialog{Description="添加工程目录，复核时保护已保存 RPP 引用的音频"})if(dlg.ShowDialog(f)==DialogResult.OK){Write6("rpp100",new[]{dlg.SelectedPath}.Concat(Read6("rpp100")).Distinct(CI));info.Text="已添加保护 · "+dlg.SelectedPath;}});
 protection134.DropDownItems.Add("查看 / 重置工程保护",null,(s,e)=>{if(!working&&Read6("rpp100").Count==0){MessageBox.Show(f,"尚未添加工程保护目录。","REAPER 工程保护");return;}if(!working&&MessageBox.Show(f,String.Join("\r\n",Read6("rpp100"))+"\r\n清除以上保护设置？","REAPER 工程保护",MessageBoxButtons.YesNo,MessageBoxIcon.Warning,MessageBoxDefaultButton.Button2)==DialogResult.Yes)Write6("rpp100",new string[0]);});
 menu.Items.Add("打开回收站还原…",null,(s,e)=>{try{System.Diagnostics.Process.Start("explorer.exe","shell:RecycleBinFolder");}catch(Exception ex){info.Text=ex.Message;}});
  menu.Items.Add(new ToolStripSeparator());
 menu.Items.Add("刷新    F5",null,(s,e)=>refresh133.PerformClick());
 menu.Opening+=(s,e)=>{
 if(working||list2.IsDisposed){e.Cancel=true;return;}
 var a=selected133();var one=a.Length==1?a[0]:null;
 var eligible=list2.SelectedItems.Cast<ListViewItem>().Where(i=>!Locked123((Candidate)i.Tag)).ToArray();
  open133.Available=detail134.Available=prop134.Available=one!=null;
 open133.Text=one!=null&&one.empty?"打开（进入文件夹）":"打开";
 peek134.Available=one!=null&&!one.empty&&ClickFile080(one.p);
 explorer134.Available=one!=null&&one.empty;
 ref134.Available=one!=null&&!String.IsNullOrEmpty(one.refPath)&&!CI.Equals(one.p,one.refPath);
 copy133.Available=hide133.Available=a.Length>0;locate133.Available=one!=null;
 toggle133.Available=eligible.Length>0;
 toggle133.Text=(eligible.Any(i=>!i.Checked)?"勾选":"取消勾选")+"选中行（"+eligible.Length+" 项）";
 dup133.Available=one!=null&&one.kind=="重复文件"&&!String.IsNullOrEmpty(one.sha)&&catalog.Any(z=>z!=one&&z.kind=="重复文件"&&z.sha==one.sha);
 fold133.Available=filter74==1;fold133.Text=fold100?"展开重复组":"折叠重复组（仅看原件）";
 compare133.Available=(a.Length==1||a.Length==2)&&a.All(z=>z.empty);compare133.Text=a.Length==1?"与另一个文件夹比较…":"比较两个文件夹…";
 restore133.Available=ignore100.Count>0;
 bool mixed=!normal.Checked&&a.Any(z=>z.doc)&&a.Any(z=>!z.doc);
 remove133.Available=a.Length>0;remove133.Enabled=!mixed&&eligible.Length==a.Length;
 remove133.Text=mixed?"文档请单独选择后归档":eligible.Length!=a.Length?"包含受保护项，不能回收":!normal.Checked&&a.Any(z=>z.doc)?"预览归档选中文档…":"移至回收站（先预览选中行）";
 info.Text=a.Length==0?"右键单击列表中的文件或文件夹查看对应操作":one!=null?Path.GetFileName(one.p)+" · "+one.why:"已选中 "+a.Length+" 行 · 可勾选 "+eligible.Length+" 行";
 };
 list2.ContextMenuStrip=menu;
 list2.Disposed+=(s,e)=>menu.Dispose();
 
 f.KeyPreview=true;f.KeyDown+=(s,e)=>{if(e.KeyData==Keys.F5){e.SuppressKeyPress=true;refresh133.PerformClick();return;}if(e.KeyData==(Keys.Control|Keys.F)){e.SuppressKeyPress=true;search82.Focus();search82.SelectAll();return;}if(e.KeyData==(Keys.Control|Keys.A)&&!search82.Focused&&!num.ContainsFocus&&!path.Focused){e.SuppressKeyPress=true;bulk(1);}};
 list2.KeyDown+=async(s,e)=>{if(e.KeyData==Keys.Enter){e.SuppressKeyPress=true;open134();return;}if(e.KeyData==Keys.F5){e.SuppressKeyPress=true;refresh133.PerformClick();return;}if(e.KeyCode==Keys.Delete){e.SuppressKeyPress=true;await selection();}};
 cancelScan.Enabled=false;
 if(testFolder!=null){f.Opacity=0;path.Text=testFolder;f.Shown+=async(s,e)=>{
 try{scan.PerformClick();while(working)await Task.Delay(50);
 int oldHeight75=list2.Height;int oldClient75=f.ClientSize.Height;f.Height+=Px(60);if(list2.Height-oldHeight75!=f.ClientSize.Height-oldClient75||list2.Bottom>=total.Top||trash.Bottom>f.ClientSize.Height)return;f.Height-=Px(60);  var original79=catalog;
  foreach(int category712 in new[]{2,3,4}){
 catalog=new List<Candidate>();
 for(int n712=0;n712<153;n712++)catalog.Add(new Candidate{p="demo"+n712,kind=category712==2?"旧版文件夹":category712==3?"已解压 ZIP":"空文件夹",empty=category712!=3,zip76=category712==3});
 catalog.Add(new Candidate{p="locked",kind="仅浏览",old76=true,zip76=true,browse=true,keep=true});
 tabs74[category712].PerformClick();allBtn.PerformClick();
 if(picked.Count!=153||list2.CheckedItems.Count!=150||picked.Any(x=>x.browse))return;
 next.PerformClick();if(list2.CheckedItems.Count!=3)return;
 deselect.PerformClick();tabs74[category712].Focus();Simulate714(f);if(picked.Count!=153||list2.CheckedItems.Count!=3)return;
 flip.PerformClick();if(picked.Count!=0||list2.CheckedItems.Count!=0)return;
 picks74[category712].PerformClick();if(picked.Count!=153||list2.CheckedItems.Count!=150)return;
 deselect.PerformClick();
 }
 var wave710=Directory.CreateDirectory(Path.Combine(home,"test710")).FullName;
 foreach(var root710 in new[]{"DemoTone","DemoSample"})for(int i710=0;i710<(root710=="DemoTone"?6:2);i710++)File.WriteAllText(Path.Combine(wave710,root710+(i710==0?"":" ("+i710+")")+".wav"),root710);
 File.WriteAllText(Path.Combine(wave710,"unique.wav"),"different");
 var rep710=Analyze(wave710,true,2,new List<string>(),System.Threading.CancellationToken.None,true);
 catalog=rep710.files;tabs74[1].PerformClick();allBtn.PerformClick();
 if(list2.CheckedItems.Count!=6||picked.Count!=6||picked.Any(x=>!x.p.Contains(" (")||x.refPath.Contains(" (")))return;
 refs79.Checked=true;if(list2.Items.Count!=8||list2.CheckedItems.Count!=6)return;
 foreach(var waveRow in picked)ValidateItem(waveRow,new List<string>());
 deselect.PerformClick();picks74[1].PerformClick();if(picked.Count!=6)return;
 deselect.PerformClick();refs79.Checked=false;catalog=original79;catalog=new List<Candidate>();
 for(int z=0;z<1856;z++)catalog.Add(new Candidate{p="protected"+z+".wav",browse=true,keep=true,dup76=true,kind="保护文件"});
 for(int z=0;z<1331;z++)catalog.Add(new Candidate{p="copy"+z+".png",dup76=true,kind="重复文件"});
 tabs74[1].PerformClick();allBtn.PerformClick();if(visible72.Count!=1331||picked.Count!=1331||list2.CheckedItems.Count!=150)return;
 next.PerformClick();if(list2.CheckedItems.Count!=150)return;refs79.Checked=true;if(visible72.Count!=3187||list2.CheckedItems.Count!=150)return;
 refs79.Checked=false;deselect.PerformClick();catalog=original79;tabs74[0].PerformClick();
 if(list2.Items.Count!=150){Console.WriteLine(info.Text);return;}
 var kept76=list2.Items.Cast<ListViewItem>().FirstOrDefault(li=>{var x=(Candidate)li.Tag;return x.keep&&!x.browse;});if(kept76!=null){kept76.Checked=true;if(picked.Count!=1||!picked.First().keep)return;}deselect.PerformClick();
 allBtn.PerformClick();if(picked.Count!=318||list2.CheckedItems.Count==0)return;flip.PerformClick();if(picked.Count!=0)return;picks74[2].PerformClick();if(picked.Count!=318)return;tabs74[1].PerformClick();if(picked.Count!=318)return;tabs74[0].PerformClick();if(picked.Count!=318)return;deselect.PerformClick();
 next.PerformClick();if(page!=1)return;
 allBtn.PerformClick();if(picked.Count!=318)return;tabs74[1].PerformClick();if(picked.Count!=318)return;tabs74[0].PerformClick();if(picked.Count!=318)return;deselect.PerformClick();if(picked.Count!=0)return;
 tabs74[2].PerformClick();next.PerformClick();allBtn.PerformClick();var processed77=visible72[151];finish77(new List<Candidate>{processed77});if(page!=1||filter74!=2||picked.Count!=317||visible72.Count!=317||picked.Contains(processed77)||last==null)return;tabs74[0].PerformClick();if(catalog.Contains(processed77)||picked.Count!=317)return;deselect.PerformClick(); scan.PerformClick();cancelScan.PerformClick();while(working)await Task.Delay(50);
 if(info.Text.StartsWith("已停止"))testPage=1;Console.WriteLine("paging and stop "+testPage);
 }finally{f.Close();}};}
 var baseSize=f.ClientSize;
 var layout75=f.Controls.Cast<Control>().ToDictionary(c=>c,c=>c.Bounds);
 f.AutoScroll=false;
 var work75=Screen.FromControl(this).WorkingArea;
 int border75=f.Height-f.ClientSize.Height;
 f.MinimumSize=new Size(Math.Min(f.Width,work75.Width),Math.Min(Px(515)+border75,work75.Height));
 Action fit75=()=>{
 int dx=f.ClientSize.Width-baseSize.Width,dy=f.ClientSize.Height-baseSize.Height;
 f.SuspendLayout();
 try{
 foreach(var pair in layout75){
 var c=pair.Key;var b=pair.Value;
 if(c==list2){b.Width+=dx;b.Height+=dy;}
 else if(b.Y>=Px(500)){b.Y+=dy;if(c==total)b.Width+=dx;else if(b.X>=Px(670))b.X+=dx;}
 else if(c==path||c==info||c==search82)b.Width+=dx;
 else if(b.Y<Px(55)&&b.X>Px(510)||c==refs79||c==only72||c==up72||c==clear82)b.X+=dx;
 else continue;
 c.Bounds=b;
 }
 for(int k=0;k<5;k++){
 int l=Px(18)+(f.ClientSize.Width-Px(35))*k/5;
 int w=Px(18)+(f.ClientSize.Width-Px(35))*(k+1)/5-l-Px(6);
 foreach(var c in new[]{tabs74[k],k==0?deselect:picks74[k]})c.SetBounds(l,c.Top,w,c.Height);}
 int free=Math.Max(0,list2.ClientSize.Width-Px(26));
 int[] pct={13,24,9,18,19,17};
 if(!custom100.Contains(list2))for(int i=0;i<6;i++)list2.Columns[i].Width=free*pct[i]/100;
 }finally{f.ResumeLayout();}
 };
 f.ClientSizeChanged+=(sender,args)=>{if(f.WindowState!=FormWindowState.Minimized)fit75();};
 f.Height=Math.Min(work75.Height,Math.Max(f.Height,work75.Height*4/5));
 f.Shown+=(sender,args)=>fit75();fit75();
 var wheel75=new Scroll75(f,list2);Application.AddMessageFilter(wheel75);
 f.Disposed+=(s,e)=>{if(stopClean127==cancel127)stopClean127=null;Application.RemoveMessageFilter(wheel75);if(token!=null)token.Cancel();};if(building080)Mount080(f,"电脑清理");else using(f)f.ShowDialog(this);}}
 static int Regression135(){
 var dir=Directory.CreateDirectory(Path.Combine(home,"check135-"+Guid.NewGuid().ToString("N"))).FullName;
 foreach(var ext in new[]{".wav",".txt"}){
 var original=Path.Combine(dir,"source"+ext);
 File.WriteAllText(original,"content-"+ext);
 File.Copy(original,Path.Combine(dir,"source (1)"+ext));
 File.Copy(original,Path.Combine(dir,"source (2)"+ext));}
 using(var app135=new OKFile()){
 var report=app135.Analyze(dir,true,2,new List<string>(),System.Threading.CancellationToken.None);
 var selected=new HashSet<Candidate>(report.files.Where(x=>Category74(x)==1));
 if(selected.Count!=4||report.files.Count(Locked123)!=2)return 201;
 foreach(var x in selected)ValidateItem(x,new List<string>());
 var first=selected.First();
 Remove77(report,selected,new List<Candidate>{first},2);
 if(selected.Count!=3||report.files.Count(Locked123)!=2)return 202;
 Remove77(report,selected,selected.ToList(),2);
 if(selected.Count!=0||report.files.Count!=2||report.files.Any(x=>!Locked123(x)||Caution123(x)||x.dup76))return 203;
 var src=new FileInfo(Path.Combine(dir,"source.wav"));
 var stamp=src.LastWriteTimeUtc;long bytes=src.Length;
 var target=Path.Combine(dir,"moved.wav");
 try{MoveChecked135(src.FullName,Path.Combine(dir,"source (1).wav"),bytes,stamp);return 204;}catch(IOException){}
 try{MoveChecked135(src.FullName,target,bytes+1,stamp);return 205;}catch(IOException){}
 MoveChecked135(src.FullName,target,bytes,stamp);
 if(File.Exists(src.FullName)||!File.Exists(target))return 206;
 if(DownloadGap122(2)!=0||DownloadGap122(1)!=-1)return 207;
 var lua=Sequential100(new[]{target,Path.Combine(dir,"source (1).wav")},Path.Combine(dir,"report"),0);
 if(!lua.Contains("for i,file in ipairs")||!lua.Contains("track,i-1")||!lua.Contains("D_LENGTH")||!lua.Contains("r.DeleteTrack(track)"))return 208;
 return 0;}
 }
 static int CleanTest(){
 int regression135=Regression135();if(regression135!=0)return regression135;
 var app=new OKFile();
 var demo74=Directory.CreateDirectory(Path.Combine(home,"versions74")).FullName;File.WriteAllText(Path.Combine(demo74,"sound.rpp"),"test");
 foreach(var version in new[]{"1.0","2.0","3.0"})File.WriteAllText(Path.Combine(Directory.CreateDirectory(Path.Combine(demo74,"Tool-"+version+"-win64")).FullName,"Tool.exe"),"test");
 var safe74=new List<string>();var token74=System.Threading.CancellationToken.None;
 var versions92=Directory.CreateDirectory(Path.Combine(home,"versions92")).FullName;
 foreach(var n in new[]{"OKFile-0.5.5-win64","OKFile-0.6.0-win64","OKFile-0.6.1-win64","回包_v1","回包_v2","音效-1.0","音效-2.0","无版本"}){
 var path=Directory.CreateDirectory(Path.Combine(versions92,n)).FullName;
 File.WriteAllText(Path.Combine(path,n.StartsWith("OKFile")?"OKFile.exe":"session.wav"),"demo");}
 foreach(bool deep92 in new[]{false,true}){
 var rep92=app.Analyze(versions92,deep92,2,safe74,token74,false);
 var old92=Browse72(versions92,rep92,safe74,token74).Where(x=>x.empty&&Match76(x,2)).ToArray();
 if(old92.Length!=4||old92.Count(x=>Category74(x)==2)!=1||!old92.Single(x=>Category74(x)==2).p.EndsWith("0.5.5-win64")||old92.Any(x=>x.p.EndsWith("0.6.1-win64")))return 174;
 }
 var packages92=Directory.CreateDirectory(Path.Combine(home,"packages92")).FullName;
 var formats92=new[]{"exe","msi","msix","appx","msixbundle","appxbundle","zip","7z","rar","dmg","pkg","apk","deb","rpm","appimage","cab","tgz"};
 foreach(var ext in formats92)foreach(var tag in new[]{"v1","v1.2","v1.10"})File.WriteAllText(Path.Combine(packages92,"Tool"+tag+"-win64."+ext),tag+ext);
 File.WriteAllText(Path.Combine(packages92,"Toolv5.0-arm64.exe"),"arm");
 var pk92=app.Analyze(packages92,true,2,safe74,token74,true);
 foreach(var ext in formats92){
 var set92=pk92.files.Where(x=>CI.Equals(Path.GetExtension(x.p),"."+ext)&&Match76(x,2)).ToList();
 if(set92.Count!=2||set92.Count(x=>Category74(x)==2)!=1||!set92.Single(x=>Category74(x)==2).p.Contains("Toolv1-win64"))return 176;}
 Console.WriteLine("17 package formats OK");
 var test74=app.Analyze(demo74,false,2,safe74,token74,false).files.SingleOrDefault(x=>x.snapshot74!=null);
 if(test74==null||Category74(test74)!=2||test74.size!=4)return 91;
 ValidateItem(test74,safe74);
 File.WriteAllText(Path.Combine(test74.p,"session.wav"),"test");
 try{ValidateItem(test74,safe74);return 92;}catch(IOException){}
 var check79=app.Analyze(demo74,false,2,safe74,token74,false);if(check79.files.Any(x=>x.snapshot74!=null)||!check79.files.Any(x=>x.browse&&Match76(x,2)))return 93;
  var multi76=Directory.CreateDirectory(Path.Combine(home,"multi76")).FullName;
 var sub76=Directory.CreateDirectory(Path.Combine(multi76,"child")).FullName;
 File.WriteAllText(Path.Combine(multi76,"sound.rpp"),"project");
 foreach(var n in new[]{"1.0","2.0","3.0"})File.WriteAllText(Path.Combine(sub76,"Demo-"+n+".zip"),"same");
 File.WriteAllText(Path.Combine(sub76,"a.wav"),"protected");File.WriteAllText(Path.Combine(sub76,"b.wav"),"protected");
 var rows76=app.Analyze(multi76,true,2,safe74,token74,true).files;
 if(!rows76.Any(x=>Match76(x,1)&&Match76(x,2)&&x.p.EndsWith("1.0.zip"))||rows76.Count(x=>x.audio710&&Category74(x)==1)!=1)return 97;
 var fixture=Path.Combine(home,"mixed");Directory.CreateDirectory(fixture);
 File.WriteAllText(Path.Combine(fixture,"工作.rpp"),"");File.WriteAllText(Path.Combine(fixture,"audio.wav"),"audio");
 for(int i=1;i<=320;i++)File.WriteAllText(Path.Combine(fixture,"Tool-v1."+i+".zip"),"sample"+i);
 var elapsed=Stopwatch.StartNew();var report=app.Analyze(fixture,false,2,new List<string>(),System.Threading.CancellationToken.None,false);
 Console.WriteLine("mixed "+report.examined+" skipped "+report.skips+" candidates "+report.files.Count(x=>!x.keep)+" ms "+elapsed.ElapsedMilliseconds);
 if(report.files.Count!=320||report.skips!=2||report.files.Count(x=>!x.keep)!=318)return 81;
 int suite714=Test714(app,fixture);if(suite714!=0)return suite714;app.testFolder=fixture;app.Cleanup();if(app.testPage!=1)return 83;var cancelled=new System.Threading.CancellationTokenSource();cancelled.Cancel();try{Checksum(Path.Combine(fixture,"audio.wav"),cancelled.Token);return 82;}catch(OperationCanceledException){}
 var baseDir=Path.Combine(home,"clean");Directory.CreateDirectory(baseDir);
 Action<string,string> write=(n,s)=>File.WriteAllText(Path.Combine(baseDir,n),s);
 foreach(var v in new[]{"1.8","1.9","1.10"})write("Demo-v"+v+"-x64.exe",v);
 write("Demo-v1.8-arm64.exe","arm");write("Book.txt","doc");write("Book最终版.txt","doc2");
 write("Art.png","test");write("Art (1).png","test");write("OKFile.previous.zip","abc");
 var locked=Path.Combine(baseDir,"locked");Directory.CreateDirectory(locked);write(@"locked\X.png","test");
 Directory.CreateDirectory(Path.Combine(baseDir,"empty"));
 var session=Path.Combine(baseDir,"project");Directory.CreateDirectory(session);write(@"project\a.rpp","");write(@"project\x.png","test");
 var zip=Path.Combine(baseDir,"Kit.zip");MakeZip(zip,"file.txt");ExtractZip(zip);
 if(!Browse72(session,null,new List<string>(),token74).Any(x=>!x.empty&&x.p.EndsWith("a.rpp")&&x.browse))return 96;var safe=new List<string>{locked};var r=app.Analyze(baseDir,true,2,safe,System.Threading.CancellationToken.None);
 var candidates=r.files.Where(x=>!x.keep).ToList();
 Console.WriteLine(String.Join(",",candidates.Select(x=>Path.GetFileName(x.p))));
 if(candidates.Count!=5||!candidates.Any(x=>x.p.EndsWith("1.8-x64.exe"))||candidates.Any(x=>Under(x.p,locked)||Under(x.p,session)))return 65;
 foreach(var x in candidates)ValidateItem(x,safe);
 var cold=new Cache78(baseDir,true);app.Analyze(baseDir,true,2,safe,token74,true,cold);
 if(cold.read<3||!cold.Save())return 101;
 var warm=new Cache78(baseDir,false);var rerun=app.Analyze(baseDir,true,2,safe,token74,true,warm);
 if(!warm.warm||warm.read!=0||warm.reused!=cold.read||rerun.files.Count!=r.files.Count)return 102;
 write("Art (1).png","diff");File.SetLastWriteTimeUtc(Path.Combine(baseDir,"Art (1).png"),DateTime.UtcNow.AddMinutes(-1));
 var delta=new Cache78(baseDir,false);var changed=app.Analyze(baseDir,true,2,safe,token74,true,delta);
 if(delta.read!=1||changed.files.Any(x=>x.kind=="重复文件")) return 103;
 if(!delta.Save())return 104;
 write("new.png","test");
 var added78=new Cache78(baseDir,false);var addedReport78=app.Analyze(baseDir,true,2,safe,token74,true,added78);
 if(added78.read!=1||!addedReport78.files.Any(x=>x.kind=="重复文件")||!added78.Save())return 105;
 File.Move(Path.Combine(baseDir,"new.png"),Path.Combine(home,"outside78.png"));
 var gone78=new Cache78(baseDir,false);var goneReport78=app.Analyze(baseDir,true,2,safe,token74,true,gone78);
 if(goneReport78.files.Any(x=>x.kind=="重复文件"||x.p.EndsWith("new.png"))||gone78.read!=0)return 106;
 var doc=candidates.First(x=>x.doc);if(!File.Exists(ArchiveDoc(doc)))return 66;
 var duplicates77=candidates.Where(x=>x.kind=="重复文件").ToList();
 var picks77=new HashSet<Candidate>(candidates);
 Remove77(r,picks77,duplicates77.Concat(new[]{doc}).ToList(),2);
 if(r.files.Any(x=>Match76(x,1))||!r.files.Any(x=>Match76(x,2))||picks77.Count!=3||r.files.Contains(doc))return 98;
 write(@"Kit\file.txt","tampered");if(Verified(zip,safe))return 67;
 var guard=new CleanGuard{Valid=()=>true};if(guard.PreDeleteItem(0,IntPtr.Zero)==0||guard.PreDeleteItem(128,IntPtr.Zero)!=0)return 68;
 Console.WriteLine("cleanup OK");return 0;}


}
[ComImport,Guid("947aab5f-0a5c-4c13-b4d6-4bf7836fc9f8"),InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
interface ICleanOp{
 void Advise();void Unadvise();void Flags(uint flags);void Msg();void Dialog();void Properties();void Owner();void Apply();void ApplyMany();void Rename();void RenameMany();void Move();void MoveMany();void Copy();void CopyMany();
 void DeleteItem(IntPtr item,[MarshalAs(UnmanagedType.Interface)]ICleanSink sink);void DeleteItems();void NewItem();void PerformOperations();void GetAnyOperationsAborted([MarshalAs(UnmanagedType.Bool)]out bool value);}
[ComVisible(true),Guid("04b0f1a7-9490-44bc-96e1-4296a31252e2"),InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
public interface ICleanSink{
 void StartOperations();void FinishOperations(int hr);
 void PreRenameItem(uint f,IntPtr a,IntPtr b);void PostRenameItem(uint f,IntPtr a,IntPtr b,int hr,IntPtr c);
 void PreMoveItem(uint f,IntPtr a,IntPtr b,IntPtr c);void PostMoveItem(uint f,IntPtr a,IntPtr b,IntPtr c,int hr,IntPtr d);
 void PreCopyItem(uint f,IntPtr a,IntPtr b,IntPtr c);void PostCopyItem(uint f,IntPtr a,IntPtr b,IntPtr c,int hr,IntPtr d);
 [PreserveSig]int PreDeleteItem(uint f,IntPtr a);void PostDeleteItem(uint f,IntPtr a,int hr,IntPtr b);
 void PreNewItem(uint f,IntPtr a,IntPtr b);void PostNewItem(uint f,IntPtr a,IntPtr b,IntPtr c,uint n,int hr,IntPtr d);
 void UpdateProgress(uint a,uint b);void ResetTimer();void PauseTimer();void ResumeTimer();}
[ComVisible(true),ClassInterface(ClassInterfaceType.None)]
public class CleanGuard:ICleanSink{
 public Func<bool> Valid;public bool checkedBin;
 public void StartOperations(){} public void FinishOperations(int hr){}
 public void PreRenameItem(uint f,IntPtr a,IntPtr b){} public void PostRenameItem(uint f,IntPtr a,IntPtr b,int hr,IntPtr c){}
 public void PreMoveItem(uint f,IntPtr a,IntPtr b,IntPtr c){} public void PostMoveItem(uint f,IntPtr a,IntPtr b,IntPtr c,int hr,IntPtr d){}
 public void PreCopyItem(uint f,IntPtr a,IntPtr b,IntPtr c){} public void PostCopyItem(uint f,IntPtr a,IntPtr b,IntPtr c,int hr,IntPtr d){}
 public int PreDeleteItem(uint f,IntPtr a){checkedBin=(f&0x80)!=0&&Valid();return checkedBin?0:unchecked((int)0x80004004);}
 public void PostDeleteItem(uint f,IntPtr a,int hr,IntPtr b){}
 public void PreNewItem(uint f,IntPtr a,IntPtr b){}public void PostNewItem(uint f,IntPtr a,IntPtr b,IntPtr c,uint n,int hr,IntPtr d){}
 public void UpdateProgress(uint a,uint b){}public void ResetTimer(){}public void PauseTimer(){}public void ResumeTimer(){}}



















