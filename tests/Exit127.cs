using System;using System.Windows.Forms;using System.Reflection;using System.IO;using System.Linq;using System.Collections;
class Tray92{
 [STAThread]static int Main(){
 Application.SetUnhandledExceptionMode(UnhandledExceptionMode.ThrowException);
 Control.CheckForIllegalCrossThreadCalls=true;
 Application.EnableVisualStyles();
 var t=Assembly.LoadFrom("OKFile.exe").GetType("OKFile");var flags=BindingFlags.NonPublic|BindingFlags.Static|BindingFlags.Instance;
 var root=Directory.CreateDirectory(Guid.NewGuid().ToString("N")).FullName;
 t.GetField("home",flags).SetValue(null,root);t.GetField("db",flags).SetValue(null,Path.Combine(root,"test.bin"));
 File.WriteAllLines(Path.Combine(root,"desktop05.ini"),new[]{"True","False","False"});
 using(var f=(Form)Activator.CreateInstance(t,true)){
 f.Opacity=0;f.Shown+=(sender,ev)=>f.BeginInvoke(new Action(()=>{
 Func<string,object> field=s=>t.GetField(s,flags).GetValue(f);
 Action<string> call=s=>t.GetMethod(s,flags).Invoke(f,null);
 call("Init080");call("Desktop");Application.DoEvents();
 call("IndependentTray127");
 for(int i=0;i<150&&field("trayMenu127")==null;i++)System.Threading.Thread.Sleep(20);
 var menu=(ContextMenuStrip)field("trayMenu127");if(menu==null)throw new Exception("no menu");
 var ack=new System.Threading.ManualResetEvent(false);
 t.GetField("transfer6",flags).SetValue(f,true);
 menu.BeginInvoke(new Action(()=>{var quit=menu.Items.Cast<ToolStripItem>().Single(i=>i.Text=="退出");quit.PerformClick();if(!quit.Enabled)ack.Set();}));
 if(!ack.WaitOne(2000))throw new Exception("tray blocked");
 Console.WriteLine("PASS tray acknowledged while UI blocked");
 Application.DoEvents();
 if(f.IsDisposed||!(bool)field("pendingExit127"))throw new Exception("unsafe close");
 t.GetField("transfer6",flags).SetValue(f,false);
 }));Application.Run(f);
 for(int i=0;i<100&&t.GetField("trayMenu127",flags).GetValue(f)!=null;i++)System.Threading.Thread.Sleep(20);
 if(t.GetField("trayMenu127",flags).GetValue(f)!=null)return 3;
 Console.WriteLine("PASS waited for transfer and closed");return f.IsDisposed?0:2;
 }}}
