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
    $info=[Diagnostics.ProcessStartInfo]::new('dotnet');$info.UseShellExecute=$false;$info.WorkingDirectory=$taskRoot;$info.CreateNoWindow=$true;$info.RedirectStandardOutput=$true;$info.RedirectStandardError=$true
    foreach($arg in @($binary,$taskRoot,$tests,'--native-operand-text')){$info.ArgumentList.Add($arg)}
    $process=[Diagnostics.Process]::Start($info);$so=$process.StandardOutput.ReadToEndAsync();$se=$process.StandardError.ReadToEndAsync()
    if(-not $process.WaitForExit(60000)){$process.Kill($true);throw 'Operand text synthetic tests timeout'}
    [IO.File]::WriteAllText((Join-Path $output 'operand-text-stderr.log'),$se.Result)
    if($process.ExitCode -ne 0){throw 'Operand text synthetic tests failed; retained stderr'}
    $ot=Get-Content -Raw -LiteralPath (Join-Path $tests 'native-operand-text-tests.json')|ConvertFrom-Json;if($ot.status -ne 'PASS' -or $ot.checks -ne 4277 -or $ot.tableRows -ne 9){throw 'Incomplete operand text synthetic proof'}
    $fr=Get-Content -Raw -LiteralPath 'Tools/Artifacts/CombatC3Animated/ScenarioInventory520/framing520.json'|ConvertFrom-Json
    if($fr.corpusParsed -ne 541 -or $fr.corpusUnparsable.Count -ne 1 -or (($fr.sites|ForEach-Object{$_.count}) -join '/') -ne '10/34/21/12/1/1/1/2/0' -or ($fr.execution|Where-Object{$_.stop -ne 'UnsupportedOpcode'}).Count -ne 0){throw 'Incomplete framing518 corpus re-check/fail-closed execution'}
    foreach($repeat in 0..1){
        $destination=Join-Path $output "repeat-$repeat"
        $info=[Diagnostics.ProcessStartInfo]::new('dotnet');$info.UseShellExecute=$false;$info.WorkingDirectory=$taskRoot;$info.CreateNoWindow=$true
        $info.RedirectStandardOutput=$true;$info.RedirectStandardError=$true
        foreach($arg in @($binary,$taskRoot,$destination,'--native-field-keys526',$worker,$workerSha,$dll)){$info.ArgumentList.Add($arg)}
        $process=[Diagnostics.Process]::Start($info);$stdout=$process.StandardOutput.ReadToEndAsync();$stderr=$process.StandardError.ReadToEndAsync()
        if(-not $process.WaitForExit(1200000)){$process.Kill($true);throw 'Owned 526 route probe timeout'}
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
        $tx=Get-Content -Raw -LiteralPath (Join-Path $destination 'field-keys526.json')|ConvertFrom-Json
        if($tx.status -ne 'PASS_SCOPED_FIELD_KEY_APPROACH_TO_NEXT_PLAYER_WAIT' -or $tx.acceptedTarget -lt 0 -or $tx.opcode086 -ne 0 -or $tx.lastScript -ne 'FIELD.BIN' -or $tx.lastOffset -ne 0x5284 -or @('SC3000.BIN','CHECKCONTRACT.BIN','STINIT.BIN','MVRTN.BIN','STAGEROUND.BIN'|Where-Object{$tx.scriptsAfterMove -notcontains $_}).Count -ne 0){throw 'Incomplete FIELD keyboard approach 526 proof'}
        $sy=Get-Content -Raw -LiteralPath (Join-Path $destination 'native-adv-text506-synthetic.json')|ConvertFrom-Json;if($sy.status -ne 'PASS' -or $sy.checks -lt 38){throw 'Incomplete ADV text synthetic checks'}
        $budget=Get-Content -Raw -LiteralPath (Join-Path $destination 'native-title364-frame-budget.json')|ConvertFrom-Json;if($budget.status -ne 'PASS' -or $budget.frameMaxMs -gt 16.67 -or $null -eq $budget.evidenceReadMaxMs -or $budget.perPass.Count -ne 24 -or $budget.measure -notlike '*evidence readback*'){throw 'TITLE idle frame budget'}
    }
    # The live host-clock journal size can differ by a few physically timed observations (NativeFieldKeys526With528Binary: 114241 vs 114236; same variance as 527/528);
    # it is compared separately and reported, everything else must be identical.
    $ja=Get-Content -Raw -LiteralPath (Join-Path $output 'repeat-0/field-keys526.json')|ConvertFrom-Json;$jb=Get-Content -Raw -LiteralPath (Join-Path $output 'repeat-1/field-keys526.json')|ConvertFrom-Json
    $clock=[ordered]@{repeat0=$ja.clockObservations;repeat1=$jb.clockObservations;purposes0=$ja.clockPurposes;purposes1=$jb.clockPurposes}
    foreach($j in @($ja,$jb)){$j.PSObject.Properties.Remove('clockObservations');$j.PSObject.Properties.Remove('clockPurposes')}
    if(($ja|ConvertTo-Json -Depth 64 -Compress) -ne ($jb|ConvertTo-Json -Depth 64 -Compress)){throw 'FIELD keyboard approach 526 evidence differs between repeats (excluding live clock journal size)'}
    $clock|ConvertTo-Json -Depth 8|Set-Content -LiteralPath (Join-Path $output 'clock-journal-repeats.json') -Encoding utf8
    $status='PASS'
}finally{
    for($n=0;$n -lt $protected.Count;$n++){if((Get-FileHash -LiteralPath $protected[$n]).Hash -ne $hashes[$n]){throw 'Protected original/checkpoints/shipping/GPU changed'}}
    if((Get-FileHash -LiteralPath $binary).Hash -ne $probeHash){throw 'Running probe binary changed'}
    [ordered]@{status=$status;workerSha256=$workerSha;codecDllSha256=$dllSha;protectedPaths=$protected;protectedHashes=$hashes;probeSha256=$probeHash;probeWriteTimeUtc=(Get-Item -LiteralPath $binary).LastWriteTimeUtc.ToString('o');scope='526: the 523 canonical route, then FIELD keyboard approach instead of the drag: native virtual keys through Sys4NativeDeviceInput reach FIELD 0xFF/0x100 joy callbacks; its free map cursor and step routine scroll the view; Enter confirms a 0x483B-valid destination; the actor moves without 0x086; SC3000 event scenario, CHECKCONTRACT/STINIT stage re-init, enemy phase (MVRTN/ATSEEK/MVSEEK/RTN_M*) and STAGEROUND run; FIELD returns to its selection wait 0xC8@0x5284. Bounded 3000 passes after the move. Headless probe; no Unity/player, no battle yet.'}|ConvertTo-Json -Depth 4|Set-Content -LiteralPath (Join-Path $output 'identity.json')
}
'PASS (526 FIELD keyboard approach): canonical route as 523 to the FIELD selection wait, then native arrow/Enter keys move the actor through FIELD own cursor, scroll and destination check without the 0x086 drag; SC3000, stage re-init, enemy phase and STAGEROUND run and FIELD returns to its controllable selection wait, twice identically; operand text synthetic PASS; protected files unchanged.'
