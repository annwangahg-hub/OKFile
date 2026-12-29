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
 static void Guard82(){
 Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
 Application.ThreadException+=(s,e)=>Recover82(e.Exception);
 AppDomain.CurrentDomain.UnhandledException+=(s,e)=>Log82("fatal",e.ExceptionObject as Exception);
 }
}
