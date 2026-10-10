param([string]$Output='Tools/Artifacts/CombatC3Animated/ManagedSoundLoad487Compared')
$ErrorActionPreference='Stop';$root=(Get-Location).Path;$outputPath=[IO.Path]::GetFullPath((Join-Path $root $Output));$allowed=[IO.Path]::GetFullPath((Join-Path $root 'Tools/Artifacts'))+[IO.Path]::DirectorySeparatorChar
if(-not $outputPath.StartsWith($allowed,[StringComparison]::OrdinalIgnoreCase)-or(Test-Path -LiteralPath $outputPath)){throw 'Fresh owned evidence required'}
function Pin([string]$Path){@{path=$Path.Substring($root.Length+1).Replace('\','/');sha256=(Get-FileHash -LiteralPath $Path).Hash}}
function Verify($Refs){foreach($ref in $Refs){if((Get-FileHash -LiteralPath (Join-Path $root $ref.path)).Hash -ne $ref.sha256){throw "Changed identity:$($ref.path)"}}}
function Owned([string]$Executable,[string[]]$Arguments,[string]$Log,[int]$Timeout){
 $info=[Diagnostics.ProcessStartInfo]::new($Executable);$info.UseShellExecute=$false;$info.CreateNoWindow=$true;$info.WindowStyle='Hidden';$info.WorkingDirectory=$root;$info.RedirectStandardOutput=$true;$info.RedirectStandardError=$true;foreach($argument in $Arguments){$info.ArgumentList.Add($argument)}
 $process=[Diagnostics.Process]::Start($info);$stdout=$process.StandardOutput.ReadToEndAsync();$stderr=$process.StandardError.ReadToEndAsync();$watch=[Diagnostics.Stopwatch]::StartNew();$timeout=-not $process.WaitForExit($Timeout);if($timeout){$process.Kill($true);$process.WaitForExit()};$watch.Stop()
 [IO.File]::WriteAllText($Log+'.stdout.log',$stdout.GetAwaiter().GetResult());[IO.File]::WriteAllText($Log+'.stderr.log',$stderr.GetAwaiter().GetResult());@{exitCode=$process.ExitCode;timedOut=$timeout;seconds=$watch.Elapsed.TotalSeconds}|ConvertTo-Json|Set-Content -LiteralPath ($Log+'.process.json');if($timeout-or$process.ExitCode-ne0){throw "Owned managed ring failed:$Log"};$process.Dispose()
}
$loadPath=Join-Path $root 'Tools/Artifacts/CombatC3Animated/NativeSound375Acceptance.json';$load=Get-Content -LiteralPath $loadPath -Raw|ConvertFrom-Json;$loadNames=@('Sys4NativeSoundBankProtocol.cs','Sys4NativeSoundBankGate.cs','Sys4NativeResourceCursor.cs','Sys4NativeSoundBufferPlayback.cs','Sys4NativeSoundStreamRefill.cs');$loadSourcePins=@($load.sources|Where-Object{[IO.Path]::GetFileName($_.path) -in $loadNames});if($loadSourcePins.Count-ne5){throw 'Incomplete scoped load source identity'};Verify ($loadSourcePins+$load.static+$load.protected);$loadReportPins=@($load.reports|Where-Object{$_.path.EndsWith('/native-sound-load375-tests.json')});Verify $loadReportPins
$livePath=Join-Path $root 'Tools/Artifacts/CombatC3Animated/ManagedSoundRing486Acceptance.json';$live=Get-Content -LiteralPath $livePath -Raw|ConvertFrom-Json;Verify ($live.sources+$live.dependencies+$live.regressions+$live.protected)
$nativePath=Join-Path $root 'Tools/Artifacts/CombatC3Animated/NativeSoundLifetime484Acceptance.json';$native=Get-Content -LiteralPath $nativePath -Raw|ConvertFrom-Json
foreach($section in @('sources','static','reports','regressions','dependencies','protected')){Verify $native.$section}
$priorPath=Join-Path $root 'Tools/Artifacts/CombatC3Animated/ManagedOggWorker474OwnedCompared/identity.json';$prior=Get-Content -LiteralPath $priorPath -Raw|ConvertFrom-Json;Verify ($prior.binaries+$prior.sourcePins+$prior.dependencies+$prior.protected)
$worker=Join-Path $root 'Tools/Artifacts/CombatC3Animated/ManagedOggWorker474OwnedCompared/Worker/Worker.dll';$dll=Join-Path $root 'Tools/Artifacts/CombatC3Animated/ManagedOgg384Final/x86/ogg_codec_candidate382.dll';$fixtures=Join-Path $root 'Tools/Artifacts/CombatC3Animated/ManagedOgg384Final/repeat-0';$gold=Join-Path $root 'Tools/Artifacts/CombatC3Animated/NativeSoundLifetime484AddressCompared/repeat-0/native-ring484.json'
$fixtureIdentity=Get-Content 'Tools/Artifacts/CombatC3Animated/NativeOggVtable481Compared/identity.json' -Raw|ConvertFrom-Json;Verify ($fixtureIdentity.fixtures+$fixtureIdentity.provenance)
New-Item -ItemType Directory -Path $outputPath|Out-Null;$prepared=Join-Path $outputPath 'prepared'
Owned 'python.exe' @('Tools/Automation/Prepare-ManagedSoundLoad487.py','--output',$prepared) (Join-Path $outputPath 'prepare') 180000
Owned 'dotnet.exe' @('build',(Join-Path $prepared 'Host.csproj'),'--configuration','Release','--output',(Join-Path $outputPath 'Host')) (Join-Path $outputPath 'managed-build') 180000
$hostAssembly=Join-Path $outputPath 'Host/Host.dll';$binaries=@((Pin $hostAssembly),(Pin (Join-Path $outputPath 'Host/Host.runtimeconfig.json')),(Pin $worker),(Pin $dll));$reports=@();$results=@()
$pins=Get-Content (Join-Path $prepared 'source-pins.json') -Raw|ConvertFrom-Json
for($repeat=0;$repeat-lt2;$repeat++){
 $run=Join-Path $outputPath "repeat-$repeat";Owned 'dotnet.exe' @($hostAssembly,$run,$dll,$worker,$fixtures,$gold) (Join-Path $outputPath "repeat-$repeat") 180000
 $report=Join-Path $run 'managed-load487.json';$result=Get-Content -LiteralPath $report -Raw|ConvertFrom-Json
 if($result.status-ne'PASS_SCOPED_GENUINE_MANAGED_SOUND_LOAD'-or$result.cases-ne32-or$result.actions-ne96-or$result.notifications-ne48-or$result.decodeCalls-ne7544-or$result.positive-ne7344-or$result.totalBytes-ne4845568){throw 'Incomplete genuine managed ring comparison'}
 $reports+=@(Pin $report);$results+=,$result;Verify ($pins+$binaries+$native.protected+$fixtureIdentity.fixtures)
}
if(($results[0]|ConvertTo-Json -Depth 8 -Compress)-ne($results[1]|ConvertTo-Json -Depth 8 -Compress)){throw 'Managed genuine ring/state nondeterministic'}
@{status='PASS_SCOPED_GENUINE_MANAGED_SOUND_LOAD';reports=$reports;sources=$pins;runner=(Pin $PSCommandPath);binaries=$binaries;writtenUtc=(Get-Item -LiteralPath $hostAssembly).LastWriteTimeUtc.ToString('o');dependencies=@((Pin $loadPath),(Pin $livePath),(Pin $nativePath),(Pin $priorPath),(Pin $gold));fixtures=$fixtureIdentity.fixtures;protected=$native.protected;scope=$results[0].scope}|ConvertTo-Json -Depth 10|Set-Content -LiteralPath (Join-Path $outputPath 'identity.json')
'PASS: genuine managed load/format/gain/replacement/unload and native484 ring traces twice; factory off.'
