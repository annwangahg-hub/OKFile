using System;using System.Linq;using System.IO;using System.Reflection;using System.Windows.Forms;using System.Drawing;using System.Diagnostics;using System.Collections.Generic;
class Play124{
 [System.Runtime.InteropServices.DllImport("winmm.dll")]static extern uint waveOutGetNumDevs();
 static IEnumerable<Control> walk(Control a){foreach(Control c in a.Controls){yield return c;foreach(var k in walk(c))yield return k;}}
 static void tick(int ms){var sw=Stopwatch.StartNew();while(sw.ElapsedMilliseconds<ms){Application.DoEvents();System.Threading.Thread.Sleep(10);}}
 [STAThread]static int Main(string[] args){
 var t=Assembly.LoadFrom("OKFile.exe").GetType("OKFile");var flags=BindingFlags.Instance|BindingFlags.Static|BindingFlags.NonPublic;
 Application.SetUnhandledExceptionMode(UnhandledExceptionMode.ThrowException);
 string root=Path.GetFullPath("play");Directory.CreateDirectory(root);t.GetField("home",flags).SetValue(null,root);t.GetField("db",flags).SetValue(null,Path.Combine(root,"db"));
 if(args.Length>0){
 File.AppendAllText("event.txt",args[0]+" "+args[1]+Environment.NewLine);
 if(args[1].EndsWith(".mp4"))return 0;
 if(waveOutGetNumDevs()==0){
 // Exercise the real process switch with a closeable preview on hosts without an audio endpoint.
 using(var f135=new Form{Text="Headless WAV routing",ShowInTaskbar=true}){
 var limit=new Timer{Interval=15000};limit.Tick+=(s,e)=>f135.Close();
 f135.Shown+=(s,e)=>{File.WriteAllText("ready.txt","ready");limit.Start();};
 Application.Run(f135);limit.Dispose();return 0;}}
 var timer=new Timer{Interval=120};int n=0;timer.Tick+=(s,e)=>{n++;foreach(Form f in Application.OpenForms.Cast<Form>().ToArray()){
 f.Opacity=0;string clock=walk(f).OfType<Label>().Select(a=>a.Text).FirstOrDefault(v=>v.Contains(" / "));
 if(clock!=null)File.AppendAllText("positions.txt",clock+" "+walk(f).OfType<Button>().Any(b=>b.Text=="Ⅱ")+Environment.NewLine);
 if(n>22)f.Close();}if(n>40)Application.Exit();};timer.Start();
 return (int)t.GetMethod("Look6",flags).Invoke(null,new object[]{args[1],args[0]=="--download-look"});}
 Application.EnableVisualStyles();File.WriteAllText(Path.Combine(root,"auto64.txt"),"off");
 string wav=Path.Combine(root,"sound.wav");using(var w=new BinaryWriter(File.Create(wav))){w.Write(0x46464952);w.Write(480036);w.Write(0x45564157);w.Write(0x20746d66);w.Write(16);w.Write(65537);w.Write(48000);w.Write(96000);w.Write(1048578);w.Write(0x61746164);w.Write(480000);w.Write(new byte[480000]);}
 string mp4=Path.Combine(root,"clip.mp4");File.WriteAllText(mp4,"routing only");
 using(var a=(Form)Activator.CreateInstance(t,true)){
 a.Opacity=0;a.Show();a.Hide();a.Show();
 var l=new ListView{View=View.Details,FullRowSelect=true,Width=320,Height=200};a.Controls.Add(l);l.BringToFront();l.Columns.Add("name",300);l.Items.Add("sound.wav");l.Items.Add("clip.mp4");tick(100);
 t.GetMethod("ClickList080",flags).Invoke(a,new object[]{l,new Func<int,string>(i=>i==0?wav:mp4)});
 Action<int,int,MouseButtons> click=(i,k,b)=>{var r=l.Items[i].Bounds;Console.WriteLine("Click row {0} hit={1} modifiers={2}",i,l.GetItemAt(12,r.Top+5)==l.Items[i],Control.ModifierKeys);foreach(var m in new[]{"OnMouseDown","OnMouseUp"})typeof(ListView).GetMethod(m,flags).Invoke(l,new object[]{new MouseEventArgs(b,k,12,r.Top+5,0)});tick(80);};
 click(0,1,MouseButtons.Right);if(File.Exists("event.txt"))return 3;
 click(0,1,MouseButtons.Left);click(0,2,MouseButtons.Left);
 for(int i=0;i<100&&!File.Exists("ready.txt")&&!File.Exists("positions.txt");i++)tick(80);
 tick(800);if(!File.Exists("event.txt")||File.ReadAllLines("event.txt").Length!=1)return 4;
 click(1,1,MouseButtons.Left);for(int i=0;i<90&&File.ReadAllLines("event.txt").Length<2;i++)tick(80);
 Console.WriteLine("Events: "+File.ReadAllText("event.txt")+" Outputs: "+waveOutGetNumDevs());
 if(File.ReadAllLines("event.txt").Length!=2||!File.ReadAllLines("event.txt")[1].EndsWith(".mp4"))return 5;
 if(waveOutGetNumDevs()==0&&File.Exists("ready.txt")&&File.ReadAllLines("event.txt")[0].StartsWith("--download-look ")){
 Console.WriteLine("PASS preview routing. SKIP playback clock: no Windows audio endpoint.");return 0;}
 if(!File.Exists("positions.txt")||!File.ReadAllLines("positions.txt").Any(v=>!v.StartsWith("00:00.000")&&v.EndsWith("True")))return 6;
 return 0;}}}
