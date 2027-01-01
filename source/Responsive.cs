using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using System.Diagnostics;
partial class OKFile {
 sealed class SmoothList:ListView{public SmoothList(){DoubleBuffered=true;}}
 sealed class Wheels:IMessageFilter {
 readonly OKFile form;
 public Wheels(OKFile f){form=f;}
 [DllImport("user32.dll")]static extern IntPtr WindowFromPoint(Point pt);
 [DllImport("user32.dll")]static extern IntPtr SendMessage(IntPtr h,int msg,IntPtr w,IntPtr l);
 int remain;Control last;
 public bool PreFilterMessage(ref Message m){
 if(m.Msg!=0x20A||!form.Visible||!form.Enabled||form.IsDisposed)return false;
 var pos=unchecked((int)m.LParam.ToInt64());var point=new Point((short)pos,(short)(pos>>16));
 var c=Control.FromChildHandle(WindowFromPoint(point));if(c==null||c.FindForm()!=form)return false;
 return Route(c,(short)(m.WParam.ToInt64()>>16),m.LParam);}
 public bool Route(Control c,int delta,IntPtr coords){
 if(c==form.list||form.list.Contains(c)||c==form.folders||c==form.view){
 if(c==form.view&&form.view.Items.Count*form.view.ItemHeight<=form.view.ClientSize.Height)return Scroll(form,delta);
 if(c==form.folders&&form.folders.Items.Count*form.folders.ItemHeight<=form.folders.ClientSize.Height)return Scroll(form,delta);
 var dest=c==form.folders||c==form.view?c:form.list;
 if(dest==form.list&&form.list.VirtualListSize==0)return Scroll(form,delta);
 SendMessage(dest.Handle,0x20A,new IntPtr(delta<<16),coords);return true;}
 if(form.inspect.Contains(c)||c==form.inspect){
 if(c==form.pathBox&&form.pathBox.GetLineFromCharIndex(form.pathBox.TextLength)>1){SendMessage(c.Handle,0x20A,new IntPtr(delta<<16),coords);return true;}
 if(Scroll(form.inspect,delta))return true;}
 if(c==form.actions||form.actions.Contains(c))return true;
 if(c==form.center||form.center.Contains(c)){if(form.list.VirtualListSize>0){SendMessage(form.list.Handle,0x20A,new IntPtr(delta<<16),coords);return true;}}
 return Scroll(form,delta);}
 bool Scroll(ScrollableControl panel,int delta){
 bool vert=panel.VerticalScroll.Visible;
 if(!vert&&!panel.HorizontalScroll.Visible)return false;
 if(last!=panel){remain=0;last=panel;}remain+=delta;int step=remain/120;remain%=120;if(step==0)return true;
 var pt=panel.AutoScrollPosition;int ox=-pt.X,oy=-pt.Y;
 if(vert)oy=Math.Max(0,oy-step*form.Px(66));else ox=Math.Max(0,ox-step*form.Px(96));
 panel.AutoScrollPosition=new Point(ox,oy);return true;}
 }
 int queryId;bool changing,renderPending;
 System.Threading.CancellationTokenSource runningQuery;
 void StopQuery(){queryId++;if(runningQuery!=null){runningQuery.Cancel();runningQuery=null;}renderPending=false;}
 void ShowRows(){RequestRows(null,false);}
 void RequestRows(string[] keep,bool typing){
 StopQuery();if(IsDisposed)return;
 if(all.Count<1000&&!typing){var selected=Scope();if(hits!=null)selected=selected.Where(x=>hits.ContainsKey(x));else if(search.Text.Trim()!="")selected=new Search150(search.Text).Rank(selected,ItemRow150,view.SelectedIndex>=11);
 try{var visible=selected.ToList();Present(visible,SumKinds(visible),keep);}catch(Exception e){status.Text=e.Message;}return;}
 QueueRows(keep,typing);}
 static long[] SumKinds(List<Item> items){
 long[] bins=new long[9];foreach(var it in items)bins[Array.IndexOf(kinds,it.kind)]+=it.size;return bins;}
 async void QueueRows(string[] keep,bool typing){
 var src=runningQuery=new System.Threading.CancellationTokenSource();var ct=src.Token;int id=queryId;renderPending=true;
 int v=view.SelectedIndex;var match=hits;string text=search.Text.Trim();caption.Text=kinds[v];summary.Text="正在筛选…";list.Enabled=false;
 try{
 await Task.Delay(typing?175:35,ct);
 var initial=all.ToArray();var marks=new Dictionary<string,string>(tags,StringComparer.OrdinalIgnoreCase);
 var stars=v==9?new HashSet<string>(fav,StringComparer.OrdinalIgnoreCase):null;
 var result=await Task.Run(()=>{
 workerLabels=marks;try{
 var test=match==null&&text!=""?new Search150(text):null;var limit=DateTime.Now.AddYears(-1);
 var filtered=new List<Item>();long[] bins=new long[9];int step=0;
 foreach(var x in initial){
 if((step++&255)==0)ct.ThrowIfCancellationRequested();
 if((v>0&&v<9&&x.kind!=kinds[v])||(v==9&&!stars.Contains(x.path))||(v==10&&Labels(x)=="")||(v==12&&!x.version)||(v==13&&x.hash=="")||(v==14&&x.date>=limit))continue;
 if(match!=null&&!match.ContainsKey(x))continue;
 filtered.Add(x);bins[Array.IndexOf(kinds,x.kind)]+=x.size;}
 ct.ThrowIfCancellationRequested();
 if(test!=null){
 filtered=test.Rank(filtered.Where(x=>{ct.ThrowIfCancellationRequested();return true;}),ItemRow150,v>=11).ToList();
 bins=SumKinds(filtered);
 }
 if(v==11)filtered.Sort((a,b)=>b.size.CompareTo(a.size));
 if(v==12)filtered.Sort((a,b)=>{int n=StringComparer.OrdinalIgnoreCase.Compare(a.key,b.key);return n!=0?n:b.date.CompareTo(a.date);});
 if(v==13)filtered.Sort((a,b)=>StringComparer.Ordinal.Compare(a.hash,b.hash));
 return Tuple.Create(filtered,bins);}finally{workerLabels=null;}},ct);
 if(id==queryId&&!IsDisposed)Present(result.Item1,result.Item2,keep);
 }catch(OperationCanceledException){}catch(Exception ex){if(!IsDisposed&&id==queryId)summary.Text="筛选未完成  "+ex.Message;}
 finally{if(id==queryId&&!IsDisposed){list.Enabled=!busy;renderPending=false;runningQuery=null;}src.Dispose();}}
 void Present(List<Item> newRows,long[] totals,string[] keep){
 int v=view.SelectedIndex;int top=keep!=null&&list.View==View.Details&&list.TopItem!=null?list.TopItem.Index:0;
 changing=true;list.BeginUpdate();try{
 Details(null);list.SelectedIndices.Clear();list.VirtualListSize=0;rows=newRows;list.VirtualListSize=rows.Count;
 if(keep!=null&&keep.Length>0){var selected=new HashSet<string>(keep,StringComparer.OrdinalIgnoreCase);for(int j=0;j<rows.Count;j++)if(selected.Remove(rows[j].path)){list.Items[j].Selected=true;if(selected.Count==0)break;}}
 if(rows.Count>0&&list.View==View.Details)list.TopItem=list.Items[Math.Min(rows.Count-1,top)];
 }finally{list.EndUpdate();changing=false;}
 if(list.SelectedIndices.Count==1)Details(Selected());
 caption.Text=kinds[v];empty.Visible=rows.Count==0;empty.Text=all.Count==0?"添加桌面、下载或目录，再点击「开始扫描」\r\n\r\n原文件保留在原位置":"当前分类没有匹配结果";
 amounts=totals;bar.Invalidate();
 summary.Text="文件库   /   "+rows.Count+" 项   ·   "+fmt(amounts.Sum())+"     |     全库 "+all.Count+" 项   ·   跳过 "+skipped+"     "+(all.Count>0?stamp.ToString("yyyy-MM-dd HH:mm"):"");
 if(v==13)status.Text=result61!=""?result61:"点击核对内容进行全库查重。仅比较非空文件，结果仅本次有效。";
 }
 bool moving82,pendingStart82,bound126; Size startSize126;
 async Task WaitMove126(){while(moving82&&!IsDisposed&&!Disposing)await Task.Delay(50);}
 void FinishStart82(){
 if(IsDisposed||Disposing)return;
 if(moving82){pendingStart82=true;actions.Enabled=false;return;}
 pendingStart82=false;actions.Enabled=true;
 Desktop();Init080();StartZip();Start6();Start7();if(realSession){IndependentTray127();StartRecent144();}
 }
 void BindMove82(){
 if(bound126)return;bound126=true;
 ResizeBegin+=(s,e)=>{startSize126=ClientSize;moving82=true;};
 ResizeEnd+=(s,e)=>{
 moving82=false;
 if(IsDisposed||Disposing||halt)return;
 if(pendingStart82)FinishStart82();
 if(ClientSize!=startSize126&&WindowState!=FormWindowState.Minimized){ResizeD();Arrange61();}
 };
 } async void StartResponsive(){BindMove82();var wheel=new Wheels(this);Application.AddMessageFilter(wheel);FormClosed+=(s,e)=>{Application.RemoveMessageFilter(wheel);StopQuery();};
 status.Text="正在后台加载本地清单…";busy=true;actions.Enabled=false;view.Enabled=search.Enabled=false;
 try{await Task.Run(()=>ReadCatalog());if(IsDisposed)return;
 folders.Items.AddRange(roots.ToArray());ShowRows();status.Text="本地清单已载入。";}
 catch(Exception err){if(!IsDisposed)status.Text="加载失败  "+err.Message;}
 finally{if(!IsDisposed){busy=false;actions.Enabled=true;view.Enabled=search.Enabled=true;list.Enabled=!renderPending;}}
 FinishStart82();
 }

 static int UITest(){
 Application.EnableVisualStyles();var d=new OKFile();d.Opacity=0;d.Show();
 var w=new Wheels(d);d.realSession=true;
 var count=50000;for(int i=0;i<count;i++)d.all.Add(new Item(@"C:\example\Foley_"+i+(i%2==0?".wav":".png"),i,DateTime.Today));
 var timer=Stopwatch.StartNew();int beats=0;var pulse=new Timer{Interval=20};pulse.Tick+=(s,e)=>beats++;pulse.Start();
 Action wait=()=>{while(d.renderPending&&timer.ElapsedMilliseconds<12500){Application.DoEvents();System.Threading.Thread.Sleep(6);}Application.DoEvents();};
 for(int i=0;i<12;i++){d.view.SelectedIndex=i;d.search.Text="Foley"+i;}
 d.view.SelectedIndex=2;d.search.Text="Foley";wait();
 Console.WriteLine("rows "+d.rows.Count+" ui ticks "+beats+" elapsed "+timer.ElapsedMilliseconds);
 if(d.rows.Count!=25000||beats<1)return 91;
 d.search.Focus();var start=d.list.TopItem.Index;
 for(int j=0;j<5;j++)w.Route(d.list,-120,IntPtr.Zero);
 Application.DoEvents();Console.WriteLine("wheel "+start+" -> "+d.list.TopItem.Index);if(d.list.TopItem.Index<=start)return 92;
 for(int j=0;j<20;j++)w.Route(d.list,120,IntPtr.Zero);
 if(d.list.TopItem.Index!=0)return 93;
 var mode=d.center.Controls.OfType<Button>().First(b=>b.Text=="卡片");mode.PerformClick();Application.DoEvents();
 if(d.list.View!=View.LargeIcon)return 97;int top=d.list.GetItemRect(0).Top;
 for(int n=0;n<8;n++)w.Route(d.list,-120,IntPtr.Zero);
 Application.DoEvents();Console.WriteLine("cards "+top+" -> "+d.list.GetItemRect(0).Top);if(d.list.GetItemRect(0).Top>=top)return 98;
 mode.PerformClick();d.inspect.Height=d.Px(280);d.inspect.PerformLayout();w.Route(d.picture,-120,IntPtr.Zero);Application.DoEvents();
 Console.WriteLine("details "+d.inspect.AutoScrollPosition.Y);if(d.inspect.AutoScrollPosition.Y>=0)return 99;
 w.Route(d.picture,120,IntPtr.Zero);if(d.inspect.AutoScrollPosition.Y!=0)return 100;
 d.toggle.PerformClick();d.toggle.PerformClick();if(!d.expanded)return 94;
 d.view.SelectedIndex=11;d.search.Clear();wait();if(d.rows.Count!=count||d.rows[0].size!=count-1)return 95;
 d.view.SelectedIndex=0;d.search.Text="Foley_12345.";wait();if(d.rows.Count!=1)return 96;
 pulse.Dispose();d.Close();return 0;}
}



