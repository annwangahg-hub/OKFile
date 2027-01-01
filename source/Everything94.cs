using System;
using System.IO;
using System.Text;
using System.Linq;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using System.Windows.Forms;

// voidtools Everything 1.4 IPC QUERYW/LISTW. Wire offsets and HWNDs are DWORDs even on x64.
sealed class Everything94:NativeWindow { public int Offset;
 [StructLayout(LayoutKind.Sequential)] struct Packet { public IntPtr tag; public int size; public IntPtr data; }
 [DllImport("user32.dll",CharSet=CharSet.Unicode)] static extern IntPtr FindWindow(string cls,string title);
 [DllImport("user32.dll")] static extern uint GetWindowThreadProcessId(IntPtr h,out int pid);
 [DllImport("user32.dll",CharSet=CharSet.Unicode)] static extern IntPtr SendMessageTimeout(IntPtr h,int msg,IntPtr sender,ref Packet packet,uint flags,uint ms,out IntPtr result);
 public static readonly string Exe=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles),"Everything","Everything.exe");
 static bool attemptedStartup;
 static DateTime startingUntil;
 public static async Task<string[]> AutoQuery(string word,int offset,System.Threading.CancellationToken ct){
 var server=Server();
 if(server==IntPtr.Zero&&!attemptedStartup&&File.Exists(Exe)){
 attemptedStartup=true;
 using(Process.Start(new ProcessStartInfo(Exe,"-startup"){UseShellExecute=false})){}
 startingUntil=DateTime.UtcNow.AddSeconds(2);
 }
 while(server==IntPtr.Zero&&DateTime.UtcNow<startingUntil){
 await Task.Delay(100,ct);
 server=Server();
 }
 ct.ThrowIfCancellationRequested();
 return await new Everything94{Offset=offset}.Query(server,word,ct);
 }
 public static IntPtr Server(){
 var h=FindWindow("EVERYTHING_TASKBAR_NOTIFICATION",null);int pid;
 if(h==IntPtr.Zero||GetWindowThreadProcessId(h,out pid)==0)return IntPtr.Zero;
 try{using(var p=Process.GetProcessById(pid))return String.Equals(p.ProcessName,"Everything",StringComparison.OrdinalIgnoreCase)?h:IntPtr.Zero;}
 catch{return IntPtr.Zero;}
 }
 readonly TaskCompletionSource<string[]> reply=new TaskCompletionSource<string[]>();
 static int serial=10000;
 readonly int id=System.Threading.Interlocked.Increment(ref serial);
 static string Read(byte[] b,int at,int min){
 if(at<min||at>=b.Length-1||(at&1)!=0)throw new InvalidDataException();
 for(int i=at;i<b.Length-1&&i-at<=65534;i+=2)if(b[i]==0&&b[i+1]==0)return Encoding.Unicode.GetString(b,at,i-at);
 throw new InvalidDataException();
 }
 internal static string[] Decode(byte[] b){
 if(b.Length<28)throw new InvalidDataException();
 int n=BitConverter.ToInt32(b,20);
 if(n<0||n>1001||28+12*n>b.Length)throw new InvalidDataException();
 var paths=new string[n];
 for(int i=0;i<n;i++){
 int min=28+12*n;
 string name=Read(b,BitConverter.ToInt32(b,32+12*i),min),dir=Read(b,BitConverter.ToInt32(b,36+12*i),min);
 string path=dir.Length==0?name:Path.Combine(dir,name);
 if(!Path.IsPathRooted(path)||path.IndexOf('"')>=0)throw new InvalidDataException();
 paths[i]=path;
 }
 return paths;
 }
 protected override void WndProc(ref Message m){
 if(m.Msg!=74){base.WndProc(ref m);return;}
 if(m.LParam==IntPtr.Zero)return;
 var p=(Packet)Marshal.PtrToStructure(m.LParam,typeof(Packet));
 if(p.tag!=new IntPtr(id)||p.size<28||p.size>8388608||p.data==IntPtr.Zero)return;
 try{var bytes=new byte[p.size];Marshal.Copy(p.data,bytes,0,p.size);reply.TrySetResult(Decode(bytes));m.Result=new IntPtr(1);}
 catch(Exception){reply.TrySetResult(null);}
 }
 bool Send(IntPtr server,IntPtr hwnd,string word){
 byte[] text=Encoding.Unicode.GetBytes(word+"\0");var buf=new byte[20+text.Length];
 Buffer.BlockCopy(new int[]{unchecked((int)hwnd.ToInt64()),id,0,Offset,1001},0,buf,0,20);
 Buffer.BlockCopy(text,0,buf,20,text.Length);
 var pin=GCHandle.Alloc(buf,GCHandleType.Pinned);
 try{var p=new Packet{tag=new IntPtr(2),size=buf.Length,data=pin.AddrOfPinnedObject()};IntPtr result;
 return SendMessageTimeout(server,74,hwnd,ref p,2,900,out result)!=IntPtr.Zero&&result!=IntPtr.Zero;
 }finally{pin.Free();}
 }
 internal async Task<string[]> Query(IntPtr server,string word,System.Threading.CancellationToken ct){
 if(server==IntPtr.Zero||word.Length>4096)return null;
 CreateHandle(new CreateParams{Parent=new IntPtr(-3)});
 try{var h=Handle;
 if(!await Task.Run(()=>Send(server,h,word),ct))return null;
 await Task.WhenAny(reply.Task,Task.Delay(2500,ct));ct.ThrowIfCancellationRequested();
 return reply.Task.IsCompleted?reply.Task.Result:null;
 }finally{DestroyHandle();}
 }
}


// A query keeps its provider while paging. A null reply means unavailable,
// an empty reply is a successful search with no literal matches.
sealed class DualSearch {
 public readonly string Word;
 public readonly bool Local,Strict;
 public string Reason="";
 static bool Match(string s,string pattern){
 return System.Text.RegularExpressions.Regex.IsMatch(s,pattern,System.Text.RegularExpressions.RegexOptions.IgnoreCase);
 }
 public DualSearch(string text,bool scoped){
 Word=text.Trim();
 if(scoped){Local=true;return;}
 if(Word.StartsWith("local:",StringComparison.OrdinalIgnoreCase)){Word=Word.Substring(6).Trim();Local=true;return;}
 if(Word.StartsWith("ev:",StringComparison.OrdinalIgnoreCase)){Word=Word.Substring(3).Trim();Strict=true;return;}
 if(Match(Word,@"(?:^|\s)(?:-(?=\S)|(?:tag|name):)")){Local=true;return;}
 // Do not silently reinterpret Everything-only expressions as literal filenames.
 Strict=Match(Word,@"(?:^|\s)(?:!|<|(?!(?:ext|path|size):)[a-z][a-z0-9_-]+:)|\||(?:^|\s)size:(?![<>]=?\d)");
 if(Strict)return;
 Local=Word.IndexOfAny(new[]{'*','?','"'})<0&&!Match(Word,@"\.[a-z0-9]+$|(?:^|\s)(?:path|ext|size):")&&
 Match(Word,@"今天|昨天|本周|上周|最近|最新版|收到的|下载的|生成的|新增的|修改的|导出的|打开过|使用过|企业微信|企微|(?:大于|小于|超过)\s*\d|(?:REAPER\s*工程|HTML|Excel|WAV|视频|图片|压缩包|文档|音频)$");
 }
 public async Task<string[]> TryExternal(Func<string,int,System.Threading.CancellationToken,Task<string[]>> query,int page,System.Threading.CancellationToken ct){
 ct.ThrowIfCancellationRequested();
 if(Local||Word.Length==0)return null;
 string[] hits=null;
 try{hits=await query(Word,checked(page*1000),ct);}
 catch(OperationCanceledException){throw;}
 catch(System.ComponentModel.Win32Exception){}
 catch(TimeoutException){}
 ct.ThrowIfCancellationRequested();
 if(hits==null)Reason="Everything 不可用或超时";
 else if(hits.Length==0&&!Strict&&page==0)Reason="Everything 无匹配";
 else return hits;
 return null;
 }
}
