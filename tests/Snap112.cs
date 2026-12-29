using System;using System.Reflection;using System.IO;using System.Linq;using System.Windows.Forms;using System.Collections.Generic;using System.Diagnostics;using System.Drawing;
class Pages112{static void snap(Form app,string name){using(var b=new Bitmap(app.Width,app.Height)){app.DrawToBitmap(b,new Rectangle(0,0,b.Width,b.Height));b.Save(name+".png",System.Drawing.Imaging.ImageFormat.Png);}}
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
 typeof(Control).GetMethod("OnDragDrop",flags).Invoke(grid,new object[]{new DragEventArgs(data,0,0,0,DragDropEffects.Copy,DragDropEffects.Copy)});for(int z=0;z<12&&grid.VirtualListSize==0;z++){tick(350);Console.WriteLine(ui.OfType<Label>().Last().Text);}Console.WriteLine(String.Join(" / ",ui.OfType<Label>().Select(c=>c.Text)));
 check(grid.VirtualListSize==2,"drop "+grid.VirtualListSize);
 mode.SelectedIndex=7;field.Text="same";tick(400);
 check(!button("执行改名").Enabled&&grid.Items[0].SubItems[2].Text.Contains("重名"),"collision");
 mode.SelectedIndex=1;field.Text="VO_";button("加入规则").PerformClick();mode.SelectedIndex=6;button("加入规则").PerformClick();tick(450);
 check(button("执行改名").Enabled&&grid.Items[0].SubItems[1].Text.StartsWith("VO_")&&grid.Items[0].SubItems[1].Text.EndsWith("001.wav"),"stack "+grid.Items[0].SubItems[1].Text);
 pre.Text="voice";button("保存方案").PerformClick();button("清空规则").PerformClick();button("载入").PerformClick();tick(430);
 check(grid.Items[0].SubItems[1].Text.EndsWith("001.wav")&&File.Exists(x)&&File.Exists(y),"preset or premature rename");
 snap(app,"rename");Console.WriteLine("PASS drop, collision, stack, preset");
 var plan=t.GetMethod("Plan",flags);var commit=t.GetMethod("Commit",flags);var add=t.GetMethod("Previous",flags);
 var item=t.GetNestedType("Item",BindingFlags.NonPublic);var files=(System.Collections.IList)Activator.CreateInstance(typeof(List<>).MakeGenericType(item));
 files.Add(Activator.CreateInstance(item,new object[]{new FileInfo(x)}));
 Func<object,int,string> fn=(o,i)=>"VO_01";
 var ready=plan.Invoke(app,new object[]{files,fn});commit.Invoke(app,new object[]{ready,false});
 check(!File.Exists(x)&&File.Exists(Path.Combine(dir,"VO_01.wav")),"commit");
 commit.Invoke(app,new object[]{add.Invoke(app,null),true});check(File.ReadAllText(x)=="A"&&File.ReadAllText(y)=="B","undo");Console.WriteLine("PASS commit and undo");
 go("快捷键");var keys=panes["快捷键"];var query=walk(keys).OfType<TextBox>().Single(b=>b.Name=="findKeys");
 snap(app,"keys");query.Text="REAPER";tick(130);check(walk(keys).OfType<CheckBox>().Count(b=>b.Visible)==1,"filter");
 query.Text="";tick(80);check(walk(keys).OfType<CheckBox>().Count(b=>b.Visible)==12,"clear");
 for(int j=0;j<6;j++){go("批量改名");check(grid.VirtualListSize==2,"selection");go("快捷键");}
 check(!(bool)t.GetField("editing110",flags).GetValue(app),"paused");
 Console.WriteLine("PASS key filter and switch");app.Close();}
 return 0;}catch(Exception ex){Console.WriteLine(ex);return 1;}}}



