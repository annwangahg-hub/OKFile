using System;
using System.Runtime.InteropServices;
using System.Diagnostics;
using System.Threading;
using System.Windows.Forms;
using System.IO;
using System.Linq;
class EVCheck {
 [DllImport("user32.dll",CharSet=CharSet.Unicode)]static extern IntPtr FindWindow(string name,string title);
 [DllImport("user32.dll")]static extern uint GetWindowThreadProcessId(IntPtr h,out int pid);
 [STAThread]static int Main(){
 var folder=Directory.CreateDirectory("fixture").FullName;
 File.WriteAllText(Path.Combine(folder,"脚步 01.wav"),"test");
 File.WriteAllText(Path.Combine(folder,"脚步 02.wav"),"test");
 File.WriteAllText(Path.Combine(folder,"Other.txt"),"test");
 for(int i=0;i<1001;i++)File.WriteAllText(Path.Combine(folder,"page"+i+".bin"),"x");string key="OKFile"+Guid.NewGuid().ToString("N");
 File.WriteAllText("test.ini","[Everything]\r\nrun_as_admin=0\r\nservice_client=0\r\nfirst_run=0\r\nauto_include_fixed_volumes=0\r\nauto_include_removable_volumes=0\r\nfolders="+folder+"\r\nfolder_monitor_changes=1\r\nfolder_update_types=0\r\nfolder_update_days=0\r\nfolder_update_ats=0\r\nfolder_update_intervals=1\r\nfolder_update_interval_types=1\r\n");
 var p=Process.Start(new ProcessStartInfo(Everything94.Exe,"-instance "+key+" -startup -config \""+Path.GetFullPath("test.ini")+"\" -db \""+Path.GetFullPath("test.db")+"\""){UseShellExecute=false,WindowStyle=ProcessWindowStyle.Hidden});
 try{Application.EnableVisualStyles();var h=IntPtr.Zero;
 for(int i=0;i<50&&h==IntPtr.Zero;i++){if(p.HasExited){Console.WriteLine("exit "+p.ExitCode);return 2;}Thread.Sleep(100);h=FindWindow("EVERYTHING_TASKBAR_NOTIFICATION_("+key+")",null);}
 int pid;if(h==IntPtr.Zero||GetWindowThreadProcessId(h,out pid)==0||pid!=p.Id){Console.WriteLine("No test window");return 3;}
 Thread.Sleep(2600);
 using(var f=new Form()){f.Opacity=0;f.Show();Application.DoEvents();
 foreach(string word in new[]{"page*.bin","page1*.bin","*.wav","脚步 01","ext:txt","xyzNOTFOUND"}){
 var t=new Everything94().Query(h,word,CancellationToken.None);var sw=Stopwatch.StartNew();
 while(!t.IsCompleted&&sw.ElapsedMilliseconds<5000){Application.DoEvents();Thread.Sleep(5);}
 if(!t.IsCompleted||t.Result==null){Console.WriteLine("No response");return 4;}
 Console.WriteLine("hits "+t.Result.Length+" in "+sw.ElapsedMilliseconds+"ms");
 if(word=="page*.bin"){if(t.Result.Length!=1001)return 10;var next=new Everything94{Offset=1000}.Query(h,word,CancellationToken.None);while(!next.IsCompleted&&sw.ElapsedMilliseconds<5000){Application.DoEvents();Thread.Sleep(5);}if(!next.IsCompleted||next.Result.Length!=1||next.Result[0]!=t.Result[1000])return 11;Console.WriteLine("offset 1000 ok");continue;} if(word=="page1*.bin")continue;if(t.Result.Length!=(word=="*.wav"?2:word=="xyzNOTFOUND"?0:1)||t.Result.Any(x=>!x.StartsWith(folder)))return 5;
 }}
 return 0;}finally{if(!p.HasExited)p.Kill();p.Dispose();}
 }}


