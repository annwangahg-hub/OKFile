$refs=@('System.Runtime','System.Runtime.WindowsRuntime','System.Runtime.InteropServices.WindowsRuntime') | ForEach-Object {Get-ChildItem "C:\Windows\Microsoft.NET\assembly\GAC_MSIL\$_\*\$_.dll" | ForEach-Object {"/r:"+$_.FullName}}
& C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe /nologo /codepage:65001 /platform:x64 /target:winexe /win32icon:Folder.ico /win32manifest:app.manifest /out:OKFile.exe /r:System.IO.Compression.dll '/r:C:\Program Files (x86)\Windows Kits\10\UnionMetadata\10.0.26100.0\Windows.winmd' $refs /r:System.Xml.Linq.dll /r:Microsoft.VisualBasic.dll /resource:Pinyin150.txt,OKFile.Pinyin150 Favorites151.cs Search150.cs Catalog150.cs Recent144.cs Delivery141.cs Assets140.cs Management130.cs Rename112.cs Shortcuts110.cs Map.cs Desk90.cs Voice90.cs Guard82.cs Shell080.cs Center.cs Unified92.cs Downloads.cs Desktop.cs Everything94.cs Cleanup.cs Responsive.cs Online.cs Review.cs Hub.cs Look.cs Wave.cs Folders.cs Video.cs Tools.cs Shell7.cs Runtime7.cs /r:PresentationFramework.dll /r:System.Xaml.dll /r:PresentationCore.dll /r:Microsoft.CSharp.dll /lib:C:\Windows\Microsoft.NET\Framework64\v4.0.30319\WPF /r:UIAutomationClient.dll /r:UIAutomationTypes.dll /r:WindowsBase.dll /r:System.Web.Extensions.dll











