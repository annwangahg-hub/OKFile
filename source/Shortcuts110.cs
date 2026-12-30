using System;
using System.IO;
using System.Linq;
using System.Drawing;
using System.Collections.Generic;
using System.Windows.Forms;
using System.Diagnostics;
using System.Threading.Tasks;
partial class OKFile {
 static readonly string[] names110={"快速搜索","备用搜索","快速预览","打开暂存篮","导入 REAPER","复制完整路径","仅复制文件名","批量改名","解压 ZIP","加入暂存篮","下载管理","电脑清理"};
 static readonly string[] scopes110={"全局","仅资源管理器","仅 OKFile","全局 · 排除 REAPER"};
 class Binding110{
 public string app="";public Keys key;public bool on;public int scope;
 public Binding110(Keys k,bool b,int s){key=k;on=b;scope=s;}
 public Binding110 Copy(){return new Binding110(key,on,scope){app=this.app};}
 }
 static bool File110(int i){return i==2||i>=4&&i<=9;}
 static Binding110[] Default110(){
 var keys=new[]{Keys.Control|Keys.Alt|Keys.F,Keys.Alt|Keys.Space,Keys.Space,Keys.Control|Keys.Alt|Keys.B,
 Keys.Alt|Keys.R,Keys.Alt|Keys.C,Keys.Alt|Keys.Shift|Keys.C,Keys.Alt|Keys.N,Keys.Alt|Keys.X,Keys.Alt|Keys.B,
 Keys.Control|Keys.Alt|Keys.D,Keys.Control|Keys.Alt|Keys.L};
 return keys.Select((k,i)=>new Binding110(k,i==0||i==2,File110(i)?1:0)).ToArray();}
 static string Label110(Keys k){return new KeysConverter().ConvertToInvariantString(k);}
 static uint Mods110(Keys k){return 0x4000u|((k&Keys.Control)!=0?2u:0u)|((k&Keys.Shift)!=0?4u:0u)|((k&Keys.Alt)!=0?1u:0u);}
 static bool Valid110(Keys k,int i){
 int c=(int)(k&Keys.KeyCode);
 if((k&~(Keys.KeyCode|Keys.Control|Keys.Alt|Keys.Shift))!=0)return false;
 bool fn=c>=112&&c<=135&&c!=123;
 if(i==2&&k==Keys.Space)return true;
 if(!fn&&((k&(Keys.Control|Keys.Alt))==0||!(c>=65&&c<=90||c>=48&&c<=57||c==32)))return false;
 return k!=(Keys.Control|Keys.Q)&&k!=(Keys.Alt|Keys.F4)&&k!=(Keys.Control|Keys.Alt|Keys.Delete)&&k!=(Keys.Control|Keys.Escape);}
 Binding110[] bindings110;
 readonly Dictionary<int,Keys> active110=new Dictionary<int,Keys>();
 readonly int[] errors111=new int[names110.Length];
 static string Error111(int code){
 return (code==1409?"按键已占用":code==5?"系统拒绝访问 · 全局注册失败":code==87?"按键参数无效":code==0?"未能注册":new System.ComponentModel.Win32Exception(code).Message)+" ("+code+")";}
 string State111(int i){
 if(bindings110==null||!bindings110[i].on)return "已关闭";
 if(editing110)return "编辑时暂停";
 if(bindings110[i].scope==2&&!File110(i))return "主窗口内可用";
 if(active110.ContainsKey(i))return "已注册";
 if(denied110.Contains(i))return Error111(errors111[i])+(CanLocal128(i)?" · 主窗口内可用":"");
 return "等待生效范围";}
 Form monitor111;
 void Status111(){
 if(monitor111!=null&&!monitor111.IsDisposed){monitor111.Activate();return;}
 var f=monitor111=Window6("快捷键状态",730,480);
 var list=new ListView{View=View.Details,FullRowSelect=true,Dock=DockStyle.Fill,HeaderStyle=ColumnHeaderStyle.Nonclickable};
 foreach(var col in new[]{"操作","快捷键","生效范围","注册状态"})list.Columns.Add(col,Px(new[]{145,165,175,220}[list.Columns.Count]));
 var hint=new Label{Dock=DockStyle.Bottom,Height=Px(58),Padding=new Padding(8),Text="切换到目标程序可观察注册状态。文件操作需聚焦资源管理器文件列表。\r\n已注册表示 Windows 已接受按键，其他应用内部的按键冲突仍需实际按键验证。"};
 f.Controls.Add(list);f.Controls.Add(hint);
 Action update=()=>{if(bindings110==null||f.IsDisposed)return;
 for(int i=0;i<bindings110.Length;i++){
 var b=bindings110[i];var values=new[]{names110[i],Label110(b.key),b.scope==4?b.app:scopes110[b.scope],State111(i)};
 if(i>=list.Items.Count)list.Items.Add(new ListViewItem(values));
 else for(int j=1;j<4;j++)if(list.Items[i].SubItems[j].Text!=values[j])list.Items[i].SubItems[j].Text=values[j];
 }};
 var timer=new Timer{Interval=400};timer.Tick+=(o,e)=>update();f.FormClosed+=(o,e)=>{timer.Dispose();monitor111=null;};
 if(!realSession)f.Opacity=0;update();f.Show();timer.Start();}
 readonly HashSet<int> denied110=new HashSet<int>();
 bool editing110;IntPtr last110;int foreground110;long retry110;
 static readonly string[] flags110={"","Alt+空格搜索",lookKey63,"启用暂存篮快捷键"};
 void Load110(){
 var a=Default110();a[0].key=Keys.Control|Keys.Alt|(Keys)searchKey7;a[2].key=(Keys)previewKey7;a[3].key=Keys.Control|Keys.Alt|(Keys)bagKey7;
 foreach(var line in Read6("shortcuts110")){
 int i,k,s;var v=line.Split('|');
 if((v.Length!=4&&v.Length!=5)||!int.TryParse(v[0],out i)||i<0||i>=a.Length||!int.TryParse(v[1],out k)||!Valid110((Keys)k,i)||!int.TryParse(v[2],out s)||s<0||s>4||File110(i)&&s!=1)continue;
 if(s==4&&(v.Length!=5||!App110(v[4])))continue;
 a[i]=new Binding110((Keys)k,v[3]=="1",s){app=s==4?v[4]:""};}
 bindings110=a;Sync110();}
 void Sync110(){
 if(bindings110==null)return;
 bindings110[0].on=hot;for(int i=1;i<4;i++)bindings110[i].on=opts6.Contains(flags110[i]);
 denied110.Clear();Refresh110();}
 bool CanLocal128(int i){
 var b=bindings110[i];
 if(!b.on||File110(i)||active110.ContainsKey(i)||!Valid110(b.key,i))return false;
 if(b.scope==2)return true;
 return (b.scope==0||b.scope==3)&&denied110.Contains(i)&&errors111[i]==5;
 }
 bool Local128(Keys key){
 if(!Enabled||editing110||halt||pendingExit127)return false;
 if(bindings110==null){if(!hot||registered||key!=(Keys.Control|Keys.Alt|(Keys)searchKey7))return false;Quick();return true;}
 for(int i=0;i<bindings110.Length;i++){
 if(bindings110[i].key!=key||!CanLocal128(i))continue;
 if(i<2)Quick();else if(i==3)NavigateHub080(4);
 else {Button target;if(!nav080.TryGetValue(i==10?"下载管理":"电脑清理",out target)||!target.Enabled)return false;target.PerformClick();}
 return true;
 }return false;
 }
 protected override void OnHandleDestroyed(EventArgs e){
 if(active110!=null){Clear110();registered=false;bagReady7=false;}
 base.OnHandleDestroyed(e);}
 void Free110(int i){if(active110.Remove(i)&&IsHandleCreated)UnregisterHotKey(Handle,501+i);}
 void Clear110(){foreach(int i in active110.Keys.ToArray())Free110(i);denied110.Clear();}
 string process110="";
 static bool App110(string text){return System.Text.RegularExpressions.Regex.IsMatch(text,@"(?i)^[\w. -]+\.exe$");}
 bool Match110(Binding110 b,IntPtr view){
 int scope=b.scope;if(scope==4)return process110!=""&&CI.Equals(process110,b.app);
 return scope==0||scope==1&&view!=IntPtr.Zero||scope==2&&foreground110==1||scope==3&&foreground110>=0&&foreground110!=2;}
 IntPtr Focus110(){
 var h=GetForegroundWindow();
 if(h!=last110){last110=h;foreground110=-1;process110="";
 try{int pid;GetWindowThreadProcessId(h,out pid);if(pid>0){using(var p=Process.GetProcessById(pid)){process110=p.ProcessName+".exe";foreground110=Application.OpenForms.Cast<Form>().Any(x=>x.IsHandleCreated&&x.Handle==h)?1:CI.Equals(p.ProcessName,"reaper")?2:0;}}}catch{}}
 return View63(Explorer6());}
 void Refresh110(){
 if(bindings110==null||editing110||halt||IsDisposed||!IsHandleCreated)return;
 var view=Focus110();target6=view;
 long now=DateTime.UtcNow.Ticks;if(now>=retry110){denied110.Clear();retry110=now+TimeSpan.TicksPerSecond*5;}
 for(int i=0;i<bindings110.Length;i++){
 var b=bindings110[i];if(!b.on||b.scope==2||!Valid110(b.key,i)||!Match110(b,view)){denied110.Remove(i);Free110(i);continue;}
 if(active110.ContainsKey(i)||denied110.Contains(i))continue;
 if(RegisterHotKey(Handle,501+i,Mods110(b.key),(uint)(b.key&Keys.KeyCode)))active110[i]=b.key;
 else{errors111[i]=System.Runtime.InteropServices.Marshal.GetLastWin32Error();if(denied110.Add(i)&&!warned110.Contains(i)){warned110.Add(i);status.Text=names110[i]+" · "+Label110(b.key)+" · "+State111(i);}}}
 registered=active110.ContainsKey(0);bagReady7=active110.ContainsKey(3);warn63=denied110.Contains(2);
 hotStatus=State111(0);}
 readonly HashSet<int> warned110=new HashSet<int>();
 void Run110(int i,IntPtr param){
 if(bindings110==null||editing110||!Enabled||halt||!active110.ContainsKey(i))return;
 var b=bindings110[i];long raw=param.ToInt64();
 if(((raw>>16)&65535)!=(int)(b.key&Keys.KeyCode)||(raw&15)!=(Mods110(b.key)&15)||!b.on||!Match110(b,Focus110()))return;
 try{if(i<2)Quick();else if(File110(i))Selected110(i);else{Reveal();if(i==3)Hub(4);else nav080[i==10?"下载管理":"电脑清理"].PerformClick();}}
 catch(Exception e){Toast(e.Message,"快捷操作");}}
 async void Selected110(int i){
 var h=Explorer6();var v=View63(h);if(fetch6||v==IntPtr.Zero||v!=target6)return;fetch6=true;
 try{
 var task=new TaskCompletionSource<string[]>();var t=new System.Threading.Thread(()=>{try{task.TrySetResult(Find63(h,v));}catch(Exception e){task.TrySetException(e);}});
 t.IsBackground=true;t.SetApartmentState(System.Threading.ApartmentState.STA);t.Start();
 if(await Task.WhenAny(task.Task,Task.Delay(3500))!=task.Task)throw new IOException("读取选中文件超时");
 var files=await task.Task;if(IsDisposed||halt||editing110||View63(h)!=v||!bindings110[i].on)return;
 if(files==null||files.Length==0||files.Any(p=>String.IsNullOrEmpty(p)||!System.Text.RegularExpressions.Regex.IsMatch(p,@"^[A-Za-z]:\\")))throw new IOException("请在活动标签页选中本地文件，最多 500 项");
 if(i==5){CopyPaths(files);return;}
 if(i==6){Clipboard.SetText(String.Join(Environment.NewLine,files.Select(Path.GetFileName)));return;}
 if((i==2||i==8)&&files.Length!=1)throw new IOException("请只选择一个文件");
 if(!await Task.Run(()=>files.All(File.Exists)))throw new IOException("请选择可用的本地文件");
 if(IsDisposed||halt||editing110||View63(h)!=v||!bindings110[i].on)return;
 switch(i){
 case 2:Peek(files[0]);break;
 case 4:Confirm93(this,files);break;
 case 7:if(busy||renderPending)throw new IOException("请等待当前任务完成");Reveal();try{external=files.Select(p=>new Item(new FileInfo(p))).ToList();Rename(false);}finally{external=null;}break;
 case 8:if(unpacking||!CI.Equals(Path.GetExtension(files[0]),".zip"))throw new IOException("请确认选择了 ZIP，且当前没有解压任务");
 if(MessageBox.Show("解压到当前目录？\r\n"+files[0],"解压 ZIP",MessageBoxButtons.YesNo,MessageBoxIcon.Question,MessageBoxDefaultButton.Button2)==DialogResult.Yes)Unpack6(files[0]);break;
 case 9:foreach(var p in files)basket.Add(p);Toast("暂存篮共 "+basket.Count+" 项","已加入暂存篮");break;}
 }catch(Exception err){if(!IsDisposed)Toast(err.Message,names110[i]);}finally{fetch6=false;}}
 static string Check110(Binding110[] a){
 var seen=new Dictionary<Keys,int>();
 for(int i=0;i<a.Length;i++){
 if(a[i].scope==4&&!App110(a[i].app))return names110[i]+" · 请填程序名称，如 reaper.exe";
 if(!a[i].on)continue;int other;
 if(!Valid110(a[i].key,i))return names110[i]+" · 无效组合";
 if(seen.TryGetValue(a[i].key,out other))return names110[other]+" 与 "+names110[i]+" 重复 · "+Label110(a[i].key);
 seen.Add(a[i].key,i);}
 return "";}
 bool limited128;
 string Probe110(Binding110[] a,bool saving=false){
 limited128=false;
 string issue=Check110(a);if(issue!="")return issue;
 for(int i=0;i<a.Length;i++)if(a[i].on){
 if(a[i].scope==2)continue;var k=a[i].key;
 if(!RegisterHotKey(Handle,620,Mods110(k),(uint)(k&Keys.KeyCode))){int err=System.Runtime.InteropServices.Marshal.GetLastWin32Error();if(saving&&err==5){limited128=true;continue;}return names110[i]+" · "+Label110(k)+" · "+Error111(err);}
 UnregisterHotKey(Handle,620);}
 return "";}
 void Save110(Binding110[] a){
 Directory.CreateDirectory(home);
 var flags=new HashSet<string>(opts6);
 for(int i=1;i<4;i++)if(a[i].on)flags.Add(flags110[i]);else flags.Remove(flags110[i]);
 string path=Local("shortcuts110"),tmp=path+".new";
 File.WriteAllLines(tmp,a.Select((b,i)=>i+"|"+(int)b.key+"|"+b.scope+"|"+(b.on?"1":"0")+"|"+b.app));
 var prev=File.Exists(pref)?File.ReadAllBytes(pref):null;var old=File.Exists(Local("prefs6"))?File.ReadAllBytes(Local("prefs6")):null;
 try{
 Write6("prefs6",flags);File.WriteAllLines(pref,new[]{hideClose.ToString(),a[0].on.ToString(),live.ToString()});
 if(File.Exists(path))File.Replace(tmp,path,null);else File.Move(tmp,path);}
 catch{if(old!=null)File.WriteAllBytes(Local("prefs6"),old);else File.Delete(Local("prefs6"));if(prev!=null)File.WriteAllBytes(pref,prev);else File.Delete(pref);throw;}
 bindings110=a;hot=a[0].on;opts6=flags;warned110.Clear();
 look127=a[2].on;if(switch63!=null)switch63.Checked=a[2].on;
 Form page;if(panes080.TryGetValue("设置",out page)&&!page.IsDisposed){
 foreach(var c in page.Controls.OfType<CheckBox>()){
 if(c.Name=="search110"){c.Checked=hot;c.Text="快速搜索    "+Label110(a[0].key);}
 if(c.Name=="preview110"){c.Checked=a[2].on;c.Text="资源管理器预览    "+Label110(a[2].key);}}}}
 class Capture110:Button {
 public bool listening; public Action<Keys> record;
 protected override bool ProcessCmdKey(ref Message msg,Keys k){
 if(!listening)return base.ProcessCmdKey(ref msg,k);
 var c=k&Keys.KeyCode;if(c!=Keys.ControlKey&&c!=Keys.ShiftKey&&c!=Keys.Menu)record(k);
 return true;}}
 void Manager110(){
 if(stage080!=null){if(!Visible||WindowState==FormWindowState.Minimized)Reveal();if(!saving95)Go080("快捷键",()=>Editor112(true));return;}
 Editor112(false);}
 void Editor112(bool inline){
 if(editing110||saving95)return;
 if(bindings110==null)Load110();
 var f=Window6("快捷键管理  ·  OKFile",925,630);
 Action pause=()=>{editing110=true;Clear110();};
 Action resume=()=>{if(editing110){editing110=false;Refresh110();}};
 if(!inline)pause();
 try{
 f.VisibleChanged+=(o,e)=>{if(!f.Visible)resume();};f.Disposed+=(o,e)=>resume();
 f.MinimumSize=new Size(Px(610),Px(410));f.MaximizeBox=true;f.FormBorderStyle=FormBorderStyle.Sizable;
 var head=new Label{Dock=DockStyle.Fill,Height=Px(46),Padding=new Padding(12,8,0,0),Text="点击录入，Esc 取消  ·  范围可填程序名，如 reaper.exe  ·  文件操作限资源管理器"};
 var footer=new FlowLayoutPanel{Dock=DockStyle.Bottom,Height=Px(48),Padding=new Padding(8,0,0,0),AutoScroll=true};
 var msg=new Label{Dock=DockStyle.Bottom,Height=Px(42),Padding=new Padding(12,2,0,0),ForeColor=Color.FromArgb(135,44,78)};
 var host=new Panel{Dock=DockStyle.Fill,AutoScroll=true};
 var table=new TableLayoutPanel{Dock=DockStyle.Top,AutoSize=true,ColumnCount=4,Padding=new Padding(8)};
 foreach(int w in new[]{23,24,28,25})table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,w));
 var top=new Panel{Dock=DockStyle.Top,Height=Px(43)};
 var searchKeys=new TextBox{Name="findKeys",Width=Px(185),Dock=DockStyle.Right};
 top.Padding=new Padding(4,6,10,1);head.Text="点击按键录入，Esc 取消  ·  范围可填 reaper.exe      搜索操作或按键 →";
 top.Controls.Add(head);top.Controls.Add(searchKeys);
 host.Controls.Add(table);f.Controls.AddRange(new Control[]{host,top,msg,footer});
 var a=bindings110.Select(b=>b.Copy()).ToArray();
 var buttons=new List<Capture110>();var checks=new List<CheckBox>();var boxes=new List<ComboBox>();
 var reports=new List<Label>();
 Action check=()=>{for(int j=0;j<reports.Count;j++){reports[j].Text=a[j].on?"待自检":"已关闭";reports[j].ForeColor=Color.DimGray;}msg.Text=Check110(a);if(msg.Text=="")msg.Text="保存时检查系统占用。支持 Ctrl / Alt 组合或功能键，Ctrl+Q 和 F12 保留。";};
 for(int n=0;n<a.Length;n++){
 int i=n;
 var cb=new CheckBox{Text=names110[i],Checked=a[i].on,Dock=DockStyle.Fill,AutoSize=true};
 var b=new Capture110{Text=Label110(a[i].key),BackColor=Color.White,FlatStyle=FlatStyle.Flat,Dock=DockStyle.Fill,Height=Px(34)};
 b.FlatAppearance.BorderColor=Color.FromArgb(223,201,210);
 var box=new ComboBox{DropDownStyle=File110(i)?ComboBoxStyle.DropDownList:ComboBoxStyle.DropDown,Anchor=AnchorStyles.Left|AnchorStyles.Right,Enabled=!File110(i)};
 box.Items.AddRange(scopes110);if(a[i].scope==4)box.Text=a[i].app;else box.SelectedIndex=a[i].scope;
 table.RowStyles.Add(new RowStyle(SizeType.Absolute,Px(41)));table.Controls.Add(cb,0,i);table.Controls.Add(b,1,i);table.Controls.Add(box,2,i);
 var report=new Label{TextAlign=ContentAlignment.MiddleLeft,Dock=DockStyle.Fill,AutoEllipsis=true};
 reports.Add(report);table.Controls.Add(report,3,i);
 checks.Add(cb);buttons.Add(b);boxes.Add(box);
 cb.CheckedChanged+=(s,e)=>{a[i].on=cb.Checked;check();};
 box.TextChanged+=(s,e)=>{int pos=Array.IndexOf(scopes110,box.Text);a[i].scope=pos<0?4:pos;a[i].app=pos<0?box.Text.Trim():"";check();};
 b.Click+=(s,e)=>{b.Focus();if(inline)pause();b.listening=true;b.Text="请按快捷键…";b.BackColor=Color.FromArgb(244,220,231);};
 b.record=k=>{if(k!=Keys.Escape){if(!Valid110(k,i)){msg.Text="组合不可用，请换一个按键或按 Esc 取消";return;}a[i].key=k;}
 b.listening=false;if(inline)resume();b.BackColor=Color.White;b.Text=Label110(a[i].key);check();};
 b.LostFocus+=(s,e)=>{if(b.listening)b.record(Keys.Escape);};}
 searchKeys.TextChanged+=(o,e)=>{
 string word=searchKeys.Text.Trim().Replace(" ","");int count=0;table.SuspendLayout();
 try{for(int j=0;j<a.Length;j++){bool hit=Contains(names110[j]+" "+buttons[j].Text.Replace(" ","")+" "+boxes[j].Text,word);
 if(hit)count++;table.RowStyles[j].Height=hit?Px(41):0;
 foreach(Control c in new Control[]{buttons[j],boxes[j],checks[j],reports[j]})c.Visible=hit;}}
 finally{table.ResumeLayout();}msg.Text=count==0?"没有匹配的快捷键":"显示 "+count+" / "+a.Length+" 项，保存和自检包括所有操作";};
 bool tested=false;
 var liveTimer=new Timer{Interval=400};Action liveRows=()=>{if(!inline||tested||editing110||!f.Visible)return;
 for(int j=0;j<a.Length;j++){var x=a[j];var y=bindings110[j];string text=x.key==y.key&&x.on==y.on&&x.scope==y.scope&&x.app==y.app?State111(j):"待保存";if(reports[j].Text!=text)reports[j].Text=text;}};
 liveTimer.Tick+=(o,e)=>liveRows();f.Disposed+=(o,e)=>liveTimer.Dispose();
 f.VisibleChanged+=(o,e)=>{if(!inline||f.IsDisposed)return;liveTimer.Enabled=f.Visible;if(f.Visible)liveRows();};
 Action original=check;check=()=>{tested=false;original();};
 Func<Binding110[],bool,string> probe=(items,saving)=>{if(inline)pause();try{return Probe110(items,saving);}finally{if(inline)resume();}};
 check();
 B6(footer,"恢复默认",()=>{searchKeys.Clear();a=Default110();for(int i=0;i<a.Length;i++){checks[i].Checked=a[i].on;buttons[i].Text=Label110(a[i].key);boxes[i].SelectedIndex=a[i].scope;}check();msg.Text="已载入默认值，保存后生效";});
 B6(footer,"一键自检",()=>{
 searchKeys.Clear();tested=true;if(inline)pause();try{int bad=0,good=0;
 for(int i=0;i<a.Length;i++){
 var b=a[i];var row=reports[i];row.ForeColor=Color.DimGray;
 if(!b.on){row.Text="已关闭";continue;}
 int dup=Array.FindIndex(a,x=>x!=b&&x.on&&x.key==b.key);
 if(dup>=0)row.Text="重复 · "+names110[dup];
 else if(b.scope==4&&!App110(b.app))row.Text="检查程序名";
 else if(!Valid110(b.key,i))row.Text="按键无效或已保留";
 else if(b.scope==2){row.Text="主窗口内可用";row.ForeColor=Color.SeaGreen;good++;continue;}
 else if(!RegisterHotKey(Handle,620,Mods110(b.key),(uint)(b.key&Keys.KeyCode)))row.Text=Error111(System.Runtime.InteropServices.Marshal.GetLastWin32Error());
 else{UnregisterHotKey(Handle,620);row.Text="可注册";row.ForeColor=Color.SeaGreen;good++;continue;}
 row.ForeColor=Color.Firebrick;bad++;}
 msg.Text="自检完成 · 可注册 "+good+" 项，异常 "+bad+" 项。请在「实时状态」查看当前绑定。";}finally{if(inline)resume();}});
 B6(footer,"检测冲突",()=>{var issue=probe(a,false);msg.Text=issue==""?"已启用的按键当前均可注册":issue;});
 if(inline)B6(footer,"实时状态",()=>{tested=false;retry110=0;Refresh110();liveRows();Status111();});
 B6(footer,"取消",()=>f.Close());
 B6(footer,"保存并应用",()=>{var issue=probe(a,true);if(issue!=""){msg.Text=issue;return;}if(inline)pause();try{Save110(a.Select(x=>x.Copy()).ToArray());}finally{if(inline)resume();}
 var note128=limited128?"已保存 · 系统拒绝部分全局按键，请查看实时状态":"已保存并应用";status.Text=note128;if(!inline)f.Close();else{tested=false;liveRows();msg.Text=note128;}}).BackColor=Color.FromArgb(235,204,217);
 if(inline){Mount080(f,"快捷键");return;}
 if(!realSession)f.Opacity=0;f.ShowDialog(this);
 }finally{if(!inline||!panes080.ContainsKey("快捷键")){f.Dispose();resume();}}}
}

