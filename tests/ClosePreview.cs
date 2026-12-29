using System;using System.Reflection;using System.IO;using System.Linq;using System.Windows.Forms;using System.Collections.Generic;using System.Diagnostics;using System.Drawing;
class Pages112{
 static IEnumerable<Control> walk(Control c){foreach(Control child in c.Controls){yield return child;foreach(var k in walk(child))yield return k;}}
 static void tick(int n){var sw=Stopwatch.StartNew();while(sw.ElapsedMilliseconds<n){Application.DoEvents();System.Threading.Thread.Sleep(6);}}
 static void check(bool test,string msg){if(!test)throw new Exception(msg);}
 [STAThread]static int Main(){try{
 Application.EnableVisualStyles();Application.SetUnhandledExceptionMode(UnhandledExceptionMode.ThrowException);
 var t=Assembly.LoadFrom("OKFile.exe").GetType("OKFile");var flags=BindingFlags.NonPublic|BindingFlags.Instance|BindingFlags.Static;
 var home=Directory.CreateDirectory(Guid.NewGuid().ToString()).FullName;
 t.GetField("home",flags).SetValue(null,home);t.GetField("db",flags).SetValue(null,Path.Combine(home,"catalog.bin"));
 using(var app=(Form)Activator.CreateInstance(t,true)){
 app.Opacity=0;app.Show();tick(90);t.GetField("hot",flags).SetValue(app,false);
 t.GetMethod("Init080",flags).Invoke(app,null);app.ClientSize=new Size(1240,820);tick(100);
 var nav=(Dictionary<string,Button>)t.GetField("nav080",flags).GetValue(app);
 var panes=(Dictionary<string,Form>)t.GetField("panes080",flags).GetValue(app);
 Action<string> go=k=>{nav[k].PerformClick();tick(90);check(panes[k].Visible&&!panes[k].TopLevel,"pane "+k);};
 go("批量改名");var page=panes["批量改名"];var ui=walk(page).ToArray();
 Func<string,Button> button=name=>ui.OfType<Button>().Single(b=>b.Text==name);
 var mode=ui.OfType<ComboBox>().Single(b=>b.Name=="mode");var pre=ui.OfType<ComboBox>().Single(b=>b.Name=="preset");
 var field=ui.OfType<TextBox>().Single(b=>b.Name=="argA");
 var grid=ui.OfType<ListView>().Single();
 var dir=Directory.CreateDirectory(Path.Combine(home,"files")).FullName;
 var x=Path.Combine(dir,"音效A.wav");var y=Path.Combine(dir,"音效B.wav");File.WriteAllText(x,"A");File.WriteAllText(y,"B");
 var data=new DataObject(DataFormats.FileDrop,new[]{dir,x});
 typeof(Control).GetMethod("OnDragDrop",flags).Invoke(grid,new object[]{new DragEventArgs(data,0,0,0,DragDropEffects.Copy,DragDropEffects.Copy)});
for(int i=0;i<80;i++){field.Text="fx"+i;tick(4);}
tick(600);check(grid.VirtualListSize==2,"preview timeout");
for(int j=0;j<12;j++){field.Text="fx"+j;nav["快捷键"].PerformClick();tick(30);nav["批量改名"].PerformClick();tick(25);}
field.Text="last";tick(10);app.Dispose();tick(1000);check(app.IsDisposed,"dispose");}
return 0;}catch(Exception ex){Console.WriteLine(ex);return 1;}}}
