param([string]$NativeDirectory='Tools/Artifacts/CombatC3a/Native',
    [string]$ArtifactDirectory='Tools/Artifacts/CombatC3a/Verified/Sinks')
$ErrorActionPreference='Stop'
$taskRoot=(Get-Location).Path
$output=[IO.Path]::GetFullPath((Join-Path $taskRoot $ArtifactDirectory))
if(-not $output.StartsWith($taskRoot+[IO.Path]::DirectorySeparatorChar,[StringComparison]::OrdinalIgnoreCase)){throw 'Sink output outside workspace'}
$media=(Resolve-Path 'Tools/Artifacts/CombatC2e/DecoderVerified/MetadataCache/MVB010-426C91DBFEFB908D64147F688C93E527A73478B656D1C16D90960189E595BA11.mpg').Path
if((Get-FileHash -LiteralPath $media).Hash -ne '426C91DBFEFB908D64147F688C93E527A73478B656D1C16D90960189E595BA11'){throw 'Unapproved sink source'}
$entry=(Get-Content -LiteralPath 'Tools/Artifacts/CombatC2j/Verified/CallerObserved/TraceFinal/engage-boundary.json' -Raw|ConvertFrom-Json).movieEntry
$exe=(Resolve-Path (Join-Path $NativeDirectory 'x86/movie_graph_probe.exe')).Path
$identity=Get-Content -LiteralPath (Join-Path $NativeDirectory 'identity.json') -Raw|ConvertFrom-Json
if(-not @($identity|Where-Object {$_.Hash -eq (Get-FileHash -LiteralPath $exe).Hash}).Count){throw 'Sink executable identity mismatch'}
$protectedPaths=@('Ported Game/Saves/QUICKSAVE.KPS','Ported Game/Saves/QUICKSAVE.KPS.bak','Ported Game/Build/KamidoriPort_Data/Managed/Assembly-CSharp.dll')
$before=@($protectedPaths|ForEach-Object {(Get-FileHash -LiteralPath $_).Hash})
New-Item -ItemType Directory -Force $output|Out-Null
$summaries=@();$expectedPcm=$null;$expectedSamples=$null;$expectedPictures=$null
foreach($repeat in 0..1) {
    $directory=Join-Path $output "process-$repeat";New-Item -ItemType Directory -Force $directory|Out-Null
    $info=[Diagnostics.ProcessStartInfo]::new($exe);$info.UseShellExecute=$false;$info.CreateNoWindow=$true
    $info.RedirectStandardOutput=$true;$info.RedirectStandardError=$true
    foreach($arg in @($media,'--sinks',$directory,[string]$entry.texture.Width,[string]$entry.texture.Height)){$info.ArgumentList.Add($arg)}
    $process=[Diagnostics.Process]::Start($info);$stdout=$process.StandardOutput.ReadToEndAsync();$stderr=$process.StandardError.ReadToEndAsync()
    if(-not $process.WaitForExit(60000)){$process.Kill($true);throw 'Owned sink experiment timeout'}
    [IO.File]::WriteAllText((Join-Path $directory 'sinks.json'),$stdout.Result)
    [IO.File]::WriteAllText((Join-Path $directory 'stderr.log'),$stderr.Result)
    if($process.ExitCode -ne 0){throw "Sink experiment failed: process-$repeat"}
    $data=$stdout.Result|ConvertFrom-Json
    if($data.profiles.Count -ne 5){throw 'Sink profiles missing'}
    $canonical=@($data.profiles|Where-Object {$_.profile -eq 3})[0]
    $canonicalPictures=@($canonical.deliveredPictures|ForEach-Object {[ordered]@{start=$_.start100ns;end=$_.end100ns;sha256=(Get-FileHash -LiteralPath (Join-Path $directory $_.file)).Hash}})
    if($canonicalPictures.Count -lt 2){throw 'System-clock decoder reference incomplete'}
    foreach($profile in $data.profiles){
        if($profile.runHresult -lt 0 -or $profile.verifiedDetachedOrActiveVolume -ne -10000 -or $profile.stopSeconds -ne .9970056 -or $profile.currentSeconds -lt $profile.stopSeconds){throw 'Sink mute/duration/EOF mismatch'}
        $pixelHash=(Get-FileHash -LiteralPath (Join-Path $directory "profile-$($profile.profile).rgba")).Hash
        if($pixelHash -ne '29B1CC6FFDB3C7551DDCAA4938E9EE59F54CFF7F6D9CC5B3B10D9F74476C091B'){throw 'Sink approved first picture mismatch'}
        $pcmPath=Join-Path $directory "profile-$($profile.profile).pcm"
        $pcmHash=(Get-FileHash -LiteralPath $pcmPath).Hash
        $samples=$profile.audioDelivered|Select-Object start100ns,end100ns,bytes,timeHresult,mediaHresult,mediaStart,mediaEnd|ConvertTo-Json -Compress
        if(-not $expectedPcm){$expectedPcm=$pcmHash;$expectedSamples=$samples}
        $pcmMatches=($pcmHash -eq $expectedPcm -and $samples -eq $expectedSamples)
        # Detached stopped DirectSound clock is a deliberate negative control;
        # original failed output exposed apparent EOF with incomplete samples.
        if($profile.profile -ne 4 -and -not $pcmMatches){throw 'Sink PCM bytes or timestamps differ'}
        if($profile.profile -eq 4 -and $pcmMatches){throw 'Detached-clock negative control changed; review required'}
        if($profile.profile -ne 4 -and ($profile.clockBeforeHresult -lt 0 -or $profile.clockAfterHresult -lt 0 -or $profile.clockAfter100ns -le $profile.clockBefore100ns)){throw 'Sink reference clock failed or stopped'}
        if($profile.firstRenderedStart100ns -ne -55 -or $profile.videoRendered.Count -eq 0){throw 'Sink first rendered timestamp differs'}
        # Compare complete decoder delivery, then require each rendered picture
        # to match its timestamped delivery. Scheduling may drop late pictures;
        # dropped-count differences remain explicit cadence evidence, not parity.
        $delivered=@($profile.deliveredPictures|ForEach-Object {[ordered]@{start=$_.start100ns;end=$_.end100ns;sha256=(Get-FileHash -LiteralPath (Join-Path $directory $_.file)).Hash}})
        $pictures=$delivered|ConvertTo-Json -Compress
        if(-not $expectedPictures){$expectedPictures=$canonicalPictures|ConvertTo-Json -Compress}
        foreach($picture in $delivered){
            $reference=@($canonicalPictures|Where-Object {$_.start -eq $picture.start -and $_.end -eq $picture.end})
            if($reference.Count -ne 1 -or $reference[0].sha256 -ne $picture.sha256){throw 'Sink corresponding decoded picture differs'}
        }
        $deliveryMatches=($pictures -eq $expectedPictures)
        if($profile.profile -in @(1,2,3) -and -not $deliveryMatches){throw 'System-clock full decoder sequence differs'}
        foreach($picture in $profile.renderedPictures){
            $matched=@($delivered|Where-Object {$_.start -eq $picture.start100ns -and $_.end -eq $picture.end100ns})
            if($matched.Count -ne 1 -or $matched[0].sha256 -ne (Get-FileHash -LiteralPath (Join-Path $directory $picture.file)).Hash){throw 'Rendered picture differs from corresponding decoder delivery'}
        }
        $summaries += [ordered]@{process=$repeat;profile=$profile.profile;clockClass=$profile.clockClass;runMs=$profile.runMs;firstRenderedFromRunMs=$profile.firstRenderedFromRunMs;eofMs=$profile.eofMs;clockBeforeHresult=$profile.clockBeforeHresult;clockAfterHresult=$profile.clockAfterHresult;clockAdvance100ns=($profile.clockAfter100ns-$profile.clockBefore100ns);pcmMatches=$pcmMatches;deliverySequenceMatches=$deliveryMatches;deliveredPictures=$delivered.Count;stopSeconds=$profile.stopSeconds;pcmSha256=$pcmHash;pcmBytes=(Get-Item -LiteralPath $pcmPath).Length;audioSamples=$profile.audioDelivered.Count;videoSamples=$profile.videoRendered.Count;firstPictureSha256=$pixelHash}
    }
}
for($index=0;$index -lt $protectedPaths.Count;$index++){if((Get-FileHash -LiteralPath $protectedPaths[$index]).Hash -ne $before[$index]){throw 'Sink protected save/assembly changed'}}
$summaries|ConvertTo-Json -Depth 5|Set-Content (Join-Path $output 'summary.json')
[ordered]@{metadataAndCorrespondingPixels='PASS';directSoundSystemClockRunUnder16ms=(@($summaries|Where-Object {$_.profile -eq 3 -and $_.runMs -gt 16}).Count -eq 0);defaultClockDeliveryCounts=@($summaries|Where-Object {$_.profile -eq 0}|ForEach-Object {$_.deliveredPictures});systemClockDeliveryCounts=@($summaries|Where-Object {$_.profile -eq 3}|ForEach-Object {$_.deliveredPictures});originalClockAndAudibleCadence='UNPROVEN';productionAdoptionPassed=$false;protectedHashes=$before;nativeExeSha256=(Get-FileHash -LiteralPath $exe).Hash}|ConvertTo-Json -Depth 4|Set-Content (Join-Path $output 'adoption-gate.json')
Copy-Item -LiteralPath (Join-Path $NativeDirectory 'source-identity.json') -Destination (Join-Path $output 'source-identity.json')
'PASS: PCM/first-picture/extent and corresponding-frame identities; system-clock complete delivery; detached-clock negative controls detected. Different default-clock delivery counts remain an OPEN cadence parity gate; no production audio proof.'|Set-Content (Join-Path $output 'result.txt')
Get-Content -LiteralPath (Join-Path $output 'result.txt')
$summaries|ConvertTo-Json -Compress
