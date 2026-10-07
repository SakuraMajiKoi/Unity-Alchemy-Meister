param([string]$ArtifactDirectory='Tools/Artifacts/CombatC2f3/Samples',
    [string]$NativeDirectory='Tools/Artifacts/CombatC2f3/Native',
    [int]$Repeats=3,
    [string]$MediaFile='Tools/Artifacts/CombatC2e/DecoderVerified/MetadataCache/MVB010-426C91DBFEFB908D64147F688C93E527A73478B656D1C16D90960189E595BA11.mpg')
$ErrorActionPreference='Stop'
if($Repeats -lt 1 -or $Repeats -gt 3){throw 'Repeat count outside bounded probe scope'}
$root=(Get-Location).Path
$output=[IO.Path]::GetFullPath((Join-Path $root $ArtifactDirectory))
if(-not $output.StartsWith($root+[IO.Path]::DirectorySeparatorChar,[StringComparison]::OrdinalIgnoreCase)){throw 'Output outside workspace'}
$media=(Resolve-Path $MediaFile).Path
if((Get-FileHash -LiteralPath $media).Hash -ne '426C91DBFEFB908D64147F688C93E527A73478B656D1C16D90960189E595BA11'){throw 'Payload differs'}
New-Item -ItemType Directory -Force $output|Out-Null
$summaries=@()
foreach($architecture in @('x86','x64')) {
    foreach($repeat in 0..($Repeats-1)) {
        $exe=(Resolve-Path (Join-Path $NativeDirectory "$architecture/movie_graph_probe.exe")).Path
        $info=[Diagnostics.ProcessStartInfo]::new($exe)
        $info.UseShellExecute=$false;$info.CreateNoWindow=$true
        $info.RedirectStandardOutput=$true;$info.RedirectStandardError=$true
        $info.ArgumentList.Add($media);$info.ArgumentList.Add('--samples')
        $process=[Diagnostics.Process]::Start($info)
        $stdout=$process.StandardOutput.ReadToEndAsync();$stderr=$process.StandardError.ReadToEndAsync()
        if(-not $process.WaitForExit(60000)){$process.Kill($true);throw 'Owned sample probe timeout'}
        [IO.File]::WriteAllText((Join-Path $output "$architecture-$repeat.json"),$stdout.Result)
        [IO.File]::WriteAllText((Join-Path $output "$architecture-$repeat.stderr.log"),$stderr.Result)
        if($process.ExitCode -ne 0){throw "Sample probe exit $($process.ExitCode): $architecture"}
        $data=$stdout.Result|ConvertFrom-Json
        if($data.verifiedVolume -ne -10000){throw 'Sample graph not muted'}
        if($data.pointerBytes -ne $(if($architecture -eq 'x86'){4}else{8}) -or $data.runs.Count -ne 3){throw 'Probe shape differs'}
        if(($data.runs.requestedSeconds -join ',') -ne '0,0.25,0'){throw 'Seek/restart sequence differs'}
        if($data.pcm.rate -ne 44100 -or $data.pcm.channels -ne 2 -or $data.pcm.blockAlign -ne 4 -or $data.pcm.bits -ne 16){throw 'PCM negotiation differs'}
        foreach($run in $data.runs) {
            $offset=[long]($run.requestedSeconds*10000000)
            foreach($segments in @(@($run.videoSegments),@($run.audioSegments))) {
                if($segments.Count -ne 1 -or $segments[0].start100ns -ne $offset -or $segments[0].end100ns -ne 9970056 -or $segments[0].rate -ne 1){throw 'Segment seek/stop differs'}
            }
            foreach($stream in @(@($run.videoDelivered),@($run.videoRendered),@($run.audioDelivered))) {
                if($stream.Count -eq 0){throw 'Empty delivered stream'}
                $previous=[long]::MinValue
                foreach($sample in $stream) {
                    if($sample.timeHresult -ne 0 -or $sample.end100ns -le $sample.start100ns -or $sample.start100ns -lt $previous){throw 'Invalid/nonmonotonic sample timestamp'}
                    if($sample.mediaHresult -ne -2147220911){throw 'Media-time availability changed'}
                    $previous=$sample.start100ns
                }
            }
            foreach($sample in $run.videoDelivered){
                if($sample.bytes -ne 406272){throw 'RGB24 sample dimensions differ'}
                $absolute=$sample.start100ns+$offset
                $nearest=[math]::Round(($absolute+55)*30/10000000)
                # Decoder rational-time conversion varies by at most two 100 ns ticks.
                if($nearest -lt 0 -or $nearest -gt 21 -or [math]::Abs($absolute+55-$nearest*10000000/30) -gt 2){throw 'Video timestamp origin/cadence differs'}
            }
            foreach($sample in $run.videoRendered){
                if($sample.bytes -ne 406272 -or -not @($run.videoDelivered|Where-Object {$_.start100ns -eq $sample.start100ns -and $_.end100ns -eq $sample.end100ns}).Count){throw 'Renderer sample absent from decoder delivery'}
            }
            $audioBytes=($run.audioDelivered|Measure-Object bytes -Sum).Sum
            $expectedBytes=if($offset -eq 0){133632}else{87552}
            if($audioBytes -ne $expectedBytes){throw 'PCM sample count differs'}
            if($run.audioDelivered[-1].end100ns+$offset -ne 7575394){throw 'Audio endpoint differs'}
            $previous=$run.requestedSeconds
            foreach($clock in $run.clocks){
                if([math]::Abs($clock.stopSeconds-0.9970056) -gt 0.00000001 -or $clock.currentSeconds -lt $previous -or $clock.currentSeconds -gt $clock.stopSeconds){throw 'Current/stop clock contract differs'}
                $previous=$clock.currentSeconds
            }
            if($run.completedMs -le 0 -or $run.completedMs -ge 5000 -or $run.clocks[-1].currentSeconds -ne $run.clocks[-1].stopSeconds){throw 'EOF did not clamp current to stop'}
            $summaries += [pscustomobject]@{architecture=$architecture;repeat=$repeat;seek=$run.requestedSeconds
                videoDelivered=$run.videoDelivered.Count;videoRendered=$run.videoRendered.Count;audioDelivered=$run.audioDelivered.Count
                pcmFrames=$audioBytes/4;completedMs=$run.completedMs
                firstStopMs=($run.clocks|Where-Object {$_.currentSeconds -eq $_.stopSeconds}|Select-Object -First 1).elapsedMs
                lastCurrent=$run.clocks[-1].currentSeconds;stop=$run.clocks[-1].stopSeconds}
        }
    }
}
$summaries|ConvertTo-Json -Depth 5|Set-Content (Join-Path $output 'summary.json')
[ordered]@{mediaSha256=(Get-FileHash -LiteralPath $media).Hash;sourceIdentity=(Get-Content (Join-Path $NativeDirectory 'source-identity.json') -Raw|ConvertFrom-Json)
    binaries=@(foreach($architecture in @('x86','x64')){[ordered]@{architecture=$architecture;sha256=(Get-FileHash (Join-Path $NativeDirectory "$architecture/movie_graph_probe.exe")).Hash}})}|ConvertTo-Json -Depth 7|Set-Content (Join-Path $output 'identity.json')
$summaries|Format-Table
'PASS: silent numeric timestamps, segment seek, PCM counts and EOF/current-stop contracts.'|Set-Content (Join-Path $output 'result.txt')
Get-Content (Join-Path $output 'result.txt')
