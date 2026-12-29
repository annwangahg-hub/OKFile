using System;using System.IO;using System.Reflection;using System.Linq;using System.Windows.Forms;using System.Drawing;using System.Collections.Generic;
class Startup90 {
[STAThread] static int Main(){
Control.CheckForIllegalCrossThreadCalls=true;
Application.SetUnhandledExceptionMode(UnhandledExceptionMode.ThrowException);
Application.EnableVisualStyles();
var t=Assembly.LoadFrom("OKFile.exe").GetType("OKFile");var flags=BindingFlags.Static|BindingFlags.Instance|BindingFlags.NonPublic;
var dir=Directory.CreateDirectory(Guid.NewGuid().ToString("N")).FullName;
t.GetField("home",flags).SetValue(null,dir);t.GetField("db",flags).SetValue(null,Path.Combine(dir,"catalog.bin"));
File.WriteAllLines(Path.Combine(dir,"desktop05.ini"),new[]{"False","False","False"});
File.WriteAllText(Path.Combine(dir,"prefs6.txt"),"");
File.WriteAllLines(Path.Combine(dir,"downloads042.txt"),new[]{"off","off","off","off","",dir});
File.WriteAllLines(Path.Combine(dir,"downloads6.txt"),Enumerable.Range(0,200).Select(i=>"2026-12-29 09:00:00\tOK\t"+dir+"\\"+i+".wav"));
try{
var f=(Form)Activator.CreateInstance(t,true);f.Opacity=0;t.GetField("realSession",flags).SetValue(f,true);
var timer=new Timer{Interval=35};var ticks=0;var n=0;
Action<string> move=key=>typeof(Form).GetMethod(key,BindingFlags.NonPublic|BindingFlags.Instance).Invoke(f,new object[]{EventArgs.Empty});
f.Shown+=(o,e)=>{move("OnResizeBegin");timer.Start();};
timer.Tick+=(o,e)=>{
ticks++;
if(ticks<5){f.Location=new Point(40+ticks*10,120);return;}
if(ticks==5){move("OnResizeEnd");}
var nav=(Dictionary<string,Button>)t.GetField("nav080",flags).GetValue(f);
if(ticks>150)throw new Exception("Timeout");
if(!nav.ContainsKey("下载管理"))return;
nav["下载管理"].PerformClick();nav["下载管理"].PerformClick();
var panes=(Dictionary<string,Form>)t.GetField("panes080",flags).GetValue(f);
if(!panes["下载管理"].Visible)throw new Exception("download pane missing");
move("OnResizeBegin");f.Location=new Point(55+n,80+n);f.Width=1100+n*3;move("OnResizeEnd");
nav["文件搜索"].PerformClick();if(++n==30){timer.Stop();f.Close();}};
Application.Run(f);Console.WriteLine("startup moves "+n);return n==30?0:1;
}catch(Exception e){Console.WriteLine(e);return 9;}
}}
