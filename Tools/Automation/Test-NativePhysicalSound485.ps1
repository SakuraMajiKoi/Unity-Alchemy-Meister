param([Parameter(Mandatory=$true)][string]$PreparedDirectory,[Parameter(Mandatory=$true)][string]$ArtifactDirectory)
$ErrorActionPreference='Stop';$root=(Get-Location).Path;$allowed=[IO.Path]::GetFullPath((Join-Path $root 'Tools/Artifacts'))+[IO.Path]::DirectorySeparatorChar
$prepared=[IO.Path]::GetFullPath((Join-Path $root $PreparedDirectory));$output=[IO.Path]::GetFullPath((Join-Path $root $ArtifactDirectory))
if(-not $prepared.StartsWith($allowed,[StringComparison]::OrdinalIgnoreCase)-or -not $output.StartsWith($allowed,[StringComparison]::OrdinalIgnoreCase)-or(Test-Path -LiteralPath $output)){throw 'Fresh owned evidence required'}
function Pin([string]$Path){@{path=$Path.Substring($root.Length+1).Replace('\','/');sha256=(Get-FileHash -LiteralPath $Path).Hash}}
function Verify($Refs){foreach($ref in $Refs){if((Get-FileHash -LiteralPath (Join-Path $root $ref.path)).Hash -ne $ref.sha256){throw "Changed identity:$($ref.path)"}}}
$buildPath=Join-Path $prepared 'identity.json';$build=Get-Content -LiteralPath $buildPath -Raw|ConvertFrom-Json
if($build.status -ne 'BUILD_ONLY_NO_ORIGINAL_EXECUTION'){throw 'Exact completed build required'}
$pins=@($build.publicSources)+@($build.sourcePins)+@($build.generatedIncludes)+@($build.responseFiles)+@($build.audits)+@($build.acceptances)+@($build.protected)+@($build.binary)
Verify $pins;$binary=Join-Path $root $build.binary.path
if((Get-Item -LiteralPath $binary).LastWriteTimeUtc.Ticks -ne ([DateTime]$build.binary.writtenUtc).ToUniversalTime().Ticks){throw 'Binary timestamp changed'}
New-Item -ItemType Directory -Path $output|Out-Null;$reports=@();$results=@();$fixtures=@()
$zeroHash=[Convert]::ToHexString([Security.Cryptography.SHA256]::HashData([byte[]]::new(176400)))
for($repeat=0;$repeat -lt 2;$repeat++){
 $fixture=Join-Path $output "owned-long-silence-$repeat.ogg"
 $start=[Diagnostics.ProcessStartInfo]::new($binary);$start.UseShellExecute=$false;$start.CreateNoWindow=$true;$start.WindowStyle='Hidden';$start.WorkingDirectory=$root;$start.RedirectStandardOutput=$true;$start.RedirectStandardError=$true
 $start.ArgumentList.Add((Join-Path $root 'Original Translated Game/age.exe'));$start.ArgumentList.Add($fixture)
 $process=[Diagnostics.Process]::Start($start);$stdout=$process.StandardOutput.ReadToEndAsync();$stderr=$process.StandardError.ReadToEndAsync();$watch=[Diagnostics.Stopwatch]::StartNew();$timeout=-not $process.WaitForExit(60000)
 if($timeout){$process.Kill($true);$process.WaitForExit()};$watch.Stop();[IO.File]::WriteAllText((Join-Path $output "repeat-$repeat.stdout.log"),$stdout.GetAwaiter().GetResult());[IO.File]::WriteAllText((Join-Path $output "repeat-$repeat.stderr.log"),$stderr.GetAwaiter().GetResult())
 @{exitCode=$process.ExitCode;timedOut=$timeout;seconds=$watch.Elapsed.TotalSeconds;binary=$build.binary}|ConvertTo-Json -Depth 4|Set-Content -LiteralPath (Join-Path $output "repeat-$repeat.process.json")
 if($timeout-or$process.ExitCode -ne 0){throw "Owned physical Sound failed:repeat-$repeat exit$($process.ExitCode)"}
 $result=$stdout.Result|ConvertFrom-Json
 if($result.status -ne 'PASS_SCOPED_NATIVE_PHYSICAL_SOUND_RING'-or$result.cases -ne 8-or$result.rows.Count -ne 8-or$result.qpcFrequency -le 0-or$result.integerBytes -le 0-or$result.comparedBytes -le 0-or$result.publications -le 0-or$result.notifications -lt 16){throw 'Incomplete actual physical Sound workload'}
 for($case=0;$case -lt 8;$case++){
  $row=$result.rows[$case];$initial=if($case -lt 4){24}else{53};$flag=[int][Math]::Floor(($case%4)/2);$loop=$case%2
  if($row.caseId -ne $case-or$row.initial -ne $initial-or$row.flag -ne $flag-or$row.loop -ne $loop-or$row.ringBytes -ne 176400-or$row.ringSha256 -ne $zeroHash-or$row.observations.Count -lt 2-or($loop -eq 1-and$row.mask -ne 15)){throw 'Incomplete physical case/zero PCM/notification coverage'}
  $previous=0L
  foreach($observation in $row.observations){if(($observation.control-band0x300)-ne0x200-or$observation.quarter-lt0-or$observation.quarter-ge4-or$observation.startQpc-lt$previous-or$observation.endQpc-lt$observation.startQpc-or$observation.play-ge176400-or$observation.write-ge176400-or($observation.counterBefore-$observation.counterAfter)-lt1-or($observation.counterBefore-$observation.counterAfter)-gt2){throw 'Invalid actual physical observation'};$previous=$observation.endQpc}
 }
 if((Get-FileHash -LiteralPath $fixture).Hash -ne $result.encodedSha256-or(Get-Item -LiteralPath $fixture).Length -ne $result.encodedBytes){throw 'Fresh owned encoder provenance mismatch'}
 $report=Join-Path $output "repeat-$repeat.json";[IO.File]::WriteAllText($report,$stdout.Result);$reports+=@(Pin $report);$fixtures+=@(Pin $fixture);$results+=,$result;Verify $pins
}
# Hardware notification counts/cursors/QPC are actual observations,not repeated
# deterministic goldens. Same owned encoded stream and explicit case set must match.
if($results[0].encodedSha256-ne$results[1].encodedSha256){throw 'Owned encoder fixture differs across exact binary runs'}
@{status='PASS_SCOPED_NATIVE_PHYSICAL_SOUND_RING';build=(Pin $buildPath);binary=$build.binary;reports=$reports;fixtures=$fixtures;runner=(Pin $PSCommandPath);protected=$build.protected;scope='Eight explicit main24/53/PCM flag0,1/loop0,1 cases twice on exact native binary. Actual native setup/refill/EOF/rewind/deleting destruction on owned System32 physical DirectSound device/real notification worker,generated mono silence88200 frames only. Actual QPC/cursor/counter/context records,public sample/integer comparisons and settled all-zero buffer. Whole ring prezero is labelled diagnostic preparation. Typed worker observation forwards native refill;default worker priority/owned minimal device fixture,not canonical full bootstrap/live policy,managed integration,persistence,Unity,gameplay performance,C3.'}|ConvertTo-Json -Depth 10|Set-Content -LiteralPath (Join-Path $output 'identity.json')
'PASS: actual native ring/genuine silence/physical System32 notification worker/deleting lifetime twice; factory off.'
