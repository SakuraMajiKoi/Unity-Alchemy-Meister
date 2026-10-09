param([Parameter(Mandatory=$true)][string]$PreparedDirectory,
 [Parameter(Mandatory=$true)][string]$ArtifactDirectory)
$ErrorActionPreference='Stop'
$root=(Get-Location).Path
$prepared=[IO.Path]::GetFullPath((Join-Path $root $PreparedDirectory))
$output=[IO.Path]::GetFullPath((Join-Path $root $ArtifactDirectory))
if(-not $prepared.StartsWith((Join-Path $root 'Tools/Artifacts')+[IO.Path]::DirectorySeparatorChar,[StringComparison]::OrdinalIgnoreCase)-or -not $output.StartsWith((Join-Path $root 'Tools/Artifacts')+[IO.Path]::DirectorySeparatorChar,[StringComparison]::OrdinalIgnoreCase)-or(Test-Path -LiteralPath $output)){throw 'Fresh owned evidence and Tools/Artifacts binary required'}
$build=Get-Content -LiteralPath (Join-Path $prepared 'identity.json') -Raw|ConvertFrom-Json
if($build.status -ne 'BUILD_ONLY_NO_ORIGINAL_EXECUTION'){throw 'Missing successful exact build identity'}
$binary=Join-Path $root $build.binary.path
if((Get-FileHash -LiteralPath $binary).Hash -ne $build.binary.sha256 -or (Get-Item -LiteralPath $binary).LastWriteTimeUtc.Ticks -ne ([DateTime]$build.binary.writtenUtc).ToUniversalTime().Ticks){throw 'Exact binary identity changed'}
if((Get-FileHash -LiteralPath 'Tools/Native/CodecOverlapOracle/codec_arena_oracle.cpp').Hash -ne $build.sourceSha256){throw 'Reviewed source identity changed'}
if((Get-FileHash -LiteralPath (Join-Path $root $build.audit.path)).Hash -ne $build.audit.sha256){throw 'Complete raw byte audit identity changed'}
foreach($ref in $build.protected+$build.publicSources+$build.ownedIncludes+$build.auxiliaryAudits){if((Get-FileHash -LiteralPath (Join-Path $root $ref.path)).Hash -ne $ref.sha256){throw 'Protected/public source identity changed'}}
New-Item -ItemType Directory -Path $output|Out-Null
$original=Join-Path $root 'Original Translated Game/age.exe'
$reports=@()
for($repeat=0;$repeat -lt 2;$repeat++){
 $info=[Diagnostics.ProcessStartInfo]::new($binary);$info.UseShellExecute=$false;$info.CreateNoWindow=$true
 $info.WorkingDirectory=$root;$info.RedirectStandardOutput=$true;$info.RedirectStandardError=$true;$info.ArgumentList.Add($original)
 $process=[Diagnostics.Process]::Start($info);$stdout=$process.StandardOutput.ReadToEndAsync();$stderr=$process.StandardError.ReadToEndAsync()
 if(-not $process.WaitForExit(60000)){$process.Kill($true);throw 'Only owned block arena helper timed out'}
 [IO.File]::WriteAllText((Join-Path $output "repeat-$repeat.stdout.log"),$stdout.Result)
 [IO.File]::WriteAllText((Join-Path $output "repeat-$repeat.stderr.log"),$stderr.Result)
 if($process.ExitCode -ne 0){throw "Owned block arena oracle failed:repeat-$repeat exit$($process.ExitCode)"}
 $result=$stdout.Result|ConvertFrom-Json
 if($result.status -ne 'PASS_SCOPED_BLOCK_ARENA_ORACLE' -or $result.allocationCases -ne 768 -or $result.retirementCases -ne 96 -or $result.auditedInstructions -ne 84 -or $result.comparedBytes -le 0){throw 'Incomplete isolated original block arena oracle'}
 [IO.File]::WriteAllText((Join-Path $output "repeat-$repeat.json"),$stdout.Result)
 $reports+=@{repeat=$repeat;allocationCases=$result.allocationCases;retirementCases=$result.retirementCases;comparedBytes=$result.comparedBytes}
 if((Get-FileHash -LiteralPath $binary).Hash -ne $build.binary.sha256){throw 'Exact binary changed during oracle'}
}
if($reports[0].comparedBytes -ne $reports[1].comparedBytes){throw 'Nondeterministic compared-byte bookkeeping'}
foreach($ref in $build.protected){if((Get-FileHash -LiteralPath (Join-Path $root $ref.path)).Hash -ne $ref.sha256){throw 'Protected identity changed during oracle'}}
[ordered]@{status='PASS_SCOPED_BLOCK_ARENA_ORACLE';reports=$reports;binary=$build.binary;sourceSha256=$build.sourceSha256;protected=$build.protected;build=@{path=(Join-Path $prepared 'identity.json').Substring($root.Length+1);sha256=(Get-FileHash -LiteralPath (Join-Path $prepared 'identity.json')).Hash};audit=$build.audit;scope='Only block arena allocation/ripcord, owned successful bounded callbacks with logical lifetimes/deferred physical frees and fixture fill. Complete normalized state, retained chains/payloads/return offsets and callback order versus pinned public and independent bookkeeping. No original heap/failure/live init/full PCM/audio/Unity/production/C3.'}|ConvertTo-Json -Depth 7|Set-Content -LiteralPath (Join-Path $output 'identity.json')
'PASS: scoped original block arena 768 allocation /96 retirement cases twice; protected files unchanged.'



