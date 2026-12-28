$refs=@('System.Runtime','System.Runtime.WindowsRuntime','System.Runtime.InteropServices.WindowsRuntime') | ForEach-Object {Get-ChildItem "C:\Windows\Microsoft.NET\assembly\GAC_MSIL\$_\*\$_.dll" | ForEach-Object {"/r:"+$_.FullName}}
& C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe /nologo /platform:x64 /target:winexe /win32manifest:app.manifest /out:OKFile.exe /r:System.IO.Compression.dll '/r:C:\Program Files (x86)\Windows Kits\10\UnionMetadata\10.0.26100.0\Windows.winmd' $refs Map.cs Downloads.cs Desktop.cs Cleanup.cs Responsive.cs Online.cs /r:System.Web.Extensions.dll





