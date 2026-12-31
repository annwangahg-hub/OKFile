using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text;
using System.Xml;
using System.Xml.Linq;
using System.Text.RegularExpressions;
using System.Threading;
partial class OKFile {
 class Row90 {
 public string key,group,name,note,path,other,time;
 public Row90(string g,string n,string v,string p,string o="",string when=""){group=g;name=n;note=v;path=p;other=o;time=when;}
 public string[] Cells(){return new[]{group,name,note,time,path,other};}
 }
 static XDocument Xml90(ZipArchiveEntry e){
 if(e==null||e.Length>64000000)throw new IOException("工作表缺失或超过 64 MB");
 using(var input=e.Open())using(var xr=XmlReader.Create(input,new XmlReaderSettings{DtdProcessing=DtdProcessing.Prohibit,XmlResolver=null,MaxCharactersInDocument=64000000}))return XDocument.Load(xr);
 }
 static string Id90(string val){val=val.Trim();return val.EndsWith(".wav",StringComparison.OrdinalIgnoreCase)?val.Substring(0,val.Length-4):val;}
 static List<string> Sheet90(string path,string col,CancellationToken ct){
 var ids=new List<string>();col=col.Trim().ToUpperInvariant();
 if(!Regex.IsMatch(col,"^[A-Z]{1,3}$"))throw new IOException("ID 列请填写 A、B 等列字母");
 int index=0;foreach(char c in col)index=index*26+c-'A'+1;
 if(index>16384)throw new IOException("列号超出范围");
 if(path.EndsWith(".xlsx",StringComparison.OrdinalIgnoreCase)){
 using(var stream=File.OpenRead(path))using(var zip=new ZipArchive(stream,ZipArchiveMode.Read)){
 var book=Xml90(zip.GetEntry("xl/workbook.xml"));var sheet=book.Descendants().First(n=>n.Name.LocalName=="sheet");
 var rid=sheet.Attributes().First(a=>a.Name.LocalName=="id").Value;
 var rel=Xml90(zip.GetEntry("xl/_rels/workbook.xml.rels")).Root.Elements().First(n=>(string)n.Attribute("Id")==rid);
 var target=(string)rel.Attribute("Target");target=target.StartsWith("/")?target.Substring(1):"xl/"+target;
 var strings=zip.GetEntry("xl/sharedStrings.xml");var table=strings==null?new string[0]:Xml90(strings).Root.Elements().Select(n=>n.Value).ToArray();
 foreach(var cell in Xml90(zip.GetEntry(target)).Descendants().Where(n=>n.Name.LocalName=="c")){
 ct.ThrowIfCancellationRequested();string addr=(string)cell.Attribute("r")??"";
 if(addr.TrimEnd("0123456789".ToCharArray())!=col)continue;
 string type=(string)cell.Attribute("t");var value=cell.Elements().FirstOrDefault(n=>n.Name.LocalName=="v"||n.Name.LocalName=="is");
 if(value==null)continue;
 var raw=value.Value;if(type=="s")raw=table[int.Parse(raw)];if(type=="e")throw new IOException("ID 单元格错误 "+addr);ids.Add(Id90(raw));
 }}
 }else{
 using(var csv=new Microsoft.VisualBasic.FileIO.TextFieldParser(path,Encoding.UTF8,true)){
 csv.SetDelimiters(path.EndsWith(".tsv",StringComparison.OrdinalIgnoreCase)?"\t":",");
 while(!csv.EndOfData){ct.ThrowIfCancellationRequested();var line=csv.ReadFields();if(line!=null&&line.Length>=index)ids.Add(Id90(line[index-1]));}}
 }
 ids.RemoveAll(String.IsNullOrWhiteSpace);
 if(ids.Count>0&&Regex.IsMatch(ids[0],@"^(id|line[_ ]?id|voice[_ ]?id|台词ID|语音ID|文件名|filename|音频ID|编号)$",RegexOptions.IgnoreCase))ids.RemoveAt(0);
 if(ids.Count==0)throw new IOException("指定列没有有效 ID");return ids;
 }
 static IEnumerable<string> Waves90(string root,CancellationToken ct){
 var stack=new Stack<string>();stack.Push(root);
 while(stack.Count>0){ct.ThrowIfCancellationRequested();var dir=stack.Pop();
 foreach(var fi in new DirectoryInfo(dir).EnumerateFileSystemInfos()){
 ct.ThrowIfCancellationRequested();if((fi.Attributes&FileAttributes.ReparsePoint)!=0)continue;
 if(fi is DirectoryInfo)stack.Push(fi.FullName);else if(CI.Equals(fi.Extension,".wav"))yield return fi.FullName;
 }}
 }
 static string Wav90(string path,int hz,int bits,int channels,out bool pass,int[] limits,CancellationToken ct){
 pass=false;
 using(var f=new BinaryReader(File.OpenRead(path))){
 var s=f.BaseStream;if(f.ReadUInt32()!=0x46464952)throw new InvalidDataException("非标准 RIFF 或暂不支持");long end=8L+f.ReadUInt32();
 if(f.ReadUInt32()!=0x45564157||end>s.Length)throw new InvalidDataException("WAV 头错误或截断");
 int ch=0,rate=0,depth=0,align=0,code=0,mask=0;long data=0,offset=0;
 while(s.Position+8<=end){
 var tag=f.ReadUInt32();long size=f.ReadUInt32(),next=s.Position+size;
 if(next>end)throw new InvalidDataException("数据块截断");
 if(tag==0x20746d66&&size>=16){code=f.ReadUInt16();ch=f.ReadUInt16();rate=f.ReadInt32();f.ReadUInt32();align=f.ReadUInt16();depth=f.ReadUInt16();if(code==65534&&size>=40){s.Position+=4;mask=f.ReadInt32();code=f.ReadUInt16();}}
 if(tag==0x61746164){if(data!=0)throw new InvalidDataException("多个音频块");data=size;offset=s.Position;}s.Position=next+(size&1);
 }
 if(code!=1&&code!=3)throw new InvalidDataException("不支持的 WAV 编码");
 if(ch<1||rate<1||depth<1||align<1||align!=ch*((depth+7)/8)||data==0||data%align!=0)throw new InvalidDataException("无有效音频或帧长度异常");
 pass=(hz==0||hz==rate)&&(bits==0||bits==depth)&&(channels==0||channels==ch);
 string detail="";if(limits!=null){s.Position=offset;detail=(pass?"":"规格不符 · ")+Measure141(f,data/align,rate,ch,code,depth,mask,limits,ct,ref pass)+" · ";}
 return detail+rate+" Hz · "+depth+" bit · "+ch+" 声道 · "+(data/(double)align/rate).ToString("0.000")+" s";
 }}
 static string Hash90(string path,CancellationToken ct){
 var before=new FileInfo(path);var date=before.LastWriteTimeUtc;
 using(var f=File.OpenRead(path))using(var hash=System.Security.Cryptography.SHA256.Create()){
 var buf=new byte[131072];int n;while((n=f.Read(buf,0,buf.Length))>0){ct.ThrowIfCancellationRequested();hash.TransformBlock(buf,0,n,buf,0);}
 hash.TransformFinalBlock(buf,0,0);if(File.GetLastWriteTimeUtc(path)!=date)throw new IOException("文件有变化，请重新对比");return Convert.ToBase64String(hash.Hash);}
 }
 static List<Row90> Audio90(int mode,string root,string reference,string column,int hz,int bits,int ch,CancellationToken ct,int[] limits){
 var result=new List<Row90>();var files=Waves90(root,ct).ToList();
 if(mode==5){foreach(var p in files){ct.ThrowIfCancellationRequested();try{bool ok;var info=Wav90(p,hz,bits,ch,out ok,limits,ct);result.Add(new Row90(ok?(limits==null?"通过":"未见超限"):limits==null?"规格不符":"需复核",Path.GetFileName(p),info,p));}
 catch(OperationCanceledException){throw;}catch(Exception e){result.Add(new Row90("需检查",Path.GetFileName(p),e.Message,p));}}
 return result.OrderBy(x=>x.group=="通过").ToList();}
 if(mode==6){
 var expected=Sheet90(reference,column,ct).GroupBy(x=>x,CI).ToDictionary(g=>g.Key,g=>g.Count(),CI);
 var got=files.ToLookup(p=>Path.GetFileNameWithoutExtension(p),CI);
 foreach(var id in expected.Keys.Union(got.Select(g=>g.Key),CI)){
 ct.ThrowIfCancellationRequested();int count;expected.TryGetValue(id,out count);var matches=got[id].ToArray();
 var state=new List<string>();if(count>1)state.Add("表内重复");if(count==0)state.Add("多交");if(matches.Length==0)state.Add("缺录");if(matches.Length>1)state.Add("重复录音");
 foreach(var p in matches.DefaultIfEmpty(""))result.Add(new Row90(state.Count==0?"匹配":String.Join(" · ",state),id,"表内 "+count+" 条 · WAV "+matches.Length+" 个",p,reference));}
 return result.OrderBy(x=>x.group=="匹配").ToList();}
 Func<string,Dictionary<string,string>> map=dir=>Waves90(dir,ct).ToDictionary(p=>p.Substring(dir.TrimEnd('\\').Length+1),CI);
 var old=map(reference);var current=files.ToDictionary(p=>p.Substring(root.TrimEnd('\\').Length+1),CI);
 foreach(var rel in old.Keys.Union(current.Keys,CI)){
 ct.ThrowIfCancellationRequested();string a,b;old.TryGetValue(rel,out a);current.TryGetValue(rel,out b);
 try{var state=a==null?"新增":b==null?"缺少":Hash90(a,ct)==Hash90(b,ct)?"相同":"已替换";
 result.Add(new Row90(state,rel,"按相对路径与文件内容对比",b??"",a??""));}
 catch(IOException e){result.Add(new Row90("需检查",rel,e.Message,b??"",a??""));}}
 return result.OrderBy(x=>x.group=="相同").ToList();
 }
}
