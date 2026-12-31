using System;
using System.Linq;
using System.IO;
using System.Net;
using System.Windows.Forms;
using System.Drawing;
using System.Text;
using System.Threading.Tasks;
using System.Collections.Generic;
partial class OKFile{
 void Error7(string s){Push6("lookErrors7",DateTime.Now.ToString("g")+" "+s);}
 static void Place7(Form f){var area=Screen.FromPoint(Cursor.Position).WorkingArea;f.StartPosition=FormStartPosition.Manual;f.Location=new Point(area.X+Math.Max(0,(area.Width-f.Width)/2),area.Y+Math.Max(0,(area.Height-f.Height)/2));}
 static void MoveChecked135(string from,string to,long size,DateTime stamp){
 var file=new FileInfo(from);
 if(!file.Exists||file.Length!=size||file.LastWriteTimeUtc!=stamp||!SafeNode(file))
 throw new IOException("源文件已变化或不可用，请重新选择。");
 if(CI.Equals(from,to)||File.Exists(to)||Directory.Exists(to))
 throw new IOException("目标已存在，未覆盖任何文件。");
 File.Move(from,to);
 }
 event Action<string,string> moved135;
 void AfterMove135(string from,string to){
 Translate(from,to);
 var moves=new Dictionary<string,string>(CI){{from,to}};
 var log=Local("downloads6");
 if(File.Exists(log)){
 var lines=File.ReadAllLines(log);
 var updated=lines.Select(line=>Sync130.Rewrite(line,moves)).ToArray();
 if(!lines.SequenceEqual(updated))Save713(log,updated);}
 var pins=Local("favorites92");
 if(File.Exists(pins)){
 var paths=new HashSet<string>(File.ReadAllLines(pins),CI);
 if(paths.Remove(from)){paths.Add(to);Save713(pins,paths);}}
 history713++;
 if(moved135!=null)moved135(from,to);
 }
 async void MoveCard7(string p){
 if(busy||transfer6||refreshing||unpacking){MessageBox.Show("等待文件任务完成后再移动");return;}
 bool started=false,moved=false;string dest="";
 try{
 var file=new FileInfo(p);long size=file.Length;var stamp=file.LastWriteTimeUtc;
 using(var pick=new FolderBrowserDialog()){
 if(pick.ShowDialog(this)!=DialogResult.OK)return;
 dest=Path.Combine(pick.SelectedPath,file.Name);}
 if(MessageBox.Show(this,p+"\n移动到\n"+dest,"移动下载文件",MessageBoxButtons.YesNo,MessageBoxIcon.Question,MessageBoxDefaultButton.Button2)!=DialogResult.Yes)return;
 if(halt||IsDisposed||Disposing)return;
 if(busy||transfer6||refreshing||unpacking)throw new IOException("有其他任务在运行，请稍后再试。");
 started=transfer6=true;
 await Task.Run(()=>{var guardRoots=Protected141();if(guardRoots.Count>0)Guard100(guardRoots,new[]{p},System.Threading.CancellationToken.None);MoveChecked135(p,dest,size,stamp);});
 moved=true;Track("移动",p,dest);AfterMove135(p,dest);Save(false);
 if(!halt&&!IsDisposed&&!Disposing&&refresh6!=null)refresh6();
 }catch(Exception ex){
 Log82("MoveCard7",ex);
 if(!halt&&!IsDisposed&&!Disposing)MessageBox.Show((moved?"文件已移动到 "+dest+"，记录或刷新未完成。":"移动未完成。")+"\n"+ex.Message);}
 finally{if(started)transfer6=false;}
 }
 async void Card7(string p){try{
 var c=new Candidate(new FileInfo(p)){why="手动选择的下载文件",kind="下载文件",keep=true};
 if(!PreviewPlan(this,new List<Candidate>{c},false))return;
 await Task.Run(()=>{Protect141(new[]{p});ValidateItem(c,Exclusions());});Recycle(c);Track("回收",p,"");
 }catch(Exception e){MessageBox.Show(e.Message);}}
 Peaks6 Cache7(string path){
 if(Read6("prefs6").Contains("停用波形缓存"))return Peaks6.Read(path);
 string dir=Path.Combine(home,"Peaks7");var info=new FileInfo(path);string cache;
 using(var sha=System.Security.Cryptography.SHA256.Create())cache=Path.Combine(dir,BitConverter.ToString(sha.ComputeHash(Encoding.UTF8.GetBytes("100\t"+info.FullName+"\t"+info.Length+"\t"+info.LastWriteTimeUtc.Ticks)))+".peak");
 try{using(var r=new BinaryReader(File.OpenRead(cache))){
 var p=new Peaks6{channels=r.ReadInt32(),bins=r.ReadInt32(),rate=r.ReadInt32(),bits=r.ReadInt32(),floating=r.ReadBoolean(),duration=r.ReadDouble(),peak=r.ReadDouble(),rms=r.ReadDouble()};
 if(p.channels<1||p.channels>32||p.bins<1||p.bins>16384||!(p.duration>0&&p.duration<1e8))throw new IOException();
 p.min=new float[p.channels,p.bins];p.max=new float[p.channels,p.bins];for(int c=0;c<p.channels;c++)for(int i=0;i<p.bins;i++){p.min[c,i]=r.ReadSingle();p.max[c,i]=r.ReadSingle();}return p;}}
 catch(IOException){}catch(UnauthorizedAccessException){}
 var a=Peaks6.Read(path);
 try{Directory.CreateDirectory(dir);
 using(var w=new BinaryWriter(File.Create(cache))){w.Write(a.channels);w.Write(a.bins);w.Write(a.rate);w.Write(a.bits);w.Write(a.floating);w.Write(a.duration);w.Write(a.peak);w.Write(a.rms);
 for(int c=0;c<a.channels;c++)for(int i=0;i<a.bins;i++){w.Write(a.min[c,i]);w.Write(a.max[c,i]);}}
 long total=0;foreach(var f in new DirectoryInfo(dir).EnumerateFiles("*.peak").OrderByDescending(x=>x.LastWriteTimeUtc)){total+=f.Length;if(total>134217728&&f.Name.Length==100)f.Delete();}
 }catch(IOException){}catch(UnauthorizedAccessException){}return a;}
 static bool Match7(string p,Asset a){return File.Exists(p)&&String.Equals("sha256:"+HashFile(p),a.digest,StringComparison.OrdinalIgnoreCase);}
 static async Task<int> Delta7(string current,string tmp,string folder,Asset[] assets,Func<Asset,string,Task> download){
 Directory.CreateDirectory(folder);int changed=0;
 try{foreach(var n in core){
 var src=Path.Combine(current,n);var part=Path.Combine(folder,n);var asset=assets.Single(x=>x.name==n);
 if(Match7(src,asset))File.Copy(src,part);else{await download(asset,part);changed++;}
 if(!Match7(part,asset))throw new IOException("组件校验失败 "+n);}
 Pack(folder,tmp);return changed;
 }finally{foreach(var n in core){string p=Path.Combine(folder,n);if(File.Exists(p))File.Delete(p);}Directory.Delete(folder);}}
}

