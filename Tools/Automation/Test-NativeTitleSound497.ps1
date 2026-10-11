param([Parameter(Mandatory=$true)][string]$ArtifactDirectory)
$ErrorActionPreference='Stop'
$taskRoot=(Get-Location).Path
$output=[IO.Path]::GetFullPath((Join-Path $taskRoot $ArtifactDirectory))
if(-not $output.StartsWith($taskRoot+[IO.Path]::DirectorySeparatorChar,[StringComparison]::OrdinalIgnoreCase) -or (Test-Path -LiteralPath $output)){throw 'Fresh workspace evidence required'}
New-Item -ItemType Directory -Path $output|Out-Null
$protected=@('Original Translated Game/age.exe','Ported Game/Saves/QUICKSAVE.KPS','Ported Game/Saves/QUICKSAVE.KPS.bak','Ported Game/Build/KamidoriPort_Data/Managed/Assembly-CSharp.dll','Ported Game/Assets/Plugins/x86_64/sys4_target_raster.dll')
$hashes=@($protected|ForEach-Object{(Get-FileHash -LiteralPath $_).Hash})
$binary='Tools/Probes/CombatBoundaryProbe/bin/Debug/net8.0/CombatBoundaryProbe.dll'
$probeHash=(Get-FileHash -LiteralPath $binary).Hash
$combat=Join-Path $taskRoot 'Tools/Artifacts/CombatC3Animated';$worker=Join-Path $combat 'OggCodecWorker489Final/Build/kamidori_ogg_codec_worker489.exe';$dll=Join-Path $combat 'ManagedOgg384Final/x86/ogg_codec_candidate382.dll'
$workerSha=(Get-FileHash -LiteralPath $worker).Hash;$dllSha=(Get-FileHash -LiteralPath $dll).Hash
if($workerSha -ne 'E09309C56D34C91C454FAE988559CE840792CE21934446E330CF24AE98D74F0B' -or $dllSha -ne '665E4826467E0FA9EF06C85325BDA2969014AAE62D17AD4B6F8900D2AEC2CF97'){throw 'Codec worker/DLL differ from accepted 489/496 pins'}
$status='FAIL'
try{
    foreach($repeat in 0..1){
        $destination=Join-Path $output "repeat-$repeat"
        $info=[Diagnostics.ProcessStartInfo]::new('dotnet');$info.UseShellExecute=$false;$info.WorkingDirectory=$taskRoot;$info.CreateNoWindow=$true
        $info.RedirectStandardOutput=$true;$info.RedirectStandardError=$true
        foreach($arg in @($binary,$taskRoot,$destination,'--native-startup-title363',$worker,$workerSha,$dll)){$info.ArgumentList.Add($arg)}
        $process=[Diagnostics.Process]::Start($info);$stdout=$process.StandardOutput.ReadToEndAsync();$stderr=$process.StandardError.ReadToEndAsync()
        if(-not $process.WaitForExit(180000)){$process.Kill($true);throw 'Owned actual OP startup probe timeout'}
        [IO.File]::WriteAllText((Join-Path $output "stdout-$repeat.log"),$stdout.Result)
        [IO.File]::WriteAllText((Join-Path $output "stderr-$repeat.log"),$stderr.Result)
        if($process.ExitCode -ne 0){throw 'Actual OP startup probe failed; retained stderr'}
        $r=Get-Content -Raw -LiteralPath (Join-Path $destination 'native-opening361-op.json')|ConvertFrom-Json
        if($r.status -ne 'PASS_SCOPED_AUTHORED_OP_CANCEL_RETURN' -or $r.entryOffset -ne 168 -or $r.resumeOffset -ne 196 -or $r.rootResumeOffset -ne 2620 -or $r.LoadCount -ne 2 -or $r.RunCount -ne 2 -or $r.EofCount -ne 2 -or $r.created -ne 12 -or -not $r.clickInjected -or $r.deviceEdgePollDelta -lt 1 -or $r.opFrames -lt 1 -or $r.frameMaxMs -gt 16.67 -or $r.activeUploadDelta -ne 0 -or -not $r.rngUnchanged){throw 'Incomplete actual OP startup/cancel/cleanup proof'}
        $title=Get-Content -Raw -LiteralPath (Join-Path $destination 'native-title362-prefix.json')|ConvertFrom-Json;if($title.status -ne 'PASS_SCOPED_AUTHORED_INIT_TITLE_ARRAYS' -or $title.initResource -ne 17732 -or $title.titleResource -ne 17733 -or $title.titleWords -ne 36 -or $title.initInstructions -ne 5 -or $title.titleInstructions -ne 8 -or $title.frontierOpcode -ne 180 -or $title.frontierOffset -ne 220 -or -not $title.rngUnchanged -or $title.activeUploadDelta -ne 0){throw 'Incomplete INIT/TITLE numeric prefix proof'}
        $sound=Get-Content -Raw -LiteralPath (Join-Path $destination 'native-title363-sound.json')|ConvertFrom-Json
        if($sound.status -ne 'PASS_SCOPED_TITLE_NATIVE_SOUND' -or $sound.seResource -ne 'SE020.WAV' -or $sound.rejected -ne 'Reached image source is not prepared.' -or ($sound.path -join ',') -ne '8352,8380' -or $sound.activeScript -ne 17733 -or $sound.diagnostics.Count -ne 0 -or -not $sound.rngUnchanged){throw 'Incomplete TITLE native Sound proof'}
    }
    $status='PASS'
}finally{
    for($n=0;$n -lt $protected.Count;$n++){if((Get-FileHash -LiteralPath $protected[$n]).Hash -ne $hashes[$n]){throw 'Protected original/checkpoints/shipping/GPU changed'}}
    if((Get-FileHash -LiteralPath $binary).Hash -ne $probeHash){throw 'Running probe binary changed'}
    [ordered]@{status=$status;workerSha256=$workerSha;codecDllSha256=$dllSha;protectedPaths=$protected;protectedHashes=$hashes;probeSha256=$probeHash;probeWriteTimeUtc=(Get-Item -LiteralPath $binary).LastWriteTimeUtc.ToString('o');scope='Canonical startup VM with native 00415A20 Sound slice (first-run config, authored NOSETMUSIC3 PCM selector, DirectSound under diagnostic mute, SE manager) through LOGO/OP/INIT/TITLE arrays, B4 SE020 channel1 load, B9(36) PCM channel11 start, to fail-closed unprepared title image17746. Synthetic clock/window fixtures, owned hidden Sound window; no audible/user acceptance, persistence, factory or gameplay claim.'}|ConvertTo-Json -Depth 4|Set-Content -LiteralPath (Join-Path $output 'identity.json')
}
'PASS: canonical startup TITLE native Sound to title image frontier; protected files unchanged.'
