param([string]$Output='Tools/Artifacts/CombatC3Animated/NativeSoundRing480Compared')
$ErrorActionPreference='Stop';$root=(Get-Location).Path;$outputPath=[IO.Path]::GetFullPath((Join-Path $root $Output));if(Test-Path -LiteralPath $outputPath){throw 'Fresh evidence directory required'}
function Pin([string]$Path){@{path=$Path.Substring($root.Length+1).Replace('\','/');sha256=(Get-FileHash -LiteralPath $Path).Hash}}
function Verify($Pin){if((Get-FileHash -LiteralPath (Join-Path $root $Pin.path)).Hash -ne $Pin.sha256){throw "Changed identity:$($Pin.path)"}}
function Owned([string]$Executable,[string[]]$Arguments,[string]$Log,[int]$Timeout){
 $start=[Diagnostics.ProcessStartInfo]::new($Executable);$start.UseShellExecute=$false;$start.CreateNoWindow=$true;$start.WindowStyle='Hidden';$start.RedirectStandardOutput=$true;$start.RedirectStandardError=$true
 if($Executable -eq 'cmd.exe'){$start.Arguments='/d /s /c "'+$Arguments[3]+'"'}else{foreach($argument in $Arguments){$start.ArgumentList.Add($argument)}}
 $watch=[Diagnostics.Stopwatch]::StartNew();$process=[Diagnostics.Process]::Start($start);$stdout=$process.StandardOutput.ReadToEndAsync();$stderr=$process.StandardError.ReadToEndAsync();$timeout=-not $process.WaitForExit($Timeout)
 if($timeout){$process.Kill();$process.WaitForExit()};$watch.Stop();[IO.File]::WriteAllText($Log+'.stdout.txt',$stdout.GetAwaiter().GetResult());[IO.File]::WriteAllText($Log+'.stderr.txt',$stderr.GetAwaiter().GetResult())
 @{exitCode=$process.ExitCode;timedOut=$timeout;seconds=$watch.Elapsed.TotalSeconds;executable=$Executable;arguments=$Arguments}|ConvertTo-Json -Depth 5|Set-Content -LiteralPath ($Log+'.process.json')
 if($process.ExitCode -ne 0 -or $timeout){throw "Owned process failed:$Log"};$process.Dispose()
}
$prior=Get-Content 'Tools/Artifacts/CombatC3Animated/NativeOggWorker478Acceptance.json' -Raw|ConvertFrom-Json;foreach($pin in $prior.protected){Verify $pin}
New-Item -ItemType Directory -Path $outputPath|Out-Null;$prepared=Join-Path $outputPath 'prepared'
Owned 'python.exe' @('Tools/Automation/Prepare-NativeSoundRing480.py','--output',$prepared) (Join-Path $outputPath 'prepare') 180000
$vswhere=Join-Path ${env:ProgramFiles(x86)} 'Microsoft Visual Studio/Installer/vswhere.exe';$vs=& $vswhere -latest -products * -requires Microsoft.VisualStudio.Component.VC.Tools.x86.x64 -property installationPath;if(-not $vs){throw 'Visual C++ unavailable'};$vcvars=Join-Path $vs 'VC/Auxiliary/Build/vcvarsall.bat'
$driver=Join-Path $root 'Tools/Native/CodecOverlapOracle/native_sound_ring480.cpp';$binary=Join-Path $prepared 'native_sound_ring480.exe';$response=Join-Path $prepared 'build.rsp';[IO.File]::WriteAllText($response,('/nologo /std:c++17 /EHsc /MT /O2 /arch:IA32 /fp:strict /I"'+$prepared+'" /Fe"'+$binary+'" "'+$driver+'" bcrypt.lib'))
$command='call "{0}" x86 10.0.26100.0 && cd /d "{1}" && cl.exe @build.rsp' -f $vcvars,$prepared;Owned 'cmd.exe' @('/d','/s','/c',$command) (Join-Path $outputPath 'native-build') 180000
Owned 'dotnet.exe' @('build',(Join-Path $prepared 'Host.csproj'),'--configuration','Release','--output',(Join-Path $outputPath 'Host')) (Join-Path $outputPath 'managed-build') 180000
$hostAssembly=Join-Path $outputPath 'Host/Host.dll';$binaries=@((Pin $binary),(Pin $hostAssembly),(Pin (Join-Path $outputPath 'Host/Host.runtimeconfig.json')));$written=@($binary,$hostAssembly|ForEach-Object{@{path=$_;writtenUtc=(Get-Item -LiteralPath $_).LastWriteTimeUtc.ToString('o')}})
$reports=@()
for($repeat=0;$repeat -lt 2;$repeat++){
 $run=Join-Path $outputPath "repeat-$repeat";Owned 'dotnet.exe' @($hostAssembly,$run,$binary,(Join-Path $root 'Original Translated Game/age.exe')) (Join-Path $outputPath "repeat-$repeat") 180000
 $report=Join-Path $run 'comparison480.json';$result=Get-Content -LiteralPath $report -Raw|ConvertFrom-Json;if($result.status -ne 'PASS_SCOPED_NATIVE_MANAGED_RING_FAMILY' -or $result.cases -ne 12 -or $result.actions -ne 204 -or $result.checks -ne 1428){throw 'Incomplete native ring comparison'}
 $reports+=@((Pin $report),(Pin (Join-Path $run 'native-ring480.json')),(Pin (Join-Path $run 'managed-ring480.json')),(Pin (Join-Path $run 'owned-ring-input480.bin')));foreach($pin in $binaries){Verify $pin}
}
$pins=Get-Content -LiteralPath (Join-Path $prepared 'source-pins.json') -Raw|ConvertFrom-Json;$pins+=@((Pin $driver),(Pin $PSCommandPath),(Pin (Join-Path $prepared 'audit480.h')),(Pin $response));foreach($pin in $pins+$prior.protected){Verify $pin}
[ordered]@{status='PASS_SCOPED_NATIVE_MANAGED_RING_FAMILY';reports=$reports;sourcePins=$pins;binaries=$binaries;writtenUtc=$written;protected=$prior.protected;scope='12healthy owned16-byte ring cases,204actions/1428field comparisons twice on same binaries. Actual native base/constructor/Stop/Start/refill versus unchanged C# gate/playback/refill. Scripted decoder,typed owned buffer,8/16bit/loop/EOF/drain/restart/resume/seek/retained counter. No actual Ogg/worker/physical audio/error/loss paths/persistence/Unity/production/C3.'}|ConvertTo-Json -Depth 10|Set-Content -LiteralPath (Join-Path $outputPath 'identity.json')
'PASS: actual native ring family versus unchanged managed services twice; factory remains off.'
