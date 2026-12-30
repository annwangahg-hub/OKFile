using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using System.Diagnostics;
using System.Drawing;
partial class OKFile {
 sealed class Native130:Form {
 [ComImport,Guid("000214E6-0000-0000-C000-000000000046"),InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
 interface Folder {
 void Parse();void Enum();void Bind();void Storage();void Compare();void View();void Attributes();
 void GetUIObjectOf(IntPtr h,uint n,[MarshalAs(UnmanagedType.LPArray,SizeParamIndex=1)] IntPtr[] ids,ref Guid iid,IntPtr unused,[MarshalAs(UnmanagedType.Interface)]out Context menu);
 }
 [ComImport,Guid("000214E4-0000-0000-C000-000000000046"),InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
 interface Context {
 [PreserveSig]int QueryContextMenu(IntPtr menu,uint pos,uint first,uint last,uint flags);
 void InvokeCommand(ref InvokeInfo info);
 }
 [ComImport,Guid("BCFCE0A0-EC17-11D0-8D10-00A0C90F2719"),InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
 interface Context3 {
 void Query();void Invoke();void GetString();void Handle();
 [PreserveSig]int HandleMenuMsg2(uint msg,IntPtr wp,IntPtr lp,out IntPtr result);
 }
 [StructLayout(LayoutKind.Sequential)]struct InvokeInfo{
 public int size,mask;public IntPtr owner,verb,parameters,dir;public int show,hotkey;public IntPtr icon;
 }
 [DllImport("shell32.dll",CharSet=CharSet.Unicode,ExactSpelling=true,PreserveSig=false)]static extern void SHParseDisplayName(string path,IntPtr bc,out IntPtr pidl,uint attr,IntPtr flags);
 [DllImport("shell32.dll",ExactSpelling=true,PreserveSig=false)]static extern void SHBindToParent(IntPtr pidl,ref Guid iid,[MarshalAs(UnmanagedType.Interface)]out Folder folder,out IntPtr child);
 [DllImport("shell32.dll")]static extern IntPtr ILFindLastID(IntPtr pidl);
 [DllImport("user32.dll")]static extern IntPtr CreatePopupMenu();
 [DllImport("user32.dll")]static extern bool DestroyMenu(IntPtr menu);
 [DllImport("user32.dll")]static extern int TrackPopupMenuEx(IntPtr menu,uint flags,int x,int y,IntPtr h,IntPtr options);
 Context3 ext;
 protected override void WndProc(ref Message m){
 if(ext!=null&&(m.Msg==0x117||m.Msg==43||m.Msg==44||m.Msg==0x120)){
 IntPtr output;if(ext.HandleMenuMsg2((uint)m.Msg,m.WParam,m.LParam,out output)==0){m.Result=output;return;}}
 base.WndProc(ref m);}
 public static int ShowMenu(string[] paths){
 try{using(var f=new Native130()){return f.RunMenu(paths,false);}}catch(Exception ex){MessageBox.Show(ex.Message,"Windows 菜单");return 1;}}
 public int RunMenu(string[] paths,bool probe){
 if(paths.Length==0||paths.Any(p=>!Path.IsPathRooted(p)||!CI.Equals(Path.GetDirectoryName(paths[0]),Path.GetDirectoryName(p))||!File.Exists(p)&&!Directory.Exists(p)))throw new IOException("请选择同一目录中存在的项目");
 var ids=new IntPtr[paths.Length];Folder parent=null;Context cm=null;var menu=CreatePopupMenu();
 try{
 for(int i=0;i<paths.Length;i++)SHParseDisplayName(paths[i],IntPtr.Zero,out ids[i],0,IntPtr.Zero);
 var iid=typeof(Folder).GUID;IntPtr last;SHBindToParent(ids[0],ref iid,out parent,out last);
 iid=typeof(Context).GUID;parent.GetUIObjectOf(Handle,(uint)ids.Length,ids.Select(ILFindLastID).ToArray(),ref iid,IntPtr.Zero,out cm);
 ext=cm as Context3;
 int hr=cm.QueryContextMenu(menu,0,1,0x7fff,0);Marshal.ThrowExceptionForHR(hr);
 if(probe)return hr&65535;
 var point=Cursor.Position;ShowInTaskbar=false;FormBorderStyle=FormBorderStyle.None;Opacity=0;StartPosition=FormStartPosition.Manual;Bounds=new Rectangle(point,new Size(1,1));Show();Activate();
 int cmd=TrackPopupMenuEx(menu,0x102,point.X,point.Y,Handle,IntPtr.Zero);
 if(cmd>0){var info=new InvokeInfo{size=Marshal.SizeOf(typeof(InvokeInfo)),owner=Handle,verb=(IntPtr)(cmd-1),show=1,mask=0x100};cm.InvokeCommand(ref info);}
 return 0;
 }finally{DestroyMenu(menu);ext=null;if(cm!=null)Marshal.ReleaseComObject(cm);if(parent!=null)Marshal.ReleaseComObject(parent);foreach(var id in ids)if(id!=IntPtr.Zero)Marshal.FreeCoTaskMem(id);}
 }
 }
 async void Shell130(string[] paths,Action reload,Control owner){
 try{
 string args="--native-menu "+String.Join(" ",paths.Select(p=>"\""+p+"\""));
 if(args.Length>30000)throw new IOException("路径过长，请分批操作");
 using(var child=Process.Start(new ProcessStartInfo(Application.ExecutablePath,args){UseShellExecute=false})){
 await Task.Run(()=>child.WaitForExit());}
 if(!owner.IsDisposed)reload();
 }catch(Exception ex){if(!owner.IsDisposed)MessageBox.Show(owner,ex.Message);}
 }
 sealed class Sync130:IDisposable {
 readonly Dictionary<string,FileSystemWatcher> watched=new Dictionary<string,FileSystemWatcher>(CI);
 readonly System.Collections.Concurrent.ConcurrentQueue<string> arrivals=new System.Collections.Concurrent.ConcurrentQueue<string>();
 readonly Dictionary<string,string> ids=new Dictionary<string,string>(CI);
 readonly HashSet<string> gone=new HashSet<string>(CI);
 public volatile bool dirty;
 bool closed;
 [StructLayout(LayoutKind.Sequential)]struct FileID{public uint attr,c1,c2,a1,a2,m1,m2,vol,hi,lo,links,indexH,indexL;}
 [DllImport("kernel32.dll",CharSet=CharSet.Unicode,SetLastError=true)]static extern Microsoft.Win32.SafeHandles.SafeFileHandle CreateFile(string path,uint access,uint share,IntPtr security,uint mode,uint flags,IntPtr tmp);
 [DllImport("kernel32.dll")]static extern bool GetFileInformationByHandle(Microsoft.Win32.SafeHandles.SafeFileHandle handle,out FileID info);
 static string Id(string path){
 try{using(var h=CreateFile(path,0,7,IntPtr.Zero,3,0x02000000,IntPtr.Zero)){
 FileID i;if(!h.IsInvalid&&GetFileInformationByHandle(h,out i)&&i.links==1&&(i.indexH!=0||i.indexL!=0))
 return i.vol+":"+i.indexH+":"+i.indexL+":"+i.c1+":"+i.c2;}}catch{}return null;}
 public void Watch(IEnumerable<string> dirs){
 var roots=new HashSet<string>(dirs.Where(p=>!String.IsNullOrEmpty(p)&&!p.StartsWith(@"\\")).Distinct(CI).Take(24),CI);
 lock(watched){
 if(closed)return;
 foreach(var p in watched.Keys.Where(p=>!roots.Contains(p)).ToArray()){watched[p].Dispose();watched.Remove(p);}
 foreach(var p in roots)if(!watched.ContainsKey(p)&&Directory.Exists(p)){
 FileSystemWatcher w=null;try{
 w=new FileSystemWatcher(p){NotifyFilter=NotifyFilters.FileName|NotifyFilters.DirectoryName};
 w.Deleted+=(s,e)=>dirty=true;
 w.Created+=(s,e)=>{if(arrivals.Count<2048)arrivals.Enqueue(e.FullPath);dirty=true;};
 w.Renamed+=(s,e)=>{if(arrivals.Count<2048)arrivals.Enqueue(e.FullPath);dirty=true;};
 w.Error+=(s,e)=>dirty=true;
 w.EnableRaisingEvents=true;watched[p]=w;
 }catch{if(w!=null)w.Dispose();}
 }}}
 public Dictionary<string,string> Move(string[] log){
 var result=new Dictionary<string,string>(CI);
 var from=new Dictionary<string,string>();
 foreach(var pair in ids)if(!File.Exists(pair.Key)&&!Directory.Exists(pair.Key)&&Directory.Exists(Path.GetDirectoryName(pair.Key))){from[pair.Value]=pair.Key;gone.Add(pair.Key);}
 string dest;
 while(arrivals.TryDequeue(out dest)){
 if(from.Count==0)continue;
 string id=Id(dest),old;if(id!=null&&from.TryGetValue(id,out old)&&!CI.Equals(old,dest)){result[old]=dest;from.Remove(id);}}
 foreach(var pair in result){ids[pair.Value]=ids[pair.Key];ids.Remove(pair.Key);}
 for(int j=0;j<log.Length;j++)log[j]=Rewrite(log[j],result);
 return result;
 }
 public static string Rewrite(string line,Dictionary<string,string> moves){
 var a=line.Split('\t');string dest;
 if(a.Length>2&&moves.TryGetValue(a[2],out dest)){a[2]=dest;return String.Join("\t",a);}
 return line;}
 public void Remember(List<Asset92> items,string[] log){
 var known=new HashSet<string>(log.Select(z=>z.Split('\t')).Where(z=>z.Length>=3).Select(z=>z[2]),CI);
 foreach(var x in items)if(known.Contains(x.path)&&x.key!=null){
 gone.Remove(x.path);if(!ids.ContainsKey(x.path)){string id=Id(x.path);if(id!=null)ids[x.path]=id;}}
 items.RemoveAll(x=>x.key==null&&!x.folder&&gone.Contains(x.path));
 foreach(var p in ids.Keys.Where(p=>!known.Contains(p)).ToArray()){ids.Remove(p);gone.Remove(p);}
 }
 public void Dispose(){lock(watched){closed=true;foreach(var w in watched.Values)w.Dispose();watched.Clear();}}
 }
}
partial class OKFile {
 static readonly object storage130=new object();
 static string CacheName130(string folder,int k){
 using(var h=System.Security.Cryptography.SHA256.Create())
 return Path.Combine(home,"cleanup130",BitConverter.ToString(h.ComputeHash(System.Text.Encoding.UTF8.GetBytes(folder.ToUpperInvariant()+"|"+k))).Replace("-","")+".bin");
 }
 sealed class History130{
 public List<Candidate> rows=new List<Candidate>();public int page,category;public string query="";public HashSet<string> selected=new HashSet<string>(CI);
 public static string Finger(Candidate row){return row.p+"\t"+row.size+"\t"+row.time.Ticks+"\t"+row.kind+"\t"+row.sha+"\t"+row.refPath;}
 public static void Commit(string file,Action<BinaryWriter> write){
 lock(storage130){
 Directory.CreateDirectory(Path.GetDirectoryName(file));var temp=file+".tmp";
 using(var writer=new BinaryWriter(File.Create(temp)))write(writer);
 if(File.Exists(file))File.Replace(temp,file,null);else File.Move(temp,file);
 }}
 public static void Store(string file,Candidate[] items){
 try{Commit(file,w=>{
 w.Write(1);w.Write(items.Length);
 foreach(var x in items){w.Write(x.p);w.Write(x.kind??"");w.Write(x.size);w.Write(x.empty);w.Write(x.keep);w.Write(x.browse);w.Write(x.doc);w.Write(x.dup76);w.Write(x.old76);w.Write(x.zip76);}});}
 catch(Exception ex){Log82("cache-save",ex);}
 }
 public static History130 Read(string file){
 var saved=new History130();
 try{lock(storage130){
 if(!File.Exists(file)||new FileInfo(file).Length>67108864)return saved;
 using(var r=new BinaryReader(File.OpenRead(file))){
 if(r.ReadInt32()!=1)return saved;
 int n=r.ReadInt32();if(n<0||n>500000)return saved;
 for(int j=0;j<n;j++)saved.rows.Add(new Candidate{p=r.ReadString(),kind=r.ReadString(),size=r.ReadInt64(),empty=r.ReadBoolean(),keep=r.ReadBoolean(),browse=r.ReadBoolean(),doc=r.ReadBoolean(),dup76=r.ReadBoolean(),old76=r.ReadBoolean(),zip76=r.ReadBoolean(),why="上次结果 · 正在重新核对"});
 }
 if(File.Exists(file+".view"))using(var r=new BinaryReader(File.OpenRead(file+".view"))){
 saved.category=r.ReadInt32();saved.page=r.ReadInt32();saved.query=r.ReadString();
 if(saved.category<0||saved.category>4||saved.page<0||saved.page>50000||saved.query.Length>2048)return new History130();
 int n=r.ReadInt32();if(n<0||n>500000)return new History130();for(int i=0;i<n;i++)saved.selected.Add(r.ReadString());
 }
 }}catch{return new History130();}
 return saved;
 }
 public void SaveView(string file){
 try{Commit(file+".view",w=>{w.Write(category);w.Write(page);w.Write(query);w.Write(selected.Count);foreach(var id in selected)w.Write(id);});}
 catch(Exception ex){Log82("view-save",ex);}
 }
 }
 volatile bool delayed130;
}
