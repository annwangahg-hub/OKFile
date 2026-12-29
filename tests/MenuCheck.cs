using System;using System.Reflection;using System.Windows.Forms;
class MenuCheck{
[STAThread]static int Main(){
Application.SetUnhandledExceptionMode(UnhandledExceptionMode.ThrowException);
try{using(var f=(Form)Activator.CreateInstance(Assembly.LoadFrom("OKFile.exe").GetType("OKFile"),true)){f.Opacity=0;f.Show();var b=new Button();f.Controls.Add(b);
int clicks=0;
for(int i=0;i<60;i++){
var m=new ContextMenuStrip();m.Items.Add("test",null,(s,e)=>clicks++);
f.GetType().GetMethod("DisposeMenu081",BindingFlags.NonPublic|BindingFlags.Instance).Invoke(f,new object[]{m});
m.Show(b,0,b.Height);Application.DoEvents();
if(i%3==0)m.Close();else if(i%3==1)typeof(ToolStripDropDown).GetMethod("ProcessDialogKey",BindingFlags.Instance|BindingFlags.NonPublic).Invoke(m,new object[]{Keys.Escape});else {m.Items[0].PerformClick();if(m.Visible)m.Close();}
Application.DoEvents();if(!m.IsDisposed)return 2;
}Console.WriteLine(clicks);return clicks==20?0:1;}}
catch(Exception e){Console.WriteLine(e.GetBaseException());return 3;}}}

