param([Parameter(Mandatory=$true)][string]$PreparedDirectory,
      [Parameter(Mandatory=$true)][string]$ArtifactDirectory)
$ErrorActionPreference='Stop'
$root=(Get-Location).Path
$artifactRoot=[IO.Path]::GetFullPath((Join-Path $root 'Tools/Artifacts'))+[IO.Path]::DirectorySeparatorChar
$prepared=[IO.Path]::GetFullPath((Join-Path $root $PreparedDirectory))
$output=[IO.Path]::GetFullPath((Join-Path $root $ArtifactDirectory))
if(-not $prepared.StartsWith($artifactRoot,[StringComparison]::OrdinalIgnoreCase)-or -not $output.StartsWith($artifactRoot,[StringComparison]::OrdinalIgnoreCase)-or(Test-Path -LiteralPath $output)){throw 'Fresh owned Tools/Artifacts evidence required'}
$build=Get-Content -LiteralPath (Join-Path $prepared 'identity.json') -Raw|ConvertFrom-Json
if($build.status -ne 'BUILD_ONLY_NO_ORIGINAL_EXECUTION'){throw 'Successful exact build required'}
$binary=Join-Path $root $build.binary.path
if((Get-FileHash -LiteralPath $binary).Hash -ne $build.binary.sha256-or(Get-Item -LiteralPath $binary).LastWriteTimeUtc.Ticks -ne ([DateTime]$build.binary.writtenUtc).ToUniversalTime().Ticks){throw 'Exact binary changed'}
$pins=@($build.publicSources)+@($build.sourcePins)+@($build.generatedIncludes)+@($build.responseFiles)+@($build.audits)+@($build.acceptances)+@($build.protected)
foreach($ref in $pins){if((Get-FileHash -LiteralPath (Join-Path $root $ref.path)).Hash -ne $ref.sha256){throw "Changed reviewed dependency: $($ref.path)"}}
$baselinePins=@(@{path='Tools/Artifacts/CombatC3Animated/NativeOggCpu477Compared/repeat-0.json';sha256=(Get-FileHash 'Tools/Artifacts/CombatC3Animated/NativeOggCpu477Compared/repeat-0.json').Hash},@{path='Tools/Artifacts/CombatC3Animated/NativeOggContexts473Compared/repeat-0.json';sha256=(Get-FileHash 'Tools/Artifacts/CombatC3Animated/NativeOggContexts473Compared/repeat-0.json').Hash})
foreach($name in @('NativeGenuineInteger468Acceptance.json','NativeGenuineStream467Acceptance.json','ManagedOgg384Acceptance.json')){
    $path='Tools/Artifacts/CombatC3Animated/'+$name;$manifest=Get-Content -LiteralPath $path -Raw|ConvertFrom-Json
    if(-not$manifest.status.StartsWith('PASS_SCOPED_')){throw 'Accepted baseline unavailable'}
    $baselinePins+=@{path=$path;sha256=(Get-FileHash -LiteralPath $path).Hash}
    $baselinePins+=@($manifest.reports)
}
foreach($ref in $baselinePins){if((Get-FileHash -LiteralPath (Join-Path $root $ref.path)).Hash -ne $ref.sha256){throw 'Accepted float/integer baseline changed'}}
$pins+=@($baselinePins)
$fixtureRoot='Tools/Artifacts/CombatC3Animated/ManagedOgg384Final/repeat-0'
$signal=Get-Content -LiteralPath (Join-Path $root "$fixtureRoot/candidate-signal384-tests.json") -Raw|ConvertFrom-Json
$silence=Get-Content -LiteralPath (Join-Path $root "$fixtureRoot/candidate-ogg382-tests.json") -Raw|ConvertFrom-Json
if($signal.status -ne 'PASS_SCOPED_NON_SILENT_CODEC_BINDING'-or$silence.status -ne 'PASS_SCOPED_MANAGED_REAL_CODEC_CANDIDATE'){throw 'Owned fixture provenance unavailable'}
$fixtures=@()
foreach($kind in @('stereo','silence')){foreach($bits in @(24,53)){
    $path="$fixtureRoot/owned-$kind-$bits.ogg"
    $row=if($kind -eq 'stereo'){@($signal.rows|Where-Object initial -eq $bits)}else{@($silence.rows|Where-Object precision -eq $bits)}
    if($row.Count -ne 1){throw 'Ambiguous owned fixture provenance'}
    $hash=if($kind -eq 'stereo'){$row[0].encodedSha256}else{$row[0].fixtureSha256}
    $length=if($kind -eq 'stereo'){$row[0].encodedBytes}else{$row[0].fixtureBytes}
    if((Get-FileHash -LiteralPath (Join-Path $root $path)).Hash -ne $hash-or(Get-Item -LiteralPath (Join-Path $root $path)).Length -ne $length){throw 'Owned fixture bytes changed'}
    $fixtures+=@{path=$path;sha256=$hash;length=$length}
}}
New-Item -ItemType Directory -Path $output|Out-Null
$reports=@()
for($repeat=0;$repeat -lt 2;$repeat++){
    $info=[Diagnostics.ProcessStartInfo]::new($binary);$info.UseShellExecute=$false;$info.CreateNoWindow=$true
    $info.WorkingDirectory=$root;$info.RedirectStandardOutput=$true;$info.RedirectStandardError=$true
    $info.ArgumentList.Add((Join-Path $root 'Original Translated Game/age.exe'))
    foreach($ref in $fixtures){$info.ArgumentList.Add((Join-Path $root $ref.path))}
    $process=[Diagnostics.Process]::Start($info);$stdout=$process.StandardOutput.ReadToEndAsync();$stderr=$process.StandardError.ReadToEndAsync()
    $timer=[Diagnostics.Stopwatch]::StartNew()
    $timedOut=-not $process.WaitForExit(60000)
    if($timedOut){$process.Kill($true);$process.WaitForExit()}
    $timer.Stop()
    [IO.File]::WriteAllText((Join-Path $output "repeat-$repeat.stdout.log"),$stdout.Result)
    [IO.File]::WriteAllText((Join-Path $output "repeat-$repeat.stderr.log"),$stderr.Result)
    [ordered]@{exitCode=$process.ExitCode;timedOut=$timedOut;seconds=$timer.Elapsed.TotalSeconds;binary=$build.binary}|ConvertTo-Json -Depth 4|Set-Content (Join-Path $output "repeat-$repeat.process.json")
    if($timedOut){throw 'Only owned whole float PCM process timed out; output retained'}
    if($process.ExitCode -ne 0){throw "Owned whole float PCM failed: repeat-$repeat exit$($process.ExitCode)"}
    $result=$stdout.Result|ConvertFrom-Json
    if($result.status -ne 'PASS_SCOPED_NATIVE_OGG_WORKER_VTABLE_ORACLE'-or$result.cases -ne 16-or$result.streams -ne 32-or$result.audioPackets -ne 2160-or$result.frames -ne 336896-or$result.preflights -ne 4224-or$result.integerBytes -ne 1198080-or$result.decodedBooks -ne 1344-or$result.reads -le 0-or$result.retirements -le 0-or$result.comparedBytes -le 0){throw 'Incomplete genuine whole stream oracle'}
    $priorInteger=Get-Content -LiteralPath 'Tools/Artifacts/CombatC3Animated/NativeGenuineInteger468QualifiedCompared/repeat-0.json' -Raw|ConvertFrom-Json
    $priorFloat=Get-Content -LiteralPath 'Tools/Artifacts/CombatC3Animated/NativeGenuineStream467BaselineCompared/repeat-0.json' -Raw|ConvertFrom-Json
    if($result.integerHashes.Count -ne 32-or$result.pcmHashes.Count -ne 32){throw 'Incomplete actual worker stream hashes'}
    $baseline=Get-Content 'Tools/Artifacts/CombatC3Animated/NativeOggCpu477Compared/repeat-0.json' -Raw|ConvertFrom-Json
    for($i=0;$i -lt 32;$i++){
        #478 fixture/initial/flag/epoch;477 fixture/initial/decode/flag/epoch. Real worker decode is53.
        $f=[int][Math]::Floor($i/8);$local=$i%8;$initial=[int][Math]::Floor($local/4);$flag=([int][Math]::Floor($local/2))%2;$epoch=$local%2;$j=$f*16+$initial*8+4+$flag*2+$epoch
        if($result.pcmHashes[$i] -ne $baseline.pcmHashes[$j]-or$result.integerHashes[$i] -ne $baseline.integerHashes[$j]){throw 'Actual native worker decode or rewind changed proven native float/S16 state'}
    }
    [IO.File]::WriteAllText((Join-Path $output "repeat-$repeat.json"),$stdout.Result);$reports+=@{result=$result;seconds=$timer.Elapsed.TotalSeconds}
}
if(($reports[0].result|ConvertTo-Json -Compress) -ne ($reports[1].result|ConvertTo-Json -Compress)){throw 'Nondeterministic oracle report'}
foreach($ref in $pins+$fixtures+@($build.binary)){if((Get-FileHash -LiteralPath (Join-Path $root $ref.path)).Hash -ne $ref.sha256){throw 'Evidence identity changed during test'}}
$provenance=@("$fixtureRoot/candidate-signal384-tests.json","$fixtureRoot/candidate-ogg382-tests.json")|ForEach-Object{@{path=$_;sha256=(Get-FileHash -LiteralPath (Join-Path $root $_)).Hash}}
[ordered]@{status='PASS_SCOPED_NATIVE_OGG_WORKER_VTABLE_ORACLE';reports=$reports;binary=$build.binary;build=@{path=(Join-Path $prepared 'identity.json').Substring($root.Length+1);sha256=(Get-FileHash -LiteralPath (Join-Path $prepared 'identity.json')).Hash};runner=@{path='Tools/Automation/Test-NativeOggVtable481.ps1';sha256=(Get-FileHash -LiteralPath 'Tools/Automation/Test-NativeOggVtable481.ps1').Hash};fixtures=$fixtures;provenance=$provenance;baselines=$baselinePins;protected=$build.protected;scope=$reports[0].result.scope}|ConvertTo-Json -Depth 10|Set-Content -LiteralPath (Join-Path $output 'identity.json')
'PASS: native owned-fixture Ogg page/packet/lifetime family twice; owned encoded fixtures and protected files unchanged.'
