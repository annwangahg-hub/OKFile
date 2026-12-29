using System;
using System.IO;
using System.Windows.Forms;
using System.Reflection;
using System.Linq;
using System.Collections.Generic;
using System.Runtime.InteropServices;
class Test110 {
 [DllImport("user32.dll",SetLastError=true)]static extern bool RegisterHotKey(IntPtr h,int id,uint m,uint c);
 [DllImport("user32.dll",SetLastError=true)]static extern bool UnregisterHotKey(IntPtr h,int id);
 static BindingFlags flags=BindingFlags.Static|BindingFlags.Instance|BindingFlags.NonPublic;
 static IEnumerable<Control> Walk(Control a){foreach(Control c in a.Controls){yield return c;foreach(var x in Walk(c))yield return x;}}
 static void Assert(bool ok,string msg){if(!ok)throw new Exception(msg);}
 [STAThread]static int Main(){
 Application.EnableVisualStyles();Application.SetUnhandledExceptionMode(UnhandledExceptionMode.ThrowException);
 var t=Assembly.LoadFrom("OKFile.exe").GetType("OKFile");
 var home=Directory.CreateDirectory(Guid.NewGuid().ToString()).FullName;
 t.GetField("home",flags).SetValue(null,home);
 File.WriteAllLines(Path.Combine(home,"keys7.txt"),new[]{"74","119","81"});
 var a=(Form)Activator.CreateInstance(t,true);a.Opacity=0;a.Show();
 t.GetField("hot",flags).SetValue(a,false);
 Action<string> call=k=>t.GetMethod(k,flags).Invoke(a,null);
 call("Keys7");
 call("Status111");var monitor=(Form)t.GetField("monitor111",flags).GetValue(a);
 Assert(monitor.Controls.OfType<ListView>().Single().Items.Count==12,"registration list");monitor.Close();
 string path=Path.Combine(home,"shortcuts110.txt");
 using(var holder=new Form()){
 bool held=RegisterHotKey(holder.Handle,109,7,135);Console.WriteLine("held="+held+" win32="+Marshal.GetLastWin32Error());
 try{
 for(int round=0;round<6;round++){
 Exception fail=null;bool ran=false;
 using(var tm=new Timer{Interval=70}){
 tm.Tick+=(s,e)=>{
 var f=Application.OpenForms.Cast<Form>().FirstOrDefault(x=>x.Text.Contains("快捷键管理"));
 if(f==null)return;tm.Stop();ran=true;
 try{
 var ui=Walk(f).ToArray();
 var keys=ui.OfType<Button>().Where(b=>b.GetType().Name=="Capture110").ToArray();
 var cb=ui.OfType<CheckBox>().ToArray();var boxes=ui.OfType<ComboBox>().ToArray();
 Action<string> click=name=>ui.OfType<Button>().Single(b=>b.Text==name).PerformClick();
 Func<string> info=()=>ui.OfType<Label>().Single(x=>x.Dock==DockStyle.Bottom).Text;
 Action<int,Keys> input=(j,k)=>{var b=keys[j];b.PerformClick();var args=new object[]{new Message(),k};b.GetType().GetMethod("ProcessCmdKey",flags).Invoke(b,args);};
 Assert(keys.Length==12&&cb.Length==12&&boxes.Length==12,"count");
 Assert(boxes[0].Enabled&&!boxes[2].Enabled&&!boxes[4].Enabled,"file scope");
 if(round==0){
 Assert(keys[0].Text.EndsWith("J")&&keys[2].Text=="F8","migration");
 input(0,Keys.Escape);Assert(keys[0].Text.EndsWith("J"),"esc");
 click("恢复默认");cb[1].Checked=true;input(1,Keys.Control|Keys.Alt|Keys.F);
 click("一键自检");Assert(ui.OfType<Label>().Count(r=>r.Text.Contains("重复"))>=2,"duplicate report");click("保存并应用");Assert(info().Contains("重复")&&!File.Exists(path),"duplicate "+info());
 cb[0].Checked=false;cb[2].Checked=false;
 input(1,Keys.Control|Keys.Shift|Keys.Alt|Keys.F24);click("检测冲突");Assert(info().Contains(held?"已占用":"(5)"),"reserved "+info());click("一键自检");Assert(ui.OfType<Label>().Any(x=>x.Text.Contains(held?"已占用":"系统拒绝访问")),"reason");
 click("取消");}
 else if(round==1){
 Assert(!File.Exists(path),"cancel wrote settings");
 input(10,Keys.Control|Keys.Alt|Keys.Shift|Keys.F23);boxes[10].Text="bad";
 cb[10].Checked=true;click("保存并应用");Assert(info().Contains("程序名称"),"invalid process");
 boxes[10].Text="reaper.exe";if(!held)cb[10].Checked=false;click("保存并应用");
 Assert(File.Exists(path),"save "+info());}
 else{
 Assert(cb[10].Checked==held&&boxes[10].Text=="reaper.exe"&&keys[10].Text.Contains("F23"),"reload");
 click("恢复默认");Assert(!cb[10].Checked&&cb[0].Checked&&cb[2].Checked&&keys[2].Text=="Space","defaults");
 click("取消");}
 }catch(Exception ex){fail=ex;f.Close();}};
 tm.Start();call("Manager110");if(fail!=null)throw fail;Assert(ran,"no window");call("Keys7");}
 Console.WriteLine("PASS round "+round);
 }
 }finally{UnregisterHotKey(holder.Handle,109);call("Clear110");a.Dispose();}
 }return 0;}}



