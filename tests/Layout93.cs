using System;using System.Windows.Forms;using System.Reflection;using System.IO;using System.Linq;using System.Collections;
class Layout93{
 [System.Runtime.InteropServices.DllImport("user32.dll")]static extern IntPtr GetActiveWindow();
 [System.Runtime.InteropServices.DllImport("user32.dll",CharSet=System.Runtime.InteropServices.CharSet.Unicode)]static extern int GetWindowText(IntPtr hwnd,System.Text.StringBuilder text,int max);
 [System.Runtime.InteropServices.DllImport("user32.dll",CharSet=System.Runtime.InteropServices.CharSet.Unicode)]static extern IntPtr FindWindowEx(IntPtr h,IntPtr last,string cls,string caption);
 [System.Runtime.InteropServices.DllImport("user32.dll")]static extern bool PostMessage(IntPtr h,int msg,IntPtr w,IntPtr l);
 static string Caption(IntPtr h){var text=new System.Text.StringBuilder(2000);GetWindowText(h,text,2000);return text.ToString();}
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
 try{
 call("Init080");t.GetField("building080",flags).SetValue(f,true);call("Setup");
 var d=(Form)((IDictionary)field("panes080"))["设置"];
 foreach(float size in new[]{9f,12f,15f}){
 d.Font=new System.Drawing.Font(f.Font.FontFamily,size);
 foreach(int width in new[]{280,340,560,960,1280}){
 d.ClientSize=new System.Drawing.Size(width,600);Application.DoEvents();
 var buttons=d.Controls.OfType<Button>().ToArray();
 if(buttons.Length!=3)throw new Exception("count");
 foreach(var b in buttons){
 if(b.Right>d.ClientSize.Width||b.Left<0||b.Width<TextRenderer.MeasureText(b.Text,b.Font).Width||d.Controls.Cast<Control>().Any(k=>k!=b&&k.Bounds.IntersectsWith(b.Bounds)))throw new Exception(size+" "+width+" "+b.Text+" "+b.Bounds);
 }
 Console.WriteLine(size+" "+width+" "+buttons.Last().Bounds);
 }}
 foreach(var p in new[]{"中文 路径.WAV","测试.mid","a.mp4","aa.exe","aa.wav.txt"}){
 if((bool)t.GetMethod("Importable",flags).Invoke(null,new object[]{p})==p.StartsWith("aa"))throw new Exception(p);}
 if(!((string[])field("verbs")).Last().EndsWith("OKFileReaper093"))throw new Exception("verb");

 var dir=Directory.CreateDirectory(Path.Combine(root,"commands")).FullName;
 string x=Path.Combine(root,"中文 素材.wav"),y=Path.Combine(root,"音效.mid");File.WriteAllText(x,"test");File.WriteAllText(y,"test");
 int n=0;foreach(string file in new[]{x,y,x}){
 string cmd=Path.Combine(dir,(n++)+".cmdfile");File.WriteAllLines(cmd,new[]{"--reaper",file});File.SetLastWriteTimeUtc(cmd,DateTime.UtcNow.AddSeconds(-2));}
 string prompt="";using(var timer=new Timer{Interval=80}){
 timer.Tick+=(s,e)=>{var h=GetActiveWindow();if(Caption(h)!="确认导入")return;
 IntPtr item=IntPtr.Zero;while((item=FindWindowEx(h,item,"Static",null))!=IntPtr.Zero)prompt+=Caption(item);
 PostMessage(h,0x111,(IntPtr)7,IntPtr.Zero);};
 timer.Start();call("Commands");timer.Stop();}
 Console.WriteLine(prompt);
 if(!prompt.Contains("2 个素材")||!prompt.Contains("中文 素材.wav")||!prompt.Contains("音效.mid")||Directory.GetFiles(dir).Length!=0)throw new Exception("batch cancel");
 Console.WriteLine("PASS");return 0;
 }catch(Exception ex){Console.WriteLine(ex);return 1;}
 }}}

