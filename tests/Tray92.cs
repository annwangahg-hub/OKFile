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
 f.Opacity=0;f.Show();
 Func<string,object> field=s=>t.GetField(s,flags).GetValue(f);
 Action<string> call=s=>t.GetMethod(s,flags).Invoke(f,null);
 call("Init080");call("Desktop");Application.DoEvents();
 var tray=(NotifyIcon)field("tray");var menu=tray.ContextMenuStrip;
 Action<string> tap=k=>menu.Items.Cast<ToolStripItem>().Single(i=>i.Text==k).PerformClick();
 Action verifyQuick=()=>{var q=field("quick") as Form;if(q==null||!q.Visible)throw new Exception("no quick search");q.Close();Application.DoEvents();};
 f.Close();if(f.Visible||!tray.Visible)throw new Exception("tray hide");
 tap("打开 OKFile");if(!f.Visible)throw new Exception("show");
 tap("快速搜索");verifyQuick();
 t.GetField("hot",flags).SetValue(f,true);
 var args=new KeyEventArgs(Keys.Control|Keys.Alt|Keys.F);
 typeof(Control).GetMethod("OnKeyDown",flags).Invoke(f,new object[]{args});
 if(!args.SuppressKeyPress)throw new Exception("key fallback");
 verifyQuick();Console.WriteLine("PASS tray, search and in-app hotkey");
 var list=(ListView)field("list");var path=Path.Combine(root,"sample.txt");File.WriteAllText(path,"sample");
 var row=Activator.CreateInstance(t.GetNestedType("Item",flags),new object[]{new FileInfo(path)});
 ((IList)field("rows")).Add(row);
 if(list.VirtualMode)list.VirtualListSize=1;else list.Items.Add("sample.txt");
 list.Items[0].Selected=true;
 var context=list.ContextMenuStrip;
 for(int i=0;i<10;i++){context.Show(list,0,0);Application.DoEvents();context.Close();Application.DoEvents();if(context.IsDisposed)throw new Exception("disposed");}
 using(var timer=new Timer{Interval=60}){
 bool dialog=false;
 timer.Tick+=(s,e)=>{foreach(Form w in Application.OpenForms.Cast<Form>().ToArray())if(w.Modal&&w.Text.Contains("批量改名")){dialog=true;w.DialogResult=DialogResult.Cancel;}};
 timer.Start();context.Items.Cast<ToolStripItem>().Single(i=>i.Text=="批量改名预览").PerformClick();timer.Stop();
 if(!dialog||!File.Exists(path)||File.ReadAllText(path)!="sample")throw new Exception("cancel rename");}
 Console.WriteLine("PASS actual context menu, cancel rename");
 tap("退出");Application.DoEvents();return f.IsDisposed?0:2;
 }}}

