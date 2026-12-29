using System;
using System.Text;
using System.Linq;
using System.Windows.Forms;
using System.Diagnostics;
using System.Threading.Tasks;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows.Automation;
partial class OKFile {
 [DllImport("user32.dll")]static extern IntPtr GetForegroundWindow();
 [DllImport("user32.dll",CharSet=CharSet.Unicode)]static extern int GetClassName(IntPtr hwnd,StringBuilder buffer,int size);
 [DllImport("user32.dll")]static extern uint GetWindowThreadProcessId(IntPtr hwnd,out int pid);
 static IntPtr Explorer6(){
 var h=GetForegroundWindow();var name=new StringBuilder(128);GetClassName(h,name,128);return name.ToString()=="CabinetWClass"?h:IntPtr.Zero;}

 const string lookKey63="资源管理器空格预览";
 [StructLayout(LayoutKind.Sequential)]struct Gui63{public int size,flags;public IntPtr active,focus,capture,menu,move,caret;public int l,t,r,b;}
 [DllImport("user32.dll")]static extern bool GetGUIThreadInfo(uint id,ref Gui63 state);
 [DllImport("user32.dll")]static extern IntPtr GetParent(IntPtr h);
 static string Class63(IntPtr h){var b=new StringBuilder(128);GetClassName(h,b,128);return b.ToString();}
 static IntPtr View63(IntPtr h){
 if(h==IntPtr.Zero||Explorer6()!=h)return IntPtr.Zero;
 int pid;var info=new Gui63{size=Marshal.SizeOf(typeof(Gui63))};
 if(!GetGUIThreadInfo(GetWindowThreadProcessId(h,out pid),ref info)||info.focus==IntPtr.Zero||info.menu!=IntPtr.Zero||info.capture!=IntPtr.Zero||info.caret!=IntPtr.Zero)return IntPtr.Zero;
 var f=info.focus;string cls=Class63(f);if(cls!="DirectUIHWND"&&cls!="SysListView32"&&cls!="SHELLDLL_DefView")return IntPtr.Zero;
 for(int i=0;i<12&&f!=IntPtr.Zero&&f!=h;i++,f=GetParent(f))if(Class63(f)=="SHELLDLL_DefView")return f;
 return IntPtr.Zero;}
 [ComImport,Guid("6D5140C1-7436-11CE-8034-00AA006009FA"),InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
 interface Provider63{[PreserveSig]int QueryService(ref Guid service,ref Guid iid,[MarshalAs(UnmanagedType.Interface)]out ShellWindow63 window);}
 [ComImport,Guid("00000114-0000-0000-C000-000000000046"),InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
 interface ShellWindow63{[PreserveSig]int GetWindow(out IntPtr hwnd);}
 static bool Tab63(object w,IntPtr view){
 try{Guid service=new Guid("4C96BE40-915C-11CF-99D3-00AA004AE837"),iid=typeof(ShellWindow63).GUID;
 ShellWindow63 tab;IntPtr hwnd;if(((Provider63)w).QueryService(ref service,ref iid,out tab)!=0||tab==null)return false;
 try{if(tab.GetWindow(out hwnd)!=0||Class63(hwnd)!="ShellTabWindowClass")return false;
 for(int i=0;i<8&&view!=IntPtr.Zero;i++,view=GetParent(view))if(hwnd==view)return true;}
 finally{Marshal.ReleaseComObject(tab);}}catch{}return false;}
 static string Find63(IntPtr h,IntPtr view){
 dynamic shell=Activator.CreateInstance(Type.GetTypeFromProgID("Shell.Application"));
 try{string only=null;int tabs=0;foreach(dynamic w in shell.Windows()){
 try{if(unchecked((int)(long)w.HWND)!=unchecked((int)h.ToInt64()))continue;
 tabs++;bool active=Tab63((object)w,view);
 dynamic files=w.Document.SelectedItems();if(files.Count!=1){if(active)return null;continue;}
 string p=files.Item(0).Path;if(active)return p;only=p;}catch(COMException){}}
 return tabs==1?only:null;}finally{Marshal.FinalReleaseComObject(shell);}}
 bool space6,fetch6,warn63;IntPtr target6;ToolStripMenuItem switch63;
 void SetLook63(bool on){
 if(on)opts6.Add(lookKey63);else{opts6.Remove(lookKey63);Release6();}
 switch63.Checked=on;warn63=false;
 try{Write6("prefs6",opts6);}catch(Exception ex){MessageBox.Show(ex.Message);}
 if(page6!=null&&!page6.IsDisposed)foreach(var box in page6.Parent.Controls.OfType<CheckBox>())if(box.Text==lookKey63&&box.Checked!=on)box.Checked=on;}
 void Listen6(){
 switch63=new ToolStripMenuItem(lookKey63){Checked=opts6.Contains(lookKey63)};
 switch63.Click+=(s,e)=>SetLook63(!switch63.Checked);tray.ContextMenuStrip.Items.Insert(0,switch63);
 var pulse=new Timer{Interval=45};
 pulse.Tick+=(s,e)=>{
 if(!opts6.Contains(lookKey63)||halt){Release6();pulse.Interval=1000;return;}
 IntPtr h=Explorer6(),v=View63(h);
 if(v==IntPtr.Zero||target6!=v)Release6();
 pulse.Interval=v==IntPtr.Zero?160:45;if(v==IntPtr.Zero||space6)return;
 space6=RegisterHotKey(Handle,503,0x4000,previewKey7);target6=v;
 if(!space6)pulse.Interval=1000;if(!space6&&!warn63){warn63=true;Toast("预览键注册失败，请检查快捷键冲突。","文件预览");}};
 pulse.Start();FormClosed+=(s,e)=>{pulse.Dispose();Release6();};}
 void Release6(){if(space6){UnregisterHotKey(Handle,503);space6=false;}target6=IntPtr.Zero;}
 async void Selected6(){
 IntPtr h=Explorer6(),v=View63(h);if(fetch6||v==IntPtr.Zero||v!=target6||!opts6.Contains(lookKey63))return;
 fetch6=true;try{
 var task=new TaskCompletionSource<string>();var t=new System.Threading.Thread(()=>{try{task.TrySetResult(Find63(h,v));}catch(Exception e){task.TrySetException(e);}});
 t.IsBackground=true;t.SetApartmentState(System.Threading.ApartmentState.STA);t.Start();
 if(await Task.WhenAny(task.Task,Task.Delay(3500))!=task.Task)throw new IOException("资源管理器响应超时，请重试。");
 var path=await task.Task;
 if(IsDisposed||!opts6.Contains(lookKey63)||View63(h)!=v)return;
 if(String.IsNullOrEmpty(path)||!System.Text.RegularExpressions.Regex.IsMatch(path,@"^[A-Za-z]:\\")){Toast("请选中一个本地文件。多标签页识别失败时，请单独打开该文件夹。","文件预览");return;}
 Peek(path);
 }catch(Exception e){if(!IsDisposed)Toast(e.Message,"预览失败");}finally{fetch6=false;}}
 Process prev7;int preview080;
 static bool ClickFile080(string path){return !String.IsNullOrWhiteSpace(path)&&System.Text.RegularExpressions.Regex.IsMatch(path,@"(?i)\.(wav|mp4|m4v|mov|wmv|avi|mkv|webm|mp3|m4a|aac|flac|wma|ogg|png|bmp|jpg|jpeg|gif|tif|tiff|ico|webp)$");}
 void DownloadClick080(string p){if(ClickFile080(p))StartPeek080(p,true);}
 void Peek(string path){StartPeek080(path,false);}
 async void StartPeek080(string path,bool direct){
 int seq=++preview080;
 try{
 if(direct)await System.Threading.Tasks.Task.Delay(145);
 if(seq!=preview080||halt||IsDisposed)return;
 if(!File.Exists(path)){MessageBox.Show("原文件已移动或不可用。");return;}
 var old=prev7;
 if(old!=null){
 for(int i=0;i<35&&!old.HasExited;i++){
 if(seq!=preview080||halt||IsDisposed)return;
 old.Refresh();if(old.MainWindowHandle!=IntPtr.Zero)old.CloseMainWindow();
 await System.Threading.Tasks.Task.Delay(45);if(seq!=preview080)return;}
 if(!old.HasExited){MessageBox.Show("请先关闭上一个预览。");return;}
 old.Dispose();prev7=null;
 }
 if(seq!=preview080||halt||IsDisposed)return;
 prev7=Process.Start(new ProcessStartInfo(Application.ExecutablePath,(direct?"--download-look ":"--look ")+Q(path)){UseShellExecute=false});
 }catch(Exception e){if(seq==preview080&&!halt)MessageBox.Show(e.Message);}
 }
 void ClickList080(ListView lv,Func<int,string> path){
 bool drag=false;int down=-1;
 lv.MouseDown+=(s,e)=>{drag=false;var li=lv.GetItemAt(e.X,e.Y);down=e.Button==MouseButtons.Left&&li!=null?li.Index:-1;};
 lv.ItemDrag+=(s,e)=>drag=true;
 lv.MouseUp+=(s,e)=>{var li=lv.GetItemAt(e.X,e.Y);if(drag||e.Button!=MouseButtons.Left||li==null||li.Index!=down||e.Clicks>1||Control.ModifierKeys!=Keys.None)return;DownloadClick080(path(li.Index));};
 }
 static int Look6(string path,bool direct=false){
 Application.EnableVisualStyles();if(!File.Exists(path)){MessageBox.Show("请选择一个可读取的本地文件。","OKFile 预览");return 1;}
 using(var app=new OKFile()){if(path.EndsWith(".wav",StringComparison.OrdinalIgnoreCase))app.WaveWindow6(path,false,direct);else if(System.Text.RegularExpressions.Regex.IsMatch(path,@"(?i)\.(mp4|m4v|mov|wmv|avi|mkv|webm|mp3|m4a|aac|flac|wma|ogg)$"))app.Video64(path);else app.PeekWindow(path);}return 0;}
}



