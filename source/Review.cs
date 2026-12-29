using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
partial class OKFile {
bool pinkDemo;
void DemoPink(){
 pinkDemo=true;scale=1.5f;
 var list=new List<Candidate>();
 string[] names={"Example-2.9.2-Windows.zip","Viewer-0.3.4.zip","LLVM-23.1.7-win64 (1).msi","Studio-v1.0.24-win-x64-portable (1).zip","Road trip photos.zip","Tool-1.1.7.zip"};
 for(int i=0;i<32;i++){
 string p=@"C:\Example\"+(i<6?names[i]:"Sound Pack "+i+" (1).zip");
 list.Add(new Candidate{p=p,keep=i<2,size=(long)(1048576*new double[]{32.35,49.56,143.16,105.88,38.42,36.3}[i%6]),why=i<2?"保留 v"+(i==0?"2.9.2":"0.3.4"):i==4?"压缩包内文件逐字节一致":"SHA-256 一致",refPath=i<2?"":i==4?p.Replace(".zip",""):p.Replace(" (1)","")});
 }
 PreviewPlan(null,list,false);
}
bool PreviewPlan(Form parent,List<Candidate> chosen,bool doc,bool autoZip=false){
 var targets=new HashSet<string>(chosen.Select(x=>x.p),CI);
 int manual=chosen.Count(x=>x.keep);
 var off=new HashSet<Candidate>();var rows=chosen.OrderByDescending(x=>x.keep).ToList();
 Func<Candidate,string> other=x=>doc?Path.Combine(Path.GetDirectoryName(x.p),"OKFile_文档归档",Path.GetFileName(x.p)):!String.IsNullOrEmpty(x.refPath)&&!targets.Contains(x.refPath)?x.refPath:"";
 Color ink=Color.FromArgb(50,41,48),sub=Color.FromArgb(112,101,111),rose=Color.FromArgb(171,60,103),paper=Color.FromArgb(252,248,249),blush=Color.FromArgb(250,226,235);
 string verb=doc?"归档文档":"移至回收站";
 using(var d=new Form{Icon=Icon,AutoScaleMode=AutoScaleMode.None,Text="OKFile   /   电脑清理",BackColor=paper,StartPosition=FormStartPosition.CenterScreen,ClientSize=new Size(Px(848),Px(612)),MinimumSize=new Size(Px(680),Px(420))})
 using(var title=new Font("Microsoft YaHei UI",Px(20),FontStyle.Bold,GraphicsUnit.Pixel))
 using(var bold=new Font("Microsoft YaHei UI",Px(14),FontStyle.Bold,GraphicsUnit.Pixel))
 using(var body=new Font("Microsoft YaHei UI",Px(13),GraphicsUnit.Pixel))
 using(var small=new Font("Microsoft YaHei UI",Px(12),GraphicsUnit.Pixel))
 using(var folder=new Icon(Icon.ExtractAssociatedIcon(Application.ExecutablePath),Px(40),Px(40))){
 d.Font=body;
 Action<Graphics,string,Font,Color,int,int,int,int> txt=(g,s,f,c,x,y,w,h)=>TextRenderer.DrawText(g,s,f,new Rectangle(x,y,w,h),c,TextFormatFlags.VerticalCenter|TextFormatFlags.NoPrefix|TextFormatFlags.SingleLine|TextFormatFlags.EndEllipsis|TextFormatFlags.NoPadding);
 var head=new Panel{Dock=DockStyle.Top,Height=Px(manual>0?151:106)};
 var foot=new Panel{Dock=DockStyle.Bottom,Height=Px(72)};
 var list=new ListBox{Dock=DockStyle.Fill,BorderStyle=BorderStyle.None,BackColor=Color.White,DrawMode=DrawMode.OwnerDrawFixed,ItemHeight=Px(77),IntegralHeight=false};
 head.Paint+=(s,e)=>{
 var g=e.Graphics;int w=head.Width;
 g.DrawIcon(folder,new Rectangle(Px(21),Px(17),Px(42),Px(42)));
 txt(g,doc?"确认归档文档":"确认移至回收站",title,ink,Px(75),Px(12),Px(300),Px(29));
 txt(g,"已选 "+(rows.Count-off.Count)+" 项    ·    "+fmt(rows.Where(x=>!off.Contains(x)).Sum(x=>x.size)),body,sub,Px(75),Px(41),Px(320),Px(20));
 if(manual>0){
 using(var b=new SolidBrush(blush))g.FillRectangle(b,Px(23),Px(73),w-Px(46),Px(36));
 txt(g,"请核对前 "+manual+" 项",bold,rose,Px(36),Px(73),Px(125),Px(36));
 txt(g,"这些文件由你手动选择，可能是最新版本或最后一份副本。",body,ink,Px(166),Px(73),w-Px(200),Px(36));}
 int y=head.Height-Px(34);
 txt(g,"文件名与完整路径",small,sub,Px(25),y,Px(220),Px(32));
 txt(g,"选择依据",small,sub,w-Px(247),y,Px(120),Px(32));
 txt(g,"大小",small,sub,w-Px(95),y,Px(70),Px(32));};
 list.DrawItem+=(s,e)=>{
 if(e.Index<0)return;var a=rows[e.Index];var g=e.Graphics;int y=e.Bounds.Y,w=head.Width;
 g.FillRectangle(e.Index==list.SelectedIndex?Brushes.LavenderBlush:Brushes.White,e.Bounds);
 g.DrawLine(Pens.WhiteSmoke,Px(23),y+Px(76),w,y+Px(76));
 ControlPaint.DrawCheckBox(g,new Rectangle(Px(19),y+Px(29),Px(18),Px(18)),off.Contains(a)?ButtonState.Normal:ButtonState.Checked);
 bool zip=a.p.EndsWith(".zip",StringComparison.OrdinalIgnoreCase);
 using(var b=new SolidBrush(zip?Color.FromArgb(255,240,214):Color.FromArgb(230,239,255)))g.FillRectangle(b,Px(51),y+Px(19),Px(35),Px(38));
 string ext=Path.GetExtension(a.p).TrimStart('.').ToUpperInvariant();
 txt(g,ext==""?"DIR":ext,small,zip?Color.Sienna:Color.SteelBlue,Px(56),y+Px(19),Px(30),Px(38));
 string keep=other(a);
 int dy=y+Px(keep==""?14:6);
 txt(g,Path.GetFileName(a.p),bold,ink,Px(100),dy,w-Px(358),Px(23));
 txt(g,a.p,small,sub,Px(100),dy+Px(23),w-Px(127),Px(20));
 if(keep!="")txt(g,(doc?"归档至   ":"保留   ")+keep,small,Color.FromArgb(46,119,103),Px(100),dy+Px(43),w-Px(127),Px(20));
 txt(g,a.keep?"手动选择":a.why.Replace("压缩包内文件逐字节一致","解压内容一致"),body,a.keep?rose:sub,w-Px(247),dy,Px(144),Px(23));
 txt(g,fmt(a.size),small,ink,w-Px(95),dy,Px(78),Px(23));};

 list.Items.AddRange(rows.Cast<object>().ToArray());
 Action details=()=>{if(list.SelectedIndex<0)return;var a=rows[list.SelectedIndex];string k=other(a);MessageBox.Show(d,a.p+"\r\n\r\n"+a.why+(k==""?"":"\r\n\r\n"+(doc?"归档至":"保留")+"\r\n"+k),"完整路径");};
 list.MouseDoubleClick+=(s,e)=>{if(e.X>=Px(46))details();};list.KeyDown+=(s,e)=>{if(e.KeyCode==Keys.Enter)details();};
 var go=new Button{Text=verb+"  ("+rows.Count+")",FlatStyle=FlatStyle.Flat,ForeColor=Color.White,BackColor=rose,DialogResult=DialogResult.OK};
 var cancel=new Button{Text="取消",FlatStyle=FlatStyle.Flat,BackColor=Color.White,ForeColor=ink,DialogResult=DialogResult.Cancel};
 go.FlatAppearance.BorderSize=0;cancel.FlatAppearance.BorderColor=Color.FromArgb(225,213,219);
 Action refresh714=()=>{targets.Clear();foreach(var r in rows)if(!off.Contains(r))targets.Add(r.p);go.Enabled=targets.Count>0;go.Text=verb+" ("+targets.Count+")";head.Invalidate();list.Invalidate();};
 Action<int> toggle=i=>{if(i<0||i>=rows.Count)return;var a=rows[i];if(!off.Add(a))off.Remove(a);refresh714();};
 var all714=B6(head,"全选",()=>{off.Clear();refresh714();});var none714=B6(head,"清空勾选",()=>{off.UnionWith(rows);refresh714();});
 d.KeyPreview=true;d.KeyDown+=(s,e)=>{if(e.KeyData==(Keys.Control|Keys.A)){e.SuppressKeyPress=true;all714.PerformClick();}};
 list.MouseDown+=(s,e)=>{if(e.Button==MouseButtons.Left&&e.X<Px(46)&&e.Clicks==1)toggle(list.IndexFromPoint(e.Location));};
 list.KeyDown+=(s,e)=>{if(e.KeyCode==Keys.Space){e.SuppressKeyPress=true;toggle(list.SelectedIndex);}};
 foot.Controls.AddRange(new Control[]{cancel,go});
 foot.Paint+=(s,e)=>txt(e.Graphics,doc?"双击查看完整路径":"双击查看详情   ·   移入回收站后仍占用磁盘空间",small,sub,Px(24),0,foot.Width-Px(314),foot.Height);
 d.Controls.AddRange(new Control[]{list,head,foot});d.CancelButton=cancel;d.ActiveControl=cancel;
 Action layout=()=>{int w=d.ClientSize.Width;all714.Location=new Point(w-Px(220),Px(16));none714.Location=new Point(w-Px(143),Px(16));go.SetBounds(w-Px(187),Px(16),Px(164),Px(40));cancel.SetBounds(w-Px(293),Px(16),Px(94),Px(40));head.Invalidate();list.Invalidate();foot.Invalidate();};
 d.Resize+=(s,e)=>layout();layout();
 if(pinkDemo)d.Shown+=(s,e)=>d.BeginInvoke(new Action(()=>{using(var b=new Bitmap(d.Width,d.Height)){d.DrawToBitmap(b,new Rectangle(Point.Empty,b.Size));b.Save(Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"OKFile-Pink.png"));}d.Close();}));
 if(autoZip){
 using(var clock=new System.Windows.Forms.Timer{Interval=250}){
 var elapsed=new System.Diagnostics.Stopwatch();
 Action update=()=>{
 int left=15-(int)elapsed.Elapsed.TotalSeconds;
 if(left<=0){
 clock.Stop();
 if(d.DialogResult==DialogResult.None)d.DialogResult=DialogResult.Cancel;
 return;
 }
 string zipTitle="OKFile  /  已解压 ZIP · "+left+" 秒后自动关闭并保留原包";
 if(d.Text!=zipTitle)d.Text=zipTitle;
 };
 d.Shown+=(s,e)=>{elapsed.Start();update();clock.Start();};
 clock.Tick+=(s,e)=>update();
 if(d.ShowDialog(parent)!=DialogResult.OK)return false;
 }
}else if(d.ShowDialog(parent)!=DialogResult.OK)return false;chosen.RemoveAll(x=>off.Contains(x));return chosen.Count>0;
 }
}
}




