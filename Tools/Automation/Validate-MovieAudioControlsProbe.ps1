param([string]$NativeDirectory='Tools/Artifacts/CombatC2g2/Verified/Native',
    [string]$ArtifactDirectory='Tools/Artifacts/CombatC2g2/Verified/Controls',
    [string]$MediaFile='Tools/Artifacts/CombatC2e/DecoderVerified/MetadataCache/MVB010-426C91DBFEFB908D64147F688C93E527A73478B656D1C16D90960189E595BA11.mpg')
$ErrorActionPreference='Stop';$root=(Get-Location).Path
$output=[IO.Path]::GetFullPath((Join-Path $root $ArtifactDirectory))
if(-not $output.StartsWith($root+[IO.Path]::DirectorySeparatorChar,[StringComparison]::OrdinalIgnoreCase)){throw 'Output outside workspace'}
$media=(Resolve-Path $MediaFile).Path
if((Get-FileHash -LiteralPath $media).Hash -ne '426C91DBFEFB908D64147F688C93E527A73478B656D1C16D90960189E595BA11'){throw 'Approved movie differs; launch forbidden'}
$summary=@()
foreach($architecture in @('x86','x64')) {foreach($repeat in 0..1) {
    $exe=(Resolve-Path (Join-Path $NativeDirectory "$architecture/movie_graph_probe.exe")).Path
    $directory=Join-Path $output "$architecture-$repeat";New-Item -ItemType Directory -Force $directory|Out-Null
    $info=[Diagnostics.ProcessStartInfo]::new($exe);$info.UseShellExecute=$false;$info.CreateNoWindow=$true
    $info.RedirectStandardOutput=$true;$info.RedirectStandardError=$true
    foreach($argument in @($media,'--audio-controls')){$info.ArgumentList.Add($argument)}
    $owned=[Diagnostics.Process]::Start($info);$stdout=$owned.StandardOutput.ReadToEndAsync();$stderr=$owned.StandardError.ReadToEndAsync()
    if(-not $owned.WaitForExit(60000)){$owned.Kill($true);throw 'Owned audio controls timeout'}
    [IO.File]::WriteAllText((Join-Path $directory 'trace.json'),$stdout.Result);[IO.File]::WriteAllText((Join-Path $directory 'stderr.log'),$stderr.Result)
    if($owned.ExitCode -ne 0){throw 'Native audio controls failed'}
    $trace=$stdout.Result|ConvertFrom-Json;$replies=@($trace.replies)
    if($trace.scope -ne 'worker-audio:numeric-only:stopped-experiment:muted:not-native-opcode' -or $replies.Count -ne 16 -or $trace.phase -ne 5 -or $trace.runCalls -ne 1){throw 'Audio controls scope/count/retirement differs'}
    if(@($replies.threadId|Select-Object -Unique).Count -ne 1 -or $replies[0].threadId -eq $trace.hostThread){throw 'Audio COM worker ownership differs'}
    for($i=0;$i -lt $replies.Count;$i++) {
        $reply=$replies[$i];if($reply.id -ne $i+1){throw 'Audio control order differs'}
        if($reply.generation -ne 1){if($reply.hresult -ne -2147024809 -or $reply.attempted -or $reply.order.Count){throw 'Stale request touched audio COM'};continue}
        if($reply.kind -eq 9){if($reply.hresult -ne 0 -or $reply.after -ne -10000 -or $reply.attempted){throw 'Muted query differs'}}
        if($reply.kind -ne 8){continue}
        if($i -in 1,12){if($reply.hresult -ne -2147024891 -or $reply.attempted -or ($reply.order -join ',') -ne '8,1,2,7'){throw 'Active experiment guard differs'};continue}
        $valid=$reply.operand -ge -10000 -and $reply.operand -le 0
        $expected=if($valid){0}else{-2147024809};$accepted=if($valid){$reply.operand}else{-10000}
        if(-not $reply.attempted -or $reply.hresult -ne $expected -or $reply.before -ne -10000 -or $reply.after -ne $accepted -or $reply.restored -ne -10000 -or $reply.audioQueryHresult -ne 0 -or $reply.audioRestoreHresult -ne 0){throw 'Audio readback/rejection/mute differs'}
        if(($reply.order -join ',') -ne '8,9,10,9,11,9,1,2,7'){throw 'Volume/query/restoration order differs'}
    }
    $summary += [ordered]@{architecture=$architecture;repeat=$repeat;executableSha256=(Get-FileHash -LiteralPath $exe).Hash;replies=$replies.Count;maxSubmitMs=($replies.submitMs|Measure-Object -Maximum).Maximum;maxWorkerMs=($replies.workerMs|Measure-Object -Maximum).Maximum;runCalls=$trace.runCalls}
}}
$summary|ConvertTo-Json -Depth 4|Set-Content (Join-Path $output 'summary.json')
Copy-Item -LiteralPath (Join-Path $NativeDirectory 'source-identity.json') -Destination (Join-Path $output 'native-source-identity.json')
'PASS: four worker audio traces, 64 replies, stopped readback/restoration, active guard, stale generation and joined retirement.'|Set-Content (Join-Path $output 'result.txt')
Get-Content (Join-Path $output 'result.txt')
