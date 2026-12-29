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

