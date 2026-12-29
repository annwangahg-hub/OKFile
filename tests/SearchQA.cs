using System;using System.Collections;using System.IO;using System.Reflection;using System.Linq;using System.Windows.Forms;using System.Diagnostics;
class SearchQA{
 static void tick(int n){var w=Stopwatch.StartNew();while(w.ElapsedMilliseconds<n){Application.DoEvents();System.Threading.Thread.Sleep(8);}}
 [STAThread]static int Main(){
 Application.EnableVisualStyles();Application.SetUnhandledExceptionMode(UnhandledExceptionMode.ThrowException);
 var t=Assembly.LoadFrom("OKFile.exe").GetType("OKFile");var flags=BindingFlags.Instance|BindingFlags.Static|BindingFlags.NonPublic;
 var dir=Directory.CreateDirectory(Guid.NewGuid().ToString()).FullName;t.GetField("home",flags).SetValue(null,dir);
 using(var a=(Form)Activator.CreateInstance(t,true)){
 a.Opacity=0;a.Show();var all=(IList)t.GetField("all",flags).GetValue(a);
 var item=t.GetNestedType("Item",BindingFlags.NonPublic);
 for(int i=0;i<1003;i++) all.Add(Activator.CreateInstance(item,new object[]{Path.Combine(dir,i<1000?"脚步 "+i.ToString("0000")+".wav":i==1000?"脚步 其他.mp3":i==1001?"readme.txt":"背景.wav"),(long)(i+1),DateTime.Now}));
 t.GetMethod("Quick",flags).Invoke(a,null);
 var f=(Form)t.GetField("quick",flags).GetValue(a);
 var q=f.Controls.OfType<TextBox>().Single();var l=f.Controls.OfType<ListView>().Single();
 f.Controls.OfType<CheckBox>().Single().Checked=false;
 var bar=f.Controls.OfType<FlowLayoutPanel>().Single();
 Action<string> click=s=>{bar.Controls.OfType<Button>().Single(b=>b.Text==s).PerformClick();tick(550);};
 int failed=0;
 Action<string,int> check=(s,n)=>{Console.WriteLine(s+" got="+l.Items.Count+" expected="+n);if(l.Items.Count!=n)failed++;};
 Action<string,int> search=(s,n)=>{q.Text=s;tick(550);check(s,n);};
 search("脚步 0234",1);search("*.txt",1);search("ext:wav size:>999b",2);search("脚步 -ext:wav",1);
 search("不存在",0);search("ext:wav",1000);click("下一页");check("page2",1);click("上一页");check("page1",1000);
 for(int i=0;i<30;i++)q.Text="脚步 "+i;
 search("背景",1);search("脚步 ext:wav",1000);if(bar.Controls.OfType<Button>().Single(b=>b.Text=="下一页").Enabled)failed++;click("下一页");check("exact1000 next",1000);
 q.Text="";tick(250);check("empty",0);f.Close();a.Close();return failed;}}}

