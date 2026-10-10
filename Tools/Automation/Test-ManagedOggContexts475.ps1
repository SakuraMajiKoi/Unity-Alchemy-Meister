param([string]$Output='Tools/Artifacts/CombatC3Animated/ManagedOggContexts475Compared')
$ErrorActionPreference='Stop';$root=(Get-Location).Path;$outputPath=[IO.Path]::GetFullPath((Join-Path $root $Output))
if(Test-Path -LiteralPath $outputPath){throw 'Fresh evidence directory required'}
function Pin([string]$Path){@{path=$Path.Substring($root.Length+1).Replace('\','/');sha256=(Get-FileHash -LiteralPath $Path).Hash}}
function Verify($Pin){if((Get-FileHash -LiteralPath (Join-Path $root $Pin.path)).Hash -ne $Pin.sha256){throw "Changed identity:$($Pin.path)"}}
function Owned([string]$Executable,[string[]]$Arguments,[string]$Log,[int]$Timeout){
 $start=[Diagnostics.ProcessStartInfo]::new($Executable);$start.UseShellExecute=$false;$start.CreateNoWindow=$true;$start.WindowStyle='Hidden';$start.RedirectStandardOutput=$true;$start.RedirectStandardError=$true
 foreach($argument in $Arguments){$start.ArgumentList.Add($argument)}
 $watch=[Diagnostics.Stopwatch]::StartNew();$process=[Diagnostics.Process]::Start($start);$stdout=$process.StandardOutput.ReadToEndAsync();$stderr=$process.StandardError.ReadToEndAsync()
 if(-not $process.WaitForExit($Timeout)){$process.Kill();$process.WaitForExit();throw 'Owned process timeout'}
 $watch.Stop();[IO.File]::WriteAllText($Log+'.stdout.txt',$stdout.GetAwaiter().GetResult());[IO.File]::WriteAllText($Log+'.stderr.txt',$stderr.GetAwaiter().GetResult())
 @{exitCode=$process.ExitCode;seconds=$watch.Elapsed.TotalSeconds;executable=$Executable;arguments=$Arguments}|ConvertTo-Json -Depth 5|Set-Content -LiteralPath ($Log+'.process.json')
 if($process.ExitCode -ne 0){throw "Owned process failed:$Log"};$process.Dispose()
}
$priorPath=Join-Path $root 'Tools/Artifacts/CombatC3Animated/ManagedOggWorker474OwnedCompared/identity.json';$prior=Get-Content -LiteralPath $priorPath -Raw|ConvertFrom-Json
foreach($pin in $prior.binaries+$prior.sourcePins+$prior.dependencies+$prior.protected){Verify $pin}
$nativePath=Join-Path $root 'Tools/Artifacts/CombatC3Animated/NativeOggContexts473Compared/identity.json';$native=Get-Content -LiteralPath $nativePath -Raw|ConvertFrom-Json
foreach($pin in $native.fixtures+$native.baselines){Verify $pin}
$worker=Join-Path $root 'Tools/Artifacts/CombatC3Animated/ManagedOggWorker474OwnedCompared/Worker/Worker.dll'
$dll=Join-Path $root 'Tools/Artifacts/CombatC3Animated/ManagedOgg384Final/x86/ogg_codec_candidate382.dll'
$nativeReport=Join-Path $root 'Tools/Artifacts/CombatC3Animated/NativeOggContexts473Compared/repeat-0.json'
$fixtures=Join-Path $root 'Tools/Artifacts/CombatC3Animated/ManagedOgg384Final/repeat-0'
New-Item -ItemType Directory -Path $outputPath|Out-Null;$prepared=Join-Path $outputPath 'prepared'
Owned 'python.exe' @('Tools/Automation/Prepare-ManagedOggContexts475.py','--output',$prepared) (Join-Path $outputPath 'prepare') 180000
Owned 'dotnet.exe' @('build',(Join-Path $prepared 'Host/Host.csproj'),'--configuration','Release','--output',(Join-Path $outputPath 'Host')) (Join-Path $outputPath 'Host-build') 180000
$hostAssembly=Join-Path $outputPath 'Host/Host.dll';$binaries=@((Pin $hostAssembly),(Pin (Join-Path $outputPath 'Host/Host.runtimeconfig.json')),(Pin $worker),(Pin $dll))
$reports=@()
for($repeat=0;$repeat -lt 2;$repeat++){
 $run=Join-Path $outputPath "repeat-$repeat"
 Owned 'dotnet.exe' @($hostAssembly,$run,$dll,$worker,$fixtures,$nativeReport) (Join-Path $outputPath "repeat-$repeat") 180000
 $report=Join-Path $run 'contexts475.json';$result=Get-Content -LiteralPath $report -Raw|ConvertFrom-Json
 if($result.status -ne 'PASS_SCOPED_MANAGED_WORKER_CONTEXT_MATRIX' -or $result.cases -ne 16 -or $result.streams -ne 32 -or $result.totalFrames -ne 336896 -or $result.totalBytes -ne 1198080){throw 'Incomplete managed context proof'}
 $reports+=@((Pin $report));foreach($pin in $binaries){Verify $pin}
}
$pins=Get-Content -LiteralPath (Join-Path $prepared 'source-pins.json') -Raw|ConvertFrom-Json
foreach($pin in $pins+$prior.protected+$native.fixtures){Verify $pin}
[ordered]@{status='PASS_SCOPED_MANAGED_WORKER_CONTEXT_MATRIX';reports=$reports;sourcePins=$pins;runner=(Pin $PSCommandPath);binaries=$binaries;writtenUtc=(Get-Item -LiteralPath $hostAssembly).LastWriteTimeUtc.ToString('o');dependencies=@((Pin $priorPath),(Pin $nativePath),(Pin $nativeReport));fixtures=$native.fixtures;protected=$prior.protected;scope='16cases/32streams/336896frames/1198080S16bytes twice. Actual native473 whole float and S16 hashes at all managed initial/decode24,53 and reconstruction-at-decode rewind contexts,plus post-EOF poll/retirement. Explicit owned fixtures only;no live FPU/audio/persistence/Unity/gameplay performance/production/C3.'}|ConvertTo-Json -Depth 10|Set-Content -LiteralPath (Join-Path $outputPath 'identity.json')
'PASS: managed all initial/decode/rewind contexts versus native float/S16; factory remains off.'
