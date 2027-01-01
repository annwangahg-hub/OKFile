using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
partial class OKFile{
 Action<string[]> add112;
 void OpenRename112(List<Item> items){
 var paths=items!=null?items.Select(x=>x.path).ToArray():active080=="文件搜索"?list.SelectedIndices.Cast<int>().Where(i=>i<rows.Count).Select(i=>rows[i].path).ToArray():new string[0];
 Go080("批量改名",RenamePage112);
 if(paths.Length>0&&add112!=null)add112(paths);}
 static readonly string[] modes112={"查找替换","添加前缀","添加后缀","按位置插入","删除文字","正则替换","自动编号","文件名模板","转为大写","转为小写","按位置删除","统一下划线","删除中文","清理多余空格","智能编号","保留原编号"};
 class Rule112{
 public int mode;public string a="",b="";public bool enabled=true;
 public override string ToString(){
 if(mode==0||mode==5)return a+"  →  "+(b==""?"删除":b);
 if(mode==6||mode==14)return "从 "+a+" 开始，"+b+" 位";
 if(mode==3)return "第 "+b+" 位插入 "+a;
 if(mode==10)return "从第 "+a+" 位删除 "+b+" 个字符";
 return a==""?modes112[mode]:a;
 }
 static string Encode(string s){return Convert.ToBase64String(Encoding.UTF8.GetBytes(s));}
 static string Decode(string s){return Encoding.UTF8.GetString(Convert.FromBase64String(s));}
 public string Pack(){return mode+","+Encode(a)+","+Encode(b)+(enabled?"":",off");}
 public static Rule112 Unpack(string s){
 var v=s.Split(',');int m;
 if((v.Length!=3&&(v.Length!=4||v[3]!="off"))||!int.TryParse(v[0],out m)||m<0||m>=modes112.Length)throw new IOException("方案格式无效");
 var r=new Rule112{mode=m,a=Decode(v[1]),b=Decode(v[2]),enabled=v.Length==3};r.Make();return r;
 }
 static string Splice153(string value,int offset,int count,string insert){
 var starts=System.Globalization.StringInfo.ParseCombiningCharacters(value);
 int left=offset>=starts.Length?value.Length:starts[offset];
 int right=count>=starts.Length-offset?value.Length:starts[offset+count];
 return value.Substring(0,left)+insert+value.Substring(right);
 }
 public Func<string,int,string> Make(){
 int start=1,width=3;
 if((mode==6||mode==14)&&(!int.TryParse(a,out start)||start<0||start>99999999||!int.TryParse(b,out width)||width<1||width>9))throw new IOException("请填写起始值（0 至 99999999）和位数（1 至 9）");
 if(mode==3&&(!int.TryParse(b,out start)||start<1))throw new IOException("插入位置从 1 开始");
 if(mode==10&&(!int.TryParse(a,out start)||start<1||!int.TryParse(b,out width)||width<1))throw new IOException("起始位置和删除长度应为正整数");
 if(mode<8&&a.Length==0)throw new IOException("请填写规则内容");
 var re=mode==5?new Regex(a,RegexOptions.None,TimeSpan.FromMilliseconds(60)):null;
 return (s,n)=>{
 switch(mode){
 case 0:return s.Replace(a,b);
 case 1:return a+s;
 case 2:return s+a;
 case 3:return Splice153(s,start-1,0,a);
 case 4:return s.Replace(a,"");
 case 5:return re.Replace(s,b);
 case 6:return s+(start+n).ToString("D"+width);
 case 7:return a.Replace("{n}",(n+1).ToString("D3")).Replace("{name}",s);
 case 8:return s.ToUpperInvariant();
 case 9:return s.ToLowerInvariant();
 case 10:return Splice153(s,start-1,width,"");
 case 11:return Regex.Replace(s,@"[\s_-]+","_").Trim('_');
 case 12:return Regex.Replace(s,@"[\u3400-\u4dbf\u4e00-\u9fff\uf900-\ufaff]","");
 case 13:return Regex.Replace(s,@"\s+"," ").Trim();
 case 14:
 var prefix=Regex.Replace(s,@"[0-9]+$","").TrimEnd(' ','-','_');
 return (prefix==""?"":prefix+"_")+(start+n).ToString("D"+width);
 case 15:return s;
 default:throw new IOException("未知规则");}
 };
 }
 public static Func<string,int,string> Compile(IEnumerable<Rule112> input){
 var steps=input.Where(x=>x.enabled).Select(x=>new{mode=x.mode,run=x.Make()}).ToArray();
 return (original,n)=>{
 string stem=original;
 foreach(var step in steps){
 if(step.mode==15){
 var id=Regex.Match(original,@"[0-9]+$");
 if(id.Success&&!Regex.IsMatch(stem,@"[0-9]+$")){var prefix=stem.TrimEnd(' ','_','-');stem=(prefix==""?"":prefix+"_")+id.Value;}
 else if(id.Success)stem=Regex.Replace(stem,@"[0-9]+$",id.Value);
 }else stem=step.run(stem,n);
 if(stem.Length>4096)throw new IOException("名称过长");
 }
 return stem;
 };
 }
 }
 Rule112 EditRule152(Rule112 old,List<Rule112> chain,int position,string sample){
 using(var d=Window6(old==null?"添加规则":"编辑规则",600,415)){
 d.FormBorderStyle=FormBorderStyle.FixedDialog;d.MaximizeBox=d.MinimizeBox=false;
 var modes=new ListBox{IntegralHeight=false,BorderStyle=BorderStyle.None,ItemHeight=Px(25)};
 int[] order={0,1,2,4,6,14,15,11,12,13,3,10,7,8,9,5};
 foreach(int i in order)modes.Items.Add(modes112[i]);
 Put(d,modes,Px(14),Px(16),Px(161),Px(380));
 var la=new Label();var lb=new Label();var a=new TextBox();var b=new TextBox();
 var tip=new Label{ForeColor=Color.DimGray};var example=new Label{BackColor=Color.White,Padding=new Padding(8),AutoEllipsis=true,UseMnemonic=false};
 var ok=new Button{Text=old==null?"添加":"保存",BackColor=Color.FromArgb(238,205,219)};
 var cancel=new Button{Text="取消",DialogResult=DialogResult.Cancel};
 Put(d,la,Px(195),Px(18),Px(380),Px(25));Put(d,a,Px(195),Px(44),Px(382),Px(32));
 Put(d,lb,Px(195),Px(88),Px(380),Px(25));Put(d,b,Px(195),Px(115),Px(382),Px(32));
 Put(d,tip,Px(195),Px(160),Px(382),Px(72));Put(d,example,Px(195),Px(238),Px(382),Px(100));
 Put(d,cancel,Px(368),Px(356),Px(96),Px(38));Put(d,ok,Px(477),Px(356),Px(100),Px(38));
 d.AcceptButton=ok;d.CancelButton=cancel;
 bool setting=false;Rule112 candidate=null;
 Action show=()=>{
 if(setting)return;
 int m=order[modes.SelectedIndex];candidate=new Rule112{mode=m,a=a.Text,b=b.Text,enabled=old==null||old.enabled};
 try{
 var preview=new List<Rule112>(chain);
 var active=new Rule112{mode=m,a=a.Text,b=b.Text};
 if(old==null)preview.Add(active);else preview[position]=active;
 var result=Rule112.Compile(preview)(Path.GetFileNameWithoutExtension(sample),0);
 example.Text=sample+"\r\n↓  启用此规则后\r\n"+result+Path.GetExtension(sample);
 example.ForeColor=Color.FromArgb(39,98,78);ok.Enabled=true;
 }catch(Exception ex){ok.Enabled=false;example.ForeColor=Color.Firebrick;example.Text=ex.Message;}
 };
 modes.SelectedIndexChanged+=(s,e)=>{
 setting=true;int m=order[modes.SelectedIndex];
 bool number=m==6||m==14;
 la.Text=new[]{"查找","前缀","后缀","插入文字","删除文字","正则表达式","起始值","模板","","","起始位置","","","","起始值",""}[m];
 lb.Text=number?"位数":m==3?"插入位置":m==10?"删除长度":"替换为（留空即删除）";
 la.Visible=a.Visible=la.Text!="";lb.Visible=b.Visible=number||m==0||m==3||m==5||m==10;
 a.Text=number||m==10?"1":m==7?"{name}_{n}":"";b.Text=number?"3":m==3||m==10?"1":"";
 if(old!=null&&old.mode==m){a.Text=old.a;b.Text=old.b;}
 tip.Text=new[]{"区分大小写，替换所有匹配文字。","示例  LiBai_","示例  _Mix","从左边第 1 位开始计数。","移除所有匹配文字。","支持正则捕获组，例如 $1。","直接在末尾追加编号，例如 Attack001。","{name} 代表前面规则处理后的名称，{n} 从 001 开始。","英文转大写。","英文转小写。","从左边第 1 位开始计数。","将空白、连字符和下划线统一为一个下划线，去掉首尾分隔符。","删除常用汉字，保留数字和标点。","去掉首尾空白，连续空白合并成一个空格。","替换末尾数字或追加新编号，例如 Attack_009 → Attack_001。","在前面规则后恢复原文件名末尾的数字，保留前导零。"}[m];
 setting=false;show();
 };
 a.TextChanged+=(s,e)=>show();b.TextChanged+=(s,e)=>show();
 modes.SelectedIndex=old==null?0:Array.IndexOf(order,old.mode);
 ok.Click+=(s,e)=>d.DialogResult=DialogResult.OK;
 return d.ShowDialog(this)==DialogResult.OK?candidate:null;
 }}
 void RenamePage112(){
 var f=Window6("批量改名",960,580);f.AllowDrop=true;
 var top=new FlowLayoutPanel{Dock=DockStyle.Top,AutoSize=true,Padding=new Padding(5)};
 var chain=new List<Rule112>();
 var rules=new ListView{Dock=DockStyle.Top,Height=Px(137),View=View.Details,FullRowSelect=true,HideSelection=false,MultiSelect=false,AllowDrop=true,HeaderStyle=ColumnHeaderStyle.Nonclickable};
 rules.Columns.Add("启用",Px(64));rules.Columns.Add("规则（双击编辑）",Px(193));rules.Columns.Add("内容 · 拖动调整顺序",Px(510));
 var settings=new FlowLayoutPanel{Dock=DockStyle.Top,AutoSize=true,Padding=new Padding(5)};
 var empty=new Label{Dock=DockStyle.Fill,BackColor=Color.White,ForeColor=Color.DimGray,TextAlign=ContentAlignment.MiddleCenter,Text="将文件或文件夹拖到这里\r\n\r\n再点「添加规则」，核对新文件名",AllowDrop=true};
 var bottom=new FlowLayoutPanel{Dock=DockStyle.Bottom,AutoSize=true,Padding=new Padding(5),FlowDirection=FlowDirection.RightToLeft};
 var info=new Label{Dock=DockStyle.Bottom,Height=Px(50),Padding=new Padding(7,4,0,0)};
 var grid=new ListView{Dock=DockStyle.Fill,View=View.Details,FullRowSelect=true,HideSelection=false,VirtualMode=true,AllowDrop=true};
 foreach(var col in new[]{"原文件名","预览新名称","检查","所在目录"})grid.Columns.Add(col,Px(new[]{225,235,138,330}[grid.Columns.Count]));
 Columns100(grid,"rename");Keys714(grid);
 f.Controls.AddRange(new Control[]{empty,grid,settings,rules,top,info,bottom});
 var files=new List<Item>();var plan=new List<Change>();int gen=0;bool loading=false;
 grid.RetrieveVirtualItem+=(o,e)=>{if(e.ItemIndex>=plan.Count){e.Item=new ListViewItem("");return;}
 var c=plan[e.ItemIndex];e.Item=new ListViewItem(new[]{c.file.name,Path.GetFileName(c.dest),c.issue==""?"可执行":c.issue,Path.GetDirectoryName(c.file.path)});
 if(c.issue!=""&&c.issue!="不变")e.Item.ForeColor=Color.Firebrick;};
 var saved=new Dictionary<string,string>(CI);
 foreach(var line in Read6("rename112")){int at=line.IndexOf('\t');if(at>0)saved[line.Substring(0,at)]=line.Substring(at+1);}
 Func<int,Task> preview=null;
 Button apply=null;
 Action refresh=async()=>{int id=++gen;apply.Enabled=false;info.Text="核对预览中…";await Task.Delay(180);if(!f.IsDisposed&&id==gen&&!loading)await preview(id);};
 apply=B6(bottom,"执行改名",async()=>{
 if(busy||renderPending||loading){info.Text="请等待当前任务完成";return;}
 var ready=plan.Where(c=>c.issue=="").ToList();int id=gen;
 if(ready.Count==0||plan.Any(c=>c.issue!=""&&c.issue!="不变"))return;
 if(MessageBox.Show(this,"将修改 "+ready.Count+" 个文件名，工程引用不会自动更新。只保留上一次撤销记录。继续吗？","确认改名",MessageBoxButtons.YesNo,MessageBoxIcon.Warning,MessageBoxDefaultButton.Button2)!=DialogResult.Yes||id!=gen)return;
 StopSound();apply.Enabled=false;
 try{
 var guardRoots=Protected141();
 if(guardRoots.Count>0)await System.Threading.Tasks.Task.Run(()=>Guard100(guardRoots,ready.Select(c=>c.file.path),System.Threading.CancellationToken.None));
 if(apply.IsDisposed||id!=gen)return;if(busy||loading){refresh();return;}
 Commit(ready,false,true);files.Clear();plan.Clear();grid.VirtualListSize=0;empty.Visible=true;grid.Visible=false;info.Text="已改名 "+ready.Count+" 项。可撤销上次改名。";}
 catch(Exception err140){if(!apply.IsDisposed){refresh();MessageBox.Show(err140.Message,"批量改名");}}});
 apply.Enabled=false;apply.BackColor=Color.FromArgb(238,205,219);
 B6(bottom,"撤销上次改名",()=>{Rename(true);refresh();});

 preview=async id=>{
 try{grid.VirtualListSize=0;plan.Clear();
 var steps=chain.Where(r=>r.enabled).ToList();
 var transform=Rule112.Compile(steps);
 empty.Visible=files.Count==0;grid.Visible=files.Count>0;
 if(files.Count==0){info.Text="拖入文件或文件夹，或点击添加。只读取文件夹第一层，最多 5000 项。";return;}
 var snapshot=files.ToList();var reserved=new HashSet<string>(fav,CI);reserved.UnionWith(tags.Keys);
 var next=await Task.Run(()=>{bool timedOut=false;return MakePlan112(snapshot,(x,n)=>{
 if(timedOut)throw new IOException("正则表达式超时");
 string stem=Path.GetFileNameWithoutExtension(x.path);
 if(id!=System.Threading.Volatile.Read(ref gen))throw new OperationCanceledException();
 try{return transform(stem,n);}catch(RegexMatchTimeoutException){timedOut=true;throw new IOException("正则表达式超时");}
 },reserved.Contains);});
 if(f.IsDisposed||id!=gen)return;plan=next;grid.VirtualListSize=plan.Count;grid.Invalidate();
 int count=plan.Count(c=>c.issue==""),errors=plan.Count(c=>c.issue!=""&&c.issue!="不变");
 info.Text="文件 "+files.Count+" 项   ·   待改 "+count+" 项   ·   冲突 "+errors+" 项   ·   保留原目录和扩展名"+"\r\n"+(steps.Count==0?"请添加或勾选规则，预览将自动更新。":"从上到下执行 "+steps.Count+" 条规则。确认前不会改动文件。");
 apply.Enabled=steps.Count>0&&!loading&&count>0&&errors==0;
 }catch(Exception ex){if(!f.IsDisposed&&id==gen)info.Text=ex.Message;}};
 add112=async paths=>{
 if(loading){info.Text="正在添加文件，请稍后再试";return;}
 loading=true;gen++;apply.Enabled=false;info.Text="读取文件中…";
 try{var seen=new HashSet<string>(files.Select(x=>x.path),CI);
 var entries=await Task.Run(()=>{var result=new List<Item>();
 foreach(string p in paths)foreach(string file in Directory.Exists(p)?Directory.EnumerateFiles(p):new[]{p}){
 if(!seen.Add(file))continue;if(seen.Count>5000)throw new IOException("每批最多 5000 项，本次未添加");
 result.Add(new Item(new FileInfo(file)));}return result;});
 if(!f.IsDisposed){files.AddRange(entries);refresh();}}
 catch(Exception ex){if(!f.IsDisposed){loading=false;refresh();MessageBox.Show(ex.Message,"添加文件");}}finally{loading=false;}};
 foreach(var ctl in new Control[]{f,grid,empty}){
 ctl.DragEnter+=(s,e)=>e.Effect=e.Data.GetDataPresent(DataFormats.FileDrop)?DragDropEffects.Copy:DragDropEffects.None;
 ctl.DragDrop+=(s,e)=>{var paths=e.Data.GetData(DataFormats.FileDrop) as string[];if(paths!=null)add112(paths);};}
 B6(top,"添加文件",()=>{using(var d=new OpenFileDialog{Multiselect=true})if(d.ShowDialog(this)==DialogResult.OK)add112(d.FileNames);});
 B6(top,"添加文件夹",()=>{using(var d=new FolderBrowserDialog())if(d.ShowDialog(this)==DialogResult.OK)add112(new[]{d.SelectedPath});});
 Func<int> selected=()=>rules.SelectedIndices.Count==0?-1:rules.SelectedIndices[0];
 Action<int> render=index=>{
 rules.BeginUpdate();
 try{rules.Items.Clear();
 foreach(var r in chain){
 var row=new ListViewItem(new[]{r.enabled?"☑":"☐",modes112[r.mode],r.ToString()});
 if(!r.enabled)row.ForeColor=Color.Gray;rules.Items.Add(row);}
 if(index>=0&&index<chain.Count){rules.Items[index].Selected=true;rules.Items[index].Focused=true;rules.EnsureVisible(index);}
 }finally{rules.EndUpdate();}
 refresh();
 };
 Action<int> edit=index=>{
 string sample=files.Count==0?"Attack_009.wav":files[0].name;
 var r=EditRule152(index<0?null:chain[index],chain,index,sample);
 if(r==null)return;
 if(index<0){index=chain.Count;chain.Add(r);}else chain[index]=r;
 render(index);
 };
 Action<int> toggle=i=>{if(i>=0){chain[i].enabled=!chain[i].enabled;render(i);}};
 Action<int,int> move=(i,j)=>{if(i<0||j<0||i==j||i>=chain.Count||j>=chain.Count)return;
 var item=chain[i];chain.RemoveAt(i);chain.Insert(j,item);render(j);};
 Action remove=()=>{int i=selected();if(i>=0){chain.RemoveAt(i);render(Math.Min(i,chain.Count-1));}};
 rules.MouseClick+=(s,e)=>{var h=rules.HitTest(e.Location);if(e.Button==MouseButtons.Left&&h.Item!=null&&h.SubItem==h.Item.SubItems[0])toggle(h.Item.Index);};
 rules.MouseDoubleClick+=(s,e)=>{var h=rules.HitTest(e.Location);if(h.Item!=null&&h.SubItem!=h.Item.SubItems[0])edit(h.Item.Index);};
 rules.KeyDown+=(s,e)=>{int i=selected();if(i<0)return;
 if(e.KeyCode==Keys.Space)toggle(i);else if(e.KeyCode==Keys.Enter)edit(i);else if(e.KeyCode==Keys.Delete)remove();else return;e.SuppressKeyPress=true;};
 int dragged=-1;
 rules.ItemDrag+=(s,e)=>{if(e.Button!=MouseButtons.Left)return;dragged=((ListViewItem)e.Item).Index;
 try{rules.DoDragDrop(new DataObject("OKFile.Rule152","move"),DragDropEffects.Move);}finally{dragged=-1;}};
 DragEventHandler over=(s,e)=>e.Effect=dragged>=0&&e.Data.GetDataPresent("OKFile.Rule152")?DragDropEffects.Move:e.Data.GetDataPresent(DataFormats.FileDrop)?DragDropEffects.Copy:DragDropEffects.None;
 rules.DragEnter+=over;rules.DragOver+=over;
 rules.DragDrop+=(s,e)=>{
 if(e.Data.GetDataPresent(DataFormats.FileDrop)){add112((string[])e.Data.GetData(DataFormats.FileDrop));return;}
 if(dragged<0||!e.Data.GetDataPresent("OKFile.Rule152"))return;
 var target=rules.HitTest(rules.PointToClient(new Point(e.X,e.Y))).Item;
 move(dragged,target==null?chain.Count-1:target.Index);
 };
 B6(top,"＋ 添加规则",()=>edit(-1)).BackColor=Color.FromArgb(238,205,219);
 Button presets=null;
 presets=B6(top,"方案 ▾",()=>{
 var menu=new ContextMenuStrip();DisposeMenu081(menu);
 menu.Items.Add("保存当前方案…",null,(sender,args)=>{
 try{
 if(chain.Count==0)throw new IOException("请先添加规则");
 using(var d=Window6("保存方案",395,120)){
 var name=new ComboBox();name.Items.AddRange(saved.Keys.ToArray());Put(d,name,Px(16),Px(14),Px(358),Px(32));
 var ok=new Button{Text="保存",DialogResult=DialogResult.OK};Put(d,ok,Px(276),Px(62),Px(98),Px(36));d.AcceptButton=ok;
 if(d.ShowDialog(this)!=DialogResult.OK)return;
 string key=name.Text.Trim();if(key==""||key.Any(char.IsControl))throw new IOException("请填写有效方案名");
 if(saved.ContainsKey(key)){if(MessageBox.Show(this,"覆盖同名方案？","保存方案",MessageBoxButtons.YesNo)!=DialogResult.Yes)return;}
 else if(saved.Count>=500)throw new IOException("已达到 500 个方案，请选择已有方案覆盖");
 var data=String.Join(";",chain.Select(r=>r.Pack()));
 var next=new Dictionary<string,string>(saved,CI);next[key]=data;
 Write6("rename112",next.Select(k=>k.Key+"\t"+k.Value));saved=next;
 info.Text="已保存方案 · "+key;
 }}catch(Exception ex){MessageBox.Show(ex.Message);}
 });
 if(saved.Count>0)menu.Items.Add(new ToolStripSeparator());
 foreach(var key in saved.Keys.OrderBy(x=>x))menu.Items.Add(key.Replace("&","&&"),null,(sender,args)=>{
 try{var loaded=saved[key].Split(';').Select(Rule112.Unpack).ToList();chain=loaded;render(0);}
 catch(Exception ex){MessageBox.Show("无法加载方案 · "+ex.Message);}
 });
 menu.Show(presets,0,presets.Height);
 });
 B6(settings,"编辑",()=>{if(selected()>=0)edit(selected());else if(chain.Count>0)info.Text="请选择要编辑的规则，或双击规则名称";else edit(-1);});
 B6(settings,"↑",()=>move(selected(),selected()-1));B6(settings,"↓",()=>move(selected(),selected()+1));
 B6(settings,"移除规则",remove);
 B6(settings,"清空规则",()=>{chain.Clear();render(-1);});
 B6(settings,"移出选中文件",()=>{if(loading||grid.VirtualListSize!=files.Count)return;foreach(int n in grid.SelectedIndices.Cast<int>().OrderByDescending(x=>x))if(n<files.Count)files.RemoveAt(n);grid.VirtualListSize=0;refresh();});
 B6(settings,"清空文件列表",()=>{if(!loading){files.Clear();grid.VirtualListSize=0;refresh();}});
 f.Disposed+=(o,e)=>{gen++;add112=null;};
 Mount080(f,"批量改名");refresh();
 }
}
