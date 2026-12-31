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
 static string[] Find63(IntPtr h,IntPtr view){
 dynamic shell=Activator.CreateInstance(Type.GetTypeFromProgID("Shell.Application"));
 try{string[] only=null;int tabs=0;foreach(dynamic w in shell.Windows()){
 try{if(unchecked((int)(long)w.HWND)!=unchecked((int)h.ToInt64()))continue;
 tabs++;bool active=Tab63((object)w,view);
 dynamic files=w.Document.SelectedItems();if(files.Count<1||files.Count>500){if(active)return null;continue;}
 int count=files.Count;var p=new string[count];for(int j=0;j<count;j++)p[j]=files.Item(j).Path;if(active)return p;only=p;}catch(COMException){}}
 return tabs==1?only:null;}finally{Marshal.FinalReleaseComObject(shell);}}
 bool fetch6,warn63;IntPtr target6;ToolStripMenuItem switch63;
 void SetLook63(bool on){
 if(on)opts6.Add(lookKey63);else opts6.Remove(lookKey63);Sync110();
 look127=on;switch63.Checked=on;warn63=false;
 try{Write6("prefs6",opts6);}catch(Exception ex){MessageBox.Show(ex.Message);}
 if(page6!=null&&!page6.IsDisposed)foreach(var box in page6.Parent.Controls.OfType<CheckBox>())if(box.Text==lookKey63&&box.Checked!=on)box.Checked=on;}
 void Listen6(){
 switch63=new ToolStripMenuItem("资源管理器快速预览"){Checked=opts6.Contains(lookKey63)};
 switch63.Click+=(s,e)=>SetLook63(!switch63.Checked);tray.ContextMenuStrip.Items.Insert(0,switch63);
 var pulse=new Timer{Interval=100};
 pulse.Tick+=(s,e)=>{Refresh110();pulse.Interval=target6==IntPtr.Zero?(Visible?160:250):55;};
 pulse.Start();FormClosed+=(s,e)=>{pulse.Dispose();Clear110();};}
 Process prev7;int preview080;
 static bool ClickFile080(string path){return !String.IsNullOrWhiteSpace(path)&&System.Text.RegularExpressions.Regex.IsMatch(path,@"(?i)\.(wav|mp4|m4v|mov|wmv|avi|mkv|webm|mp3|m4a|aac|flac|wma|ogg|png|bmp|jpg|jpeg|gif|tif|tiff|ico|webp)$");}
 void DownloadClick080(string p){if(ClickFile080(p))StartPeek080(p,true);}
 void Peek(string path){StartPeek080(path,true);}
 async void StartPeek080(string path,bool direct){
 int seq=++preview080;
 try{
 await Task.Yield();
 if(seq!=preview080||halt||IsDisposed)return;
 if(!File.Exists(path)){MessageBox.Show("原文件已移动或不可用。");return;}
 var old=prev7;
 if(old!=null){
 for(int i=0;i<35&&!old.HasExited;i++){
 if(seq!=preview080||halt||IsDisposed)return;
 old.Refresh();if(old.MainWindowHandle!=IntPtr.Zero)old.CloseMainWindow();
 await Task.Run(()=>old.WaitForExit(45));if(seq!=preview080)return;}
 if(!old.HasExited){MessageBox.Show("请先关闭上一个预览。");return;}
 if(seq!=preview080)return;old.Dispose();prev7=null;
 }
 if(seq!=preview080||halt||IsDisposed)return;
 prev7=Process.Start(new ProcessStartInfo(Application.ExecutablePath,(direct?"--download-look ":"--look ")+Q(path)){UseShellExecute=false});if(prev7!=null)Record140("启动预览",path);
 }catch(Exception e){if(seq==preview080&&!halt)MessageBox.Show(e.Message);}
 }
 void ClickList080(ListView lv,Func<int,string> path){
 string down=null;
 lv.MouseDown+=(s,e)=>{
 down=null;
 if(e.Button!=MouseButtons.Left||e.Clicks!=1||Control.ModifierKeys!=Keys.None)return;
 var hit=lv.HitTest(e.Location);
 if(hit.Item==null||hit.Location==ListViewHitTestLocations.StateImage)return;
 down=path(hit.Item.Index);
 };
 lv.ItemDrag+=(s,e)=>down=null;
 lv.MouseUp+=(s,e)=>{
 var start=down;down=null;
 if(start==null||e.Button!=MouseButtons.Left||Control.ModifierKeys!=Keys.None||lv.SelectedIndices.Count>1)return;
 var li=lv.GetItemAt(e.X,e.Y);
 if(li!=null&&CI.Equals(start,path(li.Index)))DownloadClick080(start);
 };
 }
 static bool Playable124(string p){return ClickFile080(p)&&!System.Text.RegularExpressions.Regex.IsMatch(p,@"(?i)\.(png|bmp|jpg|jpeg|gif|tif|tiff|ico|webp)$");}
 static int Look6(string path,bool direct=false){
 Application.EnableVisualStyles();if(!File.Exists(path)){MessageBox.Show("请选择一个可读取的本地文件。","OKFile 预览");return 1;}
 using(var app=new OKFile()){if(path.EndsWith(".wav",StringComparison.OrdinalIgnoreCase))app.WaveWindow6(path,false,direct);else if(System.Text.RegularExpressions.Regex.IsMatch(path,@"(?i)\.(mp4|m4v|mov|wmv|avi|mkv|webm|mp3|m4a|aac|flac|wma|ogg)$"))app.Video64(path);else app.PeekWindow(path);}return 0;}
}



