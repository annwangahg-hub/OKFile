using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Drawing;
using System.Windows.Forms;

partial class OKFile {
 internal sealed class Favorite151 {
 public string PathName,Alias="",Group="",Tint="White";
 public bool Folder;
 public string Title {get{var n=Path.GetFileName(PathName);return Alias!=""?Alias:n==""?PathName:n;}}
 public Favorite151(string path,bool folder){PathName=path;Folder=folder;}
 public Favorite151 Copy(){return (Favorite151)MemberwiseClone();}
 }
 internal sealed class Book151 {
 public readonly List<Favorite151> Rows=new List<Favorite151>();
 public Favorite151 Find(string path){return Rows.FirstOrDefault(x=>CI.Equals(x.PathName,path));}
 public void Import(IEnumerable<string> legacy,IEnumerable<string> stars){
 var seen=new HashSet<string>(Rows.Select(x=>x.PathName),CI);
 foreach(var line in legacy){
 var a=line.Split('\t');if(a.Length<2||a[0]==""||!seen.Add(a[0]))continue;
 Rows.Add(new Favorite151(a[0],true){Tint=a[1]});
 }
 foreach(var path in stars)if(seen.Add(path))Rows.Add(new Favorite151(path,false));
 }
 public void Sync(HashSet<string> stars){
 Rows.RemoveAll(x=>!x.Folder&&!stars.Contains(x.PathName));
 Import(new string[0],stars);
 }
 public void Move(Favorite151 x,int delta,string group){
 int i=Rows.IndexOf(x);if(i<0||Math.Abs(delta)!=1)return;
 for(int j=i+delta;j>=0&&j<Rows.Count;j+=delta){
 if(group!=null&&!CI.Equals(Rows[j].Group,group))continue;
 Rows[i]=Rows[j];Rows[j]=x;return;
 }
 }
 public void Write(BinaryWriter w){
 w.Write("OKF151");w.Write(Rows.Count);
 foreach(var x in Rows){w.Write(x.PathName);w.Write(x.Folder);w.Write(x.Alias);w.Write(x.Group);w.Write(x.Tint);}
 }
 public void Read(BinaryReader r){
 if(r.ReadString()!="OKF151")throw new InvalidDataException("未知收藏格式");
 int count=r.ReadInt32();if(count<0||count>r.BaseStream.Length-r.BaseStream.Position)throw new InvalidDataException();
 var parsed=new List<Favorite151>();
 for(int i=0;i<count;i++)parsed.Add(new Favorite151(r.ReadString(),r.ReadBoolean()){Alias=r.ReadString(),Group=r.ReadString(),Tint=r.ReadString()});
 Rows.Clear();Rows.AddRange(parsed);
 }
 }
 readonly Book151 book151=new Book151();
 bool broken151;
 Action refresh151,sideRefresh151;
 void Restore151(BinaryReader r){
 if(r!=null&&r.BaseStream.Position<r.BaseStream.Length)book151.Read(r);
 else book151.Import(File.Exists(Local("pins6"))?File.ReadAllLines(Local("pins6")):new string[0],fav);
 book151.Sync(fav);
 }
 void Change151(Action change){
 var before=book151.Rows.Select(x=>x.Copy()).ToList();
 var stars=new HashSet<string>(fav,CI);
 try{change();Save(false);}
 catch{book151.Rows.Clear();book151.Rows.AddRange(before);fav=stars;throw;}
 if(view!=null&&!busy&&view.SelectedIndex==9)ShowRows();else if(list!=null)list.Invalidate();
 }
 void Add151(IEnumerable<string> input,string group=""){
 var paths=input.Distinct(CI).ToArray();
 if(paths.Length==0)return;
 Change151(()=>{
 var added=new List<Favorite151>();
 foreach(var path in paths){
 if(book151.Find(path)!=null)continue;
 bool folder=Directory.Exists(path);
 if(!folder&&!File.Exists(path))throw new IOException("路径不可用："+path);
 if(!folder)fav.Add(path);
 added.Add(new Favorite151(path,folder){Group=group});
 }
 book151.Rows.InsertRange(0,added);
 });
 if(status!=null)status.Text="已在收藏夹中 · "+paths.Length+" 项";
 }
 void Drop151(Control c,Func<string> group){
 c.AllowDrop=true;
 c.DragEnter+=(s,e)=>e.Effect=e.Data.GetDataPresent(DataFormats.FileDrop)?DragDropEffects.Copy:DragDropEffects.None;
 c.DragDrop+=(s,e)=>{try{var paths=e.Data.GetData(DataFormats.FileDrop) as string[];if(paths!=null)Add151(paths,group());}catch(Exception ex){MessageBox.Show(ex.Message,"添加收藏");}};
 }
 void Launch151(string path){try{Open140(path);}catch(Exception ex){MessageBox.Show(ex.Message+"\n"+path,"打开收藏");}}
 void Rail151(Control side,Control category){
 var nav=nav080["收藏夹"];Drop151(nav,()=>"");
 var toggle=new Button{Text="▸",FlatStyle=FlatStyle.Flat,AccessibleName="展开常用收藏",BackColor=nav.BackColor};
 toggle.FlatAppearance.BorderSize=0;
 Put(side,toggle,nav.Right-Px(33),nav.Top,Px(33),nav.Height);toggle.BringToFront();Drop151(toggle,()=>"");
 var quick=new ListBox{Visible=false,BorderStyle=BorderStyle.None,IntegralHeight=false,HorizontalScrollbar=true,BackColor=side.BackColor,DrawMode=DrawMode.OwnerDrawFixed,ItemHeight=Px(31)};
 side.Controls.Add(quick);Drop151(quick,()=>"");
 quick.DrawItem+=(s,e)=>{if(e.Index<0||e.Index>=quick.Items.Count)return;e.DrawBackground();
 var x=quick.Items[e.Index] as Favorite151;
 if(x!=null)using(var brush=new SolidBrush(x.Tint=="White"?Color.RosyBrown:Color.FromName(x.Tint)))e.Graphics.FillEllipse(brush,e.Bounds.Left+2,e.Bounds.Top+Px(11),Px(9),Px(9));
 var box=e.Bounds;box.X+=Px(16);box.Width-=Px(16);
 TextRenderer.DrawText(e.Graphics,x==null?"＋ 添加收藏":x.Title,Font,box,e.ForeColor,TextFormatFlags.EndEllipsis|TextFormatFlags.VerticalCenter|TextFormatFlags.NoPrefix);};
 Action fit=()=>quick.Bounds=view.Bounds;
 view.SizeChanged+=(s,e)=>fit();view.LocationChanged+=(s,e)=>fit();fit();
 sideRefresh151=()=>{quick.BeginUpdate();try{quick.Items.Clear();foreach(var x in book151.Rows)quick.Items.Add(x);quick.Items.Add("+");}finally{quick.EndUpdate();}};
 sideRefresh151();
 toggle.Click+=(s,e)=>{bool expanded=!quick.Visible;quick.Visible=expanded;view.Visible=!expanded;toggle.Text=expanded?"▾":"▸";category.Text=expanded?"  常用收藏":"  文件分类";if(expanded){fit();quick.BringToFront();}};
 quick.MouseClick+=(s,e)=>{int i=quick.IndexFromPoint(e.Location);if(i<0||e.Button!=MouseButtons.Left)return;var x=quick.Items[i] as Favorite151;if(x==null)NavigateHub080(5);else Launch151(x.PathName);};
 }
 void Edit151(Favorite151 x){
 using(var d=Window6("编辑收藏",420,265)){
 var alias=new TextBox{Text=x.Alias,MaxLength=120};
 var group=new ComboBox{Text=x.Group,MaxLength=60};
 group.Items.AddRange(book151.Rows.Select(y=>y.Group).Where(y=>y!="").Distinct(CI).ToArray());
 var tint=new ComboBox{DropDownStyle=ComboBoxStyle.DropDownList};
 var colors=new[]{"White","MistyRose","LightCyan","Honeydew","Lavender","LemonChiffon","PeachPuff"};
 tint.Items.AddRange(new[]{"默认","粉色","浅蓝","浅绿","淡紫","浅黄","杏色"});tint.SelectedIndex=Math.Max(0,Array.IndexOf(colors,x.Tint));
 int yPos=18;
 foreach(var pair in new[]{Tuple.Create("显示名称",(Control)alias),Tuple.Create("分组", (Control)group),Tuple.Create("颜色",(Control)tint)}){
 Put(d,new Label{Text=pair.Item1,TextAlign=ContentAlignment.MiddleLeft},Px(16),Px(yPos),Px(90),Px(30));Put(d,pair.Item2,Px(112),Px(yPos),Px(284),Px(30));yPos+=45;}
 Put(d,new Label{Text="名称留空使用原名。输入新组名即可创建分组。\n只修改收藏信息，原文件保持不变。"},Px(16),Px(157),Px(390),Px(49));
 var ok=new Button{Text="保存",DialogResult=DialogResult.OK};Put(d,ok,Px(304),Px(211),Px(92),Px(36));d.AcceptButton=ok;
 if(d.ShowDialog(this)==DialogResult.OK)Change151(()=>{x.Alias=alias.Text.Trim();x.Group=group.Text.Trim();x.Tint=colors[tint.SelectedIndex];});
 }}
 Panel Favorites151(Control parent,Label info){
 var panel=new Panel{Dock=DockStyle.Fill,Visible=false};
 var tools=new FlowLayoutPanel{Dock=DockStyle.Top,Height=Px(88),AutoScroll=true};
 var grid=new ListView{Dock=DockStyle.Fill,View=View.Details,FullRowSelect=true,HideSelection=false,MultiSelect=true,ShowItemToolTips=true};
 foreach(var col in new[]{"显示名称","分组","类型","原始路径"})grid.Columns.Add(col,Px(col=="显示名称"?210:col=="原始路径"?540:col=="类型"?85:140));
 var empty=new Label{Dock=DockStyle.Fill,TextAlign=ContentAlignment.MiddleCenter,ForeColor=Color.DimGray,Text="把文件或文件夹拖到这里\n\n也可以点击上方添加，或在搜索结果上右键加入收藏夹"};
 panel.Controls.AddRange(new Control[]{grid,empty,tools});parent.Controls.Add(panel);panel.BringToFront();
 var groups=new ComboBox{DropDownStyle=ComboBoxStyle.DropDownList,Width=Px(135)};tools.Controls.Add(groups);
 Func<string> scope=()=>groups.SelectedIndex<=0?null:groups.SelectedIndex==1?"":(string)groups.SelectedItem;
 foreach(var c in new Control[]{grid,empty,panel,tools})Drop151(c,()=>scope()??"");
 Func<Favorite151[]> selected=()=>grid.SelectedItems.Cast<ListViewItem>().Select(i=>(Favorite151)i.Tag).ToArray();
 Func<Favorite151> one=()=>{var a=selected();if(a.Length!=1)throw new IOException("请选中一项收藏");return a[0];};
 bool loading=false;
 refresh151=()=>{
 if(panel.IsDisposed||panel.Disposing||!panel.Visible||loading)return;
 var paths=new HashSet<string>(selected().Select(x=>x.PathName),CI);string prior=scope();
 loading=true;grid.BeginUpdate();
 try{
 groups.Items.Clear();groups.Items.AddRange(new[]{"全部分组","未分组"});groups.Items.AddRange(book151.Rows.Select(x=>x.Group).Where(x=>x!="").Distinct(CI).ToArray());
 groups.SelectedIndex=prior==null?0:prior==""?1:Math.Max(0,Enumerable.Range(2,groups.Items.Count-2).FirstOrDefault(i=>CI.Equals((string)groups.Items[i],prior)));
 var g=scope();grid.Items.Clear();
 foreach(var x in book151.Rows.Where(x=>g==null||CI.Equals(g,x.Group))){
 var row=new ListViewItem(new[]{x.Title,x.Group==""?"未分组":x.Group,x.Folder?"文件夹":"文件",x.PathName}){Tag=x,BackColor=Color.FromName(x.Tint),ToolTipText=x.PathName};
 grid.Items.Add(row);if(paths.Contains(x.PathName)){row.Selected=true;row.Focused=true;}}
 empty.Visible=grid.Items.Count==0;grid.Visible=!empty.Visible;
 info.Text="  "+grid.Items.Count+" 项  ·  双击打开  ·  拖入即可收藏  ·  移除收藏不会删除文件";
 }finally{grid.EndUpdate();loading=false;}
 if(grid.SelectedIndices.Count>0)grid.EnsureVisible(grid.SelectedIndices[0]);
 };
 groups.SelectedIndexChanged+=(s,e)=>{if(!loading)refresh151();};
 panel.VisibleChanged+=(s,e)=>{if(panel.Visible)refresh151();};
 B6(tools,"＋ 文件",()=>{using(var dlg=new OpenFileDialog{Multiselect=true})if(dlg.ShowDialog()==DialogResult.OK)Add151(dlg.FileNames,scope()??"");});
 B6(tools,"＋ 文件夹",()=>{using(var dlg=new FolderBrowserDialog())if(dlg.ShowDialog()==DialogResult.OK)Add151(new[]{dlg.SelectedPath},scope()??"");});
 B6(tools,"编辑名称 / 分组 / 颜色",()=>{var x=one();Edit151(x);if(scope()!=null&&!CI.Equals(scope(),x.Group))groups.SelectedIndex=0;});
 foreach(int delta in new[]{-1,1})B6(tools,delta<0?"↑ 上移":"↓ 下移",()=>{var x=one();Change151(()=>book151.Move(x,delta,scope()));});
 tools.SetFlowBreak(tools.Controls[tools.Controls.Count-1],true);
 B6(tools,"打开",()=>Launch151(one().PathName));
 B6(tools,"定位",()=>Locate6(one().PathName));
 B6(tools,"复制路径",()=>CopyPaths(selected().Select(x=>x.PathName)));
 B6(tools,"移除收藏",()=>{var a=selected();if(a.Length==0)return;Change151(()=>{foreach(var x in a){book151.Rows.Remove(x);fav.Remove(x.PathName);}});});
 grid.ItemActivate+=(s,e)=>{var a=selected();if(a.Length==1)Launch151(a[0].PathName);};
 return panel;
 }
}
