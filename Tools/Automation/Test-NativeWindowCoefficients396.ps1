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
if((Get-FileHash -LiteralPath 'Tools/Native/CodecOverlapOracle/codec_window_coefficients.cpp').Hash -ne $build.sourceSha256){throw 'Reviewed source identity changed'}
if((Get-FileHash -LiteralPath (Join-Path $root $build.audit.path)).Hash -ne $build.audit.sha256){throw 'Complete raw byte audit identity changed'}
foreach($ref in $build.protected+$build.publicSources+$build.ownedIncludes+$build.auxiliaryAudits){if((Get-FileHash -LiteralPath (Join-Path $root $ref.path)).Hash -ne $ref.sha256){throw 'Protected/public source identity changed'}}
New-Item -ItemType Directory -Path $output|Out-Null
$original=Join-Path $root 'Original Translated Game/age.exe'
$reports=@()
for($repeat=0;$repeat -lt 2;$repeat++){
 $info=[Diagnostics.ProcessStartInfo]::new($binary);$info.UseShellExecute=$false;$info.CreateNoWindow=$true
 $info.WorkingDirectory=$root;$info.RedirectStandardOutput=$true;$info.RedirectStandardError=$true;$info.ArgumentList.Add($original)
 $process=[Diagnostics.Process]::Start($info);$stdout=$process.StandardOutput.ReadToEndAsync();$stderr=$process.StandardError.ReadToEndAsync()
 if(-not $process.WaitForExit(60000)){$process.Kill($true);throw 'Only owned controlled window coefficient helper timed out'}
 [IO.File]::WriteAllText((Join-Path $output "repeat-$repeat.stdout.log"),$stdout.Result)
 [IO.File]::WriteAllText((Join-Path $output "repeat-$repeat.stderr.log"),$stderr.Result)
 if($process.ExitCode -ne 0){throw "Owned controlled window coefficient oracle failed:repeat-$repeat exit$($process.ExitCode)"}
 $result=$stdout.Result|ConvertFrom-Json
 if($result.status -ne 'PASS_SCOPED_CONTROLLED_WINDOW_COEFFICIENT_ORACLE' -or $result.cases -ne 12 -or $result.constructorInstructions -ne 60){throw 'Incomplete isolated original controlled window coefficient oracle'}
 [IO.File]::WriteAllText((Join-Path $output "repeat-$repeat.json"),$stdout.Result)
 $reports+=@{repeat=$repeat;cases=$result.cases;comparedBytes=$result.comparedBytes}
 if((Get-FileHash -LiteralPath $binary).Hash -ne $build.binary.sha256){throw 'Exact binary changed during oracle'}
}
foreach($ref in $build.protected){if((Get-FileHash -LiteralPath (Join-Path $root $ref.path)).Hash -ne $ref.sha256){throw 'Protected identity changed during oracle'}}
[ordered]@{status='PASS_SCOPED_CONTROLLED_WINDOW_COEFFICIENT_ORACLE';reports=$reports;binary=$build.binary;sourceSha256=$build.sourceSha256;protected=$build.protected;build=@{path=(Join-Path $prepared 'identity.json').Substring($root.Length+1);sha256=(Get-FileHash -LiteralPath (Join-Path $prepared 'identity.json')).Hash};audit=$build.audit;scope='Only controlled original148-byte window constructor arithmetic/sequence with bounded owned allocation/retirement and audited finite SSE2 sine callbacks.12 cases twice: x8724/53, left128/1024, types0/-1/1. Exact file snapshots, MXCSR1F80, complete caller restoration. Not original allocator/CRT/live globals/native initialization/full PCM/audio/persistence/Unity/production/C3 acceptance.'}|ConvertTo-Json -Depth 7|Set-Content -LiteralPath (Join-Path $output 'identity.json')
'PASS: scoped original controlled window coefficient 12 cases twice; protected files unchanged.'
