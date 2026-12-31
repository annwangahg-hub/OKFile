using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using System.Threading.Tasks;
using System.Text.RegularExpressions;
using System.Security.Cryptography;
using System.Diagnostics;

partial class OKFile:Form {
 class Item {
 public string path,name,kind,key,hash="";
 public long size; public DateTime date; public bool version;
 public Item(FileInfo f):this(f.FullName,f.Length,f.LastWriteTime){}
 public Item(string p,long z,DateTime t){path=p;size=z;date=t;name=Path.GetFileName(p);kind=Kind(name);string ext=Path.GetExtension(p).ToLowerInvariant();
 key=Regex.Replace(Path.GetFileNameWithoutExtension(name),@"([ _.-]*(v\d+(\.\d+)*|\(\d+\)|（\d+）|副本|修改版|最终(确认)?版\d*|确认版))+$","",RegexOptions.IgnoreCase).ToLowerInvariant()+ext;
 }}
 List<string> roots=new List<string>();
 List<Item> all=new List<Item>(),rows=new List<Item>();
 ListBox folders=new ListBox(); ListView list=new SmoothList();
 TextBox search=new TextBox(); ListBox view=new ListBox();
 Label status=new Label(),summary=new Label();
 Panel actions=new Panel();
 Button more61;Button[] buttons61;Label logo61;string result61="";
 void Arrange61(){
 if(buttons61==null||actions.Parent==null)return;
 var ribbon=actions.Parent;int w=ribbon.ClientSize.Width,h=ribbon.ClientSize.Height;
 int start=w<Px(1150)?Px(104):Px(153);logo61.SetBounds(Px(7),0,start-Px(12),h);
 actions.SetBounds(start,0,Math.Max(1,w-start-Px(7)),h);
 int width=actions.ClientSize.Width,height=Math.Min(Px(36),h),y=(h-height)/2;
 int[] sizes=buttons61.Select(b=>TextRenderer.MeasureText(b.Text,b.Font,Size.Empty,TextFormatFlags.NoPadding|TextFormatFlags.SingleLine).Width+Px(7)).ToArray();
 int count=sizes.Length,mw=Px(60);
 while(count>0&&sizes.Take(count).Sum()+(count<sizes.Length?mw:0)>width)count--;
 int total=sizes.Take(count).Sum()+(count<sizes.Length?mw:0);
 int gap=Math.Max(0,Math.Min(Px(7),(width-total)/Math.Max(1,count-(count==sizes.Length?1:0))));
 int x=Math.Max(0,(width-total-gap*(count-(count==sizes.Length?1:0)))/2);
 for(int i=0;i<sizes.Length;i++){var b=buttons61[i];b.Visible=i<count;if(i<count){b.SetBounds(x,y,sizes[i],height);x+=sizes[i]+gap;}}
 more61.Visible=count<sizes.Length;more61.SetBounds(x,y,mw,height);
 }
 void StartBar61(){
 logo61=actions.Parent.Controls.OfType<Label>().First();logo61.Cursor=Cursors.Hand;logo61.Click+=(s,e)=>Work7();new ToolTip().SetToolTip(logo61,"打开文件助手");logo61.Text="       OKFile";logo61.Image=new Icon(Icon,20,20).ToBitmap();logo61.Font=new Font(Font.FontFamily,11,FontStyle.Bold);
 buttons61=actions.Controls.OfType<Button>().ToArray();
 foreach(var b in buttons61){b.Padding=Padding.Empty;b.AutoSize=false;b.Margin=Padding.Empty;b.TextAlign=ContentAlignment.MiddleCenter;b.UseMnemonic=false;}
 more61=new Button{Text="更多 ▾",FlatStyle=FlatStyle.Flat,BackColor=actions.BackColor};more61.FlatAppearance.BorderSize=0;actions.Controls.Add(more61);
 more61.Click+=(s,e)=>{var m=new ContextMenuStrip();foreach(var b in buttons61.Where(z=>!z.Visible)){var item=m.Items.Add(b.Text,null,(ss,ee)=>{var act=b.Tag as Action;if(b.Enabled&&act!=null)act();});item.Enabled=b.Enabled;}DisposeMenu081(m);m.Show(more61,0,more61.Height);};
 actions.Parent.SizeChanged+=(s,e)=>{if(!moving82)Arrange61();};Shown+=(s,e)=>Arrange61();Arrange61();
 }
 Button stop; volatile bool cancel; int skipped;
 static string fmt(long v){double n=v;int i=0;while(n>=1024 && i<5){n/=1024;i++;}return n.ToString("0.##")+" "+"B KB MB GB TB PB".Split()[i];}
 Button Btn(string t,Action a,bool primary=false){
 var b=new Button{Text=t,AutoSize=true,Height=36,FlatStyle=FlatStyle.Flat,BackColor=primary?Color.FromArgb(252,249,248):Color.FromArgb(245,241,241),ForeColor=primary?Color.FromArgb(0,87,149):ForeColor,Padding=new Padding(6,2,6,2)};
 b.Tag=a;b.FlatAppearance.BorderSize=0;b.Click+=(s,e)=>a();actions.Controls.Add(b);return b;}
 void Add(string p){
 if(!Directory.Exists(p)){status.Text="目录不可用，请手动选择";return;}
 p=Path.GetFullPath(p);
 Func<string,string,bool> inside=(x,y)=>(x.TrimEnd('\\')+"\\").StartsWith(y.TrimEnd('\\')+"\\",StringComparison.OrdinalIgnoreCase);
 if(roots.Any(x=>inside(p,x)||inside(x,p))){status.Text="目录已包含或存在重叠，请先移出重叠目录";return;}
 roots.Add(p);folders.Items.Add(p);Reset();}
 void Reset(){result61="";StopWatching();ClearHits();all=new List<Item>();skipped=0;ShowRows();status.Text="范围已更新，点击「开始扫描」后才会读取目录。";}

 [System.Runtime.InteropServices.DllImport("vault.dll",CallingConvention=System.Runtime.InteropServices.CallingConvention.Cdecl,CharSet=System.Runtime.InteropServices.CharSet.Unicode,ExactSpelling=true)]
 static extern int category(string s,UIntPtr n);
 static string[] kinds={"全部文件","项目工程","音频素材","视频","图片与截图","文档","开发代码","安装与压缩包","其他","我的收藏","已加标签","大文件优先","疑似版本组","内容重复","一年未修改"};
 static string home=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"OKFile","v02");
 static string db=Path.Combine(home,"catalog.bin");
 static Dictionary<string,string> tags=new Dictionary<string,string>(StringComparer.OrdinalIgnoreCase);
 static HashSet<string> fav=new HashSet<string>(StringComparer.OrdinalIgnoreCase);
 static string Labels(Item i){string v;return (workerLabels??tags).TryGetValue(i.path,out v)?v:"";}
 static string Kind(string p){return kinds[category(p,(UIntPtr)p.Length)];}
 DateTime stamp; bool busy;
 TextBox input=new TextBox(); Panel bar=new Panel();
 void Save(bool full){
 Directory.CreateDirectory(home);
 string dest=full?db:db+".marks",tmp=dest+"."+Guid.NewGuid();
 using(var w=new BinaryWriter(File.Open(tmp,FileMode.CreateNew,FileAccess.Write))){
 if(full){w.Write(stamp.ToBinary());w.Write(skipped);w.Write(roots.Count);foreach(var r in roots)w.Write(r);
 w.Write(all.Count);foreach(var i in all){w.Write(i.path);w.Write(i.size);w.Write(i.date.ToBinary());}}
 else{w.Write(tags.Count);foreach(var t in tags){w.Write(t.Key);w.Write(t.Value);}w.Write(fav.Count);foreach(var t in fav)w.Write(t);}
 }
 if(File.Exists(dest))File.Replace(tmp,dest,null);else File.Move(tmp,dest);
 }
 void Restore(){ReadCatalog();folders.Items.AddRange(roots.ToArray());ShowRows();}
 void ReadCatalog(){
 if(File.Exists(db+".marks"))using(var r=new BinaryReader(File.OpenRead(db+".marks"))){
 for(int j=r.ReadInt32();j>0;j--)tags.Add(r.ReadString(),r.ReadString());
 for(int j=r.ReadInt32();j>0;j--)fav.Add(r.ReadString());}
 if(!File.Exists(db))return;
 using(var r=new BinaryReader(File.OpenRead(db))){
 stamp=DateTime.FromBinary(r.ReadInt64());skipped=r.ReadInt32();
 for(int j=r.ReadInt32();j>0;j--){roots.Add(r.ReadString());}
 for(int j=r.ReadInt32();j>0;j--)all.Add(new Item(r.ReadString(),r.ReadInt64(),DateTime.FromBinary(r.ReadInt64())));
 }Versions();
 }
 bool realSession;void Mark(bool star){
 var i=Selected();if(i==null||busy||list.SelectedIndices.Count!=1){status.Text="请先选中一项";return;}
 if(star){if(!fav.Add(i.path))fav.Remove(i.path);}else tags[i.path]=input.Text.Trim();
 try{Save(false);ShowRows();status.Text="标记已保存在本机，原文件保持不变。";}catch(Exception e){status.Text="保存失败 "+e.Message;}
 }

 Panel inspect=new Panel(),center=new Panel();
 PictureBox picture=new PictureBox();
 Label title=new Label(),meta=new Label(),caption=new Label(),empty=new Label();
 TextBox pathBox=new TextBox();Label snippet=new Label();
 Button favorite,listen,toggle;
 System.Media.SoundPlayer player;
 System.Threading.CancellationTokenSource preview121;
 void Cancel121(){
 var pending=preview121;preview121=null;
 if(pending!=null){pending.Cancel();pending.Dispose();}
 }
 bool expanded=true;
 ImageList icons=new ImageList();
 void Put(Control parent,Control c,int x,int y,int w,int h){
 parent.Controls.Add(c);c.Anchor=AnchorStyles.Top|AnchorStyles.Left;c.AutoSize=false;c.SetBounds(x,y,w,h);}
 Label Header(Control parent,string s,int x,int y,int width){
 var l=new Label{Text=s,ForeColor=Color.FromArgb(89,95,106),Font=new Font(Font.FontFamily,9,FontStyle.Bold)};
 Put(parent,l,x,y,width,22);return l;}
 void LayoutD(Button copy,Button locate,Button star,Button tag,Label top,Label hint,Label note){
 Text="OKFile   ·   "+AppVersion+"   /   本地文件库";note.Visible=false;
 var side=new Panel{BackColor=Color.FromArgb(245,243,244)};
 Put(this,side,0,0,175,ClientSize.Height);side.Anchor|=AnchorStyles.Bottom;
 Put(side,top,15,14,150,47);top.ForeColor=Color.FromArgb(26,31,39);
 Header(side,"虚拟分类",19,73,140);
 Put(side,view,10,104,155,542);view.ItemHeight=34;view.BackColor=side.BackColor;
 view.DrawItem+=(s,e)=>{if(e.Index<0)return;bool on=(e.State&DrawItemState.Selected)!=0;
 using(var brush=new SolidBrush(on?Color.FromArgb(253,252,251):side.BackColor))e.Graphics.FillRectangle(brush,e.Bounds);
 if(on)e.Graphics.FillRectangle(Brushes.SteelBlue,0,e.Bounds.Top+Px(8),Px(3),Px(18));if(e.Index>0&&e.Index<=8)using(var brush=new SolidBrush(palette[e.Index-1]))e.Graphics.FillEllipse(brush,Px(9),e.Bounds.Top+Px(14),Px(7),Px(7));
 TextRenderer.DrawText(e.Graphics,kinds[e.Index],Font,new Rectangle(Px(24),e.Bounds.Top,Px(124),e.Bounds.Height),ForeColor,TextFormatFlags.Left|TextFormatFlags.VerticalCenter);};
 Header(side,"本地文件索引",19,629,152);
 Put(this,actions,187,9,940,45);
 Header(this,"扫描范围",194,66,80);
 Put(this,folders,275,58,ClientSize.Width-295,52);folders.Anchor|=AnchorStyles.Right;folders.BorderStyle=BorderStyle.None;
 Put(this,center,191,119,ClientSize.Width-515,ClientSize.Height-167);center.Anchor|=AnchorStyles.Bottom;
 Put(center,caption,0,4,147,32);caption.Font=new Font(Font.FontFamily,13,FontStyle.Bold);
 hint.Text="搜索";Put(center,hint,151,10,44,27);
 Put(center,search,196,7,center.Width-400,30);search.Anchor|=AnchorStyles.Right;search.BackColor=Color.White;
 var mode=Btn("卡片",()=>{list.View=list.View==View.Details?View.LargeIcon:View.Details;});
 mode.Click+=(s,e)=>mode.Text=list.View==View.Details?"卡片":"列表";
 toggle=Btn("收起详情",()=>{expanded=!expanded;ResizeD();Details(Selected());});
 Put(center,mode,center.Width-189,1,76,38);Put(center,toggle,center.Width-106,1,105,38);
 mode.Anchor=toggle.Anchor=AnchorStyles.Top|AnchorStyles.Right;
 Put(center,bar,0,51,center.Width,5);bar.Anchor|=AnchorStyles.Right;
 Put(center,list,0,68,center.Width,center.Height-108);list.Anchor|=AnchorStyles.Bottom|AnchorStyles.Right;
 list.BorderStyle=BorderStyle.None;list.Columns[0].Width=210;list.Columns[1].Width=110;list.Columns[2].Width=118;list.Columns[3].Width=85;
 icons.ColorDepth=ColorDepth.Depth32Bit;icons.ImageSize=new Size(96,68);
 for(int j=0;j<=8;j++){var bmp=new Bitmap(96,68);using(var g=Graphics.FromImage(bmp)){g.Clear(j==0?Color.SlateGray:palette[j-1]);TextRenderer.DrawText(g,kinds[j],Font,new Rectangle(0,0,96,68),Color.White,TextFormatFlags.HorizontalCenter|TextFormatFlags.VerticalCenter);}icons.Images.Add(bmp);}
 list.LargeImageList=icons;
 Put(center,empty,0,71,center.Width,center.Height-114);empty.BackColor=list.BackColor=Color.FromArgb(252,251,249);empty.TextAlign=ContentAlignment.MiddleCenter;empty.Anchor|=AnchorStyles.Right|AnchorStyles.Bottom;
 Put(center,summary,0,center.Height-31,center.Width,30);summary.Anchor=AnchorStyles.Left|AnchorStyles.Bottom|AnchorStyles.Right;summary.Font=new Font(Font.FontFamily,9);
 Put(this,inspect,ClientSize.Width-308,119,293,ClientSize.Height-167);inspect.BackColor=Color.FromArgb(245,243,244);inspect.Anchor=AnchorStyles.Right|AnchorStyles.Top|AnchorStyles.Bottom;
 inspect.AutoScroll=true;
 Header(inspect,"文件详情",15,16,160);Put(inspect,picture,15,48,246,144);picture.BackColor=Color.FromArgb(237,231,232);picture.SizeMode=PictureBoxSizeMode.Zoom;
 Put(inspect,snippet,15,48,246,144);snippet.UseMnemonic=false;snippet.AutoEllipsis=true;snippet.BorderStyle=BorderStyle.None;snippet.BackColor=picture.BackColor;
 Put(inspect,title,15,204,246,46);title.AutoEllipsis=true;title.Font=new Font(Font.FontFamily,10,FontStyle.Bold);
 Put(inspect,meta,15,253,246,51);meta.Font=new Font(Font.FontFamily,9);
 Put(inspect,pathBox,15,306,246,53);pathBox.Multiline=true;pathBox.ReadOnly=true;pathBox.BorderStyle=BorderStyle.None;pathBox.BackColor=inspect.BackColor;pathBox.ScrollBars=ScrollBars.Vertical;
 Put(inspect,copy,12,365,110,38);Put(inspect,locate,129,365,131,38);
 Header(inspect,"标签    /    空格分隔",15,419,238);Put(inspect,input,15,446,246,28);
 Put(inspect,tag,15,484,113,38);Put(inspect,star,136,484,125,38);favorite=star;
 listen=Btn("试听 WAV",()=>{try{if(player!=null){StopSound();return;}var x=Selected();if(x!=null){player=new System.Media.SoundPlayer(x.path);player.Play();listen.Text="停止试听";}}catch{StopSound();status.Text="无法播放该 WAV 编码";}});
 Put(inspect,listen,15,532,245,38);
 Put(this,status,192,ClientSize.Height-36,ClientSize.Width-208,32);status.Anchor=AnchorStyles.Left|AnchorStyles.Right|AnchorStyles.Bottom;
 Resize+=(s,e)=>{if(!moving82)ResizeD();};ResizeD();KeyPreview=true;
 KeyDown+=(s,e)=>{if(e.Control&&!e.Alt&&e.KeyCode==Keys.F){if(active080=="电脑清理"&&stage080!=null){var box82=stage080.Controls.Find("cleanupSearch",true).OfType<TextBox>().FirstOrDefault(b=>b.Visible);if(box82!=null){box82.Focus();box82.SelectAll();e.SuppressKeyPress=true;return;}}if(stage080!=null)Route080("文件搜索");search.Focus();search.SelectAll();e.SuppressKeyPress=true;}if(e.KeyCode==Keys.F4){expanded=!expanded;ResizeD();Details(Selected());}};
 FormClosing+=(s,e)=>{Cancel121();StopSound();};Disposed+=(s,e)=>Cancel121();Details(null);
 }
 bool sizing;
 void ResizeD(){if(sizing||WindowState==FormWindowState.Minimized)return;sizing=true;try{
 if(inspect.Visible!=expanded)inspect.Visible=expanded;int width=Math.Max(Px(550),ClientSize.Width-Px(expanded?515:209));if(center.Width!=width)center.Width=width;
 string label=expanded?"收起详情":"展开详情";if(toggle.Text!=label)toggle.Text=label;
 if(stage080!=null)Rail080();else if(view.Parent!=null&&view.Parent!=this){view.Height=Math.Min(Px(520),Math.Max(Px(132),view.Parent.ClientSize.Height-Px(100)));foreach(Control c in view.Parent.Controls)if(c.Text=="本地文件索引")c.Top=view.Bottom+Px(9);}
 }finally{sizing=false;}}
 void StopSound(){if(player!=null){player.Stop();player.Dispose();player=null;}listen.Text="试听 WAV";}
 static Bitmap Wave(string p){
 using(var r=new BinaryReader(File.OpenRead(p))){
 if(r.ReadInt32()!=0x46464952)return null;r.ReadInt32();if(r.ReadInt32()!=0x45564157)return null;
 int bits=0,align=0,code=0;
 while(r.BaseStream.Position+8<=r.BaseStream.Length){
 int id=r.ReadInt32();long count=r.ReadUInt32(),pos=r.BaseStream.Position;if(pos+count>r.BaseStream.Length)return null;
 if(id==0x20746d66&&count>=16){code=r.ReadUInt16();r.ReadUInt16();r.ReadInt64();align=r.ReadUInt16();bits=r.ReadUInt16();}
 if(id==0x61746164&&code==1&&align>=bits/8&&(bits==16||bits==24||bits==32)&&count>=align){
 var image=new Bitmap(492,288);using(var g=Graphics.FromImage(image)){g.Clear(Color.FromArgb(234,243,253));long frames=count/align;
 for(int k=0;k<492;k++){long start=k*frames/492;double peak=0;r.BaseStream.Position=pos+start*align;
 int len=(int)Math.Min(Math.Min(4096/align,Math.Max(1,frames/492)),frames-start);var block=r.ReadBytes(len*align);
 for(int j=0;j<len;j++)peak=Math.Max(peak,Math.Abs((double)BitConverter.ToInt16(block,j*align+bits/8-2))/32768);
 int h=1+(int)(peak*135);g.DrawLine(Pens.RoyalBlue,k,144-h,k,144+h);}}return image;}
 r.BaseStream.Position=pos+count+count%2;}}return null;}
 async void Details(Item x){try{await LoadPreview(x);}catch(Exception ex){Log82("preview",ex);}}
 async Task LoadPreview(Item x){
 if(IsDisposed||Disposing)return;Cancel121();StopSound();listen.Visible=false;snippet.Visible=false;var old=picture.Image;picture.Image=null;if(old!=null)old.Dispose();
 input.Text=x==null?"":Labels(x);favorite.Text=x!=null&&fav.Contains(x.path)?"取消收藏":"收藏";
 title.Text=x==null?"选择文件查看详情":x.name;pathBox.Text=x==null?"":x.path;meta.Text=x==null?"双击列表可定位原文件":x.kind+"   ·   "+fmt(x.size)+"\r\n"+x.date.ToString("yyyy-MM-dd  HH:mm");
 if(x==null||!expanded)return;
 string ext=Path.GetExtension(x.name).ToLowerInvariant();string body="仅显示文件信息";
 Bitmap b=null;
 var owner=Handle;
 preview121=new System.Threading.CancellationTokenSource();
 var cancel=preview121.Token;
 try{
 try{await Task.Delay(130,cancel).ConfigureAwait(false);
 await Task.Run(()=>{if((File.GetAttributes(x.path)&(FileAttributes.Offline|FileAttributes.ReparsePoint))!=0)return;
 if(Regex.IsMatch(ext,@"^\.(png|jpg|jpeg|gif|bmp)$")&&x.size<33554432){
 using(var f=File.OpenRead(x.path))using(var im=Image.FromStream(f)){double scale=Math.Min(492.0/im.Width,288.0/im.Height);b=new Bitmap(im,Math.Max(1,(int)(im.Width*scale)),Math.Max(1,(int)(im.Height*scale)));}}
 else if(ext==".wav"){b=Wave(x.path);body="此 WAV 编码不支持波形预览";}
 else if(Regex.IsMatch(ext,@"^\.(txt|csv|md|json|log|rs|py|cs|lua|rpp|xml|js|html)$")){using(var file=File.OpenText(x.path)){var a=new char[4096];body=new string(a,0,file.ReadBlock(a,0,a.Length));}}},cancel).ConfigureAwait(false);
 }catch{body="文件不可用或暂不支持预览";}
 if(cancel.IsCancellationRequested)return;
 var done=new TaskCompletionSource<bool>();
 using(cancel.Register(()=>done.TrySetResult(false))){
 if(cancel.IsCancellationRequested)return;
 BeginInvoke(new Action(()=>{
 try{
 if(cancel.IsCancellationRequested||IsDisposed||Disposing||!IsHandleCreated||Handle!=owner)return;
 picture.Image=b;b=null;
 listen.Visible=ext==".wav"&&picture.Image!=null;
 snippet.Text=picture.Image==null?body:"";snippet.Visible=picture.Image==null;
 if(picture.Image==null)snippet.BringToFront();
 }finally{done.TrySetResult(true);}
 }));
 await done.Task.ConfigureAwait(false);
 }
 }catch(InvalidOperationException ex){if(!cancel.IsCancellationRequested)Log82("preview",ex);}
 finally{if(b!=null)b.Dispose();}
 }

 [System.Runtime.InteropServices.DllImport("dwmapi.dll")]
 static extern int DwmSetWindowAttribute(IntPtr hwnd,int key,ref int value,int size);
 protected override void OnHandleCreated(EventArgs e){
 base.OnHandleCreated(e);int rgb=0xDAD7E5;
 try{DwmSetWindowAttribute(Handle,35,ref rgb,4);}catch(EntryPointNotFoundException){}
 }
 void Rose(){
 var rail=view.Parent;rail.Top=55;rail.Height-=55;foreach(Control child in rail.Controls)child.Top-=55;var pink=Color.FromArgb(229,215,218);
 var ribbon=new Panel{BackColor=pink};
 Put(this,ribbon,0,0,ClientSize.Width,55);ribbon.Anchor|=AnchorStyles.Right;
 ribbon.BringToFront();
 var brand=new Label{Image=new Icon(Icon,24,24).ToBitmap(),ImageAlign=ContentAlignment.MiddleLeft,Text="      OKFile",TextAlign=ContentAlignment.MiddleLeft,Font=new Font(Font.FontFamily,14,FontStyle.Bold),BackColor=BackColor};
 Put(ribbon,brand,12,9,158,46);Put(ribbon,actions,184,6,ClientSize.Width-192,46);actions.Anchor|=AnchorStyles.Right;actions.BackColor=pink;
 foreach(Button btn in actions.Controls){btn.BackColor=btn==stop?pink:btn.Text=="开始扫描"?BackColor:pink;btn.FlatAppearance.MouseOverBackColor=Color.FromArgb(245,236,237);}
 folders.BackColor=Color.FromArgb(252,250,249);input.BackColor=search.BackColor=folders.BackColor;
 }
 float scale=1;
 int Px(int x){return (int)Math.Round(scale*x);}
 static float simulate;
 void HighDpi(){
 using(var g=Graphics.FromHwnd(IntPtr.Zero))scale=simulate>0?simulate:g.DpiX/96f;
 var area=Screen.PrimaryScreen.WorkingArea;
 SuspendLayout();
 var widths=list.Columns.Cast<ColumnHeader>().Select(c=>c.Width).ToArray();
 MinimumSize=Size.Empty;
 Scale(new SizeF(scale,scale));
 view.ItemHeight=Px(34);
 view.Height=Px(530);view.IntegralHeight=false;
 for(int i=0;i<widths.Length;i++)list.Columns[i].Width=Px(widths[i]);
 actions.AutoScroll=false;
 var full=new Size(Px(1220),Px(768));
 ClientSize=full;
 MinimumSize=new Size(Math.Min(area.Width,Px(1100)),Math.Min(area.Height,Px(700)));
 ResumeLayout(true);ResizeD();StartBar61();
 if(Width>area.Width||Height>area.Height){WindowState=FormWindowState.Maximized;AutoScroll=true;AutoScrollMinSize=new Size(Px(860),Px(415));}
 }
 OKFile(){ Icon=Icon.ExtractAssociatedIcon(Application.ExecutablePath);
 AutoScaleMode=AutoScaleMode.None;
 Text="OKFile   /   0.2   ·   本地文件地图";ClientSize=new Size(1220,768);MinimumSize=new Size(1160,730);
 Font=new Font("Microsoft YaHei UI",10);BackColor=Color.FromArgb(247,243,242);ForeColor=Color.FromArgb(32,33,36);StartPosition=FormStartPosition.CenterScreen;
 var top=new Label{Text="OKFile",Font=new Font(Font.FontFamily,20,FontStyle.Bold),AutoSize=true,Location=new Point(17,16)};
 summary.SetBounds(202,25,920,28);
 actions.SetBounds(196,59,955,48);
 Btn("+ 桌面",()=>Add(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory)));
 Btn("+ 下载",()=>Add(DefaultDownloads()));
 Btn("+ 目录",()=>{using(var d=new FolderBrowserDialog{ShowNewFolderButton=false})if(d.ShowDialog()==DialogResult.OK)Add(d.SelectedPath);});
 Btn("移出范围",()=>{int j=folders.SelectedIndex;if(j>=0){roots.RemoveAt(j);folders.Items.RemoveAt(j);Reset();}else MessageBox.Show(this,"请先在目录列表中选中要移出扫描范围的文件夹。原文件不会被删除。","移出范围");});
 Btn("开始扫描",()=>Run(false),true);Btn("核对内容",()=>Run(true));stop=Btn("停止",()=>cancel=true);stop.Enabled=false;
 folders.SetBounds(200,110,995,63);folders.HorizontalScrollbar=true;folders.Anchor=AnchorStyles.Top|AnchorStyles.Left|AnchorStyles.Right;
 view.SetBounds(20,65,158,610);view.BorderStyle=BorderStyle.None;view.BackColor=Color.FromArgb(225,237,235);view.DrawMode=DrawMode.OwnerDrawFixed;view.ItemHeight=39;

 view.Items.AddRange(kinds);view.SelectedIndex=0;
 search.SetBounds(358,184,320,30);
 var hint=new Label{Text="搜索名称 / 路径 / 标签",Location=new Point(197,187),AutoSize=true};
 bar.SetBounds(200,224,995,11);bar.Anchor=AnchorStyles.Top|AnchorStyles.Left|AnchorStyles.Right;
 bar.Paint+=(s,e)=>{long sum=amounts.Sum();if(sum==0)return;float left=0;for(int j=1;j<=8;j++){float width=(float)amounts[j]/sum*bar.Width;using(var b=new SolidBrush(palette[j-1]))e.Graphics.FillRectangle(b,left,0,width,bar.Height);left+=width;}};
 bar.MouseMove+=(s,e)=>{double n=(double)e.X/bar.Width*amounts.Sum();for(int j=1;j<=8;j++){n-=amounts[j];if(n<0){status.Text="当前结果占用   /   "+kinds[j]+"   "+fmt(amounts[j]);break;}}};
 var copy=Btn("复制路径",()=>CopyPaths(list.SelectedIndices.Count>0?list.SelectedIndices.Cast<int>().Select(n=>rows[n].path):new[]{pathBox.Text}));
 var locate=Btn("定位原文件",Locate);var star=Btn("收藏 / 取消",()=>Mark(true));var tag=Btn("保存标签",()=>Mark(false),true);
 Controls.AddRange(new Control[]{top,summary,actions,folders,view,search,hint,copy,locate,list,status,input,star,tag,bar});
 copy.SetBounds(695,177,110,36);locate.SetBounds(810,177,120,36);star.SetBounds(936,177,128,36);
 input.SetBounds(200,662,342,30);tag.SetBounds(554,655,110,36);
 var note=new Label{Text="选中文件后输入标签，空格分隔。清空后保存可移除。",Location=new Point(675,665),AutoSize=true};Controls.Add(note);
 foreach(Control c in new Control[]{input,tag,note})c.Anchor=AnchorStyles.Bottom|AnchorStyles.Left;
 list.SetBounds(200,246,995,395);list.Anchor=AnchorStyles.Top|AnchorStyles.Bottom|AnchorStyles.Left|AnchorStyles.Right;
 list.View=View.Details;list.FullRowSelect=true;list.HideSelection=false;list.MultiSelect=true;list.VirtualMode=true;Keys714(list);
 list.Columns.Add("文件名",236);list.Columns.Add("类别 / 重复组",120);list.Columns.Add("标签",135);list.Columns.Add("大小",93);list.Columns.Add("修改日期",110);list.Columns.Add("原始位置",520);
 list.RetrieveVirtualItem+=(s,e)=>{if(e.ItemIndex<0||e.ItemIndex>=rows.Count){e.Item=new ListViewItem("");return;}var x=rows[e.ItemIndex];e.Item=new ListViewItem(new[]{(fav.Contains(x.path)?"★ ":"")+x.name,view.SelectedIndex==13&&x.hash.Length>=10?x.hash.Substring(0,10):x.kind,hits!=null&&hits.ContainsKey(x)?hits[x]:Labels(x),fmt(x.size),x.date.ToString("yyyy-MM-dd"),x.path},Array.IndexOf(kinds,x.kind));};
 list.SelectedIndexChanged+=(s,e)=>{if(changing)return;var x=Selected();if(list.SelectedIndices.Count<=1)Details(x);else if(list.SelectedIndices.Count==2)Details(null);};
 bodyButton=Btn("搜正文",Body);Btn("批量改名",()=>Rename(false));Btn("撤销改名",()=>Rename(true));downloadsButton=Btn("下载管理",DownloadOptions);Btn("电脑清理",Cleanup);Btn("工具中心",()=>Hub());Btn("设置更新",Setup);
 var help=new ToolTip();help.SetToolTip(search,"空格组合关键词，- 排除。示例  ext:wav;mp3 size:>2mb -old\n搜正文时请输入一段原文，按 Ctrl+Enter。");list.KeyDown+=(sender,ev)=>{if(ev.KeyCode==Keys.Space){ev.SuppressKeyPress=true;var i=Selected();if(i!=null)Peek(i.path);}if(ev.KeyCode==Keys.F2)Rename(false);};
 search.KeyDown+=(sender,ev)=>{if(ev.KeyCode==Keys.Enter&&ev.Control){ev.SuppressKeyPress=true;Body();}};
 ClickList080(list,i=>i>=0&&i<rows.Count&&Playable124(rows[i].path)?rows[i].path:null);
 list.DoubleClick+=(s,e)=>{var x=Selected();if(x==null||!Playable124(x.path))Locate();};view.SelectedIndexChanged+=(s,e)=>{if(hits!=null)ClearHits();ShowRows();};search.TextChanged+=(s,e)=>{if(hits!=null)ClearHits();RequestRows(null,realSession);};
 status.SetBounds(200,716,975,38);status.Anchor=AnchorStyles.Bottom|AnchorStyles.Left|AnchorStyles.Right;
 status.Text="输入关键词实时筛选   ·   Ctrl+Enter 搜正文   ·   Ctrl / Shift 多选，F2 预览改名";
 LayoutD(copy,locate,star,tag,top,hint,note);top.Visible=false;Rose();HighDpi();FormClosing+=(s,e)=>{if(starting&&!exiting&&hideClose&&e.CloseReason==CloseReason.UserClosing){e.Cancel=true;Hide();return;}cancel=true;if(unpacking||transfer6||stopClean127!=null){if(stopClean127!=null)stopClean127();e.Cancel=true;status.Text="正在处理下载，请完成后关闭";}else halt=true;};ShowRows();Shown+=(s,e)=>{if(realSession)StartResponsive();};
 }
 long[] amounts=new long[9];Color[] palette={Color.SlateBlue,Color.FromArgb(0,103,192),Color.CadetBlue,Color.CornflowerBlue,Color.SteelBlue,Color.SlateGray,Color.RosyBrown,Color.Gray};
 Item Selected(){return list.SelectedIndices.Count==0||list.SelectedIndices[0]>=rows.Count?null:rows[list.SelectedIndices[0]];}
 void Locate(){var x=Selected();if(x!=null)try{if(!File.Exists(x.path))throw new IOException();Process.Start("explorer.exe","/select,\""+x.path+"\"");}catch{status.Text="文件位置不可用，请重新扫描";}}
 IEnumerable<Item> Scope(){
 int v=view.SelectedIndex;
 var words=search.Text.Split(new[]{' '},StringSplitOptions.RemoveEmptyEntries);
 IEnumerable<Item> a=all;
 if(v>0&&v<9)a=a.Where(x=>x.kind==kinds[v]);
 if(v==9)a=a.Where(x=>fav.Contains(x.path));
 if(v==10)a=a.Where(x=>Labels(x)!="");
 if(v==11)a=a.OrderByDescending(x=>x.size);
 if(v==12)a=a.Where(x=>x.version).OrderBy(x=>x.key).ThenByDescending(x=>x.date);
 if(v==13)a=a.Where(x=>x.hash!="").OrderBy(x=>x.hash);
 if(v==14)a=a.Where(x=>x.date<DateTime.Now.AddYears(-1));
 return a;}
 void Scan(){
 var todo=new Stack<string>(roots);
 while(todo.Count>0&&!cancel){
 try{var d=new DirectoryInfo(todo.Pop());if((d.Attributes&FileAttributes.ReparsePoint)!=0){skipped++;continue;}
 foreach(var f in d.EnumerateFileSystemInfos()){
 while(paused6&&!cancel&&!halt)System.Threading.Thread.Sleep(90);if(cancel||halt)return;
 try{if((f.Attributes&(FileAttributes.ReparsePoint|FileAttributes.System|FileAttributes.Offline))!=0){skipped++;continue;}
 if(f.FullName.Equals(home,StringComparison.OrdinalIgnoreCase))continue;if(f is DirectoryInfo)todo.Push(f.FullName);else all.Add(new Item((FileInfo)f));}catch{skipped++;}
 }}catch{skipped++;}}
 Versions();}
 void Versions(){foreach(var g in all.GroupBy(x=>x.key).Where(g=>g.Count()>1))foreach(var x in g)x.version=true;
 }
 void Check(){
 foreach(var x in all)x.hash="";
 byte[] buf=new byte[262144];
 foreach(var g in all.Where(x=>x.size>0).GroupBy(x=>x.size).Where(g=>g.Count()>1)){
 var seen=new Dictionary<string,Item>();
 foreach(var x in g){
 while(paused6&&!cancel&&!halt)System.Threading.Thread.Sleep(90);if(cancel||halt)return;
 try{var f=new FileInfo(x.path);if(f.Length!=x.size||f.LastWriteTime!=x.date||(f.Attributes&(FileAttributes.ReparsePoint|FileAttributes.Offline))!=0){skipped++;continue;}
 using(var h=SHA256.Create())using(var stream=f.OpenRead()){
 int n;while((n=stream.Read(buf,0,buf.Length))>0){while(paused6&&!cancel&&!halt)System.Threading.Thread.Sleep(90);if(cancel||halt)return;h.TransformBlock(buf,0,n,buf,0);}
 h.TransformFinalBlock(buf,0,0);string id=Convert.ToBase64String(h.Hash);
 if(seen.ContainsKey(id))seen[id].hash=x.hash=id;else seen[id]=x;
 }}catch{skipped++;}
 }}}

 void Rollback(List<Item> old,int n,DateTime time){all=old;skipped=n;stamp=time;}
 async void Run(bool check){
 if(busy||refreshing||transfer6){MessageBox.Show(this,"文件任务正在进行，请完成后重试。","OKFile");return;}
 if(roots.Count==0){using(var d=new FolderBrowserDialog{Description=check?"选择目录，先扫描再核对重复内容（只读）":"选择要扫描的目录",ShowNewFolderButton=false}){if(d.ShowDialog(this)!=DialogResult.OK)return;Add(d.SelectedPath);}if(roots.Count==0)return;}
 bool follow=check&&all.Count==0;if(follow)check=false;
 if(paused6){if(MessageBox.Show(this,"后台任务已暂停，继续并开始本次任务？","OKFile",MessageBoxButtons.YesNo)!=DialogResult.Yes)return;paused6=false;}
 StopQuery();list.Enabled=true;ClearHits();result61="";
 busy=true;cancel=false;foreach(Control b in actions.Controls)b.Enabled=b==stop||b==more61||b.Text=="工具中心";search.Enabled=view.Enabled=list.Enabled=false;
 var old=all;int prev=skipped;var before=stamp;
 Details(null);if(!check){all=new List<Item>();skipped=0;}
 var checkBtn=buttons61.First(b=>b.Text=="核对内容");
 if(check||follow)checkBtn.Text=check?"核对中…":"扫描中…";
 status.Text=follow?"正在扫描，完成后自动核对内容…":check?"正在比对内容…":"正在扫描… 停止后不会保存本次清单。";
 try{
 await Task.Run(()=>{if(check)Check();else Scan();});
 stop.Enabled=false;
 if(!check){
 if(cancel){Rollback(old,prev,before);}
 else if(all.Count==0&&skipped>0){all=old;skipped=prev;throw new IOException("目录不可用，保留旧快照");}
 else{stamp=DateTime.Now;await Task.Run(()=>Save(true));MonitorRoots();}}
 if(follow&&!cancel&&all.Count>0){check=true;checkBtn.Text="核对中…";status.Text="正在核对文件内容…";stop.Enabled=true;await Task.Run(()=>Check());}
 if(check){int hits61=await Task.Run(()=>all.Count(x=>!String.IsNullOrEmpty(x.hash)));result61=cancel?"已停止核对，结果可能不完整。":"核对完成   ·   "+all.Count+" 项中有 "+hits61+" 个重复文件   ·   未移动或删除文件";}else if(follow&&!cancel)MessageBox.Show(this,"扫描范围内没有可核对的文件。","核对内容");
 search.Clear();view.SelectedIndex=check?13:0;ShowRows();
 status.Text=cancel?"已停止，未覆盖本地快照。":check?result61:"扫描完成，已保存本地快照。双击可定位原文件。";
 }catch(Exception e){ShowRows();status.Text="未完成 "+e.Message;MessageBox.Show(this,status.Text,"OKFile");}
 finally{checkBtn.Text="核对内容";busy=false;foreach(Control b in actions.Controls)b.Enabled=b!=stop;search.Enabled=view.Enabled=list.Enabled=true;}
 }
 static int TestTools(string txt){
 var a=new OKFile();var x=new Item(new FileInfo(txt));a.all.Add(x);
 if(!Filter("ext:txt size:<10mb test -foo")(x)||Filter("ext:wav")(x))return 20;
 if(a.ReadBody(x).Result!="OKFile")return 21;
 var plan=a.Plan(a.all,(i,n)=>"renamed_001");if(plan[0].issue!="")return 22;
 tags[x.path]="Tag";a.Commit(plan,false);if(!File.Exists(plan[0].dest)||Labels(a.all[0])!="Tag")return 23;
 a.Commit(a.Previous(),true);if(!File.Exists(txt)||Labels(a.all[0])!="Tag")return 24;
 if(a.Plan(a.all,(i,n)=>"CON")[0].issue=="")return 25;
 string two=Path.Combine(home,"other.txt");File.WriteAllText(two,"two");a.all.Add(new Item(new FileInfo(two)));
 if(a.Plan(a.all,(i,n)=>"same").Any(c=>c.issue==""))return 26;
 if(a.Plan(a.all,(i,n)=>"other")[0].issue=="")return 27;
 var duo=a.Plan(a.all,(i,n)=>"Test_"+n.ToString("D3"));a.Commit(duo,false);a.Commit(a.Previous(),true);
 if(File.ReadAllText(two)!="two"||File.ReadAllText(txt)!="OKFile")return 28;
 foreach(string rel in new[]{"word/document.xml","ppt/slides/slide1.xml","xl/sharedStrings.xml"}){
 var fn=Path.Combine(home,rel.Split('/')[0]+".zip");
 using(var zip=new System.IO.Compression.ZipArchive(File.Create(fn),System.IO.Compression.ZipArchiveMode.Create))
 using(var tw=new StreamWriter(zip.CreateEntry(rel).Open()))tw.Write("<root><t>声音</t><t>设计</t></root>");
 if(!Office(fn).Contains("声音设计"))return 29;}
 try{var img=Path.Combine(home,"ocr.png");using(var bmp=new Bitmap(780,200))using(var g=Graphics.FromImage(bmp)){g.Clear(Color.White);g.DrawString("HELLO FILE",new Font("Arial",65),Brushes.Black,10,10);bmp.Save(img);}
 var result=Task.Run(()=>a.ReadBody(new Item(new FileInfo(img)))).Result;Console.WriteLine("OCR "+result);
 var pdf=Path.Combine(home,"sample.pdf");var pages=new[]{"<< /Type /Catalog /Pages 2 0 R >>","<< /Type /Pages /Kids [3 0 R] /Count 1 >>","<< /Type /Page /Parent 2 0 R /MediaBox [0 0 600 300] /Resources << /Font << /F1 4 0 R >> >> /Contents 5 0 R >>","<< /Type /Font /Subtype /Type1 /BaseFont /Helvetica >>","<< /Length 42 >>\nstream\nBT /F1 48 Tf 40 145 Td (HELLO FILE) Tj ET\nendstream"};
 string doc="%PDF-1.4\n",refs="xref\n0 6\n0000000000 65535 f \n";int num=0;
 foreach(string elem in pages){refs+=doc.Length.ToString("D10")+" 00000 n \n";doc+=(++num)+" 0 obj\n"+elem+"\nendobj\n";}
 File.WriteAllText(pdf,doc+refs+"trailer\n<< /Size 6 /Root 1 0 R >>\nstartxref\n"+doc.Length+"\n%%EOF\n",System.Text.Encoding.ASCII);
 Console.WriteLine("PDF "+Task.Run(()=>a.ReadBody(new Item(new FileInfo(pdf)))).Result);}
 catch(Exception ex){Console.WriteLine(ex.GetBaseException().ToString());}
 return 0;}

 class Change{public Item file;public string dest;public string issue="";}
 List<Change> Plan(List<Item> files,Func<Item,int,string> build){return MakePlan112(files,build,p=>fav.Contains(p)||tags.ContainsKey(p));}
 List<Change> MakePlan112(List<Item> files,Func<Item,int,string> build,Func<string,bool> reserved){
 var plan=new List<Change>();int j=0;
 foreach(var x in files){
 var c=new Change{file=x,dest=x.path};plan.Add(c);
 try{string stem=build(x,j++),name=stem+Path.GetExtension(x.path);
 if(string.IsNullOrWhiteSpace(stem)||stem.EndsWith(".")||stem.Trim()!=stem||name.Length>255||name.IndexOfAny(Path.GetInvalidFileNameChars())>=0||Regex.IsMatch(name,@"^(con|prn|aux|nul|com[1-9]|lpt[1-9])(\.|$)",RegexOptions.IgnoreCase))throw new IOException("名称无效");
 c.dest=Path.Combine(Path.GetDirectoryName(x.path),name);
 if(c.dest==x.path){c.issue="不变";continue;}
 if(c.dest.Length>=260)throw new IOException("路径过长");
 if(File.Exists(c.dest)||Directory.Exists(c.dest)||reserved(c.dest))throw new IOException("目标已存在或有旧标记");
 var f=new FileInfo(x.path);
 if(!f.Exists||f.Length!=x.size||f.LastWriteTime!=x.date)throw new IOException("文件已变，请重扫");
 if((f.Attributes&(FileAttributes.System|FileAttributes.ReparsePoint|FileAttributes.Offline|FileAttributes.ReadOnly))!=0)throw new IOException("受保护");
 }catch(Exception e){c.issue=e.Message;}
 }
 foreach(var g in plan.GroupBy(c=>c.dest,StringComparer.OrdinalIgnoreCase).Where(g=>g.Count()>1))foreach(var c in g)c.issue="批次内重名";
 return plan;
 }
 string journal{get{return db+".rename";}}
 void LogPlan(List<Change> plan){
 Directory.CreateDirectory(home);var tmp=journal+Guid.NewGuid();
 using(var w=new BinaryWriter(File.Open(tmp,FileMode.CreateNew,FileAccess.Write))){w.Write(plan.Count);foreach(var c in plan){w.Write(c.file.path);w.Write(c.dest);w.Write(c.file.size);w.Write(c.file.date.ToBinary());}}
 if(File.Exists(journal))File.Replace(tmp,journal,null);else File.Move(tmp,journal);
 }
 List<Change> Previous(){
 var changes=new List<Change>();if(!File.Exists(journal))return changes;
 using(var r=new BinaryReader(File.OpenRead(journal))){
 for(int n=r.ReadInt32();n>0;n--){
 string orig=r.ReadString(),now=r.ReadString();long bytes=r.ReadInt64();DateTime when=DateTime.FromBinary(r.ReadInt64());
 if(!File.Exists(now)&&File.Exists(orig))continue;
 if(!String.Equals(Path.GetDirectoryName(orig),Path.GetDirectoryName(now),StringComparison.OrdinalIgnoreCase)||Path.GetExtension(orig)!=Path.GetExtension(now))throw new IOException("历史路径异常");
 changes.Add(new Change{file=new Item(now,bytes,when),dest=orig});
 }}return changes;
 }
 void Translate(string from,string to){
 if(fav.Remove(from))fav.Add(to);
 if(tags.ContainsKey(from)){tags[to]=tags[from];tags.Remove(from);}
 }
 void Commit(List<Change> plan,bool undo,bool checked141=false){
 if(!checked141)Protect141(plan.Select(c=>c.file.path));
 if(plan.Any(c=>c.issue!=""))throw new IOException("请先处理冲突");
 if(!undo)LogPlan(plan);
 var moved=new List<Change>();var map=new Dictionary<string,Item>(StringComparer.OrdinalIgnoreCase);
 try{
 foreach(var c in plan){
 var f=new FileInfo(c.file.path);
 if(!f.Exists||f.Length!=c.file.size||f.LastWriteTime!=c.file.date||File.Exists(c.dest)||Directory.Exists(c.dest))throw new IOException("文件或目标已发生变化，操作中止");
 File.Move(c.file.path,c.dest);moved.Add(c);}
 }catch(Exception ex){
 int left=0;foreach(var c in moved.AsEnumerable().Reverse())try{File.Move(c.dest,c.file.path);}catch{left++;}
 throw new IOException(ex.Message+(left>0?"；未能回退 "+left+" 项，请核对目录并重新扫描":"。已移动的文件均已回退。"));}
 foreach(var c in moved){Track(undo?"撤销改名":"改名",c.file.path,c.dest);map[c.file.path]=new Item(c.dest,c.file.size,c.file.date);Translate(c.file.path,c.dest);}
 for(int j=0;j<all.Count;j++){Item replacement;if(map.TryGetValue(all[j].path,out replacement))all[j]=replacement;all[j].version=false;}
 Versions();ClearHits();ShowRows();
 try{Save(false);Save(true);if(undo)LogPlan(new List<Change>());}catch(Exception e){throw new IOException("改名已完成，但本地记录未完全更新，请重新扫描。"+e.Message);}
 }
 void Rename(bool back){
 if(!back&&stage080!=null){OpenRename112(external);return;}
 if(busy||renderPending){status.Text="请等当前筛选完成后再改名";return;}
 try{
 var old=back?Previous():new List<Change>();
 var selected=back?old.Select(c=>c.file).ToList():external??list.SelectedIndices.Cast<int>().Select(n=>rows[n]).ToList();
 if(selected.Count==0){MessageBox.Show(back?"没有可撤销的改名记录":"请先选中文件。按 Ctrl 或 Shift 可多选。");return;}
 if(selected.Count>5000){MessageBox.Show("每批最多 5000 个文件，请缩小范围。");return;}
 StopSound();
 using(var d=new Form{Icon=System.Drawing.Icon.ExtractAssociatedIcon(Application.ExecutablePath),Text=back?"撤销上次改名":"批量改名   /   预览",Font=Font,BackColor=BackColor,StartPosition=FormStartPosition.CenterParent,ClientSize=new Size(Px(900),Px(540)),AutoScroll=true}){
 Func<string,int,int,int,TextBox> field=(label,x,fy,w)=>{var l=new Label{Text=label};Put(d,l,Px(x),Px(fy),Px(w),Px(22));var t=new TextBox();Put(d,t,Px(x),Px(fy+24),Px(w),Px(29));return t;};
 var find=field("查找",18,12,190);var replace=field("替换为",220,12,190);var pre=field("前缀",422,12,164);var post=field("后缀",598,12,163);
 var regex=new CheckBox{Text="正则表达式"};Put(d,regex,Px(772),Px(34),Px(123),Px(30));
 var format=field("模板   ·   {name} 原名   {n} 编号   例   Foley_{name}_{n}",18,74,425);format.Text="{name}";
 var first=field("起始编号",455,74,82);first.Text="1";var digits=field("位数",550,74,65);digits.Text="3";
 var casing=new ComboBox{DropDownStyle=ComboBoxStyle.DropDownList};casing.Items.AddRange(new[]{"原大小写","全部大写","全部小写"});casing.SelectedIndex=0;Put(d,casing,Px(630),Px(98),Px(135),Px(32));
 if(back)foreach(Control ctl in d.Controls)ctl.Visible=false;
 int y=back?14:144;
 var grid=new ListView{View=View.Details,FullRowSelect=true};Put(d,grid,Px(18),Px(y),Px(864),Px(445-y));Keys714(grid);grid.Columns.Add("原文件名",Px(220));grid.Columns.Add("新文件名",Px(220));grid.Columns.Add("检查",Px(155));grid.Columns.Add("所在目录",Px(250));
 var info=new Label();Put(d,info,Px(18),Px(459),Px(660),Px(78));
 var apply=new Button{Text=back?"确认撤销":"执行改名",BackColor=Color.FromArgb(228,211,214)};Put(d,apply,Px(730),Px(469),Px(152),Px(45));
 List<Change> ready=null;
 Action refresh=()=>{
 apply.Enabled=false;grid.BeginUpdate();grid.Items.Clear();
 try{
 int start=back?0:int.Parse(first.Text),width=back?1:int.Parse(digits.Text);if(width<1||width>9||start<0||start>1000000000)throw new Exception("位数 1–9，起始值 0–1000000000");
 var re=regex.Checked&&find.Text!=""?new Regex(find.Text,RegexOptions.None,TimeSpan.FromMilliseconds(60)):null;
 var plan=Plan(selected,(i,n)=>{
 if(back)return Path.GetFileNameWithoutExtension(old[n].dest);
 string s=Path.GetFileNameWithoutExtension(i.path);
 if(re!=null)s=re.Replace(s,replace.Text);else if(find.Text!="")s=s.Replace(find.Text,replace.Text);
 s=pre.Text+format.Text.Replace("{n}",(n+start).ToString("D"+width)).Replace("{name}",s)+post.Text;
 return casing.SelectedIndex==1?s.ToUpperInvariant():casing.SelectedIndex==2?s.ToLowerInvariant():s;});
 foreach(var c in plan){var line=new ListViewItem(new[]{c.file.name,Path.GetFileName(c.dest),c.issue==""?"可执行":c.issue,Path.GetDirectoryName(c.file.path)});if(c.issue!="")line.ForeColor=Color.Firebrick;grid.Items.Add(line);}
 ready=plan.Where(c=>c.issue!="不变").ToList();int errors=ready.Count(c=>c.issue!="");
 apply.Enabled=ready.Count>0&&errors==0;
 info.Text="待改 "+ready.Count+" 项   ·   冲突 "+errors+" 项   ·   保留扩展名与目录，禁止覆盖。\r\n改名可能影响工程引用。仅保留上一批撤销记录。";
 }catch(Exception e){info.Text=e.Message;}finally{grid.EndUpdate();}};
 foreach(var t in new[]{find,replace,pre,post,format,first,digits})t.TextChanged+=(s,e)=>refresh();regex.CheckedChanged+=(s,e)=>refresh();casing.SelectedIndexChanged+=(s,e)=>refresh();
 apply.Click+=(s,e)=>{if(MessageBox.Show(d,"即将修改 "+ready.Count+" 个真实文件名。工程引用不会自动更新，继续吗？","确认修改磁盘文件",MessageBoxButtons.YesNo,MessageBoxIcon.Warning,MessageBoxDefaultButton.Button2)!=DialogResult.Yes)return;
 try{Commit(ready,back);}catch(Exception err){MessageBox.Show(err.Message);d.Close();return;}status.Text="已"+(back?"撤销":"修改")+" "+ready.Count+" 个文件名";d.Close();};
 refresh();d.ShowDialog(this);}
 }catch(Exception e){MessageBox.Show(e.Message);}
 }

 static bool Contains(string a,string b){return a.IndexOf(b,StringComparison.OrdinalIgnoreCase)>=0;}
 static Func<Item,bool> Filter(string raw){
 var terms=new List<Func<Item,bool>>();
 foreach(Match m in Regex.Matches(raw,@"(?:[^\s""]+|""[^""]*"")+")){
 string s=m.Value.Replace("\"","");bool neg=s.StartsWith("-")&&s.Length>1;if(neg)s=s.Substring(1);
 Func<Item,bool> pred;
 var z=Regex.Match(s,@"^size:([<>]=?)(\d+(?:\.\d+)?)(kb|mb|gb|tb|b)?$",RegexOptions.IgnoreCase);
 if(z.Success){
 double sz=double.Parse(z.Groups[2].Value,System.Globalization.CultureInfo.InvariantCulture)*Math.Pow(1024,Array.IndexOf(new[]{"b","kb","mb","gb","tb"},z.Groups[3].Value==""?"b":z.Groups[3].Value.ToLowerInvariant()));
 string op=z.Groups[1].Value;pred=x=>op==">"?x.size>sz:op=="<"?x.size<sz:op==">="?x.size>=sz:x.size<=sz;
 }else if(s.StartsWith("ext:",StringComparison.OrdinalIgnoreCase)){
 var exts=s.Substring(4).Replace(".","").Split(';',',','|');pred=x=>exts.Contains(Path.GetExtension(x.name).TrimStart('.'),StringComparer.OrdinalIgnoreCase);
 }else if(s.StartsWith("path:",StringComparison.OrdinalIgnoreCase))pred=x=>Contains(x.path,s.Substring(5));
 else if(s.StartsWith("tag:",StringComparison.OrdinalIgnoreCase))pred=x=>Contains(Labels(x),s.Substring(4));
 else if(s.StartsWith("name:",StringComparison.OrdinalIgnoreCase))pred=x=>Contains(x.name,s.Substring(5));
 else if(s.IndexOfAny(new[]{'*','?'})>=0){var re=new Regex("^"+Regex.Escape(s).Replace("\\*",".*").Replace("\\?",".")+"$",RegexOptions.IgnoreCase,TimeSpan.FromMilliseconds(50));pred=x=>re.IsMatch(x.name);}
 else pred=x=>Contains(x.path,s)||Contains(x.kind,s)||Contains(Labels(x),s);
 if(neg)terms.Add(x=>!pred(x));else terms.Add(pred);
 }return x=>terms.All(test=>test(x));
 }
 static string Office(string p){
 var result=new System.Text.StringBuilder();
 using(var zip=new System.IO.Compression.ZipArchive(File.OpenRead(p),System.IO.Compression.ZipArchiveMode.Read)){
 long total=0;
 foreach(var e in zip.Entries){
 if(!Regex.IsMatch(e.FullName,@"^(word/(document|header\d+|footer\d+)|ppt/slides/slide\d+|xl/(sharedStrings|worksheets/sheet\d+))\.xml$"))continue;
 if((total+=e.Length)>64000000)throw new IOException();
 using(var r=System.Xml.XmlReader.Create(e.Open(),new System.Xml.XmlReaderSettings{DtdProcessing=System.Xml.DtdProcessing.Prohibit,XmlResolver=null,CloseInput=true,MaxCharactersInDocument=64000000})){
 while(r.Read()){
 if(r.NodeType==System.Xml.XmlNodeType.Text)result.Append(r.Value);
 if(r.NodeType==System.Xml.XmlNodeType.EndElement&&(r.LocalName=="p"||r.LocalName=="si"||r.LocalName=="c"))result.AppendLine();
 }}}
 }return result.ToString();
 }
 static async Task<string> Recognize(Windows.Storage.Streams.IRandomAccessStream data){
 var decoder=await Windows.Graphics.Imaging.BitmapDecoder.CreateAsync(data);
 var engine=Windows.Media.Ocr.OcrEngine.TryCreateFromUserProfileLanguages();if(engine==null)throw new IOException();
 uint max=Math.Max(decoder.PixelHeight,decoder.PixelWidth);if(max==0||max>18000)throw new IOException();
 double factor=Math.Min(1,Math.Min(3000,Windows.Media.Ocr.OcrEngine.MaxImageDimension)/(double)max);
 var t=new Windows.Graphics.Imaging.BitmapTransform{ScaledWidth=(uint)Math.Max(1,decoder.PixelWidth*factor),ScaledHeight=(uint)Math.Max(1,decoder.PixelHeight*factor)};
 using(var bmp=await decoder.GetSoftwareBitmapAsync(Windows.Graphics.Imaging.BitmapPixelFormat.Bgra8,Windows.Graphics.Imaging.BitmapAlphaMode.Premultiplied,t,Windows.Graphics.Imaging.ExifOrientationMode.RespectExifOrientation,Windows.Graphics.Imaging.ColorManagementMode.DoNotColorManage)){
 var r=await engine.RecognizeAsync(bmp);return r.Text;}
 }
 async Task<string> ReadBody(Item i){
 if(i.size>64000000||(File.GetAttributes(i.path)&(FileAttributes.Offline|FileAttributes.ReparsePoint))!=0)throw new IOException();
 string ext=Path.GetExtension(i.name).ToLowerInvariant();
 if(ext==".docx"||ext==".xlsx"||ext==".pptx")return Office(i.path);
 if(Regex.IsMatch(ext,@"^\.(pdf|jpg|jpeg|png|bmp|tiff?)$")){
 using(var stream=File.OpenRead(i.path))using(var data=stream.AsRandomAccessStream()){
 if(ext!=".pdf")return await Recognize(data);
 var pdf=await Windows.Data.Pdf.PdfDocument.LoadFromStreamAsync(data);
 var text=new System.Text.StringBuilder();
 for(uint page=0;page<pdf.PageCount&&!cancel;page++){
 using(var pp=pdf.GetPage(page))using(var mem=new Windows.Storage.Streams.InMemoryRandomAccessStream()){
 double ratio=2000/Math.Max(pp.Size.Width,pp.Size.Height);
 await pp.RenderToStreamAsync(mem,new Windows.Data.Pdf.PdfPageRenderOptions{DestinationWidth=(uint)Math.Max(1,pp.Size.Width*ratio),DestinationHeight=(uint)Math.Max(1,pp.Size.Height*ratio)});
 mem.Seek(0);text.AppendLine(await Recognize(mem));}}
 return text.ToString();}}
 using(var sr=new StreamReader(i.path,new System.Text.UTF8Encoding(false,true),true)){
 try{return sr.ReadToEnd();}catch(System.Text.DecoderFallbackException){return File.ReadAllText(i.path,System.Text.Encoding.GetEncoding(936));}}
 }
 Dictionary<Item,string> hits;
 Button bodyButton;
 void ClearHits(){hits=null;bodyButton.Text="搜正文";list.Columns[2].Text="标签";list.Columns[2].Width=Px(118);}
 async void Body(){
 if(busy)return;
 if(hits!=null){ClearHits();ShowRows();return;}
 string q=search.Text.Trim();if(q==""){status.Text="输入要找的一段原文，然后点击搜正文。范围为当前分类。";search.Focus();return;}
 var files=Scope().Where(i=>Regex.IsMatch(i.name,@"\.(txt|ini|srt|vtt|md|log|csv|rpp|xml|json|js|py|rs|cs|lua|html|yaml|yml|docx|xlsx|pptx|pdf|png|jpg|jpeg|bmp|tiff?)$",RegexOptions.IgnoreCase)).ToList();
 bool ocr=false;
 if(files.Any(i=>Regex.IsMatch(i.name,@"\.(pdf|png|jpg|jpeg|bmp|tiff?)$",RegexOptions.IgnoreCase))){
 var choice=MessageBox.Show("是否同时识别 PDF 和图片？使用 Windows 本机 OCR，耗时较长。\n选「否」仅查文本及 Office 文档。","正文搜索 · 当前分类",MessageBoxButtons.YesNoCancel,MessageBoxIcon.Question,MessageBoxDefaultButton.Button2);
 if(choice==DialogResult.Cancel)return;ocr=choice==DialogResult.Yes;}
 if(!ocr)files.RemoveAll(i=>Regex.IsMatch(i.name,@"\.(pdf|png|jpg|jpeg|bmp|tiff?)$",RegexOptions.IgnoreCase));
 busy=true;cancel=false;foreach(Control b in actions.Controls)b.Enabled=b==stop;search.Enabled=view.Enabled=list.Enabled=false;
 var found=new Dictionary<Item,string>();int failed=0,done=0;
 try{await Task.Run(async ()=>{
 var watch=Stopwatch.StartNew();
 foreach(var i in files){
 if(cancel)break;
 try{string t=await ReadBody(i);string key=q;
 int at=t.IndexOf(key,StringComparison.OrdinalIgnoreCase);
 if(at<0&&ocr&&Regex.IsMatch(i.name,@"\.(pdf|png|jpg|jpeg|bmp|tiff?)$",RegexOptions.IgnoreCase)){t=Regex.Replace(t,@"\s+","");key=Regex.Replace(q,@"\s+","");at=t.IndexOf(key,StringComparison.OrdinalIgnoreCase);}
 if(at>=0){int p=Math.Max(0,at-12);found[i]=Regex.Replace(t.Substring(p,Math.Min(t.Length-p,90)),@"\s+"," ");}}
 catch{failed++;}done++;
 if(watch.ElapsedMilliseconds>250&&!IsDisposed){watch.Restart();string info="正在查正文   "+done+" / "+files.Count+"   ·   命中 "+found.Count;BeginInvoke((Action)(()=>status.Text=info));}
 }});
 hits=found;bodyButton.Text="退出正文";list.Columns[2].Text="命中片段";list.Columns[2].Width=Px(230);ShowRows();
 status.Text=(cancel?"已停止":"正文搜索完成")+"   ·   已处理 "+done+"   ·   命中 "+found.Count+"   ·   无法读取或超限 "+failed+"   ·   修改搜索词退出正文结果";
 }finally{busy=false;foreach(Control b in actions.Controls)b.Enabled=b!=stop;search.Enabled=view.Enabled=list.Enabled=true;}
 }
 [STAThread] static int Main(string[] args){if(args.Length>1&&args[0]=="--native-menu")return Native130.ShowMenu(args.Skip(1).ToArray());if(args.Length==2&&args[0]=="--download-look")return Look6(args[1],true);if(args.Length==2&&args[0]=="--look")return Look6(args[1],true);if(args.Length==1&&args[0]=="--pink-demo"){Application.EnableVisualStyles();new OKFile().DemoPink();return 0;}
 try{if(args.Length==1&&args[0]=="--ui-test")return UITest();if(args.Length==5&&args[0]=="--apply")return ApplyLocal(args);if(args.Length==1&&args[0]=="--integration-test")return IntegrationTest();if(!(args.Length==1&&args[0]=="--test")&&!First(args))return 0;if(args.Length==1&&args[0]=="--test")Application.SetUnhandledExceptionMode(UnhandledExceptionMode.ThrowException);else Guard82();Application.EnableVisualStyles();if(args.Length==1&&args[0]=="--test"){foreach(float zoom in new float[]{1.25f,1.5f}){simulate=zoom;using(var d=new OKFile()){if(d.view.ItemHeight!=d.Px(34)||d.center.Right>d.inspect.Left+2||d.search.Right>d.center.Width)return 12;}}simulate=0;}var app=new OKFile();
 if(args.Length==1&&args[0]=="--test"){
 home=Path.Combine(AppDomain.CurrentDomain.BaseDirectory,Guid.NewGuid().ToString());db=Path.Combine(home,"catalog.bin");
 app.Add(Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"sample"));app.Scan();app.Check();app.view.SelectedIndex=13;
 if(app.rows.Count!=2||app.all.Count!=3||app.all.Count(x=>x.version)!=2)return 2;
 var i=app.rows.First();tags[i.path]="重甲 Foley";fav.Add(i.path);app.Save(true);app.Save(false);tags.Clear();fav.Clear();
 var b=new OKFile();b.Restore();b.view.SelectedIndex=2;if(b.rows.Count!=3)return 3;
 b.search.Text="重甲 Foley";b.view.SelectedIndex=9;if(b.rows.Count!=1)return 4;
 var prior=b.all;b.all=new List<Item>();b.cancel=true;b.Scan();if(b.cancel)b.Rollback(prior,0,b.stamp);if(b.all.Count!=3)return 5;b.Save(true);
 
 
 var png=Path.Combine(home,"image.png");using(var pic=new Bitmap(40,30))pic.Save(png,System.Drawing.Imaging.ImageFormat.Png);
 var txt=Path.Combine(home,"test.txt");File.WriteAllText(txt,"OKFile");
 var wav=Path.Combine(home,"test.wav");using(var w=new BinaryWriter(File.Create(wav))){w.Write(0x46464952);w.Write(2036);w.Write(0x45564157);w.Write(0x20746d66);w.Write(16);w.Write(65537);w.Write(48000);w.Write(96000);w.Write(1048578);w.Write(0x61746164);w.Write(2000);w.Write(new byte[2000]);}
 foreach(var p in new[]{png,wav,txt}){var work=b.LoadPreview(new Item(new FileInfo(p)));while(!work.IsCompleted){System.Threading.Thread.Sleep(80);Application.DoEvents();}work.GetAwaiter().GetResult();
 if(p==txt?b.snippet.Text!="OKFile":b.picture.Image==null)return 8;}
 b.search.Clear();b.view.SelectedIndex=0;b.all.Add(new Item(new FileInfo(txt)));b.ShowRows();b.StartPosition=FormStartPosition.Manual;b.Location=new Point(-5000,-5000);b.Show();b.list.Items[0].Selected=true;Application.DoEvents();b.list.Items[0].Selected=false;b.list.Items[3].Selected=true;for(int j=0;j<20&&b.snippet.Text!="OKFile";j++){System.Threading.Thread.Sleep(80);Application.DoEvents();}if(b.pathBox.Text!=txt||b.snippet.Text!="OKFile")return 9;b.Close();int result=TestTools(txt);if(result!=0)return result;int cleanTest=CleanTest();return cleanTest==0?ZipTest():cleanTest;}
 shell82=app;app.realSession=true;app.light7=app.Read6("prefs6").Contains("极简常驻");
 if((args.Length==2&&(args[0]=="--copy"||args[0]=="--reaper"))||(args.Length==1&&args[0]=="--quiet")||app.light7&&args.Length==0){app.WindowState=FormWindowState.Minimized;app.Shown+=(s,e)=>app.Hide();}Application.Run(app);return 0;}catch(Exception ex){if(!(args.Length==1&&args[0]=="--test"))Log82("main",ex);if(args.Length>0)Console.WriteLine(ex);else MessageBox.Show(ex.Message);return 7;}}
}






















