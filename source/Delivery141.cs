using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Windows.Forms;
using System.Threading;
partial class OKFile {
 // Classify by configured roots and paths before touching any data stream.
 string[] WeComRoots142(){
 return Read6("wx90").Concat(Read6("downloadOrigins713").Where(s=>s.EndsWith("\t企业微信")).Select(s=>s.Split('\t')[0])).Where(s=>!String.IsNullOrWhiteSpace(s)).Distinct(CI).ToArray();
 }
 static bool WeCom142(string path,string[] roots){
 return System.Text.RegularExpressions.Regex.IsMatch(path,@"(?i)(?:^|[\\/])(?:wxwork|wecom|filerecv|企业微信)[\\/]")||
 roots.Any(root=>Under(path.Replace('/','\\'),root.Replace('/','\\')));
 }
 static bool Resident142(FileAttributes attr,long length){
 // Recall on open, pinned-offline data, recall on data access, sparse and linked files.
 const FileAttributes flags=(FileAttributes)(0x40000|0x400000|0x100000);
 return length>0&&(attr&(flags|FileAttributes.Offline|FileAttributes.SparseFile|FileAttributes.ReparsePoint|FileAttributes.Directory|FileAttributes.System|FileAttributes.Hidden|FileAttributes.Temporary))==0;
 }
 static bool Stable142(string path,string stamp){
 var f=new FileInfo(path);
 return f.Exists&&Resident142(f.Attributes,f.Length)&&stamp==f.Length+"-"+f.LastWriteTimeUtc.Ticks;
 }
 static string AlertSource141(string path,IEnumerable<string> origins){
 foreach(var r in origins.Select(x=>x.Split('\t')).Where(x=>x.Length==2).OrderByDescending(x=>x[0].Length))
 if(Under(path,r[0]))return r[1];
 return WeCom142(path,new string[0])?"企业微信":Source713(path,Origin6(path));
 }
 static bool Alert141(string path,string source,IEnumerable<string> rules){
 string name=Path.GetFileName(path),ext=Path.GetExtension(name).TrimStart('.');
 if(IgnoreDownloadName140(name))return false;
 var white=new Dictionary<string,bool>();
 foreach(var line in rules){
 var a=line.Split('|').Select(x=>x.Trim()).ToArray();
 if(a.Length!=3||a[0]!="*"&&a[0]!=source)continue;
 if(a[1]=="名称"&&CI.Equals(name,a[2])||a[1]=="目录"&&Under(path,a[2]))return false;
 bool match=a[2].Split(',','，',';').Any(x=>CI.Equals(x.Trim().TrimStart('.'),ext));
 if(a[1]=="后缀"&&match)return false;
 if(a[1]=="仅限")white[a[0]]=match||white.ContainsKey(a[0])&&white[a[0]];
 }
 return white.Values.All(x=>x);
 }
 bool Allow141(string path){
 var rules=Read6("alerts141");
 return Alert141(path,rules.Count==0?"":WeCom142(path,WeComRoots142())?"企业微信":AlertSource141(path,Read6("downloadOrigins713")),rules);
 }
 void SetAlerts141(string[] rules){
 if(rules.Length>500)throw new IOException("最多 500 条规则");
 foreach(var line in rules){
 var a=line.Split('|').Select(x=>x.Trim()).ToArray();
 if(a.Length!=3||!new[]{"*","微信","企业微信","浏览器","其他"}.Contains(a[0])||
 !new[]{"名称","目录","后缀","仅限"}.Contains(a[1])||a[2]==""||
 a[1]=="目录"&&(!Path.IsPathRooted(a[2])||!CI.Equals(Path.GetFullPath(a[2]).TrimEnd('\\'),a[2].TrimEnd('\\')))||
 (a[1]=="后缀"||a[1]=="仅限")&&a[2].Split(',','，',';').Any(x=>x.Trim().TrimStart('.')==""||x.Contains("*")))
 throw new IOException("请核对规则 "+line);
 }
 Save713(Local("alerts141"),rules);
 if(prompt122!=null){
 pending122.RemoveAll(p=>!Allow141(p));unique122.RemoveWhere(p=>!pending122.Contains(p,CI));
 if(pending122.Count==0)prompt122.Close();else refresh122();
 }
 }
 void Mute141(IEnumerable<string> paths){
 SetAlerts141(Read6("alerts141").Concat(paths.Select(x=>"*|名称|"+Path.GetFileName(x))).Distinct(CI).ToArray());
 }
 void FilterEditor141(){
 var f=Window6("下载提醒过滤",720,430);
 var hint=new Label{Dock=DockStyle.Top,Height=Px(115),Text="每行填写 来源 | 类型 | 值      来源可用 *、企业微信、微信、浏览器、其他\r\n*|名称|desktop.ini     企业微信|后缀|log,db     浏览器|仅限|wav,zip\r\n*|目录|D:\\Cache   包含子目录。名称精确匹配。同来源仅限取并集，再与全局取交集。\r\n只过滤提醒，仍保留下载记录和自动解压。清空后保存可恢复默认。"};
 var edit=new TextBox{Dock=DockStyle.Fill,Multiline=true,WordWrap=false,ScrollBars=ScrollBars.Both,Text=String.Join("\r\n",Read6("alerts141"))};
 var bar=new FlowLayoutPanel{Dock=DockStyle.Bottom,Height=Px(50)};
 f.Controls.AddRange(new Control[]{edit,hint,bar});
 B6(bar,"忽略目录",()=>{var p=Pick140(f,"不再提醒该目录及子目录");if(p!=null)edit.AppendText("\r\n*|目录|"+p);});
 B6(bar,"保存",()=>{SetAlerts141(Lines140(edit.Text));f.Close();});f.ShowDialog(this);f.Dispose();
 }
 // Presets are starting points for review, never normalization targets.
 static readonly int[][] Defaults141={null,new[]{-26,-16,-1,200,500,-55},new[]{-40,-10,0,100,1000,-50},new[]{-24,-10,-1,500,2000,-55},new[]{-26,-14,-1,500,1500,-55}};
 int[] Limits141(int index){
 if(index<=0)return null;
 var lines=Read6("limits141-"+index);
 return lines.Count==6?lines.Select(int.Parse).ToArray():Defaults141[index];
 }
 void EditLimits141(int index,string title){
 if(index<=0){MessageBox.Show("请先选择语音、音效、音乐或 CG");return;}
 var f=Window6(title+" · 质检阈值",430,405);
 var values=Limits141(index);
 string[] labels={"最低 LUFS-I","最高 LUFS-I","最高 dBTP（估算）","头静音上限 ms","尾静音上限 ms","低电平段上限 dBFS（估算）"};
 var boxes=new List<NumericUpDown>();
 for(int i=0;i<6;i++){
 bool time=i==3||i==4;
 var box=new NumericUpDown{Minimum=time?0:-120,Maximum=time?60000:12,Value=values[i],Top=Px(12+i*44),Left=Px(285),Width=Px(95)};
 boxes.Add(box);f.Controls.Add(box);f.Controls.Add(new Label{Text=labels[i],Left=Px(12),Top=box.Top,AutoSize=true});
 }
 var bar=new FlowLayoutPanel{Dock=DockStyle.Bottom,Height=Px(60)};f.Controls.Add(bar);
 B6(bar,"恢复预设",()=>{for(int i=0;i<6;i++)boxes[i].Value=Defaults141[index][i];});
 B6(bar,"保存",()=>{if(boxes[0].Value>boxes[1].Value)throw new IOException("响度下限高于上限");Save713(Local("limits141-"+index),boxes.Select(b=>b.Value.ToString()));f.Close();});
 f.ShowDialog(this);f.Dispose();
 }
 class Weight141{
 double b0,b1,b2,a1,a2,z1,z2;
 public Weight141(int rate,bool shelf){
 double k=Math.Tan(Math.PI*(shelf?1681.974450955533:38.13547087602444)/rate);
 double q=k/(shelf?.7071752369554196:.5003270373238773),d=1+q+k*k;
 a1=2*(k*k-1)/d;a2=(1-q+k*k)/d;
 double h=Math.Pow(10,3.999843853973347/20),m=Math.Pow(h,.4996667741545416);
 b0=shelf?(h+m*q+k*k)/d:1;b1=shelf?2*(k*k-h)/d:-2;b2=shelf?(h-m*q+k*k)/d:1;
 }
 public double Run(double x){double y=x*b0+z1;z1=x*b1-y*a1+z2;z2=x*b2-y*a2;return y;}
 }
 static double[][] Phases141(){
 var result=new double[3][];
 for(int i=0;i<3;i++){
 var taps=result[i]=new double[24];
 for(int j=0;j<24;j++){
 double t=Math.PI*(j-11-(i+1)*.25);
 taps[j]=Math.Sin(t)/t*(.42+.5*Math.Cos(t/12)+.08*Math.Cos(t/6));
 }
 double sum=taps.Sum();for(int j=0;j<24;j++)taps[j]/=sum;
 }
 return result;
 }
 static readonly double[][] fir141=Phases141();
 class Meter141{
 Weight141 shelf,hp;
 double[] ring=new double[48];
 int pos;
 public double peak;
 public Meter141(int rate){shelf=new Weight141(rate,true);hp=new Weight141(rate,false);}
 public double Sample(double x){
 if(--pos<0)pos=23;
 ring[pos]=ring[pos+24]=x;peak=Math.Max(peak,Math.Abs(x));
 foreach(var taps in fir141){
 double sum=0;for(int j=0;j<24;j++)sum+=ring[pos+j]*taps[j];peak=Math.Max(peak,Math.Abs(sum));
 }
 var y=hp.Run(shelf.Run(x));return y*y;
 }
 }
 static double Decode141(BinaryReader f,int code,int depth){
 if(code==3){double v=depth==32?f.ReadSingle():f.ReadDouble();if(double.IsNaN(v)||double.IsInfinity(v))throw new InvalidDataException("非法浮点采样");return v;}
 if(depth==8)return (f.ReadByte()-128)/128.0;
 if(depth==16)return f.ReadInt16()/32768.0;
 if(depth==24)return (f.ReadByte()+(f.ReadInt16()<<8))/8388608.0;
 return f.ReadInt32()/2147483648.0;
 }
 static string Measure141(BinaryReader f,long frames,int rate,int ch,int code,int depth,int mask,int[] limits,CancellationToken ct,ref bool pass){
 if(rate<8000||rate>384000||ch>8||(code==3?depth!=32&&depth!=64:depth!=8&&depth!=16&&depth!=24&&depth!=32))
 throw new InvalidDataException("质检不支持该采样格式");
 var meters=Enumerable.Range(0,ch).Select(i=>new Meter141(rate)).ToArray();
 var weights=Enumerable.Range(0,11).Where(i=>(mask&(1<<i))!=0).Select(i=>i==3?0.0:i==4||i==5||i>=8?1.41:1).ToArray();
 if(mask==0&&ch<=2)weights=Enumerable.Repeat(1.0,ch).ToArray();
 if(weights.Length!=ch)throw new InvalidDataException("多声道布局未知，请人工检查");
 var blocks=new List<double>();var quiet=new List<double>();var window=new Queue<double>();
 long first=-1,last=-1,start=0,clips=0;int step=1;double energy=0,raw=0;
 double rail=code==3?1:1-Math.Pow(2,1-depth);
 for(long i=0;i<frames;i++){
 if((i&4095)==0)ct.ThrowIfCancellationRequested();
 bool clip=false;
 for(int c=0;c<ch;c++){
 double x=Decode141(f,code,depth);
 if(x>=rail||x<=-1)clip=true;
 if(Math.Abs(x)>.001){if(first<0)first=i;last=i;}
 energy+=meters[c].Sample(x)*weights[c];raw+=x*x;
 }
 if(clip)clips++;
 if((i+1)*20>=(long)step*rate){
 double n=i+1-start;
 quiet.Add(raw/(n*ch));window.Enqueue(energy/n);
 if(window.Count==8){if(step%2==0){double b=window.Average();if(b>Math.Pow(10,(-70+.691)/10))blocks.Add(b);}window.Dequeue();}
 energy=raw=0;start=i+1;step++;
 }
 }
 foreach(var meter in meters)for(int i=0;i<24;i++)meter.Sample(0);
 double peak=20*Math.Log10(meters.Max(m=>m.peak));
 double loud=double.NaN;
 if(blocks.Count>0){double gate=blocks.Average()/10;loud=-.691+10*Math.Log10(blocks.Where(b=>b>=gate).Average());}
 double lead=(first<0?frames:first)*1000.0/rate,tail=(last<0?frames:frames-last-1)*1000.0/rate;
 // Only report a low-level estimate when the clip has clear quiet sections.
 quiet.Sort();double noise=double.NaN;
 if(quiet.Count>=10&&quiet[quiet.Count/10]>0&&quiet[quiet.Count/10]<quiet.Last()*.01)
 noise=10*Math.Log10(quiet[quiet.Count/10]);
 var warnings=new List<string>();
 if(first<0)warnings.Add("全程低于静音阈值");
 if(loud<limits[0]||loud>limits[1])warnings.Add("响度");
 if(peak>limits[2])warnings.Add("真峰值");
 if(clips>0)warnings.Add("疑似削波");
 if(lead>limits[3])warnings.Add("头静音");
 if(tail>limits[4])warnings.Add("尾静音");
 if(noise>limits[5])warnings.Add("底噪");
 if(warnings.Count!=0||double.IsNaN(loud))pass=false;
 return (warnings.Count>0?String.Join("/",warnings)+" · ":"")+"LUFS-I "+(double.IsNaN(loud)?"不可测":loud.ToString("F1"))+" · 估算 dBTP "+(double.IsNegativeInfinity(peak)?"−∞":peak.ToString("F1"))+" · 满幅 "+clips+" 帧 · 头/尾 "+lead.ToString("F0")+"/"+tail.ToString("F0")+" ms · 底噪估算 "+(double.IsNaN(noise)?"无可靠样本":noise.ToString("F1")+" dBFS");
 }
}
