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
    if($timedOut){throw 'Only owned whole integer PCM process timed out; output retained'}
    if($process.ExitCode -ne 0){throw "Owned whole integer PCM failed: repeat-$repeat exit$($process.ExitCode)"}
    $result=$stdout.Result|ConvertFrom-Json
    if($result.status -ne 'PASS_SCOPED_WHOLE_INTEGER_PCM_ORACLE'-or$result.synthesisCases -ne 1080-or$result.memoPreflightCases -ne 2112-or$result.streams -ne 16-or$result.frames -ne 168448-or$result.drainCalls -ne 2128-or$result.pendingRejects -ne 1064-or$result.readRejects -ne 1064-or$result.pcmHashes.Count -ne 16-or$result.streamRows.Count -ne 16-or$result.comparedBytes -ne 149804032-or$result.integerPublications -ne 1064-or$result.integerComparedBytes -ne 11842176){throw 'Incomplete scoped whole integer PCM oracle'}
    for($i=0;$i -lt 16;$i++){
        $row=$result.streamRows[$i]
        if($row.fixtureArgument -ne (2+[int][Math]::Floor($i/4))-or$row.precision -ne @(24,53)[$i%2]-or$row.fixtureRawFlag -ne [int][Math]::Floor(($i%4)/2)-or$row.frames -ne $(if($i -lt 8){16384}else{4672})-or$row.finalGranule -ne $(if($i -lt 8){16384}else{4096})-or$row.channels -ne $(if($i -lt 8){2}else{1})-or$row.pcmSha256 -ne $result.pcmHashes[$i]){throw 'Unexpected whole integer PCM row provenance'}
        if(($i%4) -ge 2-and$row.pcmSha256 -ne $result.streamRows[$i-2].pcmSha256){throw 'Native integer dispatch branches produce different complete stream bytes'}
    }
    [IO.File]::WriteAllText((Join-Path $output "repeat-$repeat.json"),$stdout.Result);$reports+=@{result=$result;seconds=$timer.Elapsed.TotalSeconds}
}
if(($reports[0].result|ConvertTo-Json -Compress) -ne ($reports[1].result|ConvertTo-Json -Compress)){throw 'Nondeterministic oracle report'}
foreach($ref in $pins+$fixtures+@($build.binary)){if((Get-FileHash -LiteralPath (Join-Path $root $ref.path)).Hash -ne $ref.sha256){throw 'Evidence identity changed during test'}}
$provenance=@("$fixtureRoot/candidate-signal384-tests.json","$fixtureRoot/candidate-ogg382-tests.json")|ForEach-Object{@{path=$_;sha256=(Get-FileHash -LiteralPath (Join-Path $root $_)).Hash}}
[ordered]@{status='PASS_SCOPED_WHOLE_INTEGER_PCM_ORACLE';reports=$reports;binary=$build.binary;build=@{path=(Join-Path $prepared 'identity.json').Substring($root.Length+1);sha256=(Get-FileHash -LiteralPath (Join-Path $prepared 'identity.json')).Hash};runner=@{path='Tools/Automation/Test-NativeIntegerStream428.ps1';sha256=(Get-FileHash -LiteralPath 'Tools/Automation/Test-NativeIntegerStream428.ps1').Hash};fixtures=$fixtures;provenance=$provenance;protected=$build.protected;scope=$reports[0].result.scope}|ConvertTo-Json -Depth 10|Set-Content -LiteralPath (Join-Path $output 'identity.json')
'PASS: scoped original whole integer PCM twice; owned encoded fixtures and protected files unchanged.'
