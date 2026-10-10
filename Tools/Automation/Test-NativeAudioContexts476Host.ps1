param([string]$Output='Tools/Artifacts/CombatC3Animated/NativeAudioContexts476HostCompared')
$ErrorActionPreference='Stop';$root=(Get-Location).Path;$outputPath=[IO.Path]::GetFullPath((Join-Path $root $Output));if(Test-Path -LiteralPath $outputPath){throw 'Fresh evidence directory required'}
function Pin([string]$Path){@{path=$Path.Substring($root.Length+1).Replace('\','/');sha256=(Get-FileHash -LiteralPath $Path).Hash}}
function Verify($Pin){if((Get-FileHash -LiteralPath (Join-Path $root $Pin.path)).Hash -ne $Pin.sha256){throw "Changed identity:$($Pin.path)"}}
$prepared=Join-Path $root 'Tools/Artifacts/CombatC3Animated/NativeAudioContexts476HresultCompared'
$binary=Join-Path $prepared 'x86/native_audio_contexts476.exe';$binaryPin=Pin $binary;$written=(Get-Item -LiteralPath $binary).LastWriteTimeUtc.ToString('o')
$built=Get-Content -LiteralPath (Join-Path $prepared 'build.process.json') -Raw|ConvertFrom-Json;if($built.exitCode -ne 0){throw 'Successful fresh build required'}
$audit=Get-Content -LiteralPath (Join-Path $prepared 'x86/audit.json') -Raw|ConvertFrom-Json
if($audit.status -ne 'PASS_STATIC_NATIVE_DEVICE_WORKER_CONTEXT_AUDIT' -or $audit.instructionCount -ne 95){throw 'Complete reviewed native audit required'}
$pins=@((Pin (Join-Path $root 'Tools/Native/CodecOverlapOracle/native_audio_contexts476.cpp')),(Pin (Join-Path $root 'Tools/Automation/Prepare-NativeAudioContexts476.py')),(Pin (Join-Path $root 'Tools/Automation/Test-NativeAudioContexts476.ps1')),(Pin $PSCommandPath),(Pin (Join-Path $prepared 'x86/audit.json')),(Pin (Join-Path $prepared 'x86/audit476.h')),(Pin (Join-Path $prepared 'x86/build.rsp')),(Pin (Join-Path $prepared 'build.process.json')))+$audit.evidence
$prior=Get-Content 'Tools/Artifacts/CombatC3Animated/ManagedOggContexts475Acceptance.json' -Raw|ConvertFrom-Json;foreach($pin in $pins+$prior.protected){Verify $pin}
New-Item -ItemType Directory -Path $outputPath|Out-Null;$reports=@()
for($repeat=0;$repeat -lt 2;$repeat++){
 $start=[Diagnostics.ProcessStartInfo]::new($binary);$start.UseShellExecute=$false;$start.CreateNoWindow=$true;$start.WindowStyle='Hidden';$start.RedirectStandardOutput=$true;$start.RedirectStandardError=$true;$start.ArgumentList.Add((Join-Path $root 'Original Translated Game/age.exe'))
 $watch=[Diagnostics.Stopwatch]::StartNew();$process=[Diagnostics.Process]::Start($start);$stdout=$process.StandardOutput.ReadToEndAsync();$stderr=$process.StandardError.ReadToEndAsync();$timeout=-not $process.WaitForExit(60000)
 if($timeout){$process.Kill();$process.WaitForExit()};$watch.Stop();$log=Join-Path $outputPath "repeat-$repeat";[IO.File]::WriteAllText($log+'.stdout.txt',$stdout.GetAwaiter().GetResult());[IO.File]::WriteAllText($log+'.stderr.txt',$stderr.GetAwaiter().GetResult())
 @{exitCode=$process.ExitCode;timedOut=$timeout;seconds=$watch.Elapsed.TotalSeconds;binary=$binaryPin;writtenUtc=$written}|ConvertTo-Json -Depth 5|Set-Content -LiteralPath ($log+'.process.json')
 if($process.ExitCode -ne 0 -or $timeout){throw "Owned host process failed:$log"};$process.Dispose()
 $result=Get-Content -LiteralPath ($log+'.stdout.txt') -Raw|ConvertFrom-Json
 if($result.status -ne 'PASS_SCOPED_NATIVE_DEVICE_WORKER_CONTEXT' -or $result.device.Count -ne 2 -or $result.worker.Count -ne 2){throw 'Incomplete native device/worker context proof'}
 foreach($row in $result.device){if(($row.afterCW -band 768) -ne 0){throw 'Native device precision transition changed'}}
 foreach($row in $result.worker){if(($row.workerCW -band 768) -ne 512 -or $row.callbacks -ne 52){throw 'Native worker context/event proof changed'}}
 $reports+=@((Pin ($log+'.stdout.txt')));Verify $binaryPin
}
foreach($pin in $pins+$prior.protected){Verify $pin}
[ordered]@{status='PASS_SCOPED_NATIVE_DEVICE_WORKER_CONTEXT';reports=$reports;sourcePins=$pins;binary=$binaryPin;writtenUtc=$written;protected=$prior.protected;scope='Same exact freshly built476 native leaves now run in host scope after sandbox HRESULT8876086A. Native CreateDevice with hidden HAL/software D3D;actual native event worker/real gates/thread and refill context spy. No actual codec/refill/audio/full native bootstrap/Unity/production/C3.'}|ConvertTo-Json -Depth 10|Set-Content -LiteralPath (Join-Path $outputPath 'identity.json')
'PASS: native device and worker FPU transitions observed twice on exact same binary.'
