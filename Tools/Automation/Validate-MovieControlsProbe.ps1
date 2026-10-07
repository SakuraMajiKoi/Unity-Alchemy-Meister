param([string]$NativeDirectory='Tools/Artifacts/CombatC2f4e8/Native',
    [string]$ArtifactDirectory='Tools/Artifacts/CombatC2f4e8/Controls',
    [string]$MediaFile='Tools/Artifacts/CombatC2e/DecoderVerified/MetadataCache/MVB010-426C91DBFEFB908D64147F688C93E527A73478B656D1C16D90960189E595BA11.mpg')
$ErrorActionPreference='Stop';$root=(Get-Location).Path
$output=[IO.Path]::GetFullPath((Join-Path $root $ArtifactDirectory))
if(-not $output.StartsWith($root+[IO.Path]::DirectorySeparatorChar,[StringComparison]::OrdinalIgnoreCase)){throw 'Output outside workspace'}
$media=(Resolve-Path $MediaFile).Path
$sourceHash='426C91DBFEFB908D64147F688C93E527A73478B656D1C16D90960189E595BA11'
if((Get-FileHash -LiteralPath $media).Hash -ne $sourceHash){throw 'Approved ordinary movie differs; launch forbidden'}
New-Item -ItemType Directory -Force $output|Out-Null;$summaries=@()
foreach($architecture in @('x86','x64')) {foreach($repeat in 0..1) {
    $directory=Join-Path $output "$architecture-$repeat";New-Item -ItemType Directory -Force $directory|Out-Null
    $exe=(Resolve-Path (Join-Path $NativeDirectory "$architecture/movie_graph_probe.exe")).Path
    $info=[Diagnostics.ProcessStartInfo]::new($exe);$info.UseShellExecute=$false;$info.CreateNoWindow=$true
    $info.RedirectStandardOutput=$true;$info.RedirectStandardError=$true
    foreach($argument in @($media,'--controls')){$info.ArgumentList.Add($argument)}
    $owned=[Diagnostics.Process]::Start($info);$stdout=$owned.StandardOutput.ReadToEndAsync();$stderr=$owned.StandardError.ReadToEndAsync()
    if(-not $owned.WaitForExit(60000)){$owned.Kill($true);throw 'Owned controls probe timeout'}
    [IO.File]::WriteAllText((Join-Path $directory 'trace.json'),$stdout.Result);[IO.File]::WriteAllText((Join-Path $directory 'stderr.log'),$stderr.Result)
    if($owned.ExitCode -ne 0){throw "Controls probe failed: $architecture/$repeat"}
    $trace=$stdout.Result|ConvertFrom-Json;$replies=@($trace.replies)
    if($trace.scope -ne 'owned-worker-controls:numeric-only:muted:no-buffer-reads:not-VM-entry' -or $replies.Count -ne 17 -or $trace.runCalls -ne 3 -or $trace.phase -ne 5){throw 'Controls scope/count/retirement differs'}
    if(@($replies.threadId|Select-Object -Unique).Count -ne 1 -or $replies[0].threadId -eq $trace.hostThread){throw 'COM worker ownership differs'}
    for($i=0;$i -lt $replies.Count;$i++) {
        $reply=$replies[$i]
        if($reply.id -ne $i+1){throw 'Reply order differs'}
        if($reply.generation -ne 1){if($reply.hresult -ne -2147024809 -or $reply.order.Count -ne 0){throw 'Stale command touched COM'};continue}
        if($reply.currentHresult -lt 0 -or $reply.stopHresult -lt 0 -or $reply.stop -ne 0.9970056){throw 'Fresh native query failed'}
    }
    if($replies[1].hresult -lt 0 -or $replies[1].current -ne 0.25 -or ($replies[1].order -join ',') -ne '3,1,2,7'){throw 'Seek/query conversion differs'}
    if($replies[6].hresult -lt 0 -or $replies[6].rate -ne 1){throw 'Rate reset failed'}
    if($replies[7].hresult -ne -2147483638 -or @($replies[7].order|Where-Object {$_ -in 3,5,6}).Count){throw 'Early loop changed graph'}
    if($replies[13].current -lt $replies[13].stop -or $replies[15].current -lt $replies[15].stop){throw 'Native EOF missing'}
    if($replies[14].hresult -lt 0 -or $replies[14].retainedFlags -ne 1 -or ($replies[14].order -join ',') -ne '1,2,1,6,3,5,1,2,7'){throw 'Loop Stop/Seek/Run order differs'}
    if(($replies[10].order -join ',') -ne '1,6,1,2,7' -or $replies[10].stopCurrent -le 0){throw 'Stop did not capture current first'}
    $summaries += [pscustomobject]@{architecture=$architecture;repeat=$repeat;sourceSha256=$sourceHash;executableSha256=(Get-FileHash -LiteralPath $exe).Hash;workerThread=$replies[0].threadId;freshReplies=$replies.Count-1;runCalls=$trace.runCalls;loopOrder='Stop/Seek0/Run(flags1)';maxSubmitMs=($replies.submitMs|Measure-Object -Maximum).Maximum;maxWorkerMs=($replies.workerMs|Measure-Object -Maximum).Maximum;rates=@($replies|Where-Object kind -eq 2|Select-Object operand,hresult,rate)}
}}
$summaries|ConvertTo-Json -Depth 5|Set-Content (Join-Path $output 'summary.json')
Copy-Item -LiteralPath (Join-Path $NativeDirectory 'source-identity.json') -Destination (Join-Path $output 'native-source-identity.json')
'PASS: four owned-worker control traces, 68 replies, fresh queries, seek/rate HRESULTs, loop order, stale generations and joined retirement.'|Set-Content (Join-Path $output 'result.txt')
Get-Content (Join-Path $output 'result.txt')
