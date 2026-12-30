using System;using System.Linq;using System.IO;using System.IO.Compression;using System.Collections;using System.Collections.Generic;using System.Windows.Forms;using System.Reflection;using System.Threading;using System.Diagnostics;
class Star90{
static Type t;static Form app;static BindingFlags flags=BindingFlags.Instance|BindingFlags.NonPublic|BindingFlags.Static;
static object run(string name,params object[] args){return t.GetMethod(name,flags).Invoke(app,args);}
static string value(object row,string key){return (string)row.GetType().GetField(key).GetValue(row);}
static void check(bool ok,string name){if(!ok)throw new Exception(name);Console.WriteLine("PASS "+name);}
static void tick(int duration){var sw=Stopwatch.StartNew();while(sw.ElapsedMilliseconds<duration){Application.DoEvents();Thread.Sleep(10);}}
static void pack(string path,params string[] fields){using(var file=File.Create(path))using(var zip=new ZipArchive(file,ZipArchiveMode.Create))for(int i=0;i<fields.Length;i+=2)using(var w=new StreamWriter(zip.CreateEntry(fields[i]).Open()))w.Write(fields[i+1]);}
static void wav(string path,int rate){using(var w=new BinaryWriter(File.Create(path))){w.Write(0x46464952);w.Write(42);w.Write(0x45564157);w.Write(0x20746d66);w.Write(16);w.Write(65537);w.Write(rate);w.Write(rate*3);w.Write(1572867);w.Write(0x61746164);w.Write(6);w.Write(new byte[6]);}}
[STAThread]static int Main(){
Application.EnableVisualStyles();Application.SetUnhandledExceptionMode(UnhandledExceptionMode.ThrowException);
try{
t=Assembly.LoadFrom("OKFile.exe").GetType("OKFile");var home=Directory.CreateDirectory(Guid.NewGuid().ToString("N")).FullName;t.GetField("home",flags).SetValue(null,home);
app=(Form)Activator.CreateInstance(t,true);app.Opacity=0;app.Show();tick(20);
var ct=CancellationToken.None;var a=Directory.CreateDirectory(home+"\\new").FullName;var b=Directory.CreateDirectory(home+"\\old").FullName;
wav(a+"\\001.wav",48000);wav(a+"\\002.wav",44100);wav(b+"\\001.wav",44100);wav(b+"\\003.wav",48000);
File.WriteAllText(a+"\\bad.wav","corrupt");Directory.CreateDirectory(a+"\\sub");wav(a+"\\sub\\001.wav",48000);
var x=home+"\\test.xlsx";pack(x,"xl/workbook.xml","<workbook xmlns:r='rel'><sheets><sheet r:id='r1'/></sheets></workbook>","xl/_rels/workbook.xml.rels","<Relationships><Relationship Id='r1' Target='worksheets/sheet2.xml'/></Relationships>","xl/sharedStrings.xml","<sst><si><t>001</t></si></sst>","xl/worksheets/sheet2.xml","<worksheet><sheetData><row><c r='B1' t='inlineStr'><is><t>ID</t></is></c></row><row><c r='B2' t='s'><v>0</v></c></row><row><c r='B3'><v>123</v></c></row></sheetData></worksheet>");
Func<int,string,string[]> test=(k,path)=>((IEnumerable)run("Audio90",k,a,path,"B",48000,24,1,ct)).Cast<object>().Select(row=>value(row,"group")).ToArray();
var r=test(5,"");check(r.Count(i=>i=="通过")==2&&r.Contains("规格不符")&&r.Contains("需检查"),"27");
r=test(6,x);check(r.Contains("缺录")&&r.Contains("多交")&&r.Contains("重复录音"),"28 xlsx");
File.WriteAllText(x+".csv","name,ID\r\nfoo,002\r\nbar,002");check(test(6,x+".csv").Contains("表内重复"),"28 CSV");
r=test(7,b);check(r.Contains("已替换")&&r.Contains("新增")&&r.Contains("缺少"),"31");
check((string)run("DesktopGroup90",a+"\\001.wav")=="音频与工程","01");
File.WriteAllText(home+"\\temp90.txt",a+"\\001.wav\t"+DateTime.UtcNow.AddDays(-9).Ticks);check(((IEnumerable)run("Temporary90",7)).Cast<object>().Any(i=>value(i,"group")=="到期"),"04");
var history=new[]{"2026-12-21 12:00:00\t改名\tC:\\old.wav\tC:\\new.wav","2026-12-21 12:01:00\t移动\tC:\\new.wav\t"+a+"\\001.wav"};
var tr=(IList)run("History90",history,new string[0],true,"",0);check(value(tr[1],"path")==a+"\\001.wav","07");
check(((IList)run("History90",history,new string[0],false,"C:\\",0)).Count==2,"08");
run("Pin6",a,"MistyRose");check(File.ReadAllText(home+"\\pins6.txt").Contains(a),"12");
var wx=home+"\\WXWork";foreach(var m in new[]{"2026-01","2026-10","2026-12"}){var d=Directory.CreateDirectory(wx+"\\123\\Cache\\File\\"+m);wav(d.FullName+"\\test.wav",48000);}
var inbox=(IList)run("Inbox90",new[]{wx},new string[0],new string[0],true,false,ct);check(inbox.Count==3,"17");
var handled=new[]{value(inbox[0],"key")};check(((IList)run("Inbox90",new[]{wx},new string[0],handled,false,false,ct)).Count==2,"22");
var archive=home+"\\kit.zip";pack(archive,"kit/sample.txt","sound");string output=(string)run("ExtractZip",archive);check(File.Exists(output+"\\sample.txt")&&File.Exists(archive),"18");
File.WriteAllText(home+"\\wx90.txt",wx);run("Init080");for(int j=0;j<2;j++){foreach(int k in new[]{5,6,7,3,2,8,4,9,0,1}){run("Panel90",k);var f=(Form)t.GetField("desk90",flags).GetValue(app);f.Opacity=0;tick(250);
var grid=f.Controls.OfType<DataGridView>().Single();
var buttons=f.Controls.OfType<FlowLayoutPanel>().SelectMany(panel=>panel.Controls.OfType<Button>()).ToArray();
Action<string> click=txt=>{buttons.Single(btn=>btn.Text==txt).PerformClick();tick(320);};
Audit128.Check(buttons,"工作台 "+k);File.AppendAllLines("buttons.txt",buttons.Select(control=>"工作台 "+k+" | "+control.Text));click("刷新");
if(k==9){
check(grid.RowCount==3,"inbox initial");
grid.Rows[0].Selected=true;click("标为已处理");check(grid.RowCount==2,"inbox mark");
f.Controls.OfType<FlowLayoutPanel>().SelectMany(panel=>panel.Controls.OfType<CheckBox>()).Single().Checked=true;tick(300);
check(grid.RowCount==3,"inbox show done");
grid.ClearSelection();for(int z=0;z<3;z++)if((string)grid.Rows[z].Cells[0].Value=="已处理")grid.Rows[z].Selected=true;
click("恢复待处理");check(File.ReadAllLines(home+"\\done90.txt").Length==0,"inbox restore");
}
if(k==4){check(grid.RowCount==3,"WX grid");var search=f.Controls.OfType<FlowLayoutPanel>().SelectMany(panel=>panel.Controls.OfType<TextBox>()).Single();search.Text="2026-01";tick(100);check(grid.RowCount==1,"filter month");search.Clear();}
if(k==1){var file=Path.Combine(a,"001.wav");if(j==0){grid.ClearSelection();for(int z=0;z<grid.RowCount;z++)if((string)grid.Rows[z].Cells[4].Value==file)grid.Rows[z].Selected=true;click("移出临时列表");check(File.Exists(file)&&File.ReadAllLines(home+"\\temp90.txt").Length==0,"temp remove");}}
if(k==8)check(grid.RowCount==1,"pin saved");
click("停止");check(f.Visible&&((ComboBox)t.GetField("pages90",flags).GetValue(app)).SelectedIndex==k,"page "+k);}((Form)t.GetField("desk90",flags).GetValue(app)).Close();tick(100);}
app.Close();return 0;
}catch(Exception ex){Console.WriteLine(ex.GetBaseException());return 9;}}}
class Audit128 {
 static bool Wired(ButtonBase b){
 if(b is CheckBox || b is RadioButton)return true;
 var flags=BindingFlags.NonPublic|BindingFlags.Static|BindingFlags.Instance;
 var key=typeof(Control).GetField("EventClick",flags).GetValue(null);
 var bag=(System.ComponentModel.EventHandlerList)typeof(System.ComponentModel.Component).GetProperty("Events",flags).GetValue(b,null);
 return bag[key]!=null||DialogResult128(b);
 }
 static bool DialogResult128(ButtonBase b){return b is Button&&((Button)b).DialogResult!=DialogResult.None;}
 public static void Check(IEnumerable<ButtonBase> buttons,string page){
 foreach(var b in buttons.Where(x=>x.Visible)){
 var rect=b.RectangleToScreen(b.ClientRectangle);
 bool scroll=false;
 for(Control p=b.Parent;p!=null;p=p.Parent){
 if(p is ScrollableControl&&((ScrollableControl)p).AutoScroll)scroll=true;
 rect=System.Drawing.Rectangle.Intersect(rect,p.RectangleToScreen(p.ClientRectangle));
 }
 string name=page+" | "+b.Text.Trim().Replace("\r"," ").Replace("\n"," ");
 File.AppendAllText("audit128.txt",name+"\t"+(Wired(b)?"wired":"MISSING")+"\t"+(b.Enabled?"on":"off")+"\t"+(rect.Width<5||rect.Height<5?(scroll?"scroll":"HIDDEN"):"visible")+"\t"+b.GetType().Name+Environment.NewLine);
 }}
}
