param([string]$Bin=(Join-Path $PSScriptRoot '..'),[string]$Review)
$ErrorActionPreference='Stop'
$work=New-Item -ItemType Directory (Join-Path ($PSScriptRoot) ("OF-"+[guid]::NewGuid().ToString("N").Substring(0,12)))
Write-Host $work.FullName
foreach($file in 'OKFile.exe','vault.dll'){Copy-Item -LiteralPath (Join-Path $Bin $file) -Destination $work.FullName}
Push-Location $work.FullName
try {
New-Item -ItemType Directory sample\sub -Force|Out-Null
foreach($p in 'sample\test.wav','sample\sub\test (1).wav','sample\other.wav'){
[IO.File]::WriteAllText((Join-Path $work.FullName $p),$(if($p -like '*other*'){"xyz`r`n"}else{"abc`r`n"}))}
function Invoke-CheckedTest($exe,$arg){
$opts=@{FilePath=(Join-Path $work.FullName $exe);PassThru=$true;WindowStyle='Hidden';WorkingDirectory=$work.FullName;RedirectStandardError="$work\$exe$arg.err";RedirectStandardOutput="$work\$exe$arg.log"}
if($arg){$opts.ArgumentList=$arg}
$p=Start-Process @opts
if(!$p.WaitForExit(240000)){ $p.Kill();throw "$exe $arg timeout" }
if($p.ExitCode -ne 0){Get-Content $opts.RedirectStandardOutput,$opts.RedirectStandardError;throw "$exe $arg exit $($p.ExitCode)"}
Write-Host "PASS $exe $arg"
}
foreach($test in 'Repeat134','Key132','Mixed131','Live131','Sync130','Restore130','Downloads129','Safety125','Play124','Drag124','MenuCheck','Buttons','Recovery','MoveDownload','Move126','Exit127','FolderSearch','ZipTimeout','ZipProof','Star90','Rapid90','Flow90','Startup90','ReaperFeedback90','Download122','Unified92Test','Folder91','Versions92','Review92','Tray92','TrayLoop','ClosePreview','Soak121','Layout93','Check94','Levels123','Responsiveness95','Release100','Stress100','Shortcuts110','Dispatch110','SearchQA','Pages112'){
& "$env:windir\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /r:System.IO.Compression.dll /platform:x64 "/out:$work\$test.exe" "$PSScriptRoot\$test.cs"
if($LASTEXITCODE){throw "compile $test"}
Invoke-CheckedTest "$test.exe" ''
}
foreach($arg in '--test','--ui-test','--integration-test'){Invoke-CheckedTest 'OKFile.exe' $arg}
Write-Host "Automated tests completed. Checking manual coverage."
$keys=@(Get-Content buttons.txt -Encoding UTF8|Sort-Object -Unique)+@('菜单和右键全部子项','托盘和预览窗口','全部弹窗及确认和取消','隔离数据下的删除改名更新和 REAPER','动态按钮与禁用状态')
$hash=(Get-FileHash OKFile.exe).Hash+(Get-FileHash vault.dll).Hash
$keys|ForEach-Object {[pscustomobject]@{Build=$hash;Control=$_;Result='';Evidence=''}}|Export-Csv review.csv -NoTypeInformation -Encoding utf8
Write-Host "$($keys.Count) review rows in $work\review.csv"
if(!$Review){throw 'Release blocked pending full button review'}
$done=@(Import-Csv $Review|Where-Object {$_.Build -eq $hash -and $_.Result -eq 'PASS' -and $_.Evidence.Trim()}|ForEach-Object {$_.Control})
foreach($k in $keys){if($k -notin $done){throw "Missing: $k"}}
}finally{Pop-Location}
























