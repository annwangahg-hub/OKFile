using System;
using System.IO;
using System.Reflection;
using System.Collections.Generic;
using System.Windows.Forms;
class Dispatch110 {
 [STAThread]static int Main(){
 var t=Assembly.LoadFrom("OKFile.exe").GetType("OKFile");
 var flags=BindingFlags.NonPublic|BindingFlags.Instance|BindingFlags.Static;
 string home=Directory.CreateDirectory(Guid.NewGuid().ToString()).FullName;
 t.GetField("home",flags).SetValue(null,home);
 using(var a=(Form)Activator.CreateInstance(t,true)){
 a.Opacity=0;a.Show();Application.DoEvents();
 t.GetField("hot",flags).SetValue(a,false);
 t.GetMethod("Keys7",flags).Invoke(a,null);
 var config=(Array)t.GetField("bindings110",flags).GetValue(a);
 object entry=config.GetValue(0);var b=entry.GetType();
 Func<int,int,bool> match=(scope,view)=>{
 b.GetField("scope").SetValue(entry,scope);
 return (bool)t.GetMethod("Match110",flags).Invoke(a,new object[]{entry,(IntPtr)view});};
 t.GetField("foreground110",flags).SetValue(a,2);
 t.GetField("process110",flags).SetValue(a,"reaper.exe");
 b.GetField("app").SetValue(entry,"REAPER.exe");
 if(!match(0,0)||match(1,0)||!match(1,1)||match(2,0)||match(3,0)||!match(4,0))return 2;
 t.GetField("foreground110",flags).SetValue(a,1);
 t.GetField("process110",flags).SetValue(a,"OKFile.exe");
 if(!match(2,0)||!match(3,0)||match(4,0))return 3;
 b.GetField("scope").SetValue(entry,0);
 var active=(Dictionary<int,Keys>)t.GetField("active110",flags).GetValue(a);
 active[0]=Keys.Control|Keys.Alt|Keys.F;
 Action<int> send=k=>{var m=Message.Create(a.Handle,0x312,(IntPtr)501,(IntPtr)((k<<16)|3));t.GetMethod("WndProc",flags).Invoke(a,new object[]{m});};
 Func<Form> quick=()=>t.GetField("quick",flags).GetValue(a) as Form;
 send(70);if(quick()!=null)return 4;
 b.GetField("on").SetValue(entry,true);
 send(71);if(quick()!=null)return 5;
 send(70);if(quick()==null||!quick().Visible)return 6;
 quick().Close();active.Clear();
 Console.WriteLine("PASS synthetic WM_HOTKEY, disabled, stale, scopes");}
 return 0;}}
