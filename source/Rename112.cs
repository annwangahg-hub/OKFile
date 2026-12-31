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
 static readonly string[] modes112={"查找替换","前缀","后缀","插入","删除文字","正则替换","编号","模板","大写","小写"};
 class Rule112{
 public int mode;public string a,b;
 public override string ToString(){return modes112[mode]+"   "+a+(b==""?"":" → "+b);}
 public Func<string,int,string> Make(){
 int start=1,width=3;
 if(mode==6&&(!int.TryParse(a,out start)||start<0||start>99999999||!int.TryParse(b,out width)||width<1||width>9))throw new IOException("编号起始值须为 0 到 99999999，位数为 1 到 9");
 if(mode==3&&(!int.TryParse(b,out start)||start<1))throw new IOException("插入位置从 1 开始");
 if(mode<8&&a.Length==0)throw new IOException("请填写规则内容");
 var re=mode==5?new Regex(a,RegexOptions.None,TimeSpan.FromMilliseconds(60)):null;
 return (s,n)=>{
 switch(mode){
 case 0:return s.Replace(a,b);
 case 1:return a+s;
 case 2:return s+a;
 case 3:return s.Insert(Math.Min(s.Length,start-1),a);
 case 4:return s.Replace(a,"");
 case 5:return re.Replace(s,b);
 case 6:return s+(start+n).ToString("D"+width);
 case 7:return a.Replace("{n}",(n+1).ToString("D3")).Replace("{name}",s);
 case 8:return s.ToUpperInvariant();
 default:return s.ToLowerInvariant();}};}}
 void RenamePage112(){
 var f=Window6("批量改名",960,580);f.AllowDrop=true;
 var top=new FlowLayoutPanel{Dock=DockStyle.Top,AutoSize=true,Padding=new Padding(5)};
 var editor=new FlowLayoutPanel{Dock=DockStyle.Top,AutoSize=true,Padding=new Padding(5)};
 var rules=new ListBox{Dock=DockStyle.Top,Height=Px(82),HorizontalScrollbar=true,IntegralHeight=false};
 var settings=new FlowLayoutPanel{Dock=DockStyle.Top,AutoSize=true,Padding=new Padding(5)};
 var bottom=new FlowLayoutPanel{Dock=DockStyle.Bottom,AutoSize=true,Padding=new Padding(5),FlowDirection=FlowDirection.RightToLeft};
 var info=new Label{Dock=DockStyle.Bottom,Height=Px(50),Padding=new Padding(7,4,0,0)};
 var grid=new ListView{Dock=DockStyle.Fill,View=View.Details,FullRowSelect=true,HideSelection=false,VirtualMode=true,AllowDrop=true};
 foreach(var col in new[]{"原文件名","预览新名称","检查","所在目录"})grid.Columns.Add(col,Px(new[]{225,235,138,330}[grid.Columns.Count]));
 Columns100(grid,"rename");Keys714(grid);
 f.Controls.AddRange(new Control[]{grid,rules,settings,editor,top,info,bottom});
 var files=new List<Item>();var plan=new List<Change>();int gen=0;bool loading=false;
 grid.RetrieveVirtualItem+=(o,e)=>{if(e.ItemIndex>=plan.Count){e.Item=new ListViewItem("");return;}
 var c=plan[e.ItemIndex];e.Item=new ListViewItem(new[]{c.file.name,Path.GetFileName(c.dest),c.issue==""?"可执行":c.issue,Path.GetDirectoryName(c.file.path)});
 if(c.issue!=""&&c.issue!="不变")e.Item.ForeColor=Color.Firebrick;};
 var mode=new ComboBox{Name="mode",DropDownStyle=ComboBoxStyle.DropDownList,Width=Px(110)};
 mode.Items.AddRange(modes112);
 var a=new TextBox{Name="argA",Width=Px(170)};var b=new TextBox{Name="argB",Width=Px(155)};
 Func<string,Label> label=t=>new Label{Text=t,AutoSize=true,Padding=new Padding(0,5,0,0)};
 var la=label("查找");var lb=label("替换为");
 editor.Controls.AddRange(new Control[]{mode,la,a,lb,b});
 var presets=new ComboBox{Width=Px(140),Name="preset"};
 settings.Controls.AddRange(new Control[]{label("方案"),presets});
 var saved=new Dictionary<string,string>(CI);
 foreach(var line in Read6("rename112")){int at=line.IndexOf('\t');if(at>0)saved[line.Substring(0,at)]=line.Substring(at+1);}
 presets.Items.AddRange(saved.Keys.ToArray());
 Func<Rule112> current=()=>new Rule112{mode=mode.SelectedIndex,a=a.Text,b=b.Text};
 bool draft=false;Func<int,Task> preview=null;
 Button apply=null;
 Action refresh=async()=>{int id=++gen;apply.Enabled=false;info.Text="核对预览中…";await Task.Delay(180);if(!f.IsDisposed&&id==gen)await preview(id);};
 Action addRule=()=>{if(!draft)return;var r=current();r.Make();rules.Items.Add(r);draft=false;a.Clear();b.Clear();draft=false;refresh();};
 apply=B6(bottom,"执行改名",async()=>{
 if(busy||renderPending||loading){info.Text="请等待当前任务完成";return;}
 var ready=plan.Where(c=>c.issue=="").ToList();int id=gen;
 if(ready.Count==0||plan.Any(c=>c.issue!=""&&c.issue!="不变"))return;
 if(MessageBox.Show(this,"将修改 "+ready.Count+" 个文件名，工程引用不会自动更新。只保留上一次撤销记录。继续吗？","确认改名",MessageBoxButtons.YesNo,MessageBoxIcon.Warning,MessageBoxDefaultButton.Button2)!=DialogResult.Yes||id!=gen)return;
 StopSound();apply.Enabled=false;
 try{
 var guardRoots=Protected141();
 if(guardRoots.Count>0)await System.Threading.Tasks.Task.Run(()=>Guard100(guardRoots,ready.Select(c=>c.file.path),System.Threading.CancellationToken.None));
 if(apply.IsDisposed||id!=gen||busy||loading)return;
 Commit(ready,false,true);files.Clear();plan.Clear();grid.VirtualListSize=0;info.Text="已改名 "+ready.Count+" 项。可撤销上次改名。";}
 catch(Exception err140){if(!apply.IsDisposed){refresh();MessageBox.Show(err140.Message,"批量改名");}}});
 apply.Enabled=false;apply.BackColor=Color.FromArgb(238,205,219);
 B6(bottom,"撤销上次改名",()=>{Rename(true);refresh();});
 B6(bottom,"重新核对",refresh);
 preview=async id=>{
 try{grid.VirtualListSize=0;plan.Clear();
 var steps=rules.Items.Cast<Rule112>().ToList();if(draft)steps.Add(current());
 var transforms=steps.Select(r=>r.Make()).ToArray();
 if(files.Count==0){info.Text="拖入文件或文件夹，或点击添加。只读取文件夹第一层，最多 5000 项。";return;}
 var snapshot=files.ToList();var reserved=new HashSet<string>(fav,CI);reserved.UnionWith(tags.Keys);
 var next=await Task.Run(()=>{bool timedOut=false;return MakePlan112(snapshot,(x,n)=>{
 if(timedOut)throw new IOException("正则表达式超时");
 string stem=Path.GetFileNameWithoutExtension(x.path);
 foreach(var fn in transforms){if(id!=System.Threading.Volatile.Read(ref gen))throw new OperationCanceledException();try{stem=fn(stem,n);}catch(RegexMatchTimeoutException){timedOut=true;throw new IOException("正则表达式超时");}if(stem.Length>4096)throw new IOException("名称过长");}
 return stem;},reserved.Contains);});
 if(f.IsDisposed||id!=gen)return;plan=next;grid.VirtualListSize=plan.Count;grid.Invalidate();
 int count=plan.Count(c=>c.issue==""),errors=plan.Count(c=>c.issue!=""&&c.issue!="不变");
 info.Text="文件 "+files.Count+" 项   ·   待改 "+count+" 项   ·   冲突 "+errors+" 项   ·   保留原目录和扩展名"+(draft?"   ·   含当前输入规则":"")+"\r\n"+(steps.Count==0?"选择规则并输入内容，点击「加入规则」后可叠加下一条。":"按列表从上至下执行。确认前不修改原文件。");
 apply.Enabled=!loading&&count>0&&errors==0;
 }catch(Exception ex){if(!f.IsDisposed&&id==gen)info.Text=ex.Message;}};
 add112=async paths=>{
 if(loading){info.Text="正在添加文件，请稍后再试";return;}
 loading=true;apply.Enabled=false;info.Text="读取文件中…";
 try{var seen=new HashSet<string>(files.Select(x=>x.path),CI);
 var entries=await Task.Run(()=>{var result=new List<Item>();
 foreach(string p in paths)foreach(string file in Directory.Exists(p)?Directory.EnumerateFiles(p):new[]{p}){
 if(!seen.Add(file))continue;if(seen.Count>5000)throw new IOException("每批最多 5000 项，本次未添加");
 result.Add(new Item(new FileInfo(file)));}return result;});
 if(!f.IsDisposed){files.AddRange(entries);refresh();}}
 catch(Exception ex){if(!f.IsDisposed)info.Text=ex.Message;}finally{loading=false;}};
 foreach(var ctl in new Control[]{f,grid}){
 ctl.DragEnter+=(s,e)=>e.Effect=e.Data.GetDataPresent(DataFormats.FileDrop)?DragDropEffects.Copy:DragDropEffects.None;
 ctl.DragDrop+=(s,e)=>{var paths=e.Data.GetData(DataFormats.FileDrop) as string[];if(paths!=null)add112(paths);};}
 B6(top,"添加文件",()=>{using(var d=new OpenFileDialog{Multiselect=true})if(d.ShowDialog(this)==DialogResult.OK)add112(d.FileNames);});
 B6(top,"添加文件夹",()=>{using(var d=new FolderBrowserDialog())if(d.ShowDialog(this)==DialogResult.OK)add112(new[]{d.SelectedPath});});
 B6(top,"移出选中",()=>{if(loading||grid.VirtualListSize!=files.Count)return;foreach(int n in grid.SelectedIndices.Cast<int>().OrderByDescending(x=>x))if(n<files.Count)files.RemoveAt(n);grid.VirtualListSize=0;refresh();});
 B6(top,"清空列表",()=>{if(!loading){files.Clear();grid.VirtualListSize=0;refresh();}});
 B6(editor,"加入规则",()=>{draft=true;addRule();});
 mode.SelectedIndexChanged+=(o,e)=>{int m=mode.SelectedIndex;
 la.Text=new[]{"查找","前缀","后缀","插入文字","删除文字","表达式","起始值","{name} / {n}","",""}[m];
 lb.Text=m==3?"位置":m==6?"位数":"替换为";
 a.Visible=la.Visible=m<8;b.Visible=lb.Visible=m==0||m==3||m==5||m==6;
 a.Text=m==6?"1":m==7?"{name}_{n}":"";b.Text=m==6?"3":m==3?"1":"";
 draft=m>=6;refresh();};
 a.TextChanged+= (o,e)=>{draft=a.Text!=""||mode.SelectedIndex>=8;refresh();};
 b.TextChanged+= (o,e)=>{draft=a.Text!="";refresh();};
 mode.SelectedIndex=0;
 Func<string,string> encode=x=>Convert.ToBase64String(Encoding.UTF8.GetBytes(x));
 Func<string,string> decode=x=>Encoding.UTF8.GetString(Convert.FromBase64String(x));
 B6(settings,"保存方案",()=>{string name=presets.Text.Trim();if(name==""||name.Contains("\t"))throw new IOException("请填写方案名");
 addRule();if(rules.Items.Count==0)throw new IOException("请先添加规则");
 if(saved.ContainsKey(name)&&MessageBox.Show(this,"覆盖同名方案？","保存方案",MessageBoxButtons.YesNo)!=DialogResult.Yes)return;
 saved[name]=String.Join(";",rules.Items.Cast<Rule112>().Select(r=>r.mode+","+encode(r.a)+","+encode(r.b)));
 Write6("rename112",saved.Select(k=>k.Key+"\t"+k.Value));if(!presets.Items.Contains(name))presets.Items.Add(name);info.Text="已保存 "+name;});
 Action reset=()=>{rules.Items.Clear();mode.SelectedIndex=0;a.Clear();b.Clear();draft=false;refresh();};
 B6(settings,"载入",()=>{string data;if(!saved.TryGetValue(presets.Text.Trim(),out data))throw new IOException("请先选择方案");
 var loaded=data.Split(';').Select(x=>x.Split(',')).Select(v=>new Rule112{mode=int.Parse(v[0]),a=decode(v[1]),b=decode(v[2])}).ToArray();
 foreach(var r in loaded){if(r.mode<0||r.mode>=modes112.Length)throw new IOException("方案无效");r.Make();}
 reset();rules.Items.AddRange(loaded);refresh();});
 Action<int> move=step=>{int i=rules.SelectedIndex,j=i+step;if(i<0||j<0||j>=rules.Items.Count)return;var r=rules.Items[i];rules.Items.RemoveAt(i);rules.Items.Insert(j,r);rules.SelectedIndex=j;refresh();};
 B6(settings,"上移",()=>move(-1));B6(settings,"下移",()=>move(1));
 B6(settings,"移除规则",()=>{if(rules.SelectedIndex>=0){rules.Items.RemoveAt(rules.SelectedIndex);refresh();}});
 B6(settings,"清空规则",reset);
 f.Disposed+=(o,e)=>{gen++;add112=null;};
 Mount080(f,"批量改名");refresh();
 }
}

