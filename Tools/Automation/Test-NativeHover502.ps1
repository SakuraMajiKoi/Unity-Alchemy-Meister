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
        if($menu.status -ne 'PASS_SCOPED_TITLE_MENU_IDLE' -or $menu.waitOffset -ne 9936 -or $menu.idleOffset -ne 1052 -or $menu.postWaitSteps -ne 34 -or $menu.images -ne 7 -or $menu.callbacks -ne 5 -or ($menu.callbackPasses -join ',') -ne '4,8,12,16,20' -or $menu.shortSleeps -ne 24 -or $menu.callbackPasses.Count -lt 4 -or $menu.diagnostics.Count -ne 0 -or -not $menu.rngUnchanged){throw 'Incomplete TITLE menu idle proof'}
        $sel=Get-Content -Raw -LiteralPath (Join-Path $destination 'native-title499-selection.json')|ConvertFrom-Json
        if($sel.status -ne 'PASS_SCOPED_TITLE_NEW_GAME_TO_GAMESTART_0x25_SETUP' -or $sel.selectX -ne 776 -or $sel.selectY -ne 313 -or $sel.releaseStop -ne 'Waiting' -or $sel.StopOpcode -ne 37 -or $sel.StopByteOffset -ne 2760 -or $sel.target1Sha -ne $sel.titleIdleSha -or $sel.presentedSha -ne $sel.titleIdleSha -or $sel.target2Sha -eq $sel.titleIdleSha -or $sel.se1 -ne 17648 -or $sel.bgm11 -ne 1 -or $sel.diagnostics.Count -ne 0 -or -not $sel.rngUnchanged){throw 'Incomplete TITLE New Game -> GAMESTART prologue proof'}
        $tr=Get-Content -Raw -LiteralPath (Join-Path $destination 'native-gamestart500-transition.json')|ConvertFrom-Json
        if($tr.status -ne 'PASS_SCOPED_GAMESTART_TRANSITION_TO_IDLE' -or $tr.drawnAlphas.Count -ne 15 -or $tr.finalPresented -ne $sel.target2Sha -or $tr.contError -or $tr.reports.Count -ne 0 -or $tr.diagnostics.Count -ne 0 -or -not $tr.rngUnchanged -or $tr.idleCallbacks.Count -ne 16 -or ($tr.deviationMax|Measure-Object -Maximum).Maximum -gt 1){throw 'Incomplete GAMESTART native0x25 transition proof'}
        $gs=Get-Content -Raw -LiteralPath (Join-Path $destination 'native-gamestart502-hover.json')|ConvertFrom-Json
        if($gs.status -ne 'PASS_SCOPED_GAMESTART_HOVER_TO_GSMES_0x6E_FRONTIER' -or $gs.hoverLocals.l3F5 -ne 0 -or $gs.gsError -ne 'InvalidOperationException:GAMESTART stop UnsupportedOpcode@GSMES.BIN:898:show-text' -or $gs.gsLastDepth -ne 3 -or $gs.context5800C[2] -ne 6274 -or $gs.diagnostics.Count -ne 0 -or -not $gs.rngUnchanged){throw 'Incomplete GAMESTART hover to GSMES 0x6E frontier proof'}
        $budget=Get-Content -Raw -LiteralPath (Join-Path $destination 'native-title364-frame-budget.json')|ConvertFrom-Json;if($budget.status -ne 'PASS' -or $budget.frameMaxMs -gt 16.67 -or $null -eq $budget.evidenceReadMaxMs -or $budget.perPass.Count -ne 24 -or $budget.measure -notlike '*evidence readback*'){throw 'TITLE idle frame budget'}
    }
    $status='PASS'
}finally{
    for($n=0;$n -lt $protected.Count;$n++){if((Get-FileHash -LiteralPath $protected[$n]).Hash -ne $hashes[$n]){throw 'Protected original/checkpoints/shipping/GPU changed'}}
    if((Get-FileHash -LiteralPath $binary).Hash -ne $probeHash){throw 'Running probe binary changed'}
    [ordered]@{status=$status;workerSha256=$workerSha;codecDllSha256=$dllSha;protectedPaths=$protected;protectedHashes=$hashes;probeSha256=$probeHash;probeWriteTimeUtc=(Get-Item -LiteralPath $binary).LastWriteTimeUtc.ToString('o');scope='Canonical startup VM with native 00415A20 Sound slice (first-run config, authored NOSETMUSIC3 PCM selector, DirectSound under diagnostic mute, SE manager) through LOGO/OP/INIT/TITLE arrays, B4 SE020 channel1 load, B9(36) PCM channel11 start, prepared TITLE images17746/17747,authored label_836 draws and label_8F1 fades,0x21C wait retiring at authored800ms under explicit synthetic manager clock,label_44 SE0x3443 ch2,callbacks and input poll to idle sleep(1)@1052 with real native short sleeps and the 50ms timer callback. Then authored New Game selection (item0 centre 776,313) injected only through the in-player Sys4InputSnapshot hover/press/release, TITLE release branch into GAMESTART.BIN prologue (created targets1/2, 0x20D/0x20E/0x20C captures, prepared image17651) then canonical native 0x25(1,2,30)@0xAC8 (0041AE80 flag8/timer,0043A780 setup,00411A40@00412445 pump,0043B180 step16 frames) cross-fades target1->target2 on the shared device/raster owners under the 00411E7C frame gate and reaches the GAMESTART idle sleep(1)@0xC34 loop with its 50ms callback. Then the authored GAMESTART item0 (Start) point from the 0x12E hit arrays is injected through Sys4InputSnapshot; the mouse callback selects item0 and its authored hover routine 187D reaches native 0x71 inside the nested callback context, where the canonical VM fails closed. Native 0x22/0x24 owners are synthetic-only. Synthetic clock/window fixtures, owned hidden Sound window; no audible/user acceptance, persistence, factory or gameplay claim.'}|ConvertTo-Json -Depth 4|Set-Content -LiteralPath (Join-Path $output 'identity.json')
}
'PASS: canonical GAMESTART Start hover runs native 0x71 per-context reset and reaches the GSMES 0x6E frontier twice identically; protected files unchanged.'
