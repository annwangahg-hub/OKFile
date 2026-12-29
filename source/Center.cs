using System;
using System.Collections.Generic;
using System.IO;
using System.Drawing;
using System.Windows.Forms;
using System.Linq;
using System.Threading.Tasks;
using System.Diagnostics;
using System.Text;
using System.Text.RegularExpressions;
using System.Security.Cryptography;
partial class OKFile {
 const string NoAsk="不询问导入REAPER", NoZipAsk="关闭下载中心回收提示";
 static bool Importable(string p){return Regex.IsMatch(p,@"(?i)\.(wav|wave|bwf|aif|aiff|flac|ogg|mp3|m4a|opus|mp4|mov|avi|mkv|webm|mid|midi)$");}
 static string Source713(string p,string origin){
 if(Regex.IsMatch(p,@"(?i)\\(wxwork|wecom|filerecv|企业微信)\\"))return "企业微信";
 if(Regex.IsMatch(p,@"(?i)\\(wechat files|wechat|xwechat_files|filestorage|微信|msg\\file)\\"))return "微信";
 return origin=="浏览器"||origin.Contains("https://")||origin.Contains("http://")||CI.Equals(Path.GetDirectoryName(p),DefaultDownloads())?"浏览器":"其他";
 }
 static bool Date713(DateTime day,int index,DateTime now){
 int age=(now.Date-day.Date).Days;return index==0||index==1&&age==0||index==2&&age==1||index==3&&age>=0&&age<7||index==4&&age>=0&&age<30;
 }
 static ProcessStartInfo Reaper713(string path){
 string p=Path.GetFullPath(path);
 if(!Importable(p)||!File.Exists(p)||!SafeNode(new FileInfo(p)))throw new IOException("请选可读取的音频、视频或 MIDI 文件。");
 string exe=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles),"REAPER (x64)","reaper.exe");
 if(!File.Exists(exe))throw new IOException("未找到 REAPER (x64)，请检查安装目录。");
 return new ProcessStartInfo(exe,"-nonewinst "+Q(p)){UseShellExecute=false};
 }
 static int Running715(){
 int found=0,session;using(var self=Process.GetCurrentProcess())session=self.SessionId;
 foreach(var proc in Process.GetProcessesByName("reaper"))using(proc){
 try{if(proc.SessionId!=session)continue;if(found!=0)return -1;found=proc.Id;}catch(InvalidOperationException){}catch(System.ComponentModel.Win32Exception){return -1;}
 }
 return found;
 }
 static string Literal715(string path){
 return "'"+String.Concat(Encoding.UTF8.GetBytes(path).Select(b=>"\\"+b.ToString("D3",System.Globalization.CultureInfo.InvariantCulture)))+"'";
 }
 static string Top715(string media,string result){
 return "local file="+Literal715(media)+"\nlocal report="+Literal715(result)+"\nlocal name="+Literal715(Path.GetFileNameWithoutExtension(media))+@"
local r=reaper
local function done(msg)
 local out=io.open(report,'w')
 if out then out:write(msg) out:close() end
end
if r.GetPlayState() & 4 ~= 0 then done('recording') return end
if not r.file_exists(file) then done('missing') return end
local project=r.EnumProjects(-1,'')
local cursor=r.GetCursorPositionEx(project)
local before=r.CountTracks(project)
local track=nil
r.Undo_BeginBlock2(project)
r.PreventUIRefresh(1)
local ok,err=pcall(function()
 r.InsertTrackAtIndex(0,false)
 if r.CountTracks(project)~=before+1 then error('track') end
 track=assert(r.GetTrack(project,0))
 r.GetSetMediaTrackInfo_String(track,'P_NAME',name,true)
 r.InsertMedia(file,512)
 if r.CountTrackMediaItems(track)<1 then error('media') end
 local item=assert(r.GetTrackMediaItem(track,0))
 r.SetMediaItemInfo_Value(item,'D_POSITION',cursor)
 r.UpdateItemInProject(item)
end)
if not ok and track and r.ValidatePtr2(project,track,'MediaTrack*') and r.CountTrackMediaItems(track)==0 then r.DeleteTrack(track) end
r.SetEditCurPos2(project,cursor,false,false)
r.PreventUIRefresh(-1)
r.TrackList_AdjustWindows(false)
r.UpdateArrange()
r.Undo_EndBlock2(project,'OKFile - import to top track',-1)
done(ok and 'ok' or 'failed')
";
 }
 [System.Runtime.InteropServices.DllImport("user32.dll")]static extern bool SetForegroundWindow(IntPtr h);
 [System.Runtime.InteropServices.DllImport("user32.dll")]static extern bool IsIconic(IntPtr h);
 [System.Runtime.InteropServices.DllImport("user32.dll")]static extern bool ShowWindowAsync(IntPtr h,int how);
 static IntPtr ImportWindow90(int pid,string exe){
 try{using(var proc=Process.GetProcessById(pid)){
 int owner;var h=proc.MainWindowHandle;
 if(h!=IntPtr.Zero&&GetWindowThreadProcessId(h,out owner)!=0&&owner==pid&&CI.Equals(proc.MainModule.FileName,exe))return h;
 }}catch(ArgumentException){}catch(InvalidOperationException){}catch(System.ComponentModel.Win32Exception){}
 return IntPtr.Zero;
 }
 Form ImportResult90(string answer,string file,bool temp,int pid,string exe){
 if(answer!="ok")throw new IOException("导入未完成，请检查文件格式和当前工程。");
 if(halt||IsDisposed||Disposing)return null;
 var tip=new PassiveTip{FormBorderStyle=FormBorderStyle.None,ShowInTaskbar=false,StartPosition=FormStartPosition.Manual,TopMost=true,BackColor=Color.FromArgb(231,216,219),ClientSize=new Size(Px(410),Px(112))};
 bool simulation=pid==System.Diagnostics.Process.GetCurrentProcess().Id;
 if(simulation){tip.Opacity=0;tip.TopMost=false;}
 var h=ImportWindow90(pid,exe);
 var area=(h==IntPtr.Zero?Screen.FromControl(this):Screen.FromHandle(h)).WorkingArea;
 tip.Location=new Point(area.Right-tip.Width-18,area.Bottom-tip.Height-18);
 var label=new Label{Text=(simulation?"测试模拟 · 未导入 · ":"REAPER 导入成功 · ")+(temp?"临时工程":"当前工程")+"最上方新轨\r\n点击查看 REAPER\r\n"+Path.GetFileName(file),Dock=DockStyle.Fill,Padding=new Padding(12),Font=Font,AutoEllipsis=true,UseMnemonic=false,Cursor=Cursors.Hand};
 tip.Controls.Add(label);
 var timer=new System.Windows.Forms.Timer{Interval=150};int ticks=0;
 Func<bool> focus=()=>{
 if(simulation)return false;
 var target=ImportWindow90(pid,exe);
 if(target==IntPtr.Zero)return false;
 if(IsIconic(target))ShowWindowAsync(target,9);
 return GetForegroundWindow()==target&&!IsIconic(target)||SetForegroundWindow(target)&&!IsIconic(target);
 };
 tip.FormClosed+=(s,e)=>timer.Dispose();
 label.Click+=(s,e)=>{ticks=0;if(focus())tip.Close();};
 timer.Tick+=(s,e)=>{
 if(halt||IsDisposed||++ticks>=28){tip.Close();return;}
 if(ticks<4&&focus())ticks=4;
 };
 tip.Show();if(focus())ticks=4;timer.Start();return tip;
 }
 readonly HashSet<string> sending715=new HashSet<string>(CI);
 void Send713(string p){Send080(p,false);}
 async void Send080(string p,bool temp){
 if(!sending715.Add(p))return;
 string script=null,result=null;
 try{
 var command=Reaper713(p);int pid=Running715();
 if(!temp&&pid<0)throw new IOException("检测到多个 REAPER 实例，请保留一个目标实例或手动拖入。");
 if(!temp&&pid==0){if(MessageBox.Show("是否新建 REAPER 临时工程并导入？","REAPER 尚未运行",MessageBoxButtons.YesNo,MessageBoxIcon.Question,MessageBoxDefaultButton.Button2)!=DialogResult.Yes)return;temp=true;}
 if(!temp)using(var target=Process.GetProcessById(pid)){
 if(target.MainWindowHandle==IntPtr.Zero||!CI.Equals(target.MainModule.FileName,command.FileName))throw new IOException("请等待默认安装的 REAPER 完成启动，或从下载中心手动拖入。");
 }
 string root=Path.Combine(home,"ReaperImport");Directory.CreateDirectory(root);
 if(Reparse(root))throw new IOException("导入目录不可用");
 script=Path.Combine(root,Guid.NewGuid().ToString("N")+".lua");result=script+".result";
 string lua=Top715(Path.GetFullPath(p),result);
 if(temp){
 string dir=Path.Combine(home,"TempProjects",DateTime.Now.ToString("yyyyMMdd-HHmmss")+"-"+Guid.NewGuid().ToString("N").Substring(0,8));
 Directory.CreateDirectory(dir);if(Reparse(dir))throw new IOException("临时工程目录不可用");
 string rpp=Path.Combine(dir,"OKFile.rpp");
 File.WriteAllText(rpp,"<REAPER_PROJECT 0.1 \"7.0/x64\" 0\r\n  SAMPLERATE 48000 1 0\r\n>\r\n",new UTF8Encoding(false));
 lua=lua.Replace("local cursor=", "local _,actual=r.EnumProjects(-1,'')\nif actual:lower()~="+Literal715(rpp.ToLowerInvariant())+" or r.CountTracks(project)>0 then done('wrong') return end\nlocal cursor=").Replace("done(ok and", "if ok then r.Main_SaveProject(project,false) end\ndone(ok and");
 command.Arguments="-newinst "+Q(rpp)+" "+Q(script);
 }else{
 if(Running715()!=pid)throw new IOException("REAPER 已切换，请重新选择导入。");
 command.Arguments="-nonewinst "+Q(script);
 }
 File.WriteAllText(script,lua,new UTF8Encoding(false));
 using(var proc=Process.Start(command)){if(temp){if(proc==null)throw new IOException("未能启动 REAPER");pid=proc.Id;}}
 for(int i=0;i<(temp?600:150);i++){
 await Task.Delay(100);
 if(File.Exists(result)){
 string answer;try{answer=File.ReadAllText(result);}catch(IOException){continue;}
 if(answer=="")continue;
 if(answer=="recording")throw new IOException("REAPER 正在录音，未导入。请在录音结束后从下载中心重试。");
 
 ImportResult90(answer,p,temp,pid,command.FileName);return;
 }}
 throw new IOException("未收到 REAPER 确认，请先查看工程，避免重复导入。");
 }catch(Exception ex){if(!halt)MessageBox.Show(ex.Message,"REAPER 导入");}
 finally{sending715.Remove(p);foreach(var f in new[]{script,result})if(f!=null)try{File.Delete(f);}catch(IOException){}catch(UnauthorizedAccessException){}}
 }
 int history713;
 void Log713(string path,string action,string detail,DateTime at){
 Push6("downloads6",String.Join("\t",at.ToString("yyyy-MM-dd HH:mm:ss"),action,path,detail.Replace('\t',' ').Replace('\n',' ').Replace('\r',' ')));history713++;
 }
 static bool DownloadPath82(string path){
 if(string.IsNullOrWhiteSpace(path)||path.IndexOfAny(Path.GetInvalidPathChars())>=0)return false;
 try{return !string.IsNullOrEmpty(Path.GetFileName(path))&&Path.GetDirectoryName(path)!=null;}
 catch(ArgumentException){return false;}catch(NotSupportedException){return false;}catch(PathTooLongException){return false;}
 }
 void Center713(TabControl tabs){
 var tab=new TabPage("下载中心"){BackColor=BackColor};tabs.TabPages.Add(tab);tabs.SelectedTab=tab;
 var origins=Read6("downloadOrigins713");
 var top=new FlowLayoutPanel{Dock=DockStyle.Top,Height=Px(43),Padding=new Padding(4)};
 var bar=new FlowLayoutPanel{Dock=DockStyle.Bottom,Height=Px(49)};
 var list=new ListView{Dock=DockStyle.Fill,View=View.Details,FullRowSelect=true,HideSelection=false,MultiSelect=false,ShowItemToolTips=true};
 tab.Controls.Add(list);tab.Controls.Add(top);tab.Controls.Add(bar);
 list.Columns.Add("时间",Px(136));list.Columns.Add("来源",Px(80));list.Columns.Add("文件名",Px(275));list.Columns.Add("状态",Px(100));list.Columns.Add("路径",Px(380));
 Func<string[],ComboBox> combo=items=>{var b=new ComboBox{DropDownStyle=ComboBoxStyle.DropDownList,Width=Px(125)};b.Items.AddRange(items);b.SelectedIndex=0;top.Controls.Add(b);return b;};
 var time=combo(new[]{"全部时间","今天","昨天","最近 7 天","最近 30 天"});var src=combo(new[]{"全部来源","浏览器","微信","企业微信","其他"});
 var offline=new CheckBox{Text="仅离线新增",AutoSize=true};top.Controls.Add(offline);
 var count=new Label{AutoSize=true,Padding=new Padding(5)};top.Controls.Add(count);
 Func<string> pick=()=>list.SelectedItems.Count==0?null:list.SelectedItems[0].Tag as string;
 int version=-1;
 Action reload=()=>{
 string prior=pick();var seen=new HashSet<string>(CI);list.BeginUpdate();try{list.Items.Clear();
 foreach(var line in Read6("downloads6")){
 var a=line.Split('\t');DateTime stamp;if(a.Length<3||!DownloadPath82(a[2])||!DateTime.TryParse(a[0],out stamp)||!seen.Add(a[2]))continue;
 string name=Source713(a[2],a.Length>3?a[3]:"");foreach(var entry in origins){var pair=entry.Split((char)9);if(pair.Length==2&&Under(a[2],pair[0])){name=pair[1];break;}}
 if(!Date713(stamp,time.SelectedIndex,DateTime.Now)||src.SelectedIndex>0&&src.Text!=name||offline.Checked&&a[1]!="离线新增")continue;
 var row=new ListViewItem(new[]{stamp.ToString("MM-dd HH:mm:ss"),name,Path.GetFileName(a[2]),a[1],a[2]}){Tag=a[2],ToolTipText=a[2]};
 if(a[1]=="离线新增")row.BackColor=Color.MistyRose;
 list.Items.Add(row);if(CI.Equals(prior,a[2]))row.Selected=true;
 }
 count.Text=list.Items.Count+" 项 · 单击播放 / 空格预览";version=history713;
 }finally{list.EndUpdate();}};
 time.SelectedIndexChanged+=(s,e)=>reload();src.SelectedIndexChanged+=(s,e)=>reload();offline.CheckedChanged+=(s,e)=>reload();
 Action<Action<string>> use=fn=>{var p=pick();if(p==null||!File.Exists(p)){MessageBox.Show(tab,"请选中一个仍在原路径的文件。");return;}try{fn(p);}catch(Exception ex){MessageBox.Show(tab,ex.Message);}};
 ClickList080(list,i=>list.Items[i].Tag as string);
 list.KeyDown+=(s,e)=>{if(e.KeyCode==Keys.Space){e.SuppressKeyPress=true;use(Peek);}};list.DoubleClick+=(s,e)=>{if(!ClickFile080(pick()))use(Locate6);};
 list.ItemDrag+=(s,e)=>use(p=>list.DoDragDrop(new DataObject(DataFormats.FileDrop,new[]{p}),DragDropEffects.Copy));
 B6(bar,"预览",()=>use(Peek));B6(bar,"定位",()=>use(Locate6));
 B6(bar,"导入 REAPER",()=>use(Send713)).BackColor=Color.FromArgb(233,210,219);
 B6(bar,"解压",()=>use(p=>{if(Regex.IsMatch(p,@"(?i)\.(zip|rar|7z)$"))Unpack6(p);else MessageBox.Show(tab,"请选择压缩包");}));
 B6(bar,"核对并回收 ZIP",()=>use(ZipReview6));
 var timer=new Timer{Interval=600};timer.Tick+=(s,e)=>{if(!moving82&&!tab.IsDisposed&&tab.Visible&&version!=history713&&tabs.SelectedTab==tab)reload();};tab.Disposed+=(s,e)=>timer.Dispose();reload();timer.Start();
 }
 readonly List<Form> tips713=new List<Form>();
 void Ask713(string p){
 if(!notifyZip||halt||opts6.Contains(NoAsk)||!Importable(p))return;
 int target715=Running715();bool open715=target715>0;
 var f=new PassiveTip{Text="下载完成 · 是否新建 REAPER 临时工程？",Icon=Icon,Font=Font,TopMost=true,ShowInTaskbar=false,StartPosition=FormStartPosition.Manual,BackColor=BackColor,ClientSize=new Size(Px(open715?535:390),Px(95))};
 var bar=new FlowLayoutPanel{Dock=DockStyle.Bottom,Height=Px(48)};
 f.Controls.Add(bar);f.Controls.Add(new Label{Text=Path.GetFileName(p),UseMnemonic=false,AutoEllipsis=true,Dock=DockStyle.Top,Padding=new Padding(7),Height=Px(41)});
 B6(bar,"是，新建临时工程",()=>{Send080(p,true);f.Close();}).BackColor=Color.FromArgb(233,210,219);
 if(open715)B6(bar,"导入当前工程最上方",()=>{if(target715!=Running715()){MessageBox.Show("REAPER 的运行状态已改变，请从下载中心重新选择导入。");f.Close();return;}Send713(p);f.Close();}).BackColor=Color.FromArgb(233,210,219);
 B6(bar,"预览",()=>Peek(p));B6(bar,"否",()=>f.Close());
 var area=Screen.FromControl(this).WorkingArea;
 Action arrange=()=>{int bottom=area.Bottom-12;foreach(var tip in tips713){tip.Location=new Point(area.Right-tip.Width-12,bottom-tip.Height);bottom-=tip.Height+6;}};
 if(tips713.Count>=3)tips713.Last().Close();tips713.Insert(0,f);arrange();
 var t=new Timer{Interval=22000};t.Tick+=(s,e)=>f.Close();f.FormClosed+=(s,e)=>{t.Dispose();tips713.Remove(f);arrange();};f.Show();t.Start();
 }
 string Base713(string folder){
 using(var sha=SHA256.Create())return Local("watch-"+BitConverter.ToString(sha.ComputeHash(Encoding.UTF8.GetBytes(folder.ToUpperInvariant()))).Replace("-",""));
 }
 static void Save713(string target,IEnumerable<string> files){
 Directory.CreateDirectory(Path.GetDirectoryName(target));var tmp=target+"."+Guid.NewGuid().ToString("N");
 File.WriteAllLines(tmp,files);if(File.Exists(target))File.Replace(tmp,target,null);else File.Move(tmp,target);
 }
 async Task Initial713(string folder,Dictionary<string,string> snap,int id){
 string target=Base713(folder);
 var delivered=new HashSet<string>(Read6("downloads6").Select(line=>line.Split((char)9)).Where(a=>a.Length>=4&&a[3].StartsWith("pending:")).Select(a=>a[2]+"\t"+a[3].Split((char)32)[0].Substring(8)),CI);
 var lines=await Task.Run(()=>{
 if(!File.Exists(target))return new string[0];
 var prior=new HashSet<string>(File.ReadAllLines(target),CI);
 return snap.Keys.Where(p=>!prior.Contains(p)&&!delivered.Contains(p+"\t"+snap[p])&&MatchRule(p,rules)[3]!="跳过").OrderByDescending(p=>File.GetLastWriteTimeUtc(p)).Take(500).Select(p=>String.Join("\t",File.GetLastWriteTime(p).ToString("yyyy-MM-dd HH:mm:ss"),"离线新增",p,Source713(p,Origin6(p))=="浏览器"?"浏览器":"")).ToArray();});
 if(id!=generation||halt)return;
 if(lines.Length>0){
 Write6("downloads6",lines.Concat(Read6("downloads6")));history713++;
 Record("离线新增 "+lines.Length+" 项，请到下载中心查看");if(notifyZip)Toast("下载中心 · 离线新增 "+lines.Length+" 项，未自动解压或导入","离线下载");
 }
 await Task.Run(()=>Save713(target,snap.Keys));
 }
 readonly Dictionary<string,string> early713=new Dictionary<string,string>(CI);
 readonly HashSet<string> pending713=new HashSet<string>(CI);
 static string Stamp713(string path){var fi=new FileInfo(path);return fi.Length+"-"+fi.LastWriteTimeUtc.Ticks;}
 async void Early713(string folder,string path,int id){
 if(halt||paused6||generation!=id||!notifyZip||!pending713.Add(path))return;
 try{
 if(Regex.IsMatch(Path.GetFileName(path),@"(?i)^(\.|~)|\.(crdownload|download|part|partial|tmp|temp|aria2|opdownload)$")||MatchRule(path,rules)[3]=="跳过")return;
 string stamp=await Task.Run(()=>{var parent=Path.GetDirectoryName(path);if(!WatchFolders73(new DirectoryInfo(folder)).Any(x=>CI.Equals(x.FullName,parent)))return null;return Stamp713(path);});
 if(stamp==null)return;
 for(int i=0;i<100;i++){
 await Task.Delay(320);if(halt||generation!=id||paused6)return;
 var ready=await Task.Run(()=>{try{var f=new FileInfo(path);if(f.Length==0||!SafeNode(f)||(f.Attributes&(FileAttributes.Hidden|FileAttributes.Offline|FileAttributes.System))!=0)return null;
 using(File.Open(path,FileMode.Open,FileAccess.Read,FileShare.None))return Stamp713(path);}catch(IOException){return null;}});
 if(ready==null)continue;if(ready!=stamp){stamp=ready;continue;}
 if(halt||id!=generation||!notifyZip||paused6)return;
 string old;if(early713.TryGetValue(path,out old)&&old==ready)return;
 early713[path]=ready;Log713(path,"已接收","pending:"+ready+" "+Origin6(path),DateTime.Now);
 if(Importable(path)&&!opts6.Contains(NoAsk))Ask713(path);else Card713(path,"",null,true);
 return;
 }
 }catch(Exception){}finally{pending713.Remove(path);}
 }
 void Fast713(string folder,int id,List<FileSystemWatcher> watchers){
 try{
 var w=new FileSystemWatcher(folder){IncludeSubdirectories=true,NotifyFilter=NotifyFilters.FileName};
 watchers.Add(w);Action<string> send=p=>{if(halt||id!=generation)return;
 var rel=p.Substring(folder.TrimEnd('\\').Length+1);
 if(rel.Contains("\\")&&!Regex.IsMatch(rel,@"(?i)^(?:\d+\\Cache\\File\\)?20\d\d[-_]\d\d\\[^\\]+$"))return;
 try{BeginInvoke(new Action(()=>Early713(folder,p,id)));}catch(InvalidOperationException){}};
 w.Created+=(s,e)=>send(e.FullPath);w.Renamed+=(s,e)=>send(e.FullPath);w.EnableRaisingEvents=true;
 }catch(Exception){Record("实时提醒不可用，继续轮询 "+folder);}
 }
 static int CenterTest713(){
 var day=new DateTime(2026,12,28);
 if(!Date713(day.AddDays(-1),2,day)||Date713(day.AddDays(-7),3,day)||!Date713(day.AddDays(-29),4,day))return 110;
 if(Source713(@"H:\wxwork\WXWork\12\Cache\File\2026-12\a.wav","")!="企业微信"||Source713(@"C:\xwechat_files\msg\file\a.zip","")!="微信")return 111;
 if(Importable("file.lua")||!Importable("音效 1.WAV")||!Importable("test.mp4"))return 112;
 var dir=Path.Combine(home,"probe713");Directory.CreateDirectory(dir);
 var p=Path.Combine(dir,"音 效.wav");File.WriteAllText(p,"fixture");
 string check=Top715(p,Path.Combine(dir,"test.result"));if(!check.Contains("r.InsertTrackAtIndex(0,false)")||!check.Contains("r.InsertMedia(file,512)")||!check.Contains("r.Undo_EndBlock2")||check.Contains(p)||Literal715("a'b")!=@"'\097\039\098'")return 116;
 var state=Path.Combine(dir,"state");Save713(state,new[]{"one"});Save713(state,new[]{"two"});if(File.ReadAllLines(state).Single()!="two")return 113;
 if(File.Exists(@"C:\Program Files\REAPER (x64)\reaper.exe")&&Reaper713(p).Arguments!="-nonewinst "+Q(p))return 114;
 return 0;
 }
}






