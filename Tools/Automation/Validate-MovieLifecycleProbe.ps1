param([string]$ArtifactDirectory='Tools/Artifacts/CombatC2f4/Lifecycle',
    [string]$NativeDirectory='Tools/Artifacts/CombatC2f4/Native',
    [switch]$ImmediateActivation,
    [int]$Repeats=2,
    [string]$MediaFile='Tools/Artifacts/CombatC2e/DecoderVerified/MetadataCache/MVB010-426C91DBFEFB908D64147F688C93E527A73478B656D1C16D90960189E595BA11.mpg')
$ErrorActionPreference='Stop'
if($Repeats -lt 1 -or $Repeats -gt 3){throw 'Repeat count outside bounded scope'}
$root=(Get-Location).Path
$output=[IO.Path]::GetFullPath((Join-Path $root $ArtifactDirectory))
if(-not $output.StartsWith($root+[IO.Path]::DirectorySeparatorChar,[StringComparison]::OrdinalIgnoreCase)){throw 'Output outside workspace'}
$media=(Resolve-Path $MediaFile).Path
$mediaHash=(Get-FileHash -LiteralPath $media).Hash
if($mediaHash -ne '426C91DBFEFB908D64147F688C93E527A73478B656D1C16D90960189E595BA11'){throw 'Payload differs'}
New-Item -ItemType Directory -Force $output|Out-Null
$summaries=@()
foreach($architecture in @('x86','x64')) {
    foreach($repeat in 0..($Repeats-1)) {
        $exe=(Resolve-Path (Join-Path $NativeDirectory "$architecture/movie_graph_probe.exe")).Path
        $info=[Diagnostics.ProcessStartInfo]::new($exe)
        $info.UseShellExecute=$false;$info.CreateNoWindow=$true
        $info.RedirectStandardOutput=$true;$info.RedirectStandardError=$true
        $info.ArgumentList.Add($media);$info.ArgumentList.Add($(if($ImmediateActivation){'--lifecycle-immediate'}else{'--lifecycle'}))
        $process=[Diagnostics.Process]::Start($info)
        $stdout=$process.StandardOutput.ReadToEndAsync();$stderr=$process.StandardError.ReadToEndAsync()
        if(-not $process.WaitForExit(60000)){$process.Kill($true);throw 'Owned lifecycle probe timeout'}
        [IO.File]::WriteAllText((Join-Path $output "$architecture-$repeat.json"),$stdout.Result)
        [IO.File]::WriteAllText((Join-Path $output "$architecture-$repeat.stderr.log"),$stderr.Result)
        if($process.ExitCode -ne 0){throw "Lifecycle probe exit $($process.ExitCode): $architecture"}
        $data=$stdout.Result|ConvertFrom-Json
        if($data.epochs.Count -ne 4 -or $data.pointerBytes -ne $(if($architecture -eq 'x86'){4}else{8})){throw 'Probe shape differs'}
        if($data.warmupVolume -ne -10000){throw 'Cold warmup not muted'}
        foreach($epoch in $data.epochs) {
            if($epoch.verifiedVolume -ne -10000 -or $epoch.finalState -ne 0){throw 'Mute/stop contract differs'}
            if($epoch.stopSeconds -ne 0.9970056 -or $epoch.beforeStopSeconds -lt $epoch.stopSeconds){throw 'Native completion predicate differs'}
            if($epoch.currentBeforeRun -ne $epoch.requestedSeconds){throw 'Prepared current advanced'}
            if($epoch.positionCompleteMs -ge 5000){throw 'Completion exceeded owned bound'}
            if($epoch.prepared -and ($epoch.samplesBeforeRun -lt 1 -or $epoch.rendered.Count -lt 1)){throw 'Preroll first sample absent'}
            foreach($segments in @(@($epoch.videoSegments),@($epoch.audioSegments))) {
                if($segments.Count -ne 1 -or [math]::Abs($segments[0].start100ns-$epoch.requestedSeconds*10000000) -gt 1 -or $segments[0].end100ns -ne 9970056 -or $segments[0].rate -ne 1){throw 'Retained seek/segment contract differs'}
            }
            $summaries += [pscustomobject]@{architecture=$architecture;repeat=$repeat;epoch=$epoch.epoch
                prepared=$epoch.prepared;constructionMs=$data.constructionMs;coldWarmupMs=$data.coldWarmupRunMs;warmupTotalMs=$data.warmupTotalMs;prepareMs=$epoch.preparationMs
                samplesBeforeRun=$epoch.samplesBeforeRun;runCallMs=$epoch.runCallMs;completeMs=$epoch.positionCompleteMs
                videoSinkRunMs=$epoch.videoSinkRunMs;videoTapRunMs=$epoch.videoTapRunMs;audioTapRunMs=$epoch.audioTapRunMs;pauseHoldMs=$data.pauseHoldMs
                observedEvents=$epoch.completeEventsObserved;afterStop=$epoch.afterStopSeconds}
        }
    }
}
$summaries|ConvertTo-Json -Depth 5|Set-Content (Join-Path $output 'summary.json')
[ordered]@{mediaSha256=$mediaHash;sourceIdentity=(Get-Content (Join-Path $NativeDirectory 'source-identity.json') -Raw|ConvertFrom-Json)
    binaries=@(foreach($architecture in @('x86','x64')){[ordered]@{architecture=$architecture;sha256=(Get-FileHash (Join-Path $NativeDirectory "$architecture/movie_graph_probe.exe")).Hash}})}|ConvertTo-Json -Depth 7|Set-Content (Join-Path $output 'identity.json')
$summaries|Format-Table
'PASS: muted retained graph preroll, paused stability, native current/stop completion, seek/restart/near-end and teardown.'|Set-Content (Join-Path $output 'result.txt')
Get-Content (Join-Path $output 'result.txt')
$slow=@($summaries|Where-Object {$_.prepared -and $_.runCallMs -ge 16})
$readiness=[ordered]@{displayBudgetMs=16;preparedRunBudgetPass=($slow.Count -eq 0);slowPreparedEpochs=$slow
    canonicalSurfaceReadyProven=$false;unityIntegrationReady=$false}
$readiness|ConvertTo-Json -Depth 5|Set-Content (Join-Path $output 'readiness.json')
$(if($slow.Count){'FAIL: prepared Run exceeds display budget; synchronous Unity integration forbidden.'}else{'OPEN: Run budget passes this matrix; canonical first-frame/Unity readiness still unproven.'})|Set-Content (Join-Path $output 'readiness-result.txt')
Get-Content (Join-Path $output 'readiness-result.txt')
