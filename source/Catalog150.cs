using System;
using System.IO;
using System.Linq;
using System.Threading;
using System.Collections.Generic;
partial class OKFile {
 struct Entry150 {
 public string name;
 public long size;
 public DateTime date,created;
 public Entry150(FileInfo file){name=file.Name;size=file.Length;date=file.LastWriteTimeUtc;created=file.CreationTimeUtc;}
 }
 sealed class Bucket150 {
 public string dir;
 public Entry150[] entries;
 public Bucket150(string path,List<Entry150> items){dir=path;entries=items.ToArray();}
 }
 sealed class Catalog150 {
 readonly Dictionary<string,Bucket150> buckets=new Dictionary<string,Bucket150>(CI);
 readonly string cache=Path.Combine(home,"search150.bin");
 public int count;
 public Bucket150[] Snapshot(){return buckets.Values.ToArray();}
 public void Drop(string dir){Bucket150 old;if(buckets.TryGetValue(dir,out old)){count-=old.entries.Length;buckets.Remove(dir);}}
 public void Put(Bucket150 bucket){Drop(bucket.dir);count+=bucket.entries.Length;buckets[bucket.dir]=bucket;}
 public void Prune(Dictionary<string,long> stamps){
 foreach(var path in buckets.Keys.Where(p=>!stamps.ContainsKey(p)).ToArray())Drop(path);
 }
 public void Save(Dictionary<string,long> stamps,CancellationToken ct){
 History130.Commit(cache,w=>{
 w.Write(151);w.Write(buckets.Count);
 foreach(var bucket in buckets.Values){
 ct.ThrowIfCancellationRequested();
 long stamp;stamps.TryGetValue(bucket.dir,out stamp);
 w.Write(bucket.dir);w.Write(stamp);w.Write(bucket.entries.Length);
 foreach(var x in bucket.entries){w.Write(x.name);w.Write(x.size);w.Write(x.date.Ticks);w.Write(x.created.Ticks);}
 }
 });
 }
 public void Restore(Dictionary<string,long> stamps,string[] roots,CancellationToken ct){
 if(!File.Exists(cache))return;
 try{
 using(var r=new BinaryReader(File.OpenRead(cache))){
 if(r.ReadInt32()!=151)return;
 int dirs=r.ReadInt32();
 for(int j=0;j<dirs;j++){
 ct.ThrowIfCancellationRequested();
 var path=r.ReadString();long tick=r.ReadInt64();int n=r.ReadInt32();
 bool use=roots.Any(root=>CI.Equals(root,path)||Within144(path,root))&&!Excluded144(path);
 var items=new List<Entry150>();
 for(int i=0;i<n;i++){
 var name=r.ReadString();long size=r.ReadInt64();var time=new DateTime(r.ReadInt64(),DateTimeKind.Utc);
 var birth=new DateTime(r.ReadInt64(),DateTimeKind.Utc);if(use&&Path.GetFileName(name)==name)items.Add(new Entry150{name=name,size=size,date=time,created=birth});
 }
 if(use){stamps[path]=tick;Put(new Bucket150(path,items));}
 }
 }
 }catch(OperationCanceledException){throw;}catch(Exception){buckets.Clear();count=0;stamps.Clear();}
 }
 public void Update(string[] batch,Dictionary<string,long> stamps,CancellationToken ct){
 Prune(stamps);
 foreach(var group in batch.GroupBy(p=>Path.GetDirectoryName(p),CI)){
 ct.ThrowIfCancellationRequested();
 Bucket150 original;
 if(group.Key==null||!buckets.TryGetValue(group.Key,out original))continue;
 var changed=new HashSet<string>(group.Select(Path.GetFileName),CI);
 var next=original.entries.Where(e=>!changed.Contains(e.name)).ToList();
 foreach(var p in group){
 try{
 var f=new FileInfo(p);
 if(f.Exists&&!Hidden144(f.Attributes)&&!Ignore144(f.Name)&&!Excluded144(p))next.Add(new Entry150(f));
 }catch(IOException){}catch(UnauthorizedAccessException){}
 }
 Put(new Bucket150(group.Key,next));
 }
 }
 }
 static Search150.Row PathRow150(string p,string name,DateTime date,long bytes,bool dir,Dictionary<string,string> labels){
 string tag=null;if(labels!=null)labels.TryGetValue(p,out tag);
 return new Search150.Row(p,name,date,bytes,tag,dir?"文件夹":Kind144(p),"",dir);
 }
 static IEnumerable<Search150.Row> CatalogRows150(Bucket150[] snapshot,Dictionary<string,string> labels,CancellationToken ct){
 foreach(var b in snapshot){
 ct.ThrowIfCancellationRequested();
 if(!CI.Equals(b.dir,Path.GetPathRoot(b.dir)))yield return PathRow150(b.dir,Path.GetFileName(b.dir),DateTime.MinValue,0,true,labels);
 foreach(var e in b.entries){
 ct.ThrowIfCancellationRequested();
 var row=PathRow150(Path.Combine(b.dir,e.name),e.name,e.date.ToLocalTime(),e.size,false,labels);row.createdAt=e.created.ToLocalTime();yield return row;
 }
 }
 }
 static IEnumerable<Search150.Row> Walk150(IEnumerable<string> paths,Dictionary<string,string> labels,CancellationToken token,Action skipped){
 var todo=new Queue<string>(paths);var seen=new HashSet<string>(CI);
 while(todo.Count>0){
 token.ThrowIfCancellationRequested();
 var path=todo.Dequeue();if(!seen.Add(path))continue;
 IEnumerator<FileSystemInfo> iter=null;
 try{var dir=new DirectoryInfo(path);if((dir.Attributes&FileAttributes.ReparsePoint)!=0)continue;iter=dir.EnumerateFileSystemInfos().GetEnumerator();}
 catch(IOException){skipped();continue;}catch(UnauthorizedAccessException){skipped();continue;}catch(System.Security.SecurityException){skipped();continue;}
 using(iter)while(true){
 token.ThrowIfCancellationRequested();
 Search150.Row row;
 try{
 if(!iter.MoveNext())break;
 var f=iter.Current;
 if((f.Attributes&(FileAttributes.Offline|FileAttributes.ReparsePoint|(FileAttributes)0x440000))!=0||CI.Equals(f.FullName,home))continue;
 var file=f as FileInfo;
 if(file==null)todo.Enqueue(f.FullName);
 row=PathRow150(f.FullName,f.Name,f.LastWriteTime,file==null?0:file.Length,file==null,labels);row.createdAt=f.CreationTime;
 }catch(IOException){skipped();break;}catch(UnauthorizedAccessException){skipped();break;}catch(System.Security.SecurityException){skipped();break;}
 yield return row;
 }
 }
 }
 static string[] Find150(IEnumerable<Search150.Row> rows,Search150 query,CancellationToken ct){
 return query.Rank(rows,r=>r).Select(r=>{ct.ThrowIfCancellationRequested();return r.path;}).ToArray();
 }
}
