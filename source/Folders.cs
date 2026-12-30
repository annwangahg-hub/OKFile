using System;
using System.IO;
using System.Linq;
using System.Drawing;
using System.Windows.Forms;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Text.RegularExpressions;
partial class OKFile{
 static Version FolderVersion131(DirectoryInfo d,Version label){
 try{
 var m=Regex.Match(d.Name,@"^([\p{L}][\p{L}\d ._-]*?)[ _.-]+[vV]?\d+\.\d+");
 if(!m.Success)return label;
 string file=Path.Combine(d.FullName,m.Groups[1].Value+".exe");
 if(!File.Exists(file)||(File.GetAttributes(file)&(FileAttributes.ReparsePoint|FileAttributes.Offline))!=0)return label;
 var info=System.Diagnostics.FileVersionInfo.GetVersionInfo(file);
 Version v;
 if(Version.TryParse(info.FileVersion,out v)&&v.Major+v.Minor+Math.Max(0,v.Build)>0){
 if(v.Revision==0&&v.Build>=0)v=new Version(v.Major,v.Minor,v.Build);
 return v;}
 }catch(Exception){}
 return label;
 }
 class Folder62{public string path,key,reason;public Version v;public bool old,older79;}
 static List<Folder62> Folders62(IEnumerable<DirectoryInfo> dirs,int count,List<string> safe){
 var rows=new List<Folder62>();
 foreach(var dir in dirs)try{
 if((dir.Attributes&(FileAttributes.ReparsePoint|FileAttributes.Hidden|FileAttributes.System|FileAttributes.Offline))!=0)continue;
 Version v;string key=Software(dir.Name+".zip",out v);if(key==""||v==null||Regex.IsMatch(dir.Name,@"(?i)(?:\.part|\.tmp|\.download)$"))continue;
 rows.Add(new Folder62{path=dir.FullName,key=key,v=FolderVersion131(dir,v)});
 }catch(IOException){}catch(UnauthorizedAccessException){}
 var review=new List<Folder62>();
 foreach(var group in rows.GroupBy(x=>x.key,CI)){
 var recent=group.Select(x=>x.v).Distinct().OrderByDescending(x=>x).Take(count).ToList();
 if(group.All(x=>recent.Contains(x.v)))continue;
 bool software=false;
 foreach(var x in group.OrderByDescending(x=>x.v)){
 bool locked=Blocked(x.path,safe)||safe.Any(p=>Under(p,x.path));
 string reason135="目录位于保护范围内或包含受保护路径";
 bool known=File.Exists(Path.Combine(x.path,"manifest.json"))||Regex.IsMatch(x.path.Substring(x.path.LastIndexOf('\\')+1),@"(?i)(?:^OKFile[-_ ]|[-_ ](?:win(?:dows)?(?:32|64)?|macos|linux|portable|x64|arm64)(?:[-_ ]|$))");
 bool personal=false;
 if(!locked)try{foreach(var p in new DirectoryInfo(x.path).EnumerateFileSystemInfos()){
 if(Project(p.FullName)){reason135="包含工程文件 "+p.Name;locked=true;break;}
 if((p.Attributes&FileAttributes.ReparsePoint)!=0){reason135="包含链接 "+p.Name;locked=true;break;}
 if(p is FileInfo&&Regex.IsMatch(p.Name,@"(?i)\.(exe|dll|msi|appimage)$"))known=true;
 if(Media(p.Name)||OfficeDoc(p.Name)||Regex.IsMatch(p.Name,@"(?i)\.(db|sqlite|ini|json|bak|rpp|wav|flac|mp3|png|jpg|pdf|docx|xlsx)$"))personal=true;
 }}catch{reason135="无法完整读取目录，刷新后重试";locked=true;}
 software|=known;
 x.older79=!recent.Contains(x.v);x.old=x.older79&&!locked;
 x.reason=locked?reason135:!x.old?"保留新版":personal?"旧版 · 含数据，请核对":"旧版 · 检查后可删除";
 }
 if(software&&group.Any(x=>x.older79))review.AddRange(group.OrderByDescending(x=>x.v));
 }
 return review;}
 void ShowFolders62(Form owner,List<Folder62> rows){
 using(var f=Window6("已解压的软件版本",820,450)){
 var title=new Label{Text="发现 "+rows.Count(x=>x.old)+" 个旧版文件夹    ·    请检查个人文件、配置和备份后再删除。\r\n双击定位到资源管理器。这里只提醒，不会自动移除文件夹。",Dock=DockStyle.Top,Height=Px(70),Padding=new Padding(Px(12))};
 var lv=new ListView{View=View.Details,FullRowSelect=true,HideSelection=false,MultiSelect=false,Dock=DockStyle.Fill};
 lv.Columns.Add("文件夹",Px(248));lv.Columns.Add("版本",Px(80));lv.Columns.Add("建议",Px(185));lv.Columns.Add("完整路径",Px(450));
 foreach(var x in rows)lv.Items.Add(new ListViewItem(new[]{Path.GetFileName(x.path),x.v.ToString(),x.reason,x.path}){Tag=x,ForeColor=x.old?Color.FromArgb(164,53,95):Color.SeaGreen});
 Action locate=()=>{if(lv.SelectedItems.Count>0)Locate6(((Folder62)lv.SelectedItems[0].Tag).path);};
 lv.DoubleClick+=(s,e)=>locate();var bar=new FlowLayoutPanel{Dock=DockStyle.Bottom,Height=Px(54),FlowDirection=FlowDirection.RightToLeft};
 B6(bar,"定位所选文件夹",locate);B6(bar,"关闭",f.Close);
 f.Controls.AddRange(new Control[]{lv,title,bar});if(rows.Count>0)lv.Items[Math.Max(0,rows.FindIndex(x=>x.old))].Selected=true;
 f.Shown+=(s,e)=>lv.Focus();f.ShowDialog(owner);
 }}
 string folderState62="";bool checking62;
 async void Poll62(string[] dirs,int id){
 if(checking62||!remind||!enabledZip||!starting)return;checking62=true;
 try{int count=retain;var safe=new List<string>(lockedPaths);
 var rows=await Task.Run(()=>{
 var result=new List<Folder62>();List<string> guards=null;
 foreach(var p in dirs.Distinct(CI))try{
 if(Reparse(p)||Blocked(p,safe)||Directory.EnumerateFileSystemEntries(p).Any(Project))continue;
 var matches=new DirectoryInfo(p).EnumerateDirectories().Where(x=>Regex.IsMatch(x.Name,@"\d+\.\d+")).ToList();
 if(matches.Count<=count)continue;
 if(guards==null)guards=Exclusions();result.AddRange(Folders62(matches,count,guards));
 }catch(IOException){}catch(UnauthorizedAccessException){}
 return result;});
 if(halt||IsDisposed||!remind||generation!=id)return;
 string key=String.Join("|",rows.Where(x=>x.old).Select(x=>x.path).OrderBy(x=>x,CI));
 if(key==folderState62)return;folderState62=key;if(key=="")return;
 string msg=rows.Count(x=>x.old)+" 个已解压旧版文件夹 · 打开电脑清理扫描查看";
 Record(msg);Toast(msg,"旧版文件夹提醒");
 }catch(Exception e){if(!halt)status.Text=e.Message;}finally{checking62=false;}}
}
