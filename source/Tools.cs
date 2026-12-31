using System;
using System.IO;
using System.Linq;
using System.Drawing;
using System.Drawing.Imaging;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Diagnostics;
using System.Text.RegularExpressions;
using System.Text;
using System.IO.Compression;
using System.Runtime.InteropServices;
using Token7=System.Threading.CancellationToken;
partial class OKFile{
 [StructLayout(LayoutKind.Sequential)]
 struct SelectState714{public uint mask;public int index,sub;public uint state,stateMask;}
 [DllImport("user32.dll",EntryPoint="SendMessageW")]
 static extern IntPtr SelectMessage714(IntPtr h,int msg,IntPtr index,ref SelectState714 state);
 static void SelectRows714(ListView view){
 if(!view.MultiSelect||view.Items.Count==0)return;
 var state=new SelectState714{state=2,stateMask=2};
 SelectMessage714(view.Handle,0x102B,new IntPtr(-1),ref state);
 }
 static void Keys714(ListView view){
 view.KeyDown+=(sender,e)=>{if(e.KeyData==(Keys.Control|Keys.A)){e.SuppressKeyPress=true;SelectRows714(view);}};
 }
 static void Simulate714(Control control){
 typeof(Control).GetMethod("OnKeyDown",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic).Invoke(control,new object[]{new KeyEventArgs(Keys.Control|Keys.A)});
 }
 static IEnumerable<Control> Children714(Control c){
 foreach(Control child in c.Controls){yield return child;foreach(var nested in Children714(child))yield return nested;}
 }
 static int Test714(OKFile app,string dir){
 using(var host=new Form()){
 var v=new ListView{VirtualMode=true,MultiSelect=true};v.RetrieveVirtualItem+=(s,e)=>e.Item=new ListViewItem("test");host.Controls.Add(v);v.VirtualListSize=333;Keys714(v);var h=v.Handle;Simulate714(v);if(v.SelectedIndices.Count!=333)return 115;
 }
 app.Work7(dir,0);var form=Application.OpenForms.Cast<Form>().Last(f=>f.Text.Contains("文件助手"));
 try{
 form.Opacity=0;
 var nav=Children714(form).OfType<ListBox>().First();
 var grid=Children714(form).OfType<ListView>().First();
 Func<string,Button> btn=text=>Children714(form).OfType<Button>().First(b=>b.Text==text);
 for(int i=0;i<nav.Items.Count;i++){
 nav.SelectedIndex=i;
 for(int n=0;n<40;n++){Application.DoEvents();System.Threading.Thread.Sleep(2);}
 grid.Items.Clear();
 for(int n=0;n<5;n++){var row=new Row7("fixture"+n,"test");if(n<3){row.item=new Candidate();row.proof="ok";}grid.Items.Add(new ListViewItem("file"+n){Tag=row});}
 int count=i>=2&&i<=4?3:5;
 btn("全选").PerformClick();if(grid.CheckedItems.Count!=count)return 120+i;
 btn("反选").PerformClick();if(grid.CheckedItems.Count!=0)return 140+i;
 grid.Focus();Simulate714(form);if(grid.CheckedItems.Count!=count)return 160+i;
 btn("清空勾选").PerformClick();if(grid.CheckedItems.Count!=0)return 180+i;
 }
 }finally{form.Close();}
 foreach(bool doc in new[]{false,true}){
 bool ok=false;var chosen=Enumerable.Range(0,153).Select(i=>new Candidate{p=Path.Combine(dir,"test"+i+".txt"),doc=doc}).ToList();
 using(var timer=new Timer{Interval=60}){
 timer.Tick+=(s,e)=>{var d=Application.OpenForms.Cast<Form>().LastOrDefault(f=>f.Text.Contains("电脑清理"));if(d==null)return;timer.Stop();
 try{var buttons=Children714(d).OfType<Button>().ToArray();var go=buttons.First(b=>b.DialogResult==DialogResult.OK);var clear=buttons.First(b=>b.Text=="清空勾选");
 clear.PerformClick();if(go.Enabled)return;buttons.First(b=>b.Text=="全选").PerformClick();if(!go.Enabled||!go.Text.Contains("153"))return;
 clear.PerformClick();Simulate714(d);ok=go.Enabled&&go.Text.Contains("153");}
 finally{d.DialogResult=DialogResult.Cancel;d.Close();}};
 timer.Start();if(app.PreviewPlan(null,chosen,doc)||!ok||chosen.Count!=153)return 201;
 }}
 return 0;
 }
 class Row7{
 public string path,detail,action;public long bytes;public Candidate item;public string proof;
 public Row7(string p,string d,string a="",long n=-1){path=p;detail=d;action=a;bytes=n;}
 }
 static IEnumerable<FileInfo> Walk7(string path,Token7 ct,bool deep=true){
 var q=new Stack<string>();q.Push(path);
 while(q.Count>0){ct.ThrowIfCancellationRequested();FileSystemInfo[] files;
 try{var d=new DirectoryInfo(q.Pop());if(!SafeNode(d))continue;files=d.GetFileSystemInfos();}catch(IOException){continue;}catch(UnauthorizedAccessException){continue;}
 foreach(var f in files){ct.ThrowIfCancellationRequested();if(!SafeNode(f))continue;if(f is FileInfo)yield return (FileInfo)f;else if(deep)q.Push(f.FullName);}}}
 static string Relative7(string root,string p){
 var u=new Uri(root.TrimEnd('\\')+"\\");var dest=new Uri(p);if(!CI.Equals(Path.GetPathRoot(root),Path.GetPathRoot(p)))return p;
 return Uri.UnescapeDataString(u.MakeRelativeUri(dest).ToString()).Replace('/','\\');}
 static string Clean7(string body){
 string s=Regex.Replace(body,@"[\x00-\x1f\\/:*?""<>|]+"," ");s=Regex.Replace(s,@"\s+"," ").Trim(' ','.');
 if(s.Length>52)s=s.Substring(0,52).TrimEnd(' ','.');if(Regex.IsMatch(s,@"(?i)^(con|prn|aux|nul|com\d|lpt\d)(\.|$)"))s="_"+s;return s;}
 static List<Row7> Rpp7(string path){
 var a=new List<Row7>();int line=0;
 foreach(var s in File.ReadLines(path)){line++;var m=Regex.Match(s,@"^\s*FILE\s+(?:""([^""]+)""|'([^']+)'|\x60([^\x60]+)\x60|(\S+))",RegexOptions.IgnoreCase);
 if(!m.Success)continue;var refp=m.Groups.Cast<Group>().Skip(1).First(x=>x.Success).Value;
 try{var p=Path.GetFullPath(Path.Combine(Path.GetDirectoryName(path),refp));a.Add(new Row7(p,(File.Exists(p)?"已找到":"缺失或不可访问")+" · 行 "+line,refp));}catch{a.Add(new Row7(refp,"无法解析 · 行 "+line));}}
 return a.OrderBy(x=>x.detail.StartsWith("已找到")).ToList();}
 static byte[] Thumb7(string p){
 using(var img=Image.FromFile(p))using(var b=new Bitmap(16,16))using(var g=Graphics.FromImage(b)){
 g.Clear(Color.White);g.InterpolationMode=System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;g.DrawImage(img,0,0,16,16);
 byte[] pixels=new byte[768];int n=0;for(int i=0;i<256;i++){var c=b.GetPixel(i%16,i/16);pixels[n++]=c.R;pixels[n++]=c.G;pixels[n++]=c.B;}return pixels;}}
 static bool Similar7(byte[] a,byte[] b){int err=0;for(int i=0;i<a.Length;i++){err+=Math.Abs(a[i]-b[i]);if(err>a.Length*12)return false;}return true;}
 List<Row7> Versions7(string dir,Token7 ct){
 var safe=Exclusions();if(Reparse(dir)||Blocked(dir,safe)||Directory.EnumerateFileSystemEntries(dir).Any(Project))throw new IOException("目录受保护或含有工程标记。");
 var rows=new List<Row7>();var info=new DirectoryInfo(dir);
 foreach(var v in Folders62(info.EnumerateDirectories(),retain,safe)){
 ct.ThrowIfCancellationRequested();var r=new Row7(v.path,"解压目录 · "+v.reason,"仅定位");
 if(v.old)try{long bytes;r.proof=Inspect74(v.path,safe,out bytes,ct);r.bytes=bytes;if(r.proof!=null){r.item=new Candidate(new DirectoryInfo(v.path)){kind="旧版目录",why="旧版程序目录 · 已核对文件清单"};r.action="可预览回收";}}catch(IOException){}catch(UnauthorizedAccessException){}rows.Add(r);}
 var raw=new List<Candidate>();foreach(var f in Walk7(dir,ct,false)){
 Version v;var key=Software(f.Name,out v);if(key==""||Blocked(f.FullName,safe)||(f.Attributes&(FileAttributes.Hidden|FileAttributes.ReadOnly))!=0)continue;
 raw.Add(new Candidate(f){ver=v,group=key,kind="软件版本"});}
 foreach(var g in raw.GroupBy(x=>x.group,CI)){
 var latest=g.OrderByDescending(x=>x.ver).First();var versions=g.Select(x=>x.ver).Distinct().OrderByDescending(x=>x).Take(retain).ToList();
 foreach(var x in g.OrderByDescending(x=>x.ver)){
 bool keep=versions.Contains(x.ver);x.refPath=latest.p;x.why=keep?"保留 v"+x.ver:"旧版 v"+x.ver;
 rows.Add(new Row7(x.p,"安装包 · "+x.why,keep?"仅定位":"可预览回收",x.size){item=keep?null:x});}}
 return rows;}
 async Task<bool> Recycle7(Form f,List<Row7> a){
 var items=a.Where(x=>x.item!=null).Select(x=>x.item).ToList();if(items.Count==0)throw new IOException("请勾选可预览回收的旧版本。");
 if(!PreviewPlan(f,items,false))return false;bool changed=false;
 var allowed=await Task.Run(()=>Versions7(Path.GetDirectoryName(items[0].p),Token7.None).Where(x=>x.item!=null).Select(x=>x.path).ToArray());
 if(items.Any(x=>!allowed.Contains(x.p,CI)))throw new IOException("版本列表已变化，请重新分析");
 await Task.Run(()=>Protect141(items.Select(x=>x.p)));
 foreach(var item in items){
 var row=a.First(x=>x.item==item);var safe=await Task.Run(()=>Exclusions());
 if(row.proof!=null){
 if(!await Task.Run(()=>!Reparse(item.p)&&!Blocked(item.p,safe)&&!safe.Any(p=>Under(p,item.p))&&Versions7(Path.GetDirectoryName(item.p),Token7.None).Any(x=>CI.Equals(x.path,item.p)&&x.proof==row.proof)))throw new IOException("目录已变化或受保护，操作已停止。");
 if(MessageBox.Show(f,"将整个文件夹及以下内容移入回收站\n"+item.p+"\n"+String.Join("\n",row.proof.Split('\n').Take(30).Select(y=>y.Split('|')[0]))+"\n共 "+row.proof.Split('\n').Length+" 个文件","确认旧版文件夹",MessageBoxButtons.YesNo,MessageBoxIcon.Warning,MessageBoxDefaultButton.Button2)!=DialogResult.Yes)continue;
 Recycle(item,()=>{long bytes;return !Reparse(item.p)&&Inspect74(item.p,safe,out bytes,Token7.None)==row.proof;});
 }else{await Task.Run(()=>ValidateItem(item,safe));Recycle(item);}changed=true;Track("回收",item.p,"");}return changed;}
 async Task<List<Row7>> Analyze7(int mode,string path,string word,Token7 ct){
 var result=new List<Row7>();bool single=File.Exists(path);string dir=single?Path.GetDirectoryName(path):path;
 if(mode==7)return Read6("recent7").Select(p=>new Row7(p,"最近目录")).ToList();
 if(mode==9)return Read6("events7").Select(x=>x.Split('\t')).Where(x=>x.Length>=3).Select(x=>new Row7(x[2],x[0]+" · "+x[1],x.Length>3?x[3]:"")).ToList();
 if(!Directory.Exists(dir))throw new IOException("请选择有效目录");
 if(mode==10)return Owners7(path);
 if(mode==6){if(!single||!path.EndsWith(".rpp",StringComparison.OrdinalIgnoreCase))throw new IOException("请先选择 REAPER 的 .rpp 文件");return Rpp7(path);}
 if(mode==2)return Versions7(dir,ct);
 if(mode==1||mode==8){
 var totals=new Dictionary<string,long>(CI);long bytes=0;int count=0;
 foreach(var f in Walk7(dir,ct)){count++;bytes+=f.Length;string part=Relative7(dir,f.FullName).Split('\\')[0];string p=Path.Combine(dir,part);long v;totals.TryGetValue(p,out v);totals[p]=v+f.Length;}
 result.Add(new Row7(dir,count+" 个可读文件","合计",bytes));var baseline=Read6("space7");
 foreach(var x in totals.OrderByDescending(x=>x.Value)){long old=0;var line=baseline.FirstOrDefault(l=>l.StartsWith(x.Key+"\t",StringComparison.OrdinalIgnoreCase));if(line!=null)long.TryParse(line.Split('\t')[1],out old);
 result.Add(new Row7(x.Key,mode==1?"占用":line==null?"首次记录":(x.Value>=old?"+":"−")+fmt(Math.Abs(x.Value-old)),mode==1?"":DateTime.Now.ToString("g"),x.Value));}
 if(mode==8){ct.ThrowIfCancellationRequested();Write6("space7",totals.OrderByDescending(x=>x.Value).Select(x=>x.Key+"\t"+x.Value).Concat(baseline.Where(x=>!CI.Equals(Path.GetDirectoryName(x.Split('\t')[0]),dir))));}
 return result;}
 if(mode==0){foreach(var e in new DirectoryInfo(dir).EnumerateFileSystemInfos()){ct.ThrowIfCancellationRequested();if(Contains(e.Name,word))result.Add(new Row7(e.FullName,e is FileInfo?"文件":"目录",e.LastWriteTime.ToString("g"),e is FileInfo?((FileInfo)e).Length:-1));}return result;}
 var prints=new List<Tuple<string,byte[]>>();var files=single&&mode!=5?new[]{new FileInfo(path)}.AsEnumerable():Walk7(dir,ct,false);
 foreach(var f in files){
 ct.ThrowIfCancellationRequested();bool image=Regex.IsMatch(f.Name,@"(?i)\.(png|jpg|jpeg|bmp|tiff?)$");
 if(mode==4?!Regex.IsMatch(f.Name,@"(?i)\.(txt|md|pdf|docx|xlsx|pptx|srt|csv)$"):!image)continue;
 try{
 if(mode==5){if(prints.Count>=1500)throw new OperationCanceledException("单次最多比较 1500 张图片，请缩小目录范围");
 var pic=Thumb7(f.FullName);var match=prints.FirstOrDefault(x=>Similar7(x.Item2,pic));
 if(match!=null)result.Add(new Row7(f.FullName,"疑似相似 · 请人工比对",match.Item1,f.Length));else prints.Add(Tuple.Create(f.FullName,pic));continue;}
 var body=await ReadBody(new Item(f));string name=Clean7(body);
 if(name.Length==0)throw new IOException("未识别到文字");
 result.Add(new Row7(f.FullName,mode==3?"本地 OCR":"正文命名",name+f.Extension,f.Length){proof=f.Length+"-"+f.LastWriteTimeUtc.Ticks});
 }catch(OperationCanceledException){throw;}catch(Exception ex){result.Add(new Row7(f.FullName,"跳过 · "+ex.Message));}}
 return result;}

 [StructLayout(LayoutKind.Sequential,CharSet=CharSet.Unicode)]struct Rm7{
 public uint pid;public System.Runtime.InteropServices.ComTypes.FILETIME time;
 [MarshalAs(UnmanagedType.ByValTStr,SizeConst=256)]public string name;
 [MarshalAs(UnmanagedType.ByValTStr,SizeConst=64)]public string service;public int type,status,session,restart;}
 [DllImport("rstrtmgr.dll",CharSet=CharSet.Unicode)]static extern int RmStartSession(out uint handle,int flags,StringBuilder key);
 [DllImport("rstrtmgr.dll",CharSet=CharSet.Unicode)]static extern int RmRegisterResources(uint h,uint n,string[] files,uint m,IntPtr apps,uint k,IntPtr services);
 [DllImport("rstrtmgr.dll")]static extern int RmGetList(uint h,out uint needed,ref uint count,[In,Out]Rm7[] apps,ref uint why);
 [DllImport("rstrtmgr.dll")]static extern int RmEndSession(uint h);
 static List<Row7> Owners7(string path){
 if(!File.Exists(path))throw new IOException("请选择文件检测占用");
 uint h;int rc=RmStartSession(out h,0,new StringBuilder(33));if(rc!=0){
 string detail="系统限制 "+rc+" · 无进程信息";try{using(File.Open(path,FileMode.Open,FileAccess.Read,FileShare.None))detail+=" · 可独占读取";}catch(IOException){detail+=" · 可能被占用";}catch(UnauthorizedAccessException){detail+=" · 权限不足";}
 return new List<Row7>{new Row7(path,detail)};}
 try{if(RmRegisterResources(h,1,new[]{path},0,IntPtr.Zero,0,IntPtr.Zero)!=0)throw new IOException("无法检测此路径");
 uint need,n=256,why=0;var apps=new Rm7[n];int err=RmGetList(h,out need,ref n,apps,ref why);if(err!=0)throw new IOException("占用检测失败 "+err);
 return n==0?new List<Row7>{new Row7(path,"系统未报告占用进程")}:apps.Take((int)n).Select(x=>new Row7(path,x.name,"PID "+x.pid)).ToList();}finally{RmEndSession(h);}}
 static void New7(string dir,string name){
 string target=Path.Combine(dir,name);using(var f=File.Open(target,FileMode.CreateNew,FileAccess.Write)){
 if(name.EndsWith(".xlsx"))using(var zip=new ZipArchive(f,ZipArchiveMode.Create)){
 Action<string,string> put=(p,s)=>{using(var w=new StreamWriter(zip.CreateEntry(p).Open()))w.Write(s);};
 const string rel="http://schemas.openxmlformats.org/officeDocument/2006/relationships";
 const string sheet="http://schemas.openxmlformats.org/spreadsheetml/2006/main";
 Func<string,string,string> link=(t,p)=>"<Relationships xmlns='http://schemas.openxmlformats.org/package/2006/relationships'><Relationship Id='rId1' Type='"+rel+"/"+t+"' Target='"+p+"'/></Relationships>";
 put("[Content_Types].xml","<Types xmlns='http://schemas.openxmlformats.org/package/2006/content-types'><Default Extension='rels' ContentType='application/vnd.openxmlformats-package.relationships+xml'/><Default Extension='xml' ContentType='application/xml'/><Override PartName='/xl/workbook.xml' ContentType='application/vnd.openxmlformats-officedocument.spreadsheetml.sheet.main+xml'/><Override PartName='/xl/worksheets/sheet1.xml' ContentType='application/vnd.openxmlformats-officedocument.spreadsheetml.worksheet+xml'/></Types>");
 put("_rels/.rels",link("officeDocument","xl/workbook.xml"));put("xl/_rels/workbook.xml.rels",link("worksheet","worksheets/sheet1.xml"));
 put("xl/workbook.xml","<workbook xmlns='"+sheet+"' xmlns:r='"+rel+"'><sheets><sheet name='Sheet1' sheetId='1' r:id='rId1'/></sheets></workbook>");
 put("xl/worksheets/sheet1.xml","<worksheet xmlns='"+sheet+"'><sheetData/></worksheet>");}
 else if(name.EndsWith(".rpp"))using(var w=new StreamWriter(f))w.Write("<REAPER_PROJECT 0.1 \"7.0/x64\" 0\r\n  SAMPLERATE 48000 1 0\r\n>\r\n");}}
 void Path7(string p,string root){
 var menu=new ContextMenuStrip();Action<string,string> add=(t,v)=>menu.Items.Add(t,null,(s,e)=>Clipboard.SetText(v));
 add("完整路径",p);add("正斜杠",p.Replace('\\','/'));add("仅文件名",Path.GetFileName(p)??p);add("相对当前目录",Relative7(root,p));menu.Show(Cursor.Position);}
 void Work7(string initial=null,int index=0){
 var f=Window6("文件助手",982,610);Place7(f);f.MinimumSize=new Size(Px(680),Px(420));f.AllowDrop=true;
 var top=new FlowLayoutPanel{Dock=DockStyle.Top,Height=Px(106),Padding=new Padding(6),AutoScroll=true};
 var path=new TextBox{Width=Px(360),Text=initial??DefaultDownloads()};
 var input=new TextBox{Width=Px(155)};var nav=new ListBox{Dock=DockStyle.Left,Width=Px(158),BorderStyle=BorderStyle.None,BackColor=Color.FromArgb(246,233,238),IntegralHeight=false,DrawMode=DrawMode.OwnerDrawFixed,ItemHeight=Px(37)};
 nav.Items.AddRange("当前目录搜索|文件夹大小|旧版本汇总|截图命名|文档命名|相似图片|REAPER 引用|最近目录|空间增长|文件变动|文件占用".Split('|'));
 nav.DrawItem+=(s,e)=>{if(e.Index<0)return;using(var b=new SolidBrush(e.Index==nav.SelectedIndex?Color.FromArgb(239,197,213):nav.BackColor))e.Graphics.FillRectangle(b,e.Bounds);TextRenderer.DrawText(e.Graphics,"   "+nav.Items[e.Index],Font,e.Bounds,Color.FromArgb(65,44,54),TextFormatFlags.VerticalCenter);};
 var foot=new Label{Dock=DockStyle.Bottom,Height=Px(41),AutoEllipsis=true,TextAlign=ContentAlignment.MiddleLeft,Text="选择文件或目录，也可以从资源管理器拖入。"};
 var grid=new ListView{Dock=DockStyle.Fill,FullRowSelect=true,HideSelection=false,View=View.Details,CheckBoxes=true,BorderStyle=BorderStyle.None};
 grid.Columns.Add("名称",Px(235));grid.Columns.Add("说明",Px(185));grid.Columns.Add("大小",Px(91));grid.Columns.Add("建议 / 对照",Px(260));grid.Columns.Add("完整路径",Px(420));
 f.Controls.AddRange(new Control[]{grid,nav,top,foot});
 System.Threading.CancellationTokenSource cancel7=null;bool pending=false;
 bool batch714=false;
 Func<Row7,bool> allowed714=row=>row!=null&&(nav.SelectedIndex==2?row.item!=null:nav.SelectedIndex==3||nav.SelectedIndex==4?row.proof!=null:true);
 Action count714=()=>{int n=grid.CheckedItems.Count;foot.Text="已勾选 "+n+" / "+grid.Items.Count+" 项 · "+(nav.SelectedIndex==2?"保留版本及仅定位项跳过":nav.SelectedIndex==3||nav.SelectedIndex==4?"跳过没有命名建议的文件":"勾选仅供标记，不会改变文件");};
 grid.ItemCheck+=(s,e)=>{if(e.NewValue==CheckState.Checked&&!allowed714(grid.Items[e.Index].Tag as Row7)){e.NewValue=CheckState.Unchecked;if(!pending)foot.Text="这一行不可操作，请查看说明或建议。";}};
 grid.ItemChecked+=(s,e)=>{if(e.Item.Tag==null)return;e.Item.BackColor=e.Item.Checked?Color.FromArgb(250,229,237):grid.BackColor;if(!batch714&&!pending)count714();};
 Action<int> bulk714=mode=>{
 if(pending){foot.Text="分析或操作进行中，请完成后再勾选。";return;}
 batch714=true;grid.BeginUpdate();try{
 foreach(ListViewItem li in grid.Items)li.Checked=mode!=0&&allowed714(li.Tag as Row7)&&(mode==1||!li.Checked);
 }finally{grid.EndUpdate();batch714=false;}
 count714();if(grid.CheckedItems.Count>0)grid.CheckedItems[0].EnsureVisible();
 };
 f.KeyPreview=true;f.KeyDown+=(s,e)=>{if(e.KeyData==(Keys.Control|Keys.A)&&!path.Focused&&!input.Focused){e.SuppressKeyPress=true;bulk714(1);}};
 var checkBar=new FlowLayoutPanel{Dock=DockStyle.Bottom,Height=Px(45),WrapContents=false};
 B6(checkBar,"全选",()=>bulk714(1));B6(checkBar,"反选",()=>bulk714(2));B6(checkBar,"清空勾选",()=>bulk714(0));
 f.Controls.Add(checkBar);grid.BringToFront();
 Func<string> root=()=>File.Exists(path.Text)?Path.GetDirectoryName(path.Text):path.Text;
 Func<Row7> pick=()=>grid.SelectedItems.Count==0?null:(Row7)grid.SelectedItems[0].Tag;
 Func<string> current=()=>pick()==null?path.Text:pick().path;
 Action reset=()=>{if(cancel7!=null)cancel7.Cancel();grid.Items.Clear();};
 Func<Task> run=async()=>{
 if(pending)return;reset();pending=true;var src=cancel7=new System.Threading.CancellationTokenSource();var token=src.Token;int k=nav.SelectedIndex;string p=path.Text,q=input.Text;
 foot.Text="正在读取… 可随时停止";
 try{var rows=await Task.Run(()=>Analyze7(k,p,q,token));token.ThrowIfCancellationRequested();if(f.IsDisposed)return;
 if(opts6.Contains("最近目录记录")&&Directory.Exists(root()))Push6("recent7",root());
 int i=0;foreach(var row in rows.Take(10000)){
 if(i%150==0){await Task.Yield();token.ThrowIfCancellationRequested();if(f.IsDisposed)return;}
 var li=new ListViewItem(new[]{Path.GetFileName(row.path),row.detail,row.bytes<0?"":fmt(row.bytes),row.action,row.path}){Tag=row};
 if(row.item!=null||row.detail.StartsWith("缺失"))li.ForeColor=Color.FromArgb(171,60,103);grid.Items.Add(li);i++;}
 foot.Text=rows.Count+" 项"+(rows.Count>10000?" · 仅显示前 10000 项":"")+"   ·   双击定位，空格预览   "+(k==8?"和上次手动分析对比，最多保存 500 项":k==5?"勾选只用于查看，不自动删除":k==2?"仅勾选可回收项，确认前可再次调整":"");
 }catch(OperationCanceledException ex){if(!f.IsDisposed)foot.Text="已停止 "+ex.Message;}catch(Exception e){if(!f.IsDisposed)foot.Text=e.Message;}finally{pending=false;cancel7=null;src.Dispose();}};
 Action<string,Action> add=(name,fn)=>B6(top,name,fn);
 Action choose=()=>{using(var d=new OpenFileDialog())if(d.ShowDialog(f)==DialogResult.OK)path.Text=d.FileName;};
 Action refresh=async()=>await run();
 Action setup=()=>{
 reset();top.Controls.Clear();top.Controls.Add(path);add("目录",()=>{using(var d=new FolderBrowserDialog())if(d.ShowDialog(f)==DialogResult.OK)path.Text=d.SelectedPath;});add("文件",choose);
 int k=nav.SelectedIndex;if(k==0)top.Controls.Add(input);
 add(k==0?"搜索":"分析",refresh);add("停止",()=>{if(cancel7!=null)cancel7.Cancel();});top.SetFlowBreak(top.Controls[top.Controls.Count-1],true);
 add("定位",()=>Locate6(current()));add("复制路径 ▾",()=>Path7(current(),root()));
 if(k==0){add("电脑清理",()=>CleanupAt(root()));add("新建 ▾",()=>{var m=new ContextMenuStrip();foreach(var name in new[]{"新建文档.txt","新建表格.xlsx","新建工程.rpp"})m.Items.Add(name,null,(s,e)=>{try{var dir=root();New7(dir,name);Locate6(Path.Combine(dir,name));}catch(Exception err){MessageBox.Show(err.Message);}});m.Show(Cursor.Position);});
 add("文件夹颜色 ▾",()=>ColorMenu7(Directory.Exists(current())?current():root()));
 add("收藏",()=>Pin6(root(),"MistyRose"));}
 if(k==3||k==4)add("预览勾选改名",()=>{
 if(busy||pending||refreshing||transfer6)return;
 var selected=grid.CheckedItems.Cast<ListViewItem>().Select(x=>(Row7)x.Tag).Where(x=>x.proof!=null).ToList();if(selected.Count==0)throw new IOException("先勾选命名建议");
 var dict=selected.ToDictionary(x=>x.path,x=>x.action,CI);var files=selected.Select(x=>{var i=new Item(new FileInfo(x.path));if(x.proof!=i.size+"-"+i.date.ToUniversalTime().Ticks)throw new IOException("文件已改变，请重扫");return i;}).ToList();
 var plan=Plan(files,(i,n)=>Path.GetFileNameWithoutExtension(dict[i.path]));
 if(plan.Any(c=>c.issue!=""))throw new IOException("名称重复或不合法，取消冲突项后再试");
 using(var dialog=Window6("确认改名 · "+plan.Count+" 项",760,440)){
 var t=new TextBox{ReadOnly=true,Multiline=true,Dock=DockStyle.Fill,ScrollBars=ScrollBars.Both,WordWrap=false,Text=String.Join("\r\n\r\n",plan.Select(c=>c.file.path+"\r\n→ "+c.dest))};
 var ok=new Button{Text="确认改名",Dock=DockStyle.Bottom,DialogResult=DialogResult.OK,Height=Px(42)};dialog.Controls.Add(t);dialog.Controls.Add(ok);if(dialog.ShowDialog(f)!=DialogResult.OK)return;}
 Commit(plan,false);reset();foot.Text="已改名 "+plan.Count+" 项";});
 if(k==2)add("预览回收",async()=>{if(pending||busy||transfer6)return;try{pending=true;if(!await Recycle7(f,grid.CheckedItems.Cast<ListViewItem>().Select(x=>(Row7)x.Tag).ToList()))return;reset();foot.Text="请重新分析以刷新清单";}catch(Exception e){MessageBox.Show(e.Message);}finally{pending=false;}});
 if(k==5)add("预览对照图",()=>{if(pick()!=null&&File.Exists(pick().action))Peek(pick().action);});
 add("桌面临时区",()=>Temp7());add("统一设置",Prefs7);
 foot.Text=new[]{"输入部分文件名后回车，搜索当前目录。","统计可读文件，跳过系统文件和链接。","按电脑清理的保留数分组。含未知内容的目录仅可定位。","本机 OCR 生成建议，先分析再勾选。","读取 Office、PDF 或文本正文，先分析再勾选。","比较当前目录图片的缩略图，结果需人工核对。","选择 .rpp 文件，核对 FILE 引用。","双击定位，记录在本机。","手动分析后与上次结果比较。","可在统一设置中开启已索引目录的变动记录。","选择单个文件，查询 Windows 报告的占用进程。"}[k];
 if(k==7||k==9)refresh();};
 nav.SelectedIndexChanged+=(s,e)=>setup();path.TextChanged+=(s,e)=>reset();input.KeyDown+=(s,e)=>{if(e.KeyCode==Keys.Enter){e.SuppressKeyPress=true;refresh();}};
 grid.DoubleClick+=(s,e)=>{if(pick()!=null)Locate6(current());};grid.KeyDown+=(s,e)=>{if(e.KeyCode==Keys.Space&&pick()!=null){e.SuppressKeyPress=true;Peek(current());}};
 f.DragEnter+=(s,e)=>e.Effect=e.Data.GetDataPresent(DataFormats.FileDrop)?DragDropEffects.Copy:DragDropEffects.None;
 f.DragDrop+=(s,e)=>{path.Text=((string[])e.Data.GetData(DataFormats.FileDrop))[0];};
 f.FormClosing+=(s,e)=>{if(cancel7!=null)cancel7.Cancel();else if(pending)e.Cancel=true;};nav.SelectedIndex=index;if(building080)Mount080(f,"文件助手");else f.Show(this);}
}





