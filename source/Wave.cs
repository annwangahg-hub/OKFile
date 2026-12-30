using System;
using System.IO;
using System.Drawing;
using System.Windows.Forms;
using System.Threading.Tasks;
using System.Linq;
using System.Globalization;
using Player6=System.Windows.Media.MediaPlayer;
partial class OKFile{
 class Peaks6{
 public int channels,rate,bits,bins;public bool floating;public double duration,peak,rms;
 public float[,] min,max;
 public static Peaks6 Read(string path){
 using(var r=new BinaryReader(new FileStream(path,FileMode.Open,FileAccess.Read,FileShare.Read,131072,FileOptions.SequentialScan))){
 var f=r.BaseStream;var a=new Peaks6();
 if(r.ReadUInt32()!=0x46464952)throw new InvalidDataException("仅支持 RIFF WAV");
 r.ReadUInt32();if(r.ReadUInt32()!=0x45564157)throw new InvalidDataException("无效 WAV");
 int type=0,step=0;long start=0,length=0;
 while(f.Position+8<=f.Length){
 uint id=r.ReadUInt32();long n=r.ReadUInt32(),end=f.Position+n;if(end>f.Length)throw new InvalidDataException("WAV 文件不完整");
 if(id==0x20746d66&&n>=16){type=r.ReadUInt16();a.channels=r.ReadUInt16();a.rate=r.ReadInt32();r.ReadUInt32();step=r.ReadUInt16();a.bits=r.ReadUInt16();
 if(type==65534&&n>=40){f.Position+=8;type=r.ReadUInt16();}}
 if(id==0x61746164){start=f.Position;length=n;}f.Position=end+(n&1);if(start>0&&type!=0)break;}
 a.floating=type==3;int bytes=a.bits/8;
 if(a.channels<1||a.channels>32||a.rate<1||length<step||step==0||bytes*a.channels!=step||a.bits%8!=0||!(type==1&&bytes>=1&&bytes<=4||type==3&&(bytes==4||bytes==8)))throw new InvalidDataException("支持 PCM 8/16/24/32 位及浮点 32/64 位 WAV");
 long frames=length/step;a.duration=frames/(double)a.rate;a.bins=(int)Math.Min(16384,frames);
 a.min=new float[a.channels,a.bins];a.max=new float[a.channels,a.bins];f.Position=start;
 byte[] buf=new byte[step*Math.Max(1,131072/step)];
 for(long index=0;index<frames;){
 int want=(int)Math.Min(buf.Length,(frames-index)*step),got=0;while(got<want){int n=f.Read(buf,got,want-got);if(n==0)throw new EndOfStreamException();got+=n;}
 for(int offset=0;offset<want;index++){
 int x=(int)(index*a.bins/frames);
 for(int ch=0;ch<a.channels;ch++,offset+=bytes){
 float v;if(type==3)v=bytes==4?BitConverter.ToSingle(buf,offset):(float)BitConverter.ToDouble(buf,offset);
 else if(bytes==1)v=(buf[offset]-128)/128f;
 else if(bytes==2)v=BitConverter.ToInt16(buf,offset)/32768f;
 else if(bytes==3)v=((buf[offset]<<8)|(buf[offset+1]<<16)|(buf[offset+2]<<24))/2147483648f;
 else v=BitConverter.ToInt32(buf,offset)/2147483648f;
 if(!float.IsNaN(v)&&!float.IsInfinity(v)){a.peak=Math.Max(a.peak,Math.Abs(v));a.rms+=(double)v*v;}
 if(v<a.min[ch,x])a.min[ch,x]=Math.Max(-1,v);if(v>a.max[ch,x])a.max[ch,x]=Math.Min(1,v);
 }}}
 a.rms=Math.Sqrt(a.rms/frames/a.channels);return a;}}
 }
 class Wave6:Panel{
 public Peaks6 peaks;public double pos;public int margin6=22;Bitmap cache;
 public Wave6(){DoubleBuffered=true;ResizeRedraw=true;BackColor=Color.FromArgb(140,140,140);Cursor=Cursors.Cross;}
 protected override void Dispose(bool disposing){if(disposing&&cache!=null)cache.Dispose();base.Dispose(disposing);}
 public double Ratio(int x){return Math.Min(1,Math.Max(0,(x-margin6)/(double)Math.Max(1,Width-margin6*2)));}
 protected override void OnPaint(PaintEventArgs e){
 if(peaks==null||Width<=margin6*2||Height<=4)return;
 var a=peaks;int w=Width-2*margin6;
 if(cache==null||cache.Size!=Size){
 if(cache!=null)cache.Dispose();cache=new Bitmap(Width,Height);
 using(var g=Graphics.FromImage(cache))using(var pen=new Pen(Color.FromArgb(16,16,16))){
 g.Clear(BackColor);float lane=(Height-12f)/a.channels;
 for(int c=0;c<a.channels;c++){
 if(c>0)using(var divider=new Pen(Color.FromArgb(144,48,73)))g.DrawLine(divider,0,6+c*lane,Width,6+c*lane);float mid=6+(c+.5f)*lane,amp=lane*.475f;
 g.DrawLine(pen,margin6,mid,Width-margin6,mid);
 for(int x=0;x<w;x++){
 int i=x*a.bins/w,end=Math.Min(a.bins,Math.Max(i+1,(x+1)*a.bins/w));float lo=0,hi=0;
 for(;i<end;i++){lo=Math.Min(lo,a.min[c,i]);hi=Math.Max(hi,a.max[c,i]);}
 g.DrawLine(pen,x+margin6,mid-hi*amp,x+margin6,mid-lo*amp);
 }}}}
 e.Graphics.DrawImageUnscaled(cache,0,0);int head=margin6+(int)(pos*w);
 using(var pen=new Pen(Color.FromArgb(83,206,255),2))e.Graphics.DrawLine(pen,head,6,head,Height-6);
 }}
 static string Code6(double s){var t=TimeSpan.FromSeconds(Math.Max(0,s));return (t.TotalHours>=1?((int)t.TotalHours)+":":"")+t.Minutes.ToString("00")+":"+t.Seconds.ToString("00")+"."+t.Milliseconds.ToString("000");}
 void WaveWindow6(string path,bool demo=false,bool direct=false){
 int step=0;
 do{
 step=0;
 Wave100(path,demo,direct,n=>step=n);
 if(step!=0){try{
 var names=Directory.GetFiles(Path.GetDirectoryName(path),"*.wav").Where(p=>p.EndsWith(".wav",StringComparison.OrdinalIgnoreCase)).OrderBy(p=>p,StringComparer.OrdinalIgnoreCase).ToList();
 int i=names.FindIndex(p=>CI.Equals(p,path));if(i<0||names.Count<2)return;
 path=names[(i+step+names.Count)%names.Count];direct=false;
 }catch(Exception ex){Error7(ex.Message);return;}}
 }while(step!=0);
 }
 void Wave100(string path,bool demo,bool direct,Action<int> next){
 using(var d=Window6(Path.GetFileName(path),880,344))
 using(var timer=new Timer{Interval=32}){
 d.BackColor=Color.FromArgb(235,230,232);d.ForeColor=Color.FromArgb(40,36,38);d.MinimumSize=new Size(Px(570),Px(230));
 Place7(d);var wave=new Wave6{Dock=DockStyle.Fill,margin6=Px(19)};
 var foot=new Panel{Dock=DockStyle.Bottom,Height=Px(46)};
 var code=new Label{ForeColor=Color.FromArgb(58,52,55),TextAlign=ContentAlignment.MiddleLeft,Text="正在读取波形…",Font=new Font("Consolas",Px(12),GraphicsUnit.Pixel)};
 var meta=new Label{TextAlign=ContentAlignment.MiddleRight,Font=new Font("Segoe UI",Px(12),GraphicsUnit.Pixel)};
 var play=new Button{FlatStyle=FlatStyle.Flat,BackColor=Color.FromArgb(226,199,210),ForeColor=Color.FromArgb(60,39,48),Text="▶",Enabled=false};play.FlatAppearance.BorderSize=0;
 var auto=new CheckBox{Text="切换即播",ForeColor=Color.FromArgb(58,52,55),Font=meta.Font};
 var volume=new Panel{Cursor=Cursors.Hand};
 foot.Controls.AddRange(new Control[]{code,meta,play,auto,volume});d.Controls.Add(wave);d.Controls.Add(foot);
 Action layout=()=>{int w=d.ClientSize.Width,mid=w/2;code.SetBounds(Px(19),0,Px(200),Px(38));meta.SetBounds(Px(219),0,Math.Max(1,mid-Px(305)),Px(38));meta.Visible=w>=Px(850);
 play.SetBounds(mid-Px(52),Px(4),Px(104),Px(30));auto.SetBounds(w-Px(258),0,Px(95),Px(38));volume.SetBounds(w-Px(150),Px(2),Px(130),Px(34));};
 layout();d.Resize+=(s,e)=>layout();
 var pref=Read6("wave6");auto.Checked=Read6("auto64").FirstOrDefault()!="off";int vol;if(pref.Count<2||!int.TryParse(pref[1],out vol))vol=65;vol=Math.Max(0,Math.Min(100,vol));
 var player=new Player6();player.Volume=vol*.01;bool playing=false,drag=false,failed=false;
 Action save=()=>{if(!demo)try{Write6("auto64",new[]{auto.Checked?"on":"off"});Write6("wave6",new[]{auto.Checked?"on":"off",vol.ToString()});}catch{}};
 auto.CheckedChanged+=(s,e)=>save();
 Action<int> adjust=n=>{vol=Math.Max(0,Math.Min(100,n));player.Volume=vol*.01;volume.Invalidate();};
 volume.Paint+=(s,e)=>{int y=volume.Height/2,x=Px(7)+(volume.Width-Px(14))*vol/100;e.Graphics.SmoothingMode=System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
 using(var pen=new Pen(Color.Gray,Px(4)))e.Graphics.DrawLine(pen,Px(7),y,volume.Width-Px(7),y);
 e.Graphics.FillEllipse(Brushes.DimGray,x-Px(6),y-Px(6),Px(12),Px(12));};
 MouseEventHandler change=(s,e)=>{if(e.Button==MouseButtons.Left)adjust((e.X-Px(7))*100/Math.Max(1,volume.Width-Px(14)));};
 volume.MouseDown+=change;volume.MouseMove+=change;volume.MouseUp+=(s,e)=>save();d.MouseWheel+=(s,e)=>{adjust(vol+8*Math.Sign(e.Delta));save();};
 Action<double> seek=x=>{if(wave.peaks==null)return;wave.pos=Math.Max(0,Math.Min(1,x));code.Text=Code6(wave.pos*wave.peaks.duration)+" / "+Code6(wave.peaks.duration);wave.Invalidate();};
 Action pause=()=>{timer.Stop();playing=false;play.Text="▶";player.Pause();};
 Action run=()=>{if(failed)return;if(wave.pos>=1)seek(0);if(wave.peaks!=null)player.Position=TimeSpan.FromSeconds(wave.pos*wave.peaks.duration);player.Play();play.Text="Ⅱ";playing=true;timer.Start();};
 double left=0,right=0;
 var actions=new FlowLayoutPanel{Dock=DockStyle.Top,Height=Px(40),AutoScroll=true};
 d.Controls.Add(actions);
 B6(actions,"↑ 上一条",()=>{next(-1);d.Close();});
 B6(actions,"↓ 下一条",()=>{next(1);d.Close();});
 B6(actions,"导入 REAPER",()=>{pause();System.Diagnostics.Process.Start(Application.ExecutablePath,"--reaper "+Q(path));});
 var loop=B6(actions,"Shift 拖选循环 · 点击取消",()=>{left=right=0;});
 loop.Click+=(s,e)=>loop.Text="Shift 拖选循环 · 点击取消";
 timer.Tick+=(s,e)=>{if(!drag&&playing&&wave.peaks!=null){double now=player.Position.TotalSeconds/wave.peaks.duration;
 if(right>left&&now>=right){seek(left);run();}else seek(now);}};
 player.MediaEnded+=(s,e)=>{if(!d.IsDisposed){pause();if(right>left){seek(left);run();}else seek(1);}};
 player.MediaFailed+=(s,e)=>{Error7("音频播放失败");failed=true;timer.Stop();if(!d.IsDisposed){play.Enabled=false;play.Text="无法播放";d.Text+="  ·  音频设备或格式不可用";}};
 play.Click+=(s,e)=>{if(playing)pause();else run();};
 wave.MouseDown+=(s,e)=>{if(e.Button!=MouseButtons.Left||wave.peaks==null)return;right=0;left=right=(ModifierKeys&Keys.Shift)!=0?wave.Ratio(e.X):-1;loop.Text="Shift 拖选循环 · 点击取消";drag=true;wave.Capture=true;if(playing)pause();seek(wave.Ratio(e.X));};
 wave.MouseMove+=(s,e)=>{if(drag)seek(wave.Ratio(e.X));};
 wave.MouseUp+=(s,e)=>{if(drag){drag=false;wave.Capture=false;double end=wave.Ratio(e.X);
 if(left>=0&&Math.Abs(left-end)*wave.peaks.duration>.08){right=Math.Max(left,end);left=Math.Min(left,end);end=left;loop.Text=String.Format("{0:F2} – {1:F2} s · 取消循环",left*wave.peaks.duration,right*wave.peaks.duration);}else left=right=0;seek(end);run();}};
 d.KeyPreview=true;d.KeyDown+=(s,e)=>{if(e.KeyCode==Keys.Up||e.KeyCode==Keys.Down){e.SuppressKeyPress=true;next(e.KeyCode==Keys.Up?-1:1);d.Close();return;}if(e.KeyCode==Keys.Space||e.KeyCode==Keys.Escape){e.SuppressKeyPress=true;d.Close();}};
 d.FormClosed+=(s,e)=>{timer.Stop();player.Close();};
 d.Shown+=async(s,e)=>{try{if(!demo){player.MediaOpened+=(ss,ee)=>{if(!d.IsDisposed){play.Enabled=true;if((direct||auto.Checked)&&!playing)run();}};player.Open(new Uri(Path.GetFullPath(path)));if(direct&&!playing)run();}var a=await Task.Run(()=>Cache7(path));if(d.IsDisposed)return;wave.peaks=a;d.Text+=String.Format(" · {0} ch · Peak {1:F1} dBFS · RMS {2:F1} dBFS",a.channels,20*Math.Log10(a.peak),20*Math.Log10(a.rms));meta.Text=(a.rate/1000.0).ToString("0.###")+" kHz  ·  "+a.bits+"bit"+(a.floating?" F":"");seek(demo?.38:player.Position.TotalSeconds/a.duration);
 if(demo){play.Text="Ⅱ";play.Enabled=true;using(var b=new Bitmap(d.Width,d.Height)){d.DrawToBitmap(b,new Rectangle(Point.Empty,b.Size));b.Save("OKFile-Wave.png");}d.Close();return;}
 
 }catch(Exception err){if(!d.IsDisposed){Error7(err.Message);code.Text="无法读取此 WAV";d.Text=err.Message;if(demo)d.Close();}}};
 Application.Run(d);}}
}



