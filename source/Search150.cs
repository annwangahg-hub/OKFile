using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
partial class OKFile {
 static class Phonetic150 {
 static readonly string[] table=Read();
 static string[] Read(){
 var entries=new string[0x5200];
 using(var stream=typeof(OKFile).Assembly.GetManifestResourceStream("OKFile.Pinyin150")){
 if(stream!=null)using(var reader=new StreamReader(stream)){
 var shared=new Dictionary<string,string>();
 for(int i=0;i<entries.Length;i++){
 string v=reader.ReadLine();if(v==null)break;
 if(!shared.ContainsKey(v))shared[v]=v;
 entries[i]=shared[v];
 }}}
 return entries;
 }
 public static string Fold(string text){
 var s=new StringBuilder(text.Length);
 foreach(char c in text)if(!Char.IsWhiteSpace(c)&&"_-—.·()（）[]【】".IndexOf(c)<0)s.Append(Char.ToLowerInvariant(c));
 return s.ToString();
 }
 public static string Spell(string text,bool initials){
 var b=new StringBuilder();
 foreach(char c in text){
 var py=c>=0x4e00&&c<=0x9fff?table[c-0x4e00]:null;
 if(String.IsNullOrEmpty(py))b.Append(c);
 else if(initials)b.Append(py[0]);else b.Append(py);
 }
 return b.ToString();
 }
 }
 sealed class Search150 {
 public class Row {
 public string path,name,tag,kind,source,fold,py,abbr;
 public long size;
 public DateTime when,createdAt;
 public bool folder;
 public Row(string p,string n,DateTime date,long bytes,string labels,string type,string src,bool dir){
 path=p;name=n;when=date;size=bytes;tag=labels??"";kind=type??"";source=src??"";folder=dir;
 }
 public int Text(string word,string norm,bool roman,bool nameOnly,string prefix,string number,bool allowPath){
 if(number!=null){
 int pos=name.IndexOf(number,StringComparison.Ordinal);
 while(pos>=0&&((pos>0&&Char.IsDigit(name[pos-1]))||(pos+number.Length<name.Length&&Char.IsDigit(name[pos+number.Length]))))
 pos=name.IndexOf(number,pos+1,StringComparison.Ordinal);
 if(pos<0)return -1;
 if(prefix!=""&&Phonetic150.Fold(name.Substring(0,pos)).Contains(prefix))return 760;
 }
 if(CI.Equals(name,word)||CI.Equals(Path.GetFileNameWithoutExtension(name),word))return folder?850:1000;
 if(name.StartsWith(word,StringComparison.OrdinalIgnoreCase))return 780;
 if(Contains(name,word))return 690;
 if(norm.Length>0){
 if(fold==null)fold=Phonetic150.Fold(Path.GetFileNameWithoutExtension(name));
 if(fold==norm)return 920;
 if(fold.Contains(norm))return 640;
 // A character name and action can be separated by a category in a cue ID.
 if(norm.Length>=4&&norm.Length<=32&&norm[0]>=0x4e00&&norm[0]<=0x9fff&&fold.IndexOf(norm[0])>=0){
 for(int cut=2;cut<=norm.Length-2;cut++){
 int at=fold.IndexOf(norm.Substring(0,cut),StringComparison.Ordinal);
 if(at>=0&&fold.IndexOf(norm.Substring(cut),at+cut,StringComparison.Ordinal)>=0)return 580;
 }
 }
 if(roman&&fold.Any(c=>c>=0x4e00&&c<=0x9fff)){
 if(py==null)py=Phonetic150.Spell(fold,false);
 if(py.Contains(norm))return 540;
 if(abbr==null)abbr=Phonetic150.Spell(fold,true);
 if(abbr.Contains(norm))return 490;
 }
 }
 if(nameOnly)return -1;
 if(Contains(tag,word))return 300;
 if(Contains(kind,word)||Contains(source,word))return 240;
 return allowPath&&Contains(path,word)?120:-1;
 }
 }
 readonly List<Func<Row,int>> terms=new List<Func<Row,int>>();
 readonly Dictionary<string,DateTime> requests=new Dictionary<string,DateTime>(CI),used=new Dictionary<string,DateTime>(CI),download=new Dictionary<string,DateTime>(CI);
 readonly HashSet<string> wx=new HashSet<string>(CI);
 readonly string[] wecom;
 DateTime from=DateTime.MinValue,until=DateTime.MaxValue;
 bool created,modified,received,opened,enterprise,onlyOpen;
 public bool latest;
 public bool active;
 public bool needsSize;
 public DateTime Recent(string p){DateTime dt;return used.TryGetValue(p,out dt)?dt:DateTime.MinValue;}
 static IEnumerable<string> History(string file){
 try{return File.ReadAllLines(Path.Combine(home,file+".txt")).Take(500).ToArray();}catch(IOException){return new string[0];}catch(UnauthorizedAccessException){return new string[0];}
 }
 public Search150(string raw){
 raw=raw.Trim();active=raw.Length>0;
 if(!active)return;
 var now=DateTime.Now;var today=now.Date;
 foreach(var l in History("usage140")){
 var a=l.Split('\t');DateTime at;
 if(a.Length<3||!DateTime.TryParse(a[0],out at))continue;
 if(!used.ContainsKey(a[2]))used[a[2]]=at;
 if(a[1]=="请求打开"&&!requests.ContainsKey(a[2]))requests[a[2]]=at;
 }
 if(raw.IndexOfAny(new[]{'*','?','"'})<0&&!Regex.IsMatch(raw,@"\.[a-zA-Z0-9]+$")&&!Regex.IsMatch(raw,@"(?i)(?:^|\s)-?(?:name|tag|path|ext|size):")){
 var time=Regex.Match(raw,@"最近([一\d]+)\s*(分钟|小时|天)|今天|昨天|上周|本周|最近");
 if(time.Success){
 var v=time.Value;int count;
 if(v=="上周"||v=="本周"){
 var monday=today.AddDays(-((int)today.DayOfWeek+6)%7);
 from=v=="上周"?monday.AddDays(-7):monday;until=v=="上周"?monday:monday.AddDays(7);
 }else if(v=="昨天"){from=today.AddDays(-1);until=today;}
 else if(v=="今天")from=today;
 else if(v=="最近")from=now.AddDays(-30);
 else{
 if(!int.TryParse(time.Groups[1].Value.Replace("一","1"),out count))count=1;
 count=Math.Min(count,36500);
 from=now.AddMinutes(-count*(time.Groups[2].Value=="天"?1440:time.Groups[2].Value=="小时"?60:1));
 }
 raw=raw.Remove(time.Index,time.Length);
 }
 if(time.Success||Regex.IsMatch(raw,"最新版本|最新版|收到的|下载的|生成的|新增的|修改的|导出的|打开过|使用过|企业微信|企微")){
 onlyOpen=raw.Contains("打开过");
 created=Regex.IsMatch(raw,"生成|新增|新建|导出|另存为");
 modified=raw.Contains("修改");received=raw.Contains("下载")||raw.Contains("收到");
 opened=raw.Contains("打开过")||raw.Contains("使用过");enterprise=raw.Contains("企微")||raw.Contains("企业微信");
 latest=raw.Contains("最新版本")||raw.Contains("最新版");
 raw=Regex.Replace(raw,@"(最新版本|最新版|生成|新增|新建|导出|另存为|修改|下载|收到|打开过|使用过|企微|企业微信)的?"," ");
 }
 raw=Regex.Replace(raw,@"(?i)(大于|小于|超过)\s*(\d+(?:\.\d+)?)\s*([kmgt]b?|b)的?",m=>" size:"+(m.Groups[1].Value=="小于"?"<":">")+m.Groups[2].Value+m.Groups[3].Value+" ");
 raw=Regex.Replace(raw,@"(?i)(REAPER\s*工程|HTML|Excel|WAV|视频|图片|压缩包|文档|音频|语音|文件)\s*$",m=>{
 string k=m.Value.Trim().ToLowerInvariant();
 if(k=="文件")return time.Success?" ":m.Value;
 if(k=="excel")return " ext:xls;xlsx;xlsm ";
 if(k=="wav")return " ext:wav ";
 if(k=="语音"&&!time.Success&&!latest&&!enterprise&&!received)return m.Value;
 string type=k=="语音"?"音频":k.StartsWith("reaper")?"REAPER":k=="html"?"HTML":k;
 terms.Add(r=>!r.folder&&CI.Equals(Kind144(r.path),type)?0:-1);
 return " ";
 });
 }
 if(enterprise)wecom=History("wx90").Concat(History("downloadOrigins713").Where(l=>l.EndsWith("\t企业微信")).Select(l=>l.Split('\t')[0])).ToArray();
 if(received||enterprise)foreach(var line in History("downloads6")){
 var a=line.Split('\t');DateTime dt;
 if(a.Length<3||!DateTime.TryParse(a[0],out dt))continue;
 if(!download.ContainsKey(a[2]))download[a[2]]=dt;
 if(line.Contains("企微")||line.Contains("企业微信"))wx.Add(a[2]);
 }
 foreach(Match m in Regex.Matches(raw,@"(?:[^\s""]+|""[^""]*"")+"))Parse(m.Value.Replace("\"",""));
 }
 void Parse(string s){
 bool neg=s.StartsWith("-")&&s.Length>1;if(neg)s=s.Substring(1);
 Func<Row,int> term;
 var size=Regex.Match(s,@"^size:([<>]=?)(\d+(?:\.\d+)?)([kmgt]b?|b)?$",RegexOptions.IgnoreCase);
 if(size.Success){
 needsSize=true;string unit=size.Groups[3].Value.ToLowerInvariant(),op=size.Groups[1].Value;
 double value;
 if(!double.TryParse(size.Groups[2].Value,System.Globalization.NumberStyles.AllowDecimalPoint,System.Globalization.CultureInfo.InvariantCulture,out value))value=double.MaxValue;
 value*=Math.Pow(1024,unit==""?0:"bkmgt".IndexOf(unit[0]));
 term=r=>!r.folder&&(op==">"?r.size>value:op=="<"?r.size<value:op==">="?r.size>=value:r.size<=value)?0:-1;
 }else if(s.StartsWith("ext:",StringComparison.OrdinalIgnoreCase)){
 var exts=new HashSet<string>(s.Substring(4).Replace(".","").Split(';',',','|'),CI);
 term=r=>!r.folder&&exts.Contains(Path.GetExtension(r.name).TrimStart('.'))?0:-1;
 }else if(s.StartsWith("path:",StringComparison.OrdinalIgnoreCase))term=r=>Contains(r.path,s.Substring(5))?0:-1;
 else if(s.StartsWith("tag:",StringComparison.OrdinalIgnoreCase))term=r=>Contains(r.tag,s.Substring(4))?0:-1;
 else if(s.IndexOfAny(new[]{'*','?'})>=0){
 if(s.StartsWith("name:",StringComparison.OrdinalIgnoreCase))s=s.Substring(5);
 var re=new Regex("^"+Regex.Escape(s).Replace("\\*",".*").Replace("\\?",".")+"$",RegexOptions.IgnoreCase,TimeSpan.FromMilliseconds(50));
 term=r=>re.IsMatch(r.name)?0:-1;
 }else{
 bool nameOnly=s.StartsWith("name:",StringComparison.OrdinalIgnoreCase);
 if(nameOnly)s=s.Substring(5);
 var norm=Phonetic150.Fold(s);
 bool roman=norm.Length>=2&&norm.All(c=>c>='a'&&c<='z'||Char.IsDigit(c));
 var id=Regex.Match(norm,@"^([\u4e00-\u9fff]*)(\d{2,})$");
 var prefix=id.Groups[1].Value;var number=id.Success?id.Groups[2].Value:null;
 bool pathText=s.Contains("/")||s.Contains(@"\");
 // Single names match the item itself. Multi-term queries can combine folder and filename.
 term=r=>r.Text(s,norm,roman,nameOnly,prefix,number,pathText||terms.Count>1);
 }
 if(neg)terms.Add(r=>term(r)<0?0:-1);else terms.Add(term);
 }
 public int Score(Row r){
 if(needsSize&&r.size<0){try{r.size=new FileInfo(r.path).Length;}catch(IOException){return -1;}catch(UnauthorizedAccessException){return -1;}}
 int sum=0;foreach(var test in terms){int n=test(r);if(n<0)return -1;sum+=n;}
 if(latest&&!r.folder){try{var current=new FileInfo(r.path);if(current.Exists)r.when=current.LastWriteTime;}catch(IOException){}catch(UnauthorizedAccessException){}}
 if(enterprise&&r.source!="企业微信"&&!wx.Contains(r.path)&&!WeCom142(r.path,wecom))return -1;
 var time=r.when;
 if(received&&!download.TryGetValue(r.path,out time))return -1;
 if(opened&&!(onlyOpen?requests:used).TryGetValue(r.path,out time))return -1;
 if(created&&r.createdAt!=default(DateTime))time=r.createdAt;
 else if(created||modified){
 try{var f=new FileInfo(r.path);if(!f.Exists)return -1;time=created?f.CreationTime:f.LastWriteTime;}catch(IOException){return -1;}catch(UnauthorizedAccessException){return -1;}
 }
 return time>=from&&time<until?sum:-1;
 }
 public int ItemScore(Item i){return Score(new Row(i.path,i.name,i.date,i.size,Labels(i),i.kind,"",false));}
 public IEnumerable<T> Rank<T>(IEnumerable<T> input,Func<T,Row> make,bool preserve=false){
 var hits=input.Select(value=>new{value,row=make(value)}).Select(pair=>new{pair.value,pair.row,score=Score(pair.row)}).Where(x=>x.score>=0);
 if(latest)hits=hits.GroupBy(x=>Path.Combine(Path.GetDirectoryName(x.row.path)??"",Group140(x.row.path)),CI).Select(g=>g.OrderByDescending(x=>x.row.when).First());
 if(!preserve)hits=hits.OrderByDescending(x=>x.score).ThenByDescending(x=>Recent(x.row.path)).ThenByDescending(x=>x.row.when).ThenBy(x=>x.row.name,CI);
 return hits.Select(x=>x.value);
 }
 }
 static Search150.Row ItemRow150(Item i){return new Search150.Row(i.path,i.name,i.date,i.size,Labels(i),i.kind,"",false);}
}
