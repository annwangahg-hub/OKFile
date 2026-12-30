using System;
using System.IO;
using System.Windows.Forms;
partial class OKFile {
 static OKFile shell82;
 static readonly object logLock82=new object();
 static DateTime lastNotice82;
 static bool showing82;
 static void Log82(string phase,Exception ex){
 try{lock(logLock82){
 Directory.CreateDirectory(home);
 var file=Path.Combine(home,"errors082.log");
 if(File.Exists(file)&&new FileInfo(file).Length>524288){
 File.Copy(file,file+".old",true);File.WriteAllText(file,"");}
 var page=shell82==null?"startup":shell82.active080;
 var detail="";for(int i=0;i<4&&ex!=null;i++,ex=ex.InnerException)
 detail+=ex.GetType().FullName+" "+ex.HResult+" "+new System.Diagnostics.StackTrace(ex,false)+Environment.NewLine;
 File.AppendAllText(file,DateTime.Now.ToString("s")+" "+AppVersion+" "+phase+" "+page+" "+detail);
 }}catch(Exception){}
 }
 static void Recover82(Exception error){
 Log82("UI",error);
 if(showing82||DateTime.UtcNow-lastNotice82<TimeSpan.FromSeconds(10))return;
 showing82=true;lastNotice82=DateTime.UtcNow;
 try{MessageBox.Show("当前操作出现异常。请核对处理结果后再继续。"+Environment.NewLine+error.GetType().Name+"  ·  诊断日志位于 %LOCALAPPDATA%\\OKFile\\v02\\errors082.log","OKFile · 操作异常",MessageBoxButtons.OK,MessageBoxIcon.Warning);}
 finally{showing82=false;}
 }
 void Observe95(){
 var clock=System.Diagnostics.Stopwatch.StartNew();
 var beat=new Timer{Interval=500};long previous=0,lastReport=-60000;
 long pulse=0,reported=-1;
 var monitor=new System.Threading.Timer(state=>{
 long stamp=System.Threading.Interlocked.Read(ref pulse);
 long gap=clock.ElapsedMilliseconds-stamp;
 if(gap>=5000&&gap<120000&&System.Threading.Interlocked.Exchange(ref reported,stamp)!=stamp)
 {delayed130=true;Log82("ui-stall-ms="+gap,null);}
 },null,2000,2000);
 Disposed+=(s,e)=>{monitor.Dispose();beat.Dispose();};
 beat.Tick+=(s,e)=>{
 System.Threading.Interlocked.Exchange(ref pulse,clock.ElapsedMilliseconds);
 if(delayed130){delayed130=false;status.Text="界面已恢复 · 可重新进入电脑清理核对上次结果";}
 long now=clock.ElapsedMilliseconds,gap=now-previous;previous=now;
 if(gap<1800||gap>120000||now-lastReport<30000||halt)return;
 lastReport=now;
 var line=DateTime.Now.ToString("s")+" "+AppVersion+" "+active080+" ui-gap-ms="+gap+" saving="+saving95+" index="+refreshing+" download="+unpacking+" pending="+queue.Count+Environment.NewLine;
 System.Threading.Tasks.Task.Run(()=>{try{lock(logLock82){
 Directory.CreateDirectory(home);var path=Path.Combine(home,"ui-delay095.log");
 if(File.Exists(path)&&new FileInfo(path).Length>131072)File.WriteAllText(path,line);else File.AppendAllText(path,line);
 }}catch(Exception){}});
 };
 FormClosed+=(s,e)=>{monitor.Dispose();beat.Dispose();};beat.Start();
 }
 static void Guard82(){
 Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
 Application.ThreadException+=(s,e)=>Recover82(e.Exception);
 AppDomain.CurrentDomain.UnhandledException+=(s,e)=>Log82("fatal",e.ExceptionObject as Exception);
 }
}
