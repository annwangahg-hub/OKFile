using System;
using System.Linq;
using System.Drawing;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;
partial class OKFile{
 Panel stage080,bar080;FlowLayoutPanel links080;Label page080;
 Dictionary<string,Button> nav080=new Dictionary<string,Button>();
 Dictionary<string,Form> panes080=new Dictionary<string,Form>();
 string active080="文件搜索";bool building080;
 void DisposeMenu081(ContextMenuStrip menu){
 // WinForms still reparents the dropdown handle after Closed returns.
 menu.Closed+=(sender,args)=>{
 if(IsHandleCreated&&!Disposing&&!IsDisposed)
 BeginInvoke((MethodInvoker)(()=>{if(!menu.IsDisposed&&!menu.Visible)menu.Dispose();}));
 };
 }
 void Menu080(Control anchor,params object[] items){
 var m=new ContextMenuStrip{Font=Font};
 for(int i=0;i<items.Length;i+=2){var act=(Action)items[i+1];m.Items.Add((string)items[i],null,(s,e)=>act());}
 DisposeMenu081(m);m.Show(anchor,0,anchor.Height);
 }
 void Rail080(){
 if(stage080==null||stage080.IsDisposed||Disposing||moving82||WindowState==FormWindowState.Minimized)return;
 var side=view.Parent;
 if(side==null||side.IsDisposed||view.IsDisposed)return;
 view.SetBounds(Px(10),Px(415),Math.Max(1,side.Width-Px(19)),Math.Max(Px(62),side.ClientSize.Height-Px(429)));
 stage080.SetBounds(side.Right,side.Top,Math.Max(100,ClientSize.Width-side.Right),Math.Max(90,ClientSize.Height-side.Top));
 if(stage080.Visible)Fit080();
 }
 void Fit080(){
 foreach(Form f in panes080.Values.ToArray())if(!f.IsDisposed&&f.Visible){
 int min=f.Name=="电脑清理"?1030:f.Name=="下载管理"?766:f.Name=="设置"?260:830;
 int height=f.Name=="下载管理"?528:f.Name=="设置"?240:520;
 int w=Math.Max(Px(min),stage080.ClientSize.Width-Px(16)),h=Math.Max(Px(height),stage080.ClientSize.Height-Px(15));
 f.SetBounds(Px(8)+stage080.AutoScrollPosition.X,Px(6)+stage080.AutoScrollPosition.Y,w,h);
 }}
 void Route080(string name){
 active080=name;
 foreach(var entry in nav080){entry.Value.BackColor=entry.Key==name?Color.FromArgb(233,210,219):view.Parent.BackColor;entry.Value.ForeColor=entry.Key==name?Color.FromArgb(120,39,73):ForeColor;}
 foreach(var f in panes080.Values.ToArray())if(!f.IsDisposed)f.Hide();
 stage080.AutoScrollPosition=Point.Empty;stage080.Visible=name!="文件搜索";
 if(stage080.Visible){stage080.BringToFront();StopSound();}
 var stale=links080.Controls.Cast<Control>().ToArray();links080.Controls.Clear();if(stale.Length>0&&IsHandleCreated&&!Disposing)BeginInvoke((MethodInvoker)(()=>{foreach(var control in stale)control.Dispose();}));page080.Text=name;
 Action<string,Action> link=(label,act)=>B6(links080,label,act);
 if(name=="文件搜索"){
 link("全盘搜索",AllDisks94);Button dir=null,scan=null,rename=null;
 Action<string> run=label=>{var b=buttons61.First(x=>x.Text==label);if(b.Enabled&&actions.Enabled)((Action)b.Tag)();};
 dir=B6(links080,"管理目录 ▾",()=>Menu080(dir,"添加桌面",(Action)(()=>run("+ 桌面")),"添加下载目录",(Action)(()=>run("+ 下载")),"添加其他目录",(Action)(()=>run("+ 目录")),"移出扫描范围",(Action)(()=>run("移出范围"))));
 scan=B6(links080,busy?"停止":"扫描 ▾",()=>{if(busy){cancel=true;return;}Menu080(scan,"扫描文件索引",(Action)(()=>Run(false)),"核对重复内容",(Action)(()=>Run(true)));});
 scan.BackColor=Color.FromArgb(250,240,244);
 link(hits==null?"搜正文":"退出正文搜索",Body);
 rename=B6(links080,"批量改名",()=>OpenRename112(null));
 search.Focus();return;}
 if(name=="首页"){link("桌面分区",()=>Panel90(0));link("临时区",()=>Panel90(1));link("文件去向",()=>Panel90(2));link("时间线",()=>Panel90(3));}
 
 if(name=="下载管理"){link("最近新增",()=>{if(showRecent144!=null)showRecent144();});link("提醒过滤",FilterEditor141);link("企业微信附件",()=>Switch92(1));link("待处理",()=>Switch92(5));link("附件目录设置",()=>Panel90(4));}
 if(name=="工具中心"){link("工程索引",()=>Details140("",true));link("项目模板",Template140);link("归类规则",()=>Sort140(new string[0],p=>Source713(p,"")));link("WAV 检查",()=>Panel90(5));link("台词核对",()=>Panel90(6));link("回包对比",()=>Panel90(7));}
 if(name=="下载管理")link("下载体检",()=>NavigateHub080(9));
 if(name=="电脑清理"){
 link("磁盘空间",()=>NavigateHub080(1));link("大文件",()=>NavigateHub080(2));link("长期未修改",()=>NavigateHub080(3));link("相似图片",()=>OpenWork080(5));}
 if(name=="工具中心")link("文件助手",()=>OpenWork080(0));
 if(name=="快捷键")link("实时状态",Status111);
 if(name=="批量改名"){link("截图智能命名",()=>OpenWork080(3));link("文档智能命名",()=>OpenWork080(4));link("操作历史",()=>NavigateHub080(7));}
 if(name=="设置"){link("快捷键管理",Manager110);link("快捷键状态",Status111);link("统一设置",Prefs7);}
 link("返回搜索",()=>Route080("文件搜索"));
 }
 void Mount080(Form f,string key){
 f.Name=key;f.MinimumSize=Size.Empty;f.TopLevel=false;f.FormBorderStyle=FormBorderStyle.None;f.StartPosition=FormStartPosition.Manual;f.AutoScaleMode=AutoScaleMode.None;
 panes080[key]=f;stage080.Controls.Add(f);
 f.Disposed+=(s,e)=>{panes080.Remove(key);if(!IsDisposed&&!Disposing&&active080==key)Route080("文件搜索");};
 f.Show();f.BringToFront();Fit080();
 }
 bool navigating121;
 void Go080(string name,Action factory){
 if(navigating121||Disposing||IsDisposed)return;
 navigating121=true;try{Navigate121(name,factory);}finally{navigating121=false;}
 }
 void Navigate121(string name,Action factory){
 if(stage080==null){factory();return;}
 Form existing;if(active080==name&&panes080.TryGetValue(name,out existing)&&!existing.IsDisposed&&existing.Visible)return;Route080(name);
 if(panes080.TryGetValue(name,out existing)&&!existing.IsDisposed){existing.Show();existing.BringToFront();Fit080();return;}
 building080=true;try{factory();}finally{building080=false;if(!panes080.ContainsKey(name))Route080("文件搜索");}
 }
 void NavigateHub080(int idx){
 string name=idx==4?"暂存篮":idx==5?"收藏夹":"工具中心";
 Route080(name);if(hub6!=null&&!hub6.IsDisposed){hub6.Show();hub6.BringToFront();if(page6.SelectedIndex!=idx)page6.SelectedIndex=idx;else if(refresh6!=null)refresh6();Fit080();return;}
 building080=true;try{Hub(idx);}finally{building080=false;}
 }
 void OpenWork080(int idx){
 Route080("工具中心");Form f;if(panes080.TryGetValue("文件助手",out f)){f.Show();f.BringToFront();f.Controls.OfType<ListBox>().First().SelectedIndex=idx;Fit080();return;}
 building080=true;try{Work7(null,idx);}finally{building080=false;}
 }
 void Home080(){
 Form old;if(panes080.TryGetValue("首页",out old)){panes080.Remove("首页");active080="";old.Dispose();}Route080("首页");
 var homeForm=Window6("首页",850,580);
 var rowsHome=new ListView{Dock=DockStyle.Fill,View=View.Details,FullRowSelect=true,MultiSelect=false,BorderStyle=BorderStyle.None,BackColor=Color.FromArgb(252,249,249)};
 rowsHome.Columns.Add("最近下载",Px(340));rowsHome.Columns.Add("时间",Px(180));rowsHome.Columns.Add("状态",Px(125));rowsHome.Columns.Add("位置",Px(630));
 foreach(var line in Read6("downloads6").Take(30)){var a=line.Split('\t');if(a.Length>2&&VisibleDownloadPath(a[2]))rowsHome.Items.Add(new ListViewItem(new[]{Path.GetFileName(a[2]),a[0],a[1],a[2]}){Tag=a[2]});}
 ClickList080(rowsHome,i=>rowsHome.Items[i].Tag as string);
 var title=new Label{Text="文件库  "+all.Count+" 项     /     扫描目录  "+roots.Count+" 个     /     下载监听  "+(zipReady?"运行中":"未启动"),Height=Px(72),Dock=DockStyle.Top,TextAlign=ContentAlignment.MiddleLeft,Padding=new Padding(Px(16),0,0,0),Font=new Font(Font.FontFamily,12,FontStyle.Bold)};
 homeForm.Controls.Add(rowsHome);homeForm.Controls.Add(title);Mount080(homeForm,"首页");
 }
 void Init080(){
 if(stage080!=null)return;
 var side=view.Parent;
 foreach(Control child in side.Controls)if(child!=view)child.Hide();
 stage080=new Panel{BackColor=BackColor,Visible=false,AutoScroll=true};Controls.Add(stage080);
 bar080=new Panel{BackColor=actions.Parent.BackColor,Dock=DockStyle.Fill};
 actions.Parent.Controls.Add(bar080);bar080.BringToFront();actions.Hide();logo61.Hide();
 var icon=new Label{Text="       OKFile",ImageAlign=ContentAlignment.MiddleLeft,Image=new Icon(Icon,Px(25),Px(25)).ToBitmap(),Font=new Font(Font.FontFamily,13,FontStyle.Bold),TextAlign=ContentAlignment.MiddleLeft};
 Put(bar080,icon,Px(17),0,Px(118),Px(54));
 var quit127=new Button{Text="退出",FlatStyle=FlatStyle.Flat,BackColor=bar080.BackColor,AccessibleDescription="退出 OKFile (Ctrl+Q)"};quit127.FlatAppearance.BorderSize=0;quit127.Click+=(s,e)=>Exit127();Put(bar080,quit127,Px(136),Px(9),Px(54),Px(36));
 page080=new Label{TextAlign=ContentAlignment.MiddleLeft,Font=new Font(Font.FontFamily,11,FontStyle.Bold)};Put(bar080,page080,Px(193),0,Px(110),Px(54));
 links080=new FlowLayoutPanel{WrapContents=false,AutoScroll=false};Put(bar080,links080,Px(305),Px(6),bar080.Width-Px(309),Px(47));links080.Anchor|=AnchorStyles.Right;
 int n=0;
 Action<string,Action> add=(text,act)=>{var b=new Button{Text="     "+text,TextAlign=ContentAlignment.MiddleLeft,FlatStyle=FlatStyle.Flat,BackColor=side.BackColor,Cursor=Cursors.Hand};b.FlatAppearance.BorderSize=0;b.FlatAppearance.MouseOverBackColor=Color.FromArgb(242,228,233);b.Click+=(s,e)=>act();nav080[text]=b;Put(side,b,Px(8),Px(9+37*n++),side.Width-Px(16),Px(35));};
 add("首页",Home080);add("文件搜索",()=>Route080("文件搜索"));add("下载管理",()=>Go080("下载管理",DownloadOptions));add("电脑清理",()=>Go080("电脑清理",Cleanup));add("批量改名",()=>OpenRename112(null));add("收藏夹",()=>NavigateHub080(5));add("暂存篮",()=>NavigateHub080(4));add("工具中心",()=>NavigateHub080(0));add("快捷键",Manager110);add("设置",()=>Go080("设置",Setup));
 var label=new Label{Text="  文件分类",TextAlign=ContentAlignment.MiddleLeft,ForeColor=Color.DimGray};Put(side,label,Px(12),Px(383),Px(146),Px(28));
 Rail151(side,label);view.SelectedIndexChanged+=(s,e)=>{if(stage080.Visible)Route080("文件搜索");};
 view.Click+=(s,e)=>{if(stage080.Visible)Route080("文件搜索");};
 Rail080();Route080("文件搜索");
 var tick=new Timer{Interval=250};tick.Tick+=(s,e)=>{if(Visible&&WindowState!=FormWindowState.Minimized&&active080=="文件搜索"&&links080.Controls.Count>=4){links080.Controls[2].Text=busy?"停止":"扫描 ▾";links080.Controls[3].Text=hits==null?"搜正文":"退出正文搜索";}};Disposed+=(s,e)=>tick.Dispose();tick.Start();
 }
}


