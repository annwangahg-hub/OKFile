param([string]$Bin=(Join-Path $PSScriptRoot '..'),[string]$Review)
$ErrorActionPreference='Stop'
$work=New-Item -ItemType Directory (Join-Path ($PSScriptRoot) ("OKFileQA-"+[guid]::NewGuid()))
Write-Host $work.FullName
foreach($file in 'OKFile.exe','vault.dll'){Copy-Item -LiteralPath (Join-Path $Bin $file) -Destination $work.FullName}
Push-Location $work.FullName
try {
New-Item -ItemType Directory sample\sub -Force|Out-Null
foreach($p in 'sample\test.wav','sample\sub\test (1).wav','sample\other.wav'){
[IO.File]::WriteAllText((Join-Path $work.FullName $p),$(if($p -like '*other*'){"xyz`r`n"}else{"abc`r`n"}))}
function Invoke-CheckedTest($exe,$arg){
$opts=@{FilePath=(Join-Path $work.FullName $exe);PassThru=$true;WindowStyle='Hidden';WorkingDirectory=$work.FullName;RedirectStandardOutput="$work\$exe$arg.log"}
if($arg){$opts.ArgumentList=$arg}
$p=Start-Process @opts
if(!$p.WaitForExit(240000)){ $p.Kill();throw "$exe $arg timeout" }
if($p.ExitCode -ne 0){Get-Content $opts.RedirectStandardOutput;throw "$exe $arg exit $($p.ExitCode)"}
Write-Host "PASS $exe $arg"
}
foreach($test in 'MenuCheck','Buttons','MoveDownload','Versions92','Tray92','Layout93','Check94'){
& "$env:windir\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /r:System.IO.Compression.dll /platform:x64 "/out:$work\$test.exe" "$PSScriptRoot\$test.cs"
if($LASTEXITCODE){throw "compile $test"}
Invoke-CheckedTest "$test.exe" ''
}
foreach($arg in '--test','--ui-test','--integration-test'){Invoke-CheckedTest 'OKFile.exe' $arg}

}finally{Pop-Location}

