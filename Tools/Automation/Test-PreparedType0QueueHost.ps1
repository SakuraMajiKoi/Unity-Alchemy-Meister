param([string]$ArtifactDirectory='Tools/Artifacts/CombatC3Animated/PreparedType0Queue196',
[string]$OracleDirectory='Tools/Artifacts/CombatC3Animated/NativeQueueClockWorker196StateOracle',[switch]$RangeQueue,[switch]$FrameQueue)
$ErrorActionPreference='Stop'
if($FrameQueue){$RangeQueue=$true}
$taskRoot=(Get-Location).Path
$output=[IO.Path]::GetFullPath((Join-Path $taskRoot $ArtifactDirectory))
if(-not $output.StartsWith($taskRoot+[IO.Path]::DirectorySeparatorChar,[StringComparison]::OrdinalIgnoreCase)){throw 'Exchange output outside workspace'}
if(Test-Path -LiteralPath $output){throw 'Fresh arithmetic evidence required'}
New-Item -ItemType Directory -Force $output|Out-Null
function Invoke-ExchangeOwned([string[]]$Arguments,[string]$Stem) {
    $info=[Diagnostics.ProcessStartInfo]::new('dotnet');$info.UseShellExecute=$false;$info.CreateNoWindow=$true
    $info.RedirectStandardOutput=$true;$info.RedirectStandardError=$true
    foreach($arg in $Arguments){$info.ArgumentList.Add($arg)}
    $process=[Diagnostics.Process]::Start($info);$stdout=$process.StandardOutput.ReadToEndAsync();$stderr=$process.StandardError.ReadToEndAsync()
    if(-not $process.WaitForExit(180000)){$process.Kill($true);throw 'Owned exchange probe timeout'}
    [IO.File]::WriteAllText((Join-Path $output "$Stem.stdout.log"),$stdout.Result)
    [IO.File]::WriteAllText((Join-Path $output "$Stem.stderr.log"),$stderr.Result)
    if($process.ExitCode -ne 0){throw "Exchange probe failed: $Stem"}
}
$protectedPaths=@('Ported Game/Saves/QUICKSAVE.KPS','Ported Game/Saves/QUICKSAVE.KPS.bak','Original Translated Game/age.exe','Ported Game/Build/KamidoriPort_Data/Managed/Assembly-CSharp.dll')
$protectedHashes=@($protectedPaths|ForEach-Object {(Get-FileHash -LiteralPath $_).Hash})
$oracle=[IO.Path]::GetFullPath((Join-Path $taskRoot $OracleDirectory))
$manifest=Get-Content -Raw (Join-Path $oracle 'selection.json')|ConvertFrom-Json
if($manifest.status -ne 'PASS' -or $manifest.rows -ne 1258){throw 'Incomplete fallback oracle'}
if((Get-FileHash -LiteralPath (Join-Path $oracle 'selected-clocks.bin')).Hash -ne $manifest.sha256){throw 'Selected clocks changed'}
$identity=Get-Content -Raw (Join-Path $oracle 'identity.json')|ConvertFrom-Json
foreach($file in $identity.files){if((Get-FileHash -LiteralPath $file.path).Hash -ne $file.sha256){throw 'Physical fallback oracle changed'}}
$rasterLibrary=Join-Path $taskRoot 'Ported Game/Assets/Plugins/x86_64/sys4_target_raster.dll'
$rasterHash=(Get-FileHash -LiteralPath $rasterLibrary).Hash
Invoke-ExchangeOwned @('build','Tools/Probes/CombatBoundaryProbe','--no-restore','-v','quiet') 'build'
if((Get-FileHash -LiteralPath 'Tools/Probes/CombatBoundaryProbe/bin/Debug/net8.0/sys4_target_raster.dll').Hash -ne $rasterHash){throw 'Prepared DLL stale'}
$mode=if($FrameQueue){'--prepared-frame-queue-host'}elseif($RangeQueue){'--prepared-range-queue-host'}else{'--prepared-type0-queue-host'}
foreach($repeat in 0..1) {
    $destination=Join-Path $output "repeat-$repeat"
    Invoke-ExchangeOwned @('run','--no-build','--project','Tools/Probes/CombatBoundaryProbe','--',$taskRoot,$destination,$mode,$oracle) "repeat-$repeat"
    foreach($level in 0..2){
        $live=Get-Content -Raw (Join-Path $destination "prepared-queue-view-level-$level.json")|ConvertFrom-Json
        if($live.status -ne 'PASS' -or $live.checks -ne 13 -or $live.level -ne $level){throw 'Incomplete live configured queue view proof'}
    }
    $sourceLifetime=Get-Content -Raw (Join-Path $destination 'prepared-source-lifetime-tests.json')|ConvertFrom-Json
    if($sourceLifetime.status -ne 'PASS' -or $sourceLifetime.checks -ne 7 -or $sourceLifetime.allocationBytes -ne 0){throw 'Incomplete prepared source lifetime proof'}
    if($FrameQueue){
        $directMovie=Get-Content -Raw -LiteralPath (Join-Path $destination 'native-movie-direct358-physical-tests.json')|ConvertFrom-Json
        if($directMovie.status -ne 'PASS' -or $directMovie.cases -ne 2 -or $directMovie.RunCount -ne 2 -or $directMovie.EofCount -ne 2 -or $directMovie.PublishedFrameCount -lt 4 -or $directMovie.renderedFrames -lt 4 -or $directMovie.activeUploadDelta -ne 0 -or $directMovie.activeGridDelta -ne 0 -or $directMovie.frameMaxMs -gt 16.67){throw 'Incomplete direct native Run/backend/callback/EOF proof'}
    }
    $report=Get-Content -Raw (Join-Path $destination 'prepared-type0-queue-host.json')|ConvertFrom-Json
    if($FrameQueue){$advClear=Get-Content -Raw (Join-Path $destination 'native-adv-texture-clear336.json')|ConvertFrom-Json
        if($advClear.status -ne 'PASS' -or $advClear.pixels -ne 378185 -or $advClear.renderedComparisons -ne 3 -or $advClear.samples -ne 384 -or $advClear.allocationBytes -ne 0 -or $advClear.frameMaxMs -gt 16.67){throw 'Incomplete native ADV locked clear/render proof'}
    }
    if($FrameQueue){
    $modalMovie=Get-Content -Raw -LiteralPath (Join-Path $destination 'native-movie-modal359-physical-tests.json')|ConvertFrom-Json
    if($modalMovie.status -ne 'PASS' -or $modalMovie.cases -ne 2 -or $modalMovie.RunCount -ne 2 -or $modalMovie.EofCount -ne 2 -or $modalMovie.modalCancellationCases -ne 2 -or $modalMovie.PublishedFrameCount -lt 2 -or $modalMovie.renderedFrames -lt 2 -or $modalMovie.activeUploadDelta -ne 0 -or $modalMovie.activeGridDelta -ne 0 -or $modalMovie.frameMaxMs -gt 16.67){throw 'Incomplete native modal cancellation/backend/EOF proof'}
    $modalState=Get-Content -Raw -LiteralPath (Join-Path $destination 'native-modal-movie-pass359-tests.json')|ConvertFrom-Json
    if($modalState.status -ne 'PASS' -or $modalState.checks -ne 41){throw 'Incomplete native modal input/bank state proof'}
        $modalClock=Get-Content -Raw -LiteralPath (Join-Path $destination 'native-modal-clock360-tests.json')|ConvertFrom-Json
        $soundQuery=Get-Content -Raw -LiteralPath (Join-Path $destination 'native-sound-playing363-tests.json')|ConvertFrom-Json
        if($soundQuery.status -ne 'PASS' -or $soundQuery.checks -ne 1218){throw 'Incomplete native Sound shared-owner/query/replay proof'}
        $forcedBgm=Get-Content -Raw -LiteralPath (Join-Path $destination 'native-bgm-forced364-tests.json')|ConvertFrom-Json
        if($forcedBgm.status -ne 'PASS' -or $forcedBgm.checks -ne 79){throw 'Incomplete native B9 force/reuse/operand-order proof'}
        $pcmOwner=Get-Content -LiteralPath (Join-Path $destination 'native-pcm-owner365-tests.json') -Raw|ConvertFrom-Json
        if($pcmOwner.status -ne 'PASS' -or $pcmOwner.checks -ne 44){throw 'Incomplete native PCM owner/selection/order proof'}
        $musicIndex=Get-Content -LiteralPath (Join-Path $destination 'native-music-index366-tests.json') -Raw|ConvertFrom-Json
        if($musicIndex.status -ne 'PASS' -or $musicIndex.checks -ne 28){throw 'Incomplete native authored music vector proof'}
        $soundBuffer=Get-Content -LiteralPath (Join-Path $destination 'native-sound-buffer368-tests.json') -Raw|ConvertFrom-Json
        if($soundBuffer.status -ne 'PASS' -or $soundBuffer.checks -ne 32){throw 'Incomplete native Sound buffer start/stop/resume proof'}
        $soundRefill=Get-Content -LiteralPath (Join-Path $destination 'native-sound-refill369-tests.json') -Raw|ConvertFrom-Json
        if($soundRefill.status -ne 'PASS' -or $soundRefill.checks -ne 39){throw 'Incomplete native Sound streaming refill proof'}
        $soundBank=Get-Content -LiteralPath (Join-Path $destination 'native-sound-bank372-tests.json') -Raw|ConvertFrom-Json
        if($soundBank.status -ne 'PASS' -or $soundBank.checks -ne 51){throw 'Incomplete native Sound bank wrapper/worker proof'}
        $soundGates=Get-Content -LiteralPath (Join-Path $destination 'native-sound-gates373-tests.json') -Raw|ConvertFrom-Json
        if($soundGates.status -ne 'PASS' -or $soundGates.checks -ne 31){throw 'Incomplete native Sound same-bank buffer gate/unload proof'}
        $resourceCursor=Get-Content -LiteralPath (Join-Path $destination 'native-resource-cursor374-tests.json') -Raw|ConvertFrom-Json
        if($resourceCursor.status -ne 'PASS' -or $resourceCursor.checks -ne 23){throw 'Incomplete native resource cursor acquire/release/close proof'}
        $soundLoad=Get-Content -LiteralPath (Join-Path $destination 'native-sound-load375-tests.json') -Raw|ConvertFrom-Json
        if($soundLoad.status -ne 'PASS' -or $soundLoad.checks -ne 27){throw 'Incomplete native Sound resource replacement/load protocol proof'}
        $oggInit=Get-Content -LiteralPath (Join-Path $destination 'native-ogg-init376-tests.json') -Raw|ConvertFrom-Json
        if($oggInit.status -ne 'PASS' -or $oggInit.checks -ne 36){throw 'Incomplete native Ogg initialization/resource/reset proof'}
        $oggDecode=Get-Content -LiteralPath (Join-Path $destination 'native-ogg-decode377-tests.json') -Raw|ConvertFrom-Json
        if($oggDecode.status -ne 'PASS' -or $oggDecode.checks -ne 30){throw 'Incomplete native Ogg decode/EOF/PCM protocol proof'}
        $pcmQuantization=Get-Content -LiteralPath (Join-Path $destination 'native-pcm-quantization370-tests.json') -Raw|ConvertFrom-Json
        if($pcmQuantization.status -ne 'PASS' -or $pcmQuantization.checks -ne 27 -or $pcmQuantization.machineConversions -ne 540744){throw 'Incomplete native PCM precision/interleave proof'}
        if($modalClock.status -ne 'PASS' -or $modalClock.checks -ne 12){throw 'Incomplete typed native modal Sleep0/journal/replay proof'}
    }
    if($report.framePass -ne [bool]$FrameQueue -or $report.vmPixels -ne $(if($RangeQueue){768}else{0}) -or $report.rangePass -ne [bool]$RangeQueue -or $report.status -ne 'PASS' -or $report.checks -lt 30000 -or $report.levels -ne 3 -or $report.rows -ne 1258 -or $report.repeats -ne 2 -or $report.pixels -ne 1932288 -or $report.allocationBytes -ne 0){throw 'Incomplete fallback comparison'}
}
for($n=0;$n -lt $protectedPaths.Count;$n++){if((Get-FileHash -LiteralPath $protectedPaths[$n]).Hash -ne $protectedHashes[$n]){throw 'Protected exchange input/save changed'}}
if((Get-FileHash -LiteralPath $rasterLibrary).Hash -ne $rasterHash){throw 'Prepared backend changed during proof'}
[ordered]@{status='PASS';librarySha256=$rasterHash;protectedHashes=$protectedHashes;sourceSha256=(Get-FileHash -LiteralPath 'Ported Game/Assets/Scripts/Sys4PreparedType0QueueHost.cs').Hash;queueSha256=(Get-FileHash -LiteralPath 'Ported Game/Assets/Scripts/Sys4PreparedTargetRaster.cs').Hash;oracleManifestSha256=(Get-FileHash -LiteralPath (Join-Path $oracle 'identity.json')).Hash;probeSha256=(Get-FileHash -LiteralPath 'Tools/Probes/CombatBoundaryProbe/bin/Debug/net8.0/CombatBoundaryProbe.dll').Hash}|ConvertTo-Json|Set-Content (Join-Path $output 'identity.json')
'PASS: prepared clock-derived GPU full type0 coordinator levels0/1/2 against physical oracle; zero prewarmed allocation; protected files unchanged.'
