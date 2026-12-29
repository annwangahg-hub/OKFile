using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;
using System.Threading;
class Release100 {
 [STAThread] static int Main(){
 var t=Assembly.LoadFrom("OKFile.exe").GetType("OKFile");
 var flags=BindingFlags.Static|BindingFlags.NonPublic|BindingFlags.Instance;
 string root=Directory.CreateDirectory(Guid.NewGuid().ToString()).FullName;
 var dir=Directory.CreateDirectory(Path.Combine(root,"音频 01")).FullName;
 var wave=Path.Combine(dir,"脚步.wav");
 using(var w=new BinaryWriter(File.Create(wave))){
 w.Write(0x46464952);w.Write(40);w.Write(0x45564157);w.Write(0x20746d66);w.Write(16);
 w.Write((short)1);w.Write((short)1);w.Write(48000);w.Write(96000);w.Write((short)2);w.Write((short)16);
 w.Write(0x61746164);w.Write(4);w.Write((short)16384);w.Write((short)-16384);}
 File.WriteAllText(Path.Combine(root,"test.RPP"),"  FILE \"音频 01\\脚步.wav\" 0\n");
 foreach(var path in new[]{dir,wave,wave+"2"}){
 bool blocked=false;
 try{t.GetMethod("Guard100",flags).Invoke(null,new object[]{new[]{root},new[]{path},CancellationToken.None});}
 catch(TargetInvocationException e){if(!(e.InnerException is IOException)||!e.InnerException.Message.Contains("test.RPP"))throw;blocked=true;}
 if(blocked!=(path!=wave+"2"))return 1;}
 var lua=(string)t.GetMethod("Sequential100",flags).Invoke(null,new object[]{new[]{wave,wave+"2"},"result",500});
 if(!lua.Contains("500/1000")||!lua.Contains("track,i-1")||lua.Contains("脚步")||lua.Contains("D_POSITION',cursor"))return 2;
 t.GetField("home",flags).SetValue(null,root);
 using(var app=(Form)Activator.CreateInstance(t,true)){
 for(int i=0;i<2;i++){
 var a=t.GetMethod("Cache7",flags).Invoke(app,new object[]{wave});
 foreach(var n in new[]{"peak","rms"})if((double)a.GetType().GetField(n).GetValue(a)!=0.5)return 3;}
 app.Opacity=0;app.Show();
 t.GetMethod("Quick",flags).Invoke(app,null);
 var f=(Form)t.GetField("quick",flags).GetValue(app);
 var list=f.Controls.OfType<ListView>().Single();
 if(!list.MultiSelect||list.ContextMenuStrip.Items.Count!=4)return 4;
 foreach(var b in f.Controls.OfType<FlowLayoutPanel>().Single().Controls.OfType<Button>()){
 Console.WriteLine(b.Text);if(new[]{"上一页","下一页","暂存","空格预览","复制路径","改名"}.Contains(b.Text))b.PerformClick();}
 f.Close();app.Close();}
 Console.WriteLine("RPP, WAV levels/cache, Lua and search PASS");return 0;}
}
