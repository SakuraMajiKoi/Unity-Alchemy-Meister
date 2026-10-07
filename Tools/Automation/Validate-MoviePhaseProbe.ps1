param([string]$NativeDirectory='Tools/Artifacts/CombatC2i3/Native',
    [string]$ArtifactDirectory='Tools/Artifacts/CombatC2i3/Verified/Phases',
    [string]$EntryFixture='Tools/Artifacts/CombatC2h3/Verified/Regression/TraceFinal/engage-boundary.json',
    [string]$MediaFile='Tools/Artifacts/CombatC2e/DecoderVerified/MetadataCache/MVB010-426C91DBFEFB908D64147F688C93E527A73478B656D1C16D90960189E595BA11.mpg',
    [switch]$ExplicitSystemClock)
$ErrorActionPreference='Stop'
$taskRoot=(Get-Location).Path
$output=[IO.Path]::GetFullPath((Join-Path $taskRoot $ArtifactDirectory))
if(-not $output.StartsWith($taskRoot+[IO.Path]::DirectorySeparatorChar,[StringComparison]::OrdinalIgnoreCase)){throw 'Output outside workspace'}
$media=(Resolve-Path $MediaFile).Path
if((Get-FileHash -LiteralPath $media).Hash -ne '426C91DBFEFB908D64147F688C93E527A73478B656D1C16D90960189E595BA11'){throw 'Unapproved phase fixture'}
$entry=(Get-Content -LiteralPath $EntryFixture -Raw|ConvertFrom-Json).movieEntry
$exe=(Resolve-Path (Join-Path $NativeDirectory 'x86/movie_graph_probe.exe')).Path
$nativeIdentity=Get-Content -LiteralPath (Join-Path $NativeDirectory 'identity.json') -Raw|ConvertFrom-Json
if(-not @($nativeIdentity|Where-Object {$_.Hash -eq (Get-FileHash -LiteralPath $exe).Hash}).Count){throw 'Phase executable identity differs'}
New-Item -ItemType Directory -Force $output|Out-Null
$summaries=@()
foreach($repeat in 0..1) {
    $directory=Join-Path $output "process-$repeat"
    New-Item -ItemType Directory -Force $directory|Out-Null
    $info=[Diagnostics.ProcessStartInfo]::new($exe)
    $info.UseShellExecute=$false;$info.CreateNoWindow=$true
    $info.RedirectStandardOutput=$true;$info.RedirectStandardError=$true
    $mode=if($ExplicitSystemClock){'--system-clock-phases'}else{'--phases'}
    foreach($arg in @($media,$mode,$directory,[string]$entry.texture.Width,[string]$entry.texture.Height)){$info.ArgumentList.Add($arg)}
    $process=[Diagnostics.Process]::Start($info)
    $stdout=$process.StandardOutput.ReadToEndAsync();$stderr=$process.StandardError.ReadToEndAsync()
    if(-not $process.WaitForExit(60000)){$process.Kill($true);throw 'Owned phase worker timeout'}
    [IO.File]::WriteAllText((Join-Path $directory 'phases.json'),$stdout.Result)
    [IO.File]::WriteAllText((Join-Path $directory 'stderr.log'),$stderr.Result)
    if($process.ExitCode -ne 0){throw "Phase worker failed: process-$repeat"}
    $data=$stdout.Result|ConvertFrom-Json
    if([bool]$data.explicitSystemClock -ne [bool]$ExplicitSystemClock){throw 'Phase clock profile differs'}
    if($data.finalPhase -ne 5 -or $data.runCalls -ne 3 -or $data.verifiedVolume -ne -10000 -or $data.trials.Count -ne 3){throw 'Phase lifetime/mute differs'}
    foreach($trial in $data.trials) {
        if($trial.hresult -lt 0 -or $trial.state -ne 2 -or $trial.stopSeconds -ne 0.9970056 -or $trial.pass -ne $trial.epoch+1){throw 'Phase reply/state/clock differs'}
        $first=Get-FileHash -LiteralPath (Join-Path $directory "first-$($trial.epoch).rgba")
        if($first.Hash -ne '29B1CC6FFDB3C7551DDCAA4938E9EE59F54CFF7F6D9CC5B3B10D9F74476C091B'){throw 'Phase exact prepared picture differs'}
        $accounted=$trial.muteMs+$trial.runMs+$trial.postCurrentMs+$trial.postStopMs+$trial.postRateMs
        if($accounted -gt $trial.workerMs+0.01 -or $accounted -lt 0){throw 'Phase accounting differs'}
        $trial|Add-Member process $repeat
        $trial|Add-Member unaccountedWorkerMs ($trial.workerMs-$accounted)
        $trial|Add-Member firstPictureSha256 $first.Hash
        $summaries += $trial
    }
}
$summaries|ConvertTo-Json -Depth 6|Set-Content (Join-Path $output 'summary.json')
[ordered]@{functionalStatus='PASS';trials=$summaries.Count;runOver16ms=@($summaries|Where-Object {$_.runMs -gt 16}).Count;activationBudgetPassed=(@($summaries|Where-Object {$_.runMs -gt 16}).Count -eq 0);scope='this-host:COM-Run-isolated:not-native-process:not-audio-onset'}|ConvertTo-Json|Set-Content (Join-Path $output 'activation-gate.json')
Copy-Item -LiteralPath (Join-Path $NativeDirectory 'source-identity.json') -Destination (Join-Path $output 'source-identity.json')
'PASS: six correlated phase trials; exact prepared pixels, stopped duration, mute, EOF and joined retirement. Activation timing reported separately.'|Set-Content (Join-Path $output 'result.txt')
Get-Content (Join-Path $output 'result.txt')
$summaries|Select-Object process,epoch,runMs,postCurrentMs,postStopMs,postRateMs,firstRenderedFromRunMs|ConvertTo-Json -Compress
