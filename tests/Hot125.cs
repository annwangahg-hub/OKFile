using System;using System.Reflection;using System.IO;using System.Windows.Forms;using System.Runtime.InteropServices;
class Hot125{
[DllImport("user32.dll",SetLastError=true)]static extern bool RegisterHotKey(IntPtr h,int id,uint mods,uint k);
[DllImport("user32.dll")]static extern bool UnregisterHotKey(IntPtr h,int id);
[STAThread]static int Main(){
using(var f=new Form()){foreach(uint k in new uint[]{70,134}){var ok=RegisterHotKey(f.Handle,887,0x4003,k);Console.WriteLine(k+" "+ok+" err "+Marshal.GetLastWin32Error());if(ok)UnregisterHotKey(f.Handle,887);}}
return 0;}}
