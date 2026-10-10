param([string]$Output='Tools/Artifacts/CombatC3Animated/NativeAudioContexts476Compared')
$ErrorActionPreference='Stop';$root=(Get-Location).Path;$outputPath=[IO.Path]::GetFullPath((Join-Path $root $Output))
if(Test-Path -LiteralPath $outputPath){throw 'Fresh evidence directory required'}
function Pin([string]$Path){@{path=$Path.Substring($root.Length+1).Replace('\','/');sha256=(Get-FileHash -LiteralPath $Path).Hash}}
function Verify($Pin){if((Get-FileHash -LiteralPath (Join-Path $root $Pin.path)).Hash -ne $Pin.sha256){throw "Changed identity:$($Pin.path)"}}
function Owned([string]$Executable,[string[]]$Arguments,[string]$Log,[int]$Timeout){
 $start=[Diagnostics.ProcessStartInfo]::new($Executable);$start.UseShellExecute=$false;$start.CreateNoWindow=$true;$start.WindowStyle='Hidden';$start.RedirectStandardOutput=$true;$start.RedirectStandardError=$true
 if($Executable -eq 'cmd.exe'){$start.Arguments='/d /s /c "'+$Arguments[3]+'"'}else{foreach($argument in $Arguments){$start.ArgumentList.Add($argument)}}
 $watch=[Diagnostics.Stopwatch]::StartNew();$process=[Diagnostics.Process]::Start($start);$stdout=$process.StandardOutput.ReadToEndAsync();$stderr=$process.StandardError.ReadToEndAsync()
 if(-not $process.WaitForExit($Timeout)){$process.Kill();$process.WaitForExit();throw 'Owned process timeout'}
 $watch.Stop();[IO.File]::WriteAllText($Log+'.stdout.txt',$stdout.GetAwaiter().GetResult());[IO.File]::WriteAllText($Log+'.stderr.txt',$stderr.GetAwaiter().GetResult())
 @{exitCode=$process.ExitCode;seconds=$watch.Elapsed.TotalSeconds;executable=$Executable;arguments=$Arguments}|ConvertTo-Json -Depth 5|Set-Content -LiteralPath ($Log+'.process.json')
 if($process.ExitCode -ne 0){throw "Owned process failed:$Log"};$process.Dispose()
}
$prior=Get-Content 'Tools/Artifacts/CombatC3Animated/ManagedOggContexts475Acceptance.json' -Raw|ConvertFrom-Json
foreach($pin in $prior.protected){Verify $pin}
New-Item -ItemType Directory -Path $outputPath|Out-Null;$folder=Join-Path $outputPath 'x86'
Owned 'python.exe' @('Tools/Automation/Prepare-NativeAudioContexts476.py','--output',$folder) (Join-Path $outputPath 'prepare') 180000
$vswhere=Join-Path ${env:ProgramFiles(x86)} 'Microsoft Visual Studio/Installer/vswhere.exe';$vs=& $vswhere -latest -products * -requires Microsoft.VisualStudio.Component.VC.Tools.x86.x64 -property installationPath
if(-not $vs){throw 'Visual C++ unavailable'};$vcvars=Join-Path $vs 'VC/Auxiliary/Build/vcvarsall.bat'
$driver=Join-Path $root 'Tools/Native/CodecOverlapOracle/native_audio_contexts476.cpp';$binary=Join-Path $folder 'native_audio_contexts476.exe'
$response=Join-Path $folder 'build.rsp';[IO.File]::WriteAllText($response,('/nologo /std:c++17 /EHsc /MT /O2 /arch:IA32 /fp:strict /I"'+$folder+'" /Fe"'+$binary+'" "'+$driver+'" d3d9.lib user32.lib bcrypt.lib'))
$command='call "{0}" x86 10.0.26100.0 && cd /d "{1}" && cl.exe @build.rsp' -f $vcvars,$folder
Owned 'cmd.exe' @('/d','/s','/c',$command) (Join-Path $outputPath 'build') 180000
$binaryPin=Pin $binary;$written=(Get-Item -LiteralPath $binary).LastWriteTimeUtc.ToString('o');$auditPath=Join-Path $folder 'audit.json';$audit=Get-Content -LiteralPath $auditPath -Raw|ConvertFrom-Json
$pins=@((Pin $driver),(Pin (Join-Path $root 'Tools/Automation/Prepare-NativeAudioContexts476.py')),(Pin $PSCommandPath),(Pin (Join-Path $folder 'audit476.h')),(Pin $auditPath),(Pin $response))+$audit.evidence
$reports=@()
for($repeat=0;$repeat -lt 2;$repeat++){
 Owned $binary @((Join-Path $root 'Original Translated Game/age.exe')) (Join-Path $outputPath "repeat-$repeat") 60000
 $report=Join-Path $outputPath "repeat-$repeat.stdout.txt";$result=Get-Content -LiteralPath $report -Raw|ConvertFrom-Json
 if($result.status -ne 'PASS_SCOPED_NATIVE_DEVICE_WORKER_CONTEXT' -or $result.device.Count -ne 2 -or $result.worker.Count -ne 2){throw 'Incomplete device/worker context proof'}
 foreach($row in $result.device){if(($row.afterCW -band 768) -ne 0){throw 'Native device precision transition changed'}}
 foreach($row in $result.worker){if(($row.workerCW -band 768) -ne 512 -or $row.callbacks -ne 52){throw 'Native worker context/event proof changed'}}
 $reports+=@((Pin $report));Verify $binaryPin
}
foreach($pin in $pins+$prior.protected){Verify $pin}
[ordered]@{status='PASS_SCOPED_NATIVE_DEVICE_WORKER_CONTEXT';reports=$reports;sourcePins=$pins;binary=$binaryPin;writtenUtc=$written;protected=$prior.protected;scope='Actual native476E80 CreateDevice wrapper with owned hidden HAL/software D3D9;actual48A570 on bare suspended/resumed Windows worker,real53events/13CS/interlocked counters,52context-spy callbacks from each creator24/53. No actual native refill/codec/physical audio/canonical full startup/persistence/Unity/production/C3.'}|ConvertTo-Json -Depth 10|Set-Content -LiteralPath (Join-Path $outputPath 'identity.json')
'PASS: actual native device creation24 and worker callbacks53 observed twice; original files remain read-only.'
