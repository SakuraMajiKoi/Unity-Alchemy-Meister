param([string]$ArtifactDirectory='Tools/Artifacts/CombatC2f4c/Worker',
    [switch]$ObserveOnset,
    [string]$NativeDirectory='Tools/Artifacts/CombatC2f4c/Native',
    [string]$MediaFile='Tools/Artifacts/CombatC2e/DecoderVerified/MetadataCache/MVB010-426C91DBFEFB908D64147F688C93E527A73478B656D1C16D90960189E595BA11.mpg')
$ErrorActionPreference='Stop'
$root=(Get-Location).Path
$output=[IO.Path]::GetFullPath((Join-Path $root $ArtifactDirectory))
if(-not $output.StartsWith($root+[IO.Path]::DirectorySeparatorChar,[StringComparison]::OrdinalIgnoreCase)){throw 'Output outside workspace'}
$media=(Resolve-Path $MediaFile).Path
if((Get-FileHash -LiteralPath $media).Hash -ne '426C91DBFEFB908D64147F688C93E527A73478B656D1C16D90960189E595BA11'){throw 'Payload differs'}
New-Item -ItemType Directory -Force $output|Out-Null
$summaries=@()
foreach($architecture in @('x86','x64')) {
    foreach($mode in $(if($ObserveOnset){@('--worker-onset')}else{@('--worker','--worker-cancel')})) {
        foreach($repeat in 0..1) {
            $exe=(Resolve-Path (Join-Path $NativeDirectory "$architecture/movie_graph_probe.exe")).Path
            $info=[Diagnostics.ProcessStartInfo]::new($exe)
            $info.UseShellExecute=$false;$info.CreateNoWindow=$true
            $info.RedirectStandardOutput=$true;$info.RedirectStandardError=$true
            $info.ArgumentList.Add($media);$info.ArgumentList.Add($mode)
            $process=[Diagnostics.Process]::Start($info)
            $stdout=$process.StandardOutput.ReadToEndAsync();$stderr=$process.StandardError.ReadToEndAsync()
            if(-not $process.WaitForExit(60000)){$process.Kill($true);throw 'Owned worker probe timeout'}
            $name="$architecture-$($mode.TrimStart('-'))-$repeat"
            [IO.File]::WriteAllText((Join-Path $output "$name.json"),$stdout.Result)
            [IO.File]::WriteAllText((Join-Path $output "$name.stderr.log"),$stderr.Result)
            if($process.ExitCode -ne 0){throw "Worker probe failed: $name"}
            $data=$stdout.Result|ConvertFrom-Json
            if($data.finalPhase -ne 5 -or $data.stopSeconds -ne 0.9970056){throw 'Worker stop/retire differs'}
            if($data.submitMs -ge 16 -or $data.maximumSnapshotReadMs -ge 16){throw 'Host mailbox exceeds display budget'}
            if($mode -ne '--worker-cancel' -and ($data.runCalls -ne 1 -or $data.hostPolls -le 0 -or $data.currentSeconds -lt $data.stopSeconds)){throw 'Worker live clock/Run differs'}
            if($mode -eq '--worker-cancel' -and ($data.runCalls -ne 0 -or $data.currentSeconds -ne 0)){throw 'Cancelled worker started'}
            if($ObserveOnset -and ($data.observerError -ne 0 -or $data.positionObservations.Count -eq 0 -or $data.firstRenderedFromRunMs -lt 0)){throw 'Onset observation failed'}
            $during=@($data.positionObservations|Where-Object {$_.endFromRunMs -lt $data.workerRunMs -and $_.endPhase -eq 2})
            $maxQuery=($data.positionObservations|ForEach-Object {$_.endFromRunMs-$_.beginFromRunMs}|Measure-Object -Maximum).Maximum
            $summaries += [pscustomobject]@{architecture=$architecture;mode=$mode;repeat=$repeat;submitMs=$data.submitMs;maximumReadMs=$data.maximumSnapshotReadMs;workerRunMs=$data.workerRunMs;hostPolls=$data.hostPolls
                firstRenderedMs=$data.firstRenderedFromRunMs;queriesDuringRun=$during.Count;advancedDuringRun=@($during|Where-Object {$_.current -gt 0}).Count;maximumQueryMs=$maxQuery
                firstObservedCurrent=if($data.positionObservations.Count){$data.positionObservations[0].current}else{$null}}
        }
    }
}
$summaries|ConvertTo-Json|Set-Content (Join-Path $output 'summary.json')
Get-Content (Join-Path $NativeDirectory 'source-identity.json')|Set-Content (Join-Path $output 'source-identity.json')
'PASS: owned COM-worker activation, live current/stop snapshots, cancellation and joined retirement; audio onset/Unity bridge unproven.'|Set-Content (Join-Path $output 'result.txt')
Get-Content (Join-Path $output 'result.txt');$summaries|Format-Table
