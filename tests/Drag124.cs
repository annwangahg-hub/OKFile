using System;using System.Linq;using System.IO;using System.Reflection;using System.Windows.Forms;using System.Drawing;using System.Diagnostics;using System.Collections.Generic;
class Play124{
 static IEnumerable<Control> walk(Control a){foreach(Control c in a.Controls){yield return c;foreach(var k in walk(c))yield return k;}}
 static void tick(int ms){var sw=Stopwatch.StartNew();while(sw.ElapsedMilliseconds<ms){Application.DoEvents();System.Threading.Thread.Sleep(10);}}
 [STAThread]static int Main(string[] args){
 var t=Assembly.LoadFrom("OKFile.exe").GetType("OKFile");var flags=BindingFlags.Instance|BindingFlags.Static|BindingFlags.NonPublic;
 Application.SetUnhandledExceptionMode(UnhandledExceptionMode.ThrowException);
 string root=Path.GetFullPath("drag-play");Directory.CreateDirectory(root);t.GetField("home",flags).SetValue(null,root);t.GetField("db",flags).SetValue(null,Path.Combine(root,"db"));
 if(args.Length>0){
 File.AppendAllText("drag-event.txt",args[0]+" "+args[1]+Environment.NewLine);
 if(args[1].EndsWith(".mp4"))return 0;
 var timer=new Timer{Interval=120};int n=0;timer.Tick+=(s,e)=>{n++;foreach(Form f in Application.OpenForms.Cast<Form>().ToArray()){
 f.Opacity=0;string clock=walk(f).OfType<Label>().Select(a=>a.Text).FirstOrDefault(v=>v.Contains(" / "));
 if(clock!=null)File.AppendAllText("drag-positions.txt",clock+" "+walk(f).OfType<Button>().Any(b=>b.Text=="Ⅱ")+Environment.NewLine);
 if(n>22)f.Close();}if(n>40)Application.Exit();};timer.Start();
 return (int)t.GetMethod("Look6",flags).Invoke(null,new object[]{args[1],args[0]=="--download-look"});}
 Application.EnableVisualStyles();File.WriteAllText(Path.Combine(root,"auto64.txt"),"off");
 string wav=Path.Combine(root,"sound.wav");using(var w=new BinaryWriter(File.Create(wav))){w.Write(0x46464952);w.Write(480036);w.Write(0x45564157);w.Write(0x20746d66);w.Write(16);w.Write(65537);w.Write(48000);w.Write(96000);w.Write(1048578);w.Write(0x61746164);w.Write(480000);w.Write(new byte[480000]);}
 string mp4=Path.Combine(root,"clip.mp4");File.WriteAllText(mp4,"routing only");
 using(var a=(Form)Activator.CreateInstance(t,true)){
 a.Opacity=0;a.Show();a.Hide();a.Show();
 var l=new ListView{View=View.Details,FullRowSelect=true,Width=320,Height=200};a.Controls.Add(l);l.BringToFront();l.Columns.Add("name",300);l.Items.Add("sound.wav");l.Items.Add("clip.mp4");tick(100);
 t.GetMethod("ClickList080",flags).Invoke(a,new object[]{l,new Func<int,string>(i=>i==0?wav:mp4)});
 Action<int,int,MouseButtons> click=(i,k,b)=>{var r=l.Items[i].Bounds;foreach(var m in new[]{"OnMouseDown","OnMouseUp"})typeof(ListView).GetMethod(m,flags).Invoke(l,new object[]{new MouseEventArgs(b,k,12,r.Top+5,0)});tick(80);};
  l.Items[0].Selected=true;l.Items[1].Selected=true;
 click(0,1,MouseButtons.Left);tick(350);
 if((int)t.GetField("preview080",flags).GetValue(a)!=0)return 11;
 l.Items[1].Selected=false;
 var mouse=new MouseEventArgs(MouseButtons.Left,1,12,l.Items[0].Bounds.Top+4,0);
 typeof(ListView).GetMethod("OnMouseDown",flags).Invoke(l,new object[]{mouse});
 typeof(ListView).GetMethod("OnItemDrag",flags).Invoke(l,new object[]{new ItemDragEventArgs(MouseButtons.Left,l.Items[0])});
 typeof(ListView).GetMethod("OnMouseUp",flags).Invoke(l,new object[]{mouse});
 tick(350);if((int)t.GetField("preview080",flags).GetValue(a)!=0)return 12;
 Console.WriteLine("PASS multiselect drag");
 l.Items.Clear();l.VirtualMode=true;l.RetrieveVirtualItem+=(o,e)=>e.Item=new ListViewItem(e.ItemIndex==0?"sound.wav":"clip.mp4");l.VirtualListSize=2;tick(100);
click(0,1,MouseButtons.Right);if(File.Exists("drag-event.txt"))return 3;
 click(0,1,MouseButtons.Left);click(0,2,MouseButtons.Left);
 for(int i=0;i<100&&!File.Exists("drag-positions.txt");i++)tick(80);
 tick(800);if(!File.Exists("drag-event.txt")||File.ReadAllLines("drag-event.txt").Length!=1)return 4;
 click(1,1,MouseButtons.Left);for(int i=0;i<90&&File.ReadAllLines("drag-event.txt").Length<2;i++)tick(80);
 if(File.ReadAllLines("drag-event.txt").Length!=2||!File.ReadAllLines("drag-event.txt")[1].EndsWith(".mp4"))return 5;
 if(!File.Exists("drag-positions.txt")||!File.ReadAllLines("drag-positions.txt").Any(v=>!v.StartsWith("00:00.000")&&v.EndsWith("True")))return 6;
 return 0;}}}


