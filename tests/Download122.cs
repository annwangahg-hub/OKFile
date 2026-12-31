using System;using System.IO;using System.Reflection;using System.Linq;using System.Windows.Forms;using System.Drawing;using System.Collections.Generic;
class Download122 {
[System.Runtime.InteropServices.DllImport("user32.dll")]static extern bool IsWindowVisible(IntPtr h);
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
using(var app=(Form)Activator.CreateInstance(t,true)){
app.Opacity=0;app.Show();Application.DoEvents();
 // STARTF_USESHOWWINDOW can suppress the first Show in the hidden test runner.
 if(!app.Visible || !IsWindowVisible(app.Handle)){app.Hide();app.Show();Application.DoEvents();}
Func<string,object> get=n=>t.GetField(n,flags).GetValue(app);
t.GetField("notifyZip",flags).SetValue(app,true);
Action<string> ask=n=>t.GetMethod("Ask713",flags).Invoke(app,new object[]{Path.Combine(dir,n)});
ask("甲.wav");Application.DoEvents();var tip=(Form)get("prompt122");tip.Opacity=0;
System.Threading.Thread.Sleep(650);Application.DoEvents();
ask("乙.mp4");ask("甲.WAV");ask("skip.txt");ask("丙.wav");Application.DoEvents();
var paths=((List<string>)get("pending122")).ToArray();
if(get("prompt122")!=tip||paths.Length!=3||!tip.Controls.OfType<Label>().Single().Text.Contains("甲.wav → 乙.mp4 → 丙.wav"))throw new Exception("batch");
var buttons=tip.Controls.OfType<FlowLayoutPanel>().Single().Controls.OfType<Button>().ToArray();
if(buttons.Count(b=>b.Text=="打开")!=1||buttons.Any(b=>b.Text=="预览"))throw new Exception("open action");
int gap=(int)t.GetMethod("DownloadGap122",flags).Invoke(null,new object[]{paths.Length});
if(gap!=0)throw new Exception("gap");
var lua=(string)t.GetMethod("Sequential100",flags).Invoke(null,new object[]{paths,"result",gap});File.WriteAllText("actual.lua",lua);
tip.Controls.OfType<FlowLayoutPanel>().Single().Controls.OfType<Button>().Single(x=>x.Text=="否").PerformClick();
Application.DoEvents();if(get("prompt122")!=null||((List<string>)get("pending122")).Count!=0)throw new Exception("cancel");
ask("test.mp4");if(((List<string>)get("pending122")).Count!=1)throw new Exception("next");((Form)get("prompt122")).Close();
Console.WriteLine("PASS ordered media, dedup, decline, reset");return 0;}}}
