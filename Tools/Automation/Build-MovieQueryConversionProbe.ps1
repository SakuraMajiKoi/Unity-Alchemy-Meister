param([string]$ArtifactDirectory='Tools/Artifacts/CombatC2h/Conversion')
$ErrorActionPreference='Stop'
$taskRoot=(Get-Location).Path
$taskOutput=[IO.Path]::GetFullPath((Join-Path $taskRoot $ArtifactDirectory))
if(-not $taskOutput.StartsWith($taskRoot+[IO.Path]::DirectorySeparatorChar,[StringComparison]::OrdinalIgnoreCase)){throw 'Output outside workspace'}
New-Item -ItemType Directory -Force $taskOutput|Out-Null
$taskVswhere=Join-Path ${env:ProgramFiles(x86)} 'Microsoft Visual Studio/Installer/vswhere.exe'
$taskVs=& $taskVswhere -latest -products * -requires Microsoft.VisualStudio.Component.VC.Tools.x86.x64 -property installationPath
$taskVcvars=Join-Path $taskVs 'VC/Auxiliary/Build/vcvars32.bat'
$taskSource=Join-Path $taskRoot 'Tools/Native/MovieGraphProbe/movie_query_conversion_probe.cpp'
$taskExe=Join-Path $taskOutput 'movie_query_conversion_probe.exe'
$taskCommand='call "{0}" 10.0.26100.0 && cl.exe /nologo /EHsc /O2 /arch:SSE2 /Fo"{1}\\" "{2}" /link /OUT:"{3}"' -f $taskVcvars,$taskOutput,$taskSource,$taskExe
function Invoke-Bounded($taskExecutable,$taskArguments,$taskSeconds,$taskStem){
    $taskInfo=[Diagnostics.ProcessStartInfo]::new($taskExecutable)
    $taskInfo.UseShellExecute=$false;$taskInfo.CreateNoWindow=$true;$taskInfo.RedirectStandardOutput=$true;$taskInfo.RedirectStandardError=$true
    $taskInfo.Arguments=$taskArguments;$taskProcess=[Diagnostics.Process]::Start($taskInfo)
    $taskStdout=$taskProcess.StandardOutput.ReadToEndAsync();$taskStderr=$taskProcess.StandardError.ReadToEndAsync()
    if(-not $taskProcess.WaitForExit($taskSeconds*1000)){$taskProcess.Kill($true);throw 'Owned numeric probe timeout'}
    [IO.File]::WriteAllText($taskStem+'.stdout.log',$taskStdout.Result);[IO.File]::WriteAllText($taskStem+'.stderr.log',$taskStderr.Result)
    if($taskProcess.ExitCode -ne 0){throw "Owned numeric probe failed: exit $($taskProcess.ExitCode)"}
    return $taskStdout.Result
}
$null=Invoke-Bounded 'cmd.exe' ('/d /s /c "'+$taskCommand+'"') 180 (Join-Path $taskOutput 'build')
$taskOracle=Invoke-Bounded $taskExe '' 60 (Join-Path $taskOutput 'probe')
[IO.File]::WriteAllText((Join-Path $taskOutput 'oracle.tsv'),$taskOracle)
[ordered]@{architecture='x86';sdk='10.0.26100.0';source_sha256=(Get-FileHash $taskSource).Hash;exe_sha256=(Get-FileHash $taskExe).Hash;oracle_sha256=(Get-FileHash (Join-Path $taskOutput 'oracle.tsv')).Hash}|ConvertTo-Json|Set-Content (Join-Path $taskOutput 'identity.json')
Write-Output 'PASS: independent numeric conversion oracle generated; profile selection remains explicit.'
