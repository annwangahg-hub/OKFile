using System;using System.IO;using System.Reflection;using System.Windows.Forms;using System.Drawing;using System.Collections.Generic;using System.Linq;
class MoveDownload{
[STAThread]static int Main(string[] args){
Application.SetUnhandledExceptionMode(UnhandledExceptionMode.ThrowException);Application.EnableVisualStyles();
var t=Assembly.LoadFrom("OKFile.exe").GetType("OKFile");var flags=BindingFlags.Instance|BindingFlags.Static|BindingFlags.NonPublic;
var dir=Directory.CreateDirectory(Guid.NewGuid().ToString("N")).FullName;t.GetField("home",flags).SetValue(null,dir);
var lines=Enumerable.Range(1,100).Select(i=>"2026-12-28 09:00:00\tOK\tC:\\demo\\test"+i+".wav").ToList();
lines.Add("2026-12-28 09:00:00\tOK\tbroken\0.wav");
File.WriteAllLines(Path.Combine(dir,"downloads6.txt"),lines);
try{using(var f=(Form)Activator.CreateInstance(t,true)){
f.Opacity=0;f.Show();t.GetMethod("BindMove82",flags).Invoke(f,null);Action<string> resize=key=>typeof(Form).GetMethod(key,BindingFlags.Instance|BindingFlags.NonPublic).Invoke(f,new object[]{EventArgs.Empty});resize("OnResizeBegin");t.GetMethod("FinishStart82",flags).Invoke(f,null);if(!(bool)t.GetField("pendingStart82",flags).GetValue(f))return 6;t.GetField("pendingStart82",flags).SetValue(f,false);resize("OnResizeEnd");t.GetMethod("Init080",flags).Invoke(f,null);
var nav=(Dictionary<string,Button>)t.GetField("nav080",flags).GetValue(f);
var panes=(Dictionary<string,Form>)t.GetField("panes080",flags).GetValue(f);
for(int i=0;i<30;i++){
nav["下载管理"].PerformClick();Application.DoEvents();
if(!panes["下载管理"].Visible)return 4;
nav["下载管理"].PerformClick();resize("OnResizeBegin");f.Location=new Point(30+i*3,60+i);f.Size=new Size(1100+i*5,720+i);Application.DoEvents();resize("OnResizeEnd");Application.DoEvents();
nav["文件搜索"].PerformClick();Application.DoEvents();}
Console.WriteLine("30 cycles passed");return 0;}}
catch(Exception ex){Console.WriteLine(ex.GetBaseException());return 1;}}}
