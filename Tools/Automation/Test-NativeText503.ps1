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
    $tests=Join-Path $output 'synthetic';New-Item -ItemType Directory -Path $tests|Out-Null
    $info=[Diagnostics.ProcessStartInfo]::new('dotnet');$info.UseShellExecute=$false;$info.WorkingDirectory=$taskRoot;$info.CreateNoWindow=$true;$info.RedirectStandardOutput=$true;$info.RedirectStandardError=$true
    foreach($arg in @($binary,$taskRoot,$tests,'--native-target-transition500')){$info.ArgumentList.Add($arg)}
    $process=[Diagnostics.Process]::Start($info);$so=$process.StandardOutput.ReadToEndAsync();$se=$process.StandardError.ReadToEndAsync()
    if(-not $process.WaitForExit(60000)){$process.Kill($true);throw 'Transition synthetic tests timeout'}
    [IO.File]::WriteAllText((Join-Path $output 'synthetic-stderr.log'),$se.Result)
    if($process.ExitCode -ne 0){throw 'Transition synthetic tests failed; retained stderr'}
    $t=Get-Content -Raw -LiteralPath (Join-Path $tests 'native-target-transition-tests.json')|ConvertFrom-Json;if($t.status -ne 'PASS' -or $t.checks -lt 1092){throw 'Incomplete transition synthetic proof'}
    foreach($repeat in 0..1){
        $destination=Join-Path $output "repeat-$repeat"
        $info=[Diagnostics.ProcessStartInfo]::new('dotnet');$info.UseShellExecute=$false;$info.WorkingDirectory=$taskRoot;$info.CreateNoWindow=$true
        $info.RedirectStandardOutput=$true;$info.RedirectStandardError=$true
        foreach($arg in @($binary,$taskRoot,$destination,'--native-startup-title364',$worker,$workerSha,$dll)){$info.ArgumentList.Add($arg)}
        $process=[Diagnostics.Process]::Start($info);$stdout=$process.StandardOutput.ReadToEndAsync();$stderr=$process.StandardError.ReadToEndAsync()
        if(-not $process.WaitForExit(180000)){$process.Kill($true);throw 'Owned GAMESTART transition probe timeout'}
        [IO.File]::WriteAllText((Join-Path $output "stdout-$repeat.log"),$stdout.Result)
        [IO.File]::WriteAllText((Join-Path $output "stderr-$repeat.log"),$stderr.Result)
        if($process.ExitCode -ne 0){throw 'TITLE selection probe failed; retained stderr'}
        $r=Get-Content -Raw -LiteralPath (Join-Path $destination 'native-opening361-op.json')|ConvertFrom-Json
        if($r.status -ne 'PASS_SCOPED_AUTHORED_OP_CANCEL_RETURN' -or $r.entryOffset -ne 168 -or $r.resumeOffset -ne 196 -or $r.rootResumeOffset -ne 2620 -or $r.LoadCount -ne 2 -or $r.RunCount -ne 2 -or $r.EofCount -ne 2 -or $r.created -ne 12 -or -not $r.clickInjected -or $r.deviceEdgePollDelta -lt 1 -or $r.opFrames -lt 1 -or $r.frameMaxMs -gt 16.67 -or $r.activeUploadDelta -ne 0 -or -not $r.rngUnchanged){throw 'Incomplete actual OP startup/cancel/cleanup proof'}
        $title=Get-Content -Raw -LiteralPath (Join-Path $destination 'native-title362-prefix.json')|ConvertFrom-Json;if($title.status -ne 'PASS_SCOPED_AUTHORED_INIT_TITLE_ARRAYS' -or $title.initResource -ne 17732 -or $title.titleResource -ne 17733 -or $title.titleWords -ne 36 -or $title.initInstructions -ne 5 -or $title.titleInstructions -ne 8 -or $title.frontierOpcode -ne 180 -or $title.frontierOffset -ne 220 -or -not $title.rngUnchanged -or $title.activeUploadDelta -ne 0){throw 'Incomplete INIT/TITLE numeric prefix proof'}
        $menu=Get-Content -Raw -LiteralPath (Join-Path $destination 'native-title364-menu.json')|ConvertFrom-Json
        if($menu.status -ne 'PASS_SCOPED_TITLE_MENU_IDLE' -or $menu.waitOffset -ne 9936 -or $menu.idleOffset -ne 1052 -or $menu.postWaitSteps -ne 34 -or $menu.images -ne 8 -or $menu.callbacks -ne 5 -or ($menu.callbackPasses -join ',') -ne '4,8,12,16,20' -or $menu.shortSleeps -ne 24 -or $menu.callbackPasses.Count -lt 4 -or $menu.diagnostics.Count -ne 0 -or -not $menu.rngUnchanged){throw 'Incomplete TITLE menu idle proof'}
        $sel=Get-Content -Raw -LiteralPath (Join-Path $destination 'native-title499-selection.json')|ConvertFrom-Json
        if($sel.status -ne 'PASS_SCOPED_TITLE_NEW_GAME_TO_GAMESTART_0x25_SETUP' -or $sel.selectX -ne 776 -or $sel.selectY -ne 313 -or $sel.releaseStop -ne 'Waiting' -or $sel.StopOpcode -ne 37 -or $sel.StopByteOffset -ne 2760 -or $sel.target1Sha -ne $sel.titleIdleSha -or $sel.presentedSha -ne $sel.titleIdleSha -or $sel.target2Sha -eq $sel.titleIdleSha -or $sel.se1 -ne 17648 -or $sel.bgm11 -ne 1 -or $sel.diagnostics.Count -ne 0 -or -not $sel.rngUnchanged){throw 'Incomplete TITLE New Game -> GAMESTART prologue proof'}
        $tr=Get-Content -Raw -LiteralPath (Join-Path $destination 'native-gamestart500-transition.json')|ConvertFrom-Json
        if($tr.status -ne 'PASS_SCOPED_GAMESTART_TRANSITION_TO_IDLE' -or $tr.drawnAlphas.Count -ne 15 -or $tr.finalPresented -ne $sel.target2Sha -or $tr.contError -or $tr.reports.Count -ne 0 -or $tr.diagnostics.Count -ne 0 -or -not $tr.rngUnchanged -or $tr.idleCallbacks.Count -ne 16 -or ($tr.deviationMax|Measure-Object -Maximum).Maximum -gt 1){throw 'Incomplete GAMESTART native0x25 transition proof'}
        $tx=Get-Content -Raw -LiteralPath (Join-Path $destination 'native-gamestart503-text.json')|ConvertFrom-Json
        if($tx.status -ne 'PASS_SCOPED_GAMESTART_START_TO_SYSTEM4_ADV_FONT_FRONTIER' -or $tx.gsError -ne 'InvalidOperationException:GAMESTART stop InvalidOperand@SYSTEM4.BIN:125C:Native selected font rebuild remains unprepared' -or $tx.adv.ShowCount -ne 1 -or $tx.adv.LineEndCount -ne 1 -or $tx.advAt6F.RevealedRecords -ne 41 -or $tx.fadeAlphas.Count -ne 79 -or ($tx.fadeDeviation|Select-Object -First 3|Measure-Object -Maximum).Maximum -gt 1 -or $tx.diagnostics.Count -ne 0 -or $tx.reports.Count -ne 0 -or -not $tx.rngUnchanged -or -not $tx.hoverOk -or -not $tx.pressOk -or -not $tx.releaseOk){throw 'Incomplete GAMESTART Start/GSMES text/0x24 fade to SYSTEM4 frontier proof'}
        $sy=Get-Content -Raw -LiteralPath (Join-Path $destination 'native-adv-text503-synthetic.json')|ConvertFrom-Json;if($sy.status -ne 'PASS' -or $sy.checks -lt 14){throw 'Incomplete ADV text synthetic checks'}
        $budget=Get-Content -Raw -LiteralPath (Join-Path $destination 'native-title364-frame-budget.json')|ConvertFrom-Json;if($budget.status -ne 'PASS' -or $budget.frameMaxMs -gt 16.67 -or $null -eq $budget.evidenceReadMaxMs -or $budget.perPass.Count -ne 24 -or $budget.measure -notlike '*evidence readback*'){throw 'TITLE idle frame budget'}
    }
    $a=Get-Content -Raw -LiteralPath (Join-Path $output 'repeat-0/native-gamestart503-text.json');$b=Get-Content -Raw -LiteralPath (Join-Path $output 'repeat-1/native-gamestart503-text.json');if($a -ne $b){throw 'GAMESTART 503 evidence differs between repeats'}
    $status='PASS'
}finally{
    for($n=0;$n -lt $protected.Count;$n++){if((Get-FileHash -LiteralPath $protected[$n]).Hash -ne $hashes[$n]){throw 'Protected original/checkpoints/shipping/GPU changed'}}
    if((Get-FileHash -LiteralPath $binary).Hash -ne $probeHash){throw 'Running probe binary changed'}
    [ordered]@{status=$status;workerSha256=$workerSha;codecDllSha256=$dllSha;protectedPaths=$protected;protectedHashes=$hashes;probeSha256=$probeHash;probeWriteTimeUtc=(Get-Item -LiteralPath $binary).LastWriteTimeUtc.ToString('o');scope='Canonical startup VM (native Sound slice under diagnostic mute) through LOGO/OP/INIT/TITLE idle, New Game via Sys4InputSnapshot into GAMESTART, the native 0x25 cross-fade and idle, then authored item0 (Start) hover:per-context 0x71 and call-script GSMES whose native 0x7F/0x1B5/0x6E/0x6F/0x1B5 run on the canonical ADV text owner (45C1F0/45B710/460250/450AC0/45B0A0 immediate path, prepared bold size22 glyph packets, edge radius1 ellipse) on the same VM/source/font/record owners;press/release Start reaches the authored 0x24(1,80) mode3 white fade (79 frames within quantization of the independent blend), image17839, the 0x21C graphics waits, UNITECH/CCINIT, target1 capture and GAMESTART exit to the SYSTEM4 ADV-loop 0x75(22)@0x125C, where the unprepared font rebuild fails closed. Synthetic 16ms manager clock;no audible/visual user acceptance, persistence, factory or gameplay claim.'}|ConvertTo-Json -Depth 4|Set-Content -LiteralPath (Join-Path $output 'identity.json')
}
'PASS: canonical GAMESTART Start runs GSMES native text, the 0x24 white fade, UNITECH and exits to the SYSTEM4 0x75 frontier twice identically; protected files unchanged.'
