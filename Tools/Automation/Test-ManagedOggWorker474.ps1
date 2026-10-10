param([string]$Output='Tools/Artifacts/CombatC3Animated/ManagedOggWorker474Compared')
$ErrorActionPreference='Stop'
$root=(Get-Location).Path
$outputPath=[IO.Path]::GetFullPath((Join-Path $root $Output))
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
$prior=Get-Content 'Tools/Artifacts/CombatC3Animated/ManagedOgg384Final/identity.json' -Raw|ConvertFrom-Json
Verify $prior.binary;foreach($pin in $prior.publicSources){Verify $pin};foreach($pin in $prior.protected){Verify $pin}
$codecSource=Join-Path $root 'Tools/Native/OggCodecBridge/ogg_codec_bridge.cpp'
if((Get-FileHash -LiteralPath $codecSource).Hash -ne $prior.sourceSha256){throw 'Verified public codec source changed'}
$native=Join-Path $root 'Tools/Artifacts/CombatC3Animated/NativeOggContexts473Acceptance.json';$acceptance=Get-Content -LiteralPath $native -Raw|ConvertFrom-Json
foreach($pin in $acceptance.reports+$acceptance.regressions){Verify $pin}
$prepared=Join-Path $outputPath 'prepared'
New-Item -ItemType Directory -Path $outputPath|Out-Null
Owned 'python.exe' @('Tools/Automation/Prepare-ManagedOggWorker474.py','--output',$prepared) (Join-Path $outputPath 'prepare') 180000
foreach($name in @('Worker','Host')){
 Owned 'dotnet.exe' @('build',(Join-Path $prepared "$name/$name.csproj"),'--configuration','Release','--output',(Join-Path $outputPath $name)) (Join-Path $outputPath "$name-build") 180000
}
$worker=Join-Path $outputPath 'Worker/Worker.dll';$hostAssembly=Join-Path $outputPath 'Host/Host.dll'
$binaryPins=@((Pin $worker),(Pin $hostAssembly),(Pin (Join-Path $outputPath 'Worker/Worker.runtimeconfig.json')),(Pin (Join-Path $outputPath 'Host/Host.runtimeconfig.json')),$prior.binary)
$stamps=@($worker,$hostAssembly|ForEach-Object {@{path=$_;writtenUtc=(Get-Item -LiteralPath $_).LastWriteTimeUtc.ToString('o')}})
$reports=@()
for($repeat=0;$repeat -lt 2;$repeat++){
 $run=Join-Path $outputPath "repeat-$repeat"
 Owned 'dotnet.exe' @($hostAssembly,$run,(Join-Path $root $prior.binary.path),$worker) (Join-Path $outputPath "repeat-$repeat") 180000
 $result=Get-Content -LiteralPath (Join-Path $run 'transport474.json') -Raw|ConvertFrom-Json
 if($result.status -ne 'PASS_SCOPED_64_TO_32_PUBLIC_CODEC_TRANSPORT' -or $result.safetyChecks -ne 90 -or $result.signalChecks -ne 34 -or $result.transportChecks -ne 2){throw 'Incomplete transport gate'}
 $signal=Get-Content -LiteralPath (Join-Path $run 'candidate-signal384-tests.json') -Raw|ConvertFrom-Json
 $baseline=Get-Content 'Tools/Artifacts/CombatC3Animated/ManagedOgg384Final/repeat-0/candidate-signal384-tests.json' -Raw|ConvertFrom-Json
 for($row=0;$row -lt 2;$row++){for($pass=0;$pass -lt 2;$pass++){if($signal.rows[$row].passes[$pass].sha256 -ne $baseline.rows[$row].passes[$pass].sha256){throw 'Transport changed accepted mixed-context native473 PCM hash'}}}
 $reports+=@((Pin (Join-Path $run 'transport474.json')),(Pin (Join-Path $run 'candidate-ogg382-tests.json')),(Pin (Join-Path $run 'candidate-signal384-tests.json')))
 foreach($pin in $binaryPins){Verify $pin}
}
$pins=Get-Content -LiteralPath (Join-Path $prepared 'source-pins.json') -Raw|ConvertFrom-Json
foreach($pin in $pins+$prior.protected){Verify $pin}
[ordered]@{status='PASS_SCOPED_64_TO_32_PUBLIC_CODEC_TRANSPORT';reports=$reports;sourcePins=$pins;runner=(Pin $PSCommandPath);binaries=$binaryPins;writtenUtc=$stamps;dependencies=@((Pin $native),(Pin (Join-Path $root 'Tools/Artifacts/CombatC3Animated/ManagedOgg384Final/identity.json')));protected=$prior.protected;scope='90 lifecycle,34 stereo and2 worker safety checks twice on same64-bit host/x86 public codec worker. Managed init/decode/resource remains in host; codec pointers remain in worker. Explicit fixture contexts,not live worker/physical audio/persistence/Unity/gameplay timing/production/C3.'}|ConvertTo-Json -Depth 10|Set-Content -LiteralPath (Join-Path $outputPath 'identity.json')
'PASS: isolated64-bit managed/x86 public codec binding twice; factory remains off.'

